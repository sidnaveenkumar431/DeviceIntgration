using System;
using System.Data;
using System.IO.Ports;
using System.Net;
using System.Threading;
using System.Configuration;
public class UROPLUS
{
    System.IO.StreamWriter sw;
    #region "Variable Declaration"
    
    static string strDataReceived = null;
    static string QPatientID = null;
    static string RPatientID = null;
    int eot = 0;
    char sendChar = '0';
    long CheckSumValue;
    static bool boolETB = false;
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
    static string strETBstring = null;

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

    ClsMachineoutput objMachineOutput = new ClsMachineoutput();
    string MachineID;
    public UROPLUS(MIFSerialPort sp)
    {
    }

    #endregion

    public void QueryManipulation(string strReceived, MIFSerialPort sp)
    {
        char chrReceive;

        try
        {
            for (int i = 0; i <= strReceived.Length - 1; i++)
            {
                chrReceive = Convert.ToChar(strReceived.Substring(i, 1));
                switch (chrReceive)
                {
                    case (char)126:
                        boolETB = false;
                        if (strDataReceived.Contains("LOT"))
                        {
                            LI_ETBstring = strDataReceived;
                            LI_SaveString = LI_SaveString + LI_ETBstring;

                            sp.Write(((char)6).ToString());
                            SaveData(LI_SaveString,sp);
                            strDataReceived = null;
                            LI_SaveString = null;
                            LI_ETBstring = null;
                        }
                        else
                        {
                            strDataReceived = null;
                            LI_SaveString = null;
                            LI_ETBstring = null;
                        }
                        break;
                    case (char)5:
                        sp.Write(((char)6).ToString());
                        break;
                    case (char)4:
                        sp.Write(((char)5).ToString());
                        break;
                    case (char)13:
                        LI_ETBstring = strDataReceived;
                        LI_SaveString = LI_SaveString + LI_ETBstring;
                        sp.Write(((char)6).ToString());
                        strDataReceived = null;
                        strDataReceived = null;
                        LI_ETBstring = null;
                        break;
                    default:
                        LI_DataReceived = LI_DataReceived + chrReceive;
                        break;
                }
            }
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_Log_MediInterface.log");
            sw.WriteLine(DateTime.Now + " : SendTest : " + ex.Message);
            sw.Close();
        }
    }
    public void SaveData(string strSTFReceivedText, MIFSerialPort sp)
    {
        string[] sarray = null;
        string id;
        sarray = strSTFReceivedText.Split((char)10);
        objMachineOutput.LIMM_ID = sp.MachineID;
        objMachineOutput.LIMM_NAME = sp.MachineName;
        try
        {
            for (int k = 0; k <= sarray.Length - 1; k++)
            {
                if (sarray[k].Contains("ID("))
                {
                    string s = sarray[k].Substring(sarray[k].IndexOf('(') + 1, 13);
                    objMachineOutput.LIMO_LabID = s.Trim();
                    LI_DispPatientID = objMachineOutput.LIMO_LabID;
                }
            }
            for (int k = 0; k <= sarray.Length - 1; k++)
            {
                if (k > 3)
                {
                    objMachineOutput.LIMT_TestID = sarray[k].Substring(0, 3);
                    if (sarray[k].Contains("LEU"))
                    {
                        if (sarray[k].Substring(11, sarray[k].Length - 11).Trim() == "neg")
                        {
                            objMachineOutput.LIMO_Results = "Negative";
                        }
                        else if (sarray[k].Substring(11, sarray[k].Length - 11).Trim() == "pos")
                        {
                            objMachineOutput.LIMO_Results = "Positive";
                        }
                        objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                    }
                    else if (sarray[k].Contains("NIT"))
                    {
                        if (sarray[k].Substring(11, sarray[k].Length - 11).Trim() == "neg")
                        {
                            objMachineOutput.LIMO_Results = "Negative";
                        }
                        else if (sarray[k].Substring(11, sarray[k].Length - 11).Trim() == "pos")
                        {
                            objMachineOutput.LIMO_Results = "Positive";
                        }
                        objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                    }
                    else if (sarray[k].Contains("URO"))
                    {
                        string ss = sarray[k].Substring(11, sarray[k].Length - 11).Substring(0, 7).Trim();
                        objMachineOutput.LIMO_Results = ss;
                        objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                    }
                    else if (sarray[k].Contains("PRO"))
                    {
                        if (sarray[k].Substring(11, sarray[k].Length - 11).Trim() == "neg")
                        {
                            objMachineOutput.LIMO_Results = "Negative";
                        }
                        else if (sarray[k].Substring(11, sarray[k].Length - 11).Trim() == "pos")
                        {
                            objMachineOutput.LIMO_Results = "Positive";
                        }
                        objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                    }
                    else if (sarray[k].Contains("pH"))
                    {
                        string ss = sarray[k].Substring(11, sarray[k].Length - 11).Trim();
                        objMachineOutput.LIMO_Results = ss;
                        objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                    }
                    else if (sarray[k].Contains("BLD"))
                    {
                        if (sarray[k].Substring(11, sarray[k].Length - 11).Trim() == "neg")
                        {
                            objMachineOutput.LIMO_Results = "Negative";
                        }
                        else if (sarray[k].Substring(11, sarray[k].Length - 11).Trim() == "pos")
                        {
                            objMachineOutput.LIMO_Results = "Positive";
                        }
                        objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                    }
                    else if (sarray[k].Contains("S.G"))
                    {
                        string ss = sarray[k].Substring(11, sarray[k].Length - 11).Trim();
                        objMachineOutput.LIMO_Results = ss;
                        objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                    }
                    else if (sarray[k].Contains("KET"))
                    {
                        if (sarray[k].Substring(11, sarray[k].Length - 11).Trim() == "neg")
                        {
                            objMachineOutput.LIMO_Results = "Negative";
                        }
                        else if (sarray[k].Substring(11, sarray[k].Length - 11).Trim() == "pos")
                        {
                            objMachineOutput.LIMO_Results = "Positive";
                        }
                        objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                    }
                    else if (sarray[k].Contains("BIL"))
                    {
                        if (sarray[k].Substring(11, sarray[k].Length - 11).Trim() == "neg")
                        {
                            objMachineOutput.LIMO_Results = "Negative";
                        }
                        else if (sarray[k].Substring(11, sarray[k].Length - 11).Trim() == "pos")
                        {
                            objMachineOutput.LIMO_Results = "Positive";
                        }
                        objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                    }
                    else if (sarray[k].Contains("GLU"))
                    {
                        if (sarray[k].Substring(11, sarray[k].Length - 11).Trim() == "neg")
                        {
                            objMachineOutput.LIMO_Results = "Negative";
                        }
                        else if (sarray[k].Substring(11, sarray[k].Length - 11).Trim() == "pos")
                        {
                            objMachineOutput.LIMO_Results = "Positive";
                        }
                        objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_Log_MediInterface.log");
            sw.WriteLine(DateTime.Now + " : SendTest : " + ex.Message);
            sw.Close();
        }
    }

    private int Asc(char p)
    {
        return Convert.ToInt32(((int)p).ToString());
    }
}


