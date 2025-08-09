using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DelegateWithGeneric
{
    public delegate bool FindConditions<T>(T item);

    public class Operations
    {
        public  static List<T> conditions<T>(List<T>items, FindConditions<T> d)
        {
            List<T> result = new List<T>();
             for (int i = 0;i<items.Count;i++)
            {
                if (d(items[i]) == true)
                    result.Add(items[i]);
            }

            return result;
        }
    }
    public static class Conditions
    {
        public static bool IsEven(int x) => x % 2 == 0;
        public static bool IsOdd(int x) => x % 2 == 1;
        public static bool IsMore7(int x) => x >=7 ;
        public static bool LengthMore5(string str) => str.Length >= 5;
    }
    
}
