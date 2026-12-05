using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SchoolManagementApp.Data;
using SchoolManagementApp.Filters;
using SchoolManagementApp.Models;

namespace SchoolManagementApp.Controllers
{
    [SessionAuthorize]
    public class CoursesController : Controller
    {
        private readonly SchoolDbContext _context;
        public CoursesController(SchoolDbContext context) => _context = context;

        public async Task<IActionResult> Index() =>
            View(await _context.Courses.Include(c => c.Department).OrderBy(c => c.CourseID).ToListAsync());

        public async Task<IActionResult> Create()
        {
            ViewBag.DepartmentID = new SelectList(await _context.Departments.ToListAsync(), "DepartmentID", "Name");
            return View(new Course());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Course course)
        {
            if (ModelState.IsValid)
            {
                _context.Add(course);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.DepartmentID = new SelectList(await _context.Departments.ToListAsync(), "DepartmentID", "Name", course.DepartmentID);
            return View(course);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var course = await _context.Courses.FindAsync(id);
            if (course == null) return NotFound();
            ViewBag.DepartmentID = new SelectList(await _context.Departments.ToListAsync(), "DepartmentID", "Name", course.DepartmentID);
            return View(course);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Course course)
        {
            if (id != course.CourseID) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(course);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.DepartmentID = new SelectList(await _context.Departments.ToListAsync(), "DepartmentID", "Name", course.DepartmentID);
            return View(course);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var course = await _context.Courses.Include(c => c.Department).FirstOrDefaultAsync(c => c.CourseID == id);
            return course == null ? NotFound() : View(course);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course != null)
            {
                bool hasEnrollments = await _context.Enrollments.AnyAsync(e => e.CourseID == id);
                if (hasEnrollments)
                {
                    TempData["ErrorMessage"] = "Cannot delete course because it has student enrollments.";
                    return RedirectToAction(nameof(Index));
                }
                _context.Courses.Remove(course);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
