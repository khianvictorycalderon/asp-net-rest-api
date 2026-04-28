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

// Get all users
app.MapGet("/api/user", () =>
{
   return Results.Ok(users);
});

// Get user by id
app.MapGet("/api/user/{id}", (int id) =>
{
   var user = users.FirstOrDefault(u => u.Id == id);

   return user is null
        ? Results.NotFound()
        : Results.Ok(user);
});

// Create user
app.MapPost("/api/user", (User newUser) =>
{
   var user = new User(
    users.Count == 0 ? 1 : users.Max(u => u.Id) + 1,
    newUser.FirstName,
    newUser.LastName
   );

   users.Add(user);
   return Results.Created($"/api/user/{user.Id}", user);
});

// Update
app.MapPatch("/api/user/{id}", (int id, User updatedUser) =>
{
   var index = users.FindIndex(u => u.Id == id) ;

   if (index <= -1)
        return Results.NotFound();

    var existing = users[index];
    var updated = existing with
    {
        FirstName = updatedUser.FirstName,
        LastName = updatedUser.LastName
    };

    users[index] = updated;
    return Results.Ok(updated);
});

// Delete user
app.MapDelete("/api/user{id}", (int id) =>
{
    var user = users.FirstOrDefault(u => u.Id == id);
    if (user is null)
        return Results.NotFound();

    users.Remove(user);

    return Results.NoContent();
});

app.Run();

// For simplicity
public record User(
    int Id,
    string FirstName,
    string LastName
);