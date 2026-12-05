using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolManagementApp.Data;
using SchoolManagementApp.Filters;
using SchoolManagementApp.Models;

namespace SchoolManagementApp.Controllers
{
    [SessionAuthorize]
    public class DepartmentsController : Controller
    {
        private readonly SchoolDbContext _context;
        public DepartmentsController(SchoolDbContext context) => _context = context;

        public async Task<IActionResult> Index() =>
            View(await _context.Departments.OrderBy(d => d.DepartmentID).ToListAsync());

        public IActionResult Create() => View(new Department());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Department department)
        {
            if (ModelState.IsValid)
            {
                _context.Add(department);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(department);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var dept = await _context.Departments.FindAsync(id);
            return dept == null ? NotFound() : View(dept);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Department department)
        {
            if (id != department.DepartmentID) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(department);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(department);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var dept = await _context.Departments.FindAsync(id);
            return dept == null ? NotFound() : View(dept);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var dept = await _context.Departments.FindAsync(id);
            if (dept != null)
            {
                bool hasCourses = await _context.Courses.AnyAsync(c => c.DepartmentID == id);
                if (hasCourses)
                {
                    TempData["ErrorMessage"] = "Cannot delete department because it has assigned courses.";
                    return RedirectToAction(nameof(Index));
                }
                _context.Departments.Remove(dept);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
