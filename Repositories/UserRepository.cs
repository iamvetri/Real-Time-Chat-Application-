using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using RealTimeChatApp.Models;
using System;
using System.Collections.Generic;
using System.Data;

namespace RealTimeChatApp.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly string _connectionString;

        public UserRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public (int UserId, string Message) RegisterUser(string userName, string passwordHash)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("SP_RegisterUser", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UserName", userName);
                    cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);
                    
                    var outUserId = new SqlParameter("@UserId", SqlDbType.Int) { Direction = ParameterDirection.Output };
                    var outMessage = new SqlParameter("@Message", SqlDbType.NVarChar, 100) { Direction = ParameterDirection.Output };
                    
                    cmd.Parameters.Add(outUserId);
                    cmd.Parameters.Add(outMessage);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return ((int)outUserId.Value, (string)outMessage.Value);
                }
            }
        }

        public (int UserId, string Message) LoginUser(string userName, string passwordHash)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("SP_LoginUser", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UserName", userName);
                    cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);
                    
                    var outUserId = new SqlParameter("@UserId", SqlDbType.Int) { Direction = ParameterDirection.Output };
                    var outMessage = new SqlParameter("@Message", SqlDbType.NVarChar, 100) { Direction = ParameterDirection.Output };
                    
                    cmd.Parameters.Add(outUserId);
                    cmd.Parameters.Add(outMessage);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return ((int)outUserId.Value, (string)outMessage.Value);
                }
            }
        }

        public void UpdateConnection(int userId, string connectionId, bool isOnline)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("SP_UpdateConnection", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.Parameters.AddWithValue("@ConnectionId", string.IsNullOrEmpty(connectionId) ? (object)DBNull.Value : connectionId);
                    cmd.Parameters.AddWithValue("@IsOnline", isOnline);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public IEnumerable<User> GetOnlineUsers()
        {
            var users = new List<User>();
            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("SP_GetOnlineUsers", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            users.Add(new User
                            {
                                UserId = (int)reader["UserId"],
                                UserName = (string)reader["UserName"],
                                ConnectionId = reader["ConnectionId"] == DBNull.Value ? null : (string)reader["ConnectionId"],
                                IsOnline = (bool)reader["IsOnline"],
                                CreatedDate = (DateTime)reader["CreatedDate"]
                            });
                        }
                    }
                }
            }
            return users;
        }

        // Returns ALL users (both online and offline) so we can show them all in the sidebar
        public IEnumerable<User> GetAllUsers(int? currentUserId = null)
        {
            var users = new List<User>();
            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("SP_GetAllUsers", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CurrentUserId", currentUserId ?? (object)DBNull.Value);
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            users.Add(new User
                            {
                                UserId = (int)reader["UserId"],
                                UserName = (string)reader["UserName"],
                                ConnectionId = reader["ConnectionId"] == DBNull.Value ? null : (string)reader["ConnectionId"],
                                // SQL Server BIT comes back as bool directly
                                IsOnline = Convert.ToBoolean(reader["IsOnline"]),
                                CreatedDate = (DateTime)reader["CreatedDate"]
                            });
                        }
                    }
                }
            }
            return users;
        }
        
        public User GetUserById(int userId)
        {
            User user = null;
            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("SP_GetUserById", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            user = new User
                            {
                                UserId = (int)reader["UserId"],
                                UserName = (string)reader["UserName"],
                                ConnectionId = reader["ConnectionId"] == DBNull.Value ? null : (string)reader["ConnectionId"],
                                IsOnline = (bool)reader["IsOnline"],
                                CreatedDate = (DateTime)reader["CreatedDate"]
                            };
                        }
                    }
                }
            }
            return user;
        }
    }
}
