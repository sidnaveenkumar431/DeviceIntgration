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

[ToolboxBitmap(typeof(resfinder), "MIF.serial-port.png")]

public partial class MIFSerialPort : UserControl
{

    public enum WriteLog : int
    {
        Yes,
        No
    }
    public enum baudRate : int
    {
        BR_1200 = 1200,
        BR_4200 = 4800,
        BR_9600 = 9600,
        BR_19200 = 19200,
        BR_38400 = 38400,
        BR_57600 = 57600,
        BR_115200 = 115200
    }
    public enum className
    {
        ARKARY_URINE_ASTM,
        ARKARY_AU4050,
        AGAPPE,
        GALLILEONEO,
        ALIFAX_ESR,
        Uryxxon,
        SelectraE,
        PHADIA,
        MINIVIDAS,
        ALPHASWELAB,
        STACOMPACT,
        //****** HORIBA ******||
        ACCESS2,
        ABXPENTRA60,
        ABXPENTRAXL80,
        ABXMICRO60,
        ABXMICROSES60,
        ABXFORMAT,
        //********************||
        //****** SYSMEX ******||
        SYSMEX,
        SYSMEXKX21,
        SYSMEXXN1000,
        SYSMEX_SERIES_NEW,
        SYSMEX_SERIES,
        SYSMEXCS2000i,
        //********************||
        //****** SIEMENS *****||
        DIMENSION,
        ADVIA1800,
        VERSACELL,
        IMMULITE1000,
        IMMULITE2000,
        ADVIA2120i,
        CENTAURCP,
        CLINITEKADVANTUS,
        //********************||
        //****** ABBOTT ******||
        CELLDYNRUBY,
        //********************||
        //**** COBAS-Roche ***||
        COBASU411,
        URISYS2400,
        URISYS1100,
        COBASC111,
        COBASINTEGRA400,
        COBAS6000,
        COBAS8000,
        COBASE411,
        COBASC311,
        COBASB121,
        //********************||
        //*** BECKMAN COULTER *||
        AU400,
        AU480,
        //********************||
        //* Johnson & Johnson ||
        VITROSECiQ,
        VITROS250,
        VIDASPC,
        //********************||
        //***** Others ********||
        //********************||
        THROMBOLYZER,
        SEBIANEW,
        SEBIA,
        MAGLUMI1000,
        VESMATIC20,
        DIRUIH100,
        BIORADD10,
        VARIENTII,
        A25,
        FUJI
        //********************||
    }
    public enum dataBit : int
    {
        DB_7 = 7,
        DB_8 = 8,
        DB_9 = 9
    }
    
    /// <summary>
    /// AutoUpdate Resutls for Browse Folder Data for A15, A25, etc...
    /// </summary>
    Hashtable FileNames = new Hashtable();
    private StringBuilder m_Sb;
    private bool m_bDirty;
    private System.IO.FileSystemWatcher m_Watcher;
    private bool m_bIsWatching;
    //public int CurrentLineNumber;
    //public int LastCheckedLineNumber;
        
    
    private PropertyGrid OptionsPropertyGrid;
    StreamWriter sw;
    public delegate void DelegateBlink();
    public delegate void DelegateDisplayText(string str);
    DelegateBlink objDelegate;
    DelegateDisplayText objDelDispText = null;
    public static string ReceivedString = "";
    private string _value;
    public bool IsOpen;
    //Assembly _Assemblies = null;
    Type _Type = null;
    MethodInfo _MethodInfo = null;
    MethodInfo _SendMethodInfo = null;
    Object _InvokeParam1 = null;
    object[] _Param = null;
    System.Windows.Forms.Timer TmrBatchUpload;
    System.Windows.Forms.Timer TmrFolderData;

    public string DisplayString;

    #region Properties

    private string[] myValues = SerialPort.GetPortNames();
    internal string[] ComPortNumber
    {
        get { return this.myValues; }
    }
    
    private SerialPort _serialPort = new SerialPort();
    
    private dataBit _dataBit = dataBit.DB_8;
    private baudRate _baudRate = baudRate.BR_9600;
    private Handshake _handshake = Handshake.None;
    private Parity _parity = Parity.None;
    private StopBits _stopBits = StopBits.One;
    private bool _DtrEnabled = true;
    private bool _RtsEnabled = true;
    private string _machineName = "Machine";
    private string _machineID = "";
    private int _WaitTime = 100;
    private string _OrgID = "";
    public bool _IsShowMenu = false;
    public WriteLog _Writelog = WriteLog.No;
    public bool _IsBatchUpload = false;
    private int _Interval= 50000;
    private bool _Automatic = false;
    private bool _IsBrowseData = false;
    private string _FolderPath = "";
    private string _UserName = "";
    private string _Password = "";
    private string _IP = "";

    //private string _DllName = "DllFiles\\Demo.dll";
    //private string _DllClass = "Demo.Demo";
    //private string _DllMethod = "QueryManipulation";

    private className _MacClassName;
    private string _MacClassMethod = "QueryManipulation";

    [DisplayName("Port Name")]
    [CategoryAttribute(" MIFComport Settings"), TypeConverter(typeof(ValueTypeConverter1))]
    [Description("The name of the communications port to open")]
    public string ComPort_No { get { return this._value; } set { this._value = value; } }

    [CategoryAttribute(" MIFComport Settings")]
    [Description("The handshaking protocol for flow control in data exchange, which can be None")]
    public Handshake Handshake { get { return _handshake; } set { _handshake = value; } }

    [CategoryAttribute(" MIFComport Settings")]
    [Description("The scheme for patity checking each received bytes and making each transmitted bytes")]
    public Parity Parity { get { return _parity; } set { _parity = value; } }

    [CategoryAttribute(" MIFComport Settings")]
    [Description("The number of stopbits per transmitted/received byte")]
    public StopBits StopBits { get { return _stopBits; } set { _stopBits = value; } }

    [CategoryAttribute(" MIFComport Settings")]
    [Description("The baudrate use on this MIComport")]
    public baudRate BaudRate { get { return _baudRate; } set { _baudRate = value; } }

    [CategoryAttribute(" MIFComport Settings")]
    [Description("The number of data bits per transmitted/received byte")]
    public dataBit DataBit { get { return _dataBit; } set { _dataBit = value; } }

    [CategoryAttribute(" MIFComport Settings")]
    [Description("Whether to Enable the Data Terminal Ready(DTR) line during communications")]
    public bool DtrEnabled { get { return _DtrEnabled; } set { _DtrEnabled = value; } }

    [CategoryAttribute(" MIFComport Settings")]
    [Description("Whether to Enable the Request To Send(RTS) line during communications")]
    public bool RtsEnabled { get { return _RtsEnabled; } set { _RtsEnabled = value; } }

    [DisplayName("Transfer DelayTime")]
    [CategoryAttribute(" MIFComport Settings")]
    [Description("DelayTime for every Data Transfer")]
    public int DelayTime{ get { return _WaitTime; } set { _WaitTime = value; } }

    [DisplayName("Machine Name")]
    [CategoryAttribute(" MIFComport Settings")]
    public string MachineName { get { return _machineName; } set { _machineName = value; } }
    [DisplayName("Machine ID")]
    [CategoryAttribute(" MIFComport Settings")]
    public string MachineID { get { return _machineID; } set { _machineID = value; } }

    //[CategoryAttribute(" MIFDll Settings")]
    //public string DllName { get { return _DllName; } set { _DllName = value; } }

    //[CategoryAttribute(" MIFDll Settings")]
    //public string DllClass { get { return _DllClass; } set { _DllClass = value; } }

    //[CategoryAttribute(" MIFDll Settings")]
    //public string DllMethod { get { return _DllMethod; } }

    [DisplayName("Class Name")]
    [Description("Select the Machine class name from the list")]
    [CategoryAttribute(" MIFClass Settings")]
    public className Class { get { return _MacClassName; } set { _MacClassName = value; } }

    [DisplayName("Method Name")]
    [CategoryAttribute(" MIFClass Settings")]
    [Description("Method name of the Selected class to invoke the MIComport Control")]
    public string Method { get { return _MacClassMethod; } }

    [CategoryAttribute(" MIFComport Settings")]
    [Description("Log go Write")]
    public WriteLog WritelogFile { get { return _Writelog; } set { _Writelog = value; } }

    [CategoryAttribute(" MIFComport Settings")]
    [Description("Organization ID")]
    public string OrganizationID { get { return _OrgID; } set { _OrgID = value; } }

    [CategoryAttribute(" MIFComport BatchUpload")]
    [Description("Enable/Disable BatchUpload")]
    public bool IsBatchUpload { get { return _IsBatchUpload; } set { _IsBatchUpload = value; } }

    [CategoryAttribute(" MIFComport BatchUpload")]
    [Description("Enable/Disable BatchUpload")]
    public int Interval{ get { return _Interval; } set { _Interval= value; } }
    
    [DisplayName("Upload Automatic")]
    [CategoryAttribute(" MIFComport BatchUpload")]
    [Description("Enable/Disable BatchUpload Automatic")]
    public bool UploadAutomatic{ get { return _Automatic; } set { _Automatic= value; } }

    [DisplayName("IsBrowse Data")]
    [CategoryAttribute(" MIFComport Browse")]
    [Description("Enable/Disable Fetch data from folder")]
    public bool IsFolderData{ get { return _IsBrowseData; } set { _IsBrowseData= value; } }

    [DisplayName("Folder Path")]
    [CategoryAttribute(" MIFComport Browse")]
    [Description("DataFile folder path")]
    public string FolderPath{ get { return _FolderPath; } set { _FolderPath= value; } }

    [DisplayName("UserName")]
    [CategoryAttribute(" MIFComport Browse")]
    [Description("Username for access the network path")]
    public string UserName { get { return _UserName; } set { _UserName= value; } }

    [DisplayName("Password")]
    [CategoryAttribute(" MIFComport Browse")]
    [Description("Password for access the network path")]
    public string Password { get { return _Password; } set { _Password= value; } }
    
    [DisplayName("IP Address")]
    [CategoryAttribute(" MIFComport Browse")]
    [Description("IP access the network path")]
    public string IPAddress { get { return _IP; } set { _IP= value; } }
    

    #endregion

    public MIFSerialPort()
    {
        InitializeComponent();
        this.disconnectToolStripMenuItem.Enabled = false;
        this.lblMacName.Text = _machineName;
    }
    //public void B_Open()
    //{
    //    try
    //    {
    //        _serialPort.BaudRate = (int)_baudRate;
    //        _serialPort.DataBits = (int)_dataBit;
    //        _serialPort.Handshake = _handshake;
    //        _serialPort.Parity = _parity;
    //        _serialPort.DtrEnable = _DtrEnabled;
    //        _serialPort.RtsEnable = _RtsEnabled;
    //        _serialPort.StopBits = _stopBits;


    //        if (ComPort_No != null)
    //        {
    //            // Assign The COMPort
    //            _serialPort.PortName = ComPort_No.ToString();

    //            //Assigning the Event
    //            _serialPort.DataReceived += new SerialDataReceivedEventHandler(_B_serialPort_DataReceived);

    //            // Open the Port
    //            _serialPort.Open();
    //            IsOpen = true;
    //            DisplayString = _serialPort.PortName + " is Open now";
    //        }

    //        try
    //        {
    //            _Type = Type.GetType(Class.ToString());

    //            _MethodInfo = _Type.GetMethod(Method.ToString());
    //            _InvokeParam1 = Activator.CreateInstance(_Type, this);
    //        }
    //        catch (Exception excp)
    //        {
    //            sw = File.AppendText(System.Windows.Forms.Application.StartupPath + "\\SerialPort_Error.log");
    //            sw.WriteLine(DateTime.Now.ToString() + "-(Open()-Calling Class and Methods):" + excp.Message);
    //            sw.Close();
    //            return;
    //        }
    //    }
    //    catch (Exception excp)
    //    {
    //        sw = File.AppendText(System.Windows.Forms.Application.StartupPath + "\\SerialPort_Error.log");
    //        sw.WriteLine(DateTime.Now.ToString() + "-(Open())" + excp.Message);
    //        sw.Close();

    //        DisplayString = excp.Message;

    //        return;
    //    }
    //}

    public void Open()
    {
        try
        {
            // Set the Equipment Name to Display in the Control
            lblMacName.Text = MachineName;

            // Set the RS232 Properties
            _serialPort.BaudRate = (int)_baudRate;
            _serialPort.DataBits = (int)_dataBit;
            _serialPort.Handshake = _handshake;
            _serialPort.Parity = _parity;
            _serialPort.DtrEnable = _DtrEnabled;
            _serialPort.RtsEnable = _RtsEnabled;
            _serialPort.StopBits = _stopBits;


            #region Folder Browsing
            if (IsFolderData)
            {
                this.PicBatchUpload.Visible = IsFolderData;
                try
                {
                    ProcessStartInfo PInfo;
                    Process P;
                    if (_IP == "")
                    {
                        _IP = "127.0.0.1";
                    }
                    if (_IP != "" && _UserName != "" && _Password != "")
                    {
                        //PInfo = new ProcessStartInfo("cmd", @"/c net use \\10.20.2.8 /user:attune A$$une");
                        PInfo = new ProcessStartInfo("cmd", @"/c net use " + _IP + " /user:" + _UserName + " " + Password + "");
                        PInfo.CreateNoWindow = false; //nowindow
                        PInfo.UseShellExecute = true; //use shell
                        P = Process.Start(PInfo);
                        P.WaitForExit(2000); //give it some time to finish
                        P.Close();
                    }
                }
                catch (Exception excp)
                {
                    sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Login_FileHandling.log");
                    sw.WriteLine(DateTime.Now.ToString() + " : Login : " + excp.Message.ToString());
                    sw.Close();
                    return;
                }
                m_Sb = new StringBuilder();
                m_bDirty = false;
                m_bIsWatching = false;
                if (m_bIsWatching)
                {
                    m_bIsWatching = false;
                    m_Watcher.EnableRaisingEvents = false;
                    m_Watcher.Dispose();
                }
                else
                {
                    m_bIsWatching = true;
                    m_Watcher = new System.IO.FileSystemWatcher();
                    m_Watcher.Filter = "*.*";
                    m_Watcher.Path = _FolderPath;
                    m_Watcher.NotifyFilter = NotifyFilters.LastAccess | NotifyFilters.LastWrite
                                         | NotifyFilters.FileName | NotifyFilters.DirectoryName;
                    m_Watcher.Changed += new FileSystemEventHandler(OnChanged);
                    m_Watcher.Created += new FileSystemEventHandler(OnChanged);
                    m_Watcher.EnableRaisingEvents = true;
                }
                DisplayString = _machineName + " Connected";
            }
#endregion
            else if (!_serialPort.IsOpen)
            {
                if (ComPort_No != null)
                {
                    // Assign The COMPort
                    _serialPort.PortName = ComPort_No.ToString();

                    //Assigning the Event
                    _serialPort.DataReceived += new SerialDataReceivedEventHandler(_serialPort_DataReceived);

                    // Open the Port
                    _serialPort.Open();
                    IsOpen = true;
                    DisplayString = _serialPort.PortName + " is Open now";
                }
                objDelDispText = new DelegateDisplayText(DisplayText);
                RawText.Invoke(objDelDispText, DisplayString);
                DisplayString = string.Empty;

                if (_IsBatchUpload)
                {
                    TmrBatchUpload = new Timer();
                    TmrBatchUpload.Tick += TmrBatchUpload_Tick;
                    TmrBatchUpload.Interval = this._Interval;
                    TmrBatchUpload.Enabled = true;
                    this.PicBatchUpload.Visible = _IsBatchUpload;

                }
                else
                {
                    this.PicBatchUpload.Visible = _IsBatchUpload;
                }
                this.PicError.Image = DeviceIntegration.Properties.Resources.icon_serial_monitor;
                this.PicError.Visible = true;
                toolTip1.ToolTipIcon = ToolTipIcon.Info;
                toolTip1.SetToolTip(PicError, "Device Connected Successfully (" + ComPort_No + ")");

                // SubMenu 
                this.comcheckToolStripMenuItem.Enabled = true;
                this.disconnectToolStripMenuItem.Enabled = true;
                this.connectToolStripMenuItem.Enabled = false;
                this.settingsToolStripMenuItem.Enabled = false;
                this.removeToolStripMenuItem.Enabled = false;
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
                // Creating the Instace of the assigned class for the MIFSerialPort Control 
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
            toolTip1.ToolTipIcon = ToolTipIcon.Error;
            toolTip1.SetToolTip(PicError, excp.Message);
            this.PicError.Image = PicError.ErrorImage;
            this.PicError.Visible = true;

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

    private void TmrBatchUpload_Tick(object sender, EventArgs e)
    {
        try
        {
           

        }
        catch (Exception excp)
        {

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
    void _serialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
    {
        try
        {
            ReceivedString = _serialPort.ReadExisting();

            sw = File.AppendText(System.Windows.Forms.Application.StartupPath + "\\" + this._machineName + ".txt");
            sw.WriteLine(DateTime.Now.ToString() + ":" + _serialPort.PortName + ":" + " (R):" + ReceivedString);
            sw.Close();
                        
            _Param = new object[] { ReceivedString, this };
            _MethodInfo.Invoke(_InvokeParam1, _Param);
            
            //objDelegate();
           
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
        catch (Exception excp)
        {
            sw = File.AppendText(System.Windows.Forms.Application.StartupPath + "\\SerialPort_Error.txt");
            sw.WriteLine(DateTime.Now.ToString() + "-(_serialPort_DataReceived):" + excp.StackTrace);
            sw.Close();
        }
    }
    //void _B_serialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
    //{
    //    try
    //    {
    //        ReceivedString = _serialPort.ReadExisting();

    //        sw = File.AppendText(System.Windows.Forms.Application.StartupPath + "\\" + this._machineName + ".txt");
    //        sw.WriteLine(DateTime.Now.ToString() + ":" + _serialPort.PortName + ":" + " (R):" + ReceivedString);
    //        sw.Close();

    //        _Param = new object[] { ReceivedString, this };
    //        _MethodInfo.Invoke(_InvokeParam1, _Param);
    //        objDelegate();
    //    }
    //    catch (Exception excp)
    //    {
    //        sw = File.AppendText(System.Windows.Forms.Application.StartupPath + "\\SerialPort_Error.txt");
    //        sw.WriteLine(DateTime.Now.ToString() + "-(_serialPort_DataReceived):" + excp.Message);
    //        sw.Close();
    //    }
    //}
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
            if (!_serialPort.IsOpen)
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
            else
            {
                MessageBox.Show("Device is Connected. Disconnect it, before change the Settings");
            }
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
            if (!_serialPort.IsOpen)
            {
                if (!_IsBrowseData)
                {
                    this.Open();
                }
            }
            else
            {
                MessageBox.Show("Port Already Opened");
            }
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
            if (_serialPort.IsOpen)
            {
                this._serialPort.Close();

                this.PicError.Visible = false;

                this.comcheckToolStripMenuItem.Enabled = false;
                this.disconnectToolStripMenuItem.Enabled = false;
                this.connectToolStripMenuItem.Enabled = true;
                this.settingsToolStripMenuItem.Enabled = true;
                this.removeToolStripMenuItem.Enabled = true;
            }
            else
            {
                MessageBox.Show("Port Already Closed");
            }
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
            _serialPort.Write(str);

            if (_Writelog == WriteLog.Yes)
            {
                sw = File.AppendText(System.Windows.Forms.Application.StartupPath + "\\" + this._machineName + ".txt");
                sw.WriteLine(DateTime.Now.ToString() +":"+_serialPort.PortName +":"+ " (S):" + str);
                sw.Close();
            }
        }
        catch (Exception excp)
        {

        }

    }
    public void Close()
    {
        _serialPort.Close();
        IsOpen = false;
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
    private void aCKToolStripMenuItem_Click(object sender, EventArgs e)
    {
        if (_serialPort.IsOpen)
            this.Write(((char)6).ToString());
    }
    private void eNQToolStripMenuItem_Click(object sender, EventArgs e)
    {
        if (_serialPort.IsOpen)
            this.Write(((char)5).ToString());
    }
    private void eOTToolStripMenuItem_Click(object sender, EventArgs e)
    {
        if (_serialPort.IsOpen)
            this.Write(((char)4).ToString());
    }
    private void eOTToolStripMenuItem_Click_1(object sender, EventArgs e)
    {

    }
    private void PicBatchUpload_DoubleClick(object sender, EventArgs e)
    {
        try
        {
            if (_IsBatchUpload)
            {
                BatchUpload frmUpload = new BatchUpload(this);
                frmUpload.ShowDialog();
            }
            else
            {

            }

        }
        catch (Exception excp)
        {

        }
    }
    private void PicBatchUpload_Click(object sender, EventArgs e)
    {
       
    }
    // Autoudata data
    private void OnChanged(object sender, FileSystemEventArgs e)
    {
        try
        {
            _Param = new object[] { this, e };

            _SendMethodInfo = _Type.GetMethod("SendTest");

            _SendMethodInfo.Invoke(_InvokeParam1, _Param);

        }
        catch (Exception excp)
        {

        }
    }

    private void RawText_TextChanged(object sender, EventArgs e)
    {

    }
    // End Autoupdate data 
}

class ValueTypeConverter1 : TypeConverter
{
    public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
    {
        string[] myValues = (context.Instance as MIFSerialPort).ComPortNumber;
        return new StandardValuesCollection(myValues);
    }
    public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
    {
        return true;
    }
    public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
    {
        return true;
    }
}
internal class resfinder
{
}
