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
using System.IO;

class RESPONSE910
{
    #region "Variable Declaration"
    static string strDataReceived = null;
    static string strETBstring = null;
    static string strCHKstring = null;
    static string QPatientID = null;
    static string RPatientID = null;
    static string strSaveString = null;
    static string CResults = null;
    static int eot = 0;
    char sendChar = '0';
    long CheckSumValue;
    int intStatus = 0;
    string strDispPatientid = null;
    string SumValue = null;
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
    public static string LI_CmdResult
    {
        set
        {
            CResults = value;
        }
        get
        {
            return CResults;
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

    public static string LI_CHKstring
    {
        set
        {
            strCHKstring = value;
        }
        get
        {
            return strCHKstring;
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

    DAL objDAL;
    ClsMachineoutput objMachineOutput;
    StringBuilder sb;
    StreamWriter sw;
    int frameNumber = 0;
    #endregion


    public RESPONSE910(MIFServer sp)
    {
        objMachineOutput = new ClsMachineoutput();
        objDAL = new DAL();
    }

    public void QueryManipulation(string strReceived, MIFServer sp)
    {
        char chrReceive;

        try
        {
            //  intIsDataArriving = 0;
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

                        //LI_CHKstring = strReceived.ToString();
                        //string MachineChkSum = LI_CHKstring.Substring(LI_CHKstring.Length - 4, 2);
                        //string Data = strReceived.Substring(1, strReceived.Length - 5);
                        //string ChkSumData = Data;
                        //CheckSum(ChkSumData);
                        //string ChkSum = CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2);
                        //if (MachineChkSum == ChkSum)
                        //{
                        LI_ETBstring = strDataReceived.Substring(1, strDataReceived.Length - 1);
                        LI_SaveString = LI_SaveString + LI_ETBstring;
                        SaveData(LI_SaveString, sp);
                        sp.Write(((char)6).ToString());
                        strDataReceived = null;
                        strDataReceived = null;
                        LI_SaveString = null;
                        //}
                        //else
                        //{
                        //    sp.Write(((char)21).ToString());
                        //    strDataReceived = null;
                        //    strDataReceived = null;
                        //    LI_SaveString = null;
                        //}
                        break;
                    case (char)21:
                        sp.Write(((char)5).ToString());
                        break;
                    case (char)4:

                        if (LI_QPatientID != null)
                        {
                            eot = 1;
                            sp.Write(((char)5).ToString());
                        }
                        break;
                    case (char)6:

                        if (LI_QPatientID != null)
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
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\QuerymaniError.txt");
            sw.WriteLine(DateTime.Now.ToString() + "QueryManip()" + ex.StackTrace);
            sw.Close();
        }

    }
    public void SendTest(string Patientid, MIFServer sp)
    {
        DataTable dtTestReq;
        string str = null;
        string strTestList = null;
        string PatientName = null;
        string PatientSex = null;
        string PatientDOB = null;

        objDAL = new DAL();
        try
        {
            QueryCalling QC = new QueryCalling();
            dtTestReq = QC.GetPatientInfo(sp.MachineID, Patientid, DAL.DBClient);

            if (dtTestReq.Rows.Count > 0)
            {
                switch (eot)
                {
                    case 1: // Header Record

                        frameNumber = 1;                      //H|\^&|||ABL725^ICU^||||||Operators comment||1|19981021135650
                        str = (frameNumber).ToString() + @"H|\^&|||DiasysTech^R910^1|||||DiasysTech^R910^491419||P|E1394-97|" + ((char)13).ToString() + ((char)3).ToString();
                        CheckSum(str);
                        sp.Write(((char)2).ToString() + str + SumValue + ((char)13).ToString() + ((char)10).ToString());
                        eot++;
                        break;
                    case 2: // Patient Record
                        PatientName = dtTestReq.Rows[0]["Name"].ToString().Replace(" ", "").Replace(".", "").Replace("Mr", "").Replace("Mrs", "").Trim().ToUpper();
                        if (PatientName.Length > 15)
                        {
                            PatientName = PatientName.Substring(0, 15);
                        }   
                        PatientDOB = dtTestReq.Rows[0]["DOB"].ToString().Trim();
                        PatientSex = dtTestReq.Rows[0]["Sex"].ToString().Substring(0, 1).ToUpper().Trim();
                        frameNumber = (frameNumber + 1) % 8;
                        //2P|1||                                               2||BOND^JAMES             ||19770526         |M      |||||<CR><ETX>
                        str = (frameNumber).ToString() + "P|1||||" + PatientName + "^||19680311|" + PatientSex + "|||||||||||||||||" + ((char)13).ToString() + ((char)3).ToString();
                        CheckSum(str);
                        sp.Write(((char)2).ToString() + str + SumValue + ((char)13).ToString() + ((char)10).ToString());
                        eot++;
                        break;
                    case 3: // Order Recrod
                        for (int k = 0; k <= dtTestReq.Rows.Count - 1; k++)
                        {
                            strTestList += "^^^" + dtTestReq.Rows[k]["MachineTestID"].ToString().Trim() + "\\";
                        }

                        if (strTestList != null)
                        {
                            strTestList = strTestList.Substring(0, strTestList.Length-1 );
                        }
                        frameNumber = (frameNumber + 1) % 8;
                        //3O|1|289645146                                 ||^^^DIF|R|20150323160111                                                      |||||N||||||||||||||Q|||||<CR><ETX>
                        str = (frameNumber).ToString() + "O|1|" + Patientid.ToString().Trim() + "||" + strTestList + "|||||||||||||||||||||O" + ((char)13).ToString() + ((char)3).ToString();
                        CheckSum(str);
                        sp.Write(((char)2).ToString() + str + SumValue + ((char)13).ToString() + ((char)10).ToString());
                        eot++;
                        break;
                    case 4: // Termination Record
                        frameNumber = (frameNumber + 1) % 8;
                        //4L|1|<CR><ETX>
                        str = (frameNumber).ToString() + "L|1|N" + ((char)13).ToString() + ((char)3).ToString();
                        CheckSum(str);
                        sp.Write(((char)2).ToString() + str + SumValue + ((char)13).ToString() + ((char)10).ToString());
                        eot++;
                        break;
                    case 5: // 
                        sp.Write(((char)4).ToString());
                        eot = 0;
                        Patientid = null;
                        LI_QPatientID = null;
                        break;
                }
            }
        }
        catch (Exception ex)
        {
            StreamWriter sw;
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\SendTestError.txt");
            sw.WriteLine(DateTime.Now.ToString() + "SendTest:" + ex.Message);
            sw.Close();
        }
    }
    public void SaveData(string str, MIFServer sp)
    {
        string[] parray = new string[] { };
        string[] warray = new string[] { };
        string[] sarray = new string[] { };
        string[] tarray = new string[] { };
        string[] qarray = new string[] { };
        string[] carray = new string[] { };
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
                        case "O":
                            LI_InterfaceStatus = 3;
                            parray = sarray[j].Split('|');
                            parray = parray[2].ToString().Split('^');
                            objMachineOutput.LIMO_LabID = parray[0].ToString().Trim();
                            LI_DispPatientID = parray[0].ToString();
                            break;
                        case "R":

                            LI_InterfaceStatus = 5;
                            warray = sarray[j].Split('|');
                            tarray = warray[2].ToString().Split('^');
                            tarray = tarray[3].ToString().Split('+');
                            objMachineOutput.LIMM_NAME = sp.MachineName;
                            objMachineOutput.LIMT_TestID = tarray[0].Trim().ToString();
                            objMachineOutput.LIMO_Results = warray[3].Trim().ToString();
                            objMachineOutput.LIMO_Alarm = ".";
                            objMachineOutput.LIMO_Direction = "BIDIRECTIONAL";
                            objMachineOutput.LIMM_ID = sp.MachineID;

                            if (objMachineOutput.LIMT_TestID != string.Empty)
                            {
                                objMachineOutput.MachineOutputManipulation(DAL.DBClient);

                                sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;
                            }
                            StreamWriter sw;
                            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\LIMO_Results.txt");
                            sw.WriteLine("Sample No : " + objMachineOutput.LIMO_LabID + " Test ID : " + objMachineOutput.LIMT_TestID + " Results : " + objMachineOutput.LIMO_Results);
                            sw.Close();


                            break;
                        case "Q":
                            LI_InterfaceStatus = 4;
                            LI_QPatientID = "";
                            parray = str.Split('|');
                            parray = parray[2].Split('^');
                            LI_QPatientID = parray[1].ToString().Trim();
                            LI_DispPatientID = LI_QPatientID.ToString().Trim();
                            sp.DisplayString = "Query Received :" + LI_DispPatientID;
                            break;
                        case "L":
                            LI_InterfaceStatus = 6;
                            break;
                        case "C":
                            warray = sarray[j].Split('|');
                            if (warray[3] != "TS_OK")
                            {
                                tarray = warray[3].Split(' ');
                                objMachineOutput.LIMT_TestID = tarray[6].Replace(".", "").Trim().ToString().ToUpper();
                                objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;
                                System.IO.StreamWriter swr;
                                swr = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\LIMO_Results.txt");
                                swr.WriteLine("Sample No : " + objMachineOutput.LIMO_LabID + " Test ID : " + objMachineOutput.LIMT_TestID + " Results : " + objMachineOutput.LIMO_Results);
                                swr.Close();
                            }
                            break;

                    }
                }
            }
        }
        catch (Exception ex)
        {
            System.IO.StreamWriter sw;
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\SaveDataError.txt");
            sw.WriteLine("Dt:" + DateTime.Now.ToString() + "SaveData:" + ex.Message);
            sw.Close();
        }

    }

    private int Asc(char p)
    {
        return Convert.ToInt32(((int)p).ToString());
    }
    public void CheckSum(string st)
    {
        int x;
        x = 0;
        string CheckSumString = null;
        SumValue = null;
        try
        {
            x = 0;
            for (int i = 0; i <= st.Length - 1; i++)
            {
                x = x + Asc(Convert.ToChar(st.Substring(i, 1).ToString()));
            }
            CheckSumValue = x;
            if (CheckSumValue < 12)
            {
                CheckSumString = 0 + "" + CheckSumValue.ToString("X");
            }
            else
            {
                CheckSumString = CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2);
            }
            SumValue = CheckSumString.ToString();
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\ChecksumError.txt");
            sw.WriteLine(string.Format("{0:ddMMyyyy hhmmss tt}", System.DateTime.Now) + " : CheckSum : " + ex.Message);
            sw.Close();
        }
    }


}