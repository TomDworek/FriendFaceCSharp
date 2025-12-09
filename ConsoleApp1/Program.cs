using FriendFace;

namespace FriendFace
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Data.Load();

            while (true)
            {
                Console.WriteLine("FriendFace");
                Console.WriteLine("Innlogget som: " + Data.LoggedInUser.Name);
                Console.WriteLine();
                Console.WriteLine("1. Legg til venn");
                Console.WriteLine("2. Fjern venn");
                Console.WriteLine("3. Se alle venner");
                Console.WriteLine("4. Se profil til en venn");
                Console.WriteLine("5. Avslutt");
                Console.Write("Velg: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        AddFriendMenu();
                        break;

                    case "2":
                        RemoveFriendMenu();
                        break;

                    case "3":
                        ShowFriends();
                        break;

                    case "4":
                        ShowFriendProfile();
                        break;

                    case "5":
                        return;

                    default:
                        Console.WriteLine("Ugyldig valg.");
                        break;
                }

                Console.WriteLine();
            }
        }

        static void AddFriendMenu()
        {
            Console.Clear();
            Console.WriteLine("Hvem vil du legge til som venn?");
            ListUsers();

            Console.Write("Skriv navnet på personen: ");
            string name = Console.ReadLine();

            var user = Data.AllUsers.FirstOrDefault(u => u.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

            if (user == null)
            {
                Console.WriteLine("Fant ikke bruker.");
                return;
            }

            if (user == Data.LoggedInUser)
            {
                Console.WriteLine("Du kan ikke legge deg selv til som venn.");
                return;
            }

            FriendService.AddFriend(Data.LoggedInUser, user);
        }

        static void RemoveFriendMenu()
        {
            if (Data.LoggedInUser.Friends.Count == 0)
            {
                Console.WriteLine("Du har ingen venner å fjerne.");
                return;
            }

            Console.WriteLine("Hvem vil du fjerne?");
            ShowFriends();

            Console.Write("Skriv navnet på personen: ");
            string name = Console.ReadLine();

            var friend = Data.LoggedInUser.Friends.FirstOrDefault(f => f.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

            if (friend == null)
            {
                Console.WriteLine("Fant ikke venn.");
                return;
            }

            FriendService.RemoveFriend(Data.LoggedInUser, friend);
        }

        static void ShowFriends()
        {
            Console.Clear();
            if (Data.LoggedInUser.Friends.Count == 0)
            {
                Console.WriteLine("Du har ingen venner.");
                return;
            }

            Console.WriteLine("Venner:");

            foreach (var friend in Data.LoggedInUser.Friends)
            {
                Console.WriteLine(friend.Name);
            }
        }

        static void ShowFriendProfile()
        {
            Console.WriteLine("Hvem vil du se profilen til?");
            ShowFriends();

            Console.Write("Navn: ");
            string name = Console.ReadLine();
            Console.Clear();
            var friend = Data.LoggedInUser.Friends.FirstOrDefault(f => f.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

            if (friend == null)
            {
                Console.WriteLine("Fant ikke venn.");
                return;
            }

            friend.PrintProfile();
        }

        static void ListUsers()
        {
            foreach (var user in Data.AllUsers)
            {
                Console.WriteLine(user.Name);
            }
        }
    }
}
