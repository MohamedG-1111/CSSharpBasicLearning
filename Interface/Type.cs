using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface
{
    internal class Type:Itype
    {
        public void DoSomeThing()
        {
            Console.WriteLine("Do Something ");
        }
        public int MyProperty { get; set; }
        public void SayHello()
        {
            Console.WriteLine("Hello");
        }
    }
}
