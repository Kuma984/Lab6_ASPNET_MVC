using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SchoolManagementApp.Data;
using SchoolManagementApp.Filters;
using SchoolManagementApp.Models;

namespace SchoolManagementApp.Controllers
{
    [SessionAuthorize]
    public class EnrollmentsController : Controller
    {
        private readonly SchoolDbContext _context;
        public EnrollmentsController(SchoolDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var list = await _context.Enrollments
                .Include(e => e.Course)
                .Include(e => e.Student)
                .OrderBy(e => e.EnrollmentID)
                .ToListAsync();
            return View(list);
        }

        public async Task<IActionResult> Create()
        {
            await PopulateDropdowns();
            return View(new Enrollment());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Enrollment enrollment)
        {
            if (ModelState.IsValid)
            {
                _context.Add(enrollment);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            await PopulateDropdowns(enrollment.CourseID, enrollment.StudentID);
            return View(enrollment);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var enrollment = await _context.Enrollments.FindAsync(id);
            if (enrollment == null) return NotFound();
            await PopulateDropdowns(enrollment.CourseID, enrollment.StudentID);
            return View(enrollment);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Enrollment enrollment)
        {
            if (id != enrollment.EnrollmentID) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(enrollment);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            await PopulateDropdowns(enrollment.CourseID, enrollment.StudentID);
            return View(enrollment);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var enrollment = await _context.Enrollments
                .Include(e => e.Course)
                .Include(e => e.Student)
                .FirstOrDefaultAsync(e => e.EnrollmentID == id);
            return enrollment == null ? NotFound() : View(enrollment);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var enrollment = await _context.Enrollments.FindAsync(id);
            if (enrollment != null)
            {
                _context.Enrollments.Remove(enrollment);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateDropdowns(int? selectedCourse = null, int? selectedStudent = null)
        {
            ViewBag.CourseID = new SelectList(await _context.Courses.ToListAsync(), "CourseID", "Title", selectedCourse);
            var students = await _context.Students
                .Select(s => new { s.StudentID, FullName = s.FirstName + " " + s.LastName })
                .ToListAsync();
            ViewBag.StudentID = new SelectList(students, "StudentID", "FullName", selectedStudent);
        }
    }
}
