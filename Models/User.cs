namespace RealTimeChatApp.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string ConnectionId { get; set; }
        public bool IsOnline { get; set; }
        public System.DateTime CreatedDate { get; set; }
    }
}
