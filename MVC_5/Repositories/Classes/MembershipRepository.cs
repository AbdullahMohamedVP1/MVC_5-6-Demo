using Microsoft.EntityFrameworkCore;
using MVC_Demo_S04.Contexts;
using MVC_Demo_S04.Entites;
using MVC_Demo_S04.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC_Demo_S04.Repositories.Classes
{
    public class MembershipRepository : GenericRepository<Membership>, IMembershipRepository
    {
        private readonly GymDbContext _dbContext;

        public MembershipRepository(GymDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Membership>> GetAlLMemberShipsWithMemberAndPLanAsync(
            Expression<Func<Membership, bool>>? filter = null,
            CancellationToken ct = default)
        {
            var query = _dbContext.Memberships.AsNoTracking()
                .Include(ms => ms.Member)
                .Include(ms => ms.Plan)
                .AsQueryable();

            if (filter is not null)
                query = query.Where(filter);

            return await query.OrderByDescending(ms => ms.StartDate).ToListAsync(ct);
        }

        public async Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
            // Latest end date among the member's current/upcoming memberships (null if none)
            return await _dbContext.Memberships.AsNoTracking()
                .Where(ms => ms.MemberId == memberId && ms.EndDate > now)
                .MaxAsync(ms => (DateTime?)ms.EndDate, ct);
        }
    }
}