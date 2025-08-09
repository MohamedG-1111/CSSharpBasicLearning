namespace PositionalRecords
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Point p1 = new Point(2, 4);
            Point p2 = new Point(2, 4);
            Console.WriteLine(p1.Equals(p2));
            //p1.X = 3; // Positional Record By Default Immutable
            var (x, y) = p1;
            Console.WriteLine($"x : {x} , y : {y}");
            Point p3 = new Point()
            {
                X = 3,
                Y = 4
            }; // Not allowed in this Signature record Point(int X,int Y);
               // but allow in this
                       /*
            record Point(int X,int Y)
   {
     public  Point() : this(0, 0)
       {

       }
   }
            */


        }
    }
    //record Point(int X,int Y);
    record Point(int X,int Y)
    {
      public  Point() : this(0, 0)
        {

        }
    }

}
