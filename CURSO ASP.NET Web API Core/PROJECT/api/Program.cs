using api.Data;
using api.Interfaces;
using api.Models;
using api.Repository;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using api.Services;

var builder = WebApplication.CreateBuilder(args);

//CONTROLLERS
builder.Services.AddControllers().
//MANEJO DE REFERENCIAS CIRCULARES
AddNewtonsoftJson(options =>
    options.SerializerSettings.ReferenceLoopHandling = 
    Newtonsoft.Json.ReferenceLoopHandling.Ignore
);

builder.Services.AddEndpointsApiExplorer();



//REGISTRO DE DOCUMENTACIÓN
builder.Services.AddOpenApi();

//DATABASE
builder.Services.AddDbContext<ApplicationDBContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
        )
);

//IDENTITY
builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequiredLength = 12;
    options.Password.RequireNonAlphanumeric = true;

})
    .AddEntityFrameworkStores<ApplicationDBContext>()
    .AddDefaultTokenProviders();

//JWT AUTHENTICATION
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = 
    JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme =
    JwtBearerDefaults.AuthenticationScheme;
    options.DefaultForbidScheme =
    JwtBearerDefaults.AuthenticationScheme;
}
//registra al handler encargado de procesar los tokens JWT que llegan en
//las solicitudes HTTP y validar su autenticidad y validez
).AddJwtBearer(options => {
    options.TokenValidationParameters = new TokenValidationParameters
    {
        //valida el emisor del token
        ValidateIssuer = true,
        //establece el emisor esperado del token, que se obtiene de la configuración de la aplicación
        ValidIssuer = builder.Configuration["JWT:Issuer"],
        //valida la audiencia del token
        ValidateAudience = true,
        //establece la audiencia esperada del token, que se obtiene de la configuración de la aplicación
        ValidAudience = builder.Configuration["JWT:Audience"],
        //valida que el token no este vencido
        ValidateLifetime = true,
        //que se valide la clave utilizada para firmar el token
        ValidateIssuerSigningKey = true,
        //que clave se utilizará para verificar la firma del token, que se obtiene de la configuración de la aplicación y se convierte en una clave simétrica
        IssuerSigningKey = new SymmetricSecurityKey(
            System.Text.Encoding.UTF8.GetBytes(
                builder.Configuration["JWT:SigningKey"]!
                )
            )
    };
});

//AUTHORIZATION
builder.Services.AddAuthorization();

//REPOSITORIES
builder.Services.AddScoped<IStockRepository, StockRepository>();
builder.Services.AddScoped<ICommentRepository, CommentRepository>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IPortfolioRepository, PortfolioRepository>();

//BUILD
var app = builder.Build();

// MIDDLEWARE
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();

