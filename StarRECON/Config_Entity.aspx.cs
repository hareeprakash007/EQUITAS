using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using Recon_Configuration;
namespace StarRecon
{
    public partial class Config_Entity : System.Web.UI.Page
    {
        BL_Config_Entity obj = new BL_Config_Entity();
        BL_Config_Financial ObjFin = new BL_Config_Financial();
        string Msg = string.Empty;
        string AppRejStatus = "";
        Boolean gridStatus = false;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            if (!IsPostBack)
            {
                ObjFin.BindReasonCode(ddlReason, HttpContext.Current.Session["FinId"].ToString(), String.Empty);
                txtEntityName.Style.Add("text-transform", "uppercase");
                hfFinId.Value = Session["FinId"].ToString();
                //HPFinId.Value = Session["PFinId"].ToString();
                obj.FinIdPopulation(ddlFinancialId);                
                trreason.Visible = false;
                trremarks.Visible = false;
                ClearFields();
                ddlFinancialId.SelectedValue = "0";
                BindGrid();
                btnCncl.Visible = false;
                trreason.Visible = false;
                trremarks.Visible = false;
                if (Session["MODE"].ToString() == "M")
                {
                    btnsv.Visible = false;
                    btnCncl.Visible = false;
                }
                if (Session["MODE"].ToString() == "C")
                {
                    trreason.Visible = true;
                    trremarks.Visible = true;
                    btnShowPopUp.Visible = false;
                    btnsv.Visible = true;
                    btnsv.Text = "Authorize";
                    btnCncl.Visible = true;
                    btnCncl.Text = "De-Authorize";
                    btnClear.Visible = false;
                    txtEntityDesc.Enabled = false;
                    txtEntityName.Enabled = false;
                    ddlFinancialId.Enabled = false;
                    rbtnIsPrimary.Enabled = false;
                    rbtntranscationviewer.Enabled = false;
                    rbtnOurEntity.Enabled = false;
                    chkTblDuplicate.Enabled = false;
                    chkTblException.Enabled = false;
                    chkTblPending.Enabled = false;
                    chkTblReconcile.Enabled = false;
                    chkTblReversal.Enabled = false;
                    chkTblUpload.Enabled = false;
                    chkTblClearing.Enabled = false;
                    chkTblDispute.Enabled = false;
                    chkTblHistory.Enabled = false;
                }
                if (Session["MODE"].ToString() == "D")
                {
                    btnsv.Visible = false;
                    btnCncl.Visible = false;
                }
                obj.AuditTrail(Session["FinID"].ToString(), Session["UserName"].ToString(), Session["UserGroup"].ToString(), "Entity Configurtion", "Loaded");
            }
        }
        private void BindGrid()
        {
            DataTable dt = obj.BindGridView(Session["FinID"].ToString());
            if (dt.Rows.Count != 0)
            {
                gridStatus = true;
                gvEntityConfig.DataSource = dt;
                Session["Dt"] = dt;
                gvEntityConfig.DataBind();
            }
            else
            {
                gridStatus = false;
                Session["Dt"] = dt;
                gvEntityConfig.DataSource = (DataTable)dt;
                gvEntityConfig.DataBind();
            }

        }
        protected void btnShowPopUp_Click(object sender, EventArgs e)
        {
            gvSourceDetails.DataSource = obj.BindInputSource(hfEntityId.Value.Trim());
            gvSourceDetails.DataBind();
            ModalPopUpExtender.Show();
            obj.AuditTrail(Session["FinID"].ToString(), Session["UserName"].ToString(), Session["UserGroup"].ToString(), "Entity Configurtion", "Module Pop-Up");
        }
        protected void btnCancel1_Click(object sender, EventArgs e)
        {
            
            Response.Redirect("Recon.aspx");

        }
        protected void btnCncl_Click(object sender, EventArgs e)
        {
            btnCancel.Text = "De-Authorize";
            if (ddlReason.SelectedValue == "0" && txtRemarks.Text == "")
            {
                trreason.Visible = true;
                trremarks.Visible = true;
                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Reason & Remarks');", true);
                return;
            }
            else
            {
                AppRejStatus = "R";
                Msg = obj.ManipulateByChecker(ddlFinancialId.SelectedValue, hfEntityId.Value.Trim(), txtEntityName.Text.Trim().ToUpper(), txtEntityDesc.Text.Trim(), rbtnOurEntity.SelectedValue.Trim(), (chkTblUpload.Checked ? hflblchkTblUpload.Value.Trim().ToUpper() : ""), (chkTblPending.Checked ? hflblchkTblPending.Value.Trim().ToUpper() : ""), (chkTblReconcile.Checked ? hflblchkTblReconcile.Value.Trim().ToUpper() : ""), (chkTblException.Checked ? hflblchkTblException.Value.Trim().ToUpper() : ""), (chkTblReversal.Checked ? hflblchkTblReversal.Value.Trim().ToUpper() : ""), (chkTblDuplicate.Checked ? hflblchkTblDuplicate.Value.Trim().ToUpper() : ""), (chkTblHistory.Checked ? hflblchkTblHistory.Value.Trim().ToUpper() : ""), (chkTblClearing.Checked ? hflblchkTblClearing.Value.Trim().ToUpper() : ""), (chkTblDispute.Checked ? hflblchkTblDispute.Value.Trim().ToUpper() : ""), "", rbtnIsPrimary.SelectedValue, "Update", AppRejStatus, ddlReason.SelectedValue, txtRemarks.Text, HDeleteFlag.Value, rbtntranscationviewer.SelectedValue);
                BindGrid();
                if (Msg.Contains("^")) { lblEntityVal.ForeColor = System.Drawing.Color.Red; }
                else { lblEntityVal.ForeColor = System.Drawing.Color.Red; }
                lblEntityVal.Text = Msg.Replace("^", "");
                obj.AuditTrail(Session["FinID"].ToString(), Session["UserName"].ToString(), Session["UserGroup"].ToString(), "Entity Configurtion", "Declained");
            }
        }
        protected void btnsv_Click(object sender, EventArgs e)
        {

            if (ddlFinancialId.SelectedIndex == 0)
            {
                lblEntityVal.Text = "Please Select Financial...!";
                lblEntityVal.ForeColor = System.Drawing.Color.Red;
                return;
            }

            if (Session["MODE"].ToString() == "C")
            {
                if (hfEntityId.Value != "")
                {
                    string SourceId = "";
                    AppRejStatus = "A";
                    Session["Source_id"] = SourceId;
                    Msg = obj.ManipulateByChecker(ddlFinancialId.SelectedValue, hfEntityId.Value.Trim(), txtEntityName.Text.Trim().ToUpper(), txtEntityDesc.Text.Trim(), rbtnOurEntity.SelectedValue.Trim(), (chkTblUpload.Checked ? hflblchkTblUpload.Value.Trim().ToUpper() : ""), (chkTblPending.Checked ? hflblchkTblPending.Value.Trim().ToUpper() : ""), (chkTblReconcile.Checked ? hflblchkTblReconcile.Value.Trim().ToUpper() : ""), (chkTblException.Checked ? hflblchkTblException.Value.Trim().ToUpper() : ""), (chkTblReversal.Checked ? hflblchkTblReversal.Value.Trim().ToUpper() : ""), (chkTblDuplicate.Checked ? hflblchkTblDuplicate.Value.Trim().ToUpper() : ""), (chkTblHistory.Checked ? hflblchkTblHistory.Value.Trim().ToUpper() : ""), (chkTblClearing.Checked ? hflblchkTblClearing.Value.Trim().ToUpper() : ""), (chkTblDispute.Checked ? hflblchkTblDispute.Value.Trim().ToUpper() : ""), SourceId, rbtnIsPrimary.SelectedValue, "Update", AppRejStatus, "", "", HDeleteFlag.Value, rbtntranscationviewer.SelectedValue);
                    ClearFields();
                    BindGrid();
                    if (Msg.Contains("^")) { lblEntityVal.ForeColor = System.Drawing.Color.Red; }
                    else { lblEntityVal.ForeColor = System.Drawing.Color.Green; }
                    lblEntityVal.Text = Msg.Replace("^", "");
                    obj.AuditTrail(Session["FinID"].ToString(), Session["UserName"].ToString(), Session["UserGroup"].ToString(), "Entity Configurtion", "Authorized");
                }

            }
        }
        protected void gvEntityConfig_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            string key = gvEntityConfig.DataKeys[e.RowIndex].Values["ENTITY_ID"].ToString();
            if (Session["MODE"].ToString() == "D")
            {
                Msg = obj.Manipulate(Session["FinId"].ToString(), key.Trim(), string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, "Delete", "", rbtntranscationviewer.SelectedValue);
                Msg = "Entity deleted successfully";
                lblEntityVal.Text = Msg;
            }
            if (Session["MODE"].ToString() == "M")
            {
                AppRejStatus = "P";
                Msg = obj.ManipulateByMaker(Session["FinId"].ToString(), key.Trim(), txtEntityName.Text.Trim().ToUpper(), txtEntityDesc.Text.Trim(), rbtnOurEntity.SelectedValue.Trim(), (chkTblUpload.Checked ? hflblchkTblUpload.Value.Trim().ToUpper() : ""), (chkTblPending.Checked ? hflblchkTblPending.Value.Trim().ToUpper() : ""), (chkTblReconcile.Checked ? hflblchkTblReconcile.Value.Trim().ToUpper() : ""), (chkTblException.Checked ? hflblchkTblException.Value.Trim().ToUpper() : ""), (chkTblReversal.Checked ? hflblchkTblReversal.Value.Trim().ToUpper() : ""), (chkTblDuplicate.Checked ? hflblchkTblDuplicate.Value.Trim().ToUpper() : ""), (chkTblHistory.Checked ? hflblchkTblHistory.Value.Trim().ToUpper() : ""), (chkTblClearing.Checked ? hflblchkTblClearing.Value.Trim().ToUpper() : ""), (chkTblDispute.Checked ? hflblchkTblDispute.Value.Trim().ToUpper() : ""), "", rbtnIsPrimary.SelectedValue, "Delete", AppRejStatus, "", "", rbtntranscationviewer.SelectedValue);
                lblEntityVal.Text = Msg;
            }
            obj.AuditTrail(Session["FinID"].ToString(), Session["UserName"].ToString(), Session["UserGroup"].ToString(), "Entity Configurtion", "Row Deleted");
            
            BindGrid();
            ClearFields();
            if (Msg.Contains("^")) { lblEntityVal.ForeColor = System.Drawing.Color.Red; }
            else { lblEntityVal.ForeColor = System.Drawing.Color.Green; }
            lblEntityVal.Text = Msg.Replace("^", "");
        }
        private void ShowMsg(string Msg)
        {
            //lblMsg.Visible = true;
            //if (Msg.Contains("^")) { lblMsg.ForeColor = System.Drawing.Color.Red; }
            //else { lblMsg.ForeColor = System.Drawing.Color.Green; }
            //if (Session["Mode"].ToString() == "M")
            //{
            //    lblMsg.Text = Msg.ToString().Replace("^", "");
            //}
            //else if (Session["Mode"].ToString() == "C")
            //{
            //    if (ddlReason.SelectedValue == "0")
            //    { lblMsg.Text = Msg.ToString().Replace("^", ""); }
            //    else
            //    { lblMsg.Text = Msg.ToString().Replace("^", ""); }
            //}
            //else
            //{ lblMsg.Text = Msg.ToString().Replace("^", ""); }
            ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);

        }
        protected void gvEntityConfig_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            //if (((DataTable)Session["Dt"] != null) && gvEntityConfig.Rows.Count > 0)
            if (((DataTable)Session["Dt"] != null) && gridStatus == true ) 
            {

                if (e.Row.RowType == DataControlRowType.Header)
                {
                    if (Session["MODE"].ToString() == "C")
                    {
                        e.Row.Cells[0].Text = "Select";
                        e.Row.Cells[1].Visible = false;
                    }
                    else
                    {
                        e.Row.Cells[0].Text = "Edit";
                        e.Row.Cells[1].Visible = true;
                    }

                }
                if (Session["MODE"].ToString() == "M")
                {
                    //e.Row.Cells[12].Style.Add("display", "none");
                    //e.Row.Cells[14].Style.Add("display", "none");
                    //e.Row.Cells[16].Style.Add("display", "none");
                    //e.Row.Cells[18].Style.Add("display", "none");
                    e.Row.Cells[1].Visible = true;
                }
                else if (Session["MODE"].ToString() == "C")
                {
                    //e.Row.Cells[12].Style.Add("display", "none");
                    e.Row.Cells[1].Visible = false;
                }
                else if (Session["MODE"].ToString() == "D")
                {
                    e.Row.Cells[12].Style.Add("display", "none");
                    e.Row.Cells[13].Style.Add("display", "none");
                    e.Row.Cells[14].Style.Add("display", "none");
                    e.Row.Cells[15].Style.Add("display", "none");
                    e.Row.Cells[16].Style.Add("display", "none");
                    e.Row.Cells[17].Style.Add("display", "none");
                    e.Row.Cells[18].Style.Add("display", "none");
                    e.Row.Cells[19].Style.Add("display", "none");
                    e.Row.Cells[20].Style.Add("display", "none");
                    e.Row.Cells[21].Style.Add("display", "none");
                }


                if (Session["MODE"].ToString() == "C")
                {
                    if (e.Row.RowType == DataControlRowType.DataRow)
                    {
                        BL_Config_ReasonCode ObjReason = new BL_Config_ReasonCode();
                        string Reason_code = e.Row.Cells[18].Text.ToString();
                        if ((Reason_code == "")||(Reason_code== "&nbsp;"))
                        {
                            e.Row.Cells[18].Text = "";
                        }
                        else
                        {
                            string Reason = ObjReason.BindReasonForGridCell(Reason_code);
                            e.Row.Cells[18].Text = Reason;
                        }
                    }
                }

                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    e.Row.Cells[0].Attributes.Add("onclick", "return FillFields('" + e.Row.Cells[2].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[3].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[4].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[5].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[6].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[7].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[8].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[9].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[10].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[11].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[12].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[20].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[21].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[22].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[23].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[24].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[25].Text.Replace("&nbsp;", "") + "');");
                }
                e.Row.Cells[21].Visible = false;
            }
        }
        private void ClearFields()
        {
            ddlFinancialId.SelectedIndex = 0;
            //ddlModuleName.SelectedIndex = 0;
            txtEntityName.Text = string.Empty;
            txtEntityDesc.Text = string.Empty;
            rbtnOurEntity.SelectedValue = "Y";
            lblchkTblUpload.Text = string.Empty;
            lblchkTblPending.Text = string.Empty;
            lblchkTblReconcile.Text = string.Empty;
            lblchkTblException.Text = string.Empty;
            lblchkTblReversal.Text = string.Empty;
            lblchkTblDuplicate.Text = string.Empty;
            hfEntityId.Value = "";
            chkTblUpload.Checked = true;
            chkTblPending.Checked = true;
            chkTblReconcile.Checked = true;
            chkTblException.Checked = true;
            chkTblReversal.Checked = true;
            chkTblReversal.Checked = true;

            if (Session["MODE"].ToString() == "C")
            {
                btnSave.Visible = true;
                btnCancel.Visible = true;
                btnClear.Visible = false;
                btnsv.Text = "Authorize";
                btnCancel.Text = "De-Authorize";
            }
            if (Session["MODE"].ToString() == "M" || Session["MODE"].ToString() == "D")
            {
                btnsv.Visible = false;
                btnCncl.Visible = false;
            }

        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
                GridViewRow grRow;
                string SourceId = string.Empty;
                if (Session["MODE"].ToString() == "D" || Session["MODE"].ToString() == "M")
                {
                    for (int i = 0; i < gvSourceDetails.Rows.Count; i++)
                    {
                        grRow = gvSourceDetails.Rows[i];
                        if (((CheckBox)grRow.FindControl("chkSelect")).Checked == true)
                        {
                            if (SourceId != string.Empty)
                                SourceId = SourceId + "," + grRow.Cells[1].Text.ToString();
                            else
                                SourceId = grRow.Cells[1].Text.ToString();
                        }
                    }
                }
            
                if (Session["MODE"].ToString() == "D")
                {
                    if (hfEntityId.Value == "")
                        Msg = obj.Manipulate(ddlFinancialId.SelectedValue, string.Empty, txtEntityName.Text.Trim().ToUpper(), txtEntityDesc.Text.Trim(), rbtnOurEntity.SelectedValue.Trim(), (chkTblUpload.Checked ? hflblchkTblUpload.Value.Trim().ToUpper() : ""), (chkTblPending.Checked ? hflblchkTblPending.Value.Trim().ToUpper() : ""), (chkTblReconcile.Checked ? hflblchkTblReconcile.Value.Trim().ToUpper() : ""), (chkTblException.Checked ? hflblchkTblException.Value.Trim().ToUpper() : ""), (chkTblReversal.Checked ? hflblchkTblReversal.Value.Trim().ToUpper() : ""), (chkTblDuplicate.Checked ? hflblchkTblDuplicate.Value.Trim().ToUpper() : ""), (chkTblHistory.Checked ? hflblchkTblHistory.Value.Trim().ToUpper() : ""), (chkTblClearing.Checked ? hflblchkTblClearing.Value.Trim().ToUpper() : ""), (chkTblDispute.Checked ? hflblchkTblDispute.Value.Trim().ToUpper() : ""), SourceId, rbtnIsPrimary.SelectedValue, "Insert", "", rbtntranscationviewer.SelectedValue);
                    else
                        Msg = obj.Manipulate(ddlFinancialId.SelectedValue, hfEntityId.Value.Trim().ToUpper(), txtEntityName.Text.Trim().ToUpper(), txtEntityDesc.Text.Trim(), rbtnOurEntity.SelectedValue.Trim(), (chkTblUpload.Checked ? hflblchkTblUpload.Value.Trim().ToUpper() : ""), (chkTblPending.Checked ? hflblchkTblPending.Value.Trim().ToUpper() : ""), (chkTblReconcile.Checked ? hflblchkTblReconcile.Value.Trim().ToUpper() : ""), (chkTblException.Checked ? hflblchkTblException.Value.Trim().ToUpper() : ""), (chkTblReversal.Checked ? hflblchkTblReversal.Value.Trim().ToUpper() : ""), (chkTblDuplicate.Checked ? hflblchkTblDuplicate.Value.Trim().ToUpper() : ""), (chkTblHistory.Checked ? hflblchkTblHistory.Value.Trim().ToUpper() : ""), (chkTblClearing.Checked ? hflblchkTblClearing.Value.Trim().ToUpper() : ""), (chkTblDispute.Checked ? hflblchkTblDispute.Value.Trim().ToUpper() : ""), SourceId, rbtnIsPrimary.SelectedValue, "Update", "", rbtntranscationviewer.SelectedValue);
                }

                if (Session["MODE"].ToString() == "M")
                {
                    if (hfEntityId.Value == "")
                    {
                        AppRejStatus = "P";
                        Msg = obj.ManipulateByMaker(ddlFinancialId.SelectedValue, string.Empty, txtEntityName.Text.Trim().ToUpper(), txtEntityDesc.Text.Trim(), rbtnOurEntity.SelectedValue.Trim(), (chkTblUpload.Checked ? hflblchkTblUpload.Value.Trim().ToUpper() : ""), (chkTblPending.Checked ? hflblchkTblPending.Value.Trim().ToUpper() : ""), (chkTblReconcile.Checked ? hflblchkTblReconcile.Value.Trim().ToUpper() : ""), (chkTblException.Checked ? hflblchkTblException.Value.Trim().ToUpper() : ""), (chkTblReversal.Checked ? hflblchkTblReversal.Value.Trim().ToUpper() : ""), (chkTblDuplicate.Checked ? hflblchkTblDuplicate.Value.Trim().ToUpper() : ""), (chkTblHistory.Checked ? hflblchkTblHistory.Value.Trim().ToUpper() : ""), (chkTblClearing.Checked ? hflblchkTblClearing.Value.Trim().ToUpper() : ""), (chkTblDispute.Checked ? hflblchkTblDispute.Value.Trim().ToUpper() : ""), SourceId, rbtnIsPrimary.SelectedValue, "Insert", AppRejStatus, "", "", rbtntranscationviewer.SelectedValue);
                        obj.AuditTrail(Session["FinID"].ToString(), Session["UserName"].ToString(), Session["UserGroup"].ToString(), "Entity Configurtion", "Yet to Authorize");
                    }
                    else
                    {
                        AppRejStatus = "P";
                        Msg = obj.ManipulateByMaker(ddlFinancialId.SelectedValue, hfEntityId.Value.Trim().ToUpper(), txtEntityName.Text.Trim().ToUpper(), txtEntityDesc.Text.Trim(), rbtnOurEntity.SelectedValue.Trim(), (chkTblUpload.Checked ? hflblchkTblUpload.Value.Trim().ToUpper() : ""), (chkTblPending.Checked ? hflblchkTblPending.Value.Trim().ToUpper() : ""), (chkTblReconcile.Checked ? hflblchkTblReconcile.Value.Trim().ToUpper() : ""), (chkTblException.Checked ? hflblchkTblException.Value.Trim().ToUpper() : ""), (chkTblReversal.Checked ? hflblchkTblReversal.Value.Trim().ToUpper() : ""), (chkTblDuplicate.Checked ? hflblchkTblDuplicate.Value.Trim().ToUpper() : ""), (chkTblHistory.Checked ? hflblchkTblHistory.Value.Trim().ToUpper() : ""), (chkTblClearing.Checked ? hflblchkTblClearing.Value.Trim().ToUpper() : ""), (chkTblDispute.Checked ? hflblchkTblDispute.Value.Trim().ToUpper() : ""), SourceId, rbtnIsPrimary.SelectedValue, "Update", AppRejStatus, "", "", rbtntranscationviewer.SelectedValue);
                        obj.AuditTrail(Session["FinID"].ToString(), Session["UserName"].ToString(), Session["UserGroup"].ToString(), "Entity Configurtion", "Yet to Authorize");
                    }
                }
                //if (Msg != string.Empty)
                //    ShowMsg(Msg);
                ClearFields();
                BindGrid();
                if (Msg.Contains("^")) { lblEntityVal.ForeColor = System.Drawing.Color.Red; }
                else { lblEntityVal.ForeColor = System.Drawing.Color.Green; }
                lblEntityVal.Text = Msg.Replace("^", "");
            
        }
        protected void gvSourceDetails_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            //trDisEnb.Style.Add("Display", "Inline");
            if (e.Row.RowType == DataControlRowType.Header)
            {
                e.Row.Cells[4].Style.Add("display", "none");
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[4].Style.Add("display", "none");
                if (Convert.ToInt16(e.Row.Cells[4].Text) > 0)
                {
                    CheckBox cbx = (CheckBox)e.Row.Cells[4].FindControl("chkSelect");
                    cbx.Checked = true;
                }
            }
        }

        //protected void txtEntityName_TextChanged(object sender, EventArgs e)
        //{
        //    //string a = hflblchkTblHistory.Value;
        //    //int st = Convert.ToInt32(a.Length);
        //    //if (st >= 30)
        //    //{
        //    //    ClearFields();
        //    //    lblEntityVal.ForeColor = System.Drawing.Color.Red;
        //    //    lblEntityVal.Text = "Table length not more than 30 ";
        //    //}
        //    //else
        //    //{
        //    //    lblEntityVal.Text = "";
        //    //}
        //}
    }
}