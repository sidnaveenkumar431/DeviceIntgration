//public void DataSave_Integra(string str, string strMachineID)
//    {
//        string[] arrLabid = new string[] { };
//        string[] arrTestResult = new string[] { };
//        string[] arrsplitResult = new string[] { };
//        string[] tarray = new string[] { };
//        string[] sarray = new string[] { };
//        tarray = str.Split((char)3);
//        tarray = tarray[1].Split((char)10);
//        sarray = str.Split((char)10);
//        string BlockCode = sarray[1].ToString().Substring(19, 3);
//        string HostString;
//        sc = tarray[1].ToString();
//        try
//        {
//            switch (BlockCode)
//            {
//                #region "Case 00"
//                case " 00":
//                    try
//                    {
//                        sc = sarray[4].ToString();
//                        synchCount++;
//                        if (synchCount <= 25)
//                        {
//                            if (sarray[4].ToString() == "0")
//                            {
//                                HostString = ((char)1).ToString() + ((char)10).ToString();
//                                HostString = HostString + "09 COBAS INTEGRA    09" + ((char)10).ToString();
//                                HostString = HostString + ((char)2).ToString() + ((char)10).ToString();
//                                HostString = HostString + "10 05" + ((char)10).ToString();
//                                //HostString = HostString + "10 01" + ((char)10).ToString();
//                                HostString = HostString + ((char)3).ToString() + ((char)10).ToString();
//                                HostString = HostString + "1" + ((char)10).ToString();
//                                CheckSum_Integra(HostString);
//                                HostString = HostString + CheckSumValue.ToString().PadLeft(3, ' ') + ((char)10).ToString();
//                                HostString = HostString + ((char)4).ToString() + ((char)10).ToString();
//                                sp.Write(HostString);
//                            }
//                            else
//                            {
//                                HostString = ((char)1).ToString() + ((char)10).ToString();
//                                HostString = HostString + "09 COBAS INTEGRA    09" + ((char)10).ToString();
//                                HostString = HostString + ((char)2).ToString() + ((char)10).ToString();
//                                HostString = HostString + "10 05" + ((char)10).ToString();
//                                //HostString = HostString + "10 01" + ((char)10).ToString();
//                                HostString = HostString + ((char)3).ToString() + ((char)10).ToString();
//                                HostString = HostString + "0" + ((char)10).ToString();
//                                CheckSum_Integra(HostString);
//                                HostString = HostString + CheckSumValue.ToString().PadLeft(3, ' ') + ((char)10).ToString();
//                                HostString = HostString + ((char)4).ToString() + ((char)10).ToString();
//                                sp.Write(HostString);
//                            }
//                            sw = System.IO.File.AppendText(Application.StartupPath + "\\" + string.Format("{0:ddMMyyyy}", DateTime.Now) + ".txt");
//                            sw.WriteLine(DateTime.Now + " : Case 00 :  Result Requesting to Machine");
//                            sw.Close();
//                        }
//                        else
//                        {
//                            HostString = ((char)1).ToString() + ((char)10).ToString();
//                            HostString = HostString + "09 COBAS INTEGRA    60" + ((char)10).ToString();
//                            HostString = HostString + ((char)2).ToString() + ((char)10).ToString();
//                            HostString = HostString + "40 1" + ((char)10).ToString();
//                            HostString = HostString + ((char)3).ToString() + ((char)10).ToString();
//                            if (sc == "0")
//                            {
//                                HostString = HostString + "1" + ((char)10).ToString();
//                            }
//                            else
//                            {
//                                HostString = HostString + "0" + ((char)10).ToString();
//                            }
//                            CheckSum_Integra(HostString);
//                            HostString = HostString + CheckSumValue.ToString().PadLeft(3, ' ') + ((char)10).ToString();
//                            HostString = HostString + ((char)4).ToString() + ((char)10).ToString();
//                            sp.Write(HostString);
//                            synchCount = 0;
//                            sw = System.IO.File.AppendText(Application.StartupPath + "\\" + string.Format("{0:ddMMyyyy}", DateTime.Now) + ".txt");
//                            sw.WriteLine(DateTime.Now + " : Case 00 :  Order Requesting to Machine");
//                            sw.Close();
//                        }
//                    }
//                    catch (Exception ex)
//                    {
//                        StartSync();
//                        sw = System.IO.File.AppendText(Application.StartupPath + "\\" + strMachinename + "_ErrorLog" + string.Format("{0:MMyyyy}", DateTime.Now) + ".txt");
//                        sw.WriteLine(DateTime.Now + " : Case 00 :  " + ex.Message);
//                        sw.Close();
//                    }
//                    break;
//                #endregion
               
//                #region "Case 69"
//                case " 69":
//                    try
//                    {
//                        HostString = ((char)1).ToString() + ((char)10).ToString();
//                        HostString = HostString + "09 COBAS INTEGRA    09" + ((char)10).ToString();
//                        HostString = HostString + ((char)2).ToString() + ((char)10).ToString();
//                        HostString = HostString + "10 05" + ((char)10).ToString();
//                        //HostString = HostString + "10 01" + ((char)10).ToString();
//                        HostString = HostString + ((char)3).ToString() + ((char)10).ToString();
//                        if (sc == "0")
//                        {
//                            HostString = HostString + "1" + ((char)10).ToString();
//                        }
//                        else
//                        {
//                            HostString = HostString + "0" + ((char)10).ToString();
//                        }
//                        CheckSum_Integra(HostString);
//                        HostString = HostString + CheckSumValue.ToString().PadLeft(3, ' ') + ((char)10).ToString();
//                        HostString = HostString + ((char)4).ToString() + ((char)10).ToString();
//                        sp.Write(HostString);
//                    }
//                    catch (Exception ex)
//                    {
//                        sw = System.IO.File.AppendText(Application.StartupPath + "\\" + strMachinename + "_ErrorLog" + string.Format("{0:MMyyyy}", DateTime.Now) + ".txt");
//                        sw.WriteLine(DateTime.Now + " : Case 69 :  " + ex.Message);
//                        sw.Close();
//                    }
//                    break;
//                #endregion


//                #region " CASE 62 "
//                case " 62":
//                    try
//                    {
//                        for (int i = 0; i <= sarray.Length - 1; i++)
//                        {
//                            OrderArray = sarray[i].Split(' ');
//                            DataTable dt1 = new DataTable();
//                            DataTable dtTestReq = new DataTable();

//                            if (OrderArray[0].ToString() == "42")
//                            {
//                                int id = 1;
//                                string strGlbBarcodeId = "";
//                                if (Convert.ToString(OrderArray[4]).Trim() != "")
//                                {
//                                    strGlbBarcodeId = OrderArray[6].ToString();
//                                }
//                                else
//                                {
//                                    strGlbBarcodeId = OrderArray[7].ToString();
//                                }
//                                sw = System.IO.File.AppendText(Application.StartupPath + "\\" + strMachinename + "BarCodeNumber.txt");
//                                sw.WriteLine(DateTime.Now + " : BarCodeNo :  " + strGlbBarcodeId);
//                                sw.Close();
//                                dtTestReq = new DataTable();
//                                objdb = new DB();
//                                sb = new StringBuilder();
//                                dtTestReq = objdb.Selectdata("Select  distinct mac_testid as TestId,PatientName as Name,Gender,PatientID from vw_labrequest where mac_id='" + strMachineId + "' and OrderID='" + strGlbBarcodeId.ToString() + "'", Convert.ToInt32(DB.DBVal.sqlserver));
//                                if (dtTestReq.Rows.Count == 0)
//                                {
//                                    HostString = ((char)1).ToString() + ((char)10).ToString();
//                                    HostString = HostString + "09 COBAS INTEGRA    10" + ((char)10).ToString();
//                                    HostString = HostString + ((char)2).ToString() + ((char)10).ToString();
//                                    if (OrderArray[7].Length >= 6)
//                                    {
//                                        string strtemp = "";
//                                        HostString = HostString + "53" + " " + strGlbBarcodeId.ToString().PadRight(15, ' ') + " " + "00/00/0000" + " " + sarray[3].Substring(28, 3).PadRight(3, ' ') + ((char)10).ToString();
//                                        HostString = HostString + "54" + " " + "  0" + " " + " 0" + " " + "A" + ((char)10).ToString();
//                                        string strTemp = "";
//                                        strtemp = "458";
//                                        HostString = HostString + "55" + " " + strtemp.ToString().PadLeft(3, ' ') + ((char)10).ToString();
//                                        HostString = HostString + ((char)3).ToString() + ((char)10).ToString();
//                                        if (sc == "0")
//                                        {
//                                            HostString = HostString + "1" + ((char)10).ToString();
//                                        }
//                                        else
//                                        {
//                                            HostString = HostString + "0" + ((char)10).ToString();
//                                        }
//                                        CheckSum_Integra(HostString);
//                                        HostString = HostString + CheckSumValue.ToString().PadLeft(3, ' ') + ((char)10).ToString();
//                                        HostString = HostString + ((char)4).ToString() + ((char)10).ToString();
//                                        sp.Write(HostString);
//                                        System.Threading.Thread.Sleep(300);

//                                        if (ConfigurationManager.AppSettings["DispLogFile"].ToString() == "Y")
//                                        {
//                                            sw = System.IO.File.AppendText(Application.StartupPath + "\\" + strMachinename + "Cobas400Case62OrderNoTest.txt");
//                                            sw.WriteLine("Dt: " + DateTime.Now.ToString() + "Order:42 No Test :  " + HostString);
//                                            sw.Close();
//                                        }
//                                    }
//                                }
//                                if (dtTestReq.Rows.Count > 0)
//                                {
//                                    //HostString = ((char)1).ToString() + ((char)10).ToString();
//                                    //HostString = HostString + "09 COBAS INTEGRA    40" + ((char)10).ToString();
//                                    //HostString = HostString + ((char)2).ToString() + ((char)10).ToString();
//                                    //HostString = HostString + "50" + " " + strGlbBarcodeId.PadRight(15) + ((char)10).ToString();
//                                    ////+strGlbBarcodeId.PadRight;
//                                    //HostString = HostString + "51" + " " + "00/00/0000 M " + "ArunRajendran".PadRight(31) + "TestPat".PadRight(21) + ((char)10).ToString();
//                                    //if (sc == "0")
//                                    //{
//                                    //    HostString = HostString + "1" + ((char)10).ToString();
//                                    //}
//                                    //else
//                                    //{
//                                    //    HostString = HostString + "0" + ((char)10).ToString();
//                                    //}
//                                    //CheckSum_Integra(HostString);
//                                    //HostString = HostString + CheckSumValue.ToString().PadLeft(3, ' ') + ((char)10).ToString();
//                                    //HostString = HostString + ((char)4).ToString() + ((char)10).ToString();
//                                    //sp.Write(HostString);
//                                    //System.Threading.Thread.Sleep(300);

//                                    //if (ConfigurationManager.AppSettings["DispLogFile"].ToString() == "Y")
//                                    //{
//                                    //    sw = System.IO.File.AppendText(Application.StartupPath + "\\" + strMachinename + "_Cobas400Case62Order_Demo");
//                                    //    sw.WriteLine("Dt: " + DateTime.Now.ToString() + "Order:42 " + HostString);
//                                    //    sw.Close();
//                                    //}

//                                    HostString = ((char)1).ToString() + ((char)10).ToString();
//                                    HostString = HostString + "09 COBAS INTEGRA    10" + ((char)10).ToString();
//                                    HostString = HostString + ((char)2).ToString() + ((char)10).ToString();
//                                    HostString = HostString + "53" + " " + strGlbBarcodeId.PadRight(15, ' ') + " " + "00/00/0000" + " " + sarray[3].Substring(28, 3).PadRight(3, ' ') + ((char)10).ToString();
//                                    HostString = HostString + "54" + " " + "  0" + " " + " 0" + " " + "A" + ((char)10).ToString();

//                                    List<string> strTestList1 = new List<string>();
//                                    for (int k = 0; k <= dtTestReq.Rows.Count - 1; k++)
//                                    {
//                                        strTestList1.Add(dtTestReq.Rows[k]["TestId"].ToString());
//                                    }
//                                    for (int j = 0; j <= strTestList1.Count - 1; j++)
//                                    {
//                                        if (strTestList1[j].Length > 1)
//                                        {
//                                            if (strTestList1[j].Substring(0, 1) == "0" && strTestList1[j].Substring(1, 1) == "0")
//                                            {
//                                                HostString = HostString + "55" + "   " + strTestList1[j].Substring(2, 1) + ((char)10).ToString();
//                                            }
//                                            else if (strTestList1[j].Substring(0, 1) == "0")
//                                            {
//                                                HostString = HostString + "55" + "  " + strTestList1[j].Substring(1, 2) + ((char)10).ToString();
//                                            }
//                                            else if (strTestList1[j].Substring(0, 1) != "0" && strTestList1[j].Substring(1, 1) != "0")
//                                            {
//                                                if (strTestList1[j].Length != 3)
//                                                {
//                                                    HostString = HostString + "55" + " " + strTestList1[j].Trim().PadLeft(3, ' ') + ((char)10).ToString();
//                                                }
//                                                else
//                                                {
//                                                    HostString = HostString + "55" + " " + strTestList1[j].Substring(0, 3).Trim().PadLeft(3, ' ') + ((char)10).ToString();
//                                                }
//                                            }
//                                            else
//                                            {
//                                                HostString = HostString + "55" + " " + strTestList1[j].ToString().PadLeft(3, ' ') + ((char)10).ToString();
//                                            }
//                                        }
//                                        else
//                                        {
//                                            HostString = HostString + "55" + " " + strTestList1[j].ToString().PadLeft(3, ' ') + ((char)10).ToString();
//                                        }
//                                    }
//                                    //  HostString = HostString + "55" + "  495" + ((char)10).ToString() + "55" + "  494" + ((char)10).ToString() + "55" + "  31" + ((char)10).ToString();
//                                    HostString = HostString + ((char)3).ToString() + ((char)10).ToString();
//                                    if (sc == "0")
//                                    {
//                                        HostString = HostString + "1" + ((char)10).ToString();
//                                    }
//                                    else
//                                    {
//                                        HostString = HostString + "0" + ((char)10).ToString();
//                                    }

//                                    CheckSum_Integra(HostString);
//                                    HostString = HostString + CheckSumValue.ToString().PadLeft(3, ' ') + ((char)10).ToString();
//                                    HostString = HostString + ((char)4).ToString() + ((char)10).ToString();
//                                    sp.Write(HostString);
//                                    if (ConfigurationManager.AppSettings["DispLogFile"].ToString() == "Y")
//                                    {
//                                        sw = System.IO.File.AppendText(Application.StartupPath + "\\" + strMachinename + "_Cobas400Case62Order");
//                                        sw.WriteLine("Dt: " + DateTime.Now.ToString() + "Order:42 " + HostString);
//                                        sw.Close();
//                                    }
//                                    break;
//                                }
//                                else
//                                {
//                                    //StartSync();
//                                }
//                            }
//                        }
//                    }
//                    catch (Exception ex)
//                    {
//                        StartSync();
//                        sw = System.IO.File.AppendText(Application.StartupPath + "\\" + strMachinename + "_Cobas400Case62Order");
//                        sw.WriteLine("Dt: " + DateTime.Now.ToString() + "Case:62 ErrorOccured" + ex.Message);
//                        sw.Close();
//                    }
//                    break;
//                #endregion
//                #region "Case 96"
//                case " 96":
//                    try
//                    {
//                        sw = System.IO.File.AppendText(Application.StartupPath + "\\" + strMachinename + "_Case96.txt");
//                        sw.WriteLine(DateTime.Now.ToString() + ": " + sarray.ToString());
//                        sw.Close();
//                    }
//                    catch (Exception ex)
//                    {
//                        StartSync();
//                        sw = System.IO.File.AppendText(Application.StartupPath + "\\" + strMachinename + "_Cobas400Case62Order");
//                        sw.WriteLine("Dt: " + DateTime.Now.ToString() + "Case:62 ErrorOccured" + ex.Message);
//                        sw.Close();
//                    }
//                    break;
//                #endregion
//                #region "Case 91"
//                case " 91":
//                    try
//                    {
//                        sw = System.IO.File.AppendText(Application.StartupPath + "\\" + strMachinename + "_Case91.txt");
//                        sw.WriteLine(DateTime.Now.ToString() + ": " + sarray.ToString());
//                        sw.Close();
//                    }
//                    catch (Exception ex)
//                    {
//                        StartSync();
//                        sw = System.IO.File.AppendText(Application.StartupPath + "\\" + strMachinename + "_Case91.txt");
//                        sw.WriteLine(DateTime.Now.ToString() + ": " + sarray.ToString());
//                        sw.Close();
//                    }
//                    break;
//                #endregion
//                #region "Case 02"
//                case " 02":
//                    try
//                    {
//                        HostString = ((char)1).ToString() + ((char)10).ToString();
//                        HostString = HostString + "09 COBAS INTEGRA    09" + ((char)10).ToString();
//                        HostString = HostString + ((char)2).ToString() + ((char)10).ToString();
//                        HostString = HostString + "10 05" + ((char)10).ToString();
//                        //HostString = HostString + "10 01" + ((char)10).ToString();
//                        HostString = HostString + ((char)3).ToString() + ((char)10).ToString();
//                        if (sc == "0")
//                        {
//                            HostString = HostString + "1" + ((char)10).ToString();
//                        }
//                        else
//                        {
//                            HostString = HostString + "0" + ((char)10).ToString();
//                        }
//                        CheckSum_Integra(HostString);
//                        HostString = HostString + CheckSumValue.ToString().PadLeft(3, ' ') + ((char)10).ToString();
//                        HostString = HostString + ((char)4).ToString() + ((char)10).ToString();
//                        sp.Write(HostString);
//                    }
//                    catch (Exception ex)
//                    {
//                        sw = System.IO.File.AppendText(Application.StartupPath + "\\" + strMachinename + "_ErrorLog" + string.Format("{0:MMyyyy}", DateTime.Now) + ".txt");
//                        sw.WriteLine(DateTime.Now + " : Case 02 :  " + ex.Message);
//                        sw.Close();
//                    }
//                    break;
//                #endregion
//                #region "Case 19"
//                case " 19":
//                    try
//                    {
//                        HostString = ((char)1).ToString() + ((char)10).ToString();
//                        HostString = HostString + "09 COBAS INTEGRA    60" + ((char)10).ToString();
//                        HostString = HostString + ((char)2).ToString() + ((char)10).ToString();
//                        HostString = HostString + "40 1" + ((char)10).ToString();
//                        HostString = HostString + ((char)3).ToString() + ((char)10).ToString();
//                        if (sc == "0")
//                        {
//                            HostString = HostString + "1" + ((char)10).ToString();
//                        }
//                        else
//                        {
//                            HostString = HostString + "0" + ((char)10).ToString();
//                        }
//                        CheckSum_Integra(HostString);
//                        HostString = HostString + CheckSumValue.ToString().PadLeft(3, ' ') + ((char)10).ToString();
//                        HostString = HostString + ((char)4).ToString() + ((char)10).ToString();
//                        sp.Write(HostString);
//                        synchCount = 0;
//                        //if (Convert.ToBoolean(sarray[3].Contains("96 91")) == true)
//                        //{
//                        //    StartSync();
//                        //    sw = System.IO.File.AppendText(Application.StartupPath + "\\96_91.txt");
//                        //    sw.WriteLine("Dt :" + DateTime.Now.ToString() + "Order ManiPulation Response 19 :" + str);
//                        //    sw.Close();
//                        //}
//                        //else if (Convert.ToBoolean(sarray[3].Contains("96 22")) == true)
//                        //{
//                        //    StartSync();
//                        //    sw = System.IO.File.AppendText(Application.StartupPath + "\\96_22.txt");
//                        //    sw.WriteLine("Dt :" + DateTime.Now.ToString() + "Order ManiPulation Response 19 :" + str);
//                        //    sw.Close();
//                        //}
//                        // if (ConfigurationManager.AppSettings["CreateTextFile"].ToString() == "Y")
//                        // {
//                        sw = System.IO.File.AppendText(Application.StartupPath + "\\" + strMachinename + "_Cobas400Case62Order");
//                        sw.WriteLine("Dt :" + DateTime.Now.ToString() + "Order ManiPulation Response 19 :" + str);
//                        sw.Close();
//                    }
//                    catch (Exception ex)
//                    {
//                        sw = System.IO.File.AppendText(Application.StartupPath + "\\" + strMachinename + "_ErrorLog" + string.Format("{0:MMyyyy}", DateTime.Now) + ".txt");
//                        sw.WriteLine(DateTime.Now + " : Case 19 :  " + ex.Message);
//                        sw.Close();
//                    }
//                    break;
//                #endregion
//                #region "Case 04"
//                case " 04":
//                    try
//                    {
//                        string[] resultArray = new string[] { };
//                        for (int i = 0; i <= sarray.Length - 1; i++)
//                        {
//                            resultArray = sarray[i].Split(' ');
//                            DataTable dt1 = new DataTable();
//                            if (resultArray[0].ToString() == "53")
//                            {
//                                try
//                                {
//                                    strPatientID = Convert.ToString(resultArray[1].ToString());
//                                }
//                                catch (Exception ex)
//                                {
//                                    strPatientID = "0";
//                                    sw = System.IO.File.AppendText(Application.StartupPath + "\\" + strMachinename + "_Cobas400Case04_PatientID" + string.Format("{0:MMyyyy}", DateTime.Now) + ".txt");
//                                    sw.WriteLine("Dt :" + DateTime.Now.ToString() + "Result PatientID " + resultArray[1].ToString());
//                                    sw.Close();
//                                }
//                            }
//                            if (resultArray[0].ToString() == "55")
//                            {
//                                try
//                                {
//                                    string results;
//                                    results = sarray[i].ToString();
//                                    results = results.Substring(3, 3);
//                                    results = results.Replace(' ', '0');
//                                    strMacTestID = Convert.ToString(Convert.ToInt32(results));
//                                }
//                                catch (Exception ex)
//                                {
//                                    sw = System.IO.File.AppendText(Application.StartupPath + "\\" + strMachinename + "_Cobas400Case04_55" + string.Format("{0:MMyyyy}", DateTime.Now) + ".txt");
//                                    sw.WriteLine("Dt :" + DateTime.Now.ToString() + "Result Index " + sarray[i].ToString());
//                                    sw.Close();
//                                }
//                            }
//                            if (resultArray[0].ToString() == "00")
//                            {
//                                try
//                                {
//                                    if (resultArray[2].Contains("m") || resultArray[2].Contains("U") || resultArray[2].Contains("d"))
//                                    {
//                                        strMacResult = ".";
//                                    }
//                                    else if (resultArray[2].ToString() == "9.999999E+99")
//                                    {
//                                        strMacResult = ".";
//                                    }
//                                    else
//                                    {
//                                        try
//                                        {
//                                            strMacAlarm = ".";
//                                            strMacUnits = ".";
//                                            sb = new StringBuilder();
//                                            sb.Append(" Select Roundoff from lis_Roundoff Where MachineId='" + strMachineId + "' And TestId='" + strMacTestID + "' ");
//                                            DataTable dtRoundoff = new DataTable();
//                                            dtRoundoff = objdb.Selectdata(sb.ToString(), Convert.ToInt32(DB.DBVal.sqlserver));
//                                            if (dtRoundoff.Rows.Count > 0)
//                                            {
//                                                strMacResult = decimal.Parse(resultArray[2].ToString(), System.Globalization.NumberStyles.Any).ToString();
//                                                strMacResult = Convert.ToString(Convert.ToDecimal(Math.Round(Convert.ToDecimal(strMacResult), Convert.ToInt32(dtRoundoff.Rows[0]["Roundoff"]))));
//                                            }
//                                            else
//                                            {
//                                                strMacResult = decimal.Parse(resultArray[2].ToString(), System.Globalization.NumberStyles.Any).ToString();
//                                            }

//                                            sw = System.IO.File.AppendText(Application.StartupPath + "\\Integra_Result.txt");
//                                            sw.WriteLine(DateTime.Now.ToString() + ":MacID:" + strMachineId + " :PatID: " + strPatientID + " :TestID: " + strMacTestID + " :Result: " + strMacResult + " :Alarm: " + strMacAlarm + " :Unit: " + strMacUnits);
//                                            sw.Close();
//                                        }
//                                        catch (Exception ex)
//                                        {
//                                            sw = System.IO.File.AppendText(Application.StartupPath + "\\Log_ResultConvert.txt");
//                                            sw.WriteLine("Dt :" + DateTime.Now.ToString() + ":" + ex.Message);
//                                            sw.Close();
//                                            strMacResult = "";
//                                            strMacAlarm = ".";
//                                            strMacUnits = ".";
//                                        }
//                                    }
//                                    strMacAlarm = ".";
//                                    strMacUnits = ".";
//                                    InsertAnlyzerResults(strMachineId, strPatientID, strMacTestID, strMacResult, strMacAlarm, strMacUnits);
//                                    strMacResult = "";
//                                    strMacAlarm = ".";
//                                    strMacUnits = ".";
//                                }
//                                catch (Exception ex)
//                                {
//                                    sw = System.IO.File.AppendText(Application.StartupPath + "\\Errror_Log.txt");
//                                    sw.WriteLine("Dt :" + DateTime.Now.ToString() + ": Result 00" + ex.Message);
//                                    sw.Close();
//                                }
//                            }
//                        }
//                        HostString = ((char)1).ToString() + ((char)10).ToString();
//                        HostString = HostString + "09 COBAS INTEGRA    09" + ((char)10).ToString();
//                        HostString = HostString + ((char)2).ToString() + ((char)10).ToString();
//                        HostString = HostString + "10 05" + ((char)10).ToString();
//                        HostString = HostString + ((char)3).ToString() + ((char)10).ToString();
//                        if (sc == "0")
//                        {
//                            HostString = HostString + "1" + ((char)10).ToString();
//                        }
//                        else
//                        {
//                            HostString = HostString + "0" + ((char)10).ToString();
//                        }
//                        CheckSum_Integra(HostString);
//                        HostString = HostString + CheckSumValue.ToString().PadLeft(3, ' ') + ((char)10).ToString();
//                        HostString = HostString + ((char)4).ToString() + ((char)10).ToString();
//                        sp.Write(HostString);

//                        sw = System.IO.File.AppendText(Application.StartupPath + "\\" + strMachinename + "_Cobas400Case04" + string.Format("{0:MMyyyy}", DateTime.Now) + ".txt");
//                        sw.WriteLine("Dt :" + DateTime.Now.ToString() + "Result 04 " + str);
//                        sw.Close();
//                    }
//                    catch (Exception ex)
//                    {
//                        HostString = ((char)1).ToString() + ((char)10).ToString();
//                        HostString = HostString + "09 COBAS INTEGRA    09" + ((char)10).ToString();
//                        HostString = HostString + ((char)2).ToString() + ((char)10).ToString();
//                        HostString = HostString + "10 05" + ((char)10).ToString();
//                        HostString = HostString + ((char)3).ToString() + ((char)10).ToString();
//                        if (sc == "0")
//                        {
//                            HostString = HostString + "1" + ((char)10).ToString();
//                        }
//                        else
//                        {
//                            HostString = HostString + "0" + ((char)10).ToString();
//                        }
//                        CheckSum_Integra(HostString);
//                        HostString = HostString + CheckSumValue.ToString().PadLeft(3, ' ') + ((char)10).ToString();
//                        HostString = HostString + ((char)4).ToString() + ((char)10).ToString();
//                        sp.Write(HostString);
//                        sw = System.IO.File.AppendText(Application.StartupPath + "\\" + strMachinename + "_Cobas400ResultError" + string.Format("{0:MMyyyy}", DateTime.Now) + ".txt");
//                        sw.WriteLine("Dt :" + DateTime.Now.ToString() + " Result 04" + ex.Message);
//                        sw.Close();
//                    }
//                    break;
//                #endregion

//                case "11":
//                    StartSync();
//                    break;
//                #region "case 99"
//                case " 99":
//                    StartSync();
//                    sw = System.IO.File.AppendText(Application.StartupPath + "\\" + strMachinename + "_Cobas400case99" + string.Format("{0:MMyyyy}", DateTime.Now) + ".txt");
//                    sw.WriteLine(" 99" + str);
//                    sw.Close();
//                    break;
//                #endregion              
//                default:
//                    break;
//            };
//        }
//        catch (Exception ex)
//        {

//            sw = System.IO.File.AppendText(Application.StartupPath + "\\" + strMachinename + "_Cobas400ErrorLogSavedata" + string.Format("{0:MMyyyy}", DateTime.Now) + ".txt");
//            sw.WriteLine("Error:" + ",SaveData," + str + "," + DateTime.Now.ToString() + " " + ex.Message);
//            sw.Close();
//        }
//    }