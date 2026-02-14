using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.API.Controllers;
using TaskManagement.API.Models;
using TaskManagement.API.Models.DTOs.Tasks;
using TaskManagement.API.Services.IServices;

namespace TaskManagement.Test.Controllers
{
    public class TasksControllerTests
    {
        [Fact]
        public async Task GetAllTasks_ReturnOkResult_WithListOfTaskDtos()
        {
            // arrange 
            var mockTaskService = new Mock<ITaskService>();
            var mockMapper = new Mock<IMapper>();

            var tasks = new List<ATask>
            {
                new ATask { Id = Guid.NewGuid(), Title = "Task 1", Description = "Description 1", DueDate = DateTime.Now.AddDays(1), IsCompleted = false },
                new ATask { Id = Guid.NewGuid(), Title = "Task 2", Description = "Description 2", DueDate = DateTime.Now.AddDays(2), IsCompleted = true }
             };

            var taskDtos = new List<TaskDto>
                {
                    new TaskDto { Id = tasks[0].Id, Title = tasks[0].Title, Description = tasks[0].Description, DueDate = tasks[0].DueDate, IsCompleted = tasks[0].IsCompleted },
                    new TaskDto { Id = tasks[1].Id, Title = tasks[1].Title, Description = tasks[1].Description, DueDate = tasks[1].DueDate, IsCompleted = tasks[1].IsCompleted }
                };

            mockTaskService.Setup(s => s.GetAllTasksAsync()).ReturnsAsync(tasks);
            mockMapper.Setup(m => m.Map<List<TaskDto>>(tasks)).Returns(taskDtos);

            var controller = new TasksController(mockMapper.Object, mockTaskService.Object);

            // act
            var result = await controller.GetAll();

            // assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<List<TaskDto>>(okResult.Value);
            Assert.Equal(taskDtos, returnValue);
        }
    }
}
