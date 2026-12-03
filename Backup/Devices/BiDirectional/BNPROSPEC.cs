using System;
using System.Collections.Generic;
using System.Text;
using System.IO.Ports;
using System.Net;
using System.Data;
using System.IO;
using System.Configuration;
class BNPROSPEC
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
    string MachineID, MachineName;
    public BNPROSPEC(MIFSerialPort sp)
    { }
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


    #endregion
    ClsMachineoutput objMachineOutput = new ClsMachineoutput();
    
    static string strQueryRecord = null;
    #region "RecordFrame-Variables"

    static Boolean Hdr = false;
    public static Boolean H_Rec
    {
        set
        {
            Hdr = value;
        }
        get
        {
            return Hdr;
        }
    }

    static Boolean Pat = false;
    public static Boolean P_Rec
    {
        set
        {
            Pat = value;
        }
        get
        {
            return Pat;
        }
    }

    static Boolean Odr = false;
    public static Boolean O_Rec
    {
        set
        {
            Odr = value;
        }
        get
        {
            return Odr;
        }
    }

    static Boolean Trm = false;
    public static Boolean L_Rec
    {
        set
        {
            Trm = value;
        }
        get
        {
            return Trm;
        }
    }

    static Boolean ETB_Chk = false;
    public static Boolean ETB
    {
        set
        {
            ETB_Chk = value;
        }
        get
        {
            return ETB_Chk;
        }
    }

    static Boolean Neg_Query = false;
    public static Boolean NegQuery
    {
        set
        {
            Neg_Query = value;
        }
        get
        {
            return Neg_Query;
        }
    }

    static int FrmNo;
    public static int FrameNo
    {
        set
        {
            FrmNo = value;
        }
        get
        {
            return FrmNo;
        }
    }

    static Boolean Test_Chk = false;
    public static Boolean TestReq
    {
        set
        {
            Test_Chk = value;
        }
        get
        {
            return Test_Chk;
        }
    }

    static string PName = "";
    public static string Pat_Name
    {
        set
        {
            PName = value;
        }
        get
        {
            return PName;
        }
    }

    static string PSex = "";
    public static string Pat_Sex
    {
        set
        {
            PSex = value;
        }
        get
        {
            return PSex;
        }
    }

    static string PTestCode = "";
    public static string Pat_TestCode
    {
        set
        {
            PTestCode = value;
        }
        get
        {
            return PTestCode;
        }
    }

    static DataTable Pat_TestReq;
    public static DataTable dt_TestRequest
    {
        set
        {
            Pat_TestReq = value;
        }
        get
        {
            return Pat_TestReq;
        }
    }

    #endregion
    //End by-->Prakash
    StreamWriter sw;
    public void QueryManipulation(string strReceived,MIFSerialPort sp)
    {
        try
        {
            char chrReceive;

            for (int i = 0; i <= strReceived.Length - 1; i++)
            {
                chrReceive = Convert.ToChar(strReceived.Substring(i, 1));
                switch (chrReceive)
                {
                    case (char)5:
                        sp.Write(((char)6).ToString());
                        break;
                    case (char)2:
                        strDataReceived = null;
                        break;
                    case (char)21:
                        sp.Write(((char)5).ToString());
                        break;
                    case (char)23:
                        break;
                    case (char)3:
                        LI_ETBstring = strDataReceived.Substring(1, strDataReceived.Length - 1);
                        LI_SaveString = LI_SaveString + LI_ETBstring;
                        SaveData(LI_SaveString,sp);
                        sp.Write(((char)6).ToString());
                        strDataReceived = null;
                        strDataReceived = null;
                        LI_SaveString = null;
                        break;

                    case (char)4:
                        if (LI_QPatientID != null)
                        {
                            eot = 1;
                            sp.Write(((char)5).ToString());
                        }
                        break;
                    case (char)6:
                        if (eot == 1 && LI_QPatientID.ToString() != null && LI_QPatientID.ToString() != "")
                        {
                            #region "SendMethod"//Newly Added
                            DataTable dtTestReq;
                            dtTestReq = new DataTable();
                            DataTable dt = new DataTable();
                            string PatientName = null;
                            string strTestList = null;
                            string strRec = "";

                            if (H_Rec == false)
                            {
                                try
                                {
                                    QueryCalling QC = new QueryCalling();
                                    dtTestReq = QC.GetPatientInfo(sp.MachineID, LI_QPatientID,DAL.DBClient);
                                }
                                catch (Exception ex)
                                {
                                    sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Log_BN_QM.txt");
                                    sw.WriteLine(ex.Message);
                                    sw.Close();
                                }
                            }
                            if (dt_TestRequest.Rows.Count > 0)
                            {
                                PatientName = dt_TestRequest.Rows[0]["NAME"].ToString();
                                PatientName = PatientName.Replace(" ", "");
                                if (PatientName.Trim().Length > 20)
                                {
                                    PatientName = PatientName.Substring(0, 20);
                                }
                                string sex = "M";
                                if (H_Rec == false)
                                {
                                    FrameNo = (FrameNo + 1) % 8;

                                    strRec = Convert.ToString(FrameNo) + "1H|\\^&||||||||||P|1" + ((char)13).ToString() + ((char)3).ToString();
                                    CheckSum(strRec);
                                    sp.Write(((char)2).ToString() + strRec + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                                    
                                    H_Rec = true;
                                    continue;
                                }
                                if (P_Rec == false)
                                {
                                    FrameNo = (FrameNo + 1) % 8;
                                    strRec = Convert.ToString(FrameNo) + "P|1|" + LI_QPatientID.ToString().Trim() + "|" + LI_QPatientID.ToString().Trim() + "|||^" + PatientName.Trim() + "^" + ((char)13).ToString() + ((char)3).ToString();
                                    CheckSum(strRec);
                                    sp.Write(((char)2).ToString() + strRec + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                                    
                                    P_Rec = true;
                                    continue;
                                }
                                if (O_Rec == false)
                                {
                                    FrameNo = (FrameNo + 1) % 8;
                                    for (int q = 0; q <= dt_TestRequest.Rows.Count - 1; q++)
                                    {
                                        strTestList = strTestList + "^^^" + dt_TestRequest.Rows[q]["MachineTestID"].ToString() + "\\^^^0\\";
                                    }

                                    if (strTestList != null)
                                    {
                                        strTestList = strTestList.Substring(0, strTestList.Length - 1);
                                    }

                                    strRec = "O|1|" + LI_QPatientID.ToString().Trim() + "||" + strTestList + "|R||||||||||||||||||||O" + ((char)13).ToString();// +((char)3).ToString();                                                                       
                                    strRec = (FrameNo).ToString() + strRec + ((char)3).ToString();
                                    CheckSum(strRec);
                                    sp.Write(((char)2).ToString() + strRec + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());

                                    continue;

                                }
                                if (L_Rec == false)
                                {
                                    FrameNo = (FrameNo + 1) % 8;
                                    strRec = Convert.ToString(FrameNo) + "L|1" + ((char)13).ToString() + ((char)3).ToString();
                                    CheckSum(strRec);
                                    sp.Write(((char)2).ToString() + strRec + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                                    
                                    L_Rec = true;
                                    continue;
                                }
                                if (L_Rec == true)
                                {
                                    sp.Write(((char)4).ToString());
                                    
                                    H_Rec = false;
                                    P_Rec = false;
                                    O_Rec = false;
                                    L_Rec = false;
                                    FrameNo = 0;
                                    eot = 0;
                                    LI_QPatientID = null;
                                }
                            }
                            else
                            {
                                
                                H_Rec = false;
                                Neg_Query = false;
                                L_Rec = false;
                                FrameNo = 0;
                                eot = 0;
                                strQueryRecord = null;
                                LI_QPatientID = null;
                            }
                            #endregion//SendMethod end....
                            //SendTest(LI_QPatientID, sp);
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
            sw = File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Log_BNProspec.txt");
            sw.WriteLine(DateTime.Now.ToString() + " Q_Manip: " + ex.Message);
            sw.Close();
        }
    }

    public void SaveData(string str, MIFSerialPort sp)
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
                        case "P":
                            LI_InterfaceStatus = 2;
                            break;
                        case "O":
                            LI_InterfaceStatus = 3;
                            parray = sarray[j].Split('|');
                            parray = parray[2].ToString().Split('^');
                            objMachineOutput.LIMO_LabID = parray[0].ToString().Trim();
                            LI_DispPatientID = parray[0].ToString();
                            break;
                        case "R":
                            LI_InterfaceStatus = 5;
                            warray = sarray[j].Split('|');
                            tarray = warray[2].ToString().Split('^');
                            tarray = tarray[3].ToString().Split('/');
                            objMachineOutput.LIMT_TestID = tarray[0].ToString();
                            objMachineOutput.LIMO_Results = warray[3].ToString();
                            objMachineOutput.LIMO_Alarm = warray[6].ToString();
                            objMachineOutput.LIMM_ID = sp.MachineID ;
                            objMachineOutput.LIMM_NAME = sp.MachineName;
                            objMachineOutput.LIMM_NAME = Convert.ToString(MachineName);
                            objMachineOutput.LIMO_Direction = "BIDIRECTIONAL";
                            objMachineOutput.LIMO_CreatedDttm = String.Format("{0:MM/dd/yyyy HH:mm:ss}", DateTime.Now);
                            try
                            {
                                if (Convert.ToString(objMachineOutput.LIMO_Alarm) == "L")
                                {
                                    objMachineOutput.LIMO_Results = "<" + objMachineOutput.LIMO_Results.ToString();
                                }
                                else if (Convert.ToString(objMachineOutput.LIMO_Alarm) == "H")
                                {
                                    objMachineOutput.LIMO_Results = ">" + objMachineOutput.LIMO_Results.ToString();
                                }
                                else
                                {
                                }
                            }
                            catch (Exception ex)
                            {
                                sw = File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Log_BNProspec.txt");
                                sw.WriteLine(DateTime.Now.ToString() + " SaveData_R Record: " + ex.Message);
                                sw.Close();
                            }
                            objMachineOutput.MachineOutputManipulation(DAL.DBClient);

                            Status = true;
                            break;
                        case "Q":
                            LI_QPatientID = "";
                            LI_InterfaceStatus = 4;
                            parray = str.Split('|');
                            parray = parray[2].Split('^');
                            LI_QPatientID = parray[1].ToString().Trim();
                            LI_DispPatientID = LI_QPatientID.ToString().Trim();
                            //parray =parray
                            break;
                        case "L":
                            LI_InterfaceStatus = 6;
                            if (Convert.ToString(LI_QPatientID) == null)
                            {
                                LI_DispPatientID = objMachineOutput.LIMO_LabID.ToString();
                            }
                            break;

                        default:
                            break;
                    };
                }
            }
        }
        catch (Exception ex)
        {
            sw = File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Log_BNProspec.txt");
            sw.WriteLine(DateTime.Now.ToString() + " SaveData: " + ex.Message);
            sw.Close();


        }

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
    private int Asc(char p)
    {
        return Convert.ToInt32(((int)p).ToString());
    }

}
