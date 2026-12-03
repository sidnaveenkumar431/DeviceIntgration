using System;
using System.Collections.Generic;
using System.Text;
using System.IO.Ports;
using System.Net;
using System.Data;
using System.Xml;
class ALPHASWELAB
{
    #region "Variable Declaration"
    static string strDataReceived = null;
    static string strETBstring = null;
    static string QPatientID = null;
    static string RPatientID = null;
    static string strSaveString = null;
    static int eot = 0;
    char sendChar = '0';
    long CheckSumValue;
    bool boolSendTest = false;
    int intStatus = 0;
    string strDispPatientid = null;
    static string[] PatIDArray = null;
    public static string LI_QPatientID
    {
        set
        {
            QPatientID = value;
        }
        get
        {
            return QPatientID;
        }
    }
    public int LI_InterfaceStatus
    {
        set
        {
            intStatus = value;
        }
        get
        {
            return intStatus;
        }
    }
    public string LI_DispPatientID
    {
        set
        {
            strDispPatientid = value;
        }
        get
        {
            return strDispPatientid;
        }
    }
    public static string LI_DataReceived
    {
        set
        {
            strDataReceived = value;
        }
        get
        {
            return strDataReceived;
        }
    }
    public static string LI_ETBstring
    {
        set
        {
            strETBstring = value;
        }
        get
        {
            return strETBstring;
        }
    }
    public long LI_CheckSumValue
    {
        set
        {
            CheckSumValue = value;
        }
        get
        {
            return CheckSumValue;
        }
    }
    public static string LI_SaveString
    {
        set
        {
            strSaveString = value;
        }
        get
        {
            return strSaveString;
        }
    }
    public static string LI_strDataReceived
    {
        set
        {
            strDataReceived = value;
        }
        get
        {
            return strDataReceived;
        }
    }

    public static string LI_ResultPatientID
    {
        set
        {
            RPatientID = value;
        }
        get
        {
            return RPatientID;
        }
    }
    public static int LI_Eot
    {
        set
        {
            eot = value;
        }
        get
        {
            return eot;
        }
    }

    public char LI_SendChar
    {
        set
        {
            sendChar = value;
        }
        get
        {
            return sendChar;
        }
    }
    string MachineID;
    ClsMachineoutput objMachineOutput = new ClsMachineoutput();
    DAL objDAL;
    #endregion

    string[] sarray1 = new string[] { };

    int AckCheck = 0;
    int EnqCheck = 0;
    int Commstatus = 0;

    public int LI_AckCheck
    {
        set
        {
            AckCheck = value;
        }
        get
        {
            return AckCheck;
        }
    }
    public int LI_EnqCheck
    {
        set
        {
            EnqCheck = value;
        }
        get
        {
            return EnqCheck;
        }
    }
    public int LI_CommStatus
    {
        set
        {
            Commstatus = value;
        }
        get
        {
            return Commstatus;
        }
    }


    public ALPHASWELAB(MIFSerialPort sp)
    {
        
    }
    public void QueryManipulation(string strReceived, MIFSerialPort sp)
    {
        try
        {
            LI_InterfaceStatus = 0;
            LI_CommStatus = 1;
            
            if (strReceived.Contains("End:Chksum"))
            {
                LI_SaveString += strReceived;
                SaveData(LI_SaveString, sp);
                LI_SaveString = null;
                strReceived = null;
            }
            else
            {
                LI_SaveString += strReceived;
                strReceived = null;
            }
            LI_CommStatus = 0;
        }
        catch (Exception ex)
        {

        }
    }
    public void SaveData(string str, MIFSerialPort sp)
    {
        string[] parray = new string[] { };
        string[] warray = new string[] { };
        string[] sarray = new string[] { };
        string[] tarray = new string[] { };
        try
        {
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(str);
            XmlNodeList PatientHeaderNodes = doc.SelectNodes("sample/smpinfo/p/n");
            string ValueSinfo = "";
            string ParameterSinfo;
            LI_InterfaceStatus = 5;
            foreach (XmlNode node in PatientHeaderNodes)
            {
                ParameterSinfo = node.InnerText;
                if (node.NextSibling != null)
                {
                    ValueSinfo = Convert.ToString(node.NextSibling.InnerText);
                }
                if (ParameterSinfo == "ID")
                {
                    objMachineOutput.LIMO_LabID = ValueSinfo;
                    LI_DispPatientID = objMachineOutput.LIMO_LabID;
                    break;
                }
            }
            XmlNodeList Testnodes = doc.SelectNodes("sample/smpresults/p/n");
            foreach (XmlNode node in Testnodes)
            {

                objMachineOutput.LIMT_TestID = node.InnerText;
                if (node.NextSibling != null)
                {
                    objMachineOutput.LIMO_Results = node.NextSibling.InnerText;
                    if (objMachineOutput.LIMT_TestID == "WBC")
                    {
                        objMachineOutput.LIMO_Results = Convert.ToInt32(Convert.ToDouble(objMachineOutput.LIMO_Results) * 1000).ToString();
                    }
                    if (objMachineOutput.LIMT_TestID == "PLT")
                    {
                        objMachineOutput.LIMO_Results = String.Format("{0:0.00}",(Convert.ToDecimal(objMachineOutput.LIMO_Results) / 100));
                    }
                }
                objMachineOutput.LIMO_Alarm = ".";
                objMachineOutput.LIMO_Units = ".";
                
                objMachineOutput.LIMM_ID = sp.MachineID;
                objMachineOutput.LIMM_NAME = sp.MachineName;
                objMachineOutput.LIMO_CreatedDttm = String.Format("{0:MM/dd/yyyy HH:mm:ss}", DateTime.Now);
                objMachineOutput.LIMO_Direction = "UIDIRECTIONAL";
                objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;
                //  objMachineOutput.MachineOutputManipulation("MYSQL");
                //objMachineOutput.SP_MachineOutput("");

                /*code to insert the results*/
            }
        }
        catch (Exception ex)
        {

        }
    }
    public void CheckSum(string st)
    {
        int x;
        x = 0;

        try
        {
            for (int i = 0; i <= st.Length - 1; i++)
            {
                x = x + Asc(Convert.ToChar(st.Substring(i, 1).ToString()));
            }
            CheckSumValue = x;
        }
        catch (Exception ex)
        {

        }
    }
    private int Asc(char p)
    {
        return Convert.ToInt32(((int)p).ToString());
    }
    public void SendEnq(SerialPort sp)
    {
        sp.Write(((char)5).ToString());
        EnqCheck = 1;
    }
}
