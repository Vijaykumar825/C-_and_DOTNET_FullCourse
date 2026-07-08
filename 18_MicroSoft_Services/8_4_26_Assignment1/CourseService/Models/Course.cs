using System.ComponentModel.DataAnnotations;

namespace CourseService.Models
{
    public class Course
    {
        [Key]
        public int CourseId { get; set; }
        [Required]
        public string CourseName { get; set; } = string.Empty;
        [Required]
        [Range(3, 100, ErrorMessage = "Course duration must be more than 2 weeks")]
        public int Duration { get; set; }
        public string Details { get; set; } = string.Empty;
    }
}
