using System;
using System.Data;
using System.IO.Ports;
using System.Net;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

public class ACLELITEPRO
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
    DAL ObjDal;


    #endregion
    ClsMachineoutput objMachineOutput;
    StreamWriter sw;
    MIFSerialPort objSpTemp = new MIFSerialPort();
    Timer tmrAdvia;
    int intIsDataArriving = 0;
    public ACLELITEPRO(MIFSerialPort sp)
    {
    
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
                    case (char)3:
                        LI_ETBstring = strDataReceived.Substring(1, strDataReceived.Length - 1);
                        LI_SaveString = LI_SaveString + LI_ETBstring;
                        SaveData(LI_SaveString,sp);
                        sp.Write(((char)6).ToString());
                        strDataReceived = null;
                        strDataReceived = null;
                        LI_SaveString = null;
                        break;
                    case (char)10:
                        sp.Write(((char)6).ToString());
                        break;
                    case (char)21:
                        sp.Write(((char)6).ToString());
                        break;

                    case (char)4:
                        if (LI_QPatientID != null)
                        {
                            eot = 1;
                            sp.Write(((char)5).ToString());
                        }
                        break;
                    case (char)6:
                        if (eot == 1 && LI_QPatientID.ToString() != null && LI_QPatientID.ToString() != "")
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
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\ElitePro_Error.Log");
            sw.WriteLine(DateTime.Now.ToString() + ": QueryManip : " + ex.Message);
            sw.Close();
        }
    }
    public void SaveData(string str, MIFSerialPort sp)
    {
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
                        case "O":
                            LI_InterfaceStatus = 3;
                            parray = sarray[j].Split('|');
                            if (parray[11] == "Q")
                            {
                                objMachineOutput.LIMO_IsQC = 1;
                            }
                            else
                            {
                                objMachineOutput.LIMO_IsQC = 0;
                            }
                            parray = parray[2].ToString().Split('^');
                            objMachineOutput.LIMO_LabID = parray[0].ToString().Trim();
                            LI_DispPatientID = parray[0].ToString();

                            break;
                        case "R":
                            LI_InterfaceStatus = 5;
                            warray = sarray[j].Split('|');
                            tarray = warray[2].ToString().Split('^');

                            objMachineOutput.LIMM_ID=sp.MachineID;
                            objMachineOutput.LIMM_NAME = sp.MachineName;
                            objMachineOutput.LIMT_TestID = tarray[3].ToString();
                            objMachineOutput.LIMO_Results = warray[3].ToString();
                            objMachineOutput.LIMO_Alarm = warray[4].ToString();
                            objMachineOutput.LIMO_Direction = "BIDIRECTIONAL";
                            objMachineOutput.LIMT_TestID = objMachineOutput.LIMT_TestID + objMachineOutput.LIMO_Alarm;
                            objMachineOutput.LIMO_CreatedDttm = warray[12].ToString();

                            objMachineOutput.MachineOutputManipulation(DAL.DBClient);

                            break;
                        case "P":
                            LI_InterfaceStatus = 2;
                            break;
                        case "C":
                            LI_InterfaceStatus = 2;

                            break;
                        case "Q":
                            LI_QPatientID = "";
                            LI_InterfaceStatus = 4;
                            parray = str.Split('|');

                            parray = parray[2].Split('^');
                            LI_QPatientID = parray[1].ToString().Trim();
                            LI_DispPatientID = LI_QPatientID.ToString().Trim();
                            break;
                        case "L":
                            LI_InterfaceStatus = 6;
                            if (LI_QPatientID == null)
                            {
                                LI_DispPatientID = objMachineOutput.LIMO_LabID.ToString();
                            }
                            break;

                        default:
                            break;
                    };
                }
            }
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\ElitePro_Error.Log");
            sw.WriteLine(DateTime.Now.ToString() + ": SaveData : " + ex.Message);
            sw.Close();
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
        CheckSumValue = x;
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

            DataTable dtTestReq = new DataTable();
            QueryCalling QC = new QueryCalling();
            dtTestReq = QC.GetPatientInfo(sp.MachineID, LI_QPatientID, DAL.DBClient);

            if (dtTestReq.Rows.Count > 0)
            {
                PatientInfo(dtTestReq, out PatientName, out PatientID, out PatientAge, out PatientSex, out PatientDOB, out PatientTestList);
                string Date = String.Format("{0:yyyyMMddHHmmss}", DateTime.Now);

                int z = 1;
                frameNumber = (frameNumber + 1) % 8;
                
                str = Convert.ToString(frameNumber) + "H|\\^&||||||||ACL9000||P|1|" + DateTime.Now.ToString("yyyyMMddhhmmss") + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                
                frameNumber = (frameNumber + 1) % 8;
                
                str = Convert.ToString(frameNumber) + "P|1||" + PatientID + "||" + PatientName.ToString().Trim() + "^^^^||" + PatientDOB + "|" + PatientSex + "|||||||||||||||||||||||||||" + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);

                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                

                bool PTFlg = false;
                bool APTTFlg = false;

                List<string> strTestList1 = new List<string>();
                for (int i = 0; i <= dtTestReq.Rows.Count - 1; i++)
                {

                    if ( dtTestReq.Rows[i]["MachineTestID"].ToString().Contains("0009"))
                    {
                        PTFlg = true;
                    }
                    else if ( dtTestReq.Rows[i]["MachineTestID"].ToString().Contains("084"))
                    {
                        APTTFlg = true;
                    }

                }
                int k = 0;
                if (PTFlg)
                {
                    k = k + 1;
                    frameNumber = (frameNumber + 1) % 8;
                    str = Convert.ToString(frameNumber) + "O|" + (k) + "|" + strPatientid + "||^^^009|||||||||||^|||||||||||O||||||" + ((char)13).ToString() + ((char)3).ToString();

                    CheckSum(str);
                    sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                }
                if (APTTFlg)
                {
                    k = k + 1;

                    frameNumber = (frameNumber + 1) % 8;
                    str = Convert.ToString(frameNumber) + "O|" + (k) + "|" + strPatientid + "||^^^084|||||||||||^|||||||||||O||||||" + ((char)13).ToString() + ((char)3).ToString();

                    CheckSum(str);
                    sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());

                }

                frameNumber = (frameNumber + 1) % 8;
                z = z + 1;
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
                sp.Write(((char)4).ToString());
                LI_QPatientID = null;
                eot = 0;
                str = "";
            }

        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\ElitePro_Error.Log");
            sw.WriteLine(DateTime.Now.ToString() + ": SendTest : " + ex.Message);
            sw.Close();
        }
    }
    private int Asc(char p)
    {
        return Convert.ToInt32(((int)p).ToString());
    }
    public void PatientInfo(DataTable dtTestReq, out string PatientName, out string PatientNumber, out string PatientAge, out string PatientSex, out string PatientDOB, out string strTestList)
    {
        PatientName = "";
        PatientNumber = "";
        PatientAge = "";
        PatientDOB = "";
        PatientSex = "";
        strTestList = "";

        try
        {
            string[] strAge = new string[] { };
            PatientNumber = "";
            PatientAge = dtTestReq.Rows[0]["Age"].ToString();
            strAge = PatientAge.Split(' ');
            PatientAge = strAge[0].Trim();
            int Year = Convert.ToInt32(PatientAge);
            PatientDOB = ((Convert.ToInt32(DateTime.Now.Year)) - Year).ToString();
            //PatientDOB = PatientDOB + "" + DateTime.Now.Month + "" + DateTime.Now.Date.ToString();
            //PatientDOB = DateTime.Now.ToString("MM") + "/" + DateTime.Now.ToString("dd") + "/" + PatientDOB;
            PatientDOB = PatientDOB + DateTime.Now.ToString("MM") + DateTime.Now.ToString("dd");
            PatientSex = dtTestReq.Rows[0]["Sex"].ToString();
            strTestList = "";
            string Sex = dtTestReq.Rows[0]["Sex"].ToString();
            PatientName = dtTestReq.Rows[0]["Name"].ToString().Replace(".", " ");
            if (PatientName.Trim().Length > 20)
            {
                PatientName = PatientName.Substring(0, 20);
            }

            #region DataFectching

            if (PatientName.Trim().Length > 20)
            {
                PatientName = PatientName.Substring(0, 20);
            }
            #endregion

        }
        catch (Exception excp)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\ElitePro_Error.Log");
            sw.WriteLine(DateTime.Now.ToString() + ": PatientInfo : " + excp.Message);
            sw.Close();
        }
    }

}
