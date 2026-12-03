using System;
using System.Collections.Generic;
using System.Text;
using System.IO.Ports;
using System.Net;
using System.Data;
using System.Configuration;
class SELECTRAPROM
{
    #region "Variable Declaration"
   // clsMachineLog objMachineLog;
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
    //  string MachineID;
    ClsMachineoutput objMachineOutput = new ClsMachineoutput();
    DAL objDAL;
    #endregion

    string[] sarray1 = new string[] { };

    int MachineID;
    public SELECTRAPROM(MIFServer sp)
    {
        objMachineOutput = new ClsMachineoutput();
        objDAL = new DAL();
       // MachineID = mid;
    }
    public void QueryManipulation(string strReceived, MIFServer sp)
    {
        try
        {
            char chrReceive;

            if (System.Configuration.ConfigurationManager.AppSettings["DispLogFile"].ToString() == "Y")
            {
                System.IO.StreamWriter sw;
                try
                {
                    sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\SELECTRAPROM_String.txt");
                    sw.WriteLine("dt:" + DateTime.Now.ToString() + " " +strReceived);
                    sw.Close();
                }
                catch (Exception ex)
                {
                    sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\SELECTRAPROM_String.txt");
                    sw.WriteLine("dt:" +DateTime.Now.ToString() + " " + ex.Message);
                    sw.Close();
                }
                finally
                {
                    sw = null;
                }
            }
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
            System.IO.StreamWriter sw;
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Logfile.txt");
            sw.WriteLine("Dt:" + DateTime.Now.ToString() + "Query_Manipulation()" + "MID:" +  ex.Message);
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
                            LI_DispPatientID = objMachineOutput.LIMO_LabID.ToString().Trim();
                            warray = sarray[j].Split('|');
                            objMachineOutput.LIMM_NAME = "SELECTRAPROM";
                            tarray = warray[2].Split('^');
                            //objMachineOutput.LIMT_TestID = tarray[3].ToString().Replace('^', ' ').Trim();
                            objMachineOutput.LIMT_TestID = tarray[3].ToString();
                            objMachineOutput.LIMO_Results = warray[3].ToString().Trim();
                            objMachineOutput.LIMO_Alarm = warray[6].ToString();
                            objMachineOutput.LIMM_ID = sp.MachineID;
                            objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                            

                            break;
                        case "O":
                            LI_InterfaceStatus = 3;
                            parray = sarray[j].Split('|');
                            objMachineOutput.LIMO_LabID = parray[2].ToString();
                            LI_QPatientID = objMachineOutput.LIMO_LabID;
                            break;
                        case "Q":
                            LI_InterfaceStatus = 4;
                            parray = str.Split('|');
                            sarray1 = parray[15].Split('^');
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
            System.IO.StreamWriter sw;
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Logfile.txt");
            sw.WriteLine("Dt:" + DateTime.Now.ToString() + "SaveData()" + "MID:"  + ex.Message);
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
        objDAL = new DAL();
        try
        {
            dtTestReq = new DataTable();

            dtTestReq = objDAL.ExecuteReader(" Select Distinct limt_Testid as MachineTestID, Name,age,GENDER from " + ConfigurationManager.AppSettings["View"].ToString() + " where Limm_ID='" + sp.MachineID + "'  and LII_Barcode='" + strPatientid + "' and limt_Iscative=1  and LIMT_isCalculated=0 ");

            if (dtTestReq.Rows.Count > 0)
            {
                LI_DispPatientID = strPatientid;
                frameNumber = (frameNumber + 1) % 8;
                str = Convert.ToString(frameNumber) + @"H|\^&|||Host||||1.5|LIS^4.3.5||P|LIS2-A|" + DateTime.Now.ToString("yyyyMMddHHmmss") + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(500);

                frameNumber = (frameNumber + 1) % 8;
                //P|1||||Henry Johnson||19650714|M
                //P|1||||Henry Johnson||19650714|M
                //PatientName = "Henry Johnson";
                PatientName = dtTestReq.Rows[0]["Name"].ToString();

                //sex = "M";
                sex = dtTestReq.Rows[0]["sex"].ToString().Substring(0, 1);
                str = Convert.ToString(frameNumber) + "P|1||||" + PatientName + "|||" + sex + ((char)13).ToString() + ((char)3).ToString();

                //O|1|1|||R||||||||||Normal||||||||||FR|1|^^^GLUC^GLUCOSE ACCU|103|mg/dl|^70^120|||F||||20111117181244
                //|||||||||||||||||||||||||||||||||||||
                //O
                //str = Convert.ToString(frameNumber) + "P|1||" + strPatientid.Trim() + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(500);

                ////O|1|12934-A||^^^GLUC|R||||||||||||||||||||O
                frameNumber = (frameNumber + 1) % 8;
                str = Convert.ToString(frameNumber) + "O|1|" + strPatientid + "||^^^GLUC|R||||||||||||||||||||O" + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(500);

                frameNumber = frameNumber + 1;
                str = Convert.ToString(frameNumber) + "L|1|I" + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(500);

                sp.Write(((char)4).ToString());
                eot = 0;
                str = "";
                LI_QPatientID = null;

            }
        }
        catch (Exception ex)
        {
            System.IO.StreamWriter sw;
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Logfile.txt");
            sw.WriteLine("Dt:" + DateTime.Now.ToString() + "SendTest()" + "MID:"  + ex.Message);
            sw.Close();
        }
        finally
        {
            objDAL = null;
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
            System.IO.StreamWriter sw;
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Logfile.txt");
            sw.WriteLine("Dt:" + DateTime.Now.ToString() + "CheckSum()" + "MID:" + ex.Message);
            sw.Close();
        }
    }
    private int Asc(char p)
    {
        return Convert.ToInt32(((int)p).ToString());
    }
}
