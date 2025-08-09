using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DelegateWithGeneric
{
    public delegate T3 SortAnyType< in T1, in T2, out T3>(T1 item1, T2 item2);
    internal class BubbleSort
    {
        public static void Sort<T>(List<T>items, SortAnyType<T,T,bool> d )
        {
            for( int i = 0;i<items.Count;i++ )
            {
                for( int j = 0; j < items.Count - 1 - i; j++)
                {
                    if (d(items[j], items[j + 1]) == true)
                    {
                        T temp = items[j];
                        items[j] = items[j + 1];
                        items[j + 1] = temp;
                    }
                        
                }
                
            }

        }
        // public static void Swap<T>(ref T item1,ref T item2)
        //{
        //    T temp=item1;
        //    item1=item2;
        //    item2=temp;
        //}
        public static bool GrSort(int i, int j) => i > j;
        public static bool LsSort(int i, int j) => i < j;
        public static bool MoreLength(string i, string j) => i.Length > j.Length;

    }
}
