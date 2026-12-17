namespace GymSystem.ViewModels
{
    public class AnalyticViewModel
    {
        public int TotalMember { get; set; }
        public int TotalTrainer { get; set; }
        public int ActiveMember { get; set; }
        public int ActivePlan { get; set; }
        public int UpcomingSession { get; set; }
        public int OngoingSession { get; set; }
        public int CompletedSession { get; set; }
        public int TotalSession => UpcomingSession + OngoingSession + CompletedSession;
        public int ActiveMemberPercentage => TotalMember == 0 ? 0 : (int)Math.Round(ActiveMember * 100.0 / TotalMember);












    }
}
