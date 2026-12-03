using System;
using System.Data;
using System.IO.Ports;
using System.Net;

/// <summary>
/// SynchronLX20 Protocol
/// </summary>

public class DXC600
{

    #region "Variable Declaration"
   

    System.IO.StreamWriter SW;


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
    bool boolSendTest = false;
    static bool boolRecordFound = false;
    int intStatus = 0;
    static int CheckAck;
    string strDispPatientid = null;
    static string[] arrSample = new string[] { };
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

    ClsMachineoutput objMachineOutput = new ClsMachineoutput();

    DAL objDAL;
    #endregion

    public DXC600(MIFSerialPort sp)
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

                    case (char)91:
                        strDataReceived = "[";
                        break;
                    case (char)93:
                        strDataReceived = strDataReceived + "]";
                        SaveData(strDataReceived, sp);
                        break;
                    case (char)5:
                        sp.Write(((char)6).ToString());
                        break;
                    case (char)4:
                        if (boolRecordFound == true)
                        {
                            eot = 1;
                            sp.Write(((char)4).ToString() + ((char)1).ToString());
                            LI_InterfaceStatus = 6;
                        }
                        break;
                    case (char)1:
                        LI_CheckAck = 1;
                        sp.Write(((char)6).ToString());
                        strDataReceived = null;
                        break;
                    case (char)10:
                        if (LI_CheckAck == 1)
                        {
                            sp.Write(((char)3).ToString());
                            LI_CheckAck = 0;
                        }
                        else
                        {
                            sp.Write(((char)6).ToString());
                            LI_CheckAck = 1;
                            System.Threading.Thread.Sleep(300);
                        }
                        break;
                    case (char)6:
                        if (eot == 1)
                        {
                            SendTest(sp);
                            eot = 0;
                            boolRecordFound = false;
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

            SW = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_Log.log");
            SW.WriteLine(DateTime.Now + " : QueryManip : " + ex.Message);
            SW.Close();
        }

    }
    public void SaveData(string str, MIFSerialPort sp)
    {

        bool Status = false;
        string[] parray = new string[] { };
        string[] warray = new string[] { };
        string[] sarray = new string[] { };
        string[] tarray = new string[] { };
        string tempStr = null;

        int j;

        try
        {
            //store the sample id recvd from synchron
            if ((str.Substring(4, 3) == "801") && (str.Substring(8, 2) == "06"))
            {
                //Added for Clearing SampleRack/ID"
                string strClear = "";
                //[00,801,03,0000,SAMP1------,SAMP2------,SAMP3------,SAMP4------]6A<CR><LF>
                strClear = strClear + "[ 2,801,03,0000" + str.Substring(10, str.Length - 10);
                CheckSum(strClear);
                strClear = strClear + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString();

                sp.Write(strClear);

                str = str.Replace(']', ' ');
                arrSample = str.Split(',');
                boolRecordFound = true;

            }
            if ((str.Substring(4, 3) == "802") && (str.Substring(8, 2) == "01"))
            {
                objMachineOutput.LIMO_LabID = str.Substring(60, 15);

            }

            //Store Results of each Patient
            if ((str.Substring(4, 3) == "802") && (str.Substring(8, 2) == "03"))
            {

                sarray = str.Split(',');
                objMachineOutput.LIMM_NAME = sp.MachineName;
                objMachineOutput.LIMM_ID = sp.MachineID;
                objMachineOutput.LIMO_LabID = sarray[9].Trim();
                objMachineOutput.LIMT_TestID = sarray[10].Trim();
                objMachineOutput.LIMO_Results = sarray[15].Trim();
                objMachineOutput.LIMO_Alarm = sarray[20].Trim();
                objMachineOutput.LIMO_Direction = "BIDIRECTIONAL";
                objMachineOutput.LIMO_PatientRQC = 0;
                objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                LI_InterfaceStatus = 5;
                LI_DispPatientID = objMachineOutput.LIMO_LabID;

            }

            //For Calculated results storin....
            if ((str.Substring(4, 3) == "802") && (str.Substring(8, 2) == "11"))
            {

                sarray = str.Split(',');
                objMachineOutput.LIMM_NAME = sp.MachineName;
                objMachineOutput.LIMM_ID = sp.MachineID;
                objMachineOutput.LIMO_LabID = sarray[8].Trim();
                objMachineOutput.LIMT_TestID = sarray[10].Trim();
                objMachineOutput.LIMO_Results = sarray[12].Trim();
                objMachineOutput.LIMO_Alarm = ".";
                objMachineOutput.LIMO_Direction = "BIDIRECTIONAL";
                objMachineOutput.LIMO_PatientRQC = 0;
                objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                LI_InterfaceStatus = 5;
                LI_DispPatientID = objMachineOutput.LIMO_LabID;

            }

            //Test Accepted
            if ((str.Substring(4, 3) == "801") && (str.Substring(8, 2) == "02") && (str.Substring(11, 2).Trim() == "0"))
            {
                LI_InterfaceStatus = 7;
                LI_DispPatientID = str.Substring(28, 15);
            }

            //Test Not Accepted
            if ((str.Substring(4, 3) == "801") && (str.Substring(8, 2) == "02") && (str.Substring(11, 2).Trim() != "0"))
            {
                LI_InterfaceStatus = 8;
                LI_DispPatientID = str.Substring(28, 15) + " Error no :" + str.Substring(11, 2);

            }
            //End of Cup
            if ((str.Substring(4, 3) == "802") && (str.Substring(8, 2) == "05"))
            {

            }
            //End of Run
            if ((str.Substring(4, 3) == "803") && (str.Substring(8, 2) == "17"))
            {

            }
        }
        catch (Exception ex)
        {

            SW = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_Log.log");
            SW.WriteLine(DateTime.Now + " : SaveData : " + ex.Message);
            SW.Close();

        }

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
   
        }
    }
    public void SendTest(MIFSerialPort sp)
    {
        DataTable dtTestReq;
        DataTable dtTestCount;
        string str;
        string strTestList = null;
        string PatientName = null;
        string FirstName = null;
        string LastName = null;
        string Age = null;
        string sex = null;
        int NoOfTests = 0;
        objDAL = new DAL();

        string strPatientID = "";

        try
        {


            dtTestReq = new DataTable();
            
            for (int k = 3; k <= 6; k++)
            {
                objDAL = new DAL();
                
                if (arrSample[k].Trim() != "")
                {
           

                    if (dtTestReq.Rows.Count > 0)
                    {

                        if (dtTestReq.Rows[0]["PATIENT_NAME"].ToString().Length > 18)
                        {
                            PatientName = dtTestReq.Rows[0]["PATIENT_NAME"].ToString().Substring(0, 18);
                        }
                        else
                        {
                            PatientName = dtTestReq.Rows[0]["PATIENT_NAME"].ToString();
                        }
                        FirstName = ".";
                        LastName = ".";
                        Age = dtTestReq.Rows[0]["AGE"].ToString();
                        sex = dtTestReq.Rows[0]["SEX"].ToString();
                        if (sex.Length >= 1)
                        {
                            sex = sex.Substring(0, 1).ToUpper();
                        }
                        else
                        {
                            sex = "B";
                        }
                       
                        strTestList = "";
                        NoOfTests = 0;
                        for (int l = 0; l <= dtTestReq.Rows.Count - 1; l++)
                        {
                            string testname = dtTestReq.Rows[l]["LIMT_TESTID"].ToString();
                            if (testname.Length > 4)
                            {
                                testname = testname.Substring(0, 4);
                                testname = testname.PadRight(4, ' ');
                            }
                            else
                            {
                                testname = testname.PadRight(4, ' ');
                            }
                            NoOfTests = NoOfTests + 1;
                            strTestList = strTestList + "," + testname + ",0";
                        }

                        str = "[ 2,801,01,   0, 0,0,RO,SE," + arrSample[k].Trim().PadRight(15, ' ') + ",                    ,            ,                         ,";
                        str = str + PatientName.PadRight(18, ' ') + "," + FirstName.PadRight(15, ' ') + "," + LastName.PadRight(1, ' ') + ",";
                        str = str + "               ,                  ," + string.Format("{0:ddMMyyyy}", DateTime.Now) + "," + string.Format("{0:hhmm}", DateTime.Now);
                        str = str + ",                    ," + Age.PadLeft(3, ' ') + ",5,        ," + sex.PadRight(1, ' ');
                        str = str + ",                                             ,       ,    ,    ,  ,      ,";
                        str = str + NoOfTests.ToString().PadLeft(3, ' ');

                        str = str + strTestList + "]";
                        CheckSum(str);
                        str = str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString();
                        sp.Write(str);

                        //[11,801,01,   0, 0,0,RO,SE,PL-W45/450     ,                    ,            ,                         ,Mr  SANKAR  SINGH ,.              ,.,               ,                  ,01112010,0845,                    , 70,5,        ,M,                                             ,       ,    ,    ,  ,      ,  2,03E ,0,BURA,0]90
                        //[11,801,01,   0, 0,0,RO,SE,12548          ,                    ,            ,                         ,Mr. Anand         ,.              ,.,               ,                  ,01102010,0640,                    , 31,5,        ,M,                                             ,       ,    ,    ,  ,      ,  3,CL  ,0,AMYL,0,ALBU,0]BA
                        //[00,801,01,0401,01,0,RO,TU,RSG0001--------,--------------------,------------,Sample-has-been-hemolyzed,Rosenthel---------,Robert---------,R,PID456789012345,Dr.-H.-Schwartz---,08041998,1134,Humana-Hospital-Brea,-35,5,12041963,M,Chronic-asmatic-activity-27293133353739414345,111.1--,22.2,33.3,03,4.4444,003,01A-,0,01B-,0,02A-,0]<CS><CR><LF>
                        //[11,801,01,   0, 0,0,RO,SE,12552          ,                    ,            ,                         ,Mr. Anand         ,.              ,.,               ,                  ,01102010,0931,                    , 31,5,        ,M,                                             ,       ,    ,    ,  ,      ,  2,08A ,0,03E ,0]9A
                        //[11,801,01,   0, 0,0,RO,SE,PL-M01/2       ,                    ,            ,                         ,Mr  SUDHANGSHU  PA,.01/2          ,.,               ,  `               ,01102010,2231,                    , 62,5,        ,M,                                             ,       ,    ,    ,  ,      , 15,BURA,0,ALPK,0,CHO ,0,D-HD,0,BTGL,0,LDLC,0,03E ,0,07D ,0,ALBU,0,30A ,0,41A ,0,31A ,0,36A ,0,12A ,0,11A ,0]3E



                    }
                }
                else
                {
                    LI_QPatientID = null;
                    eot = 0;
                    str = "";
                }
            }

        }
        catch (Exception ex)
        {
            SW = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\SendTestError_Log.log");
            SW.WriteLine(DateTime.Now + " : " + ex.Message);
            SW.Close();

        }
    }
    private int Asc(char p)
    {


        return Convert.ToInt32(((int)p).ToString());
    }
}
