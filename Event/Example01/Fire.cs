using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Example01
{
    public delegate void FireHandleEvent(string msg);
    internal class Fire
    {
        public event FireHandleEvent OnFireHandler;
        public Fire() { }
        public string msg { get; set; } 
        public Fire(string msg)
        {
            this.msg = msg; 
        }
        public void StartFire()
        {
            OnFireHandler.Invoke(msg);
        }
    }
}
