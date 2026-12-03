using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using DeviceIntegration.GetTestDetails_WS;
using System.IO;
using System.Data.SqlClient;


class QueryCalling
{
    public StreamWriter sw;
    public static string GetQuery(string MacID, string SINID)
    {
        string Query = "";
        switch (DAL.DBClient)
        {
            case "MEDIINTERFACE":
                Query = "Select distinct Name,PatientID, Age,Sex,MachineTestID,BarCodeID as sampleno from [dbo].[VW_LI_TOTALTEST4PATIENT] where ";
                Query += "  MachineID='" + MacID + "' And BarCodeID='" + SINID + "'  ";
                break;
            case "MEDNET":
                Query = " Select distinct Name,Age,Sex,MRN PatientID,LIMT_TESTID MachineTestID,DOB,LIMT_TESTNAME  from VW_LI_TOTALTEST4PATIENTS where  LIMT_isCalculated=0  ";
                Query += " and   LIMM_ID='" + MacID + "' And SampleNo='" + SINID + "' ";
                break;
            case "MEDIINFOTEC":
                Query = " Select Distinct MachineTestID,NAME,AGE,SEX from V_LI_Total_Test4pat ";
                Query += " where Limm_ID='" + MacID + "' and Barcode='" + SINID + "'";
                break;
            case "AP.CLINIC":
                Query = " Select distinct PATIENTNAME NAME,eqp_param_ref_cd MachineTestID,SINID,SEX,AGE,SampleId  ";
                Query += " from labequip.vw_li_test_req where mst_equipment_id='" + MacID + "' and sinid='" + SINID + "'";
                break;
            case "APOLLO":
                Query = " Select distinct PATIENTNAME NAME,eqp_param_ref_cd MachineTestID,SINID,SEX,AGE,SampleId  ";
                Query += " from labequip.VW_LI_TEST_REQ_NEW where mst_equipment_id='" + MacID + "' and sinid='" + SINID + "'";
                break;
            case "TCS":
                //        SELECT Distinct PATIENTNAME AS NAME,SEX,MACHINE_TESTID AS MACHINETESTID from VW_LI_TEST_REQ where sinid='
                Query = " SELECT Distinct q.PATIENTNAME AS NAME,q.AGE,q.SEX,q.MACHINE_TESTID AS MACHINETESTID  ";
                Query += " from labequip.VW_LI_TEST_REQ q where q.sinid='" + SINID + "' AND q.MACHINE_ID='" + MacID + "'";
                break;
            case "PRIMEX":
                Query = " SELECT Distinct LIMT_TestID AS MachineTestID, NAME,AGE, ";
                Query += " case when sex='1' then 'M' when sex='2' then 'F' else 'M' end as SEX  ";
                Query += "from Vw_LI_Total_Tests where Limm_ID='" + MacID + "' and LII_SINID_ID='" + SINID + "' and  LIMT_isCalculated=0 and LIMT_IsActive=1";
                break;
            case "ATTUNE.BATCH":
                Query = " SELECT Distinct LIMT_TestID AS MachineTestID, NAME,AGE,sex  ";
                Query += "from Vw_LI_Total_Tests where Limm_ID='" + MacID + "' and LII_SINID_ID='" + SINID + "' and  LIMT_isCalculated=0 and LIMT_IsActive=1";
                break;
            case "THYROCARE":
                Query = " SELECT Distinct LIMT_TestID AS MachineTestID, NAME,AGE,sex  ";
                Query += "from Vw_LI_Total_Tests where Limm_ID='" + MacID + "' and LII_SINID_ID='" + SINID + "' and  LIMT_isCalculated=0 and LIMT_IsActive=1";
                break;
            case "CONTINENTAL":
                Query = " SELECT Distinct LIMT_TestID AS MachineTestID, NAME,AGE,SEX,LII_PatientID  PatientID ";
                Query += "from Vw_LI_TotalTest4Patients where Limm_ID='" + MacID + "' and LII_BarcodeID='" + SINID + "' and  LIMT_isCalculated=0 and LIMT_IsActive=1";
                break;
            case "SN":
                Query = " SELECT DISTINCT LIMT_TESTID MachineTestID From V_LI_TOTAL_TEST4PAT ";
                Query += "Where LIMM_Id='" + MacID + "' And LLI_TUBE_CD='" + SINID + "' and LLI_crt_DATE > Getdate()-1 ";
                break;
            case "INSTA":
                Query = " Select distinct Name,MRN PatientID, Age,DOB,Sex,LIMT_TESTID MachineTestID,mrn ,SampleNo from VW_LI_TOTALTEST4PATIENTS where LIMT_IsActive=1 and LIMT_isCalculated=0  ";
                Query += " and   LIMM_ID='" + MacID + "' And SampleNo='" + SINID + "' ";
                break;
            case "RAILWAY":
                Query = "Select Distinct LIMT_TESTID MachineTestId,LIRG_NAME Name,LIRG_GENDER Sex from vw_li_totaltest4patient ";
                Query += "where LIMM_ID='" + MacID + "' and LIRGD_BARCODE='" + SINID + "' and LIMT_isCalculated=0 and  LIMT_IsActive='1'";
                break;
        }
       StreamWriter sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Query.txt");
        sw.WriteLine(Query);
        sw.Close(); 
        return Query;
    }



    public static string GetQueryBulk(string MacID)
    {
        string Query = "";
        switch (DAL.DBClient)
        {
            case "INSTA":
                Query = " Select distinct Name,MRN PatientID, Age,DOB,Sex,LIMM_ID,Sampleno  from VW_LI_TOTALTEST4PATIENTS   where SampleNo not in (Select SampleNo from li_uploaddata Where LIMM_ID='" + MacID + "')";
                Query += " and   LIMM_ID='" + MacID + "'  ";
                break;
        }
        StreamWriter sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Query.txt");
        sw.WriteLine(Query);
        sw.Close();
        return Query;
    }

 
    
    
    
    
    public static string GetQueryInCondition(string MacID, string SINID)
    {
        string Query = "";
        switch (DAL.DBClient)
        {
            case "MEDIINFOTEC":
                Query = " Select Distinct MachineTestID,NAME,AGE,SEX from V_LI_Total_Test4pat ";
                Query += " where Limm_ID='" + MacID + "' and Barcode='" + SINID + "'";
                break;
            case "AP.CLINIC":
                Query = " Select distinct PATIENTNAME NAME,eqp_param_ref_cd MachineTestID,SINID,SEX,AGE,SampleId  ";
                Query += " from labequip.vw_li_test_req where mst_equipment_id='" + MacID + "' and sinid in('" + SINID + "')";
                break;
            case "APOLLO":
                Query = " Select distinct PATIENTNAME NAME,eqp_param_ref_cd MachineTestID,SINID,SEX,AGE,SampleId  ";
                Query += " from labequip.VW_LI_TEST_REQ_NEW where mst_equipment_id='" + MacID + "' and sinid='" + SINID + "'";
                break;
            case "TCS":
                //        SELECT Distinct PATIENTNAME AS NAME,SEX,MACHINE_TESTID AS MACHINETESTID from VW_LI_TEST_REQ where sinid='
                Query = " SELECT Distinct q.PATIENTNAME AS NAME,q.AGE,q.SEX,q.MACHINE_TESTID AS MACHINETESTID  ";
                Query += " from labequip.VW_LI_TEST_REQ q where q.sinid='" + SINID + "' AND q.MACHINE_ID='" + MacID + "'";
                break;
            case "PRIMEX":
                Query = " SELECT Distinct LIMT_TestID AS MachineTestID, NAME,AGE, ";
                Query += " case when sex='1' then 'M' when sex='2' then 'F' else 'M' end as SEX  ";
                Query += "from Vw_LI_Total_Tests where Limm_ID='" + MacID + "' and LII_SINID_ID='" + SINID + "' and  LIMT_isCalculated=0 and LIMT_IsActive=1";
                break;
            case "ATTUNE.BATCH":
                Query = " SELECT Distinct LIMT_TestID AS MachineTestID, NAME,AGE,sex  ";
                Query += "from Vw_LI_Total_Tests where Limm_ID='" + MacID + "' and LII_SINID_ID='" + SINID + "' and  LIMT_isCalculated=0 and LIMT_IsActive=1";
                break;
            case "THYROCARE":
                Query = " SELECT Distinct LIMT_TestID AS MachineTestID, NAME,AGE,sex  ";
                Query += "from Vw_LI_Total_Tests where Limm_ID='" + MacID + "' and LII_SINID_ID='" + SINID + "' and  LIMT_isCalculated=0 and LIMT_IsActive=1";
                break;
            case "CONTINENTAL":
                Query = " SELECT Distinct LIMT_TestID AS MachineTestID, NAME,AGE,SEX  ";
                Query += "from Vw_LI_TotalTest4Patients where Limm_ID='" + MacID + "' and LII_BarcodeID='" + SINID + "' and  LIMT_isCalculated=0 and LIMT_IsActive=1";
                break;
            case "SN":
                Query = " SELECT DISTINCT LIMT_TESTID MachineTestID From V_LI_TOTAL_TEST4PAT ";
                Query += "Where LIMM_Id='" + MacID + "' And LLI_TUBE_CD='" + SINID + "' and LLI_crt_DATE > Getdate()-1 ";
                break;
            case "INSTA":
                Query = " Select distinct Name,MRN PatientID, Age,DOB,Sex,LIMT_TESTID MachineTestID  from VW_LI_TOTALTEST4PATIENTS where LIMT_IsActive=1 and LIMT_isCalculated=0  ";
                Query += " and   LIMM_ID='" + MacID + "' And SampleNo in('" + SINID + "') ";
                break;
            case "RAILWAY":
                Query = "Select Distinct LIMT_TESTID MachineTestId,LIRG_NAME Name,LIRG_GENDER Sex from vw_li_totaltest4patient ";
                Query += "where LIMM_ID='" + MacID + "' and LIRGD_BARCODE='" + SINID + "' and LIMT_isCalculated=0 and  LIMT_IsActive='1'";

                break;
        }
        StreamWriter sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Query.txt");
        sw.WriteLine(Query);
        sw.Close();
        return Query;
    }

    public static string GetSearchQuery(string MacID, System.Windows.Forms.DateTimePicker dtp, string SINID)
    {
        string Query = "";
        switch (DAL.DBClient)
        {
            case "MEDIINFOTEC":
                Query = " Select Distinct BarCode  V_LI_Total_Test4pat ";
                Query += " where Limm_ID='" + MacID + "' and Convert(Varchar,Createddttm,103)= '" + dtp.Value.ToString("dd/MM/yyyy") + "'";
                break;
            case "AP.CLINIC":
                Query = " Select distinct sinid BarCode";
                Query += " from labequip.vw_li_test_req where mst_equipment_id='" + MacID + "' and ";
                break;
            case "APOLLO":
                Query = " Select distinct  sinid BarCode ";
                Query += " from labequip.VW_LI_TEST_REQ_NEW where mst_equipment_id='" + MacID + "' and ";
                break;
            case "TCS":
                Query = " SELECT Distinct sinid BarCode ";
                Query += " from labequip.VW_LI_TEST_REQ_NEW where  AND MST_EQUIPMENT_ID='" + MacID + "'";
                break;
            case "PRIMEX":
                Query = " SELECT Distinct sinid BarCode ";
                Query += " from Vw_LI_Total_Tests where Limm_ID='" + MacID + "' and  LIMT_isCalculated=0 and LIMT_IsActive=1";
                break;
            case "ATTUNE":
                Query = " SELECT Distinct BarCode ";
                Query += " from BidirectionalBarCodeDetails where DeviceID='" + MacID + "' and  CreatedAt like '%" + dtp.Value.ToString("d/M/yyyy") + "%' and BarCode like '%"+ SINID +"%' ";
                break;
        }
        return Query;
    }
    public  string GetBatchQuery(string MacID)
    {
        string Query = "";
        try
        {
            switch (DAL.DBClient)
            {
                //case "MEDIINFOTEC":
                //    Query = " Select Distinct BarCode  V_LI_Total_Test4pat ";
                //    Query += " where Limm_ID='" + MacID + "' and Convert(Varchar,Createddttm,103)= '" + dtp.Value.ToString("dd/MM/yyyy") + "'";
                //    break;
                //case "AP.CLINIC":
                //    Query = " Select distinct sinid BarCode";
                //    Query += " from labequip.vw_li_test_req where mst_equipment_id='" + MacID + "' and ";
                //    break;
                //case "APOLLO":
                //    Query = " Select distinct  sinid BarCode ";
                //    Query += " from labequip.VW_LI_TEST_REQ_NEW where mst_equipment_id='" + MacID + "' and ";
                //    break;
                //case "TCS":
                //    Query = " SELECT Distinct sinid BarCode ";
                //    Query += " from labequip.VW_LI_TEST_REQ_NEW where  AND MST_EQUIPMENT_ID='" + MacID + "'";
                //    break;
                //case "PRIMEX":
                //    Query = " SELECT Distinct sinid BarCode ";
                //    Query += " from Vw_LI_Total_Tests where Limm_ID='" + MacID + "' and  LIMT_isCalculated=0 and LIMT_IsActive=1";
                //    break;
                //case "ATTUNE":
                //    Query = " SELECT Distinct BarCode ";
                //    Query += " from BidirectionalBarCodeDetails where DeviceID='" + MacID + "' and  CreatedAt like '%" + dtp.Value.ToString("d/M/yyyy") + "%' order by BarCode asc";
                //    break;
                case "THYROCARE":
                    Query = " Select top 1 wl.barcode, wl.patient,wl.PatientAge from tbl_work_list wl where Convert(varchar,wl.orderdate ,103)= Convert(varchar,GETDATE(),103) ";
                    Query += "and wl.barcode not in(Select barcodeid from li_batchupload where limm_id=" + MacID + ") ";

                    break;
            }
        }
        catch (Exception excp)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Qery.txt");
            sw.WriteLine(DateTime.Now.ToString() + excp.Message);
            sw.Close();
            throw excp;
        }
        return Query;
    }
    public static string GetPendingBatchQuery(string MacID, System.Windows.Forms.DateTimePicker dtp)
    {
        string Query = "";
        switch (DAL.DBClient)
        {
            case "MEDIINFOTEC":
                Query = " Select  top 10 Distinct BarCode  V_LI_Total_Test4pat ";
                Query += " where Limm_ID='" + MacID + "' and Convert(Varchar,Createddttm,103)= '" + dtp.Value.ToString("dd/MM/yyyy") + "'";
                break;
            case "AP.CLINIC":
                Query = " Select distinct sinid BarCode";
                Query += " from labequip.vw_li_test_req where mst_equipment_id='" + MacID + "' and ";
                break;
            case "APOLLO":
                Query = " Select distinct  sinid BarCode ";
                Query += " from labequip.VW_LI_TEST_REQ_NEW where mst_equipment_id='" + MacID + "' and ";
                break;
            case "TCS":
                Query = " SELECT Distinct sinid BarCode ";
                Query += " from labequip.VW_LI_TEST_REQ_NEW where  AND MST_EQUIPMENT_ID='" + MacID + "'";
                break;
            case "PRIMEX":
                Query = " SELECT Distinct sinid BarCode ";
                Query += " from Vw_LI_Total_Tests where Limm_ID='" + MacID + "' and  LIMT_isCalculated=0 and LIMT_IsActive=1";
                break;
            case "ATTUNE":
                Query = " SELECT Distinct BarCode ";
                Query += " from BidirectionalBarCodeDetails where DeviceID='" + MacID + "' and  CreatedAt like '%" + dtp.Value.ToString("d/M/yyyy") + "%' and IsProcessed='N' order by BarCode asc";
                break;
        }
        return Query;
    }
    public DataTable GetPedingBarCodeInfo(string MacID, System.Windows.Forms.DateTimePicker dtp)
    {
        DataTable dt = new DataTable();
        try
        {
            DAL ObjDAL = new DAL();
            string Query;
            switch (DAL.DBClient)
            {
                case "MEDIINFOTEC":
                case "TCS":
                case "APOLLO":
                case "APOLLOCHENNAI":
                case "PRIMEX":
                case "AP.CLINIC":
                case "ATTUNE":
                    Query = GetPendingBatchQuery(MacID, dtp);
                    dt = ObjDAL.ExecuteReader(Query);
                    break;
            }
        }
        catch (Exception excp)
        {

        }
        return dt;
    }
    public DataTable GetSearchBarCodeInfo(string MacID, System.Windows.Forms.DateTimePicker dtp, string SINID)
    {
        DataTable dt = new DataTable();
        try
        {
            DAL ObjDAL = new DAL();
            string Query;
            switch (DAL.DBClient)
            {
                case "MEDIINFOTEC":
                case "TCS":
                case "APOLLO":
                case "APOLLOCHENNAI":
                case "PRIMEX":
                case "AP.CLINIC":
                case "ATTUNE":
                    Query = GetSearchQuery(MacID, dtp, SINID);
                    dt = ObjDAL.ExecuteReader(Query);
                    break;
            }
        }
        catch (Exception excp)
        {

        }
        return dt;
    }
    public DataTable GetBarCodeInfo(string MacID)
    {
        DataTable dt = new DataTable();
        try
        {
            DAL ObjDAL = new DAL();
            string Query;
            switch (DAL.DBClient)
            {
                case "THYROCARE":
                case "MEDIINFOTEC":
                case "TCS":
                case "APOLLO":
                case "APOLLOCHENNAI":
                case "PRIMEX":
                case "AP.CLINIC":
                case "ATTUNE":
                    Query = GetBatchQuery(MacID);
                    dt = ObjDAL.ExecuteReader(Query);
                    break;
            }
        }
        catch (Exception excp)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Qery.txt");
            sw.WriteLine(DateTime.Now.ToString() + excp.Message);
            sw.Close();

        }
        return dt;
    }
    public DataTable GetPatientInfoInCondition(string MacID, string SINID, string Client)
    {
        DataTable dt = new DataTable();
        try
        {
            DAL ObjDAL = new DAL();
            string Query;

            switch (DAL.DBClient)
            {
                case "MEDIINFOTEC":
                case "TCS":
                case "APOLLO":
                case "APOLLOCHENNAI":
                case "PRIMEX":
                case "AP.CLINIC":
                case "ATTUNE.BATCH":
                case "CONTINENTAL":
                case "SN":
                case "INSTA":
                case "RAILWAY":
                    Query = GetQueryInCondition(MacID, SINID);
                    dt = ObjDAL.ExecuteReader(Query);
                    break;
                case "THYROCARE":
                    dt = GetTestInfo(MacID, SINID);
                    break;
                case "ATTUNE":
                    dt = GetTestDet(SINID, MacID);
                    break;
            }
        }
        catch (Exception excp)
        {
            throw excp;
        }
        return dt;
    }


    public DataTable GetPatientInfo(string MacID, string SINID,string Client)
    {
        DataTable dt = new DataTable();
        try
        {
            DAL ObjDAL = new DAL();
            string Query;
            
            switch (DAL.DBClient)
            {
                case "MEDIINTERFACE":
                case "MEDIINFOTEC":
                case "TCS":
                case "APOLLO":
                case "APOLLOCHENNAI":
                case "PRIMEX":
                case "AP.CLINIC":
                case "ATTUNE.BATCH":
                case "CONTINENTAL":
                case "SN":
                case "INSTA":
                case "RAILWAY":
                Query = GetQuery(MacID, SINID);
                    dt = ObjDAL.ExecuteReader(Query);
                    sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\dt.txt");
                    sw.WriteLine(dt.Rows.Count.ToString());
                    sw.Close();
                    break;
                case "MEDNET":
                    Query = GetQuery(MacID, SINID);
                    dt = ObjDAL.ExecuteReader(Query);
                    sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\dt.txt");
                    sw.WriteLine(dt.Rows.Count.ToString());
                    sw.Close();
                    break;
                case "THYROCARE":
                    dt = GetTestInfo(MacID, SINID);
                    break;
                case "ATTUNE":
                    dt = GetTestDet(SINID, MacID);    
                    break;
            }
        }
        catch (Exception excp)
        {
            StreamWriter sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error.txt");
            sw.WriteLine(excp.Message);
            sw.Close(); 
            throw excp;
        }
        return dt;
    }


    public DataTable GetPatientInfoBulk(string MacID,  string Client)
    {
        DataTable dt = new DataTable();
        try
        {
            DAL ObjDAL = new DAL();
            string Query;

            switch (DAL.DBClient)
            {
                case "INSTA":
                    Query = GetQueryBulk(MacID);
                    dt = ObjDAL.ExecuteReader(Query);
                    break;
            }
        }
        catch (Exception excp)
        {
            StreamWriter sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error.txt");
            sw.WriteLine(excp.Message);
            sw.Close();
            throw excp;
        }
        return dt;
    }



    //public DataTable SP_GetTestList(string MacID, string SINID, string strToinstID)
    //{

    //    DataTable dt = new DataTable();
    //    try
    //    {

    //        DAL objDAL = new DAL();
    //        SqlParameter[] SQLParams = new SqlParameter[3];
    //        SQLParams[0] = new SqlParameter("@LIMM_ID", strLimmId);
    //        SQLParams[1] = new SqlParameter("@ToinstID", strToinstID);
    //        SQLParams[2] = new SqlParameter("@Barcode", strBarcode);
    //        dt = objDAL.ExecSPDatatable(SQLParams, "sp_GetTestList");
    //        SQLParams = null;
    //        return dt;
    //    }
    //    catch (Exception ex)
    //    {

    //        StreamWriter sw;
    //        sw = File.AppendText(System.Windows.Forms.Application.StartupPath + "\\SPLogFile.txt");
    //        sw.WriteLine("Error Occured in SPTestList" + ex.Message + ":" + strLimmId);
    //        sw.Close();
    //        throw ex;
    //    }
    //    finally
    //    {
    //        objDAL = null;
    //        SQLParams = null;


    //    }
    //}

    public DataTable GetTestInfo(string MacID, string SinID)
    {
        DataTable dt = new DataTable();
        DAL ObjDAL = new DAL();
        System.Data.SqlClient.SqlParameter[] SqlParam=new System.Data.SqlClient.SqlParameter[2];
        try
        {
            SqlParam[0] = new System.Data.SqlClient.SqlParameter("BarCode", SinID);
            SqlParam[1] = new System.Data.SqlClient.SqlParameter("LIMM_ID", MacID);
            dt = ObjDAL.ExecSQLSPReader(SqlParam, "sp_TotalTest4Patient");
        }
        catch (Exception excp)
        { }
        return dt;
    }
    public DataTable GetTestDet(string strBarcode, string strMacID)
    {
        List<DeviceImportData> lstBarcode = new List<DeviceImportData>();
        DeviceImportData ObjDIData = new DeviceImportData();
        IntegrationServicesSoapClient Obj = new IntegrationServicesSoapClient();
        DataTable dtInfo = new DataTable();
        int transtatus = -1;
        DeviceImportData[] objDI;
        try
        {
            ObjDIData.BarCode = strBarcode.ToString().Trim();
            lstBarcode.Add(ObjDIData);
            objDI = Obj.GetTestCodesForBarCodes(strMacID.ToString(), lstBarcode.ToArray(), "", out transtatus);
            dtInfo = ConverIntoTable(objDI);
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText("c:\\Error_Log_MediInterface.log");
            sw.WriteLine(DateTime.Now + " : Calling WebService : " + ex.Message);
            sw.Close();
            throw ex;
        }
        return dtInfo;
    }
    private DataTable ConverIntoTable(DeviceImportData[] objDI)
    {
        DataTable dt;
        try
        {
            dt = CreateDataTable();
            for (int i = 0; i <= objDI.Length - 1; i++)
            {
                DataRow row = dt.NewRow();

                row["MachineTestID"] = objDI[i].TestCode.ToString();
                row["Name"] = objDI[i].PatientName.ToString();
                row["age"] = objDI[i].PatientAge.ToString();
                row["sex"] = objDI[i].PatientSex.ToString();
                row["PatientID"] = objDI[i].PatientNumber.ToString();
                //row["SINID"] = objDI[i].BarCode.ToString();
                dt.Rows.Add(row);
            }
            return dt;
        }
        catch (Exception excp)
        {
            throw excp;
        }
        finally
        { }
    }
    public DataTable CreateDataTable()
    {
        try
        {
            DataTable dtTemp = new DataTable();
            dtTemp.TableName = "TotalTest4Patient"; //Very important to set the table name when serializing datatables
            dtTemp.Columns.Add(new DataColumn("MachineTestID", typeof(string)));
            dtTemp.Columns.Add(new DataColumn("Name", typeof(string)));
            dtTemp.Columns.Add(new DataColumn("age", typeof(string)));
            dtTemp.Columns.Add(new DataColumn("sex", typeof(string)));
            dtTemp.Columns.Add(new DataColumn("MacName", typeof(string)));
            dtTemp.Columns.Add(new DataColumn("PatientID", typeof(string)));
            dtTemp.Columns.Add(new DataColumn("SampleType", typeof(string)));
            return dtTemp;
        }
        catch (Exception excp)
        {
            throw excp;
        }
    }
    public string ResultTypeDefinition(string MachineID, string MachineResult)
    {
        DataSet ds;
        try
        {
            ds = new DataSet();
            ds.ReadXml(@"ResultTypeDefinition.xml", XmlReadMode.Auto);
            foreach(DataTable Dt in ds.Tables)
            {
                foreach (DataRow dr in Dt.Rows)
                {


                }
            }
        }
        catch (Exception excp)
        {

        }
        return "";
    }

    public static string GetPendingSampleIDQuery(string MacID)
    {
        string Query = "";
        try
        {
            switch (DAL.DBClient)
            {
                case "MEDIINFOTEC":
                    Query = " Select distinct top 10 BarCode  V_LI_Total_Test4pat ";
                    Query += " where Limm_ID='" + MacID + "' and GETDATE()-1 and ";
                    Query += " Barcode not in( Select distinct Barcode LI_UploadSample where liu_createddttm>GETDATE()-1)";
                    break;
                case "AP.CLINIC":
                    Query = " Select distinct sinid BarCode";
                    Query += " from labequip.vw_li_test_req where mst_equipment_id='" + MacID + "' and ";
                    break;
                case "APOLLO":
                    Query = " Select distinct  sinid BarCode ";
                    Query += " from labequip.VW_LI_TEST_REQ_NEW where mst_equipment_id='" + MacID + "' and ";
                    break;
                case "TCS":
                    Query = " SELECT Distinct sinid BarCode ";
                    Query += " from labequip.VW_LI_TEST_REQ_NEW where  AND MST_EQUIPMENT_ID='" + MacID + "'";
                    break;
                case "PRIMEX":
                    Query = " SELECT Distinct sinid BarCode ";
                    Query += " from Vw_LI_Total_Tests where Limm_ID='" + MacID + "' and  LIMT_isCalculated=0 and LIMT_IsActive=1";
                    break;
                case "ATTUNE":
                    //Query = " SELECT Distinct BarCode ";
                    //Query += " from BidirectionalBarCodeDetails where DeviceID='" + MacID + "' and  CreatedAt like '%" + dtp.Value.ToString("d/M/yyyy") + "%' and IsProcessed='N' order by BarCode asc";
                    break;
            }
        }
        catch (Exception excp)
        { }
        return Query;
    }
  
    public DataTable GetPedingBarCodeInfo(string MacID)
    {
        DataTable dt = new DataTable();
        try
        {
            DAL ObjDAL = new DAL();
            string Query;
            switch (DAL.DBClient)
            {
                case "MEDIINFOTEC":
                case "TCS":
                case "APOLLO":
                case "APOLLOCHENNAI":
                case "PRIMEX":
                case "AP.CLINIC":
                case "ATTUNE":
                    Query = GetPendingSampleIDQuery(MacID);
                    dt = ObjDAL.ExecuteReader(Query);
                    break;
            }
        }
        catch (Exception excp)
        {

        }
        return dt;
    }

    public DataTable GetPatientInfo(string MacID, string SINID)
    {
        DAL ObjDAL = new DAL();
        string Query = "";
        DataTable dt = new DataTable();
        try
        {
            switch (DAL.DBClient)
            {
                case "MEDIINFOTEC":
                    Query = " Select Distinct MachineTestID,NAME,AGE,SEX from V_LI_Total_Test4pat ";
                    Query += " where Limm_ID='" + MacID + "' and Barcode='" + SINID + "'";
                    dt = ObjDAL.ExecuteReader(Query);
                    break;
                case "AP.CLINIC":
                    Query = " Select distinct PATIENTNAME NAME,eqp_param_ref_cd MachineTestID,SINID,SEX,AGE,SampleId  ";
                    Query += " from labequip.vw_li_test_req where mst_equipment_id='" + MacID + "' and sinid='" + SINID + "'";
                    break;
                case "APOLLO":
                    Query = " Select distinct PATIENTNAME NAME,eqp_param_ref_cd MachineTestID,SINID,SEX,AGE,SampleId  ";
                    Query += " from labequip.VW_LI_TEST_REQ_NEW where mst_equipment_id='" + MacID + "' and sinid='" + SINID + "'";
                    break;
                case "TCS":
                    Query = " SELECT Distinct q.PATIENTNAME AS NAME,q.AGE,q.SEX,q.MACHINE_TESTID AS MACHINETESTID  ";
                    Query += " from labequip.VW_LI_TEST_REQ q where q.sinid='" + SINID + "' AND q.MACHINE_ID='" + MacID + "'";
                    break;
                case "PRIMEX":
                    Query = " SELECT Distinct LIMT_TestID AS MachineTestID, NAME,AGE, ";
                    Query += " case when sex='1' then 'M' when sex='2' then 'F' else 'M' end as SEX  ";
                    Query += "from Vw_LI_Total_Tests where Limm_ID='" + MacID + "' and LII_SINID_ID='" + SINID + "' and  LIMT_isCalculated=0 and LIMT_IsActive=1";
                    break;
                case "ATTUNE.BATCH":
                    Query = " SELECT Distinct LIMT_TestID AS MachineTestID, NAME,AGE,sex  ";
                    Query += "from Vw_LI_Total_Tests where Limm_ID='" + MacID + "' and LII_SINID_ID='" + SINID + "' and  LIMT_isCalculated=0 and LIMT_IsActive=1";
                    break;
                case "THYROCARE":
                    Query = " SELECT Distinct LIMT_TestID AS MachineTestID, NAME,AGE,sex  ";
                    Query += "from Vw_LI_Total_Tests where Limm_ID='" + MacID + "' and LII_SINID_ID='" + SINID + "' and  LIMT_isCalculated=0 and LIMT_IsActive=1";
                    break;
                case "CONTINENTAL":
                    Query = " SELECT Distinct LIMT_TestID AS MachineTestID, NAME,AGE,SEX  ";
                    Query += "from Vw_LI_TotalTest4Patients where Limm_ID='" + MacID + "' and LII_BarcodeID='" + SINID + "' and  LIMT_isCalculated=0 and LIMT_IsActive=1";
                    break;
                case "SN":
                    Query = " SELECT DISTINCT LIMT_TESTID MachineTestID From V_LI_TOTAL_TEST4PAT ";
                    Query += "Where LIMM_Id='" + MacID + "' And LLI_TUBE_CD='" + SINID + "' and LLI_crt_DATE > Getdate()-1 ";
                    break;
                case "INSTA":
                    Query = " Select distinct Name,Age,DOB,Sex,LIMT_TESTID MachineTestID  from VW_LI_TOTALTEST4PATIENTS where LIMT_IsActive=1 and LIMT_isCalculated=0  ";
                    Query += " and   LIMM_ID='" + MacID + "' And SampleNo='" + SINID + "' ";
                    break;
            }
        }
        catch (Exception excp)
        { }
        return dt;
    }
 
    public void InsertBatchSampleID(string MacID, string SampleID)
    {
        DAL ObjDAL = new DAL();
        string Query = "";
        try
        {
            switch (DAL.DBClient)
            {
                case "MEDIINFOTEC":
                    Query = " INSERT INTO LI_BATCHUPLOAD(LIMM_ID,LIMO_LABID,LIU_DATETIME)VALUES('" + MacID + "','" + SampleID + "',GETDATE()) ";
                    ObjDAL.ExecuteNonQuery(Query);
                    break;
                case "AP.CLINIC":
                    Query = " Select distinct sinid BarCode";
                    Query += " from labequip.vw_li_test_req where mst_equipment_id='" + MacID + "' and ";
                    break;
                case "APOLLO":
                    Query = " Select distinct  sinid BarCode ";
                    Query += " from labequip.VW_LI_TEST_REQ_NEW where mst_equipment_id='" + MacID + "' and ";
                    break;
                case "TCS":
                    Query = " SELECT Distinct sinid BarCode ";
                    Query += " from labequip.VW_LI_TEST_REQ_NEW where  AND MST_EQUIPMENT_ID='" + MacID + "'";
                    break;
                case "PRIMEX":
                    Query = " SELECT Distinct sinid BarCode ";
                    Query += " from Vw_LI_Total_Tests where Limm_ID='" + MacID + "' and  LIMT_isCalculated=0 and LIMT_IsActive=1";
                    break;
                case "ATTUNE":
                    //Query = " SELECT Distinct BarCode ";
                    //Query += " from BidirectionalBarCodeDetails where DeviceID='" + MacID + "' and  CreatedAt like '%" + dtp.Value.ToString("d/M/yyyy") + "%' and IsProcessed='N' order by BarCode asc";
                    break;
            }
        }
        catch (Exception excp)
        { }
    }
}