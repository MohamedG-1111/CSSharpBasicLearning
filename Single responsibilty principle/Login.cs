using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Single_responsibilty_principle
{
    internal class Login
    {
        public void AuthenticateUser() { Console.WriteLine("User authenticated."); }

        public void LogActivity() { Console.WriteLine("Activity logged."); }
    }
}
