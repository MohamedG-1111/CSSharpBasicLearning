using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface
{
    internal interface Itype
    {
        public void MyFuncDefault()
        {
            Console.WriteLine("Hello World");
        }
        public void DoSomeThing();
        public int MyProperty {  get; set; }    
      
    }
}
