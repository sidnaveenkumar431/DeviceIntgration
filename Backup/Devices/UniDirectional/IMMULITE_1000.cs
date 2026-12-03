using System;
using System.Data;
using System.IO.Ports;
using System.Net;

class IMMULITE1000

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
    string MachineID;
    
    public IMMULITE1000(MIFSerialPort sp)
    {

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


    #endregion

    ClsMachineoutput objMachineOutput = new ClsMachineoutput();
    DAL objDAL;
    
    public void QueryManipulation(string strReceived, MIFSerialPort sp)
    {
        try
        {
            char chrReceive;

            for (int i = 0; i <= strReceived.Length - 1; i++)
            {
                chrReceive = Convert.ToChar(strReceived.Substring(i, 1));
                switch (chrReceive)
                {
                    case (char)5:
                        sp.Write(((char)6).ToString());
                        break;
                    case (char)2:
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

    public void SaveData(string str,MIFSerialPort sp)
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
                        case "P":
                            LI_InterfaceStatus = 2;
                            parray = sarray[j].Split('|');
                            parray = parray[2].ToString().Split('^');
                            objMachineOutput.LIMO_LabID = parray[0].ToString().Trim();
                            LI_DispPatientID = parray[0].ToString();
                            break;
                        case "O":
                            LI_InterfaceStatus = 3;
                            parray = sarray[j].Split('|');
                            parray = parray[2].ToString().Split('^');
                            objMachineOutput.LIMO_LabID = parray[0].ToString().Trim();
                            LI_DispPatientID = parray[0].ToString();
                            break;
                        case "R":
                            LI_InterfaceStatus = 5;
                            warray = sarray[j].Split('|');
                            tarray = warray[2].ToString().Split('^');
                            objMachineOutput.LIMT_TestID = tarray[3].ToString();
                            objMachineOutput.LIMO_Alarm = warray[6].ToString();
                            objMachineOutput.LIMO_Results = warray[3].ToString();
                            if (objMachineOutput.LIMO_Alarm.Trim() == "<" || objMachineOutput.LIMO_Alarm.Trim() == ">")
                            {
                                objMachineOutput.LIMO_Results = objMachineOutput.LIMO_Alarm.Trim() + " " + objMachineOutput.LIMO_Results;
                            }

                            objMachineOutput.LIMO_CreatedBy = "LIS";
                            objMachineOutput.LIMM_ID = sp.MachineID;
                            objMachineOutput.LIMO_CreatedDttm = String.Format("{0:MM/dd/yyyy HH:mm:ss}", DateTime.Now);
                            objMachineOutput.LIMO_PatientRQC = 0;
                            //objMachineOutput.MachineOutputManipulation("Mediinfotec");

                            Status = true;

                            break;
                        case "Q":
                            LI_QPatientID = "";
                            LI_InterfaceStatus = 4;
                            parray = str.Split('|');
                            LI_QPatientID = parray[2].ToString().Trim();
                            LI_DispPatientID = LI_QPatientID.ToString().Trim();
                            //parray =parray

                            break;
                        case "L":
                            LI_InterfaceStatus = 6;
                            if (LI_QPatientID == null)
                            {
                                LI_DispPatientID = objMachineOutput.LIMO_LabID.ToString();
                            }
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
    //public void CheckSum(string st)
    //{
    //    int x;
    //    x = 0;
    //    for (int i = 0; i <= st.Length - 1; i++)
    //    {
    //        x = x + Asc(Convert.ToChar(st.Substring(i, 1).ToString()));
    //    }
    //    CheckSumValue = x;
    //}  
    //private int Asc(char p)
    //{
    //    return Convert.ToInt32(((int)p).ToString());
    //}
}
