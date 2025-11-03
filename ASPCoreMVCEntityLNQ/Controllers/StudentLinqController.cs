using ASPCoreMVCEntityLNQ.Models;
using Microsoft.AspNetCore.Mvc;

namespace ASPCoreMVCEntityLNQ.Controllers
{
    public class StudentLinqController : Controller
    {
        EntityDbContext entity;
        public StudentLinqController(EntityDbContext entity)
        {
            this.entity = entity;
        }
        public IActionResult Index()
        {
            var res = from s in entity.Students
                      select s;
            return View(res);
        }

        public IActionResult Details(int id)
        {
            
            Student? stu = (from s in entity.Students
                          where s.Sid == id
                            select s).FirstOrDefault();
            return View(stu);
        }

        public IActionResult Edit(int id)
        {
            Student? stu = (from s in entity.Students
                            where s.Sid == id
                            select s).FirstOrDefault();
            return View(stu);
        }
        [HttpPost]
        public IActionResult Edit(Student student)
        {
            entity.Update(student);
            entity.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Student s)
        {
            entity.Students.Add(s);
            entity.SaveChanges();
            return RedirectToAction(nameof(Index)); 
        }
        public IActionResult Delete(int id)
        {
            Student? stu = (from s in entity.Students
                            where s.Sid == id
                            select s).FirstOrDefault();
            return View(stu);
        }
        [HttpPost, ActionName("Delete")]
        public IActionResult Delete_Stu(int id)
        {
            Student? stu = (from s in entity.Students
                            where s.Sid == id
                            select s).FirstOrDefault();
            entity.Students.Remove(stu);
            entity.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
