using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.OracleClient;

using System.Data.SqlClient;
using Recon_Common;
using Recon_Configuration;
using Recon_TaskOperations;
using System.Web.UI.HtmlControls;

namespace StarRecon
{
    public partial class FileName : System.Web.UI.Page
    {
        ActivityLog activityLog = new ActivityLog();
        clsMsgBoxConfigcs msgConfig = new clsMsgBoxConfigcs();
        clsFileNameConfig FNConfig = new clsFileNameConfig();
        string DeleteStatus = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            //TO CHECK SESSION IS EMPTY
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
                    hfRootPath.Value = ResolveUrl("~");
                    HtmlGenericControl DivContent = (HtmlGenericControl)Master.FindControl("DivMasterContent");
                    //HtmlGenericControl FontFooter = (HtmlGenericControl)DivContent.FindControl("fontFooter");
                    DivContent.Style.Add("height", "750px");
                    //FontFooter.Style.Add("top", "820px");

                    //TO DISPLAY FINANCIAL DETAILS
                    FNConfig.BindFinancial(ddlFinID, "FileNameConfig", true);



                    //TO DISPLAY MODULE LIST
                    FNConfig.BindModule(ddlModule, "FileNameConfig");

                    //TO DISPLAY TABLE NAME LIST
                    FNConfig.BindTableList(ddlIPTblNm, "FileNameConfig");

                    //TO DISPLAY SETTLEMENT DATE INPUT FORMAT LIST
                    FNConfig.BindSettleDTFormat(ddlSettleDateIPFormat, "FileNameConfig");

                    //TO DISPLAY SETTLEMENT DATE INPUT FORMAT LIST
                    FNConfig.BindSettleDTFormat(ddlSettleDateOPFormat, "FileNameConfig");

                    //TO DISPLAY EMPTY GRID
                    FNConfig.EmptyGrid(gvFileNameConfig, "FileNameConfig");
                    ddlEntityID.Items.Insert(0, new ListItem("--Select--", "0"));
                    ddlIPFNRecDesc.Items.Insert(0, new ListItem("--Select--", "0"));
                    ddlSettDtRecDesc.Items.Insert(0, new ListItem("--Select--", "0"));
                    ddlEntityID.Enabled = false;
                    activityLog.BindReasonCode(ddlReason, Session["FinId"].ToString(), "");
                    lockboxes();

                    if (Session["MODE"].ToString() == "C")
                    {
                        btnDecline.Text = "De-Authorize";
                        btnSave.Text = "Authorize";
                        ddlModule.Enabled = false;
                        ddlFileID.Enabled = false;
                    }
                    else
                    {
                        btnDecline.Text = "Delete";
                        btnSave.Text = "Save";
                        ddlModule.Enabled = false;
                        ddlFileID.Enabled = false;
                    }

                    ChkSaveIP.Checked = false;
                    ChkSaveIP.Checked = false;
                    CheckEnableCycleFile.Checked = false;
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    FNConfig.Write("FileNameConfig:-Page Loading Exception:-" + ex.Message);
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        protected void ddlIPTblNm_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                FNConfig.BindTblField(ddlFldPlace, ddlIPTblNm.SelectedItem.Text.Trim(), "FileNameConfig");
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    FNConfig.Write("FileNameConfig:-Calling BindTableList() Exception:-" + ex.Message);
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        protected void CheckEnableCycleFile_CheckedChanged(object sender, EventArgs e)
        {
            if (ChkSaveIP.Checked)
            {
                //txtOPFNId.Visible = false;
                //txtOPFNStartPos.Visible = false;
                //txtOPFNExtensension.Visible = false;
                //lblOPFNId.Visible = false;
                //lblOPFNStartPos.Visible = false;
                //lblOPFNExtensension.Visible = false;
            }
            else
            {
                //txtOPFNId.Visible = true;
                //txtOPFNStartPos.Visible = true;
                //txtOPFNExtensension.Visible = true;
                //lblOPFNId.Visible = true;
                //lblOPFNStartPos.Visible = true;
                //lblOPFNExtensension.Visible = true;
            }
        }
        protected void ddlEntityID_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                ddlFileID.Enabled = true;
                FNConfig.EmptyGrid(gvFileNameConfig, "FileNameConfig");
                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "EnabledCommonCtls();", true);

                if (ddlEntityID.SelectedIndex != 0)
                    FNConfig.BindFileID(ddlFileID, ddlEntityID.SelectedValue.Trim(), "FileNameConfig");
                else
                {
                    ddlFileID.Items.Clear();
                    ddlFileID.Items.Add(new ListItem("--Select--", "0"));
                }

                hfupdate.Value = "";
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    FNConfig.Write("FileNameConfig:-Calling BindGridFileNameDetail() Exception:-" + ex.Message);
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        protected void ddlFileID_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                ddlModule.Enabled = true;
                hfTxnMode.Value = "";
                FNConfig.EmptyGrid(gvFileNameConfig, "FileNameConfig");
                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "EnabledCommonCtls();", true);
                if (ddlFileID.SelectedIndex != 0)
                {
                    //TO FIND FILE NAME DETAILS
                    FNConfig.BindGridFileNameDetail(gvFileNameConfig, ddlEntityID.SelectedValue.Trim(), ddlFileID.SelectedValue.Trim(), "FileNameConfig");
                    //TO DISPLAY RECORD DESCRIPTION DETAILS
                    FNConfig.BindRecordDesc(ddlIPFNRecDesc, ddlFileID.SelectedValue.Trim(), "FileNameConfig");
                    FNConfig.BindRecordDesc(ddlSettDtRecDesc, ddlFileID.SelectedValue.Trim(), "FileNameConfig");
                    hfTxnMode.Value = FNConfig.BindFileMode(ddlFileID.SelectedValue.Trim(), "FileNameConfig");

                }
                else
                {
                    ddlIPFNRecDesc.Items.Clear();
                    ddlIPFNRecDesc.Items.Add(new ListItem("--Select--", "0"));
                    ddlSettDtRecDesc.Items.Clear();
                    ddlIPFNRecDesc.Items.Add(new ListItem("--Select--", "0"));
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    FNConfig.Write("FileNameConfig:-Calling BindGridFileNameDetail() Exception:-" + ex.Message);
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
       
        protected void gvFileNameConfig_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {

                if (e.Row.RowType == DataControlRowType.Header)
                {
                    if (Session["Mode"].ToString() == "C") { e.Row.Cells[0].Text = "Select"; }
                    else { e.Row.Cells[0].Text = "Edit"; }
                }

                if (Session["Mode"].ToString() == "C")
                {
                    btnSave.Text = "Authorize";

                }

                //TO DISPLAY SETTLEMENT DATE INPUT FORMAT LIST
              

                //TO DISPLAY SETTLEMENT DATE INPUT FORMAT LIST

                ddlSettleDateIPFormat.ClearSelection();
                FNConfig.BindSettleDTFormat(ddlSettleDateIPFormat, "FileNameConfig");
                ddlSettleDateOPFormat.ClearSelection();
                FNConfig.BindSettleDTFormat(ddlSettleDateOPFormat, "FileNameConfig");

                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    e.Row.Cells[0].Attributes.Add("onclick", "return fillFields('" + e.Row.Cells[2].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[3].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[4].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[5].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[6].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[7].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[8].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[9].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[10].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[11].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[12].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[13].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[14].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[15].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[16].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[17].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[18].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[19].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[20].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[21].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[22].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[23].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[24].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[25].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[26].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[27].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[28].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[29].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[30].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[31].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[39].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[40].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[41].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[42].Text.Replace("&nbsp;", "") + "');");
                    ddlFldPlace.SelectedValue = hfTblFldPlace.Value;
                }
                if ((e.Row.RowType == DataControlRowType.DataRow) || (e.Row.RowType == DataControlRowType.Header))
                {
                    //e.Row.Cells[1].Style.Add("display", "none");
                    e.Row.Cells[2].Style.Add("display", "none");
                    e.Row.Cells[3].Style.Add("display", "none");
                }
                if (Session["Mode"].ToString() == "C")
                {
                    if (ddlFileID.SelectedValue != "0")
                    {
                        e.Row.Cells[1].Style.Add("display", "none");
                    }
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    FNConfig.Write("FileNameConfig:-Calling BindGridFileNameDetail() Exception:-" + ex.Message);
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        protected void gvFileNameConfig_RowCreated(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    GridView HeaderGrid = (GridView)sender;
                    GridViewRow HeaderGridRow = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Insert);

                    TableCell HeaderCell = new TableCell();

                    HeaderCell = new TableCell();
                    HeaderCell.Text = "Input File Name Details";
                    HeaderCell.HorizontalAlign = HorizontalAlign.Center;
                    HeaderCell.ColumnSpan = 17;
                    HeaderGridRow.Cells.Add(HeaderCell);
                    HeaderCell.Style.Add("padding-left", "400px");
                    HeaderCell.Style.Add("color", "white");
                    HeaderCell.Style.Add("font-size", "11px");

                    HeaderCell = new TableCell();
                    HeaderCell.Text = "Settlement Date Details";
                    HeaderCell.HorizontalAlign = HorizontalAlign.Center;
                    HeaderCell.ColumnSpan = 10;
                    HeaderGridRow.Cells.Add(HeaderCell);
                    HeaderCell.Style.Add("padding-left", "170px");
                    HeaderCell.Style.Add("color", "white");
                    HeaderCell.Style.Add("font-size", "11px");

                    HeaderCell = new TableCell();
                    HeaderCell.Text = "Output File Name Details";
                    HeaderCell.HorizontalAlign = HorizontalAlign.Center;
                    HeaderCell.ColumnSpan = 3;
                    HeaderGridRow.Cells.Add(HeaderCell);
                    HeaderCell.Style.Add("padding-left", "15px");
                    HeaderCell.Style.Add("color", "white");
                    HeaderCell.Style.Add("font-size", "11px");

                    HeaderCell = new TableCell();
                    HeaderCell.Text = "Status";
                    HeaderCell.HorizontalAlign = HorizontalAlign.Center;
                    HeaderCell.ColumnSpan = 7;
                    HeaderGridRow.Cells.Add(HeaderCell);
                    HeaderCell.Style.Add("padding-left", "15px");
                    HeaderCell.Style.Add("color", "white");
                    HeaderCell.Style.Add("font-size", "11px");
                    gvFileNameConfig.Controls[0].Controls.AddAt(0, HeaderGridRow);
                }
            }
            catch (Exception ex)
            {

                FNConfig.Write("FileNameConfig:-Calling BindGridFileNameDetail() Exception:-" + ex.Message);

            }
        }

        protected void gvFileNameConfig_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                string FinId = Session["FinID"].ToString().Trim();
                string EntityID = ddlEntityID.SelectedValue.Trim();
                string ExtractProcess = rblExtProcess.SelectedValue.Trim();
                string Module = ddlModule.SelectedValue.Trim();

                string OP_ID = txtOPFNId.Text.Trim();
                string OP_SP = txtOPFNStartPos.Text.Trim();
                string OP_Ext = txtOPFNExtensension.Text.Trim();

                //INPUT DETAILS
                string IP_Present_In = rblIPFNContains.SelectedValue.Trim();
                string IP_SP = txtIPFNStartPos.Text.Trim();
                string IP_ID = txtIPFNId.Text.Trim();
                string IP_Len = "0";
                if (IP_ID != "")
                    IP_Len = txtIPFNId.Text.Length.ToString();
                else
                    IP_Len = txtIPFNLen.Text.Trim();
                string IP_Ext = txtIPFNExtensension.Text.Trim();

                string IP_FP = string.Empty;
                string IP_Delimeter = string.Empty;
                string IP_RecDesc = string.Empty;
                string IP_ContLines = string.Empty;
                string IP_RdLmt = string.Empty;
                if (IP_Present_In.Trim() == "FC")
                {
                    if (hfTxnMode.Value != "3")
                    {
                        IP_FP = txtIPFNFldPlace.Text.Trim();
                        IP_Delimeter = txtIPFNFldDelimeter.Text.Trim();
                    }
                    IP_RecDesc = ddlIPFNRecDesc.SelectedValue.Trim();
                    IP_ContLines = ddlIPFNIdContainLines.SelectedValue.Trim();
                }
                IP_RdLmt = txtDtReadLimit.Text.Trim();
                string ChkDB = rblIPChkDB.SelectedValue.Trim();
                string IP_TblName = "None";
                string IP_TblFld = "None";

                if (ChkDB == "1")
                {
                    IP_TblName = ddlIPTblNm.SelectedItem.Text.Trim();
                    IP_TblFld = hfTblFldPlace.Value.ToString().Trim();
                }

                string DT_Present_In = rblSettdtContains.SelectedValue.Trim();
                string DT_IP_Fmt = ddlSettleDateIPFormat.SelectedItem.Text.Trim();
                string DT_OP_Fmt = ddlSettleDateOPFormat.SelectedItem.Text.Trim();
                string DT_SP = txtSettleDtStartPos.Text.Trim();

                string DT_FP = string.Empty;
                string DT_Delimeter = string.Empty;
                string DT_ID = string.Empty;
                string DT_ContLines = string.Empty;
                string DT_RdLmt = string.Empty;
                string DT_RecDesc = string.Empty;

                if (DT_Present_In == "FC")
                {
                    DT_ID = txtSettDtIdentifier.Text.Trim();
                    if (hfTxnMode.Value != "3")
                    {
                        DT_FP = txtDtFldPlace.Text.Trim();
                        DT_Delimeter = txtDtFldDelimeter.Text.Trim();
                    }
                    DT_ContLines = ddlSettDtContainLines.SelectedValue.Trim();
                    DT_RecDesc = ddlSettDtRecDesc.SelectedValue.Trim();
                }

                DT_RdLmt = txtDtReadLimit.Text.Trim();

                string Chk_Flag = string.Empty;
                Chk_Flag = FNConfig.ChkFileName(FinId, IP_Present_In, IP_ID, IP_SP, IP_Len, IP_FP, IP_Delimeter, IP_RecDesc, IP_ContLines, IP_Ext, IP_RdLmt, ChkDB, IP_TblName, IP_TblFld, DT_Present_In, DT_IP_Fmt, DT_OP_Fmt, DT_SP, DT_FP, DT_Delimeter, DT_RecDesc, DT_ID, DT_ContLines, DT_RdLmt, OP_ID, OP_SP, OP_Ext, hfFileSeqNo.Value, hfupdate.Value, hfTxnMode.Value, "FileNameConfig");
                if (Session["Mode"].ToString() == "C")
                {
                    if (ddlReason.SelectedValue.ToString() == "0" && txtRejectRemark.Text == string.Empty)
                    {
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "Insert", "alert('Enter reason and remark for reject');", true);
                        return;
                    }
                    else
                    {

                        FNConfig.Manipulate_DeleteFileConfig(FinId, EntityID, ddlFileID.SelectedValue.Trim(), hfFileSeqNo.Value.Trim(), ExtractProcess, Module, DT_Present_In, DT_IP_Fmt, DT_OP_Fmt, DT_SP, DT_FP, DT_Delimeter, DT_RecDesc, DT_ID, DT_ContLines, DT_RdLmt, IP_Present_In, IP_ID, IP_SP, IP_Len, IP_FP, IP_Delimeter, IP_RecDesc, IP_ContLines, IP_Ext, IP_RdLmt, ChkDB, IP_TblName, IP_TblFld, OP_ID, OP_SP, OP_Ext, HttpContext.Current.Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRejectRemark.Text, "REJECT", Session["Mode"].ToString(), "FileNameConfig");
                        ShowMsg();
                    }
                }
                else if (Session["Mode"].ToString() == "M")
                {
                    string fileseqno = gvFileNameConfig.Rows[e.RowIndex].Cells[2].Text;
                    FNConfig.Manipulate_DeleteFileConfig(FinId, EntityID, ddlFileID.SelectedValue.Trim(), fileseqno, ExtractProcess, Module, DT_Present_In, DT_IP_Fmt, DT_OP_Fmt, DT_SP, DT_FP, DT_Delimeter, DT_RecDesc, DT_ID, DT_ContLines, DT_RdLmt, IP_Present_In, IP_ID, IP_SP, IP_Len, IP_FP, IP_Delimeter, IP_RecDesc, IP_ContLines, IP_Ext, IP_RdLmt, ChkDB, IP_TblName, IP_TblFld, OP_ID, OP_SP, OP_Ext, HttpContext.Current.Session["UserName"].ToString(), "", "", "DELETE", Session["Mode"].ToString(), "FileNameConfig");
                    lblMsg.Text = "File Name Details deleted Successfully and waiting for Authorization...!";
                    lblMsg.ForeColor = System.Drawing.Color.Green;

                }
                else if (Session["Mode"].ToString() == "D")
                {
                    string fileseqno = gvFileNameConfig.Rows[e.RowIndex].Cells[2].Text;
                    FNConfig.Manipulate_DeleteFileConfig(FinId, EntityID, ddlFileID.SelectedValue.Trim(), fileseqno, ExtractProcess, Module, DT_Present_In, DT_IP_Fmt, DT_OP_Fmt, DT_SP, DT_FP, DT_Delimeter, DT_RecDesc, DT_ID, DT_ContLines, DT_RdLmt, IP_Present_In, IP_ID, IP_SP, IP_Len, IP_FP, IP_Delimeter, IP_RecDesc, IP_ContLines, IP_Ext, IP_RdLmt, ChkDB, IP_TblName, IP_TblFld, OP_ID, OP_SP, OP_Ext, HttpContext.Current.Session["UserName"].ToString(), "", "", "DELETE", Session["Mode"].ToString(), "FileNameConfig");
                    lblMsg.Text = "File Name Details deleted Successfully...!";
                    lblMsg.ForeColor = System.Drawing.Color.Green;
                }
                FNConfig.BindGridFileNameDetail(gvFileNameConfig, ddlEntityID.SelectedValue.Trim(), ddlFileID.SelectedValue.Trim(), "FileNameConfig");
                //ScriptManager.RegisterStartupScript(Page, this.GetType(), "Insert", "alert('File Name Details deleted successfully');", true);
                //FNConfig.BindGridFileNameDetail(gvFileNameConfig, ddlEntityID.SelectedValue.Trim(), ddlFileID.SelectedValue.Trim(), "FileNameConfig");
                //ScriptManager.RegisterStartupScript(this, GetType(), "Information", "ClearFields();", true);
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    FNConfig.Write("FileNameConfig:-Calling BindGridFileNameDetail() Exception:-" + ex.Message);
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }

        protected void ChkSaveIP_CheckedChanged(object sender, EventArgs e)
        {
            if (ChkSaveIP.Checked)
            {
                //txtOPFNId.Visible = false;
                //txtOPFNStartPos.Visible = false;
                //txtOPFNExtensension.Visible = false;
                //lblOPFNId.Visible = false;
                //lblOPFNStartPos.Visible = false;
                //lblOPFNExtensension.Visible = false;
            }
            else
            {
                //txtOPFNId.Visible = true;
                //txtOPFNStartPos.Visible = true;
                //txtOPFNExtensension.Visible = true;
                //lblOPFNId.Visible = true;
                //lblOPFNStartPos.Visible = true;
                //lblOPFNExtensension.Visible = true;
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string FinId = Session["FinID"].ToString().Trim();
                string EntityID = ddlEntityID.SelectedValue.Trim();
                string ExtractProcess = rblExtProcess.SelectedValue.Trim();
                string Module = ddlModule.SelectedValue.Trim();

                string OP_ID = "";
                string OP_SP = "";
                string OP_Ext = "";
                int In_checkCycle = 0;
                string In_cycleStartPos = "";
                string In_cycleEnd = "";

                if (CheckEnableCycleFile.Checked)
                {
                    In_checkCycle = 1;
                    In_cycleStartPos = txtStartposition.Text;
                    In_cycleEnd = txtEndingLetter.Text;
                }
                else
                {
                    In_checkCycle = 0;
                    In_cycleStartPos = "";
                    In_cycleEnd = "";
                }
                if (ChkSaveIP.Checked)
                {
                    OP_ID = txtIPFNId.Text.Trim();
                    OP_SP = txtIPFNStartPos.Text.Trim();
                    OP_Ext = "TXT";
                }
                else
                {
                    OP_ID = txtOPFNId.Text.Trim();
                    OP_SP = txtOPFNStartPos.Text.Trim();
                    OP_Ext = txtOPFNExtensension.Text.Trim();
                }  

                //INPUT DETAILS
                string IP_Present_In = rblIPFNContains.SelectedValue.Trim();
                string IP_SP = txtIPFNStartPos.Text.Trim();
                string IP_ID = txtIPFNId.Text.Trim();
                string IP_Len = "0";
                if (IP_ID != "")
                    IP_Len = txtIPFNId.Text.Length.ToString();
                else
                    IP_Len = txtIPFNLen.Text.Trim();
                string IP_Ext = txtIPFNExtensension.Text.Trim();

                string IP_FP = string.Empty;
                string IP_Delimeter = string.Empty;
                string IP_RecDesc = string.Empty;
                string IP_ContLines = string.Empty;
                string IP_RdLmt = string.Empty;
                if (IP_Present_In.Trim() == "FC")
                {
                    if (hfTxnMode.Value != "3")
                    {
                        IP_FP = txtIPFNFldPlace.Text.Trim();
                        IP_Delimeter = txtIPFNFldDelimeter.Text.Trim();
                    }
                    IP_RecDesc = ddlIPFNRecDesc.SelectedValue.Trim();
                    IP_ContLines = ddlIPFNIdContainLines.SelectedValue.Trim();
                }
                IP_RdLmt = txtDtReadLimit.Text.Trim();
                string ChkDB = rblIPChkDB.SelectedValue.Trim();
                string IP_TblName = "None";
                string IP_TblFld = "None";

                if (ChkDB == "1")
                {
                    IP_TblName = ddlIPTblNm.SelectedItem.Text.Trim();
                    IP_TblFld = hfTblFldPlace.Value.ToString().Trim();
                }

                string DT_Present_In = rblSettdtContains.SelectedValue.Trim();
                string DT_IP_Fmt = ddlSettleDateIPFormat.SelectedItem.Text.Trim();
                string DT_OP_Fmt = ddlSettleDateOPFormat.SelectedItem.Text.Trim();
                string DT_SP = txtSettleDtStartPos.Text.Trim();

                string DT_FP = string.Empty;
                string DT_Delimeter = string.Empty;
                string DT_ID = string.Empty;
                string DT_ContLines = string.Empty;
                string DT_RdLmt = string.Empty;
                string DT_RecDesc = string.Empty;

                if (DT_Present_In == "FC")
                {
                    DT_ID = txtSettDtIdentifier.Text.Trim();
                    if (hfTxnMode.Value != "3")
                    {
                        DT_FP = txtDtFldPlace.Text.Trim();
                        DT_Delimeter = txtDtFldDelimeter.Text.Trim();
                    }
                    DT_ContLines = ddlSettDtContainLines.SelectedValue.Trim();
                    DT_RecDesc = ddlSettDtRecDesc.SelectedValue.Trim();
                }

                DT_RdLmt = txtDtReadLimit.Text.Trim();

                string Chk_Flag = string.Empty;
                Chk_Flag = FNConfig.ChkFileName(FinId, IP_Present_In, IP_ID, IP_SP, IP_Len, IP_FP, IP_Delimeter, IP_RecDesc, IP_ContLines, IP_Ext, IP_RdLmt, ChkDB, IP_TblName, IP_TblFld, DT_Present_In, DT_IP_Fmt, DT_OP_Fmt, DT_SP, DT_FP, DT_Delimeter, DT_RecDesc, DT_ID, DT_ContLines, DT_RdLmt, OP_ID, OP_SP, OP_Ext, hfFileSeqNo.Value, hfupdate.Value, hfTxnMode.Value, "FileNameConfig");
                if (Chk_Flag.ToUpper() != "SUCCESS")
                {
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "Update", "alert('" + Chk_Flag + "');", true);
                    FNConfig.BindTblField(ddlFldPlace, ddlIPTblNm.SelectedValue.Trim(), "FileNameConfig");
                    return;
                }
                checkdeletestatus();
                if (hfupdate.Value == "Update" && DeleteStatus == "N")
                {
                    FNConfig.Manipulate_SaveFileConfig(FinId, EntityID, ddlFileID.SelectedValue.Trim(), Convert.ToInt32(hfFileSeqNo.Value.Trim()), ExtractProcess, Module, DT_Present_In, DT_IP_Fmt, DT_OP_Fmt, DT_SP, DT_FP, DT_Delimeter, DT_RecDesc, DT_ID, DT_ContLines, DT_RdLmt, IP_Present_In, IP_ID, IP_SP, IP_Len, IP_FP, IP_Delimeter, IP_RecDesc, IP_ContLines, IP_Ext, IP_RdLmt, ChkDB, IP_TblName, IP_TblFld, OP_ID, OP_SP, OP_Ext, HttpContext.Current.Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRejectRemark.Text, "UPDATE", Session["Mode"].ToString(), "FileNameConfig", In_checkCycle, In_cycleStartPos, In_cycleEnd);
                    ShowMsg();
                }
                else if (hfupdate.Value != "Update" && DeleteStatus == "N")
                {
                    FNConfig.Manipulate_SaveFileConfig(FinId, EntityID, ddlFileID.SelectedValue.Trim(), 0, ExtractProcess, Module, DT_Present_In, DT_IP_Fmt, DT_OP_Fmt, DT_SP, DT_FP, DT_Delimeter, DT_RecDesc, DT_ID, DT_ContLines, DT_RdLmt, IP_Present_In, IP_ID, IP_SP, IP_Len, IP_FP, IP_Delimeter, IP_RecDesc, IP_ContLines, IP_Ext, IP_RdLmt, ChkDB, IP_TblName, IP_TblFld, OP_ID, OP_SP, OP_Ext, HttpContext.Current.Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRejectRemark.Text, "INSERT", Session["Mode"].ToString(), "FileNameConfig", In_checkCycle, In_cycleStartPos, In_cycleEnd);
                    ShowMsg();
                }
                else if (hfupdate.Value == "Update" && DeleteStatus == "Y")
                {
                    FNConfig.Manipulate_SaveFileConfig(FinId, EntityID, ddlFileID.SelectedValue.Trim(), Convert.ToInt32(hfFileSeqNo.Value.Trim()), ExtractProcess, Module, DT_Present_In, DT_IP_Fmt, DT_OP_Fmt, DT_SP, DT_FP, DT_Delimeter, DT_RecDesc, DT_ID, DT_ContLines, DT_RdLmt, IP_Present_In, IP_ID, IP_SP, IP_Len, IP_FP, IP_Delimeter, IP_RecDesc, IP_ContLines, IP_Ext, IP_RdLmt, ChkDB, IP_TblName, IP_TblFld, OP_ID, OP_SP, OP_Ext, HttpContext.Current.Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRejectRemark.Text, "DELETE", Session["Mode"].ToString(), "FileNameConfig", In_checkCycle, In_cycleStartPos, In_cycleEnd);
                    ShowMsg();
                }
                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "ClearFields();", true);
                FNConfig.BindGridFileNameDetail(gvFileNameConfig, ddlEntityID.SelectedValue.Trim(), ddlFileID.SelectedValue.Trim(), "FileNameConfig");

            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    FNConfig.Write("FileNameConfig:-Calling BindGridFileNameDetail() Exception:-" + ex.Message);
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        protected void ddlFinID_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (ddlFinID.SelectedIndex != 0)
                {
                    ddlEntityID.Enabled = true;
                    //TO DISPLAY ENTITY DETAILS
                    FNConfig.BindEntity(ddlEntityID, ddlFinID.SelectedValue.Trim(), "FileNameConfig");
                    FNConfig.BindReasonCode(ddlReason, ddlFinID.SelectedValue.ToString(), "FileNameConfig");
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    FNConfig.Write("FileNameConfig:-Calling BindGridEntityNameDetail() Exception:-" + ex.Message);
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        void lockboxes()
        {
            if (Session["Mode"].ToString() == "C")
            {
                btnSave.Text = "Authorize";
                btnDecline.Visible = true;
                lblReason.Visible = true;
                ddlReason.Visible = true;
                ddlReason.Enabled = true;
                txtRejectRemark.Enabled = true;
                txtRejectRemark.Visible = true;
                lblRejectRemark.Visible = true;
                rblExtProcess.Enabled = false;
                rblIPChkDB.Enabled = false;
                rblIPFNContains.Enabled = false;
                rblSettdtContains.Enabled = false;
                txtDtFldDelimeter.Enabled = false;
                txtDtFldPlace.Enabled = false;
                txtDtReadLimit.Enabled = false;
                txtIPFNExtensension.Enabled = false;
                txtIPFNFldDelimeter.Enabled = false;
                txtIPFNFldPlace.Enabled = false;
                txtIPFNId.Enabled = false;
                txtIPFNLen.Enabled = false;
                txtIPFNStartPos.Enabled = false;
                txtIPReadLimit.Enabled = false;
                txtOPFNExtensension.Enabled = false;
                txtOPFNId.Enabled = false;
                txtOPFNStartPos.Enabled = false;
                txtSettDtIdentifier.Enabled = false;
                txtSettleDtStartPos.Enabled = false;
            }
        }
        protected void btnDecline_Click(object sender, EventArgs e)
        {
            try
            {

                string FinId = Session["FinID"].ToString().Trim();
                string EntityID = ddlEntityID.SelectedValue.Trim();
                string ExtractProcess = rblExtProcess.SelectedValue.Trim();
                string Module = ddlModule.SelectedValue.Trim();

                string OP_ID = txtOPFNId.Text.Trim();
                string OP_SP = txtOPFNStartPos.Text.Trim();
                string OP_Ext = txtOPFNExtensension.Text.Trim();

                //INPUT DETAILS
                string IP_Present_In = rblIPFNContains.SelectedValue.Trim();
                string IP_SP = txtIPFNStartPos.Text.Trim();
                string IP_ID = txtIPFNId.Text.Trim();
                string IP_Len = "0";
                if (IP_ID != "")
                    IP_Len = txtIPFNId.Text.Length.ToString();
                else
                    IP_Len = txtIPFNLen.Text.Trim();
                string IP_Ext = txtIPFNExtensension.Text.Trim();

                string IP_FP = string.Empty;
                string IP_Delimeter = string.Empty;
                string IP_RecDesc = string.Empty;
                string IP_ContLines = string.Empty;
                string IP_RdLmt = string.Empty;
                if (IP_Present_In.Trim() == "FC")
                {
                    if (hfTxnMode.Value != "3")
                    {
                        IP_FP = txtIPFNFldPlace.Text.Trim();
                        IP_Delimeter = txtIPFNFldDelimeter.Text.Trim();
                    }
                    IP_RecDesc = ddlIPFNRecDesc.SelectedValue.Trim();
                    IP_ContLines = ddlIPFNIdContainLines.SelectedValue.Trim();
                }
                IP_RdLmt = txtDtReadLimit.Text.Trim();
                string ChkDB = rblIPChkDB.SelectedValue.Trim();
                string IP_TblName = "None";
                string IP_TblFld = "None";

                if (ChkDB == "1")
                {
                    IP_TblName = ddlIPTblNm.SelectedItem.Text.Trim();
                    IP_TblFld = hfTblFldPlace.Value.ToString().Trim();
                }

                string DT_Present_In = rblSettdtContains.SelectedValue.Trim();
                string DT_IP_Fmt = ddlSettleDateIPFormat.SelectedItem.Text.Trim();
                string DT_OP_Fmt = ddlSettleDateOPFormat.SelectedItem.Text.Trim();
                string DT_SP = txtSettleDtStartPos.Text.Trim();

                string DT_FP = string.Empty;
                string DT_Delimeter = string.Empty;
                string DT_ID = string.Empty;
                string DT_ContLines = string.Empty;
                string DT_RdLmt = string.Empty;
                string DT_RecDesc = string.Empty;

                if (DT_Present_In == "FC")
                {
                    DT_ID = txtSettDtIdentifier.Text.Trim();
                    if (hfTxnMode.Value != "3")
                    {
                        DT_FP = txtDtFldPlace.Text.Trim();
                        DT_Delimeter = txtDtFldDelimeter.Text.Trim();
                    }
                    DT_ContLines = ddlSettDtContainLines.SelectedValue.Trim();
                    DT_RecDesc = ddlSettDtRecDesc.SelectedValue.Trim();
                }

                DT_RdLmt = txtDtReadLimit.Text.Trim();

                string Chk_Flag = string.Empty;
                Chk_Flag = FNConfig.ChkFileName(FinId, IP_Present_In, IP_ID, IP_SP, IP_Len, IP_FP, IP_Delimeter, IP_RecDesc, IP_ContLines, IP_Ext, IP_RdLmt, ChkDB, IP_TblName, IP_TblFld, DT_Present_In, DT_IP_Fmt, DT_OP_Fmt, DT_SP, DT_FP, DT_Delimeter, DT_RecDesc, DT_ID, DT_ContLines, DT_RdLmt, OP_ID, OP_SP, OP_Ext, hfFileSeqNo.Value, hfupdate.Value, hfTxnMode.Value, "FileNameConfig");
                if (Session["Mode"].ToString() == "C")
                {
                    if (ddlReason.SelectedValue.ToString() == "0" && txtRejectRemark.Text == string.Empty)
                    {
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "Insert", "alert('Enter reason and remark for reject');", true);
                        lockboxes();
                        return;
                    }
                    else
                    {
                        FNConfig.Manipulate_DeleteFileConfig(FinId, EntityID, ddlFileID.SelectedValue.Trim(), hfFileSeqNo.Value.Trim(), ExtractProcess, Module, DT_Present_In, DT_IP_Fmt, DT_OP_Fmt, DT_SP, DT_FP, DT_Delimeter, DT_RecDesc, DT_ID, DT_ContLines, DT_RdLmt, IP_Present_In, IP_ID, IP_SP, IP_Len, IP_FP, IP_Delimeter, IP_RecDesc, IP_ContLines, IP_Ext, IP_RdLmt, ChkDB, IP_TblName, IP_TblFld, OP_ID, OP_SP, OP_Ext, HttpContext.Current.Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRejectRemark.Text, "REJECT", Session["Mode"].ToString(), "FileNameConfig");
                        FNConfig.BindGridFileNameDetail(gvFileNameConfig, ddlEntityID.SelectedValue.Trim(), ddlFileID.SelectedValue.Trim(), "FileNameConfig");
                        ShowMsg();
                    }
                }


                //ScriptManager.RegisterStartupScript(Page, this.GetType(), "Insert", "alert('File Name Details deleted successfully');", true);
                //FNConfig.BindGridFileNameDetail(gvFileNameConfig, ddlEntityID.SelectedValue.Trim(), ddlFileID.SelectedValue.Trim(), "FileNameConfig");
                //ScriptManager.RegisterStartupScript(this, GetType(), "Information", "ClearFields();", true);
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    FNConfig.Write("FileNameConfig:-Calling BindGridFileNameDetail() Exception:-" + ex.Message);
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        private void ShowMsg()
        {
            lblMsg.Visible = true;
            if (Session["Mode"].ToString() == "M")
            {
                lblMsg.Text = "File Name Details Saved Successfully and waiting for Authorization...!";
                lblMsg.ForeColor = System.Drawing.Color.Green;
            }
            else if (Session["Mode"].ToString() == "C")
            {
                if (ddlReason.SelectedValue == "0")
                {
                    lblMsg.Text = "File Name Details Authorized Successfully...!";
                    lblMsg.ForeColor = System.Drawing.Color.Green;
                }
                else
                {
                    lblMsg.Text = "File Name Details De-Authorized Successfully...!";
                    lblMsg.ForeColor = System.Drawing.Color.Green;
                }
            }
            else
                lblMsg.Text = "File Name Details Saved Successfully...!";
        }
        public void checkdeletestatus()
        {
            if (!FNConfig.Checkdeletestatus(Session["FinID"].ToString(), hfFileSeqNo.Value.Trim()))
            {
                DeleteStatus = "N";
            }
            else
            {
                DeleteStatus = "Y";
            }
        }


    }
}