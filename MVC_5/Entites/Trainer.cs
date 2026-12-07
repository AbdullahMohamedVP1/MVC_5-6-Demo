using MVC_Demo_S04.Entites.Enums;

namespace MVC_Demo_S04.Entites
{
    public class Trainer : GymUser
    {
        public DateTime HireDate { get; set; }
        public Specialties Specialties { get; set; }

        //Relationship
        public ICollection<Session> Sessions { get; set; } = default!;
    }
}
