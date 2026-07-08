namespace WebMVCApp.Models
{
    public class Course
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; } = string.Empty;
        [System.ComponentModel.DataAnnotations.Range(3, 100, ErrorMessage = "Course duration must be more than 2 weeks")]
        public int Duration { get; set; }
        public string Details { get; set; } = string.Empty;
    }

    public class Batch
    {
        public int BatchId { get; set; }
        public string BatchName { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public int Capacity { get; set; }
        public int CourseID { get; set; }
    }

    public class Enrollment
    {
        public int EnrollmentId { get; set; }
        public int BatchId { get; set; }
        public int StudentId { get; set; }
        public int Marks { get; set; }
    }

    public class Payment
    {
        public int PaymentId { get; set; }
        public int EnrollmentId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string Status { get; set; } = "Pending";
    }

    public class User
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = "User";
    }

    public class Login
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
