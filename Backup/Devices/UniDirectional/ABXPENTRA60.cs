using System;
using System.Data;
using System.IO.Ports;
using System.Net;
using System.IO;
using System.Configuration;
/// <summary>
/// Summary description for Class1
/// </summary>
/// ABX Format

public class ABXPENTRA60
{
    System.IO.StreamWriter sw;

    #region "Variable Declaration"
    // clsMachineLog objMachineLog;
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

    public ABXPENTRA60(MIFSerialPort sp)
    {
    }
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
                    case (char)23:
                        sp.Write(((char)6).ToString());
                        LI_ETBstring = strDataReceived.Substring(1, strDataReceived.Length - 1);
                        LI_SaveString = LI_SaveString + LI_ETBstring;
                        LI_ETBstring = null;
                        strDataReceived = null;
                        break;
                    case (char)3:
                        sp.Write(((char)6).ToString());

                        SaveData(strDataReceived, sp);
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
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_ABXMicro.log");
            sw.WriteLine(DateTime.Now + " : QueryManip : " + ex.Message);
            sw.Close();
        }
    }
    public void SaveData(string str, MIFSerialPort sp)
    {
        bool Status = false;
        string[] parray = new string[] { };
        string[] warray = new string[] { };
        string[] sarray = new string[] { };
        string[] tarray = new string[] { };
        try
        {
            sarray = str.Split((char)13);

            for (int j = 0; j <= sarray.Length - 1; j++)
            {
                if (sarray[j].Length > 1)
                {
                    if (sarray[j].Substring(0, 1) == ("u"))
                    {

                        objMachineOutput.LIMO_LabID = sarray[j].Replace("u", "").Trim();
                        break;
                    }
                }
            }
            for (int j = 2; j <= sarray.Length - 1; j++)
            {
                if (j <= 28)
                {
                    object strTestID;
                    strTestID = (int)Convert.ToChar(sarray[j].Substring(0, 1));
                    objMachineOutput.LIMT_TestID = Convert.ToString(Convert.ToInt32(strTestID));
                    objMachineOutput.LIMO_Results = sarray[j].Substring(1, sarray[j].Length - 2).Trim();
                    objMachineOutput.LIMO_Results = objMachineOutput.LIMO_Results.Replace("S", "").Replace("h","").Replace("L","").Trim();
                    double RValue;
                    bool Rflg = double.TryParse(objMachineOutput.LIMO_Results, out RValue);
                    if (Rflg)
                    {
                        objMachineOutput.LIMO_Results = Convert.ToString(RValue);
                        if (objMachineOutput.LIMT_TestID == "64")
                        {
                            RValue = RValue / 100;
                            objMachineOutput.LIMO_Results = string.Format("{0:0.0}", RValue);
                        }
                    }
                    
                    objMachineOutput.LIMO_Alarm = ".";
                    objMachineOutput.LIMO_Units = ".";
                    objMachineOutput.LIMM_NAME = sp.MachineName;
                    objMachineOutput.LIMM_ID = sp.MachineID;
                    objMachineOutput.LIMO_CreatedDttm = String.Format("{0:MM/dd/yyyy HH:mm:ss}", DateTime.Now);
                    objMachineOutput.LIMO_Direction = "BIDIRECTIONAL";

                    if (objMachineOutput.LIMO_Results == "--.--")
                    {
                        objMachineOutput.LIMO_Results = "0";
                        continue;
                    }
                    objMachineOutput.MachineOutputManipulation(DAL.DBClient);

                    sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;
                }
            }
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_ABXMicro.log");
            sw.WriteLine(DateTime.Now + " : SaveData : " + ex.Message);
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
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_ABXMicro.log");
            sw.WriteLine(DateTime.Now + " : CheckSum : " + ex.Message);
            sw.Close();

        }
    }

    private int Asc(char p)
    {
        return Convert.ToInt32(((int)p).ToString());
    }
}