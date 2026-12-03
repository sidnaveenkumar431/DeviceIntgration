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
    public partial class FrmDBConfig : Form
    {
        bool FlgSave;
        public FrmDBConfig()
        {
            InitializeComponent();
            FlgSave = false;
        }
        private void FrmDBConfig_Load(object sender, EventArgs e)
        {
            try
            {

            }
            catch (Exception excp)
            {

            }
        }

        private void tabDBType_MouseClick(object sender, MouseEventArgs e)
        {

        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            try
            {
                 openFileDialog1.ShowDialog();
                //if(openFileDialog1.show DialogResult.Cancel=DialogResult.OK)
                txtSqliteFile.Text = openFileDialog1.FileName;

            }
            catch (Exception excp) { }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                switch (tabDBType.SelectedTab.Text)
                {
                    case "SQLite":

                        break;
                    case "Sql Server":

                        break;
                    case "Oracle":

                        break;
                    case "MS Access":

                        break;
                    case "Odbc":

                        break;
                    case "WebService":

                        break;
                }
                    
            }
            catch (Exception excp)
            {

            }
        }
    }
}
