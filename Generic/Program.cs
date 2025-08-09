using System.Runtime.InteropServices;
using static Generic.Program;

namespace Generic
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(Helper<bool>.sum(true, false));
          


        }
      public class Helper<T>
        {
            public static T sum(T x, T y) => (dynamic)x + (dynamic)y;
        }

    }
}
