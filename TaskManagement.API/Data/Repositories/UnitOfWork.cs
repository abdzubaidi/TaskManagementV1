using Microsoft.AspNetCore.Identity;
using TaskManagement.API.Data.Repositories.IRepositories;
using TaskManagement.API.Models;

namespace TaskManagement.API.Data.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        public IRepository<ATask> Tasks { get; private set; }
        public IRepository<IdentityUser> Users { get; private set; }

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            Tasks = new Repository<ATask>(_context);
            Users = new Repository<IdentityUser>(_context);
        }
        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
