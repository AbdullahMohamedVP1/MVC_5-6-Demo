using Microsoft.EntityFrameworkCore;
using MVC_Demo_S04.Contexts;
using MVC_Demo_S04.Entites;
using MVC_Demo_S04.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC_Demo_S04.Repositories.Classes
{
    public class TrainerRepository : ITrainerRepository
    {
        private readonly GymDbContext _dbContext;

        public TrainerRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct = default)
            => await _dbContext.Trainers.AsNoTracking().ToListAsync(ct);

        public async Task<bool> AnyAsync(Expression<Func<Trainer, bool>> predicate, CancellationToken ct = default)
            => await _dbContext.Trainers.AsNoTracking().AnyAsync(predicate, ct);

        public async Task<int> AddAsync(Trainer entity, CancellationToken ct = default)
        {
            _dbContext.Trainers.Add(entity);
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