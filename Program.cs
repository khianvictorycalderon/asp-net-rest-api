using DotNetEnv;
var builder = WebApplication.CreateBuilder(args);

// Load the .env file
Env.Load();

// Read allowed origins from .env
var origins = Environment.GetEnvironmentVariable("ALLOWED_ORIGINS")
    ?.Split(",", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
    ?? Array.Empty<string>();

// Add CORS policy
builder.Services.AddCors(options => {
    options.AddPolicy("CorsPolicy", policy => {
        policy.WithOrigins(origins)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();
app.UseCors("CorsPolicy");

// -------------------------------
// Mock in-memory DB
// -------------------------------
var users = new List<User>
{
    new(1, "John", "Doe"),
    new(2, "Jake", "Smith"),
    new(3, "Jane", "Doe"),
    new(4, "Blake", "Anderson"),
    new(5, "Bob", "Reyes")
};

// REST APIs
app.Run();

// For simplicity
public record User(
    int Id,
    string FirstName,
    string LastName
);