using EcoAlerta.Api.Models;

namespace EcoAlerta.Api.Services;

public interface IAlertaService
{
    Task<IEnumerable<AlertaClimatico>> ListarTodosAsync();
    Task<IEnumerable<AlertaClimatico>> FiltrarPorSeveridadeAsync(string severidade);
    Task<AlertaClimatico> RegistrarAlertaAsync(AlertaClimatico alerta);
}