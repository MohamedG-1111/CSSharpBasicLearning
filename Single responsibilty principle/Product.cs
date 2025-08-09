using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Single_responsibilty_principle
{
    internal class Product
    {
        public void AddProduct() { Console.WriteLine("Product added."); }

        public void RemoveProduct() { Console.WriteLine("Product removed."); }
    }
}
