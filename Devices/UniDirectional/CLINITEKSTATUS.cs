using System;
using System.Collections.Generic;
using System.Text;
using System.Net;
using System.IO.Ports;
using System.Windows;
class CLINITEKSTATUS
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
    DAL objDAL;
   
    #endregion
    public CLINITEKSTATUS(MIFSerialPort sp)
    {
    }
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
            
                    case (char)13:
                        LI_ETBstring = strDataReceived.Substring(1, strDataReceived.Length - 1);
                        LI_SaveString = LI_SaveString + LI_ETBstring;
                        SaveData(LI_SaveString,sp);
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
           
        }

    }

    public void SaveData(string str,MIFSerialPort sp)
    {
        string[] parray = new string[] { };
        string[] warray = new string[] { };
        string[] sarray = new string[] { };
        string[] tarray = new string[] { };
        int sarraylength = 0;
        try
        {
        
            sarray = str.Split(',');
            sarraylength = sarray.Length;
            if (sarraylength > 0)
            {
                for (int m = 0; m <= sarraylength - 1; m++)
                {
                    if (sarray != null)
                    {
                                                
                        if (m>=12)
                        {
                            if (sarray[m].Length > 1)
                            {
                                
                                objMachineOutput.LIMO_LabID = sarray[4].ToString();
                                LI_InterfaceStatus = 5;
                                LI_DispPatientID = objMachineOutput.LIMO_LabID.Trim();
                                objMachineOutput.LIMM_ID = sp.MachineID;

                                objMachineOutput.LIMM_NAME = sp.MachineName;
                                objMachineOutput.LIMT_TestID = sarray[m].ToString();

                                objMachineOutput.LIMO_Results = sarray[++m].ToString();

                                objMachineOutput.LIMO_Direction = "UNIDIRECTIONAL";
                                objMachineOutput.LIMO_Alarm = ".";
                                objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;
                            }   
                                   
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {

        }
    }
    private int Asc(char p)
    {
        return Convert.ToInt32(((int)p).ToString());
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
