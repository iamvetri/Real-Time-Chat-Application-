using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using RealTimeChatApp.Models;
using System;
using System.Collections.Generic;
using System.Data;

namespace RealTimeChatApp.Repositories
{
    public class ChatRepository : IChatRepository
    {
        private readonly string _connectionString;

        public ChatRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public PrivateMessage SavePrivateMessage(int senderId, int receiverId, string messageText)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("SP_SavePrivateMessage", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@SenderId", senderId);
                    cmd.Parameters.AddWithValue("@ReceiverId", receiverId);
                    cmd.Parameters.AddWithValue("@MessageText", messageText);
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new PrivateMessage
                            {
                                MessageId  = Convert.ToInt32(reader["MessageId"]),
                                SenderId   = senderId,
                                ReceiverId = receiverId,
                                MessageText = messageText,
                                SentDate   = (DateTime)reader["SentDate"],
                                Status     = "Sent"
                            };
                        }
                    }
                }
            }
            // Fallback (should not happen)
            return new PrivateMessage
            {
                SenderId    = senderId,
                ReceiverId  = receiverId,
                MessageText = messageText,
                SentDate    = DateTime.Now,
                Status      = "Sent"
            };
        }

        public IEnumerable<PrivateMessage> GetPrivateMessages(int user1Id, int user2Id)
        {
            var messages = new List<PrivateMessage>();
            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("SP_GetPrivateMessages", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@User1Id", user1Id);
                    cmd.Parameters.AddWithValue("@User2Id", user2Id);
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            messages.Add(new PrivateMessage
                            {
                                MessageId     = (int)reader["MessageId"],
                                SenderId      = (int)reader["SenderId"],
                                ReceiverId    = (int)reader["ReceiverId"],
                                MessageText   = (string)reader["MessageText"],
                                SentDate      = (DateTime)reader["SentDate"],
                                DeliveredDate = reader["DeliveredDate"] as DateTime?,
                                ReadDate      = reader["ReadDate"] as DateTime?,
                                Status        = reader["Status"] as string ?? "Sent"
                            });
                        }
                    }
                }
            }
            return messages;
        }

        public int CreateGroup(string groupName, int createdBy)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("SP_CreateGroup", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@GroupName", groupName);
                    cmd.Parameters.AddWithValue("@CreatedBy", createdBy);
                    
                    var outParam = new SqlParameter("@GroupId", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    cmd.Parameters.Add(outParam);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return (int)outParam.Value;
                }
            }
        }

        public void AddGroupMember(int groupId, int userId)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("SP_AddGroupMember", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@GroupId", groupId);
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void SaveGroupMessage(int groupId, int senderId, string messageText)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("SP_SaveGroupMessage", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@GroupId", groupId);
                    cmd.Parameters.AddWithValue("@SenderId", senderId);
                    cmd.Parameters.AddWithValue("@MessageText", messageText);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public IEnumerable<GroupMessage> GetGroupMessages(int groupId)
        {
            var messages = new List<GroupMessage>();
            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("SP_GetGroupMessages", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@GroupId", groupId);
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            messages.Add(new GroupMessage
                            {
                                MessageId = (int)reader["MessageId"],
                                GroupId = (int)reader["GroupId"],
                                SenderId = (int)reader["SenderId"],
                                MessageText = (string)reader["MessageText"],
                                SentDate = (DateTime)reader["SentDate"]
                            });
                        }
                    }
                }
            }
            return messages;
        }

        public IEnumerable<Group> GetAllGroups()
        {
            var groups = new List<Group>();
            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("SELECT GroupId, GroupName, CreatedDate, CreatedBy FROM Groups", conn))
                {
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            groups.Add(new Group
                            {
                                GroupId = (int)reader["GroupId"],
                                GroupName = (string)reader["GroupName"],
                                CreatedDate = (DateTime)reader["CreatedDate"],
                                CreatedBy = reader["CreatedBy"] as int?
                            });
                        }
                    }
                }
            }
            return groups;
        }

        public Group GetGroupById(int groupId)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("SP_GetGroupById", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@GroupId", groupId);
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Group
                            {
                                GroupId = (int)reader["GroupId"],
                                GroupName = (string)reader["GroupName"],
                                CreatedDate = (DateTime)reader["CreatedDate"],
                                CreatedBy = reader["CreatedBy"] as int?
                            };
                        }
                    }
                }
            }
            return null;
        }

        public IEnumerable<GroupMember> GetGroupMembers(int groupId)
        {
            var members = new List<GroupMember>();
            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("SP_GetGroupMembers", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@GroupId", groupId);
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            members.Add(new GroupMember
                            {
                                Id = (int)reader["Id"],
                                GroupId = (int)reader["GroupId"],
                                UserId = (int)reader["UserId"],
                                UserName = (string)reader["UserName"],
                                IsAdmin = (bool)reader["IsAdmin"]
                            });
                        }
                    }
                }
            }
            return members;
        }

        public bool IsGroupAdmin(int groupId, int userId)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("SP_IsGroupAdmin", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@GroupId", groupId);
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    conn.Open();
                    var result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        return (bool)result;
                    }
                    return false;
                }
            }
        }

        public void EditGroupName(int groupId, string groupName)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("SP_EditGroupName", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@GroupId", groupId);
                    cmd.Parameters.AddWithValue("@GroupName", groupName);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteGroup(int groupId)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("SP_DeleteGroup", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@GroupId", groupId);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void RemoveGroupMember(int groupId, int userId)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("SP_RemoveGroupMember", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@GroupId", groupId);
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void SetGroupAdmin(int groupId, int userId, bool isAdmin)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("SP_SetGroupAdmin", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@GroupId", groupId);
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.Parameters.AddWithValue("@IsAdmin", isAdmin);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public IEnumerable<Group> GetUserGroups(int userId)
        {
            var groups = new List<Group>();
            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("SP_GetUserGroups", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            groups.Add(new Group
                            {
                                GroupId = (int)reader["GroupId"],
                                GroupName = (string)reader["GroupName"],
                                CreatedDate = (DateTime)reader["CreatedDate"],
                                CreatedBy = reader["CreatedBy"] as int?
                            });
                        }
                    }
                }
            }
            return groups;
        }

        public void SaveBroadcastMessage(int senderId, string messageText)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("SP_SaveBroadcastMessage", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@SenderId", senderId);
                    cmd.Parameters.AddWithValue("@MessageText", messageText);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public IEnumerable<BroadcastMessage> GetBroadcastMessages()
        {
            var messages = new List<BroadcastMessage>();
            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("SP_GetBroadcastMessages", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            messages.Add(new BroadcastMessage
                            {
                                MessageId = (int)reader["MessageId"],
                                SenderId = (int)reader["SenderId"],
                                MessageText = (string)reader["MessageText"],
                                SentDate = (DateTime)reader["SentDate"]
                            });
                        }
                    }
                }
            }
            return messages;
        }
    }
}
