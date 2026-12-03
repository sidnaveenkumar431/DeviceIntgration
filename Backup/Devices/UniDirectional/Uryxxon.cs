using System;
using System.Data;
using System.IO.Ports;
using System.Net;
using System.Threading;
using System.Configuration;
//Diurai H 100
public class Uryxxon
{
    System.IO.StreamWriter sw;
    #region "Variable Declaration"
    static string strDataReceived = null;
    static string QPatientID = null;
    static string RPatientID = null;
    int eot = 0;
    char sendChar = '0';
    long CheckSumValue;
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
    string MachineID, MachineName;
    public Uryxxon(MIFSerialPort sp)
    {
       
    }

    int IStatus;
    string IText;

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
                    case (char)3:
                        sp.Write(((char)6).ToString());
                        SaveData(strDataReceived,sp);
                        break;
                    default:
                        strDataReceived += chrReceive.ToString();
                        break;
                }
            }

        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Log_Uryxxon.log");
            sw.WriteLine(DateTime.Now + " : QueryManip : " + ex.Message);
            sw.Close();
        }
    }

    public void SaveData(string strSTFReceivedText, MIFSerialPort sp)
    {
        string[] sarray = null;
        string[] parray = null;
        strSTFReceivedText = strSTFReceivedText.Replace(((char)10).ToString(), "");
        sarray = strSTFReceivedText.Split((char)13);

        objMachineOutput.LIMM_ID = sp.MachineID;
        objMachineOutput.LIMM_NAME = sp.MachineName;
        objMachineOutput.LIMO_Alarm = ".";
        objMachineOutput.LIMO_Units = "";
        objMachineOutput.LIMO_Direction = "UNIDIRECTIONAL";
        try
        {
            for (int k = 0; k <= sarray.Length - 1; k++)
            {
                if (sarray[k].Contains("ID"))
                {
                    string s = sarray[k].Substring(sarray[k].IndexOf(':') + 1, sarray[k].Length - sarray[k].IndexOf(':') - 1);
                    objMachineOutput.LIMO_LabID = s.Trim();
                    LI_DispPatientID = objMachineOutput.LIMO_LabID;
                    break;
                }
            }
            for (int k = 6; k <= sarray.Length - 1; k++)
            {
                LI_InterfaceStatus = 5;
                parray = sarray[k].Split(' ');
                objMachineOutput.LIMT_TestID = sarray[k].Substring(0, 6).Replace(':', ' ').Trim().ToString();
                objMachineOutput.LIMT_TestID = objMachineOutput.LIMT_TestID.Replace('*', ' ').Trim().ToString();
                switch (objMachineOutput.LIMT_TestID)
                {
                    case "Farbe":
                        objMachineOutput.LIMO_Results = Convert.ToString(parray[1].ToString().Trim());
                        objMachineOutput.LIMO_Results = ManipulateResult(objMachineOutput.LIMO_Results);
                        objMachineOutput.MachineOutputManipulation(DAL.DBClient);                  
                        break;
                    case "Klarhe":
                        objMachineOutput.LIMO_Results = Convert.ToString(parray[1].ToString().Trim());
                        objMachineOutput.LIMO_Results = ManipulateResult(objMachineOutput.LIMO_Results);
                        objMachineOutput.MachineOutputManipulation(DAL.DBClient); 
                                               break;
                    case "BLD":
                        if (sarray[k].Contains("*")) continue;
                        objMachineOutput.LIMO_Results = Convert.ToString(sarray[k].Substring(5, ((sarray[k].Length) - 5)).Replace(':', ' ').Trim().ToString());
                        objMachineOutput.LIMO_Results = ManipulateResult(objMachineOutput.LIMO_Results);
                        objMachineOutput.MachineOutputManipulation(DAL.DBClient); 
                        if (objMachineOutput.LIMT_TestID == "BLD" && objMachineOutput.LIMO_Results == "ABSENT")
                        {
                            objMachineOutput.LIMT_TestID = "OCBLD";
                            objMachineOutput.LIMO_Results = "NEGATIVE";
                            objMachineOutput.MachineOutputManipulation(DAL.DBClient); 
                        }
                     
                        break;
                    case "UBG":
                        if (sarray[k].Contains("*")) continue;
                        objMachineOutput.LIMO_Results = Convert.ToString(sarray[k].Substring(5, ((sarray[k].Length) - 5)).Replace(':', ' ').Trim().ToString());
                        objMachineOutput.LIMO_Results = ManipulateResult(objMachineOutput.LIMO_Results);
                        objMachineOutput.MachineOutputManipulation(DAL.DBClient); 
                      break;
                    case "BIL":
                        if (sarray[k].Contains("*")) continue;
                        objMachineOutput.LIMO_Results = Convert.ToString(sarray[k].Substring(5, ((sarray[k].Length) - 5)).Replace(':', ' ').Trim().ToString());
                        objMachineOutput.LIMO_Results = ManipulateResult(objMachineOutput.LIMO_Results);
                        objMachineOutput.MachineOutputManipulation(DAL.DBClient); 
                        break;
                    case "PRO":
                        if (sarray[k].Contains("*")) continue;
                        objMachineOutput.LIMO_Results = Convert.ToString(sarray[k].Substring(5, ((sarray[k].Length) - 5)).Replace(':', ' ').Trim().ToString());
                        objMachineOutput.LIMO_Results = ManipulateResult(objMachineOutput.LIMO_Results);
                        objMachineOutput.MachineOutputManipulation(DAL.DBClient); 
                         break;
                    case "NIT":
                        if (sarray[k].Contains("*")) continue;
                        objMachineOutput.LIMO_Results = Convert.ToString(sarray[k].Substring(5, ((sarray[k].Length) - 5)).Replace(':', ' ').Trim().ToString());
                        objMachineOutput.LIMO_Results = ManipulateResult(objMachineOutput.LIMO_Results);
                        objMachineOutput.MachineOutputManipulation(DAL.DBClient); 
                        break;
                    case "KET":
                        if (sarray[k].Contains("*")) continue;
                        objMachineOutput.LIMO_Results = Convert.ToString(sarray[k].Substring(5, ((sarray[k].Length) - 5)).Replace(':', ' ').Trim().ToString());
                        objMachineOutput.LIMO_Results = ManipulateResult(objMachineOutput.LIMO_Results);
                        objMachineOutput.MachineOutputManipulation(DAL.DBClient); 
                        break;
                    case "GLU":
                        if (sarray[k].Contains("*")) continue;
                        objMachineOutput.LIMO_Results = Convert.ToString(sarray[k].Substring(5, ((sarray[k].Length) - 5)).Replace(':', ' ').Trim().ToString());
                        objMachineOutput.LIMO_Results = ManipulateResult(objMachineOutput.LIMO_Results);
                        if (objMachineOutput.LIMO_Results == "NORMAL")
                        {
                            objMachineOutput.LIMO_Results = "ABSENT";
                        }
                        objMachineOutput.MachineOutputManipulation(DAL.DBClient); 
                        break;
                    case "pH":
                        objMachineOutput.LIMO_Results = Convert.ToString(sarray[k].Substring(5, ((sarray[k].Length) - 5)).Replace(':', ' ').Trim().ToString());
                        objMachineOutput.LIMO_Results = objMachineOutput.LIMO_Results.Replace(",", ".");
                        objMachineOutput.LIMO_Results = ManipulateResult(objMachineOutput.LIMO_Results);
                        objMachineOutput.MachineOutputManipulation(DAL.DBClient); 
                       break;
                    case "SG":
                        objMachineOutput.LIMO_Results = Convert.ToString(sarray[k].Substring(5, ((sarray[k].Length) - 5)).Replace(':', ' ').Trim().ToString());
                        objMachineOutput.LIMO_Results = ManipulateResult(objMachineOutput.LIMO_Results);
                        if (Convert.ToDouble(objMachineOutput.LIMO_Results) > 1.005)
                        {
                            objMachineOutput.MachineOutputManipulation(DAL.DBClient); 
                        }
                        break;
                    case "LEU":
                        if (sarray[k].Contains("*")) continue;
                        objMachineOutput.LIMO_Results = Convert.ToString(sarray[k].Substring(5, ((sarray[k].Length) - 5)).Replace(':', ' ').Trim().ToString());
                        objMachineOutput.LIMO_Results = ManipulateResult(objMachineOutput.LIMO_Results);
                        objMachineOutput.MachineOutputManipulation(DAL.DBClient); 
                        break;
                    default:
                        break;
                }



            }

        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Log_Uryxxon.log");
            sw.WriteLine(DateTime.Now + " : SavaData : " + ex.Message);
            sw.Close();
        }
    }

    public string ManipulateResult(string strResult)
    {
        string Result = null;
        try
        {
            if (strResult.Contains("NEG"))
            {
                Result = "ABSENT";
            }
            else if (strResult.Contains("POS"))
            {
                Result = "";
            }
            else if (strResult.Contains("NORM"))
            {
                Result = "NORMAL";
            }
            else if (strResult.Contains("Yellow"))
            {
                Result = "PALE YELLOW";
            }
            else if (strResult.Contains("Clear"))
            {
                Result = "CLEAR";
            }
            else
            {
                //if (objMachineOutput.IsNumeric_Chk(strResult))
                //{
                //    Result = strResult;
                //}
                //else
                //{
                //    Result = "";
                //}
                Result = strResult;

            }
            return Result;
        }
        catch (Exception excp)
        {
            throw new Exception("Error");
        }
    }

    private int Asc(char p)
    {
        return Convert.ToInt32(((int)p).ToString());
    }
}


