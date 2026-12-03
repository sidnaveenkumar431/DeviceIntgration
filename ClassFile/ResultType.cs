using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Xml;
using System.Windows.Forms;

class ResultType
{
    DataSet ds;
    public string SearchResultType(string MachineID, string TestID, string Result)
    {
        try
        {
            XmlDocument xml = new XmlDocument();
            xml.Load(@"ResultConfig.xml"); // suppose that myXmlString contains "<Names>...</Names>"

            XmlNodeList xnList = xml.SelectNodes("/NewDataSet/ResultType");
            foreach (XmlNode xn in xnList)
            {
                string CMacID = xn["MachineID"].InnerText;
                string CTestID = xn["TestID"].InnerText;
                string CResult = xn["Result"].InnerText;
                string Value = xn["Value"].InnerText;
                if (MachineID == CMacID && CTestID == TestID && CResult == Result)
                {
                    Result = Value;
                    break;
                }
            }
            return Result;
        }
        catch (Exception excp)
        {
            throw excp;
        }
    }
    public void ConvertXML(DataSet ds)
    {
        #region save the dataset to disk
        ds.WriteXml(@"ResultConfig.xml");
        #endregion
    }
    public DataSet ConvertDataSet()
    {
        ds = new DataSet();
        ds.ReadXml(@"ResultConfig.xml", XmlReadMode.Auto);
        return ds;
    }
}