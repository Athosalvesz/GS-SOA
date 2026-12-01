using EcoAlerta.Api.Models;
using EcoAlerta.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace EcoAlerta.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AlertasController : ControllerBase
{
    private readonly IAlertaService _service;

    public AlertasController(IAlertaService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AlertaClimatico>>> GetTodos()
    {
        var alertas = await _service.ListarTodosAsync();
        return Ok(alertas);
    }

    [HttpGet("severidade/{nivel}")]
    public async Task<ActionResult<IEnumerable<AlertaClimatico>>> GetPorSeveridade(string nivel)
    {
        var filtrados = await _service.FiltrarPorSeveridadeAsync(nivel);
        return Ok(filtrados);
    }

    [HttpPost]
    public async Task<ActionResult<AlertaClimatico>> PostAlerta([FromBody] AlertaClimatico novoAlerta)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var criado = await _service.RegistrarAlertaAsync(novoAlerta);
        return CreatedAtAction(nameof(GetTodos), new { id = criado.Id }, criado);
    }
}