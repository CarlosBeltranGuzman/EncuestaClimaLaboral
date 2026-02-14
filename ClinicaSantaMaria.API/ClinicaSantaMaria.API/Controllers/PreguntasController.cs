using ClinicaSantaMaria.API.Data;
using ClinicaSantaMaria.API.DTOs;
using ClinicaSantaMaria.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClinicaSantaMaria.API.Controllers
{
    [Route("api/preguntas")]
    [ApiController]
    public class PreguntasController : ControllerBase
    {
        private readonly SurveyDbContext _context;

        public PreguntasController(SurveyDbContext context)
        {
            _context = context;
        }

        // --- 1. LEER TODAS (Ya lo tenías) ---
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoriaDto>>> GetPreguntas()
        {
            try
            {
                var categoriasDesdeDb = await _context.Categorias
                    .Select(c => new CategoriaDto
                    {
                        Nombre = c.Nombre,
                        Preguntas = _context.Preguntas
                            .Where(p => p.CategoriaID_FK == c.CategoriaID)
                            .Select(p => new PreguntaDto
                            {
                                PreguntaID = p.PreguntaID,
                                TextoPregunta = p.TextoPregunta
                            }).ToList()
                    })
                    .ToListAsync();

                return Ok(categoriasDesdeDb);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno: {ex.Message}");
            }
        }

        // --- 2. AGREGAR NUEVA PREGUNTA (POST) ---
        [HttpPost]
        public async Task<IActionResult> CrearPregunta([FromBody] PreguntaCreateDto dto)
        {
            try
            {
                // Como el ID no es autoincremental en tu BD, calculamos el siguiente
                int nuevoId = 1;
                if (await _context.Preguntas.AnyAsync())
                {
                    nuevoId = await _context.Preguntas.MaxAsync(p => p.PreguntaID) + 1;
                }

                var nuevaPregunta = new Pregunta
                {
                    PreguntaID = nuevoId,
                    TextoPregunta = dto.TextoPregunta,
                    CategoriaID_FK = dto.CategoriaID
                };

                _context.Preguntas.Add(nuevaPregunta);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Pregunta creada", id = nuevoId });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error al crear: {ex.Message}");
            }
        }

        // --- 3. EDITAR PREGUNTA EXISTENTE (PUT) ---
        [HttpPut("{id}")]
        public async Task<IActionResult> EditarPregunta(int id, [FromBody] PreguntaCreateDto dto)
        {
            try
            {
                var pregunta = await _context.Preguntas.FindAsync(id);
                if (pregunta == null) return NotFound("Pregunta no encontrada");

                pregunta.TextoPregunta = dto.TextoPregunta;
                // Opcional: permitir cambiar de categoría
                if (dto.CategoriaID > 0) pregunta.CategoriaID_FK = dto.CategoriaID;

                await _context.SaveChangesAsync();
                return Ok(new { message = "Pregunta actualizada" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error al editar: {ex.Message}");
            }
        }

        // --- 4. BORRAR PREGUNTA (DELETE) ---
        [HttpDelete("{id}")]
        public async Task<IActionResult> BorrarPregunta(int id)
        {
            try
            {
                var pregunta = await _context.Preguntas.FindAsync(id);
                if (pregunta == null) return NotFound("Pregunta no encontrada");

                // Verificar si ya tiene respuestas (para no romper integridad)
                bool tieneRespuestas = await _context.RespuestasDetalladas.AnyAsync(r => r.PreguntaID_FK == id);
                if (tieneRespuestas)
                {
                    return BadRequest("No se puede borrar esta pregunta porque ya tiene respuestas asociadas en encuestas anteriores.");
                }

                _context.Preguntas.Remove(pregunta);
                await _context.SaveChangesAsync();
                return Ok(new { message = "Pregunta eliminada" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error al borrar: {ex.Message}");
            }
        }

        // --- 5. OBTENER CATEGORÍAS (Para el dropdown) ---
        [HttpGet("categorias")]
        public async Task<ActionResult> GetCategoriasSimples()
        {
            var cats = await _context.Categorias
                .Select(c => new { c.CategoriaID, c.Nombre })
                .ToListAsync();
            return Ok(cats);
        }
    }
}