using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class StudentController : Controller
    {
        readonly AppDB db;

        public StudentController(AppDB db)
        {
            this.db = db;
        }

        [HttpGet]
        public IActionResult AddStudent()
        {
            return View();

        }

        [HttpPost]
        public IActionResult AddStudent(Student student)
        {
            if (!ModelState.IsValid)
            {
                return View(student); // Повертаємо форму з помилками
            }

            db.Students.Add(student);
            db.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult SearchByName(string name)
        {
            var searchName = db.Students.FirstOrDefault(st_tmp => st_tmp.FullName.Equals(name));

            return View(searchName);
        }

        [HttpGet]
        public IActionResult SearchByAge(int age)
        {
            var searchAge = db.Students.FirstOrDefault(st_tmp => st_tmp.Age.Equals(age));

            return View(searchAge);
        }

        [HttpGet]
        public IActionResult SearchById(int id)
        {
            var searchId = db.Students.FirstOrDefault(st_tmp => st_tmp.Id.Equals(id));

            return View(searchId);
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
