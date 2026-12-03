using System.Collections.Generic;
using System.Text;
using System.IO.Ports;
using System.Globalization;
using System.Net;
using System.Collections;
using System.Data;
using System;
using System.Configuration;
using System.Windows.Forms;
using System.IO;


public   class AQT
{
    
        #region "Variable Declaration"
        ClsMachineoutput objMachineOutput = new ClsMachineoutput();
        static string strDataReceived = null;
        static string strETBstring = null;
        static string QPatientID = null;
        int frameNumber = 0;
        static string RPatientID = null;
        static string strSaveString = null;
        static int eot = 0;
        char sendChar = '0';
        long CheckSumValue;
        bool boolSendTest = false;
        int intStatus = 0;
        string strDispPatientid = null;
        static string[] PatIDArray = null;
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

        string[] sarray1 = new string[] { };
        public AQT(MIFServer sp)
        {

        }
        System.IO.StreamWriter sw;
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
                        //case (char)4:
                        //    if (Convert.ToString(LI_QPatientID) != null)
                        //    {
                        //        eot = 1;
                        //        sp.Write(((char)5).ToString());
                        //    }
                        //    break;
                        case (char)23:
                            sp.Write(((char)6).ToString());
                            LI_ETBstring = strDataReceived.Substring(1, strDataReceived.Length - 1);
                            LI_SaveString = LI_SaveString + LI_ETBstring;
                            LI_ETBstring = null;
                            strDataReceived = null;
                            break;
                        case (char)4:
                            sp.Write(((char)6).ToString());
                            LI_ETBstring = strDataReceived.Substring(1, strDataReceived.Length - 1);
                            LI_SaveString = LI_SaveString + LI_ETBstring;
                            SaveData(LI_SaveString, sp);
                            strDataReceived = null;
                            LI_SaveString = null;
                            break;
                        case (char)6:
                            if (eot == 1 && Convert.ToString(LI_QPatientID) != null)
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
                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Resp920_Error.log");
                sw.WriteLine("DT: " + DateTime.Now + " : QueryManip : " + ex.Message);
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

                for (int i = 0; i < sarray.Length; i++)
                {


                    string recChr = sarray[i].Substring(0, 1);
                    switch (recChr)
                    {
                        case "H":
                            LI_InterfaceStatus = 1;
                            break;
                        case "R":

                            LI_InterfaceStatus = 5;
                            warray = sarray[i].Split('|');
                            tarray = warray[2].Split('^');
                            objMachineOutput.LIMT_TestID = tarray[3].ToString().Replace('^', ' ').Trim();
                            objMachineOutput.LIMO_Results = warray[3].ToString().Trim();
                            objMachineOutput.LIMO_Alarm = ".";
                            objMachineOutput.LIMO_Units = warray[4].ToString();
                            objMachineOutput.LIMT_TestID = objMachineOutput.LIMT_TestID.ToString().Trim();
                            //if (objMachineOutput.LIMT_TestID=="PTime" && objMachineOutput.LIMO_Units.Contains("INR"))
                            //{
                            //    objMachineOutput.LIMT_TestID = objMachineOutput.LIMT_TestID + "-INR";
                            //    objMachineOutput.LIMO_Results = warray[3].ToString().Trim();
                            //}
                            //else if (objMachineOutput.LIMT_TestID=="PTime" && objMachineOutput.LIMO_Units.Contains("Sec"))
                            //{
                            //    objMachineOutput.LIMT_TestID = objMachineOutput.LIMT_TestID + "-Sec";
                            //    objMachineOutput.LIMO_Results = warray[3].ToString().Trim();
                            //}
                            //else if (objMachineOutput.LIMT_TestID == "APTT" && objMachineOutput.LIMO_Units.Contains("Sec"))
                            //{
                            //    objMachineOutput.LIMT_TestID = objMachineOutput.LIMT_TestID + "-Sec";
                            //    objMachineOutput.LIMO_Results = warray[3].ToString().Trim();

                            //}
                            //else if (objMachineOutput.LIMT_TestID == "APTT" && objMachineOutput.LIMO_Units.Contains("Ratio"))
                            //{
                            //    objMachineOutput.LIMT_TestID = objMachineOutput.LIMT_TestID + "-Ratio";
                            //    objMachineOutput.LIMO_Results = warray[3].ToString().Trim();
                            //}
                            //else if (objMachineOutput.LIMT_TestID == "PTime" && objMachineOutput.LIMO_Units.Contains("Ratio"))
                            //{
                            //    objMachineOutput.LIMT_TestID = objMachineOutput.LIMT_TestID + "-Ratio";
                            //    objMachineOutput.LIMO_Results = warray[3].ToString().Trim();
                            //}
                            objMachineOutput.LIMM_ID = sp.MachineID;
                            objMachineOutput.LIMM_NAME = sp.MachineName;
                            objMachineOutput.LIMO_CreatedDttm = String.Format("{0:MM/dd/yyyy HH:mm:ss}", DateTime.Now);
                            objMachineOutput.LIMO_Direction = "UNIDIRECTIONAL";
                            objMachineOutput.MachineOutputManipulation(DAL.DBClient);
                            sp.DisplayString = "Result :" + objMachineOutput.LIMO_LabID + ":" + objMachineOutput.LIMT_TestID + ":" + objMachineOutput.LIMO_Results;
                            break;
                        case "P":
                            //  string prak = ConfigurationManager.AppSettings["prakash"].ToString();
                            LI_InterfaceStatus = 3;
                            parray = sarray[i].Split('|');
                            objMachineOutput.LIMO_LabID = parray[3].ToString();//ConfigurationManager.AppSettings["sampletype"].ToString() + parray[3].ToString();
                            LI_DispPatientID = objMachineOutput.LIMO_LabID;
                            break;

                        case "O":
                          //   string prak = ConfigurationManager.AppSettings["prakash"].ToString();
                           //  LI_InterfaceStatus = 3;
                           //  parray = str.Split('|');
                           //  objMachineOutput.LIMO_LabID =ConfigurationManager.AppSettings["sampletype"].ToString()+ parray[2].ToString();
                           //  LI_DispPatientID = objMachineOutput.LIMO_LabID;
                            break;
                        case "Q":
                            LI_InterfaceStatus = 4;
                            parray = str.Split('|');
                            sarray1 = parray[2].Split('^');
                            LI_QPatientID = sarray1[1];
                            break;
                        case "L":
                            //LI_InterfaceStatus = 6;
                            break;
                        default:
                            break;
                    };
                }
                
            }
            catch (Exception ex)
            {
                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\ECL105.log");
                sw.WriteLine(DateTime.Now + " : SaveData : " + ex.Message);
                sw.Close();
            }
        }
       // string str = "";
        public void SendTest(string strPatientid, MIFServer sp)
        {

            string str;
            string PatientName = null;
            string PatientAge = null;
            string PatientSex = null;
            string PatientID = null;
            string PatientDOB = null;
            string PatientTestList = null;
            int frameNumber = 0;

            try
            {

                QueryCalling QC = new QueryCalling();
                DataTable dtTestReq = QC.GetPatientInfo(sp.MachineID, LI_QPatientID, DAL.DBClient);

                if (dtTestReq.Rows.Count > 0)
                {
                    PatientInfo(dtTestReq, out PatientName, out PatientID, out PatientAge, out PatientSex, out PatientDOB, out PatientTestList);

                    LI_InterfaceStatus = 4;
                    LI_DispPatientID = strPatientid;

                    frameNumber = (frameNumber + 1) % 8;
                    //H|\^&|||ABL725^ICU^||||||Operators comment||1|19981021135650
                    str = Convert.ToString(frameNumber) + "H|\\^&|||ABL725^ICU^||||||||1|19981021135650" + ((char)13).ToString() + ((char)3).ToString();
                    CheckSum(str);
                    sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                    System.Threading.Thread.Sleep(500);

                    frameNumber = (frameNumber + 1) % 8;
                    str = Convert.ToString(frameNumber) + "P|1||117118112||Kash^Kashpra||19601218|M||||||37^years|||||||||||ICU2" + ((char)13).ToString() + ((char)3).ToString();
                   // str = Convert.ToString(frameNumber) + "P|1" + ((char)13).ToString() + ((char)3).ToString();
                    CheckSum(str);
                    sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                    System.Threading.Thread.Sleep(500);

                    frameNumber = (frameNumber + 1) % 8;
                    str = Convert.ToString(frameNumber) + "O|1|ABC1234|||||||||||||||||||||||||||||" + ((char)13).ToString() + ((char)3).ToString(); ;
                    //str = Convert.ToString(frameNumber) + "O|1|ABC1234|Sample#^63|^^^syringe|||1998102305715||||||||Blood^Arterial|Dr.Prakash|||||||||F||||||"+ ((char)13).ToString() + ((char)3).ToString();
                    //str = Convert.ToString(frameNumber) + "O|1|" + strPatientid + "|" + sarray1[2].ToString() + "^" + sarray1[3].ToString() + "^" + sarray1[4].ToString() + "^^" + sarray1[6].ToString() + "^" + sarray1[7].ToString() + "|";
                   // str = str + PatientTestList;
                   // str = str + "|R||||||N||||||||||||||O" + ((char)13).ToString() + ((char)3).ToString();
                    CheckSum(str);
                    sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                    System.Threading.Thread.Sleep(500);

                    frameNumber = (frameNumber + 1) % 8;
                    str = Convert.ToString(frameNumber) + "L|1|N" + ((char)13).ToString() + ((char)3).ToString();
                    CheckSum(str);
                    sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                    System.Threading.Thread.Sleep(500);

                    sp.Write(((char)4).ToString());

                    sp.DisplayString = "Uploaded : " + LI_QPatientID + ":" + PatientTestList + "";
                    eot = 0;
                    str = "";
                    LI_QPatientID = null;
                }
                else
                {
                    //sw = System.IO.File.AppendText("c:\\E411_PX_QueryManip.txt");
                    //sw.WriteLine(DateTime.Now.ToString() + " : " + LI_QPatientID + " : " + "No Test");
                    //sw.Close();

                    frameNumber = (frameNumber + 1) % 8;
                    str = Convert.ToString(frameNumber) + "H|\\^&||||||||||P||" + ((char)13).ToString() + ((char)3).ToString();
                    CheckSum(str);
                    sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                    System.Threading.Thread.Sleep(500);

                    frameNumber = (frameNumber + 1) % 8;
                    str = Convert.ToString(frameNumber) + "L|1|N" + ((char)13).ToString() + ((char)3).ToString();
                    CheckSum(str);
                    sp.Write(((char)2).ToString() + str + CheckSumValue.ToString("X").Substring(CheckSumValue.ToString("X").Length - 2, 2) + ((char)13).ToString() + ((char)10).ToString());
                    System.Threading.Thread.Sleep(500);

                    sp.Write(((char)4).ToString());
                    LI_QPatientID = null;
                    eot = 0;
                    str = "";
                }
            }
            catch (Exception ex)
            {
                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\E411_Error.Log");
                sw.WriteLine(DateTime.Now.ToString() + ": SendTest : " + ex.Message);
                sw.Close();
            }
        }
        public void PatientInfo(DataTable dtTestReq, out string PatientName, out string PatientNumber, out string PatientAge, out string PatientSex, out string PatientDOB, out string strTestList)
        {
            PatientName = "";
            PatientNumber = "";
            PatientAge = "";
            PatientDOB = "";
            //PatientDOB = string.Format("{0:yyyyMMdd}", Convert.ToDateTime(dtTestReq[0].BarCode.ToString().ToUpper()));
            PatientSex = "";
            strTestList = "";

            try
            {
                PatientName = dtTestReq.Rows[0]["Name"].ToString();
                PatientAge = dtTestReq.Rows[0]["Age"].ToString();
                PatientSex = dtTestReq.Rows[0]["Sex"].ToString();

                strTestList = "";

                #region DataFectching

                PatientName = PatientName.Replace(".", " ");
                if (PatientName.Trim().Length > 20)
                {
                    PatientName = PatientName.Substring(0, 20);
                }
                List<string> strTestList1 = new List<string>();
                for (int i = 0; i <= dtTestReq.Rows.Count - 1; i++)
                {
                    strTestList = strTestList + "^^^" + dtTestReq.Rows[i]["MachineTestID"].ToString() + @"^0\";
                }
                if (strTestList.Length > 0)
                {
                    strTestList = strTestList.Substring(0, strTestList.Length - 1);
                }
                #endregion

            }
            catch (Exception excp)
            {
                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\E411_Error.Log");
                sw.WriteLine(DateTime.Now.ToString() + ": PatientInfo : " + excp.Message);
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
                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Log_E411.Log");
                sw.WriteLine("Dt:" + DateTime.Now.ToString() + "CheckSum_E411 : " + ex.Message);
                sw.Close();
            }
        }
        private int Asc(char p)
        {
            return Convert.ToInt32(((int)p).ToString());
        }
}

