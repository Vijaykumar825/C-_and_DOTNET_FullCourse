using System.ComponentModel.DataAnnotations;

namespace EnrollmentService.Models
{
    public class Enrollment
    {
        [Key]
        public int EnrollmentId { get; set; }
        public int BatchId { get; set; }
        public int StudentId { get; set; }
        public int Marks { get; set; }
    }
}
