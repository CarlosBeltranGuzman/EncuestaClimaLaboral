using System.ComponentModel.DataAnnotations;

namespace ClinicaSantaMaria.API.DTOs
{
    public class PreguntaCreateDto
    {
        [Required]
        public string TextoPregunta { get; set; }

        [Required]
        public int CategoriaID { get; set; }
    }
}