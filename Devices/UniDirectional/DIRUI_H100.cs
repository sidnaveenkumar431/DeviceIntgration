using System;
using System.Data;
using System.IO.Ports;
using System.Net;
using System.Threading;
using System.Configuration;
//Diurai H 100
public class DIRUIH100
{
    System.IO.StreamWriter sw;
    #region "Variable Declaration"
    // string strETB = null;

    static string strDataReceived = null;
    static string QPatientID = null;
    static string RPatientID = null;
    int eot = 0;
    char sendChar = '0';
    long CheckSumValue;
    //bool boolSendTest = false;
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

    //   ClsMachineoutput objMachineOutput ;
    //DAL objDAL;

    ClsMachineoutput objMachineOutput = new ClsMachineoutput();
    string MachineID;
    public DIRUIH100(MIFSerialPort sp)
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
                        strDataReceived=null;
                        break;
                    case (char)3:
                        sp.Write(((char)6).ToString());
                        SaveData(strDataReceived, sp);
                        break;
                    case (char)4:
                        sp.Write(((char)5).ToString());
                        break;
                    case (char)10:
                        break;
                    default:
                        strDataReceived += chrReceive.ToString();
                        break;
                }

            }

            if (IStatus == 100)
                IStatus = 101;
            else
                IStatus = 100;


        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_DiruiH100.log");
            sw.WriteLine(DateTime.Now + " : QueryManip : " + ex.Message);
            sw.Close();
        }
    }


    //System.IO.StreamWriter sw11;

    public void SaveData(string strSTFReceivedText, MIFSerialPort sp)
    {
        string[] warray = null;
        string[] sarray = null;

        string id;
        sarray = strSTFReceivedText.Split(new char[]{(char)13},StringSplitOptions.RemoveEmptyEntries);
        objMachineOutput.LIMM_ID = sp.MachineID;
        objMachineOutput.LIMM_NAME = sp.MachineName;
        try
        {

            for (int k = 0; k <= sarray.Length - 1; k++)
            {
                if (sarray[k].Contains("ID"))
                {
                    string s = sarray[k].Substring(sarray[k].IndexOf(':') + 1, sarray[k].Length - sarray[k].IndexOf(':') - 1);
                    s = s.Replace("*", "").Trim();
                    objMachineOutput.LIMO_LabID = s.Trim();

                    LI_DispPatientID = objMachineOutput.LIMO_LabID;
                    break;
                }
            }
            for (int k = 3; k <= sarray.Length - 1; k++)
            {
                LI_InterfaceStatus = 5;
                
                
                    objMachineOutput.LIMT_TestID = sarray[k].Substring(0, 4).Replace('*',' ').Trim();
                    objMachineOutput.LIMO_Direction = "UNIDIRECTIONAL";

                    if (objMachineOutput.LIMT_TestID == "pH")
                    {
                        objMachineOutput.LIMO_Results = ManipulateResult(sarray[k].Substring(4, sarray[k].Length - 6).Trim()).ToString();
                        objMachineOutput.MachineOutputManipulation("INSERT");
                        break;
                    }
                    else if (objMachineOutput.LIMT_TestID == "SG")
                    {
                        objMachineOutput.LIMO_Results = ManipulateResult(sarray[k].Substring(4, sarray[k].Length - 6).Trim()).ToString();
                        objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                    }

                    else if (objMachineOutput.LIMT_TestID == "BIL")
                    {
                        if(sarray[k].Contains("Neg"))
                        objMachineOutput.LIMO_Results = "Negative";
                        else if (sarray[k].Contains("Pos"))
                            objMachineOutput.LIMO_Results = "Positive";
                        else
                            objMachineOutput.LIMO_Results = ManipulateResult(sarray[k].Substring(4, 7).Trim()).ToString();

                        objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                    }

                    else if (objMachineOutput.LIMT_TestID == "KET")
                    {
                        if (sarray[k].Contains("Neg"))
                            objMachineOutput.LIMO_Results = "Negative";
                        else if (sarray[k].Contains("Pos"))
                            objMachineOutput.LIMO_Results = "Positive";
                        else
                            objMachineOutput.LIMO_Results = ManipulateResult(sarray[k].Substring(4, 7).Trim()).ToString();

                        objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                    }
                    else
                    {
                        objMachineOutput.LIMO_Results = ManipulateResult(sarray[k].Substring(4, 7).Trim()).ToString();

                        objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                    }

            }

        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_DiruiH100.log");
            sw.WriteLine(DateTime.Now + " : SavaData : " + ex.Message);
            sw.Close();
        }
    }

    private int Asc(char p)
    {
        return Convert.ToInt32(((int)p).ToString());
    }

    public string ManipulateResult(string strResult)
    {
        string Result = null;
        try
        {
            if (strResult.Contains("+-"))
            {
                Result = "Trace";
            }

            else if (strResult.Contains("1+"))
            {
                Result = "1+";
            }
            else if (strResult.Contains("2+"))
            {
                Result = "2+";
            }
            else if (strResult.Contains("3+"))
            {
                Result = "3+";
            }
            else if (strResult.Contains("4+"))
            {
                Result = "4+";
            }
            else if (strResult.Contains("Pos"))
            {
                Result = "Positive";
            }
            else if (strResult.Contains("Neg"))
            {
                Result = "Nil";
            }
            else if (strResult.Contains("Trace"))
            {
                Result = "Trace";
            }
            else if (strResult.Contains("Norm"))
            {
                Result = "Normal";
            }
            else if (strResult.Contains(">="))
            {
                Result = strResult.Remove(strResult.IndexOf('>'), 2);
                //Result = "Positive+++";
            }
            else if (strResult.Contains("<="))
            {
                Result = strResult.Remove(strResult.IndexOf('<'), 2);
                //Result = "Positive+++";
            }
            else
                Result = strResult.Trim();
            return Result;
        }
        catch (Exception excp)
        {
            throw new Exception("Error");
        }
    }
    
}


