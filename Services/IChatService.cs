using RealTimeChatApp.Models;
using System.Collections.Generic;

namespace RealTimeChatApp.Services
{
    public interface IChatService
    {
        PrivateMessage SendPrivateMessage(int senderId, int receiverId, string messageText);
        IEnumerable<PrivateMessage> GetPrivateMessages(int user1Id, int user2Id);
        
        int CreateGroup(string groupName, int createdBy);
        void JoinGroup(int groupId, int userId);
        void SendGroupMessage(int groupId, int senderId, string messageText);
        IEnumerable<GroupMessage> GetGroupMessages(int groupId);
        IEnumerable<Group> GetAllGroups();
        
        Group GetGroupById(int groupId);
        IEnumerable<GroupMember> GetGroupMembers(int groupId);
        bool IsGroupAdmin(int groupId, int userId);
        void EditGroupName(int groupId, string groupName);
        void DeleteGroup(int groupId);
        void RemoveGroupMember(int groupId, int userId);
        void SetGroupAdmin(int groupId, int userId, bool isAdmin);
        IEnumerable<Group> GetUserGroups(int userId);
        
        void BroadcastMessage(int senderId, string messageText);
        IEnumerable<BroadcastMessage> GetBroadcastMessages();
    }
}
