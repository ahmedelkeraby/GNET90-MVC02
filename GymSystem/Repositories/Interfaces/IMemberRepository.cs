using GymSystem.Entites;
using System.Linq.Expressions;

namespace GymSystem.Repositories.Interfaces
{
    public interface IMemberRepository : IGenericRepository<Member>
    {
       public Task<Member?> GetMemberWithMemberShipAsync(int id,CancellationToken ct = default);

        public Task<String?> GetPhoto(int id, CancellationToken ct = default);

    }
}
