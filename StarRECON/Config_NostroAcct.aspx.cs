using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;
using System.Data;
using System.Drawing;
namespace StarRecon
{
    public partial class Config_NostroAcct : System.Web.UI.Page
    {
        private string ScreenName = "Nostro Acct Configuration Page";
        BL_Config_NostroAcct objBranch = new BL_Config_NostroAcct();
        string Msg = string.Empty;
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
                    lockTextBoxes();
                    //clearAll();
                    objBranch.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Nostro Acct Page Loaded");
                    objBranch.BindFinancialWithPFinId(ddlFinName, Session["FinID"].ToString(), Session["PFinId"].ToString(), ScreenName, false);
                    objBranch.gridPopulate(grvBranchDetails,Session["FinId"].ToString());
                  //  objBranch.BindReasonCode(ddlReason, Session["FinId"].ToString(),ScreenName);
                    objBranch.Write("BranchConfig:- Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());
                   
                    if (Session["Mode"].ToString() == "D")
                    {
                        lblReason.Visible = false;
                        ddlReason.Visible = false;
                     //   ddlReason.Enabled = true;
                        btnNew.Visible = true;
                        btnSave.Visible = false;                     
                        btnDelete.Visible = false;                  
                    }
                    
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objBranch.Write("BranchConfig:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }

        protected void btnNew_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            clearAll();
            unlockTextBoxes();
            txtLedgerAcct.Focus();
            grvBranchDetails.Enabled = false;
            btnNew.Visible = false;
         //   btnEdit.Visible = false;
            btnSave.Visible = true;
            btnDelete.Visible = false;
            lblMsg.Text = string.Empty;
            ViewState["Save_Flag"] = "Insert";
            ViewState["KeyValue"] = "0";
            objBranch.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Branch Adding New");
        }
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            objBranch.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Branch Editing");
            unlockTextBoxes();
            objBranch.Write("Call the Function unlockTextBoxes(),", Session["LogFileName"].ToString());
            grvBranchDetails.Enabled = false;
            btnNew.Visible = false;
            btnDelete.Visible = false;        
            btnSave.Visible = true;
            txtLedgerAcct.ReadOnly = true;
            txtName.ReadOnly = false;
       //   .ReadOnly = false;
          //  txtContNo.ReadOnly = false;
            ddlFinName.Enabled = true;
            
            ViewState["Save_Flag"] = "Update";
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                objBranch.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Branch Saving");
                //if (Session["Mode"].ToString() == "M")
                //{
                //    if (ViewState["Save_Flag"].ToString() == "Insert")
                //    {
                //        if ((!objBranch.CheckBranch(ddlFinName.SelectedValue, txtBranchName.Text, txtBranchcode.Text, "BC")) && (!objBranch.CheckBranch(ddlFinName.SelectedValue, txtBranchName.Text, txtBranchcode.Text, "BN")))
                //        {
                //           // ShowMsg(objBranch.ManipulateBranchConfiguration(ddlFinName.SelectedValue, txtBranchcode.Text, txtBranchName.Text, txtAddress.Text, txtContNo.Text, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, "Insert","A"));
                //            objBranch.gridPopulate(grvBranchDetails, ddlFinName.SelectedValue);
                //        }
                //        else
                //        {
                //            lblMsg.Visible = true;
                //            lblMsg.Text = "Bin already exist";
                //            lblMsg.ForeColor = Color.Red;
                //        }
                //    }
                //    else
                //    {
                //        ShowMsg(objBranch.ManipulateBranchConfiguration(ddlFinName.SelectedValue, txtBranchcode.Text, txtBranchName.Text, txtAddress.Text, txtContNo.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update","A"));
                //        objBranch.gridPopulate(grvBranchDetails, ddlFinName.SelectedValue);
                //    }
                //}
                if (Session["Mode"].ToString() == "D")
                {
                    if (ViewState["Save_Flag"].ToString() == "Insert")
                    {
                        if ((!objBranch.CheckBranch(ddlFinName.SelectedValue, txtSwitchAcct.Text, txtLedgerAcct.Text)))
                        {
                            ShowMsg(objBranch.ManipulateBranchConfiguration(ddlFinName.SelectedValue, txtSwitchAcct.Text, txtLedgerAcct.Text, txtName.Text, txtCurrency.Text, ViewState["KeyValue"].ToString(),"Insert"));
                            objBranch.gridPopulate(grvBranchDetails, ddlFinName.SelectedValue);
                        }
                        else
                        {
                            lblMsg.Visible = true;
                            lblMsg.Text = "Account Details already exist";
                            lblMsg.ForeColor = Color.Red;
                        }
                    }
                    else
                    {
                       // ShowMsg(objBranch.ManipulateBranchConfiguration(ddlFinName.SelectedValue, txtBranchcode.Text, txtBranchName.Text, txtAddress.Text, txtContNo.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update","A"));
                        objBranch.gridPopulate(grvBranchDetails, ddlFinName.SelectedValue);
                    }
                }
                //else if (Session["Mode"].ToString() == "C")
                //{
                //    if (ViewState["DelFlag"].ToString() == "P")
                //    {

                //        ShowMsg(objBranch.ManipulateBranchConfiguration(ddlFinName.SelectedValue, txtBranchcode.Text, txtBranchName.Text, txtAddress.Text, txtContNo.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Delete","A"));
                //        objBranch.gridPopulate(grvBranchDetails, ddlFinName.SelectedValue);
                //    }
                //    else
                //    {
                //        ShowMsg(objBranch.ManipulateBranchConfiguration(ddlFinName.SelectedValue, txtBranchcode.Text, txtBranchName.Text, txtAddress.Text, txtContNo.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update", string.Empty));
                //        objBranch.gridPopulate(grvBranchDetails, ddlFinName.SelectedValue);
                //    }
                //}
                else
                {
                  //  ShowMsg(objBranch.ManipulateBranchConfiguration(ddlFinName.SelectedValue, txtBranchcode.Text, txtBranchName.Text, txtAddress.Text, txtContNo.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update", string.Empty));
                    objBranch.gridPopulate(grvBranchDetails, ddlFinName.SelectedValue);
                }
                clearAll();
                objBranch.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Branch Information Saved Successfully");
            }

            //catch (Exception ex)
            //{
            //    if (!ex.Message.Contains("Thread was being aborted"))
            //    {
            //        objBranch.Write("GenConfig:-Exception: " + ex.Message, Session["LogFileName"].ToString());
            //    }

            //}
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }

        }
        
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {
                objBranch.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Branch Information tring to Delete");

                if (Session["Mode"].ToString() == "D")
                {
                    ShowMsg(objBranch.ManipulateBranchConfiguration(ddlFinName.SelectedValue, txtSwitchAcct.Text, txtLedgerAcct.Text, txtName.Text, txtCurrency.Text, ViewState["KeyValue"].ToString(), "Delete"));
                    objBranch.gridPopulate(grvBranchDetails, ddlFinName.SelectedValue);                 
                    clearAll();
                }                
                objBranch.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Branch Information Deleted");
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objBranch.Write("GenConfig:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("Recon.aspx", false);
            //if (Session["UserName"] == null)
            //{
            //    Session.Abandon();
            //    Response.Redirect("Default.aspx");
            //    return;
            //}
            //clearAll();
            //objBranch.Write("BranchConfig:- Call the Function clearAll(),", Session["LogFileName"].ToString());
            //btnNew.Visible = true;
            //btnSave.Visible = false;
            //btnCancel.Visible = true;
        }
        protected void grvBranchDetails_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {
                objBranch.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Branch Information Binding");
                lblMsg.Text = string.Empty;
                ViewState["Save_Flag"] = "Update";
                ddlFinName.ClearSelection();                
                ddlFinName.Items.FindByText(grvBranchDetails.Rows[grvBranchDetails.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "")).Selected = true;
                txtSwitchAcct.Text = grvBranchDetails.Rows[grvBranchDetails.SelectedIndex].Cells[1].Text.Trim();
                txtLedgerAcct.Text = grvBranchDetails.Rows[grvBranchDetails.SelectedIndex].Cells[2].Text.Trim();
                txtName.Text = grvBranchDetails.Rows[grvBranchDetails.SelectedIndex].Cells[3].Text.Replace("&nbsp;", "");
                txtCurrency.Text = grvBranchDetails.Rows[grvBranchDetails.SelectedIndex].Cells[4].Text.Replace("&nbsp;", "");
                ViewState["KeyValue"] = grvBranchDetails.Rows[grvBranchDetails.SelectedIndex].Cells[5].Text.Replace("&nbsp;", "");              
                objBranch.gridPopulate(grvBranchDetails, ddlFinName.SelectedValue);
             //   btnEdit.Visible = true;
                btnNew.Visible = false;
                btnSave.Visible = false;
                btnDelete.Visible = true;
              //  btnCancel.Visible = true;
                if (Session["Mode"].ToString() == "M")
                {
                    btnNew.Visible = false;
                  //  btnEdit.Visible = true;
                }
                else if (Session["Mode"].ToString() == "C")
                {
                    btnNew.Visible = false;
                  //  btnEdit.Visible = false;
                    btnSave.Visible = true;
                    btnSave.Text = "Authorize";
                    btnSave.Enabled = true;
                    btnDelete.Visible = true;
                    btnDelete.Text = "De-Authorize";
                    //lblReason.Visible = true;
                    //ddlReason.Visible = true;
                    //ddlReason.Enabled = true;
                    //txtRemarks.Enabled = true;
                    //txtRemarks.Visible = true;
                    //lblRemark.Visible = true;
                    //btnCancel.Visible = true;
                }
                //btnSave.Visible = true;
                //btnSave.Text = "Authorize";
                //btnDelete.Visible = true;
                //btnDelete.Text = "Reject";
                //objBranch.Write("BranchConfig:- On grvBranchDetails_SelectedIndexChanged Showed the Branch Details in the corresponding Controls,'" + ddlFinName.SelectedItem.Text + "','" + txtBranchcode.Text.Trim() + "','" + txtBranchName.Text.Trim() + "','" + txtAddress.Text.Trim() + "','" + txtContNo.Text.Trim() + "'", Session["LogFileName"].ToString());
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objBranch.Write("GenConfig:-Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }
        protected void grvBranchDetails_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (Session["Mode"].ToString() == "M")
            {
                //e.Row.Cells[5].Style.Add("display", "none");
                //e.Row.Cells[7].Style.Add("display", "none");
                //e.Row.Cells[8].Style.Add("display", "none");
                //e.Row.Cells[9].Style.Add("display", "none");
                //e.Row.Cells[10].Style.Add("display", "none");
                //e.Row.Cells[11].Style.Add("display", "none");
                //e.Row.Cells[12].Style.Add("display", "none");
                //e.Row.Cells[13].Style.Add("display", "none");
            }
            else
            {
                //e.Row.Cells[13].Style.Add("display", "none");
               // e.Row.Cells[5].Style.Add("display", "none");
                ///e.Row.Cells[11].Style.Add("display", "none");
                //e.Row.Cells[12].Style.Add("display", "none");
                //e.Row.Cells[13].Style.Add("display", "none");
            }
        }
        private void clearAll()
        {
            lockTextBoxes();
            objBranch.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());
            ddlFinName.Focus();
            grvBranchDetails.Enabled = true;
            grvBranchDetails.SelectedIndex = -1;
            ddlFinName.SelectedValue = "0";
            txtCurrency.Text = "";
            txtLedgerAcct.Text = "";
            txtName.Text = "";
            txtSwitchAcct.Text = "";
        }
        void lockTextBoxes()
        {
            if (Session["Mode"].ToString() == "C")
            {
                btnSave.Visible = true;
                btnNew.Visible = false;
              //  btnEdit.Visible = false;
                btnDelete.Visible = true;
                btnDelete.Text = "De-Authorize";
                btnSave.Text = "Authorize";
                ddlFinName.Enabled = true;


                ddlFinName.Enabled = true;
                txtSwitchAcct.ReadOnly = true;
                txtLedgerAcct.ReadOnly = true;
                txtName.ReadOnly = true;
                txtCurrency.ReadOnly = true;
                txtSwitchAcct.Enabled = false;
                txtLedgerAcct.Enabled = false;
                txtName.Enabled = false;
                txtCurrency.Enabled = false;

                

            }
            else if (Session["Mode"].ToString() == "M")
            {
                //btnNew.Visible = true;
                //btnNew.Enabled = true;
                //btnEdit.Visible = false;
                //btnSave.Visible = false;
                //btnDelete.Visible = false;

                //ddlFinName.Enabled = false;
                //txtBranchcode.ReadOnly = true;
                //txtBranchName.ReadOnly = true;
                //txtAddress.ReadOnly = true;
                //txtContNo.ReadOnly = true;
                //txtBranchcode.Enabled = false;
                //txtBranchName.Enabled = false;
                //txtAddress.Enabled = false;
                //txtContNo.Enabled = false;

            }
            else
            {
                ddlFinName.Enabled = false;
                txtSwitchAcct.ReadOnly = true;
                txtLedgerAcct.ReadOnly = true;
                txtName.ReadOnly = true;
                txtCurrency.ReadOnly = true;
                txtSwitchAcct.Enabled = false;
                txtLedgerAcct.Enabled = false;
                txtName.Enabled = false;
                txtCurrency.Enabled = false;
               
            }
        }
        void unlockTextBoxes()
        {
            txtCurrency.ReadOnly = false;
            txtLedgerAcct.ReadOnly = false;
            txtName.ReadOnly = false;
            txtSwitchAcct.ReadOnly = false;
            txtCurrency.Enabled = true;
            txtLedgerAcct.Enabled = true;
            txtName.Enabled = true;
            txtSwitchAcct.Enabled = true;
            if (Session["PFinId"].ToString() == "")
                ddlFinName.Enabled = true;
            else
                ddlFinName.Enabled = false;
        }
        protected void ddlFinName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlFinName.SelectedValue != "0")
            {
                grvBranchDetails.Enabled = true;
                grvBranchDetails.SelectedIndex = -1;
                //objBin.BindEntityForBin(ddlEntityName, ddlFinName.SelectedValue, ScreenName);
            }
            grvBranchDetails.Visible = true;
            objBranch.gridPopulate(grvBranchDetails, ddlFinName.SelectedValue);

        }
        //private void ShowMsg(string Msg)
        //{
        //    lblMsg.Visible = true;
        //    if (Session["Mode"].ToString() == "M")
        //            lblMsg.Text = "Branch Details Saved Sucessfully Yet to Authorize...!";
        //    else if (Session["Mode"].ToString() == "C")
        //    {
        //        if (ddlReason.SelectedValue == "0" && txtRemarks.Text == null)
        //            lblMsg.Text = "Branch Details Authorized Successfully...!";
        //        else
        //            lblMsg.Text = "Branch Details De-Authorized Successfully...!";
        //    }
        //    else if (Session["Mode"].ToString() == "D")
        //    {
        //        if (ddlReason.SelectedValue == "0" && txtRemarks.Text == null)
        //            lblMsg.Text = "Branch Details Saved Successfully...!";
        //        else
        //            lblMsg.Text = "Branch Details Deleted Successfully...!";
        //    }
        //}
        private void ShowMsg(string Msg)
        {
            lblMsg.Visible = true;
            if (Msg.Contains("^")) { lblMsg.ForeColor = System.Drawing.Color.Red; }
            else { lblMsg.ForeColor = System.Drawing.Color.Green; }
            if (Session["Mode"].ToString() == "M")
            {
                lblMsg.Text = Msg.ToString().Replace("^", "");
            }
            else if (Session["Mode"].ToString() == "C")
            {
                if (ddlReason.SelectedValue == "0")
                { lblMsg.Text = Msg.ToString().Replace("^", ""); }
                else
                { lblMsg.Text = Msg.ToString().Replace("^", ""); }
            }
            else
            { lblMsg.Text = Msg.ToString().Replace("^", ""); }
        }
    }
}