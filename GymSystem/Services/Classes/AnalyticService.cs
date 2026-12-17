using GymSystem.Repositories.Interfaces;
using GymSystem.Services.Interfaces;
using GymSystem.ViewModels;

namespace GymSystem.Services.Classes
{
    public class AnalyticService : IAnalyticService

    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMemberShipRepository _memberShipRepository;
        private readonly IPlanRepository _planRepository;
        private readonly ITrainerRepository _trainerRepository;
        private readonly ISessionRepository _sessionRepository;

        public AnalyticService(IMemberRepository memberRepository,
            IMemberShipRepository memberShipRepository
           ,IPlanRepository planRepository,
            ITrainerRepository trainerRepository
            ,ISessionRepository sessionRepository
            )
        {
            this._memberRepository = memberRepository;
            this._memberShipRepository = memberShipRepository;
            this._planRepository = planRepository;
            this._trainerRepository = trainerRepository;
            this._sessionRepository = sessionRepository;
        }

        public async Task<AnalyticViewModel> GetAnalyticDataAsync(CancellationToken ct = default)
        {
            return new AnalyticViewModel
            {
                TotalMember = await _memberRepository.CountAsync(null,ct),
                TotalTrainer = await _trainerRepository.CountAsync(null,ct),
                ActiveMember = await _memberRepository.CountAsync(M => M.Memberships
                .Any(s => s.StartDate >  DateTime.Now && s.EndDate > DateTime.Now)),
                ActivePlan = await _planRepository.CountAsync(P => P.IsActive == true,ct),
                UpcomingSession = await _sessionRepository.CountAsync(S => S.StartDate > DateTime.Now,ct),
                OngoingSession = await _sessionRepository.CountAsync(S => S.StartDate <= DateTime.Now && S.EndDate > DateTime.Now,ct),
                CompletedSession  = await _sessionRepository.CountAsync(S => S.EndDate <= DateTime.Now, ct),

            };
            
        }
    }
}
