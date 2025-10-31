var builder = WebApplication.CreateBuilder(args);

// Agregar servicios de Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configurar Swagger para todos los entornos (desarrollo y producción)
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "HolaMundoApi v1");
    c.RoutePrefix = "swagger"; // Acceso en /swagger
});

// Leer la ruta del servidor de archivos desde configuración
var fileServerPath = builder.Configuration["FileServerPath"] ?? @"\\servidor\shared";
var fileName = "mensaje.txt";
var filePath = Path.Combine(fileServerPath, fileName);

// Asegurar que el directorio existe (crear si no existe)
try
{
    Directory.CreateDirectory(fileServerPath);
}
catch (Exception ex)
{
    Console.WriteLine($"Advertencia: No se pudo crear el directorio {fileServerPath}: {ex.Message}");
}

app.MapGet("/", () => "API de almacenamiento de texto - Laboratorio 2");

// Método GET: Obtener el texto almacenado
app.MapGet("/texto", () =>
{
    try
    {
        if (!File.Exists(filePath))
        {
            return Results.NotFound(new { mensaje = "No hay texto almacenado aún" });
        }

        var contenido = File.ReadAllText(filePath);
        return Results.Ok(new 
        { 
            mensaje = "Texto recuperado exitosamente",
            contenido = contenido,
            fecha = File.GetLastWriteTime(filePath)
        });
    }
    catch (Exception ex)
    {
        return Results.Problem(
            detail: $"Error al leer el archivo: {ex.Message}",
            statusCode: 500
        );
    }
})
.WithName("ObtenerTexto")
.WithSummary("Obtener texto almacenado")
.WithDescription("Recupera el texto almacenado en el File Server (Samba/NFS)")
.Produces<object>(200, "application/json")
.Produces<object>(404, "application/json")
.Produces<object>(500, "application/json");

// Método POST: Enviar y almacenar texto
app.MapPost("/texto", async (HttpRequest request) =>
{
    try
    {
        using var reader = new StreamReader(request.Body);
        var body = await reader.ReadToEndAsync();

        if (string.IsNullOrWhiteSpace(body))
        {
            return Results.BadRequest(new { mensaje = "El texto no puede estar vacío" });
        }

        // Guardar el texto en el servidor de archivos
        await File.WriteAllTextAsync(filePath, body);

        return Results.Ok(new 
        { 
            mensaje = "Texto almacenado exitosamente",
            contenido = body,
            ubicacion = filePath,
            fecha = DateTime.Now
        });
    }
    catch (Exception ex)
    {
        return Results.Problem(
            detail: $"Error al guardar el archivo: {ex.Message}",
            statusCode: 500
        );
    }
})
.WithName("AlmacenarTexto")
.WithSummary("Almacenar texto en File Server")
.WithDescription("Envía y almacena texto en el File Server (Samba/NFS). El contenido debe enviarse como texto plano en el body.")
.Accepts<string>("text/plain")
.Produces<object>(200, "application/json")
.Produces<object>(400, "application/json")
.Produces<object>(500, "application/json");

app.Run();
