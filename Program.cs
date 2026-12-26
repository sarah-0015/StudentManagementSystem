using Microsoft.Data.SqlClient;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

// Database connection
string connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection")!;

// Serve HTML, CSS and JavaScript files
app.UseDefaultFiles();
app.UseStaticFiles();


// 1. VIEW ALL STUDENTS
app.MapGet("/students", async () =>
{
    List<Student> students = new List<Student>();

    using SqlConnection con = new SqlConnection(connectionString);

    await con.OpenAsync();

    string query = "SELECT * FROM Students";

    using SqlCommand cmd = new SqlCommand(query, con);

    using SqlDataReader reader = await cmd.ExecuteReaderAsync();

    while (await reader.ReadAsync())
    {
        Student s = new Student();

        s.Id = reader.GetInt32(0);
        s.Name = reader.GetString(1);
        s.Email = reader.GetString(2);
        s.Course = reader.GetString(3);
        s.Age = reader.GetInt32(4);

        students.Add(s);
    }

    return Results.Ok(students);
});


// 2. ADD STUDENT
app.MapPost("/students", async (Student student) =>
{
    using SqlConnection con = new SqlConnection(connectionString);

    await con.OpenAsync();

    string query = @"INSERT INTO Students (Name, Email, Course, Age)
                     VALUES (@Name, @Email, @Course, @Age)";

    using SqlCommand cmd = new SqlCommand(query, con);

    cmd.Parameters.AddWithValue("@Name", student.Name);
    cmd.Parameters.AddWithValue("@Email", student.Email);
    cmd.Parameters.AddWithValue("@Course", student.Course);
    cmd.Parameters.AddWithValue("@Age", student.Age);

    await cmd.ExecuteNonQueryAsync();

    return Results.Ok("Student added successfully.");
});


// 3. UPDATE STUDENT
app.MapPut("/students/{id}", async (int id, Student student) =>
{
    using SqlConnection con = new SqlConnection(connectionString);

    await con.OpenAsync();

    string query = @"UPDATE Students
                     SET Name = @Name,
                         Email = @Email,
                         Course = @Course,
                         Age = @Age
                     WHERE Id = @Id";

    using SqlCommand cmd = new SqlCommand(query, con);

    cmd.Parameters.AddWithValue("@Id", id);
    cmd.Parameters.AddWithValue("@Name", student.Name);
    cmd.Parameters.AddWithValue("@Email", student.Email);
    cmd.Parameters.AddWithValue("@Course", student.Course);
    cmd.Parameters.AddWithValue("@Age", student.Age);

    int result = await cmd.ExecuteNonQueryAsync();

    if (result == 0)
        return Results.NotFound("Student not found.");

    return Results.Ok("Student updated successfully.");
});


// 4. DELETE STUDENT
app.MapDelete("/students/{id}", async (int id) =>
{
    using SqlConnection con = new SqlConnection(connectionString);

    await con.OpenAsync();

    string query = "DELETE FROM Students WHERE Id = @Id";

    using SqlCommand cmd = new SqlCommand(query, con);

    cmd.Parameters.AddWithValue("@Id", id);

    int result = await cmd.ExecuteNonQueryAsync();

    if (result == 0)
        return Results.NotFound("Student not found.");

    return Results.Ok("Student deleted successfully.");
});


app.Run();


// STUDENT CLASS
public class Student
{
    public int Id { get; set; }

    public string Name { get; set; } = "";

    public string Email { get; set; } = "";

    public string Course { get; set; } = "";

    public int Age { get; set; }
}