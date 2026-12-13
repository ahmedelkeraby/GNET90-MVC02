using AutoMapper;
using GymSystem.Entites;
using GymSystem.Repositories.Interfaces;
using GymSystem.Services.Interfaces;
using GymSystem.ViewModels.TrainerView;

namespace GymSystem.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository _trainerRepo;
        private readonly IMapper _autoMapper;

        public TrainerService(ITrainerRepository trainerRepository,
                    IMapper autoMapper
            )
        {
            _trainerRepo = trainerRepository;
            _autoMapper = autoMapper;
        }
        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainerAsync(CancellationToken ct = default)
        {
            var trainer = await _trainerRepo.GetAllAsync(ct);
            return _autoMapper.Map<IEnumerable<TrainerViewModel>>(trainer);

        }

        public async Task<TrainerDetailsViewModel> GetTrainerDetails(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepo.GetTrainerDetailsAsync(id, ct);
            return _autoMapper.Map<TrainerDetailsViewModel>(trainer);
        }

        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            var isPhoneExist = await _trainerRepo.AnyAsync(M => M.Phone == model.Phone, ct);
            if (isPhoneExist)
                return false;
            var isEmailExist = await _trainerRepo.AnyAsync(M => M.Email == model.Email, ct);
            if (isEmailExist)
                return false;
            var trainer = _autoMapper.Map<Trainer>(model);

            var result = await _trainerRepo.AddAsync(trainer, ct);
            return result > 0;
        }

        public async Task<EditTrainerViewModel> GetTrainerForEditAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepo.FirstOrDefaultAsync(T => T.Id == id, false, ct);
               
            return _autoMapper.Map<EditTrainerViewModel>(trainer);
        }

        public async Task<bool> UpdateTrainerAsync(int id , EditTrainerViewModel model, CancellationToken ct = default)
        {
            var Trainer = await _trainerRepo.FirstOrDefaultAsync(T => T.Id == id, false, ct);
            if(Trainer is null)
                return false;
           var isPhoneExist = await _trainerRepo.AnyAsync(M => M.Phone == model.Phone && M.Id != id, ct);
            if (isPhoneExist)
                return false;
            var isEmailExist = await _trainerRepo.AnyAsync(M => M.Email == model.Email && M.Id != id, ct);
            if (isEmailExist)
                return false;
            _autoMapper.Map(model, Trainer);
            var result = await _trainerRepo.UpdateAsync(Trainer, ct);
            return result > 0;

        }

        public async Task<bool> DeleteTrainerAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepo.FirstOrDefaultAsync(T => T.Id == id,true,ct);
            if(trainer is null)
                return false;
            var hasActiveSessions = await _trainerRepo.AnyAsync(T => T.Id == id && T.Sessions.Any(S => S.EndDate > DateTime.Now), ct);
            if (hasActiveSessions)
                return false;
            return await _trainerRepo.DeleteAsync(trainer, ct) > 0;
            
        }
    }
}
