using System;
using System.Data;
using System.IO.Ports;
using System.Net;
using System.IO;
using System.Configuration;
public class LIFTRONIC
{
    

    #region "Variable Declaration"
    static string strQueryRecord = null;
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

    StreamWriter sw;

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
    ClsMachineoutput objMachineOutput = new ClsMachineoutput();
    DAL objDAL; 
    
    #endregion



    public LIFTRONIC(MIFServer sp)
    {
        
    }

    public void QueryManipulation(string strReceived, MIFServer sp)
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
                    case (char)5:
                        sp.Write(((char)6).ToString());
                        break;
                    case (char)4:

                        sp.Write(((char)6).ToString());
                        LI_ETBstring = strDataReceived.Substring(1, strDataReceived.Length - 1);
                        LI_SaveString = LI_SaveString + LI_ETBstring;
                        SaveData(LI_SaveString, sp);
                        strDataReceived = null;
                        LI_SaveString = null;

                        //if (LI_QPatientID != null)
                        //{
                        //    eot = 1;
                        //    sp.Write(((char)5).ToString());
                        //}
                        break;
                    case (char)23:
                        sp.Write(((char)6).ToString());
                        LI_ETBstring = strDataReceived.Substring(1, strDataReceived.Length - 1);
                        LI_SaveString = LI_SaveString + LI_ETBstring;
                       // SaveData(LI_SaveString, sp);
                        LI_ETBstring = null;
                        strDataReceived = null;
                        LI_SaveString = null;
                        break;

                    case (char)3:

                        sp.Write(((char)6).ToString());
                        LI_ETBstring = strDataReceived.Substring(0, strDataReceived.Length);
                        LI_SaveString = LI_SaveString + LI_ETBstring;
                        SaveData(LI_SaveString,sp);
                        strDataReceived = null;
                        LI_SaveString = null;

                        break;
                    case (char)6:
                        if (eot == 1 && LI_QPatientID != null)
                        {
                           
                        }
                        else
                        {
                            eot = 0;
                            LI_QPatientID = null;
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
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Log_ABL800.log");
            sw.WriteLine(DateTime.Now + " : QueryManip : " + ex.Message);
            sw.Close();
        }
    }

    public void SaveData(string str, MIFServer sp)
    {
        
        bool Status = false;
        string[] parray = new string[] { };
        string[] warray = new string[] { };
        string[] sarray = new string[] { };
        string[] tarray = new string[] { };
        try
        {
            sarray = str.Split((char)13);
            for (int j = 0; j < sarray.Length ; j++)
            {
                if (sarray[j].Length > 1)
                {
                    string recChr = sarray[j].Substring(0, 1);
                    switch (recChr)
                    {
                        case "H":
                            LI_InterfaceStatus = 1;
                            break;
                        case "S":
                            try
                            {
                                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\SaveData.log");
                                sw.WriteLine(DateTime.Now + " : SaveData : " + str);
                                sw.Close();
                              //  warray = sarray[j].Split('|');
                              //  tarray = warray[2].ToString().Split('^');
                                objMachineOutput.LIMM_ID = sp.MachineID;
                                objMachineOutput.LIMM_NAME = sp.MachineName;
                                objMachineOutput.LIMO_LabID = sarray[j].ToString().Substring(9, 10);
                                if (objMachineOutput.LIMO_LabID.Contains("RH"))
                                {
                                    objMachineOutput.LIMO_LabID = objMachineOutput.LIMO_LabID.Substring(0, 10);
                                    objMachineOutput.LIMT_TestID = "HbA1c";
                                    string Hbalc = sarray[j].ToString().Substring(143, 3);

                                    if (Hbalc.Substring(0, 1).Contains("0"))
                                    {
                                        objMachineOutput.LIMO_Results = Hbalc.Substring(1, Hbalc.Length - 1);

                                    }
                                    else
                                    {
                                        objMachineOutput.LIMO_Results = Hbalc.Trim();
                                    }
                                    objMachineOutput.LIMO_Alarm = ".";
                                    objMachineOutput.LIMO_Units = "";
                                    objMachineOutput.LIMO_CreatedDttm = String.Format("{0:MM/dd/yyyy HH:mm:ss}", DateTime.Now);
                                    objMachineOutput.LIMO_Direction = "UNIDIRECTIONAL";
                                    sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + "-" + objMachineOutput.LIMT_TestID + "-" + objMachineOutput.LIMO_Results;
                                    objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                }
                                else if (objMachineOutput.LIMO_LabID.Contains("WB"))
                                {
                                    objMachineOutput.LIMO_LabID = objMachineOutput.LIMO_LabID;
                                    objMachineOutput.LIMT_TestID = "HbA1c";
                                    string Hbalc = sarray[j].ToString().Substring(142, 4);

                                    if (Hbalc.Substring(0, 1).Contains("0"))
                                    {
                                        objMachineOutput.LIMO_Results = Hbalc.Substring(1, Hbalc.Length - 1);

                                    }
                                    else
                                    {
                                        objMachineOutput.LIMO_Results = Hbalc.Trim();
                                    }
                                    objMachineOutput.LIMO_Alarm = ".";
                                    objMachineOutput.LIMO_Units = "";
                                    objMachineOutput.LIMO_CreatedDttm = String.Format("{0:MM/dd/yyyy HH:mm:ss}", DateTime.Now);
                                    objMachineOutput.LIMO_Direction = "UNIDIRECTIONAL";
                                    sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + "-" + objMachineOutput.LIMT_TestID + "-" + objMachineOutput.LIMO_Results;
                                    objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                }
                                else if (objMachineOutput.LIMO_LabID.Contains("ED"))
                                {
                                    objMachineOutput.LIMO_LabID = objMachineOutput.LIMO_LabID;
                                }
                                else if (objMachineOutput.LIMO_LabID.Contains("C"))
                                {
                                    objMachineOutput.LIMO_LabID = objMachineOutput.LIMO_LabID.Substring(0, 11);
                                    objMachineOutput.LIMT_TestID = "HbA1c";
                                    string Hbalc = sarray[j].ToString().Substring(144, 3);

                                    if (Hbalc.Substring(0, 1).Contains("0"))
                                    {
                                        objMachineOutput.LIMO_Results = Hbalc.Substring(1, Hbalc.Length - 1);

                                    }
                                    else
                                    {
                                        objMachineOutput.LIMO_Results = Hbalc.Trim();
                                    }
                                    objMachineOutput.LIMO_Alarm = ".";
                                    objMachineOutput.LIMO_Units = "";
                                    objMachineOutput.LIMO_CreatedDttm = String.Format("{0:MM/dd/yyyy HH:mm:ss}", DateTime.Now);
                                    objMachineOutput.LIMO_Direction = "UNIDIRECTIONAL";
                                    sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + "-" + objMachineOutput.LIMT_TestID + "-" + objMachineOutput.LIMO_Results;
                                    objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                }
                                else
                                { }
                              //  objMachineOutput.LIMT_TestID = "HbA1c";
                             //string Hbalc=   sarray[j].ToString().Substring(142, 4);
                         
                             //if (Hbalc.Substring(0, 1).Contains("0"))
                             //{
                             //    objMachineOutput.LIMO_Results = Hbalc.Substring(1, Hbalc.Length - 1);
                                 
                             //}
                             //else
                             //{
                             //    objMachineOutput.LIMO_Results = Hbalc.Trim();
                             //}
                             //objMachineOutput.LIMO_Alarm = ".";
                             //   objMachineOutput.LIMO_Units = "";
                             //   objMachineOutput.LIMO_CreatedDttm = String.Format("{0:MM/dd/yyyy HH:mm:ss}", DateTime.Now);
                             //   objMachineOutput.LIMO_Direction = "UNIDIRECTIONAL";
                             //   sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + "-" + objMachineOutput.LIMT_TestID + "-" + objMachineOutput.LIMO_Results;
                             //   objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                                //string check = sarray[j].ToString().Substring(134, 4);
                                //objMachineOutput.LIMT_TestID = "HbA";
                                //if (check.Substring(0, 1).Contains("0"))
                                //{
                                //    objMachineOutput.LIMO_Results = check.Substring(1, check.Length - 1);
                                //}
                                //else
                                //{
                                //    objMachineOutput.LIMO_Results = check.Trim();
                                   
                                //}
                                sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + "-" + objMachineOutput.LIMT_TestID + "-" + objMachineOutput.LIMO_Results;
                              //  objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                            }
                            catch (Exception ex)
                            {
                                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Log.log");
                                sw.WriteLine(DateTime.Now + " : SaveData : " + ex.Message);
                                sw.Close();
                            }
                            break;                        
                        case "O":
                            LI_InterfaceStatus = 3;
                            break;
                        case "P":
                            LI_InterfaceStatus = 2;
                            parray = sarray[j].Split('|');
                            try
                            {
                                LI_DispPatientID = parray[3].ToString().ToString();
                                //if (LabID == "")
                                //{
                                //    objMachineOutput.LIMO_LabID = "No_ID";
                                //}
                               // LabID = objMachineOutput.LIMO_LabID;
                                //MachineID = "";
                                //DAL.SetClient(sp, ref LabID, ref MachineID);
                               // objMachineOutput.LIMO_LabID = LI_DispPatientID;
                                //objMachineOutput.LIMM_ID = MachineID;
                            }
                            catch
                            {
                                objMachineOutput.LIMO_LabID = "No_ID";
                            }
                            //LI_DispPatientID = parray[0].ToString();

                            break;
                       
                        case "Q":
                            LI_InterfaceStatus = 4;
                            parray = str.Split('|');
                            LI_QPatientID = parray[2].Replace("^", "");
                            LI_DispPatientID = LI_QPatientID;
                            strQueryRecord = str.Substring(0, str.Length - 2) + "X";
                            break;
                        case "L":
                            LI_InterfaceStatus = 6;
                            break;

                        default:
                            break;
                    };
                }
            }
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Log_ABL800.log");
            sw.WriteLine(DateTime.Now + " : SaveData : " + ex.Message);
            sw.Close();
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
            throw ex;
        }
    }
  
    private int Asc(char p)
    {
        return Convert.ToInt32(((int)p).ToString());
    }
}