using System.Net;

public static class Program
{
    public static void Main(string[] args)
    {
        // create client
        XO_Multiplayer_Client Client = new XO_Multiplayer_Client();

        // helpers
        FPS_Limiter Fps = new FPS_Limiter(40);
        Console.Clear();

        string IP_addr = Console.ReadLine();
        IP_addr = IP_addr.Length < 2 ? IPAddress.Loopback.ToString() : IP_addr;

        // try to connect to server
        if (!Client.Connect(IP_addr, 9000, "X"))
            return;

        // start playing
        Client.Play();

    }
}