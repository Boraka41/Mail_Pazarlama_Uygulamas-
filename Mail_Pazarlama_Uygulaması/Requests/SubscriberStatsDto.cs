namespace Mail_Pazarlama_Uygulaması.Requests;

public class SubscriberStatsDto
{
        public int TotalSubscribers { get; set; }
        public int SentEmailCount { get; set; }
        public int NotSentEmailCount { get; set; }
    
}