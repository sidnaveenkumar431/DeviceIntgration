using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO.Ports;

namespace DeviceIntegration
{
    public partial class BatchUpload : Form
    {
        MIFSerialPort sp;
        public BatchUpload()
        {
            InitializeComponent();
            sp = LoadMachines();
        }
        private void BatchUpload_Load(object sender, EventArgs e)
        {
            try
            {

            }
            catch (Exception excp)
            { }
            finally
            { }
        }
        public MIFSerialPort LoadMachines()
        {
            MIFSerialPort SP = new MIFSerialPort();
            try
            {
                rtbRawData.Text = "";
                SP.MachineID = "";
                SP.MachineName = "";
                SP.ComPort_No = "COM24";
                SP.BaudRate = (MIFSerialPort.baudRate)Enum.Parse(typeof(MIFSerialPort.baudRate), "9600");
                SP.DataBit = (MIFSerialPort.dataBit)Enum.Parse(typeof(MIFSerialPort.dataBit), "8");
                SP.StopBits = (StopBits)Enum.Parse(typeof(StopBits), "One");
                SP.Handshake = (Handshake)Enum.Parse(typeof(Handshake), "None");
                SP.WritelogFile = (MIFSerialPort.WriteLog)Enum.Parse(typeof(MIFSerialPort.WriteLog), "Yes");
                SP.Class = (MIFSerialPort.className)Enum.Parse(typeof(MIFSerialPort.className), "VITROS250");
                SP.DelayTime = Convert.ToInt32("5000");
                SP.DtrEnabled = true;
                SP.RtsEnabled = true;
                SP.OrganizationID = "";
                SP.IsBatchUpload = false;
                SP.Interval = Convert.ToInt32("5000");
                SP.UploadAutomatic = false;
                SP.IsFolderData = false;
                SP.FolderPath = "";
                SP.UserName = "";
                SP.Password = "";
                SP.IPAddress = "";
                //SP.B_Open();
                this.Text = SP.MachineName;
            }
            catch (Exception excp)
            { }
            finally
            { }
            return SP;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {

            }
            catch (Exception excp)
            { }
            finally
            { }
        }

        private void chkSelectAll_CheckedChanged(object sender, EventArgs e)
        {
            try
            {

            }
            catch (Exception excp)
            { }
            finally
            { }
        }
    }
}
