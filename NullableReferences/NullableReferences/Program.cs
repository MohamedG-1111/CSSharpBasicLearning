namespace NullableReferences
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string name = null!;
            Console.WriteLine(GetLength(name));
        }
        public static bool GetLength(string? name)
        {
            //return name?.Length>10;
            if(name == null)
                 return false;
            return name.Length > 10;

        }
    }
}
