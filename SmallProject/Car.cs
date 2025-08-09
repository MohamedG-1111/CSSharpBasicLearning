using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmallProject
{
    internal class Car : Vehicle , IDrivable
    {
        public override void start()
        {
            Console.WriteLine("Car Start");
        }
        public  void Drive()
        {
            Console.WriteLine("Car Driving");
        }

    }
}
