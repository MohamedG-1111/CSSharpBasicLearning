namespace EventEx01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Ball ball = new Ball();
            ball.location = new Location() { x = 40, y = 50, z = 100 };
            Console.WriteLine(ball);
            List<Player> list = new List<Player>() {
           new Player() { Name = "Ahmed", Team = "Al Ahly" },
            new Player() { Name = "Mohamed", Team = "Zamalek" },
            new Player() { Name = "Youssef", Team = "Pyramids" },
             new Player() { Name = "Karim", Team = "Future" },
             new Player() { Name = "Omar", Team = "Al Masry" },
                };
            List<Refree> refreesList = new List<Refree>
            {
                  new Refree() { Name ="Moustaf"}

            };
            foreach(Player player in list)
            {
                // registertation
                ball.BallLocationChanage += player.Run;
            }
            foreach (Refree refree in refreesList)
            {
                ball.BallLocationChanage += refree.Lock;
            }

            ball.location = new Location() { x = 60, y = 50, z = 100 };
            ball.BallLocationChanage -= list[0].Run;
            // deregistertation
            Console.WriteLine("-------After Substructing---------------- ");
            ball.location = new Location() { x = 60, y = 500, z = 500 };
            Console.WriteLine(" **************************************** ");
           

        }
    }
}
