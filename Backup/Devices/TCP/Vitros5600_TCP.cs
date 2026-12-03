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

class Vitros5600_TCP
{
    #region "Variable Declaration"
    static string strDataReceived = null;
    static string strETBstring = null;
    static string strCHKstring = null;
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

    public static string LI_CHKstring
    {
        set
        {
            strCHKstring = value;
        }
        get
        {
            return strCHKstring;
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
    static DataTable DtOrder;

    static string PatientName = null;
    static string PatientAge = null;
    static string PatientSex = null;
    static string PatientID = null;
    static string PatientDOB = null;
    static string PatientTestList = null;
    static bool OrderFlg;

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

    static bool EotFlag = false;

    public void calcmethod(string strReceived, MIFServer sp)
    {
        string LI_CHKstring = strReceived.ToString();
        string MachineChkSum = LI_CHKstring.Substring(LI_CHKstring.Length - 2);
        string Data = LI_CHKstring.Substring(1, strReceived.Length - 4);
        string ChkSumData = Data + ((char)13).ToString() + ((char)3).ToString();
        CheckSum(ChkSumData);
        string ChkSum = CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2);
        if (MachineChkSum == ChkSum)
        {
            LI_ETBstring = strDataReceived.Substring(1, strDataReceived.Length - 1);
            LI_SaveString = LI_SaveString + LI_ETBstring;
            SaveData(LI_SaveString, sp);
            sp.Write(((char)6).ToString());
            strDataReceived = null;
            strDataReceived = null;
            LI_SaveString = null;

        }
    }

    public Vitros5600_TCP(MIFServer sp)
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
    public void QueryManipulation(string strReceived, MIFServer sp)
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
                        eot = 0;
                        break;
                    case (char)23:
                        LI_ETBstring = strDataReceived.Substring(1, strDataReceived.Length - 1);
                        LI_SaveString = LI_SaveString + LI_ETBstring;
                        LI_ETBstring = null;
                        strDataReceived = null;
                        sp.Write(((char)6).ToString());
                        break;
                    case (char)3:

                        LI_CHKstring = strReceived.ToString();
                        string MachineChkSum = LI_CHKstring.Substring(LI_CHKstring.Length - 4, 2);
                        string Data = strReceived.Substring(1, strReceived.Length - 5);
                        string ChkSumData = Data ;
                        CheckSum(ChkSumData);
                        string ChkSum = CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2);
                        if (MachineChkSum == ChkSum)
                        {
                            LI_ETBstring = strDataReceived.Substring(1, strDataReceived.Length - 1);
                            LI_SaveString = LI_SaveString + LI_ETBstring;
                            SaveData(LI_SaveString, sp);
                            sp.Write(((char)6).ToString());
                            strDataReceived = null;
                            strDataReceived = null;
                            LI_SaveString = null;
                        }
                        else
                        {
                            sp.Write(((char)21).ToString());
                            strDataReceived = null;
                            strDataReceived = null;
                            LI_SaveString = null;
                        }
                        break;
                    case (char)21:
                        sp.Write(((char)5).ToString());
                        break;
                    case (char)4:

                        if ((LI_QPatientID) != null)
                        {
                            if (eot == 0)
                            {
                                DtOrder = new DataTable();

                                EotFlag = false;

                                QueryCalling QC = new QueryCalling();
                                    DtOrder = QC.GetPatientInfo(sp.MachineID, LI_QPatientID, DAL.DBClient);

                                if (DtOrder.Rows.Count >= 0)
                                {
                                    PatientSex = DtOrder.Rows[0]["Sex"].ToString().Substring(0, 1).ToUpper();
                                    PatientName = DtOrder.Rows[0]["Name"].ToString();
                                    //PatientInfo(DtOrder, out PatientName, out PatientID, out PatientAge, out PatientSex, out PatientDOB, out PatientTestList);
                                }
                                else
                                {
                                    PatientName = "";
                                    PatientID = "";
                                    PatientAge = "";
                                    PatientDOB = "";
                                    PatientSex = "";
                                    PatientTestList = "";
                                }
                            }

                            eot = 1;
                            sp.Write(((char)5).ToString());

                        }
                        break;
                    case (char)6:
                        string strTestList = null;
                        string str = "";
                        //if (EnqCheck == 1)
                        //{
                        //    LI_InterfaceStatus = 100;
                        //    LI_EnqCheck = 0;
                        //    sp.Write(((char)4).ToString());
                        //}
                        if ((LI_QPatientID.ToString() != null))
                        {
                            switch (eot)
                            {
                                case 1: // Header Record
                                    frameNumber = 0;
                                    frameNumber = (frameNumber + 1) % 8;
                                    str = (frameNumber).ToString() + @"H|\^&|||qnxa224||||||||LIS2-A|20160615184716" + ((char)13).ToString() + ((char)3).ToString();
                                    CheckSum(str);
                                    sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());

                                    eot++;
                                    break;
                                case 2: // Patient Record

                                    frameNumber = (frameNumber + 1) % 8;
                                    //                               2P|1|123456789|||Raj^Iruthaya^M79
                                    str = (frameNumber).ToString() + "P|1|" + LI_QPatientID.ToString().Trim() + "|||^" + PatientName + "^" +PatientSex+ ((char)13).ToString() + ((char)3).ToString();

                                    CheckSum(str);
                                    sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());

                                    eot++;
                                    break;
                                case 3: // Order Recrod

                                    for (int k = 0; k <= DtOrder.Rows.Count - 1; k++)
                                    {
                                    //strTestList = strTestList+"300" + "+1.0\\";
                                    strTestList=   strTestList + DtOrder.Rows[k]["MachineTestID"].ToString() + "+1.0\\";
                                    }

                                    if (strTestList != null)
                                    {
                                        strTestList = strTestList.Substring(0, strTestList.Length - 1);
                                    }
                                    // LI_QPatientID
                                    //  str = @"O|1|SE0347492||^^^1.0000+303+1.0\304+1.0\305+1.0\319+1.0\320+1.0\321+1.0\322+1.0\326+1.0\327+1.0\314+1.0+325+1.0+330+1.0|R||||||A||||1||||||||||F" + ((char)13).ToString();
                                    //CheckandSendFrame(str, sp, frameNumber);

                                    str = "O|1|" + LI_QPatientID.ToString().Trim() + "||^^^1.0000+" + strTestList + "|R||||||N||||5||||||||||F" + ((char)13).ToString();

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
                                                eot++;
                                                System.Threading.Thread.Sleep(100);

                                            }
                                            else
                                            {
                                                str1 = str.Substring(0, str.Length);
                                                frameNumber = (frameNumber + 1) % 8;
                                                str1 = (frameNumber).ToString() + str1 + ((char)3).ToString();
                                                CheckSum(str1);
                                                sp.Write(((char)2).ToString() + str1 + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                                                System.Threading.Thread.Sleep(100);
                                                eot++;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        frameNumber = (frameNumber + 1) % 8;
                                        str = (frameNumber).ToString() + str + ((char)3).ToString();
                                        CheckSum(str);
                                        sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());

                                        eot++;

                                    }
                                    break;
                                case 4: // Termination Record
                                    frameNumber = (frameNumber + 1) % 8;
                                    str = (frameNumber).ToString() + "L|1|N" + ((char)13).ToString() + ((char)3).ToString();
                                    CheckSum(str);
                                    sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());

                                    eot++;
                                    break;
                                case 5: // 
                                    sp.Write(((char)4).ToString());
                                    eot = 0;
                                    LI_QPatientID = null;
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
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Sysmex_Error.txt");
            sw.WriteLine(DateTime.Now.ToString() + "QueryManip()" + ex.StackTrace);
            sw.Close();
        }

    }
    private void CheckandSendFrame(string str, MIFSerialPort sp, int frameNumber)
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

                        System.Threading.Thread.Sleep(100);

                    }
                    else
                    {
                        str1 = str.Substring(0, str.Length);
                        frameNumber = (frameNumber + 1) % 8;
                        str1 = (frameNumber).ToString() + str1 + ((char)3).ToString();
                        CheckSum(str1);
                        sp.Write(((char)2).ToString() + str1 + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                        System.Threading.Thread.Sleep(100);
                    }
                }
            }
            else
            {
                frameNumber = (frameNumber + 1) % 8;
                str = (frameNumber).ToString() + str + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());

                System.Threading.Thread.Sleep(100);

            }


        }
        catch (Exception ex)
        {
            throw ex;
        }

    }

    public void SaveData(string str, MIFServer sp)
    {
        string[] parray = new string[] { };
        string[] warray = new string[] { };
        string[] sarray = new string[] { };
        string[] tarray = new string[] { };
        string[] qarray = new string[] { };
        string SplitStr = null;

        try
        {
            
            str = str.Replace('!', ' ');
           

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
                            //qarray = sarray[j].Split('|');
                            // bodyfulidid = qarray[13].ToString();
                            break;
                        case "O":
                            LI_InterfaceStatus = 3;
                            parray = sarray[j].Split('|');
                            parray = parray[2].ToString().Split('^');
                            objMachineOutput.LIMO_LabID = parray[0].ToString().Trim();
                            LI_DispPatientID = parray[0].ToString();
                            break;
                        case "R":

                            LI_InterfaceStatus = 5;
                            warray = sarray[j].Split('|');
                            tarray = warray[2].ToString().Split('^');
                            tarray = tarray[3].ToString().Split('+');
                            objMachineOutput.LIMM_NAME = sp.MachineName;
                            objMachineOutput.LIMT_TestID = tarray[1].ToString();
                            objMachineOutput.LIMO_Results = warray[3].ToString();
                            objMachineOutput.LIMO_Alarm = ".";
                            objMachineOutput.LIMO_Direction = "BIDIRECTIONAL";
                            objMachineOutput.LIMM_ID = sp.MachineID;
                            if (objMachineOutput.LIMO_Results.Trim() == "No Result")
                            {
                                break;
                            }
                            else
                            {
                                objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;
                                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\LIMO_Results.txt");
                                sw.WriteLine("Sample No : " + objMachineOutput.LIMO_LabID + " Test ID : " + objMachineOutput.LIMT_TestID + " Results : " + objMachineOutput.LIMO_Results);
                                sw.Close();
                            }
                            LI_DispPatientID = objMachineOutput.LIMO_LabID.ToString();
                            break;
                        case "Q":
                            LI_InterfaceStatus = 4;
                            LI_QPatientID = "";
                            parray = str.Split('|');
                            parray = parray[2].Split('^');
                            LI_QPatientID = parray[1].ToString().Trim();
                            LI_DispPatientID = LI_QPatientID.ToString().Trim();
                            sp.DisplayString = "Query Received :" + LI_DispPatientID;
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
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_Log" + string.Format("{0:MMyyyy}", System.DateTime.Now) + ".txt");
            sw.WriteLine(string.Format("{0:ddMMyyyy hhmmss tt}", System.DateTime.Now) + " : SaveVit5.1 : " + ex.Message);
            sw.Close();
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
    private int Asc(char p)
    {
        return Convert.ToInt32(((int)p).ToString());
    }
    //public void SendEnq(SerialPort sp)
    //{
    //    sp.Write(((char)5).ToString());
    //    EnqCheck = 1;
    //}   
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
    //public void PatientInfo(DataTable dtTestReq, out string PatientName, out string PatientNumber, out string PatientAge, out string PatientSex, out string PatientDOB, out string strTestList)
    //{

    //    string[] strAge = new string[] { };

    //    PatientNumber = "";// dtTestReq.Rows[0]["PatientID"].ToString();
    //    PatientAge = dtTestReq.Rows[0]["Age"].ToString();
    //    PatientSex = dtTestReq.Rows[0]["Sex"].ToString().Substring(0, 1).ToUpper();
    //    PatientID = ""; //dtTestReq.Rows[0]["PatientID"].ToString();
    //    strTestList = "";

    //    #region DataFectching


    //    strAge = dtTestReq.Rows[0]["Age"].ToString().Split(' ');

    //    PatientName = dtTestReq.Rows[0]["Name"].ToString().Replace(".", " ");

    //    if (PatientName.Trim().Length > 20)
    //    {
    //        PatientName = PatientName.Substring(0, 20);
    //    }
    //    if (PatientAge != null && PatientAge != "")
    //    {
    //        int Year = Convert.ToInt32(PatientAge);
    //        PatientDOB = ((Convert.ToInt32(DateTime.Now.Year)) - Year).ToString();
    //        PatientDOB = PatientDOB + DateTime.Now.ToString("MM") + DateTime.Now.ToString("dd");
    //    }
    //    else
    //    {
    //        PatientDOB = DateTime.Now.ToString("yyyyMMdd");
    //    }
    //    string StrTest = "";

    //    string diffcount = "";
    //    string Cbc = "";
    //    string Ret = "";


    //    for (int i = 0; i <= dtTestReq.Rows.Count - 1; i++)
    //    {
    //        StrTest = dtTestReq.Rows[i]["MachineTestID"].ToString().Trim();

    //        if (StrTest.Contains("RET%"))
    //        {
    //            //                                                                                                                                                                                                                                                                             \^^^^RET%\^^^^HFR\^^^^MFR\^^^^LFR\^^^^IRF\^^^^RET-HE
    //            //      ^^^^WBC\^^^^RBC\^^^^HGB\^^^^HCT\^^^^MCV\^^^^MCH\^^^^MCHC\^^^^PLT\^^^^RDW-SD\^^^^RDW-CV\^^^^PDW\^^^^MPV\^^^^P-LCR\^^^^PCT\^^^^NEUT#\^^^^LYMPH#\^^^^MONO#\^^^^EO#\^^^^BASO#\^^^^NEUT%\^^^^LYMPH%\^^^^MONO%\^^^^EO%\^^^^BASO%\^^^^NRBC#\^^^^NRBC%\^^^^IG#\^^^^IG%\^^^^RET#\^^^^RET%\^^^^HFR\^^^^MFR\^^^^LFR\^^^^IRF\^^^^RET-HE\^^^^OPEN
    //            Ret = @"^^^^WBC\^^^^RBC\^^^^HGB\^^^^HCT\^^^^MCV\^^^^MCH\^^^^MCHC\^^^^PLT\^^^^RDW-SD\^^^^RDW-CV\^^^^PDW\^^^^MPV\^^^^P-LCR\^^^^PCT\^^^^NEUT#\^^^^LYMPH#\^^^^MONO#\^^^^EO#\^^^^BASO#\^^^^NEUT%\^^^^LYMPH%\^^^^MONO%\^^^^EO%\^^^^BASO%\^^^^NRBC#\^^^^NRBC%\^^^^IG#\^^^^IG%\^^^^RET#\^^^^RET%\^^^^HFR\^^^^MFR\^^^^LFR\^^^^IRF\^^^^RET-HE\";
    //            break;
    //        }
    //        else if (StrTest.Contains("%"))
    //        {
    //            diffcount = @"^^^^BASO#\^^^^BASO%\^^^^EO#\^^^^EO%\^^^^IG#\^^^^IG%\^^^^LYMPH#\^^^^LYMPH%\^^^^MONO#\^^^^MONO%\^^^^NEUT#\^^^^NEUT%\^^^^NRBC#\^^^^NRBC%\";
    //        }
    //        else
    //        {
    //            Cbc += "^^^^" + dtTestReq.Rows[i]["MachineTestID"].ToString().Trim() + @"\";
    //        }

    //    }
    //    if (Ret != "")
    //    {
    //        strTestList = Ret;
    //    }
    //    else if ((diffcount != "") && (Cbc != "") && (Cbc.Contains("RDW")))
    //    {
    //        strTestList = @"^^^^BASO#\^^^^BASO%\^^^^EO#\^^^^EO%\^^^^IG#\^^^^IG%\^^^^LYMPH#\^^^^LYMPH%\^^^^MONO#\^^^^MONO%\^^^^NEUT#\^^^^NEUT%\^^^^NRBC#\^^^^NRBC%\^^^^P-LCR\^^^^P-MFV\^^^^PCT\^^^^PDW\^^^^PLT\^^^^RBC\^^^^RDW-CV\^^^^RDW-SD\^^^^WBC\^^^^HCT\^^^^HGB\^^^^MCH\^^^^MCHC\^^^^MCV\^^^^MPV\";
    //    }
    //    else if ((diffcount != "") && (Cbc != ""))
    //    {
    //        strTestList = diffcount + Cbc;
    //    }
    //    else if (diffcount != "")
    //    {
    //        strTestList = diffcount;
    //    }
    //    else
    //    {
    //        strTestList = Cbc;
    //    }
    //    if (strTestList.Length > 0)
    //    {
    //        strTestList = strTestList.Substring(0, strTestList.Length - 1);
    //    }
    //    #endregion
    //}
}