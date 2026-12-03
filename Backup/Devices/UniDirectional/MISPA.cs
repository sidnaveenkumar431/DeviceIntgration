using System;
using System.Data;
using System.IO.Ports;
using System.Net;
using System.IO;
using System.Configuration;

public class MISPA_EXCEL
{
    #region "Variable Declaration"
    //clsMachineLog objMachineLog;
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
    StreamWriter sw;
    string[] sarray1 = new string[] { };
    public MISPA_EXCEL(MIFSerialPort sp)
    {
    }
    public void QueryManipulation(string strReceived, MIFSerialPort sp)
    {
        try
        {
            string chrReceive;
            sarray1 = strReceived.Split(' ');
            for (int i = 0; i <= sarray1.Length - 1; i++)
            {
                chrReceive = Convert.ToString(sarray1[i].ToString());
                switch (chrReceive)
                {
                    case "FINISH":
                        LI_ETBstring = strDataReceived.Substring(0, strDataReceived.Length);
                        LI_SaveString = LI_SaveString + LI_ETBstring;
                        SaveData(LI_SaveString, sp);
                        strDataReceived = null;
                        LI_SaveString = null;
                        break;
                    default:
                        strDataReceived = strDataReceived + chrReceive;
                        break;
                }
            }
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_Mispa.txt");
            sw.WriteLine(DateTime.Now + " : Query_Manip : " + ex.Message);
            sw.Close();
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
            sarray = str.Split(',');
            LI_InterfaceStatus = 5;
            objMachineOutput.LIMM_NAME = sp.MachineName;
            objMachineOutput.LIMM_ID = sp.MachineID;
            objMachineOutput.LIMO_LabID = sarray[5].ToString().Trim();
            objMachineOutput.LIMT_TestID = sarray[6].ToString().Trim();
            objMachineOutput.LIMO_Results = sarray[7].ToString().Trim();
            objMachineOutput.LIMO_Alarm = ".";
            objMachineOutput.LIMO_Units = sarray[8].ToString();
            objMachineOutput.LIMO_CreatedDttm = String.Format("{0:MM/dd/yyyy HH:mm:ss}", DateTime.Now);
            objMachineOutput.LIMO_Direction = "UNIDIRECTIONAL";
            objMachineOutput.MachineOutputManipulation(DAL.DBClient);
            LI_DispPatientID = objMachineOutput.LIMO_LabID;

        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_Mispa.txt");
            sw.WriteLine(DateTime.Now + " : SaveData : " + ex.Message);
            sw.Close();
        }

    }
}
