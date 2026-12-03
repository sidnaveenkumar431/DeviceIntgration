using System;
using System.Collections.Generic;
using System.Text;
using System.IO.Ports;
using System.Net;
using System.Data;
class KONAI60
{

    #region "Variable Declaration"
    static string strDataReceived = null;
    static string strETBstring = null;
    static string QPatientID = null;
    static string RPatientID = null;
    static string strSaveString = null;
    static int eot = 0;
    char sendChar = '0';
    int AckCheck = 0;
    int EnqCheck = 0;
    int Commstatus = 0;
    long CheckSumValue;

    bool boolSendTest = false;
    int intStatus = 0;
    string strDispPatientid = null;

    static string[] PatIDArray = null;

    static string QPatientID1;
    public static string LI_QPatientID1
    {
        set
        {
            QPatientID1 = value;
        }
        get
        {
            return QPatientID1;
        }
    }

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
    public int LI_AckCheck
    {
        set
        {
            AckCheck = value;
        }
        get
        {
            return AckCheck;
        }
    }
    public int LI_EnqCheck
    {
        set
        {
            EnqCheck = value;
        }
        get
        {
            return EnqCheck;
        }
    }
    public int LI_CommStatus
    {
        set
        {
            Commstatus = value;
        }
        get
        {
            return Commstatus;
        }
    }
    string MachineID;
    ClsMachineoutput objMachineOutput = new ClsMachineoutput();
    DAL objDAL;
    #endregion

    string[] sarray1 = new string[] { };

    System.IO.StreamWriter sw;
    public KONAI60(MIFServer sp)
    {
        //   MachineID = mid;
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
                        LI_CommStatus = 1;
                        sp.Write(((char)6).ToString());
                        break;
                    case (char)4:
                        LI_CommStatus = 0;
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
                    case (char)6:
                        if (EnqCheck == 1)
                        {
                            EnqCheck = 0;
                            sp.Write(((char)4).ToString());
                            LI_InterfaceStatus = 100;
                        }
                        if (eot == 1 && LI_QPatientID != null)
                        {
                            SendTest(LI_QPatientID1, sp);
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

        }
    }
    public void SendEnq(MIFServer sp)
    {
        sp.Write(((char)5).ToString());
        EnqCheck = 1;
    }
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
                        case "P":
                            break;
                        case "R":
                            LI_InterfaceStatus = 5;
                            LI_DispPatientID = objMachineOutput.LIMO_LabID.ToString().Trim();
                            warray = sarray[j].Split('|');
                            objMachineOutput.LIMM_NAME = sp.MachineName;
                            tarray = warray[2].Split('^');
                            objMachineOutput.LIMT_TestID = tarray[3].ToString().Replace('^', ' ').Trim();
                            objMachineOutput.LIMO_Results = warray[3].ToString().Trim();
                            objMachineOutput.LIMO_Alarm = warray[6].ToString();
                            objMachineOutput.LIMM_ID = sp.MachineID;
                            objMachineOutput.LIMO_CreatedDttm = String.Format("{0:MM/dd/yyyy HH:mm:ss}", DateTime.Now);
                            objMachineOutput.LIMO_Direction = "BIDIRECTIONAL";
                            objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                            sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;
                            break;
                        case "O":
                            LI_InterfaceStatus = 3;
                            parray = sarray[j].Split('|');
                            parray = parray[2].Split('^');
                            objMachineOutput.LIMO_LabID = parray[0].ToString();
                            LI_DispPatientID = objMachineOutput.LIMO_LabID;
                            break;
                        case "Q":
                            LI_InterfaceStatus = 4;
                            parray = str.Split('|');
                            sarray1 = parray[2].Split('^');
                            LI_QPatientID = sarray1[1];
                            LI_QPatientID1 += sarray1[1] + ",";
                            //arrPatientID = sarray1[1] + ",";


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

        }
    }
    public void SendTest(string strPatientid, MIFServer sp)
    {
        string PatientName = null;
        string PatientAge = null;
        string PatientSex = null;
        string PatientID = null;
        string PatientDOB = null;
        string PatientTestList = null;

        string str;
        string strTestList = null;
        int frameNumber = 0;
        
        string[] strarpatientID = strPatientid.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

        try
        {

            for (int z = 0; z <= strarpatientID.Length - 1; z++)
            {
                QueryCalling QC = new QueryCalling();
                DataTable dtTestReq = QC.GetPatientInfo(sp.MachineID, LI_QPatientID, DAL.DBClient);
                if (dtTestReq.Rows.Count > 0)
                {
                    PatientInfo(dtTestReq, out PatientName, out PatientID, out PatientAge, out PatientSex, out PatientDOB, out PatientTestList);
                    frameNumber = (frameNumber + 1) % 8;
                    str = Convert.ToString(frameNumber) + @"H|\^&||||||||||P" + ((char)13).ToString() + ((char)3).ToString();

                   
                    CheckSum(str);
                    sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                    System.Threading.Thread.Sleep(200);


                    frameNumber = (frameNumber + 1) % 8;
                   
                    str = Convert.ToString(frameNumber) + "P|1|" + strPatientid.Trim() + "|||||||||||||||||||||||" + ((char)13).ToString() + ((char)3).ToString();
                    CheckSum(str);
                    sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                    System.Threading.Thread.Sleep(200);

                    frameNumber = (frameNumber + 1) % 8;
                   str = Convert.ToString(frameNumber) + "O|1|" + strPatientid.Trim() + "^0.0^0^0||";
                     str = str + strTestList.Substring(0, strTestList.Length - 1);  //3O|1|SampleID_07^0.0^0^0||^^^ISE_test\^^^Photo_reflex_test\^^^Photometric_test
                     str += "|R||||||||||1||||||||||O" + ((char)13).ToString() + ((char)3).ToString();

                    CheckSum(str);
                    sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                    System.Threading.Thread.Sleep(200);
                    
                    frameNumber = frameNumber + 1;
                    str = Convert.ToString(frameNumber) + "L|1|N" + ((char)13).ToString() + ((char)3).ToString();
                    CheckSum(str);
                    sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                    System.Threading.Thread.Sleep(200);
                    sp.Write(((char)4).ToString());

                    eot = 0;
                    str = "";
                    LI_QPatientID = null;
                }
                else
                {
                    sp.Write(((char)4).ToString());
                    System.Threading.Thread.Sleep(200);

                    sp.Write(((char)5).ToString());
                    System.Threading.Thread.Sleep(200);
                    eot = 0;
                    str = "";
                }
            }
            LI_QPatientID = null;
            LI_QPatientID1 = null;
            strarpatientID = null;
        }
        catch (Exception ex)
        {
            sp.Write(((char)4).ToString());
            System.Threading.Thread.Sleep(200);
            sp.Write(((char)5).ToString());
            System.Threading.Thread.Sleep(200);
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
    private int Asc(char p)
    {
        return Convert.ToInt32(((int)p).ToString());
    }
    public void PatientInfo(DataTable dtTestReq, out string PatientName, out string PatientNumber, out string PatientAge, out string PatientSex, out string PatientDOB, out string strTestList)
    {

        string[] strAge = new string[] { };
        PatientName = "";
        PatientNumber = "";
        PatientAge = "";
        PatientSex = "";
        PatientDOB = "";
        strTestList = "";
        try
        {
            PatientNumber = dtTestReq.Rows[0]["PatientID"].ToString();
            PatientAge = dtTestReq.Rows[0]["Age"].ToString();
            PatientSex = dtTestReq.Rows[0]["Sex"].ToString();


            if (PatientAge != null && PatientAge != "")
            {
                strAge = PatientAge.Split(' ');
                PatientAge = strAge[0].Trim();
                int Year = Convert.ToInt32(PatientAge);
                PatientDOB = ((Convert.ToInt32(DateTime.Now.Year)) - Year).ToString();
                PatientDOB = PatientDOB + DateTime.Now.ToString("MMdd");
            }
            else
            {
                PatientDOB = DateTime.Now.ToString("MM/dd/yyyy");
            }
            strTestList = "";

            #region DataFectching

            PatientName = dtTestReq.Rows[0]["Name"].ToString().Replace(".", " ");

            if (PatientName.Trim().Length > 20)
            {
                PatientName = PatientName.Substring(0, 20);
            }

            List<string> strTestList1 = new List<string>();
            for (int i = 0; i <= dtTestReq.Rows.Count - 1; i++)
            {
                switch (dtTestReq.Rows[0]["MachineTestID"].ToString().Trim())
                {

                    default:
                        strTestList = strTestList + "^^^" + dtTestReq.Rows[i]["MachineTestID"].ToString().Trim() + @"^1\";
                        break;
                }
            }
            if (strTestList.Length > 0)
            {
                strTestList = strTestList.Substring(0, strTestList.Length - 1);
            }
            #endregion
        }
        catch (Exception excp)
        {
        }
    }
}
