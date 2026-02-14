using Microsoft.AspNetCore.Identity;
using TaskManagement.API.Data;
using TaskManagement.API.Models;

namespace TaskManagement.API.Data.Repositories.IRepositories
{
    public interface IUnitOfWork
    {
        IRepository<ATask> Tasks { get; }
        IRepository<IdentityUser> Users { get; }
        Task SaveAsync();
    }
}
