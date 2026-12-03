using System;
using System.Collections.Generic;
using System.Text;
using System.Net;
using System.IO.Ports;
using System.Windows;
using System.Configuration;
using System.Data;
using System.Windows.Forms;

class SYSMEXCA500
{
    System.IO.StreamWriter sw;

    #region "Variable Declaration"

    static string strDataReceived = null;
    static string strETBstring = null;
    static string QPatientID = null;
    static string RPatientID = null;
    static string strSaveString = null;
    static string strRackAndTubePostion = null;
    static int eot = 0;
    char sendChar = '0';
    long CheckSumValue;
    //bool boolSendTest = false;
    int intStatus = 0;
    string strDispPatientid = null;
    //static string[] PatIDArray = null;
    string strDispResult = null;
    public static string LI_RackAndTubePostion
    {
        set
        {
            strRackAndTubePostion = value;
        }
        get
        {
            return strRackAndTubePostion;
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

    public string LI_Result
    {
        set
        {
            strDispResult = value;
        }
        get
        {
            return strDispResult;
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
    #endregion

    public SYSMEXCA500(MIFSerialPort sp)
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
                    case (char)3:
                        sp.Write(((char)6).ToString());
                        LI_ETBstring = strDataReceived.Substring(1, strDataReceived.Length - 1);
                        LI_SaveString = LI_SaveString + LI_ETBstring;
                        SaveData(LI_SaveString,sp);
                        strDataReceived = null;
                        LI_SaveString = null;
                        break;
                    case (char)21:

                        break;
                    case (char)6:
                        string str = "";

                        if (LI_QPatientID != null)
                        {

                            #region SendTest

                            string strTestList = null;
                            int ID = 0;

                            try
                            {
                                if (eot == 1 && LI_QPatientID != null)
                                {
                                    str = "1H|\\^&|||HostName^^^^|||||CA-500" + ((char)13).ToString() + ((char)3).ToString();
                                    CheckSum(str);
                                    sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                                    eot = 2;
                                }
                                else if (eot == 2)
                                {
                                    str = "2P|1" + ((char)13).ToString() + ((char)3).ToString();
                                    CheckSum(str);
                                    sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                                    eot = 3;
                                }
                                else if (eot == 3)
                                {

                                    DataTable dtTestReq = new DataTable();
                                    QueryCalling QC = new QueryCalling();
                                    dtTestReq = QC.GetPatientInfo(sp.MachineID, LI_QPatientID,DAL.DBClient);

                                    if (dtTestReq.Rows.Count > 0)
                                    {
                                        strTestList = "";
                                        for (int k = 0; k <= dtTestReq.Rows.Count - 1; k++)
                                        {

                                            if (dtTestReq.Rows[i]["MachineTestID"].ToString() == "041" || dtTestReq.Rows[i]["MachineTestID"].ToString() == "051" || dtTestReq.Rows[i]["MachineTestID"].ToString() == "061")
                                            {
                                                ID = Convert.ToInt32(dtTestReq.Rows[i]["MachineTestID"].ToString()) - 1;
                                                strTestList = strTestList + "^^^" + string.Format("{0:000}", ID) + "^^100\\";
                                            }
                                        }
                                        if (strTestList != null)
                                        {
                                            strTestList = strTestList.Substring(0, strTestList.Length - 1);
                                        }
                                        str = "3O|1|" + LI_RackAndTubePostion + "^" + LI_QPatientID.Trim() + "^C||" + strTestList + "|R|20110329211501|||||N" + ((char)13).ToString() + ((char)3).ToString();
                                        CheckSum(str);
                                        sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                                        eot = 4;
                                    }
                                    else
                                    {
                                        str = "3O|1|" + LI_RackAndTubePostion + "^" + LI_QPatientID.Trim() + "^C||" + strTestList + "|R|20110329211501|||||N" + ((char)13).ToString() + ((char)3).ToString();
                                        CheckSum(str);
                                        sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                                        eot = 4;
                                    }
                            #endregion
                                    str = "3O|1|" + LI_RackAndTubePostion + "^" + LI_QPatientID.Trim() + "^C||" + strTestList + "|R|20110329211501|||||N" + ((char)13).ToString() + ((char)3).ToString();
                                    CheckSum(str);
                                    sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                                    eot = 4;

                                }
                                else if (eot == 4)
                                {
                                    eot = 5;
                                    str = "4L|1|N" + ((char)13).ToString() + ((char)3).ToString();
                                    CheckSum(str);
                                    sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());

                                }
                                else if (eot == 5)
                                {
                                    sp.Write(((char)4).ToString());
                                    eot = 0;
                                }
                            }
                            catch (Exception ex)
                            {
                                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_Log.txt");
                                sw.WriteLine(DateTime.Now + " : CA500_QueryManip : " + ex.Message);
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
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\CA500_Error.log");
            sw.WriteLine(DateTime.Now + " : CA500_QueryManip : " + ex.Message);
            sw.Close();
        }
    }
    public void SaveData(string str, MIFSerialPort sp)
    {
        //bool Status = false;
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
                            tarray = warray[2].ToString().Split('^');
                            objMachineOutput.LIMT_TestID = tarray[3].ToString().Trim();
                            objMachineOutput.LIMO_Results = warray[3].ToString().Trim();
                            objMachineOutput.LIMO_Alarm = tarray[6].ToString();
                            objMachineOutput.LIMO_CreatedDttm = String.Format("{0:MM/dd/yyyy HH:mm:ss}", DateTime.Now);
                            objMachineOutput.LIMO_Direction = "BIDIRECTIONAL";
                            objMachineOutput.LIMM_ID = sp.MachineID;
                            objMachineOutput.LIMM_NAME = sp.MachineName;
                            objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                            sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;
                            break;
                        case "O":

                            parray = sarray[j].Split('|');

                            if (parray[11] == "Q")
                            {
                                objMachineOutput.LIMO_IsQC = 1;
                            }
                            else
                            {
                                objMachineOutput.LIMO_IsQC = 0;
                            }

                            parray = parray[3].Split('^');
                            //objMachineOutput.LIMO_LabID = ZeroTruncation(parray[2].ToString().Trim());
                            objMachineOutput.LIMO_LabID = (parray[2].ToString().Trim());


                            LI_DispPatientID = objMachineOutput.LIMO_LabID;

                            LI_InterfaceStatus = 3;

                            break;
                        case "Q":
                            LI_InterfaceStatus = 4;
                            parray = str.Split('|');
                            parray = parray[2].Split('^');
                            LI_RackAndTubePostion = parray[0] + "^" + parray[1];
                            //LI_QPatientID = ZeroTruncation(parray[2].ToString());
                            LI_QPatientID = (parray[2].ToString().Trim());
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
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\CA500_Error.log");
            sw.WriteLine(DateTime.Now + " : SaveData : " + ex.Message);
            sw.Close();
        }
    }
    private int Asc(char p)
    {
        return Convert.ToInt32(((int)p).ToString());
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
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\CA500_Error.log");
            sw.WriteLine(DateTime.Now + " : CheckSum : " + ex.Message);
            sw.Close();
        }
    }
}