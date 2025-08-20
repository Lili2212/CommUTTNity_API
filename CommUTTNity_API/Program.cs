using CommUTTNity_API.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ===================== Servicios =====================
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ===================== Base de datos =====================
// Railway puede usar PostgreSQL (gratis) o SQL Server (de pago)
// Para Railway, recomiendo PostgreSQL
var connectionString = Environment.GetEnvironmentVariable("DATABASE_URL") ??
                      builder.Configuration.GetConnectionString("DefaultConnection");

if (!string.IsNullOrEmpty(connectionString))
{
    // ===================== CORS =====================
    const string CorsPolicy = "AllowFrontend";

    builder.Services.AddCors(options =>
    {
        options.AddPolicy(CorsPolicy, policy =>
        {
            policy
                .SetIsOriginAllowed(origin =>
                {
                    if (string.IsNullOrEmpty(origin)) return true;
                    if (origin == "null") return true; // file:// (Cordova / WebView)

                    // Development origins
                    if (origin.StartsWith("http://localhost") ||
                        origin.StartsWith("https://localhost") ||
                        origin.StartsWith("http://127.0.0.1") ||
                        origin.StartsWith("https://127.0.0.1") ||
                        origin.StartsWith("http://192.168.") ||
                        origin.StartsWith("https://192.168."))
                    {
                        return true;
                    }

                    // Production origins - agregar aquí tus dominios de producción
                    // Ejemplo: origin == "https://mi-frontend.netlify.app"

                    return false;
                })
                .AllowAnyHeader()
                .AllowAnyMethod();
        });

        // Política por defecto - más permisiva para Railway
        options.AddDefaultPolicy(builder =>
        {
            builder.AllowAnyOrigin()
                   .AllowAnyHeader()
                   .AllowAnyMethod();
        });
    });

    var app = builder.Build();

    // ===================== Middleware =====================

    // Swagger disponible en producción para Railway (útil para testing)
    if (app.Environment.IsDevelopment() || app.Environment.IsProduction())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    // ⚠️ COMENTADO para Railway - Railway maneja HTTPS externamente
    // if (!app.Environment.IsDevelopment())
    // {
    //     app.UseHttpsRedirection();
    // }

    // CORS antes de MapControllers
    app.UseCors(CorsPolicy);
    app.UseAuthorization();
    app.MapControllers();

    // ===================== Puerto dinámico para Railway =====================
    var port = Environment.GetEnvironmentVariable("PORT") ?? "5082";
    app.Run($"http://0.0.0.0:{port}");
}

// Nota: Railway asigna automáticamente el puerto a través de la variable PORT