using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventHandler
{
    internal class Suscriber
    {
       public Suscriber() { }

        public string name { get; set; }
        public void suscriber(YoutubeChannel yt)
        {
            yt.VideoUploaded += SendVideo;
        }
        public void SendVideo(object sender,VideoInfo e)
        {
            if(sender is YoutubeChannel yt)
            {
                Console.WriteLine($"New Video from {yt.Name} , With Title {e.Title} , " +
                    $"Description {e.Description} , at {e.DateTime} Length {e.TimeSpan}");
            }
            Console.WriteLine(" ============================== ");
        }
    }
}
