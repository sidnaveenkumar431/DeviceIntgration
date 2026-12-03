using System;
using System.Configuration;
using System.Text;
using System.Windows.Forms;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Data;
using System.Data.SqlClient;
using System.Data.OleDb;
using System.Data.SQLite;

public class DAL
{
    public enum DBVal : int { Sqlserver = 1, Oracle=2, MySql=3, Access=4, Sqlite=5,Odbc,WebService };

    public static int DBValue;
    private string strSqliteConString;

    private string ScalarValue;

    
    SQLiteConnection SqliteCon;
    SQLiteCommand SqliteCom;
    SQLiteDataReader Sqlitedr;
    
    DataTable dt;
    System.IO.StreamWriter sw;
    public DAL()
    {
        try
        {
            strSqliteConString = ConfigurationManager.AppSettings["SqliteCon"].ToString();
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    public void GetTest(string Query)
    {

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
    public string GetExecuteScalar(string strQuery)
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
    public void SQLiteExecuteNonQuery(string strQuery)
    {
        try
        {
            using (SqliteCon = new SQLiteConnection(strSqliteConString))
            {
                SqliteCon.Open();
                using (SqliteCom = new SQLiteCommand())
                {
                    SqliteCom.CommandType = CommandType.Text;
                    SqliteCom.CommandText = strQuery;
                    SqliteCom.Connection = SqliteCon;
                    SqliteCom.ExecuteNonQuery();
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
            if (SqliteCon.State == ConnectionState.Open)
                SqliteCon.Close();
            SqliteCon = null;
        }
    }
    public DataTable SQLiteExecuteReader(string strQuery)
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
    public DataTable SQLiteExecuteReaderNew(string strQuery)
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