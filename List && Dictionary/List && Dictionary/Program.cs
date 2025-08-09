using System;

namespace List____Dictionary
{
    internal class Program
    {
        //public static bool IsOdd(int x)
        //{
        //    return x % 2 == 1;
        //}
     
        static void Main(string[] args)
        {
            //List<int> l= new List<int>() { 1,2,34,5,6,4,77};
            //List<int> list = new List<int>(l);

            //Predicate<int> predicate=IsOdd;

           
            //    list.RemoveAll(predicate);
            
        
            //Console.WriteLine("-----------------------------");
            //foreach (int i in list)
            //{
            //    Console.WriteLine(i);
            //}
            //Console.WriteLine("-----------------------------");

            //list.Remove(2);
            //foreach (int i in list)
            //{
            //    Console.WriteLine(i);
            //}


            //string str = "Ahmed MM";
            //string []str1=str.Split();
            //foreach(string i in str1)
            //    Console.WriteLine(i);
            Dictionary<string,int>dict = new Dictionary<string,int>();
            dict["Mohamed"] = 13;
            dict["Ahmed"] = 13;
            dict["Ali"] = 13;
           foreach(int i in dict.Values )
            Console.WriteLine(i);
            foreach (string i in dict.Keys)
                Console.WriteLine(i);


        }
    }
}
