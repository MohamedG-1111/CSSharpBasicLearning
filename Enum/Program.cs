using System;
namespace EnumProject
{
    internal class Program
    {
        public enum gender
        {
            male=8,
            female=80
        }

        [Flags]
        public enum Days
        {
            Sunday = 1,      // 0000001
            Monday = 2,      // 0000010
            Tuesday = 4,      // 0000100
            Wednesday = 8,      // 0001000
            Thursday = 16,     // 0010000
            Friday = 32,     // 0100000
            Saturday = 64      // 1000000
        }

        static void Main(string[] args)
        {
            #region SimpleEnum
            // gender g=gender.female;
            //Console.WriteLine(g + " => " + g.GetType());
            //  Console.WriteLine($"{g.ToString()} {(int)g}");
            //foreach(string n in Enum.GetNames(typeof(gender))){
            //      Console.WriteLine($"{n} {n.GetType()}");
            //      Console.WriteLine($"{n} ==>> {(int)Enum.Parse(typeof(gender),n)}");
            ////  }
            //Console.WriteLine(Enum.Parse(typeof(gender), "male"));
            //Enum.TryParse("Male",true,out gender result);
            //Console.WriteLine(result);// if can result=male else 0
            //var x = Enum.Parse(typeof(gender), "male");
            //Console.WriteLine($"{x} | {x.ToString()}  | {x.GetType()} | {(int)x}");
            //foreach(var s in Enum.GetValues(typeof(gender)))
            //{
            //    Console.WriteLine($"{s} {(int)s}");
            //}
            //Console.WriteLine(" ================================ ");
            //foreach(var s in Enum.GetNames(typeof(gender)))
            //{
            //    Console.WriteLine($"{s} {(int)Enum.Parse(typeof(gender),s)}");
            //}
            #endregion

            #region FlagEnum
            //Days weekend = Days.Friday | Days.Saturday; // |
            //Console.WriteLine(weekend);
            //Days w2=weekend&Days.Monday;
            //Console.WriteLine(w2);// 0  check not if Days.Sunday Exist in weekend
            //Days w3 = weekend & Days.Friday;
            //Console.WriteLine(w3);// Friday  check  if Days.Sunday Exist in weekend
            //Console.WriteLine( " -------------------------- ");
            //Days w4=weekend &~ Days.Friday;
            //Console.WriteLine(w4); // Saturday Except Friday from Weekend
            //Console.WriteLine(" ---------------------- ");
            //Days w5=weekend^ Days.Wednesday;
            //Console.WriteLine(w5); // If exist delete else add it

            #endregion
            
        }
    }
}
