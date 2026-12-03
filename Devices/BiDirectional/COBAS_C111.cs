using System.Collections.Generic;
using System.Text;
using System.IO.Ports;
using System.Globalization;
using System.Net;
using System.Collections;
using System.Data;
using System;
using System.Configuration;
using System.Windows.Forms;

class COBASC111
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
    string logmid;
    DAL objDAL;
    ClsMachineoutput objMachineOutput;

    #endregion

    int AckCheck = 0;
    int EnqCheck = 0;
    int Commstatus = 0;
    bool CommandUpdate = false;
    System.IO.StreamWriter sw;
    public int LI_AckCheck
    {
        set
        {
            AckCheck = value;
        }
        get
        {
            return AckCheck;
        }
    }
    public int LI_EnqCheck
    {
        set
        {
            EnqCheck = value;
        }
        get
        {
            return EnqCheck;
        }
    }
    public int LI_CommStatus
    {
        set
        {
            Commstatus = value;
        }
        get
        {
            return Commstatus;
        }
    }
    int TestIDLoop = 0;
    int intResultType = 0;
    string OrderString;
    StringBuilder sb;
    int frameNumber = 0;
    SerialPort objSpTemp = new SerialPort();
    Timer tmrAdvia;
    int intIsDataArriving = 0;

    static string PatientName = null;
    static string PatientAge = null;
    static string PatientSex = null;
    static string PatientID = null;
    static string PatientDOB = null;
    static string PatientTestList = null;
    static string str = null;
    bool Qstart = false;

    public COBASC111(MIFSerialPort sp)
    {
        objMachineOutput = new ClsMachineoutput();
        objDAL = new DAL();
    }
    private void objTimer_Tick(object sender, EventArgs e)
    {
        try
        {
            if (intIsDataArriving > 4)
            {
                objSpTemp.Write(((char)5).ToString());
                System.Threading.Thread.Sleep(2000);
                objSpTemp.Write(((char)4).ToString());
                intIsDataArriving = 0;
            }
            intIsDataArriving = intIsDataArriving + 1;
        }
        catch (Exception ex)
        {
            try
            {
                if (objSpTemp.IsOpen)
                {
                    objSpTemp.Close();
                }
                objSpTemp.Open();
                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Port_Reopen.txt");
                sw.WriteLine(DateTime.Now.ToString() + ":" + objSpTemp.PortName + ":" + objMachineOutput.LIMM_NAME + " :Port OPen Success");
                sw.Close();
            }
            catch (Exception excp)
            {
                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Timer_Fail.txt");
                sw.WriteLine(DateTime.Now.ToString() + ":" + objSpTemp.PortName + ":" + objMachineOutput.LIMM_NAME + ":" + excp.Message);
                sw.Close();
            }

            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\_Error.txt");
            sw.WriteLine(DateTime.Now.ToString() + ":" + ex.Message);
            sw.Close();
        }
    }
    public void QueryManipulation(string strReceived, MIFSerialPort sp)
    {
        char chrReceive;

        try
        {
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

                        LI_ETBstring = strDataReceived.Substring(1, strDataReceived.Length - 1);
                        LI_SaveString = LI_SaveString + LI_ETBstring;
                        SaveData(LI_SaveString, sp);
                        sp.Write(((char)6).ToString());
                        strDataReceived = null;
                        strDataReceived = null;
                        LI_SaveString = null;

                        break;
                    case (char)21:
                        sp.Write(((char)5).ToString());
                        break;
                    case (char)4:
                        LI_CommStatus = 0;

                        if ((LI_QPatientID) != null && (!Qstart))
                        {
                            eot = 1;
                            sp.Write(((char)5).ToString());
                            Qstart = true;
                        }
                        break;
                    case (char)6:
                        if (EnqCheck == 1)
                        {
                            LI_InterfaceStatus = 100;
                            LI_EnqCheck = 0;
                            sp.Write(((char)4).ToString());
                        }
                        if ((eot != 0) && (LI_QPatientID.ToString() != null))
                        {                    
                                switch (eot)
                                {
                                    case 1:
                                        PatientName = null;
                                        PatientAge = null;
                                        PatientSex = null;
                                        PatientID = null;
                                        PatientDOB = null;
                                        PatientTestList = null;
                                        frameNumber = 0;

                                        QueryCalling QC = new QueryCalling();
                                        DataTable dtTestReq = QC.GetPatientInfo(sp.MachineID, LI_QPatientID, DAL.DBClient);

                                        if (dtTestReq.Rows.Count > 0)
                                        {
                                            PatientInfo(dtTestReq, out PatientName, out PatientID, out PatientAge, out PatientSex, out PatientDOB, out PatientTestList);

                                            frameNumber = (frameNumber + 1) % 8;
                                            //                                      H|\^&|||ASTM_SI|||||c111|TSDWN^BATCH|P|1|20050720003527  
                                            str = Convert.ToString(frameNumber) + @"H|\^&|||host|||||c111|TSDWN^REPLY|P|1|" + DateTime.Now.ToString("yyyyMMddHHmmss") + ((char)13).ToString() + ((char)3).ToString();
                                            CheckSum(str);
                                            sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());

                                            eot++;
                                        }
                                        else
                                        {
                                            sp.Write(((char)4).ToString());

                                            Qstart = false;
                                            LI_QPatientID = null;
                                            eot = 0;
                                        }
                                        break;
                                    case 2:

                                        frameNumber = (frameNumber + 1) % 8;
                                        str = Convert.ToString(frameNumber) + @"P|1" + ((char)13).ToString() + ((char)3).ToString();
                                        CheckSum(str);
                                        sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());                                        
                                        eot++;

                                        break;
                                    case 3:

                                        frameNumber = (frameNumber + 1) % 8;
                                        str = "O|1|" + LI_QPatientID + "||";
                                        str = str + PatientTestList + @"|R||||||A||||||||||||||O";
                                        str = Convert.ToString(frameNumber) + str + ((char)13).ToString() + ((char)3).ToString();
                                        CheckSum(str);
                                        sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                                        sp.DisplayString = "Order Send for " + LI_QPatientID + " : " + PatientTestList;
                                        eot++;
                                        break;
                                    case 4:
                                        frameNumber = (frameNumber + 1) % 8;
                                        str = Convert.ToString(frameNumber) + "C|1|L|" + PatientName.ToString() + "^^^^|G" + ((char)13).ToString() + ((char)3).ToString();
                                        CheckSum(str);
                                        sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                                        
                                        eot++;
                                        break;
                                    case 5:

                                        frameNumber = (frameNumber + 1) % 8;
                                        str = Convert.ToString(frameNumber) + "L|1|N" + ((char)13).ToString() + ((char)3).ToString();
                                        CheckSum(str);
                                        sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());

                                        eot++;
                                        break;
                                    case 6:
                                        sp.Write(((char)4).ToString());

                                        Qstart = false;
                                        LI_QPatientID = null;
                                        eot = 0;
                                        break;
                                }
                            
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
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Cobas6000_Error.txt");
            sw.WriteLine(DateTime.Now.ToString() + "QueryManip()" + ex.Message);
            sw.Close();
        }
    }
    public void SaveData(string str, MIFSerialPort sp)
    {

        //string testname;           
        //            string Patientid;
        string[] parray = new string[] { };
        string[] warray = new string[] { };
        string[] sarray = new string[] { };
        string[] tarray = new string[] { };
        string[] rarray = new string[] { };

        string recChr;
        try
        {
            sarray = str.Split((char)13);

            if (sarray.Length > 0)
            {
                for (int m = 0; m <= sarray.Length - 1; m++)
                {
                    if (sarray[m].Length > 1)
                    {
                        recChr = sarray[m].Substring(0, 1);
                        switch (recChr)
                        {
                            case "O":
                                //sarray[m] = sarray[m].Replace('^', ' ');
                                parray = sarray[m].Split('|');
                                rarray = parray[3].Split(new char[] { '^' }, StringSplitOptions.RemoveEmptyEntries);
                                objMachineOutput.LIMO_LabID = rarray[0].ToString().Trim();
                                LI_InterfaceStatus = 5;
                                TestIDLoop = 0;
                                objMachineOutput.LIMO_LabID = objMachineOutput.LIMO_LabID.Replace("\'", "");
                                //parray = parray[3].Split('^');
                                //if (parray[0].Contains("QC"))
                                //    objMachineOutput.LIMO_IsQC = 1;
                                //else
                                //    objMachineOutput.LIMO_IsQC = 0;

                                break;
                            case "R":
                                warray = sarray[m].Split('|');
                                tarray = warray[2].Split('^');
                                tarray = tarray[3].Split('/');
                                objMachineOutput.LIMT_TestID = tarray[0];
                                objMachineOutput.LIMM_ID = sp.MachineID;
                                objMachineOutput.LIMM_NAME = sp.MachineName;
                                objMachineOutput.LIMO_Results = warray[3].ToString();

                                if (objMachineOutput.LIMO_Results.Contains("^"))
                                {
                                    rarray = objMachineOutput.LIMO_Results.Split('^');
                                    objMachineOutput.LIMO_Results = rarray[1].Trim();
                                }
                                objMachineOutput.LIMO_PatientRQC = 0;
                                objMachineOutput.LIMO_Alarm = warray[6];
                                objMachineOutput.LIMO_CreatedDttm = String.Format("{0:MM/dd/yyyy HH:mm:ss}", DateTime.Now);
                                objMachineOutput.LIMO_CreatedBy = "Admin";
                                objMachineOutput.LIMO_Units = warray[4].ToString();
                                objMachineOutput.LIMO_Direction = "BIDIRECTIONAL";
                                objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;
                                break;
                            case "Q":
                                parray = sarray[m].Split('|');
                                tarray = parray[2].ToString().Split('^');
                                OrderString = parray[2].Substring(parray[2].IndexOf('^', 3) + 1);
                                LI_QPatientID = tarray[1].ToString().Trim();
                                sp.DisplayString = "Query Received" + LI_QPatientID;
                            //OrderString = tarray[3] + "^" + tarray[4] + "^" + tarray[5];

                                //parray = sarray[m].Split('|');
                                //tarray = parray[2].ToString().Split('^');
                                //LI_QPatientID = tarray[2].ToString().Trim();
                                //OrderString = tarray[3] + "^" + tarray[4] + "^" + tarray[5];
                                break;
                            case "C":
                                if (CommandUpdate)
                                {
                                    if (DAL.DBClient == "ATTUNE")
                                    {
                                        //C|1|I|27|I
                                        //warray = sarray[m].Split('|');
                                        //if (warray[3].Trim() != "0")
                                        //{
                                        //    objMachineOutput.LIMO_FlagNo = warray[3].Trim();
                                        //    objMachineOutput.LIMO_FlagDisc = "";
                                        //    objMachineOutput.FlagUpdate(DAL.DBClient);
                                        //}
                                    }
                                    CommandUpdate = false;
                                }
                                break;
                            default:
                                break;
                        };
                    }
                }
            }
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Cobas6000_Error.txt");
            sw.WriteLine(DateTime.Now.ToString() + " SaveData " + ex.Message);
            sw.Close();
        }
    }
    public void SendTest(string strPatientid, MIFSerialPort sp)
    {
        string str;

        string PatientName = null;
        string PatientAge = null;
        string PatientSex = null;
        string PatientID = null;
        string PatientDOB = null;
        string PatientTestList = null;
        int frameNumber = 0;

        try
        {

            QueryCalling QC = new QueryCalling();
            DataTable dtTestReq = QC.GetPatientInfo(sp.MachineID, LI_QPatientID, DAL.DBClient);

            if (dtTestReq.Rows.Count > 0)
            {
                PatientInfo(dtTestReq, out PatientName, out PatientID, out PatientAge, out PatientSex, out PatientDOB, out PatientTestList);

                frameNumber = (frameNumber + 1) % 8;
                str = Convert.ToString(frameNumber) + @"H|\^&|||ASTM-Host^V.6.61|||||c111|TSDWN^REPLY|P|1|" + DateTime.Now.ToString("yyyyMMddHHmmss") + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(500);

                frameNumber = (frameNumber + 1) % 8;
                str = Convert.ToString(frameNumber) + @"P|1" + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(500);

                frameNumber = (frameNumber + 1) % 8;
                str = "O|1|" + strPatientid.Trim() + "||"; 
                str = str + PatientTestList + @"|R||||||A||||||||||||||O";
                str = Convert.ToString(frameNumber) + str + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(500);


                frameNumber = (frameNumber + 1) % 8;
                str = Convert.ToString(frameNumber) + "C|1|L|" + PatientName.ToString() + "^^^^|G" + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(500);

                frameNumber = (frameNumber + 1) % 8;
                str = Convert.ToString(frameNumber) + "L|1|N" + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(500);

                LI_QPatientID = null;
                LI_InterfaceStatus = 4;
                LI_DispPatientID = strPatientid.Trim();
            }
            else
            {
                str = "H|\\^&|||ASTM-host^2|||||cobas6000|TSDWN^REPLY||P|1" + ((char)13).ToString();
                str = str + "P|1|||||||||||||^Y" + ((char)13).ToString();
                str = str + "O|1|" + strPatientid.Trim() + "|" + OrderString + "|";
                string sampleno = "";
                if (OrderString.Contains("S2"))
                {
                    sampleno = "2";
                }
                else if (OrderString.Contains("S3"))
                {
                    sampleno = "3";
                }
                else if (OrderString.Contains("S4"))
                {
                    sampleno = "4";
                }
                else
                {
                    sampleno = "1";
                }

                str = str + "|R||||||A||||" + sampleno + "||||||||||O" + ((char)13).ToString();
                str = str + "L|1|N" + ((char)13).ToString();
                CheckandSendFrame(str, sp);
                System.Threading.Thread.Sleep(500);
                sp.Write(((char)4).ToString());
                System.Threading.Thread.Sleep(500);

                LI_QPatientID = null;
            }
        }
        catch (Exception ex)
        {
            str = "H|\\^&|||LIS^2|||||cobas6000|TSDWN^REPLY||P|1" + ((char)13).ToString();
            str = str + "P|1|||||||||||||^Y" + ((char)13).ToString();
            str = str + "O|1|" + strPatientid.Trim() + "|" + OrderString + "|";
            string sampleno = "";
            if (OrderString.Contains("S2"))
            {
                sampleno = "2";
            }
            else if (OrderString.Contains("S3"))
            {
                sampleno = "3";
            }
            else if (OrderString.Contains("S4"))
            {
                sampleno = "4";
            }
            else
            {
                sampleno = "1";
            }

            str = str + "|R||||||A||||" + sampleno + "||||||||||O" + ((char)13).ToString();
            str = str + "L|1|N" + ((char)13).ToString();
            CheckandSendFrame(str, sp);
            System.Threading.Thread.Sleep(500);
            sp.Write(((char)4).ToString());
            System.Threading.Thread.Sleep(500);

            LI_QPatientID = null;

            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Cobas6000_Error.txt");
            sw.WriteLine(DateTime.Now.ToString() + " SendTest " + ex.Message);
            sw.Close();
        }
        finally
        {
            frameNumber = 0;
            LI_QPatientID = null;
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
    private void CheckandSendFrame(string str, MIFSerialPort sp)
    {
        try
        {

            decimal decframe240 = 0;
            string str1;
            if (str.Length > 240)
            {
                decframe240 = Convert.ToDecimal((decimal)str.Length / 240);
                decframe240 = System.Math.Ceiling(decframe240);

                for (int j = 1; j <= decframe240; j++)
                {
                    if (str.Length > 240)
                    {
                        str1 = str.Substring(0, 240);
                        str = str.Substring(240, str.Length - 240);
                        frameNumber = (frameNumber + 1) % 8;
                        str1 = (frameNumber).ToString() + str1 + ((char)23).ToString();
                        CheckSum(str1);
                        sp.Write(((char)2).ToString() + str1 + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());

                        System.Threading.Thread.Sleep(500);

                    }
                    else
                    {
                        str1 = str.Substring(0, str.Length);
                        frameNumber = (frameNumber + 1) % 8;
                        str1 = (frameNumber).ToString() + str1 + ((char)3).ToString();
                        CheckSum(str1);
                        sp.Write(((char)2).ToString() + str1 + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                        System.Threading.Thread.Sleep(500);
                    }
                }
            }
            else
            {
                frameNumber = (frameNumber + 1) % 8;
                str = (frameNumber).ToString() + str + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());

                System.Threading.Thread.Sleep(500);

            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    public void CheckSum(string st)
    {
        int x;

        try
        {
            x = 0;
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
    public void SendEnq(SerialPort sp)
    {
        sp.Write(((char)5).ToString());
        EnqCheck = 1;
    }
    public void PatientInfo(DataTable dtTestReq, out string PatientName, out string PatientNumber, out string PatientAge, out string PatientSex, out string PatientDOB, out string strTestList)
    {
        string[] strAge = new string[] { };

        PatientDOB = "";
        PatientNumber = "";
        PatientAge = "";
        PatientSex = "";
        strTestList = "";

        #region DataFectching
        PatientName = "";
        for (int i = 0; i <= dtTestReq.Rows.Count - 1; i++)
        {
            switch (dtTestReq.Rows[0]["MachineTestID"].ToString().Trim())
            {
                case "961":
                case "962":
                case "963":
                case "964":
                case "965":
                case "966":
                case "967":
                    break;
                default:
                    strTestList = strTestList + "^^^" + dtTestReq.Rows[i]["MachineTestID"].ToString().Trim() + @"^\";
                    break;
            }
        }
        if (strTestList.Length > 0)
        {
            strTestList = strTestList.Substring(0, strTestList.Length - 1);
        }
        #endregion
    }
}