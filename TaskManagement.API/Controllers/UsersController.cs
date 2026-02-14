using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mime;
using TaskManagement.API.ActionFilters;
using TaskManagement.API.Models.DTOs.Users;
using TaskManagement.API.Services.IServices;

namespace TaskManagement.API.Controllers
{
    [Produces(MediaTypeNames.Application.Json)]
    [Consumes(MediaTypeNames.Application.Json)]
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IMapper _mapper;

        public UsersController(IUserService userService, IMapper mapper)
        {
            _userService = userService;
            _mapper = mapper;
        }

        /// <summary>
        /// retrieve all users
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var users = await _userService.GetAllUsersAsync();
            return Ok(_mapper.Map<List<UserDto>>(users));
        }

        /// <summary>
        /// get user by ID
        /// </summary>
        /// <param name="id">the id of the user</param>
        /// <returns></returns>
        [HttpGet]
        [Route("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById([FromRoute] string id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }
            return Ok(_mapper.Map<UserDto>(user));
        }

        /// <summary>
        /// create a user
        /// </summary>
        /// <remarks>
        /// this will create a user, and if the request has roles, the roles will be assigned to the user
        /// </remarks>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Register")]
        [ValidateModel]
        public async Task<IActionResult> Create([FromBody] CreateOrUpdateUserDto requestDto)
        {
            await _userService.CreateUserAsync(requestDto);
            return Ok();
        }

        /// <summary>
        /// Login a user
        /// </summary>
        /// <remarks>
        /// if login succeeds, a JWT token will be returned, otherwise, an unauthorized response will be returned
        /// </remarks>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Login")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto requestDto)
        {
            var tokenResponse = await _userService.LoginAsync(requestDto);
            if (tokenResponse == null)
            {
                return Unauthorized();
            }
            return Ok(tokenResponse);
        }

        /// <summary>
        /// update user details
        /// </summary>
        /// <param name="id"></param>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("{id}")]
        [ValidateModel]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update([FromRoute] string id, [FromBody] CreateOrUpdateUserDto requestDto)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }
            _mapper.Map(requestDto, user);
            await _userService.UpdateUserAsync(user);
            return Ok(_mapper.Map<UserDto>(user));
        }

        /// <summary>
        /// delete a user
        /// </summary>
        /// <param name="id">the id of the user to delete</param>
        /// <returns></returns>
        [HttpDelete]
        [Route("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete([FromRoute] string id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }
            await _userService.DeleteUserAsync(id);
            return NoContent();
        }
    }
}
