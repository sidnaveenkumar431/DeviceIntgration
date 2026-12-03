using System;
using System.Data;
using System.IO.Ports;
using System.Net;
using System.Windows.Forms;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Text;
using System.Configuration;
using System.Globalization;
using System.Threading;
using System.IO;

class DIALAB500
{
    #region "Variable Declaration"
    public DIALAB500(MIFSerialPort sp)
    {
       
    }
    static string strDataReceived = null;
    static string QPatientID = null;
    static string RPatientID = null;
    int eot = 0;
    char sendChar = '0';
    long CheckSumValue;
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
    //DAL objDAL;
    
    static string strETBstring = null;

    //static string strSaveString = null;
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
    StreamWriter sw;
    #endregion
    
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
                    case (char)13:
                        if (strDataReceived != "")
                        {
                            LI_SaveString = strDataReceived;
                            SaveData(LI_SaveString, sp);
                            strDataReceived = null;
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
            
        }
    }
    public void SaveData(string str,MIFSerialPort sp)
    {
        string[] parray = new string[] { };
        string[] warray = new string[] { };
        
        try
        {
            if (str != null)
            {
                if ((!str.Contains("/")) && (!str.Contains("RESULT")) && (!str.Contains("--------")) && (!str.Contains("No")))
                {
                    if (str.Contains("Pat.ID"))
                    {
                        parray = str.Split(':');
                        if (parray.Length > 1)
                            objMachineOutput.LIMO_LabID = parray[1].Trim();
                    }
                    else
                    {
                        objMachineOutput.LIMM_ID = sp.MachineID;
                        objMachineOutput.LIMM_NAME = sp.MachineName;
                        objMachineOutput.LIMO_Alarm = " ";
                        objMachineOutput.LIMO_Direction = "UNIDIRECTIONAL";
                        warray = str.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                        objMachineOutput.LIMT_TestID = warray[0].Replace('*', ' ').Trim();
                        objMachineOutput.LIMO_Results = ResultProcess(warray[1].Trim(), objMachineOutput.LIMT_TestID);
                        objMachineOutput.MachineOutputManipulation("INSERT_OP");
                        LI_DispPatientID = objMachineOutput.LIMO_LabID;
                        if (objMachineOutput.LIMT_TestID == "UBG")
                        {
                            objMachineOutput.MachineOutputManipulation("INSERT_OP");
                            objMachineOutput.LIMT_TestID = "RBC-Cells";
                            objMachineOutput.LIMO_Results = "Nil";
                            objMachineOutput.MachineOutputManipulation("INSERT_OP");
                            objMachineOutput.LIMT_TestID = "PUS-Cells";
                            objMachineOutput.LIMO_Results = "Nil";
                            objMachineOutput.MachineOutputManipulation("INSERT_OP");
                            objMachineOutput.LIMT_TestID = "EPI-Cells";
                            objMachineOutput.LIMO_Results = "Nil";
                            objMachineOutput.MachineOutputManipulation("INSERT_OP");
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            
        }

    }
    public string ResultProcess(string rst, string testID)
    {
        try
        {
            switch (testID)
            {
                case "ASC":
                    if (rst == "neg")
                        rst = "Nil";
                    else
                        rst = rst;
                    break;
                case "LEU":
                    if (rst == "neg")
                        rst = "Nil";
                    else
                        rst = rst;
                    break;
                case "NIT":
                    if (rst == "neg")
                        rst = "Nil";
                    else
                        rst = rst;
                    break;
                case "PRO":
                    if (rst == "neg")
                        rst = "Nil";
                    else
                        rst = rst;
                    break;
                case "pH":
                        rst = String.Format("{0:0.0}",Convert.ToDouble(rst));
                    break;
                case "ERY":
                    if (rst == "neg")
                        rst = "Nil";
                    else
                        rst = rst;
                    break;
                case "SG":
                        //rst = rst;
                    break;
                case "KET":
                    if (rst == "neg")
                        rst = "Nil";
                    else
                        rst = rst;
                    break;
                case "BIL":
                    if (rst == "neg")
                        rst = "Nil";
                    else
                        rst = rst;
                    break;
                case "GLU":
                    if (rst == "norm")
                        rst = "Nil";
                    else
                        rst = rst;
                    break;
                case "UBG":
                    if (rst == "norm")
                        rst = "Normal";
                    else
                        rst = rst;
                    break;
            }
        }
        catch (Exception excp)
        {

        }
        return rst;
    }
}

