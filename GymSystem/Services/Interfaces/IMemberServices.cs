using GymSystem.ViewModels.MemberView;
using System.Linq.Expressions;

namespace GymSystem.Services.Interfaces
{
    public interface IMemberServices
    {
        public Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default);
        public Task<MemberDetailsViewModel> GetMemberDetailedAsync(int id ,CancellationToken ct = default);
        public Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default);
        public Task<UpdateMemberViewModel?> GetMemberToUpdate(int id, CancellationToken ct = default);
        public Task<bool> UpdateMemberAsync(int id,UpdateMemberViewModel model, CancellationToken ct = default);

        public Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default);
        public Task<string?> GetMemberPhotoAsync(int id, CancellationToken ct = default);
        
       


    }

}
