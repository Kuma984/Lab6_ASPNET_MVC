using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolManagementApp.Data;
using SchoolManagementApp.Filters;
using SchoolManagementApp.Models;
using System.Diagnostics;

namespace SchoolManagementApp.Controllers
{
    [SessionAuthorize]
    public class HomeController : Controller
    {
        private readonly SchoolDbContext _context;

        public HomeController(SchoolDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.DepartmentsCount = await _context.Departments.CountAsync();
            ViewBag.InstructorsCount = await _context.Instructors.CountAsync();
            ViewBag.CoursesCount = await _context.Courses.CountAsync();
            ViewBag.StudentsCount = await _context.Students.CountAsync();
            ViewBag.EnrollmentsCount = await _context.Enrollments.CountAsync();
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
