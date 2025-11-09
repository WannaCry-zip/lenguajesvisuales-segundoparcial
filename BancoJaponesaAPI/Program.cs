using Microsoft.EntityFrameworkCore;
using BancoJaponesaAPI.Data;
using BancoJaponesaAPI.Middleware;
using Microsoft.OpenApi.Models;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Configuración detallada de Swagger
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Banco Japonesa API",
        Version = "v1",
        Description = "API REST para gestión de clientes y archivos del Banco Japonesa",
        Contact = new OpenApiContact
        {
            Name = "Banco Japonesa",
            Email = "contacto@bancojaponesa.com"
        }
    });
    
    // Configurar Swagger para que use los comentarios XML de documentación
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
 }
});

// Configurar DbContext con SQL Server
builder.Services.AddDbContext<BancoJaponesaContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configurar CORS
builder.Services.AddCors(options =>
{
options.AddPolicy("AllowAll", builder =>
    {
  builder.AllowAnyOrigin()
         .AllowAnyMethod()
      .AllowAnyHeader();
    });
});

var app = builder.Build();

// Crear la carpeta wwwroot y uploads si no existen
var wwwrootPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot");
var uploadsPath = Path.Combine(wwwrootPath, "uploads");

if (!Directory.Exists(wwwrootPath))
{
    Directory.CreateDirectory(wwwrootPath);
}
if (!Directory.Exists(uploadsPath))
{
    Directory.CreateDirectory(uploadsPath);
}

// Configure the HTTP request pipeline - SIEMPRE habilitar Swagger
app.UseSwagger(c =>
{
    c.SerializeAsV2 = false; // Usar OpenAPI 3.0
});

app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Banco Japonesa API v1");
    c.RoutePrefix = string.Empty; // Swagger en la raíz
    c.DefaultModelsExpandDepth(-1); // Ocultar schemas por defecto
});

app.UseStaticFiles(); // Para servir archivos estáticos

app.UseHttpsRedirection();

app.UseCors("AllowAll");

// Middleware de logging
app.UseMiddleware<RequestLoggingMiddleware>();

app.UseAuthorization();

app.MapControllers();

// Crear la base de datos si no existe
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<BancoJaponesaContext>();
    try
    {
        context.Database.EnsureCreated();
   Console.WriteLine("Base de datos verificada/creada exitosamente");
    }
    catch (Exception ex)
{
        Console.WriteLine($"Error al crear la base de datos: {ex.Message}");
    }
}

app.Run();