using RealTimeChatApp.Models;
using System.Collections.Generic;

namespace RealTimeChatApp.Repositories
{
    public interface IChatRepository
    {
        PrivateMessage SavePrivateMessage(int senderId, int receiverId, string messageText);
        IEnumerable<PrivateMessage> GetPrivateMessages(int user1Id, int user2Id);
        
        int CreateGroup(string groupName, int createdBy);
        void AddGroupMember(int groupId, int userId);
        void SaveGroupMessage(int groupId, int senderId, string messageText);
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
        
        void SaveBroadcastMessage(int senderId, string messageText);
        IEnumerable<BroadcastMessage> GetBroadcastMessages();
    }
}
