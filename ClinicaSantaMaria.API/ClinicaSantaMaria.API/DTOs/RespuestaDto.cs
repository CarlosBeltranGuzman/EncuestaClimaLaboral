namespace ClinicaSantaMaria.API.DTOs
{
    // Esta clase representa CADA respuesta individual que envía el JSON
    public class RespuestaDto
    {
        public int PreguntaID { get; set; }
        public int ValorRespuesta { get; set; }
    }
}