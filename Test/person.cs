using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace test
{
    internal class person
    {
        private int id;
        private string name;
        public person(int id, string name)
        {
            this.id = id;
            this.name = name;
        }
        public person(string name) : this(100, "Mohamed")
        {

        }
        public person()
        {
            Console.WriteLine("Constructor");
        }
         ~person()
        {
            Console.WriteLine("Destructor");
        }




    }
}
