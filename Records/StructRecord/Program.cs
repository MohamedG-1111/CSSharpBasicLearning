namespace StructRecord
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Point p1 = new Point(2, 5);
            //Console.WriteLine(p1);
            //p1.X = 9;
            //Console.WriteLine(p1);
            Console.WriteLine("----------After Add Readonly ---------------------");
            Point p2 = new Point(7, 9);
            //    Console.WriteLine(p2);
            //    p2.X = 4; // Error
            //    Console.WriteLine(p2);
            Console.WriteLine(" ---------------- Using With Expreesion ---------------");
            var p3 = p2 with { X = 0 };
            Console.WriteLine(p3);

        }
    }
    readonly record  struct Point(int X,int Y);

}
