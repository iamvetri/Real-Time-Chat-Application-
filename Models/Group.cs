namespace RealTimeChatApp.Models
{
    public class Group
    {
        public int GroupId { get; set; }
        public string GroupName { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public int? CreatedBy { get; set; }
    }
}
