namespace records2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Point p1 = new Point()
            {
                X = 3,
                Y = 4
            };
            Point p2 = new Point()
            {
                X = 3,
                Y = 4
            };
            Console.WriteLine(p1==p2);
            Console.WriteLine(p1.Equals(p2));
            Console.WriteLine(p1.GetHashCode());
            Console.WriteLine(p2.GetHashCode());
            Console.WriteLine(p1);
            Console.WriteLine(p2);
            //p1.Y = 30;
            Console.WriteLine(p1);
        }
    }
    public record Point
    {
        // override object equal
        // implement IEquatable<Point>
        // override object GetHashCode
        // override == , !=
        // override ToString()

        public Point() { }
        public int X { get; init; }
        public int Y { get; init; }
        public Point(int x, int y)
        {
            X = x;
            Y = y;
        }
      
    }
}
