using RealTimeChatApp.Models;
using RealTimeChatApp.Repositories;
using System.Collections.Generic;

namespace RealTimeChatApp.Services
{
    public class ChatService : IChatService
    {
        private readonly IChatRepository _chatRepository;

        public ChatService(IChatRepository chatRepository)
        {
            _chatRepository = chatRepository;
        }

        public PrivateMessage SendPrivateMessage(int senderId, int receiverId, string messageText)
        {
            return _chatRepository.SavePrivateMessage(senderId, receiverId, messageText);
        }

        public IEnumerable<PrivateMessage> GetPrivateMessages(int user1Id, int user2Id)
        {
            return _chatRepository.GetPrivateMessages(user1Id, user2Id);
        }

        public int CreateGroup(string groupName, int createdBy)
        {
            return _chatRepository.CreateGroup(groupName, createdBy);
        }

        public void JoinGroup(int groupId, int userId)
        {
            _chatRepository.AddGroupMember(groupId, userId);
        }

        public void SendGroupMessage(int groupId, int senderId, string messageText)
        {
            _chatRepository.SaveGroupMessage(groupId, senderId, messageText);
        }

        public IEnumerable<GroupMessage> GetGroupMessages(int groupId)
        {
            return _chatRepository.GetGroupMessages(groupId);
        }

        public IEnumerable<Group> GetAllGroups()
        {
            return _chatRepository.GetAllGroups();
        }

        public Group GetGroupById(int groupId)
        {
            return _chatRepository.GetGroupById(groupId);
        }

        public IEnumerable<GroupMember> GetGroupMembers(int groupId)
        {
            return _chatRepository.GetGroupMembers(groupId);
        }

        public bool IsGroupAdmin(int groupId, int userId)
        {
            return _chatRepository.IsGroupAdmin(groupId, userId);
        }

        public void EditGroupName(int groupId, string groupName)
        {
            _chatRepository.EditGroupName(groupId, groupName);
        }

        public void DeleteGroup(int groupId)
        {
            _chatRepository.DeleteGroup(groupId);
        }

        public void RemoveGroupMember(int groupId, int userId)
        {
            _chatRepository.RemoveGroupMember(groupId, userId);
        }

        public void SetGroupAdmin(int groupId, int userId, bool isAdmin)
        {
            _chatRepository.SetGroupAdmin(groupId, userId, isAdmin);
        }

        public IEnumerable<Group> GetUserGroups(int userId)
        {
            return _chatRepository.GetUserGroups(userId);
        }

        public void BroadcastMessage(int senderId, string messageText)
        {
            _chatRepository.SaveBroadcastMessage(senderId, messageText);
        }

        public IEnumerable<BroadcastMessage> GetBroadcastMessages()
        {
            return _chatRepository.GetBroadcastMessages();
        }
    }
}
