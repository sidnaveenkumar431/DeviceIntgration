using System;
using System.Collections.Generic;
using System.Text;
using System.IO.Ports;
using System.Globalization;
using System.Net;
using System.Data;
using System.IO;

class DIMENSION
{
    ClsMachineoutput objMachineOutput = new ClsMachineoutput();
    DAL objDAL;
    bool boolCalci = false;
    System.IO.StreamWriter sw;
    
#region "Variable Declaration"
    static string strDataReceived = null;
    static string strETBstring = null;
    static string QPatientID = null;
    static string RPatientID = null;
    static string strSaveString = null;
    string CupPosition = null;
    string DiskPosition = null;
    static int eot = 0;
    char sendChar = '0';
    long CheckSumValue;
    bool boolSendTest = false;
    int intStatus = 0;
    DataTable dtTestReq;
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
    #endregion
    public DIMENSION(MIFSerialPort sp)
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
                    case (char)1:
                        strDataReceived = null;
                        break;
                    case (char)2:
                        strDataReceived = null;
                        break;
                    case (char)3:
                        SaveData(strDataReceived, sp);
                        strDataReceived = null;
                        break;
                    case (char)13:
                        SaveData(strDataReceived, sp);
                        sp.Write(((char)6).ToString());
                        strDataReceived = null;
                        break;
                    case (char)4:
                        strDataReceived = null;
                        break;
                    case (char)5:
                        sp.Write(((char)6).ToString());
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
    public void SaveData(string str, MIFSerialPort sp)
    {
        string[] arrLabid = new string[] { };
        string[] arrTestResult = new string[] { };
        string[] arrsplitResult = new string[] { };
        string[] tarray = new string[] { };
        string[] sarray = new string[] { };
        try
        {

            string recChr = str.Substring(0, 1);
            switch (recChr)
            {
                case "P":

                    sp.Write(((char)6).ToString());
                    if (isSendSample(str)) NoRequest(sp);
                    else WaitMessage(sp);
                    break;
                case "I":
                    sp.Write(((char)6).ToString());
                    tarray = str.Split(((char)28));
                    SendSampleRequest(tarray[1].ToString(), sp); // Sample request
                    break;
                case "M": // Request Acceptance Message
                    sarray = str.Split((char)28);
                    if (sarray[3].Trim() == "A")
                    {

                    }
                    else if (sarray[3].Trim() == "R")
                    {
                        //Rejected
                    }
                    sp.Write(((char)6).ToString());
                    break;
                case "R":
                    sp.Write(((char)6).ToString());
                    ResultAcceptance(sp);
                    InsertResult(str, sp);
                    break;
                case "C":
                    sp.Write(((char)6).ToString());
                    ResultAcceptance(sp);
                    break;
                default:
                    break;
            };
        }
        catch (Exception ex)
        {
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
    public bool isSendSample(string str)
    {
        string[] strArray = new string[] { };
        try
        {
            strArray = str.Split((char)28);
            bool blnStatus = false;
            if (strArray[3].ToString() == "1")
            {
                blnStatus = true;
            }
            else if (strArray[3].ToString() == "0")
            {
                blnStatus = false;
            }
            return blnStatus;
        }
        catch (Exception excp)
        {
            throw excp;
        }
    }
    private void NoRequest( MIFSerialPort sp)
    {
        //    //////////*********** No Request Message ************//
        //    //////////<STX>N<FS>6A<ETX>
        string strNoRequest = null;
        try
        {
            strNoRequest = "N" + ((char)28).ToString();
            CheckSum(strNoRequest);
            strNoRequest = ((char)2).ToString() + strNoRequest + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)3).ToString();
            sp.Write(strNoRequest);
        }
        catch (Exception excp)
        {
            throw excp;
        }
    }
    private void WaitMessage(MIFSerialPort sp)
    {
        //////////*********** Wait Message ************//
        //////////<STX>W<FS>73<ETX>
        string strNoRequest = null;
        try
        {
            strNoRequest = "N" + ((char)28).ToString();
            CheckSum(strNoRequest);
            strNoRequest = ((char)2).ToString() + strNoRequest + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)3).ToString();
            sp.Write(strNoRequest);
        }
        catch (Exception excp)
        {
            throw excp;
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
    public void SendSampleRequest(string MachSampleno, MIFSerialPort sp)
    {
        //*********** Sample Request Message ************//
        //<STX>D<FS>0<FS>0<FS>A<FS>106<FS>0305041<FS>1
        //<FS><FS>1<FS>1<FS>**<FS>1<FS>1<FS>GLU<FS>94<ETX>
        string strSampleRequest = null;
        string strNoOfTests;
        string strTestString = null;
        string strPatName = null;
        objDAL = new DAL();
        strNoOfTests = "a";
        DataTable dt;
        StringBuilder sb;
        try
        {

            dt = new DataTable();

            QueryCalling QC = new QueryCalling();
            dtTestReq = QC.GetPatientInfo(sp.MachineID, MachSampleno.Trim(), DAL.DBClient);

            if (dt.Rows.Count > 0)
            {
                strNoOfTests = dt.Rows.Count.ToString();
                for (int i = 0; i <= dt.Rows.Count - 1; i++)
                {
                    strTestString = strTestString + dt.Rows[i]["MACHINETESTID"].ToString() + ((char)28).ToString();
                }

                strPatName = "";

                if (dt.Rows.Count > 0)
                {
                    strPatName = dt.Rows[0]["NAME"].ToString();
                }
                if (strPatName.Length > 25)
                {
                    strPatName = strPatName.Substring(0, 25);
                }

                strSampleRequest = "D" + ((char)28).ToString() + "0" + ((char)28).ToString() + "0" + ((char)28).ToString() + "A" + ((char)28).ToString() + strPatName + ((char)28).ToString() + MachSampleno + ((char)28).ToString() + "1" + ((char)28).ToString() + " " + ((char)28).ToString() + "0" + ((char)28).ToString() + "1" + ((char)28).ToString() + "**" + ((char)28).ToString() + "1" + ((char)28).ToString();
                strSampleRequest = strSampleRequest + strNoOfTests + ((char)28).ToString() + strTestString;
                CheckSum(strSampleRequest);
                strSampleRequest = ((char)2).ToString() + strSampleRequest + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)3).ToString();
                sp.Write(strSampleRequest);
            }
            else
            {
                sp.Write(((char)2).ToString() + "N" + ((char)28).ToString() + "6A" + ((char)3).ToString());
            }
        }
        catch (Exception excp)
        {
            throw excp;
        }

    }
    public void ResultAcceptance(MIFSerialPort sp)
    {
        string strNoRequest = null;
        try
        {
            strNoRequest = "M" + ((char)28).ToString() + "A" + ((char)28).ToString() + ((char)28).ToString();
            CheckSum(strNoRequest);
            strNoRequest = ((char)2).ToString() + strNoRequest + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)3).ToString();
            sp.Write(strNoRequest);
        }
        catch (Exception excp)
        {
            throw excp;
        }
    }
    public void InsertResult(string str, MIFSerialPort sp)
    {
        string[] warray = new string[] { };
        string[] pidarray = new string[] { };
        try
        {
            objMachineOutput.LIMM_ID = sp.MachineID;
            warray = str.Split((char)28);
            if (Convert.ToInt32(warray[10].ToString()) > 0)
            {
                for (int tcount = 10; tcount < Convert.ToInt32(warray[10].ToString()) * 4 + 10; tcount += 4)
                {
                    objMachineOutput.LIMO_LabID = warray[3].ToString();
                    objMachineOutput.LIMO_PatientRQC = 0;
                    objMachineOutput.LIMO_Alarm = "-";
                    objMachineOutput.LIMT_TestID = warray[tcount + 1];

                    objMachineOutput.LIMO_Results = warray[tcount + 2];
                    objMachineOutput.LIMO_CreatedBy = "Admin";
                    objMachineOutput.LIMO_Direction = "BIIDIRECTIONAL";
                    objMachineOutput.MachineOutputManipulation("Mediinfotec");
                    if (objMachineOutput.LIMT_TestID.Trim() == "BUN")
                    {
                        objMachineOutput.LIMT_TestID = "1000";
                        double urea = Convert.ToDouble(objMachineOutput.LIMO_Results) * 2.14;
                        objMachineOutput.LIMO_Results = urea.ToString();
                        objMachineOutput.MachineOutputManipulation("Mediinfotec");
                    }
                    else if (objMachineOutput.LIMT_TestID.Trim() == "TGL")
                    {
                        objMachineOutput.LIMT_TestID = "VLDL";
                        double vldl = Convert.ToDouble(objMachineOutput.LIMO_Results) / 5;
                        objMachineOutput.LIMO_Results = vldl.ToString();
                        objMachineOutput.MachineOutputManipulation("Mediinfotec");
                    }
                }
            }

        }
        catch (Exception excp)
        {
            throw excp;
        }
    }
   
}

