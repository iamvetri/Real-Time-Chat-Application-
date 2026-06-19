using RealTimeChatApp.Models;
using System.Collections.Generic;

namespace RealTimeChatApp.Repositories
{
    public interface IUserRepository
    {
        (int UserId, string Message) RegisterUser(string userName, string passwordHash);
        (int UserId, string Message) LoginUser(string userName, string passwordHash);
        void UpdateConnection(int userId, string connectionId, bool isOnline);
        IEnumerable<User> GetOnlineUsers();
        IEnumerable<User> GetAllUsers(int? currentUserId = null);
        User GetUserById(int userId);
    }
}
