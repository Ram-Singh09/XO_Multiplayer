using System.Data;
using System.Diagnostics;
using System.Net;
using System.Threading.Tasks;

public class XO_Multiplayer_Client
{
    // components
    private My_TCP_Client Client = null;
    private XO_Game Game;

    // client name
    string Client_name = null;
    char My_char = '_';

    // conditions
    bool My_turn = false;

    // Functions ----------------------------------

    // cons and des
    public XO_Multiplayer_Client()
    {
        // create client side connection and game 
        Client = new My_TCP_Client();
        Game = new XO_Game();
    }

    // connection
    public bool Connect(string Addr, int aPort, string aClient_name)
    {
        // store info
        Client_name = aClient_name;

        // try to connect
        Client.Connect_To(Addr, aPort, aClient_name);

        // wait for players to join
        Thread.Sleep(25_000);

        // return if connected
        if (Client.Is_Connected())
        {
            Console.WriteLine("Connected to Server");
            return true;
        }

        // mark false if not connected
        Console.WriteLine("Cannot connect to server");

        // stop trying to connect
        Client.Disconnect();
        return false;

    }

    public void Get_My_Char()
    {
        // get char 
        My_char = Client.Recive<char>();

        // set initial turn
        My_turn = My_char == 'x';
    }

    public void Play()
    {
        // char for this player
        Get_My_Char();

        // initial board
        Game.Print_Board();
        Console.WriteLine("\nyour char is  = " + My_char);

        byte Input_index = 0;
        char Oppoent_char = My_char == 'x' ? 'o' : 'x';

        // start game
        while (true)
        {
            // check for winner
            if (Game.Get_Winner())
                break;

            // this player turn ---------------------------------
            if (My_turn)
            {
                // take input
                Console.WriteLine("\nGive index for placing " + My_char);
                Input_index = byte.Parse(Console.ReadLine());

                // repeat turn if wrong input
                if (!Game.Input_Index(My_char, Input_index))
                    continue;

                // send player input to server
                Client.Send<byte>(Input_index);

                // switch turn to opponent
                My_turn = !My_turn;
            }

            // opponent turn -------------------------------
            else
            {
                // take input from there
                Input_index = Client.Recive<byte>();

                // set char in place
                Game.Input_Index(Oppoent_char, Input_index);

                // switch turn
                My_turn = !My_turn;
            }

            // show board
            Game.Print_Board();
        }
    }
}
