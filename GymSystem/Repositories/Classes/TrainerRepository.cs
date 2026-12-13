using GymSystem.Entites;
using GymSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymSystem.Repositories.Classes
{
    public class TrainerRepository : GenericRepository<Trainer>, ITrainerRepository
    {
        private readonly GymContext _dbcontext;

        public TrainerRepository(GymContext dbcontext) : base(dbcontext)
        {
            _dbcontext = dbcontext;
        }


        public async Task<Trainer?> GetTrainerDetailsAsync(int id, CancellationToken ct = default)
        {
            return await _dbcontext.Trainers.AsNoTracking().Include(t => t.Sessions)
                                           .FirstOrDefaultAsync(t => t.Id == id, ct);
        }
    }
}
