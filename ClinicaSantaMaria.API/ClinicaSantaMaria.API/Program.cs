// --- INICIO DEL ARCHIVO ---
using Microsoft.EntityFrameworkCore;
using ClinicaSantaMaria.API.Data; // <-- El using que arregló el error

// 1. CREAR EL "CONSTRUCTOR" DE LA APLICACIÓN
var builder = WebApplication.CreateBuilder(args);

// --- LÍNEAS NUEVAS QUE AÑADIMOS (PARA EL "MURO" CORS) ---
// Registramos el servicio de CORS
builder.Services.AddCors(options =>
{
    // Creamos una política llamada "AllowAll"
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy.AllowAnyOrigin() // Permite CUALQUIER origen (ej. tu archivo 'file://')
                  .AllowAnyHeader()   // Permite CUALQUIER cabecera (ej. 'Content-Type')
                  .AllowAnyMethod();  // Permite CUALQUIER método (GET, POST, etc.)
        });
});
// --- FIN DE LÍNEAS NUEVAS ---


// 2. CONFIGURAR LOS SERVICIOS QUE USARÁ LA APP

// Lee la "dirección" de la base de datos (Connection String)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Registra el "Traductor" (DbContext) y le dice que use SQL Server
builder.Services.AddDbContext<SurveyDbContext>(options =>
    options.UseSqlServer(connectionString));

// Servicio para usar Controladores
builder.Services.AddControllers();

// Habilita la exploración de endpoints, necesario para Swagger
builder.Services.AddEndpointsApiExplorer();
// Habilita el *generador* de Swagger
builder.Services.AddSwaggerGen();


// 3. CONSTRUIR LA APLICACIÓN
var app = builder.Build();

// 4. CONFIGURAR EL "PIPELINE" (CÓMO SE EJECUTA LA APP)

// Solo en modo Desarrollo (Development)...
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Redirige automáticamente de HTTP a HTTPS (más seguro)
app.UseHttpsRedirection();

// --- LÍNEA NUEVA QUE AÑADIMOS (PARA EL "MURO" CORS) ---
app.UseCors("AllowAll"); // <-- Activa la política de CORS que definimos
// --- FIN DE LÍNEA NUEVA ---

// Habilita la autorización
app.UseAuthorization();

// Le dice a la app que use las rutas definidas en tus Controladores
app.MapControllers();

// ¡Arranca la aplicación!
app.Run();

// --- FIN DEL ARCHIVO ---