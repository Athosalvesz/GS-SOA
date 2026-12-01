using EcoAlerta.Api.Data;
using EcoAlerta.Api.Models;
using EcoAlerta.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=ecoalerta.db";

builder.Services.AddDbContext<AppDbContext>(opt => opt.UseSqlite(connectionString));
builder.Services.AddScoped<IAlertaService, AlertaService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();

    if (!db.Alertas.Any())
    {
        db.Alertas.AddRange(
            new AlertaClimatico
            {
                Bairro = "Ipiranga - Av. Ricardo Jafet",
                TipoRisco = "Alagamento",
                DescricaoSanitizada = "Acúmulo de água próximo ao córrego após chuva forte.",
                TemperaturaC = 23.5,
                UmidadePercent = 91.0,
                NivelSeveridade = "Crítico"
            },
            new AlertaClimatico
            {
                Bairro = "Ipiranga - Rua Silva Bueno",
                TipoRisco = "Monitoramento Preventivo",
                DescricaoSanitizada = "Tráfego normal, bueiros desobstruídos.",
                TemperaturaC = 26.0,
                UmidadePercent = 62.0,
                NivelSeveridade = "Baixo"
            }
        );
        db.SaveChanges();
    }
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthorization();
app.MapControllers();

app.Run();