using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ExtensionsMethod
{
    internal static class DateTimeHelper
    {
       public static bool IsWeekend(DateTime date)
        {
            return date.DayOfWeek==DayOfWeek.Friday || date.DayOfWeek==DayOfWeek.Saturday ;
        }
        public static bool IsWeekDayWork(DateTime date)
        {
            return !IsWeekend(date);
        }
    }
}
