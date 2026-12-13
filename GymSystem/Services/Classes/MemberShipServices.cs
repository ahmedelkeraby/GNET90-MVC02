using AutoMapper;
using GymSystem.Entites;
using GymSystem.Repositories.Classes;
using GymSystem.Repositories.Interfaces;
using GymSystem.Services.Interfaces;
using GymSystem.ViewModels.MembershipView;

namespace GymSystem.Services.Classes
{
    public class MemberShipServices : IMembershipServices
    {
        private readonly IMemberShipRepository _membershipRepo;
        private readonly IMapper _automapper;
        private readonly IMemberRepository _memberRepo;
        private readonly IPlanRepository _planRepo;

        public MemberShipServices(IMemberShipRepository membershipRepo,IMapper automapper,
            IMemberRepository memberRepo,IPlanRepository planRepo)
        {
            _membershipRepo = membershipRepo;
            _automapper = automapper;
            _memberRepo = memberRepo;
            _planRepo = planRepo;
        }

        public async Task<bool> CancelMemberShipAsync(int memberId, CancellationToken ct)
        {
            var membership = await _membershipRepo.FirstOrDefaultAsync(m => m.MemberId == memberId && m.EndDate > DateTime.Now,true,ct);
            if (membership is null)
                return false;
            if(membership.StartDate > DateTime.Now)
            {
                return await _membershipRepo.DeleteAsync(membership, ct) > 0;
            }
            else
            {
                membership.EndDate = DateTime.Now;
                membership.UpdatedAt = DateTime.Now;
                return await _membershipRepo.UpdateAsync(membership, ct) > 0;

            }

        }

        public async Task<bool> CreateMemberShipAsync(CreateMembershipViewModel model, CancellationToken ct)
        {
            var IsMemberExists = await _memberRepo.AnyAsync(M => M.Id == model.MemberId, ct);
            if (!IsMemberExists)
                return false;
            var plan = await _planRepo.GetByIdAsync(model.PlanId, ct);
            if (plan is null || !plan.IsActive)
                return false;
            var StartDate = model.StartDate ?? DateTime.Now;
            if (StartDate < DateTime.Now.Date)
                return false;
            var latestEndDate = await _membershipRepo.GetLatestEndDate(model.MemberId, DateTime.Now, ct);
            if (latestEndDate.HasValue && StartDate < latestEndDate.Value)
            {
                StartDate = latestEndDate.Value;
            }
            var membership = new MemberShip()
            {
                MemberId = model.MemberId,
                PlanId = model.PlanId,
                StartDate = StartDate,
                EndDate = StartDate.AddDays(plan.DurationDays),
                CreatedAt = DateTime.Now

            };
            return await _membershipRepo.AddAsync(membership,ct) > 0;
        }

        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipAsync(CancellationToken ct = default)
        {
            var membership = await _membershipRepo.GetAllMembershipWithMemberAndPlanAsync(ct: ct);

            return _automapper.Map<IEnumerable<MembershipViewModel>>(membership);
        }


        public async Task<IEnumerable<MemberSelectViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default)
        {
            var member = await _memberRepo.GetAllAsync(ct);
            return  _automapper.Map<IEnumerable<MemberSelectViewModel>>(member);
        }

        public async Task<IEnumerable<PlanSelectViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default)
        {
            var plans = await _planRepo.GetAllAsync(p => p.IsActive, ct);
           return  _automapper.Map<IEnumerable<PlanSelectViewModel>>(plans);
        }
    }
}
