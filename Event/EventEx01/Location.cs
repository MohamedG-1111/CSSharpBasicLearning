using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace EventEx01
{
    internal struct Location
    {
        public int x { get; set; }
        public int y { get; set; }
        public int z { get; set; }
        public static bool operator==(Location left, Location right)
            => (left.x == right.x) && (left.y == right.y) && (left.z == right.z);
        public static bool operator!=(Location left, Location right)
            => (left.x != right.x) || (left.y != right.y) ||(left.z != right.z);
        public override string ToString()
        {
            return $"{x} , {y} , {z}";
        }

    }
}
