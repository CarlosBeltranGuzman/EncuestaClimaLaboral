using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicaSantaMaria.API.Models
{
    // Esta clase representa tu tabla SQL [Categorias]
    [Table("Categorias")]
    public class Categoria
    {
        [Key]
        public int CategoriaID { get; set; }

        [Required]
        public string Codigo { get; set; }

        [Required]
        public string Nombre { get; set; }

        // Propiedad de navegación: Una Categoría tiene muchas Preguntas
        public virtual ICollection<Pregunta> Preguntas { get; set; }
    }
}