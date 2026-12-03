using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Configuration;
namespace DeviceIntegration.DAL
{
    public class SqlServer
    {
        SqlConnection SqlCon;
        SqlCommand SqlCom;
        SqlDataReader Sqldr;

        public static string SqlServerConnectionString;
        private string strSqlConString;
        private string ScalarValue;

        DataTable dt;
        System.IO.StreamWriter sw;
        public SqlServer()
        {
            try
            {
                strSqlConString = SqlServer.SqlServerConnectionString;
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
                using (SqlCon = new SqlConnection(strSqlConString))
                {
                    SqlCon.Open();

                    using (SqlCom = new SqlCommand())
                    {
                        SqlCom.CommandType = CommandType.Text;
                        SqlCom.Connection = SqlCon;
                        SqlCom.CommandText = strQuery;

                        SqlCom.ExecuteNonQuery();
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

                using (SqlCon = new SqlConnection(strSqlConString))
                {
                    SqlCon.Open();

                    using (SqlCom = new SqlCommand())
                    {
                        SqlCom.CommandType = CommandType.Text;
                        SqlCom.CommandText = strQuery;
                        SqlCom.Connection = SqlCon;
                        ScalarValue = Convert.ToString(SqlCom.ExecuteScalar());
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
                using (SqlCon = new SqlConnection(strSqlConString))
                {
                    SqlCon.Open();

                    using (SqlCom = new SqlCommand())
                    {
                        SqlCom.CommandType = CommandType.Text;
                        SqlCom.CommandText = strQuery;
                        SqlCom.Connection = SqlCon;
                        Sqldr = SqlCom.ExecuteReader();
                        dt.Load(Sqldr);
                        Sqldr.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_Log_MediInterface.log");
                sw.WriteLine(DateTime.Now + " : SqlExecuteReader : " + strQuery + ":" + ex.Message);
                sw.Close();
            }
            finally
            {
                if (SqlCon.State == ConnectionState.Open)
                    SqlCon.Close();
                SqlCon = null;
            }
            return dt;

        }
        public DataTable ExecuteAdapter(string strQuery)
        {
            try
            {
                dt = new DataTable();
                using (SqlCon = new SqlConnection(strSqlConString))
                {
                    SqlCon.Open();
                    using (SqlCom = new SqlCommand())
                    {
                        SqlCom = SqlCon.CreateCommand();
                        SqlCom.CommandText = strQuery;
                        SqlDataAdapter adptr = new SqlDataAdapter(SqlCom);
                        adptr.Fill(dt);
                        //  Sqldr.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_Log_MediInterface.log");
                sw.WriteLine(DateTime.Now + " : SqlExecuteReader : " + strQuery + ":" + ex.Message);
                sw.Close();
            }
            finally
            {
                if (SqlCon.State == ConnectionState.Open)
                    SqlCon.Close();
                SqlCon = null;
            }
            return dt;
        }
    }
}