using BatchService.Data;
using BatchService.Models;
using Microsoft.EntityFrameworkCore;

namespace BatchService.Repositories
{
    public class BatchRepository : IBatchRepository
    {
        private readonly BatchDbContext _context;

        public BatchRepository(BatchDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Batch>> GetAllBatchesAsync()
        {
            return await _context.Batches.ToListAsync();
        }

        public async Task<Batch?> GetBatchByIdAsync(int id)
        {
            return await _context.Batches.FindAsync(id);
        }

        public async Task<Batch> AddBatchAsync(Batch batch)
        {
            _context.Batches.Add(batch);
            await _context.SaveChangesAsync();
            return batch;
        }

        public async Task UpdateBatchAsync(Batch batch)
        {
            _context.Entry(batch).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteBatchAsync(int id)
        {
            var batch = await _context.Batches.FindAsync(id);
            if (batch != null)
            {
                _context.Batches.Remove(batch);
                await _context.SaveChangesAsync();
            }
        }
    }
}
