using System;
using System.Data;
using System.IO.Ports;
using System.Net;
using System.IO;
using System.Configuration;

/// <summary>
        /// Summary description for Class1
/// </summary>
public class THUNDERBOLT
{
    #region "Variable Declaration"
    StreamWriter sw;
    static string strQueryRecord = null;
    static string strDataReceived = null;
    static string strETBstring = null;
    int frameNumber = 0;
    static string QPatientID = null;
    static string RPatientID = null;
    static string strSaveString = null;
    static int eot = 0;
    char sendChar = '0';
    long CheckSumValue;
    bool boolSendTest = false;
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
    string MachineID;
    ClsMachineoutput objMachineOutput = new ClsMachineoutput();
    DAL objDAL;
    #endregion

    public THUNDERBOLT(MIFServer sp)
    {
        
    }

    public void QueryManipulation(string strReceived, MIFServer sp)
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
                        if (LI_QPatientID != null)
                        {
                            eot = 1;
                            sp.Write(((char)5).ToString());
                          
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
                        LI_SaveString = null;

                        break;
                    //case (char)13:
                    //    sp.Write(((char)6).ToString());
                    //    LI_ETBstring = strDataReceived.Substring(1, strDataReceived.Length - 1);
                    //    LI_SaveString = LI_SaveString + LI_ETBstring;
                    //    SaveData(LI_SaveString, sp);
                    //    strDataReceived = null;
                    //    LI_SaveString = null;
                    //    break;
                    case (char)6:
                        //if (eot == 1 && LI_QPatientID != null)
                        //{
                        //     SendTest(LI_QPatientID, sp);
                        //}
                        if (eot == 1 && LI_QPatientID != null)
                        {
                            
                        string strPatientid   = LI_QPatientID;
                           // SendTest(LI_QPatientID, sp);
                            DataTable dtTestReq;
                            string str;
                            string PatientName = null;
                            string PatientAge = null;
                            string PatientSex = null;
                            string PatientID = null;
                            string PatientDOB = null;
                            string PatientTestList = null;
                            objDAL = new DAL();
                            
                            try
                            {
                                dtTestReq = new DataTable();
                                QueryCalling QC = new QueryCalling();
                                dtTestReq = QC.GetPatientInfo(sp.MachineID, strPatientid.Trim(), DAL.DBClient);
                                if (dtTestReq.Rows.Count > 0)
                                {

                                    if (H_Rec == false)
                                    {
                                        frameNumber = (frameNumber + 1) % 8;
                                        str = Convert.ToString(frameNumber) + "H|\\^&|||LIS|||||||P|LIS2-A2|20101022162157" + ((char)13).ToString() + ((char)3).ToString();
                                        CheckSum(str);
                                        sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                                        H_Rec = true;
                                        continue;
                                    }


                                     if (P_Rec == false)
                                {
                                        P = P + 1;
                                        frameNumber = (frameNumber + 1) % 8;
                                        str = Convert.ToString(frameNumber) + "P|" + P + "||" + strPatientid + "" + ((char)13).ToString() + ((char)3).ToString();
                                        CheckSum(str);
                                        sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                                         P_Rec = true;
                                         continue;
                                }

                                     if (O_Rec == false)
                                     {

                                         for (int k = 0; k <= dtTestReq.Rows.Count - 1; k++)
                                         {
                                             frameNumber = (frameNumber + 1) % 8;
                                             PatientTestList = "^^^" + dtTestReq.Rows[k]["MachineTestID"].ToString();
                                             O = O + 1;
                                             str = Convert.ToString(frameNumber) + "O|" + O + "|" + strPatientid + "||" + PatientTestList + "|R" + ((char)13).ToString() + ((char)3).ToString();
                                             CheckSum(str);
                                             sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                                             PatientTestList = "";
                                             
                                         }
                                         O_Rec = true;
                                         continue;
                                     }
                                        
                                     if (L_Rec == false)
                                {
                                            frameNumber = (frameNumber + 1) % 8;
                                            str = Convert.ToString(frameNumber) + "L|1|N" + ((char)13).ToString() + ((char)3).ToString();
                                            CheckSum(str);
                                            sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2)+ ((char)13).ToString() + ((char)10).ToString());
                                            L_Rec = true;
                                            continue;
                                }

                                     if (L_Rec == true)
                                     {
                                         sp.Write(((char)4).ToString());
                                         H_Rec = false;
                                         P_Rec = false;
                                         O_Rec = false;
                                         L_Rec = false;
                                         framenumber = 0;
                                         eot = 0;
                                         LI_QPatientID = null;
                                         strPatientid = "";
                                     }
                                    }
                                    else
                                    {
                                        LI_QPatientID = null;
                                        eot = 0;
                                        str = "";

                                    }
                                }
                           // }
                            catch (Exception ex)
                            {
                                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_Log_MediInterface.log");
                                sw.WriteLine(DateTime.Now + " : SendData : " + ex.Message);
                                sw.Close();
                            }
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
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Log_CentaurXP.txt");
            sw.WriteLine(DateTime.Now + " : CentaurXP_Quer Manip: " + ex.Message);
            sw.Close();
        }

    }
    bool H_Rec = false;
     bool   P_Rec = false;
        bool   O_Rec = false;
        bool L_Rec = false;
        int framenumber = 0;
        int P = 0;
        int O = 0;
        static string[] PIDarray = new string[] { };
        static int pidCount = 0;
        static int pidCount1 = 0;

        public void SaveData(string str, MIFServer sp)
    {
        bool Status = false;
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
                        case "R":
                            LI_InterfaceStatus = 5;

                            warray = sarray[j].Split('|');
                            
                                tarray = warray[3].ToString().Split('^');
                               
                                   
                                        objMachineOutput.LIMM_NAME = sp.MachineName;
                                        objMachineOutput.LIMT_TestID = warray[2].ToString().Trim('^');
                                        objMachineOutput.LIMO_Results =  tarray[1].ToString();
                                        //objMachineOutput.LIMO_Alarm = warray[6].ToString();
                                        objMachineOutput.LIMO_Alarm = "";
                                        objMachineOutput.LIMO_Units = ".";

                                        objMachineOutput.LIMM_ID = sp.MachineID;
                                        objMachineOutput.LIMO_CreatedDttm = String.Format("{0:MM/dd/yyyy HH:mm:ss}", DateTime.Now);
                                        objMachineOutput.LIMO_Direction = "BIDIRECTIONAL";
                                        objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                        sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;
                                   
                           
                            break;
                        case "O":
                            LI_InterfaceStatus = 3;
                            parray = sarray[j].Split('|');
                            parray = parray[2].ToString().Split('^');
                            objMachineOutput.LIMO_LabID = parray[0].ToString();
                            LI_DispPatientID = parray[0].ToString();

                            break;
                        case "P":
                            LI_InterfaceStatus = 2;

                            break;
                        case "Q":
                            //Q|1|^1665917^0030^C|^1665917^0030^C|ALL||||||||O
                            LI_InterfaceStatus = 4;
                            parray = sarray[j].Split('|');
                           // sarray = parray[2].Split('^');
                            LI_QPatientID = LI_QPatientID + parray[2].ToString();
                            
                            //PIDarray = null;
                            //PIDarray = LI_QPatientID.Split(new[] { '^' }, StringSplitOptions.RemoveEmptyEntries);
                            //pidCount = PIDarray.Length;
                            //pidCount1 = PIDarray.Length;
                            break;

                            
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
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Log_CentaurXP.txt");
            sw.WriteLine(DateTime.Now + " : CentaurXP_SaveData: " + ex.Message);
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

            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Log_CentaurXP.txt");
            sw.WriteLine(DateTime.Now + " : CentaurXP_CheckSum: " + ex.Message);
            sw.Close();
        }




    }
    string strPatientid="";

    public void SendTest(string strPatienti, MIFServer sp)
    {
        DataTable dtTestReq;
        string str;
        string PatientName = null;
        string PatientAge = null;
        string PatientSex = null;
        string PatientID = null;
        string PatientDOB = null;
        string PatientTestList = null;
        objDAL = new DAL();
        int framenumber = 0;
        try
        {
            strPatienti = strPatienti.Substring(0, strPatienti.Length - 1);
            int P = 0;
            int O = 0;
            string[] RowCount = new string[] { };
            RowCount = strPatienti.Split('^');
            dtTestReq = new DataTable();
            QueryCalling QC = new QueryCalling();
            frameNumber = (frameNumber + 1) % 8;
            str = Convert.ToString(frameNumber) + "H|\\^&|||LIS|||||||P|LIS2-A2|20101022162157" + ((char)13).ToString() + ((char)3).ToString();
            CheckSum(str);
            sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
            for (int i = 0; i <= RowCount.Length - 1; i++)
            {
                strPatientid = RowCount[i].ToString();
                dtTestReq = QC.GetPatientInfo(sp.MachineID, strPatientid.Trim(), DAL.DBClient);

                if (dtTestReq.Rows.Count > 0)
                {
                    // PatientInfo(dtTestReq, out PatientName, out PatientID, out PatientAge, out PatientSex, out PatientDOB, out PatientTestList);
                    P = P + 1;
                    frameNumber = (frameNumber + 1) % 8;
                    str = Convert.ToString(frameNumber) + "P|" + P + "||" + strPatientid + "" + ((char)13).ToString() + ((char)3).ToString();
                    CheckSum(str);
                    sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                    System.Threading.Thread.Sleep(800);


                    for (int k = 0; k <= dtTestReq.Rows.Count - 1; k++)
                    {
                        frameNumber = (frameNumber + 1) % 8;
                        PatientTestList = "^^^" + dtTestReq.Rows[k]["MachineTestID"].ToString();
                        O = O + 1;
                        str = Convert.ToString(frameNumber) + "O|" + O + "|" + strPatientid + "||" + PatientTestList + "|R" + ((char)13).ToString() + ((char)3).ToString();
                        CheckSum(str);
                        sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                        PatientTestList = "";
                        System.Threading.Thread.Sleep(800);
                    }
                    if (RowCount.Length - 1 == i)
                    {
                        frameNumber = (frameNumber + 1) % 8;
                        str = Convert.ToString(frameNumber) + "L|1|N" + ((char)13).ToString() + ((char)3).ToString();
                        CheckSum(str);
                        sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                        System.Threading.Thread.Sleep(500);
                        sp.Write(((char)4).ToString());

                    }


                    O = 0;
                    eot = 0;
                    str = "";
                    dtTestReq.Clear();
                    LI_QPatientID = null;
                    strPatientid = "";

                }
                else
                {
                    LI_QPatientID = null;
                    eot = 0;
                    str = "";

                }
            }
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_Log_MediInterface.log");
            sw.WriteLine(DateTime.Now + " : SendData : " + ex.Message);
            sw.Close();
        }
    }
    private void CheckandSendFrame(string str, MIFServer sp)
    {
        try
        {

            decimal decframe240 = 0;
            string str1;
            if (str.Length > 240)
            {
                decframe240 = Convert.ToDecimal((decimal)str.Length / 240);
                decframe240 = System.Math.Ceiling(decframe240);

                for (int j = 1; j <= decframe240; j++)
                {
                    if (str.Length > 240)
                    {
                        str1 = str.Substring(0, 240);
                        str = str.Substring(240, str.Length - 240);
                        frameNumber = (frameNumber + 1) % 8;
                        str1 = (frameNumber).ToString() + str1 + ((char)23).ToString();
                        CheckSum(str1);
                        sp.Write(((char)2).ToString() + str1 + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                        frameNumber = 0;
                        System.Threading.Thread.Sleep(500);
                    }
                    else
                    {
                        str1 = str.Substring(0, str.Length);
                        frameNumber = (frameNumber + 1) % 8;
                        str1 = (frameNumber).ToString() + str1 + ((char)3).ToString();
                        CheckSum(str1);
                        sp.Write(((char)2).ToString() + str1 + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                        frameNumber = 0;
                        System.Threading.Thread.Sleep(500);
                    }
                }
            }
            else
            {
                frameNumber = (frameNumber + 1) % 8;
                str = (frameNumber).ToString() + str + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                frameNumber = 0;
                System.Threading.Thread.Sleep(500);

            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    public void PatientInfo(DataTable dtTestReq, out string PatientName, out string PatientNumber, out string PatientAge, out string PatientSex, out string PatientDOB, out string strTestList)
    {

        strTestList = "";
        PatientName = "";
        PatientNumber = "";
        PatientAge = "";
        PatientSex = "";
        PatientDOB = "";
        try
        {
            string[] strAge = new string[] { };

            strTestList = "";
            PatientAge = dtTestReq.Rows[0]["Age"].ToString();
            PatientSex = dtTestReq.Rows[0]["Sex"].ToString().Substring(0, 1).ToUpper();
            PatientNumber = "";//dtTestReq.Rows[0]["MRN"].ToString();
            strTestList = "";

           

            PatientName = dtTestReq.Rows[0]["Name"].ToString().Replace(".", " ");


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

            if (PatientName.Trim().Length > 20)
            {
                PatientName = PatientName.Substring(0, 20);
            }

            strTestList = "";
        }
        catch (Exception ex)
        {
            //throw ex;
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\_Error.txt");
            sw.WriteLine(DateTime.Now.ToString() + ":" + ex.Message);
            sw.Close();
        }
           
    }
    private int Asc(char p)
    {
        return Convert.ToInt32(((int)p).ToString());
    }
}
