using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.Odbc;
using System.Windows.Forms;
using System.Configuration;
namespace DeviceIntegration.DAL
{
    public class Odbc
    {
        OdbcConnection OdbcCon;
        OdbcCommand OdbcCom;
        OdbcDataReader Odbcdr;

        public static string OdbcConnectionString;
        private string strOdbcConString;
        private string ScalarValue;

        DataTable dt;
        System.IO.StreamWriter sw;
        public Odbc()
        {
            try
            {
                strOdbcConString = Odbc.OdbcConnectionString;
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
                using (OdbcCon = new OdbcConnection(strOdbcConString))
                {
                    OdbcCon.Open();

                    using (OdbcCom = new OdbcCommand())
                    {
                        OdbcCom.CommandType = CommandType.Text;
                        OdbcCom.Connection = OdbcCon;
                        OdbcCom.CommandText = strQuery;

                        OdbcCom.ExecuteNonQuery();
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

                using (OdbcCon = new OdbcConnection(strOdbcConString))
                {
                    OdbcCon.Open();

                    using (OdbcCom = new OdbcCommand())
                    {
                        OdbcCom.CommandType = CommandType.Text;
                        OdbcCom.CommandText = strQuery;
                        OdbcCom.Connection = OdbcCon;
                        ScalarValue = Convert.ToString(OdbcCom.ExecuteScalar());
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
                using (OdbcCon = new OdbcConnection(strOdbcConString))
                {
                    OdbcCon.Open();

                    using (OdbcCom = new OdbcCommand())
                    {
                        OdbcCom.CommandType = CommandType.Text;
                        OdbcCom.CommandText = strQuery;
                        OdbcCom.Connection = OdbcCon;
                        Odbcdr = OdbcCom.ExecuteReader();
                        dt.Load(Odbcdr);
                        Odbcdr.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_Log_MediInterface.log");
                sw.WriteLine(DateTime.Now + " : OdbcExecuteReader : " + strQuery + ":" + ex.Message);
                sw.Close();
            }
            finally
            {
                if (OdbcCon.State == ConnectionState.Open)
                    OdbcCon.Close();
                OdbcCon = null;
            }
            return dt;

        }
        public DataTable ExecuteAdapter(string strQuery)
        {
            try
            {
                dt = new DataTable();
                using (OdbcCon = new OdbcConnection(strOdbcConString))
                {
                    OdbcCon.Open();
                    using (OdbcCom = new OdbcCommand())
                    {
                        OdbcCom = OdbcCon.CreateCommand();
                        OdbcCom.CommandText = strQuery;
                        OdbcDataAdapter adptr = new OdbcDataAdapter(OdbcCom);
                        adptr.Fill(dt);
                        //  Odbcdr.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_Log_MediInterface.log");
                sw.WriteLine(DateTime.Now + " : OdbcExecuteReader : " + strQuery + ":" + ex.Message);
                sw.Close();
            }
            finally
            {
                if (OdbcCon.State == ConnectionState.Open)
                    OdbcCon.Close();
                OdbcCon = null;
            }
            return dt;
        }
    }
}