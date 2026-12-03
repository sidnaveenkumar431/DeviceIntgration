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
public class DIURI_DR7000D
{

    #region "Variable Declaration"
    string MachineID;
    public DIURI_DR7000D(MIFSerialPort sp)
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
    System.IO.StreamWriter sw;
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
    DAL objDAL = new DAL();


    static string strETBstring = null;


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
                        break;
                    case (char)3:
                        sp.Write(((char)6).ToString());
                        SaveData(strDataReceived.Trim(),sp);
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
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\QueryManip_DR7000_Error.txt");
            sw.WriteLine(DateTime.Now + " : QueryManip : " + ex.Message);
            sw.Close();
        }
    }
    public void SaveData(string str, MIFSerialPort sp)
    {
        string[] parray = new string[] { };
        string[] warray = new string[] { };
        string[] sarray = new string[] { };
        string[] tarray = new string[] { };
        int[] sub = new int[] { 5, 20, 4, 5, 6, 6, 5, 6, 4 };
        int testid;
        bool result = false;
        bool aresult = false;
        try
        {
            warray = str.Split((char)13);
            testid = 1;

            //if ((warray[0].Contains("EDIT")))
            objMachineOutput.LIMM_NAME = sp.MachineName;
            objMachineOutput.LIMO_Alarm = ".";
            objMachineOutput.LIMM_ID = sp.MachineID;
            objMachineOutput.LIMO_CreatedBy = "LIS";
            for (int i = 0; i < warray.Length; i++)
            {
                if (warray[i].Contains("ID"))
                {
                    tarray = warray[i].Split(':');
                    objMachineOutput.LIMO_LabID = tarray[1].Trim();
                    continue;
                }
                if (warray[i].Contains("Test Name"))
                {
                    sarray = warray[i].Split(':');
                    objMachineOutput.LIMT_TestID = sarray[1].Trim();
                    continue;
                }
                if (warray[i].Contains("Result"))
                {
                    result = true;
                    continue;
                }
                if (result)
                {
                    result = false;
                    parray = warray[i].Split(' ');
                    int x, y;
                    for (x = 0; x < parray.Length; x++)
                    {
                        if (parray[x].Trim() != "")
                        {
                            aresult = true;
                            break;
                        }
                    }
                    for (y = x + 1; y < parray.Length; y++)
                    {
                        if (parray[y].Trim() != "")
                        {
                            objMachineOutput.LIMO_Results = parray[y].Trim();
                            objMachineOutput.LIMO_CreatedBy = "LIS";
                            objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                            break;
                        }
                    }
                }

            }
            LI_InterfaceStatus = 5;
            LI_DispPatientID = objMachineOutput.LIMO_LabID;
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\SaveData_Ions_Error.txt");
            sw.WriteLine(DateTime.Now + " : SavaData : " + ex.Message);
            sw.Close();
        }
    }
    public void CheckSum(string st)
    {
        int x;
        x = 0;
        int y;
        y = 0;
        try
        {
            for (int i = 0; i <= st.Length - 1; i++)
            {
                x = x + Asc(Convert.ToChar(st.Substring(i, 1).ToString()));
            }
            y = y + (x % 256);
            CheckSumValue = y;
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\CheckSum_Ions_Error.txt");
            sw.WriteLine(DateTime.Now + " : CheckSum : " + ex.Message);
            sw.Close();
        }
    }
    private int Asc(char p)
    {
        return Convert.ToInt32(((int)p).ToString());
    }
}
