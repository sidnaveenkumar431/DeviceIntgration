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
using System.IO;

public class RAPIDLAB348
{

    #region "Variable Declaration"
    // string strETB = null;
    ClsMachineoutput objMachineOutput;
    DAL objDAL;
    static string strDataReceived = null;
    static string QPatientID = null;
    static string RPatientID = null;
    static string strETBstring = null;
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
    string logmid;
    int eot = 0;
    char sendChar = '0';
    long CheckSumValue;
    int intStatus = 0;
    string strDispPatientid = null;
    
#endregion

    SerialPort objSpTemp = new SerialPort();
    Timer tmrAdvia;
    int intIsDataArriving = 0;
    public RAPIDLAB348( MIFSerialPort sp)
    {
        objMachineOutput = new ClsMachineoutput();
        objMachineOutput.LIMM_ID = sp.MachineID;
        objMachineOutput.LIMM_NAME = sp.MachineName;
    }
    private void objTimer_Tick(object sender, EventArgs e)
    {
        try
        {
            if (intIsDataArriving > 4)
            {
                objSpTemp.Write(((char)5).ToString());
                System.Threading.Thread.Sleep(2000);
                objSpTemp.Write(((char)4).ToString());
                intIsDataArriving = 0;
            }

            intIsDataArriving = intIsDataArriving + 1;
        }
        catch (Exception ex)
        {
            try
            {
                if (objSpTemp.IsOpen)
                {
                    objSpTemp.Close();
                }

                objSpTemp.Open();

                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Port_Reopen.txt");
                sw.WriteLine(DateTime.Now.ToString() + ":" + objSpTemp.PortName + ":" + objMachineOutput.LIMM_NAME + " :Port OPen Success");
                sw.Close();
            }
            catch (Exception excp)
            {
                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Timer_Fail.txt");
                sw.WriteLine(DateTime.Now.ToString() + ":" + objSpTemp.PortName + ":" + objMachineOutput.LIMM_NAME + ":" + excp.Message);
                sw.Close();
            }

            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\_Error.txt");
            sw.WriteLine(DateTime.Now.ToString() + ":" + ex.Message);
            sw.Close();
        }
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
                    case (char)23:
                        sp.Write(((char)6).ToString());
                        LI_ETBstring = strDataReceived;
                        LI_SaveString = LI_SaveString + LI_ETBstring;
                        LI_ETBstring = null;
                        strDataReceived = null;
                        break;
                    case (char)3:
                        LI_ETBstring = strDataReceived;
                        LI_SaveString = LI_SaveString + LI_ETBstring;
                        SaveData(LI_SaveString, sp);
                        strDataReceived = null;
                        strDataReceived = null;
                        LI_SaveString = null;
                        LI_ETBstring = null;
                        break;

                    default:
                        strDataReceived = strDataReceived + chrReceive;
                        break;
                }
            }
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\RapidLab348_Error.txt");
            sw.WriteLine(DateTime.Now.ToString() + "QueryManip() " + ex.Message);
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
            warray = str.Split(((char)28));
            if ((warray[0].Contains("EDIT")))
            {
                objMachineOutput.LIMO_Alarm = ".";
                objMachineOutput.LIMO_CreatedBy = "LIS";

                for (int i = 0; i <= warray.Length - 1; i++)
                {
                    if (warray[i].Length > 4)
                    {
                        if (warray[i].Contains("iOID"))
                        {
                            parray = warray[i].Split(((char)29));
                            objMachineOutput.LIMO_LabID = parray[1].ToString();
                            LI_InterfaceStatus = 5;
                            LI_DispPatientID = objMachineOutput.LIMO_LabID;
                            break;
                        }
                    }
                }
                for (int i = 0; i <= warray.Length - 1; i++)
                {
                    if (warray[i].Substring(0, 1) == "m" || warray[i].Substring(0, 1) == "c")
                    {
                        tarray = warray[i].Split(((char)29));
                        objMachineOutput.LIMT_TestID = tarray[0].Substring(1, tarray[0].Length - 1).ToString();
                        objMachineOutput.LIMO_Results = tarray[1].ToString();
                        objMachineOutput.LIMO_CreatedBy = "LIS";
                        if (tarray[3].Length > 1)
                        {
                            objMachineOutput.LIMO_Alarm = tarray[3].ToString().Substring(0, 1);
                        }
                        else
                        {
                            objMachineOutput.LIMO_Alarm = ".";
                        }
                        objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                    }
                }
            }
            else if ((warray[0].ToString().ToUpper().Trim().Substring(0, warray[0].Length)) == "SMP_NEW_")
            {
                objMachineOutput.LIMO_Alarm = ".";
                for (int i = 0; i <= warray.Length - 1; i++)
                {
                    if (warray[i].Length > 4)
                    {
                        if (warray[i].Substring(0, 4) == "iOID")
                        {
                            parray = warray[i].Split(((char)29));
                            objMachineOutput.LIMO_LabID = parray[1].ToString();
                            LI_InterfaceStatus = 5;
                            LI_DispPatientID = objMachineOutput.LIMO_LabID;
                            break;
                        }
                    }
                }
                for (int i = 0; i <= warray.Length - 1; i++)
                {
                    if (warray[i].Substring(0, 1) == "m" || warray[i].Substring(0, 1) == "c")
                    {
                        tarray = warray[i].Split(((char)29));
                        objMachineOutput.LIMT_TestID = tarray[0].Substring(1, tarray[0].Length - 1).ToString();
                        objMachineOutput.LIMO_Results = tarray[1].ToString();
                        if (tarray[3].Length > 1)
                        {
                            objMachineOutput.LIMO_Alarm = tarray[3].ToString().Substring(0, 1);
                        }
                        else
                        {
                            objMachineOutput.LIMO_Alarm = ".";
                        }

                        objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                    }
                }
            }
            else if ((warray[0].ToString().ToUpper().Trim().Substring(0, warray[0].Length)).Contains("_NEW_DATA"))
            {
                objMachineOutput.LIMO_Alarm = ".";               
                for (int i = 0; i <= warray.Length - 1; i++)
                {
                    if (warray[i].Length > 4)
                    {
                        if (warray[i].Substring(0, 4) == "iPID")
                        {
                            parray = warray[i].Split(((char)29));
                            objMachineOutput.LIMO_LabID = parray[1].ToString();
                            LI_InterfaceStatus = 5;
                            LI_DispPatientID = objMachineOutput.LIMO_LabID;
                            break;
                        }
                    }
                }
                for (int i = 0; i <= warray.Length - 1; i++)
                {
                    if (warray[i].Substring(0, 1) == "m" || warray[i].Substring(0, 1) == "c")
                    {
                        tarray = warray[i].Split(((char)29));
                        objMachineOutput.LIMT_TestID = tarray[0].Substring(1, tarray[0].Length - 1).ToString();
                        objMachineOutput.LIMO_Results = tarray[1].ToString();
                        if (tarray[3].Length > 1)
                        {
                            objMachineOutput.LIMO_Alarm = tarray[3].ToString().Substring(0, 1);
                        }
                        else
                        {
                            objMachineOutput.LIMO_Alarm = ".";
                        }

                        objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                    }
                }
            }
            else
            { }
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\RapidLab348_Error.txt");
            sw.WriteLine(DateTime.Now.ToString() + "SaveData " + ex.Message);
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
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Log_RapidLab.Log");
            sw.WriteLine(DateTime.Now + "-CheckSum-" + ex.Message);
            sw.Close();
        }
    }
    private int Asc(char p)
    {
        return Convert.ToInt32(((int)p).ToString());
    }
}
