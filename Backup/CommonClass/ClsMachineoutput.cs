using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.OracleClient;
using System.Data.SqlClient;
using System.IO;
public class ClsMachineoutput
{
    DataTable Objdt;
    string strCreatedDttm;
    string strCreatedBy;
    string strLastModifiedDttm;
    string strLastModifiedBy;
    DAL objDAL;
    public string CreatedDttm
    {
        get { return strCreatedDttm; }
        set { strCreatedDttm = value; }
    }
    public string CreatedBy
    {
        get { return strCreatedBy; }
        set { strCreatedBy = value; }
    }
    public string LastModifiedDttm
    {
        get { return strLastModifiedDttm; }
        set { strLastModifiedDttm = value; }
    }
    public string LastModifiedBy
    {
        get { return strLastModifiedBy; }
        set { strLastModifiedBy = value; }
    }
    #region "MachineOutput"
    //Variable Declaration
    int intLIMO_ID;
    string intLIMM_ID;
    string strLIMM_NAME;
    string strLIMO_LabID;
    string strLIMT_TESTID;
    string strLIMO_Results;
    string strLIMO_Alarm;
    string strLIMO_Units;
    int intLIMO_Reviewed;
    int intLIMO_Status;
    string strLIMO_IsRepeated;
    int intLIMO_PatientRQC;
    string dttLIMO_CreatedDttm;
    string strLIMO_CreatedBy;
    string dttLIMO_LastModifiedDttm;
    string strLIMO_LastModifiedBy;
    string strLIMO_Direction;
    int strLIMO_IsQC;
    string strLIMO_FlagName;
    string strLIMO_FlagNo;
    //Properites
    public int LIMO_IsQC
    {
        get { return strLIMO_IsQC; }
        set { strLIMO_IsQC = value; }
    }
    public string LIMT_TestID
    {
        get { return strLIMT_TESTID; }
        set { strLIMT_TESTID = value; }
    }
    public string LIMM_ID
    {
        get { return intLIMM_ID; }
        set { intLIMM_ID = value; }
    }
    public string LIMO_LabID
    {
        get { return strLIMO_LabID; }
        set { strLIMO_LabID = value; }
    }
    public string LIMO_Results
    {
        get { return strLIMO_Results; }
        set { strLIMO_Results = value; }
    }
    public string LIMO_Units
    {
        get { return strLIMO_Units; }
        set { strLIMO_Units = value; }
    }
    public string LIMO_Alarm
    {
        get { return strLIMO_Alarm; }
        set { strLIMO_Alarm = value; }
    }
    public int LIMO_Reviewed
    {
        get { return intLIMO_Reviewed; }
        set { intLIMO_Reviewed = value; }
    }
    public int LIMO_Status
    {
        get { return intLIMO_Status; }
        set { intLIMO_Status = value; }
    }
    public int LIMO_PatientRQC
    {
        get { return intLIMO_PatientRQC; }
        set { intLIMO_PatientRQC = value; }
    }
    public string LIMO_CreatedDttm
    {
        get { return dttLIMO_CreatedDttm; }
        set { dttLIMO_CreatedDttm = value; }
    }
    public string LIMO_IsRepeated
    {
        get { return strLIMO_IsRepeated; }
        set { strLIMO_IsRepeated = value; }
    }
    public string LIMO_Direction
    {
        get { return strLIMO_Direction; }
        set { strLIMO_Direction = value; }
    }
    public string LIMO_CreatedBy
    {
        get { return strLIMO_CreatedBy; }
        set { strLIMO_CreatedBy = value; }
    }
    public string LIMO_LastModifiedDttm
    {
        get { return dttLIMO_LastModifiedDttm; }
        set { dttLIMO_LastModifiedDttm = String.Format("dd/MM/yyyy hh:mm:ss tt", value); }
    }
    public string LIMO_LastModifiedBy
    {
        get { return strLIMO_LastModifiedBy; }
        set { strLIMO_LastModifiedBy = value; }

    }
    public string LIMM_NAME
    {
        get
        {
            return strLIMM_NAME;
        }
        set
        {
            strLIMM_NAME = value;
        }
    }
    public string LIMO_FlagDisc
    {
        get
        {
            return strLIMO_FlagName;
        }
        set
        {
            strLIMO_FlagName = value;
        }
    }
    public string LIMO_FlagNo
    {
        get
        {
            return strLIMO_FlagNo;
        }
        set
        {
            strLIMO_FlagNo = value;
        }
    }
    StreamWriter sw;
    //Functions
    public void MachineOutputManipulation(string ClientName)
    {
        sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\data.txt");
        sw.WriteLine();
        sw.Close();
        objDAL = new DAL();
        DataTable dtCheck;
      
        OracleParameter[] Params = new OracleParameter[5];
        OracleParameter[] Params1 = new OracleParameter[6];
        SqlParameter[] SQLParams = new SqlParameter[7];
        SqlParameter[] SQLParams1 = new SqlParameter[8];
        try
        {
            switch (DAL.DBClient)
            {
                case "TCS":
                case "APOLLO":
                case "AP.CLINIC":
                    objDAL = new DAL();
                    Params1[0] = new OracleParameter("v_FLAG", "INSERT");
                    Params1[1] = new OracleParameter("v_LIMO_LABID", strLIMO_LabID);
                    Params1[2] = new OracleParameter("v_LIMM_ID", intLIMM_ID);
                    Params1[3] = new OracleParameter("v_LIMT_TESTID", strLIMT_TESTID);
                    Params1[4] = new OracleParameter("v_LIMO_RESULTS", strLIMO_Results);
                    Params1[5] = new OracleParameter("v_LIMO_DIRECTION", strLIMO_Direction);
                    objDAL.ExecSPNonQuery(Params1, "LABEQUIP.P_LI_MACHINSERT1", Convert.ToInt32(DAL.DBVal.Oracle));
                    Params1 = null;
                    break;
                case "MEDNET":
                    objDAL = new DAL();
                    if (strLIMO_Results == ".")
                    {
                        strLIMO_Results = "0";
                    }
                    if (LIMO_LabID.Trim() == "")
                    {
                        LIMO_LabID = "NO_ID";
                    }
                    SQLParams = new SqlParameter[5];
                    SQLParams[0] = new SqlParameter("limm_id", LIMM_ID);
                    SQLParams[1] = new SqlParameter("limo_LabId", strLIMO_LabID);
                    SQLParams[2] = new SqlParameter("limt_TestID", strLIMT_TESTID);
                    SQLParams[3] = new SqlParameter("limo_Results", strLIMO_Results);
                    SQLParams[4] = new SqlParameter("Limo_Alarm", strLIMO_Alarm);
                    objDAL.ExecSQLSPNonQuery(SQLParams, "sp_MachineOutput", Convert.ToInt32(DAL.DBVal.Sqlserver));
                    SQLParams = null;
                    break;
                case "WIPRO":
                    #region IP
                    objDAL = new DAL();
                    //Working
                    //SQLParams[0] = new SqlParameter("@paraMacname", LIMM_NAME);
                    //SQLParams[1] = new SqlParameter("@paraPatientId", LIMO_LabID);
                    //SQLParams[2] = new SqlParameter("@paraTestNo", strLIMT_TESTID);
                    //SQLParams[3] = new SqlParameter("@paraResult", strLIMO_Results);
                    //SQLParams[4] = new SqlParameter("@paraAlarm", strLIMO_Alarm);
                    //SQLParams[5] = new SqlParameter("@paraReviewed", "N");
                    //SQLParams[6] = new SqlParameter("@paraRQC", LIMO_PatientRQC);
                    //objDAL.ExecSQLSPNonQuery(SQLParams, "SP_InsertMachineoutput", Convert.ToInt32(DAL.DBVal.Sqlserver));
                    //SQLParams = null;
                    //Finish
                    StringBuilder sb = new StringBuilder();
                    sb.Append("Insert into Li_MachineOutput ");
                    sb.Append("(Limm_id,limo_labid,limt_TestId,limo_results,limo_alarm,limo_reviewed");
                    sb.Append(")Values");
                    sb.Append("('" + LIMM_ID + "',");
                    sb.Append("'" + LIMO_LabID + "',");
                    sb.Append("'" + strLIMT_TESTID + "',");
                    sb.Append("'" + strLIMO_Results + "',");
                    sb.Append("'" + strLIMO_Alarm + "',");
                    sb.Append("0)");
                    //objDAL.getExecuteNonQuery(sb.ToString(), Convert.ToInt32(DAL.DBVal.Sqlserver));
                    break;
                    #endregion
                case "CONTINENTAL":
                    objDAL = new DAL();
                    SQLParams = new SqlParameter[7];
                    SQLParams[0] = new SqlParameter("@LIMM_ID", LIMM_ID);
                    SQLParams[1] = new SqlParameter("@LIMO_LabID", LIMO_LabID);
                    SQLParams[2] = new SqlParameter("@LIMT_TESTID", LIMT_TestID);
                    SQLParams[3] = new SqlParameter("@LIMO_Results", LIMO_Results);
                    SQLParams[4] = new SqlParameter("@LIMO_Units", LIMO_Units);
                    SQLParams[5] = new SqlParameter("@LIMO_Alarm", LIMO_Alarm);
                    SQLParams[6] = new SqlParameter("@LIMO_CreatedBy", LIMM_NAME);
                    objDAL.ExecSQLSPNonQuery(SQLParams, "SP_InsertMachineoutput", Convert.ToInt32(DAL.DBVal.Sqlserver));
                    SQLParams = null;
                    break;
                case "MEDIINFOTEC":
                    objDAL = new DAL();
                    SQLParams = new SqlParameter[5];
                    SQLParams[0] = new SqlParameter("limm_id", LIMM_ID);
                    SQLParams[1] = new SqlParameter("limo_LabId", strLIMO_LabID);
                    SQLParams[2] = new SqlParameter("limt_TestID", strLIMT_TESTID);
                    SQLParams[3] = new SqlParameter("limo_Results", strLIMO_Results);
                    SQLParams[4] = new SqlParameter("Limo_Alarm", strLIMO_Alarm);
                    if (LIMO_LabID.Trim() != "")
                    {
                        objDAL.ExecSQLSPNonQuery(SQLParams, "sp_MachineOutput", Convert.ToInt32(DAL.DBVal.Sqlserver));
                    }
                    SQLParams = null;
                    break;
                case "MEDIINTERFACE":

                    objDAL = new DAL();
                    if (strLIMO_Results == ".")
                    {
                        strLIMO_Results = "0";
                    }
                    if (LIMO_LabID.Trim() == "")
                    {
                        LIMO_LabID = "NO_ID";
                    }
                    SQLParams = new SqlParameter[5];
                    SQLParams[0] = new SqlParameter("limm_id", LIMM_ID);
                    SQLParams[1] = new SqlParameter("limo_LabId", strLIMO_LabID);
                    SQLParams[2] = new SqlParameter("limt_TestID", strLIMT_TESTID);
                    SQLParams[3] = new SqlParameter("limo_Results", strLIMO_Results);
                    SQLParams[4] = new SqlParameter("Limo_Alarm", strLIMO_Alarm);
                   // SQLParams[5] = new SqlParameter("LIMO_Reviewed", "0");


                    sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\result.txt");
                    sw.WriteLine(DateTime.Now.ToString() + " : " + LIMM_ID.ToString());
                    sw.WriteLine("\n" + DateTime.Now.ToString() + " : " + strLIMO_LabID.ToString());
                    sw.WriteLine("\n" + DateTime.Now.ToString() + " : " + strLIMT_TESTID.ToString());
                    sw.WriteLine("\n" + DateTime.Now.ToString() + " : " + strLIMO_Results.ToString());
                    sw.Close();

                    objDAL.ExecSQLSPNonQuery(SQLParams, "sp_MachineOutput", Convert.ToInt32(DAL.DBVal.Sqlserver));

                    SQLParams = null;
                    break;

                case "INSTA":
                    objDAL = new DAL();
                    if (strLIMO_Results == ".")
                    {
                        strLIMO_Results = "0";
                    }
                    if (LIMO_LabID.Trim() == "")
                    {
                        LIMO_LabID = "NO_ID";
                    }
                    SQLParams = new SqlParameter[5];
                    SQLParams[0] = new SqlParameter("limm_id", LIMM_ID);
                    SQLParams[1] = new SqlParameter("limo_LabId", strLIMO_LabID);
                    SQLParams[2] = new SqlParameter("limt_TestID", strLIMT_TESTID);
                    SQLParams[3] = new SqlParameter("limo_Results", strLIMO_Results);
                    SQLParams[4] = new SqlParameter("Limo_Alarm", strLIMO_Alarm);

                    sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\result.txt");
                    sw.WriteLine(DateTime.Now.ToString() + " : " + LIMM_ID.ToString());
                    sw.WriteLine("\n" + DateTime.Now.ToString() + " : " + strLIMO_LabID.ToString());
                    sw.WriteLine("\n" + DateTime.Now.ToString() + " : " + strLIMT_TESTID.ToString());
                    sw.WriteLine("\n" + DateTime.Now.ToString() + " : " + strLIMO_Results.ToString());
                    sw.Close();
                    
                    objDAL.ExecSQLSPNonQuery(SQLParams, "sp_MachineOutput", Convert.ToInt32(DAL.DBVal.Sqlserver));
                    
                    SQLParams = null;
                    break;
                case "ATTUNE":
                    if (Convert.ToString(LIMO_LabID).Trim() == "")
                    {
                        LIMO_LabID = "NO_ID";
                    }
                    objDAL = new DAL();
                    sb = new StringBuilder();
                    sb.Append("Insert into DeviceInvestigationData ");
                    sb.Append("(DeviceId,SampleID,TestCode,Value,ValueUOM,AbnormalFlag,CreatedAt,Isprocessed");
                    sb.Append(")Values");
                    sb.Append("('" + LIMM_ID + "',");
                    sb.Append("'" + LIMO_LabID + "',");
                    sb.Append("'" + strLIMT_TESTID + "',");
                    sb.Append("'" + strLIMO_Results + "',");
                    sb.Append("'" + strLIMO_Units + "',");
                    sb.Append("'" + strLIMO_Alarm + "',");
                    sb.Append("'" + string.Format("{0:M/d/yyyy h:mm:ss tt}", DateTime.Now) + "',");
                    sb.Append("'N')");
                    objDAL.SQLiteExecuteNonQuery(sb.ToString());
                    break;
                case "PRIMEX":
                    sb = new StringBuilder();
                    sb.Append("Insert into LI_MACHINEOUTPUT (");
                    sb.Append("LIMO_LABID,");
                    sb.Append("LIMM_ID,");
                    sb.Append("LIMT_TESTID,");
                    sb.Append("LIMO_RESULTS,");
                    sb.Append("LIMO_ALARM,");
                    sb.Append("LIMO_REVIEWED,");
                    sb.Append("LIMO_PATIENTRQC,");
                    sb.Append("LIMO_CREATEDBY,");
                    sb.Append("LIMO_CREATEDDTTM)");
                    sb.Append("Values(");
                    sb.Append("'" + strLIMO_LabID + "',");
                    sb.Append("'" + intLIMM_ID + "',");
                    sb.Append("'" + strLIMT_TESTID + "',");
                    sb.Append("'" + strLIMO_Results + "',");
                    sb.Append("'" + strLIMO_Alarm + "',");
                    sb.Append("0,");
                    sb.Append("0,");
                    sb.Append("" + intLIMM_ID + ",");
                    sb.Append("NOW())");
                    objDAL.ExecuteNonQuery(sb.ToString());
                    break;
                case "SN":
                    sb = new StringBuilder();
                    sb = new StringBuilder();
                    sb.Append(" if exists(Select  * from Li_MachineOutput Where LIMO_LabId='" + strLIMO_LabID + "' ");
                    sb.Append(" and LIMT_TESTID='" + LIMT_TestID + "' And  LIMM_ID= '" + LIMM_ID + "' ");
                    sb.Append(" And  convert(varchar,LIMO_CREATEDDTTM,103)='" + String.Format("{0:dd/MM/yyyy}", DateTime.Now) + "' )");
                    sb.Append(" begin ");
                    sb.Append(" Select 0");
                    sb.Append(" end ");
                    sb.Append(" else ");
                    sb.Append(" begin ");
                    sb.Append("Insert into LI_MachineOutput ");
                    sb.Append("(LIMM_ID,");
                    sb.Append("LIMO_LabID,");
                    sb.Append("LIMT_TESTID,");
                    sb.Append("LIMO_Results,");
                    sb.Append("LIMO_PatientRQC,");
                    sb.Append("LIMO_Alarm,");
                    sb.Append("LIMO_CreatedBy");
                    sb.Append(")Values");
                    sb.Append("(" + LIMM_ID + ",");
                    sb.Append("'" + LIMO_LabID + "',");
                    sb.Append("'" + LIMT_TestID + "',");
                    sb.Append("'" + LIMO_Results + "',");
                    sb.Append("0,");
                    sb.Append("'',");
                    sb.Append("'Admin')");
                    sb.Append(" end ");
                    objDAL.ExecuteNonQuery(sb.ToString());
                    break;
                
                case "RAILWAY":
                    objDAL = new DAL();
                    sb = new StringBuilder();
                    sb.Append(" INSERT INTO `las_srly`.`li_machineoutput` ");
                    sb.Append("(`LIMM_ID`,`LIMO_LabID`,`LIMT_TESTID`,`LIMO_Results`,`LIMO_Reviewed`,`LIMO_Alarm`,`LIMO_CreatedDttm`,`LIMO_CreatedBy`) ");
                    sb.Append("VALUES ");
                    sb.Append("(" + LIMM_ID + ",'" + LIMO_LabID + "','" + LIMT_TestID + "','" + LIMO_Results + "','0','.',now(),'Admin')");
                    objDAL.ExecuteNonQuery(sb.ToString());
                    break;
                
                case "THYROCARE":
                    objDAL = new DAL();
                    SQLParams1 = new SqlParameter[8];
                    SQLParams1[0] = new SqlParameter("Barcode", strLIMO_LabID);
                    SQLParams1[1] = new SqlParameter("Tests", strLIMT_TESTID);
                    SQLParams1[2] = new SqlParameter("Test_Value", strLIMO_Results);
                    SQLParams1[3] = new SqlParameter("MachineID", LIMM_ID);
                    SQLParams1[4] = new SqlParameter("Resulted_Time", "");
                    SQLParams1[5] = new SqlParameter("RepeatValue", "");
                    SQLParams1[6] = new SqlParameter("Repeatedtime", "");
                    SQLParams1[7] = new SqlParameter("RepeatedMachine", "");
                    if (LIMO_LabID.Trim() != "")
                    {
                        objDAL.ExecSQLSPNonQuery(SQLParams1, "SP_Attune_Interface_Dtl", Convert.ToInt32(DAL.DBVal.Sqlserver));
                    }
                    SQLParams1 = null;
                    break;
            }
        }
        catch (Exception excp)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\MachineOutPut_Error.txt");
            sw.WriteLine(DateTime.Now.ToString() + " : " + excp.StackTrace);
            sw.WriteLine("\n" + DateTime.Now.ToString() + " : " + excp.Message);
            sw.Close();
        }
    }
    public void MachineOutputUpdation(string PreviousValue)
    {
        StreamWriter sw;
        StringBuilder sb = new StringBuilder();
        try
        {
            objDAL = new DAL();
            sb.Append("Update DeviceInvestigationData Set ");
            sb.Append(" Value='" + LIMO_Results + "',Isprocessed='N', ProcessedAt='' where DeviceId='" + LIMM_ID + "' ");
            sb.Append(" and TestCode='" + LIMT_TestID + "' and SampleID='" + LIMO_LabID + "' and Value='" + PreviousValue + "'  and CreatedAt ");
            sb.Append(" like '%" + DateTime.Now.ToString("M/d/yyyy") + "%'");
            objDAL.SQLiteExecuteNonQuery(sb.ToString());

            //sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\UpdateQuery.txt");
            //sw.WriteLine(sb.ToString());
            //sw.Close();
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_Log_MediInterface.txt");
            sw.WriteLine(DateTime.Now + " : MachineoutputUpdation : " + ex.Message + " " + sb.ToString());
            sw.Close();
        }
    }
    public void FlagUpdate(string ClientName)
    {
        StreamWriter sw;
        try
        {
            if (LIMO_LabID.ToString().Trim() == "")
            {
                LIMO_LabID = "NO_ID";
            }
            objDAL = new DAL();

            StringBuilder sb = new StringBuilder();
            sb.Append("Update DeviceInvestigationData ");
            sb.Append("Set AbnormalFlag='" + LIMO_FlagNo + "',ResultType='" + LIMO_FlagDisc + "' ");
            sb.Append("Where DeviceId='" + LIMM_ID + "' and ");
            sb.Append("SampleID='" + LIMO_LabID + "' and ");
            sb.Append("TestCode='" + strLIMT_TESTID + "' and ");
            sb.Append("Value='" + strLIMO_Results + "' and Isprocessed = 'N' ");
            objDAL.SQLiteExecuteNonQuery(sb.ToString());
        }
        catch (Exception excp)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\MachineOutPut_FlagError.txt");
            sw.WriteLine(DateTime.Now.ToString() + " : " + excp.StackTrace);
            sw.WriteLine(DateTime.Now.ToString() + " : " + excp.Message);
            sw.Close();
        }
    }   
    #endregion
}

