namespace EventHandler
{
    internal class Program
    {
        static void Main(string[] args)
        {
            YoutubeChannel channel01 = new YoutubeChannel() { Name = "ITI"};
            Suscriber suscriber01 = new Suscriber();
            suscriber01.suscriber(channel01);
            channel01.UploadVideo();
            Console.WriteLine(" ================================= ");
            YoutubeChannel channel02 = new YoutubeChannel() { Name="piece of cake"};
            Suscriber suscriber02 = new Suscriber();
            suscriber02.suscriber(channel02);
            channel02.UploadVideo();
        }
    }
}
