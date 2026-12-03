namespace ReservaCanchas.Dtos;

// para mostrar el token y la fecha de expiración
public class TokenResponse(string token, DateTime expires)
{
    public string Token { get; } = token;
    public DateTime Expires { get; } = expires;
}