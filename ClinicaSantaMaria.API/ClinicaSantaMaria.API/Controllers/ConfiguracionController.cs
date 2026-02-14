using ClinicaSantaMaria.API.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClinicaSantaMaria.API.Controllers
{
    [Route("api/configuracion")]
    [ApiController]
    public class ConfiguracionController : ControllerBase
    {
        private readonly SurveyDbContext _context;

        public ConfiguracionController(SurveyDbContext context)
        {
            _context = context;
        }

        // 1. OBTENER EL AÑO ACTUAL
        [HttpGet("anio")]
        public async Task<IActionResult> GetAnio()
        {
            // Usamos SQL directo para no obligarte a modificar el DbContext
            var connection = _context.Database.GetDbConnection();
            await connection.OpenAsync();

            using var command = connection.CreateCommand();
            command.CommandText = "SELECT Valor FROM Configuracion WHERE Clave = 'AnioVigencia'";
            var result = await command.ExecuteScalarAsync();

            await connection.CloseAsync();

            return Ok(new { anio = result?.ToString() ?? "2026" });
        }

        // 2. GUARDAR EL AÑO NUEVO
        [HttpPost("anio")]
        public async Task<IActionResult> UpdateAnio([FromBody] AnioDto dto)
        {
            // Actualizamos directamente
            await _context.Database.ExecuteSqlRawAsync(
                "UPDATE Configuracion SET Valor = {0} WHERE Clave = 'AnioVigencia'",
                dto.Anio
            );

            return Ok(new { message = "Año actualizado" });
        }

        public class AnioDto { public string Anio { get; set; } }
    }
}