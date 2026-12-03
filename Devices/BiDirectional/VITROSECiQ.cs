using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO.Ports;
using System.Net;
using System.Data;
class VITROSECiQ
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
    ClsMachineoutput objMachineOutput = new ClsMachineoutput();
    DAL objDAL;
    public VITROSECiQ(MIFSerialPort sp)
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
                    case (char)5:
                        sp.Write(((char)6).ToString());
                        break;
                    case (char)2:
                        strDataReceived = null;
                        break;
                    case (char)21:
                        System.Threading.Thread.Sleep(5000);
                        sp.Write(((char)4).ToString());
                        break;

                    case (char)23:
                        //sp.Write(((char)6).ToString());
                        //LI_ETBstring = strDataReceived.Substring(1, strDataReceived.Length - 1);
                        //LI_SaveString = LI_SaveString + LI_ETBstring;
                        //LI_ETBstring = null;
                        //strDataReceived = null;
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

                    case (char)4:
                        if (LI_QPatientID != null)
                        {
                            eot = 1;
                            sp.Write(((char)5).ToString());
                        }
                        break;
                    case (char)6:
                        if (eot == 1 && Convert.ToString(LI_QPatientID) != null && Convert.ToString(LI_QPatientID) != "")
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

    public void SaveData(string str, MIFSerialPort sp)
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
                            break;
                        case "O":
                            parray = sarray[j].Split('|');
                            parray = parray[2].ToString().Split('^');
                            objMachineOutput.LIMO_LabID = parray[0].ToString().Trim();
                            LI_DispPatientID = parray[0].ToString();
                            break;
                        case "R":
                            warray = sarray[j].Split('|');
                            tarray = warray[2].ToString().Split('^');
                            tarray = tarray[3].ToString().Split('+');

                            objMachineOutput.LIMM_NAME = sp.MachineName;
                            objMachineOutput.LIMT_TestID = tarray[1].ToString();
                            objMachineOutput.LIMO_Results = warray[3].ToString();
                            objMachineOutput.LIMO_Alarm = warray[6].ToString();
                            objMachineOutput.LIMM_ID = sp.MachineID;
                            objMachineOutput.LIMO_CreatedDttm = String.Format("{0:MM/dd/yyyy HH:mm:ss}", DateTime.Now);
                            objMachineOutput.LIMO_Direction = "BIDIRECTIONAL";
                            objMachineOutput.MachineOutputManipulation(DAL.DBClient);

                            sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;
                            break;
                        case "P":
                            LI_InterfaceStatus = 2;
                            break;
                        case "Q":
                            //LI_QPatientID = "";
                            //parray = str.Split('|');
                            //parray = parray[14].Split('^');
                            //LI_QPatientID = parray[2].ToString().Trim();

                            //sp.DisplayString = "Query  :" + LI_QPatientID;
                            break;
                        case "L":
                            eot = 1;
                            LI_QPatientID = "99";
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
    public void SendTest(string strPatientId, MIFSerialPort sp)
    {

        LI_QPatientID = "123456";
        string str = null;

        string PatientName = null;
        string PatientAge = null;
        string PatientSex = null;
        string PatientID = null;
        string PatientDOB = null;
        string PatientTestList = null;
        DataTable dtTestReq;
        int frameNumber = 1;
        try
        {
            QueryCalling QC = new QueryCalling();
            if (DAL.DBClient == "ATTUNE")
            {
                 dtTestReq = QC.GetPatientInfo(sp.MachineID, LI_QPatientID, DAL.DBClient);
            }
            else
            {
                 dtTestReq = QC.GetPatientInfo(sp.MachineID, LI_QPatientID, DAL.DBClient);
            }
            if (dtTestReq.Rows.Count > 0)
            {

                PatientInfo(dtTestReq, out PatientName, out PatientID, out PatientAge, out PatientSex, out PatientDOB, out PatientTestList);

                //sp.Write(((char)5).ToString());
                System.Threading.Thread.Sleep(2000);
                str = (frameNumber).ToString() + "H|\\^&|||HOST|||||||||20050202111917" + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(2000);
                frameNumber = (frameNumber + 1) % 8;
                //                                  P|1|111-11-1111          ||| Doe^Jane^M          ||| FB               ||||||||| | | | | | | | 5002^Surgery | | | | | | | | | |
                //                                  P|1|"+ billno +"         |||" + PatientName + "^^|||"+ sex         + "|||||||||||||||||||||||||||
                str = (frameNumber).ToString() + "P|1|" + LI_QPatientID + "|||" + PatientName + "^^|||" + PatientSex + "|||||||||||||||||||||||||||" + ((char)13).ToString() + ((char)3).ToString();
                //str = (frameNumber).ToString() + "P|1|"+ LI_QPatientID + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(2000);

                for (int k = 0; k <= dtTestReq.Rows.Count - 1; k++)
                {
                    PatientTestList = PatientTestList + dtTestReq.Rows[k]["MachineTestID"].ToString() + "+1\\";
                }
                if (PatientTestList != null)
                {
                    PatientTestList = PatientTestList.Substring(0, PatientTestList.Length - 1);
                }
                frameNumber = (frameNumber + 1) % 8;
                str = (frameNumber).ToString() + "O|1|" + LI_QPatientID + "||^^^ 1.0+" + PatientTestList + "|R||||||N||||4||||||||||O||||||" + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(2000);

                frameNumber = (frameNumber + 1) % 8;
                str = (frameNumber).ToString() + "L|1|N" + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(2000);

                sp.Write(((char)4).ToString());
                eot = 0;
                str = "";
                LI_QPatientID = null;
            }
            else
            {
                LI_DispPatientID = "No Test Found";
                LI_QPatientID = null;
                eot = 0;
                str = "";

            }



        }
        catch (Exception ex)
        {

        }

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
            //PatientNumber = dtTestReq.Rows[0]["PatientID"].ToString();
            PatientAge = dtTestReq.Rows[0]["Age"].ToString();
            PatientSex = dtTestReq.Rows[0]["Sex"].ToString();

            strTestList = "";

            #region DataFectching

            PatientName = dtTestReq.Rows[0]["Name"].ToString().Replace(".", " ");

            if (PatientName.Trim().Length > 20)
            {
                PatientName = PatientName.Substring(0, 20);
            }

            
            #endregion
        }
        catch (Exception excp)
        {
        }
    }
}
