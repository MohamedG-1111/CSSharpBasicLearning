using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventHandler
{
    internal class YoutubeChannel
    {
       public string Name { get; set; }
       public event EventHandler<VideoInfo> VideoUploaded;
        public void UploadVideo()
        {
            VideoInfo video = new VideoInfo();

            Console.Write("Enter video title: ");
            video.Title = Console.ReadLine();

            Console.Write("Enter video description: ");
            video.Description = Console.ReadLine();

            Console.Write("Enter video duration in minutes: ");
            if (double.TryParse(Console.ReadLine(), out double minutes))
            {
                video.TimeSpan = TimeSpan.FromMinutes(minutes);
            }
            else
            {
                Console.WriteLine("Invalid duration. Setting to 0.");
                video.TimeSpan = TimeSpan.Zero;
            }

            onFireVideoUploaded(video);
        }


        protected virtual void onFireVideoUploaded(VideoInfo e)
        {
            VideoUploaded?.Invoke(this, e); 
        }
    }
}
