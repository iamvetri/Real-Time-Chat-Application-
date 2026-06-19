namespace RealTimeChatApp.Models
{
    public class PrivateMessage
    {
        public int MessageId { get; set; }
        public int SenderId { get; set; }
        public int ReceiverId { get; set; }
        public string MessageText { get; set; }
        public System.DateTime SentDate { get; set; }
        public System.DateTime? DeliveredDate { get; set; }
        public System.DateTime? ReadDate { get; set; }
        public string Status { get; set; } = "Sent";
    }
}
