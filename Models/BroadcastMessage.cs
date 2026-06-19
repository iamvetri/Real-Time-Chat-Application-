namespace RealTimeChatApp.Models
{
    public class BroadcastMessage
    {
        public int MessageId { get; set; }
        public int SenderId { get; set; }
        public string MessageText { get; set; }
        public System.DateTime SentDate { get; set; }
    }
}
