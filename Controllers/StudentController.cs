using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Controllers
{
    public class StudentController : Controller
    {
        private readonly StudentRepository repository;

        public StudentController(StudentRepository repository)
        {
            this.repository = repository;
        }

        // Display all students
        public IActionResult Index()
        {
            var students = repository.GetAllStudents();
            return View(students);
        }

        // Display Add Student form
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Save new student
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Student student)
        {
            if (!ModelState.IsValid)
            {
                return View(student);
            }

            if (repository.GetStudentById(student.ID) != null)
            {
                ModelState.AddModelError("ID", "This Student ID already exists.");
                return View(student);
            }

            try
            {
                repository.AddStudent(student);
                return RedirectToAction("Index");
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                ModelState.AddModelError("ID", "This Student ID already exists.");
                return View(student);
            }
        }

        // Display Edit form
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var student = repository.GetStudentById(id);

            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        // Save edited student
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Student student)
        {
            if (id != student.ID)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(student);
            }

            if (repository.GetStudentById(id) == null)
            {
                return NotFound();
            }

            repository.UpdateStudent(student);

            return RedirectToAction("Index");
        }

        // Display Delete confirmation
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var student = repository.GetStudentById(id);

            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        // Delete student
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            repository.DeleteStudent(id);

            return RedirectToAction("Index");
        }
    }
}