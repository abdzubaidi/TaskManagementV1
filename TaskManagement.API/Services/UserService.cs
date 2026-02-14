using AutoMapper;
using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;
using TaskManagement.API.Data.Repositories.IRepositories;
using TaskManagement.API.Models.DTOs.Users;
using TaskManagement.API.Services.IServices;

namespace TaskManagement.API.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IMapper _mapper;
        private readonly ITokenRepository _tokenRepository;

        public UserService(IUnitOfWork unitOfWork, UserManager<IdentityUser> userManager, IMapper mapper, ITokenRepository tokenRepository)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            _mapper = mapper;
            _tokenRepository = tokenRepository;
        }

        public async Task<IdentityUser> CreateUserAsync(CreateOrUpdateUserDto userDto)
        {
            var userModel = new IdentityUser
            {
                UserName = userDto.Username,
                Email = userDto.Username
            };

            var identityResult = await _userManager.CreateAsync(userModel, userDto.Password);

            if (identityResult.Succeeded)
            {
                // Add roles to this user
                if (userDto.Roles is not null && userDto.Roles.Any())
                {
                    identityResult = await _userManager.AddToRolesAsync(userModel, userDto.Roles);

                    if (identityResult.Succeeded)
                    {
                        return userModel;
                    }
                }
            }

            throw new Exception("Something went wrong.");
        }
        public async Task<LoginResponseDto> LoginAsync(LoginRequestDto requestDto)
        {
            var user = await _userManager.FindByEmailAsync(requestDto.Username);
            if (user is null) throw new Exception("Username or password is incorrect.");

            var validPassword = await _userManager.CheckPasswordAsync(user, requestDto.Password);

            if (!validPassword)
            {
                throw new Exception("Username or password is incorrect.");
            }

            // get roles for this user
            var roles = await _userManager.GetRolesAsync(user);

            if (roles is not null)
            {
                // create token
                var token = _tokenRepository.CreateJwtToken(user, roles.ToList());
                return new LoginResponseDto { JwtToken = token };
            }

            throw new Exception("Username or password is incorrect");
        }


        public async Task<IEnumerable<IdentityUser>> GetAllUsersAsync()
        {
            return await _unitOfWork.Users.GetAllAsync();
        }

        public async Task<IdentityUser?> GetUserByIdAsync(string id)
        {
            return await _unitOfWork.Users.GetByIdAsync(id);
        }

        public async Task<bool> UpdateUserAsync(IdentityUser user)
        {
            var existingUser = await _unitOfWork.Users.GetByIdAsync(user.Id);
            if (existingUser == null)
                return false;

            _unitOfWork.Users.Update(user);
            await _unitOfWork.SaveAsync();
            return true;
        }

        public async Task<bool> DeleteUserAsync(string id)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(id);
            if (user == null)
                return false;

            _unitOfWork.Users.Delete(user);
            await _unitOfWork.SaveAsync();
            return true;
        }
    }
}
