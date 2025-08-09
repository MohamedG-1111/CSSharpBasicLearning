using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Example01
{
    internal class Ambulance
    {
        public Ambulance() { }
        public static void SendMsg(string msg)
        {
            Console.WriteLine($"Ambulance sent {msg}");
        }
    }
}
