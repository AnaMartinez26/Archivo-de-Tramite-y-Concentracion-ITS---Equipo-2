namespace Backend.Models.DTOs.Configuracion;

public class ConfiguracionDto
{
    public int Id { get; set; }

    public string Clave { get; set; } = string.Empty;

    public string? Valor { get; set; }
}
