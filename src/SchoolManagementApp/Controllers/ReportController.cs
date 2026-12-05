using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SchoolManagementApp.Data;
using SchoolManagementApp.Filters;
using SchoolManagementApp.Models;

namespace SchoolManagementApp.Controllers
{
    [SessionAuthorize]
    public class ReportController : Controller
    {
        private readonly SchoolDbContext _context;

        public ReportController(SchoolDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var model = new CourseViewModel
            {
                Courses = new SelectList(await _context.Courses.OrderBy(c => c.Title).ToListAsync(), "CourseID", "Title")
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Generate(int selectedCourseID, string action)
        {
            var course = await _context.Courses
                .Include(c => c.Department)
                .FirstOrDefaultAsync(c => c.CourseID == selectedCourseID);

            if (course == null)
            {
                return RedirectToAction(nameof(Index));
            }

            var rows = await _context.Enrollments
                .Where(e => e.CourseID == selectedCourseID && e.Student != null)
                .Select(e => new StudentReportRow
                {
                    StudentID = e.Student!.StudentID,
                    FirstName = e.Student.FirstName,
                    LastName = e.Student.LastName,
                    Grade = e.Grade
                })
                .OrderBy(r => r.StudentID)
                .ToListAsync();

            if (string.Equals(action, "preview", StringComparison.OrdinalIgnoreCase))
            {
                var vm = new CourseViewModel
                {
                    SelectedCourseID = selectedCourseID,
                    SelectedCourseTitle = course.Title,
                    Courses = new SelectList(await _context.Courses.OrderBy(c => c.Title).ToListAsync(), "CourseID", "Title", selectedCourseID),
                    Rows = rows
                };
                return View("Preview", vm);
            }

            var pdfBytes = BuildPdfReport(course.Title, course.Department?.Name ?? "N/A", rows);
            return File(pdfBytes, "application/pdf", $"StudentReport_Course_{selectedCourseID}.pdf");
        }

        private static byte[] BuildPdfReport(string courseTitle, string departmentName, List<StudentReportRow> rows)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(11));

                    page.Header().Column(col =>
                    {
                        col.Item().Text("SCHOOL MANAGEMENT SYSTEM - STUDENT ENROLLMENT REPORT")
                            .FontSize(15).Bold().FontColor(Colors.Blue.Darken3);
                        col.Item().Text($"Course: {courseTitle}   |   Department: {departmentName}")
                            .FontSize(11).FontColor(Colors.Grey.Darken2);
                        col.Item().Text($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm}")
                            .FontSize(9).FontColor(Colors.Grey.Medium);
                        col.Item().PaddingTop(6).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
                    });

                    page.Content().PaddingVertical(12).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(80);
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                            columns.ConstantColumn(80);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Background(Colors.Blue.Darken3).Padding(6).Text("Student ID").FontColor(Colors.White).Bold();
                            header.Cell().Background(Colors.Blue.Darken3).Padding(6).Text("First Name").FontColor(Colors.White).Bold();
                            header.Cell().Background(Colors.Blue.Darken3).Padding(6).Text("Last Name").FontColor(Colors.White).Bold();
                            header.Cell().Background(Colors.Blue.Darken3).Padding(6).Text("Grade").FontColor(Colors.White).Bold();
                        });

                        if (rows.Count == 0)
                        {
                            table.Cell().ColumnSpan(4).Padding(10).AlignCenter()
                                .Text("No students enrolled in this course.").Italic();
                        }
                        else
                        {
                            foreach (var row in rows)
                            {
                                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(6).Text(row.StudentID.ToString());
                                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(6).Text(row.FirstName);
                                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(6).Text(row.LastName);
                                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(6).Text(row.Grade?.ToString("0.00") ?? "N/A");
                            }
                        }
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Page ");
                        x.CurrentPageNumber();
                        x.Span(" of ");
                        x.TotalPages();
                    });
                });
            }).GeneratePdf();
        }
    }
}
