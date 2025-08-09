using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventEx01
{
    internal class Player
    {
        public Player() { }
        public string Name { get; set; }
        public string Team { get; set; }
        // v1
        //public void Run()
        //{
        //    Console.WriteLine($"Player : {Name} is Running");
        //}
        //v2
        public void Run( Location l)
        {
            Console.WriteLine($"Player : {Name} is Running towards {l}");
        }
        public string getInfo(Player p)
        {
            return $"Name : {Name} , Team : {Team}";
        }
    }
}
