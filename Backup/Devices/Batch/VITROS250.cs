using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections;
using System.Data;
using System.IO;
using System.ComponentModel;


class VITROS250
{

    static string strDataReceived = null;
    static string strETBstring = null;
    static string QPatientID = null;
    static string RPatientID = null;
    static string strSaveString = null;
    static bool chkResult = false;
    private string strSampleID;
    static bool B_REC_Flag;
    MIFSerialPort objSpTemp;

    StringBuilder sb;
    int FileNo = 0;
    string strPatientDetails = null;
    private BackgroundWorker bw;
    System.Windows.Forms.Timer tmtVitros;
    StreamWriter sw;

    // private Hashtable hashtblTestDtl;
    
    static int eot = 0;
    char sendChar = '0';
    long CheckSumValue;
    bool boolSendTest = false;
    int intStatus = 0;
    string strDispPatientid = null;


    #region "Variable Declaration"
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


    #endregion

    public static Boolean boolReciveData = false;

    ClsMachineoutput objMachineOutput = new ClsMachineoutput();
    DAL objDAL;
    int cnt = 1;
    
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
                    case (char)1:
                        strDataReceived = null;
                        break;
                    case (char)13:
                        LI_ETBstring = strDataReceived.Substring(1, strDataReceived.Length - 1);
                        SaveData(LI_ETBstring, sp);
                        strDataReceived = null;
                        break;
                    default:
                        strDataReceived = strDataReceived + chrReceive;
                        break;
                }
            }
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Log_Vitros250.Log");
            sw.WriteLine(DateTime.Now + " : QueryManip: " + ex.Message);
            sw.Close();
        }
    }

    public void SaveData(string str, MIFSerialPort sp)
    {
        string sendStr = String.Empty;
        string[] parray = new string[] { };
        string[] warray = new string[] { };
        string[] sarray = new string[] { };
        string[] tarray = new string[] { };
        string r;
        try
        {
            int strlength = 0;
            string recChr = str.Substring(1, 1);
            switch (recChr)
            {
                case "F":
                    LI_InterfaceStatus = 2;
                    r = GetDestinationString(str.Substring(0, 1), "");

                    recChr = str.Substring(2, 1);
                    if (recChr == "R")
                    {
                        boolReciveData = true;
                    }
                    else
                    {
                    }
                    r = GetDestinationString(str.Substring(0, 1), "");
                    
                    sp.Write(r);
                    break;
                case "D":

                    LI_SaveString += str.Substring(2, str.Length - 3);


                    if (str.IndexOf("]") != -1)
                    {

                        if (str.Length < 8)
                        {
                        }
                        else
                        {
                            if (LI_SaveString.Contains(" (NO RESULT061IROR}"))
                            {
                                LI_SaveString = LI_SaveString.Replace(" (NO RESULT061IROR}", "");
                            }
                            if (LI_SaveString.Contains("MIDAS"))
                            {
                                if (LI_SaveString.Length > 20)
                                {
                                    SplitData(LI_SaveString,sp);
                                }
                                LI_SaveString = "";
                                LI_InterfaceStatus = 5;
                            }
                            else
                            {
                                //LI_SaveString += LI_SaveString;
                            }
                        }
                    }

                   
                   
                    r = GetDestinationString(str.Substring(0, 1), "");
                   
                    sp.Write(r);
                    chkResult = false;
                    break;
                case "Y":
                    string Date = String.Format("{0:MMdd}", DateTime.Now);
                    string Time = String.Format("{0:HHmmss}", DateTime.Now);
                    string strUpload = "";

                    eot = 0; break;
                case "S":
                    //clsInterfaceEnum.B_REC_Flag = false;   //needed, When autoupload 
                    LI_InterfaceStatus = 1;
                    r = GetDestinationString(str.Substring(0, 1), "S");

                    sp.Write(r);
                    break;
                case "E":
                   
                    break;
                case "N":
                    
                    break;
                case "Z":
                    LI_InterfaceStatus = 6;
                    boolReciveData = false;
                    r = GetDestinationString(str.Substring(0, 1), "S");
                   
                    sp.Write(r);
                    break;
                case "B":
                    //clsInterfaceEnum.B_REC_Flag = true;   //needed, When autoupload 
                    LI_InterfaceStatus = 6;
                    boolReciveData = false;
                    r = GetDestinationString(str.Substring(0, 1), "S");
                    
                    sp.Write(r);
                    eot = 1;
                    break;
                default:
                    LI_InterfaceStatus = 1;
                    r = GetDestinationString(str.Substring(0, 1), "");
                    
                    sp.Write(r);
                    break;
            };
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Log_Vitros250.log");
            sw.WriteLine(DateTime.Now + " : SaveData : " + ex.Message);
            sw.Close();
        }
    }

    public void SplitData(string strRec_Data,MIFSerialPort sp)
    {
        int Icount = 0;
        object strTestID;
        string strTestResult;
        string strTemp;
        int strTestID1;
        try
        {
            string[] splitDatas = strRec_Data.Split(new char[] { ']' }, StringSplitOptions.RemoveEmptyEntries);
            for (int count = 0; count < splitDatas.Length; count++)
            {
                Hashtable hashtblTestDtl = new Hashtable();
                strSampleID = splitDatas[count].Substring(25, 15);        // Read Sample ID
                strTemp = splitDatas[count].Substring(49);
                objMachineOutput.LIMO_LabID = strSampleID.ToString().Trim(); ;

                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Result_Vitros.log");
                sw.WriteLine(DateTime.Now + ": " + splitDatas[count]);
                sw.Close();


                string[] strSplit = strTemp.Split(new char[] { '}' }, StringSplitOptions.RemoveEmptyEntries);


                for (int i = 0; i < strSplit.Length - 1; i++)
                {
                    string[] Data = new string[] { };

                    if (strSplit[i].Contains("NO RESULT"))
                        continue;
                    else
                    {
                        Data = strSplit[i].Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                        if (Data.Length == 2)
                        {
                            strTestID = Convert.ToInt32(' ');
                            strTestID1 = Convert.ToInt32(strTestID);
                            strTestResult = Convert.ToString(Data[0]);
                        }
                        else
                        {
                            
                            strTestID = (int)Convert.ToChar(Data[0].Substring(0,1));
                            strTestID1 = Convert.ToInt32(strTestID);
                            strTestResult = Convert.ToString(Data[1]);
                        }
                        
                        
                        ////if (i == 0)
                        ////{
                        ////    Data = strSplit[i].Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                        ////    int intloc = 0;
                        ////    intloc = strSplit[i].IndexOf("1.000");
                        ////    //strTestID = (int)Convert.ToChar(strSplit[i].Substring(6, 1));
                        ////    if (Data.Length == 2)
                        ////    {
                        ////        strTestID =Convert.ToInt32(" ");
                        ////        strTestID1 = Convert.ToInt32(strTestID);
                        ////        strTestResult = Convert.ToString(Data[0]);
                        ////    }
                        ////    else
                        ////    {
                        ////        strTestID = (int)Convert.ToChar(Data[0].Remove(0, 5));
                        ////        strTestID1 = Convert.ToInt32(strTestID);
                        ////        strTestResult = Convert.ToString(Data[1]);
                        ////    }
                        ////}
                        ////else
                        ////{
                        ////    Data = strSplit[i].Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                        ////    string strTempTestID = "";
                        ////    strTempTestID = Data[0];
                        ////    if (strTempTestID.Length == 2)
                        ////    {
                        ////        strTestID = (int)Convert.ToChar(Data[0].Substring(1, 1));
                        ////        strTestID1 = Convert.ToInt32(strTestID);
                        ////        strTestResult = Convert.ToString(Data[1]);
                        ////    }
                        ////    else
                        ////    {
                        ////        strTestID = (int)Convert.ToChar(Data[0]);
                        ////        strTestID1 = Convert.ToInt32(strTestID);
                        ////        strTestResult = Convert.ToString(Data[1]);
                        ////    }
                        ////}

                        //for (int i = 0; i < strSplit.Length - 1; i++)
                        //{
                        //    if (strSplit[i].Contains("NO RESULT"))
                        //        continue;

                        //    if (strSplit[i].Contains("MIDAS"))
                        //    {
                        //    }
                        //    else
                        //    {
                        //        if (i == 0)
                        //        {

                        //            int intloc = 0;
                        //            intloc = strSplit[i].IndexOf("1.000");
                        //            //strTestID = (int)Convert.ToChar(strSplit[i].Substring(6, 1));
                        //            strTestID = (int)Convert.ToChar(strSplit[i].Substring(intloc + 5, 1));
                        //            strTestID1 = Convert.ToInt32(strTestID);
                        //            strTestResult = Convert.ToString(strSplit[i].Substring(7, 8));
                        //        }
                        //        else
                        //        {
                        //            string strTempTestID = "";
                        //            strTempTestID = strSplit[i].Substring(0, 4).Trim().Replace(" ", "");
                        //            if (strTempTestID.Length == 3)
                        //            {
                        //                strTestID = (int)Convert.ToChar(strSplit[i].Substring(2, 1));
                        //                strTestID1 = Convert.ToInt32(strTestID);
                        //                strTestResult = Convert.ToString(strSplit[i].Substring(4, 8));
                        //            }
                        //            else
                        //            {
                        //                strTestID = (int)Convert.ToChar(strSplit[i].Substring(0, 1));
                        //                strTestID1 = Convert.ToInt32(strTestID);
                        //                strTestResult = Convert.ToString(strSplit[i].Substring(1, 8));
                        //            }                                                
                        //        }
                        LI_DispPatientID = objMachineOutput.LIMO_LabID.ToString();
                        objMachineOutput.LIMM_NAME = sp.MachineName;
                        objMachineOutput.LIMT_TestID = strTestID1.ToString();
                        objMachineOutput.LIMO_Results = getNumeric(Convert.ToString(strTestResult).Trim());
                        objMachineOutput.LIMO_Alarm = "";
                        objMachineOutput.LIMO_Direction = "BIDIRECTIONAL";
                        objMachineOutput.LIMM_ID = sp.MachineID;
                        objMachineOutput.LIMO_CreatedDttm = String.Format("{0:MM/dd/yyyy HH:mm:ss}", DateTime.Now);
                        if (objMachineOutput.LIMO_Results != "0")
                        {
                            objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                        }
                        sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Log_Vitros250.log");
            sw.WriteLine(DateTime.Now + " : SplitData : " + ex.Message);
            sw.Close();
        }
    }

    public string GetDestinationString(string sSendingData, string strType)
    {

        string result = "";
        int ichecksum = 1;
        int iFileLength = 0;

        if (strType == "S")
        {
            sSendingData += "Y";
        }
        else
        {
            sSendingData += "Y";
        }
        iFileLength = sSendingData.Length;
        iFileLength = iFileLength + 32;

        iFileLength = iFileLength + ichecksum;
        string WithoutCheckSum = "" + (char)iFileLength + "" + sSendingData;
        string CheckSumValue = chksum(WithoutCheckSum);
        result = ((char)1).ToString() + WithoutCheckSum + CheckSumValue + ((char)13).ToString();


        return result;
    }

    public string chksum(string objDestbyte)
    {
        int SUM = 0;
        string chksum = String.Empty;
        char ctemp;
        for (int icm = 0; icm <= objDestbyte.Length - 1; icm++)
        {
            SUM += Asc(Convert.ToChar(objDestbyte.Substring(icm, 1)));
        }
        ctemp = Convert.ToChar((SUM + ((SUM & 192) / 64) & 63));
        char c = (char)((int)ctemp + 32);
      
        chksum = "" + c;

        return chksum;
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

    private int Asc(char p)
    {
        return Convert.ToInt32(((int)p).ToString());
    }
    
    public static string getNumeric(string s)
    {
        string stemp = null;
        int dcount = 0;
        if (s.Trim().Contains("RESULT"))
        {
            stemp = "0";
        }
        else
        {
            for (int i = 0; i <= s.Length - 1; i++)
            {
                if ((IsDecimal(s.Substring(i, 1))) || (s.Substring(i, 1) == "."))
                {
                    if (s.Substring(i, 1) == ".")
                    {
                        dcount++;
                    }
                    if (dcount <= 1)
                    {
                        stemp = stemp + s.Substring(i, 1);
                    }
                }
            }
        }

        

        if (stemp.Trim() == "")
        {
            stemp = "0";
        }

        return stemp;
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

    public VITROS250(MIFSerialPort sp)
    {
        bw = new BackgroundWorker();
        this.bw.DoWork += new DoWorkEventHandler(this.backgroundWorker1_DoWork);

        tmtVitros = new System.Windows.Forms.Timer();
        tmtVitros.Tick += objTimer_Tick;
        tmtVitros.Enabled = true;
        tmtVitros.Interval = 5000;
        objSpTemp = sp;
    }

    private void objTimer_Tick(object sender, EventArgs e)
    {
        try
        {
            tmtVitros.Enabled = false;

            if ((!bw.IsBusy))
            {
                bw.RunWorkerAsync();
            }
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Vitros_Error.txt");
            sw.WriteLine(DateTime.Now.ToString() + ":ObjTimer_Tick:" + ex.Message);
            sw.Close();
        }
        finally
        {
            tmtVitros.Enabled = true;
        }
    }

    public string Sendtest(string strPatientId)
    {
        DataTable dtTestReq;
        string str = null;
        string strTestList = null;
        string PatientName = null;
        string sex = null;
        int frameNumber = 1;
        int chrsequence = 34;
        try
        {
            sb = new StringBuilder();
            dtTestReq = new DataTable();
            QueryCalling QC = new QueryCalling();

            // READ THE MACHINE TESTID AND NAME
            dtTestReq = QC.GetPatientInfo(objSpTemp.MachineID, strPatientId);


            if (dtTestReq.Rows.Count > 0)
            {
                string strUpload = "";

                if (strPatientId.Length != 15)
                {
                    strPatientId = strPatientId.Trim();
                    strPatientId = strPatientId.PadLeft(15, ' ');
                }
                for (int k = 0; k <= dtTestReq.Rows.Count - 1; k++)
                {
                    char chrTest = ' ';
                    chrTest = Convert.ToChar(Convert.ToInt32(dtTestReq.Rows[k]["MachineTestID"].ToString()));
                    if (chrTest == '#')
                    {
                        strTestList += "##";

                    }
                    else
                    {
                        strTestList += chrTest;
                    }
                }


                string PatName = null;
                if (dtTestReq.Rows[0]["Name"].ToString().Length > 25)
                {
                    PatName = dtTestReq.Rows[0]["Name"].ToString().Substring(0, 25);
                }
                else if (dtTestReq.Rows[0]["Name"].ToString().Length < 25)
                {
                    PatName = dtTestReq.Rows[0]["Name"].ToString().Trim();
                    PatName = PatName.PadLeft(25, ' ');
                }


                if (strPatientId.ToString().Contains("UR") || strPatientId.ToString().Contains("PC"))
                {
                    strPatientDetails += strPatientId + "30 5.000" + strTestList + "]";
                }
                else
                {
                    strPatientDetails += strPatientId + "10 1.000" + strTestList + "|" + PatName + "]";
                }
            }
            else
            {
            }

        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Log_Vitros250.log");
            sw.WriteLine(DateTime.Now + " : SendTest : " + ex.Message);
            sw.Close();
        }
        return strPatientDetails;
    }

    public void sendDetails(string strPatDetails)
    {
        try
        {
            string strUpload = "";
            int cnt = 34;
            char s = Convert.ToChar(cnt);
            strUpload = GetDestinationString(" S", "");
            objSpTemp.Write(strUpload);
            System.Threading.Thread.Sleep(500);

            FileNo = (FileNo + 1) % 9;

            strUpload = GetDestinationString("!FSFILE" + FileNo + ".D", "");
            objSpTemp.Write(strUpload);
            System.Threading.Thread.Sleep(500);


            decimal decframe87 = 0;
            int strstartpos = 0;
            string str1 = null;
            if (strPatientDetails.Length > 87)
            {
                decframe87 = Convert.ToDecimal((decimal)strPatientDetails.Length / 87);
                decframe87 = System.Math.Ceiling(decframe87);
                for (int j = 1; j <= decframe87; j++)
                {
                    if (strPatientDetails.Length > 87)
                    {
                        str1 = strPatientDetails.Substring(0, 87);
                        strPatientDetails = strPatientDetails.Substring(87, strPatientDetails.Length - 87);
                        strUpload = s.ToString() + "D" + str1;
                        strUpload = GetDestinationString(strUpload, "");
                        objSpTemp.Write(strUpload);
                        System.Threading.Thread.Sleep(500);

                    }
                    else
                    {
                        str1 = strPatientDetails.Substring(0, strPatientDetails.Length);
                        strUpload = s.ToString() + "D" + str1;
                        strUpload = GetDestinationString(strUpload, "");
                        objSpTemp.Write(strUpload);
                        System.Threading.Thread.Sleep(500);
                    }
                    cnt += 1;
                    s = Convert.ToChar(cnt);
                }
            }
            else
            {
                strUpload = s.ToString() + "D" + strPatientDetails.ToString();
                strUpload = GetDestinationString(strUpload, "");
                objSpTemp.Write(strUpload);
                System.Threading.Thread.Sleep(500);
            }

            strUpload = s.ToString() + "Z";
            strUpload = GetDestinationString(strUpload, "");
            objSpTemp.Write(strUpload);
            System.Threading.Thread.Sleep(500);

            cnt += 1;
            s = Convert.ToChar(cnt);
            strUpload = s.ToString() + "B";
            strUpload = GetDestinationString(strUpload, "");
            objSpTemp.Write(strUpload);
            System.Threading.Thread.Sleep(500);
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Log_Vitros250.log");
            sw.WriteLine(DateTime.Now + " : SendDetails : " + ex.Message);
            sw.Close();
        }

    }

    private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
    {
        if (B_REC_Flag)
        {
            QueryCalling QC = new QueryCalling();
            DataTable dt = new DataTable();
            
            // READ TOP 10 SAMPLEID WHICH IS PENDING
            dt = QC.GetPedingBarCodeInfo(objSpTemp.MachineID);

            string strPatientDetails = "";
            try
            {
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i <= dt.Rows.Count - 1; i++)
                    {
                        strPatientDetails = "";

                        strPatientDetails = Sendtest(Convert.ToString(dt.Rows[i]["BarCode"].ToString()));

                        if (B_REC_Flag)
                        {
                            QC.InsertBatchSampleID(objSpTemp.MachineID, dt.Rows[i]["BarCode"].ToString());
                        }
                        else
                        {
                            break;
                        }
                    }
                    if (strPatientDetails.Length > 0)
                    {
                        sendDetails(strPatientDetails);

                    }
                }
                else
                {
                }
            }

            catch (Exception ex)
            {
                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Log_Vitros250.log");
                sw.WriteLine(DateTime.Now + " : BGW_SendTest : " + ex.Message);
                sw.Close();
            }
            finally
            {

            }
        }
    }


}
