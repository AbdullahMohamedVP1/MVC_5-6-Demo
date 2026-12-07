using MVC_Demo_S04.Entites.Enums;

namespace MVC_Demo_S04.Entites
{
    public class Member : GymUser
    {
        public string? Photo { get; set; }

        //Relationship
        public ICollection<Membership> MemberSubscriptions { get; set; } = default!;
    }
}