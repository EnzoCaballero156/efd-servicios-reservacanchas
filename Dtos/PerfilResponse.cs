namespace ReservaCanchas.Dtos;

public class PerfilResponse(string id, string correo, List<string> roles)
{
    public string Id { get; } = id;
    public string Correo { get; } = correo;
    public List<string> Roles { get; } = roles; 
}