using GymSystem.ViewModels.TrainerView;

namespace GymSystem.Services.Interfaces
{
    public interface ITrainerService 
    {
        Task<IEnumerable<TrainerViewModel>> GetAllTrainerAsync(CancellationToken ct = default);
        Task<TrainerDetailsViewModel> GetTrainerDetails(int id, CancellationToken ct = default);
        Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default);

        Task<EditTrainerViewModel> GetTrainerForEditAsync(int id, CancellationToken ct = default);

        Task<bool> UpdateTrainerAsync(int id,EditTrainerViewModel model, CancellationToken ct = default);
        Task<bool> DeleteTrainerAsync(int id, CancellationToken ct = default);

    }




}
