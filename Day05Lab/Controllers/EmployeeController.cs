using Day05Lab.Models;
using Microsoft.AspNetCore.Mvc;

namespace Day05Lab.Controllers
{
    public class EmployeeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Employee()
        {
            Employee a = new Employee("1", 231230897, 5000000, "Vu Viet Tan", "Nam", "vvt@gmail.com", "online");
            

            return View(a);
        }
        public IActionResult ListEmployee()
        {
            List<Employee> a = new List<Employee>()
            {
                new Employee("1", 231230897, 5000000,"Vu Viet Tan", "Nam","vvt@gmail.com", "online"),
                new Employee("2", 231230567, 5000000,"Le Xuan Khanh", "Nam","lxk@gmail.com", "online"),
                new Employee("3", 231230997, 5000000,"Nguyen Cong Hau", "Nam","nch@gmail.com", "online")


            };

            return View(a);
        }
    }
}
