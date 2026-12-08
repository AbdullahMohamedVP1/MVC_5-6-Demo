using MVC_Demo_S04.Repositories.Interfaces;
using MVC_Demo_S04.Services.Interfaces;
using MVC_Demo_S04.ViewModels;

namespace MVC_Demo_S04.Services.Classes
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly IAnalyticsRepository _analyticsRepository;

        public AnalyticsService(IAnalyticsRepository analyticsRepository)
        {
            _analyticsRepository = analyticsRepository;
        }

        public async Task<AnalyticsViewModel> GetAnalyticsAsync(CancellationToken ct = default)
        {
            return await _analyticsRepository.GetAnalyticsAsync(ct);
        }
    }
}