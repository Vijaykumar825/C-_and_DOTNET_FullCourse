using TrainerService.Models;

namespace TrainerService.Repositories
{
    public interface ITrainerRepository
    {
        Task<IEnumerable<Trainer>> GetAllTrainersAsync();
        Task<Trainer?> GetTrainerByIdAsync(int id);
        Task<Trainer> AddTrainerAsync(Trainer trainer);
        Task UpdateTrainerAsync(Trainer trainer);
        Task DeleteTrainerAsync(int id);
    }
}
