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

/// <summary>
/// Summary description for Class1
/// </summary>
public class COBASINTEGRA400
{
    Timer tmrAdvia;
    //int Restartcount;
    static string PatientName = null;
    static string PatientAge = null;
    static string PatientSex = null;
    static string PatientID = null;
    static string PatientDOB = null;
    static string PatientTestList = null;
    
    #region "Variable Declaration"
    static string LastMsg = null;
    static string strDataReceived = null;
    static string strETBstring = null;
    static string QPatientID = null;
    static string RPatientID = null;
    static string strSaveString = null;
    static string strPatientName = null;
    static string strPatientAge = null;
    static string strPatientSex = null;
    static bool boolChkSOT = false;
    static int ResultCount = 0;
    string sc;
    int synchCount = 0;
    string[] OrderArray = new string[] { };
    //string[] OrderArray1 = new string[] { };
    string[] OArray = new string[] { };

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
    MIFSerialPort objSpTemp = new MIFSerialPort();
    #endregion
    public COBASINTEGRA400(MIFSerialPort sp)
    {
        intIsDataArriving = 2;
        tmrAdvia = new Timer();
        tmrAdvia.Tick += objTimer_Tick;
        tmrAdvia.Enabled = true;
        tmrAdvia.Interval = 5000;
        objSpTemp = sp;
        StartSync(sp);
        //Restartcount = 0;
    }

    private void objTimer_Tick(object sender, EventArgs e)
    {
        try
        {
            if (!objSpTemp.IsOpen)
            {
                objSpTemp.Open();
                intIsDataArriving = 0;
                strDataReceived = null;
            }
            if (intIsDataArriving > 3)
            {
                StartSync(objSpTemp);
                intIsDataArriving = 0;
                InitialFlg = true;
            }
            intIsDataArriving = intIsDataArriving + 1;
            //if (Restartcount > 50)
            //{
            //    strDataReceived = "";
            //}
            //else
            //{
            //    Restartcount++;
            //}

        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\IntegraTimer_Error.txt");
            sw.WriteLine(DateTime.Now.ToString() + ":ObjTimer_Tick:" + ex.Message);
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
                    case (char)1:
                        strDataReceived = null;
                        break;
                    case (char)4:
                        SaveData(strDataReceived, sp);
                        break;
                    case (char)5:
                        sp.Write(((char)6).ToString());
                        break;
                    default:
                        strDataReceived = strDataReceived + chrReceive;
                        break;
                }
            }
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Integra_Error.txt");
            sw.WriteLine(DateTime.Now.ToString() + ":QueryManipulation:" + ex.Message);
            sw.Close();
        }
    }

    public void SaveData(string str, MIFSerialPort sp)
    {
        string[] arrLabid = new string[] { };
        string[] arrTestResult = new string[] { };
        string[] arrsplitResult = new string[] { };
        string[] tarray = new string[] { };
        string[] sarray = new string[] { };

        char[] delimiter1 = new char[] { ((char)3) };
        char[] delimiter2 = new char[] { ((char)10) };

        try
        {

            tarray = str.Split(delimiter1, StringSplitOptions.RemoveEmptyEntries);

            tarray = tarray[1].Split(delimiter2, StringSplitOptions.RemoveEmptyEntries);


            sarray = str.Split(delimiter2, StringSplitOptions.RemoveEmptyEntries);

            string BlockCode = sarray[0].ToString().Substring(19, 3);
            string HostString;
            sc = tarray[0].ToString();

            switch (BlockCode)
            {
                //idle block
                case " 00":
                    #region Block Code 00
                    try
                    {
                        //if (ResultCount > 5000)
                        //{
                        //    ResultCount = 0;
                        //    objSpTemp.Close();
                        //}
                        //else
                        //{
                        //    ResultCount++;
                        //}

                        sc = sarray[3].ToString();
                        synchCount++;

                        if (synchCount <= 25)
                        {
                            if (sarray[3].ToString() == "0")
                            {
                                HostString = ((char)1).ToString() + ((char)10).ToString();
                                HostString = HostString + "09 COBAS INTEGRA    09" + ((char)10).ToString();
                                HostString = HostString + ((char)2).ToString() + ((char)10).ToString();
                                HostString = HostString + "10 05" + ((char)10).ToString();
                                HostString = HostString + ((char)3).ToString() + ((char)10).ToString();
                                HostString = HostString + "1" + ((char)10).ToString();
                                CheckSum(HostString);
                                HostString = HostString + CheckSumValue.ToString().PadLeft(3, ' ') + ((char)10).ToString();
                                HostString = HostString + ((char)4).ToString() + ((char)10).ToString();
                                sp.Write(HostString);
                            }
                            else
                            {
                                HostString = ((char)1).ToString() + ((char)10).ToString();
                                HostString = HostString + "09 COBAS INTEGRA    09" + ((char)10).ToString();
                                HostString = HostString + ((char)2).ToString() + ((char)10).ToString();
                                HostString = HostString + "10 05" + ((char)10).ToString();
                                HostString = HostString + ((char)3).ToString() + ((char)10).ToString();
                                HostString = HostString + "0" + ((char)10).ToString();
                                CheckSum(HostString);
                                HostString = HostString + CheckSumValue.ToString().PadLeft(3, ' ') + ((char)10).ToString();
                                HostString = HostString + ((char)4).ToString() + ((char)10).ToString();
                                sp.Write(HostString);
                            }
                        }
                        else
                        {
                            HostString = ((char)1).ToString() + ((char)10).ToString();
                            HostString = HostString + "09 COBAS INTEGRA    60" + ((char)10).ToString();
                            HostString = HostString + ((char)2).ToString() + ((char)10).ToString();
                            HostString = HostString + "40 1" + ((char)10).ToString();
                            HostString = HostString + ((char)3).ToString() + ((char)10).ToString();
                            if (sc == "0")
                            {
                                HostString = HostString + "1" + ((char)10).ToString();
                            }
                            else
                            {
                                HostString = HostString + "0" + ((char)10).ToString();
                            }
                            CheckSum(HostString);
                            HostString = HostString + CheckSumValue.ToString().PadLeft(3, ' ') + ((char)10).ToString();
                            HostString = HostString + ((char)4).ToString() + ((char)10).ToString();
                            sp.Write(HostString);
                            synchCount = 0;
                        }
                        LI_InterfaceStatus = 10;
                        LI_DispPatientID = "Idle Stage";
                    }
                    catch (Exception ex)
                    {
                        sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Integra_Error.txt");
                        sw.WriteLine(DateTime.Now + " : Case 00 :  " + ex.Message);
                        sw.Close();
                    }
                    break;
                    #endregion
                case " 69":
                    #region Block Code 69
                    //sc = sarray[5].ToString();
                    try
                    {
                        HostString = ((char)1).ToString() + ((char)10).ToString();
                        HostString = HostString + "09 COBASINTEGRA400  09" + ((char)10).ToString();
                        HostString = HostString + ((char)2).ToString() + ((char)10).ToString();
                        HostString = HostString + "10 05" + ((char)10).ToString();
                        HostString = HostString + ((char)3).ToString() + ((char)10).ToString();
                        if (sc == "0")
                        {
                            HostString = HostString + "1" + ((char)10).ToString();
                        }
                        else
                        {
                            HostString = HostString + "0" + ((char)10).ToString();
                        }
                        CheckSum(HostString);
                        HostString = HostString + CheckSumValue.ToString().PadLeft(3, ' ') + ((char)10).ToString();
                        HostString = HostString + ((char)4).ToString() + ((char)10).ToString();
                        sp.Write(HostString);
                    }
                    catch (Exception ex)
                    {
                        sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Integra_Error.txt");
                        sw.WriteLine(DateTime.Now + " : Case 69 :  " + ex.Message);
                        sw.Close();
                    }
                    break;
                    #endregion
                case " 62":
                    #region Block Code 62
                    try
                    {
                        ResultCount = 0;

                        char[] delimit = new char[] { ' ' };
                        for (int i = 0; i <= sarray.Length - 1; i++)
                        {

                            OrderArray = sarray[i].Split(delimit, StringSplitOptions.RemoveEmptyEntries);

                            QueryCalling QC = new QueryCalling();

                            DataTable dtTestReq = new DataTable();
                            String SampleNo = "";
                            if (OrderArray[0].ToString() == "42")
                            {


                                //int id = Convert.ToInt32(ConfigurationManager.AppSettings["MachineId"].ToString());
                                if (OrderArray[4].Length > 1)
                                {
                                    SampleNo = OrderArray[4].ToString().Trim();
                                    dtTestReq = QC.GetPatientInfo(sp.MachineID, SampleNo, DAL.DBClient);

                                    sp.DisplayString = "Order Received :" + SampleNo;
                                }
                                else
                                {
                                    SampleNo = OrderArray[6].ToString().Trim();
                                    dtTestReq = QC.GetPatientInfo(sp.MachineID, SampleNo, DAL.DBClient);

                                    sp.DisplayString = "Order Received :" + SampleNo;
                                }
                                if (dtTestReq.Rows.Count > 0)
                                {

                                    // Upload Patient Information

                                    PatientInfo(dtTestReq, out PatientName, out PatientID, out PatientAge, out PatientSex, out PatientDOB, out PatientTestList);

                                    HostString = ((char)1).ToString() + ((char)10).ToString();
                                    HostString = HostString + "09 COBAS INTEGRA400 40" + ((char)10).ToString();
                                    HostString = HostString + ((char)2).ToString() + ((char)10).ToString();
                                    HostString = HostString + "50 " + PatientID.PadRight(15, ' ') + ((char)10).ToString();
                                    HostString = HostString + "51 " + PatientDOB + " " + PatientSex + " " + PatientName.PadRight(31, ' ') + ((char)10).ToString();
                                    HostString = HostString + ((char)3).ToString() + ((char)10).ToString() + ((char)4).ToString() + ((char)10).ToString();
                                    sp.Write(HostString);

                                    //HostString = ((char)1).ToString() + ((char)10).ToString();
                                    //HostString = HostString + "09 COBASINTEGRA400  40" + ((char)10).ToString();
                                    //HostString = HostString + ((char)2).ToString() + ((char)10).ToString();
                                    //HostString = HostString + "50 " + PatientID.PadRight(15, ' ') + ((char)10).ToString();
                                    //HostString = HostString + "51 " + PatientDOB + " " + PatientSex + " " + PatientName.PadRight(31, ' ') + ((char)10).ToString();
                                    //HostString = HostString + ((char)3).ToString() + ((char)10).ToString() + ((char)4).ToString();
                                    //sp.Write(HostString);

                                    System.Threading.Thread.Sleep(500);

                                    HostString = ((char)1).ToString() + ((char)10).ToString();
                                    HostString = HostString + "09 COBASINTEGRA400  10" + ((char)10).ToString();
                                    HostString = HostString + ((char)2).ToString() + ((char)10).ToString();
                                    HostString = HostString + "50 " + PatientID.PadRight(15, ' ') + ((char)10).ToString();
                                    HostString = HostString + "53" + " " + OrderArray[4].ToString().PadRight(15, ' ') + " " + "00/00/0000" + " " + sarray[2].Substring(28, 3).PadRight(3, ' ') + ((char)10).ToString();
                                    HostString = HostString + "54" + " " + OrderArray[1].ToString().PadLeft(3, ' ') + " " + OrderArray[2].ToString().PadLeft(2, ' ') + " " + "A" + ((char)10).ToString();

                                    for (int j = 0; j <= dtTestReq.Rows.Count - 1; j++)
                                    {
                                        HostString = HostString + "55" + " " + Convert.ToString(Convert.ToInt32(dtTestReq.Rows[j]["MachineTestID"].ToString())).PadLeft(3, ' ') + ((char)10).ToString();
                                    }
                                    HostString = HostString + ((char)3).ToString() + ((char)10).ToString();
                                    if (sc == "0")
                                    {
                                        HostString = HostString + "1" + ((char)10).ToString();
                                    }
                                    else
                                    {
                                        HostString = HostString + "0" + ((char)10).ToString();
                                    }
                                    sp.DisplayString = "Sending The Order :" + HostString;
                                    CheckSum(HostString);
                                    HostString = HostString + CheckSumValue.ToString().PadLeft(3, ' ') + ((char)10).ToString();
                                    HostString = HostString + ((char)4).ToString() + ((char)10).ToString();

                                    sp.Write(HostString);
                                    break;
                                }
                                else
                                {
                                    sp.DisplayString = "No Order :" + SampleNo;
                                    StartSync(sp);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Integra_Error.txt");
                        sw.WriteLine(DateTime.Now + " : Case 62 :  " + ex.Message);
                        sw.Close();
                    }
                    break;
                    #endregion
                case " 02":
                    #region Block Code 02
                    try
                    {
                        HostString = ((char)1).ToString() + ((char)10).ToString();
                        HostString = HostString + "09 COBAS INTEGRA    09" + ((char)10).ToString();
                        HostString = HostString + ((char)2).ToString() + ((char)10).ToString();
                        HostString = HostString + "10 05" + ((char)10).ToString();
                        HostString = HostString + ((char)3).ToString() + ((char)10).ToString();
                        if (sc == "0")
                        {
                            HostString = HostString + "1" + ((char)10).ToString();
                        }
                        else
                        {
                            HostString = HostString + "0" + ((char)10).ToString();
                        }
                        CheckSum(HostString);
                        HostString = HostString + CheckSumValue.ToString().PadLeft(3, ' ') + ((char)10).ToString();
                        HostString = HostString + ((char)4).ToString() + ((char)10).ToString();
                        sp.Write(HostString);
                    }
                    catch (Exception ex)
                    {
                        sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Integra_Error.txt");
                        sw.WriteLine(DateTime.Now + " : Case 02 :  " + ex.Message);
                        sw.Close();
                    }
                    break;
                    #endregion
                case " 19":
                    #region Block Code 19
                    try
                    {
                        HostString = ((char)1).ToString() + ((char)10).ToString();
                        HostString = HostString + "09 COBAS INTEGRA    60" + ((char)10).ToString();
                        HostString = HostString + ((char)2).ToString() + ((char)10).ToString();
                        HostString = HostString + "40 1" + ((char)10).ToString();
                        HostString = HostString + ((char)3).ToString() + ((char)10).ToString();
                        if (sc == "0")
                        {
                            HostString = HostString + "1" + ((char)10).ToString();
                        }
                        else
                        {
                            HostString = HostString + "0" + ((char)10).ToString();
                        }
                        CheckSum(HostString);
                        HostString = HostString + CheckSumValue.ToString().PadLeft(3, ' ') + ((char)10).ToString();
                        HostString = HostString + ((char)4).ToString() + ((char)10).ToString();
                        sp.Write(HostString);

                        synchCount = 0;

                    }
                    catch (Exception ex)
                    {
                        sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Integra_Error.txt");
                        sw.WriteLine(DateTime.Now + " : Case 19 :  " + ex.Message);
                        sw.Close();
                    }
                    break;
                    #endregion
                case " 04":

                    sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\ResultData.txt");
                    sw.WriteLine("--" + str + "--");
                    sw.Close();

                    #region Block Code 04
                    try
                    {
                        char[] rdelimits = new char[] { ' ' };
                        string[] resultArray = new string[] { };
                        try
                        {
                            for (int i = 0; i <= sarray.Length - 1; i++)
                            {
                                resultArray = sarray[i].Split(rdelimits, StringSplitOptions.RemoveEmptyEntries);
                                if (resultArray[0].ToString() == "53")
                                {
                                    if (resultArray.Length > 1)
                                        objMachineOutput.LIMO_LabID = resultArray[1].ToString();
                                }
                                if (resultArray[0].ToString() == "55")
                                {
                                    string results;
                                    results = sarray[i].ToString();
                                    if (results.Length > 5)
                                        results = results.Substring(3, 3);
                                    results = results.Replace(' ', '0');
                                    objMachineOutput.LIMT_TestID = results;
                                }
                                if (resultArray[0].ToString() == "00")
                                {
                                    decimal fmtresult;
                                    // sets current thread culture to GB english
                                    System.Threading.Thread.CurrentThread.CurrentCulture = new CultureInfo("en-GB");
                                    // sets current thread UI culture to GB english
                                    System.Threading.Thread.CurrentThread.CurrentUICulture = new CultureInfo("en-GB");
                                    bool sample = decimal.TryParse(resultArray[1].ToString(), System.Globalization.NumberStyles.Any, CultureInfo.CurrentCulture, out fmtresult);
                                    //objMachineOutput.LIMO_Results = decimal.Parse(resultArray[1].ToString(), System.Globalization.NumberStyles.Any).ToString();
                                    if (sample)
                                    {
                                        objMachineOutput.LIMO_Results = fmtresult.ToString();
                                    }
                                    else
                                    {
                                        objMachineOutput.LIMO_Results = resultArray[1].ToString();
                                    }
                                    objMachineOutput.LIMO_PatientRQC = 0;
                                    objMachineOutput.LIMO_Units = "";
                                    objMachineOutput.LIMO_Alarm = "";
                                    objMachineOutput.LIMO_CreatedDttm = String.Format("{0:MM/dd/yyyy HH:mm:ss}", DateTime.Now);
                                    objMachineOutput.LIMO_CreatedBy = "Admin";
                                    objMachineOutput.LIMM_ID = sp.MachineID;
                                    objMachineOutput.LIMM_NAME = sp.MachineName;
                                    if (!objMachineOutput.LIMO_Results.Contains("-9.9999"))
                                        objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                    sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;

                                }
                            }
                        }
                        catch (Exception excp)
                        {
                            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Integra_Error.txt");
                            sw.WriteLine(DateTime.Now.ToString() + " Result 04 " + objMachineOutput.LIMO_LabID + " " + excp.Message);
                            sw.Close();
                        }
                        HostString = ((char)1).ToString() + ((char)10).ToString();
                        HostString = HostString + "09 COBAS INTEGRA    09" + ((char)10).ToString();
                        HostString = HostString + ((char)2).ToString() + ((char)10).ToString();
                        HostString = HostString + "10 05" + ((char)10).ToString();
                        HostString = HostString + ((char)3).ToString() + ((char)10).ToString();
                        if (sc == "0")
                        {
                            HostString = HostString + "1" + ((char)10).ToString();
                        }
                        else
                        {
                            HostString = HostString + "0" + ((char)10).ToString();
                        }
                        CheckSum(HostString);
                        HostString = HostString + CheckSumValue.ToString().PadLeft(3, ' ') + ((char)10).ToString();
                        HostString = HostString + ((char)4).ToString() + ((char)10).ToString();
                        sp.Write(HostString);

                        LI_InterfaceStatus = 5;
                        LI_DispPatientID = objMachineOutput.LIMO_LabID;

                    }
                    catch (Exception ex)
                    {
                        sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Integra_Error.txt");
                        sw.WriteLine("Dt :" + DateTime.Now.ToString() + " Result 04" + ex.Message);
                        sw.Close();
                    }
                    break;
                    #endregion
                case "49":
                    sp.DisplayString = "Updated Patient Information";
                    break;
                case " 99":

                    StartSync(sp);

                    break;
                default:
                    break;
            };
        }
        catch (Exception ex)
        {

            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Integra_Error.txt");
            sw.WriteLine("Error:" + ",SaveData," + str + "," + DateTime.Now.ToString() + " " + ex.Message);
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
        x = 0;
        for (int i = 0; i <= st.Length - 1; i++)
        {
            x = x + Asc(Convert.ToChar(st.Substring(i, 1).ToString()));
        }
        CheckSumValue = (x % 1000);
    }
    
    private int Asc(char p)
    {
        return Convert.ToInt32(((int)p).ToString());
    }
    
    private void StartSync(MIFSerialPort sp)
    {
        string str;

        try
        {
            str = ((char)1).ToString() + ((char)10).ToString();
            str = str + "09 COBAS INTEGRA    00" + ((char)10).ToString();
            str = str + ((char)2).ToString() + ((char)10).ToString();
            str = str + ((char)3).ToString() + ((char)10).ToString();
            str = str + ((char)4).ToString() + ((char)10).ToString();
            sp.Write(str);
        }
        catch (Exception ex)
        {

            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Integra_Error.txt");
            sw.WriteLine("Error:" + ",StartSync," + DateTime.Now.ToString() + " " + ex.Message);
            sw.Close();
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

        try
        {
            string[] strAge = new string[] { };

            PatientNumber = "";// dtTestReq.Rows[0]["PatientID"].ToString();
            PatientAge = dtTestReq.Rows[0]["Age"].ToString();
            PatientSex = dtTestReq.Rows[0]["Sex"].ToString().Substring(0, 1).ToUpper();
            PatientID = dtTestReq.Rows[0]["PatientID"].ToString();
            strTestList = "";

            #region DataFectching


            strAge = dtTestReq.Rows[0]["Age"].ToString().Split(' ');

            PatientName = dtTestReq.Rows[0]["Name"].ToString().Replace("-", "").Replace(" ", "");

            if (PatientName.Trim().Length > 20)
            {
                PatientName = PatientName.Substring(0, 20);
            }

            if (PatientAge != null && PatientAge != "")
            {
                int Year = Convert.ToInt32(PatientAge);
                PatientDOB = ((Convert.ToInt32(DateTime.Now.Year)) - Year).ToString();
                PatientDOB = DateTime.Now.ToString("dd") + "/" + DateTime.Now.ToString("MM") + "/" + PatientDOB;
            }
            else
            {
                PatientDOB = DateTime.Now.ToString("yyyyMMdd");
            }

            string StrTest = "";
            for (int i = 0; i <= dtTestReq.Rows.Count - 1; i++)
            {
                switch (dtTestReq.Rows[0]["MachineTestID"].ToString().Trim())
                {
                    default:
                        strTestList = strTestList + "^^^^" + dtTestReq.Rows[i]["MachineTestID"].ToString().Trim() + @"\";
                        break;
                }
            }

            if (strTestList.Length > 0)
            {
                strTestList = strTestList.Substring(0, strTestList.Length - 1);
            }

        }
        catch (Exception excp)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Integra_Error.txt");
            sw.WriteLine("Error:" + ",(PatInfo)," + DateTime.Now.ToString() + " " + excp.Message);
            sw.Close();
        }
        #endregion
    }
}