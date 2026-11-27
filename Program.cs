using WebApplicationTestSQL;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDb>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("Default")
    )
);

builder.Services.AddCors(options =>
{
    options.AddPolicy("WasmClient", policy =>
        policy.WithOrigins("http://localhost:5238")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

builder.Services.AddOpenApi();

var connectionString =
    builder.Configuration.GetConnectionString("Default");

var sqlBuilder =
    new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(connectionString);

Console.WriteLine($"Server: {sqlBuilder.DataSource}");
Console.WriteLine($"Database: {sqlBuilder.InitialCatalog}");
Console.WriteLine($"Username: {sqlBuilder.UserID}");
Console.WriteLine($"Password supplied: {!string.IsNullOrEmpty(sqlBuilder.Password)}");

try
{
    using var connection = new SqlConnection(connectionString);

    await connection.OpenAsync();

    Console.WriteLine("SQL CONNECTION SUCCESSFUL!");
}
catch (Exception ex)
{
    Console.WriteLine("SQL CONNECTION FAILED!");
    Console.WriteLine(ex.Message);
}

var app = builder.Build();

app.UseCors("WasmClient");

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Get all conversation titles
app.MapGet("/api/conversations", async (AppDb db) =>
    await db.Conversations.AsNoTracking().ToListAsync());

// Get all questions
app.MapGet("/api/questions", async (AppDb db) =>
    await db.Questions.AsNoTracking().ToListAsync());

// Get a conversation and its questions
app.MapGet("/api/conversations/{id:int}", async (int id, AppDb db) =>
    await db.Conversations
        .AsNoTracking()
        .Include(c => c.Questions)
        .FirstOrDefaultAsync(c => c.ConversationId == id));

app.Run();