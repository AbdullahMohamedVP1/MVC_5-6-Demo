using MVC_Demo_S04.ViewModels;

namespace MVC_Demo_S04.Repositories.Interfaces
{
    public interface IAnalyticsRepository
    {
        Task<AnalyticsViewModel> GetAnalyticsAsync(CancellationToken ct = default);
    }
}