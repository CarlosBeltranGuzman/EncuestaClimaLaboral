namespace ClinicaSantaMaria.API.DTOs
{
    // Esto define qué datos de la Categoría enviaremos al HTML
    public class CategoriaDto
    {
        public string Nombre { get; set; }

        // Una categoría tiene una lista de preguntas
        public List<PreguntaDto> Preguntas { get; set; }
    }
}