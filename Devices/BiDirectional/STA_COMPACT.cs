using System;
using System.Data;
using System.IO.Ports;
using System.Net;
using System.IO;


public class STACOMPACT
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
    bool boolSendTest = false;
    int intStatus = 0;
    string strDispPatientid = null;
    static string[] PatIDArray = null;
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
    StreamWriter sw;
    int frameNumber = 0;
    bool Qstart = false;
    DataTable dtTestReq;
    #endregion
    public STACOMPACT(MIFSerialPort SP)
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
                            Qstart = true;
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
                        if (eot !=0 && LI_QPatientID != null)
                        {
                            string str = "";

                            switch (eot)
                            {
                                case 1:

                                    frameNumber = 0;

                                    QueryCalling QC = new QueryCalling();
                                    dtTestReq = QC.GetPatientInfo(sp.MachineID, LI_QPatientID, DAL.DBClient);

                                    if (dtTestReq.Rows.Count > 0)
                                    {
                                        frameNumber = (frameNumber + 1) % 8;
                                        str = Convert.ToString(frameNumber) + "H|\\^&|||99^2.00|||||||P|1.00|" + string.Format("{0:yyyyMMddhhmmss}", DateTime.Now) + ((char)13).ToString() + ((char)3).ToString();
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
                                    str = Convert.ToString(frameNumber) + "P|1|||" + LI_QPatientID.Trim() + ((char)13).ToString() + ((char)3).ToString();
                                    CheckSum(str);
                                    sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
    
                                    eot++;

                                    break;
                                case 3:
                                    string strTestList = "";

                                    for (int k = 0; k <= dtTestReq.Rows.Count - 1; k++)
                                    {

                                        strTestList = strTestList + "^^^" + dtTestReq.Rows[k]["MachineTestID"].ToString() + "\\";
                                    }

                                    if (strTestList != null)
                                    {
                                        strTestList = strTestList.Substring(0, strTestList.Length - 1);
                                    }

                                    frameNumber = (frameNumber + 1) % 8;
                                    str = Convert.ToString(frameNumber) + "O|1|" + LI_QPatientID+ "||" + strTestList + "|R" + ((char)13).ToString() + ((char)3).ToString();
                                    CheckSum(str);
                                    sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                                    sp.DisplayString = "Order Send for " + LI_QPatientID + " : " + strTestList;
                                    eot++;
                                    break;
                                
                                case 4:

                                    frameNumber = (frameNumber + 1) % 8;
                                    str = Convert.ToString(frameNumber) + "L|1|N" + ((char)13).ToString() + ((char)3).ToString();
                                    CheckSum(str);
                                    sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                
                                    eot++;
                                    break;
                                case 5:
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
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "StaCompact_Error.txt");
            sw.WriteLine(DateTime.Now.ToString() + ":QueryManip:" + ex.Message);
            sw.Close();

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
                            objMachineOutput.LIMT_TestID = warray[2].ToString().Replace('^', ' ').Trim();
                            objMachineOutput.LIMO_Results = warray[3].ToString().Trim();
                            objMachineOutput.LIMO_Alarm = warray[6].ToString();
                            objMachineOutput.LIMM_ID = sp.MachineID;
                            objMachineOutput.LIMO_CreatedDttm = String.Format("{0:MM/dd/yyyy HH:mm:ss}", DateTime.Now);
                            objMachineOutput.LIMO_Direction = "BIDIRECTIONAL";
                            if (objMachineOutput.LIMT_TestID == "50")
                            {
                                // TT- Control ID =98;
                                double TTControl = Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings["TT-CONTROL"].ToString());
                                double Result = Convert.ToDouble(objMachineOutput.LIMO_Results);
                                if (TTControl < Result)
                                {
                                    objMachineOutput.LIMO_Results = Convert.ToInt32(Result).ToString();
                                    objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                }
                                else
                                {
                                    objMachineOutput.LIMO_Results = Convert.ToInt32(TTControl).ToString();
                                    objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                }
                                objMachineOutput.LIMO_Results = Convert.ToInt32(TTControl).ToString();
                                objMachineOutput.LIMT_TestID = "98";
                                objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                            }
                            else
                            {
                                objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                            }
                            sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;

                            #region

                            //double ptval;
                            //if (objMachineOutput.LIMT_TestID == "1")
                            //{
                            //    if (objMachineOutput.LIMO_LabID.Contains("-"))
                            //    {
                                
                            //        //objMachineOutput.LIMO_Results = Convert.ToDouble(objMachineOutput.LIMO_Results);
                            //        objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                            //    }
                            //}
                            //else if (objMachineOutput.LIMT_TestID == "50")
                            //{
                            //    if (objMachineOutput.LIMO_LabID.Contains("-"))
                            //    {
                            //        ptval = Math.Round(Convert.ToDouble(objMachineOutput.LIMO_Results), 0);
                            //        objMachineOutput.LIMO_Results = Convert.ToString(Math.Round(Convert.ToDouble(objMachineOutput.LIMO_Results), 0)) + " secs";
                            //        objMachineOutput.MachineOutputManipulation("INSERT_IP");
                            //    }
                            //    else
                            //    {
                            //        objMachineOutput.MachineOutputManipulation("INSERT_OP");
                            //    }
                            //}
                            //else if (objMachineOutput.LIMT_TestID == "52")
                            //{
                            //    if (objMachineOutput.LIMO_LabID.Contains("-"))
                            //    {
                            //        objMachineOutput.LIMO_Results = GetCtrl(objMachineOutput.LIMT_TestID.ToString()) + " Secs";
                            //        objMachineOutput.MachineOutputManipulation("INSERT_IP");
                            //    }
                            //    else
                            //    {
                            //        objMachineOutput.LIMO_Results = GetCtrl(objMachineOutput.LIMT_TestID.ToString());
                            //        objMachineOutput.MachineOutputManipulation("INSERT_OP");
                            //    }
                            //}
                            //else if (objMachineOutput.LIMT_TestID == "59" || objMachineOutput.LIMT_TestID == "71")
                            //{
                            //    if (objMachineOutput.LIMO_LabID.Contains("-"))
                            //    {
                            //        objMachineOutput.MachineOutputManipulation("INSERT_IP");
                            //    }
                            //    else
                            //    {
                            //        objMachineOutput.MachineOutputManipulation("INSERT_OP");
                            //    }
                            //    //To Insert ISI Value....
                            //    objMachineOutput.LIMT_TestID = "60";
                            //    objMachineOutput.LIMO_Results = GetISI();
                            //    if (objMachineOutput.LIMO_LabID.Contains("-"))
                            //    {
                            //        objMachineOutput.MachineOutputManipulation("INSERT_IP");
                            //    }
                            //    else
                            //    {
                            //        objMachineOutput.MachineOutputManipulation("INSERT_OP");
                            //    }
                            //}
                            //else if (objMachineOutput.LIMT_TestID == "56" || objMachineOutput.LIMT_TestID == "68")
                            //{
                            //    if (objMachineOutput.LIMO_LabID.Contains("-"))
                            //    {
                            //        objMachineOutput.MachineOutputManipulation("INSERT_IP");
                            //    }
                            //    else
                            //    {
                            //        objMachineOutput.MachineOutputManipulation("INSERT_OP");
                            //    }
                            //    objMachineOutput.LIMT_TestID = "58";
                            //    objMachineOutput.LIMO_Results = GetINR(objMachineOutput.LIMO_Results);

                            //    if (objMachineOutput.LIMO_LabID.Contains("-"))
                            //    {
                            //        objMachineOutput.MachineOutputManipulation("INSERT_IP");
                            //    }
                            //    else
                            //    {
                            //        objMachineOutput.MachineOutputManipulation("INSERT_OP");
                            //    }
                            //}
                            //else if (objMachineOutput.LIMT_TestID == "8")
                            //{
                            //    if (objMachineOutput.LIMO_LabID.Contains("-"))
                            //    {
                            //        objMachineOutput.LIMO_Results = objMachineOutput.LIMO_Results + " mg%";
                            //        objMachineOutput.MachineOutputManipulation("INSERT_IP");
                            //    }
                            //    else
                            //    {
                            //        objMachineOutput.MachineOutputManipulation("INSERT_OP");
                            //    }
                            //}
                            //else if (objMachineOutput.LIMT_TestID == "37")
                            //{

                            //    if (objMachineOutput.LIMO_LabID.Contains("-"))
                            //    {
                            //        objMachineOutput.LIMO_Results = objMachineOutput.LIMO_Results + " µg/ml";
                            //        objMachineOutput.MachineOutputManipulation("INSERT_IP");
                            //    }
                            //    else
                            //    {
                            //        objMachineOutput.MachineOutputManipulation("INSERT_OP");
                            //    }
                            //}
                            //else
                            //{
                            //    if (objMachineOutput.LIMO_LabID.Contains("-"))
                            //    {
                            //        objMachineOutput.MachineOutputManipulation("INSERT_IP");
                            //    }
                            //    else
                            //    {
                            //        objMachineOutput.MachineOutputManipulation("INSERT_OP");
                            //    }
                            //}
                            #endregion
                            break;
                        case "O":
                            LI_InterfaceStatus = 3;
                            parray = sarray[j].Split('|');

                            objMachineOutput.LIMO_LabID = parray[2].ToString();
                            LI_DispPatientID = objMachineOutput.LIMO_LabID;

                            break;
                        case "Q":
                            LI_InterfaceStatus = 4;
                            parray = str.Split('|');
                            LI_QPatientID = parray[2].Replace("^", "");
                            LI_QPatientID = LI_QPatientID.Substring(0, LI_QPatientID.Length - 1);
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
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "StaCompact_Error.txt");
            sw.WriteLine(DateTime.Now.ToString() + ":SaveData:" + ex.Message);
            sw.Close();
        }

    }
    public void SendTest(string strPatientid, MIFSerialPort sp)
    {
        DataTable dtTestReq;
        string str;
        string strTestList = null;
        string PatientName = null;
        string sex = null;
        int frameNumber = 0;
        objDAL = new DAL();
        try
        {

            QueryCalling QC = new QueryCalling();
            dtTestReq = QC.GetPatientInfo(sp.MachineID, strPatientid, DAL.DBClient);


            if (dtTestReq.Rows.Count > 0)
            {

                //HEADER RECORD
                LI_InterfaceStatus = 4;
                LI_DispPatientID = strPatientid;

                frameNumber = (frameNumber + 1) % 8;
                str = Convert.ToString(frameNumber) + "H|\\^&|||99^2.00|||||||P|1.00|" + string.Format("{0:yyyyMMddhhmmss}", DateTime.Now) + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(500);

                //PATIENT RECORD

                frameNumber = (frameNumber + 1) % 8;
                str = Convert.ToString(frameNumber) + "P|1|||" + strPatientid.Trim() + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(1000);

                for (int k = 0; k <= dtTestReq.Rows.Count - 1; k++)
                {

                    strTestList = strTestList + "^^^" + dtTestReq.Rows[k]["MachineTestID"].ToString() + "\\";
                }

                if (strTestList != null)
                {
                    strTestList = strTestList.Substring(0, strTestList.Length - 1);
                }

                frameNumber = (frameNumber + 1) % 8;
                str = Convert.ToString(frameNumber) + "O|1|" + strPatientid + "||" + strTestList + "|R" + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(1000);

                sp.DisplayString = "Order Send for " + LI_QPatientID + " : " + strTestList;

                frameNumber = (frameNumber + 1) % 8;
                str = Convert.ToString(frameNumber) + "L|1|N" + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(1000);


                sp.Write(((char)4).ToString());
                eot = 0;
                str = "";
                LI_QPatientID = null;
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
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "StaCompact_Error.txt");
            sw.WriteLine(DateTime.Now.ToString() + ":SendTest:" + ex.Message);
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


        }
    }

    private int Asc(char p)
    {
        return Convert.ToInt32(((int)p).ToString());
    }


    private string GetISI()
    {
        double isi = 0;
        double ctrl = 0;

        try
        {
            objDAL = new DAL();

            DataTable dt = new DataTable();
            dt = objDAL.getDataTable("select * from LI_Coagulation", Convert.ToInt32(DAL.DBVal.Oracle));

            for (int h = 0; h <= dt.Rows.Count - 1; h++)
            {
                if (dt.Rows[h]["LIC_TestName"].ToString() == "ISI")
                {
                    isi = Convert.ToDouble(dt.Rows[h]["LIC_Value"].ToString());
                }
            }



        }
        catch (Exception ex)
        {

        
        }
        return Convert.ToString(isi);
    }

    private string GetCtrl(string strMachineTestID)
    {
        objDAL = new DAL();
        double ctrl = 0;
        try
        {
            DataTable dt = new DataTable();
            dt = objDAL.getDataTable("select * from LI_Coagulation where Lic_MachineTestID='" + strMachineTestID + "'", Convert.ToInt32(DAL.DBVal.Oracle));

            if (dt.Rows.Count > 0)
            {
                ctrl = Convert.ToDouble(dt.Rows[0]["LIC_Value"].ToString());
            }


        }
        catch (Exception ex)
        {

        }
        return Convert.ToString(ctrl);
    }
    private string GetCtrl()
    {
        objDAL = new DAL();
        double ctrl = 0;
        try
        {
            DataTable dt = new DataTable();
            dt = objDAL.getDataTable("select * from LI_Coagulation", Convert.ToInt32(DAL.DBVal.Oracle));
            for (int h = 0; h <= dt.Rows.Count - 1; h++)
            {
                if (dt.Rows[h]["LIC_TestName"].ToString() == "CTRL")
                {
                    ctrl = Convert.ToDouble(dt.Rows[h]["LIC_Value"].ToString());
                }
                else if (dt.Rows[h]["LIC_TestName"].ToString() == "TTCTRL")
                {
                    ctrl = Convert.ToDouble(dt.Rows[h]["LIC_Value"].ToString());
                }



            }

        }
        catch (Exception ex)
        {

        }
        return Convert.ToString(ctrl);
    }

    private string GetINR(string result)
    {
        double isi = 0;
        double ctrl = 0;
        string inr = null;
        try
        {

            DataTable dt = new DataTable();
            objDAL = new DAL();
            dt = objDAL.getDataTable("select * from LI_Coagulation", Convert.ToInt32(DAL.DBVal.Sqlserver));

            for (int h = 0; h <= dt.Rows.Count - 1; h++)
            {
                if (dt.Rows[h]["LIC_TestName"].ToString() == "ISI")
                {
                    isi = Convert.ToDouble(dt.Rows[h]["LIC_Value"].ToString());
                }
                else if (dt.Rows[h]["LIC_TestName"].ToString() == "CTRL")
                {
                    ctrl = Convert.ToDouble(dt.Rows[h]["LIC_Value"].ToString());
                }


            }

            if ((isi != 0) && (ctrl != 0))
            {

                inr = String.Format("{0:0.00}", System.Math.Pow(System.Math.Round(Convert.ToDouble(result), 0) / ctrl, isi));

            }

        }
        catch (Exception ex)
        {

        }
        return inr;
    }

}





//using System;
//using System.Data;
//using System.IO.Ports;
//using System.Net;


//public class clsStaCompact
//{

//    #region "Variable Declaration"
//    clsMachineLog objMachineLog;
//    static string strDataReceived = null;
//    static string strETBstring = null;
//    static string QPatientID = null;
//    static string RPatientID = null;
//    static string strSaveString = null;
//    static int eot = 0;
//    char sendChar = '0';
//    long CheckSumValue;
//    bool boolSendTest = false;
//    int intStatus = 0;
//    string strDispPatientid = null;
//    static string[] PatIDArray = null;
//    public static string LI_QPatientID
//    {
//        set
//        {
//            QPatientID = value;
//        }
//        get
//        {
//            return QPatientID;
//        }
//    }
//    public int LI_InterfaceStatus
//    {
//        set
//        {
//            intStatus = value;
//        }
//        get
//        {
//            return intStatus;
//        }
//    }
//    public string LI_DispPatientID
//    {
//        set
//        {
//            strDispPatientid = value;
//        }
//        get
//        {
//            return strDispPatientid;
//        }
//    }
//    public static string LI_DataReceived
//    {
//        set
//        {
//            strDataReceived = value;
//        }
//        get
//        {
//            return strDataReceived;
//        }
//    }
//    public static string LI_ETBstring
//    {
//        set
//        {
//            strETBstring = value;
//        }
//        get
//        {
//            return strETBstring;
//        }
//    }
//    public long LI_CheckSumValue
//    {
//        set
//        {
//            CheckSumValue = value;
//        }
//        get
//        {
//            return CheckSumValue;
//        }
//    }
//    public static string LI_SaveString
//    {
//        set
//        {
//            strSaveString = value;
//        }
//        get
//        {
//            return strSaveString;
//        }
//    }
//    public static string LI_strDataReceived
//    {
//        set
//        {
//            strDataReceived = value;
//        }
//        get
//        {
//            return strDataReceived;
//        }
//    }

//    public static string LI_ResultPatientID
//    {
//        set
//        {
//            RPatientID = value;
//        }
//        get
//        {
//            return RPatientID;
//        }
//    }
//    public static int LI_Eot
//    {
//        set
//        {
//            eot = value;
//        }
//        get
//        {
//            return eot;
//        }
//    }

//    public char LI_SendChar
//    {
//        set
//        {
//            sendChar = value;
//        }
//        get
//        {
//            return sendChar;
//        }
//    }
//    string MachineID;
//    ClsMachineoutput objMachineOutput = new ClsMachineoutput();
//    DAL objDAL;
//    #endregion
//    public clsStaCompact(string mid)
//    {
//        MachineID = mid;
//    }
//    public void QueryManipulation(string strReceived, SerialPort sp)
//    {
//        try
//        {
//            char chrReceive;

//            for (int i = 0; i <= strReceived.Length - 1; i++)
//            {
//                chrReceive = Convert.ToChar(strReceived.Substring(i, 1));
//                switch (chrReceive)
//                {

//                    case (char)2:
//                        strDataReceived = null;
//                        break;
//                    case (char)5:
//                        sp.Write(((char)6).ToString());

//                        break;
//                    case (char)4:
//                        if (LI_QPatientID != null)
//                        {
//                            eot = 1;
//                            sp.Write(((char)5).ToString());

//                        }
//                        break;

//                    case (char)23:
//                        sp.Write(((char)6).ToString());
//                        LI_ETBstring = strDataReceived.Substring(1, strDataReceived.Length - 1);
//                        LI_SaveString = LI_SaveString + LI_ETBstring;
//                        LI_ETBstring = null;
//                        strDataReceived = null;
//                        break;

//                    case (char)3:

//                        sp.Write(((char)6).ToString());
//                        LI_ETBstring = strDataReceived.Substring(1, strDataReceived.Length - 1);
//                        LI_SaveString = LI_SaveString + LI_ETBstring;
//                        SaveData(LI_SaveString);
//                        strDataReceived = null;
//                        LI_SaveString = null;

//                        break;
//                    case (char)6:
//                        if (eot == 1 && LI_QPatientID != null)
//                        {
//                            SendTest(LI_QPatientID, sp);
//                        }

//                        break;
//                    default:
//                        strDataReceived = strDataReceived + chrReceive;
//                        break;
//                }
//            }

//        }
//        catch (Exception ex)
//        {
//            objMachineLog = new clsMachineLog();
//            objMachineLog.LIL_MACHINEID = Convert.ToInt32(MachineID);
//            objMachineLog.LIL_MODULE = "Query_Manipulation()";
//            objMachineLog.LIL_DESCRIPTION = ex.Message;
//            objMachineLog.LIL_SYSTEM = Dns.GetHostName();
//            objMachineLog.MachineLogManipulation("INSERT_OP");
//        }

//    }
//    public void SaveData(string str)
//    {

//        bool Status = false;
//        string[] parray = new string[] { };
//        string[] warray = new string[] { };
//        string[] sarray = new string[] { };
//        string[] tarray = new string[] { };

//        double ptval = 0.0;
//        double pttval = 0.0;
//        double pttctrl = 0.0;
//        double ptctrl = 0.0;
//        try
//        {

//            sarray = str.Split((char)13);

//            for (int j = 0; j <= sarray.Length - 1; j++)
//            {
//                if (sarray[j].Length > 1)
//                {
//                    string recChr = sarray[j].Substring(0, 1);
//                    switch (recChr)
//                    {
//                        case "H":
//                            LI_InterfaceStatus = 1;
//                            break;
//                        case "R":
//                            LI_InterfaceStatus = 5;

//                            warray = sarray[j].Split('|');

//                            objMachineOutput.LIMM_NAME = "Stacompact";
//                            objMachineOutput.LIMT_TestID = warray[2].ToString().Replace('^', ' ').Trim();
//                            objMachineOutput.LIMO_Results = warray[3].ToString().Trim();
//                            objMachineOutput.LIMO_Alarm = warray[6].ToString();
//                            objMachineOutput.LIMM_ID = Convert.ToInt32(MachineID);
//                            objMachineOutput.LIMO_CreatedDttm = String.Format("{0:MM/dd/yyyy HH:mm:ss}", DateTime.Now);
//                            objMachineOutput.LIMO_Direction = "BIDIRECTIONAL";
//                            //double ptval;
//                            if (objMachineOutput.LIMT_TestID == "1")
//                            {
//                                if (objMachineOutput.LIMO_LabID.Contains("-"))
//                                {
//                                    ptval = Math.Round(Convert.ToDouble(objMachineOutput.LIMO_Results), 0);
//                                    objMachineOutput.LIMO_Results = Convert.ToString(Math.Round(Convert.ToDouble(objMachineOutput.LIMO_Results), 0)) + " secs";
//                                    objMachineOutput.MachineOutputManipulation("INSERT_IP");
//                                }
//                                else
//                                {
//                                    //objMachineOutput.LIMO_Results = Convert.ToDouble(objMachineOutput.LIMO_Results);
//                                    objMachineOutput.MachineOutputManipulation("INSERT_OP");
//                                }
//                            }
//                            else if (objMachineOutput.LIMT_TestID == "50")
//                            {
//                                if (objMachineOutput.LIMO_LabID.Contains("-"))
//                                {
//                                    ptval = Math.Round(Convert.ToDouble(objMachineOutput.LIMO_Results), 0);
//                                    objMachineOutput.LIMO_Results = Convert.ToString(Math.Round(Convert.ToDouble(objMachineOutput.LIMO_Results), 0)) + " secs";
//                                    objMachineOutput.MachineOutputManipulation("INSERT_IP");
//                                }
//                                else
//                                {
//                                    objMachineOutput.MachineOutputManipulation("INSERT_OP");
//                                }
//                            }
//                            else if (objMachineOutput.LIMT_TestID == "52")
//                            {
//                                if (objMachineOutput.LIMO_LabID.Contains("-"))
//                                {
//                                    objMachineOutput.LIMO_Results = GetCtrl(objMachineOutput.LIMT_TestID.ToString()) + " Secs";
//                                    objMachineOutput.MachineOutputManipulation("INSERT_IP");
//                                }
//                                else
//                                {
//                                    objMachineOutput.LIMO_Results = GetCtrl(objMachineOutput.LIMT_TestID.ToString());
//                                    objMachineOutput.MachineOutputManipulation("INSERT_OP");
//                                }
//                            }
//                            else if (objMachineOutput.LIMT_TestID == "59" )
//                            {
//                                if (objMachineOutput.LIMO_LabID.Contains("-"))
//                                {
//                                    objMachineOutput.MachineOutputManipulation("INSERT_IP");
//                                }
//                                else
//                                {
//                                    objMachineOutput.MachineOutputManipulation("INSERT_OP");
//                                }
//                                //To Insert ISI Value....
//                                objMachineOutput.LIMT_TestID = "60";
//                                objMachineOutput.LIMO_Results = GetISI();
//                                if (objMachineOutput.LIMO_LabID.Contains("-"))
//                                {
//                                    objMachineOutput.MachineOutputManipulation("INSERT_IP");
//                                }
//                                else
//                                {
//                                    objMachineOutput.MachineOutputManipulation("INSERT_OP");
//                                }
//                            }
//                            //New Reagent COde PT
//                            else if (objMachineOutput.LIMT_TestID == "68")
//                            {
//                                if (objMachineOutput.LIMO_LabID.Contains("-"))
//                                {
//                                    objMachineOutput.MachineOutputManipulation("INSERT_IP");
//                                }
//                                else
//                                {
//                                    ptval = Math.Round(Convert.ToDouble(objMachineOutput.LIMO_Results), 0);
//                                    ptctrl = Convert.ToDouble(GetCtrl());
//                                    if (ptval <= ptctrl)
//                                    {
//                                        objMachineOutput.LIMO_Results = ptctrl.ToString();
//                                    }
//                                    objMachineOutput.MachineOutputManipulation("INSERT_OP");
//                                }

//                                objMachineOutput.LIMT_TestID = "70";

//                                objMachineOutput.LIMO_Results = GetINR(Convert.ToString(ptval));
//                                if (objMachineOutput.LIMO_LabID.Contains("-"))
//                                {
//                                    objMachineOutput.MachineOutputManipulation("INSERT_IP");
//                                }
//                                else
//                                {
//                                    objMachineOutput.MachineOutputManipulation("INSERT_OP");
//                                }

//                                ////To Insert INR Value
//                                //objMachineOutput.LIMT_TestID = "70";
//                                //objMachineOutput.LIMO_Results = GetINR(objMachineOutput.LIMO_Results);
//                                //if (objMachineOutput.LIMO_LabID.Contains("-"))
//                                //{
//                                //    objMachineOutput.MachineOutputManipulation("INSERT_IP");
//                                //}
//                                //else
//                                //{
//                                //    objMachineOutput.MachineOutputManipulation("INSERT_OP");
//                                //}

//                                //To Insert ISI Values
//                                //objMachineOutput.LIMT_TestID = "71";
//                                //objMachineOutput.LIMO_Results = GetISI();
//                                //if (objMachineOutput.LIMO_LabID.Contains("-"))
//                                //{
//                                //    objMachineOutput.MachineOutputManipulation("INSERT_IP");
//                                //}
//                                //else
//                                //{
//                                //    objMachineOutput.MachineOutputManipulation("INSERT_OP");
//                                //}
//                            }
//                            else if (objMachineOutput.LIMT_TestID == "72")
//                            {
//                                if (objMachineOutput.LIMO_LabID.Contains("-"))
//                                {
//                                    objMachineOutput.MachineOutputManipulation("INSERT_IP");
//                                }
//                                else
//                                {
//                                    pttval = Convert.ToDouble(objMachineOutput.LIMO_Results);
//                                    pttctrl = Convert.ToDouble(GetCtrl(("74")));
//                                    if (pttval <= pttctrl)
//                                    {
//                                        objMachineOutput.LIMO_Results = pttctrl.ToString();
//                                    }
//                                    objMachineOutput.MachineOutputManipulation("INSERT_OP");
//                                }
//                            }
//                            else if (objMachineOutput.LIMT_TestID == "70")
//                            {

//                            }
//                            else if (objMachineOutput.LIMT_TestID == "71")
//                            {
//                                objMachineOutput.LIMT_TestID = "71";
//                                objMachineOutput.LIMO_Results = GetISI();
//                                if (objMachineOutput.LIMO_LabID.Contains("-"))
//                                {
//                                    objMachineOutput.MachineOutputManipulation("INSERT_IP");
//                                }
//                                else
//                                {
//                                    objMachineOutput.MachineOutputManipulation("INSERT_OP");
//                                }
//                            }
//                            //PT Control
//                            else if (objMachineOutput.LIMT_TestID == "69")
//                            {
//                                if (objMachineOutput.LIMO_LabID.Contains("-"))
//                                {
//                                    objMachineOutput.MachineOutputManipulation("INSERT_IP");
//                                }
//                                else
//                                {
//                                    objMachineOutput.LIMO_Results = GetCtrl(objMachineOutput.LIMT_TestID.ToString());
//                                    objMachineOutput.MachineOutputManipulation("INSERT_OP");
//                                }
//                            }
//                            //APTT  Control
//                            else if (objMachineOutput.LIMT_TestID == "74")
//                            {
//                                if (objMachineOutput.LIMO_LabID.Contains("-"))
//                                {
//                                    objMachineOutput.MachineOutputManipulation("INSERT_IP");
//                                }
//                                else
//                                {
//                                    objMachineOutput.LIMO_Results = GetCtrl(objMachineOutput.LIMT_TestID.ToString());
//                                    objMachineOutput.MachineOutputManipulation("INSERT_OP");
//                                }
//                            }
//                            else if (objMachineOutput.LIMT_TestID == "56")
//                            {
//                                if (objMachineOutput.LIMO_LabID.Contains("-"))
//                                {
//                                    objMachineOutput.MachineOutputManipulation("INSERT_IP");
//                                }
//                                else
//                                {
//                                    objMachineOutput.MachineOutputManipulation("INSERT_OP");
//                                }
//                                objMachineOutput.LIMT_TestID = "58";
//                                objMachineOutput.LIMO_Results = GetINR(objMachineOutput.LIMO_Results);

//                                if (objMachineOutput.LIMO_LabID.Contains("-"))
//                                {
//                                    objMachineOutput.MachineOutputManipulation("INSERT_IP");
//                                }
//                                else
//                                {
//                                    objMachineOutput.MachineOutputManipulation("INSERT_OP");
//                                }
//                            }
//                            else if (objMachineOutput.LIMT_TestID == "8")
//                            {
//                                if (objMachineOutput.LIMO_LabID.Contains("-"))
//                                {
//                                    objMachineOutput.LIMO_Results = objMachineOutput.LIMO_Results + " mg%";
//                                    objMachineOutput.MachineOutputManipulation("INSERT_IP");
//                                }
//                                else
//                                {
//                                    objMachineOutput.MachineOutputManipulation("INSERT_OP");
//                                }
//                            }
//                            else if (objMachineOutput.LIMT_TestID == "37")
//                            {

//                                if (objMachineOutput.LIMO_LabID.Contains("-"))
//                                {
//                                    objMachineOutput.LIMO_Results = objMachineOutput.LIMO_Results + " µg/ml";
//                                    objMachineOutput.MachineOutputManipulation("INSERT_IP");
//                                }
//                                else
//                                {
//                                    objMachineOutput.MachineOutputManipulation("INSERT_OP");
//                                }
//                            }
//                            else
//                            {
//                                if (objMachineOutput.LIMO_LabID.Contains("-"))
//                                {
//                                    objMachineOutput.MachineOutputManipulation("INSERT_IP");
//                                }
//                                else
//                                {
//                                    objMachineOutput.MachineOutputManipulation("INSERT_OP");
//                                }
//                            }
//                            break;
//                        case "O":
//                            LI_InterfaceStatus = 3;
//                            parray = sarray[j].Split('|');

//                            objMachineOutput.LIMO_LabID = parray[2].ToString();
//                            LI_DispPatientID = objMachineOutput.LIMO_LabID;

//                            break;
//                        case "Q":
//                            LI_InterfaceStatus = 4;
//                            parray = str.Split('|');
//                            LI_QPatientID = parray[2].Replace("^", "");
//                            LI_QPatientID = LI_QPatientID.Substring(0, LI_QPatientID.Length - 1);
//                            break;
//                        case "L":
//                            LI_InterfaceStatus = 6;
//                            break;

//                        default:
//                            break;
//                    };
//                }
//            }
//        }

//        catch (Exception ex)
//        {
//            objMachineLog = new clsMachineLog();
//            objMachineLog.LIL_MACHINEID = Convert.ToInt32(MachineID);
//            objMachineLog.LIL_MODULE = "SaveData()";
//            objMachineLog.LIL_DESCRIPTION = ex.Message;
//            objMachineLog.LIL_SYSTEM = Dns.GetHostName();
//            objMachineLog.MachineLogManipulation("INSERT_OP");
//        }

//    }
//    public void SendTest(string strPatientid, SerialPort sp)
//    {
//        DataTable dtTestReq;
//        string str;
//        string strTestList = null;
//        string PatientName = null;
//        string sex = null;
//        int frameNumber = 0;
//        objDAL = new DAL();
//        try
//        {


//            dtTestReq = new DataTable();

//            if (strPatientid.Contains("-") == true)
//            {
//                dtTestReq = objDAL.getDataTable("Select Distinct MachineTestID,MachineTestName,Name,Age,Sex from LabInterface_tests_4_patient2 where MachineName='StaCompact' and Barcode='" + strPatientid + "' ", Convert.ToInt32(DAL.DBVal.Sqlserver));
//            }
//            else
//            {
//                dtTestReq = objDAL.getDataTable("SELECT Distinct PATIENTNAME AS NAME,SEX,MACHINE_TESTID AS MACHINETESTID from VW_LI_TEST_REQ where sinid='" + strPatientid + "' AND MACHINE_ID='" + Convert.ToInt32(clsInterfaceEnum.enumInterface.Stacompact).ToString() + "'", Convert.ToInt32(DAL.DBVal.Oracle));

//            }



//            if (dtTestReq.Rows.Count > 0)
//            {

//                //HEADER RECORD
//                LI_InterfaceStatus = 4;
//                LI_DispPatientID = strPatientid;

//                frameNumber = (frameNumber + 1) % 8;
//                str = Convert.ToString(frameNumber) + "H|\\^&|||99^2.00|||||||P|1.00|" + string.Format("{0:yyyyMMddhhmmss}", DateTime.Now) + ((char)13).ToString() + ((char)3).ToString();
//                CheckSum(str);
//                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
//                System.Threading.Thread.Sleep(500);

//                //PATIENT RECORD

//                frameNumber = (frameNumber + 1) % 8;
//                str = Convert.ToString(frameNumber) + "P|1|||" + strPatientid.Trim() + ((char)13).ToString() + ((char)3).ToString();
//                CheckSum(str);
//                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
//                System.Threading.Thread.Sleep(500);






//                for (int k = 0; k <= dtTestReq.Rows.Count - 1; k++)
//                {

//                    strTestList = strTestList + "^^^" + dtTestReq.Rows[k]["MachineTestID"].ToString() + "\\";
//                }

//                if (strTestList != null)
//                {
//                    strTestList = strTestList.Substring(0, strTestList.Length - 1);
//                }

//                frameNumber = (frameNumber + 1) % 8;
//                str = Convert.ToString(frameNumber) + "O|1|" + strPatientid + "||" + strTestList + "|R" + ((char)13).ToString() + ((char)3).ToString();
//                CheckSum(str);
//                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
//                System.Threading.Thread.Sleep(500);


//                frameNumber = (frameNumber + 1) % 8;
//                str = Convert.ToString(frameNumber) + "L|1|N" + ((char)13).ToString() + ((char)3).ToString();
//                CheckSum(str);
//                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
//                System.Threading.Thread.Sleep(500);


//                sp.Write(((char)4).ToString());
//                eot = 0;
//                str = "";
//                LI_QPatientID = null;
//            }
//            else
//            {
//                LI_QPatientID = null;
//                eot = 0;
//                str = "";

//            }

//        }
//        catch (Exception ex)
//        {
//            objMachineLog = new clsMachineLog();
//            objMachineLog.LIL_MACHINEID = Convert.ToInt32(MachineID);
//            objMachineLog.LIL_MODULE = "SendTest()";
//            objMachineLog.LIL_DESCRIPTION = ex.Message;
//            objMachineLog.LIL_SYSTEM = Dns.GetHostName();
//            objMachineLog.MachineLogManipulation("INSERT_OP");
//        }
//    }
//    public void CheckSum(string st)
//    {
//        int x;
//        x = 0;

//        try
//        {
//            for (int i = 0; i <= st.Length - 1; i++)
//            {
//                x = x + Asc(Convert.ToChar(st.Substring(i, 1).ToString()));
//            }
//            CheckSumValue = x;
//        }
//        catch (Exception ex)
//        {

//            objMachineLog = new clsMachineLog();
//            objMachineLog.LIL_MACHINEID = Convert.ToInt32(MachineID);
//            objMachineLog.LIL_MODULE = "CheckSum()";
//            objMachineLog.LIL_DESCRIPTION = ex.Message;
//            objMachineLog.LIL_SYSTEM = Dns.GetHostName();
//            objMachineLog.MachineLogManipulation("INSERT_OP");
//        }




//    }

//    private int Asc(char p)
//    {


//        return Convert.ToInt32(((int)p).ToString());
//    }


//    private string GetISI()
//    {
//        double isi = 0;
//        double ctrl = 0;

//        try
//        {

//            DataTable dt = new DataTable();
//            objDAL = new DAL();
//            dt = objDAL.getDataTable("select * from LI_Coagulation", Convert.ToInt32(DAL.DBVal.Oracle));

//            for (int h = 0; h <= dt.Rows.Count - 1; h++)
//            {
//                if (dt.Rows[h]["LIC_TestName"].ToString() == "ISI")
//                {
//                    isi = Convert.ToDouble(dt.Rows[h]["LIC_Value"].ToString());
//                }
//            }
//        }
//        catch (Exception ex)
//        {

//            objMachineLog = new clsMachineLog();
//            objMachineLog.LIL_MACHINEID = Convert.ToInt32(MachineID);
//            objMachineLog.LIL_MODULE = "CheckSum()";
//            objMachineLog.LIL_DESCRIPTION = ex.Message;
//            objMachineLog.LIL_SYSTEM = Dns.GetHostName();
//            objMachineLog.MachineLogManipulation("INSERT_OP");
//        }
//        return Convert.ToString(isi);
//    }

//    private string GetCtrl(string strMachineTestID)
//    {
//        objDAL = new DAL();
//        double ctrl = 0;
//        try
//        {
//            DataTable dt = new DataTable();
//            dt = objDAL.getDataTable("select * from LI_Coagulation where Lic_MachineTestID='" + strMachineTestID + "'", Convert.ToInt32(DAL.DBVal.Oracle));

//            if (dt.Rows.Count > 0)
//            {
//                ctrl = Convert.ToDouble(dt.Rows[0]["LIC_Value"].ToString());
//            }
//        }
//        catch (Exception ex)
//        {

//            objMachineLog = new clsMachineLog();
//            objMachineLog.LIL_MACHINEID = Convert.ToInt32(MachineID);
//            objMachineLog.LIL_MODULE = "CheckSum()";
//            objMachineLog.LIL_DESCRIPTION = ex.Message;
//            objMachineLog.LIL_SYSTEM = Dns.GetHostName();
//            objMachineLog.MachineLogManipulation("INSERT_OP");
//        }
//        return Convert.ToString(ctrl);
//    }
//    private string GetCtrl()
//    {
//        objDAL = new DAL();
//        double ctrl = 0;
//        try
//        {
//            DataTable dt = new DataTable();
//            dt = objDAL.getDataTable("select * from LI_Coagulation", Convert.ToInt32(DAL.DBVal.Oracle));
//            for (int h = 0; h <= dt.Rows.Count - 1; h++)
//            {
//                if (dt.Rows[h]["LIC_TestName"].ToString() == "CTRL-S")
//                {
//                    ctrl = Convert.ToDouble(dt.Rows[h]["LIC_Value"].ToString());
//                }
//                else if (dt.Rows[h]["LIC_TestName"].ToString() == "TTCTRL")
//                {
//                    ctrl = Convert.ToDouble(dt.Rows[h]["LIC_Value"].ToString());
//                }
//            }
//        }
//        catch (Exception ex)
//        {
//            objMachineLog = new clsMachineLog();
//            objMachineLog.LIL_MACHINEID = Convert.ToInt32(MachineID);
//            objMachineLog.LIL_MODULE = "CheckSum()";
//            objMachineLog.LIL_DESCRIPTION = ex.Message;
//            objMachineLog.LIL_SYSTEM = Dns.GetHostName();
//            objMachineLog.MachineLogManipulation("INSERT_OP");
//        }
//        return Convert.ToString(ctrl);
//    }
//    private string GetINR(string result)
//    {
//        double isi = 0;
//        double ctrl = 0;
//        string inr = null;
//        try
//        {

//            DataTable dt = new DataTable();
//            objDAL = new DAL();
//            dt = objDAL.getDataTable("select * from LI_Coagulation", Convert.ToInt32(DAL.DBVal.Oracle));

//            for (int h = 0; h <= dt.Rows.Count - 1; h++)
//            {
//                if (dt.Rows[h]["LIC_TestName"].ToString() == "ISI-S")
//                {
//                    isi = Convert.ToDouble(dt.Rows[h]["LIC_Value"].ToString());
//                }
//                else if (dt.Rows[h]["LIC_TestName"].ToString() == "CTRL-S")
//                {
//                    ctrl = Convert.ToDouble(dt.Rows[h]["LIC_Value"].ToString());
//                }
//            }
//            if ((isi != 0) && (ctrl != 0))
//            {
//                inr = String.Format("{0:0.00}", System.Math.Pow(System.Math.Round(Convert.ToDouble(result), 0) / ctrl, isi));
//            }
//        }
//        catch (Exception ex)
//        {
//            objMachineLog = new clsMachineLog();
//            objMachineLog.LIL_MACHINEID = Convert.ToInt32(MachineID);
//            objMachineLog.LIL_MODULE = "CheckSum()";
//            objMachineLog.LIL_DESCRIPTION = ex.Message;
//            objMachineLog.LIL_SYSTEM = Dns.GetHostName();
//            objMachineLog.MachineLogManipulation("INSERT_OP");
//        }
//        return inr;
//    }
//    private string GetPttCtrl()
//    {
//        objDAL = new DAL();
//        double pttctrl = 0;

//        try
//        {

//            DataTable dt = new DataTable();
//            dt = objDAL.getDataTable("select * from LI_Coagulation", Convert.ToInt32(DAL.DBVal.Oracle));

//            for (int h = 0; h <= dt.Rows.Count - 1; h++)
//            {

//                if (dt.Rows[h]["LIC_TestName"].ToString() == "PTTCTRL-S")
//                {
//                    pttctrl = Convert.ToDouble(dt.Rows[h]["LIC_Value"].ToString());
//                }
//            }
//            //inr = String.Format("{0:0.00}", System.Math.Pow(System.Math.Round(Convert.ToDouble(result), 1) / ctrl, isi));
//        }
//        catch (Exception ex)
//        {
//            objMachineLog = new clsMachineLog();
//            objMachineLog.LIL_MACHINEID = Convert.ToInt32(MachineID);
//            objMachineLog.LIL_MODULE = "CheckSum()";
//            objMachineLog.LIL_DESCRIPTION = ex.Message;
//            objMachineLog.LIL_SYSTEM = Dns.GetHostName();
//            objMachineLog.MachineLogManipulation("INSERT_OP");
//        }
//        return Convert.ToString(pttctrl);
//    }
//}

