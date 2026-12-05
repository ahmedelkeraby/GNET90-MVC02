using AutoMapper;
using GymSystem.Repositories.Interfaces;
using GymSystem.Services.Interfaces;
using GymSystem.ViewModels.MemberView;
using GymSystem.Entites;

namespace GymSystem.Services.Classes
{
    public class MemberService : IMemberServices
    {
        private readonly IMemberRepository _memberRepo;
        private readonly IMapper _autoMapper;

        public MemberService(IMemberRepository memberRepo,IMapper autoMapper)
        {
            _memberRepo = memberRepo;
            _autoMapper = autoMapper;
        }
        
        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            
            var isOldEnough = DateOnly.FromDateTime(model.DateOfBirth) <= DateOnly.FromDateTime(DateTime.Now).AddYears(-16);
            if (!isOldEnough)
                return false;
            var isPhoneExist = await _memberRepo.AnyAsync(M => M.Phone == model.Phone, ct);
            if (isPhoneExist)
                return false;
            var isEmailExist = await _memberRepo.AnyAsync(M => M.Email == model.Email, ct);
            if (isEmailExist)
                return false;
            var member = _autoMapper.Map<Member>(model);
            
            var result = await _memberRepo.AddAsync(member, ct);
            return result > 0;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default)
        {
            var members = await _memberRepo.GetAllAsync(ct);
            return _autoMapper.Map<IEnumerable<MemberViewModel>>(members);

        }

        

        public async Task<MemberDetailsViewModel> GetMemberDetailedAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepo.GetMemberWithMemberShipAsync(id, ct);
            if (member is null)
                return null;
            return _autoMapper.Map<MemberDetailsViewModel>(member);
        }

      
    }
}
