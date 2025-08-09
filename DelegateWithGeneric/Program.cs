namespace DelegateWithGeneric

{
    internal class Program
    {
        static void Main(string[] args)
        {
            //FindConditions<int> d;
            //List<int> l = new List<int>{4,54,123,563,4,121,6436,5,321};
            //d = Conditions.IsOdd;
            //List<int> l2;
            //l2 = Operations.conditions(l, d);
            //foreach (int i in l2)
            //{
            //    Console.WriteLine(i);
            //}
            //Console.WriteLine(" ======================================= ");
            //List<string> str = new List<string>() { "Ahmed","Ali","Mona","MOhamed"};
            //str=Operations.conditions(str, Conditions.LengthMore5);
            //foreach (string i in str)
            //{
            //    Console.WriteLine(i);
            //}
            Console.WriteLine(" ================================================ ");
            List<string> str = new List<string>() { "Ahmed","Ali","Mona","MOhamed"};
            List<int> l = new List<int>{4,54,123,563,4,121,6436,5,321};
            SortAnyType<int,int,bool> d;
            d = BubbleSort.GrSort;
            BubbleSort.Sort(l, d);
            foreach(int i in l)
            {
                Console.WriteLine(i);
            }
            Console.WriteLine(" --------------------------- ");
            SortAnyType<string, string, bool> d2;
            d2 = BubbleSort.MoreLength;
            BubbleSort.Sort(str, d2);
            foreach (string i in str)
            {
                Console.WriteLine(i);
            }


        }
    }
}
