using System.ComponentModel.DataAnnotations;

namespace TaskManagement.API.Models.DTOs.Tasks
{
    public class CreateOrUpdateTaskDto
    {
        [Required]
        [MaxLength(30)]
        public string Title { get; set; }
        [Required]
        public string Description { get; set; }
        public DateTime DueDate { get; set; }
        public bool IsCompleted { get; set; }
        public string? AssignedToId { get; set; }
    }
}
