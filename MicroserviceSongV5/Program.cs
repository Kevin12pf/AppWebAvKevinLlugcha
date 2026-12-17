using System.ComponentModel.DataAnnotations;
using System.Reflection;
using MicroserviceSongV5.Data;
using MicroserviceSongV5.Models;
using MicroserviceSongV5.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------------
// 1. Acceso a datos: cadena de conexión y DbContext de EF Core
// ---------------------------------------------------------------------------
// La cadena se lee de appsettings.json (ConnectionStrings:SongConnection).
// Si falta, se falla al iniciar con un mensaje claro en lugar de un error tardío.
var connectionString = builder.Configuration.GetConnectionString("SongConnection")
    ?? throw new InvalidOperationException(
        "No se encontró la cadena de conexión 'SongConnection' en la configuración.");

// AddDbContext registra SongDbContext con ciclo de vida Scoped: se crea una
// instancia por petición HTTP y se libera al finalizarla.
builder.Services.AddDbContext<SongDbContext>(options =>
    options.UseSqlServer(connectionString));

// El repositorio también es Scoped porque depende de un DbContext Scoped.
// Se programa contra la interfaz para facilitar pruebas y bajo acoplamiento.
builder.Services.AddScoped<ISongRepository, SongRepository>();

// ---------------------------------------------------------------------------
// 2. Minimal API: manejo de errores y documentación Swagger/OpenAPI
// ---------------------------------------------------------------------------
// En estilo Minimal API no se usa AddControllers: los endpoints se declaran
// directamente en este archivo con app.MapGet / MapPost / MapPut / MapDelete.

// Estandariza las respuestas de error (400, 404 y 500) como ProblemDetails.
builder.Services.AddProblemDetails();

// Necesario para que ApiExplorer descubra los endpoints minimalistas
// y Swagger los documente.
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "PoliMusic - Microservicio de Canciones (Minimal API)",
        Version = "v1",
        Description = "API REST minimalista para gestionar el CRUD de canciones sobre la base de datos BDD_PoliMusic_Song."
    });

    // Incluye los comentarios XML si se generan, para enriquecer la documentación.
    var xmlFileName = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFileName);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath, includeControllerXmlComments: true);
    }
});

var app = builder.Build();

// ---------------------------------------------------------------------------
// 3. Pipeline HTTP (estilo de API mínima con instrucciones de nivel superior)
// ---------------------------------------------------------------------------
// Convierte excepciones no controladas en respuestas 500 con formato ProblemDetails.
app.UseExceptionHandler();

// Swagger UI disponible en /swagger (documento JSON en /swagger/v1/swagger.json).
// En un entorno productivo real conviene restringir o deshabilitar esta interfaz.
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "PoliMusic Song API v1");
    options.RoutePrefix = "swagger";
    options.DocumentTitle = "PoliMusic - Microservicio de Canciones";
});

// En producción se redirige HTTP a HTTPS; en desarrollo se omite para poder
// probar Swagger UI directamente con el perfil HTTP sin advertencias de puerto.
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

// ---------------------------------------------------------------------------
// 4. Endpoints CRUD de canciones (Minimal API, sin controladores)
// ---------------------------------------------------------------------------

// GET /api/songs -> lista completa de canciones.
app.MapGet("/api/songs", GetAllSongsAsync)
    .WithName("GetSongs")
    .WithTags("Songs")
    .Produces<IReadOnlyList<Song>>(StatusCodes.Status200OK);

// GET /api/songs/{id} -> una canción por ID o 404.
app.MapGet("/api/songs/{id:int}", GetSongByIdAsync)
    .WithName("GetSongById")
    .WithTags("Songs")
    .Produces<Song>(StatusCodes.Status200OK)
    .ProducesProblem(StatusCodes.Status404NotFound);

// POST /api/songs -> registra una canción; el ID lo genera la base de datos.
app.MapPost("/api/songs", CreateSongAsync)
    .WithName("CreateSong")
    .WithTags("Songs")
    .Produces<Song>(StatusCodes.Status201Created)
    .ProducesValidationProblem();

// PUT /api/songs/{id} -> actualiza una canción existente o 404.
app.MapPut("/api/songs/{id:int}", UpdateSongAsync)
    .WithName("UpdateSong")
    .WithTags("Songs")
    .Produces<Song>(StatusCodes.Status200OK)
    .ProducesValidationProblem()
    .ProducesProblem(StatusCodes.Status404NotFound);

// DELETE /api/songs/{id} -> elimina una canción o 404.
app.MapDelete("/api/songs/{id:int}", DeleteSongAsync)
    .WithName("DeleteSong")
    .WithTags("Songs")
    .Produces(StatusCodes.Status204NoContent)
    .ProducesProblem(StatusCodes.Status404NotFound);

// Pequeño endpoint minimalista: la raíz redirige a Swagger UI para facilitar las pruebas.
app.MapGet("/", () => Results.Redirect("/swagger"))
    .ExcludeFromDescription();

// Endpoint de ejemplo de la plantilla webapi (WeatherForecast).
// Se consulta en /weatherforecast y también queda documentado en /swagger.
app.MapGet("/weatherforecast", () =>
{
    string[] summaries =
    [
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    ];

    return Enumerable.Range(1, 5).Select(index => new WeatherForecast(
        DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
        Random.Shared.Next(-20, 55),
        summaries[Random.Shared.Next(summaries.Length)]))
        .ToArray();
})
.WithName("GetWeatherForecast");

app.Run();

// ---------------------------------------------------------------------------
// 5. Manejadores (handlers) minimalistas y funciones auxiliares
// ---------------------------------------------------------------------------

// GET: api/songs
static async Task<IResult> GetAllSongsAsync(ISongRepository repository, CancellationToken cancellationToken)
{
    var songs = await repository.GetAllAsync(cancellationToken);
    return Results.Ok(songs);
}

// GET: api/songs/{id}
static async Task<IResult> GetSongByIdAsync(int id, ISongRepository repository, CancellationToken cancellationToken)
{
    var song = await repository.GetByIdAsync(id, cancellationToken);

    if (song is null)
    {
        return SongNotFound(id);
    }

    return Results.Ok(song);
}

// POST: api/songs
static async Task<IResult> CreateSongAsync(Song song, ISongRepository repository, CancellationToken cancellationToken)
{
    // En Minimal API no existe [ApiController], por eso se valida manualmente
    // con DataAnnotations antes de insertar en la base de datos.
    var errors = ValidateSong(song);
    if (errors.Count > 0)
    {
        return Results.ValidationProblem(errors);
    }

    // ID_SONG es IDENTITY: se ignora cualquier valor enviado por el cliente para
    // garantizar que SQL Server genere el identificador.
    song.IdSong = 0;

    var createdSong = await repository.CreateAsync(song, cancellationToken);

    // 201 Created con la cabecera Location apuntando al recurso recién creado.
    return Results.Created($"/api/songs/{createdSong.IdSong}", createdSong);
}

// PUT: api/songs/{id}
static async Task<IResult> UpdateSongAsync(int id, Song song, ISongRepository repository, CancellationToken cancellationToken)
{
    var errors = ValidateSong(song);
    if (errors.Count > 0)
    {
        return Results.ValidationProblem(errors);
    }

    // El identificador de la ruta es la fuente de verdad; se ignora el IdSong del cuerpo.
    song.IdSong = id;

    var updatedSong = await repository.UpdateAsync(id, song, cancellationToken);

    if (updatedSong is null)
    {
        return SongNotFound(id);
    }

    return Results.Ok(updatedSong);
}

// DELETE: api/songs/{id}
static async Task<IResult> DeleteSongAsync(int id, ISongRepository repository, CancellationToken cancellationToken)
{
    var deleted = await repository.DeleteAsync(id, cancellationToken);

    if (!deleted)
    {
        return SongNotFound(id);
    }

    return Results.NoContent();
}

// Valida el modelo Song con las anotaciones de DataAnnotations y devuelve
// un diccionario propiedad -> errores, listo para Results.ValidationProblem.
static Dictionary<string, string[]> ValidateSong(Song song)
{
    var validationResults = new List<ValidationResult>();
    var validationContext = new ValidationContext(song);

    Validator.TryValidateObject(song, validationContext, validationResults, validateAllProperties: true);

    return validationResults
        .SelectMany(result =>
            (result.MemberNames.Any() ? result.MemberNames : [string.Empty])
                .Select(member => new
                {
                    Member = member,
                    Message = result.ErrorMessage ?? "Dato inválido."
                }))
        .GroupBy(item => item.Member)
        .ToDictionary(
            group => group.Key,
            group => group.Select(item => item.Message).Distinct().ToArray());
}

// Respuesta 404 uniforme (ProblemDetails) cuando una canción no existe.
static IResult SongNotFound(int id) => Results.Problem(
    statusCode: StatusCodes.Status404NotFound,
    title: "Canción no encontrada",
    detail: $"No existe una canción con el identificador {id}.",
    instance: $"urn:polimusic:song:{id}");

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
