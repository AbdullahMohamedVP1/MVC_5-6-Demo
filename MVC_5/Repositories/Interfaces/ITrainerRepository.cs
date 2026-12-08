using MVC_Demo_S04.Entites;
using System.Linq.Expressions;

namespace MVC_Demo_S04.Repositories.Interfaces
{
    public interface ITrainerRepository
    {
        Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<Trainer, bool>> predicate, CancellationToken ct = default);
        Task<int> AddAsync(Trainer entity, CancellationToken ct = default);
    }
}