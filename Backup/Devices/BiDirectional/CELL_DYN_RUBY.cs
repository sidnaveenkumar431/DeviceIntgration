using System;
using System.Data;
using System.IO.Ports;
using System.Net;
using System.Collections.Generic;
using System.Windows.Forms;
using System.IO;


public class CELLDYNRUBY
{
    SerialPort objSpTemp = new SerialPort();
    Timer tmrAdvia;
    int intIsDataArriving = 0;
    decimal result;

    #region "Variable Declaration"


    static string strDataReceived = null;
    static string strETBstring = null;
    static string QPatientID = null;
    static string RPatientID = null;
    static string strSaveString = null;
    static int eot = 0;
    char sendChar = '0';
    long CheckSumValue;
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
    ClsMachineoutput objMachineOutput;
    DAL objDAL;
    StreamWriter sw;
    string[] sarray1 = new string[] { };
    int q = 0;

    #endregion
    public CELLDYNRUBY(MIFSerialPort sp)
    {
       objMachineOutput = new ClsMachineoutput();
    }
    private void objTimer_Tick(object sender, EventArgs e)
    {
        try
        {
            if (intIsDataArriving > 4)
            {
                objSpTemp.Write(((char)5).ToString());
                System.Threading.Thread.Sleep(2000);
                objSpTemp.Write(((char)4).ToString());
                intIsDataArriving = 0;
            }

            intIsDataArriving = intIsDataArriving + 1;
        }
        catch (Exception ex)
        {
            try
            {
                if (objSpTemp.IsOpen)
                {
                    objSpTemp.Close();
                }

                objSpTemp.Open();

                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Port_Reopen.txt");
                sw.WriteLine(DateTime.Now.ToString() + ":" + objSpTemp.PortName + ":" + objMachineOutput.LIMM_NAME + " :Port OPen Success");
                sw.Close();
            }
            catch (Exception excp)
            {
                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Timer_Fail.txt");
                sw.WriteLine(DateTime.Now.ToString() + ":" + objSpTemp.PortName + ":" + objMachineOutput.LIMM_NAME + ":" + excp.Message);
                sw.Close();
            }

            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\_Error.txt");
            sw.WriteLine(DateTime.Now.ToString() + ":" + ex.Message);
            sw.Close();
        }
    }
    public void QueryManipulation(string strReceived, MIFSerialPort sp)
    {
        try
        {
            char chrReceive;

            intIsDataArriving = 0;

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
                        if (LI_QPatientID != null && Convert.ToString(LI_QPatientID) != "" && LI_QPatientID != "ALL")
                        {
                            eot = 1;
                            sp.Write(((char)5).ToString());
                            q = 1;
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
                    case (char)6:

                        #region

                        if (eot == 1 && LI_QPatientID != null)
                        {

                            string str = "";

                            #region
                            #region

                            if (q == 1)
                            {
                                string PatientName = null;
                                string PatientAge = null;
                                string PatientSex = null;
                                string PatientID = null;
                                string PatientDOB = null;

                                QueryCalling QC = new QueryCalling();
                                DataTable dtTestReq = QC.GetPatientInfo(sp.MachineID, LI_QPatientID, DAL.DBClient);
                                
                                if (dtTestReq.Rows.Count > 0)
                                {
                                    PatientInfo(dtTestReq, out PatientName, out PatientID, out PatientAge, out PatientSex, out PatientDOB);

                                    q++;
                                    //      1H|\^&|||  54037BG^CDRuby^2.1 ML^1.0|||||||P|LIS2-A
                                    str = @"1H|\^&|||  54037BG^CDRuby^2.0 ML^1.0|||||||P|LIS2-A" + ((char)13).ToString();

                                    str += "P|1||" + PatientID + "||" + PatientName + "||" + PatientDOB + "|" + PatientSex + "|||||||^" + ((char)13).ToString();
                                    str += "O|1|" + LI_QPatientID + "||^^^CBC^1^1|||||||||||Patient^Human||||||||||X" + ((char)13).ToString();

                                    str += "L|1|N" + ((char)13).ToString() + ((char)3).ToString();

                                    CheckSum(str);
                                    sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                                }
                                else
                                {
                                    q++;
                                    str = @"1H|\^&|||  54037BG^CDRuby^2.0 ML^1.0|||||||P|LIS2-A" + ((char)13).ToString();

                                    str += "P|1|||||||U|||||||^" + ((char)13).ToString();
                                    str += "O|1|" + LI_QPatientID + "||^^^CBC^1^1|||||||||||Patient^Human||||||||||X" + ((char)13).ToString();

                                    str += "L|1|N" + ((char)13).ToString() + ((char)3).ToString();

                                    CheckSum(str);
                                    sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                                }
                            }
                            else if (q == 2)
                            {
                                sp.Write(((char)4).ToString());

                                LI_QPatientID = null;
                                eot = 0;
                            }
                        }
                            #endregion
                            #endregion

                        #endregion
                        break;
                    case (char)21:

                        break;
                    default:
                        strDataReceived = strDataReceived + chrReceive;
                        break;
                }
            }
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\CellDYNRuby_Error.log");
            sw.WriteLine(DateTime.Now + " : CA500_QueryManip : " + ex.Message);
            sw.Close();
        }
    }
    public void SaveData(string str, MIFSerialPort sp)
    {
        string[] idarray = new string[] { };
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
                            tarray = warray[2].Split('^');
                            objMachineOutput.LIMO_Units = "";
                            objMachineOutput.LIMM_ID=
                            objMachineOutput.LIMT_TestID = tarray[6].ToString().Replace('^', ' ').Trim();
                            objMachineOutput.LIMO_Results = warray[3].ToString().Trim();
                            objMachineOutput.LIMM_ID = sp.MachineID;
                            objMachineOutput.LIMM_NAME = sp.MachineName;
                            if (objMachineOutput.LIMO_Results.Substring(0, 1) == ".")
                                objMachineOutput.LIMO_Results = "0" + objMachineOutput.LIMO_Results;

                            objMachineOutput.LIMO_Alarm = warray[6].ToString();
                            objMachineOutput.LIMO_CreatedDttm = warray[11].ToString();
                            objMachineOutput.LIMO_Direction = "BIDIRECTIONAL";
                            if (objMachineOutput.LIMT_TestID == "HCT" || objMachineOutput.LIMT_TestID == "HGB" || objMachineOutput.LIMT_TestID == "MCHC")
                            {
                                try
                                {
                                    objMachineOutput.LIMO_Results = (Convert.ToDouble(objMachineOutput.LIMO_Results) * 10).ToString();
                                }
                                catch (Exception excp)
                                {

                                }
                            }

                            objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                            break;
                        case "O":
                            LI_InterfaceStatus = 3;
                            parray = sarray[j].Split('|', '^');

                            objMachineOutput.LIMO_LabID = parray[2].ToString();
                            if (parray[20] == "QC")
                            {
                                objMachineOutput.LIMO_IsQC = 1;
                            }
                            else
                            {
                                objMachineOutput.LIMO_IsQC = 0;
                            }
                            LI_DispPatientID = objMachineOutput.LIMO_LabID;
                            LI_InterfaceStatus = 5;
                            break;
                        case "Q":
                            LI_InterfaceStatus = 4;
                            char[] delimit = new char[] { '|', '^' };
                            parray = sarray[j].Split(delimit, StringSplitOptions.RemoveEmptyEntries);
                            LI_QPatientID = parray[2].Trim();
                            LI_InterfaceStatus = 3;
                            LI_DispPatientID = LI_QPatientID;
                            break;
                        case "M":
                            //Graph
                            break;
                        case "L":
                            // LI_InterfaceStatus = 6;
                            break;
                        default:
                            break;
                    };
                }
            }
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\CellDYNRuby_Error.log");
            sw.WriteLine(DateTime.Now + " : SaveData : " + ex.Message);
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
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\CellDYNRuby_Error.log");
            sw.WriteLine(DateTime.Now + " : CheckSum : " + ex.Message);
            sw.Close();
        }
    }
    private int Asc(char p)
    {
        return Convert.ToInt32(((int)p).ToString());
    }

    public void PatientInfo(DataTable dtTestReq, out string PatientName, out string PatientNumber, out string PatientAge, out string PatientSex, out string PatientDOB)
    {
        PatientName = "";
        PatientNumber = "";
        PatientAge = "";
        PatientSex = "";
        PatientDOB = "";

        try
        {
            string[] strAge = new string[] { };
            PatientNumber = dtTestReq.Rows[0]["PatientID"].ToString();

            PatientAge = dtTestReq.Rows[0]["Age"].ToString();
            if (PatientAge != null && PatientAge != "")
            {
                strAge = PatientAge.Split(' ');
                PatientAge = strAge[0].Trim();
                int Year = Convert.ToInt32(PatientAge);
                PatientDOB = ((Convert.ToInt32(DateTime.Now.Year)) - Year).ToString();
                PatientDOB = PatientDOB + "" + DateTime.Now.ToString("MM") + "" + DateTime.Now.ToString("dd");
            }
            else
            {
                PatientDOB = DateTime.Now.ToString("yyyyMMdd");
            }
            PatientSex = dtTestReq.Rows[0]["Sex"].ToString();

            PatientName = dtTestReq.Rows[0]["Name"].ToString().Replace(".", " ");
            if (PatientName.Trim().Length > 20)
            {
                PatientName = PatientName.Substring(0, 20);
            }
        }
        catch (Exception excp)
        {

        }
    }
}