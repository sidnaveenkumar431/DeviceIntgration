using System;
using System.Data;
using System.IO.Ports;
using System.Net;
using System.Collections;
using System.Configuration;
using System.IO;

//SNIBE MAGLUMI 1000
class MAGLUMI1000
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
    StreamWriter sw;
    public MAGLUMI1000(MIFServer sp)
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
                        if (PatIDArray != null && PatIDArray.Count != 0)
                        {
                            eot = 1;
                            sp.Write(((char)5).ToString());
                        }
                        break;
                    case (char)23:
                        sp.Write(((char)6).ToString());
                        LI_ETBstring = strDataReceived;
                        LI_SaveString = LI_SaveString + LI_ETBstring;
                        LI_ETBstring = null;
                        strDataReceived = null;
                        break;
                    case (char)3:
                        //sp.Write(((char)6).ToString());
                        LI_ETBstring = strDataReceived;
                        LI_SaveString = LI_SaveString + LI_ETBstring;
                        SaveData(LI_SaveString, sp);
                        strDataReceived = null;
                        LI_SaveString = null;
                        break;
                    case (char)6:
                        if (eot == 1 && PatIDArray != null)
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
    public void SaveData(string str, MIFServer sp)
    {
        string[] parray = new string[] { };
        string[] warray = new string[] { };
        string[] sarray = new string[] { };
        string[] tarray = new string[] { };
        char[] parray1 = new char[] { '^', '|' };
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
                            warray = sarray[j].Split('|');
                            tarray = warray[2].Split('^');
                            tarray = tarray[3].Split('/');
                            objMachineOutput.LIMT_TestID = tarray[0];
                            objMachineOutput.LIMM_ID = sp.MachineID;
                            objMachineOutput.LIMM_NAME = sp.MachineName;

                            objMachineOutput.LIMO_Results = warray[3].ToString();
                            
                            objMachineOutput.LIMO_PatientRQC = 0;
                            objMachineOutput.LIMO_Alarm = warray[6];
                            objMachineOutput.LIMO_CreatedDttm = String.Format("{0:MM/dd/yyyy HH:mm:ss}", DateTime.Now);
                            objMachineOutput.LIMO_CreatedBy = "Admin";
                            objMachineOutput.LIMO_Direction = "BIDIRECTIONAL";
                            objMachineOutput.LIMO_Units = warray[4].ToString();
                            objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                            sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;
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
                            parray = sarray[j].Split('|');
                            tarray = parray[2].Split(new char[] { '^' }, StringSplitOptions.RemoveEmptyEntries);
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
    public void SendTest(string strPatientid, MIFServer sp)
    {
string str;
        string PatientName = null;
        string PatientAge = null;
        string PatientSex = null;
        string PatientID = null;
        string PatientDOB = null;
        string PatientTestList = null;
        //int frameNumber = 0;

        try
        {

            QueryCalling QC = new QueryCalling();
            DataTable dtTestReq = QC.GetPatientInfo(sp.MachineID, LI_QPatientID, DAL.DBClient);

            if (dtTestReq.Rows.Count > 0)
            {
                PatientInfo(dtTestReq, out PatientName, out PatientID, out PatientAge, out PatientSex, out PatientDOB, out PatientTestList);

                str = @"H|\^&||PSWD|Maglumi User|||||Lis||P|E1394-97|" + DateTime.Now.ToString("yyyyMMdd") + ((char)13).ToString();

                str = str + "P|1||" + PatientID.Trim() + "||" + PatientName + "^||" + PatientDOB + "|" + PatientSex + "|" + ((char)13).ToString();
                //str = str + "P|1" + ((char)13).ToString();

                for (int k = 0; k <= dtTestReq.Rows.Count - 1; k++)
                {
                    str += "O|" + (k + 1) + "|" + strPatientid.Trim() + "||" + "^^^" + dtTestReq.Rows[k]["MachineTestID"].ToString() + "|R" + ((char)13).ToString();
                }

                str = str + "L|1|N" + ((char)13).ToString();

                sp.Write(((char)2).ToString() + str + ((char)3).ToString());

                sp.Write(((char)4).ToString());

                eot = 0;
                str = "";

                patidNumb = 0;

            }
            else
            {
                str = @"H|\^&||PSWD|Maglumi User|||||Lis||P|E1394-97|" + DateTime.Now.ToString("yyyyMMdd") + ((char)13).ToString();

                //str = str + "P|1||" + PatientID.Trim() + "||" + PatientName + "^||" + PatientDOB + "|" + PatientSex + "|" + ((char)13).ToString();
                str = str + "P|1" + ((char)13).ToString();

                str += "O|1|" + strPatientid.Trim() + "||" + "^^^|R" + ((char)13).ToString();
                
                str = str + "L|1|N" + ((char)13).ToString();

                sp.Write(((char)2).ToString() + str + ((char)3).ToString());

                sp.Write(((char)4).ToString());

                eot = 0;
                str = "";

                patidNumb = 0;
            }

            LI_QPatientID = null;
            eot = 0;

            str = "";
            
            LI_InterfaceStatus = 7;
            

        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "LogFileCS400.txt");
            sw.WriteLine(DateTime.Now.ToString() + ":SentTest:" + ex.Message);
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

#endregion
        }
        catch (Exception excp)
        {
        }
    }
}