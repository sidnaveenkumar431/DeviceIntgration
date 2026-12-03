using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
//using MySql.Data.MySqlClient;
using System.Windows.Forms;
using System.Configuration;
namespace DeviceIntegration.DAL
{
    //public class MySql
    //{
    //    MySqlConnection MySqlCon;
    //    MySqlCommand MySqlCom;
    //    MySqlDataReader MySqldr;

    //    public static string MySqlConnectionString;
    //    private string strMySqlConString;
    //    private string ScalarValue;

    //    DataTable dt;
    //    System.IO.StreamWriter sw;
    //    public MySql()
    //    {
    //        try
    //        {
    //            strMySqlConString = MySql.MySqlConnectionString;
    //        }
    //        catch (Exception ex)
    //        {
    //            throw ex;
    //        }
    //    }
    //    public void ExecuteNonQuery(string strQuery)
    //    {
    //        try
    //        {
    //            using (MySqlCon = new MySqlConnection(strMySqlConString))
    //            {
    //                MySqlCon.Open();

    //                using (MySqlCom = new MySqlCommand())
    //                {
    //                    MySqlCom.CommandType = CommandType.Text;
    //                    MySqlCom.Connection = MySqlCon;
    //                    MySqlCom.CommandText = strQuery;

    //                    MySqlCom.ExecuteNonQuery();
    //                }
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_Log_MediInterface.log");
    //            sw.WriteLine(DateTime.Now + " : ExeNonQuery : " + ex.Message);
    //            sw.Close();
    //        }
    //        finally
    //        {

    //        }
    //    }
    //    public string ExecuteScalar(string strQuery)
    //    {
    //        try
    //        {
    //            ScalarValue = null;

    //            using (MySqlCon = new MySqlConnection(strMySqlConString))
    //            {
    //                MySqlCon.Open();

    //                using (MySqlCom = new MySqlCommand())
    //                {
    //                    MySqlCom.CommandType = CommandType.Text;
    //                    MySqlCom.CommandText = strQuery;
    //                    MySqlCom.Connection = MySqlCon;
    //                    ScalarValue = Convert.ToString(MySqlCom.ExecuteScalar());
    //                }
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_Log_MediInterface.log");
    //            sw.WriteLine(DateTime.Now + " : ExeScalar : " + ex.Message);
    //            sw.Close();
    //        }
    //        finally
    //        {

    //        }
    //        return ScalarValue;
    //    }
    //    public DataTable ExecuteReader(string strQuery)
    //    {
    //        try
    //        {
    //            dt = new DataTable();
    //            using (MySqlCon = new MySqlConnection(strMySqlConString))
    //            {
    //                MySqlCon.Open();

    //                using (MySqlCom = new MySqlCommand())
    //                {
    //                    MySqlCom.CommandType = CommandType.Text;
    //                    MySqlCom.CommandText = strQuery;
    //                    MySqlCom.Connection = MySqlCon;
    //                    MySqldr = MySqlCom.ExecuteReader();
    //                    dt.Load(MySqldr);
    //                    MySqldr.Close();
    //                }
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_Log_MediInterface.log");
    //            sw.WriteLine(DateTime.Now + " : MySqlExecuteReader : " + strQuery + ":" + ex.Message);
    //            sw.Close();
    //        }
    //        finally
    //        {
    //            if (MySqlCon.State == ConnectionState.Open)
    //                MySqlCon.Close();
    //            MySqlCon = null;
    //        }
    //        return dt;

    //    }
    //    public DataTable ExecuteAdapter(string strQuery)
    //    {
    //        try
    //        {
    //            dt = new DataTable();
    //            using (MySqlCon = new MySqlConnection(strMySqlConString))
    //            {
    //                MySqlCon.Open();
    //                using (MySqlCom = new MySqlCommand())
    //                {
    //                    MySqlCom = MySqlCon.CreateCommand();
    //                    MySqlCom.CommandText = strQuery;
    //                    MySqlDataAdapter adptr = new MySqlDataAdapter(MySqlCom);
    //                    adptr.Fill(dt);
    //                    //  MySqldr.Close();
    //                }
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_Log_MediInterface.log");
    //            sw.WriteLine(DateTime.Now + " : MySqlExecuteReader : " + strQuery + ":" + ex.Message);
    //            sw.Close();
    //        }
    //        finally
    //        {
    //            if (MySqlCon.State == ConnectionState.Open)
    //                MySqlCon.Close();
    //            MySqlCon = null;
    //        }
    //        return dt;
    //    }
    //}
}