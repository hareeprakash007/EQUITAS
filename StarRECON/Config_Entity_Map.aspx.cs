using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;
using System.Data.SqlClient;
using System.Data.OracleClient;
using System.Linq;
using System.Data;
using System.Drawing;
namespace StarRecon
{
    public partial class Config_Entity_Map : System.Web.UI.Page
    {
        BL_Config_Entity_Map objEntityMap = new BL_Config_Entity_Map();
        private string Screen_Name = "Entity Mapping Configuration";
        string Msg = string.Empty;
        String ApproveRejectStatus = String.Empty;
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
                    if (HttpContext.Current.Session["MODE"].ToString() == "C")
                    {
                        ID1.Style.Add("Display", "None");
                        ID2.Style.Add("Display", "None");
                        btnSave.Text = "Authorize";
                        btnSave.Visible = true;
                        btnCancel.Visible = true;
                        btnCancel.Text = "Reject";
                        lblReason.Visible = false;
                        lblRemarks.Visible = false;
                        ddlReason.Visible = false;
                        txtRemarks.Visible = false;
                        lblFromEntity.Visible = true;
                        lbrFromEntity.Visible = true;
                        lblToEntity.Visible = true;
                        lbrToEntity.Visible = true;
                        lblMapDesc.Visible = true;
                        lbrMapDesc.Visible = true;
                        ViewState["MapID"] = "";
                        btnDelete.Visible = false;
                        objEntityMap.BindReasonCode(ddlReason, Session["FinId"].ToString(), Screen_Name);
                    }
                    else
                    {
                        ViewState["MapID"] = "";
                        rblToEntity.Enabled = false;
                        //ddlstatus.Enabled = false;
                        ddlOtherFinNames.Enabled = false;
                        btnDelete.Visible = false;
                        objEntityMap.BindSameOtherFinancial(ddlSameDiffFinancial, Screen_Name);
                        ddlFinNames.Enabled = false;
                        lblReason.Visible = false;
                        lblRemarks.Visible = false;
                        ddlReason.Visible = false;
                        txtRemarks.Visible = false;
                        ID3.Style.Add("Display", "None");
                        ID4.Style.Add("Display", "None");
                        ID5.Style.Add("Display", "None");

                        // objEntityMap.BindStatusField(ddlstatus, Screen_Name);
                    }
                    objEntityMap.gridMappingEntityPopulate(grvEntityMap, Session["FinID"].ToString(), string.Empty);
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objEntityMap.Write("EntityMappingConfig:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (Session["MODE"].ToString() == "D")
            {
                ddlFinNames.Enabled = false;
                grvEntityMap.Enabled = true;
                btnSave.Visible = true;
                btnDelete.Visible = false;
                lblReason.Visible = false;
                lblRemarks.Visible = false;
                ddlReason.Visible = false;
                txtRemarks.Visible = false;
                Msg = objEntityMap.ManipulateMappingEntityConfig(ddlFinNames.SelectedValue, rblfromEntity.SelectedValue, rblfromEntity.SelectedItem.Text, rblToEntity.SelectedValue, rblToEntity.SelectedItem.Text, string.Empty, ViewState["MapID"].ToString(), ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text);
                if (ApproveRejectStatus == "D")
                {
                    lblEntitymapVal.Text = "Entity Map Details Deleted Successfully";
                }
                //ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + Msg + "');", true);
                objEntityMap.gridMappingEntityPopulate(grvEntityMap, ddlFinNames.SelectedValue, string.Empty);
                objEntityMap.AuditTrail(Session["FinID"].ToString(), Session["UserName"].ToString(), Session["UserGroup"].ToString(), "Entity Mapping Configuration", "Deleted");
            }
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {

            lblReason.Visible = false;
            lblRemarks.Visible = false;
            ddlReason.Visible = false;
            txtRemarks.Visible = false;
            if (Session["MODE"].ToString() == "C")
            {
               
                    ID1.Style.Add("Display", "None");
                    ID2.Style.Add("Display", "None");
                    lbrFromEntity.Visible = true;
                    lblFromEntity.Visible = true;
                    lblToEntity.Visible = true;
                    lbrToEntity.Visible = true;
                    lblMapDesc.Visible = true;
                    lbrMapDesc.Visible = true;
                    ApproveRejectStatus = "A";
                    Session["Delete_Flag"] = HDeleteFlag.Value;
                    Msg = objEntityMap.ManipulateMappingEntityConfig(string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, "Update", HMapId.Value, ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text);
                    if (ApproveRejectStatus == "A")
                    {
                        lblEntitymapVal.Text = "Entity Map Details Approved Successfully";
                        objEntityMap.AuditTrail(Session["FinID"].ToString(), Session["UserName"].ToString(), Session["UserGroup"].ToString(), "Entity Mapping Configuration", "Authorized");
                    }

                    lbrFromEntity.Text = string.Empty;
                    lbrToEntity.Text = string.Empty;
                    lbrMapDesc.Text = string.Empty;
                objEntityMap.gridMappingEntityPopulate(grvEntityMap, ddlFinNames.SelectedValue, String.Empty);
            }
            else
            {
                if (Session["MODE"].ToString() == "M")
                {
                     if (!objEntityMap.CheckEntityMap(ddlFinNames.SelectedValue, ddlSameDiffFinancial.SelectedValue,rblfromEntity.SelectedValue,rblToEntity.SelectedValue))
                {
        
                    if (ViewState["MapID"].ToString() != "")
                    {
                        ApproveRejectStatus = "P";
                        Msg = objEntityMap.ManipulateMappingEntityConfig(ddlFinNames.SelectedValue, rblfromEntity.SelectedValue, rblfromEntity.SelectedItem.Text, rblToEntity.SelectedValue, rblToEntity.SelectedItem.Text, "Update", string.Empty, ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text);
                        if (ApproveRejectStatus == "P")
                        {
                            lblEntitymapVal.Text = "Entity Map Detail Yet to Authorize";
                            objEntityMap.AuditTrail(Session["FinID"].ToString(), Session["UserName"].ToString(), Session["UserGroup"].ToString(), "Entity Mapping Configuration", "Yet to Authorize");
                        }
                    }
                }
                     else
                     {

                         lblEntitymapVal.Visible = true;
                         lblEntitymapVal.Text = "Entity MAP already exist";
                         lblEntitymapVal.ForeColor = Color.Red;
                         rblToEntity.Items.Clear();
                         rblfromEntity.Items.Clear();
                         ddlFinNames.ClearSelection();
                         ddlOtherFinNames.ClearSelection();
                         ddlSameDiffFinancial.ClearSelection();
                     }
               
                }
                if (Session["MODE"].ToString() == "D" || (Session["MODE"].ToString() == "M" && ViewState["MapID"].ToString() == ""))
                {
                    if (!objEntityMap.CheckEntityMap(ddlFinNames.SelectedValue, ddlSameDiffFinancial.SelectedValue, rblfromEntity.SelectedValue, rblToEntity.SelectedValue))
                    {
                    if (Session["MODE"].ToString() == "M")
                        ApproveRejectStatus = "P";
                    if (Session["MODE"].ToString() == "D")
                        ApproveRejectStatus = "D";
                    Msg = objEntityMap.ManipulateMappingEntityConfig(ddlFinNames.SelectedValue, rblfromEntity.SelectedValue, rblfromEntity.SelectedItem.Text, rblToEntity.SelectedValue, rblToEntity.SelectedItem.Text, "Insert", string.Empty, ApproveRejectStatus, ddlReason.SelectedValue.ToString(), txtRemarks.Text);
                    if (ApproveRejectStatus == "D")
                    {
                        lblEntitymapVal.ForeColor = Color.Green;
                        lblEntitymapVal.Text = "Entity Map Details Saved Successfully";
                        //btnSave.Enabled = false;
                        objEntityMap.AuditTrail(Session["FinID"].ToString(), Session["UserName"].ToString(), Session["UserGroup"].ToString(), "Entity Mapping Configuration", "Saved");
                    }
                    if (ApproveRejectStatus == "P")
                    {
                        lblEntitymapVal.ForeColor = Color.Green;
                        lblEntitymapVal.Text = "Entity Map Details yet to Authorize";
                        objEntityMap.AuditTrail(Session["FinID"].ToString(), Session["UserName"].ToString(), Session["UserGroup"].ToString(), "Entity Mapping Configuration", "Yer to Authorize");
                    }
                    lblReason.Visible = false;
                    lblRemarks.Visible = false;
                    ddlReason.Visible = false;
                    txtRemarks.Visible = false;
                    btnSave.Visible = true;
                    btnDelete.Visible = false;
                    HMapId.Value = "";
                    objEntityMap.gridMappingEntityPopulate(grvEntityMap, ddlFinNames.SelectedValue, String.Empty);
                    rblToEntity.Items.Clear();
                    rblfromEntity.Items.Clear();
                    ddlFinNames.ClearSelection();
                    ddlOtherFinNames.ClearSelection();
                    ddlSameDiffFinancial.ClearSelection();
                    }
                    else
                    {
                         
                        lblEntitymapVal.Visible = true;
                        lblEntitymapVal.Text = "Entity MAP already exist";
                        lblEntitymapVal.ForeColor = Color.Red;
                        rblToEntity.Items.Clear();
                        rblfromEntity.Items.Clear();
                        ddlFinNames.ClearSelection();
                        ddlOtherFinNames.ClearSelection();
                        ddlSameDiffFinancial.ClearSelection();
                    }
                }

            }
            //ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + Msg + "');", true);
            objEntityMap.gridMappingEntityPopulate(grvEntityMap, ddlFinNames.SelectedValue, String.Empty);
            
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            if (HttpContext.Current.Session["MODE"].ToString() == "C")
            {
                ID1.Style.Add("Display", "None");
                ID2.Style.Add("Display", "None");
                lbrFromEntity.Visible = true;
                lblFromEntity.Visible = true;
                lblToEntity.Visible = true;
                lbrToEntity.Visible = true;
                lblMapDesc.Visible = true;
                lbrMapDesc.Visible = true;
                btnDelete.Visible = false;
                btnSave.Visible = true;
                btnSave.Text = "Authorize";
                btnCancel.Visible = true;
                btnCancel.Text = "De-Authorize";
                if (ddlReason.SelectedValue == "0" || txtRemarks.Text == "")
                {
                    ddlReason.Visible = true;
                    lblReason.Visible = true;
                    lblRemarks.Visible = true;
                    txtRemarks.Visible = true;
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Reason & Remarks');", true);
                    return;
                }
                else
                {
                    ApproveRejectStatus = "R";
                    Session["Delete_Flag"] = HDeleteFlag.Value;
                    string deleteAuth = grvEntityMap.Rows[grvEntityMap.SelectedIndex].Cells[5].Text.ToString();
                    if (deleteAuth == "ATHORIZED")
                    {
                        ApproveRejectStatus = "DA";
                    
                    }
                    Msg = objEntityMap.ManipulateMappingEntityConfig(string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, "Update", HMapId.Value, ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text);
                    if (ApproveRejectStatus == "R")
                    {
                        lblEntitymapVal.ForeColor = System.Drawing.Color.Red;
                        lblEntitymapVal.Text = "Entity Map Details has been De-Authorized";
                    }
                    objEntityMap.gridMappingEntityPopulate(grvEntityMap, ddlFinNames.SelectedValue, string.Empty);
                    //ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + Msg + "');", true);
                    objEntityMap.AuditTrail(Session["FinID"].ToString(), Session["UserName"].ToString(), Session["UserGroup"].ToString(), "Entity Mapping Configuration", "Declained");
                    lblEntitymapVal.ForeColor = Color.Red;
                    lblEntitymapVal.Text = Msg;
                    

                }
            }
            else
            {
                lblReason.Visible = false;
                lblRemarks.Visible = false;
                ddlReason.Visible = false;
                txtRemarks.Visible = false;
                btnSave.Visible = true;
                btnDelete.Visible = false;
                objEntityMap.gridMappingEntityPopulate(grvEntityMap, ddlFinNames.SelectedValue, String.Empty);
            }
            rblToEntity.Items.Clear();
            rblfromEntity.Items.Clear();
            ddlFinNames.ClearSelection();
            ddlOtherFinNames.ClearSelection();
            ddlSameDiffFinancial.ClearSelection();
            lbrToEntity.Text = string.Empty;
            lbrFromEntity.Text = string.Empty;
            lbrMapDesc.Text = string.Empty;
            lblReason.Visible = false;
            lblRemarks.Visible = false;
            ddlReason.Visible = false;
            txtRemarks.Visible = false;
            txtRemarks.Text = string.Empty;
            ddlReason.SelectedIndex = -1;

        }
        protected void grvEntityMap_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                string UploadTblName = string.Empty;
                btnSave.Visible = false;
                btnDelete.Visible = true;
                lblReason.Visible = false;
                lblRemarks.Visible = false;
                ddlReason.Visible = false;
                txtRemarks.Visible = false;
            }
            if (Session["MODE"].ToString() == "C")
            {
                btnSave.Visible = true;
                btnSave.Text = "Authorize";
                btnCancel.Visible = true;
                btnCancel.Text = "De-Authorize";
                btnDelete.Visible = false;
                ID1.Style.Add("Display", "None");
                ID2.Style.Add("Display", "None");
                lblFromEntity.Visible = true;
                lbrFromEntity.Visible = true;
                lbrFromEntity.Text = grvEntityMap.Rows[grvEntityMap.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "");

                lblToEntity.Visible = true;
                lbrToEntity.Visible = true;
                lbrToEntity.Text = grvEntityMap.Rows[grvEntityMap.SelectedIndex].Cells[1].Text.Replace("&nbsp;", "");

                lblMapDesc.Visible = true;
                lbrMapDesc.Visible = true;
                lbrMapDesc.Text = grvEntityMap.Rows[grvEntityMap.SelectedIndex].Cells[4].Text.Replace("&nbsp;", "");

                HMapId.Value = grvEntityMap.Rows[grvEntityMap.SelectedIndex].Cells[2].Text.Replace("&nbsp;", "");

                HDeleteFlag.Value = grvEntityMap.Rows[grvEntityMap.SelectedIndex].Cells[12].Text.Replace("&nbsp;", "");
            }
            if (Session["MODE"].ToString() == "M")
            {
                btnSave.Visible = true;
                btnCancel.Visible = true;
                btnDelete.Visible = false;
                lblReason.Visible = false;
                lblRemarks.Visible = false;
                ddlReason.Visible = false;
                txtRemarks.Visible = false;
            }
            else if (Session["MODE"].ToString() == "D")
            {
                btnSave.Visible = true;
                btnCancel.Visible = true;
                btnDelete.Visible = false;
                lblReason.Visible = false;
                lblRemarks.Visible = false;
                ddlReason.Visible = false;
                txtRemarks.Visible = false;
                //string UploadTblName = string.Empty;
                //btnSave.Visible = false;
                //btnDelete.Visible = true;
                //try
                //{
                //    ID1.Style.Add("Display", "None");
                //    ID2.Style.Add("Display", "None");
                //    ID3.Style.Add("Display", "");
                //    lblFromEntity.Visible = true;
                //    lbrFromEntity.Visible = true;
                //    lbrFromEntity.Text = grvEntityMap.Rows[grvEntityMap.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "");

                //    lblToEntity.Visible = true;
                //    lbrToEntity.Visible = true;
                //    lbrToEntity.Text = grvEntityMap.Rows[grvEntityMap.SelectedIndex].Cells[1].Text.Replace("&nbsp;", "");

                //    lblMapDesc.Visible = true;
                //    lbrMapDesc.Visible = true;
                //    lbrMapDesc.Text = grvEntityMap.Rows[grvEntityMap.SelectedIndex].Cells[4].Text.Replace("&nbsp;", "");
                //    ViewState["MapID"] = grvEntityMap.Rows[grvEntityMap.SelectedIndex].Cells[2].Text.Replace("&nbsp;", "");

                //    HDeleteFlag.Value = grvEntityMap.Rows[grvEntityMap.SelectedIndex].Cells[12].Text.Replace("&nbsp;", "");
                //    objEntityMap.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());
                //}

                //catch (Exception ex)
                //{
                //    objEntityMap.Write("Error Catched: On grvEntityMap_SelectedIndexChanged,'" + ex.Message.ToString() + "'", Session["LogFileName"].ToString());
                //    objEntityMap.AuditTrail(Session["FinID"].ToString(), Session["UserName"].ToString(), Session["UserGroup"].ToString(), "Entity Mapping Configuration", ex.Message.ToString());
                //}
            }
        }
        protected void grvEntityMap_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {

            if (Session["MODE"].ToString() == "D" || Session["MODE"].ToString() == "M")
            {
                lblEntitymapVal.ForeColor = Color.Red;
                string lbldeleteID = grvEntityMap.DataKeys[e.RowIndex].Values["MAP_ID"].ToString();
                ApproveRejectStatus = "P";
                Msg = objEntityMap.ManipulateMappingEntityConfig("", "", "", "", "", "Delete", lbldeleteID, ApproveRejectStatus, "", "");
                objEntityMap.gridMappingEntityPopulate(grvEntityMap, Session["FinID"].ToString(), string.Empty);
                lblEntitymapVal.Text = Msg;
                objEntityMap.AuditTrail(Session["FinID"].ToString(), Session["UserName"].ToString(), Session["UserGroup"].ToString(), "Entity Mapping Configuration", "Deleted");
            }
        }
        protected void rblfromEntity_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlSameDiffFinancial.SelectedValue == "1")
            {
                rblToEntity.Enabled = true;
                objEntityMap.BindToEntityMapping(rblToEntity, rblfromEntity.SelectedValue, Screen_Name, ddlFinNames.SelectedValue);
            }
            else if (ddlSameDiffFinancial.SelectedValue == "1")
            {
                rblToEntity.Enabled = true;
                objEntityMap.BindToEntityMapping(rblToEntity, rblfromEntity.SelectedValue, Screen_Name, ddlOtherFinNames.SelectedValue);
            }
        }
        public string FromField { get; set; }
        public string ToFields { get; set; }
        protected void ddlFinNames_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (ddlFinNames.SelectedValue != "0")
                {
                    if (ddlSameDiffFinancial.SelectedValue == "2")
                    {
                        objEntityMap.BindOtherFinancial(ddlOtherFinNames, ddlFinNames.SelectedValue, Screen_Name, true);
                    }
                    objEntityMap.BindEntity(rblfromEntity, ddlFinNames.SelectedValue, Screen_Name);
                    rblToEntity.Items.Clear();
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }
        protected void ddlSameDiffFinancial_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (ddlSameDiffFinancial.SelectedValue == "1")
                {
                    ddlFinNames.Enabled = true;
                    objEntityMap.BindFinancial(ddlFinNames, Screen_Name, true);
                    ddlOtherFinNames.Visible = false;
                    lblOtherFinName.Visible = false;
                }
                else
                {
                    ddlFinNames.Enabled = true;
                    ddlOtherFinNames.Visible = true;
                    ddlOtherFinNames.Enabled = true;
                    lblOtherFinName.Visible = true;
                    objEntityMap.BindFinancial(ddlFinNames, Screen_Name, true);
                }

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }
        protected void ddlOtherFinNames_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlSameDiffFinancial.SelectedValue != "0")
                objEntityMap.BindEntity(rblToEntity, ddlOtherFinNames.SelectedValue, Screen_Name);
            rblToEntity.Enabled = true;
        }
        protected void grvEntityMap_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
            }

            if (Session["MODE"].ToString() == "M")
            {
                e.Row.Cells[14].Style.Add("display", "none");
                e.Row.Cells[19].Style.Add("display", "none");
            }
            else if (Session["MODE"].ToString() == "C")
            {
                e.Row.Cells[13].Style.Add("display", "none");
                e.Row.Cells[18].Style.Add("display", "none");
            }
            else if (Session["MODE"].ToString() == "D")
            {
                //e.Row.Cells[5].Style.Add("display", "none");
                //e.Row.Cells[6].Style.Add("display", "none");
                //e.Row.Cells[7].Style.Add("display", "none");
                //e.Row.Cells[8].Style.Add("display", "none");
                //e.Row.Cells[9].Style.Add("display", "none");
                //e.Row.Cells[10].Style.Add("display", "none");
                //e.Row.Cells[11].Style.Add("display", "none");
                //e.Row.Cells[12].Style.Add("display", "none");
                e.Row.Cells[14].Style.Add("display", "none");
                e.Row.Cells[19].Style.Add("display", "none");
            }
            //if (HttpContext.Current.Session["UserGroup"].ToString() == "2")
            //{
            //    //if (e.Row.RowType == DataControlRowType.DataRow)
            //{
            //    ID1.Style.Add("Display", "None");
            //    ID2.Style.Add("Display", "None");
            //    // string lblEditID = ((Label)e.Row.FindControl("lblSecret"));
            //    string lblEditID = e.Row.Cells[10].Text;
            //    ViewState["EditMapId"] = lblEditID;
            //    btnSave.Visible = true;
            //    btnSave.Text = "Authorize";
            //    btnCancel.Visible = true;
            //    btnCancel.Text = "Reject";
            //    //e.Row.Cells[10].Attributes.Add("onclick", "return FillFields('" + e.Row.Cells[0].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[1].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[2].Text.Replace("&nbsp;", "") + "');");
            //}
            //}


            //if (e.Row.RowType == DataControlRowType.DataRow)
            //{
            //    BL_Config_ReasonCode ObjReason = new BL_Config_ReasonCode();
            //    string Reason_code = e.Row.Cells[9].ToString();
            //    string Reason = ObjReason.BindReasonForGridCell(Reason_code);
            //    e.Row.Cells[10].Text = Reason;
            //}
        }
    }

}