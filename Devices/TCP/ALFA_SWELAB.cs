using System;
using System.Collections.Generic;
using System.Text;
using System.IO.Ports;
using System.Net;
using System.Data;
using System.Xml;
using System.Configuration;
using System.Windows.Forms;
using System.IO;
using System.Globalization;
class ALPHASWELAB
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
    static string[] PatIDArray = null;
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
    static string MsgType;
        static string MsgId;
        string logmid;
        StreamWriter sw;
    
    ClsMachineoutput objMachineOutput = new ClsMachineoutput();
    DAL objDAL;
    #endregion

    string[] sarray1 = new string[] { };

    int AckCheck = 0;
    int EnqCheck = 0;
    int Commstatus = 0;

    public int LI_AckCheck
    {
        set
        {
            AckCheck = value;
        }
        get
        {
            return AckCheck;
        }
    }
    public int LI_EnqCheck
    {
        set
        {
            EnqCheck = value;
        }
        get
        {
            return EnqCheck;
        }
    }
    public int LI_CommStatus
    {
        set
        {
            Commstatus = value;
        }
        get
        {
            return Commstatus;
        }
    }


    public ALPHASWELAB(MIFServer sp)
    {
        
    }
  
    public void QueryManipulation(string strReceived, MIFServer sp)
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
                     //   boolETB = false;
                        strDataReceived = null;
                        break;

                    case (char)28:

                        SaveData(strDataReceived, sp);
                        //Console.WriteLine(strDataReceived);

                        string SendMsg;
                        switch (MsgType)
                        {
                            case "ORU^R01":
                                //                     MSH|^~\& |LIS|             |||20080617143944                                 ||ACK^R01|            1|P|2.3.1||||||UNICODE
                                SendMsg = ((char)11 + "MSH|^~\\&|LIS|Mediinterface|||" + DateTime.Now.ToString("yyyyMMddhhmmss") + "||ACK^R01|" + MsgId + "|P|2.3.1||||||UNICODE" + (char)13 + "MSA|AA|" + MsgId + (char)13 + (char)28 + (char)13);

                                //SendMsg = ((char)11).ToString() + "MSH|^~\\&|Mindray|BS-380|" + DateTime.Now.ToString("yyyyMMddhhmmss") + "||ACK^R01|" + MsgId + "|P|2.3.1||||0||ASCII|||" + "\r" + "MSA|AA|1|Message accepted|||0|" + "\r" + ((char)28).ToString() + "\r";
                                //SendMsg = ((char)11).ToString() + "MSH|^~\\&|Mindray|BS-380|" + DateTime.Now.ToString("yyyyMMddhhmmss") + "||ACK^R01|" + MsgId + "|P|2.3.1||||0||ASCII|||" + "\r" + "MSA|AA|1|Message accepted|||0|" + "\r" + ((char)28).ToString() + "\r";
                                sp.Write(SendMsg);
                                break;
                            case "ORM^O01":
                                //sp.Write(strTestOrder);
                                break;
                            default:
                                break;
                        }
                        strDataReceived = null;
                        strDataReceived = null;
                        LI_SaveString = null;
                        LI_ETBstring = null;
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
    public void SaveData(string strSTFReceivedText, MIFServer sp)
    {
        string[] sarray = null;
        string[] arrMSH = null;
        string[] arrPID = null;
        string[] arrOBR = null;
        string[] arrOBX = null;
        string[] arrTestID = null;
        string testresult = null;
        string[] arrORC = null;
        //string strQueryID = null;
        try
        {
            sarray = strSTFReceivedText.Split((char)13);

            for (int i = 0; i <= sarray.Length - 1; i++)
            {
                Console.WriteLine(sarray[i]);

                if (sarray[i].Length > 1)
                {
                    switch (sarray[i].Substring(0, 3))
                    {
                        case "MSH":
                            LI_InterfaceStatus = 0;
                            arrMSH = sarray[i].Split('|');
                            MsgType = arrMSH[8];
                            MsgId = arrMSH[9];
                            break;
                        case "PID":
                            //LI_InterfaceStatus = 3;
                            //arrPID = sarray[i].Split('|');
                            //objMachineOutput.LIMO_LabID = arrPID[1].Trim();
                            //objMachineOutput.LIMO_LabID = objMachineOutput.LIMO_LabID.Replace('_', '/');
                            //LI_DispPatientID = objMachineOutput.LIMO_LabID;

                            break;
                        case "OBR":
                            //OBR|1||365|00001^Automated Count^99MRC|||20150709124250|||||||||||||||||HM||||||||HEMATOLOGY
                            LI_InterfaceStatus = 3;
                            arrOBR = sarray[i].Split('|');
                            objMachineOutput.LIMO_LabID = arrOBR[3].ToString();
                            objMachineOutput.LIMO_LabID = objMachineOutput.LIMO_LabID.Replace('_', '/');
                            LI_DispPatientID = objMachineOutput.LIMO_LabID;
                            break;
                        case "OBX":
                            // OBX|8|NM|6690-2^WBC^LN||10.98|10*3/uL|4.00-10.00|H~N|||F
                            arrOBX = sarray[i].Split('|');
                            if (arrOBX[2] == "NM")
                            {
                                // if (arrOBX[6].Contains("p/HPF"))
                                // objMachineOutput.LIMO_LabID     =LI_DispPatientID;
                                objMachineOutput.LIMM_ID = sp.MachineID;
                                objMachineOutput.LIMM_NAME = sp.MachineName;
                                // objMachineOutput.LIMO_Alarm     = ".";
                                objMachineOutput.LIMO_Direction = "BIDIRECTIONAL";
                                testresult = arrOBX[5].ToString();
                                if (testresult.Length > 1)
                                {
                                    objMachineOutput.LIMO_Results = testresult.ToString();
                                    arrTestID = arrOBX[3].Split('^');
                                    objMachineOutput.LIMT_TestID = arrTestID[1];
                                    objMachineOutput.LIMO_Alarm = arrOBX[8].Trim();
                                    objMachineOutput.LIMO_Units = arrOBX[6].Trim();
                                    objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                    LI_InterfaceStatus = 4;
         sp.DisplayString = ":" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + ":" + objMachineOutput.LIMO_Results;
                                }
                            }
                         break;
                        case "ORC":
                            arrOBR = sarray[i].Split('|');
                            objMachineOutput.LIMO_LabID = arrOBR[3].ToString();
                            break;
                    }
                }
            }
        }
catch (Exception ex)
        {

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
    public void SendEnq(SerialPort sp)
    {
        sp.Write(((char)5).ToString());
     //   EnqCheck = 1;
    }
}
