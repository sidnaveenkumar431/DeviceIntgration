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
    public partial class Login : Form
    {
        string strUserName;
        string StrPassword;
        Cryptography objcrypt = new Cryptography();
        ClsPassword obj = new ClsPassword();

        public Login()
        {
            InitializeComponent();

//            txtpassword.Text = "mif@123";
        }

        private void Login_Load(object sender, EventArgs e)
        {
            cmduser.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmduser.Text != "")
                {
                    strUserName = cmduser.Text;
                }
                if (txtpassword.Text != "")
                {
                    StrPassword = txtpassword.Text;
                }

                if (strUserName == "Admin" )//&& StrPassword == "mif@123")
                {
                    string s = obj.UniqueMachineId();
                    string ID = StrPassword;
                    string UUID=obj.GetNumber(s).ToString();

                    string DecryptID = objcrypt.EncryptFunction(UUID, "");

                    string strnumber = obj.GetNumber(DecryptID).ToString();
                    //textBox1.Text = s.ToString();
                    if (ID == strnumber)
                    {
                        StaticVariable.Loginflg = true;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Invalid User Name and Password.");
                        txtpassword.Text = "";
                        txtpassword.Focus();
                    }
                }
                else
                {
                    MessageBox.Show("Invalid User Name and Password.");
                    txtpassword.Text = "";
                    txtpassword.Focus();
                }

            }
            catch (Exception excp)
            {

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //Application.Exit();
            this.Close();
        }

        private void Login_KeyDown(object sender, KeyEventArgs e)
        {
            if (Keys.Escape == e.KeyCode)
            {
                Application.Exit();
            }
        }

        private void cmduser_KeyDown(object sender, KeyEventArgs e)
        {
            if (Keys.Enter == e.KeyCode)
                txtpassword.Focus();
        }

        private void txtpassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (Keys.Enter == e.KeyCode)
                button1_Click(sender, e);
        }

        private void BtnGetID_Click(object sender, EventArgs e)
        {
            
            string s = obj.UniqueMachineId();
            MessageBox.Show("Interface ID Created Successfully :"+obj.GetNumber(s).ToString(),"Interface ID",MessageBoxButtons.OK);
        }


    }
}
