namespace DelegatesIdea
{
    internal class Program
    {
        
        static void Main(string[] args)
        {
            int[] items = { 220, 48, 23, 50, 6, 29, 61, 32, 0, 45, 42314, 4305 };
            Predicate<int> op;
            op = Filter.IsEven;
            Console.WriteLine(op(44));
            for (int i = 0; i < items.Length; i++)
            {
                //if (Op.calu(items[i],  deletgate (int x) {return x % 2 == 0;} ))
                //if (Op.calu(items[i],   (int x)  => x % 2 == 0 ))
                
                if (Op.calu(items[i],   x  => x % 2 == 0 ))
                {
                    Console.WriteLine(items[i] + "= > IsEven");
                }
            }

        }
    }
    public class Filter
    {
        public static bool IsEven(int x) => x % 2 == 0; 
        public static bool IsOdd(int x) => x % 2 == 1; 
        public static bool IsMore5(int x) => x > 5; 
        public static bool IsLess5(int x) => x < 5;
        public static bool IsFloat(object x) => x.GetType() == typeof(float);

    }
    public static class Op
    {
        public static bool calu(int x,Predicate<int> p)
        {
           return p(x);
        }
    }
}
