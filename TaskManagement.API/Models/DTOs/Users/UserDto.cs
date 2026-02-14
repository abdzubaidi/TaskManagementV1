using System.ComponentModel.DataAnnotations;

namespace TaskManagement.API.Models.DTOs.Users
{
    public class UserDto
    {
        public string Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
    }
}
