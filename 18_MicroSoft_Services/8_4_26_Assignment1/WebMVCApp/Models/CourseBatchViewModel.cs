using System.Collections.Generic;

namespace WebMVCApp.Models
{
    public class CourseBatchViewModel
    {
        public List<Course> Courses { get; set; } = new List<Course>();
        public List<Batch> Batches { get; set; } = new List<Batch>();
    }
}
