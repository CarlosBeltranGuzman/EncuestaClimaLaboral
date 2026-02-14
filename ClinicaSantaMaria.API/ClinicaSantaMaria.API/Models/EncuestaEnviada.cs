using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicaSantaMaria.API.Models
{
    // Esta clase representa tu tabla SQL [EncuestasEnviadas]
    [Table("EncuestasEnviadas")]
    public class EncuestaEnviada
    {
        [Key]
        public int EncuestaID { get; set; }

        [Required]
        public string Departamento { get; set; }

        public string? Comentarios { get; set; } // El '?' permite que sea null

        public DateTime FechaCreacion { get; set; }

        // Propiedad de navegación: Una EncuestaEnviada tiene muchas RespuestasDetalladas
        public virtual ICollection<RespuestaDetallada> RespuestasDetalladas { get; set; }
    }
}