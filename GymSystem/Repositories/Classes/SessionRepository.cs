using GymSystem.Entites;
using GymSystem.Repositories.Interfaces;

namespace GymSystem.Repositories.Classes
{
    public class SessionRepository : GenericRepository<Session>, ISessionRepository
    {
        public SessionRepository(GymContext dbcontext) : base(dbcontext)
        {
        }
    }
}
