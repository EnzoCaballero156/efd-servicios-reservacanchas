using System.ComponentModel.DataAnnotations;

namespace ReservaCanchas.Dtos;

public class FiltroCanchas
{
    public string? Nombre { get; set; }

    public string? Codigo { get; set; }

    [RegularExpression("^(nombre|codigo)$", ErrorMessage = "El orden debe ser 'nombre' o 'codigo'")] // valida que el campo de orden sea solamente rellenado con los valores "nombre" o "codigo".
    public string? Orden { get; set; }

    [Range(1, 1000, ErrorMessage = "La página debe ser 1 o mayor")]
    public int Pagina { get; set; } = 1;

    [Range(1, 50, ErrorMessage = "El tamaño de página debe estar entre 1 y 50")]
    public int Tamano { get; set; } = 10;
}