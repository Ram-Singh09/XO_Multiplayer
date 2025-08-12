using System.Data.SqlTypes;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;

public class My_TCP_Client
{
    // components
    private string Name { get; set; }
    private TcpClient Client;
    public NetworkStream Data_stream;
    private Socket Client_socket;

    // Functions -----------------------------------

    // cons and des
    public My_TCP_Client()
    {
        // create cleint (do not connect stream)
        Client = new TcpClient();

        // init vars
        Data_stream = null;
        Name = null;
    }
    public My_TCP_Client(string aAddr, int aPort, string aName)
    {
        // set name
        Name = aName;

        // create cleint and connect
        Client = new TcpClient(aAddr, aPort);

        // connect stream
        Data_stream = Client.GetStream();
    }
    ~My_TCP_Client() => Client.Dispose();

    // naming
    public void Set_Name(string aName)
    {
        Name = (aName != null && aName.Length > 0) ? aName : "Error - No Name Given";
    }
    public string Get_Name()
    {
        return Name != null ? Name : "Error - No Name Given";
    }

    // connection
    public async Task Connect_To(string aAddr, int aPort, string aName)
    {
        Console.WriteLine("Trying to Connect to server");

        // set name
        Set_Name(aName);

        // error check
        if (aAddr == null || aPort < 0)
        throw new Exception("Invalid IP Address or port for " + aName);

        // wait to connect
        await Client.ConnectAsync(aAddr, aPort);

        // connect
        Data_stream = Client.GetStream();

        // client name
        Name = aName;
    }
    public void Disconnect()
    {
        // close connection 
        try{ Client.Close(); }
        catch (Exception) { }

        // create new var so no error presist
        Client = new TcpClient();
    }

    // data sending and reciving
    public void Send<T>(T aData)
    {
        TCP_Utility.Write_Bytes(TCP_Utility.String_To_Bytes(TCP_Utility.Serialize_To_String<T>(aData)), Data_stream);
    }
    public T Recive<T>()
    {
        return TCP_Utility.Deserialize_From_String<T>(TCP_Utility.Bytes_To_String(TCP_Utility.Read_Bytes(Data_stream)));
    }

    // conditionals
    public bool Is_Connected()
    {
        if (Client == null || !Client.Connected)
            return false;

        try
        {
            // get socket from client
            Client_socket = Client.Client;

            // check for 0 msc if client is available and readable
            return !(Client_socket.Poll(0, SelectMode.SelectRead) &&
            Client_socket.Available == 0);
        }

        catch (SocketException)
        {
            return false;
        }

        catch (ObjectDisposedException)
        {
            return false;
        }

    }

    // used by server to accept client (above func work both way)
    public void Accept_Client(TcpClient aClient, string aName)
    {
        Client = aClient;
        Data_stream = Client.GetStream();
        Name = aName;
    }
}
