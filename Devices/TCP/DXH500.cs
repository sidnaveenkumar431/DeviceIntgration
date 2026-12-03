using System;
using System.Data;
using System.IO.Ports;
using System.Net;
using System.Windows.Forms;
using System.IO;
using System.Text;

class DXH500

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
    string MachineID;
    System.IO.StreamWriter sw;

   // Timer tmrResponse;
    static int flag = 0;

        public static int Flag
        {
            get { return DXH500.flag; }
            set { DXH500.flag = value; }
        }
        //SerialPort objSpTemp = new SerialPort();
        //Timer tmrAdvia;
        int intIsDataArriving = 0;
        MIFServer objSpTemp = new MIFServer();

        public DXH500(MIFServer sp)
        {
            //tmrResponse = new Timer();
            //tmrResponse.Tick += objTimer_Tick;
            //tmrResponse.Enabled = true;
            //tmrResponse.Interval = 10000;
            //objSpTemp = sp;
//            intIsDataArriving = 2;
        }


        private void objTimer_Tick(object sender, EventArgs e)
        {
            try
            {
                if (intIsDataArriving ==0)
                {
//                    tmrResponse.Enabled = false;
//                    SendTest(objSpTemp);
//                    tmrResponse.Enabled = true;
//                  //  StartComm(objSpTemp);
////                    intIsDataArriving = 0;
                }
            }
            catch (Exception ex)
            {

            }
        }
        public void StartComm(MIFServer sp)
        {
            sp.Write(((char)5).ToString());
        }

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
    DAL objDAL;
    int flag1 = 0;
    public void QueryManipulation(string strReceived, MIFServer sp)
    {
        intIsDataArriving = 1;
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
                    case (char)3:
                        sp.Write(((char)6).ToString());
                        LI_ETBstring = strDataReceived.Substring(1, strDataReceived.Length - 1);
                        LI_SaveString = LI_SaveString + LI_ETBstring;
                        SaveData(LI_SaveString,sp);
                        strDataReceived = null;
                        LI_SaveString = null;
                        break;
                    case (char)4:

                        if ((LI_QPatientID) != null)
                        {
                           
                        }
                        break;

                    case (char)6:
                        if ((eot == 1) && (LI_QPatientID != null))
                        {
                            SendTest(sp);
                            eot = 0;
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
        }
        intIsDataArriving = 0;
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
    string macid = "";
    public void SendTest(MIFServer sp)
    {
      string  strPatientid = "";
        DataTable dtTestReq;
        int frameNumber;
        string str;
        int testCount = 1;
        try
        {
            string limm_id = "";
            string PatientName = null;
            string PatientAge = null;
            string PatientSex = null;
            string PatientID = null;
            string PatientDOB = null;
            string MachineTestId = null;
            string Title = null;
            string docTitle = null;
            int retic = 0;
            string DOCTORID = null;
            string DOCTORNAME = null;
            string[] strName = new string[] { };
            string[] docName = new string[] { };
            string Test = "";
            string srtestlist="";
            int isRetic = 0;
            int isDiff = 0;
             macid = sp.MachineID;
            DAL ObjDal = new DAL();
            DataTable dt = new DataTable();
            StringBuilder sb = new StringBuilder();
           
            sb.Append("Select distinct SampleNo from VW_LI_TOTALTEST4PATIENTS where LIMT_IsActive=1 and LIMT_isCalculated=0 ");
            sb.Append(" and   LIMM_ID='"+ macid+"' and sampleno not in(select SampleNo from li_uploaddetails )");
           dt= ObjDal.ExecuteReader(sb.ToString());
          
            if(dt.Rows.Count>0)
            {
                sp.Write(((char)5).ToString());
                System.Threading.Thread.Sleep(200);
           for (int j = 0; j < dt.Rows.Count; j++)
           {
              // limm_id = dt.Rows[j]["limm_id"].ToString();
               LI_QPatientID = dt.Rows[j]["SampleNo"].ToString();
               strPatientid = LI_QPatientID;
               ObjDal = new DAL();
               QueryCalling QC = new QueryCalling();
               sb = new StringBuilder();
               sb.Append("Select distinct Name,Age,DOB,Sex,MRN PatientID,LIMT_TESTID MachineTestID  from VW_LI_TOTALTEST4PATIENTS ");
               sb.Append("where LIMT_IsActive=1 and LIMT_isCalculated=0  and   LIMM_ID='" + macid + "' and sampleno='" + LI_QPatientID + "'");
               dtTestReq = ObjDal.ExecuteReader(sb.ToString());

              
               frameNumber = 1;
               if (dtTestReq.Rows.Count > 0)
               {
                   for (int i = 0; i < dtTestReq.Rows.Count; i++)
                   {
                       srtestlist += dtTestReq.Rows[i]["MachineTestID"].ToString();

                       if (dtTestReq.Rows[i]["MachineTestID"].ToString().Trim().Contains("EO"))
                       {
                           isDiff = 1;


                       }

                       else if (dtTestReq.Rows[i]["MachineTestID"].ToString().Trim().Contains("RET"))
                       {
                           isRetic = 1;
                           //continue;
                       }
                       else
                       {
                       }

                   }
                   string datee = DateTime.Now.ToString("yyyyMMddhhmmss");
                   string[] test = new string[] { };
                   string Firstname = "";
                   string Secondname = "";
                  
                   str = Convert.ToString(frameNumber) + "H|\\!~||||||||||P|LIS2-A2|20161013205512" + ((char)13).ToString() + ((char)3).ToString();
                 
                   sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Send_test.txt");
                   sw.WriteLine(DateTime.Now.ToString() + strPatientid + " : " + str);
                   sw.Close();

                   CheckSum(str);
                   sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                   System.Threading.Thread.Sleep(200);
                   
                   test = dtTestReq.Rows[0]["Name"].ToString().Split(' ');
                  // PatientName = dtTestReq.Rows[0]["Name"].ToString().Replace(" ", "!");
                   for (int k = 0; k < test.Length; k++)
                   {

                        Firstname = test[0].ToString();
                        Secondname = test[1].ToString();

                   }
                       // PatientName = dtTestReq.Rows[0]["Name"].ToString().Trim();
                   if (Secondname != "")
                   {
                       PatientName = Secondname + "!" + Firstname;
                   }
                   else
                   {
                       PatientName = "!" + Firstname;
                   }
                       if (PatientName.Length > 30)
                       {
                           PatientName = PatientName.Substring(0, 30);
                       }

                   PatientAge = dtTestReq.Rows[0]["Age"].ToString().Replace(".", " ").Replace(" ", "").Trim();
                   string dob = dtTestReq.Rows[0]["DOB"].ToString();
                   string Patient = dtTestReq.Rows[0]["PatientID"].ToString();
                   if (Patient.Length > 30)
                   {
                       Patient = PatientName.Substring(0, 30);
                   }
                  // string PatientI = dtTestReq.Rows[0]["PatientID"].ToString();
                   

                   string[] convert = new string[] { };
                   if (dob != null && dob != "")
                   {
                       PatientDOB = dtTestReq.Rows[0]["DOB"].ToString();
                      
                   }
                   else
                   {
                       PatientDOB = DateTime.Now.ToString("yyyyMMdd");
                   }

                   frameNumber = (frameNumber + 1) % 8;
                   str = Convert.ToString(frameNumber) + "P|1||" + Patient + "||" + PatientName + "||" + PatientDOB + "!" + PatientAge + "|" + dtTestReq.Rows[0]["Sex"].ToString().Replace(".", " ").Replace(" ", "").Trim().Substring(0, 1) + "|||||||||||||||||AVIVO|||||||||" + ((char)13).ToString() + ((char)3).ToString();
                
                   sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Send_test.txt");
                   sw.WriteLine(DateTime.Now.ToString() + strPatientid + " : " + str);
                   sw.Close();

                   CheckSum(str);
                   sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                   System.Threading.Thread.Sleep(500);
                

                  
                       frameNumber = (frameNumber + 1) % 8;
                      
                       str = Convert.ToString(frameNumber) + "O|1|" + strPatientid.Trim() + @"||!!!CD|||" + datee + "||||N||||WB|||||||||||||||" + ((char)13).ToString() + ((char)3).ToString();
                     
                       sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Send_test.txt");
                       sw.WriteLine(DateTime.Now.ToString() + strPatientid + " : " + str);
                       sw.Close();
                       CheckSum(str);
                       sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                   
                  
                   retic = 0;
                   isDiff = 0;
                   isRetic = 0;
                   testCount = testCount + 1;
                   Test = MachineTestId + ",";
                   LI_InterfaceStatus = 100;

                   System.Threading.Thread.Sleep(200);

                   
                   frameNumber = (frameNumber + 1) % 8;
                   str = Convert.ToString(frameNumber) + "L|1|N" + ((char)13).ToString() + ((char)3).ToString();
                   sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Send_test.txt");
                   sw.WriteLine(DateTime.Now.ToString() + strPatientid + " : " + str);
                   sw.Close();
                   CheckSum(str);
                   sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                   System.Threading.Thread.Sleep(200);
                   sp.Write(((char)4).ToString());
                  
                    ObjDal = new DAL();
                  
                  sb = new StringBuilder();

                   sb.Append("insert into li_uploaddetails(limm_id,sampleno,createddttm) ");
                   sb.Append(" values ('" + macid + "','" + strPatientid + "',getdate())");
                    ObjDal.ExecuteNonQuery(sb.ToString());

                   sp.DisplayString = Test + " Uploaded for " + strPatientid;
                   Patient = null;
                   LI_QPatientID = null;
                   eot = 0;
               }
               else
               {

                  
                   LI_QPatientID = null;


               }
           }
        }
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\DXH_OrderError.txt");
            sw.WriteLine(DateTime.Now.ToString() + ":SendTest :" + ex.Message);
            sw.Close();
        }
        finally
        {
            eot = 0;
        }
    
    }

    public void SaveData(string str, MIFServer sp)
    {
        bool Status = false;
        string[] parray = new string[] { };
        string[] warray = new string[] { };
        string[] sarray = new string[] { };
        string[] tarray = new string[] { };
        string[] rarray = new string[] { };
        string[] qarray = new string[] { };
       
        string resTemp="";
        int tot;

        string[] testIDarray = new string[] { };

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
                            parray = sarray[j].Split('|');
                            parray = parray[2].ToString().Split('^');
                            objMachineOutput.LIMO_LabID = parray[0].ToString().Trim('!');
                            objMachineOutput.LIMO_LabID = objMachineOutput.LIMO_LabID.Trim();
                            LI_DispPatientID = parray[0].ToString();
                            break;
                        case "O":
                            LI_InterfaceStatus = 3;
                            parray = sarray[j].Split('|');
                            parray = parray[2].ToString().Split('^');
                            objMachineOutput.LIMO_LabID = parray[0].ToString().Trim('!');
                            objMachineOutput.LIMO_LabID = objMachineOutput.LIMO_LabID.Trim();
                            LI_DispPatientID = parray[0].ToString();
                            //objMachineOutput.EO = string.Empty;
                            //objMachineOutput.BA = string.Empty;
                            //objMachineOutput.MO = string.Empty;
                            //objMachineOutput.LY = string.Empty;
                            //objMachineOutput.DCCount = string.Empty;
                            flag1 = 1;
                            break;
                        case "R":
                            LI_InterfaceStatus = 5;
                            warray = sarray[j].Split('|');
                            tarray = warray[2].ToString().Split('!');
                            objMachineOutput.LIMT_TestID = tarray[3].ToString();
                            objMachineOutput.LIMO_Alarm = warray[6].ToString();
                            objMachineOutput.LIMO_Results = warray[3].ToString();
                            if (objMachineOutput.LIMO_Results.Contains("!"))
                            {
                                rarray = objMachineOutput.LIMO_Results.Split('!');
                                objMachineOutput.LIMO_Results = rarray[0].ToString().Trim();
                            }
                            objMachineOutput.LIMO_CreatedBy = "LIS";
                            objMachineOutput.LIMM_ID = sp.MachineID;
                            objMachineOutput.LIMO_CreatedDttm = String.Format("{0:MM/dd/yyyy HH:mm:ss}", DateTime.Now);
                            objMachineOutput.LIMO_PatientRQC = 0;
                            sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;

                            //if (objMachineOutput.LIMT_TestID == "WBC" || objMachineOutput.LIMT_TestID == "PLT") 
                            //{
                            //    objMachineOutput.LIMO_Results = (Convert.ToDouble(objMachineOutput.LIMO_Results) * 1).ToString();
                            //}

                            //if (objMachineOutput.LIMT_TestID == "BA" )
                            //{
                            //    objMachineOutput.LIMO_Results = String.Format("{0:0}", Convert.ToDecimal(objMachineOutput.LIMO_Results));
                            //    objMachineOutput.BA = Convert.ToInt16(objMachineOutput.LIMO_Results).ToString();
                            //}

                            //if (objMachineOutput.LIMT_TestID == "LY")
                            //{
                            //    objMachineOutput.LIMO_Results = String.Format("{0:0}", Convert.ToDecimal(objMachineOutput.LIMO_Results));
                            //    objMachineOutput.LY = Convert.ToInt16(objMachineOutput.LIMO_Results).ToString();
                            //}
                            //if ( objMachineOutput.LIMT_TestID == "MO")
                            //{
                            //    objMachineOutput.LIMO_Results = String.Format("{0:0}", Convert.ToDecimal(objMachineOutput.LIMO_Results));
                            //    objMachineOutput.MO = Convert.ToInt16(objMachineOutput.LIMO_Results).ToString();
                            //}
                            //if (objMachineOutput.LIMT_TestID == "EO")
                            //{
                            //    objMachineOutput.LIMO_Results = String.Format("{0:0}", Convert.ToDecimal(objMachineOutput.LIMO_Results));
                            //    objMachineOutput.EO = Convert.ToInt16(objMachineOutput.LIMO_Results).ToString();
                            //}
                            objMachineOutput.LIMO_Direction="BIDIRECTIONAL";
                            objMachineOutput.MachineOutputManipulation(DAL.DBClient);

                            //if (objMachineOutput.MO != string.Empty && objMachineOutput.EO != string.Empty && objMachineOutput.BA != string.Empty && objMachineOutput.LY != string.Empty)
                            //{
                            //    tot = Convert.ToInt16(objMachineOutput.MO) + Convert.ToInt16(objMachineOutput.BA) + Convert.ToInt16(objMachineOutput.LY) + Convert.ToInt16(objMachineOutput.EO);
                            //    objMachineOutput.DCCount = (100 - tot).ToString();
                            //    objMachineOutput.LIMT_TestID = "NEUT";
                            //    objMachineOutput.LIMO_Results = objMachineOutput.DCCount.ToString();
                            //    if (flag == 1)
                            //    {
                            //        objMachineOutput.MachineOutputManipulation(DAL.DBClient);

                            //        sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Monitor.txt");
                            //        sw.WriteLine("LabID:" + objMachineOutput.LIMO_LabID + "\t TestID:" + objMachineOutput.LIMT_TestID + "\t Results:" + objMachineOutput.LIMO_Results + "\t MacID:" + objMachineOutput.LIMM_ID + "\t Alaram:" + objMachineOutput.LIMO_Alarm + "\t RQC:" + objMachineOutput.LIMO_PatientRQC);
                            //        sw.Close();
                            //        flag = 0;
                            //    }

                            //}
                            LI_QPatientID = null;
                            Status = true;
                            sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;
                             
                            break;
                        case "Q":
                            LI_InterfaceStatus = 4;
                            parray = str.Split('|');
                            qarray = parray[2].Split('!');
                            LI_QPatientID = qarray[1].ToString().Trim();
                            LI_DispPatientID = LI_QPatientID.ToString().Trim();
                            //parray =parray

                            break;
                        case "L":
                            LI_InterfaceStatus = 6;
                            
                            eot = 1;
                            sp.Write(((char)5).ToString());
                            if (LI_QPatientID == null)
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
        }

    }
    //public void CheckSum(string st)
    //{
    //    int x;
    //    x = 0;
    //    for (int i = 0; i <= st.Length - 1; i++)
    //    {
    //        x = x + Asc(Convert.ToChar(st.Substring(i, 1).ToString()));
    //    }
    //    CheckSumValue = x;
    //}  
    //private int Asc(char p)
    //{
    //    return Convert.ToInt32(((int)p).ToString());
    //}
}
