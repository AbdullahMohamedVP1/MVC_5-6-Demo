using MVC_Demo_S04.Entites;
using System.Linq.Expressions;

namespace MVC_Demo_S04.Repositories.Interfaces
{
    public interface IMembershipRepository : IGenericRepository<Membership>
    {
        Task<List<Membership>> GetAlLMemberShipsWithMemberAndPLanAsync(
            Expression<Func<Membership, bool>>? filter = null,
            CancellationToken ct = default);

        Task<DateTime?> GetLatestEndDateAsync(
            int memberId,
            DateTime now,
            CancellationToken ct = default);
    }
}