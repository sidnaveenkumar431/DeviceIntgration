using System;
using System.Collections.Generic;
using System.Text;
using System.Net;
using System.IO.Ports;
using System.Windows;

using System.Data;

class CLINITEKADVANTUS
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
    public CLINITEKADVANTUS(MIFSerialPort sp)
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
                        break;
                    case (char)23:
                        sp.Write(((char)6).ToString());
                        LI_ETBstring = strDataReceived.Substring(1, strDataReceived.Length - 1);
                        LI_SaveString = LI_SaveString + LI_ETBstring;
                        LI_ETBstring = null;
                        strDataReceived = null;
                        break;
                    case (char)3:
                        LI_ETBstring = strDataReceived.Substring(1, strDataReceived.Length - 1);
                        LI_SaveString = LI_SaveString + LI_ETBstring;
                        SaveData(LI_SaveString, sp);
                        sp.Write(((char)6).ToString());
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
                                    LI_InterfaceStatus = 3;
                                    sarray[m] = sarray[m].Replace('^', ' ');
                                    parray = sarray[m].Split('|');
                                    Patientid = parray[2].ToString().Trim();
                                    break;
                                case "R":
                                    LI_InterfaceStatus = 5;
                                    LI_DispPatientID = objMachineOutput.LIMO_LabID.ToString().Trim();
                                    objMachineOutput.LIMM_ID = sp.MachineID;
                                    warray = sarray[m].Split('|');
                                    objMachineOutput.LIMM_NAME = sp.MachineName;
                                    objMachineOutput.LIMO_Direction = "Unidirection";
                                    objMachineOutput.LIMT_TestID = warray[3].ToString();
                                    objMachineOutput.LIMO_Alarm = ".";
                                    sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;
                                    if (objMachineOutput.LIMT_TestID.Trim() == "URO")
                                    {
                                        parray = warray[5].Split('^');
                                        objMachineOutput.LIMO_Results = parray[0].ToString();
                                        objMachineOutput.LIMO_Results = ObjRT.SearchResultType(objMachineOutput.LIMM_ID, objMachineOutput.LIMT_TestID, objMachineOutput.LIMO_Results);    
                                        //objMachineOutput.LIMO_Results = ProcessResult(objMachineOutput.LIMO_Results.ToString(), objMachineOutput.LIMT_TestID);
                                        objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                    }
                                    else if (objMachineOutput.LIMT_TestID == "SG")
                                    {
                                        objMachineOutput.LIMO_Results = warray[5].ToString();
                                        if (objMachineOutput.LIMO_Results.Contains(">") || objMachineOutput.LIMO_Results.Contains("<") || objMachineOutput.LIMO_Results.Contains("="))
                                        {
                                            objMachineOutput.LIMO_Results = objMachineOutput.LIMO_Results.Replace(">", "").Trim();
                                            objMachineOutput.LIMO_Results = objMachineOutput.LIMO_Results.Replace("<", "").Trim();
                                            objMachineOutput.LIMO_Results = objMachineOutput.LIMO_Results.Replace("=", "").Trim();
                                        }
                                        objMachineOutput.LIMO_Results = ObjRT.SearchResultType(objMachineOutput.LIMM_ID, objMachineOutput.LIMT_TestID, objMachineOutput.LIMO_Results);

                                        objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                    }
                                    else
                                    {
                                        objMachineOutput.LIMO_Results = warray[5].ToString();
                                        objMachineOutput.LIMO_Results = ObjRT.SearchResultType(objMachineOutput.LIMM_ID, objMachineOutput.LIMT_TestID, objMachineOutput.LIMO_Results);
                                        //objMachineOutput.LIMO_Results = ProcessResult(objMachineOutput.LIMO_Results.ToString(), objMachineOutput.LIMT_TestID);
                                        objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                    }
                                    break;
                                case "P":
                                    LI_InterfaceStatus = 2;
                                    parray = sarray[m].Split('|');
                                    if (parray.Length > 0)
                                    {
                                        if (parray[1].ToString() == "1")
                                        {
                                            objMachineOutput.LIMO_LabID = parray[4].ToString();
                                            LI_DispPatientID = objMachineOutput.LIMO_LabID;
                                            LI_InterfaceStatus = 5;
                                        }
                                    }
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
    private int Asc(char p)
    {
        return Convert.ToInt32(((int)p).ToString());
    }
    public string ProcessResult(string Result, string TestID)
    {

        try
        {
            switch (TestID)
            {
                #region "APOLLO GREAMS-ROAD"
                case "pH":
                    switch (Result)
                    {
                        case "6.0":
                            Result = "6";
                            break;
                        case "5.0":
                            Result = "5";
                            break;
                        case "7.0":
                            Result = "7";
                            break;
                        case "9.0":
                            Result = "9";
                            break;
                        case "8.0":
                            Result = "8";
                            break;

                    }
                    break;
                case "CLA":
                    switch (Result)
                    {
                        case "CLEAR":
                            Result = "Clear";
                            break;
                        case "TURBID":
                            Result = "Turbid";
                            break;
                        case "SL CLOUDY":
                            Result = "Slightly Turbid";
                            break;


                    }
                    break;
                case "COL":
                    switch (Result)
                    {
                        case "STRAW":
                            Result = "Straw";
                            break;
                        case "RED":
                            Result = "Red";
                            break;
                        case "ORANGE":
                            Result = "Orange";
                            break;
                        case "GREEN":
                            Result = "Green";
                            break;
                        case "BROWN":
                            Result = "Brown";
                            break;
                        case "OTHER":
                            Result = "Straw";
                            break;
                    }
                    break;
                case "NIT":
                    switch (Result)
                    {
                        case "POSITIVE":
                            Result = "Positive";
                            break;
                        case "NEGATIVE":
                            Result = "Negative";
                            break;
                        case "TRACE":
                            Result = "Trace";
                            break;


                    }
                    break;
                case "URO":
                    switch (Result)
                    {
                        case "0.2":
                            Result = "Normal";
                            break;
                        case "1.0":
                            Result = "Normal";
                            break;
                        case "2.0":
                            Result = "Normal";
                            break;
                    }
                    break;
                case "PRO":
                    switch (Result)
                    {
                        case "NEGATIVE":
                            Result = "Nil";
                            break;
                        case "TRACE":
                            Result = "Nil";
                            break;
                        case "1+":
                            Result = "+";
                            break;
                        case "2+":
                            Result = "++";
                            break;
                        case "3+":
                            Result = "+++";
                            break;
                        case "4+":
                            Result = "++++";
                            break;
                    }
                    break;
                case "LEU":
                    switch (Result)
                    {
                        case "NEGATIVE":
                            Result = "Nil";
                            break;
                        case "TRACE":
                            Result = "Nil";
                            break;
                        case "1+":
                            Result = "Nil";
                            break;
                        case "2+":
                            Result = "Nil";
                            break;
                        case "3+":
                            Result = "Nil";
                            break;
                        case "4+":
                            Result = "Nil";
                            break;
                    }
                    break;
                case "BLO":
                    Result = "Nil";
                    break;
                case "GLU":
                    switch (Result)
                    {
                        case "NEGATIVE":
                            Result = "Nil";
                            break;
                        case "TRACE":
                            Result = "Trace";
                            break;
                        case "1+":
                            Result = "+";
                            break;
                        case "2+":
                            Result = "++";
                            break;
                        case "3+":
                            Result = "+++";
                            break;
                        case "4+":
                            Result = "++++";
                            break;
                    }
                    break;
                case "KET":
                    switch (Result)
                    {
                        case "NEGATIVE":
                            Result = "Nil";
                            break;
                        case "TRACE":
                            Result = "Nil";
                            break;
                        case "1+":
                            Result = "1+";
                            break;
                        case "2+":
                            Result = "2+";
                            break;
                        case "3+":
                            Result = "3+";
                            break;
                        case "4+":
                            Result = "4+";
                            break;
                    }
                    break;
                case "BIL":
                    switch (Result)
                    {
                        case "NEGATIVE":
                            Result = "Nil";
                            break;
                        case "TRACE":
                            Result = "Nil";
                            break;
                        case "1+":
                            Result = "Nil";
                            break;
                        case "2+":
                            Result = "Nil";
                            break;
                        case "3+":
                            Result = "Nil";
                            break;
                        case "4+":
                            Result = "Nil";
                            break;
                    }
                    break;

            }
                #endregion
                #region "scanworld"
            //    #region 
            //    case "pH":
            //        switch (Result)
            //        {
            //            case "6.0":
            //                Result = "6.0";
            //                break;
            //            case "5.0":
            //                Result = "5.0";
            //                break;
            //            case "7.0":
            //                Result = "7.0";
            //                break;
            //            case "9.0":
            //                Result = "9.0";
            //                break;
            //            case "8.0":
            //                Result = "8.0";
            //                break;

            //        }
            //        break;
            //    case "CLA":
            //        switch (Result)
            //        {
            //            case "CLEAR":
            //                Result = "Clear";
            //                break;
            //            case "TURBID":
            //                Result = "Turbid";
            //                break;
            //            case "SL CLOUDY":
            //                Result = "Slightly Turbid";
            //                break;


            //        }
            //        break;
            //    case "COL":
            //        switch (Result)
            //        {
            //            case "STRAW":
            //                Result = "Straw";
            //                break;
            //            case "RED":
            //                Result = "Red";
            //                break;
            //            case "ORANGE":
            //                Result = "Orange";
            //                break;
            //            case "GREEN":
            //                Result = "Green";
            //                break;
            //            case "BLUE":
            //                Result = "Blue";
            //                break;
            //            case "BROWN":
            //                Result = "Brown";
            //                break;
            //            case "OTHER":
            //                Result = "Straw";
            //                break;


            //        }
            //        break;
            //    case "NIT":
            //        switch (Result)
            //        {
            //            case "POSITIVE":
            //                Result = "Positive";
            //                break;
            //            case "NEGATIVE":
            //                Result = "Negative";
            //                break;
            //            case "TRACE":
            //                Result = "Trace";
            //                break;


            //        }
            //        break;

            //    case "URO":
            //        switch (Result)
            //        {
            //            case "0.2":
            //                Result = "Within Normal Limits";
            //                break;
            //            case "1.0":
            //                Result = "Within Normal Limits";
            //                break;
            //            case "4.0":
            //                Result = "Increased";
            //                break;
            //            case ">=8.0":
            //                Result = "Increased";
            //                break;


            //        }
            //        break;

            //    case "PRO":
            //        switch (Result)
            //        {
            //            case "NEGATIVE":
            //                Result = "Negative";
            //                break;
            //            case "TRACE":
            //                Result = "Trace";
            //                break;
            //            case "1+":
            //                Result = "(+)Positive";
            //                break;
            //            case "2+":
            //                Result = "(++)Positive";
            //                break;
            //            case "3+":
            //                Result = "(+++)Positive";
            //                break;
            //            case "4+":
            //                Result = "(++++)Positive";
            //                break;

            //        }
            //        break;
            //    case "LEU":
            //        switch (Result)
            //        {
            //            case "NEGATIVE":
            //                Result = "Negative";
            //                break;
            //            case "TRACE":
            //                Result = "Trace";
            //                break;
            //            case "1+":
            //                Result = "(+)Positive";
            //                break;
            //            case "2+":
            //                Result = "(++)Positive";
            //                break;
            //            case "3+":
            //                Result = "(+++)Positive";
            //                break;
            //            case "4+":
            //                Result = "(++++)Positive";
            //                break;
            //        }
            //        break;

            //    case "BLO":
            //        switch (Result)
            //        {
            //            case "NEGATIVE":
            //                Result = "Negative";
            //                break;
            //            case "TRACE":
            //                Result = "Trace";
            //                break;
            //            case "1+":
            //                Result = "(+)Positive";
            //                break;
            //            case "2+":
            //                Result = "(++)Positive";
            //                break;
            //            case "3+":
            //                Result = "(+++)Positive";
            //                break;
            //            case "4+":
            //                Result = "(++++)Positive";
            //                break;


            //        }
            //        break;
            //    case "GLU":
            //        switch (Result)
            //        {
            //            case "NEGATIVE":
            //                Result = "Negative";
            //                break;
            //            case "TRACE":
            //                Result = "Trace";
            //                break;
            //            case "1+":
            //                Result = "+";
            //                break;
            //            case "2+":
            //                Result = "++";
            //                break;
            //            case "3+":
            //                Result = "+++";
            //                break;
            //            case "4+":
            //                Result = "++++";
            //                break;


            //        }
            //        break;
            //    case "KET":
            //        switch (Result)
            //        {
            //            case "NEGATIVE":
            //                Result = "Negative";
            //                break;
            //            case "TRACE":
            //                Result = "Trace";
            //                break;
            //            case "1+":
            //                Result = "(+)Positive";
            //                break;
            //            case "2+":
            //                Result = "(++)Positive";
            //                break;
            //            case "3+":
            //                Result = "(+++)Positive";
            //                break;
            //            case "4+":
            //                Result = "(++++)Positive";
            //                break;


            //        }
            //        break;
            //    case "BIL":
            //        switch (Result)
            //        {
            //            case "NEGATIVE":
            //                Result = "Nil";
            //                break;
            //            case "TRACE":
            //                Result = "Trace";
            //                break;
            //            case "1+":
            //                Result = "(+)Positive";
            //                break;
            //            case "2+":
            //                Result = "(++)Positive";
            //                break;
            //            case "3+":
            //                Result = "(+++)Positive";
            //                break;
            //            case "4+":
            //                Result = "(++++)Positive";
            //                break;

            //        }
            //        break;


            //}
            //    #endregion
                #endregion
            return Result;
        }
        catch (Exception excp)
        {

        }
        return Result;

    }
    private string GetResultTypeDefinitionResult(string MacResult, string TestID)
    {
        try
        {
            objDAL = new DAL();
            DataTable DtResult;

            //DtResult=objDAL.getDataTable("Select LIRTD_CONVRESULT LI_RESULTTYPE WHERE LIRTD_RESULTS='"+MacResult+"' AND LIMM_ID='3' AND LIMT_TESTID='"+TestID+"' LI_RESULTTYPE ");
            return MacResult;
        }
        catch (Exception excp)
        {
            return MacResult;
        }
        finally
        {

        }
        return MacResult;

    }
    private string ProcessResults(string res, String TestName)
    {
        try
        {
            if (res == "NEGATIVE")
            {
                res = "Nil";
            }
            else if (res.Contains("+"))
            {
                if (res.Length > 1)
                {
                    if (IsDecimal(res.Substring(0, 1)))
                    {
                        if ((res.Substring(1, 1) == "+"))
                        {
                            int r = Convert.ToInt32(res.Substring(0, 1));
                            res = "";
                            for (int k = 1; k <= r; k++)
                            {
                                res = res + "+";
                            }
                        }
                    }
                }
            }
            else if (TestName == "URO")
            {
                if (res.Contains("^"))
                {
                    string[] tempArr = new string[] { };
                    tempArr = res.Split('^');
                    res = tempArr[0];
                }

            }
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_Log.log");
            sw.WriteLine(DateTime.Now + " : Advantus_ProcessResults : " + ex.Message);
            sw.Close();
        }
        return res;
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
