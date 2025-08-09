using System.Net.Cache;

namespace AnonymousType
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //AnonymousType Object
            //Implement ToString,EqualityBased Value ,GetHashcode
            var E1 = new { Id = 1, name = "Mohamed", Age = 21 };
            Console.WriteLine(E1);
            //E1.Age = 21; // Immutable Object
            var E2 = new { Id = 2, Name = "Ahmed", Age = 22 };
            Console.WriteLine(E2);
            Console.WriteLine(E2.GetType().FullName);
            Console.WriteLine(E2.GetType().Name);//<>f__AnonymousType1`3
            Console.WriteLine(E1.GetType().Name);//<>f__AnonymousType0`3
            // New AnonymousType Object
            var E3 = new { Id = 2, Age = 22 , Name = "Ahmed"};
            Console.WriteLine(E3.GetType().Name);//<>f__AnonymousType2`3

           var E4=new { Id = 1, name = "Mohamed", Age = 21 };
            Console.WriteLine(E4.GetType().Name);
            if (E1.Equals(E4))
                Console.WriteLine("Value EQ");
            Console.WriteLine(E1.GetHashCode());
            Console.WriteLine(E4.GetHashCode());
         

        }
    }
}
