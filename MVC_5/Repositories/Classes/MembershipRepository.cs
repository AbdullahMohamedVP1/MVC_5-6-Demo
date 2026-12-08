using Microsoft.EntityFrameworkCore;
using MVC_Demo_S04.Contexts;
using MVC_Demo_S04.Entites;
using MVC_Demo_S04.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC_Demo_S04.Repositories.Classes
{
    public class MembershipRepository : IMembershipRepository
    {
        private readonly GymDbContext _dbContext;

        public MembershipRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbContext.Memberships.AnyAsync(predicate, ct);
        }

        public async Task<IEnumerable<Membership>> GetAllWithMemberAndPlanAsync(CancellationToken ct = default)
        {
            return await _dbContext.Memberships.AsNoTracking()
                .Include(ms => ms.Member)
                .Include(ms => ms.Plan)
                .OrderByDescending(ms => ms.StartDate)
                .ToListAsync(ct);
        }

        public async Task<int> AddAsync(Membership entity, CancellationToken ct = default)
        {
            _dbContext.Memberships.Add(entity);
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine($"{ex}");
                return 0;
            }
        }
    }
}