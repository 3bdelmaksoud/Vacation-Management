using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Vacation_Management.Data;
using Vacation_Management.Models;

namespace Vacation_Management.Controllers
{
    public class EmployeesController : Controller
    {
        private readonly VacationDbContext _context;

        public EmployeesController(VacationDbContext context)
        {
            _context = context;
        }

        public IActionResult Employees()
        {
            return View(_context.Employees.Include(x => x.Department).OrderBy(x => x.Id).ToList());
        }

        public IActionResult Create()
        {
            ViewBag.departments = _context.Departments.OrderBy(x => x.Id).ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Employee employee)
        {
            if (ModelState.IsValid)
            {
                _context.Employees.Add(employee);
                _context.SaveChanges();
                return RedirectToAction("Employees");
            }
            ViewBag.departments = _context.Departments.OrderBy(x => x.Id).ToList();
            return View(employee);
        }

        public IActionResult Edit(int? id)
        {
            ViewBag.departments = _context.Departments.OrderBy(x => x.Id).ToList();
            return View(_context.Employees.FirstOrDefault(x=>x.Id==id));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Employee employee)
        {
            if (ModelState.IsValid)
            {
                _context.Employees.Update(employee);
                _context.SaveChanges();
                return RedirectToAction("Employees");
            }
            ViewBag.departments = _context.Departments.OrderBy(x => x.Id).ToList();
            return View(employee);
        }

        public IActionResult Delete(int? id)
        {
            //ViewBag.departments = _context.Departments.OrderBy(x => x.Id).ToList();
            return View(_context.Employees.Include(x=>x.Department).FirstOrDefault(x=>x.Id==id));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(Employee employee)
        {
            if (employee!=null)
            {
                _context.Employees.Remove(employee);
                _context.SaveChanges();
                return RedirectToAction("Employees");
            }
            ViewBag.departments = _context.Departments.OrderBy(x => x.Id).ToList();
            return View(employee);
        }




    }
}
