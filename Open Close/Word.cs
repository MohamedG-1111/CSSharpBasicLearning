using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Open_Close
{
    // ✅ Extension added to legacy code without modifying the
    // original implementation.
    // This follows the Open/Closed Principle.
    internal class Word : IReportGeneratorStragy
    {
        public void GenerateReport()
        {
            Console.WriteLine("Generating Word Report...");
        }
    }
}

