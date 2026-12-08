namespace MVC_Demo_S04.ViewModels.Memberships
{
    public class MembershipViewModel
    {
        public int Id { get; set; }
        public string MemberName { get; set; } = default!;
        public string PlanName { get; set; } = default!;
        public string StartDate { get; set; } = default!;
        public string EndDate { get; set; } = default!;
        public string Status { get; set; } = default!;
    }
}