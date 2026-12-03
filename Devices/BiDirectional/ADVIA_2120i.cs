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
using System.Threading;

/// <summary>
/// Summary description for Class1
/// </summary>
public class ADVIA2120i
{
    #region "Variable Declaration"
    System.Windows.Forms.Timer tmrAdvia;
    static string strDataReceived = null;
    static string strETBstring = null;
    static string QPatientID = null;
    static string RPatientID = null;
    static string strSaveString = null;
    static string strPatientName = null;
    static string strPatientAge = null;
    static string strPatientSex = null;
    static bool boolChkSOT = false;
    static int eot = 0;
    char sendChar = '0';
    long CheckSumValue;
    int intStatus = 0;
    static int CheckAck;
    string strDispPatientid = null;
    static string[] arrSample = new string[] { };
    static Boolean boolZero = false;
    static int MessageToken;
    string strDispMessageToken = null;

    StreamWriter sw;
    static string LastMsg = null;
    int intIsDataArriving = 0;
    bool InitialFlg = false;
    bool StartFlg = false;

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
    DAL objDAL;
    MIFSerialPort objSpTemp = new MIFSerialPort();
    #endregion
    string LabID;
    string MachineID;

    public ADVIA2120i(MIFSerialPort sp)
    {
        tmrAdvia = new System.Windows.Forms.Timer();
        tmrAdvia.Tick += objTimer_Tick;
        tmrAdvia.Enabled = true;
        tmrAdvia.Interval = 2000;
        objSpTemp = sp;

        intIsDataArriving = 5;
    }
    private void objTimer_Tick(object sender, EventArgs e)
    {
        try
        {
            tmrAdvia.Interval = 5000;
            if (intIsDataArriving > 3)
            {
                StartComm(objSpTemp);
                intIsDataArriving = 0;
                InitialFlg = true;
            }
            intIsDataArriving = intIsDataArriving + 1;
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Advia2120_Error.txt");
            sw.WriteLine(DateTime.Now.ToString() + ":ObjTimer_Tick:" + ex.Message);
            sw.Close();
        }
    }
    public void convertdata(string str)
    {
        char chr;
        string NewString = "";
        try
        {
            for (int i = 0; i < str.Length; i++)
            {

                chr = Convert.ToChar(str.Substring(i, 1));
                switch (chr)
                {
                    case (char)1:
                        NewString += "[SOH]";
                        break;
                    case (char)2:
                        NewString += "[STX]";
                        break;
                    case (char)3:
                        NewString += "[ETX]";
                        break;
                    case (char)4:
                        NewString += "[EOT]";
                        break;
                    case (char)5:
                        NewString += "[ENQ]";
                        break;
                    case (char)6:
                        NewString += "[ACK]";
                        break;
                    case (char)10:
                        NewString += "[LF]";
                        break;
                    case (char)11:
                        NewString += "[VT]";
                        break;
                    case (char)13:
                        NewString += "[CR]";
                        break;
                    case (char)21:
                        NewString += "[NAK]";
                        break;
                    case (char)23:
                        NewString += "[ETB]";
                        break;
                    default:
                        NewString += chr.ToString();
                        break;


                }

            }
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\CONVERTDATA.txt");
            sw.WriteLine(NewString);
            sw.Close();
        }
        catch (Exception excp)
        { }
    }

    public void QueryManipulation(string strReceived, MIFSerialPort sp)
    {
        try
        {
            intIsDataArriving = 0;

            char chrReceive;

            //convertdata(strReceived);

            for (int i = 0; i <= strReceived.Length - 1; i++)
            {
                chrReceive = Convert.ToChar(strReceived.Substring(i, 1));
                switch (chrReceive)
                {
                    case (char)2:
                        if (!StartFlg)
                        {
                            strDataReceived = "";
                            StartFlg = true;
                        }
                        else
                        {
                            strDataReceived = strDataReceived + chrReceive;
                        }
                        break;
                    case (char)3:
                        SaveData(strDataReceived, sp);
                        strDataReceived = null;
                        StartFlg = false;
                        break;
                    case (char)48:
                        if (InitialFlg)
                        {
                            TokenTransfer(49, sp);
                            LI_DispPatientID = MessageToken.ToString();
                            InitialFlg = false;
                        }
                        else
                        {
                            strDataReceived = strDataReceived + chrReceive;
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
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Advia2120_Error.txt");
            sw.WriteLine(DateTime.Now.ToString() + ":QueryManipulation:" + ex.Message);
            sw.Close();
        }
    }
    public void SaveData(string str, MIFSerialPort sp)
    {
        string[] parray = new string[] { };
        string[] warray = new string[] { };
        string[] sarray = new string[] { };
        string[] tarray = new string[] { };
        string Msg = "";
        string Rmessage = "";
        int j;

        try
        {
            Msg = str.Substring(1, 1);
            switch (Msg)
            {
                case "E":
                    sp.Write(str.Substring(0, 1));
                    break;
                case "S":
                    sp.Write(str.Substring(0, 1));
                    ValidMT(Asc(Convert.ToChar(str.Substring(0, 1))));
                    TokenTransfer(MessageToken, sp);
                    break;
                case "R":
                    sp.Write(str.Substring(0, 1));
                    try
                    {
                        j = 0;
                        parray = str.Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                        Rmessage = parray[1].ToString();
                        LabID = parray[0].Substring(3, 14).Trim();  //ZeroTruncation(str.Substring(3, 14));
                        if (Rmessage.Contains("|"))
                        {
                            Rmessage = RemoveFlags(Rmessage);
                        }

                        MachineID = "";
                        objMachineOutput.LIMO_LabID = LabID;
                        objMachineOutput.LIMM_ID = sp.MachineID;

                        while (j < Rmessage.Length - 1)
                        {
                            objMachineOutput.LIMT_TestID = Rmessage.Substring(j, 3).Trim();
                            j = j + 3;
                            objMachineOutput.LIMO_Results = Rmessage.Substring(j, 6).Trim();
                            j = j + 6;
                            objMachineOutput.LIMO_Alarm = ".";
                            objMachineOutput.LIMO_Direction = "BIDIRECTIONAL";
                            objMachineOutput.LIMM_NAME = sp.MachineName;
                            objMachineOutput.LIMO_Alarm = "";
                            objMachineOutput.MachineOutputManipulation(DAL.DBClient);

                            sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;
                        }
                    }
                    catch (Exception excp)
                    {
                        sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Advia2120_Error.txt");
                        sw.WriteLine(DateTime.Now.ToString() + ":Result Case :" + objMachineOutput.LIMO_LabID + ":" + excp.StackTrace + ";" + excp.Message);
                        sw.Close();
                    }
                    LI_InterfaceStatus = 5;
                    LI_DispPatientID = objMachineOutput.LIMO_LabID;
                    ValidMT(Asc(Convert.ToChar(str.Substring(0, 1))));
                    ValidResult(MessageToken, sp);
                    break;
                case "Q":
                    sp.Write(str.Substring(0, 1));
                    ValidMT(Asc(Convert.ToChar(str.Substring(0, 1))));
                    strDispPatientid = str.Substring(3, 14).Trim();
                    strDispPatientid = ZeroTruncation(strDispPatientid.Trim());
                    YOrder(strDispPatientid, MessageToken, sp);
                    break;
                default:
                    break;
            }
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Advia2120_Error.txt");
            sw.WriteLine(DateTime.Now.ToString() + ":SaveData:" + ex.Message);
            sw.Close();
        }
    }
    public string RemoveFlags(string s)
    {
        bool Startflag = false;
        bool Endflag = false;
        int StartIndex = 0;
        int EndIndex = 0;
        for (int i = 20; i < s.Length - 1; i++)
        {
            if (!Startflag)
            {
                if (s[i] == '|')
                {
                    Startflag = true;
                    StartIndex = i;
                    continue;

                }
            }
            if (!Endflag && Startflag)
            {
                if (s[i] == '|')
                {
                    Endflag = true;
                    EndIndex = i + 1;
                }
            }
            if (Startflag && Endflag)
            {
                Startflag = false;
                Endflag = false;
                s = s.Remove(StartIndex, EndIndex - StartIndex);
                i -= 20;
            }
        }
        return s;
    }
    public void CheckSum(string st)
    {
        int x;
        int y;
        x = 0;
        try
        {
            for (int i = 0; i <= st.Length - 1; i++)
            {
                x = x + Asc(Convert.ToChar(st.Substring(i, 1).ToString()));
            }
            y = 256 - x;
            CheckSumValue = y;
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Advia2120_Error.txt");
            sw.WriteLine(DateTime.Now.ToString() + ":CheckSum:" + ex.Message);
            sw.Close();
        }
    }
    private int Asc(char p)
    {
        return Convert.ToInt32(((int)p).ToString());
    }
    public void StartComm(MIFSerialPort sp)
    {
        try
        {
            string strStart;
            int intCheck = 0;
            string strSendInitMessage;
            //strStart = ((char)48).ToString() + "I " + ((char)13).ToString() + ((char)10).ToString();
            strStart = ((char)48).ToString() + @"I " + ((char)13).ToString() + ((char)10).ToString();

            for (int i = 0; i <= strStart.Length - 1; i++)
            {
                intCheck = intCheck ^ Convert.ToChar(strStart.Substring(i, 1).ToString());
            }

            strSendInitMessage = ((char)2).ToString() + strStart + Convert.ToChar(intCheck) + ((char)3).ToString();
            sp.Write(strSendInitMessage);
            LastMsg = strSendInitMessage;

            InitialFlg = true;
        }
        catch (Exception ex)
        {

            sp.Close();

            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Advia2120_Error.txt");
            sw.WriteLine(DateTime.Now.ToString() + ":QueryManipulation:" + ex.Message);
            sw.Close();

            sp.Open();
        }
    }
    public void TokenTransfer(int g, MIFSerialPort sp)
    {
        string str;
        int result = 0;
        try
        {
            str = ((char)g).ToString() + "S          " + ((char)13).ToString() + ((char)10).ToString();
            for (int k = 0; k <= str.Length - 1; k++)
            {
                result = result ^ Asc(Convert.ToChar(str.Substring(k, 1)));
            }
            if (result == 3)
                result = 127;
            sp.Write(((char)2).ToString() + str + ((char)result).ToString() + ((char)3).ToString());
            LastMsg = ((char)2).ToString() + str + ((char)result).ToString() + ((char)3).ToString();

        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Advia2120_Error.txt");
            sw.WriteLine(DateTime.Now.ToString() + ":TokenTransfer:" + ex.Message);
            sw.Close();
        }
    }
    public void ValidResult(int ch, MIFSerialPort sp)
    {
        string str;
        try
        {
            str = ((char)ch).ToString() + "Z                  0" + ((char)13).ToString() + ((char)10).ToString();
            int result = 0;
            for (int k = 0; k <= str.Length - 1; k++)
            {
                result = result ^ Asc(Convert.ToChar(str.Substring(k, 1)));
            }
            sp.Write(((char)2).ToString() + str + ((char)result).ToString() + ((char)3).ToString());
            LastMsg = ((char)2).ToString() + str + ((char)result).ToString() + ((char)3).ToString();
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Advia2120_Error.txt");
            sw.WriteLine(DateTime.Now.ToString() + ":ValidResult:" + ex.Message);
            sw.Close();
        }
    }
    public void ValidMT(int M)
    {
        try
        {
            if (M > 89)
            {
                MessageToken = 48;
            }
            else
            {
                MessageToken = M + 1;
            }
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Advia2120_Error.txt");
            sw.WriteLine(DateTime.Now.ToString() + ":ValidMT:" + ex.Message);
            sw.Close();
        }
    }
    public string ZeroTruncation(string Patientid)
    {
        string str = null;
        bool zeroCheck = false;
        try
        {
            for (int m = 0; m <= Patientid.Length - 1; m++)
            {
                if ((Patientid.Substring(m, 1) == "0") && (zeroCheck == false))
                { }
                else
                {
                    zeroCheck = true;
                    str = str + Patientid.Substring(m, 1);
                }
            }
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Advia2120_Error.txt");
            sw.WriteLine(DateTime.Now.ToString() + ":ZeroTruncation:" + ex.Message);
            sw.Close();
        }
        return str;
    }
    public void YOrder(string SINID, int MT, MIFSerialPort sp)
    {
        string str;
        int result = 0;

        string PatientName = null;
        string PatientAge = null;
        string PatientSex = null;
        string PatientID = null;
        string PatientDOB = null;
        string DoctorName = null;
        string PatientTestList = null;
        DataTable dtTestReq;

        try
        {
            dtTestReq = new DataTable();
            QueryCalling QC = new QueryCalling();
            dtTestReq = QC.GetPatientInfo(sp.MachineID, SINID, DAL.DBClient);
            if (dtTestReq.Rows.Count > 0)
            {
                PatientInfo(dtTestReq, out PatientName, out PatientID, out PatientAge, out PatientSex, out PatientDOB, out PatientTestList);


                //DoctorName = dtTestReq.Rows[0]["DoctorName"].ToString();
                DoctorName = "Doctor1";
                if (DoctorName.Length > 6)
                {
                    DoctorName = DoctorName.Substring(0, 6);
                }

                str = ((char)MT).ToString() + "Y  U  " + SINID.PadLeft(14, ' ') + " ".PadLeft(25, ' ') + SINID.PadLeft(14, ' ') + "  "
                    + PatientName.PadLeft(31, ' ') + " " + PatientDOB + " " + PatientSex + " " + DateTime.Now.ToString("MM/dd/yy")
                    + " " + DateTime.Now.ToString("hhmm") + " " + "".PadLeft(6, ' ') + " " + DoctorName.PadLeft(6, ' ')+ " " + ((char)13).ToString() + ((char)10).ToString()
                    + PatientTestList + ((char)13).ToString() + ((char)10).ToString();

                for (int k = 0; k <= str.Length - 1; k++)
                {
                    result = result ^ Asc(Convert.ToChar(str.Substring(k, 1)));
                }
                sp.Write(((char)2).ToString() + str + ((char)result).ToString() + ((char)3).ToString());
                LastMsg = ((char)2).ToString() + str + ((char)result).ToString() + ((char)3).ToString();

                sp.DisplayString = "Upload :" + SINID + ":" + PatientTestList;
            }
            else
            {
            
                str = ((char)MT).ToString() + "Y  U  " + SINID.PadLeft(14, ' ') + " ".PadLeft(25, ' ') + "".PadLeft(14, ' ') + "  " + "".PadLeft(31, ' ') + " " + "          " +
                    " " + "U" + " " + DateTime.Now.ToString("MM/dd/yy") + " " + DateTime.Now.ToString("hhmm") + " " + "".PadLeft(14, ' ') + ((char)13).ToString() + ((char)10).ToString() +
                "001002003004005006007008009010011051072020021022023024025014015016017018019013012037038040041077078076081079075042043044082" + ((char)13).ToString() + ((char)10).ToString();
                for (int k = 0; k <= str.Length - 1; k++)
                {
                    result = result ^ Asc(Convert.ToChar(str.Substring(k, 1)));
                }
                sp.Write(((char)2).ToString() + str + ((char)result).ToString() + ((char)3).ToString());
                //sp.Write(((char)2).ToString() + str + ((char)result).ToString() + ((char)3).ToString());
                LastMsg = ((char)2).ToString() + str + ((char)result).ToString() + ((char)3).ToString();
            }
        }
        catch (Exception ex)
        {
            str = ((char)MT).ToString() + "Y  U  " + SINID.PadLeft(14, ' ') + " ".PadLeft(25, ' ') + "".PadLeft(14, ' ') + "  " + "".PadLeft(31, ' ') + " " + "          " +
                " " + "U" + " " + DateTime.Now.ToString("MM/dd/yy") + " " + DateTime.Now.ToString("hhmm") + " " + "".PadLeft(14, ' ') + ((char)13).ToString() + ((char)10).ToString() +
            "001002003004005006007008009010011051072020021022023024025014015016017018019013012037038040041077078076081079075042043044082" + ((char)13).ToString() + ((char)10).ToString();
            for (int k = 0; k <= str.Length - 1; k++)
            {
                result = result ^ Asc(Convert.ToChar(str.Substring(k, 1)));
            }
            sp.Write(((char)2).ToString() + str + ((char)result).ToString() + ((char)3).ToString());
            //sp.Write(((char)2).ToString() + str + ((char)result).ToString() + ((char)3).ToString());
            LastMsg = ((char)2).ToString() + str + ((char)result).ToString() + ((char)3).ToString();
        }
    }
    public void PatientInfo(DataTable dtTestReq, out string PatientName, out string PatientNumber, out string PatientAge, out string PatientSex, out string PatientDOB, out string strTestList)
    {
        PatientName = "";
        PatientNumber = "";
        PatientAge = "";
        PatientSex = "";
        PatientDOB = "";
        strTestList = "";
        bool CBCFlg = false;
        bool ReticFlg = false;
        try
        {
            string[] strAge = new string[] { };

            PatientName = dtTestReq.Rows[0]["Name"].ToString();
            PatientAge = dtTestReq.Rows[0]["AGE"].ToString();
            if (PatientAge != null && PatientAge != "")
            {
                int Year = Convert.ToInt32(PatientAge);
                PatientDOB = ((Convert.ToInt32(DateTime.Now.Year)) - Year).ToString();
                PatientDOB = DateTime.Now.ToString("MM") + "/" + DateTime.Now.ToString("dd") + "/" + PatientDOB;
            }
            else
            {
                PatientDOB = DateTime.Now.ToString("MM/dd/yyyy");
            }
            PatientSex = dtTestReq.Rows[0]["Sex"].ToString().ToUpper().Substring(0, 1);
            strTestList = "";
            #region DataFectching

            if (PatientName.Trim().Length > 20)
            {
                PatientName = PatientName.Substring(0, 20);
            }

            string StrTest = "";

            string diffcount = "";
            string Cbc = "";
            string Ret = "";


            //for (int i = 0; i <= dtTestReq.Rows.Count - 1; i++)
            //{
            //    StrTest = dtTestReq.Rows[i]["MachineTestID"].ToString().Trim();

            //    if (StrTest.Contains("RET%"))
            //    {
            //        Ret = @"^^^^WBC\^^^^RBC\^^^^HGB\^^^^HCT\^^^^MCV\^^^^MCH\^^^^MCHC\^^^^PLT\^^^^RDW-SD\^^^^RDW-CV\^^^^PDW\^^^^MPV\^^^^P-LCR\^^^^PCT\^^^^NEUT#\^^^^LYMPH#\^^^^MONO#\^^^^EO#\^^^^BASO#\^^^^NEUT%\^^^^LYMPH%\^^^^MONO%\^^^^EO%\^^^^BASO%\^^^^NRBC#\^^^^NRBC%\^^^^IG#\^^^^IG%\^^^^RET#\^^^^RET%\^^^^HFR\^^^^MFR\^^^^LFR\^^^^IRF\^^^^RET-HE\";
            //        break;
            //    }
            //    else if (StrTest.Contains("%"))
            //    {
            //        diffcount = @"^^^^BASO#\^^^^BASO%\^^^^EO#\^^^^EO%\^^^^IG#\^^^^IG%\^^^^LYMPH#\^^^^LYMPH%\^^^^MONO#\^^^^MONO%\^^^^NEUT#\^^^^NEUT%\^^^^NRBC#\^^^^NRBC%\";
            //    }
            //    else
            //    {
            //        Cbc += dtTestReq.Rows[i]["MachineTestID"].ToString().Trim();
            //    }
            //}
            //if (Ret != "")
            //{
            //    strTestList = Ret;
            //}
            //else if ((diffcount != "") && (Cbc != "") && (Cbc.Contains("RDW")))
            //{
            //    strTestList = @"^^^^BASO#\^^^^BASO%\^^^^EO#\^^^^EO%\^^^^IG#\^^^^IG%\^^^^LYMPH#\^^^^LYMPH%\^^^^MONO#\^^^^MONO%\^^^^NEUT#\^^^^NEUT%\^^^^NRBC#\^^^^NRBC%\^^^^P-LCR\^^^^P-MFV\^^^^PCT\^^^^PDW\^^^^PLT\^^^^RBC\^^^^RDW-CV\^^^^RDW-SD\^^^^WBC\^^^^HCT\^^^^HGB\^^^^MCH\^^^^MCHC\^^^^MCV\^^^^MPV\";
            //}
            //else if ((diffcount != "") && (Cbc != ""))
            //{
            //    strTestList = diffcount + Cbc;
            //}
            //else if (diffcount != "")
            //{
            //    strTestList = diffcount;
            //}
            //else
            //{
            //    strTestList = Cbc;
            //} 

            strTestList = "001002003004005006007008009010011051072020021022023024025014015016017018019013012037038040041077078076081079075042043044082";

        }
        catch (Exception excp)
        {
            throw excp;
        }
            #endregion
    }
}