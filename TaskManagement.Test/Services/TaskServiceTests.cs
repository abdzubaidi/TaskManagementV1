using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.API.Data.Repositories.IRepositories;
using TaskManagement.API.Models;
using TaskManagement.API.Services;

namespace TaskManagement.Test.Services
{
    public class TaskServiceTests
    {
        [Fact]
        public async Task UpdateTaskAsync_ReturnsFalse_WhenTaskDoesNotExist()
        {
            // Arrange
            var mockTaskRepo = new Mock<IRepository<ATask>>();
            var mockUnitOfWork = new Mock<IUnitOfWork>();
            var taskId = Guid.NewGuid();
            var taskToUpdate = new ATask { Id = taskId };

            // Simulate task not found
            mockTaskRepo.Setup(r => r.GetByIdAsync(taskId)).ReturnsAsync((ATask?)null);
            mockUnitOfWork.Setup(u => u.Tasks).Returns(mockTaskRepo.Object);

            var service = new TaskService(mockUnitOfWork.Object);

            // Act
            var result = await service.UpdateTaskAsync(taskToUpdate);

            // Assert
            Assert.False(result);
            mockTaskRepo.Verify(r => r.Update(It.IsAny<ATask>()), Times.Never);
            mockUnitOfWork.Verify(u => u.SaveAsync(), Times.Never);
        }

        [Fact]
        public async Task UpdateTaskAsync_ReturnsTrue_WhenTaskExists()
        {
            // Arrange
            var mockTaskRepo = new Mock<IRepository<ATask>>();
            var mockUnitOfWork = new Mock<IUnitOfWork>();
            var taskId = Guid.NewGuid();
            var existingTask = new ATask { Id = taskId, Title = "Old Title" };
            var updatedTask = new ATask { Id = taskId, Title = "New Title" };

            mockTaskRepo.Setup(r => r.GetByIdAsync(taskId)).ReturnsAsync(existingTask);
            mockUnitOfWork.Setup(u => u.Tasks).Returns(mockTaskRepo.Object);

            var service = new TaskService(mockUnitOfWork.Object);

            // Act
            var result = await service.UpdateTaskAsync(updatedTask);

            // Assert
            Assert.True(result);
            mockTaskRepo.Verify(r => r.Update(updatedTask), Times.Once);
            mockUnitOfWork.Verify(u => u.SaveAsync(), Times.Once);
        }
    }
}
