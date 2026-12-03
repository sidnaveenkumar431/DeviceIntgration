using System;
using System.Data;
using System.IO.Ports;
using System.Net;
using System.Threading;
using System.Configuration;


public class SYSMEXCA50
{
    System.IO.StreamWriter sw;
    #region "Variable Declaration"
    
    static string strDataReceived = null;
    static string QPatientID = null;
    static string RPatientID = null;
    int eot = 0;
    char sendChar = '0';
    long CheckSumValue;
    
    private static string strLI_SaveString;
    
    public string LI_RPatientID
    {
        get { return RPatientID; }
        set { RPatientID = value; }
    }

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

    public string LI_QueryPatientID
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

    public string LI_ResultPatientID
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
    public int LI_Eot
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




    static string strETBstring = null;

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
    string MachineID;
    public SYSMEXCA50(MIFSerialPort sp)
    {
        
    }

    #endregion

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
                        sp.Write(((char)5).ToString());
                        break;

                    case (char)23:

                        sp.Write(((char)6).ToString());
                        LI_ETBstring = strDataReceived.Substring(1, strDataReceived.Length - 1);
                        LI_SaveString = LI_SaveString + LI_ETBstring;
                        LI_ETBstring = null;
                        strDataReceived = null;
                        sp.Write(((char)6).ToString());

                        break;
                    case (char)3:
                        LI_ETBstring = strDataReceived.Substring(1, strDataReceived.Length - 1);
                        LI_SaveString = LI_SaveString + LI_ETBstring;
                        sp.Write(((char)6).ToString());
                        SaveData(LI_SaveString,sp);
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
            sw.WriteLine(DateTime.Now + " : QueryManipulation_CA50 : " + ex.Message);
            sw.Close();
        }

    }
    public void SaveData(string strSTFReceivedText,MIFSerialPort sp)
    {
    
        string[] sarray = null;
        try
        {
            sarray = strSTFReceivedText.Split(' ');

            objMachineOutput.LIMO_LabID = strSTFReceivedText.Substring(24, 15).Trim();
            LI_DispPatientID = objMachineOutput.LIMO_LabID;


            LI_InterfaceStatus = 4;

            objMachineOutput.LIMM_NAME = sp.MachineName;
            objMachineOutput.LIMM_ID = sp.MachineID;
            objMachineOutput.LIMO_Alarm = ".";
            objMachineOutput.LIMO_CreatedBy = "LIS";
            objMachineOutput.LIMO_Direction = "UNIDIRECTIONAL";
            LI_DispPatientID = objMachineOutput.LIMO_LabID;
            int iicount;
            int k = 51;
            string dblresult;
            for (iicount = 0; iicount < strSTFReceivedText.Substring(51, strSTFReceivedText.Length - 51).Length; iicount = iicount + 9)
            {

                string str = strSTFReceivedText.Substring(k, 9);
                objMachineOutput.LIMT_TestID = str.Substring(0, 3);

                if (objMachineOutput.LIMT_TestID == "041")
                {
                    objMachineOutput.LIMO_Results = str.Substring(3, 6);

                    if (objMachineOutput.LIMO_Results.Length < 3)
                    {
                        objMachineOutput.LIMO_Results = str.Substring(3, 6);
                    }
                    else
                    {
                        objMachineOutput.LIMO_Results = Convert.ToString(System.Math.Round((Convert.ToDouble(objMachineOutput.LIMO_Results.ToString()) / 10), 1));

                    }
                    objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                }
                else if (objMachineOutput.LIMT_TestID == "051")
                {
                    objMachineOutput.LIMO_Results = str.Substring(3, 6);

                    if (objMachineOutput.LIMO_Results.Length < 3)
                    {
                        objMachineOutput.LIMO_Results = str.Substring(3, 6);
                    }
                    else
                    {
                        objMachineOutput.LIMO_Results = Convert.ToString(System.Math.Round((Convert.ToDouble(objMachineOutput.LIMO_Results.ToString()) / 10), 1));

                    }
                    objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                }
                else
                {
                    objMachineOutput.LIMO_Results = str.Substring(3, 6).Trim();
                    objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                }

                sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;

                k = k + 9;
            }
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_Log_MediInterface.log");
            sw.WriteLine(DateTime.Now + " : SaveData_CA50 : " + ex.Message);
            sw.Close();
        }
    }

    private int Asc(char p)
    {
        return Convert.ToInt32(((int)p).ToString());
    }
}

