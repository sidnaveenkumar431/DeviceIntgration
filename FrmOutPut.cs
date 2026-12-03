using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace DeviceIntegration
{
    public partial class FrmOutPut : Form
    {
        StreamWriter sw;

        public FrmOutPut()
        {
            InitializeComponent();
        }

        public void LoadMachines()
        {
            DataSetXML sp = new DataSetXML();
            DataSet ds = sp.ConvertDataTable();
            foreach (DataTable dt in ds.Tables)
            {
                cmbDevice.DataSource = dt;
                cmbDevice.DisplayMember = "MachineName";
                cmbDevice.ValueMember = "MachineID";
            }
        }
        private void FrmOutPut_Load(object sender, EventArgs e)
        {
            try
            {
                LoadMachines();
            }
            catch (Exception excp)
            {

            }
        }

        public string GetQuery()
        {
            string Query = "";
            switch (DAL.DBClient)
            {
                case "ATTUNE"://Sql Server
                    Query = " SELECT DEVICEID, SAMPLEID, TESTCODE TESTID, VALUE RESULTS, VALUEUOM UNITS, ABNORMALFLAG FLAGS, ";
                    Query += " cast(CreatedAT as varchar(50))as DATETIME FROM DEVICEINVESTIGATIONDATA ";
                    Query += " Where ";
                    if (textBox1.Text.Trim() != "")
                    {
                        Query += " SAMPLEID='" + textBox1.Text.Trim() + "' And ";
                    }
                    Query += "DeviceID='" + cmbDevice.SelectedValue.ToString() + "' and CreatedAt like '%" + string.Format("{0:M/d/yyyy}", dtpDate.Value) + "%' OR CreatedAt like '%" + string.Format("{0:M-d-yyyy}", dtpDate.Value) + "%' OR CreatedAt like '%" + string.Format("{0:dd-MM-yyyy}", dtpDate.Value) + "%'";
                    
                    break;
                case "APOLLO":
                case "AP.CLINIC":
                case "TCS": // Oracle
                    Query = " SELECT limm_id DEVICEID, limo_labid SAMPLEID, limt_testid TESTID, limo_results RESULTS, '' UNITS, '' FLAGS, ";
                    Query += " limo_createddttm DATETIME FROM labequip.li_machineoutput ";
                    Query += " where limm_id='" + cmbDevice.Text.ToString() + "' and to_char(limo_createddttm,'dd/mm/yyyy') like '" + string.Format("{0:dd/MM/yyyy}", dtpDate.Value) + "'";
                  
                    if (textBox1.Text!= "")
                    {
                        Query += " And limo_labid='" + textBox1.Text.Trim() + "'";
                    }
                    break;
            }
            return Query;
        }

        public DataTable GetPatientInfo()
        {
            DataTable dt = new DataTable();
            try
            {
                DAL ObjDAL = new DAL();
                string Query;
                Query = GetQuery();
                dt = ObjDAL.ExecuteReader(Query);

            }
            catch (Exception excp)
            {

            }
            return dt;
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = GetPatientInfo();
                dgv.DataSource = dt;
            }
            catch (Exception excp)
            { }
        }

        private void Execute_Click(object sender, EventArgs e)
        {
            DataTable dtt = new DataTable();
            DAL ObjDAL = new DAL();
            string Query;
            Query = QueryData.Text;
            
            dtt = ObjDAL.ExecuteReader(Query);
        }
    }
}
