using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExtensionOne
{
    internal class EntryPoint
    {
        public static void PrintInfo(string name,int age)
        {
            Console.WriteLine($"------Name : {name} , Age : {age}");
        }
    }
}
