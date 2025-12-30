using ExamenProcomerBackend.API.Endpoints;
using ExamenProcomerBackend.Application.Interfaces;
using ExamenProcomerBackend.Application.Matriculas.Handlers;
using ExamenProcomerBackend.Infrastructure.Data;
using ExamenProcomerBackend.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// ✅ Minimal API (NO Controllers)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o =>
{
    o.SwaggerDoc("v1", new() { Title = builder.Configuration["Swagger:Title"] ?? "ExamenProcomerBackend API", Version = "v1" });
});

var cs = builder.Configuration.GetConnectionString("Default") ?? throw new InvalidOperationException("Missing ConnectionStrings:Default");

// Solo infraestructura y servicios necesarios para matrcula
builder.Services.AddSingleton(new DapperContext(cs));
builder.Services.AddScoped<IMatriculaRepository, MatriculaRepository>();
builder.Services.AddScoped<IEstudianteService, EstudianteService>();
builder.Services.AddScoped<IPeriodoAcademicoService, PeriodoAcademicoService>();

builder.Services.AddScoped<MatriculaCommandHandler>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/", () => Results.Ok(new { status = "ok", solution = "ExamenProcomerBackend", utc = DateTime.UtcNow }));

app.MapMatriculasEndpoints();

app.Run();

public partial class Program { }
