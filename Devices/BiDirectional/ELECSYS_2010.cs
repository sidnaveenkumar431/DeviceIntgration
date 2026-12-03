using System;
using System.Collections.Generic;
using System.Text;
using System.IO.Ports;
using System.Net;
using System.Data;
class ELECSYS2010
{
    #region "Variable Declaration"
   
    static string strDataReceived = null;
    static string strETBstring = null;
    static string QPatientID = null;
    static string RPatientID = null;
    static string strSaveString = null;
    static string strResults = null;
    static int eot = 0;
    char sendChar = '0';
    long CheckSumValue;
    int intStatus = 0;
    string strDispPatientid = null;
    public string LI_DispResults
    {
        set
        {
            strResults = value;
        }
        get
        {
            return strResults;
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
    //  string MachineID;
    ClsMachineoutput objMachineOutput = new ClsMachineoutput();
    DAL objDAL;
    #endregion

    string[] sarray1 = new string[] { };

    int MachineID;
    public ELECSYS2010(MIFSerialPort sp)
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
                    case (char)13:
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

        }
    }
    public void SaveData(string str,MIFSerialPort sp)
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
                            objMachineOutput.LIMM_NAME = sp.MachineName;
                            objMachineOutput.LIMM_ID = sp.MachineID;
                            LI_DispPatientID = objMachineOutput.LIMO_LabID.ToString().Trim();
                            warray = sarray[j].Split('|');
                            tarray = warray[2].Split('^');
                            objMachineOutput.LIMT_TestID = tarray[3].ToString().Replace('^', ' ').Trim();
                            objMachineOutput.LIMO_Results = warray[3].ToString().Trim();
                            objMachineOutput.LIMO_Alarm = warray[6].ToString();
                            objMachineOutput.LIMO_CreatedDttm = String.Format("{0:MM/dd/yyyy HH:mm:ss}", DateTime.Now);
                            objMachineOutput.LIMO_Direction = "BIDIRECTIONAL";
                            objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                            break;
                        case "O":
                            LI_InterfaceStatus = 3;
                            parray = sarray[j].Split('|');
                            objMachineOutput.LIMO_LabID = parray[2].ToString();
                            LI_DispPatientID = objMachineOutput.LIMO_LabID;
                            break;
                        case "Q":
                            LI_InterfaceStatus = 4;
                            parray = str.Split('|');
                            sarray1 = parray[2].Split('^');
                            LI_QPatientID = sarray1[1];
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
    public void SendTest(string strPatientid, MIFSerialPort sp)
    {
        DataTable dtTestReq;
        string str;
        string strTestList = null;
        string PatientName = null;
        string sex = null;
        int frameNumber = 0;
        objDAL = new DAL();
        try
        {
            dtTestReq = new DataTable();

            if (!strPatientid.Contains("-"))
            {
                QueryCalling QC = new QueryCalling();
                dtTestReq = QC.GetPatientInfo(sp.MachineID, strPatientid.Trim(), DAL.DBClient);
            }
            if (dtTestReq.Rows.Count > 0)
            {
                LI_InterfaceStatus = 4;
                LI_DispPatientID = strPatientid;
                frameNumber = (frameNumber + 1) % 8;

                str = Convert.ToString(frameNumber) + "H|\\^&|||ASTM-Host" + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(500);

                frameNumber = (frameNumber + 1) % 8;

                str = Convert.ToString(frameNumber) + "P|1||" + strPatientid.Trim() + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(500);

                frameNumber = (frameNumber + 1) % 8;
                str = Convert.ToString(frameNumber) + "O|1|" + strPatientid + "|" + sarray1[2].ToString() + "^" + sarray1[3].ToString() + "^" + sarray1[4].ToString() + "^^" + sarray1[6].ToString() + "^" + sarray1[7].ToString() + "|";
                for (int k = 0; k <= dtTestReq.Rows.Count - 1; k++)
                {
                    strTestList = strTestList + "^^^" + dtTestReq.Rows[k]["LIMT_TESTID"].ToString() + "^0\\";
                }
                if (strTestList != null)
                {
                    strTestList = strTestList.Substring(0, strTestList.Length - 1);
                }
                str = str + strTestList;
                str = str + "|R||||||N||||||||||||||O" + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(500);

                frameNumber = frameNumber + 1;
                str = Convert.ToString(frameNumber) + "L|1|N" + ((char)13).ToString() + ((char)3).ToString();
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
                sp.Write(((char)4).ToString());
                LI_QPatientID = null;
                eot = 0;
                str = "";
            }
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
}
