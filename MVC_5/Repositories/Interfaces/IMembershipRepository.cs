using MVC_Demo_S04.Entites;
using System.Linq.Expressions;

namespace MVC_Demo_S04.Repositories.Interfaces
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct = default);
        Task<IEnumerable<Membership>> GetAllWithMemberAndPlanAsync(CancellationToken ct = default);
        Task<int> AddAsync(Membership entity, CancellationToken ct = default);
    }
}