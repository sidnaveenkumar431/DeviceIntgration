using System;
using System.Data;
using System.IO.Ports;
using System.Net;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;

public class A25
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

    ArrayList PatIDArray = new ArrayList();
    ArrayList PatPosArray = new ArrayList();
    int patidNumb = 0;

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
    string MachineID;
    ClsMachineoutput objMachineOutput = new ClsMachineoutput();
    DAL objDAL;
    #endregion

    System.IO.StreamWriter sw;
    string[] sarray1 = new string[] { };

    Hashtable FileNames = new Hashtable();
    public int CurrentLineNumber;
    public int LastCheckedLineNumber;


    public A25(MIFSerialPort sp)
    {

    }
    public void QueryManipulation(string str, MIFSerialPort sp, FileSystemEventArgs e)
    {
        try
        {
            string str1 = e.FullPath;
            if (str1.Contains("ONLINE") || str1.Contains("EXP"))
            {
                System.IO.StreamReader sr;
                CurrentLineNumber = 0;
                sr = new StreamReader(str1);
                string strline = "";
                if (e.ChangeType == WatcherChangeTypes.Changed)
                {
                    if (FileNames.Contains(e.Name))
                    {
                        LastCheckedLineNumber = Convert.ToInt32(FileNames[e.Name]);
                        while ((strline = sr.ReadLine()) != null)
                        {
                            if (LastCheckedLineNumber < CurrentLineNumber + 1)
                            {
                                if ((strline != null) && (strline.Trim() != ""))
                                {
                                    SaveData(strline, sp);
                                }
                            }
                            CurrentLineNumber++;
                        }

                        LastCheckedLineNumber = CurrentLineNumber;
                        FileNames.Remove(e.Name);
                        FileNames.Add(e.Name, LastCheckedLineNumber);
                    }
                }
                if (e.ChangeType == WatcherChangeTypes.Created)
                {
                    if (!FileNames.Contains(e.Name))
                    {
                        LastCheckedLineNumber = 0;
                        CurrentLineNumber = 0;
                        while ((strline = sr.ReadLine()) != null)
                        {
                            if ((strline != null) && (strline.Trim() != ""))
                            {
                                SaveData(strline, sp);
                            }
                            CurrentLineNumber++;
                        }
                        //sr.Close();
                        LastCheckedLineNumber = CurrentLineNumber;
                        FileNames.Add(e.Name, LastCheckedLineNumber);
                    }
                }
                sr.Close();
                sr = null;
            }
        }
        catch (Exception excp)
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
        char[] parray1 = new char[] { '^', '|' };
        
        try
        {
            sarray = str.Split((char)9);
            LI_InterfaceStatus = 5;
            objMachineOutput.LIMM_NAME = sp.MachineName;
            objMachineOutput.LIMO_LabID = sarray[0].ToString().Trim();
            objMachineOutput.LIMT_TestID = sarray[1].ToString().Trim();
            objMachineOutput.LIMO_Results = sarray[3].ToString().Trim();
            objMachineOutput.LIMO_Alarm = ".";
            objMachineOutput.LIMO_Units= sarray[4].ToString();
            objMachineOutput.LIMM_ID = sp.MachineID;
            objMachineOutput.LIMO_CreatedDttm = String.Format("{0:MM/dd/yyyy HH:mm:ss}", DateTime.Now);
            objMachineOutput.LIMO_Direction = "UNIDIRECTIONAL";
            if (objMachineOutput.LIMO_LabID.ToString() == "")
            {
                objMachineOutput.LIMO_LabID = ".";
            }
            objMachineOutput.MachineOutputManipulation(DAL.DBClient);

        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\SaveData_Error.log");
            sw.WriteLine(DateTime.Now + " : SaveData_A25 : " + ex.Message);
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
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\CheckSum_Error.log");
            sw.WriteLine(DateTime.Now + " : CheckSum : " + ex.Message);
            sw.Close();
        }
    }
    private int Asc(char p)
    {
        return Convert.ToInt32(((int)p).ToString());
    }
}

