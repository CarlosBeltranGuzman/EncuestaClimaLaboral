using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicaSantaMaria.API.Models
{
    // Esta clase representa tu tabla SQL [UsuariosAdmin]
    [Table("UsuariosAdmin")]
    public class UsuarioAdmin
    {
        [Key]
        public int UsuarioID { get; set; }

        [Required]
        public string Username { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        public string? NombreCompleto { get; set; }

        public string Rol { get; set; }
    }
}