using System;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;
using System.Text;
using System.Data.OleDb;
using System.Data.OracleClient;
using System.Windows.Forms;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Data.SQLite;
using MySql.Data.MySqlClient;
using System.Threading.Tasks;

/// <summary>
/// Summary description for MyClass
/// </summary>
public class DAL
{
    public enum DBVal : int { Sqlserver = 1, Oracle, MySql, SqLite,Access };

    public static int DBValue;
    public static string DBClient;

    SqlConnection SqlCon;
    SqlCommand SqlCom;
    SqlDataReader SqlDr;
    SqlTransaction SqlTrans;

    SQLiteConnection SqLiteCon;
    SQLiteCommand SqLiteCom;
    SQLiteDataReader SqLitedr;
    
    OleDbConnection AccCon;
    OleDbCommand AccCom;
    OleDbDataReader AccDr;

    OracleConnection OraCon;
    OracleCommand OraCom;
    OracleDataReader OraDr;

    MySqlConnection MySqlCon;
    MySqlCommand MySqlCom;
    MySqlDataAdapter MySqlDA;
    MySqlDataReader MySqlDR;

    DataTable dt;

    string strSqliteConString;
    string strSqlConString;
    string strOracleConString;
    string strAccessConString;
    string strMySqlConString;

    StreamWriter sw;
    
    public DAL()
    {
        strSqliteConString= ConfigurationManager.AppSettings["SqLiteCon"].ToString();
        strSqlConString= ConfigurationManager.AppSettings["SqlCon"].ToString();
        strOracleConString= ConfigurationManager.AppSettings["OracleCon"].ToString();
        strAccessConString = ConfigurationManager.AppSettings["AccessCon"].ToString();
        strMySqlConString = ConfigurationManager.AppSettings["MySqlCon"].ToString();

        DBValue = Convert.ToInt32(ConfigurationManager.AppSettings["DB"].ToString());
        DBClient = ConfigurationManager.AppSettings["Client"].ToString();
         
    }
    public DataTable ExecuteReader(string strQuery)
    {
        try
        {
            switch (DBValue)
            {

                case 1:
                    using (SqlCon = new SqlConnection(strSqlConString))
                    {
                        SqlCon.Open();
                        using (SqlCom = new SqlCommand())
                        {
                            SqlCom.CommandType = CommandType.Text;
                            SqlCom.CommandText = strQuery;
                            SqlCom.Connection = SqlCon;
                            SqlDr = SqlCom.ExecuteReader();
                            dt = new DataTable();
                            dt.Load(SqlDr);
                        }
                    }
                    break;
                case 2:
                    using (OraCon = new OracleConnection(strOracleConString))
                    {
                        OraCon.Open();
                        using (OraCom = new OracleCommand())
                        {
                            OraCom.CommandType = CommandType.Text;
                            OraCom.CommandText = strQuery;
                            OraCom.Connection = OraCon;
                            OraDr = OraCom.ExecuteReader();
                            dt = new DataTable();
                            dt.Load(OraDr);
                        }
                    }
                    break;
                case 3:
                    using (MySqlCon = new MySqlConnection(strMySqlConString))
                    {
                        MySqlCon.Open();
                        using (MySqlCom = new MySqlCommand())
                        {
                            MySqlCom.CommandType = CommandType.Text;
                            MySqlCom.CommandText = strQuery;
                            MySqlCom.Connection = MySqlCon;
                            MySqlDR = MySqlCom.ExecuteReader();
                            dt = new DataTable();
                            dt.Load(MySqlDR);
                        }
                    }
                    break;
                case 4:
                    using (SqLiteCon = new SQLiteConnection(strSqliteConString))
                    {
                        SqLiteCon.Open();
                        using (SqLiteCom = new SQLiteCommand())
                        {
                            SqLiteCom.CommandType = CommandType.Text;
                            SqLiteCom.CommandText = strQuery;
                            SqLiteCom.Connection = SqLiteCon;
                            SqLitedr = SqLiteCom.ExecuteReader();
                            dt = new DataTable();
                            dt.Load(SqLitedr);
                        }
                    }
                    break;
                case 5:
                    using (AccCon = new OleDbConnection(strAccessConString))
                    {
                        AccCon.Open();
                        using (AccCom = new OleDbCommand())
                        {
                            AccCom.CommandType = CommandType.Text;
                            AccCom.CommandText = strQuery;
                            AccCom.Connection = AccCon;
                            AccDr = AccCom.ExecuteReader();
                            dt = new DataTable();
                            dt.Load(AccDr);
                        }
                    }
                    break;

            }
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\logfile.txt");
            sw.WriteLine(DateTime.Now + ":" + strQuery + "-" + ex.Message);
            sw.Close();
        }
        finally
        {
            
        }
        return dt;

    }
    public void ExecuteNonQuery(string strQuery)
    {
        try
        {
            switch (DBValue)
            {

                case 1:
                    using (SqlCon = new SqlConnection(strSqlConString))
                    {
                        SqlCon.Open();
                        using (SqlCom = new SqlCommand())
                        {
                            SqlCom.CommandType = CommandType.Text;
                            SqlCom.CommandText = strQuery;
                            SqlCom.Connection = SqlCon;
                            SqlCom.ExecuteNonQuery();
                        }
                    }
                    break;
                case 2:
                    using (OraCon = new OracleConnection(strOracleConString))
                    {
                        OraCon.Open();
                        using (OraCom = new OracleCommand())
                        {
                            OraCom.CommandType = CommandType.Text;
                            OraCom.CommandText = strQuery;
                            OraCom.Connection = OraCon;
                            OraCom.ExecuteNonQuery();
                        }
                    }
                    break;
                case 3:
                    using (MySqlCon = new MySqlConnection(strMySqlConString))
                    {
                        MySqlCon.Open();
                        using (MySqlCom = new MySqlCommand())
                        {
                            MySqlCom.CommandType = CommandType.Text;
                            MySqlCom.CommandText = strQuery;
                            MySqlCom.Connection = MySqlCon;
                            MySqlCom.ExecuteNonQuery();
                        }
                    }
                    break;
                case 4:
                    using (SqLiteCon = new SQLiteConnection(strSqliteConString))
                    {
                        SqLiteCon.Open();
                        using (SqLiteCom = new SQLiteCommand())
                        {
                            SqLiteCom.CommandType = CommandType.Text;
                            SqLiteCom.CommandText = strQuery;
                            SqLiteCom.Connection = SqLiteCon;
                            SqLiteCom.ExecuteNonQuery();
                        }
                    }
                    break;
                case 5:
                    using (AccCon = new OleDbConnection(strAccessConString))
                    {
                        AccCon.Open();
                        using (AccCom = new OleDbCommand())
                        {
                            AccCom.CommandType = CommandType.Text;
                            AccCom.CommandText = strQuery;
                            AccCom.Connection = AccCon;
                            AccCom.ExecuteNonQuery();
                        }
                    }
                    break;
            }
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\logfile.txt");
            sw.WriteLine(DateTime.Now + ":" + strQuery + "-" + ex.Message);
            sw.Close();
        }
        finally
        {

        }
    }

    public DataTable getDataTable(string str, int DBaseValue)
    {
        try
        {
            if (DBaseValue == Convert.ToInt16(DBVal.Sqlserver))
            {
                SqlCon.Open();
                SqlCom = new SqlCommand(str, SqlCon);
                SqlDr = SqlCom.ExecuteReader();
                dt = new DataTable();
                dt.Load(SqlDr);
                SqlCon.Close();
            }
            else if (DBaseValue == Convert.ToInt16(DBVal.Access))
            {
                AccCon.Open();
                AccCom = new OleDbCommand(str, AccCon);
                AccDr = AccCom.ExecuteReader();
                dt = new DataTable();
                dt.Load(AccDr);
                AccCon.Close();
            }

            else if (DBaseValue == Convert.ToInt16(DBVal.MySql))
            {
                MySqlCon = new  MySqlConnection(strMySqlConString);
                MySqlCon.Open();
                MySqlCom = new MySqlCommand(str, MySqlCon);
                MySqlDR = MySqlCom.ExecuteReader();
                dt = new DataTable();
                dt.Load(MySqlDR);
                MySqlCon.Close();
            }
            else if (DBaseValue == Convert.ToInt16(DBVal.Oracle))
            {
                OraCon = new OracleConnection(strOracleConString);

                OraCon.Open();
                OraCom = new OracleCommand(str, OraCon);
                OraDr = OraCom.ExecuteReader();
                dt = new DataTable();
                dt.Load(OraDr);
                OraCon.Close();
            }

            else if (DBaseValue == Convert.ToInt16(DBVal.SqLite))
            {

                if (SqLiteCon.State == ConnectionState.Open)
                {
                    SqLiteCon.Close();
                }
                SqLiteCon.Open();
                SqLiteCom = new SQLiteCommand(str, SqLiteCon);
                SqLitedr = SqLiteCom.ExecuteReader();
                dt = new DataTable();
                dt.Load(SqLitedr);
                SqLiteCon.Close();
            }

            return dt;
        }
        catch (Exception ex)
        {
            SqlCon.Close();
            OraCon.Close();
            StreamWriter sw;
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\logfile.txt");
            sw.WriteLine(DateTime.Now + ":" + str + "-" + ex.Message);
            sw.Close();

            throw ex;
        }
        finally
        {

        }

    }
    public string getScalar(string str, int DBaseValue)
    {
        string st;
        st = null;
        try
        {
            if (DBaseValue == Convert.ToInt16(DBVal.Sqlserver))
            {


                if (SqlCon.State == ConnectionState.Open)
                {
                    SqlCon.Close();
                }
                SqlCon.Open();
                SqlCom = new SqlCommand(str, SqlCon);
                st = Convert.ToString(SqlCom.ExecuteScalar());
                SqlCon.Close();

            }
            else if (DBaseValue == Convert.ToInt16(DBVal.Access))
            {
                AccCon.Open();
                AccCom = new OleDbCommand(str, AccCon);
                st = (string)AccCom.ExecuteScalar();
                AccCon.Close();

            }
            else if (DBaseValue == Convert.ToInt16(DBVal.Oracle))
            {
                if (OraCon.State == ConnectionState.Open)
                {
                    OraCon.Close();
                }
                OraCon.Open();

                OraCom = new OracleCommand(str, OraCon);
                st = Convert.ToString(OraCom.ExecuteScalar());

                OraCon.Close();

            }
            return st;
        }
        catch (Exception ex)
        {

            OraCon.Close();
            SqlCon.Close();


            StreamWriter sw;
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\logfile.txt");

            sw.WriteLine(DateTime.Now + ":" + str + "-" + ex.Message);
            sw.Close();

            throw ex;
        }
        finally
        {
            SqlCon.Close();
            OraCon.Close();
            SqlCon.Dispose();
            OraCon.Dispose();
        }
    }
    public void getExecuteNonQuery(string str, int DBaseValue)
    {
        try
        {
            if (DBaseValue == Convert.ToInt16(DBVal.Sqlserver))
            {
                if (SqlCon.State == ConnectionState.Open)
                {
                    SqlCon.Close();
                }
                SqlCon.Open();
                SqlCom = new SqlCommand(str, SqlCon);
                SqlCom.ExecuteNonQuery();
                SqlCon.Close();
            }
            else if (DBaseValue == Convert.ToInt16(DBVal.Access))
            {
                AccCon.Open();
                AccCom = new OleDbCommand(str, AccCon);
                AccCom.ExecuteNonQuery();
                AccCon.Close();
            }
            else if (DBaseValue == Convert.ToInt16(DBVal.Oracle))
            {

                if (OraCon.State == ConnectionState.Open)
                {
                    OraCon.Close();
                }
                OraCon.Open();
                OraCom = new OracleCommand(str, OraCon);
                OraCom.ExecuteNonQuery();
                OraCon.Close();
            }
        }
        catch (Exception ex)
        {

            OraCon.Close();
            SqlCon.Close();
            StreamWriter sw;
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\logfile.txt");
            sw.WriteLine(DateTime.Now + ":" + str + "-" + ex.Message);
            sw.Close();
        }
        finally
        {
            SqlCon.Close();
            OraCon.Close();
            SqlCon.Dispose();
            OraCon.Dispose();
        }


    }
    public DataTable ExecSPReader(OracleParameter[] param, string ProcedureName, int DBaseValue)
    {
        string st;
        st = null;

        try
        {

            if (DBaseValue == Convert.ToInt16(DBVal.Oracle))
            {
                if (OraCon.State == ConnectionState.Open)
                {
                    OraCon.Close();
                }
                OraCon.Open();

                OraCom = new OracleCommand();
                OraCom.CommandType = CommandType.StoredProcedure;
                OraCom.CommandText = ProcedureName;

                OraCom.Connection = OraCon;
                for (int i = 0; i < param.Length; i++)
                {
                    OraCom.Parameters.Add(param[i]);
                }

                OracleDataReader dr;
                dr = OraCom.ExecuteReader();
                dt = new DataTable();
                dt.Load(dr);
                OraCon.Close();

            }
            return dt;
        }
        catch (Exception ex)
        {

            OraCon.Close();
            SqlCon.Close();


            StreamWriter sw;
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\logfile.txt");
            sw.WriteLine(DateTime.Now + ":" + "-" + ex.Message);
            sw.Close();

            throw ex;
        }
        finally
        {
            SqlCon.Close();
            OraCon.Close();
            SqlCon.Dispose();
            OraCon.Dispose();
            OraCom.Dispose();
        }


    }
    public void ExecSPNonQuery(OracleParameter[] param, string ProcedureName, int DBaseValue)
    {
        string str;
        str = null;
        try
        {
            if (DBaseValue == Convert.ToInt16(DBVal.Oracle))
            {
                OraCon = new OracleConnection(strOracleConString);
                if (OraCon.State == ConnectionState.Open)
                {
                    OraCon.Close();
                }
                OraCon.Open();

                OraCom = new OracleCommand();
                OraCom.CommandType = CommandType.StoredProcedure;
                OraCom.CommandText = ProcedureName;

                OraCom.Connection = OraCon;
                for (int i = 0; i < param.Length; i++)
                {
                    OraCom.Parameters.Add(param[i]);
                }

                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Testing.txt");
                sw.WriteLine(DateTime.Now + " - Oracle Con Open");
                sw.Close();
                 
                OraCom.ExecuteNonQuery();

                OraCon.Close();

            }

        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\logfile.txt");
            sw.WriteLine(DateTime.Now + " -" + ex.Message);
            sw.Close();
                     

            throw ex;
        }
        finally
        {
            //con.Close();
            OraCon.Close();
            //con.Dispose();
            OraCon.Dispose();
            OraCom.Dispose();
        }


    }
    public async Task ExecSQLSPNonQuery(SqlParameter[] param, string ProcedureName, int DBaseValue)
    {
        try
        {
            using (SqlCon = new SqlConnection(strSqlConString)) 
            {
                //  SqlCon.Open();
                await SqlCon.OpenAsync();
                using (SqlCom = new SqlCommand(ProcedureName, SqlCon))
                {
                    //  SqlCon.Open();

                
                    //  SqlCom = new SqlCommand();
                    SqlCom.CommandType = CommandType.StoredProcedure;
                  //  SqlCom.CommandText = ProcedureName;

                   // SqlCom.Connection = SqlCon;
                    for (int i = 0; i < param.Length; i++)
                    {
                        SqlCom.Parameters.Add(param[i]);
                    }
                    
                    //await SqlCom.ExecuteNonQuery();
                    await SqlCom.ExecuteNonQueryAsync();
                  
                }
                // SqlCon.Close();
            }
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_logfile.txt");
            sw.WriteLine(DateTime.Now + ":" + ex.Message);
            sw.Close();
            throw ex;
        }
        finally
        {   
        }
    }
    public DataTable ExecSQLSPReader(SqlParameter[] param, string ProcedureName)
    {
        try
        {
            using (SqlCon = new SqlConnection(strSqlConString))
            {
                SqlCon.Open();
                using (SqlCom = new SqlCommand())
                {
                    SqlCom.CommandType = CommandType.StoredProcedure;
                    SqlCom.CommandText = ProcedureName;
                    SqlCom.Connection = SqlCon;
                    for (int i = 0; i < param.Length; i++)
                    {
                        SqlCom.Parameters.Add(param[i]);
                    }
                    using (SqlDataReader dr = SqlCom.ExecuteReader())
                    {
                        dt.Load(dr);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_logfile.txt");
            sw.WriteLine(DateTime.Now + ":" + ex.Message);
            sw.Close();
            throw ex;
        }
        finally
        {
            SqlCon.Close();
            SqlCon.Dispose();
            SqlCom.Dispose();
        }
        return dt;
    }
    public void SQLiteExecuteNonQuery(string strQuery)
    {
        try
        {
            using (SqLiteCon = new SQLiteConnection(strSqliteConString))
            {
                SqLiteCon.Open();
                using (SqLiteCom = new SQLiteCommand())
                {
                    SqLiteCom.CommandType = CommandType.Text;
                    SqLiteCom.CommandText = strQuery;
                    SqLiteCom.Connection = SqLiteCon;
                    SqLiteCom.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_Log_MediInterface.log");
            sw.WriteLine(DateTime.Now + " : SQLliteNonQuery : " + strQuery + ":" + ex.Message);
            sw.Close();
        }
        finally
        {
            if (SqLiteCon.State == ConnectionState.Open)
                SqLiteCon.Close();
            SqLiteCon = null;
        }
    }
}
