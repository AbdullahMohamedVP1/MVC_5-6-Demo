
using Microsoft.EntityFrameworkCore;
using MVC_Demo_S04.Entites;
using MVC_Demo_S04.Repositories.Interfaces;
using MVC_Demo_S04.ViewModels;

namespace MVC_Demo_S04.Repositories.Classes
{
    public class AnalyticsRepository : IAnalyticsRepository
    {
        private readonly IGenericRepository<Member> _members;
        private readonly IGenericRepository<Trainer> _trainers;
        private readonly IGenericRepository<Plan> _plans;
        private readonly IGenericRepository<Membership> _memberships;
        private readonly IGenericRepository<Session> _sessions;

        public AnalyticsRepository(
            IGenericRepository<Member> members,
            IGenericRepository<Trainer> trainers,
            IGenericRepository<Plan> plans,
            IGenericRepository<Membership> memberships,
            IGenericRepository<Session> sessions)
        {
            _members = members;
            _trainers = trainers;
            _plans = plans;
            _memberships = memberships;
            _sessions = sessions;
        }

        public async Task<AnalyticsViewModel> GetAnalyticsAsync(
            CancellationToken ct = default)
        {
            var now = DateTime.Now;

            var activeMembers = await _memberships.CountAsync(
                m => m.StartDate <= now && m.EndDate > now, ct);

            return new AnalyticsViewModel
            {
                TotalMembers = await _members.CountAsync(ct: ct),

                TotalTrainers = await _trainers.CountAsync(ct: ct),

                ActivePlans = await _plans.CountAsync(
                    p => p.IsActive, ct),

                ActiveMembers = activeMembers,

                UpComingSessions = await _sessions.CountAsync(
                    s => s.StartDate > now, ct),

                OngoingSessions = await _sessions.CountAsync(
                    s => s.StartDate <= now && s.EndDate > now, ct),

                CompletedSessions = await _sessions.CountAsync(
                    s => s.EndDate <= now, ct)
            };
        }
    }
}
