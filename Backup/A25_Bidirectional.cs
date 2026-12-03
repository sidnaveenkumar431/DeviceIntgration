using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Collections;

namespace DeviceIntegration
{
    public partial class A25_Bidirectional : Form
    {
        DAL ObjDAL;

        Hashtable FileNames = new Hashtable();
        private StringBuilder m_Sb;
        private bool m_bDirty;
        private System.IO.FileSystemWatcher m_Watcher;
        private bool m_bIsWatching;
        public int CurrentLineNumber;
        public int LastCheckedLineNumber;
        public delegate void DelegateDisplayText(string sampleno,string testID,string  Result );
        DelegateDisplayText objDelDispText = null;

        StreamWriter sw;
        public A25_Bidirectional()
        {
            InitializeComponent();

            try
            {
                m_Sb = new StringBuilder();
                m_bDirty = false;
                m_bIsWatching = false;

                if (m_bIsWatching)
                {
                    m_bIsWatching = false;
                    m_Watcher.EnableRaisingEvents = false;
                    m_Watcher.Dispose();
                    //btnWatchFile.BackColor = Color.LightSkyBlue;
                    //btnWatchFile.Text = "Start Watching";

                }
                else
                {
                    m_bIsWatching = true;
                    //btnWatchFile.BackColor = Color.Red;
                    //btnWatchFile.Text = "Stop Watching";

                    m_Watcher = new System.IO.FileSystemWatcher();
                    //if (rdbDir.Checked)
                    //{
                    m_Watcher.Filter = "*.*";
                    m_Watcher.Path = System.Configuration.ConfigurationManager.AppSettings["A25ExportFile"].ToString();
                    //}
                    //else
                    //{
                    //    m_Watcher.Filter = txtFile.Text.Substring(txtFile.Text.LastIndexOf('\\') + 1);
                    //    m_Watcher.Path = txtFile.Text.Substring(0, txtFile.Text.Length - m_Watcher.Filter.Length);
                    //}

                    //if (chkSubFolder.Checked)
                    //{
                    //    m_Watcher.IncludeSubdirectories = true;
                    //}

                    m_Watcher.NotifyFilter = NotifyFilters.LastAccess | NotifyFilters.LastWrite
                                         | NotifyFilters.FileName | NotifyFilters.DirectoryName;
                    m_Watcher.Changed += new FileSystemEventHandler(OnChanged);
                    m_Watcher.Created += new FileSystemEventHandler(OnChanged);

                    m_Watcher.EnableRaisingEvents = true;

                }
            }
            catch (Exception excp)
            {
                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\A25_Error.log");
                sw.WriteLine(DateTime.Now + " : Constructor_A25 : " + excp.Message);
                sw.Close();
            }
        }
        private void OnChanged(object sender, FileSystemEventArgs e)
        {
            try
            {
                string str = e.FullPath;
                System.Threading.Thread.Sleep(1000);

                if (str.Contains("ONLINE") || str.Contains("EXP"))
                {
                    System.IO.StreamReader sr;
                    //FileInfo file = new FileInfo(str);
                    //if (file.Exists)
                    //{
                    CurrentLineNumber = 0;
                    sr = new StreamReader(str);
                    string strline = "";
                    if (e.ChangeType == WatcherChangeTypes.Changed)
                    {
                        if (FileNames.Contains(e.Name))
                        {
                            LastCheckedLineNumber = Convert.ToInt32(FileNames[e.Name]);
                            while ((strline = sr.ReadLine()) != null)
                            {
                                if (LastCheckedLineNumber <= CurrentLineNumber)
                                {
                                    if ((strline != null) && (strline.Trim() != ""))
                                    {
                                        SaveData(strline);
                                    }
                                }
                                CurrentLineNumber++;
                            }
                            LastCheckedLineNumber = CurrentLineNumber;
                            FileNames.Remove(e.Name);
                            FileNames.Add(e.Name, LastCheckedLineNumber);
                        }
                        else
                        {
                            LastCheckedLineNumber = 0;
                            CurrentLineNumber = 0;
                            while ((strline = sr.ReadLine()) != null)
                            {
                                if ((strline != null) && (strline.Trim() != ""))
                                {
                                    SaveData(strline);
                                }
                                CurrentLineNumber++;
                            }
                            //sr.Close();
                            LastCheckedLineNumber = CurrentLineNumber;
                            FileNames.Add(e.Name, LastCheckedLineNumber);
                        }
                    }
                    if (e.ChangeType == WatcherChangeTypes.Created)
                    {
                        if (!FileNames.Contains(e.Name))
                        {
                            LastCheckedLineNumber = 0;
                            CurrentLineNumber = 0;
                            while ((strline = sr.ReadLine()) != null)
                            {
                                if ((strline != null) && (strline.Trim() != ""))
                                {
                                    SaveData(strline);
                                }
                                CurrentLineNumber++;
                            }
                            //sr.Close();
                            LastCheckedLineNumber = CurrentLineNumber;
                            FileNames.Add(e.Name, LastCheckedLineNumber);
                        }
                    }
                    sr.Close();
                    sr = null;
                }
                
            }
            catch (Exception excp)
            {
                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\A25_Error.log");
                sw.WriteLine(DateTime.Now + " : OnChanged_A25 : " + excp.Message);
                sw.Close();
            }
        }
    
        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    
                    btnSearch_Click(sender, e);
                }
            }
            catch (Exception excp)
            { 
            
            }
        }

        private void A25_Bidirectional_Load(object sender, EventArgs e)
        {
            try
            {
                txtBarCode.Focus();
            }
            catch (Exception excp)
            { 
            
            }
        }
        public void SaveData(string str)
        {
            bool Status = false;
            string[] parray = new string[] { };
            string[] warray = new string[] { };
            string[] sarray = new string[] { };
            string[] tarray = new string[] { };
            char[] parray1 = new char[] { '^', '|' };
            ClsMachineoutput objMachineOutput = new ClsMachineoutput();
            try
            {
                sarray = str.Split((char)9);
                objMachineOutput.LIMM_NAME = "A25";
                objMachineOutput.LIMO_LabID = sarray[0].ToString().Trim();
                objMachineOutput.LIMT_TestID = sarray[1].ToString().Trim();
                objMachineOutput.LIMO_Results = sarray[3].ToString().Trim();
                objMachineOutput.LIMO_Alarm = ".";
                objMachineOutput.LIMO_Units = sarray[4].ToString();
                objMachineOutput.LIMM_ID = System.Configuration.ConfigurationManager.AppSettings["MachineID"].ToString();
                objMachineOutput.LIMO_CreatedDttm = String.Format("{0:MM/dd/yyyy HH:mm:ss}", DateTime.Now);
                objMachineOutput.LIMO_Direction = "UNIDIRECTIONAL";
                if (objMachineOutput.LIMO_LabID.ToString() == "")
                {
                    objMachineOutput.LIMO_LabID = ".";
                }

                objMachineOutput.MachineOutputManipulation(DAL.DBClient);

                objDelDispText = new DelegateDisplayText(DisplayText);
                dgvExport.Invoke(objDelDispText, objMachineOutput.LIMO_LabID, objMachineOutput.LIMT_TestID, objMachineOutput.LIMO_Results);

                
            }
            catch (Exception ex)
            {
                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\SaveData_Error.log");
                sw.WriteLine(DateTime.Now + " : SaveData_A25 : " + ex.Message);
                sw.Close();

            }
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtBarCode.Text.Trim() != "")
                {
                    ObjDAL = new DAL();
                    string machineid = System.Configuration.ConfigurationManager.AppSettings["MachineID"].ToString();
                    DataTable dt = GetBarCodeInfo(txtBarCode.Text, machineid);
                    if (dt.Rows.Count > 0)
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            dgv.Rows.Insert(0, dt.Rows[i]["SampleNo"].ToString(), dt.Rows[i]["Name"].ToString(),  dt.Rows[i]["Limt_TestID"].ToString());
                        }
                        lblNoTest.Text = "";
                    }
                    else
                    {
                        lblNoTest.Text = txtBarCode.Text + " - No Test Available, Please Check the SampleNo.";
                    }
                    txtBarCode.Text = "";
                    txtBarCode.Focus();
                }
                else
                {
                    lblNoTest.Text = "Please enter the SampleNo.";
                }
                txtBarCode.Focus();
            }
            catch (Exception excp)
            {
                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\A25_Error.log");
                sw.WriteLine(DateTime.Now + " : Search_A25 : " + excp.Message);
                sw.Close();

            }
        }
        public DataTable GetBarCodeInfo(string s, string machineid)
        {
            DataTable dt = new DataTable();
            try
            {
                ObjDAL = new DAL();
                dt = ObjDAL.ExecuteReader("SELECT Distinct SAMPLENO,Name, LIMT_TESTID FROM VW_LI_TOTALTEST4PATIENTS WHERE LIMM_ID='" + machineid + "' and sampleno='" + s + "' and Convert(varchar, CreateDate,103) ='" + dtp.Value.ToString("dd/MM/yyyy") + "' ");

            }
            catch (Exception excp)
            { 
                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\A25_Error.log");
                sw.WriteLine(DateTime.Now + " : GetBarCodeinfo_A25 : " + excp.Message);
                sw.Close();
            }
            return dt;
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            try
            {
                //Clear the file
                //System.IO.File.WriteAllText(System.Configuration.ConfigurationManager.AppSettings["A25ImportFile"].ToString(), string.Empty);
             
                StreamWriter fw = System.IO.File.AppendText(System.Configuration.ConfigurationManager.AppSettings["A25ImportFile"].ToString());
         
                if (dgv.Rows.Count > 0)
                {
                    for (int i = 0; i < dgv.Rows.Count; i++)
                    {
                        if (dgv.Rows[i].Cells["SampleNo"].Value.ToString().Contains("UR"))
                        {
                            fw.WriteLine("N\tURI\t" + dgv.Rows[i].Cells["SampleNo"].Value.ToString().PadRight(16, ' ') + "\t" + dgv.Rows[i].Cells["TestID"].Value.ToString().PadRight(16, ' ') + "\tPED");
                        }
                        else
                        {
                            fw.WriteLine("N\tSER\t" + dgv.Rows[i].Cells["SampleNo"].Value.ToString().PadRight(16, ' ') + "\t" + dgv.Rows[i].Cells["TestID"].Value.ToString().PadRight(16, ' ') + "\tPED");
                        }
                    }
                    MessageBox.Show("Export File Created");
                }
                fw.Close();
            }
            catch (Exception excp)
            {
                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\A25_Error.log");
                sw.WriteLine(DateTime.Now + " : btnUpload_A25 : " + excp.Message);
                sw.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {

            }
            catch (Exception excp) { }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (DialogResult.Cancel != MessageBox.Show("Do you wants to clear the Upload data?", "A25", MessageBoxButtons.OKCancel, MessageBoxIcon.Information))
                {
                    dgv.Rows.Clear();
                }
            }
            catch (Exception excp)
            { }
        }
        public void DisplayText(string Sampleno,string TestName, string Results)
        {
            try
            {
                if (dgvExport.Rows.Count > 200)
                {
                    dgvExport.Rows.Clear();
                }
                dgvExport.Rows.Insert(0, Sampleno,TestName,Results,DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
            }
            catch (Exception excp)
            {
                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\A25_Error.log");
                sw.WriteLine(DateTime.Now + " : DisplayText : " + excp.Message);
                sw.Close();            
            }
        
        }
    }
}
