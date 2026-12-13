using GymSystem.ViewModels.SessionView;

namespace GymSystem.Services.Interfaces
{
    public interface ISessionService
    {
        Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default);
        Task<SessionViewModel?> GetSessionDetailsAsync(int id, CancellationToken ct = default);
        Task<bool> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default);
        Task<EditSessionViewModel?> GetSessionForEditAsync(int id, CancellationToken ct = default);
        Task<bool> UpdateSessionAsync(int id, EditSessionViewModel model, CancellationToken ct = default);
        Task<bool> DeleteSessionAsync(int id, CancellationToken ct = default);
        Task<IEnumerable<TrainerOptionViewModel>> GetTrainerOptionsAsync(CancellationToken ct = default);
    }

    public class TrainerOptionViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
    }
}
