
using System;
using System.Data;
using System.IO.Ports;
using System.Net;
using System.IO;
using System.Configuration;


public class SYSMEXKX21
{

    #region "Variable Declaration"
    //clsMachineLog objMachineLog;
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
    static string strDispTestResult = null;
    public string LI_DispTestResult
    {
        set
        {
            strDispTestResult = value;
        }
        get
        {
            return strDispTestResult;
        }
    }
    static string strDispTestID = null;
    public string LI_DispTestID
    {
        set
        {
            strDispTestID = value;
        }
        get
        {
            return strDispTestID;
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
    StreamWriter sw;

    SplitValues[] Split;

    string[] sarray1 = new string[] { };

    public SYSMEXKX21(MIFSerialPort sp)
    {
        Split = new SplitValues[]{ 
                                    new SplitValues(29,5,3,"WBC",1000,"0"),
                                    new SplitValues(34,5,2,"RBC",1,"0.00"),
                                    new SplitValues(39,5,3,"HGB",1,"0.0"),
                                    new SplitValues(44,5,3,"HCT",1,"0.0"),
                                    new SplitValues(49,5,3,"MCV",1,"0.0"),
                                    new SplitValues(54,5,3,"MCH",1,"0.0"),
                                    new SplitValues(59,5,3,"MCHC",1,"0.0"),
                                    new SplitValues(64,5,4,"PLT",1,"0"),
                                    new SplitValues(69,5,3,"LYM%",1,"00"),
                                    new SplitValues(74,5,3,"MXD%",1,"00"),
                                    new SplitValues(79,5,3,"NEUT%",1,"00"),
                                    new SplitValues(84,5,3,"LYM#",1,"0.0"),
                                    new SplitValues(89,5,3,"MXD#",1,"0.0"),
                                    new SplitValues(94,5,3,"NEUT#",1,"0.0"),
                                    new SplitValues(99,5,3,"RDW",1,"0.0"),
                                    new SplitValues(104,5,3,"PDW",1,"0.0"),
                                    new SplitValues(109,5,3,"MPV",1,"0.0"),
                                    new SplitValues(114,5,3,"P-LCR%",1,"0.0"),
                                    };
        objMachineOutput = new ClsMachineoutput();
       
        objMachineOutput.LIMM_ID = sp.MachineID;
        objMachineOutput.LIMM_NAME = sp.MachineName;
    }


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
                    case (char)2:
                        strDataReceived = null;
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
                        LI_ETBstring = strDataReceived;
                        LI_SaveString = LI_SaveString + LI_ETBstring;
                        SaveData(LI_SaveString,sp);
                        strDataReceived = null;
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
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_Kx21.txt");
            sw.WriteLine(DateTime.Now + " : Query_Manip : " + ex.Message);
            sw.Close();
        }
    }

    public void SaveData(string str,MIFSerialPort sp)
    {
        try
        {

            objMachineOutput.LIMO_LabID = Convert.ToInt64(str.Substring(12, 10)).ToString();

            for (int i = 0; i < Split.Length; i++)
            {
                objMachineOutput.LIMT_TestID = Split[i].TestID;
                objMachineOutput.LIMO_Results = str.Substring(Split[i].start, Split[i].end).Insert(Split[i].point, ".");
                objMachineOutput.LIMO_Results = (Convert.ToDouble(objMachineOutput.LIMO_Results) * Split[i].multiply).ToString();
                objMachineOutput.LIMO_Results = string.Format("{0:" + Split[i].Format + "}", Convert.ToDouble(objMachineOutput.LIMO_Results));

                objMachineOutput.LIMO_CreatedDttm = String.Format("{0:MM/dd/yyyy HH:mm:ss}", DateTime.Now);
                objMachineOutput.LIMO_Alarm = "";
                objMachineOutput.LIMO_Units = "";
                objMachineOutput.LIMO_Direction = "UNIDIRECTIONAL";
                objMachineOutput.MachineOutputManipulation(DAL.DBClient);
            }
            sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;

        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_Kx21.txt");
            sw.WriteLine(DateTime.Now + " : SaveData : " + ex.Message);
            sw.Close();
        }
    }

    struct SplitValues
    {
        public int start;
        public int end;
        public int point;
        public string TestID;
        public int multiply;
        public string Format;

        public SplitValues(int _start, int _end, int _point, string _TestID, int _multiply, string _Format)
        {
            this.start = _start;
            this.end = _end;
            this.point = _point;
            this.TestID = _TestID;
            this.TestID = _TestID;
            this.multiply = _multiply;
            this.Format = _Format;
        }
    }

}