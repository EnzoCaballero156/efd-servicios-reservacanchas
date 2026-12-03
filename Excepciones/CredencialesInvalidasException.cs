namespace ReservaCanchas.Excepciones;

// excepción para credenciales inválidas
public class CredencialesInvalidasException : Exception
{
    public CredencialesInvalidasException() : base("Correo o contraseña incorrectas.") // mensaje definido por defecto
    {
    }
}