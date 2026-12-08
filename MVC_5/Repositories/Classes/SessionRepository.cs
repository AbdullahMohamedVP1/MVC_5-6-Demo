using Microsoft.EntityFrameworkCore;
using MVC_Demo_S04.Contexts;
using MVC_Demo_S04.Entites;
using MVC_Demo_S04.Repositories.Interfaces;

namespace MVC_Demo_S04.Repositories.Classes
{
    public class SessionRepository : ISessionRepository
    {
        private readonly GymDbContext _dbContext;

        public SessionRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Session>> GetAllWithTrainerAsync(CancellationToken ct = default)
            => await _dbContext.Sessions.AsNoTracking()
                .Include(s => s.Trainer)
                .OrderBy(s => s.StartDate)
                .ToListAsync(ct);

        public async Task<int> AddAsync(Session entity, CancellationToken ct = default)
        {
            _dbContext.Sessions.Add(entity);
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