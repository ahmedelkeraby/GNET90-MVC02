using GymSystem.ViewModels.MembershipView;

namespace GymSystem.Services.Interfaces
{
    public interface IMembershipServices
    {
        public Task<IEnumerable<MembershipViewModel>> GetAllMembershipAsync(CancellationToken ct = default);
        public Task<IEnumerable<PlanSelectViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default);
        public Task<IEnumerable<MemberSelectViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default);
        public Task<bool> CreateMemberShipAsync(CreateMembershipViewModel model, CancellationToken ct);
        public Task<bool> CancelMemberShipAsync(int memberId, CancellationToken ct);

    }
}
