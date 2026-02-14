using Microsoft.AspNetCore.Identity;

namespace TaskManagement.API.Models.DTOs.Tasks
{
    public class TaskDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DueDate { get; set; }
        public bool IsCompleted { get; set; }
        public string? AssignedToId { get; set; }
        public IdentityUser AssignedTo { get; set; }
    }
}
