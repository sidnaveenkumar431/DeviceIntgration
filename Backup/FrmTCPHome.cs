using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using System.IO;
using System.Reflection;
using System.IO.Ports;

namespace DeviceIntegration
{
    public partial class FrmHome1 : Form
    {
        Cryptography ObjCrypt;
        string strMacId;
        clsRegistry objregistry;
       
        public FrmHome1()
        {
            InitializeComponent();
            objregistry = new clsRegistry();
            ObjCrypt = new Cryptography();
        }
        public void SerialPortMenu(bool flg)
        {
            serialPortToolStripMenuItem.Visible = flg;
        }
        public void MakeSerialPortOnROff(bool flg)
        {
            try
            {
                foreach (Control c in AddPanel.Controls)
                {
                    string s = c.GetType().Name;
                    if ("MIFSerialPort" == c.GetType().Name)
                    {
                        ((MIFSerialPort)c).ShowMenu(flg);
                    }
                }
            }
            catch (Exception excp)
            {

            }
        }
        public void LoadMachines()
        {
            try
            {
                ClsPassword objpass = new ClsPassword();
                string ProductKey;
                string MachineID;
                DataSetXML sp = new DataSetXML();
                DataSet ds;
                MIFNotify.Text = "";

                int FormHeight = 0;
                int FormWidth = 1000;
                int ctlCount = 0;

                //int DBit=8;
                ds = sp.ConvertDataTable();
                strMacId = objregistry.GetMacAddress();
                foreach (DataTable dt in ds.Tables)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        ProductKey = dr["ProductKey"].ToString();
                        MachineID = dr["MachineID"].ToString();
                        if (ProductKey == objpass.GetProductKey(objpass.GetNumber(MachineID)))
                        {
                            MIFSerialPort SP = new MIFSerialPort();
                            SP.MachineID = dr["MachineID"].ToString();
                            SP.MachineName = dr["MachineName"].ToString();
                            SP.ComPort_No = dr["ComPort_No"].ToString();
                            SP.BaudRate = (MIFSerialPort.baudRate)Enum.Parse(typeof(MIFSerialPort.baudRate), dr["BaudRate"].ToString());
                            SP.DataBit = (MIFSerialPort.dataBit)Enum.Parse(typeof(MIFSerialPort.dataBit), dr["DataBit"].ToString());
                            SP.StopBits = (StopBits)Enum.Parse(typeof(StopBits), dr["StopBits"].ToString());
                            SP.Handshake = (Handshake)Enum.Parse(typeof(StopBits), dr["HandShake"].ToString());
                            SP.WritelogFile = (MIFSerialPort.WriteLog)Enum.Parse(typeof(MIFSerialPort.WriteLog), dr["WriteLog"].ToString());
                            //SP.DllName = dr["DllName"];
                            //SP.DllClass = dr["DllClass"];

                            SP.Class = (MIFSerialPort.className)Enum.Parse(typeof(MIFSerialPort.className), dr["ClassName"].ToString());
                            SP.DelayTime = Convert.ToInt32(dr["DelayTime"]);
                            SP.DtrEnabled = (dr["DtrEnable"]).ToString() == "True" ? true : false;
                            SP.RtsEnabled = (dr["RtsEnable"]).ToString() == "True" ? true : false;
                            SP.OrganizationID = dr["OrgID"].ToString();
                            SP.IsBatchUpload = (dr["IsBatchUpload"]).ToString() == "True" ? true : false;
                            SP.Interval = Convert.ToInt32(dr["Interval"].ToString());
                            SP.UploadAutomatic = (dr["UploadAutomatic"]).ToString() == "True" ? true : false;
                            SP.IsFolderData = (dr["IsFolderData"]).ToString() == "True" ? true : false;
                            SP.FolderPath = dr["FolderPath"].ToString();
                            SP.UserName = dr["UserName"].ToString();
                            SP.Password = dr["Password"].ToString();
                            SP.IPAddress = dr["IPAddress"].ToString();
                            SP.AssignName();

                            SP.ShowMenu(false);
                            AddPanel.Controls.Add(SP);
                            SP.Open();
                            MIFNotify.Text += SP.MachineName + ",";
                            ctlCount++;
                            FormHeight = SP.Height;
                        }
                        else
                        {

                        }

                    }
                }
                if (MIFNotify.Text != "")
                    MIFNotify.Text = MIFNotify.Text.Substring(0, MIFNotify.Text.Length - 1);

                if (ctlCount == 1)
                {
                    this.Height = 240;
                    this.Width = 510;
                }
                else  {                    
                    this.Height = (ctlCount * FormHeight) + 100;
                    this.Width = 510;
                }
                
            }
            catch (Exception excp)
            { }
            finally
            { }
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
        public void ResizeForm()
        {

        }
        private void FrmHome_Load(object sender, EventArgs e)
        {
            //SetConnectionString();
            MakeSerialPortOnROff(false);

            LoadMachines();

            this.StartPosition = FormStartPosition.CenterScreen;

        }
        private void loginToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (!StaticVariable.Loginflg)
                {
                    Login frm = new Login();
                    frm.ShowDialog();
                    if (StaticVariable.Loginflg)
                    {
                        loginToolStripMenuItem.Text = "LogOut";
                        SerialPortMenu(true);
                    }
                    MakeSerialPortOnROff(true);
                }
                else
                {
                    loginToolStripMenuItem.Text = "Login";
                    SerialPortMenu(false);
                    StaticVariable.Loginflg = false;
                    MakeSerialPortOnROff(false);
                }
            }
            catch (Exception excp)
            {

            }
        }
        private void addNewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                MIFSerialPort SP = new MIFSerialPort();
                AddPanel.Controls.Add(SP);
            }
            catch (Exception excp)
            {

            }
        }
        private void dataBaseConfigurationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                FrmDBConfig frm = new FrmDBConfig();
                frm.ShowDialog();
            }
            catch (Exception excp)
            { }
        }
        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                int FormHeight = 0;
                int FormWidth = 1000;
                int ctlCount = 0;

                DataSetXML sp = new DataSetXML();
                DataSet ds = new DataSet();
                DataTable dt = sp.CreateDataTable();
                foreach (Control ctl in AddPanel.Controls)
                {
                    if (typeof(MIFSerialPort) == ctl.GetType())
                    {
                        ctlCount++;
                        dt = sp.CreateRow((MIFSerialPort)ctl, dt);
                        FormHeight = ctl.Height;
                    }
                }
                ds.Tables.Add(dt);
                sp.ConvertXML(ds);

                if (ctlCount == 1)
                {
                    this.Height = 240;
                    this.Width = 510;
                    ctlCount++;
                }
                else if ((ctlCount % 2) != 0)
                {
                    ctlCount++;

                    this.Height = ((ctlCount / 2) * FormHeight) + 100;
                    this.Width = FormWidth;
                }
                
            }
            catch (Exception excp)
            {
                MessageBox.Show(excp.Message);
            }
            finally
            { }
        }
        public void FindOdd()
        {
           

        }
        private void AddPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        MIFSerialPort sp1 = new MIFSerialPort();

        private void FrmHome_SizeChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.WindowState == FormWindowState.Minimized)
                {
                    this.Hide();
                    MIFNotify.Visible = true;
                    MIFNotify.ShowBalloonTip(1000, "Device Integration", "Welcome To Device Integration", ToolTipIcon.Info);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void MIFNotify_DoubleClick(object sender, EventArgs e)
        {
            this.Visible = true;
            this.WindowState = FormWindowState.Normal;
            MIFNotify.Visible = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            StreamReader sr = new StreamReader("c:\\CA500_String.txt");
            string s = sr.ReadLine();
            MIFSerialPort sp1=new MIFSerialPort();
            sp1.MachineID = "232";
            sp1.MachineName = "COBAS8000";
            sp1.ComPort_No = "COM1";
            sp1.BaudRate = (MIFSerialPort.baudRate)Enum.Parse(typeof(MIFSerialPort.baudRate), "9600");
            sp1.DataBit = (MIFSerialPort.dataBit)Enum.Parse(typeof(MIFSerialPort.dataBit), "8");
            sp1.StopBits = (StopBits)Enum.Parse(typeof(StopBits), "One");
            sp1.Handshake = (Handshake)Enum.Parse(typeof(StopBits), "None");
            sp1.Open();
            SYSMEXCS2000i objcs = new SYSMEXCS2000i(sp1);            
            while (s != null)
            {              
                objcs.QueryManipulation(s, sp1);
                s = sr.ReadLine();
            }
        }
        private void outPutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmOutPut frm = new FrmOutPut();
            frm.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //double d= Convert.ToDouble(textBox1.Text);
            //string x = String.Format("{0:##}", d);
            //MessageBox.Show(Convert.ToInt32(Convert.ToDouble(x)).ToString());
        }

        private void queryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmQueryData obj = new FrmQueryData();
            obj.ShowDialog();
        }
        public void PatientInfo(DataTable dtTestReq, out string PatientName, out string PatientNumber, out string PatientAge, out string PatientSex, out string PatientDOB, out string strTestList)
        {
            string[] strAge = new string[] { };

            PatientNumber = "";// dtTestReq.Rows[0]["PatientID"].ToString();
            PatientAge = dtTestReq.Rows[0]["Age"].ToString();
            PatientSex = dtTestReq.Rows[0]["Sex"].ToString().Substring(0, 1).ToUpper();
            //PatientID = ""; //dtTestReq.Rows[0]["PatientID"].ToString();
            strTestList = "";

            #region DataFectching

            strAge = dtTestReq.Rows[0]["Age"].ToString().Split(' ');
            PatientName = dtTestReq.Rows[0]["Name"].ToString().Replace(".", " ");

            if (PatientName.Trim().Length > 20)
            {
                PatientName = PatientName.Substring(0, 20);
            }
            if (PatientAge != null && PatientAge != "")
            {
                int Year = Convert.ToInt32(PatientAge);
                PatientDOB = ((Convert.ToInt32(DateTime.Now.Year)) - Year).ToString();
                PatientDOB = PatientDOB + DateTime.Now.ToString("MM") + DateTime.Now.ToString("dd");
            }
            else
            {
                PatientDOB = DateTime.Now.ToString("yyyyMMdd");
            }
            string StrTest = "";

            string diffcount = "";
            string Cbc = "";
            string Ret = "";

            for (int i = 0; i <= dtTestReq.Rows.Count - 1; i++)
            {

                StrTest = dtTestReq.Rows[i]["MachineTestID"].ToString().Trim();

                if (StrTest.Contains("%"))
                {
                    diffcount = @"^^^^BASO#\^^^^BASO%\^^^^EO#\^^^^EO%\^^^^IG#\^^^^IG%\^^^^LYMPH#\^^^^LYMPH%\^^^^MONO#\^^^^MONO%\^^^^NEUT#\^^^^NEUT%\^^^^NRBC#\^^^^NRBC%\";
                }
                else if (StrTest.Contains("RET"))
                {
                    Ret = @"^^^^WBC\^^^^RBC\^^^^HGB\^^^^HCT\^^^^MCV\^^^^MCH\^^^^MCHC\^^^^PLT\^^^^RDW-SD\^^^^RDW-CV\^^^^PDW\^^^^MPV\^^^^P-LCR\^^^^PCT\^^^^NEUT#\^^^^LYMPH#\^^^^MONO#\^^^^EO#\^^^^BASO#\^^^^NEUT%\^^^^LYMPH%\^^^^MONO%\^^^^EO%\^^^^BASO%\^^^^NRBC#\^^^^NRBC%\^^^^IG#\^^^^IG%\^^^^RET#\^^^^RET%\^^^^HFR\^^^^MFR\^^^^LFR\^^^^IRF\^^^^IPF\^^^^RET-HE\^^^^PLT-F\";
                }
                else
                {
                    Cbc += "^^^^" + dtTestReq.Rows[i]["MachineTestID"].ToString().Trim() + @"\";
                }
                
            }
            if (Ret != "")
            {
                strTestList = Ret;
            }
            else if ((diffcount != "") && (Cbc != "") && (Cbc.Contains("RDW")))
            {
                strTestList = @"^^^^BASO#\^^^^BASO%\^^^^EO#\^^^^EO%\^^^^IG#\^^^^IG%\^^^^LYMPH#\^^^^LYMPH%\^^^^MONO#\^^^^MONO%\^^^^NEUT#\^^^^NEUT%\^^^^NRBC#\^^^^NRBC%\^^^^P-LCR\^^^^P-MFV\^^^^PCT\^^^^PDW\^^^^PLT\^^^^RBC\^^^^RDW-CV\^^^^RDW-SD\^^^^WBC\^^^^HCT\^^^^HGB\^^^^MCH\^^^^MCHC\^^^^MCV\^^^^MPV\";
            }
            else if ((diffcount != "") && (Cbc != ""))
            {
                strTestList = diffcount + Cbc;
            }
            else if (diffcount != "")
            {
                strTestList = diffcount;
            }
            else
            {
                strTestList = Cbc;
            }
            if (strTestList.Length > 0)
            {
                strTestList = strTestList.Substring(0, strTestList.Length - 1);
            }
            #endregion
        }
        private void button1_Click_1(object sender, EventArgs e)
        {
            
    //string PatientName = null;
    //string PatientAge = null;
    //string PatientSex = null;
    //string PatientID = null;
    //string PatientDOB = null;
    //string PatientTestList = null;
    
    //        MIFSerialPort sp=new MIFSerialPort();
    //        QueryCalling QC = new QueryCalling();
    //                          DataTable    DtOrder = QC.GetPatientInfo("2", "11", DAL.DBClient);

    //                            if (DtOrder.Rows.Count > 0)
    //                            {
    //                                PatientInfo(DtOrder, out PatientName, out PatientID, out PatientAge, out PatientSex, out PatientDOB, out PatientTestList);

    //                            }
            ////MIFSerialPort sp = new MIFSerialPort();
            ////sp.MachineID = "A1800_NE";
            ////ADVIA1800 obj = new ADVIA1800(sp);

            ////obj.QueryManipulation("1R 010100220140915144358N042993150            CONDORJOSEPHPAU                 M 4900000000 1.011 21M   139.7    XYZ 23M   107.0    XYZ F7", sp);
            //obj.QueryManipulation("2Q 020227042487034     42993156     42993150     42993130     42993640     42993614     42993601     42993123     42993169     42993132     42993105     42993124     42993102     42993152     42993644     42993142     42993149     42993157     42993133     42993122     42993113     42993166     42993126     42993136     42993603     42993623     42487030      3D", sp);
            //obj.SendTest(sp);
            //string ss = "|Test:RF    |07/11/14|17:19|12345680|<|10.00  |IU/mL |\n";
            MIFSerialPort sp1 = new MIFSerialPort();
            ADVIA1800 objcs = new ADVIA1800(sp1);
            StreamReader sr = new StreamReader(@"C:\String\QueryAdvia1800.txt");
            string s = sr.ReadLine();
            while (s != null)
            {
                objcs.QueryManipulation(s, sp1);
                s = sr.ReadLine();
            }

           

        }

        private void resultTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                FrmResultTypeDefinition frm = new FrmResultTypeDefinition();
                frm.ShowDialog();
            }
            catch (Exception excp)
            { }
        }

        private void serviceCheckToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                FrmServiceCheck frm = new FrmServiceCheck();
                frm.ShowDialog();
            }
            catch (Exception excp)
            { }
        }

        //private void button1_Click(object sender, EventArgs e)
        //{
        //    StreamReader sr = new StreamReader("c:\\VARIENT II.log");
        //    string s = sr.ReadLine();
        //    while (s != null)
        //    {
        //        objcs = new CENTAURCP(sp1);
        //        objcs.QueryManipulation(s, sp1);
        //        s = sr.ReadLine();
        //    }
        //}

        //private void button1_Click(object sender, EventArgs e)
        //{
        //    StreamReader sr = new StreamReader("c:\\prakashstring2.txt");
        //    string s = sr.ReadLine();
        //    while (s != null)
        //    {
        //        objcs = new DIRUICS400(sp1);
        //        objcs.QueryManipulation(s, sp1);
        //        s = sr.ReadLine();
        //    }
        //}
    }
}

