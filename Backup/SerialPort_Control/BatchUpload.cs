using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Collections;
using System.Reflection;

public partial class BatchUpload : Form
{
    MIFSerialPort TempSp;

    //Assembly _Assemblies = null;
    Type _Type = null;
    MethodInfo _MethodInfo = null;
    Object _InvokeParam1 = null;
    object[] _Param = null;

    //public BatchUpload(MIFSerialPort sp)
    //{
    //    InitializeComponent();

    //    TempSp = sp;
    //}
    public BatchUpload(MIFSerialPort sp)
    {
        InitializeComponent();
        Title.Text = sp.MachineName;
        TempSp = sp;
    }
    private void BatchUpload_Load(object sender, EventArgs e)
    {
        try
        {

        }
        catch (Exception excp)
        {

        }
    }

    private void BtnClose_Click(object sender, EventArgs e)
    {
        this.Close();
    }

    private void Refresh_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable dt=new DataTable();                           
            QueryCalling QC = new QueryCalling();
            BarCodeList.Items.Clear();
            if (RbtnAll.Checked)
            {
                //dt = QC.GetBarCodeInfo(TempSp.MachineID, dtp);
                foreach ( DataRow dr in dt.Rows)
                {
                    BarCodeList.Items.Add(dr["BarCode"].ToString());
                }
            }
            else if (RbtnPending.Checked)
            {
                dt = QC.GetPedingBarCodeInfo(TempSp.MachineID, dtp);
                foreach (DataRow dr in dt.Rows)
                {
                    BarCodeList.Items.Add(dr["BarCode"].ToString());
                }
            }
        }
        catch (Exception excp)
        {

        }
    }

    private void checkBox1_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            if (checkBox1.Checked)
            {
                if (BarCodeList.Items.Count > 0)
                {
                    for (int i = 0; i < BarCodeList.Items.Count ; i++)
                    {
                        BarCodeList.SetItemChecked(i, true);
                    }
                }
            }
            else
            {
                if (BarCodeList.Items.Count > 0)
                {
                    for (int i = 0; i < BarCodeList.Items.Count; i++)
                    {
                        BarCodeList.SetItemChecked(i, false);
                    }
                }
            }
        }
        catch (Exception excp)
        {

        }
    }

    private void txtBarcode_KeyDown(object sender, KeyEventArgs e)
    {
        try
        {
            if (Keys.Enter == e.KeyCode)
            {
                DataTable dt;
                QueryCalling QC = new QueryCalling();
                dt = QC.GetSearchBarCodeInfo(TempSp.MachineID, dtp, txtBarcode.Text.Trim());
                BarCodeList.Items.Clear();
                foreach (DataRow dr in dt.Rows)
                {
                    BarCodeList.Items.Add(dr["BarCode"].ToString());
                }
            }
        }
        catch (Exception excp)
        {

        }
    }

    private void Upload_Click(object sender, EventArgs e)
    {
        try
        {
            string SampleID = "";

            // Method calling /////////////////////
            _Type = Type.GetType(TempSp.Class.ToString());
            _MethodInfo = _Type.GetMethod("SendTest");
            _InvokeParam1 = Activator.CreateInstance(_Type, TempSp);
                        
            //////////////////////////////////////
            for (int i = 0; i < BarCodeList.CheckedItems.Count; i++)
            {
                SampleID = BarCodeList.CheckedItems[i].ToString();

                _Param = new object[] { SampleID, TempSp };
                _MethodInfo.Invoke(_InvokeParam1, _Param);
            }
        }
        catch (Exception excp)
        {

        }
    }
}