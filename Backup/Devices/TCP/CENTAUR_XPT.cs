using System;
using System.Data;
using System.IO.Ports;
using System.Net;
using System.IO;
using System.Configuration;
using System.Text.RegularExpressions;
using System.Timers;

/// <summary>
        /// Summary description for Class1
/// </summary>
public class CENTAUR_XPT
{
    #region "Variable Declaration"
    StreamWriter sw;
    static string strQueryRecord = null;
    static string strDataReceived = null;
    static string strETBstring = null;
    int frameNumber = 0;
    static string QPatientID = null;
    static string RPatientID = null;
    static string strSaveString = null;
    static int eot = 0;
    char sendChar = '0';
    long CheckSumValue;
    bool boolSendTest = false;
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
    ClsMachineoutput objMachineOutput = new ClsMachineoutput();
    DAL objDAL;
    #endregion
    Timer tmrResponse;
    static int flag = 0;
    public CENTAUR_XPT(MIFServer sp)
    {
        tmrResponse = new Timer();
        tmrResponse.Elapsed += objTimer_Tick;
        tmrResponse.Enabled = true;
        tmrResponse.Interval = 120000;
        objSpTemp = sp;
        //            intIsDataArriving = 2;
    }

     public static int Flag
        {
            get { return CENTAUR_XPT.flag; }
            set { CENTAUR_XPT.flag = value; }
        }
        //SerialPort objSpTemp = new SerialPort();
        //Timer tmrAdvia;
        int intIsDataArriving = 0;
        MIFServer objSpTemp = new MIFServer();
    
      


        private void objTimer_Tick(object sender, EventArgs e)
        {
            try
            {
                if (intIsDataArriving ==0)
                {
                    StartComm(objSpTemp);
//                    intIsDataArriving = 0;
                }
            }
            catch (Exception ex)
            {

            }
        }
        public void StartComm(MIFServer sp)
        {
            sp.Write(((char)5).ToString());
        }
       // System.IO.StreamWriter sw;

    public void QueryManipulation(string strReceived, MIFServer sp)
    {
        intIsDataArriving = 1;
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
                        SaveData(LI_SaveString,sp);
                        strDataReceived = null;
                        LI_SaveString = null;

                        break;
                    case (char)6:
                        if (eot == 1 && LI_QPatientID != null)
                        {
                            SendTest(LI_QPatientID, sp);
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
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Log_CentaurXP.txt");
            sw.WriteLine(DateTime.Now + " : CentaurXP_Quer Manip: " + ex.Message);
            sw.Close();
        }
        intIsDataArriving = 0;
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
                            if (warray.Length > 6)
                            {
                                tarray = warray[2].ToString().Split('^');
                                if (tarray.Length > 7)
                                {
                                    if (tarray[7].ToString() == "DOSE")
                                    {
                                        objMachineOutput.LIMM_NAME = sp.MachineName;
                                        objMachineOutput.LIMT_TestID = tarray[3].ToString();
                                        objMachineOutput.LIMO_Results = warray[3].ToString();
                                        
                                        //objMachineOutput.LIMO_Alarm = warray[6].ToString();
                                        objMachineOutput.LIMO_Alarm = "";
                                        objMachineOutput.LIMO_Units = ".";

                                        objMachineOutput.LIMM_ID = sp.MachineID;
                                        objMachineOutput.LIMO_CreatedDttm = String.Format("{0:MM/dd/yyyy HH:mm:ss}", DateTime.Now);
                                        objMachineOutput.LIMO_Direction = "BIDIRECTIONAL";
                                       
                                       
                                        if (objMachineOutput.LIMT_TestID == "aHCV")
                                        {
                                            objMachineOutput.LIMO_Results = Regex.Replace(objMachineOutput.LIMO_Results, "[^0-9.]+", string.Empty);
                                            if ((Convert.ToDouble(objMachineOutput.LIMO_Results) >= 0) && (Convert.ToDouble(objMachineOutput.LIMO_Results) < 1))
                                            {
                                                Convert.ToString(objMachineOutput.LIMO_Results = "Negative");
                                            }
                                            else if ((Convert.ToDouble(objMachineOutput.LIMO_Results) >= 1))
                                            {
                                                Convert.ToString(objMachineOutput.LIMO_Results = "Positive");
                                            }
                                            else
                                            {

                                            }
                                        }
                                        objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                        sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;
                                    }
                                    if (tarray[7].ToString() == "INDX")
                                    {
                                        objMachineOutput.LIMM_NAME = sp.MachineName;
                                        objMachineOutput.LIMT_TestID = tarray[3].ToString();
                                        objMachineOutput.LIMO_Results = warray[3].ToString();
                                         
                                        //objMachineOutput.LIMO_Alarm = warray[6].ToString();
                                        objMachineOutput.LIMO_Alarm = "";
                                        objMachineOutput.LIMO_Units = ".";

                                        objMachineOutput.LIMM_ID = sp.MachineID;
                                        objMachineOutput.LIMO_CreatedDttm = String.Format("{0:MM/dd/yyyy HH:mm:ss}", DateTime.Now);
                                        objMachineOutput.LIMO_Direction = "BIDIRECTIONAL";
                                        if (objMachineOutput.LIMT_TestID == "CHIV")
                                        {
                                            objMachineOutput.LIMO_Results = Regex.Replace(objMachineOutput.LIMO_Results, "[^0-9.]+", string.Empty);
                                            if ((Convert.ToDouble(objMachineOutput.LIMO_Results) >= 0) && (Convert.ToDouble(objMachineOutput.LIMO_Results) < 1))
                                            {
                                                Convert.ToString(objMachineOutput.LIMO_Results = "Negative");
                                            }
                                            else if ((Convert.ToDouble(objMachineOutput.LIMO_Results) >= 1))
                                            {
                                                Convert.ToString(objMachineOutput.LIMO_Results = "Positive");
                                            }
                                            else { }
                                            // objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                        }
                                        if (objMachineOutput.LIMT_TestID == "HBsII")
                                        {
                                            objMachineOutput.LIMO_Results = Regex.Replace(objMachineOutput.LIMO_Results, "[^0-9.]+", string.Empty);
                                            if ((Convert.ToDouble(objMachineOutput.LIMO_Results) >= 0) && (Convert.ToDouble(objMachineOutput.LIMO_Results) < 1))
                                            {
                                                Convert.ToString(objMachineOutput.LIMO_Results = "Non-Reactive");
                                            }
                                            else if ((Convert.ToDouble(objMachineOutput.LIMO_Results) >= 1))
                                            {
                                                Convert.ToString(objMachineOutput.LIMO_Results = "Reactive");
                                            }
                                            else { }
                                           // objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                        }
                                        objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                        sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;
                                    }
                                }
                            }
                            break;
                        case "O":
                            LI_InterfaceStatus = 3;
                            parray = sarray[j].Split('|');
                            parray = parray[2].ToString().Split('^');
                            objMachineOutput.LIMO_LabID = parray[0].ToString();
                            LI_DispPatientID = parray[0].ToString();

                            break;
                        case "P":
                            LI_InterfaceStatus = 2;

                            break;
                        case "Q":
                            //Q|1|^1665917^0030^C|^1665917^0030^C|ALL||||||||O
                            LI_InterfaceStatus = 4;
                            parray = sarray[j].Split('|');
                            sarray = parray[2].Split('^');
                            LI_QPatientID = sarray[1].ToString();
                            strQueryRecord = str.Substring(0, str.Length - 1) + "X";
                            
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
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Log_CentaurXP.txt");
            sw.WriteLine(DateTime.Now + " : CentaurXP_SaveData: " + ex.Message);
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

            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Log_CentaurXP.txt");
            sw.WriteLine(DateTime.Now + " : CentaurXP_CheckSum: " + ex.Message);
            sw.Close();
        }




    }


    public void SendTest(string strPatientid, MIFServer sp)
    {
        DataTable dtTestReq;
        string str;
        string PatientName = null;
        string PatientAge = null;
        string PatientSex = null;
        string PatientID = null;
        string PatientDOB = null;
        string PatientTestList = null;
        objDAL = new DAL();

        try
        {
            dtTestReq = new DataTable();
            QueryCalling QC = new QueryCalling();
            dtTestReq = QC.GetPatientInfo(sp.MachineID, strPatientid.Trim(), DAL.DBClient);           
            if (dtTestReq.Rows.Count > 0)
            {
                PatientInfo(dtTestReq, out PatientName, out PatientID, out PatientAge, out PatientSex, out PatientDOB, out PatientTestList);
                str = "H|\\^&|||LIS_ID|||||UIW_LIS||P|1" + ((char)13).ToString();// +((char)3).ToString();
                System.Threading.Thread.Sleep(200);
                if (PatientName.Length > 30)
                {
                    PatientName = PatientName.Substring(0, 30);
                }
                PatientName.Replace(".", "");
                //      P|12|                            A123-45-6789  |||                                Jones^Mary^A||                                   19540601|F                                          |||||||||||||||||
                str += "P|1|" + dtTestReq.Rows[0]["PatientID"].ToString() + "|||" + PatientName.ToString().Trim().Replace(" ", "^") + "||" + dtTestReq.Rows[0]["DOB"].ToString() + "|" + dtTestReq.Rows[0]["Sex"].ToString() + "|||||||||||||||||" + ((char)13).ToString(); 
               
                for (int k = 0; k <= dtTestReq.Rows.Count - 1; k++)
                {
                    PatientTestList = PatientTestList + "^^^" + dtTestReq.Rows[k]["MachineTestID"].ToString() + "\\";
                }

                if (PatientTestList != null)
                {
                    PatientTestList = PatientTestList.Substring(0, PatientTestList.Length - 1);
                }
                //O|1|18653B| |^^^T4\^^^HCG\^^^P1234                 |S||||||||||Serum||||||||||F
                str += "O|1|"+strPatientid+"||" + PatientTestList + "|R||||||||||Serum||||||||||Q" + ((char)13).ToString();// +((char)3).ToString();
                str+= "L|1|F" + ((char)13).ToString();// +((char)3).ToString();
                CheckandSendFrame(str, sp);
                sp.Write(((char)4).ToString());
                eot = 0;
                str = "";
                LI_QPatientID = null;
                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\str.txt");
                sw.WriteLine(DateTime.Now + " : CentaurXP_SaveData: " + str.ToString());
                sw.Close();
            }
            else
            {
                LI_QPatientID = null;
                eot = 0;
                str = "";

            }

        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_Log_MediInterface.log");
            sw.WriteLine(DateTime.Now + " : SendData : " + ex.Message);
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
                frameNumber = 0;

            }
            else
            {
                frameNumber = (frameNumber + 1) % 8;
                str = (frameNumber).ToString() + str + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());

                System.Threading.Thread.Sleep(500);
                frameNumber = 0;

            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    public void PatientInfo(DataTable dtTestReq, out string PatientName, out string PatientNumber, out string PatientAge, out string PatientSex, out string PatientDOB, out string strTestList)
    {

        strTestList = "";
        PatientName = "";
        PatientNumber = "";
        PatientAge = "";
        PatientSex = "";
        PatientDOB = "";
        try
        {
            string[] strAge = new string[] { };

            strTestList = "";
            PatientAge = dtTestReq.Rows[0]["Age"].ToString();
            PatientSex = dtTestReq.Rows[0]["Sex"].ToString().Substring(0, 1).ToUpper();
            PatientNumber = "";// dtTestReq.Rows[0]["MRN"].ToString();
            strTestList = "";

           

            PatientName = dtTestReq.Rows[0]["Name"].ToString().Replace(".", " ");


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

            if (PatientName.Trim().Length > 20)
            {
                PatientName = PatientName.Substring(0, 20);
            }

            strTestList = "";
        }
        catch (Exception ex)
        {
            //throw ex;
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\_Error.txt");
            sw.WriteLine(DateTime.Now.ToString() + ":" + ex.Message);
            sw.Close();
        }
           
    }
    private int Asc(char p)
    {
        return Convert.ToInt32(((int)p).ToString());
    }
}
