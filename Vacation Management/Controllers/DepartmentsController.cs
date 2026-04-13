using Microsoft.AspNetCore.Mvc;
using Vacation_Management.Data;
using Vacation_Management.Models;

namespace Vacation_Management.Controllers
{
    public class DepartmentsController : Controller
    {
        private readonly VacationDbContext _context;

        public DepartmentsController(VacationDbContext context)
        {
            _context = context;
        }

        public IActionResult Departments()
        {
            return View(_context.Departments.OrderBy(x => x.Name).ToList());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Department department)
        {
            if (ModelState.IsValid)
            {
                _context.Departments.Add(department);
                _context.SaveChanges();
                return RedirectToAction(nameof(Departments));
            }
            return View(department);
        }

        public IActionResult Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            return View(_context.Departments.FirstOrDefault(x => x.Id == id));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Department department)
        {
            if (ModelState.IsValid)
            {
                _context.Departments.Update(department);
                _context.SaveChanges();
                return RedirectToAction(nameof(Departments));
            }
            return View(department);
        }


        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            return View(_context.Departments.FirstOrDefault(x => x.Id == id));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(Department department)
        {
            if (department != null)
            {
                _context.Departments.Remove(department);
                _context.SaveChanges();
                return RedirectToAction(nameof(Departments));
            }
            return View(department);
        }
    }
}
