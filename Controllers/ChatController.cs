using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RealTimeChatApp.Services;
using System.Collections.Generic;
using System.Linq;

namespace RealTimeChatApp.Controllers
{
    public class ChatController : Controller
    {
        private readonly IUserService _userService;
        private readonly IChatService _chatService;

        public ChatController(IUserService userService, IChatService chatService)
        {
            _userService = userService;
            _chatService = chatService;
        }

        public IActionResult Index()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue) return RedirectToAction("Login", "Account");

            SetSidebarData(userId.Value, "chats");
            return View();
        }

        public IActionResult PrivateChat(int receiverId)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue) return RedirectToAction("Login", "Account");
            if (receiverId <= 0) return RedirectToAction("Index");

            var receiver = _userService.GetUser(receiverId);
            if (receiver == null) return RedirectToAction("Index");

            var messages = _chatService.GetPrivateMessages(userId.Value, receiverId);

            SetSidebarData(userId.Value, "chats", activeChatUserId: receiverId);
            ViewBag.ReceiverId = receiverId;
            ViewBag.ReceiverName = receiver.UserName;

            return View(messages);
        }

        public IActionResult GroupChat(int groupId)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue) return RedirectToAction("Login", "Account");
            if (groupId <= 0) return RedirectToAction("Index");

            var group = _chatService.GetGroupById(groupId);
            if (group == null) return RedirectToAction("Index");

            var members = _chatService.GetGroupMembers(groupId).ToList();
            bool isMember = members.Any(m => m.UserId == userId.Value);
            
            // If they are not a member but the link was shared, they shouldn't see it (or you could let them view it if public)
            // For now, if they aren't a member, we still show the chat if they joined, but let's make sure they are in the group
            if (!isMember)
            {
                 // Auto-join if they somehow navigate here? Or redirect away. 
                 // We will redirect away to enforce member-only access.
                 return RedirectToAction("Index");
            }

            var messages = _chatService.GetGroupMessages(groupId).ToList();
            ViewBag.SenderNames = BuildSenderNameMap(messages.Select(m => m.SenderId));

            // Use GetUserGroups so the sidebar only shows groups they belong to
            SetSidebarData(userId.Value, "groups", activeGroupId: groupId);
            
            ViewBag.GroupId = groupId;
            ViewBag.GroupName = group.GroupName;
            ViewBag.IsAdmin = _chatService.IsGroupAdmin(groupId, userId.Value);
            ViewBag.GroupMembers = members;

            // Make sure SignalR group is joined (can be done on client connect too)
            _chatService.JoinGroup(groupId, userId.Value);

            return View(messages);
        }

        public IActionResult Broadcast()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue) return RedirectToAction("Login", "Account");

            var messages = _chatService.GetBroadcastMessages().ToList();
            ViewBag.SenderNames = BuildSenderNameMap(messages.Select(m => m.SenderId));

            SetSidebarData(userId.Value, "broadcast");
            return View(messages);
        }

        private void SetSidebarData(int userId, string activeSection, int? activeChatUserId = null, int? activeGroupId = null)
        {
            ViewBag.IsChatPage = true;
            ViewBag.UserId = userId;
            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            ViewBag.ActiveSection = activeSection;
            ViewBag.ActiveChatUserId = activeChatUserId;
            ViewBag.ActiveGroupId = activeGroupId;
            
            ViewBag.OnlineUsers = _userService.GetAllUsers(userId).Where(u => u.UserId != userId).ToList();
            // Show only groups the user belongs to, plus maybe public ones if you want, but sticking to user's groups is standard
            ViewBag.Groups = _chatService.GetUserGroups(userId).ToList();
        }

        [HttpGet]
        public IActionResult GetNonMembers(int groupId)
        {
            var members = _chatService.GetGroupMembers(groupId).Select(m => m.UserId).ToList();
            var allUsers = _userService.GetAllUsers();
            var nonMembers = allUsers.Where(u => !members.Contains(u.UserId)).Select(u => new { u.UserId, u.UserName }).ToList();
            return Json(nonMembers);
        }

        private Dictionary<int, string> BuildSenderNameMap(IEnumerable<int> senderIds)
        {
            return senderIds
                .Distinct()
                .ToDictionary(
                    id => id,
                    id => _userService.GetUser(id)?.UserName ?? $"User {id}");
        }
    }
}
