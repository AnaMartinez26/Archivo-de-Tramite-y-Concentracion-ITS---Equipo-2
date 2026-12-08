namespace Backend.Models.Entities;

public class Configuracion
{
    public int Id { get; set; }

    public string Clave { get; set; } = null!;

    public string? Valor { get; set; }
}
