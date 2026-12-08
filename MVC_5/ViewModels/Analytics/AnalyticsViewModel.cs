namespace MVC_Demo_S04.ViewModels
{
    public class AnalyticsViewModel
    {
        public int TotalMembers { get; set; }

        public int TotalTrainers { get; set; }

        public int ActivePlans { get; set; }

        public int UpComingSessions { get; set; }

        public int OngoingSessions { get; set; }

        public int CompletedSessions { get; set; }

        public int TotalSessions =>
            UpComingSessions + OngoingSessions + CompletedSessions;

        public int ActiveMembers { get; set; }

        public double ActiveMemberPrecentage =>
            TotalMembers == 0 ? 0 :
            (int)Math.Round((double)ActiveMembers * 100.0 / TotalMembers);
    }
}