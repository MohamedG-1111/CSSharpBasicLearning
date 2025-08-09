namespace Inheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region abstract
            //var a = new Eagle();
            //// a.Move();
            //var e=new Eagle();
            //e.fly();
            //e.fly();
            #region Upcasting
            //a = e;
            //a.Move();
            //Console.WriteLine(e is Aminal);
            #endregion
            #region DownCasting
            //var aa = new Eagle();
            //var ee = new Eagle();
            //ee = aa;
            //ee.Move();
            //ee.fly();
            //Console.WriteLine(ee is Aminal);
            #endregion
            //Console.WriteLine(a.ToString());
            //Console.WriteLine(a.GetType());
            #endregion
            #region ConstructorInheritance
            //var x = new SubClass(3);
            //x.print();
            #endregion


        }
    }
    #region AbstractClass
    public abstract class Aminal
    {
        public virtual void Move()
        {
            Console.WriteLine("Moving");
        }
        public abstract void SayHello();
        public void SomeThing()
        {
            Console.WriteLine("Do SomeThing");
        }
        public virtual void MakeThing()
        {
            Console.WriteLine("Ënd");
        }
    }
    class Eagle : Aminal
    {
        public sealed override void MakeThing()
        {
            base.MakeThing();
        }
        public override void Move()
        {
            Console.WriteLine("Eagle Moving");
        }
        public override void SayHello()
        {
            Console.WriteLine("Eagle , Hello");
        }
        public void fly()
        {
            Console.WriteLine("Flying");
        }
        public override string ToString()
        {
            return "Hello from Eagle";
        }
    }
    //class b: Eagle
    //{
    //    //public override void MakeThing()
    //    //{
    //    //    //'b.MakeThing()': cannot override inherited member
    //    //    'Eagle.MakeThing()' because it is sealed
    //    //}
    //}
    #endregion
    #region  ConstructorInheritance
    class Base
    {
        private int value;
        public Base()
        {
            
        }
        public Base(int x)
        {
            this.value = x;
        }
        public void print()
        {
            Console.WriteLine(this.value);
        }

    }
    class SubClass : Base
    {
        public SubClass()
        {
            
        }
        public SubClass(int y):base(y)
        {
             // Constructor doesn't 
        }
     
    }
    #endregion
}
