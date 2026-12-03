using System;
using System.Data;
using System.IO.Ports;
using System.Net;
using System.IO;
using System.Configuration;
/// <summary>
/// Summary description for Class1
/// </summary>
public class GENUINEBIOSYSTEM //Haematology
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

    public GENUINEBIOSYSTEM()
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
                    case (char)10:
                        LI_ETBstring = strDataReceived.Substring(0, strDataReceived.Length);

                        LI_SaveString = LI_SaveString + LI_ETBstring;
                        if (LI_SaveString.Contains("SID"))
                        {
                            objMachineOutput.LIMO_LabID = null;
                            objMachineOutput.LIMO_LabID = LI_SaveString.Substring(4);
                            LI_DispPatientID = objMachineOutput.LIMO_LabID;
                        }

                        SaveData(LI_SaveString,sp);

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
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_GenuineBioSystem.log");
            sw.WriteLine(DateTime.Now + " : QueryManip : " + ex.Message);
            sw.Close();
        }
    }
    public void SaveData(string str,MIFSerialPort sp)
    {
        bool Status = false;
        string[] parray = new string[] { };
        string[] warray = new string[] { };
        string[] sarray = new string[] { };
        string[] tarray = new string[] { };
        try
        {
            decimal intResult;
            objMachineOutput.LIMO_Alarm = ".";
            objMachineOutput.LIMM_NAME = sp.MachineName;
            objMachineOutput.LIMM_ID = sp.MachineID;
            objMachineOutput.LIMO_CreatedDttm = String.Format("{0:MM/dd/yyyy HH:mm:ss}", DateTime.Now);
            objMachineOutput.LIMO_Direction = "UniDirectional";
            if (str.Contains("MYTHIC"))
            {
            }
            else if (str.Contains("SID"))
            {
            }
            else if (str.Contains("DATE"))
            {
            }
            else if (str.Contains("WBC CURVE"))
            {
            }
            else if (str.Contains("WBC THRESHOLDS"))
            {
            }
            else if (str.Contains("RBC CURVE"))
            {
            }
            else if (str.Contains("RBC THRESHOLDS"))
            {
            }
            else if (str.Contains("PLT CURVE"))
            {
            }
            else if (str.Contains("PLT THRESHOLDS"))
            {
            }
            else if (str.Contains("ALARMS"))
            {
            }
            else if (str.Contains("INTERPRETIVE_WBC"))
            {
            }
            else if (str.Contains("INTERPRETIVE_PLT"))
            {
            }
            else if (str.Contains("COMMENT"))
            {
            }
            else if (str.Contains("END_RESULT"))
            {
            }
            else if (str.Contains("INTERPRETIVE_RBC"))
            {

            }
            else if (str.Contains("WBC"))
            {
                sarray = str.Split(';');
                objMachineOutput.LIMT_TestID = Convert.ToString(sarray[0]);
                intResult = Convert.ToDecimal(Convert.ToString(sarray[1])) * 1000;
                objMachineOutput.LIMO_Results = Convert.ToString(System.Math.Round(intResult, 0));
                objMachineOutput.MachineOutputManipulation(DAL.DBClient);
            }
            else if (str.Contains("RBC"))
            {
                sarray = str.Split(';');
                objMachineOutput.LIMT_TestID = Convert.ToString(sarray[0]);
                intResult = Convert.ToDecimal(Convert.ToString(sarray[1]));
                objMachineOutput.LIMO_Results = Convert.ToString(intResult);
                objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                //System.Math.Round(0);
            }
            else if (str.Contains("PLT"))
            {
                sarray = str.Split(';');
                objMachineOutput.LIMT_TestID = Convert.ToString(sarray[0]);
                intResult = Convert.ToDecimal(Convert.ToString(sarray[1])) * 1000;
                objMachineOutput.LIMO_Results = Convert.ToString(intResult);
                objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                //System.Math.Round(0);
            }
            else if (str.Contains("MCV"))
            {
                sarray = str.Split(';');
                objMachineOutput.LIMT_TestID = Convert.ToString(sarray[0]);
                intResult = Convert.ToDecimal(Convert.ToString(sarray[1]));
                objMachineOutput.LIMO_Results = Convert.ToString(intResult);
                objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                //System.Math.Round(0);
            }
            else if (str.Contains("MCHC"))
            {
                sarray = str.Split(';');
                objMachineOutput.LIMT_TestID = Convert.ToString(sarray[0]);
                intResult = Convert.ToDecimal(Convert.ToString(sarray[1])) / 10;
                objMachineOutput.LIMO_Results = Convert.ToString(intResult);
                objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                //System.Math.Round(0);
            }
            else if (str.Contains("MCH"))
            {
                sarray = str.Split(';');
                objMachineOutput.LIMT_TestID = Convert.ToString(sarray[0]);
                intResult = Convert.ToDecimal(Convert.ToString(sarray[1]));
                objMachineOutput.LIMO_Results = Convert.ToString(intResult);
                objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                //System.Math.Round(0);
            }
            else if (str.Contains("HCT"))
            {
                sarray = str.Split(';');
                objMachineOutput.LIMT_TestID = Convert.ToString(sarray[0]);
                intResult = Convert.ToDecimal(Convert.ToString(sarray[1]));
                objMachineOutput.LIMO_Results = Convert.ToString(intResult);
                objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                //System.Math.Round(0);
            }
            else if (str.Contains("LYM%"))
            {
                sarray = str.Split(';');
                objMachineOutput.LIMT_TestID = Convert.ToString(sarray[0]);
                intResult = Convert.ToDecimal(Convert.ToString(sarray[1]));
                objMachineOutput.LIMO_Results = Convert.ToString(System.Math.Round(intResult, 0));
                objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                //System.Math.Round(0);
            }
            else if (str.Contains("MON%"))
            {
                sarray = str.Split(';');
                objMachineOutput.LIMT_TestID = Convert.ToString(sarray[0]);
                intResult = Convert.ToDecimal(Convert.ToString(sarray[1]));
                objMachineOutput.LIMO_Results = Convert.ToString(intResult);
                objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                //System.Math.Round(0);
            }
            else if (str.Contains("GRA%"))
            {
                sarray = str.Split(';');
                objMachineOutput.LIMT_TestID = Convert.ToString(sarray[0]);
                intResult = Convert.ToDecimal(Convert.ToString(sarray[1]));
                objMachineOutput.LIMO_Results = Convert.ToString(System.Math.Round(intResult, 0));
                objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                //System.Math.Round(0);
            }
            else
            {
                sarray = str.Split(';');
                objMachineOutput.LIMT_TestID = Convert.ToString(sarray[0]);
                objMachineOutput.LIMO_Results = Convert.ToString(sarray[1]);
                objMachineOutput.MachineOutputManipulation(DAL.DBClient);
            }

            LI_InterfaceStatus = 5;
            LI_DispPatientID = objMachineOutput.LIMO_LabID;

        }
        catch (Exception ex)
        {

            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_GenuineBioSystem.log");
            sw.WriteLine(DateTime.Now + " : SaveData : " + ex.Message + "---->" + str);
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
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_GenuineBioSystem.log");
            sw.WriteLine(DateTime.Now + " : CheckSum : " + ex.Message);
            sw.Close();

        }
    }

    private int Asc(char p)
    {
        return Convert.ToInt32(((int)p).ToString());
    }
}