using System.Reflection;

namespace Assemblies
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var type = typeof(Program);
            var assembly = type.Assembly;
            Console.WriteLine(assembly.FullName);
            Console.WriteLine(assembly.Location);
            Console.WriteLine(assembly.GetName().Name);
            Console.WriteLine(assembly.GetName().Version);
            Console.WriteLine(assembly.GetName().GetPublicKeyToken()?.Length);
            Console.WriteLine(assembly.GetName()?.CodeBase);
            var stream = assembly.GetManifestResourceStream(type, "Data.jsconfig1.json");
            // var data=new BinaryReader(stream!).ReadBytes((int)stream!.Length);
            //for(int i = 0; i < data.Length; i++)
            //{
            //    Console.Write((char)data[i]);
            //    Thread.Sleep(10);
            //}
            Console.WriteLine(stream);

            Console.WriteLine("=========================");
            //Another way to print
             var fileBytes=new Byte[stream.Length];
             stream.Read(fileBytes);
            for(int i = 0;i < fileBytes.Length; i++)
            {
                Console.Write((char)fileBytes[i]);
                Thread.Sleep(10);
            }
        }
    }
    class Employee
    {

    }
}
