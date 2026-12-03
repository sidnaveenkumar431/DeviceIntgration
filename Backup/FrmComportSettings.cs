using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Xml;

namespace DeviceIntegration
{
    public partial class FrmComportSettings : Form
    {
        public FrmComportSettings()
        {
            InitializeComponent();
        }
        protected void Connection()
        {
            XmlDocument xmldoc = new XmlDocument();
            xmldoc.Load(@"MachineConfig.xml");
            XmlNode xmlnod = xmldoc.SelectSingleNode("NewDataSet");
            XmlNode xmlrec = xmlnod.AppendChild(xmldoc.CreateNode(XmlNodeType.Element, "tblProperties", ""));
        }

    }
}
