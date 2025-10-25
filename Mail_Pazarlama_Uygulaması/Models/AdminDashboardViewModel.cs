namespace Mail_Pazarlama_Uygulaması.Models
{
    public class AdminDashboardViewModel
    {
        public int TotalUsers { get; set; }
        public int ActiveUsers { get; set; }
        public int PassiveUsers { get; set; }
        public int TodayRegistrations { get; set; }
        public List<Users> Users { get; set; } = new List<Users>();
    }
}