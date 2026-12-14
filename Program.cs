using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();

// Only fictional records, in a fresh in-memory database for each request.
app.MapGet("/api/search", (string name) =>
{
    using var db = new SqliteConnection("Data Source=:memory:");
    db.Open();
    using var seed = db.CreateCommand();
    seed.CommandText = "CREATE TABLE users (name TEXT); INSERT INTO users VALUES ('Anna'), ('O''Brien'), ('Jan');";
    seed.ExecuteNonQuery();
    using var cmd = db.CreateCommand();
    // LIVE 1: replace the next line with the two lines below.
    cmd.CommandText = $"SELECT name FROM users WHERE name = '{name}'";
    // cmd.CommandText = "SELECT name FROM users WHERE name = $name";
    // cmd.Parameters.AddWithValue("$name", name);
    // Prevent any changes to the demo database during the search.
    using var guard = db.CreateCommand();
    guard.CommandText = "PRAGMA query_only = ON";
    guard.ExecuteNonQuery();
    try
    {
        using var reader = cmd.ExecuteReader();
        var names = new List<string>();
        while (reader.Read()) names.Add(reader.GetString(0));
        return Results.Ok(new { query = cmd.CommandText, names });
    }
    catch (SqliteException)
    {
        return Results.BadRequest(new { query = cmd.CommandText, error = "Niepoprawne zapytanie SQL." });
    }
});

app.MapPost("/api/password", (PasswordInput input) =>
{
    if (string.IsNullOrEmpty(input.Password) || input.Password.Length > 128)
        return Results.BadRequest(new { error = "Podaj od 1 do 128 znaków." });
    var hasher = new PasswordHasher<string>();
    // LIVE 2: replace the next line with the commented line.
    var stored = input.Password;
    // var stored = hasher.HashPassword("demo", input.Password);
    return Results.Ok(new { stored });
});

// Intentionally local educational application, not for deployment.
app.Run("http://127.0.0.1:5080");
record PasswordInput(string Password);
