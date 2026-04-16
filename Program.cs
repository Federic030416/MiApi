using MiApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Registrar los controllers
builder.Services.AddControllers();

// Registrar los servicios con inyeccion de dependencias
// Singleton: una sola instancia para todos los requests (necesario para que la memoria persista entre requests)
builder.Services.AddSingleton<PersonaMemoriaService>();
// Scoped: una instancia por request (el archivo se lee/escribe en cada operacion)
builder.Services.AddScoped<PersonaArchivoService>();

// Configurar Swagger para documentacion y pruebas de la API
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(opciones =>
{
    opciones.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "API de Personas",
        Version = "v1",
        Description = "API RESTful con CRUD completo para gestionar personas. " +
                      "Incluye dos endpoints: uno SIN persistencia (memoria) y otro CON persistencia (archivo .txt)"
    });

    // Incluir los comentarios XML para que Swagger muestre la documentacion de los metodos
    var archivoXml = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var rutaXml = Path.Combine(AppContext.BaseDirectory, archivoXml);
    if (File.Exists(rutaXml))
        opciones.IncludeXmlComments(rutaXml);
});

var app = builder.Build();

// Habilitar Swagger siempre (incluso en produccion para que el entrevistador lo vea)
app.UseSwagger();
app.UseSwaggerUI(opciones =>
{
    opciones.SwaggerEndpoint("/swagger/v1/swagger.json", "API de Personas v1");
    opciones.RoutePrefix = string.Empty; // Swagger abre en la raiz: http://localhost:5000/
});

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
