using Shared.DTOs.IdentityDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbstraction
{
    public interface IAuthenticationService
    {
        Task<UserDTO> LoginAsync(LoginDTO loginDTO);
        Task<UserDTO> RegisterAsync(RegisterDTO registerDTO);
        Task<bool> CheckEmailAsync(string Email);
        Task<AddressDTO> GetCurrentUserAddress(string Email);
        Task<AddressDTO> UpdateCurrentUserAddress(AddressDTO addressDTO,string Email);
        Task<UserDTO> GetCurrentUser(string Email);

    }
}
