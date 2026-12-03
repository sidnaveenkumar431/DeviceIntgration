using System;
using System.Collections.Generic;
using System.Text;
using System.IO.Ports;
using System.Net;
using System.IO;
using System.Configuration;
using System.Net.Sockets;
using System.Data;
using System.Threading;
using System.Windows.Forms;

class COBAS_6500
{
    #region Veriable Declaration
    static string strDataReceived = null;
    static string strETBstring = null;
    static string QPatientID = null;
    static string RPatientID = null;
    static string strSaveString = null;
    static int eot = 0;
    char sendChar = '0';
    long CheckSumValue;
    int intStatus = 0;
    string strDispPatientid = null;
    public string Rackid = null;
    public string PositionNo = null;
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
    string logmid;
#endregion

    #region Declaration
    int AckCheck = 0;
    int EnqCheck = 0;
    int Commstatus = 0;
    bool CommandUpdate = false;
    System.IO.StreamWriter sw;
    public int LI_AckCheck
    {
        set
        {
            AckCheck = value;
        }
        get
        {
            return AckCheck;
        }
    }
    public int LI_EnqCheck
    {
        set
        {
            EnqCheck = value;
        }
        get
        {
            return EnqCheck;
        }
    }
    public int LI_CommStatus
    {
        set
        {
            Commstatus = value;
        }
        get
        {
            return Commstatus;
        }
    }
    int TestIDLoop = 0;
    int intResultType = 0;
    string OrderString;
    StringBuilder sb;
    int frameNumber = 0;
    MIFServer objSpTemp = new MIFServer();
    //Timer tmrAdvia;
    int intIsDataArriving = 0;
    ClsMachineoutput objMachineOutput = new ClsMachineoutput();

    #endregion
    System.Windows.Forms.Timer tmrAdvia;
    public COBAS_6500(MIFServer sp)
    {
        //tmrAdvia = new System.Windows.Forms.Timer();
        //tmrAdvia.Tick += objTimer_Tick;
        //tmrAdvia.Enabled = true;
        //tmrAdvia.Interval = 15000;
        //objSpTemp = sp;
  
    }

    private void objTimer_Tick(object sender, EventArgs e)
    {
        try
        {
           //objSpTemp.Write(((char)5).ToString());
           System.Threading.Thread.Sleep(500);
           sendpat(objSpTemp);
            //    if (intIsDataArriving > 4)
            //    {
            //        objSpTemp.Write(((char)5).ToString());
            //        System.Threading.Thread.Sleep(2000);
            //        objSpTemp.Write(((char)4).ToString());
            //        intIsDataArriving = 0;
            //    }

            //    intIsDataArriving = intIsDataArriving + 1;
        }
        catch (Exception ex)
        {
            //try
            //{
            //    if (objSpTemp.IsOpen)
            //    {
            //        objSpTemp.Close();
            //    }

            //    objSpTemp.Open();

            //    sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Port_Reopen.txt");
            //    sw.WriteLine(DateTime.Now.ToString() + ":" + objSpTemp.PortName + ":" + objMachineOutput.LIMM_NAME + " :Port OPen Success");
            //    sw.Close();
            //}
            //catch (Exception excp)
            //{
            //    sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Timer_Fail.txt");
            //    sw.WriteLine(DateTime.Now.ToString() + ":" + objSpTemp.PortName + ":" + objMachineOutput.LIMM_NAME + ":" + excp.Message);
            //    sw.Close();
            //}

            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\_Error.txt");
            sw.WriteLine(DateTime.Now.ToString() + ":" + ex.Message);
            sw.Close();
        }
    }

    public void sendpat(MIFServer sp)
    {
        //[STX]1H|\^&||||||||||P|1[CR]Q|0|||NEXT_PATIENT||||||||F[CR]L|1|F[CR][ETX]D9[CR][LF]
        string str;
        int frameNumber = 0;
        frameNumber = (frameNumber + 1) % 8;
        str = @"1H|\^&|" + ((char)13).ToString();
        str = str + "Q||||ALL_PATIENT||||||||F" + ((char)13).ToString();
        str = str + "L||F" + ((char)13).ToString()+((char)3).ToString();
        //   str = Convert.ToString(frameNumber) + "H|\\^&|" + ((char)13).ToString() + ((char)3).ToString();
        CheckSum(str);
        sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
        System.Threading.Thread.Sleep(500);
        
       
        

        //frameNumber = (frameNumber + 1) % 8;
        //str = Convert.ToString(frameNumber) + "Q||||ALL_PATIENTS^-||||||||F|" + ((char)13).ToString() + ((char)3).ToString();
        //CheckSum(str);
        //sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
        //System.Threading.Thread.Sleep(500);


        //frameNumber = (frameNumber + 1) % 8;
        //str = Convert.ToString(frameNumber) + "L||F|" + ((char)13).ToString() + ((char)3).ToString();
        //CheckSum(str);
        //sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
        //System.Threading.Thread.Sleep(500);
    }
    public void QueryManipulation(string strReceived, MIFServer sp)
    {
        char chrReceive;

        try
        {
            intIsDataArriving = 0;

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
                    case (char)23:
                        LI_ETBstring = strDataReceived.Substring(1, strDataReceived.Length - 1);
                        LI_SaveString = LI_SaveString + LI_ETBstring;
                        LI_ETBstring = null;
                        strDataReceived = null;
                        break;
                    case (char)3:

                        LI_ETBstring = strDataReceived.Substring(1, strDataReceived.Length - 1);
                        LI_SaveString = LI_SaveString + LI_ETBstring;
                        SaveData(LI_SaveString, sp);
                        
                        strDataReceived = null;
                        strDataReceived = null;
                        LI_SaveString = null;

                        sp.Write(((char)6).ToString());
                       // sp.Write(((char)5).ToString());
                        break;
                    case (char)21:
                        
                        break;
                    case (char)4:
                        if ((LI_QPatientID) != null)
                        {
                            sp.Write(((char)5).ToString());
                            eot = 1;
                        }
                        break;
                    case (char)6:
                        //sp.Write(((char)4).ToString());
                        string str;
                        string Macid = ConfigurationManager.AppSettings["MachineID"].ToString();
                        if ((LI_QPatientID) != null)
                        {
                            DataTable DtOrder = new DataTable();

                            try
                            {
                                QueryCalling QC = new QueryCalling();
                                DtOrder = QC.GetPatientInfo(Macid, LI_QPatientID, DAL.DBClient);

                                if (DtOrder.Rows.Count > 0)
                                {
                                   
                                        switch (eot)
                                        {
                                            case 1: // Header Record
                                                frameNumber = 1;
                                                
                                                str = Convert.ToString(frameNumber) + @"H|\^&||||Host-01|||||||P|LIS2-A2|20120202143800" + ((char)13).ToString() + ((char)3).ToString();
                                                CheckSum(str);
                                                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());

                                                eot++;
                                                break;
                              
                                            case 2: // Order Recrod
                                                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\eotOrder.txt");
                                sw.WriteLine(DateTime.Now.ToString() + "eot : " + eot);
                                sw.Close(); 
                                string datetime = DateTime.Now.ToString("yyyyMMddhhmmss");
                                                    sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\eot1.txt");
                                                    sw.WriteLine(DateTime.Now.ToString() + "eot : " + eot);
                                                    sw.Close();
                                                    frameNumber = (frameNumber + 1) % 8;
                                                    //20120508115956
                                                    str = Convert.ToString(frameNumber) + @"O|1|" + LI_QPatientID + @"|" + Rackid + @"^" + PositionNo + @"^Service^SAMPLE|CM|R||||||N|||" + datetime + @"|||||||||||Q" + ((char)13).ToString() + ((char)3).ToString();
                                                    CheckSum(str);
                                                    sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                                                
                                                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Order.txt");
                                sw.WriteLine(DateTime.Now.ToString() + "Order : " + str);
                                sw.Close();   
                                                eot++;
                                                 sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\eotorder1.txt");
                                sw.WriteLine(DateTime.Now.ToString() + "eot : " + eot);
                                sw.Close();   
                                                break;
                                            case 3: // Termination Record
                                                frameNumber = (frameNumber + 1) % 8;
                                                str = Convert.ToString(frameNumber) + @"L|1|N" + ((char)13).ToString() + ((char)3).ToString();
                                                CheckSum(str);
                                                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                                                eot++;
                                                break;
                                            case 4: // 
                                                sp.Write(((char)4).ToString());
                                                eot = 0;
                                                LI_QPatientID = null;
                                                break;
                                        }
                                   
                                }
                                else
                                {
                                    switch (eot)
                                    {
                                        case 1: // Header Record
                                            frameNumber = 1;

                                            str = Convert.ToString(frameNumber) + @"H|\^&||||Host-01|||||||P|LIS2-A2|20120202143800" + ((char)13).ToString() + ((char)3).ToString();
                                            CheckSum(str);
                                            sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());

                                            eot++;
                                            break;

                                        case 2: // Order Recrod
                                            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\eotOrder.txt");
                                            sw.WriteLine(DateTime.Now.ToString() + "eot : " + eot);
                                            sw.Close();
                                            string datetime = DateTime.Now.ToString("yyyyMMddhhmmss");
                                            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\eot1.txt");
                                            sw.WriteLine(DateTime.Now.ToString() + "eot : " + eot);
                                            sw.Close();
                                            frameNumber = (frameNumber + 1) % 8;
                                            //20120508115956
                                            str = Convert.ToString(frameNumber) + @"O|1|" + LI_QPatientID + @"|" + Rackid + @"^" + PositionNo + @"^Service^SAMPLE|CM|R||||||N|||" + datetime + @"|||||||||||Q" + ((char)13).ToString() + ((char)3).ToString();
                                            CheckSum(str);
                                            sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());

                                            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Order.txt");
                                            sw.WriteLine(DateTime.Now.ToString() + "Order : " + str);
                                            sw.Close();
                                            eot++;
                                            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\eotorder1.txt");
                                            sw.WriteLine(DateTime.Now.ToString() + "eot : " + eot);
                                            sw.Close();
                                            break;
                                        case 3: // Termination Record
                                            frameNumber = (frameNumber + 1) % 8;
                                            str = Convert.ToString(frameNumber) + @"L|1|N" + ((char)13).ToString() + ((char)3).ToString();
                                            CheckSum(str);
                                            sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                                            eot++;
                                            break;
                                        case 4: // 
                                            sp.Write(((char)4).ToString());
                                            eot = 0;
                                            LI_QPatientID = null;
                                            break;
                                    }
                                }
                            }
                            catch (Exception excp)
                            {
                                

                                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Cobas_6500QueryCallingError.txt");
                                sw.WriteLine(DateTime.Now.ToString() + "QueryMan()" + excp.Message);
                                sw.Close();
                            }

                      
                            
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
            StreamWriter sw;
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Cobas6000_Error.txt");
            sw.WriteLine(DateTime.Now.ToString() + "QueryManip()" + ex.Message);
            sw.Close();
        }
    }

    public void CheckSum(string st)
    {
        int x;
        x = 0;
        int y;
        y = 0;
        try
        {
            for (int i = 0; i <= st.Length - 1; i++)
            {
                x = x + Asc(Convert.ToChar(st.Substring(i, 1).ToString()));
            }
            y = y + (x % 256);
            CheckSumValue = y;
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\CheckSum_Ions_Error.txt");
            sw.WriteLine(DateTime.Now + " : CheckSum : " + ex.Message);
            sw.Close();
        }
    }
    private int Asc(char p)
    {
        return Convert.ToInt32(((int)p).ToString());
    }
    public void SaveData(string str, MIFServer sp)
    {

       
        string[] parray = new string[] { };
        string[] warray = new string[] { };
        string[] sarray = new string[] { };
        string[] tarray = new string[] { };
        string[] rarray = new string[] { };


        string recChr;
        try
        {
            recChr = str.Substring(0, 1);
            
            switch (recChr)
            {
                case "O":
                   
                    parray = str.Split('|');
                    objMachineOutput.LIMO_LabID = parray[2].ToString().Trim();
                    LI_DispPatientID = objMachineOutput.LIMO_LabID;
                   break;
                case "R":
                    warray = str.Split('|');
                    tarray = warray[2].Split('^');
                    parray = warray[3].Split('^');
                    objMachineOutput.LIMT_TestID = tarray[1];
                    objMachineOutput.LIMM_ID = ConfigurationManager.AppSettings["MachineID"].ToString();
                    objMachineOutput.LIMM_NAME = ConfigurationManager.AppSettings["MachineName"].ToString();
                    if (objMachineOutput.LIMT_TestID == "WBC" || objMachineOutput.LIMT_TestID == "SEC" || objMachineOutput.LIMT_TestID == "RBC" || objMachineOutput.LIMT_TestID == "Others")
                    {
                        rarray = parray[1].Split('/');
                        objMachineOutput.LIMO_Results = rarray[0].ToString().Trim();
                    }
                    else
                    {
                        objMachineOutput.LIMO_Results = parray[0].ToString();
                    }


                    if (objMachineOutput.LIMO_Results == "neg")
                    {
                       objMachineOutput.LIMO_Results = "Absent";
                    }
                    if (objMachineOutput.LIMO_Results == "pos")
                    {
                        objMachineOutput.LIMO_Results = "Present";
                    }
                    objMachineOutput.LIMO_Alarm = warray[8];
                    objMachineOutput.LIMO_CreatedDttm = String.Format("{0:MM/dd/yyyy HH:mm:ss}", DateTime.Now);
                    objMachineOutput.LIMO_CreatedBy = "Admin";
                    objMachineOutput.LIMO_Direction = "UNI-DIRECTIONAL";
                    objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                    sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;
                    break;
                case "Q":
                    //Q|1|^123456^05^1
                    parray = str.Split('|');
                    tarray = parray[2].ToString().Split('^');
                    LI_QPatientID = tarray[1].ToString().Trim();
                    Rackid = tarray[2].ToString().Trim();
                    rarray = tarray[3].ToString().Split('\r');
                    PositionNo = rarray[0].ToString().Trim();
                    sp.DisplayString = "Query Received :" + LI_QPatientID + ":";
                    break;
                case "C":
                    break;
                default:
                    break;
            };
          
        }
        catch (Exception ex)
        {
            StreamWriter sw;
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Cobas6500_Error.txt");
            sw.WriteLine(DateTime.Now.ToString() + " SaveData " + ex.Message);
            sw.Close();
        }
    }
   
}