using Microsoft.EntityFrameworkCore;
using WebApiServer.Database;
using WebApiServer.Dtos;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("TEC") ??
    throw new InvalidOperationException("Connection string 'TEC' not found.");

builder.Services.AddDbContext<TecContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Modtager en elev fra klienten og gemmer den i databasen
app.MapPost("/AddStudent", async (StudentD student, TecContext db) =>
    await AddStudent(student, db))
.WithName("AddStudent");

app.Run();

// Opretter eleven og tilknytter eleven til faget – alt gemmes på én gang
static async Task<IResult> AddStudent(StudentD student, TecContext db)
{
    var newStudent = new Student
    {
        FirstName = student.FirstName,
        LastName = student.LastName,
        BirthDate = DateOnly.FromDateTime(student.BirthDate)
    };

    // CourseId er valgfri – kun hvis den er sendt, tilknyttes et fag
    if (student.CourseId.HasValue)
    {
        // Find faget – findes det ikke, gemmes eleven slet ikke
        Course? course = await db.Courses.FindAsync(student.CourseId.Value);
        if (course == null)
        {
            return Results.NotFound($"Faget med Id {student.CourseId} findes ikke");
        }

        // EF Core laver selv INSERT INTO CourseStudent
        newStudent.Courses.Add(course);
    }

    db.Students.Add(newStudent);
    await db.SaveChangesAsync();   // Elev + CourseStudent gemmes samtidig

    return Results.Ok("Student added successfully");
}