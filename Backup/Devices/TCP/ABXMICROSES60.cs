using System;
using System.Data;
using System.IO.Ports;
using System.Net;
using System.Configuration;
using System.Text;
using System.IO;


public class ABXMICROSES60
{

    #region "Variable Declaration"

    StreamWriter sw;
    static string strDataReceived = null;
    static string strETBstring = null;
    static string QPatientID = null;
    static string RPatientID = null;
    static string strSaveString = null;
    static string strRackAndTubePostion = null;
    static int eot = 0;
    char sendChar = '0';
    long CheckSumValue;
    bool boolSendTest = false;
    int intStatus = 0;
    string strDispPatientid = null;
    static string[] PatIDArray = null;

    public static string LI_RackAndTubePostion
    {
        set
        {
            strRackAndTubePostion = value;
        }
        get
        {
            return strRackAndTubePostion;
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
    string MachineID;
    ClsMachineoutput objMachineOutput = new ClsMachineoutput();
    DAL objDAL = new DAL();
    #endregion
    public ABXMICROSES60(MIFServer sp)
    {

    }
    public void QueryManipulation(string strReceived, MIFServer sp)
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
                        if (LI_QPatientID != null)
                        {
                            eot = 1;
                            sp.Write(((char)5).ToString());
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
                        LI_SaveString = null;
                        break;
                    case (char)6:
                        //if (eot == 1 && LI_QPatientID != null)
                        //{
                        //    SendTest(LI_QPatientID, sp);
                        //}
                        break;
                    default:
                        strDataReceived = strDataReceived + chrReceive;
                        break;
                }
            }
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\ABXMICROES60_Error.txt");
            sw.WriteLine(DateTime.Now.ToString() + ":QueryMani: " + ex.Message);
            sw.Close();
        }
    }
    public void SaveData(string str, MIFServer sp)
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
                    string recChr = sarray[j].Substring(0, 1);
                    switch (recChr)
                    {
                        case "H":
                            LI_InterfaceStatus = 1;
                            break;
                        case "R":
                            LI_InterfaceStatus = 5;
                            warray = sarray[j].Split('|');
                            objMachineOutput.LIMM_NAME = sp.MachineName;
                            objMachineOutput.LIMM_ID = sp.MachineID;
                            objMachineOutput.LIMO_Direction = "BIDIRECTIONAL";
                            tarray = warray[2].ToString().Split('^');
                            objMachineOutput.LIMT_TestID = tarray[3].ToString().Trim();
                            objMachineOutput.LIMO_Results = warray[3].Trim();
                            objMachineOutput.LIMO_Alarm = warray[6].Trim();
                            objMachineOutput.LIMO_Units = "";
                            objMachineOutput.MachineOutputManipulation(DAL.DBClient);

                            sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;
                            break;
                        case "O":
                            LI_InterfaceStatus = 3;
                            parray = sarray[j].Split('|');

                            parray = parray[2].Split('^');
                            objMachineOutput.LIMO_LabID = parray[0].ToString().Trim();
                            objMachineOutput.LIMO_LabID = objMachineOutput.LIMO_LabID.Replace("*", "").Trim();
                            LI_DispPatientID = objMachineOutput.LIMO_LabID;

                            break;
                        case "Q":
                            LI_InterfaceStatus = 4;
                            parray = str.Split('|');
                            parray = parray[2].Split(new char[] { '^' }, StringSplitOptions.RemoveEmptyEntries);
                            LI_QPatientID = parray[0].Replace("*", "").Trim();
                            eot = 1;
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
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\ABXMICROES60_Error.txt");
            sw.WriteLine(DateTime.Now.ToString() + " :SaveData :" + ex.Message);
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
        }
    }
    private int Asc(char p)
    {
        return Convert.ToInt32(((int)p).ToString());
    }
}

