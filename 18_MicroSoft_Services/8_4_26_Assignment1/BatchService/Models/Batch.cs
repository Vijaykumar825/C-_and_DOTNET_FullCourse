using System.ComponentModel.DataAnnotations;

namespace BatchService.Models
{
    public class Batch
    {
        [Key]
        public int BatchId { get; set; }
        [Required]
        public string BatchName { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public int Capacity { get; set; }
        public int CourseID { get; set; }
    }
}
