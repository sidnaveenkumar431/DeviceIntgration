using System;
using System.Data;
using System.IO.Ports;
using System.Net;
using System.IO;
using System.Configuration;

/// <summary>
/// Summary description for Class1
/// </summary>
public class Ortho_Vision
{
    #region "Variable Declaration"
 
    StreamWriter sw;
    static string strQueryRecord = null;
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
    string MachineID;
    ClsMachineoutput objMachineOutput = new ClsMachineoutput();
    DAL objDAL;
    #endregion
    string ABOTestID = string.Empty;
    string ABOResults = string.Empty;
    string RhTestID = string.Empty;
    string RhResults = string.Empty;
      
    public Ortho_Vision(MIFServer sp)
    {
        objDAL = new DAL();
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
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Log_CentaurXP.txt");
            sw.WriteLine(DateTime.Now + " : CentaurXP_Quer Manip: " + ex.Message);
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
                            LI_InterfaceStatus = 5;

                            warray = sarray[j].Split('|');
                                      objMachineOutput.LIMM_NAME = sp.MachineName;
                                      objMachineOutput.LIMT_TestID = warray[2].ToString();
                                        objMachineOutput.LIMO_Results = warray[3].ToString();
                            if(objMachineOutput.LIMO_Results=="POS")
                            {
                                objMachineOutput.LIMO_Results="POSITIVE";
                            }
                            if(objMachineOutput.LIMO_Results=="NEG")
                            {
                                objMachineOutput.LIMO_Results="NEGATIVE";
                            }

                                        //if (objMachineOutput.LIMT_TestID == "ABO") 
                                        //{
                                        //    ABOTestID = objMachineOutput.LIMT_TestID;
                                        //    ABOResults = objMachineOutput.LIMO_Results;
                                        //    objMachineOutput.LIMO_Results = string.Empty;
                                        //    objMachineOutput.LIMT_TestID = string.Empty;
                                        //    break;
                                        //}
                                        //else if (objMachineOutput.LIMT_TestID == "Rh")
                                        //{
                                            RhTestID = objMachineOutput.LIMT_TestID;
                                            RhResults = objMachineOutput.LIMO_Results;
                                           // objMachineOutput.LIMO_Results ='"'+ABOResults+'"'+ " Rh "+RhResults;
                                           // objMachineOutput.LIMT_TestID = ABOTestID + RhTestID;
                                            objMachineOutput.LIMO_Alarm = "";
                                            objMachineOutput.LIMO_Units = ".";
                                            objMachineOutput.LIMM_ID = sp.MachineID;
                                            objMachineOutput.LIMO_CreatedDttm = String.Format("{0:MM/dd/yyyy HH:mm:ss}", DateTime.Now);
                                            objMachineOutput.LIMO_Direction = "BIDIRECTIONAL";
                                            objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                           // sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;
                                        //}
                                        ////objMachineOutput.LIMO_Alarm = warray[6].ToString();
                                        //else
                                        //{
                                            //objMachineOutput.LIMO_Alarm = "";
                                            //objMachineOutput.LIMO_Units = ".";
                                            //objMachineOutput.LIMM_ID = sp.MachineID;
                                            //objMachineOutput.LIMO_CreatedDttm = String.Format("{0:MM/dd/yyyy HH:mm:ss}", DateTime.Now);
                                            //objMachineOutput.LIMO_Direction = "BIDIRECTIONAL";
                                            //objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                            sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;
                                       // }
                            break;
                        case "O":
                            LI_InterfaceStatus = 3;
                            parray = sarray[j].Split('|');
                            parray = parray[2].ToString().Split('^');
                            objMachineOutput.LIMO_LabID = parray[0].Replace("*", "").ToString();

                            LI_DispPatientID = parray[0].ToString();

                            break;
                        case "P":
                            LI_InterfaceStatus = 2;

                            break;
                        case "Q":
                            LI_InterfaceStatus = 4;
                            parray = sarray[j].Split('|');
                            LI_QPatientID = parray[2].Replace("^", "");
                            strQueryRecord = str.Substring(0, str.Length - 1) + "X";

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
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Log_CentaurXP.txt");
            sw.WriteLine(DateTime.Now + " : CentaurXP_SaveData: " + ex.Message);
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

            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Log_CentaurXP.txt");
            sw.WriteLine(DateTime.Now + " : CentaurXP_CheckSum: " + ex.Message);
            sw.Close();
        }




    }


    public void SendTest(string strPatientid, MIFServer sp)
    {
        DataTable dtTestReq;
        string str;
        string PatientName = null;
        string PatientAge = null;
        string PatientSex = null;
        string PatientID = null;
        string PatientDOB = null;
        string PatientTestList = null;
        objDAL = new DAL();

        try
        {
            dtTestReq = new DataTable();
            QueryCalling QC = new QueryCalling();

            dtTestReq = QC.GetPatientInfo(sp.MachineID, strPatientid.Replace("*", "").Trim(), DAL.DBClient);
            
            if (dtTestReq.Rows.Count > 0)
            {
                PatientInfo(dtTestReq, out PatientName, out PatientID, out PatientAge, out PatientSex, out PatientDOB, out PatientTestList);

                PatientID = dtTestReq.Rows[0]["PatientID"].ToString(); 
                //str = "1H|\\^&|||Host|||||ACCP1||P|1" + ((char)13).ToString() + ((char)3).ToString();
                //      H|\\^&|||Mini LIS||||||||LIS2-A|20140530150531
                str = "1H|\\^&|||LIS_ID  ||||||||LIS2-A|" + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(500);
                
                PatientName = dtTestReq.Rows[0]["NAME"].ToString();
                if (PatientName.Length > 30)
                {
                    PatientName = PatientName.Substring(0, 30);
                }
                PatientSex = dtTestReq.Rows[0]["Sex"].ToString();
                PatientSex = PatientSex.Substring(0, 1).ToUpper();
                ///ex = "M";
                //sex = sex.Substring(0, 1);
                //      P|1|PID123456        |||Brown^Bobby^B      |||U|||||||||||||||||||||||||| 
                str = "2P|1|" + PatientID + "|||" + PatientName + "||"+PatientDOB+"|" + PatientSex + "||||||||||||||||||||||||||" + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(500);
                

                for (int k = 0; k <= dtTestReq.Rows.Count - 1; k++)
                {
                    PatientTestList = PatientTestList + dtTestReq.Rows[k]["MachineTestID"].ToString() + "\\";
                }
                
                if (PatientTestList != null)
                {
                    PatientTestList = PatientTestList.Substring(0, PatientTestList.Length - 1);
                }
                //O|1|SID005||ABO-D|N||||||N||||CENTBLOOD|||||||||||||||
                str = "3O|1|" + strPatientid + "||" + PatientTestList + "|N||||||N||||CENTBLOOD|||||||||||||||" + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(500);
                
                str = "4L||" + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(500);
                sp.Write(((char)4).ToString());
                //objMachineOutput.TagData(strPatientid.Trim(), sp.MachineID);
                eot = 0;
                str = "";
                LI_QPatientID = null;
            }
            else
            {
                LI_QPatientID = null;
                eot = 0;
                str = "";

            }
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\SEND TEST.log");
            sw.WriteLine(DateTime.Now + " : SendTest : " + str);
            sw.Close();

        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_Log_MediInterface.log");
            sw.WriteLine(DateTime.Now + " : SendData : " + ex.Message);
            sw.Close();
        }
    }
    public void PatientInfo(DataTable dtTestReq, out string PatientName, out string PatientNumber, out string PatientAge, out string PatientSex, out string PatientDOB, out string strTestList)
    {

        strTestList = "";
        PatientName = "";
        PatientNumber = "";
        PatientAge = "";
        PatientSex = "";
        PatientDOB = "";
        try
        {
            string[] strAge = new string[] { };

            strTestList = "";
            PatientAge = dtTestReq.Rows[0]["Age"].ToString();
            PatientSex = dtTestReq.Rows[0]["Sex"].ToString().Substring(0, 1).ToUpper();
            PatientNumber = "";//dtTestReq.Rows[0]["MRN"].ToString();
            strTestList = "";



            PatientName = dtTestReq.Rows[0]["Name"].ToString().Replace(".", " ");
            PatientDOB = dtTestReq.Rows[0]["DOB"].ToString();
            
            if (PatientDOB != null && PatientDOB != "")
            {
               // int Year = Convert.ToInt32(PatientAge);
               // PatientDOB = ((Convert.ToInt32(DateTime.Now.Year)) - Year).ToString();
                //PatientDOB = PatientDOB + DateTime.Now.ToString("MM") + DateTime.Now.ToString("dd");
                PatientDOB = dtTestReq.Rows[0]["DOB"].ToString();
            }
            else
            {
                PatientDOB = DateTime.Now.ToString("yyyyMMdd");
            }

            if (PatientName.Trim().Length > 20)
            {
                PatientName = PatientName.Substring(0, 20);
            }
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Selected TestList.txt");
            sw.WriteLine(DateTime.Now.ToString() + ":" + strTestList);
            sw.Close();
            strTestList = "";

        }
        catch (Exception ex)
        {
            //throw ex;
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\_ErrorSelecting Data.txt");
            sw.WriteLine(DateTime.Now.ToString() + ":" + ex.Message);
            sw.Close();
        }

    }
    private int Asc(char p)
    {
        return Convert.ToInt32(((int)p).ToString());
    }
}
