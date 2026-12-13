using GymSystem.Entites;

namespace GymSystem.Repositories.Interfaces
{
    public interface ITrainerRepository : IGenericRepository<Trainer>
    {
        public Task<Trainer?> GetTrainerDetailsAsync(int id, CancellationToken ct = default);
    }
}
