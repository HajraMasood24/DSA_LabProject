using LabProject.DL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabProject.BL
{
    internal class FriendService
    {

        private readonly FriendRepository _friendsRepository;

        public FriendService()
        {
            _friendsRepository = new FriendRepository();
        }
        public OperationResult SendFriendRequest(int fromUserId, int toUserId, string message = null)
        {
            if (fromUserId == toUserId)
                return new OperationResult(false, "Cannot send friend request to yourself");

            if (_friendsRepository.AreFriends(fromUserId, toUserId))
                return new OperationResult(false, "You are already friends with this user");

            bool success = _friendsRepository.SendFriendRequest(fromUserId, toUserId, message);
            return new OperationResult(success, success ? "Friend request sent successfully" : "Failed to send friend request");
        }

        public OperationResult AcceptFriendRequest(int requestId, int userId)
        {
            bool success = _friendsRepository.AcceptFriendRequest(requestId, userId);
            return new OperationResult(success, success ? "Friend request accepted" : "Failed to accept friend request");
        }

        public OperationResult RejectFriendRequest(int requestId, int userId)
        {
            bool success = _friendsRepository.RejectFriendRequest(requestId, userId);
            return new OperationResult(success, success ? "Friend request rejected" : "Failed to reject friend request");
        }

        public OperationResult CancelFriendRequest(int requestId, int userId)
        {
            bool success = _friendsRepository.CancelFriendRequest(requestId, userId);
            return new OperationResult(success, success ? "Friend request cancelled" : "Failed to cancel friend request");
        }

        public OperationResult RemoveFriend(int user1Id, int user2Id)
        {
            bool success = _friendsRepository.RemoveFriend(user1Id, user2Id);
            return new OperationResult(success, success ? "Friend removed successfully" : "Failed to remove friend");
        }

        public FriendsLinkedList GetFriendsList(int userId)
        {
            return _friendsRepository.GetFriendsList(userId);
        }

        public List<FriendRequest> GetPendingRequests(int userId)
        {
            return _friendsRepository.GetPendingRequests(userId);
        }

        public List<FriendRequest> GetSentRequests(int userId)
        {
            return _friendsRepository.GetSentRequests(userId);
        }

        public List<User> SearchFriends(int userId, string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return new List<User>();

            return _friendsRepository.SearchFriends(userId, searchTerm);
        }

        public bool AreFriends(int user1Id, int user2Id)
        {
            return _friendsRepository.AreFriends(user1Id, user2Id);
        }

        public int GetFriendCount(int userId)
        {
            return _friendsRepository.GetFriendCount(userId);
        }

        public User GetUserProfile(int userId)
        {
            return _friendsRepository.GetUserById(userId);
        }

        public List<User> SearchUsers(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return new List<User>();

            return _friendsRepository.SearchUsers(searchTerm);
        }

        public FriendsLinkedList GetSortedFriendsByName(int userId)
        {
            var friendsList = GetFriendsList(userId);
            friendsList.SortByName();
            return friendsList;
        }

        public bool IsRequestPending(int fromUserId, int toUserId)
        {
            var sentRequests = GetSentRequests(fromUserId);
            return sentRequests.Exists(r => r.ToUserId == toUserId && r.Status == "pending");
        }
    }

    public class OperationResult
    {
        public bool Success { get; }
        public string Message { get; }

        public OperationResult(bool success, string message)
        {
            Success = success;
            Message = message;
        }
    
    }
}
