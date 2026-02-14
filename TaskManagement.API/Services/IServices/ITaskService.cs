using TaskManagement.API.Models;

namespace TaskManagement.API.Services.IServices
{
    public interface ITaskService
    {
        Task<IEnumerable<ATask>> GetAllTasksAsync();
        Task<ATask?> GetTaskByIdAsync(Guid id, string userId = null);
        Task<ATask> CreateTaskAsync(ATask task);
        Task<bool> UpdateTaskAsync(ATask task);
        Task<bool> DeleteTaskAsync(Guid id);
    }
}