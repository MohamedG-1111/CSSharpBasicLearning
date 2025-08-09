using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Open_Close
{
    internal class ReportGenerator
    {
        public void GenerateReport(string reportType)
        {
            if (reportType == "PDF")
            {
                Console.WriteLine("Generating PDF Report...");
            }
            else if (reportType == "Excel")
            {
                Console.WriteLine("Generating Excel Report...");
            }
        }
    }
}
// ❌ Problem: This class violates the Open/Closed Principle.
// Every time a new report type is added, the class must be modified
              //         — which is not ideal.
// ✅ Solution: Use an abstract class or an interface to allow extension
              //               without modifying existing code.

