using System;
using System.Data;
using System.IO.Ports;
using System.Net;
using System.Collections;
using System.Configuration;
using System.Collections.Generic;


public class DIRUICST240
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
    bool boolSendTest = false;
    int intStatus = 0;
    string strDispPatientid = null;
    ArrayList PatIDArray = new ArrayList();
    ArrayList PatPosArray = new ArrayList();
    int patidNumb = 0;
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

    string[] sarray1 = new string[] { };
    public DIRUICST240(MIFSerialPort sp)
    {

    }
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
                        if (PatIDArray != null && PatIDArray.Count!=0)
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
                        if (eot == 1 && PatIDArray != null)
                        {
                            SendTest(PatIDArray, sp);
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
    public void SaveData(string str, MIFSerialPort sp)
    {
        string[] parray = new string[] { };
        string[] warray = new string[] { };
        string[] sarray = new string[] { };
        string[] tarray = new string[] { };
        char[] parray1 = new char[] { '^', '|' };
        try
        {
            sarray = str.Split(new char[]{(char)13},StringSplitOptions.RemoveEmptyEntries);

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
                            LI_InterfaceStatus = 4;
                            warray = sarray[j].Split('|');
                            objMachineOutput.LIMM_ID = sp.MachineID;
                            objMachineOutput.LIMM_NAME = sp.MachineName;
                            tarray = warray[2].Split('^');
                            objMachineOutput.LIMT_TestID = tarray[3].ToString().Replace('^', ' ').Trim();
                            objMachineOutput.LIMO_Results = warray[3].ToString().Trim();
                            objMachineOutput.LIMO_Alarm = warray[6].ToString();
                            objMachineOutput.LIMO_CreatedDttm = String.Format("{0:MM/dd/yyyy HH:mm:ss}", DateTime.Now);
                            objMachineOutput.LIMO_Direction = "BIDIRECTIONAL";
                            objMachineOutput.MachineOutputManipulation("INSERT_OP");
                            break;
                        case "O":
                            char[] strtemp = new char[] { '|', '^' };
                            LI_InterfaceStatus = 5;
                            parray = sarray[j].Split(strtemp);
                            if (parray[2].Trim() == "")
                            {
                                objMachineOutput.LIMO_LabID = parray[3].ToString();
                            }
                            else
                            {
                                objMachineOutput.LIMO_LabID = parray[2].ToString();
                            }
                            LI_DispPatientID = objMachineOutput.LIMO_LabID;
                            break;
                        case "Q":
                            LI_InterfaceStatus = 4;
                            parray = str.Split('|');
                            PatPosArray.Add(parray[2]);
                            tarray = parray[2].Split('^');
                            LI_QPatientID = tarray[0];
                            PatIDArray.Add(LI_QPatientID);
                            LI_DispPatientID = LI_QPatientID.ToString().Trim();
                            break;
                        case "L":
                            LI_InterfaceStatus = 4;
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
   
    public void SendTest(ArrayList strPatientid, MIFSerialPort sp)
    {
        DataTable dtTestReq;
        string str;
        string PatientName = null;
        string sex = null;
        int frameNumber = 0;

        int eotcheck = 0;

        try
        {


            if (strPatientid.Count >= 1)
            {

                for (int j = 0; j <= strPatientid.Count - 1; j++)
                {
                    
                    QueryCalling QC = new QueryCalling();
                    dtTestReq = QC.GetPatientInfo(sp.MachineID, strPatientid[j].ToString(), DAL.DBClient);
                    
                    if (dtTestReq.Rows.Count > 0)
                    {
                        LI_InterfaceStatus = 4;
                        LI_DispPatientID = strPatientid[j].ToString();
                        sarray1 = PatPosArray[j].ToString().Split('^');
                        frameNumber = (frameNumber + 1) % 8;
                        str = Convert.ToString(frameNumber) + "H|\\^&" + ((char)13).ToString() + ((char)3).ToString();
                        CheckSum(str);
                        sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                        System.Threading.Thread.Sleep(500);

                        frameNumber = (frameNumber + 1) % 8;

                        PatientName = dtTestReq.Rows[0]["Name"].ToString();
                        string age = "";
                        age = dtTestReq.Rows[0]["Age"].ToString();
                        sex = dtTestReq.Rows[0]["sex"].ToString().Substring(0, 1).ToUpper();
                        //P|1||123456||ZhangDongdong|||M||||||40^Y

                        str = Convert.ToString(frameNumber) + "P|1||" + strPatientid[j].ToString().Trim() + "||" + PatientName.ToString() + "|||" + sex + "||||||" + age + "^Y" + ((char)13).ToString() + ((char)3).ToString();
                        CheckSum(str);
                        sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                        System.Threading.Thread.Sleep(500);


                        string strdatetime = string.Format("{0:yyyyMMddHHmmss}", DateTime.Now);
                        for (int k = 0; k <= dtTestReq.Rows.Count - 1; k++)
                        {
                            frameNumber = (frameNumber + 1) % 8;
                            str = Convert.ToString(frameNumber) + "O|" + (k + 1) + "|" + strPatientid[j].ToString().Trim() + "^^" + sarray1[2].ToString() + "^" + sarray1[3].ToString() + "^" + sarray1[4].ToString() + "||";

                            str = str + "^^^" + dtTestReq.Rows[k]["LIMT_TESTID"].ToString() + "|R|" + strdatetime + "|||||||||1||||||||||O" + ((char)13).ToString() + ((char)3).ToString();
                            CheckSum(str);
                            sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                            System.Threading.Thread.Sleep(500);
                        }


                        frameNumber = (frameNumber + 1) % 8;
                        str = Convert.ToString(frameNumber) + "L|1|N" + ((char)13).ToString() + ((char)3).ToString();
                        CheckSum(str);
                        sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                        System.Threading.Thread.Sleep(500);


                        eot = 0;
                        str = "";

                        patidNumb = 0;
                    }
                    else
                    {
                        sp.Write(((char)4).ToString());
                        eotcheck = 1;
                        str = "";
                    }

                }

            }
            else
            {
                eotcheck = 1;
                sp.Write(((char)4).ToString());
            }

            if (eotcheck != 1)
            {
                sp.Write(((char)4).ToString());

            }

            LI_QPatientID = null;
            eot = 0;
            eotcheck = 0;
            str = "";
            PatIDArray.Clear();
            LI_InterfaceStatus = 7;
            sarray1 = null;
            PatPosArray.Clear();

        }
        catch (Exception ex)
        {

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

    public List<string> FrameGenerate(DataTable dtTestReq)
    {
        List<string> Frames = new List<string>();
        try
        {
            int frameNumber = 0;

            string SINID = null;
            string sex = null;
            string Name = null;
            string age = "";
            string str = "";

            //Header Record
            str = Convert.ToString(frameNumber) + "H|\\^&" + ((char)13).ToString() + ((char)3).ToString();
            CheckSum(str);
            Frames.Add(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());

            //Patient Record
            SINID = dtTestReq.Rows[0]["SINID"].ToString();
            Name = dtTestReq.Rows[0]["Name"].ToString();
            age = dtTestReq.Rows[0]["Age"].ToString();
            sex = dtTestReq.Rows[0]["sex"].ToString().Substring(0, 1).ToUpper();
            //P|1||123456||ZhangDongdong|||M||||||40^Y
            frameNumber = (frameNumber + 1) % 8;
            str = Convert.ToString(frameNumber) + "P|1||" + SINID + "||" + Name.ToString() + "|||" + sex + "||||||" + age + "^Y" + ((char)13).ToString() + ((char)3).ToString();
            CheckSum(str);
            Frames.Add(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());

            //Order Record
            string strdatetime = string.Format("{0:yyyyMMddHHmmss}", DateTime.Now);
            for (int k = 0; k <= dtTestReq.Rows.Count - 1; k++)
            {
                frameNumber = (frameNumber + 1) % 8;
                str = Convert.ToString(frameNumber) + "O|" + (k + 1) + "|" + SINID + "^^" + sarray1[2].ToString() + "^" + sarray1[3].ToString() + "^" + sarray1[4].ToString() + "||";

                str = str + "^^^" + dtTestReq.Rows[k]["LIMT_TESTID"].ToString() + "|R|" + strdatetime + "|||||||||1||||||||||O" + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                Frames.Add(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());

            }

            //Termination Record
            frameNumber = (frameNumber + 1) % 8;
            str = Convert.ToString(frameNumber) + "L|1|N" + ((char)13).ToString() + ((char)3).ToString();
            CheckSum(str);
            Frames.Add(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
        }
        catch (Exception excp)
        {
        }
        return Frames;

    }
}