using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using ReservaCanchas.Dtos;
namespace ReservaCanchas.Servicios;

public class ServicioToken(IConfiguration configuracion) // referencia a appsettings.json, que contiene la configuración en "Jwt"
{
    public TokenResponse Generar(IdentityUser usuario, IList<string> roles) // se añadió IList roles (IList es una interfaz de lista devuelta por Identity)
    {
        // Los claims son datos del usuario que están registrados en el token
        List<Claim> claims =
        [
            new(ClaimTypes.NameIdentifier, usuario.Id),
            new(ClaimTypes.Name, usuario.UserName!),
            new(ClaimTypes.Email, usuario.Email!)
        ];

        foreach (string rol in roles) // añadido para agregar un claim por rol
        {
            claims.Add(new(ClaimTypes.Role, rol)); // ClaimTypes.Role es buscado por Authorize(Roles = "") en los controllers
        }

        // clave secreta definida en appsettings.json, convertida a bytes
        SymmetricSecurityKey clave = new(Encoding.UTF8.GetBytes(configuracion["Jwt:SecretKey"]!));
        
        // firma de credenciales mediante un algoritmo (en este caso, el sha256)
        SigningCredentials credenciales = new(clave, SecurityAlgorithms.HmacSha256);

        // fecha de expiración, 60 minutos en el futuro
        DateTime expira = DateTime.UtcNow.AddMinutes(int.Parse(configuracion["Jwt:ExpirationTimeMinutes"]!));
        
        // armado del token que contendrá header, payload y su firma
        JwtSecurityToken token = new(
            issuer: configuracion["Jwt:Issuer"], // emisor
            audience: configuracion["Jwt:Audience"], // audiencia del token
            claims: claims, // datos del usuario
            expires: expira, // fecha de expiración
            signingCredentials: credenciales); // credenciales firmadas

        string texto = new JwtSecurityTokenHandler().WriteToken(token); // convierte el token a texto, para viajar por HTTP
        return new(texto, expira);
    }
}