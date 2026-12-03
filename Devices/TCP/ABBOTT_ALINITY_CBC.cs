using System;
using System.Collections.Generic;
using System.Text;
using System.IO.Ports;
using System.Net;
using System.Data;
using System.IO;
class ABBOTT_ALINITY_CBC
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
    bool boolSendTest = false;
    int intStatus = 0;
    string strDispPatientid = null;
    static string[] PatIDArray = null;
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
    string MachineID;
    ClsMachineoutput objMachineOutput = new ClsMachineoutput();
    DAL objDAL;
    #endregion

    string[] sarray1 = new string[] { };
    System.IO.StreamWriter sw;

    public ABBOTT_ALINITY_CBC(MIFServer sp)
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
                        SaveData(LI_SaveString,sp);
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
            sw = File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Abbott_Log.txt");
            sw.WriteLine(DateTime.Now.ToString() + " Q_Manip: " + ex.Message);
            sw.Close();
        }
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
                        case "R":
                            warray = sarray[j].Split('|');
                            tarray = warray[2].Split('^');
                            if (tarray[5] != string.Empty && tarray[5] == "F" )
                            {
                         
                                objMachineOutput.LIMT_TestID = tarray[4];
                                objMachineOutput.LIMM_ID = sp.MachineID;
                                objMachineOutput.LIMM_NAME = sp.MachineName;
                                objMachineOutput.LIMO_PatientRQC = 0;
                                objMachineOutput.LIMO_Alarm = warray[6];
                                objMachineOutput.LIMO_CreatedBy = "Admin";
                                objMachineOutput.LIMO_Direction = "BIDIRECTIONAL";
                                objMachineOutput.LIMO_CreatedDttm = String.Format("{0:MM/dd/yyyy HH:mm:ss}", DateTime.Now);
                                objMachineOutput.LIMO_Units = warray[4].ToString();
                                objMachineOutput.LIMO_Results = warray[3].ToString();

                                if (objMachineOutput.LIMO_Results != "----" && objMachineOutput.LIMO_Results != string.Empty)
                                {
                                    objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                }
                                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\TestID.txt");
                                sw.WriteLine(tarray[3] + " : " + tarray[4]);
                                sw.Close();

                                sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;
                            }
                            if (tarray[6] != string.Empty && tarray[6] == "I")
                            {

                                objMachineOutput.LIMT_TestID = tarray[3]+"I";
                                objMachineOutput.LIMM_ID = sp.MachineID;
                                objMachineOutput.LIMM_NAME = sp.MachineName;
                                objMachineOutput.LIMO_PatientRQC = 0;
                                objMachineOutput.LIMO_Alarm = warray[6];
                                objMachineOutput.LIMO_CreatedBy = "Admin";
                                objMachineOutput.LIMO_Direction = "BIDIRECTIONAL";
                                objMachineOutput.LIMO_CreatedDttm = String.Format("{0:MM/dd/yyyy HH:mm:ss}", DateTime.Now);
                                objMachineOutput.LIMO_Units = warray[4].ToString();
                                objMachineOutput.LIMO_Results = warray[3].ToString().Trim(',');

                                if (objMachineOutput.LIMO_Results != "----" && objMachineOutput.LIMO_Results != string.Empty)
                                {
                                    objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                }
                                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\TestID.txt");
                                sw.WriteLine(tarray[3] + " : " + tarray[4]);
                                sw.Close();

                                sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;
                            }
                          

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
            sw = File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Abbott_Log.txt");
            sw.WriteLine(DateTime.Now.ToString() + " SaveData : " + ex.Message);
            sw.Close();
        }
    }
    public void SendTest(string strPatientid, MIFServer sp)
    {
        DataTable dtTestReq;
        string str;
        string strTestList = null;
        string PatientName = null;
        string sex = null;
        int frameNumber = 0;
        
        string PatientAge = null;
        string PatientSex = null;
        string PatientID = null;
        string PatientDOB = null;
        string PatientTestList = null;
        try
        {
            dtTestReq = new DataTable();

            QueryCalling QC = new QueryCalling();
            dtTestReq = QC.GetPatientInfo(sp.MachineID, strPatientid.Trim(), DAL.DBClient);

            if (dtTestReq.Rows.Count > 0)
            {

                PatientInfo(dtTestReq, out PatientName, out PatientID, out PatientAge, out PatientSex, out PatientDOB, out PatientTestList);
                
                LI_InterfaceStatus = 4;
                LI_DispPatientID = strPatientid;
                frameNumber = (frameNumber + 1) % 8;
                
                str = "1H|\\^&||||||||||P|1" + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);

                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(200);

                frameNumber = (frameNumber + 1) % 8;
                //" + PatientName.ToString() + "
                str = Convert.ToString(frameNumber) + "P|1||" + PatientID.Trim() + "||" + PatientName.ToString() + "^^|||" + PatientSex + "|||||||||||||||||APOLLO" + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);

                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(200);
                frameNumber = (frameNumber + 1) % 8;

                for (int k = 0; k <= dtTestReq.Rows.Count - 1; k++)
                {

                    strTestList = strTestList + "^^^" + dtTestReq.Rows[k]["MachineTestID"].ToString() + "^0\\";
                }
                if (strTestList != null)
                {
                    strTestList = strTestList.Substring(0, strTestList.Length - 1);

                }
                if (strTestList.Contains("RET"))
                {
                    strTestList = "^^^CBC+Diff+Retic";
                }

                str = Convert.ToString(frameNumber) + "O|1|" + strPatientid.ToString() + "||" + strTestList + "|||||||N||||||||||||||Q" + ((char)13).ToString() + ((char)3).ToString(); ;
                //str = str + strTestList;
                //str = str + "|R||||||N||||||||||||||O" + ((char)13).ToString() + ((char)3).ToString();

                CheckSum(str);


                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(200);



                frameNumber = frameNumber + 1;
                str = Convert.ToString(frameNumber) + "L|1" + ((char)13).ToString() + ((char)3).ToString();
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
                LI_QPatientID = null;
                eot = 0;
                str = "";
            }
        }
        catch (Exception ex)
        {
            sw = File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Abbott_Log.txt");
            sw.WriteLine(DateTime.Now.ToString() + " SendTest: " + ex.Message);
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
            sw = File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Abbott_Log.txt");
            sw.WriteLine(DateTime.Now.ToString() + " CheckSum: " + ex.Message);
            sw.Close();
        }
    }
    private int Asc(char p)
    {
        return Convert.ToInt32(((int)p).ToString());
    }

    public void PatientInfo(DataTable dtTestReq, out string PatientName, out string PatientNumber, out string PatientAge, out string PatientSex, out string PatientDOB, out string strTestList)
    {

        string[] strAge = new string[] { };

        PatientNumber = dtTestReq.Rows[0]["PatientID"].ToString();
        PatientAge = dtTestReq.Rows[0]["Age"].ToString();
        PatientSex = dtTestReq.Rows[0]["Sex"].ToString();

        strTestList = "";

        #region DataFectching


        strAge = dtTestReq.Rows[0]["Age"].ToString().Split(' ');
        PatientDOB = strAge[0].ToString();
        PatientName = dtTestReq.Rows[0]["Name"].ToString().Replace(".", "").Replace(",", "").Trim();

        if (PatientName.Trim().Length > 20)
        {
            PatientName = PatientName.Substring(0, 20);
        }


        strTestList = "";


        #endregion
    }
}
