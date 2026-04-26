using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabProject.BL
{
    internal class FriendNode
    {
        public User User { get; set; }
        public int FriendshipId { get; set; }
        public FriendNode Next { get; set; }

        public FriendNode(User user, int friendshipId)
        {
            User = user;
            FriendshipId = friendshipId;
            Next = null;
        }
    }
}
