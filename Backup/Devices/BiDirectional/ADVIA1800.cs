using System;
using System.Data;
using System.IO.Ports;
using System.Net;

/// <summary>
/// Summary description for Class1
/// </summary>
public class ADVIA1800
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
    #endregion
    public ADVIA1800(MIFSerialPort sp)
    {

    }
    System.IO.StreamWriter sw;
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
                        if (PatIDArray != null)
                        {
                            eot = 1;
                            sp.Write(((char)5).ToString());
                        }
                        break;
                    case (char)23:
                        sp.Write(((char)6).ToString());
                        
                        LI_ETBstring = strDataReceived.Substring(1, strDataReceived.Length - 1);
                        if (LI_ETBstring.Substring(0, 1) == "Q")
                        {
                            if (LI_SaveString != null)
                            {
                                LI_ETBstring = LI_ETBstring.Substring(9, LI_ETBstring.Length - 9);
                            }
                        }
                        else if (LI_ETBstring.Substring(0, 1) == "R")
                        {
                            if (LI_SaveString != null)
                            {
                                LI_ETBstring = LI_ETBstring.Substring(95, LI_ETBstring.Length - 95);
                            }
                        }
                            LI_SaveString = LI_SaveString + LI_ETBstring;
                        LI_ETBstring = null;
                        strDataReceived = null;
                        break;
                    case (char)3:

                        sp.Write(((char)6).ToString());
                        LI_ETBstring = strDataReceived.Substring(1, strDataReceived.Length - 1);
                        if (LI_SaveString != null )
                        {
                            if (LI_ETBstring.Substring(0, 1) == "R")
                                LI_ETBstring = LI_ETBstring.Substring(46, LI_ETBstring.Length - 46);
                            else if (LI_ETBstring.Substring(0, 1) == "Q")
                                LI_ETBstring = LI_ETBstring.Substring(9, LI_ETBstring.Length - 9);
                        }
                            LI_SaveString = LI_SaveString + LI_ETBstring;
                        SaveData(LI_SaveString, sp);
                        strDataReceived = null;
                        LI_SaveString = null;
                        LI_ETBstring = null;

                        break;
                    case (char)6:
                        if (eot == 1 && PatIDArray != null)
                        {
                            SendTest(sp);
                            PatIDArray = null;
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
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\logfile.txt");
            sw.WriteLine(DateTime.Now + " : Query : " + ex.Message);
            sw.Close();
        }

    }
    public void SaveData(string str, MIFSerialPort sp)
    {

        string[] parray = new string[] { };
        string[] warray = new string[] { };
        string[] sarray = new string[] { };
        string[] tarray = new string[] { };
        string SplitStr = null;

        //Q 010103014201881601  14201922101  14201922201   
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
                            break;
                        case "R":
                            LI_InterfaceStatus = 5;
                            //warray = sarray[j].Split('|');
                            objMachineOutput.LIMO_LabID = sarray[j].Substring(25, 13).Trim();
                            SplitStr = sarray[j].Substring(95, sarray[j].Length - 95);
                            int m = 0;
                            for (int k = 0; k <= ((SplitStr.Length) / 19) - 1; k++)
                            {
                                string strTempResults = null;
                                strTempResults = SplitStr.Substring(m, 19).ToString();
                                objMachineOutput.LIMT_TestID = strTempResults.Substring(0, 3).ToString().Trim();
                                objMachineOutput.LIMO_Results = strTempResults.Substring(4, 11).ToString().Replace("h", "").Replace("i", "").Replace("d", "").Replace("H", "").Replace("R", "").Trim();
                                objMachineOutput.LIMO_Alarm = ".";
                                objMachineOutput.LIMM_NAME = sp.MachineName;
                                objMachineOutput.LIMM_ID = sp.MachineID;
                                objMachineOutput.LIMO_CreatedDttm = String.Format("{0:MM-dd-yyyy HH:mm:ss}", DateTime.Now);
                                objMachineOutput.LIMO_Direction = "BIDIRECTIONAL";
                                if (objMachineOutput.LIMO_Results.Contains("/") || objMachineOutput.LIMO_Results.ToString().Trim() == "")
                                {

                                }
                                else
                                {
                                    objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                }
                                m = m + 19;
                            }
                            sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;
                            break;
                        case "Q":
                            //Q 010103014201881601  14201922101  14201922201   
                            LI_InterfaceStatus = 4;
                            SplitStr = sarray[j].Substring(9, sarray[j].Length - 9);
                            int n = 0;
                            PatIDArray = new string[((SplitStr.Length) / 13)];
                            for (int l = 0; l <= ((SplitStr.Length) / 13) - 1; l++)
                            {
                                PatIDArray[l] = SplitStr.Substring(n, 13).Trim();
                                n = n + 13;
                            }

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
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\logfile.txt");
            sw.WriteLine(DateTime.Now + " : SaveData : " + ex.Message);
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
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\logfile.txt");
            sw.WriteLine(DateTime.Now + " : Check : " + ex.Message);
            sw.Close();
        }
    }
    public void SendTest(MIFSerialPort sp)
    {
        DataTable dtTestReq;
        string str;
        string strTestList = null;
        string PatientName = null;
        string sex = null;

        string PatientAge = null;
        string PatientSex = null;
        string PatientID = null;
        string PatientDOB = null;
        string PatientTestList = null;
        

        int FrameNumber = 0;

        try
        {
            dtTestReq = new DataTable();
            if (PatIDArray.Length > 0)
            {
                for (int upInt = 0; upInt <= PatIDArray.Length - 1; upInt++)
                {

                    QueryCalling QC = new QueryCalling();
                    dtTestReq = QC.GetPatientInfo(sp.MachineID, PatIDArray[upInt].Trim(),DAL.DBClient);


                    sp.DisplayString = "Order Sending for " + PatIDArray[upInt].Trim();
                    if (dtTestReq.Rows.Count > 0)
                    {

                        PatientInfo(dtTestReq, out PatientName, out PatientID, out PatientAge, out PatientSex, out PatientDOB, out PatientTestList);
                        //1O 0101013N041817851            MAHMOUDABDULAHA                 M 57         1.011  1M 10M 11M 12M 14M 17M  2M 20M 24M 26M  5M  6M  7M 

                        FrameNumber = (FrameNumber + 1) % 8;
                        str = Convert.ToString(FrameNumber) + "O 0101" + Convert.ToString(dtTestReq.Rows.Count).PadLeft(3, '0') + "N0" + PatIDArray[upInt].Trim().PadRight(13, ' ') + "".PadRight(7, ' ') + PatientName.PadRight(16, ' ') + "".PadRight(16, ' ');

                        //if (dtTestReq.Rows[0]["SampleId"].ToString().ToUpper() == "URINE" || PatIDArray[upInt].Trim().ToString().Contains("UR"))
                        //{
                        //    str = str + dtTestReq.Rows[0]["Sex"].ToString().ToUpper().Substring(0, 1) + dtTestReq.Rows[0]["AGE"].ToString().PadLeft(3, ' ') + "".PadRight(8, ' ') + " 1.021";
                        //}
                        //else
                        //{
                      
                            str = str + PatientSex.Substring(0, 1) + PatientDOB.PadLeft(3, ' ') + "".PadRight(8, ' ') + " 1.011";
                        //}
                        for (int intTestList = 0; intTestList <= dtTestReq.Rows.Count - 1; intTestList++)
                        {
                            strTestList = strTestList + dtTestReq.Rows[intTestList]["MachineTestID"].ToString().PadLeft(3, ' ') + "M";
                        }
                        strTestList = strTestList + " ";
                        str = str + strTestList + ((char)3).ToString(); ;
                        CheckSum(str);
                        sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                        LI_InterfaceStatus = 4;
                        LI_DispPatientID = PatIDArray[upInt].ToString();
                        System.Threading.Thread.Sleep(1000);

                        strTestList = "";
                        PatientName = "";
                        str = "";

                        sp.DisplayString = "Order Send for " + PatIDArray[upInt].Trim();
                    }
                }
                sp.Write(((char)4).ToString());
            }
            else
            {
                sp.Write(((char)4).ToString());

                strTestList = "";
                str = "";

            }

        }
        catch (Exception ex)
        {
            sp.Write(((char)4).ToString());

            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\logfile.txt");
            sw.WriteLine(DateTime.Now + " : SendTest : " + ex.Message);
            sw.Close();
        }
    }
    private int Asc(char p)
    {
        return Convert.ToInt32(((int)p).ToString());
    }

    public void PatientInfo(DataTable dtTestReq, out string PatientName, out string PatientNumber, out string PatientAge, out string PatientSex, out string PatientDOB, out string strTestList)
    {

        string[] strAge = new string[] { };

        PatientNumber = "";
        PatientAge = dtTestReq.Rows[0]["Age"].ToString();
        PatientSex = dtTestReq.Rows[0]["Sex"].ToString();

        strTestList = "";

        #region DataFectching


        strAge = dtTestReq.Rows[0]["Age"].ToString().Split(' ');
        PatientDOB = strAge[0].ToString();
        PatientName = dtTestReq.Rows[0]["Name"].ToString().Replace(".", "").Replace(",","");
        
        if (PatientName.Trim().Length > 16)
        {
            PatientName = PatientName.Substring(0, 16);
        }


        strTestList = "";        


        #endregion
    }

}