using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace linkedList
{
    internal class Program
    {
        static void Main(string[] args)
        {
          
            var lesson1 = new YtVideos { Id = 120, Title = "C# Basics", time = new TimeSpan(0, 15, 30) };
            var lesson2 = new YtVideos { Id = 240, Title = "Object-Oriented Programming", time = new TimeSpan(0, 20, 45) };
            var lesson3 = new YtVideos { Id = 360, Title = "LINQ in Depth", time = new TimeSpan(0, 18, 10) };
            var lesson4 = new YtVideos { Id = 480, Title = "Entity Framework Core", time = new TimeSpan(0, 25, 5) };
            var lesson5 = new YtVideos { Id = 600, Title = "Asynchronous Programming in C#", time = new TimeSpan(0, 22, 55) };
            List<YtVideos> videos = new List<YtVideos>
            {
                lesson1 , lesson2 , lesson3 , lesson4 , lesson5
            };
            //YtVideos.print("C# Travk ", videos);
            LinkedList<YtVideos> LinkedList = new LinkedList<YtVideos>(videos);
            foreach (YtVideos v in LinkedList)
            {
                Console.WriteLine(v);
            }
            Console.WriteLine(" =============================================== ");
            //var value = new YtVideos { Id = 600, Title = "Loop", time = new TimeSpan(0, 22, 55) };
            //var node = new LinkedListNode<YtVideos>(value);
            //LinkedList.AddAfter(LinkedList.Last, node);
            //var value2 = new YtVideos { Id = 600, Title = "IF", time = new TimeSpan(0, 22, 55) };

            //var node2 = new LinkedListNode<YtVideos>(value2);
            //LinkedList.AddAfter(node, node2);
            //-------------------------------------
            //Add list using Linkelist
            LinkedList<YtVideos> LinkedList2 = new LinkedList<YtVideos>();
            LinkedList2.AddFirst(lesson1 );
            LinkedList2.AddAfter(LinkedList2.First,lesson2);
            LinkedList2.AddAfter(LinkedList2.First.Next,lesson3);
            LinkedList2.AddBefore(LinkedList2.Last,lesson4);
            LinkedList2.AddLast(lesson5 );
            foreach (YtVideos v in LinkedList2)
            {
                Console.WriteLine(v);
            }
            //Console.WriteLine(LinkedList[0]); //Cannot apply indexing with [] to an expression of type 'LinkedList<YtVideos>'

        }
    }
    class  YtVideos
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public TimeSpan time { get; set; }
        public override string ToString()
        {
            return $"Title {Title} , TimeSpan {time} \t\nhttps://www.youtube.com/watch?v=A0Jxt45qxk8&t={Id}\n";
        }
        public static void print(string msg,List<YtVideos> l)
        {
            Console.WriteLine($"Playlist Name {msg}");
            foreach (YtVideos v in l)
            {
               
                Console.WriteLine($"\t\tTitle {v.Title} , TimeSpan {v.time} \t\n\t\t\t\thttps://www.youtube.com/watch?v=A0Jxt45qxk8&t={v.Id}");
            }
        }
    }
}
