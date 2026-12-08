using MVC_Demo_S04.ViewModels;

namespace MVC_Demo_S04.Services.Interfaces
{
    public interface IAnalyticsService
    {
        Task<AnalyticsViewModel> GetAnalyticsAsync(CancellationToken ct = default);
    }
}