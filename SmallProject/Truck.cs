using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmallProject
{
    internal class Truck:Vehicle,IDrivable,ILoadable
    {
        public override void start()
        {
            Console.WriteLine("Truck Start");
        }
        public void Drive()
        {
            Console.WriteLine("Truck Driving");
        }
        public void LoadCargo(int weight)
        {
            Console.WriteLine($"Truck Loading {weight}");
        }
    }
}
