using Microsoft.AspNetCore.Mvc;
using MVC_Demo_S04.Services.Interfaces;

namespace MVC_Demo_S04.Controllers
{
    public class AnalyticsController : Controller
    {
        private readonly IAnalyticsService _analyticsService;

        public AnalyticsController(IAnalyticsService analyticsService)
        {
            _analyticsService = analyticsService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var model = await _analyticsService.GetAnalyticsAsync(ct);
            return View(model);
        }
    }
}