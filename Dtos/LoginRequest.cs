using System.ComponentModel.DataAnnotations;

namespace ReservaCanchas.Dtos;

public class LoginRequest
{
    [Required(ErrorMessage = "El correo es obligatorio")]
    [EmailAddress(ErrorMessage = "El correo no tiene un formato válido.")] // valida formato del correo ingresado
    public string Correo { get; set; } = "";

    [Required(ErrorMessage = "La contraseña es obligatoria")]
    public string Contrasena { get; set; } = "";
}