using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabProject.BL
{
    internal class FriendsLinkedList
    {
        public FriendNode Head { get; private set; }
        public int Size { get; private set; }

        public FriendsLinkedList()
        {
            Head = null;
            Size = 0;
        }

        public void AddFriend(User user, int friendshipId)
        {
            FriendNode newNode = new FriendNode(user, friendshipId);
            newNode.Next = Head;
            Head = newNode;
            Size++;
        }

        public bool RemoveFriend(int userId)
        {
            FriendNode current = Head;
            FriendNode previous = null;

            while (current != null)
            {
                if (current.User.UserID == userId)
                {
                    if (previous != null)
                        previous.Next = current.Next;
                    else
                        Head = current.Next;

                    Size--;
                    return true;
                }
                previous = current;
                current = current.Next;
            }
            return false;
        }

        public User SearchFriend(int userId)
        {
            FriendNode current = Head;
            while (current != null)
            {
                if (current.User.UserID == userId)
                    return current.User;
                current = current.Next;
            }
            return null;
        }

        public List<User> GetAllFriends()
        {
            List<User> friends = new List<User>();
            FriendNode current = Head;
            while (current != null)
            {
                friends.Add(current.User);
                current = current.Next;
            }
            return friends;
        }

        public void SortByName()
        {
            if (Head == null || Head.Next == null) return;

            bool swapped;
            do
            {
                swapped = false;
                FriendNode current = Head;
                FriendNode previous = null;

                while (current != null && current.Next != null)
                {
                    FriendNode nextNode = current.Next;
                    string currentName = current.User.FullName.ToLower();
                    string nextName = nextNode.User.FullName.ToLower();

                    if (string.Compare(currentName, nextName) > 0)
                    {
                        if (previous != null)
                            previous.Next = nextNode;
                        else
                            Head = nextNode;

                        current.Next = nextNode.Next;
                        nextNode.Next = current;

                        swapped = true;
                        previous = nextNode;
                    }
                    else
                    {
                        previous = current;
                        current = current.Next;
                    }
                }
            } while (swapped);
        }
    }
}
