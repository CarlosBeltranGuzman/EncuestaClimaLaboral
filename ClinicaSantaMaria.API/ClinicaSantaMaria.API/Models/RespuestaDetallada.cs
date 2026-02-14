using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicaSantaMaria.API.Models
{
    // Esta clase representa tu tabla SQL [RespuestasDetalladas]
    [Table("RespuestasDetalladas")]
    public class RespuestaDetallada
    {
        [Key]
        public int RespuestaID { get; set; }

        // Llave foránea a EncuestasEnviadas
        public int EncuestaID_FK { get; set; }

        // Llave foránea a Preguntas
        public int PreguntaID_FK { get; set; }

        public int ValorRespuesta { get; set; }

        // Propiedades de navegación
        [ForeignKey("EncuestaID_FK")]
        public virtual EncuestaEnviada EncuestaEnviada { get; set; }

        [ForeignKey("PreguntaID_FK")]
        public virtual Pregunta Pregunta { get; set; }
    }
}