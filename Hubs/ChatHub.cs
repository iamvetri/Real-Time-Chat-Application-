using Microsoft.AspNetCore.SignalR;
using RealTimeChatApp.Services;
using System;
using System.Threading.Tasks;

namespace RealTimeChatApp.Hubs
{
    public class ChatHub : Hub
    {
        private readonly IUserService _userService;
        private readonly IChatService _chatService;

        public ChatHub(IUserService userService, IChatService chatService)
        {
            _userService = userService;
            _chatService = chatService;
        }

        public async Task ConnectUser(int userId)
        {
            _userService.UpdateUserConnection(userId, Context.ConnectionId, true);
            var user = _userService.GetUser(userId);
            await Clients.All.SendAsync("UserConnected", userId, user?.UserName ?? $"User {userId}");
        }

        public async Task SendPrivateMessage(int senderId, int receiverId, string messageText)
        {
            var saved = _chatService.SendPrivateMessage(senderId, receiverId, messageText);
            var sentDateIso = saved.SentDate.ToString("o"); // ISO-8601
            var status = saved.Status ?? "Sent";
            
            var receiver = _userService.GetUser(receiverId);
            if (receiver != null && !string.IsNullOrEmpty(receiver.ConnectionId))
            {
                await Clients.Client(receiver.ConnectionId).SendAsync(
                    "ReceivePrivateMessage", senderId, messageText, false, sentDateIso, status);
            }
            
            await Clients.Caller.SendAsync(
                "ReceivePrivateMessage", receiverId, messageText, true, sentDateIso, status);
        }

        public async Task CreateGroup(string groupName, int creatorId)
        {
            int groupId = _chatService.CreateGroup(groupName, creatorId);
            // The SP automatically adds the creator to GroupMembers
            await Groups.AddToGroupAsync(Context.ConnectionId, groupId.ToString());

            await Clients.Caller.SendAsync("GroupCreated", groupId, groupName, true);
            await Clients.Others.SendAsync("GroupCreated", groupId, groupName, false);
        }

        public async Task JoinGroup(int groupId, int userId)
        {
            _chatService.JoinGroup(groupId, userId);
            await Groups.AddToGroupAsync(Context.ConnectionId, groupId.ToString());
        }

        public async Task EditGroupName(int groupId, int requesterId, string newName)
        {
            if (!_chatService.IsGroupAdmin(groupId, requesterId)) return;

            _chatService.EditGroupName(groupId, newName);
            await Clients.All.SendAsync("GroupNameUpdated", groupId, newName);
        }

        public async Task DeleteGroup(int groupId, int requesterId)
        {
            if (!_chatService.IsGroupAdmin(groupId, requesterId)) return;

            _chatService.DeleteGroup(groupId);
            await Clients.All.SendAsync("GroupDeleted", groupId);
        }

        public async Task AddGroupMember(int groupId, int requesterId, int targetUserId)
        {
            if (!_chatService.IsGroupAdmin(groupId, requesterId)) return;

            _chatService.JoinGroup(groupId, targetUserId);
            var targetUser = _userService.GetUser(targetUserId);
            var group = _chatService.GetGroupById(groupId);

            if (targetUser != null && !string.IsNullOrEmpty(targetUser.ConnectionId))
            {
                await Groups.AddToGroupAsync(targetUser.ConnectionId, groupId.ToString());
                // Tell the user they were added so they can join the SignalR group if needed
                await Clients.Client(targetUser.ConnectionId).SendAsync("AddedToGroup", groupId, group?.GroupName);
            }
            
            await Clients.Group(groupId.ToString()).SendAsync("GroupMemberAdded", groupId, targetUserId, targetUser?.UserName);
        }

        public async Task RemoveGroupMember(int groupId, int requesterId, int targetUserId)
        {
            
            if (!_chatService.IsGroupAdmin(groupId, requesterId)) return;

            _chatService.RemoveGroupMember(groupId, targetUserId);
            
            var targetUser = _userService.GetUser(targetUserId);
            if (targetUser != null && !string.IsNullOrEmpty(targetUser.ConnectionId))
            {
                await Clients.Client(targetUser.ConnectionId).SendAsync("RemovedFromGroup", groupId);
                await Groups.RemoveFromGroupAsync(targetUser.ConnectionId, groupId.ToString());
            }

            await Clients.Group(groupId.ToString()).SendAsync("GroupMemberRemoved", groupId, targetUserId);
        }

        public async Task LeaveGroup(int groupId, int userId)
        {
            bool isAdmin = _chatService.IsGroupAdmin(groupId, userId);
            _chatService.RemoveGroupMember(groupId, userId);

            // Simple handling: if they were an admin, we don't automatically assign another one here for brevity, 
            // but in a real app you might want to promote the oldest member or delete the group if empty.

            await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupId.ToString());
            await Clients.Group(groupId.ToString()).SendAsync("GroupMemberRemoved", groupId, userId);
            await Clients.Caller.SendAsync("RemovedFromGroup", groupId);
        }

        public async Task SetGroupAdmin(int groupId, int requesterId, int targetUserId, bool isAdmin)
        {
            if (!_chatService.IsGroupAdmin(groupId, requesterId)) return;

            _chatService.SetGroupAdmin(groupId, targetUserId, isAdmin);
            await Clients.Group(groupId.ToString()).SendAsync("GroupAdminStatusChanged", groupId, targetUserId, isAdmin);
        }

        public async Task SendGroupMessage(int groupId, int senderId, string messageText)
        {
            _chatService.SendGroupMessage(groupId, senderId, messageText);
            var sender = _userService.GetUser(senderId);
            var senderName = sender?.UserName ?? $"User {senderId}";
            await Clients.Group(groupId.ToString()).SendAsync("ReceiveGroupMessage", groupId, senderId, senderName, messageText);
        }

        public async Task BroadcastMessage(int senderId, string messageText)
        {
            _chatService.BroadcastMessage(senderId, messageText);
            var sender = _userService.GetUser(senderId);
            var senderName = sender?.UserName ?? $"User {senderId}";
            await Clients.All.SendAsync("ReceiveBroadcastMessage", senderId, senderName, messageText);
        }

        public override async Task OnDisconnectedAsync(Exception exception)
        {
            var users = _userService.GetOnlineUsers();
            foreach (var user in users)
            {
                if (user.ConnectionId == Context.ConnectionId)
                {
                    _userService.UpdateUserConnection(user.UserId, null, false);
                    await Clients.All.SendAsync("UserDisconnected", user.UserId);
                    break;
                }
            }

            await base.OnDisconnectedAsync(exception);
        }
    }
}
