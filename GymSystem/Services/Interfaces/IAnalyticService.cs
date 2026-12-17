using GymSystem.ViewModels;

namespace GymSystem.Services.Interfaces
{
    public interface IAnalyticService
    {
        public Task<AnalyticViewModel> GetAnalyticDataAsync(CancellationToken ct = default);
    }
}
