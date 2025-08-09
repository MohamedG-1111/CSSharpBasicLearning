using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Example01
{
    internal class Gate
    {
        public Gate() { }
        public static void OpenGate(string msg)
        {
            Console.WriteLine($"Open Gate ,{msg}");
        }
    }
}
