using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authentication.OAuth;
using Microsoft.IdentityModel.Tokens;
using StorageSysten.Models.JWT;
using StorageSysten.Repository;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

builder.Services.AddAuthorization();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = JWTOptions.ISSUER,
            ValidateAudience = true,
            ValidAudience = JWTOptions.AUDIENCE,
            ValidateLifetime = true,
            IssuerSigningKey = JWTOptions.GetSymmetricSecurityKey(),
            ValidateIssuerSigningKey = true,
        };
    });

builder.Services.AddOpenApiDocument();

builder.Services.AddSingleton<IRepository, PosgresRepository>();

var app = builder.Build();

app.UseOpenApi(); // serve OpenAPI/Swagger documents
app.UseSwaggerUi(); // serve Swagger UI
app.UseReDoc(); // serve ReDoc UI

app.MapControllers(); 

app.Run();
