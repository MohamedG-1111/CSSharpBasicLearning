using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Open_Close
{
    internal class GeneratorReportProcessing
    {
        private IReportGeneratorStragy reportGenerator;
        public GeneratorReportProcessing(IReportGeneratorStragy ReportGenerator)
        {
            reportGenerator= ReportGenerator;
        }
        public void GenerateReport()
        {
            reportGenerator.GenerateReport();
        }
    }
}
