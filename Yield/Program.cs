namespace Yield
{
    internal class Program
    {
        static void Main(string[] args)
        {
            foreach(var item in GenerateV1())
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("-----------------------------");
            foreach (var item in GenerateV2())
            {
                Console.WriteLine(item);
            }
        }

       public static IEnumerable<int> GenerateV1()
        {
            return new[] { 1, 2, 3 };
            //  The whole array is created instantly
            // All the elements are stored in memory before you start using them.
        }
        public static IEnumerable<int> GenerateV2()
        {

            yield return 1;
            yield return 2;
            yield return 3;
            /*
The method returns one value at a time using `yield return`.
It pauses after each value and resumes when the next value is requested.
This allows values to be generated lazily, not all at once.
             */

        }
    }
   
}
