using DomianLayer.Exceptions;
using DomianLayer.Models.IdentityModule;
using Microsoft.AspNetCore.Identity;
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
    public class AuthenticationService(UserManager<ApplicationUser> _userManager,IConfiguration _configuration): IAuthenticationService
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
                issuer: _configuration["JWTOptions.Issuer"],
                audience: _configuration["JWTOptions.Audience"],
                claims: Claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: Creds
                );
            return new JwtSecurityTokenHandler().WriteToken(Token);
        }
    }
}
