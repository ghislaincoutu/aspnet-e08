using aspnet08.Data;
using Microsoft.EntityFrameworkCore;
 
var builder = WebApplication.CreateBuilder(args);
 
// Lecture de la chaîne de connexion
var raw = builder.Configuration
    .GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Missing DefaultConnection in appsettings.json"
    );

// Lecture des variables d'environnement
var database = Environment.GetEnvironmentVariable("database31")
    ?? throw new InvalidOperationException(
        "Missing environment variable: database31"
    );

var user = Environment.GetEnvironmentVariable("user31")
    ?? throw new InvalidOperationException(
        "Missing environment variable: user31"
    );

var password = Environment.GetEnvironmentVariable("password31")
    ?? throw new InvalidOperationException(
        "Missing environment variable: password31"
    );

// Construction de la chaîne de connexion
var connectionString = raw
    .Replace("{database31}", database)
    .Replace("{user31}", user)
    .Replace("{password31}", password);

// Configuration Entity Framework Core 10
// Fournisseur officiel Oracle MySQL
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySQL(connectionString)
);

// Configuration des contrôleurs
builder.Services.AddControllers();

// Configuration OpenAPI
builder.Services.AddOpenApi();

var app = builder.Build();

// OpenAPI uniquement en développement
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Routage des contrôleurs
app.MapControllers();

app.Run();