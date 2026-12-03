using System;
using System.Collections.Generic;
using System.Text;
using System.IO.Ports;
using System.Net;
using System.Data;
using System.Windows.Forms;

class MINIVIDAS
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
    System.IO.StreamWriter sw;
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
    int intIsDataArriving = 0;

    public MINIVIDAS(MIFSerialPort sp)
    { }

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
                        break;
                    case (char)5:
                        sp.Write(((char)6).ToString());
                        break;
                    case (char)4:
                        LI_CommStatus = 0;
                        break;
                    case (char)30:
                        break;
                    case (char)29:
                        sp.Write(((char)6).ToString());
                        LI_ETBstring = strDataReceived.Substring(1, strDataReceived.Length - 1);
                        LI_SaveString = LI_SaveString + LI_ETBstring;
                        SaveData(LI_SaveString,sp);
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
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\MiniVidas_Error.txt");
            sw.WriteLine(DateTime.Now.ToString() + "QueryManip() " + ex.Message);
            sw.Close();
        }
    }
    public void SaveData(string str,MIFSerialPort sp)
    {
        string[] parray = new string[] { };
        string[] warray = new string[] { };
        string[] sarray = new string[] { };
        string[] tarray = new string[] { };
        try
        {

            sarray = str.Split('|');


            objMachineOutput.LIMM_ID = sp.MachineID;
            objMachineOutput.LIMM_NAME = sp.MachineName;
            objMachineOutput.LIMO_LabID = sarray[4].Substring(2, sarray[4].Length - 2);
            LI_DispPatientID = objMachineOutput.LIMO_LabID.ToString().Trim();
            objMachineOutput.LIMT_TestID = sarray[5].Substring(2, sarray[5].Length - 2);

            warray = sarray[10].Split(' ');
            objMachineOutput.LIMO_Results = warray[0].Substring(2, warray[0].Length - 2).ToString().Trim();
                            if (objMachineOutput.LIMO_Results == "<")
            {
                objMachineOutput.LIMO_Results = "<" + warray[1].ToString().Trim();
            }
            else if (objMachineOutput.LIMO_Results == ">")
            {
                objMachineOutput.LIMO_Results = ">" + warray[1].ToString().Trim();
            }
            if (warray.Length > 1)
            {
                objMachineOutput.LIMO_Units = warray[1].ToString();
            }
            else
            {
                objMachineOutput.LIMO_Units = ".";
            }
            objMachineOutput.LIMO_Alarm = ".";
            objMachineOutput.LIMO_CreatedDttm = String.Format("{0:MM/dd/yyyy HH:mm:ss}", DateTime.Now);
            if (objMachineOutput.LIMO_LabID.ToString() == "")
            {
                objMachineOutput.LIMO_LabID = "NO_ID";
            }
            objMachineOutput.LIMO_Direction = "UNIDIRECTIONAL";
            objMachineOutput.LIMO_Alarm = ".";

            if (objMachineOutput.LIMO_Results.Contains("u") || objMachineOutput.LIMO_Results.Contains("s"))
            {
                objMachineOutput.LIMO_Results = objMachineOutput.LIMO_Results.Replace('u', ' ').Trim();
                objMachineOutput.LIMO_Results = objMachineOutput.LIMO_Results.Replace('s', ' ').Trim();
            }

            objMachineOutput.MachineOutputManipulation(DAL.DBClient);
            sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;

        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\MiniVidas_Error.txt");
            sw.WriteLine(DateTime.Now.ToString() + "SaveData " + ex.Message);
            sw.Close();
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
            throw ex;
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
