using EcoAlerta.Api.Data;
using EcoAlerta.Api.Models;
using EcoAlerta.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace EcoAlerta.Tests;

public class AlertaServiceTests
{
    private static AppDbContext CriarContextoEmMemoria(string dbName)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public async Task RegistrarAlertaAsync_DevePersistirECalcularSeveridadeCritica()
    {
        using var context = CriarContextoEmMemoria(nameof(RegistrarAlertaAsync_DevePersistirECalcularSeveridadeCritica));
        var service = new AlertaService(context);

        var novo = new AlertaClimatico
        {
            Bairro = "Ipiranga - Rua Vergueiro",
            TipoRisco = "Alagamento",
            DescricaoSanitizada = "Teste unitário de alagamento.",
            TemperaturaC = 22.5,
            UmidadePercent = 93.0
        };

        var criado = await service.RegistrarAlertaAsync(novo);

        Assert.True(criado.Id > 0);
        Assert.Equal("Crítico", criado.NivelSeveridade);
        Assert.Single(context.Alertas);
    }

    [Fact]
    public async Task FiltrarPorSeveridadeAsync_DeveRetornarApenasSeveridadeSolicitada()
    {
        using var context = CriarContextoEmMemoria(nameof(FiltrarPorSeveridadeAsync_DeveRetornarApenasSeveridadeSolicitada));
        var service = new AlertaService(context);

        await service.RegistrarAlertaAsync(new AlertaClimatico
        {
            Bairro = "Ipiranga A",
            TipoRisco = "Alagamento",
            DescricaoSanitizada = "Umidade alta",
            TemperaturaC = 23.0,
            UmidadePercent = 90.0
        });

        await service.RegistrarAlertaAsync(new AlertaClimatico
        {
            Bairro = "Ipiranga B",
            TipoRisco = "Monitoramento",
            DescricaoSanitizada = "Condição normal",
            TemperaturaC = 26.0,
            UmidadePercent = 55.0
        });

        var criticos = (await service.FiltrarPorSeveridadeAsync("Crítico")).ToList();

        Assert.Single(criticos);
        Assert.Equal("Ipiranga A", criticos[0].Bairro);
    }
}