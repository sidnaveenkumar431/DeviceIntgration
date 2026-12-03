using System;
using System.Collections.Generic;
using System.Text;
using System.IO.Ports;
using System.Net;
using System.Data;
using System.IO;
class ABBOTT_CELLDYN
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

    public ABBOTT_CELLDYN(MIFServer sp)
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
                        strDataReceived = strDataReceived + chrReceive;
                        if (strDataReceived.Contains("COMMENT"))
                        {
                            sp.Write(((char)6).ToString());
                            LI_ETBstring = strDataReceived.Substring(1, strDataReceived.Length - 1);
                            LI_SaveString = LI_SaveString + LI_ETBstring;
                            objMachineOutput.LIMO_LabID = "";
                            SaveData(LI_SaveString, sp);
                            strDataReceived = null;
                            LI_SaveString = null;
                        }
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
                    sw = File.AppendText(System.Windows.Forms.Application.StartupPath + "\\t0.txt");
                    sw.WriteLine(sarray[j].ToString());
                    sw.Close();
                    if (sarray[j].ToString() != "" && sarray[j].ToString().Contains("PID"))
                    {
                        tarray = sarray[j].Split(new char[] { ((char)59) }, StringSplitOptions.RemoveEmptyEntries);
                        if (tarray.Length > 0)
                        {
                            sw = File.AppendText(System.Windows.Forms.Application.StartupPath + "\\t1.txt");
                            sw.WriteLine(tarray[0].ToString());
                            sw.Close();
                            try
                            {

                                sw = File.AppendText(System.Windows.Forms.Application.StartupPath + "\\t2.txt");

                                sw.WriteLine(tarray[1].ToString());
                                sw.Close();
                                if (tarray[1].ToString() != "")
                                {
                                    objMachineOutput.LIMO_LabID = tarray[1].ToString().Trim();
                                }
                            }
                            catch (Exception es)
                            {
                                sw = File.AppendText(System.Windows.Forms.Application.StartupPath + "\\PID_EMPTY.txt");
                                sw.WriteLine(DateTime.Now.ToString() + " SaveData : " + es.Message);
                                sw.Close();
                            }
                        }
                    }

                    if (sarray[j].Trim().Contains("MCH") || sarray[j].Trim().Contains("WBC") || sarray[j].Trim().Contains("RBC") || sarray[j].Trim().Contains("HGB") || sarray[j].Trim().Contains("HCT") || sarray[j].Trim().Contains("MCV") || sarray[j].Trim().Contains("MCHC") || sarray[j].Trim().Contains("RDW") || sarray[j].Trim().Contains("PLT") || sarray[j].Trim().Contains("MPV") || sarray[j].Trim().Contains("LYM") || sarray[j].Trim().Contains("LYM%") || sarray[j].Trim().Contains("MID%") || sarray[j].Trim().Contains("MID") || sarray[j].Trim().Contains("GRA%") || sarray[j].Trim().Contains("GRA%"))
                                {

                                   
                                    sw = File.AppendText(System.Windows.Forms.Application.StartupPath + "\\barcode.txt");
                                    sw.WriteLine(objMachineOutput.LIMO_LabID.ToString());
                                    sw.Close();

                                    warray = sarray[j].Split(new char[] { ((char)59) }, StringSplitOptions.RemoveEmptyEntries);
                                    objMachineOutput.LIMT_TestID = warray[0].ToString();
                                    objMachineOutput.LIMO_Results = warray[1].ToString();
                                    objMachineOutput.LIMM_ID = sp.MachineID;
                                    objMachineOutput.LIMM_NAME = sp.MachineName;
                                    objMachineOutput.LIMO_Alarm = ".";
                                    objMachineOutput.LIMO_Units = "";
                                    objMachineOutput.LIMO_Direction = "UNIDIRECTIONAL";
                                    objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                    sw = File.AppendText(System.Windows.Forms.Application.StartupPath + "\\test.txt");
                                    sw.WriteLine(objMachineOutput.LIMT_TestID.ToString());
                                    sw.Close();
                                    sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;

                                }

                   
                }
            }
            objMachineOutput.LIMO_LabID = "";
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

                str = Convert.ToString(frameNumber) + "P|1|" + PatientID.Trim() + "|" + PatientID.Trim() + "||" + PatientName.ToString() + "|||" + sex + "|||||||||||||||||APOLLO" + ((char)13).ToString() + ((char)3).ToString();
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
        PatientName = dtTestReq.Rows[0]["Name"].ToString().Replace(".", "").Replace(",", "");

        if (PatientName.Trim().Length > 20)
        {
            PatientName = PatientName.Substring(0, 20);
        }


        strTestList = "";


        #endregion
    }
}
