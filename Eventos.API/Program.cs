using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Eventos.API.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. Configuración de la Base de Datos (PostgreSQL en Render)
builder.Services.AddDbContext<EventosAPIContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Eventos_Render")
    ?? throw new InvalidOperationException("Connection string 'Eventos_Render' not found.")));

// 2. Servicios del Contenedor
builder.Services.AddControllers();

// 3. Configuración de Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 4. Configuración del Pipeline de HTTP
// Comentamos el IF para que Swagger sea visible en Producción (Render)
// if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        // Ruta al JSON de Swagger
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Eventos API V1");

        // ESTA LÍNEA ES CLAVE: Hace que Swagger sea la página de inicio
        c.RoutePrefix = string.Empty;
    });
}

// 5. Middlewares básicos
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();