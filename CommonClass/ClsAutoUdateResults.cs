using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections;
using System.IO;

class A25_AutoUpdate
{
    Hashtable FileNames = new Hashtable();
    private StringBuilder m_Sb;
    private bool m_bDirty;
    private System.IO.FileSystemWatcher m_Watcher;
    private bool m_bIsWatching;
    public int CurrentLineNumber;
    public int LastCheckedLineNumber;
    StreamWriter sw;
    public A25_AutoUpdate()
    {
        m_Sb = new StringBuilder();
        m_bDirty = false;
        m_bIsWatching = false;

        if (m_bIsWatching)
        {
            m_bIsWatching = false;
            m_Watcher.EnableRaisingEvents = false;
            m_Watcher.Dispose();
            //btnWatchFile.BackColor = Color.LightSkyBlue;
            //btnWatchFile.Text = "Start Watching";

        }
        else
        {
            m_bIsWatching = true;
            //btnWatchFile.BackColor = Color.Red;
            //btnWatchFile.Text = "Stop Watching";

            m_Watcher = new System.IO.FileSystemWatcher();
            //if (rdbDir.Checked)
            //{
            m_Watcher.Filter = "*.*";
            m_Watcher.Path = System.Configuration.ConfigurationManager.AppSettings["A25ExportFile"].ToString();
            //}
            //else
            //{
            //    m_Watcher.Filter = txtFile.Text.Substring(txtFile.Text.LastIndexOf('\\') + 1);
            //    m_Watcher.Path = txtFile.Text.Substring(0, txtFile.Text.Length - m_Watcher.Filter.Length);
            //}

            //if (chkSubFolder.Checked)
            //{
            //    m_Watcher.IncludeSubdirectories = true;
            //}

            m_Watcher.NotifyFilter = NotifyFilters.LastAccess | NotifyFilters.LastWrite
                                 | NotifyFilters.FileName | NotifyFilters.DirectoryName;
            m_Watcher.Changed += new FileSystemEventHandler(OnChanged);
            m_Watcher.Created += new FileSystemEventHandler(OnChanged);

            m_Watcher.EnableRaisingEvents = true;

        }
    }
    private void OnChanged(object sender, FileSystemEventArgs e)
    {
        string str = e.FullPath;
        System.Threading.Thread.Sleep(1000);
        
        if (str.Contains("ONLINE") || str.Contains("EXP"))
        {
            System.IO.StreamReader sr;
            //FileInfo file = new FileInfo(str);
            //if (file.Exists)
            //{
            CurrentLineNumber = 0;
            sr = new StreamReader(str);
            string strline = "";
            if (e.ChangeType == WatcherChangeTypes.Changed)
            {
                if (FileNames.Contains(e.Name))
                {
                    LastCheckedLineNumber = Convert.ToInt32(FileNames[e.Name]);
                    while ((strline = sr.ReadLine()) != null)
                    {
                        if (LastCheckedLineNumber < CurrentLineNumber + 1)
                        {
                            if ((strline != null) && (strline.Trim() != ""))
                            {
                                SaveData(strline);
                            }
                        }
                        CurrentLineNumber++;
                    }
                    LastCheckedLineNumber = CurrentLineNumber;
                    FileNames.Remove(e.Name);
                    FileNames.Add(e.Name, LastCheckedLineNumber);
                }
            }
            if (e.ChangeType == WatcherChangeTypes.Created)
            {
                if (!FileNames.Contains(e.Name))
                {
                    LastCheckedLineNumber = 0;
                    CurrentLineNumber = 0;
                    while ((strline = sr.ReadLine()) != null)
                    {
                        if ((strline != null) && (strline.Trim() != ""))
                        {
                            SaveData(strline);
                        }
                        CurrentLineNumber++;
                    }
                    //sr.Close();
                    LastCheckedLineNumber = CurrentLineNumber;
                    FileNames.Add(e.Name, LastCheckedLineNumber);
                }
            }
            sr.Close();
            sr = null;
        }
    }
    public void SaveData(string str)
    {
        bool Status = false;
        string[] parray = new string[] { };
        string[] warray = new string[] { };
        string[] sarray = new string[] { };
        string[] tarray = new string[] { };
        char[] parray1 = new char[] { '^', '|' };
        ClsMachineoutput objMachineOutput = new ClsMachineoutput();
        try
        {
            sarray = str.Split((char)9);
            objMachineOutput.LIMM_NAME = "A25";
            objMachineOutput.LIMO_LabID = sarray[0].ToString().Trim();
            objMachineOutput.LIMT_TestID = sarray[1].ToString().Trim();
            objMachineOutput.LIMO_Results = sarray[3].ToString().Trim();
            objMachineOutput.LIMO_Alarm = ".";
            objMachineOutput.LIMO_Units = sarray[4].ToString();
            objMachineOutput.LIMM_ID = "A25";
            objMachineOutput.LIMO_CreatedDttm = String.Format("{0:MM/dd/yyyy HH:mm:ss}", DateTime.Now);
            objMachineOutput.LIMO_Direction = "UNIDIRECTIONAL";
            if (objMachineOutput.LIMO_LabID.ToString() == "")
            {
                objMachineOutput.LIMO_LabID = ".";
            }

            //objMachineOutput.MachineOutputManipulation(DAL.DBClient);
        }
        catch (Exception ex)
        {
            sw = System.IO.File.AppendText(System.Windows.Forms.Application.StartupPath + "\\SaveData_Error.log");
            sw.WriteLine(DateTime.Now + " : SaveData_A25 : " + ex.Message);
            sw.Close();

        }
    }

    
}