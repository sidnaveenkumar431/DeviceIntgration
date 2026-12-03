using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Win32;
using System.Net.NetworkInformation;
class clsRegistry
{
    RegistryKey baseRegistryKey = Microsoft.Win32.Registry.LocalMachine;

    public void CreateSubkey(string strKeyName, string strKeyValue)
    {
        Microsoft.Win32.RegistryKey key;
        key = Microsoft.Win32.Registry.LocalMachine.CreateSubKey("Software\\LAS");
        //baseRegistryKey.CreateSubKey("Software\\LAS");
        key.SetValue(strKeyName, strKeyValue);
        //baseRegistryKey.SetValue(strKeyName, strKeyValue);
        //  baseRegistryKey.Close();
        key.Close();
    }

    public string Read(string KeyName)
    {
        // Opening the registry key
        // RegistryKey rk = baseRegistryKey;
        RegistryKey sk1 = baseRegistryKey.OpenSubKey("Software\\LAS");
        // Open a subKey as read-only
        //RegistryKey sk1 = rk.OpenSubKey("Software\\LAS");
        // If the RegistrySubKey doesn't exist -> (null)
        if (sk1 == null)
        {
            return null;
        }
        else
        {
            try
            {
                // If the RegistryKey exists I get its value
                // or null is returned.
                return (string)sk1.GetValue(KeyName.ToUpper());
            }
            catch (Exception excp)
            {
                // AAAAAAAAAAARGH, an error!
                // ShowErrorMessage(e, "Reading registry " + KeyName.ToUpper());
                return null;
            }
        }
    }
    public  string GetMacAddress()
    {
        string macAddresses = "";
        foreach (NetworkInterface nic in NetworkInterface.GetAllNetworkInterfaces())
        {
            if (nic.OperationalStatus == OperationalStatus.Up)
            {
                macAddresses += nic.GetPhysicalAddress().ToString();
                break;
            }
        }
        return macAddresses;
    }

}

