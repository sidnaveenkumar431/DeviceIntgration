using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Net.Sockets;
using System.Net;
using System.Threading;
using System.Reflection;
using System.IO;

namespace DeviceIntegration
{
    public partial class FrmTCP_Server : Form
    {
        public enum className
        {
            AGAPPE
        }
        private TcpListener tcpListener;
        private Thread listenThread;
        private int connectedClients = 0;
        private delegate void WriteMessageDelegate(string msg);
        StreamWriter sw;
        Type _Type = null;
        MethodInfo _MethodInfo = null;
        MethodInfo _SendMethodInfo = null;
        Object _InvokeParam1 = null;
        object[] _Param = null;

        private className _MacClassName;
        private string _MacClassMethod = "QueryManipulation";

        [DisplayName("Class Name")]
        [Description("Select the Machine class name from the list")]
        [CategoryAttribute(" MIFClass Settings")]
        public className Class { get { return _MacClassName; } set { _MacClassName = value; } }

        [DisplayName("Method Name")]
        [CategoryAttribute(" MIFClass Settings")]
        [Description("Method name of the Selected class to invoke the MIComport Control")]
        public string Method { get { return _MacClassMethod; } }


        public FrmTCP_Server()
        {
            InitializeComponent();
            Server();
        }
        private void Server()
        {
            this.tcpListener = new TcpListener(IPAddress.Loopback, 3000); // Change to IPAddress.Any for internet wide Communication
            this.listenThread = new Thread(new ThreadStart(ListenForClients));
            this.listenThread.Start();
        }
        private void ListenForClients()
        {
            this.tcpListener.Start();

            while (true) // Never ends until the Server is closed.
            {
                TcpClient client = this.tcpListener.AcceptTcpClient();

                //connectedClients++; // Increment the number of clients that have communicated with us.
                //lblNumberOfConnections.Text = connectedClients.ToString();

                Thread clientThread = new Thread(new ParameterizedThreadStart(HandleClientComm));
                clientThread.Start(client);
            }
        }
        public void LoadMachine()
        {
            try
            {
                _Type = Type.GetType(Class.ToString());

                _MethodInfo = _Type.GetMethod(Method.ToString());
                _InvokeParam1 = Activator.CreateInstance(_Type, this);
            }
            catch (Exception excp)
            {
                sw = File.AppendText(System.Windows.Forms.Application.StartupPath + "\\TCP_Error.log");
                sw.WriteLine(DateTime.Now.ToString() + "-(LoadMachine - Calling Class and Methods):" + excp.Message);
                sw.Close();
                return;
            }
        }
        private void HandleClientComm(object client)
        {
            TcpClient tcpClient = (TcpClient)client;
            NetworkStream clientStream = tcpClient.GetStream();



            byte[] message = new byte[4096];
            int bytesRead;

            while (true)
            {
                bytesRead = 0;

                try
                {
                    //blocks until a client sends a message
                    bytesRead = clientStream.Read(message, 0, 4096);
                }
                catch
                {
                    //a socket error has occured
                    break;
                }

                if (bytesRead == 0)
                {
                    //the client has disconnected from the server
                    //connectedClients--;
                    //lblNumberOfConnections.Text = connectedClients.ToString();
                    break;
                }

                //message has successfully been received
                ASCIIEncoding encoder = new ASCIIEncoding();

                // Convert the Bytes received to a string and display it on the Server Screen
                string msg = encoder.GetString(message, 0, bytesRead);
                WriteMessage(msg);

                // Now Echo the message back

                Echo(msg, encoder, clientStream);
            }
            tcpClient.Close();
        }
        private void WriteMessage(string msg)
        {
            if (this.rtbServer.InvokeRequired)
            {
                WriteMessageDelegate d = new WriteMessageDelegate(WriteMessage);
                this.rtbServer.Invoke(d, new object[] { msg });
            }
            else
            {
                this.rtbServer.AppendText(msg + Environment.NewLine);
            }
        }
        private void Echo(string msg, ASCIIEncoding encoder, NetworkStream clientStream)
        {
            // Now Echo the message back
            byte[] buffer = encoder.GetBytes(msg);

            //clientStream.Write(buffer, 0, buffer.Length);
            clientStream.Flush();
        }
        private void FrmTCP_Server_Load(object sender, EventArgs e)
        {

        }
    }
}
