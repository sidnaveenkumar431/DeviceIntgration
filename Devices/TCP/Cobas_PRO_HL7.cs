using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net.Sockets;
using System.IO;
using System.Data;
using System.Threading.Tasks;

class Cobas_PRO_HL7
{
    ASCIIEncoding asen = new ASCIIEncoding();
    static string strDataReceived = null;
    static string QPatientID = null;
    static string RPatientID = null;
    static string QResponseData = null;
    int eot = 0;
    char sendChar = '0';
    long CheckSumValue;
    bool boolETB;
    private static string strLI_SaveString;
    public static string LI_SaveString
    {
        set
        {
            strLI_SaveString = value;
        }
        get
        {
            return strLI_SaveString;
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
    static string strETBstring = null;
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
    string SendMsg;
    static string MsgType;
    static string MsgId;
    static string MsgId1;
    static string MsgId2;
    ClsMachineoutput objMachineOutput;
    DAL objDAL;
    public Cobas_PRO_HL7(MIFServer server)
    {
        objMachineOutput = new ClsMachineoutput();
        objDAL = new DAL();
    }
    StreamWriter sw;
    public async Task QueryManipulation(string strReceived, MIFServer sp)
    {
        char chrReceive;
        try
        {
            for (int i = 0; i <= strReceived.Length - 1; i++)
            {
                chrReceive = Convert.ToChar(strReceived.Substring(i, 1));
                switch (chrReceive)
                {
                    case (char)11:
                        boolETB = false;
                        strDataReceived = null;
                        break;
                   
                    case (char)28:

                      await SaveData(strDataReceived, sp);
                        #region
                        switch (MsgType)
                        {
                         
                            case "ESU^U01^ESU_U01":
                                MsgId1 = Convert.ToString(Convert.ToInt32(MsgId) + 1);
                                SendMsg = @"MSH|^~\&|Host||cobas pro||" + DateTime.Now.ToString("yyyyMMddHHmmss") + "+0900||ACK^U01^ACK|" + MsgId + "|P|2.5.1||||||UNICODE UTF-8" + (char)13;
                                SendMsg += @"MSA|AA|" + MsgId + "" + (char)13;
                                SendMsg = Convert.ToChar(11).ToString() + SendMsg + Convert.ToChar(28).ToString() + Convert.ToChar(13).ToString();
                                sp.SendtoMachine(SendMsg);
                                SendMsg = "";
                                break;
                            case "INU^U05^INU_U05":
                                MsgId1 = Convert.ToString(Convert.ToInt32(MsgId) + 1);
                                SendMsg = @"MSH|^~\&|Host||cobas pro||" + DateTime.Now.ToString("yyyyMMddHHmmss") + "+0900||ACK^U05^ACK|" + MsgId + "|P|2.5.1||||||UNICODE UTF-8" + (char)13;
                                SendMsg += @"MSA|AA|" + MsgId + "" + (char)13;
                                SendMsg = Convert.ToChar(11).ToString() + SendMsg + Convert.ToChar(28).ToString() + Convert.ToChar(13).ToString();
                                sp.SendtoMachine(SendMsg);
                                SendMsg = "";
                                break;
                            default:
                                break;
                        }
                        #endregion
                        strDataReceived = null;
                        strDataReceived = null;
                        LI_SaveString = null;
                        LI_ETBstring = null;
                        strReceived = "";
                        break;
                    default:
                        LI_DataReceived = LI_DataReceived + chrReceive;
                        break;
                }
            }

        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_Log_MediInterface.log");
            sw.WriteLine(DateTime.Now + " : QueryManip : " + ex.Message);
            sw.Close();

        }

    }
    public async Task SaveData(string strSTFReceivedText, MIFServer sp)
    {
        string[] sarray = null;
        string[] arrMSH = null;
        string[] arrMSHtim = null;
        string[] arrOBR = null;
        string[] arrOBX = null;
        string[] arrSPM = null;
        string[] arrSPM5 = null;
        string[] arrTestID = null;
        string Datetime = null;
        string[] arrSPM1 = null;
        string[] arrSPM2 = null;
        string[] arrINV = null;
        string[] arrINV1 = null;
        string[] arrTCD = null;
        string[] arrOBR1 = null;
        
        string QCcheck = null;
        string QCcheck1 = null;
        int INVcheck = 1;

        string dd = null;
        string mm = null;
        string yy = null;
        string hh = null;
        string min = null;
        string sec = null;
        string test = null;
        INVcheck = 1;
        try
        {
            sarray = strSTFReceivedText.Split('\r');

            for (int i = 0; i <= sarray.Length - 1; i++)
            {
                Console.WriteLine(sarray[i]);

                if (sarray[i].Length > 1)
                {
                    switch (sarray[i].Substring(0, 3))
                    {
                        case "MSH":
                            arrMSH = sarray[i].Split('|');
                            MsgType = arrMSH[8];
                            MsgId = arrMSH[9];
                            arrMSHtim = arrMSH[6].Split('+');
                            break;
                        case "SPM":
                           
                                arrSPM = sarray[i].Split('|');
                                arrSPM1 = arrSPM[2].Split('&');
                                arrSPM2 = arrSPM[11].Split('^');
                                QCcheck = arrSPM1[1].ToString();
                                QCcheck1 = arrSPM2[0].ToString();
                              
                            break;
                        case "SAC":
                            arrOBR = sarray[i].Split('|');
                            if (QCcheck == "CONTROL" && QCcheck1 == "Q")
                            {

                            }
                            else
                            {
                                arrOBR1 = arrOBR[3].Split('^');
                                objMachineOutput.LIMO_LabID = arrOBR1[0].ToString();

                            }
                            break;
                        case "INV":
                            arrINV = sarray[i].Split('|');
                        if (QCcheck == "CONTROL" && QCcheck1 == "Q" && INVcheck==1)
                        {
                                arrINV1= arrINV[1].Split('^');
                              objMachineOutput.LIMO_LabID=  arrINV1[1].ToString();
                                INVcheck = 2;
                        }
                        else
                        {
                        }
                            break;
                        case "OBX":
                            arrOBX = sarray[i].Split('|');
                            if (QCcheck == "CONTROL" && QCcheck1 == "Q")
                            {
                                if (arrOBX.Length > 2)
                                {
                                    if (arrOBX[2] == "NM"&& arrOBX[1] == "1")
                                    {
                                        objMachineOutput.LIMM_ID = sp.MachineID;
                                        objMachineOutput.LIMM_NAME = sp.MachineName;
                                        objMachineOutput.LIMO_Alarm = ".";
                                        objMachineOutput.LIMO_Direction = "BIDIRECTIONAL";
                                        objMachineOutput.LIMO_Results = arrOBX[5].ToString();

                                        arrTestID = arrOBX[3].Split('^');
                                        objMachineOutput.LIMT_TestID = arrTestID[0];
                                        objMachineOutput.LIMO_Alarm = arrOBX[8].Trim();
                                        objMachineOutput.LIMO_Units = arrOBX[6].Trim();
                                        Datetime = arrOBX[19].ToString();
                                        if (Datetime.ToString() != string.Empty)
                                        {
                                            yy = Datetime.Substring(0, 4);
                                            mm = Datetime.Substring(4, 2);
                                            dd = Datetime.Substring(6, 2);
                                            hh = Datetime.Substring(8, 2);
                                            min = Datetime.Substring(10, 2);
                                            sec = Datetime.Substring(12, 2);
                                            objMachineOutput.LIMO_CreatedDttm = String.Format("{0:MM/dd/yyyy HH:mm:ss}", Datetime);

                                            test = mm + "/" + dd + "/" + yy + " " + hh + ":" + min + ":" + sec;
                                            objMachineOutput.LIMO_CreatedDttm = test;
                                        }
                                        try
                                        {
                                            if (objMachineOutput.LIMO_LabID != "" && objMachineOutput.LIMT_TestID != "" && objMachineOutput.LIMO_Results != "")
                                            {
                                                //sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Insert_check.log");
                                                //sw.WriteLine(DateTime.Now + " : " + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results);
                                                //sw.Close();
                                                await objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                            }
                                            else
                                            {
                                                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Insert_Qccheck_Missing.log");
                                                sw.WriteLine(DateTime.Now + " : " + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results);
                                                sw.Close();
                                            }
                                        }
                                        catch (Exception ex)
                                        {

                                        }
                                        sp.DisplayString = " QCResult :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;
                                        sp.display(sp.DisplayString);
                                    }
                                }
                            }
                            else
                            {
                                if (arrOBX.Length > 2)
                                {
                                    if (arrOBX[2] == "NM")
                                    {
                                        objMachineOutput.LIMM_ID = sp.MachineID;
                                        objMachineOutput.LIMM_NAME = sp.MachineName;
                                        objMachineOutput.LIMO_Alarm = ".";
                                        objMachineOutput.LIMO_Direction = "BIDIRECTIONAL";
                                        objMachineOutput.LIMO_Results = arrOBX[5].ToString();

                                        arrTestID = arrOBX[3].Split('^');
                                        objMachineOutput.LIMT_TestID = arrTestID[0];
                                        objMachineOutput.LIMO_Alarm = arrOBX[8].Trim();
                                        objMachineOutput.LIMO_Units = arrOBX[6].Trim();
                                        Datetime = arrOBX[19].ToString();
                                        if (Datetime.ToString() != string.Empty)
                                        {
                                            yy = Datetime.Substring(0, 4);
                                            mm = Datetime.Substring(4, 2);
                                            dd = Datetime.Substring(6, 2);
                                            hh = Datetime.Substring(8, 2);
                                            min = Datetime.Substring(10, 2);
                                            sec = Datetime.Substring(12, 2);
                                            objMachineOutput.LIMO_CreatedDttm = String.Format("{0:MM/dd/yyyy HH:mm:ss}", Datetime);

                                            test = mm + "/" + dd + "/" + yy + " " + hh + ":" + min + ":" + sec;
                                            objMachineOutput.LIMO_CreatedDttm = test;
                                        }
                                        try
                                        {
                                            if (objMachineOutput.LIMO_LabID != "" && objMachineOutput.LIMT_TestID != "" && objMachineOutput.LIMO_Results != "")
                                            {
                                                //sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Insert_QCcheck.log");
                                                //sw.WriteLine(DateTime.Now + " : " + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results);
                                                //sw.Close();
                                                await objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                            }
                                            else
                                            {
                                                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Insert_check_Missing.log");
                                                sw.WriteLine(DateTime.Now + " : " + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results);
                                                sw.Close();
                                            }
                                        }
                                        catch (Exception ex)
                                        {

                                        }
                                        sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;
                                        sp.display(sp.DisplayString);
                                    }
                                }
                            }
                            break;
                    }
                }

            }

        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_Log_MediInterface.log");
            sw.WriteLine(DateTime.Now + " : SaveData : " + ex.Message);
            sw.Close();
        }
    }
    private int Asc(char p)
    {
        return Convert.ToInt32(((int)p).ToString());
    }
    
}