using ClinicaSantaMaria.API.Data;     // Para usar el DbContext
using ClinicaSantaMaria.API.DTOs;     // Para usar los DTOs de recepción
using ClinicaSantaMaria.API.Models;   // Para usar los Modelos de la BD
using Microsoft.AspNetCore.Mvc;

namespace ClinicaSantaMaria.API.Controllers
{
    // ¡IMPORTANTE!
    // Esta ruta coincide EXACTAMENTE con la que el HTML está llamando
    [Route("api/enviar_encuesta")]
    [ApiController]
    public class EnviarEncuestaController : ControllerBase
    {
        // 1. Pedir el "traductor" de la base de datos
        private readonly SurveyDbContext _context;

        public EnviarEncuestaController(SurveyDbContext context)
        {
            _context = context;
        }

        // 2. Crear el método POST que recibe los datos
        //    El [HttpPost] le dice a .NET que este método maneja peticiones POST
        [HttpPost]
        public async Task<IActionResult> PostEncuesta([FromBody] EncuestaDto encuestaDto)
        {
            // [FromBody] le dice a C# que lea el JSON que viene en el "body"
            // de la petición y lo convierta a nuestra clase EncuestaDto.

            // --- INICIO DE LA TRANSACCIÓN ---
            // Una transacción asegura que TODAS las operaciones (guardar el
            // encabezado Y las 42 respuestas) funcionen, o que NINGUNA lo haga.
            // Esto evita que queden datos "huérfanos" en la BD si algo falla.
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    // 3. Crear el "encabezado" de la encuesta (Modelo)
                    var nuevaEncuesta = new EncuestaEnviada
                    {
                        Departamento = encuestaDto.Departamento,
                        Comentarios = encuestaDto.Comentarios,
                        FechaCreacion = DateTime.Now // Poner la fecha del servidor
                    };

                    // 4. Agregar el encabezado al Contexto (memoria)
                    _context.EncuestasEnviadas.Add(nuevaEncuesta);

                    // 5. ¡GUARDAR EN SQL SERVER!
                    // Guardamos solo el encabezado primero. ¿Por qué?
                    // Porque necesitamos que SQL Server nos devuelva el "EncuestaID"
                    // autoincremental que acaba de crear.
                    await _context.SaveChangesAsync();

                    // ¡Ahora 'nuevaEncuesta.EncuestaID' tiene el ID que generó SQL!
                    int nuevoEncuestaID = nuevaEncuesta.EncuestaID;


                    // 6. Preparar las 42 respuestas detalladas
                    var respuestasDetalladas = new List<RespuestaDetallada>();
                    foreach (var respuestaDto in encuestaDto.Respuestas)
                    {
                        respuestasDetalladas.Add(new RespuestaDetallada
                        {
                            EncuestaID_FK = nuevoEncuestaID, // <-- Usamos el ID que obtuvimos
                            PreguntaID_FK = respuestaDto.PreguntaID,
                            ValorRespuesta = respuestaDto.ValorRespuesta
                        });
                    }

                    // 7. Agregar TODAS las respuestas detalladas al Contexto (memoria)
                    await _context.RespuestasDetalladas.AddRangeAsync(respuestasDetalladas);

                    // 8. ¡GUARDAR LAS 42 RESPUESTAS EN SQL SERVER!
                    await _context.SaveChangesAsync();

                    // 9. Si todo salió bien, "Confirmar" la transacción
                    await transaction.CommitAsync();

                    // 10. Devolver un "200 OK" al HTML
                    return Ok(new { message = "Encuesta guardada exitosamente" });
                }
                catch (Exception ex)
                {
                    // 11. Si algo falló (ej. una PreguntaID no existía),
                    // "Revertir" la transacción. Nada se guardará.
                    await transaction.RollbackAsync();

                    // 12. Devolver un error 500 al HTML
                    return StatusCode(500, $"Error interno del servidor: {ex.Message}");
                }
            }
            // --- FIN DE LA TRANSACCIÓN ---
        }
    }
}