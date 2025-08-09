
using System.Diagnostics;

namespace Attributes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Updates[] update = [new Updates(1,"Security"), new Updates(3,"Security2")];
            ManageUpdates.InstallUpdates(update);
            //ManageUpdates.DownloadsUpdates(update);

        }
    }
    [DebuggerDisplay("num :{num} || Update {Update}")]
    class Updates
    {
        public string Update { get; set; }
        public int num {  get; set; }
        public Updates() { }
        public Updates(int num,string update)
        {
            this.Update = update;
            this.num = num;
        }
        public override string ToString()
        {
            return $"No {num} , Update {Update}";
            
        }
    }
    class ManageUpdates
    {
        public ManageUpdates() { }
        ObsoleteAttribute abs = new ObsoleteAttribute("This Message will not use at next release \n",false);// Warming

        //[asb]
        [Obsolete("This Message will not use at next release ",false)]
        public static void DownloadsUpdates(Updates[] updates)
        {
            Console.WriteLine("DownLoading : \n");
            foreach (var update in updates)
            {
                Console.WriteLine($"   DownLoading : {update.Update}");
            }
        }
        public static void InstallUpdates(Updates[] updates)
        {
            Console.WriteLine("Installing : \n");
            foreach (var update in updates)
            {
                Console.WriteLine($"    Installing : {update.Update}");
            }
        }

    }
}
