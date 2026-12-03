using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net.Sockets;
using System.IO;
using System.Data;

class SYS200PRO
{
    // string strETB = null;
    ASCIIEncoding asen = new ASCIIEncoding();
    static string strDataReceived = null;
    static string QPatientID = null;
    static string RPatientID = null;
    static string QResponseData = null;
    int eot = 0;
    char sendChar = '0';
    long CheckSumValue;
    bool boolETB;
    private static string strLI_SaveString;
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
    static string strETBstring = null;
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
    string SendMsg;
    static string MsgType;
    static string MsgId;
    ClsMachineoutput objMachineOutput;
    DAL objDAL;
    public SYS200PRO(MIFServer server)
    {
        objMachineOutput = new ClsMachineoutput();
        objDAL = new DAL();
    }
    StreamWriter sw;
    public void QueryManipulation(string strReceived, MIFServer sp)
    {
        char chrReceive;
        try
        {
          
            for (int i = 0; i <= strReceived.Length - 1; i++)
            {
                chrReceive = Convert.ToChar(strReceived.Substring(i, 1));
                switch (chrReceive)
                {
                    case (char)11:
                        boolETB = false;
                        strDataReceived = null;
                        break;
                    case (char)32:
                        //boolETB = false;
                        //strDataReceived = null;
                        break;
                    case (char)63:
                        // boolETB = false;
                        //strDataReceived = null;
                        break;
                    case (char)155:
                        // boolETB = false;
                        // strDataReceived = null;
                        break;
                    case (char)28:

                        SaveData(strDataReceived, sp);

                        switch (MsgType)
                        {
                            case "ORU^R01":
                                SendMsg = @"MSH|^~\&|||Mindray|BS-380|" + DateTime.Now.ToString("yyyyMMddhhmmss") + "||ACK^R01|" + MsgId + "|P|2.3.1||||0||ASCII|||" + (char)13;
                                //           MSA|AA|" + sMSGID +"||||0|
                                SendMsg += @"MSA|AA|" + MsgId + "|Message accepted|||0|" + (char)13;
                                SendMsg = Convert.ToChar(11).ToString() + SendMsg + Convert.ToChar(28).ToString() + Convert.ToChar(13).ToString();
                                sp.Write(SendMsg);
                                break;
                            case "QRY^Q02":
                                if (QResponseData != "")
                                {
                                    sp.Write(QResponseData);
                                    sp.DisplayString = " Order Send for " + QPatientID;
                                    QPatientID = null;
                                }
                                break;
                            default:
                                break;
                        }

                        strDataReceived = null;
                        strDataReceived = null;
                        LI_SaveString = null;
                        LI_ETBstring = null;

                        break;
                    default:

                        LI_DataReceived = LI_DataReceived + chrReceive;

                        break;
                }
            }

        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_Log_MediInterface.log");
            sw.WriteLine(DateTime.Now + " : QueryManip : " + ex.Message);
            sw.Close();

        }

    }
    public void SaveData(string strSTFReceivedText, MIFServer sp)
    {
        string[] sarray = null;
        string[] arrMSH = null;
        string[] arrPID = null;
        string[] arrOBR = null;
        string[] arrOBX = null;
        string[] arrTestID = null;
        string testresult = null;
        string[] arrQRD = null;
        string[] splitArray = null;
       // strSTFReceivedText = strSTFReceivedText.Replace(" ","");
//        strSTFReceivedText = strSTFReceivedText.Replace('\r', ' ').Replace('\n', ' ').Replace('', ' ').Replace('!', ' ').Replace(" ", String.Empty).ToString();
        strSTFReceivedText = strSTFReceivedText.Replace("\0", "");
        //strSTFReceivedText = strSTFReceivedText.Replace(' ', 'A');
        //strSTFReceivedText = strSTFReceivedText.Replace("A", "");
        //strSTFReceivedText = strSTFReceivedText.Replace(" ", String.Empty).ToString();

        sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Log_Me.log");
        sw.WriteLine(strSTFReceivedText.ToString());
        sw.Close();
        try
        {
            sarray = strSTFReceivedText.Split('\r');
            
            for (int i = 0; i <= sarray.Length - 1; i++)
            {
                if (sarray[i].Length > 1)
                {
                    switch (sarray[i].Substring(0, 3).Trim())
                    {
                        case "MSH":
                            arrMSH = sarray[i].Split('|');
                            MsgType = arrMSH[8];
                            MsgId = arrMSH[9];
                          
                            break;
                        case "PID":
                            arrPID = sarray[i].Split('|');
                            //objMachineOutput.LIMO_LabID = arrPID[1].Trim();
                            //objMachineOutput.LIMO_LabID = objMachineOutput.LIMO_LabID.Replace('_', '/');
                            //LI_DispPatientID = objMachineOutput.LIMO_LabID;

                            break;
                        case "OBR":
                            arrOBR = sarray[i].Split('|');
                            objMachineOutput.LIMO_LabID = arrOBR[2].ToString();
                          
                            break;
                        case "OBX":
                          
                            MsgType = "ORU^R01";
                            arrOBX = sarray[i].Split('|');
                            if (arrOBX[2] != "IS" && arrOBX[2] != "ST")
                            {
                                splitArray = arrOBX[3].Split('^');
                                //if (splitArray[1].Contains("Remark") || splitArray[1].Contains("Age") || splitArray[1].Contains("LYM#") || splitArray[1].Contains("EOS#") || splitArray[1].Contains("NEU#") || splitArray[1].Contains("BAS#") || splitArray[1].Contains("MON#") || splitArray[1].Contains("*LIC#") || splitArray[1].Contains("*ALY#"))
                                //    continue;
                               // LI_DispPatientID = objMachineOutput.LIMO_LabID;
                                objMachineOutput.LIMM_ID = sp.MachineID;
                                objMachineOutput.LIMM_NAME = sp.MachineName;
                                objMachineOutput.LIMO_Alarm = ".";
                                objMachineOutput.LIMO_Direction = "BIDIRECTIONAL";
                                testresult = arrOBX[4].ToString();
                                try
                                {
                                   // objMachineOutput.LIMO_Results = Convert.ToDouble(testresult).ToString();
                                }
                                catch (Exception ex)
                                {
                                    continue;
                                }
                                arrTestID = arrOBX[3].Split('^');
                                objMachineOutput.LIMT_TestID = arrTestID[0];
                                objMachineOutput.LIMO_Alarm = arrOBX[7].Trim();
                                objMachineOutput.LIMO_Units = arrOBX[5].Trim();
                                objMachineOutput.LIMO_Results = testresult;
                                objMachineOutput.MachineOutputManipulation(DAL.DBClient);

                               // LI_DispPatientID = objMachineOutput.LIMO_LabID;
                                //LI_InterfaceStatus = 4;
                                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\SaveData.log");
                                sw.WriteLine(DateTime.Now + " : SaveData : " + objMachineOutput.LIMO_LabID + " :" + objMachineOutput.LIMT_TestID + " :" + objMachineOutput.LIMO_Results);
                                sw.Close();
                                // SendMsg = ((char)11 + "MSH|^~\\&|LIS||||" + DateTime.Now.ToString("yyyyMMddhhmmss") + "||ACK^R01|" + MsgId + "|P|2.3.1||||||UNICODE" + (char)13 + "MSA|AA|" + MsgId + (char)13 + (char)28 + (char)13);
                                //sp.Write(SendMsg);
                                sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;
                            }
                           
                            break;
                        case "QRD":
                            arrQRD = sarray[i].Split('|');
                            LI_QPatientID = arrQRD[8].ToString();

                            QResponseData = "";
                            DataTable dtTestReq = new DataTable();
                            QueryCalling QC = new QueryCalling();
                            dtTestReq = QC.GetPatientInfo(sp.MachineID, LI_QPatientID.Trim(), DAL.DBClient);
                            if (dtTestReq.Rows.Count != 0)
                            {
                                SendMsg = @"MSH|^~\&|||Mindray|BS-380|" + DateTime.Now.ToString("yyyyMMddhhmmss") + "||QCK^Q02|" + MsgId + "|P|2.3.1||||||ASCII|||" + (char)13;
                                SendMsg += @"MSA|AA|" + MsgId + "|Message accepted|||0|" + (char)13;
                                SendMsg += @"ERR|0|" + (char)13;
                                SendMsg += @"QAK|SR|OK|" + (char)13;
                                SendMsg = Convert.ToChar(11).ToString() + SendMsg + Convert.ToChar(28).ToString() + Convert.ToChar(13).ToString();
                                sp.Write(SendMsg);

                                sp.DisplayString = "Order Sending for " + LI_QPatientID;

                                string PatientName = null;
                                string PatientAge = null;
                                string PatientSex = null;
                                string PatientID = null;
                                string PatientDOB = null;
                                string PatientTestList = null;

                                PatientInfo(dtTestReq, out PatientName, out PatientID, out PatientAge, out PatientSex, out PatientDOB, out PatientTestList);

                                //StringBuilder sb = new StringBuilder();
                                SendMsg = "";
                                SendMsg += @"MSH|^~\&|||Mindray|BS-380|" + DateTime.Now.ToString("yyyyMMddhhmmss") + "||DSR^Q03|" + MsgId + "|P|2.3.1||||||ASCII|||" + (char)13;
                                SendMsg += @"MSA|AA|1||||0|" + (char)13;
                                SendMsg += @"ERR|0|" + (char)13;
                                SendMsg += @"QAK|SR|OK|" + (char)13;
                                SendMsg += @"QRD|" + DateTime.Now.ToString("yyyyMddhhmmss") + "|R|D|" + arrQRD[4].Trim() + "|||RD|" + QPatientID + "|OTH|||T|" + (char)13;
                                SendMsg += @"QRF|BS-380|" + DateTime.Now.ToString("yyyyMddhhmmss") + "|" + DateTime.Now.ToString("yyyyMddhhmmss") + "|||RCT|COR|ALL||" + (char)13;

                                //SendMsg += @"QAK|SR|" + QPatientID + "|" + (char)13;
                                //SendMsg += @"QRF|" + DateTime.Now.ToString("yyyyMMddhhmmss") + "|D|D|" + MsgId + "|||RD|" + QPatientID + "|OTH|||T|" + (char)13;

                                SendMsg += @"DSP|1|||||" + (char)13; // Hospital id
                                SendMsg += @"DSP|2|||||" + (char)13; // Bed no
                                SendMsg += @"DSP|3||" + PatientName + "|||" + (char)13; // Patient Name
                                SendMsg += @"DSP|4||" + PatientDOB + "|||" + (char)13; // year of birth
                                SendMsg += @"DSP|5||" + PatientSex + "|||" + (char)13; // Gender

                                for (int k = 6; k < 21; k++)
                                    SendMsg += @"DSP|" + k.ToString() + "|||||" + (char)13;

                                SendMsg += @"DSP|21||" + QPatientID + "|||" + (char)13; // Sample nr
                                SendMsg += @"DSP|22||" + MsgId + "|||" + (char)13; // Sample id
                                SendMsg += @"DSP|23||" + DateTime.Now.ToString("yyyyMMddhhmmss") + "|||" + (char)13;
                                SendMsg += @"DSP|24|||||" + (char)13;
                                SendMsg += @"DSP|25|||||" + (char)13;
                                SendMsg += @"DSP|26||Serum|||" + (char)13;
                                SendMsg += @"DSP|27|||||" + (char)13;
                                SendMsg += @"DSP|28|||||" + (char)13;

                                int count = 29;
                                for (int t = 0; t < dtTestReq.Rows.Count; t++)
                                {
                                    SendMsg += @"DSP|" + (count++).ToString() + "||" + dtTestReq.Rows[t]["MachineTestID"].ToString().Trim() + "^^^|||" + (char)13;
                                }
                                SendMsg += @"DSC||" + (char)13;
                                SendMsg = Convert.ToChar(11).ToString() + SendMsg + Convert.ToChar(28).ToString() + Convert.ToChar(13).ToString();
                                QResponseData = SendMsg.ToString();
                            }
                            else
                            {

                                SendMsg = @"MSH|^~\&|||Mindray|BS-380|" + DateTime.Now.ToString("yyyyMMddhhmmss") + "||QCK^Q02|" + MsgId + "|P|2.3.1|||||ASCII|||" + (char)13;
                                SendMsg += @"MSA|AA|" + MsgId + "|Message accepted|||0|" + (char)13;
                                SendMsg += @"ERR|0|" + (char)13;
                                SendMsg += @"QAK|SR|NF|" + (char)13;
                                SendMsg = Convert.ToChar(11).ToString() + SendMsg + Convert.ToChar(28).ToString() + Convert.ToChar(13).ToString();
                                sp.Write(SendMsg);

                                sp.DisplayString = "No Test Available for " + LI_QPatientID;

                            }
                            break;
                    }
                }

            }

        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_Log_MediInterface.log");
            sw.WriteLine(DateTime.Now + " : SaveData : " + ex.Message);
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
        PatientName = dtTestReq.Rows[0]["Name"].ToString().Replace(".", "").Replace(",", "");

        if (PatientName.Trim().Length > 16)
        {
            PatientName = PatientName.Substring(0, 16);
        }

        if (PatientAge != null && PatientAge != "")
        {
            int Year = Convert.ToInt32(PatientAge);
            PatientDOB = ((Convert.ToInt32(DateTime.Now.Year)) - Year).ToString();
            PatientDOB = PatientDOB + DateTime.Now.ToString("MM") + "" + DateTime.Now.ToString("dd") + "000000";
        }
        else
        {
            PatientDOB = DateTime.Now.ToString("yyyyMMdd") + "000000";
        }

        strTestList = "";


        #endregion
    }
}