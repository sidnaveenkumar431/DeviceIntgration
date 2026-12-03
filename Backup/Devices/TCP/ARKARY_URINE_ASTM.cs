using System;
using System.Collections.Generic;
using System.Text;
using System.IO.Ports;
using System.Net;
using System.Data;
using System.Windows.Forms;

class ARKARY_URINE_ASTM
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
    ClsMachineoutput objMachineOutput;
    DAL objDAL;
    #endregion
    static string OrderString;
    string[] sarray1 = new string[] { };
    System.IO.StreamWriter sw;
    MIFSerialPort objSpTemp = new MIFSerialPort();
    Timer tmrAdvia;
    int intIsDataArriving = 0;
    double result;
    public ARKARY_URINE_ASTM(MIFSerialPort sp)
    {
        objMachineOutput = new ClsMachineoutput();
        objDAL = new DAL();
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
                    case (char)5:
                        sp.Write(((char)6).ToString());
                        break;
                    case (char)2:
                        strDataReceived = null;
                        break;
                    case (char)4:
                        if ((LI_QPatientID) != null)
                        {
                            eot = 1;
                            sp.Write(((char)5).ToString());
                        }
                        break;
                    case (char)6:
                        if ((eot == 1) && (LI_QPatientID != null))
                        {
                            SendTest(LI_QPatientID, sp);
                            eot = 0;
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
                        strDataReceived = null;
                        LI_SaveString = null;
                        break;
                    case (char)21:
                        sp.Write(((char)5).ToString());
                        break;
                    default:
                        strDataReceived = strDataReceived + chrReceive;
                        break;
                }
            }
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Urisys1800_Error.txt");
            sw.WriteLine(DateTime.Now.ToString() + "QueryManip() " + ex.Message);
            sw.Close();
        }
    }
    public void SaveData(string str, MIFSerialPort sp)
    {
        string[] parray = new string[] { };
        string[] warray = new string[] { };
        string[] sarray = new string[] { };
        string[] tarray = new string[] { };
        string[] rarray = new string[] { };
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
                            warray = sarray[j].Split('|');
                            tarray = warray[2].Split('^');
                            objMachineOutput.LIMM_ID = sp.MachineID;
                            objMachineOutput.LIMM_NAME = sp.MachineName;
                            objMachineOutput.LIMT_TestID = tarray[4].Trim();
                            objMachineOutput.LIMO_Results = warray[3].Replace('^',' ').Trim();
                            objMachineOutput.LIMO_Alarm = ".";// warray[6].Trim();
                            objMachineOutput.LIMO_Units = ".";// warray[4].Trim();
                            objMachineOutput.LIMO_Direction = "UNIDIRECTIONAL";
                            if (objMachineOutput.LIMT_TestID == "COND._RESEARCH")
                            {
                                objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                //result = Convert.ToDouble(objMachineOutput.LIMO_Results) * 0.18;
                                //objMachineOutput.LIMO_Results = Convert.ToString(result);
                                //objMachineOutput.LIMT_TestID = objMachineOutput.LIMT_TestID + "_C";
                                //objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                            }
                            else if (objMachineOutput.LIMT_TestID == "X'TAL_RESEARCH")
                            {
                                objMachineOutput.LIMT_TestID = objMachineOutput.LIMT_TestID.Replace("\'", "");
                                objMachineOutput.MachineOutputManipulation(DAL.DBClient);

                                objMachineOutput.LIMT_TestID = objMachineOutput.LIMT_TestID + "_C";
                                result = Convert.ToDouble(objMachineOutput.LIMO_Results) * 0.18;
                                objMachineOutput.LIMO_Results = Convert.ToString(result);
                                objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                            }
                            else if (objMachineOutput.LIMT_TestID == "YLC_RESEARCH")
                            {
                                objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                result = Convert.ToDouble(objMachineOutput.LIMO_Results) * 0.18;
                                objMachineOutput.LIMO_Results = Convert.ToString(result);
                                objMachineOutput.LIMT_TestID = objMachineOutput.LIMT_TestID + "_C";
                                objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                            }
                            else if (objMachineOutput.LIMT_TestID == "MUCUS_RESEARCH")
                            {
                                objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                result = Convert.ToDouble(objMachineOutput.LIMO_Results) * 0.18;
                                objMachineOutput.LIMO_Results = Convert.ToString(result);
                                objMachineOutput.LIMT_TestID = objMachineOutput.LIMT_TestID + "_C";
                                objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                            }
                            else if (objMachineOutput.LIMT_TestID == "SPERM_RESEARCH")
                            {
                                objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                result = Convert.ToDouble(objMachineOutput.LIMO_Results) * 0.18;
                                objMachineOutput.LIMO_Results = Convert.ToString(result);
                                objMachineOutput.LIMT_TestID = objMachineOutput.LIMT_TestID + "_C";
                                objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                            }
                            else if ((!objMachineOutput.LIMT_TestID.Contains("_")))
                            {
                                objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                switch (objMachineOutput.LIMT_TestID)
                                {
                                    case "WBC":
                                        result = Convert.ToDouble(objMachineOutput.LIMO_Results) * 0.18;
                                        objMachineOutput.LIMO_Results = Convert.ToString(result);
                                        objMachineOutput.LIMT_TestID = "WBC-HPF";
                                        objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                        break;
                                    case "RBC":
                                        result = Convert.ToDouble(objMachineOutput.LIMO_Results) * 0.18;
                                        objMachineOutput.LIMO_Results = Convert.ToString(result);
                                        objMachineOutput.LIMT_TestID = "RBC-HPF";
                                        objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                        break;
                                    case "EC":
                                        result = Convert.ToDouble(objMachineOutput.LIMO_Results) * 0.18;
                                        objMachineOutput.LIMO_Results = Convert.ToString(result);
                                        objMachineOutput.LIMT_TestID = "EC-HPF";
                                        objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                        break;
                                    case "CAST":
                                        result = Convert.ToDouble(objMachineOutput.LIMO_Results) * 2.9;
                                        objMachineOutput.LIMO_Results = Convert.ToString(result);
                                        objMachineOutput.LIMT_TestID = "CAST-LPF";
                                        objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                        break;
                                    case "BACT":
                                        result = Convert.ToDouble(objMachineOutput.LIMO_Results);
                                        if (result <= 1)
                                        {
                                            objMachineOutput.LIMO_Results = "Absent";
                                        }
                                        else if (result > 1 && result <= 10)
                                        {
                                            objMachineOutput.LIMO_Results = "Present(1+)";
                                        }
                                        else if (result > 10 && result <= 100)
                                        {
                                            objMachineOutput.LIMO_Results = "Present(2+)";
                                        }
                                        else if (result > 100 && result <= 1000)
                                        {
                                            objMachineOutput.LIMO_Results = "Present(3+)";
                                        }
                                        else if (result > 1000 && result <= 9999)
                                        {
                                            objMachineOutput.LIMO_Results = "Present(4+)";
                                        }
                                        else
                                        {
                                            objMachineOutput.LIMO_Results = "Present(5+)";
                                        }
                                        objMachineOutput.LIMT_TestID = "BACT2";
                                        objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                        break;

                                    default:

                                        break;
                                }
                            }
                            sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;

                            break;
                        case "O":
                            parray = sarray[j].Split('|');
                            warray = parray[3].Split('^');
                            objMachineOutput.LIMO_LabID = warray[2].Trim();
                            break;
                        case "Q":
                            parray = sarray[j].Split('|');
                            tarray = parray[2].ToString().Split('^');
                            OrderString = parray[2];
                            LI_QPatientID = tarray[2].ToString().Trim();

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
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Arkarayerror.txt");
            sw.WriteLine(DateTime.Now.ToString() + "SaveData " + ex.Message);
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
             //   PatientInfo(dtTestReq, out PatientName, out PatientID, out PatientAge, out PatientSex, out PatientDOB, out PatientTestList);
                try
                {
                    string[] strAge = new string[] { };

                    PatientAge = dtTestReq.Rows[0]["Age"].ToString();
                    PatientSex = dtTestReq.Rows[0]["Sex"].ToString().Substring(0, 1).ToUpper();
                    PatientID = dtTestReq.Rows[0]["PatientID"].ToString();



                    strAge = dtTestReq.Rows[0]["Age"].ToString().Split(' ');

                    PatientName = dtTestReq.Rows[0]["Name"].ToString().Replace(".", " ");

                    if (PatientName.Trim().Length > 20)
                    {
                        PatientName = PatientName.Substring(0, 20);
                    }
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

                }
                catch (Exception ex) 
                {
                    sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\_Error.Log");
                    sw.WriteLine(DateTime.Now.ToString() + ": SendTest : " + ex.Message);
                    sw.Close();

                }

                frameNumber = (frameNumber + 1) % 8;
                str = Convert.ToString(frameNumber) + @"H|\^&|||||||||||E1394-97" + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(500);

                frameNumber = (frameNumber + 1) % 8;
                str = Convert.ToString(frameNumber) + "P|1|||" + PatientID + "|^" + PatientName + "^||" + PatientDOB + "|" + PatientSex + "|||||^||||||||||||^^^" + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(500);

                frameNumber = (frameNumber + 1) % 8;
                str = Convert.ToString(frameNumber) + @"O|1|" + OrderString + @"||^^^^RBC\^^^^WBC\^^^^EC\^^^^CAST\^^^^BACT||" + DateTime.Now.ToString("yyyyMMddhhmmss") + "|||||N||||||||||||||Q" + ((char)13).ToString() + ((char)3).ToString();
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
                frameNumber = (frameNumber + 1) % 8;
                str = Convert.ToString(frameNumber) + @"H|\^&|||||||||||E1394-97" + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(500);

                frameNumber = (frameNumber + 1) % 8;
                str = Convert.ToString(frameNumber) + "P|1|||00000|^ORDER_NOT_AVAILABLE^||19901010|U|||||^||||||||||||^^^" + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(500);

                frameNumber = (frameNumber + 1) % 8;
                str = Convert.ToString(frameNumber) + @"O|1|" + OrderString + @"||^^^^RBC\^^^^WBC\^^^^EC\^^^^CAST\^^^^BACT||" + DateTime.Now.ToString("yyyyMMddhhmmss") + "|||||N||||||||||||||Q" + ((char)13).ToString() + ((char)3).ToString();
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
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\E411_Error.Log");
            sw.WriteLine(DateTime.Now.ToString() + ": SendTest : " + ex.Message);
            sw.Close();
        }
    }
    public void PatientInfo(DataTable dtTestReq, out string PatientName, out string PatientID, out string PatientAge, out string PatientSex, out string PatientDOB, out string strTestList)
    {

        string[] strAge = new string[] { };

        PatientAge = dtTestReq.Rows[0]["Age"].ToString();
        PatientSex = dtTestReq.Rows[0]["Sex"].ToString().Substring(0, 1).ToUpper();
        PatientID = dtTestReq.Rows[0]["PatientID"].ToString();
        strTestList = "";



        strAge = dtTestReq.Rows[0]["Age"].ToString().Split(' ');

        PatientName = dtTestReq.Rows[0]["Name"].ToString().Replace(".", " ");

        if (PatientName.Trim().Length > 20)
        {
            PatientName = PatientName.Substring(0, 20);
        }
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
            throw ex;
        }
    }
    private int Asc(char p)
    {
        return Convert.ToInt32(((int)p).ToString());
    }
}
