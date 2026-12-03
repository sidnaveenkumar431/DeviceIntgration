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
using System.Drawing.Drawing2D;
using System.IO;
using System.Collections;
using System.Diagnostics;
using System.Threading;
using System.Net.Sockets;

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

    public string DisplayString;

    #region Properties

    private string[] myValues = SerialPort.GetPortNames();
    internal string[] ComPortNumber
    {
        get { return this.myValues; }
    }

    private string _machineName = "Machine";
    private string _machineID = "";
    private string _OrgID = "";
    public bool _IsShowMenu = false;
    public WriteLog _Writelog = WriteLog.No;
    private string _IPAddres = "127.0.0.1";
    private int _Port = 5050;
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

            if (IP_Address != null)
            {
                hostIPAddress = IPAddress.Parse(IP_Address);
                this.tcpListener = new TcpListener(hostIPAddress, _Port); // Change to IPAddress.Any for internet wide Communication
                //this.tcpListener = new TcpListener(hostIPAddress, _Port); // Change to IPAddress.Any for internet wide Communication
                this.listenThread = new Thread(new ThreadStart(ListenForClients));
                this.listenThread.Start();

                IsConnected = true;
                DisplayString = IP_Address + ":" + Port + " Server Started";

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
            sw.WriteLine(DateTime.Now.ToString() + ":" + IP_Address + " : " + Port + ":" + " ListenForClients():" + excp.Message);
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
                sw.WriteLine(DateTime.Now.ToString() + ":" + IP_Address + " : " + Port + ":" + " (R):" + ReceivedString);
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
            sw.WriteLine(DateTime.Now.ToString() + ":" + IP_Address + " : " + Port + ":" + " (R):" + excp.Message);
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
                sw.WriteLine(DateTime.Now.ToString() + ":" + IP_Address+" : "+ Port + ":" + " (S):" + str);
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
