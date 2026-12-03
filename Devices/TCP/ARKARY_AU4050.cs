using System;
using System.Collections.Generic;
using System.Text;
using System.Net;
using System.IO.Ports;
using System.Windows;

using System.Data;

class ARKARY_AU4050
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
    //bool boolSendTest = false;
    int intStatus = 0;
    string strDispPatientid = null;
    static string strDispTestID = null;
    static string strDispTestResult = null;


    public static string LI_DispTestID
    {
        set
        {
            strDispTestID = value;
        }
        get
        {
            return strDispTestID;
        }
    }

    public static string LI_DispTestResult
    {
        set
        {
            strDispTestResult = value;
        }
        get
        {
            return strDispTestResult;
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

    ClsMachineoutput objMachineOutput = new ClsMachineoutput();
    DAL objDAL = null;
    #endregion
    static string OrderString;
    public ARKARY_AU4050(MIFSerialPort sp)
    {
    }

    int intResultType = 0;
    StringBuilder sb;


    System.IO.StreamWriter sw;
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
                        if ((LI_QPatientID) != null)
                        {
                            eot = 1;
                            sp.Write(((char)5).ToString());
                        }
                        break;
                    case (char)6:
                        if ((eot == 1) && (LI_QPatientID != null))
                        {
                            SendTest(LI_QPatientID, sp);
                            eot = 0;
                        }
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
                        LI_ETBstring = strDataReceived.Substring(1, strDataReceived.Length - 1);
                        LI_SaveString = LI_SaveString + LI_ETBstring;
                        SaveData(LI_SaveString, sp);
                        strDataReceived = null;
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
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_Log.log");
            sw.WriteLine(DateTime.Now + " : Advantus_QueryManip : " + ex.Message);
            sw.Close();
        }
    }
    public void SaveData(string str, MIFSerialPort sp)
    {
        ResultType ObjRT = new ResultType();

        string[] parray = new string[] { };
        string[] warray = new string[] { };
        string[] sarray = new string[] { };
        string[] tarray = new string[] { };
        string Patientid = null;
        string recChr;
        int sarraylength = 0;
        string strResultValue = "";
        try
        {
            sarray = str.Split((char)13);
            sarraylength = sarray.Length;
            if (sarraylength > 0)
            {
                for (int m = 0; m <= sarraylength - 1; m++)
                {
                    if (sarray != null)
                    {
                        if (sarray[m].Length > 1)
                        {
                            recChr = sarray[m].Substring(0, 1);
                            switch (recChr)
                            {
                                case "H":
                                    LI_InterfaceStatus = 1;
                                    break;
                                case "O":                                    
                                    parray = sarray[m].Split('|');
                                    warray = parray[2].Split('^');
                                    objMachineOutput.LIMO_LabID= warray[0].Trim();
                                    break;
                                case "R":
                                    objMachineOutput.LIMM_ID = sp.MachineID;
                                    warray = sarray[m].Split('|');
                                    objMachineOutput.LIMM_NAME = sp.MachineName;
                                    objMachineOutput.LIMO_Direction = "Unidirection";
                                    tarray = warray[2].Split('^');
                                    objMachineOutput.LIMT_TestID = tarray[3].Trim();
                                    objMachineOutput.LIMO_Alarm = ".";
                                    tarray = warray[3].Split('^');
                                    if (objMachineOutput.LIMT_TestID == "LEU")
                                    {
                                        if (tarray[0].Trim() != "")
                                        {
                                            objMachineOutput.LIMO_Results = tarray[1].Trim();
                                        }
                                        else
                                        {
                                            objMachineOutput.LIMO_Results = tarray[0].Trim();
                                        }
                                    }
                                    if (objMachineOutput.LIMT_TestID == "PH" || objMachineOutput.LIMT_TestID == "S.G." || objMachineOutput.LIMT_TestID == "COLOR")
                                    {
                                        objMachineOutput.LIMO_Results = tarray[1].Trim();
                                    }
                                    else
                                    {
                                        objMachineOutput.LIMO_Results = tarray[0].Trim();
                                    }
                                    if (objMachineOutput.LIMO_Results.Trim() == "")
                                    {
                                        objMachineOutput.LIMO_Results = tarray[1].ToString();
                                    }

                                    if (objMachineOutput.LIMO_Results == "COLORLESS") 
                                    {
                                        objMachineOutput.LIMO_Results = "Colorless";
                                    }
                                    objMachineOutput.LIMO_Results = ObjRT.SearchResultType(objMachineOutput.LIMM_ID, objMachineOutput.LIMT_TestID, objMachineOutput.LIMO_Results);
                                    

                                    objMachineOutput.MachineOutputManipulation(DAL.DBClient);

                                    sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;

                                    break;
                                case "Q":
                                    parray = sarray[m].Split('|');
                                    tarray = parray[2].ToString().Split('^');
                                    OrderString = parray[2];
                                    LI_QPatientID = tarray[0].ToString().Trim();
                                    break;
                                case "L":
                                    //objMachineOutput.LIMT_TestID = "Bile Pigments";
                                    //objMachineOutput.LIMO_Results = "Nil";
                                    //objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                    //objMachineOutput.LIMT_TestID = "Bile Salts";
                                    //objMachineOutput.LIMO_Results = "Nil";
                                    //objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                    //objMachineOutput.LIMT_TestID = "RBC";
                                    //objMachineOutput.LIMO_Results = "Nil";
                                    //objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                    //objMachineOutput.LIMT_TestID = "PUS-Cells";
                                    //objMachineOutput.LIMO_Results = "Nil";
                                    //objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                    //objMachineOutput.LIMT_TestID = "EPI-Cells";
                                    //objMachineOutput.LIMO_Results = "Nil";
                                    //objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                    LI_InterfaceStatus = 6;
                                    objMachineOutput.LIMO_LabID = "";
                                    sarray = null;
                                    break;
                                default:
                                    break;
                            };
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_Log.log");
            sw.WriteLine(DateTime.Now + " : Advantus_SaveData : " + ex.Message);
            sw.Close();
        }
    }
    public void SendTest(string strPatientid, MIFSerialPort sp)
    {
        string str;

        string PatientName = null;
        string PatientAge = null;
        string PatientSex = null;
        string PatientID = null;
        string PatientDOB = null;
        string PatientTestList = null;
        int frameNumber = 0;

        try
        {

            frameNumber = (frameNumber + 1) % 8;
            str = Convert.ToString(frameNumber) + "H|$^&|||AU-4050^11312016^V01.08   1|||||||||201502171652\rP|1\rO|1|" + LI_QPatientID + "||^^^NO1|S\rL|1|N" + ((char)13).ToString() + ((char)3).ToString();
            CheckSum(str);
            sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
            System.Threading.Thread.Sleep(500);

            sp.Write(((char)4).ToString());

            sp.DisplayString = "Uploaded : " + LI_QPatientID + ":" + PatientTestList + "";
            eot = 0;
            str = "";
            LI_QPatientID = null;
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\E411_Error.Log");
            sw.WriteLine(DateTime.Now.ToString() + ": SendTest : " + ex.Message);
            sw.Close();
        }
    }
    public void PatientInfo(DataTable dtTestReq, out string PatientName, out string PatientNumber, out string PatientAge, out string PatientSex, out string PatientDOB, out string strTestList)
    {

        string[] strAge = new string[] { };

        PatientNumber = "";// dtTestReq.Rows[0]["PatientID"].ToString();
        PatientAge = dtTestReq.Rows[0]["Age"].ToString();
        PatientSex = dtTestReq.Rows[0]["Sex"].ToString().Substring(0, 1).ToUpper();
        PatientNumber = dtTestReq.Rows[0]["PatientID"].ToString();
        strTestList = "";

        strAge = dtTestReq.Rows[0]["Age"].ToString().Split(' ');

        PatientName = dtTestReq.Rows[0]["Name"].ToString().Replace(".", " ");

        if (PatientName.Trim().Length > 20)
        {
            PatientName = PatientName.Substring(0, 20);
        }
        if (PatientAge != null && PatientAge != "")
        {
            int Year = Convert.ToInt32(PatientAge);
            PatientDOB = ((Convert.ToInt32(DateTime.Now.Year)) - Year).ToString();
            PatientDOB = PatientDOB + DateTime.Now.ToString("MM") + DateTime.Now.ToString("dd");
        }
        else
        {
            PatientDOB = DateTime.Now.ToString("yyyyMMdd");
        }
    }
    private int Asc(char p)
    {
        return Convert.ToInt32(((int)p).ToString());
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
    
    public static bool IsDecimal(string theValue)
    {
        try
        {
            Convert.ToDouble(theValue);
            return true;
        }
        catch
        {
            return false;
        }
    }
}
