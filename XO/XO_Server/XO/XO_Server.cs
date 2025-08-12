using System.Diagnostics;
using System.Net;
using System.Net.Security;
using System.Threading.Tasks;

public class XO_Multiplayer_Server
{
    // participants
    private My_TCP_Server_Multiple Server = null;

    // loop speed control
    private FPS_Limiter Fps;

    // who is x and o
    char Player1_char, Player2_char;
    const string Player1_name = "player1";
    const string Player2_name = "player2";
    string Current_turn = Player1_name; // hold player not char 

    // Functions -----------------------------------

    // cons and des
    public XO_Multiplayer_Server()
    {
        // init server and clients
        Server = new My_TCP_Server_Multiple(IPAddress.Loopback, 9000);

        Fps = new FPS_Limiter(30);
    }

    // connection based
    public bool Connect_Players()
    {
        // start reciving
        Server.Start();

        // wait message
        Console.WriteLine("Server : Waiting for Players to connect");
        Console.WriteLine("Server : IP addr = " + IPAddress.Loopback);

        // wait for players
        Server.Accept_Clients(Player1_name);
        Server.Accept_Clients(Player2_name);

        // sleep for some time
        Thread.Sleep(40_000);

        // stop reciving
        Server.Stop();

        // if players not available
        if (!Server.Client_Exists(Player1_name)
        || !Server.Client_Exists(Player2_name))
        {
            Console.WriteLine("All player not connected");
            return false;
        }

        // confrim that connected
        Console.WriteLine("Server : Players connected");
        return true;
    }

    private void Randomize()
    {
        Random Rand = new Random();

        // set char accordingly
        if (Rand.Next() % 2 == 0)
        {
            Player1_char = 'x';
            Player2_char = 'o';
        }

        else
        {
            Player1_char = 'o';
            Player2_char = 'x';
        }

        // set initial starting turn
        Current_turn = Player1_char == 'x' ? Player1_name : Player2_name;

        // send them their chars
        Server.Send<char>(Player1_char, Player1_name);
        Server.Send<char>(Player2_char, Player2_name);
    }

    public void Play()
    {
        // random char for players
        Randomize();

        while (true)
        {
            if (Current_turn == Player1_name)
            {
                Server.Send<byte>(Server.Recive<byte>(Player1_name), Player2_name);
                Current_turn = Player2_name;
            }

            else
            {
                Server.Send<byte>(Server.Recive<byte>(Player2_name), Player1_name);
                Current_turn = Player1_name;
            }

            Fps.Limit();
        }
    }
}