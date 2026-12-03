using System.Collections.Generic;
using System.Text;
using System.IO.Ports;
using System.Globalization;
using System.Net;
using System.Collections;
using System.Data;
using System;
using System.Configuration;
class AU400
{
    public AU400(MIFSerialPort sp)
    {

    }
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
    string strDispResult = null;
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
    System.IO.StreamWriter sw;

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
                    case (char)4:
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
                        System.Threading.Thread.Sleep(500);
                        SaveData(LI_SaveString, sp);
                        strDataReceived = null;
                        strDataReceived = null;
                        LI_SaveString = null;
                        break;
                    default:
                        strDataReceived = strDataReceived + chrReceive;
                        break;
                }
            }
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\AU400_Error.txt");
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
        ArrayList myList = new ArrayList();
        DataTable dtTestReq = new DataTable();
        string str = String.Empty; ;
        string strTestList = String.Empty;
        int j = 1;
        objDAL = new DAL();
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

                                str = "S" + strSTFReceivedText.Substring(1, strSTFReceivedText.Length - 1) + "    E";

                                str += PatientSex + PatientDOB+"00" + PatientName.PadLeft(20, ' ') + PatientAge.PadLeft(20, ' ') + "".PadLeft(20, ' ') + "".PadLeft(20, ' ');

                                for (int k = 0; k <= dtTestReq.Rows.Count - 1; k++)
                                {
                                    strTestList = strTestList + dtTestReq.Rows[k]["MachineTestID"].ToString();
                                }

                                str = str + strTestList;
                                System.Threading.Thread.Sleep(5000);
                                sp.Write(((char)2).ToString() + str + ((char)3).ToString());
                                System.Threading.Thread.Sleep(1000);

                                LI_InterfaceStatus = 4;
                                LI_DispPatientID = LI_QPatientID;

                                sp.DisplayString = "Send WorkOrder :" + LI_QPatientID + ": " + strTestList;
                            }
                            else
                            {
                                sp.DisplayString = "No Order :" + LI_QPatientID;
                                System.Threading.Thread.Sleep(200);
                            }
                        }
                        break;
                    case "D ":
                        objMachineOutput.LIMO_LabID = strSTFReceivedText.Substring(10, 20).Trim();
                        j = 1;
                        strResultstr = strSTFReceivedText.Substring(118, strSTFReceivedText.Length - 118);
                        myList = new ArrayList();
                        for (int intTestResult = 0; intTestResult < (strResultstr.Length / 13); intTestResult++)
                        {
                            myList.Add(strResultstr.Substring(j - 1, 13));
                            j = j + 13;
                        }
                        for (int i = 0; i <= myList.Count - 1; i++)
                        {
                            string strTestId = "";
                            strTestId = myList[i].ToString().Substring(0, 2);

                            objMachineOutput.LIMT_TestID = strTestId.ToString();
                            objMachineOutput.LIMO_Results = myList[i].ToString().Substring(2, 9).Trim();
                            if (objMachineOutput.LIMO_Results != "")
                            {
                                objMachineOutput.LIMO_Results = Convert.ToDouble(objMachineOutput.LIMO_Results).ToString();
                            }
                            objMachineOutput.LIMO_Alarm = myList[i].ToString().Substring(11, 2).Trim();
                            objMachineOutput.LIMM_ID = sp.MachineID;
                            objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                            sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;
                        }
                        break;
                };
            }
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\AU400_Error.txt");
            sw.WriteLine(DateTime.Now + ": SaveData : " + ex.Message);
            sw.Close();
        }
    }
    public void PatientInfo(DataTable dtTestReq, out string PatientName, out string PatientNumber, out string PatientAge, out string PatientSex, out string PatientDOB, out string strTestList)
    {
         PatientName = "";
         PatientAge = "";
         PatientSex = "M0";
         PatientNumber = "";
         PatientDOB = "00";
         strTestList = "";

        try
        {
            string[] strAge = new string[] { };

            PatientNumber = "";
            PatientAge = dtTestReq.Rows[0]["Age"].ToString();
            PatientSex = dtTestReq.Rows[0]["Sex"].ToString();

            strAge = dtTestReq.Rows[0]["Age"].ToString().Split(' ');
            PatientDOB = strAge[0].ToString();
            PatientDOB = String.Format("{0:00}", Convert.ToInt32(PatientDOB));

            if (PatientSex == "M")
            {
                PatientSex = "M0";
            }
            else if (PatientSex == "F")
            {
                PatientSex = "F0";
            }
            else
            {
                 PatientSex = "U0";
            }
            strTestList = "";

         
                PatientName = dtTestReq.Rows[0]["Name"].ToString().Replace(".", " ");

            if (PatientName.Trim().Length > 20)
            {
                PatientName = PatientName.Substring(0, 20);
            }
        }
        catch (Exception excp)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\AU400_Error.txt");
            sw.WriteLine(DateTime.Now + ": PatientInfo : " + excp.Message);
            sw.Close();
        }
    }
}
