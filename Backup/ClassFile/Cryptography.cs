using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Security.Cryptography;
using System.IO;

class Cryptography
{
    public string EncryptFunction(string strEncrypt, string strEncrKey)
    {
        strEncrKey = "MIF@INTERFACE";

        byte[] IV = {
		0x12,
		0x34,
		0x56,
		0x78,
		0x90,
		0xab,
		0xcd,
		0xef
	};
        byte[] bykey = System.Text.Encoding.UTF8.GetBytes(strEncrKey.Substring(0, 8));
        byte[] InputByteArray = System.Text.Encoding.UTF8.GetBytes(strEncrypt);
        DESCryptoServiceProvider des = new DESCryptoServiceProvider();
        MemoryStream ms = new MemoryStream();
        CryptoStream cs = new CryptoStream(ms, des.CreateEncryptor(bykey, IV), CryptoStreamMode.Write);
        cs.Write(InputByteArray, 0, InputByteArray.Length);
        cs.FlushFinalBlock();
        return Convert.ToBase64String(ms.ToArray());
        // End If
    }
  
    public string DecryptFunction(string strDecrypt, string sDecrKey)
    {
        //Dim iCnt As Integer, Decryptsysname As String
        try
        {
            sDecrKey = "MIF@INTERFACE";

            byte[] IV = {
			0x12,
			0x34,
			0x56,
			0x78,
			0x90,
			0xab,
			0xcd,
			0xef
		};
            byte[] inputByteArray = new byte[strDecrypt.Length + 1];
            byte[] byKey = System.Text.Encoding.UTF8.GetBytes(sDecrKey.Substring(0, 8));
            DESCryptoServiceProvider des = new DESCryptoServiceProvider();
            inputByteArray = Convert.FromBase64String(strDecrypt);
            MemoryStream ms = new MemoryStream();
            CryptoStream cs = new CryptoStream(ms, des.CreateDecryptor(byKey, IV), CryptoStreamMode.Write);
            cs.Write(inputByteArray, 0, inputByteArray.Length);
            cs.FlushFinalBlock();
            System.Text.Encoding encoding = System.Text.Encoding.UTF8;
            return encoding.GetString(ms.ToArray());
            //End If
        }
        catch (Exception ex)
        {
            return ex.Message;
        }
    }
}