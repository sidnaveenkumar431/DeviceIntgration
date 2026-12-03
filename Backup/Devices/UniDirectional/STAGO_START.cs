using System;
using System.Data;
using System.IO.Ports;
using System.Net;
using System.Windows.Forms;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Text;
using System.Configuration;
using System.Globalization;

class STAGOSTART
{
    #region "Variable Declaration"
    // string strETB = null;
    string MachineID;
    public STAGOSTART(MIFSerialPort sp)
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

    #endregion


    public void QueryManipulation(string strReceived, MIFSerialPort sp)
    {
        try
        {
            char chrReceive;
    
            for (int i = 0; i <= strReceived.Length - 1; i++)
            {
                chrReceive = Convert.ToChar(strReceived.Substring(i, 1));
                switch (chrReceive)
                {

                    case (char)2:
                        strDataReceived = null;
                        sp.Write(((char)6).ToString());
                        break;
                    case (char)3:
                        LI_SaveString = strDataReceived;
                        SaveData(LI_SaveString,sp);
                        strDataReceived = null;
                        break;
                    default:
                        strDataReceived = strDataReceived + chrReceive;
                        break;
                }
            }

        }
        catch (Exception ex)
        {

        }

    }
    public void SaveData(string str,MIFSerialPort sp)
    {

        bool Status = false;
        string[] parray = new string[] { };
        string[] warray = new string[] { };
        string[] sarray = new string[] { };
        string[] tarray = new string[] { };
        string strresult = null;

        DataTable dt;
        try
        {
            if (str != null)
            {
                int j = 37;
                int k = 26;
                for (int i = 1; i <= (str.Length - 27) / 37; i++)
                {
                    strresult = str.Substring(k, j);

                    if (str.Contains("RATIO"))
                    {
                        objMachineOutput.LIMT_TestID = "PT";

                    }
                    else if (str.Contains("Sec"))
                    {
                        objMachineOutput.LIMT_TestID = "Sec";

                    }
                    else if (str.Contains("mg/dl"))
                    {
                        objMachineOutput.LIMT_TestID = "FIB";
                    }
                    objMachineOutput.LIMO_Results = strresult.Substring(13, 8).ToString().Trim();
                    objMachineOutput.LIMM_ID = sp.MachineID;

                    objMachineOutput.LIMO_LabID =  strresult.Substring(0, 12).Trim();
                    objMachineOutput.LIMM_NAME = sp.MachineName;
                    objMachineOutput.LIMO_Alarm = ".";
                    objMachineOutput.LIMO_Direction = "UNIDIRECTIONAL";
                    objMachineOutput.MachineOutputManipulation(DAL.DBClient);


                    if (objMachineOutput.LIMT_TestID.Trim() == "PT")
                    {
                        objMachineOutput.LIMT_TestID = "PT-INR";
                        objMachineOutput.LIMO_Results = strresult.Substring(29, 8).ToString().Trim();
                        objMachineOutput.LIMM_ID = sp.MachineID;
                        objMachineOutput.LIMO_LabID = strresult.Substring(0, 12).Trim(); ;
                        objMachineOutput.LIMM_NAME = sp.MachineName;
                        objMachineOutput.LIMO_Alarm = ".";
                        objMachineOutput.LIMO_Direction = "UNIDIRECTIONAL";
                        objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                    }
                    if (objMachineOutput.LIMT_TestID.Trim() == "FIB")
                    {
                        objMachineOutput.LIMT_TestID = "FIB-mg/dl";
                        objMachineOutput.LIMO_Results = strresult.Substring(22, 7).ToString().Trim();
                        objMachineOutput.LIMM_ID = sp.MachineID;
                        objMachineOutput.LIMO_LabID = strresult.Substring(0, 12).Trim(); ;
                        objMachineOutput.LIMM_NAME = sp.MachineName;
                        objMachineOutput.LIMO_Alarm = ".";
                        objMachineOutput.LIMO_Direction = "UNIDIRECTIONAL";
                        objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                    }

                    if (objMachineOutput.LIMT_TestID.Trim() == "Sec")
                    {

                    }
                    k = k + 37;
                }
            }
        }
        catch (Exception ex)
        {
        }

    }
}

