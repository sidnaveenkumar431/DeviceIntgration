using System;
using System.Data;
using System.IO.Ports;
using System.Net;
using System.Threading;
using System.Configuration;
//Diurai H 100
public class THROMBOLYZER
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
    ClsMachineoutput objMachineOutput = new ClsMachineoutput();
    DAL objDAL;

    string MachineID,MachineName;
    public THROMBOLYZER(MIFSerialPort sp)
    {
        objMachineOutput = new ClsMachineoutput();
        objDAL = new DAL();
    }

    #endregion

    public void QueryManipulation(string strReceived, SerialPort sp)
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
                        //sp.Write(((char)6).ToString());
                        SaveData(strDataReceived);
                        break;
                    case (char)29:
                        sp.Write(((char)6).ToString());
                        break;
                    default:
                        strDataReceived += chrReceive.ToString();
                        break;
                }
            }
            
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Thrombolyzer_QM.log");
            sw.WriteLine(DateTime.Now + " : QueryManip : " + ex.Message);
            sw.Close();
        }
    }

    public void SaveData(string str)
    {
        string[] parray = new string[] { };
        string[] warray = new string[] { };
        string[] sarray = new string[] { };
        string[] tarray = new string[] { };
        string[] rarray = new string[] { };
        try
        {
            str = str.Replace("\r\n", "");
            sarray = str.Split((char)30);

            for (int j = 0; j <= sarray.Length - 1; j++)
            {
                if (sarray[j].Length > 1)
                {
                    tarray = sarray[j].Split('|');
                    LI_InterfaceStatus = 5;
                    objMachineOutput.LIMO_LabID = tarray[4].ToString().Trim();
                    LI_DispPatientID = objMachineOutput.LIMO_LabID.ToString().Trim();

                    objMachineOutput.LIMT_TestID = tarray[8].ToString().Trim();
                    objMachineOutput.LIMO_Results = tarray[10].ToString().Trim();


                    objMachineOutput.LIMO_Alarm = ".";
                    objMachineOutput.LIMO_CreatedDttm = string.Format("{0:dd-MM-yyyy h:mm:ss tt}", DateTime.Now);
                    objMachineOutput.MachineOutputManipulation("MYSQL");
                    if (objMachineOutput.LIMT_TestID == "65")//APPT
                    {
                        objMachineOutput.LIMT_TestID = "68";
                        objMachineOutput.LIMO_Results = tarray[11].ToString().Trim();
                        //objMachineOutput.LIMO_Results = ConfigurationManager.AppSettings["APPTControl"].ToString();
                        objMachineOutput.MachineOutputManipulation("MYSQL");
                    }
                    if (objMachineOutput.LIMT_TestID == "66")//PT
                    {
                        objMachineOutput.LIMT_TestID = "67";
                        objMachineOutput.LIMO_Results = tarray[12].ToString().Trim();
                        // objMachineOutput.LIMO_Results = ConfigurationManager.AppSettings["PTControl"].ToString();

                        objMachineOutput.MachineOutputManipulation("MYSQL");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_Throm.txt");
            sw.WriteLine(DateTime.Now.ToString() + "SaveData " + ex.Message);
            sw.Close();
        }
    }


    public void SendTest(string strPatientid, SerialPort sp)
    {
        DataTable dtTestReq, dt;
        string str;
        string strTestList = null;
        string PatientName = null;
        string sex = null;
        
        int frameNumber = 1;
        string TCode = "";
        try
        {      
                       // str = "" + ((char)13).ToString() + ((char)10).ToString();
                //<RS>0|-9|Kurt-Bendig-------------------|-0|-1|-3|-5|-8|99|99|99|99<CR><LF> 
                        //sp.Write(str);
                        str = ((char)30).ToString() + "0|1405307194|Shijin Kumar|0|1|3|5|8|99|99|99|99" + ((char)13).ToString() + ((char)10).ToString();
                        str = str + ((char)29).ToString();          
                        CheckSum(str);

                        sp.Write(((char)2).ToString() + ((char)13).ToString() + ((char)10).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());

                        System.Threading.Thread.Sleep(1000);
                        sp.Write(((char)3).ToString() + ((char)13).ToString() + ((char)10).ToString());

                        eot = 0;
                        str = "";
                        LI_QPatientID = null;
                 
            }
        
        catch (Exception ex)
        {
            //System.IO.StringWriter  sw;
            //sw = File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Log_Axsym.txt");
            //sw.WriteLine(DateTime.Now.ToString() + " SendTest: " + ex.Message);
            //sw.Close();
        }
    }


    private int Asc(char p)
    {
        return Convert.ToInt32(((int)p).ToString());
    }

    public void CheckSum(string st)
    {
        int x;
        x = 0;
        for (int i = 0; i <= st.Length - 1; i++)
        {
            x = x + Asc(Convert.ToChar(st.Substring(i, 1).ToString()));
        }
        CheckSumValue = x;
    }

}


