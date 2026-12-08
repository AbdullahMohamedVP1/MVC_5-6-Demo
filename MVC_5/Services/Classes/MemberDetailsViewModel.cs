namespace MVC_Demo_S04.Services.Classes
{
    public class MemberDetailsViewModel
    {
        public int Id { get; internal set; }
        public string? MembershipEndDate { get; internal set; }
        public string Name { get; internal set; }
        public string Email { get; internal set; }
        public string Phone { get; internal set; }
        public string Gender { get; internal set; }
        public string DateOfBirth { get; internal set; }
        public string Address { get; internal set; }
        public string? PlanName { get; internal set; }
        public string? MembershipStartDate { get; internal set; }
        public string? MembershipStatus { get; internal set; }
    }
}