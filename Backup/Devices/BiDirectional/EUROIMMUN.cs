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

class EUROIMMUN
{
    #region "Variable Declaration"

    static string strDataReceived = null;
    static string strETBstring = null;
    static string QPatientID = null;
    static string RPatientID = null;
    static string strSaveString = null;
    static string strPatientName = null;
    static string strPatientAge = null;
    static string strPatientSex = null;

    static int eot = 0;
    char sendChar = '0';
    long CheckSumValue;

    int intStatus = 0;
    static int CheckAck;
    string strDispPatientid = null;
    static string[] arrSample = new string[] { };
    StreamWriter sw;
    string strDispMessageToken = null;

    string MachineID;

    public static string LI_PatientName
    {
        set
        {
            strPatientName = value;
        }
        get
        {
            return strPatientName;
        }
    }

    public static string LI_PatientAge
    {
        set
        {
            strPatientAge = value;
        }
        get
        {
            return strPatientAge;
        }
    }
    public static string LI_PatientSex
    {
        set
        {
            strPatientSex = value;
        }
        get
        {
            return strPatientSex;
        }
    }

    public static int LI_CheckAck
    {
        set
        {
            CheckAck = value;
        }
        get
        {
            return CheckAck;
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
    public string LI_DisplayMessageToken
    {

        set
        {
            strDispMessageToken = value;
        }
        get
        {
            return strDispMessageToken;
        }
    }


    ClsMachineoutput objMachineOutput = new ClsMachineoutput();
    
    
    #endregion

    public EUROIMMUN(MIFSerialPort sp)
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
                    case (char)5:
                        sp.Write(((char)6).ToString());
                        break;
                    case (char)2:
                        strDataReceived = null;
                        break;
                    case (char)3:

                        break;
                    case (char)10:
                        SaveData(strDataReceived,sp);
                        sp.Write(((char)6).ToString());
                        strDataReceived = null;
                        break;
                    case (char)21:
                        sp.Write(((char)5).ToString());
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
                    default:
                        strDataReceived = strDataReceived + chrReceive;
                        break;
                }
            }
        }
        catch (Exception ex)
        {
            sw = File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Log_EUROIMMUN.txt");
            sw.WriteLine(DateTime.Now.ToString() + " Q_Manip: " + ex.Message);
            sw.Close();

        }
    }
    public void SaveData(string str, MIFSerialPort sp)
    {
        string[] parray = new string[] { };
        string[] warray = new string[] { };
        string[] sarray = new string[] { };
        string[] tarray = new string[] { };
        string[] larray = new string[] { };

        string recChr = str.Substring(1, 1);

        try
        {
            switch (recChr)
            {

                //case "O":
                //    parray = str.Split('|');
                //    LI_DispPatientID = parray[2].ToString();
                //    objMachineOutput.LIMO_LabID = parray[2].ToString();
                //    break;
                case "P":
                    parray = str.Split('|');
                    LI_DispPatientID = parray[2].ToString();
                    larray = parray[3].Split('\r');
                    objMachineOutput.LIMO_LabID = larray[0].Trim();
                    break;
                case "R":
                    LI_InterfaceStatus = 5;
                    LI_DispPatientID = objMachineOutput.LIMO_LabID;
                    warray = str.Split('|');
                    objMachineOutput.LIMT_TestID = warray[2].ToString();
                    tarray = warray[2].Split('^');
                    objMachineOutput.LIMT_TestID = tarray[3].ToString();
                    objMachineOutput.LIMO_Results = warray[3].ToString();
                    objMachineOutput.LIMO_PatientRQC = 0;
                    objMachineOutput.LIMO_Alarm = ".";
                    objMachineOutput.LIMO_Units = ".";
                    if (objMachineOutput.LIMO_Results.ToString().Trim() == "-")
                    {
                        objMachineOutput.LIMO_Results = "Negative";
                    }
                    else if (objMachineOutput.LIMO_Results.ToString().Trim() == "+")
                    {
                        objMachineOutput.LIMO_Results = "Positive";
                    }
                    objMachineOutput.LIMM_ID = sp.MachineID;
                    objMachineOutput.LIMM_NAME = sp.MachineName;
                    objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                    break;
                case "Q":
                    parray = str.Split('|');
                    LI_QPatientID = parray[2].ToString().Replace('^', ' ').Trim();
                    break;
                default:
                    break;
            };
        }
        catch (Exception ex)
        {
            sw = File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Log_EUROIMMUN.txt");
            sw.WriteLine(DateTime.Now.ToString() + " Q_Manip: " + ex.Message);
            sw.Close();
        }
    }
    public void CheckSum(string st)
    {
        int x;
        x = 0;
        for (int i = 0; i <= st.Length - 1; i++)
        {
            x = x + Asc(Convert.ToChar(st.Substring(i, 1).ToString()));
        }
        CheckSumValue = x;
    }

    private int Asc(char p)
    {
        return Convert.ToInt32(((int)p).ToString());
    }
    public int HexToDecimal(string hex)
    {
        int value = 0;
        try
        {
            value = Convert.ToInt32(hex, 16);
        }
        catch (Exception ex)
        {

        }
        return value;
    }
    public void SendTest(string strPatientid, MIFSerialPort sp)
    {
        DataTable dtTestReq;
        int frameNumber;
        string str;
        string MachineTestId = null;
        int testCount = 1;
        DAL objDAL = new DAL();
        try
        {
            LI_DispPatientID = strPatientid;
            LI_InterfaceStatus = 7;
            dtTestReq = new DataTable();

            QueryCalling QC = new QueryCalling();
            dtTestReq = QC.GetPatientInfo(sp.MachineID, LI_QPatientID, DAL.DBClient);

            frameNumber = 1;
            if (dtTestReq.Rows.Count > 0)
            {
                //Header Record
                str = Convert.ToString(frameNumber) + "H|\\^&|||LaborEDV||||||||1|20090316202738" + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(100);

                //Patient Record
                frameNumber = (frameNumber + 1) % 8;

                str = Convert.ToString(frameNumber) + "P|1||" + LI_QPatientID + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());

                System.Threading.Thread.Sleep(100);

                for (int i = 0; i <= dtTestReq.Rows.Count - 1; i++)
                {
                    MachineTestId = dtTestReq.Rows[i]["MachineTestID"].ToString();
                    frameNumber = (frameNumber + 1) % 8;
                    str = Convert.ToString(frameNumber) + "O|" + (i + 1) + "|||^^^" + MachineTestId + "||20090317|||||||||S||||||||||X" + ((char)13).ToString() + ((char)3).ToString();
                    CheckSum(str);
                    sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                    testCount = testCount + 1;
                    System.Threading.Thread.Sleep(100);
                }
                frameNumber = (frameNumber + 1) % 8;
                str = Convert.ToString(frameNumber) + "L|1|N" + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(100);

                sp.Write(((char)4).ToString());

                System.Threading.Thread.Sleep(100);
                LI_QPatientID = null;
                eot = 0;
            }
            else
            {
                sp.Write(((char)4).ToString());
                eot = 0;
                LI_QPatientID = null;
            }
        }
        catch (Exception ex)
        {
            sw = File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Log_EUROIMMUN.txt");
            sw.WriteLine(DateTime.Now.ToString() + " Q_Manip: " + ex.Message);
            sw.Close();
        }
        finally
        {
            eot = 0;
            LI_QPatientID = null;
        }
    }

}

