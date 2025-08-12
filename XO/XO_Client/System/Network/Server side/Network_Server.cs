using System.Data.SqlTypes;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;

public class My_TCP_Server_Multiple
{
    // components
    private TcpListener Server = null;
    private Dictionary<string, My_TCP_Client> Clients = null;

    // Functions -------------------------------------

    // cons and des
    public My_TCP_Server_Multiple(IPAddress aAddr, int aPort)
    {
        // create server
        Server = new TcpListener(aAddr, aPort);

        // init vars
        Clients = new Dictionary<string, My_TCP_Client>();
    }
    ~My_TCP_Server_Multiple() => Server.Dispose();

    // connection
    public void Start()
    {
        Server.Start();
    }
    public void Stop()
    {
        Server.Stop();
    }

    // client related
    public async Task Accept_Clients(string aName)
    {
        // dod not reconnect same clinet
        if (Clients.ContainsKey(aName))
            throw new Exception("Cannot accept user with same name");

        if (aName == null)
            throw new Exception("Wrong deletetion of client in server side");

        // add client
        TcpClient Temp = await Server.AcceptTcpClientAsync();

        // add client to list with name
        Clients.Add(aName, new My_TCP_Client());
        Clients[aName].Accept_Client(Temp, aName);
    }
    public void Remove_Client(string aName)
    {
        if (aName == null)
            throw new Exception("Wrong deletetion of client in server side");

        Clients.Remove(aName);
    }

    // data sending and reciving
    public void Send<T>(T aData, string aName)
    {
        TCP_Utility.Write_Bytes(TCP_Utility.String_To_Bytes(TCP_Utility.Serialize_To_String<T>(aData)), Clients[aName].Data_stream);
    }
    public T Recive<T>(string aName)
    {
        return TCP_Utility.Deserialize_From_String<T>(TCP_Utility.Bytes_To_String(TCP_Utility.Read_Bytes(Clients[aName].Data_stream)));
    }

    public int Get_Clients_Count()
    {
        return Clients.Count;
    }
    public My_TCP_Client Get_Client(string aName)
    {
        if (aName == null || !Clients.ContainsKey(aName))
            throw new Exception("wrong cleint access via get client function");

        return Clients[aName];
    }

    public bool Client_Exists(string aName)
    {
        return Clients.ContainsKey(aName);
    }
}

