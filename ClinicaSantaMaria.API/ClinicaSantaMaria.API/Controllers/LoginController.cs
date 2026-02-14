using System.Security.Cryptography;
using System.Text;
using ClinicaSantaMaria.API.Data;
using ClinicaSantaMaria.API.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClinicaSantaMaria.API.Controllers
{
    [Route("api/login")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly SurveyDbContext _context;

        public LoginController(SurveyDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            // 1. Convertir la contraseña que escribió el usuario a SHA-256
            //    (Porque en la BD guardamos el HASH, no la contraseña real)
            string hashEnviado = ComputeSha256Hash(loginDto.Password);

            // 2. Buscar en la BD si existe un usuario con ese Nombre Y ese Hash
            var usuario = await _context.UsuariosAdmin
                .FirstOrDefaultAsync(u => u.Username == loginDto.Username && u.PasswordHash == hashEnviado);

            // 3. Verificar resultado
            if (usuario == null)
            {
                return Unauthorized(new { message = "Usuario o contraseña incorrectos." });
            }

            // 4. ¡Éxito! 
            // En un sistema real aquí generaríamos un JWT Token.
            // Por ahora, devolvemos los datos básicos del usuario.
            return Ok(new
            {
                message = "Login exitoso",
                usuarioID = usuario.UsuarioID,
                nombre = usuario.NombreCompleto,
                rol = usuario.Rol
            });
        }

        // Función auxiliar para encriptar
        private static string ComputeSha256Hash(string rawData)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}