using Final_Project;
using LabProject.BL;
using Microsoft.ReportingServices.ReportProcessing.ReportObjectModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabProject.DL
{
    internal class FriendRepository
    {

        public bool SendFriendRequest(int fromUserId, int toUserId, string message = null)
        {
            try
            {
                // Check if request already exists
                string checkQuery = $@"
                    SELECT request_id FROM friend_requests 
                    WHERE from_user_id = {fromUserId} AND to_user_id = {toUserId} AND status = 'pending'";

                if (DatabaseHelper.Instance.GetScalarValue(checkQuery) > 0)
                    return false;

                // Insert friend request
                string insertQuery = $@"
                    INSERT INTO friend_requests (from_user_id, to_user_id, status) 
                    VALUES ({fromUserId}, {toUserId}, 'pending')";

                return DatabaseHelper.Instance.Update(insertQuery) > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending friend request: {ex.Message}");
                return false;
            }
        }

        public bool AcceptFriendRequest(int requestId, int userId)
        {
            try
            {
                // Get request details first
                string getRequestQuery = $@"
                    SELECT from_user_id, to_user_id FROM friend_requests 
                    WHERE request_id = {requestId} AND to_user_id = {userId} AND status = 'pending'";

                using (var reader = DatabaseHelper.Instance.getData(getRequestQuery))
                {
                    if (reader.Read())
                    {
                        int fromUserId = reader.GetInt32("from_user_id");
                        int toUserId = reader.GetInt32("to_user_id");
                        reader.Close();

                        // Ensure user1_id is smaller than user2_id
                        int user1Id = Math.Min(fromUserId, toUserId);
                        int user2Id = Math.Max(fromUserId, toUserId);

                        // Create friendship
                        string friendQuery = $@"
                            INSERT INTO friends (user1_id, user2_id, status, action_user_id) 
                            VALUES ({user1Id}, {user2Id}, 'accepted', {userId})";

                        // Update request status
                        string updateRequestQuery = $@"
                            UPDATE friend_requests SET status = 'accepted' 
                            WHERE request_id = {requestId}";

                        DatabaseHelper.Instance.Update(friendQuery);
                        DatabaseHelper.Instance.Update(updateRequestQuery);

                        return true;
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error accepting friend request: {ex.Message}");
                return false;
            }
        }

        public bool RejectFriendRequest(int requestId, int userId)
        {
            string query = $@"
                UPDATE friend_requests SET status = 'rejected' 
                WHERE request_id = {requestId} AND to_user_id = {userId}";

            return DatabaseHelper.Instance.Update(query) > 0;
        }

        public bool CancelFriendRequest(int requestId, int userId)
        {
            string query = $@"
                UPDATE friend_requests SET status = 'cancelled' 
                WHERE request_id = {requestId} AND from_user_id = {userId}";

            return DatabaseHelper.Instance.Update(query) > 0;
        }

        public bool RemoveFriend(int user1Id, int user2Id)
        {
            int u1Id = Math.Min(user1Id, user2Id);
            int u2Id = Math.Max(user1Id, user2Id);

            string query = $@"
                DELETE FROM friends 
                WHERE user1_id = {u1Id} AND user2_id = {u2Id}";

            return DatabaseHelper.Instance.Update(query) > 0;
        }

        public FriendsLinkedList GetFriendsList(int userId)
        {
            var friendsList = new FriendsLinkedList();

            try
            {
                string query = $@"
                    SELECT u.user_id, u.username, u.email, u.fullName, f.friendship_id
                    FROM users u
                    JOIN friends f ON (u.user_id = f.user1_id OR u.user_id = f.user2_id)
                    WHERE (f.user1_id = {userId} OR f.user2_id = {userId}) 
                    AND f.status = 'accepted'
                    AND u.user_id != {userId}";

                using (var reader = DatabaseHelper.Instance.getData(query))
                {
                    while (reader.Read())
                    {
                        var user = new User
                        {
                            UserID = reader.GetInt32("user_id"),
                            Username = reader.GetString("username"),
                            Email = reader.GetString("email"),
                            FullName = reader.GetString("fullName")
                        };

                        int friendshipId = reader.GetInt32("friendship_id");
                        friendsList.AddFriend(user, friendshipId);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting friends list: {ex.Message}");
            }

            return friendsList;
        }

        public List<FriendRequest> GetPendingRequests(int userId)
        {
            var requests = new List<FriendRequest>();

            string query = $@"
                SELECT fr.request_id, fr.from_user_id, fr.to_user_id, fr.status
                FROM friend_requests fr
                WHERE fr.to_user_id = {userId} AND fr.status = 'pending'";

            using (var reader = DatabaseHelper.Instance.getData(query))
            {
                while (reader.Read())
                {
                    requests.Add(new FriendRequest
                    {
                        RequestId = reader.GetInt32("request_id"),
                        FromUserId = reader.GetInt32("from_user_id"),
                        ToUserId = reader.GetInt32("to_user_id"),
                        Status = reader.GetString("status")
                    });
                }
            }

            return requests;
        }

        public List<FriendRequest> GetSentRequests(int userId)
        {
            var requests = new List<FriendRequest>();

            string query = $@"
                SELECT fr.request_id, fr.from_user_id, fr.to_user_id, fr.status
                FROM friend_requests fr
                WHERE fr.from_user_id = {userId} AND fr.status = 'pending'";

            using (var reader = DatabaseHelper.Instance.getData(query))
            {
                while (reader.Read())
                {
                    requests.Add(new FriendRequest
                    {
                        RequestId = reader.GetInt32("request_id"),
                        FromUserId = reader.GetInt32("from_user_id"),
                        ToUserId = reader.GetInt32("to_user_id"),
                        Status = reader.GetString("status")
                    });
                }
            }

            return requests;
        }

        public List<User> SearchFriends(int userId, string searchTerm)
        {
            var friends = new List<User>();

            string query = $@"
                SELECT u.user_id, u.username, u.fullName, u.email
                FROM users u
                JOIN friends f ON (u.user_id = f.user1_id OR u.user_id = f.user2_id)
                WHERE (f.user1_id = {userId} OR f.user2_id = {userId}) 
                AND f.status = 'accepted'
                AND u.user_id != {userId}
                AND (u.username LIKE '%{searchTerm}%' OR u.fullName LIKE '%{searchTerm}%')";

            using (var reader = DatabaseHelper.Instance.getData(query))
            {
                while (reader.Read())
                {
                    friends.Add(new User
                    {
                        UserID = reader.GetInt32("user_id"),
                        Username = reader.GetString("username"),
                        FullName = reader.GetString("fullName"),
                        Email = reader.GetString("email")
                    });
                }
            }

            return friends;
        }

        public bool AreFriends(int user1Id, int user2Id)
        {
            int u1Id = Math.Min(user1Id, user2Id);
            int u2Id = Math.Max(user1Id, user2Id);

            string query = $@"
                SELECT friendship_id FROM friends 
                WHERE user1_id = {u1Id} AND user2_id = {u2Id} AND status = 'accepted'";

            return DatabaseHelper.Instance.GetScalarValue(query) > 0;
        }

        public int GetFriendCount(int userId)
        {
            string query = $@"
                SELECT COUNT(*) FROM friends 
                WHERE (user1_id = {userId} OR user2_id = {userId}) AND status = 'accepted'";

            return DatabaseHelper.Instance.GetScalarValue(query);
        }

        public User GetUserById(int userId)
        {
            string query = $@"
                SELECT user_id, username, email, fullName, bio
                FROM users WHERE user_id = {userId}";

            using (var reader = DatabaseHelper.Instance.getData(query))
            {
                if (reader.Read())
                {
                    var user = new User
                    {
                        UserID = reader.GetInt32("user_id"),
                        Username = reader.GetString("username"),
                        Email = reader.GetString("email"),
                        FullName = reader.GetString("fullName")
                    };

                    if (!reader.IsDBNull(reader.GetOrdinal("bio")))
                    {
                        user.Bio = reader.GetString("bio");
                    }
                    else
                    {
                        user.Bio = "-";
                    }

                    return user;
                }
            }
            return null;
        }

        public List<User> SearchUsers(string searchTerm)
        {
            var users = new List<User>();

            string query = $@"
                SELECT user_id, username, email, fullName
                FROM users 
                WHERE username LIKE '%{searchTerm}%' OR fullName LIKE '%{searchTerm}%'";

            using (var reader = DatabaseHelper.Instance.getData(query))
            {
                while (reader.Read())
                {
                    users.Add(new User
                    {
                        UserID = reader.GetInt32("user_id"),
                        Username = reader.GetString("username"),
                        Email = reader.GetString("email"),
                        FullName = reader.GetString("fullName")
                    });
                }
            }

            return users;
        }

        private bool IsRequestPending(int fromUserId, int toUserId)
        {
            string query = $@"
                SELECT request_id FROM friend_requests 
                WHERE from_user_id = {fromUserId} AND to_user_id = {toUserId} AND status = 'pending'";

            return DatabaseHelper.Instance.GetScalarValue(query) > 0;
        }
    }
}
