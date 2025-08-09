using ClassLibrary1;
namespace ProjectOne
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<FaceBookComments> comments = new List<FaceBookComments>
        {
            new FaceBookComments { Owner = "Mohamed", Content = "Great post!", CreatedAt = DateTime.Now.AddMinutes(-10) },
            new FaceBookComments { Owner = "Sarah", Content = "Thanks for sharing!", CreatedAt = DateTime.Now.AddHours(-1) },
            new FaceBookComments { Owner = "Ali", Content = "Very useful info.", CreatedAt = DateTime.Now.AddDays(-10) },
            new FaceBookComments { Owner = "Mona", Content = "I totally agree!", CreatedAt = DateTime.Now.AddMinutes(-30) },
            new FaceBookComments { Owner = "Ahmed", Content = "Can you explain more?", CreatedAt = DateTime.Now.AddYears(-90) },
        };

            foreach (var comment in comments)
            {
                Console.WriteLine(comment);
                Console.WriteLine("-----------------------------");
            }
        }
    
    }
}
