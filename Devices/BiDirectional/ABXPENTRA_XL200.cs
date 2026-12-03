using System;
using System.Data;
using System.IO.Ports;
using System.Net;
using System.Configuration;


public class ABXPENTRAXL200
{

    #region "Variable Declaration"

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
    public ABXPENTRAXL200(MIFSerialPort sp)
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

        }
    }
    public void SaveData(string str, MIFSerialPort sp)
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
                            objMachineOutput.LIMO_Units = warray[7].Trim();
                        //For Apollo Clinic.Hyderabad
                            //if (objMachineOutput.LIMT_TestID == "PLT")
                            //{
                            //    objMachineOutput.LIMO_Results = String.Format("{0:0.00}", Convert.ToDecimal(objMachineOutput.LIMO_Results )/100);
                            //}
                            //else if (objMachineOutput.LIMT_TestID == "WBC")
                            //{
                            //    objMachineOutput.LIMO_Results = String.Format("{0:0}", Convert.ToDecimal(objMachineOutput.LIMO_Results) * 1000);
                            //}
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
                            parray = parray[2].Split(new char[]{'^'},StringSplitOptions.RemoveEmptyEntries);
                            LI_QPatientID = parray[0].Replace("*","").Trim();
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

        }

    }
    public void SendTest(string strPatientid, MIFSerialPort sp)
    {
        DataTable dtTestReq;
        string str;
        string PatientName = null;
        string PatientAge = null;
        string PatientSex = null;
        string PatientID = null;
        string PatientDOB = null;
        LI_QPatientID = strPatientid;
        objDAL = new DAL();
        try
        {
            QueryCalling QC = new QueryCalling();
            dtTestReq = QC.GetPatientInfo(sp.MachineID, LI_QPatientID,DAL.DBClient);
            if (dtTestReq.Rows.Count > 0)
            {
                PatientInfo(dtTestReq, out PatientName, out PatientID, out PatientAge, out PatientSex, out PatientDOB);
                
                str = @"1H|\^&|||ABX|||||||P|E1394-97|" + DateTime.Now.ToString("yyyyMMddhhmmss") + ((char)13).ToString() + ((char)3).ToString();

                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(500);

                str = "2P|1||" + strPatientid.Trim() + "||" + PatientName.Trim() + "|||" + PatientSex + ((char)13).ToString() + ((char)3).ToString();

                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(500);

                str = "3O|1|" + strPatientid.Trim() + "||^^^DIF|R||||||A" + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(500);
                str = "4L|1|N" + ((char)13).ToString()+((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(500);

                sp.Write(((char)4).ToString());

                eot = 0;
                str = "";

                eot = 0;
                str = "";
                LI_QPatientID = null;
            }
            else
            {
                str = @"1H|\^&|||ABX|||||||P|E1394-97|" + DateTime.Now.ToString("yyyyMMddhhmmss") + ((char)13).ToString() + ((char)3).ToString();

                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(500);

                str = "2P|1||" + strPatientid.Trim() + "|||||U" + ((char)13).ToString() + ((char)3).ToString();

                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(500);

                str = "3O|1|" + strPatientid.Trim() + "||^^^DIF|R||||||A" + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(500);
                str = "4L|1|N" + ((char)13).ToString()+((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(500);

                sp.Write(((char)4).ToString());

                eot = 0;
                str = "";

                eot = 0;
                str = "";
                LI_QPatientID = null;
            }

            #region"backup of ca1500"

            //LI_DispPatientID = strPatientid;

            //frameNumber = (frameNumber + 1) % 8;
            //Old one --- str = Convert.ToString(frameNumber) + "H|\\^&|||Mediinterface^^^^|||||CA-1500^^INSNO^^^USERINSNO" + ((char)13).ToString() + ((char)3).ToString();
            //str = Convert.ToString(frameNumber) + "H|\\^&|||Mediinterface^^^^|||||CA-1500^^^^^" + ((char)13).ToString() + ((char)3).ToString();

            //// string.Format("{0:yyyyMMddhhmmss}", DateTime.Now) 
            //CheckSum(str);
            //sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());

            //System.Threading.Thread.Sleep(500);

            ////PATIENT RECORD

            //frameNumber = (frameNumber + 1) % 8;
            //str = Convert.ToString(frameNumber) + "P|1||||" + "SELVIN" + ((char)13).ToString() + ((char)3).ToString();
            //CheckSum(str);
            //sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
            //System.Threading.Thread.Sleep(500);






            ////strTestList = "^^^040^^100.00^";
            //strTestList = "^^^040^^^\\^^^050^^^";
            //frameNumber = (frameNumber + 1) % 8;
            //str = Convert.ToString(frameNumber) + "O|1|" + LI_RackAndTubePostion + "^" + strPatientid + "^C||" + strTestList + "|R|" + string.Format("{0:yyyyMMddhhmmss}", DateTime.Now) + "|||||N" + ((char)13).ToString() + ((char)3).ToString();
            //CheckSum(str);
            //sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
            //System.Threading.Thread.Sleep(500);


            //frameNumber = (frameNumber + 1) % 8;
            //str = Convert.ToString(frameNumber) + "L|1|N" + ((char)13).ToString() + ((char)3).ToString();
            //CheckSum(str);
            //sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
            //System.Threading.Thread.Sleep(500);


            //sp.Write(((char)4).ToString());
            //eot = 0;
            //str = "";
            //LI_QPatientID = null;

            #endregion
        }
        catch (Exception ex)
        {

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
    private double GetISI()
    {
        double isi = 0;
        double ctrl = 0;

        try
        {
            isi = Convert.ToDouble(ConfigurationManager.AppSettings["PT-ISI"].ToString());
        }
        catch (Exception ex)
        {

        }
        return isi;
    }
    private double GetCtrl()
    {

        double ctrl = 0;
        try
        {
            ctrl = Convert.ToDouble(ConfigurationManager.AppSettings["PT-CONTROL"].ToString());
        }
        catch (Exception ex)
        {


        }
        return ctrl;
    }


    private string GetPttCtrl()
    {
        double pttctrl = 0;

        try
        {
            pttctrl = Convert.ToDouble(ConfigurationManager.AppSettings["APTT-CONTROL"].ToString());
        }
        catch (Exception ex)
        {

        }
        return Convert.ToString(pttctrl);
    }

    public string GetINR(string result)
    {
        objDAL = new DAL();
        double isi = 0;
        double ctrl = 0;
        string inr = null;
        try
        {

            isi = GetISI();

            ctrl = GetCtrl();


            if ((isi != 0) && (ctrl != 0))
            {
                if (Convert.ToDouble(result) <= Convert.ToDouble(ctrl))
                {
                    result = Convert.ToString(ctrl);
                }
                inr = String.Format("{0:0.00}", System.Math.Pow(System.Math.Round(Convert.ToDouble(result), 1) / ctrl, isi));
            }
        }
        catch (Exception ex)
        {

        }
        return inr;
    }
    public void PatientInfo(DataTable dtTestReq, out string PatientName, out string PatientNumber, out string PatientAge, out string PatientSex, out string PatientDOB)
    {
        PatientName = "";
        PatientNumber = "";
        PatientAge = "";
        PatientSex = "";
        PatientDOB = "";

        try
        {
            string[] strAge = new string[] { };
            //PatientNumber = dtTestReq.Rows[0]["PatientID"].ToString();

            PatientAge = dtTestReq.Rows[0]["Age"].ToString();
            if (PatientAge != null && PatientAge != "")
            {
                strAge = PatientAge.Split(' ');
                PatientAge = strAge[0].Trim();
                int Year = Convert.ToInt32(PatientAge);
                PatientDOB = ((Convert.ToInt32(DateTime.Now.Year)) - Year).ToString();
                PatientDOB = PatientDOB + "" + DateTime.Now.ToString("MM") + "" + DateTime.Now.ToString("dd");
            }
            else
            {
                PatientDOB = DateTime.Now.ToString("yyyyMMdd");
            }
            PatientSex = dtTestReq.Rows[0]["Sex"].ToString();

            PatientName = dtTestReq.Rows[0]["Name"].ToString().Replace(".", " ");
            if (PatientName.Trim().Length > 30)
            {
                PatientName = PatientName.Substring(0, 30);
            }
        }
        catch (Exception excp)
        {

        }
    }
}

