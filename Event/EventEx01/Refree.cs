using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventEx01
{
    internal class Refree
    {
        public Refree() { }
        public string Name {  get; set; }
        // v1
        //public void Lock()
        //{
        //    Console.WriteLine($"Refree : {Name} Is Running");
        //}
        // v2
        public void Lock(Location l)
        {
            Console.WriteLine($"Refree : {Name} Is Running .. {l}");
        }
    }
}
