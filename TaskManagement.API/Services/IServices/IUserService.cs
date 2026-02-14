using Microsoft.AspNetCore.Identity;
using TaskManagement.API.Models.DTOs.Users;

namespace TaskManagement.API.Services.IServices
{
    public interface IUserService
    {
        Task<IEnumerable<IdentityUser>> GetAllUsersAsync();
        Task<IdentityUser?> GetUserByIdAsync(string id);
        Task<IdentityUser> CreateUserAsync(CreateOrUpdateUserDto user);
        Task<bool> UpdateUserAsync(IdentityUser user);
        Task<bool> DeleteUserAsync(string id);
        Task<LoginResponseDto> LoginAsync(LoginRequestDto requestDto);
    }
}
