using Microsoft.AspNetCore.Mvc.Rendering;

namespace SchoolManagementApp.Models
{
    public class LoginViewModel
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class ResetPasswordViewModel
    {
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string NewPassword { get; set; } = string.Empty;
    }

    public class CourseViewModel
    {
        public int SelectedCourseID { get; set; }
        public SelectList? Courses { get; set; }
        public string? SelectedCourseTitle { get; set; }
        public List<StudentReportRow> Rows { get; set; } = new();
    }

    public class StudentReportRow
    {
        public int StudentID { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public decimal? Grade { get; set; }
    }
}
