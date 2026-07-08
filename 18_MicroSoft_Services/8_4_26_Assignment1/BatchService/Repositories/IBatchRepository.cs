using BatchService.Models;

namespace BatchService.Repositories
{
    public interface IBatchRepository
    {
        Task<IEnumerable<Batch>> GetAllBatchesAsync();
        Task<Batch?> GetBatchByIdAsync(int id);
        Task<Batch> AddBatchAsync(Batch batch);
        Task UpdateBatchAsync(Batch batch);
        Task DeleteBatchAsync(int id);
    }
}
