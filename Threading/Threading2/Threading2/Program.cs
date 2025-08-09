using System.Diagnostics;

namespace Threading2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine($"Process Id : {Process.GetCurrentProcess().Id} " +
            //    $"Process Name : {Process.GetCurrentProcess().ProcessName}");
            //Console.WriteLine($"Thread Id : {Thread.CurrentThread.ManagedThreadId}");
            //Console.WriteLine($"Proceessor Id : {Thread.GetCurrentProcessorId()}");
            Thread t1 = new Thread(new ThreadStart(Batch1));
            Thread t2 = new Thread(new ThreadStart(Batch2));
            t1.Name = "t1";
            t2.Name = "t2";
           // Console.WriteLine($"T1 : Before : {t1.ThreadState}");
            t1.Start();
           //t1.Join();// استني t1 لحد ما يخلص
           // Console.WriteLine($"t1 : After : {t1.ThreadState}");
            t2.Start();
        }
        public  static void Batch1()
        {
           
            for (int i = 0; i < 10; i++)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Num , {i} , Thread : {Thread.CurrentThread.ManagedThreadId} , " +
                    $"Processor Id : {Thread.GetCurrentProcessorId()} , " +
                    $"Thread Name : {Thread.CurrentThread.Name}");
                //Thread.Sleep(200);
                Console.ForegroundColor= ConsoleColor.White;
            }
        }
    public static void Batch2()
        {
            //Thread.Sleep(1100);
            for (int i = 10; i < 20; i++)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Num , {i} , Thread : {Thread.CurrentThread.ManagedThreadId} , " +
                    $"Processor Id : {Thread.GetCurrentProcessorId()} , " +
                    $"Thread Name : {Thread.CurrentThread.Name}");
                //Thread.Sleep(110);
                Console.ForegroundColor = ConsoleColor.White;
            }
        }
        }
    }

