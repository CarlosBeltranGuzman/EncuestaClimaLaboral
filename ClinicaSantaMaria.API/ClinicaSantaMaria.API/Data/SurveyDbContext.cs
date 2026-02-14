using ClinicaSantaMaria.API.Models; // <-- Importa las clases que acabamos de crear
using Microsoft.EntityFrameworkCore;

namespace ClinicaSantaMaria.API.Data
{
    // Esta es la clase "traductora" principal. Hereda de DbContext.
    public class SurveyDbContext : DbContext
    {
        // Constructor: Pasa las opciones (como la cadena de conexión) 
        // a la clase base de Entity Framework.
        public SurveyDbContext(DbContextOptions<SurveyDbContext> options) : base(options)
        {
        }

        // --- MAPEO DE TABLAS ---
        // Estas propiedades le dicen a C# que tus clases (Modelos) 
        // corresponden a tablas en la base de datos.

        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Pregunta> Preguntas { get; set; }
        public DbSet<EncuestaEnviada> EncuestasEnviadas { get; set; }
        public DbSet<RespuestaDetallada> RespuestasDetalladas { get; set; }
        public DbSet<UsuarioAdmin> UsuariosAdmin { get; set; }


        // --- CONFIGURACIÓN ADICIONAL (OPCIONAL PERO RECOMENDADO) ---
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Aquí puedes definir relaciones complejas, pero por ahora
            // las "Anotaciones" (como [Key], [Table]) en los modelos
            // son suficientes.

            // Ejemplo: Asegurar que el Username de Admin es único
            modelBuilder.Entity<UsuarioAdmin>()
                .HasIndex(u => u.Username)
                .IsUnique();
        }
    }
}