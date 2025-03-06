using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;
using System.Data;
using System.Drawing;
namespace StarRECON
{
    public partial class Config_MerchantCategory : System.Web.UI.Page
    {
        BL_Config_MerchantCategory objMerchantCategory = new BL_Config_MerchantCategory();
        string Msg = string.Empty;
        string PageName = "MerchantCategory Configuration Page";
        public string ScreenName = "MerchantCategory Configuration Page";
        string ApproveRejectStatus = string.Empty;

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
                objMerchantCategory.Write("Page load for Merchant Category : " + PageName);
                if (!IsPostBack)
                {
                    objMerchantCategory.Write("MerchantCategoryConfig", Session["LogFileName"].ToString());
                    lockTextBoxes();
                    btnCancel.Attributes.Add("onclick", "return confirm('Do you want to Cancel this OutFile Details');");
                    objMerchantCategory.GridPopulation(grvMerID, HttpContext.Current.Session["FinID"].ToString());
                    objMerchantCategory.BindReasonCode(ddlReason, Session["FinId"].ToString(), ScreenName);
                    string group_type = string.Empty;
                    objMerchantCategory.GridPopulation(grvMerID, HttpContext.Current.Session["FinID"].ToString());
                    if (HttpContext.Current.Session["MODE"].ToString() == "C")
                    {
                        btnNew.Visible = false;
                        btnEdit.Visible = false;
                        btnSave.Visible = true;
                        btnSave.Visible = true;
                        //btnCancel.Text = "De-Authorize";
                        btnCancel.Visible = false;
                        btnSave.Text = "Authorize";
                        btnDelete.Text = "De-Authorize";
                        btnDelete.Visible = true;
                        txtFinID.Enabled = false;
                        txtMer_Catg_ID.Enabled = false;
                        txtDesc.Enabled = false;
                        txtRemarks.Enabled = false;
                        lblReason.Visible = true;
                        ddlReason.Visible = true;
                        ddlReason.Enabled = false;
                        txtRemarks.Visible = true;
                        lblRemarks.Visible = true;
                        
                    }
                    else
                    {
                        btnNew.Visible = true;
                        btnEdit.Visible = false;
                        btnSave.Visible = false;
                        btnDelete.Visible = false;
                        txtFinID.Enabled = false;
                        txtMer_Catg_ID.Enabled = false;
                        txtDesc.Enabled = false;
                        txtRemarks.Enabled = false;
                        txtRemarks.Visible = false;
                        lblRemarks.Visible = false;
                        lblReason.Visible = false;
                        ddlReason.Visible = false;
                        
                    }
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objMerchantCategory.Write("ExConfig -Exception: " + ex.Message, Session["LogFileName"].ToString());

                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        void lockTextBoxes()
        {
            txtMer_Catg_ID.ReadOnly = true;
            txtDesc.ReadOnly = true;
            txtRemarks.ReadOnly = true;
            txtMer_Catg_ID.Enabled = false;
            txtDesc.Enabled = false;
            txtRemarks.Enabled = false;
            lblReason.Visible = false;
            ddlReason.Visible = false;
            
        }
        void unlockTextBoxes()
        {
            txtMer_Catg_ID.ReadOnly = false;
            txtDesc.ReadOnly = false;
            txtRemarks.ReadOnly = false;
            txtMer_Catg_ID.Enabled = true;
            txtDesc.Enabled = true;
            txtRemarks.Enabled = true;
            lblReason.Visible = false;
            ddlReason.Visible = false;
            
        }
        public void Enable()
        {
            btnNew.Enabled = true;
            btnSave.Enabled = false;
            btnEdit.Enabled = false;
            btnDelete.Enabled = false;
        }
        public void Disable()
        {
            btnNew.Enabled = false;
            btnSave.Enabled = true;
            btnEdit.Enabled = false;
            btnDelete.Enabled = false;
        }
        public void ClearAll()
        {
            lockTextBoxes();
            objMerchantCategory.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());

            btnNew.Visible = true;
            btnEdit.Visible = false;
            btnSave.Visible = false;
            btnDelete.Visible = false;
            txtRemarks.Visible = false;
            lblRemarks.Visible = false;
            txtMer_Catg_ID.Text = "";
            txtDesc.Text = "";
           

            grvMerID.Enabled = true;
            grvMerID.SelectedIndex = -1;
        }

        protected void grvMerID_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblMerchantCategoryVal.Text = "";
            string getFinID = "";
            getFinID = Session["FinID"].ToString();
            objMerchantCategory.AuditTrail("Config_MerchantCategoryConfiguration.aspx", "Cancel Button lockTextBoxes() Function Start");
            lockTextBoxes();
            if (HttpContext.Current.Session["MODE"].ToString() == "C")
            {
                btnNew.Visible = false;
                btnEdit.Visible = false;
                btnSave.Visible = true;
                btnSave.Text = "Authorize";
                btnDelete.Visible = true;
                btnDelete.Text = "De-Authorize";
               btnCancel.Visible = false;
               // btnCancel.Text = "Decline";
               lblReason.Visible = true;
               ddlReason.Visible = true;
               ddlReason.Enabled = true;
               txtRemarks.Enabled = true;
                
            }
            else
            {
                btnNew.Visible = false;
                btnEdit.Visible = true;
                btnSave.Visible = false;
                btnCancel.Enabled = true;
                btnDelete.Visible = true;
                lblFinID.Visible = false;
                txtFinID.Visible = false;
                lblReason.Visible = false;
                ddlReason.Visible = false;
                
            }
            ViewState["KeyValue"] = grvMerID.Rows[grvMerID.SelectedIndex].Cells[2].Text.Replace("&nbsp;", "");
            ViewState["DelFlag"] = grvMerID.Rows[grvMerID.SelectedIndex].Cells[11].Text.Replace("&nbsp;", "");
            txtMer_Catg_ID.Text = grvMerID.Rows[grvMerID.SelectedIndex].Cells[0].Text.Trim();
            txtDesc.Text = grvMerID.Rows[grvMerID.SelectedIndex].Cells[1].Text.Trim();
            txtRemarks.Text = grvMerID.Rows[grvMerID.SelectedIndex].Cells[10].Text.Trim();

            objMerchantCategory.Write("On grvTerminalID_SelectedIndexChanged Showed the Terminal Details in the corresponding Controls,'" + txtMer_Catg_ID.Text.Trim() + "','" + txtDesc.Text.Trim() + "'", Session["LogFileName"].ToString());
        }
        protected void grvMerID_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            //if (e.Row.RowType == DataControlRowType.DataRow || e.Row.RowType == DataControlRowType.Header)
            //    e.Row.Cells[3].Style.Add("display", "none");
            if (e.Row.RowType == DataControlRowType.Header)
            {

                if (Session["MODE"].ToString() == "M")
                {
                    
                }
                else if (Session["MODE"].ToString() == "C")
                {
                   
                }
                else if (Session["MODE"].ToString() == "D")
                {
                    
                }
            }
        }
        protected void btnNew_Click(object sender, EventArgs e)
        {
            ClearAll();
            unlockTextBoxes();
            txtMer_Catg_ID.Focus();
            grvMerID.Enabled = false;
            //ViewState["Save_Flag"] = "";
            lblReason.Visible = false;
            ddlReason.Visible = false;
           
            btnNew.Visible = false;
            btnEdit.Visible = false;
            btnSave.Visible = true;
            btnDelete.Visible = false;
            ViewState["Save_Flag"] = "Insert";
            ViewState["Save_FlagFin"] = 1;
            objMerchantCategory.Write("Call the Save_Flag assign value of ViewState in Add Button,", Session["LogFileName"].ToString());
        }
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            unlockTextBoxes();
            grvMerID.Enabled = false;
            ViewState["Save_Flag"] = "";
            btnNew.Visible = false;
            btnDelete.Visible = false;
            btnEdit.Visible = false;
            btnSave.Text = "Update";
            btnSave.Visible = true;
            btnCancel.Enabled = true;
            txtMer_Catg_ID.Enabled = true;
            txtDesc.Enabled = true;
            txtRemarks.Enabled = true;
           ViewState["Save_Flag"] = "Update";
            ViewState["Save_FlagFin"] = 2;
            objMerchantCategory.Write("Call the Save_Flag assign value of ViewState in Edit Button,", Session["LogFileName"].ToString());
        }
        protected void btnSave_Click(object sender, EventArgs e){
             try
            {
                if (Session["Mode"].ToString() == "M")
                {
                    
                    if (ViewState["Save_Flag"].ToString() == "Insert")
                    {
                        ViewState["Save_Flag"] = "Insert";
                        ViewState["Save_Flag"] = 1;
                         if (!objMerchantCategory.checkMerchantCategoryConfig(txtMer_Catg_ID.Text, txtDesc.Text))
                        {
                            ShowMsg(objMerchantCategory.ManipulateMerchantCategoryConfiguration(txtMer_Catg_ID.Text, txtDesc.Text, "Insert", string.Empty, "P", ddlReason.SelectedValue, string.Empty));
                            objMerchantCategory.GridPopulation(grvMerID, HttpContext.Current.Session["FinID"].ToString());
                            ClearAll();
                         }
                        else
                        {
                            lblMerchantCategoryVal.Visible = true;
                            lblMerchantCategoryVal.Text = "Merchant Details Already Exist";
                            lblMerchantCategoryVal.ForeColor = Color.Red;
                        }
                    }

                    else
                    {
                        ViewState["Save_Flag"] = "Update";
                        ViewState["Save_Flag"] = 2;
                        ShowMsg(objMerchantCategory.ManipulateMerchantCategoryConfiguration(txtMer_Catg_ID.Text, txtDesc.Text, "Update", ViewState["KeyValue"].ToString(), "P", ddlReason.SelectedValue, string.Empty));
                        objMerchantCategory.GridPopulation(grvMerID, HttpContext.Current.Session["FinID"].ToString());
                        ClearAll();
                    }
                }

                else if (Session["Mode"].ToString() == "D")
                {
                    if (ViewState["Save_Flag"].ToString() == "Insert")
                    {
                        if (!objMerchantCategory.checkMerchantCategoryConfig(txtMer_Catg_ID.Text, txtDesc.Text))
                        {
                            ShowMsg(objMerchantCategory.ManipulateMerchantCategoryConfiguration(txtMer_Catg_ID.Text, txtDesc.Text, "Insert","", "A", ddlReason.SelectedValue, string.Empty));
                            objMerchantCategory.GridPopulation(grvMerID, HttpContext.Current.Session["FinID"].ToString());
                            ClearAll();
                            btnNew.Visible = true;
                            btnCancel.Visible = true;
                            btnSave.Visible = false;
                        }
                        else
                        {
                            lblMerchantCategoryVal.Visible = true;
                            lblMerchantCategoryVal.Text = "Merchant Details Already Exist";
                            lblMerchantCategoryVal.ForeColor = Color.Red;
                        }
                    }

                    else
                    {
                        ShowMsg(objMerchantCategory.ManipulateMerchantCategoryConfiguration(txtMer_Catg_ID.Text, txtDesc.Text, "Update", ViewState["KeyValue"].ToString(), "A", ddlReason.SelectedValue, string.Empty));
                        objMerchantCategory.GridPopulation(grvMerID, HttpContext.Current.Session["FinID"].ToString());
                        ClearAll();
                        btnNew.Visible = true;
                        btnCancel.Visible = true;
                        btnSave.Visible = false;
                        btnDelete.Visible = false;
                        btnEdit.Visible = false;
                    }
                }
                else if (Session["Mode"].ToString() == "C")
                {
                    if (ViewState["DelFlag"].ToString() == "P")
                    {
                        ShowMsg(objMerchantCategory.ManipulateMerchantCategoryConfiguration(txtMer_Catg_ID.Text, txtDesc.Text, "Delete", ViewState["KeyValue"].ToString(), "A", ddlReason.SelectedValue, string.Empty));
                        objMerchantCategory.GridPopulation(grvMerID, HttpContext.Current.Session["FinID"].ToString());
                    }
                    else
                    {
                        ShowMsg(objMerchantCategory.ManipulateMerchantCategoryConfiguration(txtMer_Catg_ID.Text, txtDesc.Text, "Update", ViewState["KeyValue"].ToString(), "A", ddlReason.SelectedValue, string.Empty));
                        objMerchantCategory.GridPopulation(grvMerID, HttpContext.Current.Session["FinID"].ToString());
                        btnSave.Text = "Authorize";
                        btnDelete.Text = "De-Authorize";
                        btnNew.Visible = false;
                        btnSave.Visible = true;
                        btnDelete.Visible = true;
                        
                        

                    }
                }
                else
                {
                    ShowMsg(objMerchantCategory.ManipulateMerchantCategoryConfiguration(txtMer_Catg_ID.Text, txtDesc.Text,  "Insert", string.Empty, ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text));
                    objMerchantCategory.GridPopulation(grvMerID, HttpContext.Current.Session["FinID"].ToString());
                    ClearAll();
                }
                
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }
        
        protected void btnDelete_Click(object sender, EventArgs e)
        {

            try
            {
                if (Session["Mode"].ToString() == "C")
                {
                    lblReason.Visible = true;
                    ddlReason.Visible = true;
                    ddlReason.Enabled = true;
                    txtRemarks.Enabled = true;
                    txtRemarks.Visible = true;
                    lblRemarks.Visible = true;
                    if (ddlReason.SelectedItem.Text == "--Select--" && txtRemarks.Text == string.Empty)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Enter Remark and select Reasoncode');", true);
                        return;
                    }
                    else
                    {
                         if (ViewState["DelFlag"].ToString() == "P")
                        {
                            ShowMsg(objMerchantCategory.ManipulateMerchantCategoryConfiguration(string.Empty, string.Empty, "Delete", ViewState["KeyValue"].ToString(), ApproveRejectStatus, ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim()));
                        }
                        else
                        {
                            ShowMsg(objMerchantCategory.ManipulateMerchantCategoryConfiguration(string.Empty, string.Empty,  "Update",  ViewState["KeyValue"].ToString(),  ApproveRejectStatus, ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim()));
                        }
                       objMerchantCategory.GridPopulation(grvMerID, HttpContext.Current.Session["FinID"].ToString());
                        ClearAll();
                        btnSave.Text = "Authorize";
                        btnSave.Visible = true;
                        btnDelete.Visible = true;
                        btnDelete.Text = "De-Authorize";
                        btnNew.Visible = false;
                        btnCancel.Visible = false;
                    }
                }

                else if (Session["Mode"].ToString() == "D")
                {
                    ShowMsg(objMerchantCategory.ManipulateMerchantCategoryConfiguration(string.Empty, string.Empty,  "Delete",  ViewState["KeyValue"].ToString(),  "A", HReason.Value, HRemarks.Value));
                    objMerchantCategory.GridPopulation(grvMerID, HttpContext.Current.Session["FinID"].ToString());
                    ClearAll();
                    btnNew.Visible = true;
                    btnCancel.Visible = true;
                    btnSave.Visible = false;
                    btnDelete.Visible = false;
                    btnEdit.Visible = false;
                }

                else if (Session["Mode"].ToString() == "M")
                {
                    ShowMsg(objMerchantCategory.ManipulateMerchantCategoryConfiguration(string.Empty, string.Empty,  "Delete",  ViewState["KeyValue"].ToString(),  ApproveRejectStatus, HReason.Value, HRemarks.Value));
                    objMerchantCategory.GridPopulation(grvMerID, HttpContext.Current.Session["FinID"].ToString());
                    ClearAll();
                }
            }

                     //ShowMsg(objBin.ManipulateBinConfiguration(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtBinID.Text, ddlCardType.SelectedValue, "Delete", ViewState["KeyValue"].ToString(),ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim()));
            //objBin.GridPopulation(grvBin, ddlFinName.SelectedValue);
            //clearAll();
            //lblReason.Visible = false;
            //ddlReason.Visible = false;
            //lblRemark.Visible = false;
            //txtRemarks.Visible = false;
            //txtRemarks.Text = string.Empty;
            //ddlReason.SelectedValue = "0";


            catch (Exception ex)
            {
                objMerchantCategory.Write("Error Catched: On Deleting the Institution,'" + ex.Message.ToString() + "'", Session["LogFileName"].ToString());
                objMerchantCategory.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Financial Details", ex.Message.ToString());
            }
        }
        private void ShowMsg(string Msg)
        {
            lblMerchantCategoryVal.Visible = true;
            if (Msg.Contains("^")) { lblMerchantCategoryVal.ForeColor = System.Drawing.Color.Red; }
            else { lblMerchantCategoryVal.ForeColor = System.Drawing.Color.Green; }
            if (Session["Mode"].ToString() == "M")
            {
                lblMerchantCategoryVal.Text = Msg.ToString().Replace("^", "");
            }
            else if (Session["Mode"].ToString() == "C")
            {
                if (ddlReason.SelectedValue == "0")
                { lblMerchantCategoryVal.Text = Msg.ToString().Replace("^", ""); }
                else
                { lblMerchantCategoryVal.Text = Msg.ToString().Replace("^", ""); }
            }
            else
            { lblMerchantCategoryVal.Text = Msg.ToString().Replace("^", ""); }
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            
                Response.Redirect("Recon.aspx", false);
            
       }
    }
}