using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading.Tasks;


public class DualPortServer
{
    private TcpListener machineListener;   // Port 7777
    private TcpListener lisListener;       // Port 9999

    private TcpClient machineClient;
    private TcpClient lisClient;

    public event Action<string> LogEvent;
    public string IpAdress = "192.168.1.28";
    public int port = 7777;
    public int port1 =9999;
    MIFServer mf=new MIFServer();
    public void Start()
    {
        IPAddress ipAdress = IPAddress.Parse("192.168.1.28");
        machineListener = new TcpListener(ipAdress, 7777);
        lisListener = new TcpListener(ipAdress, 9999);

        machineListener.Start();
        lisListener.Start();

        //Log("Machine Port 7777 Started");
        //Log("LIS Port 9999 Started");

        // Accept clients in background
        machineListener.BeginAcceptTcpClient(MachineConnected, null);
        lisListener.BeginAcceptTcpClient(LisConnected, null);
        mf.DisplayString = IpAdress + ":" + port + " Server Started";
        mf.DisplayString = IpAdress + ":" + port1 + " Server Started";
       // mf.test(mf.DisplayString);
    }


    private void MachineConnected(IAsyncResult ar)
    {
        machineClient = machineListener.EndAcceptTcpClient(ar);
      //
        // Continue listening for next clients
        machineListener.BeginAcceptTcpClient(MachineConnected, null);

        ReadFromMachine();
    }


    private void LisConnected(IAsyncResult ar)
    {
        lisClient = lisListener.EndAcceptTcpClient(ar);
      //  Log("LIS Connected on 9999");

        lisListener.BeginAcceptTcpClient(LisConnected, null);

        ReadFromLIS();
    }

    private async void ReadFromMachine()
    {
        var stream = machineClient.GetStream();
        byte[] buffer = new byte[4096];

        while (true)
        {
            int count = await stream.ReadAsync(buffer, 0, buffer.Length);
            if (count == 0) break;

            string sampleNo = Encoding.ASCII.GetString(buffer, 0, count);
          //  Log("Received from Machine: " + sampleNo);

            // Send sample number to LIS
            SendToLIS(sampleNo);
        }
    }

    private async void ReadFromLIS()
    {
        var stream = lisClient.GetStream();
        byte[] buffer = new byte[4096];

        while (true)
        {
            int count = await stream.ReadAsync(buffer, 0, buffer.Length);
            if (count == 0) break;

            string patientData = Encoding.ASCII.GetString(buffer, 0, count);
           // Log("Received from LIS: " + patientData);

            // Send results to the Machine
            SendToMachine(patientData);
        }
    }

    public void SendToLIS(string msg)
    {
        if (lisClient == null || !lisClient.Connected)
        {
           // Log("LIS not connected!");
            return;
        }

        var stream = lisClient.GetStream();
        byte[] data = Encoding.ASCII.GetBytes(msg);
        stream.Write(data, 0, data.Length);

       // Log("(S) to LIS: " + msg);
    }

    public void SendToMachine(string msg)
    {
        if (machineClient == null || !machineClient.Connected)
        {
           // Log("Machine not connected!");
            return;
        }

        var stream = machineClient.GetStream();
        byte[] data = Encoding.ASCII.GetBytes(msg);
        stream.Write(data, 0, data.Length);

       // Log("(S) to Machine: " + msg);
    }

    //private void Log(string text)
    //{
    //    LogEvent?.Invoke(text);
    //}


}


