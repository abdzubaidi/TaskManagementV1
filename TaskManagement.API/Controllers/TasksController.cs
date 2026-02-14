using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;
using System.Net.Mime;
using System.Security.Claims;
using TaskManagement.API.ActionFilters;
using TaskManagement.API.Data;
using TaskManagement.API.Models.DTOs.Tasks;
using TaskManagement.API.Services.IServices;

namespace TaskManagement.API.Controllers
{
    [Produces(MediaTypeNames.Application.Json)]
    [Consumes(MediaTypeNames.Application.Json)]
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;
        private readonly IMapper _mapper;

        public TasksController(IMapper mapper, ITaskService taskService)
        {
            _mapper = mapper;
            _taskService = taskService;
        }

        /// <summary>
        /// Get all tasks. ADMIN only
        /// </summary>
        /// <remarks>
        /// Only ADMIN users can access this endpoint.
        /// </remarks>
        /// <returns>
        /// List of tasks.
        /// </returns>
        [HttpGet]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAll()
        {
            var tasks = await _taskService.GetAllTasksAsync();

            if (tasks == null || !tasks.Any())
            {
                return NotFound();
            }
            return Ok(_mapper.Map<List<TaskDto>>(tasks));
        }


        /// <summary>
        /// Get a task by its ID.
        /// </summary>
        /// <remarks>
        /// Admin can retrieve any task. Users can only retrieve a task if it is assigned to them. 
        /// </remarks>
        /// <param name="id">the ID of the task to be retrieved</param>
        /// <returns>A representation of the task</returns>
        [HttpGet]
        [Route("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            string? userId = null;
            if (User.IsInRole("User"))
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier);                
            }

            var task = await _taskService.GetTaskByIdAsync(id, userId);

            if (task == null)
            {
                return NotFound();
            }
            return Ok(_mapper.Map<TaskDto>(task));
        }

        /// <summary>
        /// Create a new task. ADMIN only
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateModel]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Create([FromBody] CreateOrUpdateTaskDto requestDto)
        {
            var taskModel = _mapper.Map<Models.ATask>(requestDto);
            await _taskService.CreateTaskAsync(taskModel);
            return Ok(_mapper.Map<TaskDto>(taskModel));
        }

        /// <summary>
        /// update task details
        /// </summary>
        /// <remarks>admin can update all fields on any task. while users can only update the isComplete field on their task</remarks>
        /// <param name="id"></param>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("{id:guid}")]
        [ValidateModel]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] CreateOrUpdateTaskDto requestDto)
        {
            string? userId = null;
            var task = await _taskService.GetTaskByIdAsync(id);
            if (task == null)
            {
                return NotFound();
            }

            if (User.IsInRole("User"))
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            }

            if (userId is not null)
            {
                if (task.AssignedToId != userId)
                {
                    return Forbid();
                }
                else
                {
                    task.IsCompleted = requestDto.IsCompleted; // Allow users to only update the IsCompleted field
                }
            }
            else
            {
                // Admin can update all fields
                _mapper.Map(requestDto, task);
            }

            await _taskService.UpdateTaskAsync(task);
            return Ok(_mapper.Map<TaskDto>(task));
        }

        /// <summary>
        /// delete a task. ADMIN only
        /// </summary>
        /// <remarks>only ADMIN can access</remarks>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("{id:guid}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var task = await _taskService.GetTaskByIdAsync(id);
            if (task == null)
            {
                return NotFound();
            }
            await _taskService.DeleteTaskAsync(id);
            return NoContent();
        }
    }
}
