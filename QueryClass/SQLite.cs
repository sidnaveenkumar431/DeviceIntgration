using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;
using System.Configuration;
namespace DeviceIntegration.DAL
{
    public class SQLite
    {
        SQLiteConnection SqliteCon;
        SQLiteCommand SqliteCom;
        SQLiteDataReader Sqlitedr;
        
        public static string SqliteConnectionString;
        private string strSqliteConString;
        private string ScalarValue;

        DataTable dt;
        System.IO.StreamWriter sw;
        public SQLite()
        {
            try
            {
                strSqliteConString = SQLite.SqliteConnectionString;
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
               using (SqliteCon = new SQLiteConnection(strSqliteConString))
                {
                    SqliteCon.Open();

                    using (SqliteCom = new SQLiteCommand())
                    {
                        SqliteCom.CommandType = CommandType.Text;
                        SqliteCom.Connection = SqliteCon;
                        SqliteCom.CommandText = strQuery;

                        SqliteCom.ExecuteNonQuery();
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

                using (SqliteCon = new SQLiteConnection(strSqliteConString))
                {
                    SqliteCon.Open();

                    using (SqliteCom = new SQLiteCommand())
                    {
                        SqliteCom.CommandType = CommandType.Text;
                        SqliteCom.CommandText = strQuery;
                        SqliteCom.Connection = SqliteCon;
                        ScalarValue = Convert.ToString(SqliteCom.ExecuteScalar());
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
                using (SqliteCon = new SQLiteConnection(strSqliteConString))
                {
                    SqliteCon.Open();

                    using (SqliteCom = new SQLiteCommand())
                    {
                        SqliteCom.CommandType = CommandType.Text;
                        SqliteCom.CommandText = strQuery;
                        SqliteCom.Connection = SqliteCon;
                        Sqlitedr = SqliteCom.ExecuteReader();
                        dt.Load(Sqlitedr);
                        Sqlitedr.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_Log_MediInterface.log");
                sw.WriteLine(DateTime.Now + " : SQLiteExecuteReader : " + strQuery + ":" + ex.Message);
                sw.Close();
            }
            finally
            {
                if (SqliteCon.State == ConnectionState.Open)
                    SqliteCon.Close();
                SqliteCon = null;
            }
            return dt;

        }
        public DataTable ExecuteAdapter(string strQuery)
        {
            try
            {
                dt = new DataTable();
                using (SqliteCon = new SQLiteConnection(strSqliteConString))
                {
                    SqliteCon.Open();
                    using (SqliteCom = new SQLiteCommand())
                    {
                        SqliteCom = SqliteCon.CreateCommand();
                        SqliteCom.CommandText = strQuery;
                        SQLiteDataAdapter adptr = new SQLiteDataAdapter(SqliteCom);
                        adptr.Fill(dt);
                        //  Sqlitedr.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_Log_MediInterface.log");
                sw.WriteLine(DateTime.Now + " : SQLiteExecuteReader : " + strQuery + ":" + ex.Message);
                sw.Close();
            }
            finally
            {
                if (SqliteCon.State == ConnectionState.Open)
                    SqliteCon.Close();
                SqliteCon = null;
            }
            return dt;
        }
    }
}