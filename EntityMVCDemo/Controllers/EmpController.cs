using EntityMVCDemo.Models;
using Microsoft.AspNetCore.Mvc;

namespace EntityMVCDemo.Controllers
{
    public class EmpController : Controller
    {
        EmployeeDetailsContext entity = new EmployeeDetailsContext();
        public EmpController(EmployeeDetailsContext entity)
        {
            this.entity = entity;
        }
        public IActionResult Index()
        {
            var employees = entity.Employees.ToList();
            return View(employees);
        }

        public IActionResult Details(int id)
        {
            if (id == null)
            {
                return NotFound();
            }
            Employee? emp = entity.Employees.FirstOrDefault(emp => emp.EmpId == id);
            if (emp == null)
            {
                return NotFound();
            }
            return View(emp);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Employee emp)
        {
            if(ModelState.IsValid)
            {
                entity.Employees.Add(emp);
                entity.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            if (id == null)
            {
                return NotFound();
            }
            Employee? emp = entity.Employees.FirstOrDefault(emp => emp.EmpId == id);
            if (emp == null)
            {
                return NotFound();
            }
            return View(emp);
        }
        [HttpPost]
        public IActionResult Edit(Employee emp)
        {
            entity.Employees.Update(emp);
            entity.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            if (id == null)
            {
                return NotFound();
            }
            Employee? emp = entity.Employees.FirstOrDefault(emp => emp.EmpId == id);
            if (emp == null)
            {
                return NotFound();
            }
            return View(emp);
        }

        [HttpPost,ActionName("Delete")]

        public IActionResult Delete_Emp(int id)
        {
            Employee emp = entity.Employees.Find(id);
            if (ModelState.IsValid)
            {
                entity.Employees.Remove(emp);
                entity.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
