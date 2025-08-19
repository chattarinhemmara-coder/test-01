using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddDbContext<AppDb>(opt =>
    opt.UseSqlite("Data Source=app.db"));
builder.Services.AddCors(opt =>
{
    opt.AddPolicy("allowFrontend", p =>
        p.WithOrigins("http://localhost:4200")
         .AllowAnyHeader()
         .AllowAnyMethod());
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Apply DB create/seed
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDb>();
    db.Database.EnsureCreated();
}

app.UseCors("allowFrontend");
app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/", () => Results.Redirect("/swagger"));

app.MapGet("/api/people", async (AppDb db) =>
{
    var list = await db.People
        .OrderBy(p => p.Id)
        .ToListAsync();
    return Results.Ok(list);
});

app.MapGet("/api/people/{id:int}", async (int id, AppDb db) =>
{
    var person = await db.People.FindAsync(id);
    return person is null ? Results.NotFound() : Results.Ok(person);
});

app.MapPost("/api/people", async (PersonDto dto, AppDb db) =>
{
    if (string.IsNullOrWhiteSpace(dto.FirstName) ||
        string.IsNullOrWhiteSpace(dto.LastName) ||
        string.IsNullOrWhiteSpace(dto.BirthDate) ||
        string.IsNullOrWhiteSpace(dto.Address))
    {
        return Results.BadRequest(new { error = "Missing required fields" });
    }

    // Primitive YYYY-MM-DD check
    if (!System.Text.RegularExpressions.Regex.IsMatch(dto.BirthDate, @"^\d{4}-\d{2}-\d{2}$"))
    {
        return Results.BadRequest(new { error = "birthDate must be YYYY-MM-DD" });
    }

    var person = new Person
    {
        FirstName = dto.FirstName.Trim(),
        LastName = dto.LastName.Trim(),
        BirthDate = dto.BirthDate.Trim(),
        Address = dto.Address.Trim(),
        CreatedAt = DateTime.UtcNow
    };
    db.People.Add(person);
    await db.SaveChangesAsync();
    return Results.Created($"/api/people/{person.Id}", person);
});

app.Run();

// Models & DbContext
public class Person
{
    public int Id { get; set; }
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public string BirthDate { get; set; } = default!; // ISO YYYY-MM-DD
    public string Address { get; set; } = default!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public record PersonDto(string FirstName, string LastName, string BirthDate, string Address);

public class AppDb : DbContext
{
    public AppDb(DbContextOptions<AppDb> options) : base(options) { }
    public DbSet<Person> People => Set<Person>();
}