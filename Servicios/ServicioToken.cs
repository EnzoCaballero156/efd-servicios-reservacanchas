using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using ReservaCanchas.Dtos;
namespace ReservaCanchas.Servicios;

public class ServicioToken(IConfiguration configuracion)
{
    public TokenResponse Generar(IdentityUser usuario, IList<string> roles)
    {
        List<Claim> claims =
        [
            new(ClaimTypes.NameIdentifier, usuario.Id),
            new(ClaimTypes.Name, usuario.UserName!),
            new(ClaimTypes.Email, usuario.Email!)
        ];

        foreach (string rol in roles)
        {
            claims.Add(new(ClaimTypes.Role, rol));
        }

        SymmetricSecurityKey clave = new(Encoding.UTF8.GetBytes(configuracion["Jwt:SecretKey"]!));
        SigningCredentials credenciales = new(clave, SecurityAlgorithms.HmacSha256);
        DateTime expira = DateTime.UtcNow.AddMinutes(int.Parse(configuracion["Jwt:ExpirationTimeMinutes"]!));

        JwtSecurityToken token = new(
            issuer: configuracion["Jwt:Issuer"],
            audience: configuracion["Jwt:Audience"],
            claims: claims, 
            expires: expira, 
            signingCredentials: credenciales); 

        string texto = new JwtSecurityTokenHandler().WriteToken(token); 
        return new(texto, expira);
    }
}