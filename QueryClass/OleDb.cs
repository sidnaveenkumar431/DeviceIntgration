using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;
using System.Configuration;
namespace DeviceIntegration.DAL
{
    public class OleDb
    {
        OleDbConnection OleDbCon;
        OleDbCommand OleDbCom;
        OleDbDataReader OleDbdr;

        public static string OleDbConnectionString;
        private string strOleDbConString;
        private string ScalarValue;

        DataTable dt;
        System.IO.StreamWriter sw;
        public OleDb()
        {
            try
            {
                strOleDbConString = OleDb.OleDbConnectionString;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void ExecuteNonQuery(string strQuery)
        {
            try
            {
                using (OleDbCon = new OleDbConnection(strOleDbConString))
                {
                    OleDbCon.Open();

                    using (OleDbCom = new OleDbCommand())
                    {
                        OleDbCom.CommandType = CommandType.Text;
                        OleDbCom.Connection = OleDbCon;
                        OleDbCom.CommandText = strQuery;

                        OleDbCom.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_Log_MediInterface.log");
                sw.WriteLine(DateTime.Now + " : ExeNonQuery : " + ex.Message);
                sw.Close();
            }
            finally
            {

            }
        }
        public string ExecuteScalar(string strQuery)
        {
            try
            {
                ScalarValue = null;

                using (OleDbCon = new OleDbConnection(strOleDbConString))
                {
                    OleDbCon.Open();

                    using (OleDbCom = new OleDbCommand())
                    {
                        OleDbCom.CommandType = CommandType.Text;
                        OleDbCom.CommandText = strQuery;
                        OleDbCom.Connection = OleDbCon;
                        ScalarValue = Convert.ToString(OleDbCom.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_Log_MediInterface.log");
                sw.WriteLine(DateTime.Now + " : ExeScalar : " + ex.Message);
                sw.Close();
            }
            finally
            {

            }
            return ScalarValue;
        }
        public DataTable ExecuteReader(string strQuery)
        {
            try
            {
                dt = new DataTable();
                using (OleDbCon = new OleDbConnection(strOleDbConString))
                {
                    OleDbCon.Open();

                    using (OleDbCom = new OleDbCommand())
                    {
                        OleDbCom.CommandType = CommandType.Text;
                        OleDbCom.CommandText = strQuery;
                        OleDbCom.Connection = OleDbCon;
                        OleDbdr = OleDbCom.ExecuteReader();
                        dt.Load(OleDbdr);
                        OleDbdr.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_Log_MediInterface.log");
                sw.WriteLine(DateTime.Now + " : OleDbExecuteReader : " + strQuery + ":" + ex.Message);
                sw.Close();
            }
            finally
            {
                if (OleDbCon.State == ConnectionState.Open)
                    OleDbCon.Close();
                OleDbCon = null;
            }
            return dt;

        }
        public DataTable ExecuteAdapter(string strQuery)
        {
            try
            {
                dt = new DataTable();
                using (OleDbCon = new OleDbConnection(strOleDbConString))
                {
                    OleDbCon.Open();
                    using (OleDbCom = new OleDbCommand())
                    {
                        OleDbCom = OleDbCon.CreateCommand();
                        OleDbCom.CommandText = strQuery;
                        OleDbDataAdapter adptr = new OleDbDataAdapter(OleDbCom);
                        adptr.Fill(dt);
                        //  OleDbdr.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_Log_MediInterface.log");
                sw.WriteLine(DateTime.Now + " : OleDbExecuteReader : " + strQuery + ":" + ex.Message);
                sw.Close();
            }
            finally
            {
                if (OleDbCon.State == ConnectionState.Open)
                    OleDbCon.Close();
                OleDbCon = null;
            }
            return dt;
        }
    }
}