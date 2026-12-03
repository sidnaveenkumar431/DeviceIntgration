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

class ACL_TOP_300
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
    static DataTable DtOrder;
    ArrayList PatPosArray = new ArrayList();
   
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

    public ACL_TOP_300(MIFServer sp)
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
        QueryCalling QC = new QueryCalling();
        char chrReceive;
        string str = "";
        string[] Qarray = new string[] { };
                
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
                        sp.Write(((char)5).ToString());
                        LI_CommStatus = 0;
                        if ((LI_QPatientID) != null)
                        {
                            if (eot == 0)
                            {
                                DtOrder = new DataTable();
                                DtOrder = QC.GetPatientInfoInCondition(sp.MachineID, LI_QPatientID, DAL.DBClient);
                                EotFlag = false;
                                
                                try
                                {
                                    if (DtOrder.Rows.Count > 0)
                                    {
                                        Qarray = OrderString.Split('|');
                                        str = @"H|@^\|" + Qarray[2].ToString().Trim() + "||LIS|||||ACL TOP||P|1394-97|20160718184958" + ((char)13).ToString();

                                        str = str + "P|1||||FOster^Rene||19740717|F|||||" + ((char)13).ToString();
                                        //                               R|20000614044212|||||P||||P||||||||||O@I
                                        str = str + "O|1|1443258||^^^921@^^^131@^^^2011|R|20160422184727|||||A||||P||||||||||Q" + ((char)13).ToString();
                                        str = str + "P|2||||IRUTHAYA^rAJ||19740717|F|||||" + ((char)13).ToString();
                                        //                               R|20000614044212|||||P||||P||||||||||O@I
                                        str = str + "O|1|1443369||^^^921@^^^131@^^^2011|R|20160422184727|||||A||||P||||||||||Q" + ((char)13).ToString();
                                        str = str + "P|3||||FOster^Rene||19740717|M|||||" + ((char)13).ToString();
                                        //                               R|20000614044212|||||P||||P||||||||||O@I
                                        str = str + "O|1|1442841||^^^921@^^^131@^^^2011|R|20160422184727|||||A||||P||||||||||Q" + ((char)13).ToString();

                                        str = str + "L|1|N" + ((char)13).ToString();


                                        CheckandSendFrame(str, sp);

                                        sp.Write(((char)4).ToString());
                                        eot = 1;
                                        System.Threading.Thread.Sleep(2500);
                                        break;
                                    }
                                }
                                catch (Exception excp)
                                {
                                    PatientName = "";
                                    PatientID = "";
                                    PatientAge = "";
                                    PatientDOB = "";
                                    PatientSex = "";
                                    PatientTestList = "";

                                    sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Sysmex_QueryCallingError.txt");
                                    sw.WriteLine(DateTime.Now.ToString() + "QueryManip()" + excp.Message);
                                    sw.Close();
                                }

                                eot = 1;
                           //     sp.Write(((char)5).ToString());
                            }
                        }
                        break;
                    case (char)6:

                        
                        if (EnqCheck == 1)
                        {
                            LI_InterfaceStatus = 100;
                            LI_EnqCheck = 0;
                         //   sp.Write(((char)4).ToString());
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
            sw.WriteLine(DateTime.Now.ToString() + "QueryManip()" +  ex.StackTrace);
            sw.Close();
        }
    }
    private void CheckandSendFrame(string str, MIFServer sp)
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
        frameNumber = 0;
    }

    public void SaveData(string str, MIFServer sp)
    {
        //string testname;           
        //            string Patientid;
        string[] parray = new string[] { };
        string[] pIDarray = new string[] { };
        string[] warray = new string[] { };
        string[] sarray = new string[] { };
        string[] tarray = new string[] { };
        string[] rarray = new string[] { };
        string[] Oarray = new string[] { };
        string[] Harray = new string[] { }; 
        string recChr;
        string TestID="";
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
                            case "H":
                                OrderString = sarray[m];
                                break;
                            case "O":
                                sarray[m] = sarray[m];
                                parray = sarray[m].Split('|');
                               // Oarray = parray[3].Split('^');
                                objMachineOutput.LIMO_LabID = parray[2].Trim();
                                //parray = parray[3].Split('^');
                                //if (parray[0].Contains("QC"))
                                //    objMachineOutput.LIMO_IsQC = 1;
                                //else
                                //    objMachineOutput.LIMO_IsQC = 0;

                                break;
                            case "R":
                                warray = sarray[m].Split('|');
                                tarray = warray[2].Split('^'); 
                               TestID  = tarray[3];
                                objMachineOutput.LIMM_ID = sp.MachineID;
                                objMachineOutput.LIMM_NAME = sp.MachineName;
                                objMachineOutput.LIMO_PatientRQC = 0;
                                objMachineOutput.LIMO_Alarm = warray[6];
                                objMachineOutput.LIMO_CreatedBy = "Admin";
                                objMachineOutput.LIMO_Direction = "BIDIRECTIONAL";
                                objMachineOutput.LIMO_CreatedDttm = String.Format("{0:MM/dd/yyyy HH:mm:ss}", DateTime.Now);
                                objMachineOutput.LIMO_Units = warray[4].ToString();
                                objMachineOutput.LIMO_Results = warray[3].ToString();
                                objMachineOutput.LIMT_TestID = TestID + warray[4].ToString().Trim() ;
                                try
                                {
                                    objMachineOutput.LIMO_LabID = Convert.ToInt64(objMachineOutput.LIMO_LabID).ToString();
                                    objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                }
                                catch(Exception ex)
                                {
                                    throw ex;
                                }
                                sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;
                                break;
                            case "Q":
                                LI_QPatientID="";
                                parray = sarray[m].Split('|');
                               // OrderString=  parray[2].ToString().Replace('^',' ').Trim();
                               // tarray = OrderString.Split(new char[] { ' ','@' }, StringSplitOptions.RemoveEmptyEntries);
                               
                               
                               //if (tarray.Length > 0)
                               // {
                               //     for (int i = 0; i < tarray.Length ; i++) 
                               //     {
                               //         LI_QPatientID += tarray[i] + ",";
                               //     }
                               // }
                               // LI_QPatientID = LI_QPatientID.Substring(0, LI_QPatientID.Length - 1);
                                PatPosArray.Add(parray[2]);
                                LI_QPatientID = parray[2];
                                LI_DispPatientID = LI_QPatientID.ToString().Trim();
                           
                                QueryCalling QC = new QueryCalling();
                                DtOrder = new DataTable();
                                DtOrder = QC.GetPatientInfoInCondition("12", LI_QPatientID, "INSTA");

                                if (DtOrder.Rows.Count > 0)
                                {
                                    //   Qarray = OrderString.Split('|');
                                    str = @"H|@^\|||LIS|||||ACL TOP||P|1394-97|20160718184958" + ((char)13).ToString();

                                    str = str + "P|1||||FOster^Rene||19740717|F|||||" + ((char)13).ToString();
                                    //                               R|20000614044212|||||P||||P||||||||||O@I
                                    str = str + "O|1|1443258||^^^921@^^^131@^^^2011|R|20160422184727|||||A||||P||||||||||Q" + ((char)13).ToString();
                                    str = str + "P|2||||IRUTHAYA^rAJ||19740717|F|||||" + ((char)13).ToString();
                                    //                               R|20000614044212|||||P||||P||||||||||O@I
                                    str = str + "O|1|1443369||^^^921@^^^131@^^^2011|R|20160422184727|||||A||||P||||||||||Q" + ((char)13).ToString();
                                    str = str + "P|3||||FOster^Rene||19740717|M|||||" + ((char)13).ToString();
                                    //                               R|20000614044212|||||P||||P||||||||||O@I
                                    str = str + "O|1|1442841||^^^921@^^^131@^^^2011|R|20160422184727|||||A||||P||||||||||Q" + ((char)13).ToString();

                                    str = str + "L|1|N" + ((char)13).ToString();


                                    CheckandSendFrame(str, sp);

                                    sp.Write(((char)4).ToString());
                                    eot = 1;
                                    System.Threading.Thread.Sleep(2500);

                                }
                            
                            //OrderString = parray[2];
                                break;
                            case "C":
                                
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
    //public void SendEnq(SerialPort sp)
    //{
    //    sp.Write(((char)5).ToString());
    //    EnqCheck = 1;
    //}   
    public void PatientInfo(DataTable dtTestReq, out string PatientName, out string PatientNumber, out string PatientAge, out string PatientSex, out string PatientDOB, out string strTestList)
    {

        string[] strAge = new string[] { };

        PatientNumber = "";// dtTestReq.Rows[0]["PatientID"].ToString();
        PatientAge = dtTestReq.Rows[0]["Age"].ToString();
        PatientSex = dtTestReq.Rows[0]["Sex"].ToString().Substring(0,1).ToUpper();
        PatientID = ""; //dtTestReq.Rows[0]["PatientID"].ToString();
        strTestList = "";

        #region DataFectching

       
        strAge = dtTestReq.Rows[0]["Age"].ToString().Split(' ');
        
        PatientName = dtTestReq.Rows[0]["Name"].ToString().Replace(".", " ");

        if (PatientName.Trim().Length > 20)
        {
            PatientName = PatientName.Substring(0, 20);
        }
        if (PatientAge != null && PatientAge != "")
        {
            int Year = Convert.ToInt32(PatientAge);
            PatientDOB = ((Convert.ToInt32(DateTime.Now.Year)) - Year).ToString();
            PatientDOB = PatientDOB + DateTime.Now.ToString("MM") + DateTime.Now.ToString("dd");
        }
        else
        {
            PatientDOB = DateTime.Now.ToString("yyyyMMdd");
        }
        string StrTest = "";
        
        string diffcount="";
        string Cbc="";
        string Ret="";


        for (int i = 0; i <= dtTestReq.Rows.Count - 1; i++)
        {
            StrTest = dtTestReq.Rows[i]["MachineTestID"].ToString().Trim();

            if (StrTest.Contains("RET%"))
            {
                //                                                                                                                                                                                                                                                                             \^^^^RET%\^^^^HFR\^^^^MFR\^^^^LFR\^^^^IRF\^^^^RET-HE
                //      ^^^^WBC\^^^^RBC\^^^^HGB\^^^^HCT\^^^^MCV\^^^^MCH\^^^^MCHC\^^^^PLT\^^^^RDW-SD\^^^^RDW-CV\^^^^PDW\^^^^MPV\^^^^P-LCR\^^^^PCT\^^^^NEUT#\^^^^LYMPH#\^^^^MONO#\^^^^EO#\^^^^BASO#\^^^^NEUT%\^^^^LYMPH%\^^^^MONO%\^^^^EO%\^^^^BASO%\^^^^NRBC#\^^^^NRBC%\^^^^IG#\^^^^IG%\^^^^RET#\^^^^RET%\^^^^HFR\^^^^MFR\^^^^LFR\^^^^IRF\^^^^RET-HE\^^^^OPEN
                Ret = @"^^^^WBC\^^^^RBC\^^^^HGB\^^^^HCT\^^^^MCV\^^^^MCH\^^^^MCHC\^^^^PLT\^^^^RDW-SD\^^^^RDW-CV\^^^^PDW\^^^^MPV\^^^^P-LCR\^^^^PCT\^^^^NEUT#\^^^^LYMPH#\^^^^MONO#\^^^^EO#\^^^^BASO#\^^^^NEUT%\^^^^LYMPH%\^^^^MONO%\^^^^EO%\^^^^BASO%\^^^^NRBC#\^^^^NRBC%\^^^^IG#\^^^^IG%\^^^^RET#\^^^^RET%\^^^^HFR\^^^^MFR\^^^^LFR\^^^^IRF\^^^^RET-HE\";
                break;
            }
            else if (StrTest.Contains("%"))
            {
                diffcount = @"^^^^BASO#\^^^^BASO%\^^^^EO#\^^^^EO%\^^^^IG#\^^^^IG%\^^^^LYMPH#\^^^^LYMPH%\^^^^MONO#\^^^^MONO%\^^^^NEUT#\^^^^NEUT%\^^^^NRBC#\^^^^NRBC%\";
            }
            else
            {
                Cbc += "^^^^" + dtTestReq.Rows[i]["MachineTestID"].ToString().Trim() + @"\";
            }

        }
        if (Ret != "")
        {
            strTestList = Ret;
        }
        else if ((diffcount != "") && (Cbc != "") && (Cbc.Contains("RDW")))
        {
            strTestList = @"^^^^BASO#\^^^^BASO%\^^^^EO#\^^^^EO%\^^^^IG#\^^^^IG%\^^^^LYMPH#\^^^^LYMPH%\^^^^MONO#\^^^^MONO%\^^^^NEUT#\^^^^NEUT%\^^^^NRBC#\^^^^NRBC%\^^^^P-LCR\^^^^P-MFV\^^^^PCT\^^^^PDW\^^^^PLT\^^^^RBC\^^^^RDW-CV\^^^^RDW-SD\^^^^WBC\^^^^HCT\^^^^HGB\^^^^MCH\^^^^MCHC\^^^^MCV\^^^^MPV\";
        }
        else if ((diffcount != "") && (Cbc != ""))
        {
            strTestList = diffcount + Cbc;
        }
        else if (diffcount != "")
        {
            strTestList = diffcount;
        }
        else
        {
            strTestList = Cbc;
        } 
        if (strTestList.Length > 0)
        {
            strTestList = strTestList.Substring(0, strTestList.Length - 1);
        }
        #endregion
    }
}
/*
H|@^\|<0_0><1025080549_50>||LIS|||||ACL TOP||P|1394-97|20000614080500<CR>
P|1||80501||Anderson^Jim||19800228|M|||||542 <CR>
O|1|6483||^^^211@^^^063|R|20000614043211|||||A||||P||||||||||Q<CR>
L|1|F<CR>
 */