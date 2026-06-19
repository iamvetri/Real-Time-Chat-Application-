namespace RealTimeChatApp.Models
{
    public class GroupMessage
    {
        public int MessageId { get; set; }
        public int GroupId { get; set; }
        public int SenderId { get; set; }
        public string MessageText { get; set; }
        public System.DateTime SentDate { get; set; }
    }
}
