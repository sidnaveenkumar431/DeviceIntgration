using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.OracleClient;
using System.Windows.Forms;
using System.Configuration;
namespace DeviceIntegration.DAL
{
    public class Oracle
    {
        OracleConnection OracleCon;
        OracleCommand OracleCom;
        OracleDataReader Oracledr;

        public static string OracleConnectionString;
        private string strOracleConString;
        private string ScalarValue;

        DataTable dt;
        System.IO.StreamWriter sw;
        public Oracle()
        {
            try
            {
                strOracleConString = Oracle.OracleConnectionString;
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
                using (OracleCon = new OracleConnection(strOracleConString))
                {
                    OracleCon.Open();

                    using (OracleCom = new OracleCommand())
                    {
                        OracleCom.CommandType = CommandType.Text;
                        OracleCom.Connection = OracleCon;
                        OracleCom.CommandText = strQuery;

                        OracleCom.ExecuteNonQuery();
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

                using (OracleCon = new OracleConnection(strOracleConString))
                {
                    OracleCon.Open();

                    using (OracleCom = new OracleCommand())
                    {
                        OracleCom.CommandType = CommandType.Text;
                        OracleCom.CommandText = strQuery;
                        OracleCom.Connection = OracleCon;
                        ScalarValue = Convert.ToString(OracleCom.ExecuteScalar());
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
                using (OracleCon = new OracleConnection(strOracleConString))
                {
                    OracleCon.Open();

                    using (OracleCom = new OracleCommand())
                    {
                        OracleCom.CommandType = CommandType.Text;
                        OracleCom.CommandText = strQuery;
                        OracleCom.Connection = OracleCon;
                        Oracledr = OracleCom.ExecuteReader();
                        dt.Load(Oracledr);
                        Oracledr.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_Log_MediInterface.log");
                sw.WriteLine(DateTime.Now + " : OracleExecuteReader : " + strQuery + ":" + ex.Message);
                sw.Close();
            }
            finally
            {
                if (OracleCon.State == ConnectionState.Open)
                    OracleCon.Close();
                OracleCon = null;
            }
            return dt;

        }
        public DataTable ExecuteAdapter(string strQuery)
        {
            try
            {
                dt = new DataTable();
                using (OracleCon = new OracleConnection(strOracleConString))
                {
                    OracleCon.Open();
                    using (OracleCom = new OracleCommand())
                    {
                        OracleCom = OracleCon.CreateCommand();
                        OracleCom.CommandText = strQuery;
                        OracleDataAdapter adptr = new OracleDataAdapter(OracleCom);
                        adptr.Fill(dt);
                        //  Oracledr.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\Error_Log_MediInterface.log");
                sw.WriteLine(DateTime.Now + " : OracleExecuteReader : " + strQuery + ":" + ex.Message);
                sw.Close();
            }
            finally
            {
                if (OracleCon.State == ConnectionState.Open)
                    OracleCon.Close();
                OracleCon = null;
            }
            return dt;
        }
        public void ExecSPNonQuery(OracleParameter[] param, string ProcedureName, int DBaseValue)
        {
            string st;
            st = null;

            try
            {
                if (OracleCon.State == ConnectionState.Open)
                {
                    OracleCon.Close();
                }
                OracleCon.Open();

                OracleCom = new OracleCommand();
                OracleCom.CommandType = CommandType.StoredProcedure;
                OracleCom.CommandText = ProcedureName;

                OracleCom.Connection = OracleCon;
                for (int i = 0; i < param.Length; i++)
                {
                    OracleCom.Parameters.Add(param[i]);
                }


                OracleCom.ExecuteNonQuery();

                OracleCon.Close();
            }
            catch (Exception ex)
            {

                OracleCon.Close();


                sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\logfile.txt");
                sw.WriteLine(DateTime.Now + " -" + ex.Message);
                sw.Close();

                throw ex;
            }
            finally
            {
                if (OracleCon.State == ConnectionState.Open)
                    OracleCon.Close();
                OracleCon.Dispose();
                {


                }
            }
        }
    }
}