namespace FriendFace
{
    public class User
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Bio { get; set; }

        public List<User> Friends { get; set; } = new List<User>();

        public User(string name, int age, string bio)
        {
            Name = name;
            Age = age;
            Bio = bio;
        }

        public void PrintProfile()
        {
            Console.WriteLine("Profilinformasjon:");
            Console.WriteLine("Navn: " + Name);
            Console.WriteLine("Alder: " + Age);
            Console.WriteLine("Bio: " + Bio);
            Console.WriteLine();
        }
    }
}