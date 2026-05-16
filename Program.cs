using System;
using System.Drawing;
using System.Net;
using System.Net.Sockets;
using System.Reflection.Metadata;
using System.Text;
using System.Text.Json;

public class Program
{
    static IPAddress RIP;
    static int RP;
    static int LP;
    static UdpClient UDPC;
    static object Llock = new object();
    static string User;
    static ConsoleColor UserColor;
    static List<string> Colors = new List<string>();
    static void Main(string[] args)
    {
        Colors.Add("Red");
        Colors.Add("Dark Red");
        Colors.Add("Green");
        Colors.Add("Dark Green");
        Colors.Add("Blue");
        Colors.Add("Dark Blue");

        Console.Write("Enter remote ip: ");
        RIP = IPAddress.Parse(Console.ReadLine());
        Console.Write("Enter remote pert: ");
        RP = Int32.Parse(Console.ReadLine());
        Console.Write("Enter local pert: ");
        LP = Int32.Parse(Console.ReadLine());
        UDPC = new UdpClient(LP);
        Console.WriteLine("---");

        Console.Write("Input Username: ");
        User = Console.ReadLine();

        Console.WriteLine("Input Color(id): ");
        int counter = 1;
        foreach (string s in Colors)
        {
            Console.WriteLine(counter +". "+s);
            counter += 1;
        }
        char colorchosen = char.Parse(Console.ReadLine());
        UserColor = GetColorChar(colorchosen);

        using (StreamReader reader = new StreamReader("UPDChatlog.json"))
        {
            string line;
            while ((line = reader.ReadLine()) != null)
            {
                string text = JsonSerializer.Deserialize<string>(line);
                string trimmessage = text.Remove(text.Length - 1);
                Console.ForegroundColor = GetColorChar(text[text.Length - 1]);
                Console.WriteLine(trimmessage);
            }
        }

        Task.Run(ReceiveData);
        while (true)
        {
            lock (Llock)
            {
                Console.ForegroundColor = UserColor;
            }
            SendData(User+": " + Console.ReadLine() + " " + DateTime.Now.ToString("HH:mm") + " " + DateTime.Now.ToString("MM/dd/yyyy") + " " + colorchosen);

        }
    }
    private static void ReceiveData()
    {
        try
        {
            while (true)
            {
                IPEndPoint REP = null;
                byte[] data = UDPC.Receive(ref REP);
                string message = Encoding.UTF8.GetString(data);
                using (StreamWriter writer = new StreamWriter("UPDChatlog.json", true))
                {
                    writer.WriteLine(JsonSerializer.Serialize(message));
                }
                lock (Llock)
                {
                    Console.ForegroundColor = GetColorChar(message[message.Length-1]);
                    string trimmessage = message.Remove(message.Length - 1);
                    Console.WriteLine(trimmessage);
                }
                Console.ForegroundColor = UserColor;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
        }

    }
    private static void SendData(string data)
    {
        try
        {
            IPEndPoint REP = new IPEndPoint(RIP, RP);
            byte[] buffer = Encoding.UTF8.GetBytes(data);
            UDPC.Send(buffer, buffer.Length, REP);
            using (StreamWriter writer = new StreamWriter("UPDChatlog.json", true))
            {
                writer.WriteLine(JsonSerializer.Serialize(data));
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
        }
    }
    //private static ConsoleColor GetColor(int id)
    //{
    //    if (id == 1)
    //    {
    //        return ConsoleColor.Green;
    //    }
    //    if (id == 2)
    //    {
    //        return ConsoleColor.Red;
    //    }
    //    else
    //    {
    //        return ConsoleColor.Blue;
    //    }
    //}
    private static ConsoleColor GetColorChar(char id)
    {
        if (id == '1')
        {
            return ConsoleColor.Red;
        }
        if (id == '2')
        {
            return ConsoleColor.DarkRed;
        }
        if (id == '3')
        {
            return ConsoleColor.Green;
        }
        if (id == '4')
        {
            return ConsoleColor.DarkGreen;
        }
        if (id == '5')
        {
            return ConsoleColor.Blue;
        }
        if (id == '6')
        {
            return ConsoleColor.DarkBlue;
        }
        else
        {
            return ConsoleColor.White;
        }
    }
}