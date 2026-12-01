using EcoAlerta.Api.Data;
using EcoAlerta.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace EcoAlerta.Api.Services;

public class AlertaService : IAlertaService
{
    private readonly AppDbContext _context;

    public AlertaService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<AlertaClimatico>> ListarTodosAsync()
    {
        return await _context.Alertas
            .OrderByDescending(a => a.DataRegistro)
            .ToListAsync();
    }

    public async Task<IEnumerable<AlertaClimatico>> FiltrarPorSeveridadeAsync(string severidade)
    {
        return await _context.Alertas
            .Where(a => a.NivelSeveridade.ToLower() == severidade.ToLower())
            .OrderByDescending(a => a.DataRegistro)
            .ToListAsync();
    }

    public async Task<AlertaClimatico> RegistrarAlertaAsync(AlertaClimatico alerta)
    {
        if (alerta.UmidadePercent >= 85 || alerta.TemperaturaC >= 36)
            alerta.NivelSeveridade = "Crítico";
        else if (alerta.UmidadePercent >= 70)
            alerta.NivelSeveridade = "Moderado";
        else
            alerta.NivelSeveridade = "Baixo";

        alerta.DataRegistro = DateTime.UtcNow;

        _context.Alertas.Add(alerta);
        await _context.SaveChangesAsync();
        return alerta;
    }
}