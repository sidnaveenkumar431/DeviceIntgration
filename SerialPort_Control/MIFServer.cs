using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO.Ports;
using System.Net;
using System.Reflection;
using System.Threading.Tasks;
using System.Drawing.Drawing2D;
using System.IO;
using System.Collections;
using System.Diagnostics;
using System.Threading;
using System.Net.Sockets;
using Microsoft.VisualBasic.Devices;
using System.Runtime.InteropServices.ComTypes;
using System.Configuration;

[ToolboxBitmap(typeof(resfinder), "MIF.serial-port.png")]

public partial class MIFServer : UserControl
{

    public enum WriteLog : int
    {
        Yes,
        No
    }
    public enum className
    {
        ALPHASWELAB,
        COBAS_6500,
        LIFTRONIC,
        Cobas_PRO_HL7,
        BIOLIS30i,
        SYS200PRO,
        RESPONSE910,
        AQT,
        ABXMICROSES60,
        DXH500,
        DRICHEM_NX700,
        ABL9,
        Sysmex_Yumi_H500,
        ErbaH560,
        ABBOTT_CELLDYN,
        SELECTRAPROM,
        KONAI60,
        MAGLUMI1000,
        THUNDERBOLT,
        ABBOTT_ALINITY_CBC,
        ABBOTT_ALINITY,
        SYSMEXXN350,
        ACL_TOP_300_NEW,
        ERBA_EM200,
        SYSMEXXN1000_TCP,
        BS380_HL7,
        Mindray_BC_5380,
        Vitros5600_TCP,
        ACL_TOP_300,
        Celltac_G,
        CENTAUR_XPT,
        SEBIA_TCP,
        Ortho_Vision,
        COBASB121
    }

    private TcpListener tcpListener;
    private Thread listenThread;
    ASCIIEncoding encoder;
    NetworkStream clientStream;
    Thread clientThread;
    TcpClient client;
    private PropertyGrid OptionsPropertyGrid;
    StreamWriter sw;
    public delegate void DelegateBlink();
    public delegate void DelegateDisplayText(string str);
    DelegateBlink objDelegate;
    DelegateDisplayText objDelDispText = null;
    public static string ReceivedString = "";
    private string _value;
    public bool IsConnected;
    //Assembly _Assemblies = null;
    Type _Type = null;
    MethodInfo _MethodInfo = null;
    MethodInfo _SendMethodInfo = null;
    Object _InvokeParam1 = null;
    object[] _Param = null;
    TcpListener machineServer;  // Port 7777
    TcpListener lisServer;      // Port 9999

    TcpClient lisClient = null;  // Store LIS connection
    TcpClient MacClient = null;
    public string DisplayString;

    #region Properties

    private string[] myValues = SerialPort.GetPortNames();
    internal string[] ComPortNumber
    {
        get { return this.myValues; }
    }
    string sampleno;
    private string _machineName = "Machine";
    private string _machineID = "";
    private string _OrgID = "";
    public bool _IsShowMenu = false;
    public WriteLog _Writelog = WriteLog.No;
    private string _IPAddres = "127.0.0.1";
    private int _Port = 5050;
    private int _Port1 = 9999;
    private IPAddress hostIPAddress;
    
    private className _MacClassName;
    private string _MacClassMethod = "QueryManipulation";


    [DisplayName("Machine Name")]
    [CategoryAttribute(" MIFServer Settings")]
    public string MachineName { get { return _machineName; } set { _machineName = value; } }
    [DisplayName("Machine ID")]
    [CategoryAttribute(" MIFComport Settings")]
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
    [CategoryAttribute(" MIFServer Settings")]
    [Description("IP access the network path")]
    public string IP_Address { get { return _IPAddres; } set { _IPAddres = value; } }

    [DisplayName("IP Port")]
    [CategoryAttribute(" MIFServer Settings")]
    [Description("IP access the network path")]
    public int Port { get { return _Port; } set { _Port = value; } }

    public int Port1 { get => _Port1; set => _Port1 = value; }
    public string Sampleno { get => sampleno; set => sampleno = value; }

    #endregion

    public MIFServer()
    {
        InitializeComponent();
        this.disconnectToolStripMenuItem.Enabled = false;
        this.lblMacName.Text = _machineName;
    }
    public void Open()
    {
        try
        {
            lblMacName.Text = MachineName;
            string s = "test";
            //  sp.write(s);
            if (IP_Address != null)
            {
                IPAddress ipAdress = IPAddress.Parse(ConfigurationManager.AppSettings["IPAddress"].ToString());
                machineServer = new TcpListener(ipAdress, Convert.ToInt32(ConfigurationManager.AppSettings["Port"].ToString()));
                lisServer = new TcpListener(ipAdress,Convert.ToInt32( ConfigurationManager.AppSettings["Port1"].ToString()));

                machineServer.Start();
                lisServer.Start();

                IP_Address = Convert.ToString(ipAdress);
                Port = Convert.ToInt32(ConfigurationManager.AppSettings["Port"].ToString());
                Port1 = Convert.ToInt32(ConfigurationManager.AppSettings["Port1"].ToString());
                // Start listening concurrently
                _ = AcceptMachineClient();
                _ = AcceptLisClient();

            
            #region
            //hostIPAddress = IPAddress.Parse(IP_Address);
            //this.tcpListener = new TcpListener(hostIPAddress, _Port); // Change to IPAddress.Any for internet wide Communication
            //                                                          //this.tcpListener = new TcpListener(hostIPAddress, _Port); // Change to IPAddress.Any for internet wide Communication
            //this.listenThread = new Thread(new ThreadStart(ListenForClients));
            //this.listenThread.Start();

            IsConnected = true;
            DisplayString = IP_Address + " : " + Port + " : " + "Cobas Pro Server Started Listening" + ((char)13).ToString();
            DisplayString = DisplayString + IP_Address + " : " + Port1 + " : " + "LIMS Server Started Listening";

            if (RawText.InvokeRequired)
            {
                objDelDispText = new DelegateDisplayText(DisplayText);
                RawText.Invoke(objDelDispText, DisplayString);
                DisplayString = string.Empty;
            }
            else
            {
                RawText.Text += DisplayString;
            }
        }
            else
        {
            this.PicError.Image = PicError.ErrorImage;
            this.PicError.Visible = true;
            toolTip1.ToolTipIcon = ToolTipIcon.Info;
            toolTip1.SetToolTip(PicError, "Port Name is not Set");
        }
        objDelegate = new DelegateBlink(Blink);

        try
        {
            _Type = Type.GetType(Class.ToString());
            _MethodInfo = _Type.GetMethod(Method.ToString());
            _InvokeParam1 = Activator.CreateInstance(_Type, this);
        }
        catch (Exception excp)
        {
            toolTip1.ToolTipIcon = ToolTipIcon.Error;
            toolTip1.SetToolTip(PicError, "Invalid Class name Assigned for this Device");
            this.PicError.Image = PicError.ErrorImage;
            this.PicError.Visible = true;

            sw = File.AppendText(System.Windows.Forms.Application.StartupPath + "\\SerialPort_Error.log");
            sw.WriteLine(DateTime.Now.ToString() + "-(Open()-Calling Class and Methods):" + excp.Message);
            sw.Close();

            return;
        }
        #endregion
    }
        catch (Exception excp)
        {
            toolTip1.ToolTipIcon = ToolTipIcon.Error;
            toolTip1.SetToolTip(PicError, excp.Message);
            this.PicError.Image = PicError.ErrorImage;
            this.PicError.Visible = true;

            sw = File.AppendText(System.Windows.Forms.Application.StartupPath + "\\SerialPort_Error.log");
            sw.WriteLine(DateTime.Now.ToString() + "-(Open())" + excp.Message);
            sw.Close();

            DisplayString = excp.Message;

            if (RawText.InvokeRequired)
            {
                objDelDispText = new DelegateDisplayText(DisplayText);
                RawText.Invoke(objDelDispText, DisplayString);
                DisplayString = string.Empty;
            }
            else
            {
                RawText.Text += DisplayString;
            }
                return;
        }
    }
    

    private async Task AcceptLisClient()
    {
        while (true)
        {
            lisClient = await lisServer.AcceptTcpClientAsync();
            DisplayString = "";
            DisplayString = ((char)13).ToString() + IP_Address + " : " + Port1 + " : " + "HOST Connected With LIMS";// + this.MachineName;

            if (RawText.InvokeRequired)
            {
                objDelDispText = new DelegateDisplayText(DisplayText);
                RawText.Invoke(objDelDispText, DisplayString);
                DisplayString = string.Empty;
            }
            else
            {
                RawText.Text += DisplayString;
            }
            _ = Task.Run(() => HandleLisClient(lisClient));

        }
    }

    private async Task HandleLisClient(TcpClient client)
    {
         stream = client.GetStream();
        byte[] buffer = new byte[16384];
      
        try
        {
            while (true)
            {
                int bytes = await stream.ReadAsync(buffer, 0, buffer.Length);
                if (bytes == 0) 
                {
                    //break
                }
                else
                {
                    try
                    {
                        string ReceivedString = Encoding.ASCII.GetString(buffer, 0, bytes);
                        sw = File.AppendText(System.Windows.Forms.Application.StartupPath + "\\" + this._machineName + "_" + DateTime.Now.ToString("ddMMyyyy")+ ".txt");
                        sw.WriteLine(DateTime.Now.ToString() + " : " + IP_Address + " : " + Port + " : " + " (LIMS):" + ReceivedString);
                        sw.Close();

                        if (ReceivedString.Contains("RSP^K11^RSP_K11"))  //order response from Lims
                        {
                            await SendtoMachine(ReceivedString);
                            samplenumber = GetSampleNumber(ReceivedString);
                            DisplayString = " Query ACK Sent" + " : " + samplenumber;
                            display(DisplayString);
                        }
                        else if (ReceivedString.Contains("OML^O33^OML_O33"))   // order from LIMS
                        {
                            await SendtoMachine(ReceivedString);
                            samplenumber = GetSampleNumber(ReceivedString);
                            DisplayString = " Order Sent" + " : " + samplenumber;
                            display(DisplayString);
                            Insertorder = Convert.ToInt32(ConfigurationManager.AppSettings["Insertorder"].ToString());
                            if (Insertorder == 1)
                            {
                                _Param = new object[] { ReceivedString, this };
                                _MethodInfo.Invoke(_InvokeParam1, _Param);
                            }
                        }
                        else if (ReceivedString.Contains("ACK^R22^ACK"))   //result ack from lims
                        {
                            await SendtoMachine(ReceivedString);
                        
                        }
                        else
                        {
                            _Param = new object[] { ReceivedString, this };
                            _MethodInfo.Invoke(_InvokeParam1, _Param);
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                    
                }
            }
        }
        catch (Exception ex)
        {
            DisplayString = "";
            DisplayString = ((char)13).ToString() + IP_Address + " : " + Port1 + " : " + "HOST DisConnected With LIMS";// + this.MachineName;

            if (RawText.InvokeRequired)
            {
                objDelDispText = new DelegateDisplayText(DisplayText);
                RawText.Invoke(objDelDispText, DisplayString);
                DisplayString = string.Empty;
            }
            else
            {
                RawText.Text += DisplayString;
            }
            sw = File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Lims_Disconnected.txt");
            sw.WriteLine(DateTime.Now.ToString() + " : " + "ERROR: Lims  DISCONNECTED");
            sw.Close();
        }
    }

    private async Task AcceptMachineClient()
    {
        while (true)
        {
            try
            {
                 MacClient = await machineServer.AcceptTcpClientAsync();
               // machineServer.Stop();
                DisplayString = "";
                DisplayString = ((char)13).ToString() + IP_Address + " : " + Port + " : " + "HOST Connected With " + this.MachineName;

                if (RawText.InvokeRequired)
                {
                    objDelDispText = new DelegateDisplayText(DisplayText);
                    RawText.Invoke(objDelDispText, DisplayString);
                    DisplayString = string.Empty;
                }
                else
                {
                    RawText.Text += DisplayString;
                }

              
                _ = Task.Run(() => HandleMachineClient(client));

            }
            catch(Exception ex)
            {
                sw = File.AppendText(System.Windows.Forms.Application.StartupPath + "\\AcceptMachineClient_Error.txt");
                sw.WriteLine(DateTime.Now.ToString() + " : " +ex.Message);
                sw.Close();
            }
        }
    }
    public static NetworkStream stream1;
    public static NetworkStream stream;
    int Insertorder=0;
    string samplenumber = null;
    private async Task HandleMachineClient(TcpClient client)
    {
         stream1 = MacClient.GetStream();
        byte[] buffer = new byte[16384];
        try
        {
            while (true)
            {
                int bytes = await stream1.ReadAsync(buffer, 0, buffer.Length);
                if (bytes == 0) //break;
                {

                }
                else
                {
                    ReceivedString = Encoding.ASCII.GetString(buffer, 0, bytes);

                    sw = File.AppendText(System.Windows.Forms.Application.StartupPath + "\\" + this._machineName + "_" + DateTime.Now.ToString("ddMMyyyy")+".txt");
                    sw.WriteLine(DateTime.Now.ToString() + " : " + IP_Address + " : " + Port + " : " + " (Analyzer):" + ReceivedString);
                    sw.Close();
                    if (ReceivedString.Contains("ORL^O34^ORL_O42")) //order response from machine
                    {

                    }
                    else if (ReceivedString.Contains("QBP^Q11^QBP_Q11"))  //Query
                    {
                        await SendtoLis(ReceivedString);
                        samplenumber = GetSampleNumber(ReceivedString);
                        DisplayString = " Query Received" + " : " + samplenumber;
                        display(DisplayString);

                    }
                    else if (ReceivedString.Contains("OUL^R22^OUL_R22"))  //Result
                    {
                        await SendtoLis(ReceivedString);
                        _Param = new object[] { ReceivedString, this };
                        _MethodInfo.Invoke(_InvokeParam1, _Param);
                    }
                    else
                    {
                        _Param = new object[] { ReceivedString, this };
                        _MethodInfo.Invoke(_InvokeParam1, _Param);
                    }
                   
                }
               
            }
        }
        catch (Exception ex)
        {
            DisplayString = "";
            DisplayString = ((char)13).ToString() + IP_Address + " : " + Port + " : " + "HOST DisConnected With " + this.MachineName;

            if (RawText.InvokeRequired)
            {
                objDelDispText = new DelegateDisplayText(DisplayText);
                RawText.Invoke(objDelDispText, DisplayString);
                DisplayString = string.Empty;
            }
            else
            {
                RawText.Text += DisplayString;
            }
            sw = File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Machine_Disconnected.txt");
            sw.WriteLine(DateTime.Now.ToString() + " : " + "ERROR: Machine  DISCONNECTED");
            sw.Close();
        }

    }
    public void display(string DisplayString)
    {
        if (RawText.InvokeRequired)
        {
            objDelDispText = new DelegateDisplayText(DisplayText);
            RawText.Invoke(objDelDispText, DisplayString);
            DisplayString = string.Empty;
        }
        else
        {
            RawText.Text += DisplayString;
        }
    }
    public async Task SendtoMachine(string patientDetails)
    {
        try
        {
            if (MacClient == null || !MacClient.Connected)
            {
                DisplayString = ((char)13).ToString() + IP_Address + " : " + Port + " : " + this.MachineName+" Not Connected With HOST";
                display(DisplayString);
                sw = File.AppendText(System.Windows.Forms.Application.StartupPath + "\\SendtoLis_Notconnected.txt");
                sw.WriteLine(DateTime.Now.ToString() + " : " + "ERROR: Machine NOT CONNECTED");
                sw.Close();
            }
            else
            {
                if (stream1.CanWrite)
                {
                    byte[] send = Encoding.ASCII.GetBytes(patientDetails);
                    await stream1.WriteAsync(send, 0, send.Length);
                }
            }
        }
        catch(Exception excp)
        {
            sw = File.AppendText(System.Windows.Forms.Application.StartupPath + "\\SendtoMachine_Notconnected.txt");
            sw.WriteLine(DateTime.Now.ToString() + " : " + excp.Message);
            sw.Close();
        }
    }
    public async Task SendtoLis(string patientDetails)
    {
        try
        {
            if (lisClient == null || !lisClient.Connected)
            {
                DisplayString = ((char)13).ToString() + IP_Address + " : " + Port1 + " : " + "Lims Not Connected With HOST";
                display(DisplayString);
                sw = File.AppendText(System.Windows.Forms.Application.StartupPath + "\\SendtoLis_Error.txt");
                sw.WriteLine(DateTime.Now.ToString() + " : " + "ERROR: LIS NOT CONNECTED");
                sw.Close();
            }
            else
            {
                if (stream.CanWrite)
                {
                    byte[] query = Encoding.ASCII.GetBytes(patientDetails);
                    await stream.WriteAsync(query, 0, query.Length);
                }
            }
        }
        catch (Exception excp)
        {
            sw = File.AppendText(System.Windows.Forms.Application.StartupPath + "\\SendtoLis_Error.txt");
            sw.WriteLine(DateTime.Now.ToString() + " : " + excp.Message);
            sw.Close();
        }
    }


    private string GetSampleNumber(string hl7)
    {
        string[] segments = hl7.Split('\r');

        foreach (string seg in segments)
        {
            // BEST: SPM segment
            if (seg.StartsWith("SPM|"))
            {
                string[] fields = seg.Split('|');
                if (fields.Length > 2 && !string.IsNullOrEmpty(fields[2]))
                    return fields[2].Split('&')[0];
            }

            // QUERY case (some machines)
            if (seg.StartsWith("QPD|"))
            {
                string[] fields = seg.Split('|');
                if (fields.Length > 3 && !string.IsNullOrEmpty(fields[3]))
                    return fields[3].Split('^')[0];
            }
        }
        return null;
    }


    private void CloseThread()
    {
        
    }
    private void ListenForClients()
    {
        try
        {
            this.tcpListener.Start();

            while (true) 
            {
                client = this.tcpListener.AcceptTcpClient();

                DisplayString = "LIS Connected With " + this.MachineName;

                if (RawText.InvokeRequired)
                {
                    objDelDispText = new DelegateDisplayText(DisplayText);
                    RawText.Invoke(objDelDispText, DisplayString);
                    DisplayString = string.Empty;
                }
                else
                {
                    RawText.Text += DisplayString;
                }
                clientThread = new Thread(new ParameterizedThreadStart(HandleClientComm));
                clientThread.Start(client);
            }
        }
        catch (Exception excp)
        {
            sw = File.AppendText(System.Windows.Forms.Application.StartupPath + "\\MIFServer_Error.txt");
            sw.WriteLine(DateTime.Now.ToString() + " : " + IP_Address + " : " + Port + " : " + " ListenForClients():" + excp.Message);
            sw.Close();
        }
    }
    private void HandleClientComm(object client)
    {
        try
        {
            TcpClient tcpClient = (TcpClient)client;
            clientStream = tcpClient.GetStream();

            byte[] message = new byte[4096];
            int bytesRead;

            while (true)
            {
                bytesRead = 0;

                try
                {
                    bytesRead = clientStream.Read(message, 0, 4096);
                }
                catch
                {
                    break;
                }

                if (bytesRead == 0)
                {
                    break;
                }
                encoder = new ASCIIEncoding();

                string msg = encoder.GetString(message, 0, bytesRead);
                ReceivedString = msg;

                sw = File.AppendText(System.Windows.Forms.Application.StartupPath + "\\" + this._machineName + ".txt");
                sw.WriteLine(DateTime.Now.ToString() + " : " + IP_Address + " : " + Port + " : " + " (R):" + ReceivedString);
                sw.Close();

                _Param = new object[] { ReceivedString, this };
                _MethodInfo.Invoke(_InvokeParam1, _Param);

                if (DisplayString != string.Empty)
                {
                    if (RawText.InvokeRequired)
                    {
                        objDelDispText = new DelegateDisplayText(DisplayText);
                        RawText.Invoke(objDelDispText, DisplayString);
                        DisplayString = string.Empty;
                    }
                    else
                    {
                        RawText.Text += "\n" + DisplayString;
                        DisplayString = string.Empty;
                    }
                }
            }
            tcpClient.Close();

            DisplayString = "LIS Connection Disconnected from " + this.MachineName;
            if (RawText.InvokeRequired)
            {
                objDelDispText = new DelegateDisplayText(DisplayText);
                RawText.Invoke(objDelDispText, DisplayString);
                DisplayString = string.Empty;
            }
            else
            {
                RawText.Text += DisplayString;
            }
        }
        catch (Exception excp)
        {
            sw = File.AppendText(System.Windows.Forms.Application.StartupPath + "\\MIFServer_Error.txt");
            sw.WriteLine(DateTime.Now.ToString() + " : " + IP_Address + " : " + Port + " : " + " (R):" + excp.Message);
            sw.Close();
        }
    }
    public void Blink()
    {
        try
        {
            //PicFirst.Image = DeviceIntegration.Properties.Resources.led_circle_orange;

            //System.Threading.Thread.Sleep(10);
            //PicFirst.Image = DeviceIntegration.Properties.Resources.led_circle_purple;

            //System.Threading.Thread.Sleep(10);
            //PicFirst.Image = DeviceIntegration.Properties.Resources.led_circle_red;

            //System.Threading.Thread.Sleep(50);
            //PicFirst.Image = DeviceIntegration.Properties.Resources.led_circle_yellow;

            //System.Threading.Thread.Sleep(50);
            //PicFirst.Image = DeviceIntegration.Properties.Resources.led_circle_grey;

            //System.Threading.Thread.Sleep(10);
            //PicFirst.Image = DeviceIntegration.Properties.Resources.led_circle_green;

            //RawText.AppendText("\n" + DisplayString); 

        }
        catch (Exception excp)
        {
            //throw excp;
        }
    }
    private void PicFirst_MouseEnter(object sender, EventArgs e)
    {
        try
        {
            lblMacName.BackColor = Color.Wheat;
            //this.Size = new System.Drawing.Size(this.Size.Width + 5, this.Size.Height + 5);
        }
        catch (Exception excp)
        {
            sw = File.AppendText(System.Windows.Forms.Application.StartupPath + "\\SerialPort_Error.log");
            sw.WriteLine(DateTime.Now.ToString() + "-(PicFirst_MouseEnter):" + excp.Message);
            sw.Close();
        }
    }
    private void PicFirst_MouseLeave(object sender, EventArgs e)
    {
        try
        {
            lblMacName.BackColor = Color.Transparent;
            //this.Size = new System.Drawing.Size(this.Size.Width - 5, this.Size.Height - 5);
        }
        catch (Exception excp)
        {
            sw = File.AppendText(System.Windows.Forms.Application.StartupPath + "\\SerialPort_Error.log");
            sw.WriteLine(DateTime.Now.ToString() + "-(PicFirst_MouseLeave):" + excp.Message);
            sw.Close();
        }
    }
    private void PicFirst_Click(object sender, EventArgs e)
    {
        this.Select();
    }
    private void settingsToolStripMenuItem_Click(object sender, EventArgs e)
    {
        try
        {

            OptionsPropertyGrid = new PropertyGrid();
            //OptionsPropertyGrid.Location = new Point(MousePosition.X,MousePosition.Y);
            OptionsPropertyGrid.Size = new Size(290, 300);
            OptionsPropertyGrid.ToolbarVisible = false;

            //OptionsPropertyGrid.SelectedGridItem.Parent.GridItems.Count.ToString());

            OptionsPropertyGrid.SelectedObject = this;
            OptionsPropertyGrid.Text = "MISerialPort - " + this._machineName;

            OptionsPropertyGrid.SelectedGridItem.Parent.GridItems[2].Expanded.Equals(false);

            Form frm = new Form();
            frm.FormBorderStyle = FormBorderStyle.FixedToolWindow;
            frm.Controls.Add(OptionsPropertyGrid);
            //frm.Location = new Point(MousePosition.X-150, MousePosition.Y-150);
            frm.StartPosition = FormStartPosition.CenterParent;

            frm.ShowDialog();
            lblMacName.Text = this._machineName;
        }
        catch (Exception excp)
        {
            MessageBox.Show(excp.Message);
        }
    }
    private void connectToolStripMenuItem_Click(object sender, EventArgs e)
    {
        try
        {
            //if (!_serialPort.IsOpen)
            //{

            //    this.Open();
            //}
            //else
            //{
            //    MessageBox.Show("Port Already Opened");
            //}
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }
    private void disconnectToolStripMenuItem_Click(object sender, EventArgs e)
    {
        try
        {
            //if (_serialPort.IsOpen)
            //{
            //    this._serialPort.Close();

            //    this.PicError.Visible = false;

            //    this.comcheckToolStripMenuItem.Enabled = false;
            //    this.disconnectToolStripMenuItem.Enabled = false;
            //    this.connectToolStripMenuItem.Enabled = true;
            //    this.settingsToolStripMenuItem.Enabled = true;
            //    this.removeToolStripMenuItem.Enabled = true;
            //}
            //else
            //{
            //    MessageBox.Show("Port Already Closed");
            //}
        }
        catch (Exception excp)
        {
            sw = File.AppendText(System.Windows.Forms.Application.StartupPath + "\\SerialPort_Error.log");
            sw.WriteLine(DateTime.Now.ToString() + "-(disconnectToolStripMenuItem_Click):" + excp.Message);
            sw.Close();

            return;
        }
    }
    private void removeToolStripMenuItem_Click(object sender, EventArgs e)
    {
        this.Dispose();
    }
    public void ShowMenu(bool flg)
    {
        _IsShowMenu = flg;
        if (_IsShowMenu)
        {
            this.ContextMenuStrip = this.Cmstrip;
            //this.connectToolStripMenuItem.Enabled = false;
        }
        else
        {
            this.ContextMenuStrip = null;
        }
    }
    public void AssignName()
    {
        try
        {
            lblMacName.Text = MachineName;
        }
        catch (Exception excp)
        { }
        finally
        { }
    }
    public void Write(string str)
    {
        try
        {
            byte[] bytResp = System.Text.Encoding.ASCII.GetBytes(str);
            clientStream.Write(bytResp, 0, bytResp.Length);
            clientStream.Flush();


            //byte[] buffer = System.Text.Encoding.ASCII.GetBytes(str);

            //clientStream.Write(buffer, 0, buffer.Length);
            //clientStream.Flush();

            if (_Writelog == WriteLog.Yes)
            {
                sw = File.AppendText(System.Windows.Forms.Application.StartupPath + "\\" + this._machineName + ".txt");
                sw.WriteLine(DateTime.Now.ToString() + " : " + IP_Address+" : "+ Port + " : " + " (S):" + str);
                sw.Close();
            }
        }
        catch (Exception excp)
        {

        }

    }
    public void Close()
    {
        //_serialPort.Close();
        IsConnected = false;
    }
    public void DisplayText(string str)
    {
        try
        {
            if (DisplayString != string.Empty && DisplayString != "")
            {
                if (RawText.Lines.Length > 30)
                    RawText.Text = string.Empty;
                RawText.AppendText("\n" + DateTime.Now.ToString("ddMMyyHHmmss") + " " + DisplayString);
            }
        }
        catch (Exception excp)
        { }
    }

    private void RawText_TextChanged(object sender, EventArgs e)
    {

    }
}

//class ValueTypeConverter1 : TypeConverter
//{
//    public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
//    {
//        string[] myValues = (context.Instance as MIFSerialPort).ComPortNumber;
//        return new StandardValuesCollection(myValues);
//    }
//    public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
//    {
//        return true;
//    }
//    public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
//    {
//        return true;
//    }
//}
//internal class resfinder
//{
//}
