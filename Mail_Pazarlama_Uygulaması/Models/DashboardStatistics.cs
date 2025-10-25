namespace Mail_Pazarlama_Uygulaması.Models
{
    public class DashboardStatistics
    {
        public int TotalSubscribers { get; set; }
        public int TotalTemplates { get; set; }
        public int TotalSentEmails { get; set; }
        public int SuccessfulEmails { get; set; }
        public int FailedEmails { get; set; }
        public int PendingEmails { get; set; }
        public double SuccessRate { get; set; }
    }
}