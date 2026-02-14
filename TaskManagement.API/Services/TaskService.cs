using TaskManagement.API.Data.Repositories.IRepositories;
using TaskManagement.API.Models;
using TaskManagement.API.Services.IServices;

namespace TaskManagement.API.Services
{
    public class TaskService : ITaskService
    {
        private readonly IUnitOfWork _unitOfWork;

        public TaskService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<ATask>> GetAllTasksAsync()
        {
            return await _unitOfWork.Tasks.GetAllAsync();
        }

        public async Task<ATask?> GetTaskByIdAsync(Guid id, string userId = null)
        {
            //if the userId is not null, then only retrieve tasks that is assigned to that user
            var results =  await _unitOfWork.Tasks.FindAsync(t => t.Id == id && (userId == null || t.AssignedToId == userId));
            return results.FirstOrDefault();
        }

        public async Task<ATask> CreateTaskAsync(ATask task)
        {
            await _unitOfWork.Tasks.CreateAsync(task);
            await _unitOfWork.SaveAsync();
            return task;
        }

        public async Task<bool> UpdateTaskAsync(ATask task)
        {
            var existingTask = await _unitOfWork.Tasks.GetByIdAsync(task.Id);
            if (existingTask == null)
                return false;

            _unitOfWork.Tasks.Update(task);
            await _unitOfWork.SaveAsync();
            return true;
        }

        public async Task<bool> DeleteTaskAsync(Guid id)
        {
            var task = await _unitOfWork.Tasks.GetByIdAsync(id);
            if (task == null)
                return false;

            _unitOfWork.Tasks.Delete(task);
            await _unitOfWork.SaveAsync();
            return true;
        }
    }
}