namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            student student = new student(10,"Mohamed");
            Console.WriteLine(student);
            student.UpdateName("Ali");
            Console.WriteLine(student);
            
        }
    }
    public struct student
    {
        public int id;
        public string name;
        public student(int id, string name)
        {
            this.id = id;
            this.name = name;
        }
        public void UpdateName(string name)
        {
            this.name = name;
        }
        public override string ToString()
        {
            return $"Name : {name} , Id {id}";
        }
    }
}
