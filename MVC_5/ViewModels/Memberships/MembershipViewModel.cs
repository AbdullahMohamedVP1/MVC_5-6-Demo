public class MembershipViewModel
{
    public int Id { get; set; }
    public string MemberName { get; set; } = default!;
    public string PlanName { get; set; } = default!;
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public string Status { get; set; } = default!;
    public int MemberId { get; internal set; }
    public int RemainingDays { get; internal set; }
}