using System;
using System.Collections.Generic;
using System.Text;
using System.IO.Ports;
using System.Net;
using System.IO;
using System.Configuration;
using System.Net.Sockets;
using System.Data;

class Celltac_G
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
    public Celltac_G(string mid)
    {
        MachineID = mid;
    }

    #endregion
    StreamWriter sw;
    string SendMsg="";
                        
    public Celltac_G(MIFServer server)
    {
        objMachineOutput = new ClsMachineoutput();
        objDAL = new DAL();
    }


    public void AutoUpload(MIFClient sp)
    {
        //string sex = null;

        //DataTable dtTestReq = new DataTable();
        //// dtPatientInfo = new DataTable();
        //QueryCalling QC = new QueryCalling();
        //dtTestReq = QC.GetPatientInfoBulk(sp.MachineID, DAL.DBClient);

        //if (dtTestReq.Rows.Count != 0)
        //{
        //    for (int loop = 0; loop < dtTestReq.Rows.Count; loop++)
        //    {
        //        StringBuilder sb = new StringBuilder();
        //        sex = dtTestReq.Rows[loop]["sex"].ToString();
        //        if (sex == "Male" || sex == "MALE" || sex == "M" || sex == "m" || sex == "male")
        //        {
        //            sex = "M";
        //        }

        //        if (sex == "FeMale" || sex == "FEMALE" || sex == "female" || sex == "F" || sex == "f")
        //        {
        //            sex = "F";
        //        }
        //        sb.Append((char)11+@"MSH|^~\&|LIS|Laboratory|MEK-9100|Laboratory|20150903143047||OML^O33^OML_O33|LAWAM00000004|P|2.5|||NE|AL||UNICODE UTF-8|||LAB-28^IHE" + (char)13);
        //        //         PID|||1234567890||Iruthaya^Raj^^^^^L||19911010|M
        //        sb.Append("PID|||" + dtTestReq.Rows[loop]["PatientID"].ToString() + "||^" + dtTestReq.Rows[loop]["Name"].ToString() + "^^^^^L||" + dtTestReq.Rows[loop]["DOB"].ToString() + "|" + sex + (char)13);
        //        sb.Append("PV1|||Room0001" + (char)13);
        //        sb.Append("SPM|||||||||||P^Patientspecimen^HL70369" + (char)13);
        //        sb.Append("SAC|||" + dtTestReq.Rows[loop]["sampleno"].ToString() + (char)13);
        //        sb.Append("ORC|NW" + (char)13);
        //        sb.Append("OBR|1|20150903101333||CBC^CBC order^99UNK||||||||||||12345^Roe^Richard" + (char)13);
        //        sb.Append("ORC|NW" + (char)13);
        //        //                                        Man,Woman,Child 
        //        sb.Append("OBR|1|20150903101333||DIFF^WBC Differential order^99UNK||||||||||||12345^Roe^Richard" + (char)13+(char)28+(char)13 );

        //        sp.Port = 5002;
        //        sp.Write(sb.ToString());
        //        sp.Port = 5001;
        //        sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Query.log");
        //        sw.WriteLine(sb.ToString());
        //        sw.Close();
        //        sb = new StringBuilder();
        //        sb.Append("insert into  li_uploaddata (limm_id,sampleno,CREATEDTTM) ");
        //        sb.Append(" values ('" + dtTestReq.Rows[0]["LIMM_ID"].ToString() + "', ");
        //        sb.Append(" '" + dtTestReq.Rows[0]["sampleno"].ToString() + "',getdate())");
        //        //dt1 = new DataTable();
        //        objDAL.ExecuteNonQuery(sb.ToString());
        //        sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Query.log");
        //        sw.WriteLine(strTestOrder);
        //        sw.Close();
        //        System.Threading.Thread.Sleep(1000);
        //    }
        //}
                      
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
                            
                                //SendMsg = ((char)11 + "MSH|^~\\&|LIS||||" + DateTime.Now.ToString("yyyyMMddhhmmss") + "||ACK^R01|" + MsgId + "|P|2.3.1||||||UNICODE" + (char)13 + "MSA|AA|" + MsgId + (char)13 + (char)28 + (char)13);
                                //sp.Write(SendMsg);
                          
                                break;
                            case "ORM^O01":

                               // sp.Write(strTestOrder);
                              //  sp.Write(strTestOrder);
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


                        //switch (MsgType)
                        //{
                        //    case "ORU^O01":
                        //        SendMsg = ((char)11 + "MSH|^~\\&|LIS||||" + DateTime.Now.ToString("yyyyMMddhhmmss") + "||ACK^R01|" + MsgId + "|P|2.3.1||||||UNICODE" + (char)13 + "MSA|AA|" + MsgId + (char)13 + (char)28 + (char)13);
                        //        sp.Write(SendMsg);
                        //        break;
                        //}
                        //break;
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
        string sex = null;
        string[] arrORC = null;
        //string strQueryID = null;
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
                            LI_InterfaceStatus = 0;
                            arrMSH = sarray[i].Split('|');
                            MsgType = arrMSH[8];
                            MsgId = arrMSH[9];
                           break;
                        case "PID":
                            LI_InterfaceStatus = 3;
                            arrPID = sarray[i].Split('|');
                            //MsgType = "";
                            //objMachineOutput.LIMO_LabID = arrPID[1].Trim();
                            //objMachineOutput.LIMO_LabID = objMachineOutput.LIMO_LabID.Replace('_', '/');
                            //LI_DispPatientID = objMachineOutput.LIMO_LabID;

                            break;
                        case "OBR":
                            LI_InterfaceStatus = 3;
                            //arrOBR = sarray[i].Split('|');
                           // objMachineOutput.LIMO_LabID = arrOBR[3].ToString();
                            //objMachineOutput.LIMO_LabID = objMachineOutput.LIMO_LabID.Replace('_', '/');
                            //LI_DispPatientID = objMachineOutput.LIMO_LabID;
                            break;
                        case "SAC":
                            LI_InterfaceStatus = 3;
                            arrOBR = sarray[i].Split('|');
                            //SAC|||L08170117041
                           
                            //objMachineOutput.LIMO_LabID = objMachineOutput.LIMO_LabID.Replace('_', '/');
                            LI_DispPatientID = arrOBR[3].ToString();
                            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Limo_Labid.log");
                            sw.WriteLine("1: " + arrOBR[0] + "2: " + arrOBR[1] + "3: " + arrOBR[2] + "4: " + arrOBR[3]);
                            sw.Close();
                           
                            break;
                        case "OBX":

                            MsgType = "ORU^R01";
                            arrOBX = sarray[i].Split('|');
                            if (arrOBX[2] != "IS" && arrOBX[2] != "ST")
                            {
                                splitArray=arrOBX[3].Split('^');
                                objMachineOutput.LIMO_LabID = LI_DispPatientID;
                                objMachineOutput.LIMM_ID = sp.MachineID;
                                objMachineOutput.LIMM_NAME = sp.MachineName;
                                objMachineOutput.LIMO_Alarm = ".";
                                objMachineOutput.LIMO_Direction = "BIDIRECTIONAL";
                                testresult = arrOBX[5].ToString();
                                try
                                {
                                    objMachineOutput.LIMO_Results =Convert.ToDouble( testresult).ToString();
                                }
                                catch(Exception ex)
                                {
                                    continue;                                
                                }
                                arrTestID = arrOBX[3].Split('^');
                                objMachineOutput.LIMT_TestID = arrTestID[0];
                                objMachineOutput.LIMO_Alarm = arrOBX[8].Trim();
                                objMachineOutput.LIMO_Units = arrOBX[6].Trim();
                                objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                             
                                LI_InterfaceStatus = 4;
                                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\SaveData.log");
                                sw.WriteLine(DateTime.Now + " : SaveData : " + objMachineOutput.LIMO_LabID + " :" + objMachineOutput.LIMT_TestID + " :" + objMachineOutput.LIMO_Results);
                                sw.Close();
                                //SendMsg = ((char)11 + "MSH|^~\\&|LIS||||" + DateTime.Now.ToString("yyyyMMddhhmmss") + "||ACK^R01|" + MsgId + "|P|2.3.1||||||UNICODE" + (char)13 + "MSA|AA|" + MsgId + (char)13 + (char)28 + (char)13);
                                //sp.Write(SendMsg);
                               sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;
                            }
                           
                            break;
                        case "ORC":
//                            arrORC = sarray[i].Split('|');
//                            strQueryID = arrORC[3].ToString();
//                            string strPatName="";

//                            string strPatSex="";
//                            DateTime strPatAge;
//                            string dat="";
//                            int month = 0;
//                            int year = 0;
//                            int datee = 0;
//                            string[] StringArray = null;

//                            String FAge = "";
//                            string strDocName = "";
//                            DataTable dtTestReq = new DataTable();
//                            sb = new StringBuilder();
//                            // dtPatientInfo = new DataTable();
//                            QueryCalling QC = new QueryCalling();
//                            dtTestReq = QC.GetPatientInfo(sp.MachineID, strQueryID.Trim(), DAL.DBClient);
//                            if (dtTestReq.Rows.Count != 0)
//                            {
//                                if (dtTestReq.Rows[0]["Name"].ToString().Length > 20)
//                                {
//                                    strPatName = dtTestReq.Rows[0]["Name"].ToString().Substring(0, 20).Trim();
//                                }
//                                else
//                                {
//                                    strPatName = dtTestReq.Rows[0]["Name"].ToString().Trim();

//                                }
//                                if (dtTestReq.Rows[0]["sex"].ToString() == "M" || dtTestReq.Rows[0]["sex"].ToString() == "Male" || dtTestReq.Rows[0]["sex"].ToString() == "MALE")
//                                {
//                                    strPatSex = "Male";
//                                }
//                                if (dtTestReq.Rows[0]["sex"].ToString() == "F" || dtTestReq.Rows[0]["sex"].ToString() == "Female" || dtTestReq.Rows[0]["sex"].ToString() == "FEMALE")
//                                {
//                                    strPatSex = "Female";
//                                }

//                                string Age = "";
//                                try
//                                {
//                                    Age = dtTestReq.Rows[0]["Age"].ToString();
//                                    FAge = "OBX|5|NM|30525-0^Age^LN||" + Age + "|yr|||||F"; 
//                                }
//                                catch (Exception ex) 
//                                {
//                                    FAge = "OBX|5|NM|30525-0^Age^LN||||||||F";
//                                }

//                                /*MSH|^~\&|LIS|Laboratory|MEK-9100|Laboratory|20150903131247||OML^O33^OML_O33|LAWAM00000001|P|2.5|||NE|AL||UNICODE UTF-8|||LAB-28^IHE<CR>
//PID|||1234567890||Smith^John^^^^^L||19800502|M<CR>
//PV1|||Room0001<CR>
//SPM|||||||||||P^Patientspecimen^HL70369<CR>
//SAC|||SAMPLEID0001<CR>
//ORC|NW<CR>
//OBR|1|20150903101333||CBC^CBC order^99UNK||||||||||||12345^Roe^Richard<CR>
//ORC|NW|20150903101333<CR>
//OBR|1|20150903101333||DIFF^WBC Differential order^99UNK||||||||||||12345^Roe^Richard<CR>*/


                            //    sb.Append(@"MSH|^~\&|LIS|Laboratory|MEK-9100|Laboratory|20150903143047||OML^O33^OML_O33|LAWAM00000004|P|2.5|||NE|AL||UNICODE UTF-8|||LAB-28^IHE" + (char)13);
                            //    //         PID|||1234567890||Iruthaya^Raj^^^^^L||19911010|M
                            //    sb.Append("PID|||09876543||Test^Patient^^^^^L||19911010|M" + (char)13);
                            //    sb.Append("PV1|||Room0001" + (char)13);
                            //    sb.Append("SPM|||||||||||P^Patientspecimen^HL70369" + (char)13);
                            //    sb.Append("SAC|||" + LI_DispPatientID + (char)13);
                            //    sb.Append("ORC|NW" + (char)13);
                            //    sb.Append("OBR|1|20150903101333||CBC^CBC order^99UNK||||||||||||12345^Roe^Richard" + (char)13);
                            //    sb.Append("ORC|NW" + (char)13);
                            //    //                                        Man,Woman,Child 
                            //    sb.Append("OBR|1|20150903101333||DIFF^WBC Differential order^99UNK||||||||||||12345^Roe^Richard" + (char)13);
                            //    sp.Port = 5002;

                            //    strTestOrder = sb.ToString();
                            //}
                            //else 
                            
                            //{
                            //    sb = new StringBuilder();
                            //    sb.Append( @"MSH|^~\&|LIS|Laboratory|MEK-9100|Laboratory|20150903143047||OML^O33^OML_O33|LAWAM00000004|P|2.5|||NE|AL||UNICODE UTF-8|||LAB-28^IHE" + (char)13);
                            //    //         PID|||1234567890||Iruthaya^Raj^^^^^L||19911010|M
                            //    sb.Append("PID|||09876543||Test^Patient^^^^^L||19911010|M" + (char)13);
                            //    sb.Append("PV1|||Room0001" + (char)13);
                            //    sb.Append("SPM|||||||||||P^Patientspecimen^HL70369" + (char)13);
                            //    sb.Append("SAC|||" + LI_DispPatientID + (char)13);
                            //    sb.Append("ORC|NW" + (char)13);
                            //    sb.Append("OBR|1|20150903101333||CBC^CBC order^99UNK||||||||||||12345^Roe^Richard" + (char)13);
                            //    sb.Append("ORC|NW" + (char)13);
                            //    //                                        Man,Woman,Child 
                            //    sb.Append("OBR|1|20150903101333||DIFF^WBC Differential order^99UNK||||||||||||12345^Roe^Richard" + (char)13);
                            //    sp.Port = 5002;
                            //    strTestOrder = sb.ToString();
                                  
                            //}
                            //sp.Port = 5002;
                           
                            //sp.Write(strTestOrder);
                            //sp.DisplayString = "Order Send For :" + strQueryID;
                        
                            //sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\SendTestOrder.log");
                            //sw.WriteLine(strTestOrder);
                            //sw.Close();
                               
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