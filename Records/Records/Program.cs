namespace Records
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Point p1 = new Point()
            {
                X = 3,
                Y = 5
            };
            //p1.X = 30;//ERROR = > Init-only property or indexer 'Point.X' can only be assigned in an object initializer, or on 'this' or 'base' in an instance constructor or an 'init' accessor.
            Console.WriteLine(p1);
        }

    }
   public class Point
    {
       public Point() { }
        public int X { get; init; }
        public int Y { get; init; }
        public Point(int x, int y)
        {
            X = x;
            Y = y;
        }
        public override string ToString()
        {
            return $"X : {X} , Y : {Y}";
        }
    }
}
