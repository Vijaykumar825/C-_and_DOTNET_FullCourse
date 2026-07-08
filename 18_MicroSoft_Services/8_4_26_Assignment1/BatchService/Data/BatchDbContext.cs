using BatchService.Models;
using Microsoft.EntityFrameworkCore;

namespace BatchService.Data
{
    public class BatchDbContext : DbContext
    {
        public BatchDbContext(DbContextOptions<BatchDbContext> options) : base(options) { }

        public DbSet<Batch> Batches { get; set; }
    }
}
