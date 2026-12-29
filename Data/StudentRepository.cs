using Microsoft.Data.SqlClient;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Data
{
    public class StudentRepository
    {
        private readonly string connectionString;

        public StudentRepository(IConfiguration configuration)
        {
            connectionString =
                configuration.GetConnectionString("DefaultConnection")!;
        }

        // Get all students
        public List<Student> GetAllStudents()
        {
            List<Student> students = new List<Student>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Students ORDER BY ID ASC";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Student student = new Student();

                    student.ID = Convert.ToInt32(reader["ID"]);
                    student.Name = reader["Name"].ToString()!;
                    student.Email = reader["Email"].ToString()!;
                    student.Course = reader["Course"].ToString()!;
                    student.Age = Convert.ToInt32(reader["Age"]);

                    students.Add(student);
                }
            }

            return students;
        }

        // Get one student for Edit or Delete
        public Student? GetStudentById(int id)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Students WHERE ID=@ID";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@ID", id);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    Student student = new Student();

                    student.ID = Convert.ToInt32(reader["ID"]);
                    student.Name = reader["Name"].ToString()!;
                    student.Email = reader["Email"].ToString()!;
                    student.Course = reader["Course"].ToString()!;
                    student.Age = Convert.ToInt32(reader["Age"]);

                    return student;
                }
            }

            return null;
        }

        // Add student
        public void AddStudent(Student student)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO Students
                    (ID, Name, Email, Course, Age)
                    VALUES (@ID, @Name, @Email, @Course, @Age)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@ID", student.ID);
                cmd.Parameters.AddWithValue("@Name", student.Name);
                cmd.Parameters.AddWithValue("@Email", student.Email);
                cmd.Parameters.AddWithValue("@Course", student.Course);
                cmd.Parameters.AddWithValue("@Age", student.Age);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Update student
        public void UpdateStudent(Student student)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"UPDATE Students
                    SET Name=@Name,
                        Email=@Email,
                        Course=@Course,
                        Age=@Age
                    WHERE ID=@ID";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@ID", student.ID);
                cmd.Parameters.AddWithValue("@Name", student.Name);
                cmd.Parameters.AddWithValue("@Email", student.Email);
                cmd.Parameters.AddWithValue("@Course", student.Course);
                cmd.Parameters.AddWithValue("@Age", student.Age);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Delete student
        public void DeleteStudent(int id)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Students WHERE ID=@ID";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@ID", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}