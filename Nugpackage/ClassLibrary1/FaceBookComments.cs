using Humanizer;

namespace ClassLibrary1
{
   public class FaceBookComments
    {
        public string Owner { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; }

        public override string ToString()
        {
            return $"Owner : {Owner} \n \t\t\t\t  Content : {Content}\n" +
                $"\t\t\t\t\t\t\t\t {CreatedAt.Humanize()}";
        }
    }
}