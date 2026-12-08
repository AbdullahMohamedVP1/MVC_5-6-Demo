using MVC_Demo_S04.Entites;

namespace MVC_Demo_S04.Repositories.Interfaces
{
    public interface ISessionRepository
    {
        Task<IEnumerable<Session>> GetAllWithTrainerAsync(CancellationToken ct = default);
        Task<int> AddAsync(Session entity, CancellationToken ct = default);
    }
}