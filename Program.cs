using Microsoft.AspNetCore.Identity;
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

builder.Services.AddIdentityCore<IdentityUser>(opciones =>
{
    opciones.Password.RequiredLength = 6;
    opciones.Password.RequireNonAlphanumeric = false;
    opciones.Password.RequireUppercase = false;
    opciones.User.RequireUniqueEmail = true;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddScoped<IRepositorioCancha, RepositorioCancha>();
builder.Services.AddScoped<IRepositorioClientes, RepositorioClientes>();
builder.Services.AddScoped<IRepositorioReservas, RepositorioReservas>();

builder.Services.AddScoped<ServicioCancha>();
builder.Services.AddScoped<ServicioCliente>();
builder.Services.AddScoped<ServicioReserva>();
builder.Services.AddScoped<ServicioAuth>();
builder.Services.AddScoped<ServicioToken>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opciones =>
    {
        opciones.TokenValidationParameters = new()
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:SecretKey"]!)
            ),
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization(); 
 
string[] allowedOrigins = builder.Configuration 
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>() ?? [];

builder.Services.AddCors(opciones =>
{
    opciones.AddPolicy("FrontendPermitido", politica =>
    {
        politica.WithOrigins(allowedOrigins)
            .AllowAnyHeader() 
            .AllowAnyMethod();
    });
});

var app = builder.Build(); 

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    context.Database.Migrate();
    await InicializadorSeguridad.EjecutarAsync(scope.ServiceProvider, app.Configuration); 
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseMiddleware<ManejoErrores>();

app.UseHttpsRedirection();

app.UseCors("FrontendPermitido");

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers(); 

app.Run();
