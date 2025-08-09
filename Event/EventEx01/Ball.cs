using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventEx01
{
    internal class Ball
    {
        public static int Id;
        private Location _location;
        public Ball()
        {
            ++Id;
        }
        public Location location
        {
            get => _location;
            set
            {
                if (_location != value)
                {
                    _location = value;
                    BallLocationChanage?.Invoke(value);
                }
            }
        }
        public override string ToString()
        {
            return $"BallId {Id} Location : {_location}";
        }


        // Event Delcartion Version 1
        //public event Action BallLocationChanage;

        //Event Delcartion Version 2
        public event Action<Location>BallLocationChanage;
        EventHandler
    }
}
