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
using System.Threading;
using System.IO;

class VESMATIC20
{
    #region "Variable Declaration"
    // string strETB = null;
    public VESMATIC20(MIFSerialPort sp)
    {
       
    }

    static string strDataReceived = null;
    static string QPatientID = null;
    static string RPatientID = null;
    int eot = 0;
    char sendChar = '0';
    long CheckSumValue;
    //bool boolSendTest = false;
    //static bool boolETB = false;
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
    //DAL objDAL;
    
    static string strETBstring = null;

    //static string strSaveString = null;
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
    StreamWriter sw;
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
                        sp.Write(((char)6).ToString());
                        break;
                    case (char)13:
                        LI_SaveString = strDataReceived;
                        SaveData(LI_SaveString, sp);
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


        try
        {

            if (str != null)
            {
                if (str.Contains("=") && (!str.Contains("SAMPLE")))
                {
                    objMachineOutput.LIMM_ID = sp.MachineID;
                    objMachineOutput.LIMM_NAME = sp.MachineName;
                    objMachineOutput.LIMO_Alarm = " ";
                    objMachineOutput.LIMO_Direction = "UNIDIRECTIONAL";
                    strresult = str.Substring(6, str.Length - 6).Trim();
                    strresult = strresult.Replace('_', ' ');
                    if (strresult.Length > 13)
                    {

                        objMachineOutput.LIMO_LabID = strresult.Substring(0, 13).Trim();
                        objMachineOutput.LIMO_LabID = objMachineOutput.LIMO_LabID.Replace(".", "");
                        objMachineOutput.LIMO_Results = strresult.Substring(13, 4).Trim();

                        objMachineOutput.LIMT_TestID = "ESR";

                        if (objMachineOutput.LIMO_Results == "SAMPLE ABSENT")
                        {

                        }
                        else
                        {
                            objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            
        }

    }
}

