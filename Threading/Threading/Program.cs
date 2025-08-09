using System.Text.RegularExpressions;

namespace Threading
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
        //    var thr1 = new Thread(Batch1);
        //    var thr3  = new Thread(Batch3);
        //    var thr2 = new Thread(Batch2);
        //    thr1.Priority = ThreadPriority.Highest;
        //    thr1.Priority = ThreadPriority.Lowest;

            
        //    thr1.IsBackground = true;   
        //    thr2.IsBackground = true;
        //    thr1.Start();
        //    thr2.Start();
            //Console.WriteLine("Hello");
            var cts=new CancellationTokenSource();
            ThreadPool.QueueUserWorkItem(Batch1, cts.Token);
            ThreadPool.QueueUserWorkItem(Batch2, cts.Token);
            Thread.Sleep(1000);
            cts.Cancel();
            Console.ReadKey();  
        }
    public static object _lock = new object();
    public static void Batch1(object?s)
        {
            Thread.Sleep(100);
            for (int i = 0; i < 1000; i++)
            {
                lock (_lock)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine(i);
                    Console.ForegroundColor = ConsoleColor.White;
                }
            }
    }
        public static void Batch3(object? s)
        {

            for (int i = 0; i < 1000; i++)
            {
                lock (_lock)
                {
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine(i);
                    Console.ForegroundColor = ConsoleColor.White;
                }
            }
        }
        public static void Batch2(object? s)
        {
            Thread.Sleep(100);
            for (int i = 0; i < 1000; i++)
            {
                lock (_lock)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(i);
                    Console.ForegroundColor = ConsoleColor.White;
                }
            }
        }
    }
}
