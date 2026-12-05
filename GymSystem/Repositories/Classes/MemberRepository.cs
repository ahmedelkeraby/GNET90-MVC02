using GymSystem.Entites;
using GymSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;


namespace GymSystem.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymContext _dbcontext;

        public MemberRepository(GymContext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public async Task<int> AddAsync(Member member, CancellationToken ct = default)
        {
            _dbcontext.Members.Add(member);
            return await _dbcontext.SaveChangesAsync(ct);

        }

        public async Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbcontext.Members.AnyAsync(predicate, ct);
        }

        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbcontext.Members.AsNoTracking().ToListAsync(ct);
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

        
    }
}