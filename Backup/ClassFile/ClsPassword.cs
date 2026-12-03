using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Management;
class ClsPassword
{
    public string UniqueMachineId()
    {
        string uuid = string.Empty;

        ManagementClass mc = new ManagementClass("Win32_ComputerSystemProduct");
        ManagementObjectCollection moc = mc.GetInstances();

        foreach (ManagementObject mo in moc)
        {
            uuid = mo.Properties["UUID"].Value.ToString();
            break;
        }

        return uuid;
    }
    private int Asc(char p)
    {
        return Convert.ToInt32(((int)p).ToString());
    }
    public int GetNumber(string UUID)
    {
        int Password = 0;
        try
        {
            int x = 0;

            for (int i = 0; i <= UUID.Length - 1; i++)
            {
                x = x + Asc(Convert.ToChar(UUID.Substring(i, 1).ToString()));
            }

            Password = x;
            string PWord = "";
            x = 0;
            string[] strsplit=UUID.Split('-');
            for (int j = 0; j < strsplit.Length; j++)
            {
                for (int i = 0; i <= strsplit[j].Length - 1; i++)
                {
                    x = x + Asc(Convert.ToChar(strsplit[j].Substring(i, 1).ToString()));
                }
                PWord += x.ToString();
                x = 0;
            }
        }
        catch (Exception excp)
        {

        }
        return Password;
    }
    public string GetProductKey(int ConcatNumber)
    {
        string UUID = "";
        try
        {
            string[] struuid = null;
            ClsPassword obj = new ClsPassword();
            UUID = obj.UniqueMachineId();
            struuid = UUID.Split('-');
            UUID = "";
            if (struuid.Length > 0)
            {
                for (int i = 0; i < struuid.Length; i++)
                {
                    int ASCNumber = obj.GetNumber(struuid[i]);
                    string s = "";
                    UUID += Convert.ToInt32(ASCNumber) + ConcatNumber + "-";
                }
            }
            UUID += ConcatNumber;

        }
        catch (Exception excp)
        {

        }
        return UUID;
    }
}

