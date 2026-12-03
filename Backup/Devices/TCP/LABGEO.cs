using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net.Sockets;
using System.IO;
using System.Data;

class LABGEO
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
    public LABGEO(MIFServer server)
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
                    case (char)28:

                        SaveData(strDataReceived, sp);

                        switch (MsgType)
                        {
                            case "OUL^R22^OUL_R22":

                                //MSH|^~\&|LIS|LAB|LABGEO IB10|LAB|20110409180624||ACK^R22^ACK|R0001|P |2.5.1|||ER|AL||UNICODE UTF-8|||LAB-28^IHE
                                SendMsg = @"MSH|^~\&|LIS|LAB|LABGEO HC10|LAB|" + DateTime.Now.ToString("yyyyMMddhhmmss") + "ACK^R22^ACK|" + MsgId + "|P |2.5.1|||ER|AL||UNICODE UTF-8|||LAB-28^IHE" + (char)13;
                                //MSA|AA|C0001
                                SendMsg += @"MSA|AA|" + MsgId + (char)13;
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
        string[] arrLIMT = null;

        string[] arrTestID = null;
        string testresult = null;
        string[] arrQRD = null;
        try
        {
            sarray = strSTFReceivedText.Split('\r');

            for (int i = 0; i <= sarray.Length - 1; i++)
            {
                Console.WriteLine(sarray[i]);

                if (sarray[i].Length > 1)
                {
                    switch (sarray[i].Substring(0, 3))
                    {
                        case "MSH":
                            arrMSH = sarray[i].Split('|');
                            MsgType = arrMSH[8];
                            MsgId = arrMSH[9];
                            break;
                        case "SAC":
                            arrPID = sarray[i].Split('|');
                            objMachineOutput.LIMO_LabID = arrPID[3].Trim();
                            //objMachineOutput.LIMO_LabID = objMachineOutput.LIMO_LabID.Replace('_', '/');
                            //LI_DispPatientID = objMachineOutput.LIMO_LabID;

                            break;
                        case "OBR":
                            //arrOBR = sarray[i].Split('|');
                            //objMachineOutput.LIMO_LabID = arrOBR[3].ToString();
                            break;
                        case "OBX":
                            arrOBX = sarray[i].Split('|');
                            if (arrOBX[2] != "IS")
                            {
                                objMachineOutput.LIMM_ID = sp.MachineID;
                                objMachineOutput.LIMM_NAME = sp.MachineName;
                                objMachineOutput.LIMO_Direction = "UNIDIRECTIONAL";
                                testresult = arrOBX[5].ToString();
                                objMachineOutput.LIMO_Results = testresult;
                                // arrTestID = arrOBX[3].Split('^');
                                //objMachineOutput.LIMT_TestID = arrTestID[1];
                                arrLIMT = arrOBX[3].Trim().Split('^');
                                objMachineOutput.LIMT_TestID = arrLIMT[0];
                                objMachineOutput.LIMO_Alarm = arrOBX[8].Trim();
                                if (objMachineOutput.LIMO_Alarm == "NONE")
                                {
                                    objMachineOutput.LIMO_Alarm = ".";
                                }


                                objMachineOutput.LIMO_Units = arrOBX[6].Trim();
                                DAL.DBClient = "MEDIINFOTEC";
                                objMachineOutput.MachineOutputManipulation(DAL.DBClient);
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