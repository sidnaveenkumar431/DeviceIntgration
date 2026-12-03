using System;
using System.Collections.Generic;
using System.Text;
using System.IO.Ports;
using System.Net;

class ALIFAX_URINE
{
    #region "Variable Declaration"
    // string strETB = null;
    string MachineID, MachineName;
    public ALIFAX_URINE(MIFSerialPort sp)
    {

    }
    static string strDataReceived = null;
    static string QPatientID = null;
    static string RPatientID = null;
    int eot = 0;
    char sendChar = '0';
    long CheckSumValue;
    bool boolSendTest = false;
    static bool boolETB = false;
    private string strETB;
    private static string strLI_SaveString;
    public string LI_ETB
    {
        get { return strETB; }
        set { strETB = value; }
    }
    public string LI_RPatientID
    {
        get { return RPatientID; }
        set { RPatientID = value; }
    }

    public static string LI_SaveString
    {
        set
        {
            strLI_SaveString = value;
        }
        get
        {
            return strLI_SaveString;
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

    public string LI_QueryPatientID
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

    public string LI_ResultPatientID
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
    public int LI_Eot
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


    ClsMachineoutput objMachineOutput = new ClsMachineoutput();
    DAL objDAL;


    static string strETBstring = null;

    static string strSaveString = null;
    int intStatus = 0;

    string strDispPatientid = null;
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


    string logmid;
    public string LI_Machineidlog
    {
        set
        {
            logmid = value;
        }
        get
        {
            return logmid;
        }
    }

    // clsMachineLog objMachinelog;


    #endregion
    System.IO.StreamWriter sw;

    public void QueryManipulation(string strReceived, MIFSerialPort sp)
    {

        char chrReceive;

        try
        {
            for (int i = 0; i <= strReceived.Length - 1; i++)
            {
                chrReceive = Convert.ToChar(strReceived.Substring(i, 1));
                switch (chrReceive)
                {
                    case (char)1:
                        boolETB = false;
                        strDataReceived = null;
                        break;
                    case (char)2:
                        boolETB = false;
                        strDataReceived = null;
                        break;
                    case (char)5:
                        //sp.Write(((char)6).ToString());
                        break;
                    case (char)4:
                        LI_ETBstring = strDataReceived.Substring(0, strDataReceived.Length - 1);
                        LI_SaveString = LI_SaveString + LI_ETBstring;
                        SaveData(LI_SaveString,sp);
                        sp.Write(((char)6).ToString());
                        strDataReceived = null;
                        LI_SaveString = null;
                        LI_ETBstring = null;
                        break;
                    case (char)3:
                        LI_ETBstring = strDataReceived.Substring(0, strDataReceived.Length - 1);
                        LI_SaveString = LI_SaveString + LI_ETBstring;
                        SaveData(LI_SaveString,sp);
                        sp.Write(((char)6).ToString());
                        strDataReceived = null;
                        LI_SaveString = null;
                        LI_ETBstring = null;
                        break;
                    default:
                        LI_DataReceived = LI_DataReceived + chrReceive;

                        break;
                }
            }

        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Alifax_UrineError.Log");
            sw.WriteLine(DateTime.Now + " : QueryManip : " + ex.Message);
            sw.Close();
        }

    }
    public void SaveData(string strSTFReceivedText,MIFSerialPort sp)
    {
        string[] warray = null;

        try
        {
            warray = strSTFReceivedText.Split('@');

            objMachineOutput.LIMO_LabID = warray[0].ToString().Trim();
            LI_DispPatientID = objMachineOutput.LIMO_LabID;
            objMachineOutput.LIMM_ID = sp.MachineID;
            objMachineOutput.LIMM_NAME = sp.MachineName;
            objMachineOutput.LIMO_Alarm = ".";
            objMachineOutput.LIMO_Direction = "UNIDIRECTIONAL";
            objMachineOutput.LIMO_Results = warray[3].ToString().Trim();
            objMachineOutput.LIMT_TestID = "URINE";
            sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;
            objMachineOutput.MachineOutputManipulation(DAL.DBClient);
            LI_DispPatientID = objMachineOutput.LIMO_LabID;
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Alifax_UrineError.Log");
            sw.WriteLine(DateTime.Now + " : SavaData : " + ex.Message);
            sw.Close();
        }
    }

    private int Asc(char p)
    {
        return Convert.ToInt32(((int)p).ToString());
    }
}

