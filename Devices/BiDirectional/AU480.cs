using System;
using System.Collections.Generic;
using System.Text;
using System.IO.Ports;
using System.Globalization;
using System.Net;
using System.Collections;
using System.Data;
public class AU480
{
    #region "Variable Declaration"

    static string strDataReceived = null;
    static string strETBstring = null;
    static string QPatientID = null;
    static string RPatientID = null;
    static string strSaveString = null;
    static string LastMsg = null;
    static int eot = 0;
    char sendChar = '0';
    long CheckSumValue;
    bool boolSendTest = false;
    int intStatus = 0;
    System.IO.StreamWriter sw;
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

    ClsMachineoutput objMachineOutput = new ClsMachineoutput();
    DAL objDAL;

    #endregion
    public AU480(MIFSerialPort sp)
    {

    }

    public void QueryManipulation(string strReceived, MIFSerialPort sp)
    {
        char chrReceive;

        try
        {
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
                    case (char)6:
                        LastMsg = "";
                        break;
                    case (char)23:
                        LI_ETBstring = strDataReceived.Substring(1, strDataReceived.Length - 1);
                        LI_SaveString = LI_SaveString + LI_ETBstring;
                        LI_ETBstring = null;
                        strDataReceived = null;
                        break;
                    case (char)3:
                        LI_ETBstring = strDataReceived;
                        LI_SaveString = LI_SaveString + LI_ETBstring;
                        sp.Write(((char)6).ToString());
                        SaveData(LI_SaveString, sp);

                        strDataReceived = null;
                        strDataReceived = null;
                        LI_SaveString = null;
                        break;
                    case (char)21:
                        if (LastMsg != "")
                        {
                            sp.Write(LastMsg);
                            System.Threading.Thread.Sleep(500);
                            sp.Write(((char)2).ToString() + "SE" + ((char)3).ToString());
                            LastMsg = "";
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
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Log_AU480.Log");
            sw.WriteLine(DateTime.Now + ": QueryManip : " + ex.Message);
            sw.Close();
        }
    }
    public void SaveData(string strSTFReceivedText, MIFSerialPort sp)
    {
        string PatientName = null;
        string PatientAge = null;
        string PatientSex = null;
        string PatientID = null;
        string PatientDOB = null;
        string PatientTestList = null;

        string strResultstr = String.Empty;
        Hashtable hset = null;
        string[] rarray = null;
        ArrayList myList = new ArrayList();

        DataTable dtTestReq = new DataTable();
        string str = String.Empty; ;
        string strTestList = String.Empty;
        int j = 1;
        try
        {
            if (strSTFReceivedText != null)
            {
                switch (strSTFReceivedText.Substring(0, 2))
                {
                    case "R ":
                        LI_QPatientID = strSTFReceivedText.Substring(14, strSTFReceivedText.Length - 14).Trim();

                        if (LI_QPatientID != "")
                        {
                            dtTestReq = new DataTable();
                            QueryCalling QC = new QueryCalling();
                            dtTestReq = QC.GetPatientInfo(sp.MachineID, LI_QPatientID, DAL.DBClient);

                            if (dtTestReq.Rows.Count > 0)
                            {
                                PatientInfo(dtTestReq, out PatientName, out PatientID, out PatientAge, out PatientSex, out PatientDOB, out PatientTestList);

                                string Sex = dtTestReq.Rows[0]["Sex"].ToString();

                                if (Sex.Trim() != "")
                                {
                                    Sex = Sex.Substring(0, 1).ToUpper() + "0";
                                }
                                else
                                {
                                    Sex = "M0";
                                }
                                PatientName = dtTestReq.Rows[0]["Name"].ToString().Trim().Replace(".", " ");
                                PatientName = PatientName.Replace(" ", "");
                                if (PatientName.Trim().Length > 20)
                                {
                                    PatientName = PatientName.Substring(0, 20);
                                }
                                str = strSTFReceivedText.Substring(1, strSTFReceivedText.Length - 1);
                                str = str.Replace('N', ' ');
                                str = "S" + str + "    E";

                                strTestList = "";
                                for (int i = 0; i <= dtTestReq.Rows.Count - 1; i++)
                                {
                                    strTestList += dtTestReq.Rows[i]["MachineTestID"].ToString();
                                }

                                str = str + Sex + PatientDOB + "00" + PatientName.PadRight(20);

                                str = str + strTestList;

                                sp.Write(((char)2).ToString() + str + ((char)3).ToString());

                                LastMsg = ((char)2).ToString() + str + ((char)3).ToString();

                                System.Threading.Thread.Sleep(500);
                                sp.Write(((char)2).ToString() + "SE" + ((char)3).ToString());
                                sp.DisplayString = "Send Order" + LI_QPatientID;
                            }
                            else
                            {
                                str = "S" + strSTFReceivedText.Substring(1, strSTFReceivedText.Length - 1) + "    EM00000" + "".PadRight(20);
                                strTestList = "";
                                str = str.Replace('N', ' ');
                                str = str + "M00000                    " + strTestList;
                                System.Threading.Thread.Sleep(500);
                                sp.Write(((char)2).ToString() + str + ((char)3).ToString());
                                System.Threading.Thread.Sleep(500);
                                sp.Write(((char)2).ToString() + "SE" + ((char)3).ToString());
                                sp.DisplayString = LI_QPatientID + " No Order";

                            }
                        }
                        else
                        {
                            str = "S" + strSTFReceivedText.Substring(1, strSTFReceivedText.Length - 1) + "    EM00000" + "".PadRight(20);
                            strTestList = "";
                            str = str.Replace('N', ' ');
                            str = str + "M00000                    " + strTestList;
                            System.Threading.Thread.Sleep(500);
                            sp.Write(((char)2).ToString() + str + ((char)3).ToString());
                            System.Threading.Thread.Sleep(500);
                            sp.Write(((char)2).ToString() + "SE" + ((char)3).ToString());
                            sp.DisplayString = LI_QPatientID + " No Order";
                        }
                        break;
                    case "D ":
                        //                                                             SampleID 20 char
                        objMachineOutput.LIMO_LabID = strSTFReceivedText.Substring(13, 20).Trim();
                        strResultstr = strSTFReceivedText.Substring(64, strSTFReceivedText.Length - 64);
                        myList.Clear();
                        rarray = strResultstr.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                        hset = new Hashtable();
                        for (int icount = 0; icount < rarray.Length - 1; icount += 2)
                        {

                            objMachineOutput.LIMT_TestID = rarray[icount];
                            if (rarray[icount + 1].Contains("/"))
                                continue;
                            if (!rarray[icount + 1].Contains("r"))
                            {
                                objMachineOutput.LIMO_Results = Convert.ToDouble(rarray[icount + 1]).ToString();
                                objMachineOutput.LIMO_Alarm = "";
                            }
                            else
                            {
                                objMachineOutput.LIMO_Results = Convert.ToDouble(rarray[icount + 1].Substring(0, rarray[icount + 1].Length - 1)).ToString();
                                objMachineOutput.LIMO_Alarm = rarray[icount + 1].Substring(rarray[icount + 1].Length - 1, 1);
                            }
                            objMachineOutput.LIMM_ID = sp.MachineID;
                            objMachineOutput.LIMM_NAME = sp.MachineName;
                            objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                            sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;
                        }
                        break;
                };
            }
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Log_AU480.Log");
            sw.WriteLine(DateTime.Now + ": SaveData : " + ex.Message);
            sw.Close();
        }
    }

    public void PatientInfo(DataTable dtTestReq, out string PatientName, out string PatientNumber, out string PatientAge, out string PatientSex, out string PatientDOB, out string strTestList)
    {

        string[] strAge = new string[] { };

        PatientNumber = "";
        PatientAge = dtTestReq.Rows[0]["Age"].ToString();
        PatientSex = dtTestReq.Rows[0]["Sex"].ToString();

        strTestList = "";

        #region DataFectching


        strAge = dtTestReq.Rows[0]["Age"].ToString().Split(' ');
        PatientDOB = strAge[0].ToString();
        PatientDOB = String.Format("{0:00}", Convert.ToInt32(PatientDOB));
        PatientName = dtTestReq.Rows[0]["Name"].ToString().Replace(".", " ");

        if (PatientName.Trim().Length > 20)
        {
            PatientName = PatientName.Substring(0, 20);
        }

        #endregion
    }
}

