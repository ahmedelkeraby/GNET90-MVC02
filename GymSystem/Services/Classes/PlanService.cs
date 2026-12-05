using GymSystem.Repositories.Interfaces;
using GymSystem.Services.Interfaces;
using GymSystem.ViewModels.PlanView;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace GymSystem.Services.Classes
{
    public class PlanService : IPlanServices
    {
        private readonly IPlanRespository _PlanRepo;
        private readonly IMemberShipRepostory _memberShipRepo;
        public PlanService(IPlanRespository planRepo, IMemberShipRepostory MemberShipRepo)
        {
            _PlanRepo = planRepo;
            _memberShipRepo = MemberShipRepo;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlanAsync(CancellationToken ct = default)
        {
            var plans = await _PlanRepo.GetAllAsync(ct);
            var planViewModel = plans.Select(P => new PlanViewModel()
            {
                Id = P.Id,
                Name = P.Name,
                Description = P.Description,
                Price = P.Price,
                DurationDays = P.DurationDays,
                IsActive = P.IsActive

            });
            return planViewModel;
        }
        public async Task<UpdatedPlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
            var plans = await _PlanRepo.GetByIdAsync(id, ct);

            if (plans is null || !plans.IsActive)
            {
                return null;
            }

            var HasCurrentMemberShip = await _memberShipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasCurrentMemberShip)
            {
                return null;
            }
            var ViewModel = new UpdatedPlanViewModel()
            {

                Name = plans.Name,
                Description = plans.Description,
                Price = plans.Price,
                DurationDays = plans.DurationDays,
            };
            return ViewModel;
        }

        public async Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default)
        {
            var plans = await _PlanRepo.GetByIdAsync(id, ct);
            if (plans is null)
                return false;
            var HasCurrentMemberShip = await _memberShipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasCurrentMemberShip&& plans.IsActive)
            {
                return false;
            }
            plans.IsActive = !plans.IsActive;
            plans.UpdatedAt = DateTime.Now;

            return await _PlanRepo.UpdatedAsync(ct) > 0 ;


        }

        public async Task<bool> UpdatePlanAsync(int id, UpdatedPlanViewModel UpdatedPlan, CancellationToken ct = default)
        {

            var plans = await _PlanRepo.GetByIdAsync(id, ct);

            if (plans is null || !plans.IsActive)
            {
                return false;
            }

            var HasCurrentMemberShip = await _memberShipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasCurrentMemberShip)
            {
                return false;
            }
            plans.Description = UpdatedPlan.Description;
            plans.DurationDays = UpdatedPlan.DurationDays;
            plans.Price = UpdatedPlan.Price;
            plans.UpdatedAt = DateTime.Now;

            var result = await _PlanRepo.UpdatedAsync(ct);
            return result > 0;
        }
        
    }
}
