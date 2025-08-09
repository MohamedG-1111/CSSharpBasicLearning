namespace Open_Close
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IReportGeneratorStragy s = new PDF();
            GeneratorReportProcessing generate=new GeneratorReportProcessing(s);
            generate.GenerateReport();
            s = new Word();
             generate = new GeneratorReportProcessing(s);
            generate.GenerateReport();
            s = new Excel();
            generate = new GeneratorReportProcessing(s);
            generate.GenerateReport();

        }
    }
}
