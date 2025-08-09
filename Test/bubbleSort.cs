using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace test
{

    //public delegate int MathOperation(int x, int y);
    internal class Operations
    {

        public static void cacul(int x, int y, Func<int, int , int> op)
        {
            Console.WriteLine(op(x,y));
        }
        public static int Add(int x, int y)
        {
            return x + y;
        }
        public static int Substract(int x, int y)
        {
            return x  - y;
        }
        public static int Multiple(int x, int y)
        {
            return x * y;
        }
        public static int Divide(int x, int y)
        {
            return x /  y;
        }

       

    }
}


//public static void sortItem(int[] items, functionDtlCom dl)
//{
//    for (int i = 0; i < items.Length; i++)
//        for (int j = 0; j < items.Length - i - 1; j++)
//            if (dl?.Invoke(items[j], items[j + 1]) == true)
//                swap(ref items[j], ref items[j + 1]);
//}
//public static bool Compless(int x, int y) => x > y;
//public static bool CompGre(int x, int y) => x < y;
//public static bool CompAbs(int x, int y) => Math.Abs(x) > Math.Abs(y);

//public static void swap(ref int x, ref int y)
//{
//    int temp = x;
//    x = y;
//    y = temp;
//}