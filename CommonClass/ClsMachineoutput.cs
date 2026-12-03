using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.OracleClient;
using System.Data.SqlClient;
using System.IO;
using System.Threading.Tasks;
public class ClsMachineoutput
{
    DataTable Objdt;
    string strCreatedDttm;
    string ordersample;
    string ordertestid;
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

    public string Ordersample { get => ordersample; set => ordersample = value; }
    public string Ordertestid { get => ordertestid; set => ordertestid = value; }


    public async Task MOrderInsert()
    {
        objDAL = new DAL();
        SqlParameter[] SQLParams = new SqlParameter[3];
        SQLParams = new SqlParameter[3];
        SQLParams[0] = new SqlParameter("limo_LabId", Ordersample);
        SQLParams[1] = new SqlParameter("limt_TestID", ordertestid);
        SQLParams[2] = new SqlParameter("TransferDttm", dttLIMO_CreatedDttm);
        sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Order.txt");
        sw.WriteLine(DateTime.Now.ToString() + " : " + Ordersample.ToString());
        sw.WriteLine("\n" + DateTime.Now.ToString() + " : " + ordertestid.ToString());
        sw.WriteLine("\n" + DateTime.Now.ToString() + " : " + dttLIMO_CreatedDttm.ToString());
        sw.Close();

        objDAL.ExecSQLSPNonQuery(SQLParams, "usp_InsertLimoOrder", Convert.ToInt32(DAL.DBVal.Sqlserver));

        SQLParams = null;

    }
    StreamWriter sw;
    //Functions
    public async Task MachineOutputManipulation(string ClientName)
    {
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
                case "INSTA":
                    objDAL = new DAL();
                    SQLParams = new SqlParameter[6];
                    SQLParams[0] = new SqlParameter("limm_id", LIMM_ID);
                    SQLParams[1] = new SqlParameter("limo_LabId", strLIMO_LabID);
                    SQLParams[2] = new SqlParameter("limt_TestID", strLIMT_TESTID);
                    SQLParams[3] = new SqlParameter("limo_Results", strLIMO_Results);
                    SQLParams[4] = new SqlParameter("Limo_Alarm", strLIMO_Alarm);
                    SQLParams[5] = new SqlParameter("TransferDttm", dttLIMO_CreatedDttm);
                    sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\result.txt");
                    sw.WriteLine(DateTime.Now.ToString() + " : " + LIMM_ID.ToString());
                    sw.WriteLine("\n" + DateTime.Now.ToString() + " : " + strLIMO_LabID.ToString());
                    sw.WriteLine("\n" + DateTime.Now.ToString() + " : " + strLIMT_TESTID.ToString());
                    sw.WriteLine("\n" + DateTime.Now.ToString() + " : " + strLIMO_Results.ToString());
                    sw.Close();
                    
                   objDAL.ExecSQLSPNonQuery(SQLParams, "sp_MachineOutput", Convert.ToInt32(DAL.DBVal.Sqlserver));
                    
                    SQLParams = null;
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

