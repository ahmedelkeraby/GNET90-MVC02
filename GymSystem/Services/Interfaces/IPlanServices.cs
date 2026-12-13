using AspNetCoreGeneratedDocument;
using GymSystem.Entites;
using GymSystem.ViewModels.PlanView;

namespace GymSystem.Services.Interfaces
{
    public interface IPlanServices
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlanAsync(CancellationToken ct = default);
        Task<UpdatedPlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default);
        Task<bool> UpdatePlanAsync(int id,UpdatedPlanViewModel UpdatedPlan, CancellationToken ct = default);

        Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default);
    }
}
