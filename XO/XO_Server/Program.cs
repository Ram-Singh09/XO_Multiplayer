public static class Program
{
    public static void Main(string[] args)
    {
        // create server and confirm
        XO_Multiplayer_Server Server = new XO_Multiplayer_Server();
        Console.WriteLine("Server : Started");

        // helpers
        FPS_Limiter Fps = new FPS_Limiter(40);
        Console.Clear();

        // try to connect players
        if (!Server.Connect_Players())
            return;

        while (true)
        {
            Server.Play();

            break;
        }

    }

}

