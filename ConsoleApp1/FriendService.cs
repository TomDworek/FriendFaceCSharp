namespace FriendFace
{
    public static class FriendService
    {
        public static void AddFriend(User mainUser, User friend)
        {
            Console.Clear();
            if (mainUser.Friends.Contains(friend))
            {
                Console.WriteLine(friend.Name + " er allerede venn med deg.");
                return;
            }

            mainUser.Friends.Add(friend);
            Console.WriteLine(friend.Name + " er nå lagt til som venn.");
        }

        public static void RemoveFriend(User mainUser, User friend)
        {
            Console.Clear();
            if (!mainUser.Friends.Contains(friend))
            {
                Console.WriteLine(friend.Name + " finnes ikke på vennelisten.");
                return;
            }

            mainUser.Friends.Remove(friend);
            Console.WriteLine(friend.Name + " er fjernet fra vennelisten.");
        }
    }
}