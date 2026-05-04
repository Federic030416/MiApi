using MiApi.Application.Services;
using MiApi.Domain.Interfaces;
using MiApi.Infrastructure.Persistence;
using MiApi.Infrastructure.ExternalServices;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// --- Application: servicios de logica de negocio ---
builder.Services.AddScoped<PersonaService>();
builder.Services.AddScoped<LanzamientoService>();

// --- Infrastructure: repositorios y providers ---
// Para cambiar de memoria a archivo, solo cambia esta linea:
// builder.Services.AddScoped<IPersonaRepository, PersonaArchivoRepository>();
builder.Services.AddSingleton<IPersonaRepository, PersonaMemoriaRepository>();
builder.Services.AddScoped<ILanzamientoRepository, LanzamientoArchivoRepository>();
builder.Services.AddHttpClient<ISpaceXProvider, SpaceXProvider>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v3", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "MiApi",
        Version = "v3"
    });
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v3/swagger.json", "MiApi v3");
    c.RoutePrefix = string.Empty;
});

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
