namespace Exceptions
{
    internal class Program
    {
        public static int Divide()
        {
            int x = 2;
            int y = 0;
            return x / y;
        }

        public static int GetElement(int[]arr)
        {
            arr=new int[3] {2,4,2};
            return arr[3];
        }
        public static void Func1()
        {
            int[] arr = new int[3] { 3, 4, 5 };

            Divide(); // throws an exception and stops the execution of the block
            GetElement(arr);
        }
        static void Main(string[] args)
        {
            try
            {
                Func1();
            }
            catch(DivideByZeroException ex)
                {
                Console.WriteLine($"{ex.Message}");
                }
            catch(IndexOutOfRangeException ex)
            {
                Console.WriteLine($"{ex.Message}");
                
            }
        }
    }
}
