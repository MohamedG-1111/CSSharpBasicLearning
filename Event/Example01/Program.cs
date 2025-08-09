namespace Example01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Fire f=new Fire("Fire at class 2/2");
            f.OnFireHandler+=Gate.OpenGate;
            f.OnFireHandler += Ambulance.SendMsg;
            f.StartFire();


        }
    }
}
