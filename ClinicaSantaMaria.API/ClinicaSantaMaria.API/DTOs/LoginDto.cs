using System.ComponentModel.DataAnnotations;

namespace ClinicaSantaMaria.API.DTOs
{
    public class LoginDto
    {
        [Required]
        public string Username { get; set; }

        [Required]
        public string Password { get; set; }
    }
}