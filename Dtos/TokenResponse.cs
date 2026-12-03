namespace ReservaCanchas.Dtos;

public class TokenResponse(string token, DateTime expires)
{
    public string Token { get; } = token;
    public DateTime Expires { get; } = expires;
}