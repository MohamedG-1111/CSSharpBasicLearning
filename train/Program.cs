namespace train
{
    internal class Program
    {
        static void Main(string[] args)
        {
            D d = new D();
            d.
        }
    }
class A
    {
        public int x = 10;
        protected int y=90;    
        public virtual void print()
        {
            Console.WriteLine("A");
        }
    }
    class B:A
    {
        public void print()
        {
            Console.WriteLine("A");
        }
    }
    class D : B
    {
        D()
        {
            x = 10;
            y = 90;
        }
    }
}
