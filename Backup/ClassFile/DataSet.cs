using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;


class DataSetXML
{
    string strMacId;
    DataTable dtProprties;
    DataRow row;
    DataSet ds;

    clsRegistry objregistry;
    Cryptography ObjCrypt;
    ClsPassword objPass;
    public DataTable CreateDataTable()
    {
        try
        {
            dtProprties = new DataTable();
            dtProprties.TableName = "tblProperties"; //Very important to set the table name when serializing datatables
            dtProprties.Columns.Add(new DataColumn("MachineID", typeof(string)));
            dtProprties.Columns.Add(new DataColumn("MachineName", typeof(string)));
            dtProprties.Columns.Add(new DataColumn("ComPort_No", typeof(string)));
            dtProprties.Columns.Add(new DataColumn("BaudRate", typeof(int)));
            dtProprties.Columns.Add(new DataColumn("Parity", typeof(string)));
            dtProprties.Columns.Add(new DataColumn("DataBit", typeof(string)));
            dtProprties.Columns.Add(new DataColumn("StopBits", typeof(string)));
            dtProprties.Columns.Add(new DataColumn("HandShake", typeof(string)));
            #region DLL
            //dtProprties.Columns.Add(new DataColumn("DllName", typeof(string)));
            //dtProprties.Columns.Add(new DataColumn("DllClass", typeof(string)));
            #endregion
            dtProprties.Columns.Add(new DataColumn("ClassName", typeof(string)));
            dtProprties.Columns.Add(new DataColumn("MethodName", typeof(string)));
            dtProprties.Columns.Add(new DataColumn("DelayTime", typeof(string)));
            dtProprties.Columns.Add(new DataColumn("ProductKey", typeof(string)));
            dtProprties.Columns.Add(new DataColumn("WriteLog", typeof(string)));
            dtProprties.Columns.Add(new DataColumn("DtrEnable", typeof(string)));
            dtProprties.Columns.Add(new DataColumn("RtsEnable", typeof(string)));
            dtProprties.Columns.Add(new DataColumn("OrgID", typeof(string)));
            dtProprties.Columns.Add(new DataColumn("IsBatchUpload", typeof(string)));
            dtProprties.Columns.Add(new DataColumn("Interval", typeof(string)));
            dtProprties.Columns.Add(new DataColumn("UploadAutomatic", typeof(string)));
            dtProprties.Columns.Add(new DataColumn("IsFolderData", typeof(string)));
            dtProprties.Columns.Add(new DataColumn("FolderPath", typeof(string)));
            dtProprties.Columns.Add(new DataColumn("UserName", typeof(string)));
            dtProprties.Columns.Add(new DataColumn("Password", typeof(string)));
            dtProprties.Columns.Add(new DataColumn("IPAddress", typeof(string)));
            return dtProprties;
        }
        catch (Exception excp)
        {
            throw excp;
        }
    }

    public DataTable CreateRow(MIFSerialPort SP, DataTable dt)
    {
        try
        {
            objregistry = new clsRegistry();
            strMacId = objregistry.GetMacAddress();
            ObjCrypt = new Cryptography();
            objPass = new ClsPassword();
            row = dt.NewRow();
            row["MachineID"] = SP.MachineID;
            row["MachineName"] = SP.MachineName;
            if (SP.ComPort_No != null)
                row["ComPort_No"] = SP.ComPort_No;
            else
                row["ComPort_No"] = "";
            row["BaudRate"] = SP.BaudRate;
            row["Parity"] = SP.Parity;
            row["DataBit"] = SP.DataBit;
            row["StopBits"] = SP.StopBits;
            row["HandShake"] = SP.Handshake;
            #region DLL
            //row["DllName"] = SP.DllName;
            //row["DllClass"] = SP.DllClass;
            #endregion
            row["ClassName"] = SP.Class;
            row["MethodName"] = SP.Method;
            row["DelayTime"] = SP.DelayTime;
            row["ProductKey"] = objPass.GetProductKey(objPass.GetNumber(SP.MachineID));         //ObjCrypt.EncryptFunction(strMacId, "MEDIINTERFACE") + objPass.GetNumber(strMacId).ToString();// +;
            row["WriteLog"] = SP.WritelogFile;
            row["DtrEnable"] = SP.DtrEnabled;
            row["RtsEnable"] = SP.RtsEnabled;
            row["OrgID"] = SP.OrganizationID;
            row["IsBatchUpload"] = SP.IsBatchUpload;
            row["Interval"] = SP.Interval;
            row["UploadAutomatic"] = SP.UploadAutomatic;

            row["IsFolderData"] = SP.IsFolderData;
            row["FolderPath"] = SP.FolderPath;
            row["UserName"] = SP.UserName;
            row["Password"] = SP.Password;
            row["IPAddress"] = SP.IPAddress;

            dt.Rows.Add(row);
            return dt;
        }
        catch (Exception excp)
        {
            throw excp;
        }
    }
  
    public void ConvertXML(DataSet ds)
    {
        #region save the dataset to disk
        ds.WriteXml(@"MachineConfig.xml", XmlWriteMode.IgnoreSchema); 
        #endregion
    }
    public DataSet ConvertDataTable()
    {
        ds = new DataSet();
        ds.ReadXml(@"MachineConfig.xml", XmlReadMode.Auto);
        //System.Diagnostics.Debugger.Break();
        return ds;
    }   
}