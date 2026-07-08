using System.ComponentModel.DataAnnotations;

namespace TrainerService.Models
{
    public class Trainer
    {
        [Key]
        public int TrainerId { get; set; }
        [Required]
        public string TrainerName { get; set; } = string.Empty;
        public int Exp { get; set; }
        public string Qualification { get; set; } = string.Empty;
        public DateTime Dateofjoining { get; set; }
        public string Batch { get; set; } = string.Empty;
    }
}
