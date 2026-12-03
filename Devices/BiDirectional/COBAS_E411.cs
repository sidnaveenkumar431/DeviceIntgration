using System;
using System.Data;
using System.IO.Ports;
using System.Net;
using System.Collections.Generic;
using System.Windows.Forms;


public class COBASE411
{
    SerialPort objSpTemp = new SerialPort();
    Timer tmrAdvia;
    int intIsDataArriving = 0;
    bool CommandUpdate = false;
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
    string MachineID;
    ClsMachineoutput objMachineOutput;
    DAL objDAL;
    System.IO.StreamWriter sw;
    string[] sarray1 = new string[] { };
    #endregion
    public COBASE411(MIFSerialPort sp)
    {
        ////tmrAdvia = new Timer();
        ////tmrAdvia.Tick += objTimer_Tick;
        //////tmrAdvia.Enabled = true;
        ////tmrAdvia.Interval = 15000;
        //objSpTemp = sp;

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
        try
        {
            char chrReceive;

            intIsDataArriving = 0;

            for (int i = 0; i <= strReceived.Length - 1; i++)
            {
                chrReceive = Convert.ToChar(strReceived.Substring(i, 1));
                switch (chrReceive)
                {
                    case (char)2:
                        intIsDataArriving = 0;

                        strDataReceived = null;
                        break;
                    case (char)5:
                        intIsDataArriving = 0;
                        sp.Write(((char)6).ToString());
                        break;
                    case (char)4:
                        if (LI_QPatientID != null && Convert.ToString(LI_QPatientID) != "")
                        {
                            eot = 1;
                            sp.Write(((char)5).ToString());
                        }
                        break;
                    case (char)23:
                        intIsDataArriving = 0;
                        sp.Write(((char)6).ToString());
                        LI_ETBstring = strDataReceived.Substring(1, strDataReceived.Length - 1);
                        LI_SaveString = LI_SaveString + LI_ETBstring;
                        LI_ETBstring = null;
                        strDataReceived = null;
                        break;
                    case (char)3:
                        intIsDataArriving = 0;
                        sp.Write(((char)6).ToString());
                        LI_ETBstring = strDataReceived.Substring(1, strDataReceived.Length - 1);
                        LI_SaveString = LI_SaveString + LI_ETBstring;
                        SaveData(LI_SaveString,sp);
                        strDataReceived = null;
                        LI_SaveString = null;
                        break;
                    case (char)6:
                        intIsDataArriving = 0;
                        if (eot == 1 && LI_QPatientID != null)
                        {
                            SendTest(LI_QPatientID, sp);
                        }
                        break;
                    default:
                        intIsDataArriving = 0;

                        strDataReceived = strDataReceived + chrReceive;
                        break;
                }
            }
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\E411_Error.Log");
            sw.WriteLine(DateTime.Now.ToString() + ": QueryManip : " + ex.Message);
            sw.Close();
        }
    }
    public void SaveData(string str,MIFSerialPort sp)
    {
        string[] rarray = new string[] { };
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
                            tarray = warray[2].Split('^');
                            objMachineOutput.LIMO_LabID= LI_DispPatientID.ToString();
                            objMachineOutput.LIMT_TestID = tarray[3].ToString().Replace('^', ' ').Trim();
                            objMachineOutput.LIMO_Results = warray[3].ToString().Trim();
                            if (objMachineOutput.LIMO_Results.Contains("^"))
                            {
                                rarray = warray[3].Split('^');
                                objMachineOutput.LIMO_Results = rarray[1].ToString().Trim();
                            }
                            objMachineOutput.LIMO_Units = warray[4].ToString().Trim(); ;
                            objMachineOutput.LIMO_Alarm = warray[6].ToString();
                            objMachineOutput.LIMM_ID = sp.MachineID;
                            objMachineOutput.LIMM_NAME = sp.MachineName;
                            objMachineOutput.LIMO_CreatedDttm = String.Format("{0:MM/dd/yyyy HH:mm:ss}", DateTime.Now);
                            objMachineOutput.LIMO_Direction = "BIDIRECTIONAL";
                            objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                            CommandUpdate = true;
                            sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;
                               
                            break;
                        case "O":
                            LI_InterfaceStatus = 3;
                            parray = sarray[j].Split('|');
                            objMachineOutput.LIMO_LabID = parray[2].ToString();
                            LI_DispPatientID = objMachineOutput.LIMO_LabID;
                            parray = parray[3].Split('^');
                            if (parray[4].Contains("CONTROL"))
                                objMachineOutput.LIMO_IsQC = 1;
                            else
                                objMachineOutput.LIMO_IsQC = 0;

                            break;
                        case "C":
                            if (CommandUpdate)
                            {
                                if (DAL.DBClient == "ATTUNE")
                                {
                                    warray = sarray[j].Split('|');
                                    if (warray[3].Trim() != "0")
                                    {
                                        tarray = warray[3].Split('^');
                                        objMachineOutput.LIMO_FlagNo = tarray[0].Trim();
                                        objMachineOutput.LIMO_FlagDisc = tarray[1].Trim();
                                        objMachineOutput.FlagUpdate(DAL.DBClient);
                                    }
                                }
                                CommandUpdate = false;
                            }
                            break;
                        case "Q":
                          
                            parray = str.Split('|');
                            sarray1 = parray[2].Split('^');
                            //Q|1|^SAMPLEID^^^^^^||ALL||||||||A
                            if (parray[12].Trim() != "A")
                            {
                                LI_QPatientID = sarray1[1];
                            }
                            else
                            {
                                LI_QPatientID = null;
                            }
                            sp.DisplayString = "Query  :" + LI_QPatientID;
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
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\E411_Error.Log");
            sw.WriteLine(DateTime.Now.ToString() + ": SaveData : " + ex.Message);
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

                LI_InterfaceStatus = 4;
                LI_DispPatientID = strPatientid;

                frameNumber = (frameNumber + 1) % 8;
                str = Convert.ToString(frameNumber) + "H|\\^&||||||||||P||" + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(500);

                frameNumber = (frameNumber + 1) % 8;
                str = Convert.ToString(frameNumber) + "P|1" + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(500);

                frameNumber = (frameNumber + 1) % 8;
                str = Convert.ToString(frameNumber) + "O|1|" + strPatientid + "|" + sarray1[2].ToString() + "^" + sarray1[3].ToString() + "^" + sarray1[4].ToString() + "^^" + sarray1[6].ToString() + "^" + sarray1[7].ToString() + "|";
                str = str + PatientTestList;
                str = str + "|R||||||N||||||||||||||O" + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(500);

                frameNumber = (frameNumber + 1) % 8;
                str = Convert.ToString(frameNumber) + "L|1|N" + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(500);

                sp.Write(((char)4).ToString());

                sp.DisplayString = "Uploaded : " + LI_QPatientID + ":" + PatientTestList + "";
                eot = 0;
                str = "";
                LI_QPatientID = null;
            }
            else
            {
                //sw = System.IO.File.AppendText("c:\\E411_PX_QueryManip.txt");
                //sw.WriteLine(DateTime.Now.ToString() + " : " + LI_QPatientID + " : " + "No Test");
                //sw.Close();

                frameNumber = (frameNumber + 1) % 8;
                str = Convert.ToString(frameNumber) + "H|\\^&||||||||||P||" + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(500);

                frameNumber = (frameNumber + 1) % 8;
                str = Convert.ToString(frameNumber) + "L|1|N" + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(500);

                sp.Write(((char)4).ToString());
                LI_QPatientID = null;
                eot = 0;
                str = "";
            }
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\E411_Error.Log");
            sw.WriteLine(DateTime.Now.ToString() + ": SendTest : " + ex.Message);
            sw.Close();
        }
    }
    public void PatientInfo(DataTable dtTestReq, out string PatientName, out string PatientNumber, out string PatientAge, out string PatientSex, out string PatientDOB, out string strTestList)
    {
        PatientName = "";
        PatientNumber = "";
        PatientAge = "";
        PatientDOB = "";
        //PatientDOB = string.Format("{0:yyyyMMdd}", Convert.ToDateTime(dtTestReq[0].BarCode.ToString().ToUpper()));
        PatientSex = "";
        strTestList = "";

        try
        {
            PatientName = dtTestReq.Rows[0]["Name"].ToString();
            PatientAge = dtTestReq.Rows[0]["Age"].ToString();
            PatientSex = dtTestReq.Rows[0]["Sex"].ToString();

            strTestList = "";

            #region DataFectching

            PatientName = PatientName.Replace(".", " ");
            if (PatientName.Trim().Length > 20)
            {
                PatientName = PatientName.Substring(0, 20);
            }
            List<string> strTestList1 = new List<string>();
            for (int i = 0; i <= dtTestReq.Rows.Count - 1; i++)
            {
                strTestList = strTestList + "^^^" + dtTestReq.Rows[i]["MachineTestID"].ToString() +@"^0\";
            }
            if (strTestList.Length > 0)
            {
                strTestList = strTestList.Substring(0, strTestList.Length - 1);
            }
            #endregion

        }
        catch (Exception excp)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\E411_Error.Log");
            sw.WriteLine(DateTime.Now.ToString() + ": PatientInfo : " + excp.Message);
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
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Log_E411.Log");
            sw.WriteLine("Dt:" + DateTime.Now.ToString() + "CheckSum_E411 : " + ex.Message);
            sw.Close();
        }
    }
    private int Asc(char p)
    {
        return Convert.ToInt32(((int)p).ToString());
    }
    public void GetSampleType(out String SampleNo, string Value)
    {
        SampleNo = "1";
        try
        {
            if (Value.Contains("S1"))
            {
                SampleNo = "1";
            }
            else if (Value.Contains("S2"))
            {
                SampleNo = "2";
            }
            else if (Value.Contains("S3"))
            {
                SampleNo = "3";
            }
            else if (Value.Contains("S4"))
            {
                SampleNo = "4";
            }
            else
            {
                SampleNo = "1";
            }
        }
        catch (Exception excp)
        {

        }
    }

}

