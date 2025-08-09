using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmallProject
{
    internal class Motorcycle:Vehicle ,IDrivable
    {
        public override void start()
        {
            Console.WriteLine("Motorcycle Start");
        }
        public void Drive()
        {
            Console.WriteLine("Motorcycle Driving");
        }
    }
}
