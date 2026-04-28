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



// REST APIs
app.Run();