namespace CustomExceptions
{
    /*validates user registration data using a custom exception called UserRegisterException, checking for empty names, short names, and age restrictions.
It demonstrates using multiple constructors to throw specific error messages.
Swallowing exceptions means catching errors without handling or logging them, which can hide bugs and make debugging difficult.*/
    internal class Program
    {
         public static void func1(string name,int age)
        {
            if(name=="")
                throw new UserRegisterException();
            if(name.Length < 3)
                throw new UserRegisterException("Length more than 3 character");
            if(age < 18)
                throw new UserRegisterException("Age More Than 18");
        }
        static void Main(string[] args)
        {
            string name = "Mohamed";
            int age = 16;
            try
            {
                func1(name, age);
            }catch(Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }
    }
}
public class UserRegisterException : Exception
{
    public string UserName { get; set; }
    public string Age { get; set; }
    public UserRegisterException() : base("UserName should not Null") { }
    public UserRegisterException(string msg)
        : base(msg) { }


}
