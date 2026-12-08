using System.ComponentModel.DataAnnotations;

namespace Backend.Models.DTOs.Configuracion;

public class CrearConfiguracionDto
{
    [Required(ErrorMessage = "La clave del parámetro es obligatoria.")]
    [MaxLength(50, ErrorMessage = "La clave no puede exceder 50 caracteres.")]
    public string Clave { get; set; } = string.Empty;

    [MaxLength(255, ErrorMessage = "El valor no puede exceder 255 caracteres.")]
    public string? Valor { get; set; }
}
