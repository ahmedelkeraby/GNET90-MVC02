using AutoMapper;
using GymSystem.Entites;
using GymSystem.Repositories.Interfaces;
using GymSystem.Services.Interfaces;
using GymSystem.ViewModels.SessionView;

namespace GymSystem.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly IGenericRepository<Session> _sessionRepository;
        private readonly IGenericRepository<Trainer> _trainerRepository;
        private readonly IMapper _mapper;

        public SessionService(
            IGenericRepository<Session> sessionRepository,
            IGenericRepository<Trainer> trainerRepository,
            IMapper mapper)
        {
            _sessionRepository = sessionRepository;
            _trainerRepository = trainerRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default)
        {
            var sessions = await _sessionRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<SessionViewModel>>(sessions);
        }

        public async Task<SessionViewModel?> GetSessionDetailsAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.FirstOrDefaultAsync(s => s.Id == id, false, ct);
            if (session is null)
                return null;

            return _mapper.Map<SessionViewModel>(session);
        }

        public async Task<bool> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default)
        {
            if (model.EndDate < model.StartDate)
                return false;

            var trainerExists = await _trainerRepository.AnyAsync(t => t.Id == model.TrainerId, ct);
            if (!trainerExists)
                return false;

            var session = _mapper.Map<Session>(model);

            return await _sessionRepository.AddAsync(session, ct) > 0;
        }

        public async Task<EditSessionViewModel?> GetSessionForEditAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.FirstOrDefaultAsync(s => s.Id == id, false, ct);
            if (session is null)
                return null;

            return _mapper.Map<EditSessionViewModel>(session);
        }

        public async Task<bool> UpdateSessionAsync(int id, EditSessionViewModel model, CancellationToken ct = default)
        {
            if (model.EndDate < model.StartDate)
                return false;

            var session = await _sessionRepository.FirstOrDefaultAsync(s => s.Id == id, true, ct);
            if (session is null)
                return false;

            var trainerExists = await _trainerRepository.AnyAsync(t => t.Id == model.TrainerId, ct);
            if (!trainerExists)
                return false;

            _mapper.Map(model, session);

            return await _sessionRepository.UpdateAsync(session, ct) > 0;
        }

        public async Task<bool> DeleteSessionAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.FirstOrDefaultAsync(s => s.Id == id, true, ct);
            if (session is null)
                return false;

            return await _sessionRepository.DeleteAsync(session, ct) > 0;
        }

        public async Task<IEnumerable<TrainerOptionViewModel>> GetTrainerOptionsAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<TrainerOptionViewModel>>(trainers);
        }
    }
}
