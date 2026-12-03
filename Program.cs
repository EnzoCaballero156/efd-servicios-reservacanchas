using Microsoft.AspNetCore.Identity; // agregado
using Microsoft.EntityFrameworkCore;
using ReservaCanchas.Data;
using ReservaCanchas.Repositorios;
using ReservaCanchas.Servicios;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("connMySQL") ??
    throw new NullReferenceException("La cadena de conexión no existe.");

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
});

// esto registra un gestor de usuarios el cual permitirá crearlos y validarlos
builder.Services.AddIdentityCore<IdentityUser>(opciones =>
{
    opciones.Password.RequiredLength = 6; // longitud de la contraseña
    opciones.Password.RequireNonAlphanumeric = false; // para no exigir caracteres especiales como $!%/.
    opciones.Password.RequireUppercase = false; // para no exigir letras mayúsculas
    opciones.User.RequireUniqueEmail = true; // que el correo sea único y que no se repita
})
.AddRoles<IdentityRole>() // añadido, para registrar el gestor de roles en el sistema
.AddEntityFrameworkStores<ApplicationDbContext>(); // indica donde guardar estos datos, que en este caso será en nuestra base de datos.

builder.Services.AddScoped<IRepositorioCancha, RepositorioCancha>();
builder.Services.AddScoped<IRepositorioClientes, RepositorioClientes>();
builder.Services.AddScoped<IRepositorioReservas, RepositorioReservas>();

builder.Services.AddScoped<ServicioCancha>();
builder.Services.AddScoped<ServicioCliente>();
builder.Services.AddScoped<ServicioReserva>();
builder.Services.AddScoped<ServicioAuth>(); // registramos el servicio de autenticación
builder.Services.AddScoped<ServicioToken>(); // registramos el servicio del token

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opciones =>
    {
        opciones.TokenValidationParameters = new() // parametros de validación
        {
            ValidateIssuer = true, // activar validación de emisor
            ValidIssuer = builder.Configuration["Jwt:Issuer"], // definir emisor válido
            ValidateAudience = true, // activar validación de audiencia
            ValidAudience = builder.Configuration["Jwt:Audience"], // definir audiencia válida
            ValidateIssuerSigningKey = true, // verificar que la firma coincida con la clave
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:SecretKey"]!)
            ),
            ClockSkew = TimeSpan.Zero // para que el token expire en el tiempo exacto que se asignó
        };
    });

builder.Services.AddAuthorization(); // registra servicios que permiten manejar permisos, roles, usuarios

var app = builder.Build(); 

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    context.Database.Migrate();
    await InicializadorSeguridad.EjecutarAsync(scope.ServiceProvider, app.Configuration); // añadido para ejecutar el inicializador de seguridad
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseMiddleware<ManejoErrores>();

app.UseHttpsRedirection();

app.UseAuthentication(); // para leer el token

app.UseAuthorization(); // para permitir o no que el usuario acceda a una ruta específica

app.MapControllers(); 

app.Run();
