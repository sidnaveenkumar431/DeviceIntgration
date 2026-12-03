using System;
using System.Collections.Generic;
using System.Text;
using System.IO.Ports;
using System.Net;
using System.Data;
using System.Configuration;
using System.IO;

public class SYSMEX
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
    static bool boolSendS1 = false;
    static bool boolReceiveACKS1 = false;
    string RackandTubePosition = "";
    int intStatus = 0;
    string strDispPatientid = null;
    StreamWriter sw;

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

    public SYSMEX(MIFSerialPort SP)
    {

    }
    string strLoadTestValue = "";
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
                        //sp.Write(((char)6).ToString());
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
                        System.Threading.Thread.Sleep(500);
                        LI_ETBstring = strDataReceived;
                        LI_SaveString = LI_SaveString + LI_ETBstring;
                        if (LI_SaveString.Substring(0, 2) == "D2")
                        {
                            SaveData(LI_SaveString,sp);
                        }
                        if (LI_SaveString.Substring(0, 1) == "R")
                        {
                            objMachineOutput.LIMO_LabID = LI_SaveString.Substring(5, 15).Trim();
                            RackandTubePosition = LI_SaveString.Substring(22, 8);
                            if (objMachineOutput.LIMO_LabID.Contains("ERR") == false)
                            {
                                sendPatientInformation(objMachineOutput.LIMO_LabID, sp, "S1");
                            }
                        }
                        strDataReceived = null;
                        strDataReceived = null;
                        LI_SaveString = null;
                        break;
                    case (char)6:
                        if (boolSendS1 == true)
                        {
                            sendPatientInformation(objMachineOutput.LIMO_LabID, sp, "S2");
                        }
                        boolSendS1 = false;
                        break;

                    case (char)21:
                        //System.Windows.Forms.MessageBox.Show("NAK");
                        break;
                    default:
                        strDataReceived = strDataReceived + chrReceive;
                        break;
                }
            }
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\logfile.txt");
            sw.WriteLine("dt: " + DateTime.Now.ToString() + " " + "Querry_Manipulation " + ex.Message);
            sw.Close();
        }
    }
    public void SaveData(string str, MIFSerialPort sp)
    {
        string[] parray = new string[] { };
        string[] warray = new string[] { };
        string[] sarray = new string[25];
        string[] tarray = new string[] { };
        int i;
        int j;

        try
        {
            j = 47;
            for (i = 1; i <= 24; i++)
            {
                if ((i == 1) || (i >= 14 & i <= 18))
                {
                    sarray[i] = str.Substring(j, 6);
                    j = j + 6;
                }
                else
                {
                    sarray[i] = str.Substring(j, 5);
                    j = j + 5;
                }

                objMachineOutput.LIMO_LabID = str.Substring(32, 15).Trim();
                objMachineOutput.LIMT_TestID = Convert.ToString(i);
                objMachineOutput.LIMO_Results = sarray[i].ToString();
                objMachineOutput.LIMM_ID = sp.MachineID;
                objMachineOutput.LIMO_CreatedBy = "Mediinterface";
                objMachineOutput.LIMO_PatientRQC = 0;
                objMachineOutput.LIMO_Alarm = "";
                objMachineOutput.LIMO_Direction = "BIDIRECTIONAL";
                objMachineOutput.MachineOutputManipulation(DAL.DBClient);

                LI_DispPatientID = objMachineOutput.LIMO_LabID;
                LI_InterfaceStatus = 5;
            }
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\logfile.txt");
            sw.WriteLine("dt: " + DateTime.Now.ToString() + " " + "SaveDataBD " +  ex.Message);
            sw.Close();
        }
    }
    public string LoadTestValue(DataTable dt)
    {

        try
        {
            strLoadTestValue = "00000000000000000000000";
            string strReturn = "";
            int index;
            char[] ChrArray = strLoadTestValue.ToCharArray();

            foreach (DataRow dr in dt.Rows)
            {
                if (Convert.ToInt32(dr[0].ToString()) <= 23)
                {
                    index = int.Parse(dr[0].ToString());
                    //Here To change the value 0 to 1
                    ChrArray[index - 1] = '1';
                }
            }
            for (int icount = 0; icount < 23; icount++)
            {
                strReturn = strReturn + ChrArray[icount].ToString();
            }
            strLoadTestValue = strReturn;
        }
        catch (Exception ex)
        {
            strLoadTestValue = "00000000000000000000000";
            throw ex;
        }
        return strLoadTestValue;
    }
    public void sendPatientInformation(string barcode, MIFSerialPort sp, string MessageType)
    {
        string strPatInfo = null;
        DAL obj = new DAL();
        string str;
        string strTestName = "";
        string strTestID = "";

        string PatientName = null;
                                string PatientAge = null;
                                string PatientSex = null;
                                string PatientID = null;
                                string PatientDOB = null;


        DataTable dtPatientInfo = new DataTable();
        try
        {
            QueryCalling QC = new QueryCalling();
            dtPatientInfo = QC.GetPatientInfo(sp.MachineID, barcode, DAL.DBClient);

            if (dtPatientInfo.Rows.Count > 0)
            {
                if (MessageType == "S1")
                {
                    PatientInfo(dtPatientInfo, out PatientName, out PatientID, out PatientAge, out PatientSex, out PatientDOB);


                    strPatInfo = ((char)2).ToString() + "S11" + DateTime.Now.ToString("yyyyMMdd")+ "000" + barcode.PadLeft(15, ' ') + "00" + RackandTubePosition + "1";

                    strPatInfo = strPatInfo + barcode.Trim().PadRight(16, ' ');
                    if (PatientName.Length > 40)
                    {
                        strPatInfo = strPatInfo + PatientName.Substring(0, 40);
                    }
                    else
                    {
                        strPatInfo = strPatInfo + PatientName.PadRight(40, ' ');
                    }
                    if (PatientSex == "M")
                    {
                        strPatInfo = strPatInfo + "1";
                    }
                    else if (PatientSex == "F")
                    {
                        strPatInfo = strPatInfo + "2";
                    }
                    else
                    {
                        strPatInfo = strPatInfo + "3";
                    }

                    //birthdate
                    // Commented by Arun strPatInfo = strPatInfo + dtPatientInfo.Rows[0]["AGE"].ToString().PadRight(8, ' ');
                    strPatInfo = strPatInfo + PatientDOB;

                    // string ss = string.Format("{0:yyyymmdd}", Convert.ToDateTime(dtPatientInfo.Rows[0]["DOB"].ToString()));
                    //doctor
                    strPatInfo = strPatInfo + "".PadRight(20, ' ');

                    //ward
                    strPatInfo = strPatInfo + "".PadRight(20, ' ');

                    //comments
                    strPatInfo = strPatInfo + "".PadRight(40, ' ');
                    //LII_Billid

                    //
                    //reserved18 0's
                    strPatInfo = strPatInfo + "".PadRight(18, '0');

                    //  strTestID = dtPatientInfo.Rows[0]["LII_TESTID"].ToString().Trim();


                    strPatInfo = strPatInfo + LoadTestValue(dtPatientInfo);
                    strPatInfo = strPatInfo + "00" + "0000000" + "0" + "00" + "".PadRight(15, '0');

                    //etx
                    strPatInfo = strPatInfo + ((char)3).ToString();

                    sp.Write(strPatInfo);
                    System.Threading.Thread.Sleep(1000);
                    boolSendS1 = true;
                }
                else if (MessageType == "S2")
                {
                    strPatInfo = ((char)2).ToString() + "S21" + DateTime.Now.ToString("yyyyMMdd") + "000" + barcode.PadLeft(15, ' ') + "00" + RackandTubePosition + "1";
                    strPatInfo = strPatInfo + barcode.PadRight(16, ' ') + "".PadLeft(100, ' ') + "".PadLeft(97, '0') + ((char)3).ToString();
                    sp.Write(strPatInfo);
                    System.Threading.Thread.Sleep(1000);
                }
            }
            else
            {
                if (MessageType == "S1")
                {
                    strPatInfo = ((char)2).ToString() + "S11" + DateTime.Now.ToString("yyyyMMdd")+ "000" + barcode.PadLeft(15, ' ') + "00" + RackandTubePosition + "1";

                    strPatInfo = strPatInfo + barcode.Trim().PadRight(16, ' ');
                    
                    
                    strPatInfo = strPatInfo + PatientName.PadRight(40, ' ');
                    

                        strPatInfo = strPatInfo + "3";

                    //birthdate
                    // Commented by Arun strPatInfo = strPatInfo + dtPatientInfo.Rows[0]["AGE"].ToString().PadRight(8, ' ');
                    strPatInfo = strPatInfo + string.Format("{0:yyyyMMdd}",DateTime.Now);

                    strPatInfo = strPatInfo + "".PadRight(20, ' ');

                    strPatInfo = strPatInfo + "".PadRight(20, ' ');

                    strPatInfo = strPatInfo + "".PadRight(40, ' ');
                    
                    strPatInfo = strPatInfo + "".PadRight(18, '0');

                    strPatInfo = strPatInfo + "11111111111111111111111";
                    strPatInfo = strPatInfo + "00" + "0000000" + "0" + "00" + "".PadRight(15, '0');

                    //etx
                    strPatInfo = strPatInfo + ((char)3).ToString();

                    sp.Write(strPatInfo);
                    System.Threading.Thread.Sleep(1000);
                    boolSendS1 = true;
                }
                else if (MessageType == "S2")
                {
                    strPatInfo = ((char)2).ToString() + "S21" + DateTime.Now.ToString("yyyyMMdd") + "000" + barcode.PadLeft(15, ' ') + "00" + RackandTubePosition + "1";
                    strPatInfo = strPatInfo + barcode.PadRight(16, ' ') + "".PadLeft(100, ' ') + "".PadLeft(97, '0') + ((char)3).ToString();
                    sp.Write(strPatInfo);
                    System.Threading.Thread.Sleep(1000);
                }
            }
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\logfile.txt");
            sw.WriteLine("dt: " + DateTime.Now.ToString() + " " + "SendPatientInformation " + ex.Message);
            sw.Close();
        }
        finally
        { }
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
    public void PatientInfo(DataTable dtTestReq, out string PatientName, out string PatientNumber, out string PatientAge, out string PatientSex, out string PatientDOB)
    {
        string[] strAge = new string[] { };
        PatientName = "";
        PatientNumber = "";
        PatientAge = "";
        PatientSex = "";
        PatientDOB = "";
        try
        {
            PatientAge = dtTestReq.Rows[0]["Age"].ToString();
            PatientSex = dtTestReq.Rows[0]["Sex"].ToString();

            if (PatientAge != null && PatientAge != "")
            {
                strAge = PatientAge.Split(' ');
                PatientAge = strAge[0].Trim();
                int Year = Convert.ToInt32(PatientAge);
                PatientDOB = ((Convert.ToInt32(DateTime.Now.Year)) - Year).ToString();
                PatientDOB = PatientDOB + DateTime.Now.ToString("MMdd");
            }
            else
            {
                PatientDOB = DateTime.Now.ToString("MM/dd/yyyy");
            }
        
            #region DataFectching

            PatientName = dtTestReq.Rows[0]["Name"].ToString().Replace(".", " ");

            if (PatientName.Trim().Length > 20)
            {
                PatientName = PatientName.Substring(0, 20);
            }

            #endregion
        }
        catch (Exception excp)
        {
        }
    }
}