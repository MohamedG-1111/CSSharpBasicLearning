using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmallProject
{
    public abstract class Vehicle
    {
        /* | - Brand: string     |             │
            | - Model: string     |             │
            | - Year: int  */
        private string _brand;
        private string _model;
        private int _year;
        public string Brand { get { return _brand; } set { _brand = value; } }
        public string Model { get { return _model; } set { _model = value; } }
        
        public int Year { get { return _year; } set { _year = value; } }
        public abstract void start();
        public virtual void ShowInfo()
        {
            Console.WriteLine($"Brand {Brand}  | Model {Model}  | Year {Year}");
        }
    }
}
