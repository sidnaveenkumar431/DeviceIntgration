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
using System.IO;

class DRICHEM_NX700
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

  
    //static int intDataCount = 1;
    //static int intDataLoop;
    //static int SynCheck = 1;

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

    MIFSerialPort objSpTemp = new MIFSerialPort();
    #endregion

    public DRICHEM_NX700(MIFServer sp)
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
                    case (char)5:
                        sp.Write(((char)6).ToString());

                        break;
                    case (char)2:
                        strDataReceived = null;
                        break;
                    case (char)3:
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
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Access2_Error.txt");
            sw.WriteLine(DateTime.Now.ToString() + ":QueryManip :" + ex.Message);
            sw.Close();
        }
    }
    public void SaveData(string str, MIFServer sp)
    {

        string[] parray = new string[] { };
        string[] warray = new string[] { };
        string[] sarray = new string[] { };
        string[] tarray = new string[] { };
       
        string recChr = str.Substring(0, 1);
     
        try
        {
            switch (recChr)
            {
                case "O":
                    parray = str.Split('|');
                    RPatientID = parray[2].ToString();
                    break;
                case "R":
                    sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\ent.txt");
                    sw.WriteLine(recChr.ToString());
                    sw.Close();
                    warray = str.Split(new char[] {' ' }, StringSplitOptions.RemoveEmptyEntries);
                    RPatientID = warray[2].ToString().Trim(',');
                    string tri = str.Substring(69, str.Length - 69).ToString();
                    tarray = tri.Split(new char[] { '=' }, StringSplitOptions.RemoveEmptyEntries);
                    for (int i = 0; i < tarray.Length-1; i++)
                    {
                        parray = tarray[i].Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                        sarray = tarray[i + 1].Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                        string test = parray[5].ToString().Trim();
                        string result = sarray[0].ToString().Replace("mg/dl", "").Replace("U/l", "").Replace("g/dl ", "").Replace("mEq/l", "").Trim();
                        objMachineOutput.LIMT_TestID = test;
                        objMachineOutput.LIMO_Results = result;
                        objMachineOutput.LIMO_LabID = RPatientID;
                        objMachineOutput.LIMO_PatientRQC = 0;
                        objMachineOutput.LIMO_Alarm = ".";
                        objMachineOutput.LIMO_CreatedDttm = String.Format("{0:MM/dd/yyyy HH:mm:ss}", DateTime.Now);
                        objMachineOutput.LIMO_CreatedBy = "Admin";
                        objMachineOutput.LIMM_ID = sp.MachineID;
                        sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\chk.txt");
                        sw.WriteLine(objMachineOutput.LIMT_TestID);
                        sw.WriteLine(objMachineOutput.LIMO_Results);
                        sw.Close();
                        objMachineOutput.MachineOutputManipulation("INSTA");

                        sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;
                    }
                       
                   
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
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Access2_Error.txt");
            sw.WriteLine(DateTime.Now.ToString() + ":SaveData :" + ex.Message);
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



    public void SendTest(string strPatientid, MIFServer sp)
    {
        DataTable dtTestReq;
        int frameNumber;
        string str;
        int testCount = 1;
        try
        {
            string PatientName = null;
            string PatientAge = null;
            string PatientSex = null;
            string PatientID = null;
            string PatientDOB = null;
            string MachineTestId = null;
            string Test = "";

            QueryCalling QC = new QueryCalling();
            dtTestReq = QC.GetPatientInfo(sp.MachineID, LI_QPatientID, DAL.DBClient);


            frameNumber = 1;
            if (dtTestReq.Rows.Count > 0)
            {
                //Header Record
                str = Convert.ToString(frameNumber) + "H|\\^&|||LIS|||||||P|1|20050202111917" + ((char)13).ToString() + ((char)3).ToString();

                //str = Convert.ToString(frameNumber) + "H|\\^&|||LIS|||||||P|1|" + DateTime.Now.ToString("yyyyMMddhhmmsss") + ((char)13).ToString() + ((char)3).ToString();

                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(500);

                //Patient Record
                PatientName = dtTestReq.Rows[0]["Name"].ToString().Replace(".", " ").Replace(" ","").Trim();
                if (PatientName.Length > 30)
                {
                    PatientName = PatientName.Substring(0, 30);
                }
                frameNumber = (frameNumber + 1) % 8;
                str = Convert.ToString(frameNumber) + "P|1||||" + PatientName + "" + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(500);

                //Order Record

                for (int i = 0; i <= dtTestReq.Rows.Count - 1; i++)
                {
                    MachineTestId = dtTestReq.Rows[i]["MachineTestID"].ToString();
                    frameNumber = (frameNumber + 1) % 8;
                    str = Convert.ToString(frameNumber) + "O|" + Convert.ToString(testCount) + "|" + strPatientid.Trim() + "||^^^" + MachineTestId + "|||||||||||Serum||||||||||F|||||" + ((char)13).ToString() + ((char)3).ToString();
                    CheckSum(str);
                    sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                    testCount = testCount + 1;
                    Test = MachineTestId + ",";
                    LI_InterfaceStatus = 100;
                    Thread.Sleep(500);

                }

                System.Threading.Thread.Sleep(500);

                //Termination Record
                frameNumber = (frameNumber + 1) % 8;
                str = Convert.ToString(frameNumber) + "L|1|F" + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                //System.Threading.Thread.Sleep(500);
                sp.Write(((char)4).ToString());
                sp.DisplayString = Test + " Uploaded for " + strPatientid;
                //System.Threading.Thread.Sleep(500);
                LI_QPatientID = null;
                eot = 0;
            }
            else
            {

                str = Convert.ToString(frameNumber).Trim() + "H|\\^&|||LIS|||||||P|1|20050202111917" + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());

                frameNumber = (frameNumber + 1) % 8;
                str = Convert.ToString(frameNumber) + "L|1|F" + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());

                sp.Write(((char)4).ToString());

                sp.DisplayString = "No Test for " + strPatientid;
                eot = 0;
                LI_QPatientID = null;


            }
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Access2_Error.txt");
            sw.WriteLine(DateTime.Now.ToString() + ":SendTest :" + ex.Message);
            sw.Close();
        }
        finally
        {
            eot = 0;
        }
    }
}

