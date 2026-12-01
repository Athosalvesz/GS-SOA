using System.ComponentModel.DataAnnotations;

namespace EcoAlerta.Api.Models;

public class AlertaClimatico
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string Bairro { get; set; } = "Ipiranga";

    [Required]
    public string TipoRisco { get; set; } = string.Empty;

    [Required]
    public string DescricaoSanitizada { get; set; } = string.Empty;

    public double TemperaturaC { get; set; }
    public double UmidadePercent { get; set; }
    public string NivelSeveridade { get; set; } = "Moderado";
    public DateTime DataRegistro { get; set; } = DateTime.UtcNow;
}