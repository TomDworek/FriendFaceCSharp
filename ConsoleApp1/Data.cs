namespace FriendFace
{
    public static class Data
    {
        public static User LoggedInUser { get; set; }

        public static List<User> AllUsers = new List<User>();

        public static void Load()
        {
            LoggedInUser = new User("Bob", 25, "Liker teknologi og gaming.");

            AllUsers.Add(LoggedInUser);
            AllUsers.Add(new User("Sara", 22, "Fotografi og reising."));
            AllUsers.Add(new User("Markus", 30, "Programmerer og hobbykokk."));
            AllUsers.Add(new User("Linda", 27, "Trening og helse."));
            AllUsers.Add(new User("Jonas", 19, "Gamer og student."));
            AllUsers.Add(new User("Eva", 24, "Musikk og kunst."));
            AllUsers.Add(new User("Kari", 28, "Bokelsker og skribent."));
            AllUsers.Add(new User("Ola", 26, "Friluftsliv og sport."));
        }
    }
}