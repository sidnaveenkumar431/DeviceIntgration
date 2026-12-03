using System;
using System.Collections.Generic;
using System.Text;
using System.IO.Ports;
using System.Net;


class BIORADD10
{

    public BIORADD10(MIFSerialPort sp)
    { }
    #region "Variable Declaration"
    // string strETB = null;

    static string strDataReceived = null;
    static string QPatientID = null;
    static string RPatientID = null;
    int eot = 0;
    char sendChar = '0';
    long CheckSumValue;
    bool boolSendTest = false;
    static bool boolETB = false;
    private string strETB;
    private static string strLI_SaveString;
    public string LI_ETB
    {
        get { return strETB; }
        set { strETB = value; }
    }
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


    ClsMachineoutput objMachineOutput = new ClsMachineoutput();
    DAL objDAL;


    static string strETBstring = null;

    static string strSaveString = null;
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

    string MachineID;
    //public BIORADD10(string mid)
    //{
    //    MachineID = mid;
    //}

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
                        boolETB = false;
                        strDataReceived = null;
                        break;
                    case (char)5:
                        sp.Write(((char)6).ToString());
                        break;
                    case (char)4:
                        //sp.Write(((char)5).ToString());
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
                        SaveData(LI_SaveString,sp);
                        sp.Write(((char)6).ToString());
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


        }
    }
    public void SaveData(string strSTFReceivedText,MIFSerialPort sp)
    {
        string[] warray = null;
        string[] sarray = null;
        string[] rarray = null;
        string testresult = null;
        try
        {
            sarray = strSTFReceivedText.Split((char)13);

            for (int i = 0; i <= sarray.Length - 1; i++)
            {

                if (sarray[i].Length > 1)
                {

                    switch (sarray[i].Substring(0, 1))
                    {
                        case "H":
                            LI_InterfaceStatus = 1;

                            break;
                        case "O":
                            LI_InterfaceStatus = 3;
                            warray = sarray[i].Split('|');
                            objMachineOutput.LIMO_LabID = warray[2].ToString();
                            objMachineOutput.LIMO_LabID = objMachineOutput.LIMO_LabID.Replace('_', '/');

                            break;
                        case "L":
                            LI_InterfaceStatus = 6;
                            break;
                        case "R":
                            LI_InterfaceStatus = 5;
                            rarray = sarray[i].Split(new char[] { '|', '^' });

                            if (rarray[5].ToUpper().ToString() == "A1C" && rarray[6].ToUpper().ToString() == "AREA")
                            {
                                if (rarray[5].ToUpper().ToString() != "")
                                {
                                    objMachineOutput.LIMM_ID = sp.MachineID;
                                    objMachineOutput.LIMM_NAME = sp.MachineName;
                                    objMachineOutput.LIMO_Alarm = ".";
                                    objMachineOutput.LIMO_Units = "" ;
                                    objMachineOutput.LIMO_Direction = "UNIDIRECTIONAL";
                                    testresult = rarray[7].ToString();
                                    objMachineOutput.LIMO_Results = testresult;
                                    objMachineOutput.LIMT_TestID = "HbA1c";
                                    objMachineOutput.MachineOutputManipulation(DAL.DBClient);

                                    sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;
                                }
                            }
                            break;
                        default:
                            break;
                    }
                }
            }
        }
        catch (Exception ex)
        {

        }
    }


    private int Asc(char p)
    {
        return Convert.ToInt32(((int)p).ToString());
    }
}

