namespace ExtensionsMethod
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DateTime dt=DateTime.Now;
            // Console.WriteLine($"DateTime : {dt}");
            // DateTime dt2 = DateTime.Now;
            // Console.WriteLine($"DateTime : {dt2.ToString("yyyy-MM-dd hh:mm:ss tt")}");
            //Console.WriteLine(string.Format("DateTime : {0:yyyy-MM-dd hh:mm:ss tt}", dt2));
            // Console.WriteLine(" ============================================= ");
            // DateTimeOffset dts = DateTimeOffset.Now;
            // Console.WriteLine(dts);

            //  dts = DateTimeOffset.UtcNow;
            // Console.WriteLine(dts);
            // Console.WriteLine(" ================================== ");
            Console.WriteLine(dt);
            dt = dt.Add(new TimeSpan(5, 4, 12, 12));
            Console.WriteLine(DateTimeHelper.IsWeekend(dt));
            Console.WriteLine(DateTimeHelper.IsWeekDayWork(dt));
            Console.WriteLine(dt);

            // Using extension methods 
            Console.WriteLine("\n\nUsing extension methods  \n\n");
            Console.WriteLine(dt.IsWeekend());
            Console.WriteLine(dt.IsWeekDayWork("Happy Day"));
            Console.WriteLine(" --------------------------------- ");
            // Anather way to Call
            Console.WriteLine(ExtensionsMethod.IsWeekend(dt));
            Console.WriteLine(ExtensionsMethod.IsWeekDayWork(dt,"Happy Day"));
            Console.WriteLine("\nComparsion DateTimes ");
            dt=DateTime.Now;
            DateTime dt2 = new DateTime(2021, 2, 15, 5, 23, 12);
            Console.WriteLine(dt2.CompareTo(dt));

        }
    }
}
