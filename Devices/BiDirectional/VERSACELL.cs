using System;
using System.Data;
using System.IO.Ports;
using System.Net;

/// <summary>
/// Summary description for Class1
/// </summary>
public class VERSACELL
{

    #region "Variable Declaration"
    
    static string strDataReceived = null;
    static string strETBstring = null;
    static string QPatientID = null;
    static string RPatientID = null;
    static string Sender = null;
    static string Receiver = null;
    static string Password = null;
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

    ClsMachineoutput objMachineOutput = new ClsMachineoutput();
    DAL objDAL;
    #endregion

    public VERSACELL(MIFSerialPort sp)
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
                        strDataReceived = null;
                        LI_SaveString = null;
                        break;
                    case (char)6:
                        if (eot == 1 && LI_QPatientID != null)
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
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\VersacellError_Log" + string.Format("{0:MMyyyy}", System.DateTime.Now) + ".txt");
            sw.WriteLine(string.Format("{0:ddMMyyyy hhmmss tt}", System.DateTime.Now) + " : QueryVers : " + ex.Message);
            sw.Close();
        }
    }
    public void SaveData(string str, MIFSerialPort sp)
    {

        bool Status = false;
        string[] parray = new string[] { };
        string[] warray = new string[] { };
        string[] sarray = new string[] { };
        string[] tarray = new string[] { };
        string[] harray = new string[] { };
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
                            harray = sarray[j].Split('|');
                            Password = harray[3];
                            Sender = harray[4];
                            Receiver = harray[9];
                            break;
                        case "R":
                            LI_InterfaceStatus = 5;

                            warray = sarray[j].Split('|');
                            if (warray[13].ToString().ToUpper() == "ADVIA CENTAUR")
                            {
                                if (warray.Length > 6)
                                {
                                    tarray = warray[2].ToString().Split('^');
                                    if (tarray.Length > 7)
                                    {
                                        if (tarray[7].ToString() == "DOSE")
                                        {
                                            objMachineOutput.LIMM_NAME = sp.MachineName;
                                            objMachineOutput.LIMT_TestID = tarray[3].ToString();
                                            objMachineOutput.LIMO_Results = warray[3].ToString();
                                            objMachineOutput.LIMO_Alarm = warray[6].ToString();
                                            objMachineOutput.LIMM_ID = sp.MachineID;
                                            objMachineOutput.LIMO_CreatedDttm = String.Format("{0:MM/dd/yyyy HH:mm:ss}", DateTime.Now);
                                            objMachineOutput.LIMO_Direction = "BIDIRECTIONAL";

                                            objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                            Status = true;
                                        }
                                    }
                                }
                            }
                            else if (warray[13].ToString() == "ADVIA1800")
                            {
                                tarray = warray[2].ToString().Split('^');
                                objMachineOutput.LIMM_NAME = sp.MachineName;
                                objMachineOutput.LIMT_TestID = tarray[3].ToString();
                                objMachineOutput.LIMO_Results = warray[3].ToString();
                                objMachineOutput.LIMO_Alarm = warray[7].ToString();
                                objMachineOutput.LIMM_ID = sp.MachineID;
                                objMachineOutput.LIMO_CreatedDttm = String.Format("{0:MM/dd/yyyy HH:mm:ss}", DateTime.Now);
                                objMachineOutput.LIMO_Direction = "BIDIRECTIONAL";
                                objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                            }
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
                            LI_InterfaceStatus = 4;
                            parray = str.Split('|');
                            LI_QPatientID = parray[2].Replace("^", "");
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
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\VersacellError_Log" + string.Format("{0:MMyyyy}", System.DateTime.Now) + ".txt");
            sw.WriteLine(string.Format("{0:ddMMyyyy hhmmss tt}", System.DateTime.Now) + " : SaveVers : " + ex.Message);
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

        }
    }
    public void SendTest(string strPatientid, MIFSerialPort sp)
    {
        DataTable dtTestReq;
        string str;
        string strTestList = null;
        string sex = null;
        objDAL = new DAL();


        string PatientName = null;
        string PatientAge = null;
        string PatientSex = null;
        string PatientID = null;
        string PatientDOB = null;


        try
        {

            dtTestReq = new DataTable();
            QueryCalling QC = new QueryCalling();
            dtTestReq = QC.GetPatientInfo(sp.MachineID, strPatientid.Trim(),DAL.DBClient);

            if (dtTestReq.Rows.Count > 0)
            {
                string strDateTime = string.Format("{0:yyyyMMddHHMM}", DateTime.Now);
                //     1H| \^&||DPC           |Sender      |111 Canfield Ave^Randolph^NJ^07869||(201)927-2828|N81|Receiver      ||P|1|20140222184202
                str = "1H|\\^&||"+ Password +"|"+ Receiver +"|111 Canfield Ave^Randolph^NJ^07869||(201)927-2828|N81|"+ Sender +"||P|1|"+ DateTime.Now.ToString("yyyyMMddhhmmss") + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);

                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(500);
                
                PatientName = dtTestReq.Rows[0]["Name"].ToString();
                if (PatientName.Length > 30)
                {
                    PatientName = PatientName.Substring(0, 30);
                }
                sex = dtTestReq.Rows[0]["Sex"].ToString().ToUpper();
                sex = sex.Substring(0, 1);
                str = "2P|1|" + strPatientid + "|||" + PatientName + "|||" + sex + "|||||" + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());

                System.Threading.Thread.Sleep(500);

                for (int k = 0; k <= dtTestReq.Rows.Count - 1; k++)
                {

                    strTestList = strTestList + "^^^" + dtTestReq.Rows[k]["MachineTestID"].ToString() + "\\";
                }
                if (strTestList != null)
                {
                    strTestList = strTestList.Substring(0, strTestList.Length - 1);
                }
                //     3O|1|" + strPatientid + "||" + strTestList + "|R||||1||||||||||||||||" 
                str = "3O|1|" + strPatientid + "||" + strTestList + "|R||||||||||||||||||||" + ((char)13).ToString() + ((char)3).ToString();
                // For Sample Type Arun Added "1 For Serum" in this Record
                //str = "3O|1|" + strPatientid + "||" + strTestList + "|R||||1||||||||||||||||" + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(500);
                str = "4L|1|N" + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(500);
                sp.Write(((char)4).ToString());
                eot = 0;
                str = "";
                LI_QPatientID = null;
            }
            else
            {
                LI_QPatientID = null;
                eot = 0;
                str = "";
                sp.Write(((char)4).ToString());
            }
        }
        catch (Exception ex)
        {
            sp.Write(((char)4).ToString());
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_Log" + string.Format("{0:MMyyyy}", System.DateTime.Now) + ".txt");
            sw.WriteLine(string.Format("{0:ddMMyyyy hhmmss tt}", System.DateTime.Now) + " : SendVers : " + ex.Message);
            sw.Close();
        }
    }
    private int Asc(char p)
    {
        return Convert.ToInt32(((int)p).ToString());
    }
}
