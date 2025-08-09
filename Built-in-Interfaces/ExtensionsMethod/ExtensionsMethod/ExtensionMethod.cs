using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ExtensionsMethod
{
    internal static class ExtensionsMethod
    {
       public static bool IsWeekend(this DateTime date,string s="Happy Day")
        {
            Console.WriteLine(s);
            return date.DayOfWeek==DayOfWeek.Friday || date.DayOfWeek==DayOfWeek.Saturday ;
        }
        public static bool IsWeekDayWork(this DateTime date,string s)
        {
            return !IsWeekend(date, s);
        }
    }
}
