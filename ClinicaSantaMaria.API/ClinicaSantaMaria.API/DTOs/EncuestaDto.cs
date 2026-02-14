using System.ComponentModel.DataAnnotations;

namespace ClinicaSantaMaria.API.DTOs
{
    // Esta clase representa el "paquete" completo que envía el JSON
    public class EncuestaDto
    {
        [Required] // Asegura que el departamento no venga vacío
        public string Departamento { get; set; }

        public string? Comentarios { get; set; }

        [Required]
        public List<RespuestaDto> Respuestas { get; set; }
    }
}