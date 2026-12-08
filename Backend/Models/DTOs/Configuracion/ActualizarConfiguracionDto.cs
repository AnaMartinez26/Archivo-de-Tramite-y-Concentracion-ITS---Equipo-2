using System.ComponentModel.DataAnnotations;

namespace Backend.Models.DTOs.Configuracion;

public class ActualizarConfiguracionDto
{
    [Required(ErrorMessage = "Debes enviar los parámetros a guardar.")]
    public Dictionary<string, string?> Parametros { get; set; } = new();
}
