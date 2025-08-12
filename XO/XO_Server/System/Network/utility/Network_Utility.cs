using System.Data.SqlTypes;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;

// struct for sending data
public class TCP_Data
{
    string Obj_type { get; set; }
    byte[] Data { get; set; }
}

// utilities for network and data transfer
public static class TCP_Utility
{
    // reading and writing -------------------------------------

    // get data of stream as string
    public static string Read_String(Stream aStream)
    {
        // get length of data
        byte[] Length = new byte[sizeof(int)];
        aStream.Read(Length, 0, sizeof(int));

        // convert size of data
        int Data_size = BitConverter.ToInt32(Length);

        // buffer for data
        byte[] Data = new byte[Data_size];

        int Total_data_read = 0;
        int Temp = 0;

        while (Total_data_read < Data_size)
        {
            // get data
            Temp = aStream.Read(Data, Total_data_read, Data_size - Total_data_read);

            // error check
            if (Temp == 0)
                throw new Exception("Connection lost");

            // record size
            Total_data_read += Temp;
        }

        // give string
        return Encoding.UTF8.GetString(Data, 0, Data_size);
    }

    public static byte[] Read_Bytes(Stream aStream)
    {
        // get length of data
        int Total_length_read = 0;
        byte[] Length = new byte[sizeof(int)];

        // read till all length came
        while (Total_length_read < sizeof(int))
            Total_length_read += aStream.Read(Length, Total_length_read, sizeof(int) - Total_length_read);
        
        // convert size of data
        int Data_size = BitConverter.ToInt32(Length);

        // buffer for data
        byte[] Data = new byte[Data_size];

        int Total_data_read = 0;
        int Temp = 0;

        while (Total_data_read < Data_size)
        {
            // get data
            Temp = aStream.Read(Data, Total_data_read, Data_size - Total_data_read);

            // error check
            if (Temp == 0)
                throw new Exception("Connection lost");

            // record size
            Total_data_read += Temp;
        }

        // give string
        return Data;
    }

    public static void Write_Bytes(byte[] aData, Stream aStream)
    {
        // size of data
        byte[] Length = BitConverter.GetBytes(aData.Length);

        // write length then data
        aStream.Write(Length, 0, sizeof(int));
        aStream.Write(aData, 0, aData.Length);
    }

    // serializers ---------------------------------------------
    public static string Serialize_To_String<T>(T aData)
    {
        return JsonSerializer.Serialize(aData, new JsonSerializerOptions()
        { IncludeFields = true });
    }
    public static T Deserialize_From_String<T>(string? aData)
    {
        return JsonSerializer.Deserialize<T>(aData);
    }

    public static byte[] String_To_Bytes(string aData)
    {
        return Encoding.UTF8.GetBytes(aData, 0, aData.Length);
    }
    public static string Bytes_To_String(byte[] aData)
    {
        return Encoding.UTF8.GetString(aData, 0, aData.Length);
    }

    public static byte[] Obj_To_Bytes<T>(T aObj)
    {
        return String_To_Bytes(Serialize_To_String<T>(aObj));
    }
    public static T Bytes_To_Obj<T>(byte[] aData)
    {
        return Deserialize_From_String<T>(Bytes_To_String(aData));
    }
}
