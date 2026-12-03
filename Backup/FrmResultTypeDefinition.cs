using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace DeviceIntegration
{
    public partial class FrmResultTypeDefinition : Form
    {
        DataSet ds;
        ResultType Rt;
        public FrmResultTypeDefinition()
        {
            InitializeComponent();
        }
       
        private void FrmResultTypeDefinition_Load(object sender, EventArgs e)
        {
            try
            {
                Rt = new ResultType();
                ds = new DataSet();
                ds=Rt.ConvertDataSet();
                dgv.DataSource = ds.Tables["ResultType"];
            }
            catch (Exception excp)
            { }
        }
       
        private void FrmResultTypeDefinition_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                Rt = new ResultType();
                ds = new DataSet();
                ds =PopulateDataSet();
                Rt.ConvertXML(ds);
            }
            catch (Exception excp)
            { }
        }
        public DataSet PopulateDataSet()
        {
            DataTable table = new DataTable();
            try
            {
                using (table = new DataTable("ResultType"))
                {
                    DataRow newRow;
                    table.Columns.Add(new DataColumn("MachineID", typeof(string)));
                    table.Columns.Add(new DataColumn("TestID", typeof(string)));
                    table.Columns.Add(new DataColumn("Result", typeof(string)));
                    table.Columns.Add(new DataColumn("Value", typeof(string)));

                    int column;
                    for (int i = 0; i < this.dgv.Rows.Count - 1; i++)
                    {
                        column = 0;
                        newRow = table.NewRow();
                        if (!this.dgv[column, i].FormattedValue.Equals(""))
                            newRow["MachineID"] = this.dgv[column, i].Value.ToString();
                        else
                            newRow["MachineID"] = null;
                        column++;
                        if (!this.dgv[column, i].FormattedValue.Equals(""))
                            newRow["TestID"] = this.dgv[column, i].Value.ToString();
                        else
                            newRow["TestID"] = null;
                        column++;
                        if (!this.dgv[column, i].FormattedValue.Equals(""))
                            newRow["Result"] = this.dgv[column, i].Value.ToString();
                        else
                            newRow["Result"] = null;
                        column++;
                        if (!this.dgv[column, i].FormattedValue.Equals(""))
                            newRow["Value"] = this.dgv[column, i].Value.ToString();
                        else
                            newRow["Value"] = null;

                        table.Rows.Add(newRow);
                    }
                }
                ds = new DataSet();
                ds.Tables.Add(table);

                return ds;
            }
            catch (Exception excp)
            {
                throw excp;
            }
        }
    }
}
