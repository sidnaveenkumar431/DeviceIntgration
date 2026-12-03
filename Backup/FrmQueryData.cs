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
    public partial class FrmQueryData : Form
    {
        public FrmQueryData()
        {
            InitializeComponent();
        }

        private void BtnExecute_Click(object sender, EventArgs e)
        {
            DAL objDAL = new DAL();
            DataTable dt = new DataTable();
            try
            {            
                dt = objDAL.ExecuteReader(Query.Text);
                Data.DataSource = dt;
            }
            catch (Exception excp)
            {
                
            }
            finally
            {
                objDAL = null;
                dt = null;
            }
        }

        private void FrmQueryData_Load(object sender, EventArgs e)
        {

        }
    }
}
