using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventHandler
{
    internal class VideoInfo:EventArgs
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DateTime { get => DateTime.Now; }

        public TimeSpan TimeSpan { get; set; }

        public VideoInfo() { }
    }
}
