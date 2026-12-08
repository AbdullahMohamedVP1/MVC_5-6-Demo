using MVC_Demo_S04.Contexts;
using MVC_Demo_S04.Entites;
using MVC_Demo_S04.Repositories.Interfaces;

namespace MVC_Demo_S04.Repositories.Classes
{
    public class TrainerRepository : GenericRepository<Trainer>, ITrainerRepository
    {
        public TrainerRepository(GymDbContext dbContext) : base(dbContext)
        {
        }
    }
}