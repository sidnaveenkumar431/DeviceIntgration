using System;
using System.Collections.Generic;
using System.Text;
using System.IO.Ports;
using System.Net;

class Sysmex_Yumi_H500
{
    #region "Variable Declaration"
    // string strETB = null;
    string MachineID,MachineName;
    public Sysmex_Yumi_H500(MIFServer sp)
    {
        
    }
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

   // clsMachineLog objMachinelog;

  
    #endregion
    System.IO.StreamWriter sw;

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
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Log_Sysmex.Log");
            sw.WriteLine(DateTime.Now + " : QueryManip : " + ex.Message);
            sw.Close();
        }

    }
    public void SaveData(string strSTFReceivedText, MIFServer sp)
    {
        string[] warray = null;
        string[] sarray = null;
        string[] darr = null;
        string[] testalarm;
        string[] psplit = null;
        string[] ptestname = null;
        string[] rarray = null;
        string[] pid = null;
        string PatientID = null;
        string testflag = null;
        string TestName;
        string testresult = null;
        //string[] psplit = null;

        string testname1 = null;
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
                            pid=warray[3].Split('^');
                            //long barcodeID;
                            objMachineOutput.LIMO_LabID = warray[2].ToString().Trim();// Substring(8, pid[2].Length - 8).Trim();                        //barcodeID = Convert.ToInt64(objMachineOutput.LIMO_LabID);

                            //objMachineOutput.LIMO_LabID = barcodeID.ToString();//objMachineOutput.LIMO_LabID.Substring(6, objMachineOutput.LIMO_LabID.Length);

                            break;
                        case "L":
                            LI_InterfaceStatus = 6;
                            break;
                        case "R":
                            LI_InterfaceStatus = 5;
                            rarray = sarray[i].Split(new char[] { '|', '^' });
                                    LI_DispPatientID = objMachineOutput.LIMO_LabID;
                                    objMachineOutput.LIMM_ID = sp.MachineID;
                                    objMachineOutput.LIMM_NAME = "XP100";
                                    objMachineOutput.LIMO_Alarm = ".";
                                    objMachineOutput.LIMO_Direction = "UNIDIRECTIONAL";
                                    testresult = rarray[7].ToString();                                    
                                    objMachineOutput.LIMO_Results = testresult;
                                    objMachineOutput.LIMT_TestID = rarray[5].ToString();
                                    objMachineOutput.LIMO_CreatedDttm = string.Format("{0:MM/dd/yyyy HH:mm:ss}",DateTime.Now);
                                   
                                    if (objMachineOutput.LIMT_TestID.Trim().ToString() == "WBC")
                                    {
                                        objMachineOutput.LIMO_Results = Convert.ToString(Convert.ToInt32(Convert.ToDecimal(objMachineOutput.LIMO_Results) * 1000));
                                    }
                                  objMachineOutput.MachineOutputManipulation(DAL.DBClient);                                  
                                   LI_DispPatientID = objMachineOutput.LIMO_LabID;
                            
                            //clsInterfaceEnum.Lst_SID = objMachineOutput.LIMO_LabID.ToString().Trim();
                            //clsInterfaceEnum.Lst_TestID = objMachineOutput.LIMT_TestID;
                            //objMachineOutput.LIMO_Results = objMachineOutput.LIMO_Results;

                            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Result.Log");
                            sw.WriteLine(objMachineOutput.LIMO_LabID+":"+objMachineOutput.LIMT_TestID+":"+objMachineOutput.LIMO_Results);
                            sw.Close();
                            sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;


                            break;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Log_D10.Log");
            sw.WriteLine(DateTime.Now + " : SavaData : " + ex.Message);
            sw.Close();
        }
    }

    private int Asc(char p)
    {
        return Convert.ToInt32(((int)p).ToString());
    }
}

