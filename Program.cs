var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

builder.Services.AddOpenApiDocument();

var app = builder.Build();

app.UseOpenApi(); // serve OpenAPI/Swagger documents
app.UseSwaggerUi(); // serve Swagger UI
app.UseReDoc(); // serve ReDoc UI

app.MapControllers(); // ⭐ ЭТО САМОЕ ГЛАВНОЕ!

app.Run();
