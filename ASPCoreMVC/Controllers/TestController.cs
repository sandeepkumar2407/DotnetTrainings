using ASPCoreMVC.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections;

namespace ASPCoreMVC.Controllers
{
    public class TestController : Controller
    {
        //public String Index(string id)
        //{
        //    return $"Hi {id}, This is Test Controller,Index Action";
        //}
        //public String Demo()
        //{
        //    return "Demo";
        //}

        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Demo()
        {
            ViewData["Com"] = "KPMG";
            ViewBag.day = "Teachers Day and Onam";
            ArrayList nums = new ArrayList();
            nums = [10, 12, 12, 213, 412423, 1432];
            ViewBag.numsList = nums;
            return View();
        }
        public IActionResult Details()
        {
            Emp emp = new Emp()
            {
                Id = 100,
                Name = "ABCD",
                Salary = 50000
            };
            Emp emp2 = new Emp()
            {
                Id = 101,
                Name = "BCDE",
                Salary = 10000
            };
            Emp emp3 = new Emp()
            {
                Id = 105,
                Name = "GNFK",
                Salary = 10102
            };
            Emp emp4 = new Emp()
            {
                Id = 107,
                Name = "OPOA",
                Salary = 12345
            };
            ArrayList arrayList = new ArrayList();
            arrayList.Add(emp);
            arrayList.Add(emp2);
            arrayList.Add(emp3);
            arrayList.Add(emp4);
            return View(arrayList);
        }
    }
}
