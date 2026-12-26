using Microsoft.Data.SqlClient;
using System.Data;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

string connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Database connection string is missing.");

app.UseDefaultFiles();
app.UseStaticFiles();

// GET ALL STUDENTS
app.MapGet("/students", async () =>
{
    var students = new List<Student>();

    using var con = new SqlConnection(connectionString);

    await con.OpenAsync();

    string query = "SELECT * FROM Students ORDER BY Id DESC";

    using var cmd = new SqlCommand(query, con);

    using var reader = await cmd.ExecuteReaderAsync();

    while (await reader.ReadAsync())
    {
        students.Add(new Student
        {
            Id = reader.GetInt32(reader.GetOrdinal("Id")),
            Name = reader.GetString(reader.GetOrdinal("Name")),
            Email = reader.GetString(reader.GetOrdinal("Email")),
            Course = reader.GetString(reader.GetOrdinal("Course")),
            Age = reader.GetInt32(reader.GetOrdinal("Age"))
        });
    }

    return Results.Ok(students);
});

// ADD STUDENT
app.MapPost("/students", async (Student student) =>
{
    if (!IsValid(student))
        return Results.BadRequest("Enter valid student details.");

    using var con = new SqlConnection(connectionString);

    await con.OpenAsync();

    string query = @"
        INSERT INTO Students (Name, Email, Course, Age)
        OUTPUT INSERTED.Id
        VALUES (@Name, @Email, @Course, @Age)";

    using var cmd = new SqlCommand(query, con);

    AddStudentParameters(cmd, student);

    student.Id = Convert.ToInt32(await cmd.ExecuteScalarAsync());

    return Results.Created($"/students/{student.Id}", student);
});

// UPDATE STUDENT
app.MapPut("/students/{id:int}", async (int id, Student student) =>
{
    if (!IsValid(student))
        return Results.BadRequest("Enter valid student details.");

    using var con = new SqlConnection(connectionString);

    await con.OpenAsync();

    string query = @"
        UPDATE Students
        SET Name = @Name,
            Email = @Email,
            Course = @Course,
            Age = @Age
        WHERE Id = @Id";

    using var cmd = new SqlCommand(query, con);

    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

    AddStudentParameters(cmd, student);

    int rows = await cmd.ExecuteNonQueryAsync();

    if (rows == 0)
        return Results.NotFound();

    return Results.Ok("Student updated successfully");
});

// DELETE STUDENT
app.MapDelete("/students/{id:int}", async (int id) =>
{
    using var con = new SqlConnection(connectionString);

    await con.OpenAsync();

    string query = "DELETE FROM Students WHERE Id = @Id";

    using var cmd = new SqlCommand(query, con);

    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

    int rows = await cmd.ExecuteNonQueryAsync();

    if (rows == 0)
        return Results.NotFound();

    return Results.Ok("Student deleted successfully");
});

app.Run();

static bool IsValid(Student student)
{
    return !string.IsNullOrWhiteSpace(student.Name)
        && student.Name.Length <= 100
        && !string.IsNullOrWhiteSpace(student.Email)
        && student.Email.Length <= 100
        && System.Net.Mail.MailAddress.TryCreate(
            student.Email, out var email)
        && email.Address == student.Email
        && !string.IsNullOrWhiteSpace(student.Course)
        && student.Course.Length <= 100
        && student.Age >= 1
        && student.Age <= 100;
}

static void AddStudentParameters(SqlCommand cmd, Student student)
{
    cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 100)
        .Value = student.Name.Trim();

    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100)
        .Value = student.Email.Trim();

    cmd.Parameters.Add("@Course", SqlDbType.NVarChar, 100)
        .Value = student.Course.Trim();

    cmd.Parameters.Add("@Age", SqlDbType.Int)
        .Value = student.Age;
}

public class Student
{
    public int Id { get; set; }

    public string Name { get; set; } = "";

    public string Email { get; set; } = "";

    public string Course { get; set; } = "";

    public int Age { get; set; }
}