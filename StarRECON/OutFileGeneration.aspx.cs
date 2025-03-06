using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.OracleClient;
using System.Data.SqlClient;
using ReconDAL;
using Recon_Configuration;
using System.Xml;
using System.IO;
using System.Text;
using Recon_Common;
using Recon_TaskOperations;
using System.Drawing;

namespace StarRecon
{
    public partial class OutFileGeneration : System.Web.UI.Page
    {
        public string ScreenName = "OutFile Generation Page";
        BL_Config_OutFile objOut = new BL_Config_OutFile();
        private static string FilesPath;
        BL_OutfileGeneration objOutFileGen = new BL_OutfileGeneration();
        BL_Task_Extract_Upload objTask = new BL_Task_Extract_Upload();
        Recon_Reports.Reports objRpt = new Recon_Reports.Reports();
        string Msg = string.Empty;
        string clearpan, Query, DesKey, pan, Acq_iss_flag, Cardnumber, networkname, accno;
        string ApproveRejectStatus = string.Empty;
        string OutFileName1, OutFileName, OutFileNameFlag, Filename;
        string PageName = "Outfile Page";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {

                if (!IsPostBack)
                {
                    ddldevicetype.Enabled = false;
                    ddltxntype.Enabled = false;
                    ddlnetworkname.Enabled = false;
                    BindFileType();
                    FilesPath = Server.MapPath(@"Files\OutPutFile\");
                    GridBind();
                    objOut.BindReasonCode(ddlReason, HttpContext.Current.Session["FinId"].ToString(), ScreenName);
                    objRpt.BindDeviceType(ddldevicetype, Session["FinId"].ToString(), PageName);
                    objRpt.BindTransactionType(ddltxntype, Session["FinId"].ToString(), PageName);
                    objRpt.BindNetwork(ddlnetworkname, Session["FinId"].ToString(), PageName);
                    objRpt.BindBranch(ddlbranch, Session["FinId"].ToString(), PageName);
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objOutFileGen.Write("ExConfig -Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        protected void ddlFileType_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dt = objOut.BindFormat(Session["FinID"].ToString(), ddlDateFormat);
            ddlDateFormat.Enabled = true;
            txtFromDate.Enabled = true;
            txtToDate.Enabled = true;
            lblOutfileGenerationVal.Text = "";
            if (ddlFileType.SelectedValue == "2" || ddlFileType.SelectedValue == "3" || ddlFileType.SelectedValue == "4")
            {
                ddldevicetype.Enabled = true;
                ddltxntype.Enabled = true;
                ddlnetworkname.Enabled = true;
            }
            else
            {
                ddldevicetype.Enabled = false;
                ddltxntype.Enabled = false;
                ddlnetworkname.Enabled = false;
            }
        }
        public void BindFileType()
        {
            try
            {
                ddlFileType.Items.Clear();
                string Qry = string.Empty;
                DataSet ds = objOutFileGen.BindFileType(HttpContext.Current.Session["FinID"].ToString());
                if (ds.Tables[0].Rows.Count > 0)
                {
                    ddlFileType.DataSource = ds.Tables[0];
                    ddlFileType.DataTextField = "FILEGEN_NAME";
                    ddlFileType.DataValueField = "FILEGEN_ID";
                    ddlFileType.DataBind();
                }
                ddlFileType.Items.Insert(0, new ListItem("--Select--", "0"));
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objOutFileGen.Write("ExConfig -Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        private void GridBind()
        {

            DataSet ds = objOutFileGen.GridBind(HttpContext.Current.Session["FinID"].ToString());
            if (ds.Tables[0].Rows.Count > 0)
            {
                gvGeneratedResult.DataSource = ds.Tables[0];
                gvGeneratedResult.DataBind();
            }
        }
        //public void writeFile(StringBuilder extractLine, string outFileName)
        //{
        //    //WRITING THE EXTRACTED LINES
        //    StreamWriter swExtractFile;
        //    if (File.Exists(HttpContext.Current.Request.PhysicalApplicationPath + "Files\\OutPutFile\\" + outFileName))
        //    {
        //        swExtractFile = File.AppendText(HttpContext.Current.Request.PhysicalApplicationPath + "Files\\OutPutFile\\" + outFileName);
        //    }
        //    else
        //    {
        //        swExtractFile = File.CreateText(HttpContext.Current.Request.PhysicalApplicationPath + "Files\\OutPutFile\\" + outFileName);
        //    }
        //    swExtractFile.WriteLine(extractLine);
        //    swExtractFile.Close();
        //}

        public void writeFile(StringBuilder extractLine, string outFileName)
        {
            //WRITING THE EXTRACTED LINES
            StreamWriter swExtractFile;
            if (File.Exists(FilesPath + outFileName))
            {
                swExtractFile = File.AppendText(FilesPath + outFileName);
            }
            else
            {
                swExtractFile = File.CreateText(FilesPath + outFileName);
            }
            swExtractFile.WriteLine(extractLine);
            swExtractFile.Close();
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            objOut.AuditTrail("Config_DomesticFeeConfiguration.aspx", "Cancel Button ClearAll Function Start");
            if (Session["MODE"].ToString() == "C")
            {
                btnCancel.Visible = true;
                btnCancel.Text = "Decline";
                ApproveRejectStatus = "R";

                if (ddlReason.SelectedValue == "0" && txtRemarks.Text == "")
                {
                    ddlReason.Visible = true;
                    lblReason.Visible = true;
                    lblRemarks.Visible = true;
                    txtRemarks.Visible = true;
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Reason & Remarks');", true);
                    //lblDisputeVal.Text = "Please Select Reason & Remarks";
                    btnGenerateTTUM.Visible = false;
                    return;
                }
                else
                {
                    Msg = objOutFileGen.DeleteOutfileGeneration(HttpContext.Current.Session["FinID"].ToString(), txtFromDate.Text, ApproveRejectStatus, ddlReason.SelectedItem.ToString(), txtRemarks.Text);
                    if (ApproveRejectStatus == "R")
                    {
                        lblOutfileGenerationVal.Text = "Outfile Generation Details has been Rejected";
                        lblOutfileGenerationVal.ForeColor = System.Drawing.Color.Red;
                    }
                    //objOut.GridPopulation(grvGroupConfig, HttpContext.Current.Session["FinID"].ToString());
                    GridBind();
                }
            }
        }
        protected void gvGeneratedResult_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
            }
        }
        protected void btnGenerateTTUM_Click(object sender, EventArgs e)
        {
            lblOutfileGenerationVal.Text = "";
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {
                if (ddlFileType.SelectedValue == "1")
                {
                    if (objOutFileGen.checkOutfileGenerationConfig(HttpContext.Current.Session["FinID"].ToString(), ddlFileType.SelectedItem.Text, txtFromDate.Text, txtToDate.Text, "0", "0", "0","0") == 0)
                    {
                        string rowcount = CheckCBEBIRR();
                        if (rowcount != "0")
                        {
                            CBEBIRR();
                            objOutFileGen.GenerateFile(HttpContext.Current.Session["FinID"].ToString(), txtFromDate.Text, txtToDate.Text, OutFileName, "", "", "", ddlFileType.SelectedItem.Text, "0", "0", "0","0");
                            objOutFileGen.GenerateFile(HttpContext.Current.Session["FinID"].ToString(), txtFromDate.Text, txtToDate.Text, OutFileNameFlag, "", "", "", ddlFileType.SelectedItem.Text, "0", "0", "0","0");
                            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert(File has been Genrated Sucessfully);", true);
                            lblOutfileGenerationVal.ForeColor = Color.Green;
                            lblOutfileGenerationVal.Text = "File has been Genrated Sucessfully";
                            GridBind();
                            clearall();
                        }
                        else
                        {
                            lblOutfileGenerationVal.ForeColor = Color.Red;
                            lblOutfileGenerationVal.Text = " No Transcation Details";
                        }
                    }
                    else
                    {
                        GridBind();
                        lblOutfileGenerationVal.ForeColor = Color.Red;
                        lblOutfileGenerationVal.Text = " File Already Genrated";
                        clearall();
                    }
                }
                else if (ddlFileType.SelectedValue == "2")
                {
                    if (objOutFileGen.checkOutfileGenerationConfig(HttpContext.Current.Session["FinID"].ToString(), ddlFileType.SelectedItem.Text, txtFromDate.Text, txtToDate.Text, ddldevicetype.SelectedItem.Text, ddltxntype.SelectedItem.Text, ddlnetworkname.SelectedItem.Text, ddlacqisstype.SelectedValue) == 0)
                    {
                        string rowcount = CheckATMPOSDEBITADJ();
                        if (rowcount != "0")
                        {
                            ATMPOSDEBITADJ();
                            objOutFileGen.GenerateFile(HttpContext.Current.Session["FinID"].ToString(), txtFromDate.Text, txtToDate.Text, OutFileName, "", "", "", ddlFileType.SelectedItem.Text, ddldevicetype.SelectedItem.Text, ddltxntype.SelectedItem.Text, ddlnetworkname.SelectedItem.Text, ddlacqisstype.SelectedValue);                 
                            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert(File has been Genrated Sucessfully);", true);
                            lblOutfileGenerationVal.ForeColor = Color.Green;
                            lblOutfileGenerationVal.Text = "File has been Genrated Sucessfully";
                            GridBind();
                            clearall();
                        }
                        else
                        {
                            lblOutfileGenerationVal.ForeColor = Color.Red;
                            lblOutfileGenerationVal.Text = " No Transcation Details";
                        }
                    }
                    else
                    {
                        GridBind();
                        lblOutfileGenerationVal.ForeColor = Color.Red;
                        lblOutfileGenerationVal.Text = " File Already Genrated";
                        clearall();
                    }
                    
                }
                else if (ddlFileType.SelectedValue == "3")
                {
                    if (objOutFileGen.checkOutfileGenerationConfig(HttpContext.Current.Session["FinID"].ToString(), ddlFileType.SelectedItem.Text, txtFromDate.Text, txtToDate.Text, ddldevicetype.SelectedItem.Text, ddltxntype.SelectedItem.Text, ddlnetworkname.SelectedItem.Text, ddlacqisstype.SelectedValue) == 0)
                    {
                        string rowcount = CheckATMPOSCREDITADJ();
                        if (rowcount != "0")
                        {
                            ATMPOSCREDITADJ();
                            objOutFileGen.GenerateFile(HttpContext.Current.Session["FinID"].ToString(), txtFromDate.Text, txtToDate.Text, OutFileName, "", "", "", ddlFileType.SelectedItem.Text, ddldevicetype.SelectedItem.Text, ddltxntype.SelectedItem.Text, ddlnetworkname.SelectedItem.Text, ddlacqisstype.SelectedValue);
                            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert(File has been Genrated Sucessfully);", true);
                            lblOutfileGenerationVal.ForeColor = Color.Green;
                            lblOutfileGenerationVal.Text = "File has been Genrated Sucessfully";
                            GridBind();
                            clearall();
                        }
                        else
                        {
                            lblOutfileGenerationVal.ForeColor = Color.Red;
                            lblOutfileGenerationVal.Text = " No Transcation Details";
                        }
                    }
                    else
                    {
                        GridBind();
                        lblOutfileGenerationVal.ForeColor = Color.Red;
                        lblOutfileGenerationVal.Text = " File Already Genrated";
                        clearall();
                    }

                }
                else if (ddlFileType.SelectedValue == "4")
                {
                    if (objOutFileGen.checkOutfileGenerationConfig(HttpContext.Current.Session["FinID"].ToString(), ddlFileType.SelectedItem.Text, txtFromDate.Text, txtToDate.Text, ddldevicetype.SelectedItem.Text, ddltxntype.SelectedItem.Text, ddlnetworkname.SelectedItem.Text, ddlacqisstype.SelectedValue) == 0)
                    {
                        string rowcount = CheckExceptionCREDITADJ();
                        if (rowcount != "0")
                        {
                            ExceptionCREDITADJ();
                            objOutFileGen.GenerateFile(HttpContext.Current.Session["FinID"].ToString(), txtFromDate.Text, txtToDate.Text, OutFileName, "", "", "", ddlFileType.SelectedItem.Text, ddldevicetype.SelectedItem.Text, ddltxntype.SelectedItem.Text, ddlnetworkname.SelectedItem.Text, ddlacqisstype.SelectedValue);
                            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert(File has been Genrated Sucessfully);", true);
                            lblOutfileGenerationVal.ForeColor = Color.Green;
                            lblOutfileGenerationVal.Text = "File has been Genrated Sucessfully";
                            GridBind();
                            clearall();
                        }
                        else
                        {
                            lblOutfileGenerationVal.ForeColor = Color.Red;
                            lblOutfileGenerationVal.Text = " No Transcation Details";
                        }
                    }
                    else
                    {
                        GridBind();
                        lblOutfileGenerationVal.ForeColor = Color.Red;
                        lblOutfileGenerationVal.Text = " File Already Genrated";
                        clearall();
                    }

                }

            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objOutFileGen.Write("ExConfig -Exception: " + ex.Message, Session["LogFileName"].ToString());
                    lblOutfileGenerationVal.Text = ex.Message.ToString();
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        public void clearall()
        {
            ddlFileType.SelectedValue = "0";
            txtFromDate.Text = "";
            txtToDate.Text = "";
        }
        private void ShowMsg(string Msg)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
        }
        protected void gvGeneratedResult_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "Outfile")
                {
                    string fileName = string.Empty;
                    string filePath = string.Empty;
                    GridViewRow gvr = (GridViewRow)((Control)e.CommandSource).NamingContainer;
                    int rowIndex = gvr.RowIndex;
                    GridViewRow row = gvGeneratedResult.Rows[rowIndex];
                    fileName = row.Cells[5].Text;
                    filePath = FilesPath.ToString();
                    if (fileName != "")
                    {
                        string path = filePath + fileName;
                        byte[] bts = File.ReadAllBytes(path);
                        Response.Clear();
                        Response.ClearHeaders();
                        Response.AddHeader("Content-Type", "Application/octet-stream");
                        Response.AddHeader("Content-Length", bts.Length.ToString());
                        Response.AddHeader("Content-Disposition", "attachment;   filename=" + fileName);
                        Response.BinaryWrite(bts);
                        Response.Flush();
                        Response.Clear();

                    }
                }

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }

        protected void gvGeneratedResult_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            Filename = gvGeneratedResult.Rows[e.RowIndex].Cells[5].Text;
            if (Filename != "")
            {
                Deleteoutfile(Filename);
            }

        }
        public void Deleteoutfile(string Filename)
        {
            File.Delete(FilesPath + "\\" + Filename);
            Msg = objOutFileGen.DeleteFileDetails(Filename);
            objOutFileGen.AuditTrail("FileGeneration.aspx", "TTUM File Deleted & File Name : " + Filename);
            GridBind();
            clearall();
            lblOutfileGenerationVal.ForeColor = Color.Green;
            lblOutfileGenerationVal.Text = Msg.ToString();

        }
        public void ATMPOSDEBITADJ()
        {
            DataTable dt = new DataTable();
            dt = objOutFileGen.BindFileTypeFILE_NAME(HttpContext.Current.Session["FinID"].ToString(), ddlFileType.SelectedItem.Text);
            DataTable dtfilename = objOutFileGen.CBEEBIRRFILE();
            OutFileName = dt.Rows[0]["FILEGEN_FORMAT"].ToString() + dtfilename.Rows[0]["FILE_DATE"].ToString() + dt.Rows[0]["FILEGEN_EXT"].ToString();
            int padlength;
            PCIDSS.PCIDSS Pci = new PCIDSS.PCIDSS();
            StringBuilder sb = new StringBuilder();
            //============================Header======================== =======================
            DataTable dtheader = objOutFileGen.Header();
            if (dtheader.Rows.Count > 0)
            {
                foreach (DataRow row in dtheader.Rows)
                {
                    sb.Clear();
                    for (int i = 0; i < dtheader.Columns.Count; i++)
                    {

                        sb.Append(row[i].ToString());

                    }
                    sb.AppendLine().Replace("\r\n", "");
                    objTask.WriteExtractedLine(sb.ToString(), FilesPath  + OutFileName);
                    sb.Clear();
                }
            }
            //============================Detail================================================
            DataTable dtData = objOutFileGen.FileGeneratetext(txtFromDate.Text, txtToDate.Text, ddldevicetype.SelectedItem.Text, ddltxntype.SelectedValue, ddlnetworkname.SelectedItem.Text, ddlacqisstype.SelectedValue,ddlbranch.SelectedValue);
            if (dtData.Rows.Count > 0)
            {

                string CurLine = string.Empty;
                foreach (DataRow row in dtData.Rows)
                {
                    sb.Clear();
                    for (int i = 0; i < dtData.Columns.Count; i++)
                    {
                        if (i == 0)
                        {
                            Cardnumber=row[i].ToString();
                        }
                        else if (i == 1)
                        {
                            networkname=row[i].ToString();
                        }
                        else if (i == 2)
                        {
                            Acq_iss_flag = row[i].ToString();
                        }
                        else if (i == 4)
                        {
                            DataTable dtACCNO = objOutFileGen.ACCNO(Cardnumber.Substring(0, 6), networkname, Acq_iss_flag, ddldevicetype.SelectedItem.Text, ddltxntype.SelectedValue, ddlFileType.SelectedValue);

                            if (dtACCNO.Rows.Count > 0)
                            {
                                accno = "1" + dtACCNO.Rows[0]["GL_CODE"].ToString();
                                padlength = 35 - accno.Length;
                                clearpan = Getpadright(padlength, "", accno);
                                sb.Append(clearpan);
                            }
                            else
                            {
                                sb.Append(row[i].ToString());
                            }
                        }
                        else if (i == 20)
                        {
                            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                            Query = "SELECT PCI_ENCRYPT_KEY FROM RECON_CONFIG_PCI WHERE FIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "'";
                            DesKey = DAL.ReturnScalar(Query, CommandType.Text);
                            pan = row[i].ToString();
                            clearpan = Pci.DecryptTripleDES(pan, DesKey);
                            padlength = 38 - clearpan.Length;
                            clearpan = Getpadright(padlength, "", clearpan);
                            sb.Append(clearpan);

                        }
                        else
                        {
                            sb.Append(row[i].ToString());
                        }

                    }

                    sb.AppendLine().Replace("\r\n", "");
                    objTask.WriteExtractedLine(sb.ToString(), FilesPath  + OutFileName);
                    sb.Clear();
                }
            }
            //============================Footer================================================
            DataTable dtfooter = objOutFileGen.Footer();
            if (dtheader.Rows.Count > 0)
            {
                foreach (DataRow row in dtfooter.Rows)
                {
                    sb.Clear();
                    for (int i = 0; i < dtfooter.Columns.Count; i++)
                    {

                        sb.Append(row[i].ToString());

                    }
                    sb.AppendLine().Replace("\r\n", "");
                    objTask.WriteExtractedLine(sb.ToString(), FilesPath  + OutFileName);
                    sb.Clear();
                }
            }



        }
        public string Getpadright(int padlength, string paddefaultvalue, string text)
        {
            if (paddefaultvalue == "SPACE" || paddefaultvalue == "")
            {
                paddefaultvalue = string.Empty;
                for (int i = 1; i <= padlength; i++)
                {
                    paddefaultvalue = "" + paddefaultvalue;
                }
            }
            if (paddefaultvalue == "0")
            {
                paddefaultvalue = string.Empty;
                for (int i = 1; i <= padlength; i++)
                {
                    paddefaultvalue = "0" + paddefaultvalue;
                }
            }
            string padwithtext = text + paddefaultvalue.PadRight(padlength);
            return padwithtext;

        }
        public string Getpadleft(int padlength, string paddefaultvalue, string text)
        {
            if (paddefaultvalue == "SPACE" || paddefaultvalue == "")
            {
                paddefaultvalue = string.Empty;
                for (int i = 1; i <= padlength; i++)
                {
                    paddefaultvalue = "" + paddefaultvalue;
                }
            }
            if (paddefaultvalue == "0")
            {
                paddefaultvalue = string.Empty;
                for (int i = 1; i <= padlength; i++)
                {
                    paddefaultvalue = "0" + paddefaultvalue;
                }
            }
            string padwithtext = paddefaultvalue.PadLeft(padlength);
            return padwithtext;

        }
        public string CheckCBEBIRR()
        {
            string Data = "";
            //============================Detail================================================
            DataTable dtData = objOutFileGen.FileGenerateCBEBIRR(HttpContext.Current.Session["FinID"].ToString(), txtFromDate.Text, txtToDate.Text);
            if (dtData.Rows.Count > 0)
            {
                Data = "1";
                return Data;
            }
            else
            {
                Data = "0";
                return Data;
            }
        }
        public string CheckATMPOSDEBITADJ()
        {
            string Data = "";
            //============================Detail================================================
            DataTable dtData = objOutFileGen.FileGeneratetext(txtFromDate.Text, txtToDate.Text, ddldevicetype.SelectedItem.Text, ddltxntype.SelectedValue, ddlnetworkname.SelectedItem.Text, ddlacqisstype.SelectedValue, ddlbranch.SelectedValue);
            if (dtData.Rows.Count > 0)
            {
                Data = "1";
                return Data;
            }
            else
            {
                Data = "0";
                return Data;
            }
        }
        public string CheckATMPOSCREDITADJ()
        {
            string Data = "";
            //============================Detail================================================
            DataTable dtData = objOutFileGen.CREDITADJ(txtFromDate.Text, txtToDate.Text, ddldevicetype.SelectedItem.Text, ddltxntype.SelectedValue, ddlnetworkname.SelectedItem.Text, ddlacqisstype.SelectedValue, ddlbranch.SelectedValue);
            if (dtData.Rows.Count > 0)
            {
                Data = "1";
                return Data;
            }
            else
            {
                Data = "0";
                return Data;
            }
        }
        public void CBEBIRR()
        {
            DataTable dt = new DataTable();
            dt = objOutFileGen.BindFileTypeFILE_NAME(HttpContext.Current.Session["FinID"].ToString(), ddlFileType.SelectedItem.Text);
            DataTable dtheader = objOutFileGen.CBEEBIRRFILE();
            OutFileName = dt.Rows[0]["FILEGEN_FORMAT"].ToString() + dtheader.Rows[0]["FILE_DATE"].ToString() + dt.Rows[0]["FILEGEN_EXT"].ToString();
            OutFileNameFlag = dt.Rows[0]["FILEGEN_FORMAT"].ToString() + dtheader.Rows[0]["FILE_DATE"].ToString() + ".flg";
            StringBuilder sb = new StringBuilder();

            //============================Header======================== =======================            
            if (dtheader.Rows.Count > 0)
            {
                foreach (DataRow row in dtheader.Rows)
                {
                    sb.Clear();
                    for (int i = 0; i < dtheader.Columns.Count; i++)
                    {
                        if (i != 4)
                        {
                            sb.Append(row[i].ToString());
                        }

                    }
                    sb.AppendLine().Replace("\r\n", "");
                    objTask.WriteExtractedLine(sb.ToString(), FilesPath + "\\" + OutFileName);
                    sb.Clear();
                }
            }
            //============================Detail================================================
            DataTable dtData = objOutFileGen.FileGenerateCBEBIRR(HttpContext.Current.Session["FinID"].ToString(), txtFromDate.Text, txtToDate.Text);
            if (dtData.Rows.Count > 0)
            {

                string CurLine = string.Empty;
                foreach (DataRow row in dtData.Rows)
                {
                    sb.Clear();
                    for (int i = 0; i < dtData.Columns.Count; i++)
                    {

                        sb.Append(row[i].ToString() + ",");

                    }
                    sb.AppendLine().Replace("\r\n", "");
                    objTask.WriteExtractedLine(sb.ToString(), FilesPath + "\\" + OutFileName);
                    sb.Clear();
                }
            }
            objTask.WriteExtractedLine(sb.ToString(), FilesPath + "\\" + OutFileNameFlag);
        }
        public void ATMPOSCREDITADJ()
        {
            DataTable dt = new DataTable();
            dt = objOutFileGen.BindFileTypeFILE_NAME(HttpContext.Current.Session["FinID"].ToString(), ddlFileType.SelectedItem.Text);
            DataTable dtfilename = objOutFileGen.CBEEBIRRFILE();
            OutFileName = dt.Rows[0]["FILEGEN_FORMAT"].ToString() + dtfilename.Rows[0]["FILE_DATE"].ToString() + dt.Rows[0]["FILEGEN_EXT"].ToString();
            int padlength;
            PCIDSS.PCIDSS Pci = new PCIDSS.PCIDSS();
            StringBuilder sb = new StringBuilder();
            //============================Header======================== =======================
            DataTable dtheader = objOutFileGen.Header();
            if (dtheader.Rows.Count > 0)
            {
                foreach (DataRow row in dtheader.Rows)
                {
                    sb.Clear();
                    for (int i = 0; i < dtheader.Columns.Count; i++)
                    {

                        sb.Append(row[i].ToString());

                    }
                    sb.AppendLine().Replace("\r\n", "");
                    objTask.WriteExtractedLine(sb.ToString(), FilesPath + OutFileName);
                    sb.Clear();
                }
            }
            //============================Detail================================================
            DataTable dtData = objOutFileGen.CREDITADJ(txtFromDate.Text, txtToDate.Text, ddldevicetype.SelectedItem.Text, ddltxntype.SelectedValue, ddlnetworkname.SelectedItem.Text, ddlacqisstype.SelectedValue, ddlbranch.SelectedValue);
            if (dtData.Rows.Count > 0)
            {

                string CurLine = string.Empty;
                foreach (DataRow row in dtData.Rows)
                {
                    sb.Clear();
                    for (int i = 0; i < dtData.Columns.Count; i++)
                    {
                        if (i == 0)
                        {
                            Cardnumber = row[i].ToString();
                        }
                        else if (i == 1)
                        {
                            networkname = row[i].ToString();
                        }
                        else if (i == 2)
                        {
                            Acq_iss_flag = row[i].ToString();
                        }
                        else if (i == 3)
                        {
                            //Acq_iss_flag = row[i].ToString();
                        }
                        else if (i == 5)
                        {

                            if (networkname == "ENS" && Acq_iss_flag=="I")
                            {
                                accno = "1" + "ETB1753600010162";
                                padlength = 35 - accno.Length;
                                clearpan = Getpadright(padlength, "", accno);
                                sb.Append(clearpan);
                            }
                            //else if (networkname == "ENS" && Acq_iss_flag == "A")
                            //{
                            //    accno = "1" + "ETB1263500010162";
                            //    padlength = 35 - accno.Length;
                            //    clearpan = Getpadright(padlength, "", accno);
                            //    sb.Append(clearpan);
                            //}
                            else
                            {
                                sb.Append(row[i].ToString());
                            }
                        }
                        else if (i == 30)
                        {
                            DataTable dtACCNO = new DataTable();
                            if (networkname == "ENS" && Acq_iss_flag == "I")
                            {

                            }
                            else
                            {
                                dtACCNO = objOutFileGen.ACCNO(Cardnumber.Substring(0, 6), networkname, Acq_iss_flag, ddldevicetype.SelectedItem.Text, ddltxntype.SelectedValue, ddlFileType.SelectedValue);
                            }
                            if (dtACCNO.Rows.Count > 0)
                            {
                                accno = dtACCNO.Rows[0]["GL_CODE"].ToString();
                                padlength = 20 - accno.Length;
                                clearpan = Getpadright(padlength, "", accno);
                                sb.Append(clearpan);
                            }
                            else
                            {
                                sb.Append(row[i].ToString());
                            }
                        }
                        else if (i == 21)
                        {
                            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                            Query = "SELECT PCI_ENCRYPT_KEY FROM RECON_CONFIG_PCI WHERE FIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "'";
                            DesKey = DAL.ReturnScalar(Query, CommandType.Text);
                            pan = row[i].ToString();
                            clearpan = Pci.DecryptTripleDES(pan, DesKey);
                            padlength = 38 - clearpan.Length;
                            clearpan = Getpadright(padlength, "", clearpan);
                            sb.Append(clearpan);

                        }
                        else
                        {
                            sb.Append(row[i].ToString());
                        }

                    }

                    sb.AppendLine().Replace("\r\n", "");
                    objTask.WriteExtractedLine(sb.ToString(), FilesPath + OutFileName);
                    sb.Clear();
                }
            }
            //============================Footer================================================
            DataTable dtfooter = objOutFileGen.Footer();
            if (dtheader.Rows.Count > 0)
            {
                foreach (DataRow row in dtfooter.Rows)
                {
                    sb.Clear();
                    for (int i = 0; i < dtfooter.Columns.Count; i++)
                    {

                        sb.Append(row[i].ToString());

                    }
                    sb.AppendLine().Replace("\r\n", "");
                    objTask.WriteExtractedLine(sb.ToString(), FilesPath + OutFileName);
                    sb.Clear();
                }
            }



        }

        public string CheckExceptionCREDITADJ()
        {
            string Data = "";
            //============================Detail================================================
            DataTable dtData = objOutFileGen.ExceptionCREDITADJ(txtFromDate.Text, txtToDate.Text, ddldevicetype.SelectedItem.Text, ddltxntype.SelectedValue, ddlnetworkname.SelectedItem.Text, ddlacqisstype.SelectedValue, ddlbranch.SelectedValue);
            if (dtData.Rows.Count > 0)
            {
                Data = "1";
                return Data;
            }
            else
            {
                Data = "0";
                return Data;
            }
        }

        public void ExceptionCREDITADJ()
        {
            DataTable dt = new DataTable();
            dt = objOutFileGen.BindFileTypeFILE_NAME(HttpContext.Current.Session["FinID"].ToString(), ddlFileType.SelectedItem.Text);
            DataTable dtfilename = objOutFileGen.CBEEBIRRFILE();
            OutFileName = dt.Rows[0]["FILEGEN_FORMAT"].ToString() + dtfilename.Rows[0]["FILE_DATE"].ToString() + dt.Rows[0]["FILEGEN_EXT"].ToString();
            int padlength;
            PCIDSS.PCIDSS Pci = new PCIDSS.PCIDSS();
            StringBuilder sb = new StringBuilder();
            //============================Header======================== =======================
            DataTable dtheader = objOutFileGen.Header();
            if (dtheader.Rows.Count > 0)
            {
                foreach (DataRow row in dtheader.Rows)
                {
                    sb.Clear();
                    for (int i = 0; i < dtheader.Columns.Count; i++)
                    {

                        sb.Append(row[i].ToString());

                    }
                    sb.AppendLine().Replace("\r\n", "");
                    objTask.WriteExtractedLine(sb.ToString(), FilesPath + OutFileName);
                    sb.Clear();
                }
            }
            //============================Detail================================================
            DataTable dtData = objOutFileGen.ExceptionCREDITADJ(txtFromDate.Text, txtToDate.Text, ddldevicetype.SelectedItem.Text, ddltxntype.SelectedValue, ddlnetworkname.SelectedItem.Text, ddlacqisstype.SelectedValue, ddlbranch.SelectedValue);
            if (dtData.Rows.Count > 0)
            {

                string CurLine = string.Empty;
                foreach (DataRow row in dtData.Rows)
                {
                    sb.Clear();
                    for (int i = 0; i < dtData.Columns.Count; i++)
                    {
                        if (i == 0)
                        {
                            Cardnumber = row[i].ToString();
                        }
                        else if (i == 1)
                        {
                            networkname = row[i].ToString();
                        }
                        else if (i == 2)
                        {
                            Acq_iss_flag = row[i].ToString();
                        }
                        else if (i == 3)
                        {
                            //Acq_iss_flag = row[i].ToString();
                        }
                        else if (i == 5)
                        {

                            if (networkname == "ENS" && Acq_iss_flag == "I")
                            {
                                accno = "1" + "ETB1753600010162";
                                padlength = 35 - accno.Length;
                                clearpan = Getpadright(padlength, "", accno);
                                sb.Append(clearpan);
                            }
                            //else if (networkname == "ENS" && Acq_iss_flag == "A")
                            //{
                            //    accno = "1" + "ETB1263500010162";
                            //    padlength = 35 - accno.Length;
                            //    clearpan = Getpadright(padlength, "", accno);
                            //    sb.Append(clearpan);
                            //}
                            else
                            {
                                sb.Append(row[i].ToString());
                            }
                        }
                        else if (i == 30)
                        {
                            DataTable dtACCNO = new DataTable();
                            if (networkname == "ENS" && Acq_iss_flag == "I")
                            {

                            }
                            else if(Acq_iss_flag == "A")
                            {
                                if (networkname == "ENS")
                                {
                                    accno = "ETB1750100010162";
                                }
                                if (networkname == "VISA")
                                {
                                    accno = "ETB1750100030162";
                                }
                                if (networkname == "MASTER")
                                {
                                    accno = "ETB1750100040162";
                                }
                                if (networkname == "CUP")
                                {
                                    accno = "ETB1750100050162";
                                }
                                padlength = 20 - accno.Length;
                                clearpan = Getpadright(padlength, "", accno);
                                sb.Append(clearpan);
                                //dtACCNO = objOutFileGen.ACCNO(Cardnumber.Substring(0, 6), networkname, Acq_iss_flag, ddldevicetype.SelectedItem.Text, ddltxntype.SelectedValue);
                            }
                            //if (dtACCNO.Rows.Count > 0)
                            //{
                            //    accno = dtACCNO.Rows[0]["GL_CODE"].ToString();
                            //    padlength = 20 - accno.Length;
                            //    clearpan = Getpadright(padlength, "", accno);
                            //    sb.Append(clearpan);
                            //}
                            else
                            {
                                sb.Append(row[i].ToString());
                            }
                        }
                        else if (i == 21)
                        {
                            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                            Query = "SELECT PCI_ENCRYPT_KEY FROM RECON_CONFIG_PCI WHERE FIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "'";
                            DesKey = DAL.ReturnScalar(Query, CommandType.Text);
                            pan = row[i].ToString();
                            clearpan = Pci.DecryptTripleDES(pan, DesKey);
                            padlength = 38 - clearpan.Length;
                            clearpan = Getpadright(padlength, "", clearpan);
                            sb.Append(clearpan);

                        }
                        else
                        {
                            sb.Append(row[i].ToString());
                        }

                    }

                    sb.AppendLine().Replace("\r\n", "");
                    objTask.WriteExtractedLine(sb.ToString(), FilesPath + OutFileName);
                    sb.Clear();
                }
            }
            //============================Footer================================================
            DataTable dtfooter = objOutFileGen.Footer();
            if (dtheader.Rows.Count > 0)
            {
                foreach (DataRow row in dtfooter.Rows)
                {
                    sb.Clear();
                    for (int i = 0; i < dtfooter.Columns.Count; i++)
                    {

                        sb.Append(row[i].ToString());

                    }
                    sb.AppendLine().Replace("\r\n", "");
                    objTask.WriteExtractedLine(sb.ToString(), FilesPath + OutFileName);
                    sb.Clear();
                }
            }



        }

    }
}