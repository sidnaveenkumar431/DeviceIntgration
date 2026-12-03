using System;
using System.Collections.Generic;
using System.Text;
using System.IO.Ports;
using System.Net;
using System.IO;
using System.Configuration;
using System.Net.Sockets;
using System.Data;

class ErbaH560
{
    #region "Variable Declaration"
    // string strETB = null;
    ASCIIEncoding asen = new ASCIIEncoding();
    static string strQueryID = null;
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

    static string MsgType;
    static string MsgId;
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

    string str;
    string MachineID;
    string strTestOrder;
    DataTable dtPatientInfo;
    byte[] ba;
    //public erba560(string mid)
    //{
    //    MachineID = mid;
    //}
    public ErbaH560()
    {
        //MachineID = mid;
    }

    #endregion
    StreamWriter sw;
    string SendMsg = "";

    public ErbaH560(MIFServer server)
    {
        objMachineOutput = new ClsMachineoutput();
        objDAL = new DAL();
    }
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
                        
                        //Console.WriteLine(strDataReceived);

                        SaveData(strDataReceived, sp);



                        switch (MsgType)
                        {
                            case "ORU^R01":



                                //                     MSH|^~\& |LIS|             |||20080617143944                                 ||ACK^R01|            1|P|2.3.1||||||UNICODE

                              //  SendMsg = ((char)11 + "MSH|^~\\&|LIS||||" + DateTime.Now.ToString("yyyyMMddhhmmss") + "||ACK^R01|" + MsgId + "|P|2.3.1||||||UNICODE" + (char)13 + "MSA|AA|" + MsgId + (char)13 + (char)28 + (char)13);
                                //   //SendMsg = ((char)11).ToString() + "MSH|^~\\&|Mindray|BS-380|" + DateTime.Now.ToString("yyyyMMddhhmmss") + "||ACK^R01|" + MsgId + "|P|2.3.1||||0||ASCII|||" + "\r" + "MSA|AA|1|Message accepted|||0|" + "\r" + ((char)28).ToString() + "\r";
                                // //SendMsg = ((char)11).ToString() + "MSH|^~\\&|Mindray|BS-380|" + DateTime.Now.ToString("yyyyMMddhhmmss") + "||ACK^R01|" + MsgId + "|P|2.3.1||||0||ASCII|||    " + "\r" + "MSA|AA|1|Message accepted|||0|" + "\r" + ((char)28).ToString() + "\r";
                                //sp.Write(SendMsg);
                                //SendMsg = ((char)11 + "MSH|^~\\&|LIS||||" + DateTime.Now.ToString("yyyyMMddhhmmss") + "||ACK^R01|" + MsgId + "|P|2.3.1||||||UNICODE" + (char)13 + "MSA|AA|" + MsgId + (char)13 + (char)28 + (char)13);
                                //sp.Write(SendMsg);
                                //Console.WriteLine("Received Data...");
                                SendMsg = ((char)11 + "MSH|^~\\&|H560|Erba Mannheim|||"+ DateTime.Now.ToString("yyyyMMddhhmmss") +"||ACK^R01|" + MsgId + "|P|2.3.1||||||UNICODE" + (char)13 + "MSA|AA|" + MsgId + (char)13 + (char)28 + (char)13);
                                // SendMsg = ((char)11 + "MSH|^~\\&|LIS||||" + DateTime.Now.ToString("yyyyMMddhhmmss") + "||ACK^R01|" + MsgId + "|P|2.3.1||||||UNICODE" + (char)13 + "MSA|AA|" + MsgId + (char)13 + (char)28 + (char)13);
                                sp.Write(SendMsg);
                                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\filesep.log");
                                sw.WriteLine(DateTime.Now + " : count : " + MsgId + " :" + MsgType + ":");

                                sw.Close();
                                break;
                            case "ORM^O01"://ORU^R01

                                //sp.Write(strTestOrder);
                                //sp.Write(strTestOrder);
                                break;

                            default:

                                break;

                        }

                        strDataReceived = null;
                        strDataReceived = null;
                        LI_SaveString = null;
                        LI_ETBstring = null;

                        break;
                    //case (char)13:


                    //    switch (MsgType)
                    //    {
                    //        case "ORM^O01":
                    //            SendMsg = ((char)11 + "MSH|^~\\&|LIS||||" + DateTime.Now.ToString("yyyyMMddhhmmss") + "||ACK^R01|" + MsgId + "|P|2.3.1||||||UNICODE" + (char)13 + "MSA|AA|" + MsgId + (char)13 + (char)28 + (char)13);
                    //            sp.Write(SendMsg);
                    //            break;
                    //    }
                    //    break;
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
    #region Changed Iruthaya
    //public void GetPatientInfo(string MacID, string SINID, string Client)
    //{
    //    string strPatInfo = null;
    //    DAL obj = new DAL();
    //    string str;
    //    string strTestName = "";
    //    string strTestID = "";
    //    string age = "";

    //    DataTable dtPatientInfo = new DataTable();
    //    try
    //    {

    //        objDAL = new DAL();
    //        DataTable dtTestReq = new DataTable();
    //        string strPatientID = SINID;
    //        //if (strPatientID.Substring(0, 2) == "10")
    //        //{
    //        //    strVW_Total4Patient = objDAL.getScalarVijaya("select  VHCLAB.GET_TOTALTEST_PATIENT( '" + strPatientID + "'," + MacID+ " ) from dual ");
    //        //    dtPatientInfo = objDAL.getDataTable(strVW_Total4Patient);
    //        //}
    //        if (DAL.DBClient == "VIJAYA")
    //        {
    //            strVW_Total4Patient = objDAL.getScalarVijaya("select  VHCLAB.GET_TOTALTEST_PATIENT( '" + strPatientID + "'," + MacID + " ) from dual ");
    //            dtPatientInfo = objDAL.getDataTable(strVW_Total4Patient);
    //        }
    //        if (dtPatientInfo.Rows.Count > 0)
    //        {
    //            //if (MessageType == "S1")
    //            //{
    //            //    strPatInfo = ((char)2).ToString() + "S11" + "20110408" + "000" + barcode.PadLeft(15, ' ') + "00" + RackandTubePosition + "1";

    //            //    strPatInfo = strPatInfo + dtPatientInfo.Rows[0]["SAMPLE_NO"].ToString().PadRight(16, ' ');

    //            //    if (dtPatientInfo.Rows[0]["PATIENT_NAME"].ToString().Trim().Length > 40)
    //            //    {
    //            //        strPatInfo = strPatInfo + dtPatientInfo.Rows[0]["PATIENT_NAME"].ToString().Substring(0, 40);
    //            //    }
    //            //    else
    //            //    {
    //            //        strPatInfo = strPatInfo + dtPatientInfo.Rows[0]["PATIENT_NAME"].ToString().PadRight(40, ' ');
    //            //    }
    //            //    if (dtPatientInfo.Rows[0]["SEX"].ToString() == "M")
    //            //    {
    //            //        strPatInfo = strPatInfo + "1";
    //            //    }
    //            //    else if (dtPatientInfo.Rows[0]["SEX"].ToString() == "F")
    //            //    {
    //            //        strPatInfo = strPatInfo + "2";
    //            //    }
    //            //    else
    //            //    {
    //            //        strPatInfo = strPatInfo + "3";
    //            //    }

    //            //    //birthdate
    //            //    strPatInfo = strPatInfo + "".PadRight(8, ' ');

    //            //    //doctor
    //            //    string DocName = dtPatientInfo.Rows[0]["DOCTOR_NAME"].ToString();
    //            //    if (DocName.Length > 20)
    //            //    {
    //            //        DocName = DocName.Substring(0, 20);
    //            //    }
    //            //    strPatInfo = strPatInfo + DocName.PadRight(20, ' ');

    //            //    //ward
    //            //    age = "AGE :" + dtPatientInfo.Rows[0]["AGE"].ToString();

    //            //    strPatInfo = strPatInfo + age.PadRight(20, ' ');

    //            //    //comments
    //            //    strPatInfo = strPatInfo + "".PadRight(40, ' ');
    //            //    //LII_Billid

    //            //    //
    //            //    //reserved18 0's
    //            //    strPatInfo = strPatInfo + "".PadRight(18, '0');

    //            //    //  strTestID = dtPatientInfo.Rows[0]["LII_TESTID"].ToString().Trim();


    //            //    strPatInfo = strPatInfo + LoadTestValue(dtPatientInfo);

    //            //    strPatInfo = strPatInfo + "00" + "0000000" + "1" + "00" + "".PadRight(15, '0');

    //            //    //etx
    //            //    strPatInfo = strPatInfo + ((char)3).ToString();

    //            //    sp.Write(strPatInfo);
    //            //    System.Threading.Thread.Sleep(1000);
    //            //    boolSendS1 = true;
    //            //    LI_InterfaceStatus = 6;
    //            //    LI_DispPatientID = barcode;
    //            //}
    //            //else if (MessageType == "S2")
    //            //{
    //            //    strPatInfo = ((char)2).ToString() + "S21" + "20110408" + "000" + barcode.PadLeft(15, ' ') + "00" + RackandTubePosition + "1";
    //            //    strPatInfo = strPatInfo + barcode.PadRight(16, ' ') + "".PadLeft(100, ' ') + "".PadLeft(97, '0') + ((char)3).ToString();
    //            //    sp.Write(strPatInfo);
    //            //    System.Threading.Thread.Sleep(1000);
    //            //}

    //        //}
    //        //else
    //        //{
    //        //    if (MessageType == "S1")
    //        //    {
    //        //        strPatInfo = ((char)2).ToString() + "S11" + "20110408" + "000" + barcode.PadLeft(15, ' ') + "00" + RackandTubePosition + "1";

    //        //        strPatInfo = strPatInfo + "".PadRight(16, ' ');

    //        //        strPatInfo = strPatInfo + "".PadRight(40, ' ');

    //        //        strPatInfo = strPatInfo + "3";


    //        //        //birthdate
    //        //        strPatInfo = strPatInfo + "".PadRight(8, ' ');

    //        //        //doctor
    //        //        strPatInfo = strPatInfo + "".PadRight(20, ' ');

    //        //        //ward
    //        //        //age = "AGE :" + dtPatientInfo.Rows[0]["AGE"].ToString();

    //        //        strPatInfo = strPatInfo + "".PadRight(20, ' ');

    //        //        //comments
    //        //        strPatInfo = strPatInfo + "".PadRight(40, ' ');
    //        //        //LII_Billid

    //        //        //
    //        //        //reserved18 0's
    //        //        strPatInfo = strPatInfo + "".PadRight(18, '0');

    //        //        //  strTestID = dtPatientInfo.Rows[0]["LII_TESTID"].ToString().Trim();


    //        //        strPatInfo = strPatInfo + "11111111111111111111111";

    //        //        strPatInfo = strPatInfo + "00" + "0000000" + "1" + "00" + "".PadRight(15, '0');

    //        //        //etx
    //        //        strPatInfo = strPatInfo + ((char)3).ToString();

    //        //        sp.Write(strPatInfo);
    //        //        System.Threading.Thread.Sleep(1000);
    //        //        boolSendS1 = true;
    //        //        LI_InterfaceStatus = 6;
    //        //        LI_DispPatientID = barcode;
    //        //    }
    //        //    else if (MessageType == "S2")
    //        //    {
    //        //        strPatInfo = ((char)2).ToString() + "S21" + "20110408" + "000" + barcode.PadLeft(15, ' ') + "00" + RackandTubePosition + "1";
    //        //        strPatInfo = strPatInfo + barcode.PadRight(16, ' ') + "".PadLeft(100, ' ') + "".PadLeft(97, '0') + ((char)3).ToString();
    //        //        sp.Write(strPatInfo);
    //        //        System.Threading.Thread.Sleep(1000);
    //        //    }


    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_Log.txt");
    //        sw.WriteLine(DateTime.Now + " : XT1800i_SendTest : " + ex.Message);
    //        sw.Close();
    //    }
    //    finally
    //    {

    //    }
    //}
    #endregion
    public void SaveData(string strSTFReceivedText, MIFServer sp)
    {
        string[] sarray = null;
        string[] splitArray = null;
        string[] arrMSH = null;
        string[] arrPID = null;
        string[] arrOBR = null;
        string[] arrOBX = null;
        string[] arrTestID = null;
        string testresult = null;
        string[] arrORC = null;
        StreamWriter sw;
        //string strQueryID = null;
        try
        {
           string temp = strSTFReceivedText.Replace(((char)10).ToString(), "");

           sarray = temp.Split((char)13);

            for (int i = 0; i <= sarray.Length - 1; i++)
            {
                Console.WriteLine(sarray[i]);

                if (sarray[i].Length > 1)
                {
                    switch (sarray[i].Substring(0, 3))
                    {
                        case "MSH":
                            LI_InterfaceStatus = 0;
                            arrMSH = sarray[i].Split('|');
                            MsgType = arrMSH[8];
                            MsgId = arrMSH[9];
                            // objMachineOutput.LIMO_LabID = arrMSH[9].ToString();
                            //for (int ii = 0; ii < arrMSH.Length; ii++)
                            //{
                            //sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\ID.log");
                            //sw.WriteLine(DateTime.Now + " : count : " + MsgId + " :" + MsgType + ":");
                            //  sw.WriteLine(DateTime.Now + ":ID:" + (ii + 1) + ":IDDS:" + arrMSH[ii].ToString());
                            //sw.Close();
                            //}


                            break;
                        //case "PV1":
                        //   // arrOBR = sarray[i].Split('|');
                        //    break;

                        //case "PID":
                        //    LI_InterfaceStatus = 3;
                        //    arrPID = sarray[i].Split('|');
                        //    //MsgType = "";
                        //    //objMachineOutput.LIMO_LabID = arrPID[1].Trim();
                        //    //objMachineOutput.LIMO_LabID = objMachineOutput.LIMO_LabID.Replace('_', '/');
                        //    //LI_DispPatientID = objMachineOutput.LIMO_LabID;

                        //    break;
                        case "OBR":
                            LI_InterfaceStatus = 3;
                            arrOBR = sarray[i].Split('|');
                            objMachineOutput.LIMO_LabID = arrOBR[3].ToString();
                            objMachineOutput.LIMO_LabID = objMachineOutput.LIMO_LabID.Replace('_', '/');
                            LI_DispPatientID = objMachineOutput.LIMO_LabID;
                            break;
                        case "OBX":

                            MsgType = "ORU^R01";
                            arrOBX = sarray[i].Split('|');
                            if (arrOBX[2] != "IS" && arrOBX[2] != "ST")
                            {
                                splitArray = arrOBX[3].Split('^');
                                //if (splitArray[1].Contains("Remark") || splitArray[1].Contains("Age") || splitArray[1].Contains("LYM#") || splitArray[1].Contains("EOS#") || splitArray[1].Contains("NEU#") || splitArray[1].Contains("BAS#") || splitArray[1].Contains("MON#") || splitArray[1].Contains("*LIC#") || splitArray[1].Contains("*ALY#"))
                                //    continue;
                                if (splitArray[1].Contains("Remark") || splitArray[1].Contains("Age") || splitArray[1].Contains("LYM#") || splitArray[1].Contains("EOS#") || splitArray[1].Contains("NEU#") || splitArray[1].Contains("BAS#") || splitArray[1].Contains("MON#") || splitArray[1].Contains("*LIC#") || splitArray[1].Contains("*ALY#"))
                                    break;

                                LI_DispPatientID = objMachineOutput.LIMO_LabID;
                                //sp.DisplayString = "labid:" + objMachineOutput.LIMO_LabID + ":";
                                objMachineOutput.LIMM_ID = sp.MachineID;
                                objMachineOutput.LIMM_NAME = sp.MachineName;
                                objMachineOutput.LIMO_Alarm = ".";
                                objMachineOutput.LIMO_Direction = "BIDIRECTIONAL";
                                testresult = arrOBX[5].ToString();
                                try
                                {
                                    objMachineOutput.LIMO_Results = Convert.ToDouble(testresult).ToString();


                                }
                                catch (Exception ex)
                                {
                                    continue;
                                }
                                arrTestID = arrOBX[3].Split('^');
                                objMachineOutput.LIMT_TestID = arrTestID[1];

                                objMachineOutput.LIMO_Alarm = arrOBX[8].Trim();
                                objMachineOutput.LIMO_Units = arrOBX[6].Trim();

                                objMachineOutput.MachineOutputManipulation(DAL.DBClient);

                                LI_DispPatientID = objMachineOutput.LIMO_LabID;
                                LI_InterfaceStatus = 4;

                                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\SaveData.log");
                                sw.WriteLine(DateTime.Now + " : SaveData : " + objMachineOutput.LIMO_LabID + " :" + objMachineOutput.LIMT_TestID + " :" + objMachineOutput.LIMO_Results);
                                sw.Close();
                                sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;

                                //SendMsg = ((char)11 + "MSH|^~\\&|H560|Erba Mannheim|||20140927131905||ACK^R01|2849dc32654641d2b5c8ae229cf4f061|P|2.3.1||||||UNICODE" + (char)13 + "MSA|AA|" + MsgId + (char)13 + (char)28 + (char)13);
                                //sp.Write(SendMsg);

                            }

                            break;
                        case "ORC":
                            MsgType = "ORU^R01";
                            arrORC = sarray[i].Split('|');
                            strQueryID = arrORC[3].ToString();
                            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\QID.log");
                            sw.WriteLine(DateTime.Now + " : ORC : " + strQueryID + " :");
                            sw.Close();
                            string strPatName = "";

                            string strPatSex = "";
                            DateTime strPatAge;
                            string dat = "";
                            int month = 0;
                            int year = 0;
                            int datee = 0;
                            string[] StringArray = null;

                            String FAge = "";
                            string strDocName = "";
                            DataTable dtTestReq = new DataTable();
                            // dtPatientInfo = new DataTable();
                            QueryCalling QC = new QueryCalling();
                          //  dtTestReq = QC.GetPatientInfo(sp.MachineID, strQueryID.Trim(), DAL.DBClient);
                            

                            //if (dtTestReq.Rows.Count != 0)
                            //{
                            //    if (dtTestReq.Rows[0]["Name"].ToString().Length > 20)
                            //    {
                            //        strPatName = dtTestReq.Rows[0]["Name"].ToString().Substring(0, 20).Trim();
                            //    }
                            //    else
                            //    {
                            //        strPatName = dtTestReq.Rows[0]["Name"].ToString().Trim();

                            //    }
                            //    if (dtTestReq.Rows[0]["sex"].ToString() == "M" || dtTestReq.Rows[0]["sex"].ToString() == "Male" || dtTestReq.Rows[0]["sex"].ToString() == "MALE")
                            //    {
                            //        strPatSex = "Male";
                            //    }
                            //    if (dtTestReq.Rows[0]["sex"].ToString() == "F" || dtTestReq.Rows[0]["sex"].ToString() == "Female" || dtTestReq.Rows[0]["sex"].ToString() == "FEMALE")
                            //    {
                            //        strPatSex = "Female";
                            //    }

                                //for Vijaya
                                //try
                                //{
                                //        StringArray = dtTestReq.Rows[0]["PDOB"].ToString().Trim().Split('/');

                                //        year = DateTime.Now.Year - Convert.ToInt16( StringArray[2]);

                                //        FAge = "OBX|5|NM|30525-0^Age^LN||" + year + "|yr|||||F"; 
                                ////     sb.Append("OBX|5|NM|30525-0^Age^LN||          25|yr|||||F" + (char)13)
                                //        if (year == 0)
                                //        {
                                //            month = DateTime.Now.Month - Convert.ToInt16(StringArray[1]);
                                //            FAge = month + "|mo";
                                //            FAge = "OBX|5|NM|30525-0^Age^LN||" + month + "|mo|||||F"; 

                                //            if (month == 0)
                                //            {
                                //                datee = DateTime.Now.Day - Convert.ToInt16(StringArray[0]);
                                //              //  FAge = month + "|d";
                                //                //      OBX|5|NM|30525-0^Age^LN|||         60  |yr||||F
                                //                //FAge = "OBX|5|NM|30525-0^Age^LN||||||||F";
                                //                FAge = "OBX|5|NM|30525-0^Age^LN||" + datee + "|d|||||F"; 

                                //            }
                                //        }
                                //        //sb.Append((char)11 + "MSH|^~\\&|LIS||||20081120174836||ORR^O02|1|P|2.3.1||||||UNICODE" + (char)13);
                                //        //sb.Append("MSA|AA|" + MsgId + (char)13);
                                //        //                                sb.Append("PID|1||" + strQueryID + "^^^^||" + strDocName + "^" + strPatName + "|||" + (char)13);

                                //        //sb.Append("PID|1||" + strQueryID + "^^^^||" + strPatName + "^||" + strPatAge +"|"+ strPatSex + (char)13);
                                //        //sb.Append(@"PV1|1|HM^001|||||||||||||||||" + (char)13);
                                //        //sb.Append("ORC|AF|" + strQueryID + "|||" + (char)13);
                                //        //sb.Append("OBR|1|" + strQueryID + "||||20060506||||TECH|||DiagnoseContent....|20060504||||||||20080821||HM||||Validator||||Operator" + (char)13);
                                //        //sb.Append("OBX|1|IS|08001^Take Mode^99MRC||A||||||F" + (char)13);
                                //        //sb.Append("OBX|2|IS|08002^Blood Mode^99MRC||W||||||F" + (char)13);
                                //        //sb.Append("OBX|3|IS|08003^Test Mode^99MRC||CBC+DIFF||||||F" + (char)13);
                                //        ////                                        Man,Woman,Child 
                                //        //sb.Append("OBX|4|IS|01002^Ref Group^99MRC||" + "" + "||||||F" + (char)13);
                                //        //sb.Append("OBX|5|NM|30525-0^Age^LN||" + strPatAge + "|yr|||||F" + (char)13);
                                //        //sb.Append("OBX|6|ST|01001^Remark^99MRC||remark content....||||||F" + (char)13 + (char)28 + (char)13);
                                //        //strTestOrder = sb.ToString();
                                //        //sp.Write(strTestOrder);
                                //    }
                                //    catch (Exception ex)
                                //    {
                                //        FAge = "OBX|5|NM|30525-0^Age^LN||||||||F"; 
                                //    }
                              //  MRN-200700649
                                //string Age = "";
                                //string mrn = dtTestReq.Rows[0]["PatientID"].ToString();
                                 
                                //string number = mrn.Substring(4, 9);
                                //string Sampleno = dtTestReq.Rows[0]["Sampleno"].ToString();

                                //sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\pat.txt");
                                //sw.WriteLine("DateTime.Now  :" + strPatName + ":" + strPatSex + ":" + number + ":" + Sampleno + ":");
                                //// sw.WriteLine(DateTime.Now + " : " + strPatName + ":" + strPatSex + ":" + mrn + ":"+ Sampleno + ":");
                                //sw.Close();

                                //try
                                //{
                                //    Age = dtTestReq.Rows[0]["Age"].ToString();
                                //   // sb.Append("OBX|4|NM|30525-0^Age^LN||15|yr|||||F" + (char)13);
                                //   // OBX|4|NM|30525-0^Age^LN||15|yr|||||F
                                //    FAge = "OBX|4|NM|30525-0^Age^LN||" + Age + "|yr|||||F";
                                //}
                                //catch (Exception ex)
                                //{
                                //    FAge = "OBX|4|NM|30525-0^Age^LN||||||||F";
                                //}

                                // string dob = dtTestReq.Rows[0]["DOB"].ToString();
                                StringBuilder sb = new StringBuilder();
                                // PID|1||05012006^^^^MR||^Zhang San||19991001000000|Male
                               

                               // PV1|1|Inpatient|Surgical^1^2|||||||||||||||||Self-paid
                               // MSH|^~\&|H560|Erba Mannheim|||20140927131905||ORU^R01|2849dc32654641d2b5c8ae229cf4f061|P|2.3.1||||||UNICODE
                               
                                // sb.Append((char)11 + "MSH|^~\\&|LIS||||20081120174836||ORR^O02|1|P|2.3.1||||||UNICODE" + (char)13);
                               // MSH|^~\&|DF5x|Dymind|||20200729174101||ORM^O01|20200729_174101_319|P|2.3.1||||||UNICODE
                                //sb.Append((char)11 + "MSH|^~\\&|H560|Erba Mannheim|||" + DateTime.Now.ToString("yyyyMMddhhmmss") + "||ORU^R01|" + MsgId +"|P|2.3.1||||||UNICODE" + (char)13);
                              
                               // sb.Append("PID|1||" + number + "^^^^MR||^" + strPatName + "|||" + strPatSex + (char)13);
                                
                                //sb.Append("PID|1||" + strQueryID + "^^^^MR||^" + strPatName + "|||" + strPatSex + (char)13);
                                //         PV1|1|Inpatient|Surgical^1^2|||||||||||||||||Self-paid
                                //sb.Append("PV1|1|||||||||||||||||||" + (char)13);
                                //ORC|RF||SampleID||IP
                                strQueryID = "HAE326";
                                sb.Append((char)11 + "MSH|^~\\&|LIS||||" + DateTime.Now.ToString("yyyyMMddhhmmss") + "||" + MsgType + "|" + MsgId + "|P|2.3.1||||||UNICODE" + (char)13);

                                sb.Append("MSA|AA|" + MsgId + (char)13);
                                sb.Append("PID|1||^^^^MR||Medi^Testing|||" + (char)13);
                                sb.Append("PV1|1||^^|||||||||||||||||" + (char)13);
                        sb.Append("ORC|AF||" + strQueryID + "||IP" + (char)13);
                        sb.Append("OBR|1||00001^Automated Count^99MRC||" + DateTime.Now.ToString("yyyyMMddhhmmss") + "|" + DateTime.Now.ToString("yyyyMMddhhmmss") + "|||||||" + DateTime.Now.ToString("yyyyMMddhhmmss") + "||||||||||HM||||||||develop" + (char)13);
                        sb.Append("OBX|1|IS|02001^Take Mode^99MRC||O||||||F" + (char)13);
                        sb.Append("OBX|2|IS|02002^Blood Mode^99MRC||W||||||F" + (char)13);
                        sb.Append("OBX|3|IS|02003^Test Mode^99MRC||CBC+DIFF||||||F" + (char)13);
                        sb.Append("OBX|4|NM|30525-0^Age^LN||32|yr|||||F" + (char)13);
                        sb.Append("OBX|5|IS|09001^Remark^99MRC||||||||F" + (char)13);
                        sb.Append("OBX|6|IS|03001^Ref Group^99MRC||General||||||F" + (char)13 + (char)28 + (char)13);
                                //         OBR|1||5|00001^Automated Count^99MRC||20140918091000|20140918105930|||Dr. Wang||||20140918103000||||||||||HM||||||||develop
                         //       //sb.Append("OBR|1|" + strQueryID + "||||20060506||||TECH|||DiagnoseContent....|20060504||||||||20080821||HM||||Validator||||Operator" + (char)13);
                               
                                   // sb.Append("OBX|4|NM|30525-0^Age^LN||15|yr|||||F"+ (char)13);
                                //sb.Append("OBX|1|IS|08001^Take Mode^99MRC||A||||||F" + (char)13);
                                //sb.Append("OBX|2|IS|08002^Blood Mode^99MRC||W||||||F" + (char)13);
                                //sb.Append("OBX|3|IS|08003^Test Mode^99MRC||CBC+DIFF||||||F" + (char)13);
                                //                                        Man,Woman,Child 
                               // sb.Append("OBX|4|IS|01002^Ref Group^99MRC||" + "" + "||||||F" + (char)13);
                                   // sb.Append(FAge + (char)13);
                                 
                                //   sb.Append("OBX|5|NM|30525-0^Age^LN||25|yr|||||F" + (char)13);

                                //sb.Append(FAge + (char)13);
                                 
                                strTestOrder = sb.ToString();
                            //}
                            //else
                            //{
                            //    sp.DisplayString = " No Order :" + strQueryID;
                            //    strPatName = "Smear"; //strPatSex = "Male"; strPatAge = "50"; strDocName = "Smear"; 
                            //    StringBuilder sb = new StringBuilder();
                            //   // sb.Append((char)11 + "MSH|^~\\&|LIS||||20081120174836||ORR^O02|1|P|2.3.1||||||UNICODE" + (char)13);
                            //    sb.Append((char)11 + "MSH|^~\\&|H560|Erba Mannheim|||20140927131905||ORU^R01|2849dc32654641d2b5c8ae229cf4f061|P|2.3.1||||||UNICODE" + (char)13);
                            //    sb.Append("MSA|AA|" + MsgId + (char)13);
                            //    // sb.Append("PID|1||" + strQueryID + "^^^^MR||^" + strPatName + "|||" + strPatSex + (char)13);
                            //   sb.Append(" PID|1|||||||" + (char)13);
                            //    sb.Append("PV1|1|Inpatient|Surgical^1^2|||||||||||||||||Self-paid" + (char)13);
                            //    //sb.Append(@"PV1|1|HM^001|||||||||||||||||" + (char)13);
                            //    sb.Append("ORC|RF||" + strQueryID + "||IP" + (char)13);
                            //    //sb.Append("OBR|1|" + strQueryID + "||||20060506||||TECH|||DiagnoseContent....|20060504||||||||20080821||HM||||Validator||||Operator" + (char)13);
                            //    //sb.Append("OBR|1||5|00001^Automated Count^99MRC||20140918091000|20140918105930|||Dr. Wang||||20140918103000||||||||||HM||||||||develop" + (char)13);
                            //    //sb.Append("OBX|1|IS|08001^Take Mode^99MRC||A||||||F" + (char)13);
                            //    //sb.Append("OBX|2|IS|08002^Blood Mode^99MRC||W||||||F" + (char)13);
                            //    //sb.Append("OBX|3|IS|08003^Test Mode^99MRC||CBC+DIFF||||||F" + (char)13);
                            //    ////                                        Man,Woman,Child 
                            //    //sb.Append("OBX|4|IS|01002^Ref Group^99MRC||" + "" + "||||||F" + (char)13);
                            //    //sb.Append("OBX|5|NM|30525-0^Age^LN||||||||F" + (char)13);
                            //    //sb.Append("OBX|6|ST|01001^Remark^99MRC||remark content....||||||F" + (char)13 + (char)28 + (char)13);
                            //    sb.Append("OBX|1|IS|02001^Loading Mode^99MRC||O||||||F" + (char)13);
                            //    sb.Append("OBX|2|IS|02002^Blood Mode^99MRC||W||||||F" + (char)13);
                            //    sb.Append("OBX|3|IS|02003^Test Mode^99MRC||CBC+DIFF||||||F" + (char)13);
                            //    sb.Append("OBX|4|NM|30525-0^Age^LN||15|yr|||||F" + (char)13);
                            //    sb.Append("OBX|5|IS|09001^Remark^99MRC||||||||F" + (char)13);
                            //    sb.Append("OBX|6|IS|03001^Ref Group^99MRC||Adult male||||||F" + (char)13);
                            //    strTestOrder = sb.ToString();


                            //}
                            sp.Write(strTestOrder);
                            sp.DisplayString = "Order Send For :" + strQueryID;

                            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\SendTestOrder.log");
                            sw.WriteLine(strTestOrder);
                            sw.Close();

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
}
 //strQueryID = "HAE326";
 //                               sb.Append((char)11 + "MSH|^~\\&|LIS||||" + DateTime.Now.ToString("yyyyMMddhhmmss") + "||" + MsgType + "|" + MsgId + "|P|2.3.1||||||UNICODE" + (char)13);

 //                               sb.Append("MSA|AA|" + MsgId + (char)13);
 //                               sb.Append("PID|1||05012006^^^^MR||Medi^Testing||19991001000000|Male" + (char)13);
 //                               sb.Append("PV1|1|Inpatient|Surgical^1^2|||||||||||||||||Self-paid" + (char)13);
 //                       sb.Append("ORC|AF||" + strQueryID + "||IP" + (char)13);
 //                       sb.Append("OBR|1||00001^Automated Count^99MRC||" + DateTime.Now.ToString("yyyyMMddhhmmss") + "|" + DateTime.Now.ToString("yyyyMMddhhmmss") + "|||||||" + DateTime.Now.ToString("yyyyMMddhhmmss") + "||||||||||HM||||||||develop" + (char)13);
 //                       sb.Append("OBX|1|IS|02001^Take Mode^99MRC||O||||||F" + (char)13);
 //                       sb.Append("OBX|2|IS|02002^Blood Mode^99MRC||W||||||F" + (char)13);
 //                       sb.Append("OBX|3|IS|02003^Test Mode^99MRC||CBC+DIFF||||||F" + (char)13);
 //                       sb.Append("OBX|4|NM|30525-0^Age^LN||32|yr|||||F" + (char)13);
 //                       sb.Append("OBX|5|IS|09001^Remark^99MRC||||||||F" + (char)13);
 //                       sb.Append("OBX|6|IS|03001^Ref Group^99MRC||General||||||F" + (char)13 + (char)28 + (char)13);