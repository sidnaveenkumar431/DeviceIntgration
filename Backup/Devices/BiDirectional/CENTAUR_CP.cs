using System;
using System.Data;
using System.IO.Ports;
using System.Net;
using System.IO;
using System.Configuration;
/// <summary>
/// Summary description for Class1
/// </summary>
public class CENTAURCP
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
    string MachineID;
    ClsMachineoutput objMachineOutput = new ClsMachineoutput();
    DAL objDAL;
    #endregion

    public CENTAURCP(MIFSerialPort sp)
    {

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
                    case (char)5:
                        sp.Write(((char)6).ToString());
                        break;
                    case (char)4:
                        if (LI_QPatientID != null)
                        {
                            eot = 1;
                            sp.Write(((char)5).ToString());
                        }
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
                        LI_ETBstring = strDataReceived.Substring(1, strDataReceived.Length - 1);
                        LI_SaveString = LI_SaveString + LI_ETBstring;
                        SaveData(LI_SaveString, sp);
                        strDataReceived = null;
                        LI_SaveString = null;

                        break;
                    case (char)6:
                        if (eot == 1 && LI_QPatientID != null)
                        {
                            SendTest(LI_QPatientID, sp);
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
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Log_CentaurCP.Log");
            sw.WriteLine(DateTime.Now + "-QueryManip-" + ex.Message);
            sw.Close();
        }

    }
    public void SaveData(string str,MIFSerialPort sp)
    {

        bool Status = false;
        string[] parray = new string[] { };
        string[] warray = new string[] { };
        string[] sarray = new string[] { };
        string[] tarray = new string[] { };

        try
        {
            sarray = str.Split((char)13);

            for (int j = 0; j <= sarray.Length - 1; j++)
            {

                if (sarray[j].Length > 1)
                {
                    string recChr = sarray[j].Substring(0, 1);
                    switch (recChr)
                    {
                        case "H":
                            LI_InterfaceStatus = 1;
                            break;
                        case "R":
                            LI_InterfaceStatus = 5;

                            warray = sarray[j].Split('|');
                            if (warray.Length > 6)
                            {
                                tarray = warray[2].ToString().Split('^');
                                if (tarray.Length > 7)
                                {
                                    if ((tarray[7].ToString() == "DOSE") ||( tarray[7].ToString() == "INDX"))
                                    {
                                        LI_DispPatientID = objMachineOutput.LIMO_LabID;
                                        objMachineOutput.LIMM_NAME = sp.MachineName;
                                        objMachineOutput.LIMM_ID = sp.MachineID; 
                                        objMachineOutput.LIMT_TestID = tarray[3].ToString();
                                        objMachineOutput.LIMO_Results = warray[3].ToString();
                                        objMachineOutput.LIMO_Alarm = warray[6].ToString();
                                        objMachineOutput.LIMO_CreatedDttm = String.Format("{0:MM/dd/yyyy HH:mm:ss}", DateTime.Now);
                                        objMachineOutput.LIMO_Direction = "BIDIRECTIONAL";
                                        objMachineOutput.MachineOutputManipulation("INSERT_OP");
                                        sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;
                                    }
                                    else if (tarray[7].ToString() == "INTR")
                                    {
                                        if (DAL.DBClient == "ATTUNE")
                                        {
                                            string PreviousValue = objMachineOutput.LIMO_Results;
                                            objMachineOutput.LIMO_Results = objMachineOutput.LIMO_Results + "," + warray[3].ToString();
                                            objMachineOutput.LIMO_Alarm = warray[6].ToString();
                                            objMachineOutput.MachineOutputUpdation(PreviousValue);
                                            sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;
                                        }
                                    }
                                }
                            }
                            break;
                        case "O":
                            LI_InterfaceStatus = 3;
                            parray = sarray[j].Split('|');
                            parray = parray[2].ToString().Split('^');
                            objMachineOutput.LIMO_LabID = parray[0].ToString();
                            LI_DispPatientID = parray[0].ToString();
                          
                            break;
                        case "P":
                            LI_InterfaceStatus = 2;

                            break;
                        case "Q":
                            LI_InterfaceStatus = 4;
                            parray = str.Split('|');
                            LI_QPatientID = parray[2].Replace("^", "");
                            sp.DisplayString = "Order Received for" + LI_QPatientID;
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
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Log_CentaurCP.Log");
            sw.WriteLine(DateTime.Now + "-SaveData-" + ex.Message);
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

            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Log_CentaurCP.Log");
            sw.WriteLine(DateTime.Now + "-CheckSum-" + ex.Message);
            sw.Close();
        }

    }
    public void SendTest(string strPatientid, MIFSerialPort sp)
    {
        DataTable dtTestReq;
        string str;
        string strTestList = null;
        string PatientName = null;
        string sex = null;
        objDAL = new DAL();
        //System.IO.StreamWriter sw;
        //sw = System.IO.File.AppendText("\\CentaurCP.txt");
        try
        {
            dtTestReq = new DataTable();
            if (!strPatientid.Contains("-"))
            {
                QueryCalling QC = new QueryCalling();
                dtTestReq = QC.GetPatientInfo(sp.MachineID, strPatientid.Trim(), DAL.DBClient);
            }

                if (dtTestReq.Rows.Count > 0)
                {
                    //      H|\\^&|||ACCP1|||||Host||P|1|20140114104715
                    str = "1H|\\^&|||Host|||||ACCP1||P|1" + ((char)13).ToString() + ((char)3).ToString();
                    CheckSum(str);
                    sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                    System.Threading.Thread.Sleep(500);
                    //PatientName = "Karthi";
                    PatientName = dtTestReq.Rows[0]["Name"].ToString();
                    if (PatientName.Length > 30)
                    {
                        PatientName = PatientName.Substring(0, 30);
                    }

                    //sex = "M";

                    sex = dtTestReq.Rows[0]["Sex"].ToString().ToUpper();
                    sex = sex.Substring(0, 1);


                    str = "2P|1|" + strPatientid + "|||" + PatientName + "|||" + sex + "|||||" + ((char)13).ToString() + ((char)3).ToString();
                    CheckSum(str);

                    sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());

                    //sw.WriteLine(str);

                    System.Threading.Thread.Sleep(500);

                    for (int k = 0; k <= dtTestReq.Rows.Count - 1; k++)
                    {

                        strTestList = strTestList + "^^^" + dtTestReq.Rows[k]["MachineTestID"].ToString() + "\\";
                    }

                    //strTestList = "^^^T3\\^^^T4\\^^^TSH\\";

                    if (strTestList != null)
                    {
                        strTestList = strTestList.Substring(0, strTestList.Length - 1);
                    }
                    str = "3O|1|" + strPatientid + "||" + strTestList + "|R||||||||||||||||||||O" + ((char)13).ToString() + ((char)3).ToString();
                    CheckSum(str);
                    sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                    
                    sp.DisplayString = "Order Send for" + strTestList;
                    //sw.WriteLine(str);


                    System.Threading.Thread.Sleep(500);
                    str = "4L|1" + ((char)13).ToString() + ((char)3).ToString();
                    CheckSum(str);
                    sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());

                    //sw.WriteLine(str);

                    System.Threading.Thread.Sleep(500);
                    sp.Write(((char)4).ToString());
                    eot = 0;

                    str = "";
                    LI_QPatientID = null;

                    
                    //sw.Close();
                }
                else
                {
                    sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\CentaurCP_NoTest.Log");
                    sw.WriteLine(DateTime.Now + ": No Test :" + LI_QPatientID);
                    sw.Close();

                    sp.Write(((char)4).ToString());

                    LI_QPatientID = null;
                    eot = 0;
                    str = "";

                }
            

        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Log_CentaurCP.Log");
            sw.WriteLine(DateTime.Now + "-SendTest-" + ex.Message);
            sw.Close();
        }
    }
    private int Asc(char p)
    {
        return Convert.ToInt32(((int)p).ToString());
    }
}
