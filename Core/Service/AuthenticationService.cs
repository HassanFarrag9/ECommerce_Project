using AutoMapper;
using DomianLayer.Exceptions;
using DomianLayer.Models.IdentityModule;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using ServiceAbstraction;
using Shared.DTOs.IdentityDTOs;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class AuthenticationService(UserManager<ApplicationUser> _userManager,IConfiguration _configuration,IMapper _mapper): IAuthenticationService
    {
        

        public async Task<UserDTO> LoginAsync(LoginDTO loginDTO)
        {
            var User =await _userManager.FindByEmailAsync(loginDTO.Email);
            if (User is null)
            {
                throw new UserNotFoundException(loginDTO.Email);
            }
            var IsPasswordValid = await  _userManager.CheckPasswordAsync(User,loginDTO.Password);
            if (IsPasswordValid)
            {
                return new UserDTO()
                {
                    DisplayName=User.DisplayName,
                    Email=User.Email,
                    Token= await CreateTokenAsync(User)
                };
            }
            else
            {
                throw new UnauthorizedException();
            }
            
        }

        public async Task<UserDTO> RegisterAsync(RegisterDTO registerDTO)
        {
            var User = new ApplicationUser()
            {
                Email=registerDTO.Email,
                DisplayName=registerDTO.DisplayName,
                PhoneNumber=registerDTO.PhoneNumber,
                UserName=registerDTO.UserName,             
            };
            var result = await _userManager.CreateAsync(User,registerDTO.Password);
            if (result.Succeeded)
            {
                return new UserDTO()
                {
                    DisplayName=User.DisplayName,
                    Email=User.Email,
                    Token=await CreateTokenAsync(User)
                };
            }
            else
            {
                var Errors=result.Errors.Select(e=>e.Description).ToList();
                throw new BadRequestException(Errors);

            }
        }
        public async Task<bool> CheckEmailAsync(string Email)
        {
            var User = await _userManager.FindByEmailAsync(Email);
            return User is not null;
        }

        public async Task<UserDTO> GetCurrentUser(string Email)
        {
            var User = await _userManager.FindByEmailAsync(Email)??throw new UserNotFoundException(Email);
            return new UserDTO()
            {
                Email=User.Email,
                DisplayName= User.DisplayName,
                Token=await CreateTokenAsync(User)
            };
        }

        public async Task<AddressDTO> GetCurrentUserAddress(string Email)
        {
           var user= await _userManager.Users.Include(a=>a.Address).FirstOrDefaultAsync(e=>e.Email==Email)??throw new UserNotFoundException(Email);
            if(user.Address is not null)
            {
                return _mapper.Map<Address,AddressDTO>(user.Address);
            }
            else
            {
                throw new AddressNotFoundException(user.UserName);
            }
        }

        public async Task<AddressDTO> UpdateCurrentUserAddress(AddressDTO addressDTO, string Email)
        {
            var user = await _userManager.Users.Include(a => a.Address).FirstOrDefaultAsync()??throw new UserNotFoundException(Email);
            if (user.Address is not null)
            {
                user.Address.FirstName = addressDTO.FirstName;
                user.Address.lastName= addressDTO.lastName;
                user.Address.Street = addressDTO.Street;
                user.Address.City = addressDTO.City;
                user.Address.Country= addressDTO.Country;
            }
            else
            {
                user.Address=  _mapper.Map<AddressDTO,Address>(addressDTO);
            }
            await _userManager.UpdateAsync(user);
            return _mapper.Map<Address, AddressDTO>(user.Address);
        }

        private async Task<string> CreateTokenAsync(ApplicationUser User)
        {
            var Claims = new List<Claim>()
            {
                new Claim(ClaimTypes.Email, User.Email!),
                new Claim(ClaimTypes.Name,User.UserName!),
                new Claim(ClaimTypes.NameIdentifier,User.Id)
            };
            var Roles= await _userManager.GetRolesAsync(User);
            foreach (var Role in Roles)
            {
                Claims.Add(new Claim(ClaimTypes.Role,Role));
            }
            //-----------------------------------------------------
            var SecretKey = _configuration.GetSection("JWTOptions")["SecretKey"];
            ;
            var Key=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SecretKey));
            var Creds= new SigningCredentials(Key,SecurityAlgorithms.HmacSha256);
            //-----------------------------------------------------
            var Token = new JwtSecurityToken(
                issuer: _configuration["JWTOptions:Issuer"],
                audience: _configuration["JWTOptions:Audience"],
                claims: Claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: Creds
                );
            return new JwtSecurityTokenHandler().WriteToken(Token);
        }

    }
}
