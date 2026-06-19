using RealTimeChatApp.Models;
using System.Collections.Generic;

namespace RealTimeChatApp.Services
{
    public interface IUserService
    {
        (int UserId, string Message) RegisterUser(string userName, string password);
        (int UserId, string Message) LoginUser(string userName, string password);
        void UpdateUserConnection(int userId, string connectionId, bool isOnline);
        IEnumerable<User> GetOnlineUsers();
        IEnumerable<User> GetAllUsers(int? currentUserId = null);
        User GetUser(int userId);
    }
}
