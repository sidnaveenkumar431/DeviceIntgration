using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Reflection;
using System.Net;
using System.Net.Sockets;
using System.Threading;

public partial class MIFTCPServer : UserControl
{
    public enum className
        {

        }
        public enum WriteLog : int
        {
            Yes,
            No
        }

        #region Variables

        IPAddress _ipAddress;
        byte[] bt = new byte[4096];

        private TcpListener tcpListener;
        private Thread listenThread;
        private ASCIIEncoding encoder;

        private PropertyGrid OptionsPropertyGrid;
        StreamWriter sw;
        public delegate void DelegateBlink();
        public delegate void DelegateDisplayText(string str);
        DelegateBlink objDelegate;
        DelegateDisplayText objDelDispText = null;
        public static string ReceivedString = "";
        private string _value;

        Type _Type = null;
        MethodInfo _MethodInfo = null;
        MethodInfo _SendMethodInfo = null;
        Object _InvokeParam1 = null;
        object[] _Param = null;


        private string _machineName = "Machine";
        private string _machineID = "";
        private string _OrgID = "";
        public bool _IsShowMenu = false;
        public WriteLog _Writelog = WriteLog.No;
        public int _Port = 3000;
        private string _IPAddress = "127.0.0.1";
        public string DisplayString;

        private className _MacClassName;
        private string _MacClassMethod = "QueryManipulation";

        #endregion
        #region Properties

        [DisplayName("Machine Name")]
        [CategoryAttribute(" MIFServer Settings")]
        public string MachineName { get { return _machineName; } set { _machineName = value; } }
        [DisplayName("Machine ID")]
        [CategoryAttribute(" MIFServer Settings")]
        public string MachineID { get { return _machineID; } set { _machineID = value; } }

    
        [DisplayName("Class Name")]
        [Description("Select the Machine class name from the list")]
        [CategoryAttribute(" MIFClass Settings")]
        public className Class { get { return _MacClassName; } set { _MacClassName = value; } }

        [DisplayName("Method Name")]
        [CategoryAttribute(" MIFClass Settings")]
        [Description("Method name of the Selected class to invoke the MIComport Control")]
        public string Method { get { return _MacClassMethod; } }

        [CategoryAttribute(" MIFServer Settings")]
        [Description("Log go Write")]
        public WriteLog WritelogFile { get { return _Writelog; } set { _Writelog = value; } }

        [CategoryAttribute(" MIFServer Settings")]
        [Description("Organization ID")]
        public string OrganizationID { get { return _OrgID; } set { _OrgID = value; } }

        [DisplayName("IP Address")]
        [CategoryAttribute(" MIFServer Connector")]
        [Description("IP address of the server")]
        public string IPAddress { get { return _IPAddress; } set { _IPAddress = value; } }
        #endregion
        public MIFTCPServer()
        {
            InitializeComponent();
           
        }
        private void OpenServer()
        {
            AssignServerVariables();
            this.tcpListener = new TcpListener(_ipAddress,  _Port); // Change to IPAddress.Any for internet wide Communication
            this.listenThread = new Thread(new ThreadStart(ListenForClients));
            this.listenThread.Start();
        }
        public void AssignServerVariables()
        {
            try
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
                    sw.WriteLine(DateTime.Now.ToString() + "-(AssignServerVariables - Calling Class and Methods):" + excp.Message);
                    sw.Close();
                    return;
                }
            }
            catch (Exception excp)
            { }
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
                encoder = new ASCIIEncoding();

                // Convert the Bytes received to a string and display it on the Server Screen
                ReceivedString = encoder.GetString(message, 0, bytesRead);

                sw = File.AppendText(System.Windows.Forms.Application.StartupPath + "\\" + this._machineName + ".txt");
                sw.WriteLine(DateTime.Now.ToString() + ":" + _ipAddress + _Port + ":" + " (R):" + ReceivedString);
                sw.Close();

                _Param = new object[] { ReceivedString, clientStream, this };
                _MethodInfo.Invoke(_InvokeParam1, _Param);
                
                objDelegate();

               // Write(msg, clientStream);
            }
            tcpClient.Close();
        }
        public void Send(string msg, NetworkStream clientStream)
        {
            try
            {
                byte[] buffer = encoder.GetBytes(msg);
                clientStream.Write(buffer, 0, buffer.Length);
                clientStream.Flush();
                if (_Writelog == WriteLog.Yes)
                {
                    sw = File.AppendText(System.Windows.Forms.Application.StartupPath + "\\" + this._machineName + ".txt");
                    sw.WriteLine(DateTime.Now.ToString() + ":" + _ipAddress + ":" + _Port + " (S):" + msg);
                    sw.Close();
                }
            }
            catch (Exception excp)
            {

            }
        }
        public void DisplayText(string str)
        {
            if (DisplayString != string.Empty && DisplayString != "")
            {
                if (RawText.Lines.Length > 30)
                    RawText.Text = string.Empty;
                RawText.AppendText("\n" + DisplayString);
            }
        }
        public void Open()
        {
            try
            {
                lblMacName.Text = MachineName;

                try
                {
                    // Creating the Instace of the assigned class for the MIFSerialPort Control 
                    _Type = Type.GetType(Class.ToString());

                    _MethodInfo = _Type.GetMethod(Method.ToString());
                    _InvokeParam1 = Activator.CreateInstance(_Type, this);
                }
                catch (Exception excp)
                {
                    //toolTip1.ToolTipIcon = ToolTipIcon.Error;
                    //toolTip1.SetToolTip(PicError, "Invalid Class name Assigned for this Device");
                    //this.PicError.Image = PicError.ErrorImage;
                    //this.PicError.Visible = true;

                    //sw = File.AppendText(System.Windows.Forms.Application.StartupPath + "\\SerialPort_Error.log");
                    //sw.WriteLine(DateTime.Now.ToString() + "-(Open()-Calling Class and Methods):" + excp.Message);
                    //sw.Close();
                    return;
                }
                try
                {
                    
                }
                catch (Exception excp)
                { }

                #region Folder Browsing


                #endregion

                //_serialPort.DataReceived += new SerialDataReceivedEventHandler(_serialPort_DataReceived);


                //DisplayString = _serialPort.PortName + " is Open now";

                objDelDispText = new DelegateDisplayText(DisplayText);
                RawText.Invoke(objDelDispText, DisplayString);
                DisplayString = string.Empty;

                // SubMenu 

                //this.disconnectToolStripMenuItem.Enabled = true;
                //    this.connectToolStripMenuItem.Enabled = false;
                //    this.settingsToolStripMenuItem.Enabled = false;
                //    this.removeToolStripMenuItem.Enabled = false;



                #region For DLL

                //this._DllName = this.DllName;
                //this._DllClass = this.DllClass;
                //this._DllMethod = this.DllMethod;
                //_Assemblies = Assembly.LoadFrom(_DllName);
                //_Type = _Assemblies.GetType(_DllClass);
                //_MethodInfo = _Type.GetMethod(_DllMethod);

                #endregion
            }
            catch (Exception excp)
            {


                sw = File.AppendText(System.Windows.Forms.Application.StartupPath + "\\SerialPort_Error.log");
                sw.WriteLine(DateTime.Now.ToString() + "-(Open())" + excp.Message);
                sw.Close();

                DisplayString = excp.Message;

                objDelDispText = new DelegateDisplayText(DisplayText);
                RawText.Invoke(objDelDispText, DisplayString);
                DisplayString = string.Empty;


                return;
            }
        }
}