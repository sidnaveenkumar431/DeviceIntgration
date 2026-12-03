using System;
using System.Collections.Generic;
using System.Text;
using System.IO.Ports;
using System.Net;
using System.IO;
using System.Data;
using System.Configuration;
using System.Threading;
class VARIENTII
{
    #region "Variable Declaration"
    // string strETB = null;
    string MachineID, MachineName;
    System.Windows.Forms.Timer tmrAdvia;
    MIFSerialPort TempSp;
    static DataTable dt_TestRequest;
    static bool TmrCheck;
    public VARIENTII(MIFSerialPort sp)
    {
        if (sp.UploadAutomatic && sp.IsBatchUpload)
        {
            tmrAdvia = new System.Windows.Forms.Timer();
            tmrAdvia.Tick += objTimer_Tick;
            tmrAdvia.Enabled = true;
            tmrAdvia.Interval = sp.Interval;
            TempSp = sp;
            EOT_Chk = true;
            TmrCheck = false;
            Qry = 0;

        }
    }
    private void objTimer_Tick(object sender, EventArgs e)
    {
        try
        {

            if (EOT_Chk & TmrCheck)
            {
                sw = File.AppendText(System.Windows.Forms.Application.StartupPath + "\\VariantII_Timer.txt");
                sw.WriteLine(DateTime.Now.ToString() + " : Timer Started : " );
                sw.Close();
                TmrCheck = false;
                tmrAdvia.Enabled = false;
                Qry = 0;
                //SendEnq(TempSp);
                tmrAdvia.Enabled = true;
            }
        }
        catch (Exception ex)
        {

            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Advia2120_Error.txt");
            sw.WriteLine(DateTime.Now.ToString() + ":ObjTimer_Tick:" + ex.Message);
            sw.Close();
        }
        finally
        {
            tmrAdvia.Enabled = true;
        }
    }
    static string strDataReceived = null;
    static string QPatientID = null;
    static string RPatientID = null;
    int eot = 0;
    char sendChar = '0';
    long CheckSumValue;
    bool boolSendTest = false;
    static bool boolETB = false;
    private string strETB;
    private static string strLI_SaveString;
    public string LI_ETB
    {
        get { return strETB; }
        set { strETB = value; }
    }
    public string LI_RPatientID
    {
        get { return RPatientID; }
        set { RPatientID = value; }
    }

    public static string LI_SaveString
    {
        set
        {
            strLI_SaveString = value;
        }
        get
        {
            return strLI_SaveString;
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

    public string LI_QueryPatientID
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

    public string LI_ResultPatientID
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
    public int LI_Eot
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


    static string strETBstring = null;

    static string strSaveString = null;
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
    System.IO.StreamWriter sw;
    //Newly Added for Handling SendTest-->Prakash
    #region "RecordFrame-Variables"

    static Boolean Enq = false;
    public static Boolean Enq_Rec
    {
        set
        {
            Enq = value;
        }
        get
        {
            return Enq;
        }
    }


    static Boolean Hdr = false;
    public static Boolean H_Rec
    {
        set
        {
            Hdr = value;
        }
        get
        {
            return Hdr;
        }
    }

    static Boolean Pat = false;
    public static Boolean P_Rec
    {
        set
        {
            Pat = value;
        }
        get
        {
            return Pat;
        }
    }

    static Boolean Odr = false;
    public static Boolean O_Rec
    {
        set
        {
            Odr = value;
        }
        get
        {
            return Odr;
        }
    }

    static Boolean Trm = false;
    public static Boolean L_Rec
    {
        set
        {
            Trm = value;
        }
        get
        {
            return Trm;
        }
    }

    static Boolean ETB_Chk = false;
    public static Boolean ETB
    {
        set
        {
            ETB_Chk = value;
        }
        get
        {
            return ETB_Chk;
        }
    }

    static Boolean Neg_Query = false;
    public static Boolean NegQuery
    {
        set
        {
            Neg_Query = value;
        }
        get
        {
            return Neg_Query;
        }
    }

    static int FrmNo;
    public static int FrameNo
    {
        set
        {
            FrmNo = value;
        }
        get
        {
            return FrmNo;
        }
    }

    static Boolean Test_Chk = false;
    public static Boolean TestReq
    {
        set
        {
            Test_Chk = value;
        }
        get
        {
            return Test_Chk;
        }
    }

    static string PName = "";
    public static string Pat_Name
    {
        set
        {
            PName = value;
        }
        get
        {
            return PName;
        }
    }

    static string PSex = "";
    public static string Pat_Sex
    {
        set
        {
            PSex = value;
        }
        get
        {
            return PSex;
        }
    }

    static string PTestCode = "";
    public static string Pat_TestCode
    {
        set
        {
            PTestCode = value;
        }
        get
        {
            return PTestCode;
        }
    }

   
    Boolean EOT = true;
    public Boolean EOT_Chk
    {
        set
        {
            EOT = value;
        }
        get
        {
            return EOT;
        }
    }
    #endregion
    //End by-->Prakash
    StringBuilder sb;
    static string strQueryRecord = null;
    string[] sarray1 = new string[] { };
    static int Qry;
    static string str;
    public void QueryManipulation(string strReceived, MIFSerialPort sp)
    {
        char chrReceive;
        try
        {
            for (int i = 0; i <= strReceived.Length - 1; i++)
            {
                chrReceive = Convert.ToChar(strReceived.Substring(i, 1));
                switch (chrReceive)
                {
                    case (char)2:
                        EOT_Chk = false;
                        boolETB = false;
                        strDataReceived = null;
                        break;
                    case (char)5:

                        sp.Write(((char)6).ToString());
                        EOT_Chk = false;
                        break;
                    case (char)4:
                        EOT_Chk = true;
                        break;
                    case (char)23:
                        EOT_Chk = false;
                        sp.Write(((char)6).ToString());
                        LI_ETBstring = strDataReceived.Substring(1, strDataReceived.Length - 1);
                        LI_SaveString = LI_SaveString + LI_ETBstring;
                        LI_ETBstring = null;
                        strDataReceived = null;
                        break;
                    case (char)3:
                        EOT_Chk = false;
                        LI_ETBstring = strDataReceived.Substring(1, strDataReceived.Length - 1);
                        LI_SaveString = LI_SaveString + LI_ETBstring;
                        SaveData(LI_SaveString, sp);
                        sp.Write(((char)6).ToString());
                        strDataReceived = null;
                        LI_SaveString = null;
                        LI_ETBstring = null;
                        break;
                    case (char)6:
                        if (false)
                        {
                            switch (Qry)
                            {
                                case 1: // Header Record
                                    FrameNo = 0;
                                    FrameNo = (FrameNo + 1) % 8;
                                    str = Convert.ToString(FrameNo) + "H|\\^&||||||||||P||" + DateTime.Now.ToString("yyyyMMddhhmmss") + ((char)13).ToString() + ((char)3).ToString();
                                    CheckSum(str);
                                    sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                                    Qry++;
                                    break;
                                case 2: // Patient Record
                                    string PatientName = null;
                                    string sex = null;
                                    LI_QPatientID = dt_TestRequest.Rows[i]["barcode"].ToString();
                                    PatientName = dt_TestRequest.Rows[i]["patient"].ToString();
                                    if (PatientName.Trim().Length > 20)
                                    {
                                        PatientName = PatientName.Substring(0, 20);
                                    }
                                    sex = "M";
                                    FrameNo = (FrameNo + 1) % 8;
                                    str = Convert.ToString(FrameNo) + "P|1|" + LI_QPatientID.ToString().Trim() + "|||" + PatientName + "||" + sex + "|||||" + ((char)13).ToString() + ((char)3).ToString();
                                    CheckSum(str);
                                    sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                                    Qry++;
                                    break;
                                case 3: // Order Record
                                    FrameNo = (FrameNo + 1) % 8;
                                    str = Convert.ToString(FrameNo) + "O|1|" + LI_QPatientID.ToString().Trim() + "||^^^1||||||||||||||||||||1" + ((char)13).ToString() + ((char)3).ToString();
                                    CheckSum(str);
                                    sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                                    Qry++;
                                    break;
                                case 4: // Terminate Record
                                    FrameNo = (FrameNo + 1) % 8;
                                    str = Convert.ToString(FrameNo) + "L|1|N" + ((char)13).ToString() + ((char)3).ToString();
                                    CheckSum(str);
                                    sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                                    Qry++;
                                    break;
                                case 5:
                                    sp.Write(((char)4).ToString());
                                    DAL ObjDAL;
                                    try
                                    {
                                        ObjDAL = new DAL();
                                        ObjDAL.ExecuteNonQuery("Insert into li_batchupload(LIMM_ID,BARCODEID) VALUES ('" + sp.MachineID + "','" + LI_QPatientID + "')");
                                    }
                                    catch (Exception excp)
                                    {

                                    }
                                    finally
                                    {
                                        ObjDAL = null;
                                    }
                                    Qry = 0;
                                    break;
                            }
                        }
                        break;
                    default:
                        EOT_Chk = false;
                        LI_DataReceived = LI_DataReceived + chrReceive;
                        break;
                }
            }

        }
        catch (Exception ex)
        {
            sw = File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_VariantII.txt");
            sw.WriteLine(DateTime.Now.ToString() + " Q_Manip: " + ex.Message);
            sw.Close();
        }

    }

    public void SaveData(string strSTFReceivedText, MIFSerialPort sp)
    {
        string[] parray = new string[] { };

        string[] warray = null;
        string[] sarray = null;
        string[] darr = null;
        string[] testalarm;
        string[] psplit = null;
        string[] ptestname = null;
        string[] rarray = null;
        string[] pid = null;
        string PatientID = null;
        string testflag = null;
        string TestName;
        string testresult = null;
        //string[] psplit = null;

        string testname1 = null;
        try
        {
            sarray = strSTFReceivedText.Split((char)13);

            for (int i = 0; i <= sarray.Length - 1; i++)
            {

                if (sarray[i].Length > 1)
                {

                    switch (sarray[i].Substring(0, 1))
                    {
                        case "H":
                            LI_InterfaceStatus = 1;

                            break;
                        case "O":
                            LI_InterfaceStatus = 3;
                            warray = sarray[i].Split('|');
                            RPatientID = warray[2].ToString();
                            LI_DispPatientID = RPatientID.Split('^')[0].ToString();
                            break;
                        case "L":
                            // LI_InterfaceStatus = 6;
                            break;
                        case "R":
                            LI_InterfaceStatus = 5;

                            objMachineOutput.LIMM_ID = sp.MachineID;
                            objMachineOutput.LIMM_NAME = sp.MachineName;
                            objMachineOutput.LIMO_Alarm = "";
                            objMachineOutput.LIMO_Direction = "UNIDIRECTIONAL";

                            rarray = sarray[i].Split('|');

                            if (rarray[2].Split('^').Length > 4)
                            {
                                ptestname = rarray[2].Split('^');
                                TestName = ptestname[3];
                                testname1 = ptestname[4];

                                psplit = RPatientID.Split('^');
                                RPatientID = psplit[0];
                                testresult = rarray[3];

                                objMachineOutput.LIMO_LabID = RPatientID;
                                objMachineOutput.LIMO_Results = testresult;

                                if (RPatientID != "")
                                {
                                    if (TestName.ToUpper().ToString() == "A1C" && testname1.ToUpper().ToString() == "AREA")
                                    {
                                        objMachineOutput.LIMT_TestID = "HbA1c";
                                        objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                    }
                                    if (TestName.ToUpper().ToString() == "P2" && testname1.ToUpper().ToString() == "AREA")
                                    {
                                        objMachineOutput.LIMT_TestID = "P2";
                                        objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                    }
                                    if (TestName.ToUpper().ToString() == "A2" && testname1.ToUpper().ToString() == "AREA")
                                    {
                                        objMachineOutput.LIMT_TestID = "A2";
                                        objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                    }
                                    if (TestName.ToUpper().ToString() == "F" && testname1.ToUpper().ToString() == "AREA")
                                    {
                                        objMachineOutput.LIMT_TestID = "F";
                                        objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                    }
                                    if (TestName.ToUpper().ToString() == "F" && testname1.ToUpper().ToString() == "TIME")
                                    {
                                        objMachineOutput.LIMT_TestID = "Ftme";
                                        objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                    }
                                    if (TestName.ToUpper().ToString() == "S-WINDOW" && testname1.ToUpper().ToString() == "AREA")
                                    {
                                        objMachineOutput.LIMT_TestID = "S-WINDOW";
                                        objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                    }
                                    if (TestName.ToUpper().ToString() == "D-WINDOW" && testname1.ToUpper().ToString() == "AREA")
                                    {
                                        objMachineOutput.LIMT_TestID = "D-WINDOW";
                                        objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                    }
                                    sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;
                                }
                            }
                            break;
                        case "Q":
                            //LI_InterfaceStatus = 4;
                            //parray = strSTFReceivedText.Split('|');
                            //sarray1 = parray[2].Split('^');
                            //LI_QPatientID = sarray1[1];
                            //strQueryRecord = strSTFReceivedText.Substring(0, strSTFReceivedText.Length - 1) + "X";
                            break;
                        default:
                            break;
                    }
                }

            }

        }
        catch (Exception ex)
        {
            sw = File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_VariantII.txt");
            sw.WriteLine(DateTime.Now.ToString() + " : SaveData: " + ex.Message);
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

            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_VariantII.Log");
            sw.WriteLine("Dt:" + DateTime.Now.ToString() + "CheckSum_Variant :" + ex.Message);
            sw.Close();
        }
    }

    private int Asc(char p)
    {
        return Convert.ToInt32(((int)p).ToString());
    }

    public void SendEnq(MIFSerialPort sp)
    {

        QueryCalling QC;
        dt_TestRequest = new DataTable();
        DAL ObjDAL = new DAL();
        try
        {
            QC = new QueryCalling();
            dt_TestRequest = QC.GetBarCodeInfo(sp.MachineID);
            if (dt_TestRequest.Rows.Count > 0)
            {
                sp.Write(((char)5).ToString());
                Qry = 1;
            }

        }
        catch (Exception excp)
        { }
    }
    public void SendInfo(MIFSerialPort sp)
    {
        QueryCalling QC;
        dt_TestRequest = new DataTable();
        DAL ObjDAL = new DAL();
        try
        {

            QC = new QueryCalling();

            dt_TestRequest = QC.GetBarCodeInfo(sp.MachineID);

            string PatientName = null;
            string sex = null;
            string strRec = "";

            if (dt_TestRequest.Rows.Count > 0)
            {
                for (int i = 0; i < dt_TestRequest.Rows.Count; i++)
                {
                    FrameNo = 0;
                    LI_QPatientID = dt_TestRequest.Rows[i]["barcode"].ToString();
                    PatientName = dt_TestRequest.Rows[i]["patient"].ToString();
                    if (PatientName.Trim().Length > 20)
                    {
                        PatientName = PatientName.Substring(0, 20);
                    }
                    sex = "M";
                    sp.Write(((char)5).ToString());
                    Thread.Sleep(1000);
                    FrameNo = (FrameNo + 1) % 8;
                    strRec = Convert.ToString(FrameNo) + "H|\\^&||||||||||P||" + DateTime.Now.ToString("yyyyMMddhhmmss") + ((char)13).ToString() + ((char)3).ToString();
                    CheckSum(strRec);
                    sp.Write(((char)2).ToString() + strRec + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                    Thread.Sleep(1000);
                    FrameNo = (FrameNo + 1) % 8;
                    strRec = Convert.ToString(FrameNo) + "P|1|" + LI_QPatientID.ToString().Trim() + "|||" + PatientName + "||" + sex + "|||||" + ((char)13).ToString() + ((char)3).ToString();
                    CheckSum(strRec);
                    sp.Write(((char)2).ToString() + strRec + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                    Thread.Sleep(1000);
                    FrameNo = (FrameNo + 1) % 8;
                    strRec = Convert.ToString(FrameNo) + "O|1|" + LI_QPatientID.ToString().Trim() + "||^^^1||||||||||||||||||||1" + ((char)13).ToString() + ((char)3).ToString();
                    CheckSum(strRec);
                    sp.Write(((char)2).ToString() + strRec + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                    Thread.Sleep(1000);
                    FrameNo = (FrameNo + 1) % 8;
                    strRec = Convert.ToString(FrameNo) + "L|1|N" + ((char)13).ToString() + ((char)3).ToString();
                    CheckSum(strRec);
                    sp.Write(((char)2).ToString() + strRec + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                    Thread.Sleep(1000);
                    sp.Write(((char)4).ToString());
                    ObjDAL.ExecuteNonQuery("Insert into li_batchupload(LIMM_ID,BARCODEID) VALUES ('" + sp.MachineID + "','" + LI_QPatientID + "')");

                    sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\SendInfo.txt");
                    sw.WriteLine(DateTime.Now.ToString() + ":SendTest_Turbo:" + LI_QPatientID);
                    sw.Close();
                    Thread.Sleep(1000);
                }
            }
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_SendTest.txt");
            sw.WriteLine(DateTime.Now.ToString() + ":SendTest_Turbo:" + ex.Message);
            sw.Close();
        }
    }
}
