namespace Comparable
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine(6.CompareTo(5));
            //uses lexicographical order (dictionary order),
            //which is based on the Unicode values of characters
            //Console.WriteLine(("Ahmed").Length.CompareTo(("Ali").Length));
            List<User> users = new List<User>()
{
    new User() { Id = 12, Name = "Ahmed" },
    new User() { Id = 10, Name = "Mohamed" }
};
            users.Sort();//ArgumentException: At least one object must implement IComparable.
            foreach (var item in users)
            {
                Console.WriteLine($"{item.Id} , {item.Name}");
            }
            Console.WriteLine(" ======================== ");
            User u1 = new User() { Id=90,Name="Ahmed"};
            User u2 = new User() { Id=70,Name="Mohamed"};
            Console.WriteLine(u1.CompareTo(u2)); //1
            Console.WriteLine(u2.CompareTo(u1)); //-1
            Console.ReadKey();
        }
        
    }
    class User:IComparable<User>
    {
        public int Id { get; set; }
        public string ?Name { get; set; }

        public int CompareTo(User? other)
        {
            return this.Id.CompareTo(other.Id);

        }
    }
}
