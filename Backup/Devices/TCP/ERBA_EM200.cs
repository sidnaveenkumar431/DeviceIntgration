using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Data;

using System.Windows.Forms;
   public class ERBA_EM200
    {
        #region "Variable Declaration"
        ClsMachineoutput objMachineOutput = new ClsMachineoutput();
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
        static string[] PatIDArray = null;
     //   System.Timers.Timer timer1 ; 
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
        // ClsMachineoutput objMachineOutput = new ClsMachineoutput();
        DAL objDAL;
        #endregion
        Timer tmrResponse;
    
        string[] sarray1 = new string[] { };
        int TestIDLoop = 0;
        int intResultType = 0;
        string OrderString;
        StringBuilder sb;
        int frameNumber = 0;
        string date;
        static int flag = 0;

        public static int Flag
        {
            get { return ERBA_EM200.flag; }
            set { ERBA_EM200.flag = value; }
        }
        //SerialPort objSpTemp = new SerialPort();
        //Timer tmrAdvia;
        int intIsDataArriving = 0;
        MIFServer objSpTemp = new MIFServer();
    
        public ERBA_EM200(MIFServer sp)
        {
            //tmrResponse = new Timer();
            //tmrResponse.Tick += objTimer_Tick;
            //tmrResponse.Enabled = true;
            //tmrResponse.Interval = 120000;
            //objSpTemp = sp;
//            intIsDataArriving = 2;
        }


        private void objTimer_Tick(object sender, EventArgs e)
        {
            try
            {
//                if (intIsDataArriving ==0)
//                {
//                    StartComm(objSpTemp);
////                    intIsDataArriving = 0;
//                }
            }
            catch (Exception ex)
            {

            }
        }
        public void StartComm(MIFServer sp)
        {
            sp.Write(((char)5).ToString());
        }
        System.IO.StreamWriter sw;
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
                        case (char)21:
                            System.Threading.Thread.Sleep(5000);
                            //sp.Write(((char)4).ToString());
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
                            if (eot == 1 && Convert.ToString(LI_QPatientID) != null && Convert.ToString(LI_QPatientID) != "")
                            {
                                SendTest(LI_QPatientID, sp);
                                System.Threading.Thread.Sleep(2000);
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
                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Resp920_Error.log");
                sw.WriteLine("DT: " + DateTime.Now + " : QueryManip : " + ex.Message);
                sw.Close();
            }
            intIsDataArriving = 0;
        }
        public void PatientInfo(DataTable dtTestReq, out string PatientName, out string PatientID, out string PatientAge, out string PatientSex, out string strTestList)
        {

            string[] strAge = new string[] { };
            //, out string PatientDOB

           // PatientNumber = "";
            //PatientAge = dtTestReq.Rows[0]["Age"].ToString();
            //PatientSex = dtTestReq.Rows[0]["Sex"].ToString();
            //PatientID = dtTestReq.Rows[0]["MRN"].ToString();

            PatientAge = dtTestReq.Rows[0]["Age"].ToString();
            PatientSex = dtTestReq.Rows[0]["Sex"].ToString();
            PatientID = dtTestReq.Rows[0]["MRN"].ToString();
            
            strTestList = "";

            #region DataFectching


            strAge = dtTestReq.Rows[0]["Age"].ToString().Split(' ');
           // PatientDOB = strAge[0].ToString();
            PatientName = dtTestReq.Rows[0]["Name"].ToString().Replace(".", " ");

            if (PatientName.Trim().Length > 20)
            {
                PatientName = PatientName.Substring(0, 20);
            }

            List<string> strTestList1 = new List<string>();
            for (int i = 0; i <= dtTestReq.Rows.Count - 1; i++)
            {
                switch (dtTestReq.Rows[0]["MachineTestID"].ToString().Trim())
                {
                    case "961":
                    case "962":
                    case "963":
                    case "964":
                    case "965":
                    case "966":
                    case "967":

                        break;
                    default:
                        strTestList = strTestList + "^^^" + dtTestReq.Rows[i]["MachineTestID"].ToString().Trim() + @"`";
                        //strTestList = strTestList + dtTestReq.Rows[i]["MachineTestID"].ToString().Trim() + "`^^^";
                        sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\strTestList.txt");
                        sw.WriteLine(DateTime.Now.ToString() + "SaveData " + strTestList.ToString());
                        sw.Close();
                        break;
                }
            }

            if (strTestList.Length > 0)
            {
                strTestList = strTestList.Substring(0, strTestList.Length-1);
            }


            #endregion
        }
        public void CheckandSendFrame(string str, MIFServer sp)
        {
            try
            {

                decimal decframe240 = 0;
                string str1;
        //        if (str.Length > 240)
        //        {
        //            decframe240 = Convert.ToDecimal((decimal)str.Length / 240);
        //            decframe240 = System.Math.Ceiling(decframe240);

        //            for (int j = 1; j <= decframe240; j++)
        //            {
        //                if (str.Length > 240)
        //                {
        //                    str1 = str.Substring(0, 240);
        //                    str = str.Substring(240, str.Length - 240);
        //                    sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\CobasC311_NoTest.txt");
        //                    sw.WriteLine(DateTime.Now.ToString() + str.ToString());
        //                    sw.Close();
        //                    frameNumber = (frameNumber + 1) % 8;
        //                    str1 = (frameNumber).ToString() + str1 + ((char)23).ToString();
        //                    CheckSum(str1);
        //                    sp.Write(((char)2).ToString() + str1 + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());

        //                    System.Threading.Thread.Sleep(500);

        //                }
        //                else
        //                {
        //                    str1 = str.Substring(0, str.Length);
        //                    frameNumber = (frameNumber + 1) % 8;
        //                    str1 = (frameNumber).ToString() + str1 + ((char)3).ToString();
        //                    CheckSum(str1);
        //                    sp.Write(((char)2).ToString() + str1 + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
        //                    System.Threading.Thread.Sleep(500);
        //                }
        //            }
        //        }
        //        else
        //        {
                   // frameNumber = (frameNumber + 1) % 8;
                    str ="1"+ str + ((char)3).ToString();
                    CheckSum(str);
                   // string sa = CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length-2 , 2);
                  
                    sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                
                    System.Threading.Thread.Sleep(500);
                   // frameNumber = 0;
        //        }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void SendTest(string strPatientid, MIFServer sp)
        {
            string str;
            string PatientName = null;
            string PatientAge = null;
            string PatientSex = null;
            string PatientID = null;
            string PatientDOB = null;
            string PatientTestList = null;
            try
            {
                string[] aaa = new string[] { };
                aaa = strPatientid.Split('`');
                for (int i = 0; i < aaa.Length; i++)
                {
                    strPatientid = aaa[i].ToString();
                    QueryCalling QC = new QueryCalling();
                    DataTable dtTestReq = QC.GetPatientInfo(sp.MachineID, strPatientid.Trim(), DAL.DBClient);
                    if (dtTestReq.Rows.Count > 0)
                    {
                        sp.DisplayString = "Data-Available" + strPatientid;
                        PatientInfo(dtTestReq, out PatientName, out PatientID, out PatientAge, out PatientSex, out PatientTestList);


                        // str = "H|`^&|||TBM-LIMS|Seepz||||||E-1394-97||" + DateTime.Now.ToString("yyyyMMddHHmmss") + ((char)13).ToString();
                        str = "H|`^&||||||||||||" + DateTime.Now.ToString("yyyyMMddHHmmss") + ((char)13).ToString();

                        // str = str + "P|1|" + PatientID + "|||" + PatientName + "^^|||" + PatientSex + "|||||||||||||||||||||||||" + ((char)13).ToString();
                        //str = str + "C|1|L|test positive|G" + ((char)13).ToString();
                        str = str + "P|1|" + PatientID + "|||" + PatientName + "^^|||" + PatientSex + "|||||||||||||||||||||||||" + ((char)13).ToString();
                        str = str + "C|1|L|test positive||G" + ((char)13).ToString();

                        string SampleNo;

                        date = DateTime.Now.ToString("yyyyMMdd");




                        // str = str + "O|1|" + strPatientid + "||" + PatientTestList + "|R||" + date + "||||N||||SERUM||||||||||O|||" + ((char)13).ToString();
                        // str = str + "L|1|N" + ((char)13).ToString();
                        str = str + "O|1|" + strPatientid + "||" + PatientTestList + "|R||" + date + "||||N||||SERUM||||||||||O|||" + ((char)13).ToString();
                        str = str + "L|1|N" + ((char)13).ToString();

                        sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\strinpatid.txt");
                        sw.WriteLine(DateTime.Now.ToString() + "SaveData " + str.ToString());
                        sw.Close();
                        CheckandSendFrame(str, sp);

                        System.Threading.Thread.Sleep(3000);

                        sp.Write(((char)4).ToString());
                        //System.Threading.Thread.Sleep(500);

                        //System.Threading.Thread.Sleep(500);
                        LI_QPatientID = null;
                        LI_InterfaceStatus = 4;
                        LI_DispPatientID = strPatientid.Trim();
                    }
                    else
                    {


                        sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\CobasC311_NoTest.txt");
                        sw.WriteLine(DateTime.Now.ToString() + " NoTest " + LI_QPatientID);
                        sw.Close();

                        //str = "1H|\\^&|||host^2|||||cobas6000|TSDWN^REPLY||P|1" + ((char)13).ToString() + ((char)3).ToString();
                        //CheckSum(str);
                        //sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                        //System.Threading.Thread.Sleep(500);
                        //str = "2L|1|N" + ((char)13).ToString() + ((char)3).ToString();
                        //CheckSum(str);
                        //sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                        //System.Threading.Thread.Sleep(500);
                        //sp.Write(((char)4).ToString());
                        //LI_QPatientID = null;
                    }
                }
            }
            catch (Exception ex)
            {
                str = "1H|\\^&|||host^2|||||cobas6000|TSDWN^REPLY||P|1" + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(500);
                str = "2L|1|N" + ((char)13).ToString() + ((char)3).ToString();
                CheckSum(str);
                sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                System.Threading.Thread.Sleep(500);
                sp.Write(((char)4).ToString());
                LI_QPatientID = null;

                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\CobasC311_Error.txt");
                sw.WriteLine(DateTime.Now.ToString() + " SendTest " + ex.Message);
                sw.Close();
            }
            finally
            {
                frameNumber = 0;
                LI_QPatientID = null;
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

                for (int j = 0; j <= sarray.Length - 1; j++)
                {
                    if (sarray[j].Length > 1)
                    {
                        string recChr = sarray[j].Substring(0, 1);
                        switch (recChr)
                        {
                            case "H":
                                break;
                            case "O":
                                parray = sarray[j].Split('|');
                                parray = parray[2].ToString().Split('^');
                                objMachineOutput.LIMO_LabID = parray[0].ToString().Trim();
                                LI_DispPatientID = parray[0].ToString();
                                break;
                            case "R":
                                warray = sarray[j].Split('|');
                                tarray = warray[2].ToString().Split('^');
                                tarray = tarray[3].ToString().Split('+');

                                objMachineOutput.LIMM_NAME = sp.MachineName;
                                objMachineOutput.LIMT_TestID = tarray[0].ToString();
                                objMachineOutput.LIMO_Results = warray[3].ToString();
                                objMachineOutput.LIMO_Alarm = ".";
                                objMachineOutput.LIMM_ID = sp.MachineID;// ConfigurationManager.AppSettings["MachineId"].ToString();
                                objMachineOutput.LIMO_CreatedDttm = String.Format("{0:MM/dd/yyyy HH:mm:ss}", DateTime.Now);
                                objMachineOutput.LIMO_Direction = "BIDIRECTIONAL";
                                objMachineOutput.MachineOutputManipulation(DAL.DBClient);

                                sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;
                                break;
                            case "P":
                                LI_InterfaceStatus = 2;
                                break;
                            case "Q":
                                LI_QPatientID = "";
                                parray = sarray[j].Split('|');
                                parray = parray[2].Split('^');
                                LI_QPatientID = parray[1].ToString().Trim();

                                sp.DisplayString = "Query  :" + LI_QPatientID;
                                break;
                            case "L":
                                eot = 1;
                                // LI_QPatientID = "99";
                                break;
                            default:
                                break;
                           
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Resp920_Error.log");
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

                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Resp920_Error.log");
                sw.WriteLine(DateTime.Now + " : Checksum : " + ex.Message);
                sw.Close();
            }
        }

        private int Asc(char p)
        {
            return Convert.ToInt32(((int)p).ToString());
        }

    }


    
