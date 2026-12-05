using GymSystem.ViewModels.MemberView;

namespace GymSystem.Services.Interfaces
{
    public interface IMemberServices
    {
        public Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default);
        public Task<MemberDetailsViewModel> GetMemberDetailedAsync(int id ,CancellationToken ct = default);

        public Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default);
    }
}
