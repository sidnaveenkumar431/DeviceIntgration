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
    public partial class VIDASPC_Bidirectional : Form
    {
        DAL ObjDAL;
        MIFSerialPort sp = new MIFSerialPort();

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
        public VIDASPC_Bidirectional()
        {
            InitializeComponent();

            try
            {
                sp.Open();
            }
            catch (Exception excp)
            {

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
                    QueryCalling QC = new QueryCalling();
                    
                    DataTable dt = GetBarCodeInfo(txtBarCode.Text, machineid);
                    if (dt.Rows.Count > 0)
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            dgv.Rows.Insert(0, dt.Rows[i]["SampleNo"].ToString(), dt.Rows[i]["Name"].ToString(), dt.Rows[i]["Limt_TestName"].ToString(), dt.Rows[i]["Limt_TestID"].ToString());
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
                dt = ObjDAL.ExecuteReader("SELECT Distinct SAMPLENO,Name,Limt_TestName, LIMT_TESTID FROM VW_LI_TOTALTEST4PATIENTS WHERE LIMM_ID='" + machineid + "' and sampleno='" + s + "' and Convert(varchar, CreateDate,103) ='" + dtp.Value.ToString("dd/MM/yyyy") + "' ");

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
