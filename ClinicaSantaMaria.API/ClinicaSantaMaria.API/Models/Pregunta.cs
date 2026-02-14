using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicaSantaMaria.API.Models
{
    // Esta clase representa tu tabla SQL [Preguntas]
    [Table("Preguntas")]
    public class Pregunta
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)] // Le decimos que el ID no es autoincremental
        public int PreguntaID { get; set; }

        [Required]
        public string TextoPregunta { get; set; }

        // Llave foránea a la tabla Categoria
        public int CategoriaID_FK { get; set; }

        // Propiedad de navegación: La Pregunta pertenece a UNA Categoría
        [ForeignKey("CategoriaID_FK")]
        public virtual Categoria Categoria { get; set; }
    }
}