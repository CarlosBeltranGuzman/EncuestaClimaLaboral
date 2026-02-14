using ClinicaSantaMaria.API.Data;
using ClinicaSantaMaria.API.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClinicaSantaMaria.API.Controllers
{
    [Route("api/resultados")]
    [ApiController]
    public class ResultadosController : ControllerBase
    {
        private readonly SurveyDbContext _context;

        public ResultadosController(SurveyDbContext context)
        {
            _context = context;
        }

        // Endpoint principal que recibe el año
        [HttpGet("{anio}")]
        public async Task<ActionResult<DashboardDto>> GetResultados(int anio)
        {
            try
            {
                // 1. Obtener la lista de todos los años con datos
                var aniosDisponibles = await _context.EncuestasEnviadas
                    .Select(e => e.FechaCreacion.Year)
                    .Distinct()
                    .OrderByDescending(y => y)
                    .ToListAsync();

                // 2. Si el año solicitado es 0, tomamos el más reciente de la lista o el actual
                int anioAFiltar = anio;
                if (anioAFiltar <= 0)
                {
                    anioAFiltar = aniosDisponibles.FirstOrDefault() > 0
                                  ? aniosDisponibles.First()
                                  : DateTime.Now.Year;
                }

                // 3. Consultar datos filtrados por ese año
                var encuestas = await _context.EncuestasEnviadas
                    .Include(e => e.RespuestasDetalladas)
                    .ThenInclude(r => r.Pregunta)
                    .ThenInclude(p => p.Categoria)
                    .Where(e => e.FechaCreacion.Year == anioAFiltar)
                    .ToListAsync();

                // 4. Mapear al DTO
                var dto = new DashboardDto
                {
                    AniosDisponibles = aniosDisponibles,
                    TotalEncuestas = encuestas.Count
                };

                // Si no hay encuestas, devolvemos estructura vacía
                if (!encuestas.Any())
                {
                    dto.PromedioGeneral = 0;
                    dto.AreaMasParticipativa = "N/A";
                    dto.PromedioPorDepartamento = new List<DatoGrafica>();
                    dto.PromedioPorCategoria = new List<DatoGrafica>();
                    dto.UltimosComentarios = new List<ComentarioDto>();
                    return Ok(dto);
                }

                var todasLasRespuestas = encuestas.SelectMany(e => e.RespuestasDetalladas).ToList();

                dto.PromedioGeneral = todasLasRespuestas.Any()
                    ? Math.Round(todasLasRespuestas.Average(r => r.ValorRespuesta), 1) : 0;

                dto.AreaMasParticipativa = encuestas
                    .GroupBy(e => e.Departamento)
                    .OrderByDescending(g => g.Count())
                    .Select(g => g.Key).FirstOrDefault() ?? "N/A";

                dto.PromedioPorDepartamento = encuestas
                    .GroupBy(e => e.Departamento)
                    .Select(g => new DatoGrafica
                    {
                        Etiqueta = g.Key,
                        Valor = Math.Round(g.SelectMany(e => e.RespuestasDetalladas).Average(r => r.ValorRespuesta), 1)
                    }).ToList();

                dto.PromedioPorCategoria = todasLasRespuestas
                    .GroupBy(r => r.Pregunta.Categoria.Nombre)
                    .Select(g => new DatoGrafica
                    {
                        Etiqueta = g.Key,
                        Valor = Math.Round(g.Average(r => r.ValorRespuesta), 1)
                    }).ToList();

                dto.UltimosComentarios = encuestas
                    .Where(e => !string.IsNullOrEmpty(e.Comentarios))
                    .OrderByDescending(e => e.FechaCreacion).Take(5)
                    .Select(e => new ComentarioDto
                    {
                        Fecha = e.FechaCreacion.ToString("dd/MM/yyyy"),
                        Departamento = e.Departamento,
                        Comentario = e.Comentarios
                    }).ToList();

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }
    }
}