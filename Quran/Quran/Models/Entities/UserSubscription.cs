namespace Quran.Models.Entities
{
    public class UserSubscription
    {
        public int Id { get; set; }
        public string UserId { get; set; } 
        public SubscriptionType SubscriptionType { get; set; } = SubscriptionType.None;
        public bool IsSubscribed { get; set; }
        public DateTime SubscriptionDate { get; set; }
        public DateTime ExpiryDate { get; set; }
        public string Reference { get; set; }
    }
}
