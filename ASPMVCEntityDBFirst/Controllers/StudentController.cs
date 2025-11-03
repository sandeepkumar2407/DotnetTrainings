/*
using ASPMVCEntityDBFirst.Models;
using Microsoft.AspNetCore.Mvc;

namespace ASPMVCEntityDBFirst.Controllers
{
    public class StudentController : Controller
    {
        EntityDbContext entity;
        public StudentController(EntityDbContext entity)
        {
            this.entity = entity;
        }
        public IActionResult Index()
        {
            var students = entity.Students.ToList();
            return View(students);
        }
        
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Student st)
        {
            if (ModelState.IsValid)
            {
                entity.Students.Add(st);
                entity.SaveChanges();
            }
            
            return RedirectToAction("Index");
        }
        public IActionResult Edit(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Student? student = entity.Students.SingleOrDefault(s => s.Sid == id);
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }
        [HttpPost]
        public IActionResult Edit(Student st)
        {
            entity.Students.Update(st);
            entity.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult Details(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Student ?student = entity.Students.SingleOrDefault(s=>s.Sid == id);
            if(student == null)
            {
                return NotFound();
            }
            return View(student);
        }

        public IActionResult Delete(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Student? student = entity.Students.SingleOrDefault(s => s.Sid == id);
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }
        [HttpPost,ActionName("Delete")]
        public IActionResult Delete_Post(int id)
        {
            Student? student = entity.Students.Find(id);
            if (ModelState.IsValid)
            {
                entity.Students.Remove(student);
                entity.SaveChanges();
            }
            return RedirectToAction(nameof(Index));   
        }
    }
}

*/

using ASPMVCEntityDBFirst.Models;
using Microsoft.AspNetCore.Mvc;

namespace ASPMVCEntityDBFirst.Controllers
{
    public class StudentController : Controller
    {
        EntityDbContext entity;
        public StudentController(EntityDbContext entity)
        {
            this.entity = entity;
        }
        public IActionResult Index()
        {
            var students = entity.Students.ToList();
            return View(students);
        }

        //[HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Student s)
        {
            if (ModelState.IsValid)
            {
                //entity.Add(s);
                entity.Students.Add(s);
                entity.SaveChanges();
            }
            return RedirectToAction("Index");
        }
        public IActionResult Edit(int? id)
        {
            if (id == null)
                return NotFound();
            Student? student = entity.Students.FirstOrDefault(s => s.Sid == id);
            if (student == null)
                return NotFound();
            return View(student);
        }
        [HttpPost]
        public IActionResult Edit(Student s)
        {
            if (ModelState.IsValid)
            {
                entity.Update(s);
                entity.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Details(int? id)
        {
            if (id == null)
                return NotFound();
            Student? student = entity.Students.FirstOrDefault(s => s.Sid == id);
            if (student == null)
                return NotFound();
            return View(student);
        }
        public IActionResult Delete(int? id)
        {
            if (id == null)
                return NotFound();
            Student? student = entity.Students.FirstOrDefault(s => s.Sid == id);
            if (student == null)
                return NotFound();
            return View(student);
        }
        [HttpPost, ActionName("Delete")]
        public IActionResult Delete_Post(int id)
        {
            Student? student = entity.Students.Find(id);
            entity.Students.Remove(student);
            entity.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
