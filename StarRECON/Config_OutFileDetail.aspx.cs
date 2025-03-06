using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using Recon_Common;
using Recon_Configuration;
using System.Globalization;
using System.Data;

namespace StarRecon
{
    public partial class Config_OutFileDetail : System.Web.UI.Page
    {
        BL_Config_OutFile objOut = new BL_Config_OutFile();
        BL_Config_File objFile = new BL_Config_File();
        ActivityLog objAct = new ActivityLog();
        public string ScreenName = "OutFile Detail";
        string ApproveRejectStatus = string.Empty;
        string Msg = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                //HtmlGenericControl DivContent = (HtmlGenericControl)Master.FindControl("DivMasterContent");
                //DivContent.Style.Add("weight", "1000px");
                btnCancel.Attributes.Add("onclick", "return confirm('Do you want to Cancel this OutFile Details');");
                objFile.BindRecdDesc(ddlRecordType);
                //objAct.BindFieldType(ddlFieldType,ScreenName);
                ddlFieldType.Items.Insert(0, new ListItem("--Select--"));
                ddlRecordType.Items.Insert(0, new ListItem("--Select--"));
                objOut.BindOutFileType(ddlOutFileType, Session["FinID"].ToString());
                //objOut.BindGrid(grvFieldStructure, HttpContext.Current.Session["FinID"].ToString());
                objAct.BindSettleDTFormat(ddlExtDateFormat,ScreenName);
               // ddlExtDateFormat.Items.Insert(0, new ListItem("--select--"));
                objOut.BindReasonCode(ddlReason, HttpContext.Current.Session["FinId"].ToString(), ScreenName);
                if (HttpContext.Current.Session["MODE"].ToString() == "C")
                {
                    btnNew.Visible = false;
                    btnEdit.Visible = false;
                    btnInsert.Visible = false;
                    btnSave.Visible = true;
                    btnSave.Visible = true;
                    btnDelete.Text = "De-Authorize";
                    btnSave.Text = "Authorize";
                    btnDelete.Visible = true;
                    btnCancel.Visible = false;
                    txtFinID.Enabled = false;
                    lblFinID.Visible = false;
                    txtFinID.Visible = false;
                    ddlOutFileType.Enabled = false;
                    ddlRecordType.Enabled = false;
                    ddlFieldName.Enabled = false;
                    txtFieldPlace.Enabled = false;
                    txtFieldFormat.Enabled = false;
                    txtFieldStartPos.Enabled = false;
                    txtFieldLength.Enabled = false;
                    ddlFieldType.Enabled = false;
                    ddlExtDateFormat.Enabled = false;
                    ddlFldManip.Enabled = false;
                    txtPadding.Enabled = false;
                    rblTableMap.Enabled = false;
                    cblFieldMap.Enabled = false;
                    lblReason.Visible = false;
                    ddlReason.Visible = false;
                    lblRemarks.Visible = false;
                    txtRemarks.Visible = false;
                }
                else
                {
                    btnNew.Visible = true;
                    btnEdit.Visible = false;
                    btnSave.Visible = false;
                    btnInsert.Visible = false;
                    btnDelete.Visible = false;
                    txtFinID.Enabled = false;
                    ddlOutFileType.Enabled = false;
                    ddlRecordType.Enabled = false;
                    ddlFieldName.Enabled = false;
                    txtFieldPlace.Enabled = false;
                    txtFieldFormat.Enabled = false;
                    txtFieldStartPos.Enabled = false;
                    txtFieldLength.Enabled = false;
                    ddlFieldType.Enabled = false;
                    ddlExtDateFormat.Enabled = false;
                    ddlFldManip.Enabled = false;
                    txtPadding.Enabled = false;
                    rblTableMap.Enabled = false;
                    cblFieldMap.Enabled = false;
                    lblReason.Visible = false;
                    ddlReason.Visible = false;
                    lblRemarks.Visible = false;
                    txtRemarks.Visible = false;
                    txtFinID.Visible = false;
                    lblFinID.Visible = false;
                }
            }
        }
        protected void btnInsert_Click(object sender, EventArgs e)
        {
            int Save_FlagFin = 0;
                if (Session["MODE"].ToString() == "C")
                {
                    btnSave.Visible = true;
                    btnSave.Text = "Authorize";
                    ApproveRejectStatus = "A";
                    Save_FlagFin = 2;
                }
                else
                {
                    Save_FlagFin = Convert.ToInt32(ViewState["Save_FlagFin"].ToString());
                }
                if (Save_FlagFin == 1)
                {
                    if (Session["MODE"].ToString() == "M")
                        ApproveRejectStatus = "P";
                    if (Session["MODE"].ToString() == "D")
                        ApproveRejectStatus = "D";
                    objOut.InsertFileDetail(Session["FinID"].ToString(), ddlOutFileType.SelectedValue.ToString(), ddlRecordType.SelectedValue.ToString(), ddlFieldName.SelectedValue.Trim(), txtFieldPlace.Text.Trim(), ddlFieldType.SelectedValue.ToString(), txtFieldLength.Text.Trim(), string.Empty, txtFieldStartPos.Text.Trim(), txtFieldFormat.Text.Trim(), string.Empty, ddlFldManip.SelectedValue.ToString(), ddlExtDateFormat.SelectedItem.Text, string.Empty, txtPadding.Text, "Insert", string.Empty, "P", ddlReason.SelectedValue, txtRemarks.Text);                   
                    objOut.BindGrid(grvFieldStructure, HttpContext.Current.Session["FinID"].ToString(), ddlOutFileType.SelectedItem.Value);
                    grvFieldStructure.Visible = true;
                    grvFieldStructure.SelectedIndex = -1;
                    ClearAll();
                    cancelFileStructure();
                }
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                int Save_FlagFin = 0;
                if (Session["MODE"].ToString() == "C")
                {
                    btnSave.Visible = true;
                    btnSave.Text = "Authorize";
                    ApproveRejectStatus = "A";
                    Save_FlagFin = 2;
                }
                else
                {
                    Save_FlagFin = Convert.ToInt32(ViewState["Save_FlagFin"].ToString());
                }
                
                if (Save_FlagFin == 2)
                {
                    if (Session["MODE"].ToString() == "M")
                    {

                        ShowMsg(objOut.update(Session["FinID"].ToString(), grvFieldStructure.SelectedRow.Cells[1].Text, ddlRecordType.SelectedValue.ToString(), ddlFieldName.SelectedValue.Trim(), txtFieldPlace.Text.Trim(), ddlFieldType.SelectedValue.ToString(), txtFieldLength.Text.Trim(), string.Empty, txtFieldStartPos.Text.Trim(), txtFieldFormat.Text.Trim(), string.Empty, ddlFldManip.SelectedValue.ToString(), ddlExtDateFormat.SelectedItem.Text, string.Empty, txtPadding.Text, "Update", ViewState["KeyValue"].ToString(), ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text));
                    lblOutfiledetailVal.Text = "Outfile Detail Updated successfully and waiting for Authorization...!";
                    lblOutfiledetailVal.ForeColor = System.Drawing.Color.Green;
                    ClearAll();
                    
                    }

                    else if (Session["MODE"].ToString() == "D")
                    {
                        
                    }
                    else if (Session["Mode"].ToString() == "C")
                    {
                        if (ViewState["DelFlag"].ToString() == "P")
                        {
                            if (ViewState["Status"].ToString() == "P")
                            {
                                ShowMsg(objOut.DeleteFileDetail(Session["FinID"].ToString(), grvFieldStructure.SelectedRow.Cells[1].Text, grvFieldStructure.SelectedRow.Cells[3].Text, "Update", ViewState["KeyValue"].ToString(), ApproveRejectStatus, HReason.Value, HRemarks.Value));
                                ClearAll();
                                btnNew.Visible = false;
                                btnSave.Visible = true;
                                btnDelete.Visible = true;
                                btnDelete.Text = "De-Authorize";
                                btnSave.Text = "Authorize";
                            }
                            else
                            {
                                ShowMsg(objOut.DeleteFileDetail(Session["FinID"].ToString(), grvFieldStructure.SelectedRow.Cells[1].Text, grvFieldStructure.SelectedRow.Cells[3].Text, "Update", ViewState["KeyValue"].ToString(), ApproveRejectStatus, HReason.Value, HRemarks.Value));
                            }
                        }
                            else
                            {
                                ShowMsg(objOut.update(Session["FinID"].ToString(), grvFieldStructure.SelectedRow.Cells[1].Text, ddlRecordType.SelectedValue.ToString(), ddlFieldName.SelectedValue.Trim(), txtFieldPlace.Text.Trim(), ddlFieldType.SelectedValue.ToString(), txtFieldLength.Text.Trim(), string.Empty, txtFieldStartPos.Text.Trim(), txtFieldFormat.Text.Trim(), string.Empty, ddlFldManip.SelectedValue.ToString(), ddlExtDateFormat.SelectedItem.Text, string.Empty, txtPadding.Text, "Update", ViewState["KeyValue"].ToString(), "A", ddlReason.SelectedValue, txtRemarks.Text));
                            }
                        }
                    objOut.BindGrid(grvFieldStructure, HttpContext.Current.Session["FinID"].ToString(),ddlOutFileType.SelectedItem.Value);
                    grvFieldStructure.Visible = true;
                    ClearAll();

                    cancelFileStructure();
                    ddlRecordType.ClearSelection();
                    ddlFieldType.ClearSelection();
                    grvFieldStructure.SelectedIndex = -1;
                    rblTableMap.Visible = false;
                    cblFieldMap.Visible = false;

                    btnNew.Visible = true;
                    btnCancel.Enabled = true;
                    btnSave.Enabled = false;
                }

                else
                {
                    //ShowMsg("Details Already Exist");
                    lblOutfiledetailVal.Text = "Outfile Structure Details Already Exist";
                    lblOutfiledetailVal.ForeColor = System.Drawing.Color.Red;
                }
            }

            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objOut.Write("OutFileStruConfig:- -Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
            //int Save_FlagFin = 0;
            //    if (Session["MODE"].ToString() == "C")
            //    {
            //        btnSave.Visible = true;
            //        btnSave.Text = "Authorize";
            //        ApproveRejectStatus = "A";
            //        Save_FlagFin = 2;
            //    }
            //    else
            //    {
            //        //Save_FlagFin = Convert.ToInt32(ViewState["Save_FlagFin"].ToString());
            //    }
            //    if (Save_FlagFin == 2)
            //    {
            //        if (Session["MODE"].ToString() == "M")
            //            ApproveRejectStatus = "P";
            //        if (Session["MODE"].ToString() == "D")
            //            ApproveRejectStatus = "D";
            //        //ShowMsg(objOut.update(Session["FinID"].ToString(), grvFieldStructure.SelectedRow.Cells[1].Text, grvFieldStructure.SelectedRow.Cells[2].Text, txtFieldName.Text.Trim(), txtFieldPlace.Text.Trim(), grvFieldStructure.SelectedRow.Cells[5].Text, txtFieldLength.Text.Trim(), string.Empty, txtFieldStartPos.Text.Trim(), string.Empty, txtFieldFormat.Text.Trim(), grvFieldStructure.SelectedRow.Cells[9].Text, grvFieldStructure.SelectedRow.Cells[11].Text, ddlOutFileType.SelectedValue.ToString(), txtPadding.Text, grvFieldStructure.SelectedRow.Cells[3].Text, "Update", ViewState["KeyValue"].ToString(), ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text));
            //        if (ApproveRejectStatus == "D")
            //        {
            //            lblOutfiledetailVal.Text = "OutFile Details Updated Successfully";
            //            lblOutfiledetailVal.ForeColor = System.Drawing.Color.Green;
            //        }
            //        if (ApproveRejectStatus == "P")
            //        {
            //            lblOutfiledetailVal.Text = "OutFile Detail Yet to Authorize";
            //            lblOutfiledetailVal.ForeColor = System.Drawing.Color.Green;
            //        }
            //        if (ApproveRejectStatus == "A")
            //        {
            //            lblOutfiledetailVal.Text = "OutFile Details Approved Successfully";
            //            lblOutfiledetailVal.ForeColor = System.Drawing.Color.Green;
            //        }
            //        if (ApproveRejectStatus == "R")
            //        {
            //            lblOutfiledetailVal.Text = "OutFile Details has been Rejected";
            //            lblOutfiledetailVal.ForeColor = System.Drawing.Color.Red;
            //        }
            //        objOut.BindGrid(grvFieldStructure, HttpContext.Current.Session["FinID"].ToString());
            //        grvFieldStructure.Visible = true;
            //        cancelFileStructure();
            //        ddlRecordType.ClearSelection();
            //        ddlFieldType.ClearSelection();
            //        grvFieldStructure.SelectedIndex = -1;
            //        rblTableMap.Visible = false;
            //        cblFieldMap.Visible = false;

            //        btnNew.Visible = false;
            //        btnCancel.Enabled = true;
            //        btnSave.Enabled = true;
            //    }
        
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("Recon.aspx", false);
            

        }
        protected void ddlFinName_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        
        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            objOut.AuditTrail("Config_OutfileDetailConfiguration.aspx", "Cancel Button ClearAll Function Start");
            if (Session["MODE"].ToString() == "C")
            {
                btnDelete.Visible = true;
                btnDelete.Text = "De-Authorize";
                ApproveRejectStatus = "R";
                btnCancel.Visible = false;

                if (ddlReason.SelectedValue == "0" && txtRemarks.Text == "")
                {
                    ddlReason.Visible = true;
                    lblReason.Visible = true;
                    lblRemarks.Visible = true;
                    txtRemarks.Visible = true;
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Reason & Remarks');", true);
                    btnSave.Visible = false;
                    return;
                }
                else
                {
                    if (ViewState["DelFlag"].ToString() == "P")
                    {
                        if (ViewState["Status"].ToString() == "P")
                        {
                            ShowMsg(objOut.DeleteFileDetail(Session["FinID"].ToString(), grvFieldStructure.SelectedRow.Cells[1].Text, grvFieldStructure.SelectedRow.Cells[3].Text, "Update", ViewState["KeyValue"].ToString(), "R", HReason.Value, HRemarks.Value));
                        }
                        else
                        {
                        }
                    }
                    else
                    {
                        ShowMsg(objOut.update(Session["FinID"].ToString(), grvFieldStructure.SelectedRow.Cells[1].Text, ddlRecordType.SelectedValue.ToString(), ddlFieldName.SelectedValue.Trim(), txtFieldPlace.Text.Trim(), ddlFieldType.SelectedValue.ToString(), txtFieldLength.Text.Trim(), string.Empty, txtFieldStartPos.Text.Trim(), txtFieldFormat.Text.Trim(), string.Empty, ddlFldManip.SelectedValue.ToString(), ddlExtDateFormat.SelectedItem.Text, string.Empty, txtPadding.Text, "Delete", ViewState["KeyValue"].ToString(), "R", ddlReason.SelectedValue, txtRemarks.Text));
                    }
                    ClearAll();
                    objOut.BindGrid(grvFieldStructure, HttpContext.Current.Session["FinID"].ToString(), ddlOutFileType.SelectedItem.Value);
                    grvFieldStructure.Visible = true;
                }
            }
            else if (HttpContext.Current.Session["MODE"].ToString() == "D")
            {
                ShowMsg(objOut.DeleteFileDetail(Session["FinID"].ToString(), grvFieldStructure.SelectedRow.Cells[1].Text, grvFieldStructure.SelectedRow.Cells[3].Text, "Delete", ViewState["KeyValue"].ToString(), ApproveRejectStatus, HReason.Value, HRemarks.Value));
                lblOutfiledetailVal.Text = "Outfile Type Details Deleted Successfully";
                lblOutfiledetailVal.ForeColor = System.Drawing.Color.Red;
                objOut.BindGrid(grvFieldStructure, HttpContext.Current.Session["FinID"].ToString(), ddlOutFileType.SelectedItem.Value);
                ClearAll();
                lockTextBoxes();
                cancelFileStructure();
                rblTableMap.Visible = false;
                cblFieldMap.Visible = false;
            }
            else if (HttpContext.Current.Session["MODE"].ToString() == "M")
           
                {
                    ShowMsg(objOut.DeleteFileDetail(Session["FinID"].ToString(), grvFieldStructure.SelectedRow.Cells[1].Text, grvFieldStructure.SelectedRow.Cells[3].Text, "Delete", ViewState["KeyValue"].ToString(), "P", HReason.Value, HRemarks.Value));
                    lblOutfiledetailVal.Text = "OutfileDetail Deleted Successfully and waiting for Authorization...!";
                    lblOutfiledetailVal.ForeColor = System.Drawing.Color.Green;
                }

            objOut.BindGrid(grvFieldStructure, HttpContext.Current.Session["FinID"].ToString(), ddlOutFileType.SelectedItem.Value);
            //grvFieldStructure.Visible = true;
            ClearAll();
            cancelFileStructure();
            ddlRecordType.ClearSelection();
            ddlFieldType.ClearSelection();
            grvFieldStructure.SelectedIndex = -1;
            rblTableMap.Visible = false;
            cblFieldMap.Visible = false;
            btnNew.Visible = true;
            btnCancel.Visible = true;
            btnDelete.Visible = false;
            btnSave.Visible = false;
            btnEdit.Visible = false;
                
                
        }
        protected void ddlOutFileType_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlRecordType.ClearSelection();
            grvFieldStructure.DataSource = null;
            grvFieldStructure.DataBind();
            objOut.BindGrid(grvFieldStructure, HttpContext.Current.Session["FinID"].ToString(),ddlOutFileType.SelectedItem.Value);
            DataTable ds = objOut.BindField(Session["FinID"].ToString(), ddlOutFileType.SelectedValue.ToString());
            //string Record_Type = objOut.BindField(Session["FinID"].ToString(), ddlOutFileType.SelectedValue.ToString());
            if (ds.Rows.Count > 0)
            {
                ddlRecordType.Items.FindByValue(ds.Rows[0][0].ToString()).Selected = true;
                DataTable dt = objOut.BindTable(rblTableMap, Session["FinID"].ToString(), ddlOutFileType.SelectedValue.ToString());
                rblTableMap.Items.FindByText(dt.Rows[0][0].ToString()).Selected = true;
                objOut.BindTblField(cblFieldMap, rblTableMap.SelectedItem.Text, "");
                objOut.BindTblFieldforDropdown(ddlFieldName, rblTableMap.SelectedItem.Text, "");              
                divTables.Visible = true;
                grvFieldStructure.Visible = true;
              //  ddlFieldName.ReadOnly = false;
                txtFieldPlace.ReadOnly = false;
                rblTableMap.Visible = true;
                cblFieldMap.Visible = true;
            }
            else
            {
                ddlRecordType.ClearSelection();
                rblTableMap.Visible = false;
                cblFieldMap.Visible = false;
                rblTableMap.ClearSelection();
            }
        }
        protected void ddlDeviceType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        protected void ddlFileType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }       
        protected void ddlExtDateFormat_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        protected void ddlFieldMap_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        protected void grvFieldStructure_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblOutfiledetailVal.Text = "";
            string getFinID = "";
            getFinID = Session["FinID"].ToString();
            objOut.AuditTrail("Config_OutfileFieldConfiguration.aspx", "Cancel Button lockTextBoxes() Function Start");
            lockTextBoxes();
            if (HttpContext.Current.Session["MODE"].ToString() == "C")
            {
                btnNew.Visible = false;
                btnEdit.Visible = false;
                btnSave.Visible = true;
                btnInsert.Visible = false;
                btnSave.Text = "Authorize";
                btnCancel.Visible = false;
                btnDelete.Visible = true;
                btnDelete.Text = "De-Authorize";
                lblReason.Visible = false;
                ddlReason.Visible = false;
                lblRemarks.Visible = false;
                txtRemarks.Visible = false;
            }
            else
            {
                btnNew.Visible = false;
                btnEdit.Visible = true;
                btnSave.Visible = false;
                btnInsert.Visible = false;
                btnDelete.Enabled = true;
                btnDelete.Visible = true;
                lblFinID.Visible = true;
                txtFinID.Visible = true;
                lblReason.Visible = false;
                ddlReason.Visible = false;
                lblRemarks.Visible = false;
                txtRemarks.Visible = false;
                txtFinID.Visible = false;
                lblFinID.Visible = false;
            }
            divTables.Visible = true;
            rblTableMap.Visible = true;
            cblFieldMap.Visible = true;
            objFile.BindRecdDesc(ddlRecordType);
            objOut.BindOutFileType(ddlOutFileType, Session["FinID"].ToString());           
            //objOut.Table(rblTableMap, Session["FinID"].ToString());  
            ddlOutFileType.Items.FindByValue(grvFieldStructure.SelectedRow.Cells[1].Text).Selected = true;
            ddlRecordType.Items.FindByValue(grvFieldStructure.SelectedRow.Cells[2].Text).Selected = true;
            DataTable dt = objOut.BindTable(rblTableMap, Session["FinID"].ToString(), ddlOutFileType.SelectedValue.ToString());
            rblTableMap.Items.FindByText(dt.Rows[0][0].ToString()).Selected = true;
            objOut.BindTblFieldforDropdown(ddlFieldName, rblTableMap.SelectedItem.Text, "");   
            ddlFieldName.Items.FindByValue(grvFieldStructure.SelectedRow.Cells[3].Text).Selected=true;
            txtFieldPlace.Text = grvFieldStructure.SelectedRow.Cells[4].Text;
            ddlFieldType.SelectedItem.Text = grvFieldStructure.SelectedRow.Cells[5].Text;
            ddlExtDateFormat.SelectedItem.Text = grvFieldStructure.SelectedRow.Cells[11].Text;
          
            if (ddlFieldType.SelectedValue == "DATE")
                ddlExtDateFormat.Enabled = true;
            else
                ddlExtDateFormat.Enabled = false;
            txtFieldLength.Text = grvFieldStructure.SelectedRow.Cells[6].Text;
            //rblTableMap.Items.Clear();
            //rblTableMap.Items.FindByText(grvFieldStructure.SelectedRow.Cells[7].Text).Selected = true;
            //objOut.BindTblField(cblFieldMap, rblTableMap.SelectedItem.Text, "");
            txtFieldStartPos.Text = grvFieldStructure.SelectedRow.Cells[8].Text;
           // cblFieldMap.Items.FindByText(grvFieldStructure.SelectedRow.Cells[3].Text).Selected = true;
           // objAct.BindFieldType(ddlFieldType,"");
           //ddlFldManip.Items.FindByValue(grvFieldStructure.SelectedRow.Cells[9].Text).Selected = true;
           ddlFldManip.SelectedItem.Text = grvFieldStructure.SelectedRow.Cells[9].Text;
            txtFieldFormat.Text = grvFieldStructure.SelectedRow.Cells[10].Text.Replace("&nbsp;"," ");
            
            txtPadding.Text = grvFieldStructure.SelectedRow.Cells[12].Text;
            ViewState["KeyValue"] = grvFieldStructure.Rows[grvFieldStructure.SelectedIndex].Cells[13].Text.Replace("&nbsp;", "");
            ViewState["DelFlag"] = grvFieldStructure.Rows[grvFieldStructure.SelectedIndex].Cells[20].Text.Replace("&nbsp;", "");
            ViewState["Status"] = grvFieldStructure.Rows[grvFieldStructure.SelectedIndex].Cells[14].Text.Replace("&nbsp;", "");
        }
        protected void grvFieldStructure_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            //e.Row.Cells[4].Style.Add("display", "none");
            if (e.Row.RowType == DataControlRowType.Header)
            {

                if (Session["MODE"].ToString() == "M")
                {
                    //e.Row.Cells[15].Style.Add("display", "none");
                    //e.Row.Cells[16].Style.Add("display", "none");
                    //e.Row.Cells[17].Style.Add("display", "none");
                    //e.Row.Cells[18].Style.Add("display", "none");
                }
                else if (Session["MODE"].ToString() == "C")
                {
                    //e.Row.Cells[17].Style.Add("display", "none");
                    //e.Row.Cells[18].Style.Add("display", "none");
                }
                else if (Session["MODE"].ToString() == "D")
                {
                    //e.Row.Cells[14].Style.Add("display", "none");
                    //e.Row.Cells[15].Style.Add("display", "none");
                    //e.Row.Cells[16].Style.Add("display", "none");
                    //e.Row.Cells[17].Style.Add("display", "none");
                    //e.Row.Cells[18].Style.Add("display", "none");
                    //e.Row.Cells[19].Style.Add("display", "none");
                    //e.Row.Cells[20].Style.Add("display", "none");
                }
            }
        }
        private void cancelFileStructure()
        {
            ddlRecordType.ClearSelection();
            ddlOutFileType.ClearSelection();
            ddlFieldName.ClearSelection();
            txtFieldPlace.Text = string.Empty;
            txtFieldFormat.Text = string.Empty;
            txtFieldStartPos.Text = string.Empty;
            txtFieldLength.Text = string.Empty;
            ddlFieldType.ClearSelection();
            ddlExtDateFormat.ClearSelection();
            //txtDefaultValues.Text = string.Empty;
            //ddlDecimalValue.ClearSelection();
            ddlFldManip.ClearSelection();
            txtPadding.Text = string.Empty;
            rblTableMap.ClearSelection();
            cblFieldMap.ClearSelection();
            btnNew.Visible = true;
            btnEdit.Visible = false;
            btnSave.Visible = false;
            btnInsert.Visible = false;
            btnDelete.Visible = false;
            txtFinID.Enabled = false;
            ddlOutFileType.Enabled = false;
            ddlRecordType.Enabled = false;
            ddlFieldName.Enabled = false;
            txtFieldPlace.Enabled = false;
            txtFieldFormat.Enabled = false;
            txtFieldStartPos.Enabled = false;
            txtFieldLength.Enabled = false;
            ddlFieldType.Enabled = false;
            ddlExtDateFormat.Enabled = false;
            ddlFldManip.Enabled = false;
            txtPadding.Enabled = false;
            rblTableMap.Enabled = false;
            cblFieldMap.Enabled = false;
            lblReason.Visible = false;
            ddlReason.Visible = false;
            lblRemarks.Visible = false;
            txtRemarks.Visible = false;
            txtFinID.Visible = false;
            lblFinID.Visible = false;
        }
        protected void btnSwap_Click(object sender, EventArgs e)
        {

        }
        private void ShowMsg(string Msg)
        {
            lblOutfiledetailVal.Visible = true;
            if (Msg.Contains("^")) { lblOutfiledetailVal.ForeColor = System.Drawing.Color.Red; }
            else { lblOutfiledetailVal.ForeColor = System.Drawing.Color.Green; }
            if (Session["Mode"].ToString() == "M")
            {
                lblOutfiledetailVal.Text = Msg.ToString().Replace("^", "");
            }
            else if (Session["Mode"].ToString() == "C")
            {
                if (ddlReason.SelectedValue == "0")
                { lblOutfiledetailVal.Text = Msg.ToString().Replace("^", ""); }
                else
                { lblOutfiledetailVal.Text = Msg.ToString().Replace("^", ""); }
            }
            else
            { lblOutfiledetailVal.Text = Msg.ToString().Replace("^", ""); }
        }
        void lockTextBoxes()
        {
            ddlOutFileType.Enabled = false;
            ddlRecordType.Enabled = false;
            ddlFieldName.Enabled = false;
            txtFieldPlace.Enabled = false;
            txtFieldFormat.Enabled = false;
            txtFieldStartPos.Enabled = false;
            txtFieldLength.Enabled = false;
            ddlFieldType.Enabled = false;
            ddlExtDateFormat.Enabled = false;
            ddlFldManip.Enabled = false;
            txtPadding.Enabled = false;
            rblTableMap.Enabled = false;
            cblFieldMap.Enabled = false;
            lblReason.Visible = false;
            ddlReason.Visible = false;
            lblRemarks.Visible = false;
            txtRemarks.Visible = false;
        }
        void unlockTextBoxes()
        {
            //txtGroupID.ReadOnly = false;
            ddlOutFileType.Enabled = true;
            ddlRecordType.Enabled = true;
            ddlFieldName.Enabled = true;
            txtFieldPlace.Enabled = true;
            txtFieldFormat.Enabled = true;
            txtFieldStartPos.Enabled = true;
            txtFieldLength.Enabled = true;
            ddlFieldType.Enabled = true;
            ddlExtDateFormat.Enabled = true;
            ddlFldManip.Enabled = true;
            txtPadding.Enabled = true;
            rblTableMap.Enabled = true;
            cblFieldMap.Enabled = true;
            lblReason.Visible = false;
            ddlReason.Visible = false;
            lblRemarks.Visible = false;
            txtRemarks.Visible = false;
        }
        public void ClearAll()
        {
            lockTextBoxes();
            objOut.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());
            if (HttpContext.Current.Session["MODE"].ToString() == "C")
            {
                txtFinID.Text = string.Empty;
                ddlOutFileType.SelectedIndex = -1;
                ddlRecordType.SelectedIndex = -1;
                ddlFieldName.SelectedIndex = -1;
                txtFieldPlace.Text = string.Empty;
                txtFieldFormat.Text = string.Empty;
                txtFieldStartPos.Text = string.Empty;
                txtFieldLength.Text = string.Empty;
                ddlFieldType.SelectedIndex = -1;
                ddlExtDateFormat.SelectedIndex = -1;
                ddlFldManip.SelectedIndex = -1;
                txtPadding.Text = string.Empty;
                rblTableMap.ClearSelection();
                cblFieldMap.ClearSelection();
                lblFinID.Visible = false;
                txtFinID.Visible = false;
                btnNew.Visible = false;
                btnEdit.Visible = false;
                btnSave.Visible = true;
                btnDelete.Visible = false;
                btnSave.Text = "Authorize";
                btnSave.Enabled = false;
                btnDelete.Visible = true;
                ddlExtDateFormat.SelectedIndex = -1;
                ddlFieldType.SelectedIndex = -1;
                ddlRecordType.SelectedIndex = -1;
                btnDelete.Text = "De-Authorize";
                btnCancel.Enabled = false;
                btnCancel.Visible = false;
                grvFieldStructure.Enabled = true;
                grvFieldStructure.SelectedIndex = -1;
            }
            else
            {
                ddlFieldType.Enabled = false;
                txtFieldPlace.Enabled = false;
                ddlFieldName.Enabled = false;
                txtFieldLength.Enabled = false;
                txtFieldFormat.Enabled = false;
                ddlFldManip.Enabled = false;
                ddlOutFileType.Enabled = false;

                ddlOutFileType.Focus();
                txtFinID.Text = string.Empty;
                ddlOutFileType.SelectedIndex = -1;
                ddlRecordType.SelectedIndex = -1;
                ddlFieldName.SelectedIndex = -1;
                txtFieldPlace.Text = string.Empty;
                txtFieldFormat.Text = string.Empty;
                txtFieldStartPos.Text = string.Empty;
                txtFieldLength.Text = string.Empty;
                ddlFieldType.SelectedIndex = -1;
                ddlExtDateFormat.SelectedIndex = -1;
                ddlFldManip.SelectedIndex = -1;
                txtPadding.Text = string.Empty;
                rblTableMap.ClearSelection();
                cblFieldMap.ClearSelection();
                lblFinID.Visible = false;
                txtFinID.Visible = false;
                btnNew.Visible = true;
                btnEdit.Visible = false;
                btnSave.Visible = false;
                btnDelete.Visible = false;
                grvFieldStructure.Enabled = true;
                grvFieldStructure.SelectedIndex = -1;
            }
            btnNew.Visible = true;
            btnEdit.Visible = false;
            btnSave.Visible = false;
            btnDelete.Visible = false;
            ddlOutFileType.SelectedIndex = -1;
            ddlRecordType.SelectedIndex = -1;
            ddlFieldName.SelectedIndex = -1;
            txtFieldPlace.Text = string.Empty;
            txtFieldFormat.Text = string.Empty;
            txtFieldStartPos.Text = string.Empty;
            txtFieldLength.Text = string.Empty;
            ddlFieldType.SelectedIndex = -1;
            ddlExtDateFormat.SelectedIndex = -1;
            ddlFldManip.SelectedIndex = -1;
            txtPadding.Text = string.Empty;
            rblTableMap.ClearSelection();
            cblFieldMap.ClearSelection();
            grvFieldStructure.Enabled = true;
        }
        protected void btnNew_Click(object sender, EventArgs e)
        {
            //objOut.AuditTrail("Config_GroupConfiguration.aspx", "New Button ClearAll Function Start");
            ClearAll();
            //objOut.AuditTrail("Config_GroupConfiguration.aspx", "New Button ClearAll Function End");
            objOut.Write("Call the Function clearAll(),", Session["LogFileName"].ToString());
           // objOut.AuditTrail("Config_GroupConfiguration.aspx", "New Button unlockTextBoxes() Function Start");
            unlockTextBoxes();
           // objOut.AuditTrail("Config_GroupConfiguration.aspx", "New Button unlockTextBoxes() Function End");
            objOut.Write("Call the Function unlockTextBoxes(),", Session["LogFileName"].ToString());
            ddlOutFileType.Focus();
            lblReason.Visible = false;
            ddlReason.Visible = false;
            lblRemarks.Visible = false;
            txtRemarks.Visible = false;
            grvFieldStructure.Enabled = false;
            btnNew.Visible = false;
            btnEdit.Visible = false;
            btnSave.Visible = false;
            btnInsert.Visible = true;
            btnInsert.Text = "Save";
            btnDelete.Visible = false;
            ViewState["Save_FlagFin"] = 1;
        }
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            objOut.AuditTrail("Config_GroupConfiguration.aspx", "Edit Button unlockTextBoxes() Function Start");
            unlockTextBoxes();
            objOut.AuditTrail("Config_GroupConfiguration.aspx", "Edit Button unlockTextBoxes() Function End");
            objOut.Write("Call the Function unlockTextBoxes(),", Session["LogFileName"].ToString());
            grvFieldStructure.Enabled = false;
            btnNew.Visible = false;
            btnDelete.Visible = false;
            btnEdit.Visible = false;
            btnSave.Visible = true;
            btnInsert.Visible = false;
            btnSave.Text = "Update";
            ddlOutFileType.Enabled = true;
            ddlRecordType.Enabled = true;
            ddlExtDateFormat.Enabled = true;
            ddlFieldType.Enabled = true;
            btnSave.Enabled = true;
            ddlFieldName.Enabled = true;
            txtFieldPlace.Enabled = true;
            txtFieldFormat.Enabled = true;
            txtFieldStartPos.Enabled = true;
            txtFieldLength.Enabled = true;
            txtPadding.Enabled = true;

            ViewState["Save_FlagFin"] = 2;
            objOut.Write("Call the ViewState Function for saveflag in Edit Button,", Session["LogFileName"].ToString());
        }
    }
}