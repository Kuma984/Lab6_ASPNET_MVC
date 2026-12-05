using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolManagementApp.Data;
using SchoolManagementApp.Filters;
using SchoolManagementApp.Models;

namespace SchoolManagementApp.Controllers
{
    [SessionAuthorize]
    public class StudentsController : Controller
    {
        private readonly SchoolDbContext _context;
        public StudentsController(SchoolDbContext context) => _context = context;

        public async Task<IActionResult> Index() =>
            View(await _context.Students.OrderBy(s => s.StudentID).ToListAsync());

        public IActionResult Create() => View(new Student());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Student student)
        {
            if (ModelState.IsValid)
            {
                _context.Add(student);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var student = await _context.Students.FindAsync(id);
            return student == null ? NotFound() : View(student);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Student student)
        {
            if (id != student.StudentID) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(student);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var student = await _context.Students.FindAsync(id);
            return student == null ? NotFound() : View(student);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student != null)
            {
                bool hasEnrollments = await _context.Enrollments.AnyAsync(e => e.StudentID == id);
                if (hasEnrollments)
                {
                    TempData["ErrorMessage"] = "Cannot delete student because they have existing enrollments.";
                    return RedirectToAction(nameof(Index));
                }
                _context.Students.Remove(student);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
