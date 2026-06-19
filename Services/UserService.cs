using RealTimeChatApp.Models;
using RealTimeChatApp.Repositories;
using System.Collections.Generic;

namespace RealTimeChatApp.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        private string EncodePassword(string password)
        {
            var bytes = System.Text.Encoding.UTF8.GetBytes(password);
            return System.Convert.ToBase64String(bytes);
        }

        public (int UserId, string Message) RegisterUser(string userName, string password)
        {
            return _userRepository.RegisterUser(userName, EncodePassword(password));
        }

        public (int UserId, string Message) LoginUser(string userName, string password)
        {
            return _userRepository.LoginUser(userName, EncodePassword(password));
        }

        public void UpdateUserConnection(int userId, string connectionId, bool isOnline)
        {
            _userRepository.UpdateConnection(userId, connectionId, isOnline);
        }

        public IEnumerable<User> GetOnlineUsers()
        {
            return _userRepository.GetOnlineUsers();
        }

        public IEnumerable<User> GetAllUsers(int? currentUserId = null)
        {
            return _userRepository.GetAllUsers(currentUserId);
        }
        
        public User GetUser(int userId)
        {
            return _userRepository.GetUserById(userId);
        }
    }
}
