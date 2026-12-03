using System;
using System.Collections.Generic;
using System.Text;
using System.IO.Ports;
using System.Net;
using System.Data;
using System.Windows.Forms;

class COBASU411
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
    ClsMachineoutput objMachineOutput;
    DAL objDAL;
    #endregion
    string[] sarray1 = new string[] { };
    System.IO.StreamWriter sw;
    MIFSerialPort objSpTemp = new MIFSerialPort();
    Timer tmrAdvia;
    int intIsDataArriving = 0;

    public COBASU411(MIFSerialPort sp)
    {
        objMachineOutput = new ClsMachineoutput();
        objDAL = new DAL();
    }

    public void QueryManipulation(string strReceived, MIFSerialPort sp)
    {
        try
        {
            char chrReceive;

            intIsDataArriving = 0;

            for (int i = 0; i <= strReceived.Length - 1; i++)
            {
                chrReceive = Convert.ToChar(strReceived.Substring(i, 1));
                switch (chrReceive)
                {
                    case (char)5:
                        sp.Write(((char)6).ToString());
                        break;
                    case (char)2:
                        strDataReceived = null;
                        break;
                    case (char)23:
                        LI_ETBstring = strDataReceived.Substring(1, strDataReceived.Length - 1);
                        LI_SaveString = LI_SaveString + LI_ETBstring;
                        LI_ETBstring = null;
                        strDataReceived = null;
                        sp.Write(((char)6).ToString());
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
                    case (char)21:
                        sp.Write(((char)5).ToString());
                        break;
                    case (char)6:
                        break;
                    default:
                        strDataReceived = strDataReceived + chrReceive;
                        break;
                }
            }
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Urisys1800_Error.txt");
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
        string[] rarray = new string[] { };
        try
        {
            sarray = str.Split((char)13);

            for (int j = 0; j <= sarray.Length - 1; j++)
            {
                if (sarray[j].Length > 1)
                {
                    string recChr = sarray[j].Substring(0, 1);
                    switch (recChr)
                    {
                        case "H":
                            LI_InterfaceStatus = 1;
                            break;
                        case "R":
                            warray = sarray[j].Split('|');
                            tarray = warray[2].Split('^');
                            objMachineOutput.LIMM_ID = sp.MachineID;
                            objMachineOutput.LIMM_NAME = sp.MachineName;
                            objMachineOutput.LIMO_LabID = LI_DispPatientID.ToString();
                            objMachineOutput.LIMT_TestID = tarray[1].ToString();
                            //WHEN WE ARE USING THE ASTM PLUS PROTOCOL( AROKIASWAMY )    
                            //objMachineOutput.LIMT_TestID = tarray[1].ToString();
                            if (warray[3].Contains("^"))
                            {
                                rarray = warray[3].Split('^');
                                objMachineOutput.LIMO_Results = rarray[0].ToString().Trim();
                                if (rarray.Length > 1)
                                {
                                    if (rarray[1].Contains("+"))
                                        objMachineOutput.LIMO_Alarm = rarray[1];
                                    else
                                        objMachineOutput.LIMO_Alarm = "";
                                }
                            }
                            else
                            {
                                objMachineOutput.LIMO_Results = warray[3].ToString().Trim();
                                objMachineOutput.LIMO_Alarm = ".";
                            }
                            if (DAL.DBClient == "CONTINENTAL")
                            {
                                objMachineOutput.LIMO_Results = ProcessResultContinental(objMachineOutput.LIMO_Results.Trim(), objMachineOutput.LIMT_TestID.Trim());
                            }
                            else
                            {
                                objMachineOutput.LIMO_Results = ProcessResult(objMachineOutput.LIMO_Results.Trim(), objMachineOutput.LIMT_TestID.Trim());
                            }
                            objMachineOutput.LIMO_Alarm = "";
                            objMachineOutput.LIMO_Units = "";
                            objMachineOutput.LIMO_Direction = "UNIDIRECTIONAL";
                            objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                            sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;

                            break;
                        case "O":
                            LI_InterfaceStatus = 3;
                            parray = sarray[j].Split('|');
                            objMachineOutput.LIMO_LabID = parray[2].ToString();
                            LI_DispPatientID = objMachineOutput.LIMO_LabID;
                            break;
                        case "P":
                            break;
                        case "L":
                            LI_InterfaceStatus = 6;
                            break;
                        default:
                            break;
                    };
                }
            }
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Urisys1800_Error.txt");
            sw.WriteLine(DateTime.Now.ToString() + "SaveData " + ex.Message);
            sw.Close();
        }
    }
    public string ProcessResult(string Result)
    {
        try
        {
            switch (Result)
            {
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
                case "POS":
                    Result = "Positive";
                    break;
                case "NEG":
                    Result = "Negative";
                    break;
                case "NORM":
                    Result = "Normal";
                    break;
                case "P.YEL":
                    Result = "P.Yellow";
                    break;
                case "YELLOW":
                    Result = "Yellow";
                    break;
                case "AMBER":
                    Result = "Amber";
                    break;
                case "BROWN":
                    Result = "Brown";
                    break;
                case "ORANGE":
                    Result = "Orange";
                    break;
                case "RED":
                    Result = "Red";
                    break;
                case "GREEN":
                    Result = "Green";
                    break;
                default:
                    //Result = Result;
                    break;
            }
        }
        catch (Exception excp)
        {
        }
        return Result;

    }
    public string ProcessResultContinental(string Result, string TestID)
    {
        try
        {
            switch (TestID)
            {
                case "1":

                    break;
                case "2":

                    break;
                case "3":
                    switch (Result)
                    {
                        case "NEG":
                            Result = "Negative";
                            break;
                        case "25":
                            Result = "+";
                            break;
                        case "100":
                            Result = "++";
                            break;
                        case "500":
                            Result = "+++";
                            break;
                    }
                    break;
                case "4":
                    switch (Result)
                    {
                        case "NEG":
                            Result = "Negative";
                            break;
                        case "POS":
                            Result = "Positive";
                            break;
                    }
                    break;
                #region Blocked
                //#region
                //case "5":
                //    switch (Result)
                //    {
                //        case "NEG":
                //            Result = "Negative";
                //            break;
                //        case "25":
                //        case "0.25":
                //            Result = "+";
                //            break;
                //        case "75":
                //        case "0.75":
                //            Result = "++";
                //            break;
                //        case "150":
                //        case "1.50":
                //            Result = "+++";
                //            break;
                //        case "500":
                //        case "5.00":
                //            Result = "++++";
                //            break;
                //    }
                //    break;
                //case "6":
                //    switch (Result)
                //    {
                //        case "NORM":
                //            Result = "Negative";
                //            break;
                //        case "50":
                //        case "3":
                //            Result = "+";
                //            break;
                //        case "100":
                //        case "6":
                //            Result = "++";
                //            break;
                //        case "300":
                //        case "17":
                //            Result = "+++";
                //            break;
                //        case "1000":
                //        case "56":
                //            Result = "++++";
                //            break;
                //    }
                //    break;
                //case "7":
                //    switch (Result)
                //    {
                //        case "NEG":
                //            Result = "Negative";
                //            break;
                //        case "5":
                //        case "0.5":
                //            Result = "+";
                //            break;
                //        case "15":
                //        case "1.5":
                //            Result = "++";
                //            break;
                //        case "50":
                //        case "5.0":
                //            Result = "+++";
                //            break;
                //        case "150":
                //        case "15.0":
                //            Result = "++++";
                //            break;
                //    }
                //    break;
                //case "8":
                //    switch (Result)
                //    {
                //        case "NORM":
                //            Result = "Negative";
                //            break;
                //        case "1":
                //        case "17":
                //            Result = "+";
                //            break;
                //        case "4":
                //        case "68":
                //            Result = "++";
                //            break;
                //        case "8":
                //        case "135":
                //            Result = "+++";
                //            break;
                //        case "12":
                //        case "200":
                //            Result = "++++";
                //            break;
                //    }
                //    break;
                //case "9":
                //    switch (Result)
                //    {
                //        case "NEG":
                //            Result = "Negative";
                //            break;
                //        case "1":
                //        case "17":
                //            Result = "+";
                //            break;
                //        case "3":
                //        case "50":
                //            Result = "++";
                //            break;
                //        case "6":
                //        case "100":
                //            Result = "+++";
                //            break;
                //    }
                //    break;
                //#endregion
                #endregion
                case "10":
                    switch (Result)
                    {
                        case "NEG":
                            Result = "Negative";
                            break;
                        case "10":
                            Result = "+";
                            break;
                        case "25":
                            Result = "+";
                            break;
                        case "50":
                            Result = "++";
                            break;
                        case "150":
                            Result = "+++";
                            break;
                        case "250":
                            Result = "++++";
                            break;
                    }
                    break;
                case "11":
                    switch (Result)
                    {
                        case "P.YEL":
                            Result = "Pale Yellow";
                            break;
                        case "YELLO":
                            Result = "Yellow";
                            break;
                        case "AMBER":
                            Result = "Amber";
                            break;
                        case "BROWN":
                            Result = "Brown";
                            break;
                        case "ORANG":
                            Result = "Orange";
                            break;
                        case "RED":
                            Result = "Red";
                            break;
                        case "GREEN":
                            Result = "Green";
                            break;
                        case "OTHER":
                            Result = "Other";
                            break;
                    }
                    break;
                case "12":
                    switch (Result)
                    {
                        case "CLEAR":
                            Result = "Clear";
                            break;
                        case "L.TRB":
                            Result = "L.TRB";
                            break;
                        case "TURBD":
                            Result = "Turbd";
                            break;
                    }
                    break;
            }
            return Result;
        }
        catch (Exception excp)
        {

        }
        return Result;
    }
    public string ProcessResult(string Result, string TestID)
    {
        try
        {
            switch (TestID)
            {
                case "1":

                    break;
                case "2":

                    break;
                case "3":
                    switch (Result)
                    {
                        case "NEG":
                            Result = "Negative";
                            break;
                        case "25":
                            Result = "+";
                            break;
                        case "100":
                            Result = "++";
                            break;
                        case "500":
                            Result = "+++";
                            break;
                    }
                    break;
                case "4":
                    switch (Result)
                    {
                        case "NEG":
                            Result = "Negative";
                            break;
                        case "POS":
                            Result = "Positive";
                            break;
                    }
                    break;
                #region Blocked
                //#region
                //case "5":
                //    switch (Result)
                //    {
                //        case "NEG":
                //            Result = "Negative";
                //            break;
                //        case "25":
                //        case "0.25":
                //            Result = "+";
                //            break;
                //        case "75":
                //        case "0.75":
                //            Result = "++";
                //            break;
                //        case "150":
                //        case "1.50":
                //            Result = "+++";
                //            break;
                //        case "500":
                //        case "5.00":
                //            Result = "++++";
                //            break;
                //    }
                //    break;
                //case "6":
                //    switch (Result)
                //    {
                //        case "NORM":
                //            Result = "Negative";
                //            break;
                //        case "50":
                //        case "3":
                //            Result = "+";
                //            break;
                //        case "100":
                //        case "6":
                //            Result = "++";
                //            break;
                //        case "300":
                //        case "17":
                //            Result = "+++";
                //            break;
                //        case "1000":
                //        case "56":
                //            Result = "++++";
                //            break;
                //    }
                //    break;
                //case "7":
                //    switch (Result)
                //    {
                //        case "NEG":
                //            Result = "Negative";
                //            break;
                //        case "5":
                //        case "0.5":
                //            Result = "+";
                //            break;
                //        case "15":
                //        case "1.5":
                //            Result = "++";
                //            break;
                //        case "50":
                //        case "5.0":
                //            Result = "+++";
                //            break;
                //        case "150":
                //        case "15.0":
                //            Result = "++++";
                //            break;
                //    }
                //    break;
                //case "8":
                //    switch (Result)
                //    {
                //        case "NORM":
                //            Result = "Negative";
                //            break;
                //        case "1":
                //        case "17":
                //            Result = "+";
                //            break;
                //        case "4":
                //        case "68":
                //            Result = "++";
                //            break;
                //        case "8":
                //        case "135":
                //            Result = "+++";
                //            break;
                //        case "12":
                //        case "200":
                //            Result = "++++";
                //            break;
                //    }
                //    break;
                //case "9":
                //    switch (Result)
                //    {
                //        case "NEG":
                //            Result = "Negative";
                //            break;
                //        case "1":
                //        case "17":
                //            Result = "+";
                //            break;
                //        case "3":
                //        case "50":
                //            Result = "++";
                //            break;
                //        case "6":
                //        case "100":
                //            Result = "+++";
                //            break;
                //    }
                //    break;
                //#endregion
                #endregion
                case "10":
                    switch (Result)
                    {
                        case "NEG":
                            Result = "Negative";
                            break;
                        case "10":
                            Result = "+";
                            break;
                        case "25":
                            Result = "+";
                            break;
                        case "50":
                            Result = "++";
                            break;
                        case "150":
                            Result = "+++";
                            break;
                        case "250":
                            Result = "++++";
                            break;
                    }
                    break;
                case "11":
                    switch (Result)
                    {
                        case "P.YEL":
                            Result = "Pale Yellow";
                            break;
                        case "YELLO":
                            Result = "Yellow";
                            break;
                        case "AMBER":
                            Result = "Amber";
                            break;
                        case "BROWN":
                            Result = "Brown";
                            break;
                        case "ORANG":
                            Result = "Orange";
                            break;
                        case "RED":
                            Result = "Red";
                            break;
                        case "GREEN":
                            Result = "Green";
                            break;
                        case "OTHER":
                            Result = "Other";
                            break;
                    }
                    break;
                case "12":
                    switch (Result)
                    {
                        case "CLEAR":
                            Result = "Clear";
                            break;
                        case "L.TRB":
                            Result = "L.TRB";
                            break;
                        case "TURBD":
                            Result = "Turbd";
                            break;
                    }
                    break;
            }
            return Result;
        }
        catch (Exception excp)
        {

        }
        return Result;

    }

    public string ProcessRemark(string Remark)
    {
        try
        {
            switch (Remark)
            {
                case "1+":
                    Remark = "+";
                    break;
                case "2+":
                    Remark = "++";
                    break;
                case "3+":
                    Remark = "+++";
                    break;
                case "4+":
                    Remark = "4+";
                    break;
                case "5+":
                    Remark = "5+";
                    break;
                default:
                    //Result = Result;
                    break;
            }
        }
        catch (Exception excp)
        {
        }
        return Remark;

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
}
