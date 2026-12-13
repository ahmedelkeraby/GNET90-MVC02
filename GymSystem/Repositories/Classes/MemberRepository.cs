using GymSystem.Entites;
using GymSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;


namespace GymSystem.Repositories.Classes
{
    public class MemberRepository : GenericRepository<Member>, IMemberRepository
    {
        private readonly GymContext _dbcontext;

        public MemberRepository(GymContext dbcontext) : base (dbcontext) 
        {
            _dbcontext = dbcontext;
        }

        
        public async Task<Member?> GetMemberWithMemberShipAsync(int id, CancellationToken ct = default)
        {
            return await _dbcontext.Members.AsNoTracking()
                                           .Include(M => M.Memberships
                                           .OrderByDescending(Mb => Mb.StartDate)
                                           .Take(1))
                                           .ThenInclude(Mb => Mb.Plan)
                                           .FirstOrDefaultAsync(M => M.Id == id, ct);
        }

        public async Task<string?> GetPhoto(int id, CancellationToken ct = default)
        {
            return await _dbcontext.Members.AsNoTracking()
                    .Where(M => M.Id == id)
                    .Select(M => M.Photo).FirstOrDefaultAsync(ct);
        }
    }
}