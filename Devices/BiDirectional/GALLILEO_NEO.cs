using System;
using System.Data;
using System.IO.Ports;
using System.Net;

/// <summary>
/// Summary description for Class1
/// </summary>
public class GALLILEONEO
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
    //static string[] PatIDArray = null;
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
    static string[] PatIDArray = null;
    System.IO.StreamWriter sw;
    #endregion

    public GALLILEONEO(MIFSerialPort sp)
    {
        
    }
    // System.IO.StreamWriter sw;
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
                        SaveData(LI_SaveString,sp);
                        strDataReceived = null;
                        LI_SaveString = null;
                        break;
                    case (char)21:
                        
                        break;
                    case (char)6:
                        string str = "";

                        //sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Galilio_send" + string.Format("{0:MMyyyy}", System.DateTime.Now) + ".txt");
                        //sw.WriteLine(string.Format("{0:ddMMyyyy hhmmss tt}", System.DateTime.Now) + " : Gal : " + ((char)6).ToString());
                        //sw.Close();
                        string strDataTime = string.Format("{0:yyyyMMddhhmmss}", System.DateTime.Now);
                        //string.Format("0:yyyyMMddhhmmss}", System.DateTime.Now);



                        if (LI_QPatientID != null)
                        {
                            // eot = 1;
                            DataTable dtTestReq;
                            string strTestList = null;
                            //objDAL = new DAL();

                            try
                            {
                                if (eot == 1 && LI_QPatientID != null)
                                {

                                    str = "1H|\\^&|||AURORA|||||BBX    |||1394-97-02|" + strDataTime;
                                    //str = "1H|\\^&|||LIS|||||GALILEO|||1394-97-02|20111215093228";
                                    CheckSum(str);
                                    sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());

                                    //CheckSum(str);
                                    //sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                                    eot = 2;
                                    
                                }
                                else if (eot == 2)
                                {
                                    //  str = "2P|1" + ((char)13).ToString() + ((char)3).ToString();
                                    //str = "2P|1||||Medi^Interface||19610619|M" + ((char)13).ToString() + ((char)3).ToString();
                                    str = "2P|1||||arunraj||19830710|M";

                                    CheckSum(str);
                                    sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                                
                                    eot = 3;
                                }
                                else if (eot == 3)
                                {
                                    //dtTestReq = new DataTable();
                                    //dtTestReq = objDAL.getDataTable("Select distinct LIMT_TESTID as MACHINETESTID,Mpat_PatientName_nm as NAME,Mpat_AgeInYears_nbr as AGE from V_LI_TOTAL_TEST4PAT where LIMM_ID='" + Convert.ToInt32(clsInterfaceEnum.enumInterface.CA500).ToString() + "' and Barcode='" + LI_QPatientID.ToString().Trim() + "' and LIMT_isCalculated=0 and Limt_IsActive=1", Convert.ToInt32(DAL.DBVal.Sqlserver));

                                    //if (dtTestReq.Rows.Count > 0)
                                    //{
                                    //    strTestList = "";
                                    //    for (int k = 0; k <= dtTestReq.Rows.Count - 1; k++)
                                    //    {
                                    //        strTestList = strTestList + "^^^" + dtTestReq.Rows[k]["MachineTestID"].ToString() + "^^100\\";
                                    //    }
                                    //    if (strTestList != null)
                                    //    {
                                    //        strTestList = strTestList.Substring(0, strTestList.Length - 1);
                                    //    }
                                    //   // str = "3O|1|" + LI_RackAndTubePostion + "^" + LI_QPatientID.Trim() + "^C||" + strTestList + "|R|20110329211501|||||N" + ((char)13).ToString() + ((char)3).ToString();
                                    //    CheckSum(str);
                                    //    sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                                    //    eot = 4;
                                    //}
                                    //else
                                    //{
                                    //   // str = "3O|1|" + LI_RackAndTubePostion + "^" + LI_QPatientID.Trim() + "^C||" + strTestList + "|R|20110329211501|||||N" + ((char)13).ToString() + ((char)3).ToString();

                                    //    CheckSum(str);
                                    //    sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                                    //    eot = 4;
                                    //}
                                    PatIDArray = LI_QPatientID.Split('\\');
                                    //str = "3O|1|" + PatIDArray[0].ToString() + "^||^^^ABDLONG2|R|20111215095823|||||||||P||||||||||F||||" + ((char)13).ToString() + ((char)3).ToString();
                                    //str = "3O|1|" + PatIDArray[0].ToString() + "^||^^^ABDLONG2|R|20111215095823|||||||||P||||||||||O||||";
                                    str = "3O|1|" + PatIDArray[0].ToString() + "^||^^^PHENO16|R|" + strDataTime + "|||||||||P||||||||||O||||";
                                    CheckSum(str);
                                    sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                                    
                                    eot = 4;
                                }
                                else if (eot == 4)
                                {
                                    eot = 5;
                                    //str = "4L|1|N" + ((char)13).ToString() + ((char)3).ToString();
                                    str = "4L|1|N";
                                    CheckSum(str);
                                    sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                                    eot = 5;
                                }
                                else if (eot == 5)
                                {
                                    sp.Write(((char)4).ToString() + ((char)3).ToString());
                                    eot = 0;
                                }
                            }
                            catch (Exception ex)
                            {

                                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_Log" + string.Format("{0:MMyyyy}", System.DateTime.Now) + ".txt");
                                sw.WriteLine(string.Format("{0:ddMMyyyy hhmmss tt}", System.DateTime.Now) + " : Query : " + ex.Message);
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
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_Log" + string.Format("{0:MMyyyy}", System.DateTime.Now) + ".txt");
            sw.WriteLine(string.Format("{0:ddMMyyyy hhmmss tt}", System.DateTime.Now) + " : Query : " + ex.Message);
            sw.Close();
        }
    }
    public void SaveData(string str,MIFSerialPort sp)
    {

        string[] parray = new string[] { };
        string[] warray = new string[] { };
        string[] sarray = new string[] { };
        string[] tarray = new string[] { };
        string SplitStr = null;

        try
        {
            str = str.Replace('!', ' ');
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
                            //   tarray = tarray[3].ToString().Split('/');
                            objMachineOutput.LIMM_NAME = sp.MachineName;
                            objMachineOutput.LIMT_TestID = tarray[3].ToString();
                            objMachineOutput.LIMO_Results = warray[3].ToString().Replace('^', ' ').ToString().Trim();
                            objMachineOutput.LIMO_Alarm = warray[6].ToString();
                            objMachineOutput.LIMO_Direction = "BIDIRECTIONAL";
                            objMachineOutput.LIMM_ID = sp.MachineID;
                            objMachineOutput.LIMO_CreatedDttm = String.Format("{0:MM/dd/yyyy HH:mm:ss}", DateTime.Now);

                            objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                            //if (objMachineOutput.LIMO_LabID.Contains("-"))
                            //{
                            //    objMachineOutput.MachineOutputManipulation("INSERT_IP");
                            //}
                            //else
                            //{
                            //    objMachineOutput.LIMM_ID = Convert.ToInt32(clsInterfaceEnum.enumInterface.Galileo_T);
                            //    objMachineOutput.MachineOutputManipulation("INSERT_OP");
                            //}
                            sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;
                            break;
                        case "Q":
                            LI_InterfaceStatus = 4;
                            LI_QPatientID = "";
                            parray = str.Split('|');
                            // parray = parray[14].Split('^');
                            LI_QPatientID = parray[2].ToString().Trim();
                            LI_DispPatientID = LI_QPatientID.ToString().Trim();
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
        }
    }
    public void SendTest(SerialPort sp, string strPatientid)
    {

        string str;
        string strTestList = null;
        string PatientName = null;
        string sex = null;
        objDAL = new DAL();
        int frameNumber = 1;
        string tempOrderID = null;
        string LabNo = null;
        string Location = null;
        string tblLocation = null;
        try
        {

            string strDataTime = string.Format("{0:yyyyMMddhhmmss}", System.DateTime.Now);
            //dtTestReq = new DataTable();
            //dtTestReq = new DataTable();
            //if (strPatientid.Contains("-") == true)
            //{
            //    string[] strPatID = new string[] { };
            //    strPatID = strPatientid.Split('-');

            //    Location = strPatientid.Substring(strPatientid.IndexOf('-') + 1, 1);
            //    tempOrderID = strPatID[1].Substring(1, strPatID[1].Length - 1);
            //    if (Location == "M")
            //    {
            //        tblLocation = "2";
            //    }
            //    else if (Location == "O")
            //    {
            //        tblLocation = "1";
            //    }
            //    else if (Location == "I")
            //    {
            //        tblLocation = "3";
            //    }
            //    dtTestReq = objDAL.getDataTable("Select Distinct LIMT_TestID as MachineTestID,LabNo,Name,Age,Sex from V_LI_Total_Tests where Limm_ID='" + Convert.ToInt32(clsInterfaceEnum.enumInterface.HitachiE170).ToString() + "' and Barcode='" + strPatientid.ToString().Trim() + "' and OrderId='" + tempOrderID + "'and Limt_IsActive=1 and Location='" + tblLocation + "' and limt_Iscalculated=0 ", Convert.ToInt32(DAL.DBVal.Sqlserver));
            //}
            //else
            //{
            //    dtTestReq = objDAL.getDataTable("SELECT Distinct PATIENTNAME AS NAME,SEX,MACHINE_TESTID AS MACHINETESTID from VW_LI_TEST_REQ where sinid='" + strPatientid.ToString().Trim() + "' AND MACHINE_ID='" + Convert.ToInt32(clsInterfaceEnum.enumInterface.HitachiE170_T).ToString() + "'", Convert.ToInt32(DAL.DBVal.Oracle));
            //}
            // dtTestReq = objDAL.getDataTable("Select Distinct LIMT_TestID as MachineTestID,LabNo,Name,Age,Sex from V_LI_Total_Tests where Limm_ID='" + Convert.ToInt32(clsInterfaceEnum.enumInterface.HitachiE170).ToString() + "' and Barcode='" + strPatientid.ToString().Trim() + "' and OrderId='" + tempOrderID + "'and Limt_IsActive=1 and Location='" + tblLocation + "' and limt_Iscalculated=0 ", Convert.ToInt32(DAL.DBVal.Sqlserver));
            //if (dtTestReq.Rows.Count > 0)
            //{
            //    //H|\^&|||BBX|||||AURORA|||1394-97-02|20080121134010
            //P|1||||Smith^Peter||19610619|M
            //O|1|9004521^||^^^ABDLANG|R|20080114143721|||||||||S||||||||||F||||
            //L|1|N



            sp.Write(((char)5).ToString());
            System.Threading.Thread.Sleep(500);
            str = "1H|\\^&|||AURORA|||||BBX|||1394-97-02|" + strDataTime;
            // str = "1H|\\^&||||||||GALILEO|||1394-97-02|20111215093228";
            CheckSum(str);
            sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
            System.Threading.Thread.Sleep(500);
            eot = 2;
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Galilio_send" + string.Format("{0:MMyyyy}", System.DateTime.Now) + ".txt");
            sw.WriteLine(string.Format("{0:ddMMyyyy hhmmss tt}", System.DateTime.Now) + " : " + str);
            sw.Close();
            str = "2P|1||||arunraj||19830710|M";

            CheckSum(str);
            sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Galilio_send" + string.Format("{0:MMyyyy}", System.DateTime.Now) + ".txt");
            sw.WriteLine(string.Format("{0:ddMMyyyy hhmmss tt}", System.DateTime.Now) + " : " + str);
            sw.Close();
            System.Threading.Thread.Sleep(500);

            //str = "3O|1|" + PatIDArray[0].ToString() + "^||^^^ABDLONG2|R|20111215095823|||||||||P||||||||||F||||" + ((char)13).ToString() + ((char)3).ToString();
            //str = "3O|1|" + PatIDArray[0].ToString() + "^||^^^ABDLONG2|R|20111215095823|||||||||P||||||||||O||||";
            str = "3O|1|123456^||^^^PHENO16|R|" + strDataTime + "|||||||||P||||||||||O||||";
            CheckSum(str);
            sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Galilio_send" + string.Format("{0:MMyyyy}", System.DateTime.Now) + ".txt");
            sw.WriteLine(string.Format("{0:ddMMyyyy hhmmss tt}", System.DateTime.Now) + " : " + str);
            sw.Close();
            eot = 4;
            System.Threading.Thread.Sleep(500);
            //str = "4L|1|N" + ((char)13).ToString() + ((char)3).ToString();
            str = "4L|1|N";
            CheckSum(str);
            sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
            eot = 5;
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Galilio_send" + string.Format("{0:MMyyyy}", System.DateTime.Now) + ".txt");
            sw.WriteLine(string.Format("{0:ddMMyyyy hhmmss tt}", System.DateTime.Now) + " : " + str);
            System.Threading.Thread.Sleep(500);
            sp.Write(((char)4).ToString());
            eot = 0;


















            //str = (frameNumber).ToString() + "H|\\^&|||BBX|||||AURORA|||1394-97-02|20080121134010" + ((char)13).ToString() + ((char)3).ToString();

            //str = (frameNumber).ToString() + "H|\\^&|||AURORA|||||BBX|||1394-97-02|20111211134010" + ((char)13).ToString() + ((char)3).ToString();
            //    CheckSum(str);
            //    sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
            //    System.Threading.Thread.Sleep(200);

            //    sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Galilio_send" + string.Format("{0:MMyyyy}", System.DateTime.Now) + ".txt");
            //    sw.WriteLine(string.Format("{0:ddMMyyyy hhmmss tt}", System.DateTime.Now) + " : " + str);
            //    sw.Close();

            //    PatientName = "mediinterface";
            //    if (PatientName.Length > 30)
            //    {
            //        PatientName = PatientName.Substring(0, 30);
            //    }
            //    sex = "Male";
            //    sex = sex.Substring(0, 1);
            //    // sex = "M";
            //    frameNumber = (frameNumber + 1) % 8;
            //    str = (frameNumber).ToString() + "P|1||||^" + PatientName.ToString().Trim() + "||19610619|" + sex.ToString().ToUpper() + ((char)13).ToString() + ((char)3).ToString();
            //    CheckSum(str);
            //    sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
            //    System.Threading.Thread.Sleep(200);

            //    sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Galilio_send" + string.Format("{0:MMyyyy}", System.DateTime.Now) + ".txt");
            //    sw.WriteLine(string.Format("{0:ddMMyyyy hhmmss tt}", System.DateTime.Now) + " : " + str);
            //    sw.Close();

            //    //for (int k = 0; k <= dtTestReq.Rows.Count - 1; k++)
            //    //{
            //    //    strTestList = strTestList + "^^^" + dtTestReq.Rows[k]["MachineTestID"].ToString() + "^1\\";
            //    //}
            //    //if (strTestList != null)
            //    //{
            //    //    strTestList = strTestList.Substring(0, strTestList.Length - 1);
            //    //}
            //    frameNumber = (frameNumber + 1) % 8;
            //    //O|1|9004521^||^^^ABDLANG|R|20080114143721|||||||||S||||||||||F||||
            //    str = (frameNumber).ToString() + "O|1|" + strPatientid + "^||^^^ABDLANG|R||||||||||S||||||||||O||||" + ((char)13).ToString() + ((char)3).ToString();
            //    CheckSum(str);
            //    sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
            //    System.Threading.Thread.Sleep(500);

            //    sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Galilio_send" + string.Format("{0:MMyyyy}", System.DateTime.Now) + ".txt");
            //    sw.WriteLine(string.Format("{0:ddMMyyyy hhmmss tt}", System.DateTime.Now) + " : " + str);
            //    sw.Close();

            //    frameNumber = (frameNumber + 1) % 8;
            //    str = "3L|1|N" + ((char)13).ToString() + ((char)3).ToString();
            //    CheckSum(str);
            //    sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
            //    System.Threading.Thread.Sleep(500);

            //    sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Galilio_send" + string.Format("{0:MMyyyy}", System.DateTime.Now) + ".txt");
            //    sw.WriteLine(string.Format("{0:ddMMyyyy hhmmss tt}", System.DateTime.Now) + " : " + str);
            //    sw.Close();

            //    sp.Write(((char)4).ToString());
            //    eot = 0;
            //    str = "";
            //    LI_QPatientID = null;
            //    LI_InterfaceStatus = 4;
            //    //}
            //    //else
            //    //{
            //    //    sp.Write(((char)4).ToString());
            //    //    LI_QPatientID = null;
            //    //    eot = 0;
            //    //    str = "";
            //    //}

        }
        catch (Exception ex)
        {
        }
    }
    private int Asc(char p)
    {
        return Convert.ToInt32(((int)p).ToString());
    }
}