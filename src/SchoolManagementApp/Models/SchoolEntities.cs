using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolManagementApp.Models
{
    [Table("Departments")]
    public class Department
    {
        [Key]
        public int DepartmentID { get; set; }

        [Required, StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required, Column(TypeName = "decimal(18,2)")]
        [DataType(DataType.Currency)]
        public decimal Budget { get; set; }

        [Required, DataType(DataType.Date)]
        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; } = DateTime.Today;

        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }

    [Table("Instructors")]
    public class Instructor
    {
        [Key]
        public int InstructorID { get; set; }

        [Required, StringLength(50), Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Required, StringLength(50), Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        [Required, DataType(DataType.Date), Display(Name = "Hire Date")]
        public DateTime HireDate { get; set; } = DateTime.Today;
    }

    [Table("Courses")]
    public class Course
    {
        [Key]
        public int CourseID { get; set; }

        [Required, StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required, Range(1, 10)]
        public int Credits { get; set; }

        [Display(Name = "Department")]
        public int? DepartmentID { get; set; }

        [ForeignKey(nameof(DepartmentID))]
        public Department? Department { get; set; }

        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }

    [Table("Students")]
    public class Student
    {
        [Key]
        public int StudentID { get; set; }

        [Required, StringLength(50), Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Required, StringLength(50), Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        [Required, DataType(DataType.Date), Display(Name = "Enrollment Date")]
        public DateTime EnrollmentDate { get; set; } = DateTime.Today;

        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }

    [Table("Enrollments")]
    public class Enrollment
    {
        [Key]
        public int EnrollmentID { get; set; }

        [Display(Name = "Course")]
        public int? CourseID { get; set; }

        [Display(Name = "Student")]
        public int? StudentID { get; set; }

        [Column(TypeName = "decimal(3,2)")]
        [Range(0.0, 4.0)]
        public decimal? Grade { get; set; }

        [ForeignKey(nameof(CourseID))]
        public Course? Course { get; set; }

        [ForeignKey(nameof(StudentID))]
        public Student? Student { get; set; }
    }

    [Table("tblUser")]
    public class UserAccount
    {
        [Key]
        public int UserID { get; set; }

        [Required, StringLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Password { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [StringLength(100)]
        public string? FullName { get; set; }
    }
}
