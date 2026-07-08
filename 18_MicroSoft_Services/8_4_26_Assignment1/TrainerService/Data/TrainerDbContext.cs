using TrainerService.Models;
using Microsoft.EntityFrameworkCore;

namespace TrainerService.Data
{
    public class TrainerDbContext : DbContext
    {
        public TrainerDbContext(DbContextOptions<TrainerDbContext> options) : base(options) { }

        public DbSet<Trainer> Trainers { get; set; }
    }
}
