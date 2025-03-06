using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;
using System.Drawing;
using System.Data;


namespace StarRecon
{
    public partial class Config_TerminalConfig : System.Web.UI.Page
    {
        private string ScreenName = "Terminal Configuration Page";
        BL_Config_Terminal objTerminal = new BL_Config_Terminal();
        string Msg = string.Empty;
        string CheckOutsource = string.Empty;
        string PageName = "Terminal Configuration Page";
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

                if (!IsPostBack)
                {                   
                    objTerminal.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Terminal Information Page Loaded");
                    string group_type = string.Empty;
                    objTerminal.BindFinancialWithPFinId(ddlFinName, Session["FinID"].ToString(), Session["PFinId"].ToString(), ScreenName, true);
                    objTerminal.BindTerminalFinWithPFinId(ddlFinName, Session["FinID"].ToString(), Session["PFinId"].ToString(), PageName, true);
                    objTerminal.BindBranch(ddlTermBranchName, HttpContext.Current.Session["FinID"].ToString(), PageName);
                    objTerminal.BindTerminalType(ddlTermType, HttpContext.Current.Session["FinID"].ToString(), PageName);                    
                    objTerminal.GridPopulation(grvTerminalID, HttpContext.Current.Session["FinID"].ToString());
                    objTerminal.BindReasonCode(ddlReasonMake, HttpContext.Current.Session["FinId"].ToString(), ScreenName);
                    objTerminal.GridPopulation_Terminal(grvTermID, HttpContext.Current.Session["FinID"].ToString());
                    objTerminal.BindReasonCode(ddlReasonDetail, HttpContext.Current.Session["FinId"].ToString(), ScreenName);
                    BindTerminalType();
                    if (HttpContext.Current.Session["MODE"].ToString() == "C")
                    {
                        //=====Terminal Make Configuration=========
                        btnNew.Visible = false;
                        btnEdit.Visible = false;
                        btnSave.Visible = true;
                        btnDelete.Visible = true;
                        btnDelete.Enabled = true;
                        btnDelete.Text = "De-Authorize";
                        // btnCancel.Text = "De-Authorize";
                        btnCancel.Visible = false;
                        btnSave.Text = "Authorize";
                        txtFinIDMake.Enabled = false;
                        txtTerminalName.Enabled = false;
                        txtTerminalDesc.Enabled = false;
                        ddlDeviceType.Enabled = false;



                        //=====Terminal Detail Configuration==========
                        btnNewTC.Visible = false;
                        btnEditTC.Visible = false;
                        btnSaveTC.Visible = true;
                        btnDeleteTC.Visible = true;
                        //btnCancelTC.Text = "De-Authorize";
                        btnCancelTC.Visible = false;
                        btnDeleteTC.Enabled = true;
                        btnDeleteTC.Text = "De-Authorize";
                        btnSaveTC.Text = "Authorize";
                        btnSave.Visible = true;
                        btnSave.Enabled = true;
                        txtFinIDDetail.Enabled = false;
                        ddlFinName.Enabled = false;
                        txtTermSno.Enabled = false;
                        txtTermName.Enabled = false;
                        txtTermID.Enabled = false;
                        txtTermAcct.Enabled = false;
                        txtTermLoc.Enabled = false;
                        ddlTermBranchName.Enabled = false;
                        ddlTermType.Enabled = false;

                        lblReasonDetail.Visible = false;
                        ddlReasonDetail.Visible = false;
                        lblReasonDetail.Visible = false;
                        txtRemarksDetail.Visible = false;

                        lblFinIDDetail.Visible = false;
                        txtFinIDDetail.Visible = false;
                        lblFinIDMake.Visible = false;
                        txtFinIDMake.Visible = false;
                        lblReasonMake.Visible = false;
                        ddlReasonMake.Visible = false;
                        lblReasonMake.Visible = false;
                        txtRemarksMake.Visible = false;
                        lblRemarksDetail.Visible = false;
                        txtRemarksDetail.Visible = false;
                        lblReasonDetail.Visible = false;
                        ddlReasonDetail.Visible = false;
                        rblSelectProcess.Enabled = false;
                        ddlNoOfCassette.Enabled = false;
                        ddlCassette1.Enabled = false;
                        ddlCassette2.Enabled = false;
                        ddlCassette3.Enabled = false;
                        ddlCassette4.Enabled = false;
                        Dropoutsource.Enabled = false;
                        RadioOutsource.Enabled = false;
                        ddlterminaltype.Enabled = false;
                        //RadioTerminal.Enabled = false;

                    }

                    else
                    {



                        btnNew.Visible = true;
                        btnEdit.Visible = false;
                        btnSave.Visible = false;
                        btnSave.Enabled = true;
                        btnDelete.Visible = false;
                        txtFinIDMake.Enabled = false;
                        txtTerminalName.Enabled = false;
                        txtTerminalDesc.Enabled = false;
                        ddlDeviceType.Enabled = false;
                        grvTerminalID.Visible = true;
                        grvTerminalID.Enabled = true;


                        //=====Terminal Detail Configuration==========
                        btnNewTC.Visible = true;
                        btnEditTC.Visible = false;
                        btnSaveTC.Visible = false;
                        btnDeleteTC.Visible = false;
                        txtFinIDDetail.Enabled = false;
                        ddlFinName.Enabled = false;
                        txtTermSno.Enabled = false;
                        txtTermName.Enabled = false;
                        txtTermID.Enabled = false;
                        txtTermAcct.Enabled = false;
                        txtTermLoc.Enabled = false;
                        ddlTermBranchName.Enabled = false;
                        ddlTermType.Enabled = false;


                        lblReasonDetail.Visible = false;
                        ddlReasonDetail.Visible = false;
                        lblRemarksDetail.Visible = false;
                        txtRemarksDetail.Visible = false;

                        lblFinIDMake.Visible = false;
                        txtFinIDMake.Visible = false;
                        lblReasonMake.Visible = false;
                        ddlReasonMake.Visible = false;
                        lblRemarksMake.Visible = false;
                        txtRemarksMake.Visible = false;

                        lblFinIDDetail.Visible = false;
                        txtFinIDDetail.Visible = false;
                        lblReasonDetail.Visible = false;
                        ddlReasonDetail.Visible = false;
                        txtRemarksDetail.Visible = false;
                        lblRemarksDetail.Visible = false;
                        ddlNoOfCassette.Enabled = false;
                        ddlCassette1.Enabled = false;
                        ddlCassette2.Enabled = false;
                        ddlCassette3.Enabled = false;
                        ddlCassette4.Enabled = false;
                        Label12.Visible = false;
                        Dropoutsource.Visible = false;
                        Dropoutsource.Enabled = false;
                        RadioOutsource.Enabled = false;
                        ddlterminaltype.Enabled = false;
                        //RadioTerminal.Enabled = false;
                    }
                }

            }


            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objTerminal.Write("ExConfig -Exception: " + ex.Message, Session["LogFileName"].ToString());

                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                    //lblTerminalVal.Text = ex.Message;
                }
            }
        }
        protected void ddlFinName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlFinName.SelectedValue != "0")
            {
                grvTermID.Enabled = true;
                grvTermID.SelectedIndex = -1;
                //objBin.BindEntityForBin(ddlEntityName, ddlFinName.SelectedValue, ScreenName);
            }
            grvTermID.Visible = true;
            objTerminal.GridPopulation_Terminal(grvTermID, ddlFinName.SelectedValue);
            BindddlCassette();
            BindOutsource();
            BindTerminalType();

        }

        protected void ddlDeviceType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlDeviceType.SelectedValue != "0")
            {
                btnNew.Visible = false;
                btnSave.Visible = true;
                btnSave.Enabled = true;
            }
        }

        void lockTextBoxes()
        {


            if (Session["Mode"].ToString() == "M")
            {
                btnNew.Visible = true;
                btnNew.Enabled = true;
                btnEdit.Visible = false;
                btnSave.Visible = false;
                btnDelete.Visible = false;
            }
            else if (Session["Mode"].ToString() == "C")
            {
                btnSave.Visible = true;
                btnDelete.Visible = true;
                btnSave.Text = "Authorize";
                btnDelete.Text = "De-Authorize";
                btnNew.Visible = false;
                btnEdit.Visible = false;
                ddlFinName.Enabled = true;
                btnCancel.Visible = false;


            }
            else
            {
                btnEdit.Visible = false;
                btnDelete.Visible = false;
                btnSave.Visible = false;
 
            }
            ddlFinName.Enabled = false;
         
        }
      

        void unlockTextBoxes()
        {
            txtTerminalName.ReadOnly = false;
            txtTerminalDesc.ReadOnly = false;
            txtTerminalName.Enabled = true;
            txtTerminalDesc.Enabled = true;
            ddlDeviceType.Enabled = true;
            lblReasonMake.Visible = false;
            ddlReasonMake.Visible = false;
            lblRemarksMake.Visible = false;
            txtRemarksMake.Visible = false;

        }
        void lockTerminalTextBoxes()
        {
            ddlFinName.Enabled = false;
            txtTermName.ReadOnly = true;
            txtTermID.ReadOnly = true;
            txtTermLoc.ReadOnly = true;
            txtTermAcct.ReadOnly = true;
            ddlTermBranchName.Enabled = false;
            ddlTermType.Enabled = false;
            txtCashLiveDate.ReadOnly = true;
            ddlGroupName.Enabled = false;
            ddlRegion.Enabled = false;
            ddlAgent.Enabled = false;
            rblSelectProcess.Enabled = false;
            //================================================AAAA=======================
            ddlNoOfCassette.Enabled = false;
            ddlCassette1.Enabled = false;
            ddlCassette2.Enabled = false;
            ddlCassette3.Enabled = false;
            ddlCassette4.Enabled = false;
            Dropoutsource.Enabled = false;
            RadioOutsource.Enabled = false;
            ddlterminaltype.Enabled = false;
            //RadioTerminal.Enabled = false;
            txtTermName.Enabled = false;
            txtTermID.Enabled = false;
            txtTermAcct.Enabled = false;
            txtTermLoc.Enabled = false;
            txtCashLiveDate.Enabled = false;

            lblReasonDetail.Visible = false;
            ddlReasonDetail.Visible = false;
            lblRemarksDetail.Visible = false;
            txtRemarksDetail.Visible = false;
            ViewState["Save_Flag"] = "Update";
        }
        void unlockTerminalTextBoxes()
        {
            ddlFinName.Enabled = true;
            txtTermName.ReadOnly = false;
            txtTermID.ReadOnly = false;
            txtTermLoc.ReadOnly = false;
            txtTermAcct.ReadOnly = false;
            ddlTermBranchName.Enabled = true;
            ddlTermType.Enabled = true;
            txtCashLiveDate.ReadOnly = false;
            txtCashLiveDate.ReadOnly = false;

            txtTermName.Enabled = true;
            txtTermID.Enabled = true;
            txtTermAcct.Enabled = true;
            txtTermLoc.Enabled = true;
            txtCashLiveDate.Enabled = true;

            ddlGroupName.Enabled = true;
            ddlRegion.Enabled = true;
            ddlAgent.Enabled = true;
            rblSelectProcess.Enabled = true;
            ddlNoOfCassette.Enabled = true;
            ddlCassette1.Enabled = true;
            ddlCassette2.Enabled = true;
            ddlCassette3.Enabled = true;
            ddlCassette4.Enabled = true;
            Dropoutsource.Enabled = true;
            RadioOutsource.Enabled = true;
            ddlterminaltype.Enabled = false;
            //RadioTerminal.Enabled = true;
            lblReasonDetail.Visible = false;
            ddlReasonDetail.Visible = false;
            lblRemarksDetail.Visible = false;
            txtRemarksDetail.Visible = false;
        }
        public void Enable()
        {
            ddlFinName.Enabled = true;
            btnNew.Enabled = true;
            btnSave.Enabled = false;
            btnEdit.Enabled = false;
            btnDelete.Enabled = false;
        }
        public void Disable()
        {
            ddlFinName.Enabled = true;
            btnNew.Enabled = false;
            btnSave.Enabled = true;
            btnEdit.Enabled = false;
            btnDelete.Enabled = false;
        }
        public void ClearAll()
        {
            lockTextBoxes();
            objTerminal.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());
            if (HttpContext.Current.Session["MODE"].ToString() == "C")
            {
                //==========Terminal Make Details===============
                unlockTextBoxes();
                txtFinIDMake.Text = string.Empty;
                txtTerminalName.Text = string.Empty;
                txtTerminalDesc.Text = string.Empty;
                ddlDeviceType.SelectedIndex = -1;
                lblFinIDMake.Visible = false;
                txtFinIDMake.Visible = false;
                btnNew.Visible = false;
                btnEdit.Visible = false;
                btnSave.Visible = true;
                btnDelete.Visible = false;
                btnSave.Text = "Authorize";
                btnSave.Enabled = false;

                txtTerminalName.Enabled = false;
                txtTerminalDesc.Enabled = false;
                ddlDeviceType.Enabled = false;
                grvTerminalID.Enabled = true;
                grvTerminalID.SelectedIndex = -1;
                txtTerminalName.Enabled = false;
                txtTerminalDesc.Enabled = false;
                ddlDeviceType.Enabled = false;
                txtTerminalName.Enabled = false;
                txtTerminalDesc.Enabled = false;
                ddlDeviceType.Enabled = false;
                //-------------------------------
                //btnNew.Visible = true;
                btnEdit.Visible = false;
                btnSave.Visible = false;
                btnDelete.Visible = false;

                txtTerminalName.Text = "";
                txtTerminalDesc.Text = "";
                ddlDeviceType.SelectedIndex = -1;
                ddlReasonMake.SelectedIndex = -1;
                txtRemarksMake.Text = string.Empty;

                grvTerminalID.Enabled = true;
                grvTerminalID.SelectedIndex = -1;
                
            }
            else if (HttpContext.Current.Session["MODE"].ToString() == "D")
            {
                //==========Terminal Make Details===============
                txtTerminalName.Focus();
                txtFinIDMake.Text = string.Empty;
                txtTerminalName.Text = string.Empty;
                txtTerminalDesc.Text = string.Empty;
                ddlDeviceType.SelectedIndex = -1;
                lblFinIDMake.Visible = false;
                txtFinIDMake.Visible = false;
                grvTerminalID.Enabled = true;
                grvTerminalID.SelectedIndex = -1;
                btnNew.Visible = true;
                btnEdit.Visible = false;
                btnSave.Visible = false;
                btnDelete.Visible = false;
                //-------------------------------------------------
                btnNew.Visible = true;
                btnEdit.Visible = false;
                btnSave.Visible = false;
                btnDelete.Visible = false;

                txtTerminalName.Text = "";
                txtTerminalDesc.Text = "";
                ddlDeviceType.SelectedIndex = -1;

                grvTerminalID.Enabled = true;
                grvTerminalID.SelectedIndex = -1;
            }
            else
            {
                txtTerminalName.Focus();
                txtFinIDMake.Text = string.Empty;
                txtTerminalName.Text = string.Empty;
                txtTerminalDesc.Text = string.Empty;
                ddlDeviceType.SelectedIndex = -1;
                lblFinIDMake.Visible = false;
                txtFinIDMake.Visible = false;
                grvTerminalID.Enabled = true;
                grvTerminalID.SelectedIndex = -1;
                btnNew.Visible = true;
                btnEdit.Visible = false;
                btnSave.Visible = false;
                btnDelete.Visible = false;
                //-------------------------------------------------------
                btnNew.Visible = true;
                btnEdit.Visible = false;
                btnSave.Visible = false;
                btnDelete.Visible = false;

                txtTerminalName.Text = "";
                txtTerminalDesc.Text = "";
                ddlDeviceType.SelectedIndex = -1;

                grvTerminalID.Enabled = true;
                grvTerminalID.SelectedIndex = -1;
            }
        }
        private void clearAllTerminal()
        {
            lockTerminalTextBoxes();
            objTerminal.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());
            if (HttpContext.Current.Session["MODE"].ToString() == "C")
            {
                //==============Terminal Detail============ 
                txtFinIDDetail.Text = string.Empty;
                ddlFinName.SelectedIndex = -1;
                txtTermSno.Text = string.Empty;
                txtTermName.Text = string.Empty;
                txtTermID.Text = string.Empty;
                txtTermAcct.Text = string.Empty;
                txtTermLoc.Text = string.Empty;
                ddlTermBranchName.SelectedIndex = -1;
                ddlTermType.SelectedIndex = -1;
                txtCashLiveDate.Text = string.Empty;
                rblSelectProcess.Enabled = false;
                ddlGroupName.SelectedIndex = -1;
                ddlRegion.SelectedIndex = -1;
                ddlAgent.SelectedIndex = -1;
                ddlNoOfCassette.SelectedIndex = -1;
                ddlCassette1.SelectedIndex = -1;
                ddlCassette2.SelectedIndex = -1;
                ddlCassette3.SelectedIndex = -1;
                ddlCassette4.SelectedIndex = -1;
                Dropoutsource.SelectedIndex = -1;
                RadioOutsource.Enabled = false;
                ddlterminaltype.Enabled = false;
                //RadioTerminal.Enabled = false;
                lblFinIDDetail.Visible = false;
                txtFinIDDetail.Visible = false;
                btnNewTC.Visible = false;
                btnEditTC.Visible = false;
                btnSaveTC.Visible = true;
                btnDeleteTC.Visible = false;
                btnSaveTC.Text = "Authorize";
                btnSaveTC.Enabled = false;
                btnCancelTC.Visible = true;
                btnCancelTC.Text = "Cancel";
                btnCancelTC.Enabled = false;
                grvTermID.Enabled = false;
                grvTerminalID.SelectedIndex = -1;
                grvTermID.SelectedIndex = -1;
                //---------------------------------------------------------------

                ddlFinName.Focus();
                ddlFinName.SelectedIndex = -1;

                btnNewTC.Visible = true;
                btnEditTC.Visible = false;
                btnSaveTC.Visible = false;
                btnDeleteTC.Visible = false;

                txtTermSno.Text = "";
                txtTermID.Text = "";
                txtTermLoc.Text = "";
                txtTermAcct.Text = "";
                txtTermName.Text = "";
                ddlTermBranchName.SelectedIndex = -1;
                ddlTermType.SelectedIndex = -1;
                txtCashLiveDate.Text = "";

                ddlGroupName.SelectedIndex = -1;
                ddlRegion.SelectedIndex = -1;
                ddlAgent.SelectedIndex = -1;

                rblSelectProcess.SelectedIndex = -1;
                rblSelectProcess.Enabled = false;

                grvTermID.Enabled = true;
                grvTermID.SelectedIndex = -1;

                ddlterminaltype.SelectedIndex = -1;
                Dropoutsource.SelectedIndex = -1;
                RadioOutsource.ClearSelection();
                Label12.Visible = false;
                Dropoutsource.Visible = false;
            }
            else if (HttpContext.Current.Session["MODE"].ToString() == "D")
            {
                //==============Terminal Detail============ 
                txtTermSno.Focus();
                txtFinIDDetail.Text = string.Empty;
                ddlFinName.SelectedIndex = -1;
                txtTermSno.Text = string.Empty;
                txtTermName.Text = string.Empty;
                txtTermID.Text = string.Empty;
                txtTermAcct.Text = string.Empty;
                txtTermLoc.Text = string.Empty;
                ddlTermBranchName.SelectedIndex = -1;
                ddlTermType.SelectedIndex = -1;
                txtCashLiveDate.Text = string.Empty;
                rblSelectProcess.Enabled = false;
                ddlGroupName.SelectedIndex = -1;
                ddlRegion.SelectedIndex = -1;
                ddlAgent.SelectedIndex = -1;
                ddlNoOfCassette.SelectedIndex = -1;
                ddlCassette1.SelectedIndex = -1;
                ddlCassette2.SelectedIndex = -1;
                ddlCassette3.SelectedIndex = -1;
                ddlCassette4.SelectedIndex = -1;
                lblFinIDDetail.Visible = false;
                txtFinIDDetail.Visible = false;
                btnNewTC.Visible = false;
                btnEditTC.Visible = false;
                btnSaveTC.Visible = true;
                btnDeleteTC.Visible = false;

                btnCancelTC.Visible = true;

                grvTermID.Enabled = true;
                grvTermID.SelectedIndex = -1;
                //-------------------------------------------------------------
                ddlFinName.Focus();
                ddlFinName.SelectedIndex = -1;

                btnNewTC.Visible = true;
                btnNewTC.Enabled = true;
                btnEditTC.Visible = false;
                btnSaveTC.Visible = false;
                btnDeleteTC.Visible = false;

                txtTermSno.Text = "";
                txtTermID.Text = "";
                txtTermLoc.Text = "";
                txtTermAcct.Text = "";
                txtTermName.Text = "";
                ddlTermBranchName.SelectedIndex = -1;
                ddlTermType.SelectedIndex = -1;
                txtCashLiveDate.Text = "";

                ddlGroupName.SelectedIndex = -1;
                ddlRegion.SelectedIndex = -1;
                ddlAgent.SelectedIndex = -1;
                Dropoutsource.SelectedIndex = -1;
                Label12.Visible = false;
                Dropoutsource.Visible = false;
                rblSelectProcess.SelectedIndex = -1;
                rblSelectProcess.Enabled = false;

                grvTermID.Enabled = true;
                grvTermID.SelectedIndex = -1;
                ddlterminaltype.SelectedIndex = -1;
                RadioOutsource.ClearSelection();




            }
            else
            {

                txtTermSno.Focus();
                txtFinIDDetail.Text = string.Empty;
                ddlFinName.SelectedIndex = -1;
                txtTermSno.Text = string.Empty;
                txtTermName.Text = string.Empty;
                txtTermID.Text = string.Empty;
                txtTermAcct.Text = string.Empty;
                txtTermLoc.Text = string.Empty;
                ddlTermBranchName.SelectedIndex = -1;
                ddlTermType.SelectedIndex = -1;
                txtCashLiveDate.Text = string.Empty;
                rblSelectProcess.Enabled = false;
                ddlGroupName.SelectedIndex = -1;
                ddlRegion.SelectedIndex = -1;
                ddlAgent.SelectedIndex = -1;
                ddlNoOfCassette.SelectedIndex = -1;
                ddlCassette1.SelectedIndex = -1;
                ddlCassette2.SelectedIndex = -1;
                ddlCassette3.SelectedIndex = -1;
                ddlCassette4.SelectedIndex = -1;
                lblFinIDDetail.Visible = false;
                txtFinIDDetail.Visible = false;
                btnNewTC.Visible = false;
                btnEditTC.Visible = false;
                btnSaveTC.Visible = true;
                btnDeleteTC.Visible = false;

                btnCancelTC.Visible = true;

                grvTermID.Enabled = true;
                grvTermID.SelectedIndex = -1;
                //-----------------------------------------------------------------


                ddlFinName.Focus();
                ddlFinName.SelectedIndex = -1;

                btnNewTC.Visible = true;
                btnEditTC.Visible = false;
                btnSaveTC.Visible = false;
                btnDeleteTC.Visible = false;

                txtTermSno.Text = "";
                txtTermID.Text = "";
                txtTermLoc.Text = "";
                txtTermAcct.Text = "";
                txtTermName.Text = "";
                ddlTermBranchName.SelectedIndex = -1;
                ddlTermType.SelectedIndex = -1;
                txtCashLiveDate.Text = "";
                
                ddlGroupName.SelectedIndex = -1;
                ddlRegion.SelectedIndex = -1;
                ddlAgent.SelectedIndex = -1;

                rblSelectProcess.SelectedIndex = -1;
                rblSelectProcess.Enabled = false;

                grvTermID.Enabled = true;
                grvTermID.SelectedIndex = -1;
                ddlterminaltype.SelectedIndex = -1;
                Dropoutsource.SelectedIndex = -1;
                RadioOutsource.ClearSelection();
                Label12.Visible = false;
                Dropoutsource.Visible = false;
                
            }
        }
        protected void rblSelectProcess_OnTextChanged(object sender, EventArgs e)
        {
            if ((rblSelectProcess.SelectedItem.ToString() == "YES") || (rblSelectProcess.SelectedItem.ToString() == "Yes"))
            {
                ddlGroupName.Enabled = false;
                ddlRegion.Enabled = false;
                ddlAgent.Enabled = false;
                ddlNoOfCassette.Enabled = true;
                ddlCassette1.Enabled = true;
                ddlCassette2.Enabled = true;
                ddlCassette3.Enabled = true;
                ddlCassette4.Enabled = true;
            }
            else
            {
                ddlGroupName.SelectedIndex = -1;
                ddlRegion.SelectedIndex = -1;
                ddlAgent.SelectedIndex = -1;
                ddlNoOfCassette.SelectedIndex = -1;
                ddlCassette1.SelectedIndex = -1;
                ddlCassette2.SelectedIndex = -1;
                ddlCassette3.SelectedIndex = -1;
                ddlCassette4.SelectedIndex = -1;

                ddlGroupName.Enabled = false;
                ddlRegion.Enabled = false;
                ddlAgent.Enabled = false;
                ddlNoOfCassette.Enabled = false;
                ddlCassette1.Enabled = false;
                ddlCassette2.Enabled = false;
                ddlCassette3.Enabled = false;
                ddlCassette4.Enabled = false;
            }
        }
        private void ShowMsg(string Msg)
        {
            lblTerminalVal.Visible = true;
            lblTerminalVal.Visible = true;
            if (Msg.Contains("^")) { lblTerminalVal.ForeColor = System.Drawing.Color.Red; }
            else { lblTerminalVal.ForeColor = System.Drawing.Color.Green; }
            if (Session["Mode"].ToString() == "M")
            {
                lblTerminalVal.Text = Msg.ToString().Replace("^", "");
            }
            else if (Session["Mode"].ToString() == "C")
            {
                if (ddlReasonMake.SelectedValue == "0")
                { lblTerminalVal.Text = Msg.ToString().Replace("^", ""); }
                else
                { lblTerminalVal.Text = Msg.ToString().Replace("^", ""); }
            }
            else
            { lblTerminalVal.Text = Msg.ToString().Replace("^", ""); }
        }       
        protected void btnNew_Click(object sender, EventArgs e)
        {
            objTerminal.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Terminal Make Information adding");
            ClearAll();
            unlockTextBoxes();
            txtTerminalName.Focus();

            txtTerminalName.Enabled = true;
            grvTerminalID.Enabled = false;
            lblReasonMake.Visible = false;
            ddlReasonMake.Visible = false;
            lblRemarksMake.Visible = false;
            txtRemarksMake.Visible = false;
            //ViewState["Save_Flag"] = "";
            btnNew.Visible = false;
            btnEdit.Visible = false;
            btnSave.Visible = true;
            btnSave.Enabled = true;
            btnDelete.Visible = false;
            btnCancel.Enabled = true;

           btnSave.Text = "Save";
            lblTerminalVal.Text = string.Empty;           
            ViewState["Save_Flag"] = "Insert";

            objTerminal.Write("Call the Save_Flag assign value of ViewState in Add Button,", Session["LogFileName"].ToString());
        }
        protected void btnNewTC_Click(object sender, EventArgs e)
        {
            objTerminal.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Terminal Information adding");
            clearAllTerminal();
            unlockTerminalTextBoxes();
            ddlFinName.Focus();
            lblReasonDetail.Visible = false;
            ddlReasonDetail.Visible = false;
            lblRemarksDetail.Visible = false;
            txtRemarksDetail.Visible = false;
            ViewState["Save_Flag"] = "Insert";
            btnNewTC.Visible = false;
            ddlNoOfCassette.Enabled = true;
            ddlCassette1.Enabled = true;
            ddlCassette2.Enabled = true;
            ddlCassette3.Enabled = true;
            ddlCassette4.Enabled = true;
            Dropoutsource.Enabled = true;
            RadioOutsource.Enabled = true;
            ddlterminaltype.Enabled = true;         
            rblSelectProcess.Enabled = false;
            btnEditTC.Visible = false;
            btnSaveTC.Visible = true;
            btnSaveTC.Enabled = true;
            btnDeleteTC.Visible = false;
            ddlAgent.Enabled = false;
            ddlRegion.Enabled = false;
            ddlGroupName.Enabled = false;
            BindOutsource();
            BindTerminalType();
            txtCashLiveDate.Text = Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yyyy");
            rblSelectProcess.SelectedIndex = 0;
            lblTerminalVal.Text = string.Empty;            

        }
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            objTerminal.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Terminal Make Information Editing");
            unlockTextBoxes();
            grvTerminalID.Enabled = false;
            //ViewState["Save_Flag"] = "";
            btnNew.Visible = false;
            btnDelete.Visible = false;
            btnEdit.Visible = false;
            btnSave.Text = "Update";
            btnSave.Visible = true;
            btnCancel.Enabled = true;
            txtTerminalName.Enabled = true;
            txtTerminalDesc.Enabled = true;
            //ViewState["Save_Flag"] = "Update";
            ViewState["Save_FlagFin"] = 2;
            objTerminal.Write("Call the Save_Flag assign value of ViewState in Edit Button,", Session["LogFileName"].ToString());
        }
        protected void btnEditTC_Click(object sender, EventArgs e)
        {
            objTerminal.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Terminal Information editing");
            unlockTerminalTextBoxes();
            //ViewState["Save_Flag"] = "";
            btnNewTC.Visible = false;
            btnDeleteTC.Visible = false;
            btnEditTC.Visible = false;
            btnSaveTC.Visible = true;
            btnSaveTC.Enabled = true;
            btnCancel.Enabled = true;
            txtTermID.ReadOnly = true;
            ddlFinName.Enabled = true;
            ddlTermType.Enabled = true;
            txtTermName.Enabled = true;
            ddlNoOfCassette.Enabled = true;
            ddlCassette1.Enabled = true;
            ddlCassette2.Enabled = true;
            ddlCassette3.Enabled = true;
            ddlCassette4.Enabled = true;
            Dropoutsource.Enabled = true;
            RadioOutsource.Enabled = true;
            ddlterminaltype.Enabled = true;
            //RadioTerminal.Enabled = true;
            rblSelectProcess.Enabled = false;
            ddlAgent.Enabled = false;
            ddlRegion.Enabled = false;
            ddlGroupName.Enabled = false;
            // ViewState["Save_Flag"] = "Update";
            ViewState["Save_FlagFin"] = 2;
        }


        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                objTerminal.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Terminal Make Information Saving");
                if (Session["Mode"].ToString() == "M")
                {
                    if (ViewState["Save_Flag"].ToString() == "Insert")
                    {
                        if (!objTerminal.checkTerminalConfig(HttpContext.Current.Session["FinID"].ToString(), txtTerminalName.Text))
                        {
                            ShowMsg(objTerminal.ManipulateTerminalConfiguration(HttpContext.Current.Session["FinID"].ToString(), txtTerminalName.Text, txtTerminalDesc.Text, ddlDeviceType.SelectedValue, "Insert", "", "P", string.Empty, string.Empty));
                            objTerminal.GridPopulation(grvTerminalID, HttpContext.Current.Session["FinID"].ToString());
                           
                            grvTerminalID.Enabled = true;
                            grvTerminalID.Visible = true;
                            txtTerminalName.Enabled = false;
                            txtTerminalDesc.Enabled = false;
                            ddlDeviceType.Enabled = false;

                        }
                        else
                        {
                            lblTerminalVal.Visible = true;
                            lblTerminalVal.Text = "TerminalMake  Details Already Exist";
                            lblTerminalVal.ForeColor = Color.Red;
                            txtTerminalName.Enabled = false;
                            txtTerminalDesc.Enabled = false;
                            ddlDeviceType.Enabled = false;
                        }
                    }

                    else
                    {
                        ShowMsg(objTerminal.ManipulateTerminalConfiguration(HttpContext.Current.Session["FinID"].ToString(), txtTerminalName.Text, txtTerminalDesc.Text, ddlDeviceType.SelectedValue, "Update", ViewState["KeyValue"].ToString(), "P", string.Empty, string.Empty));
                        objTerminal.GridPopulation(grvTerminalID, HttpContext.Current.Session["FinID"].ToString());
                        
                        txtTerminalName.Enabled = false;
                        txtTerminalDesc.Enabled = false;
                        ddlDeviceType.Enabled = false;
                    }
                }

                else if (Session["Mode"].ToString() == "D")
                {
                    if (ViewState["Save_Flag"].ToString() == "Insert")
                    {
                        if (!objTerminal.checkTerminalConfig(HttpContext.Current.Session["FinID"].ToString(), txtTerminalName.Text))
                        {
                            ShowMsg(objTerminal.ManipulateTerminalConfiguration(HttpContext.Current.Session["FinID"].ToString(), txtTerminalName.Text, txtTerminalDesc.Text, ddlDeviceType.SelectedValue, "Insert", "", "A", string.Empty, string.Empty));
                            objTerminal.GridPopulation(grvTerminalID, HttpContext.Current.Session["FinID"].ToString());

                           
                            grvTerminalID.Enabled = true;
                            grvTerminalID.Visible = true;
                            btnNew.Visible = true;
                            btnSave.Visible = false;
                            btnCancel.Visible = true;
                            ddlDeviceType.Enabled = false;
                            txtTerminalName.Enabled = false;
                            txtTerminalDesc.Enabled = false;

                        }
                        else
                        {
                            lblTerminalVal.Visible = true;
                            lblTerminalVal.Text = "TerminalMake  Details Already Exist";
                            lblTerminalVal.ForeColor = Color.Red;
                            ddlDeviceType.Enabled = false;
                            txtTerminalName.Enabled = false;
                            txtTerminalDesc.Enabled = false;
                        }
                    }

                    else
                    {
                        ShowMsg(objTerminal.ManipulateTerminalConfiguration(HttpContext.Current.Session["FinID"].ToString(), txtTerminalName.Text, txtTerminalDesc.Text, ddlDeviceType.SelectedValue, "Update", ViewState["KeyValue"].ToString(), "A", string.Empty, string.Empty));
                        objTerminal.GridPopulation(grvTerminalID, HttpContext.Current.Session["FinID"].ToString());

                        
                        txtTerminalDesc.Text = string.Empty;
                        txtTerminalName.Text = string.Empty;
                        btnNew.Visible = true;
                        btnSave.Visible = false;
                        btnCancel.Visible = true;
                        btnEdit.Visible = false;
                        btnDelete.Visible = false;
                        ddlDeviceType.Enabled = false;
                        txtTerminalName.Enabled = false;
                        txtTerminalDesc.Enabled = false;
                    }
                }
                else if (Session["Mode"].ToString() == "C")
                {
                    if (ViewState["DelFlag"].ToString() == "P")
                    {
                        ShowMsg(objTerminal.ManipulateTerminalConfiguration(string.Empty, txtTerminalName.Text, txtTerminalDesc.Text,ddlDeviceType.SelectedValue, "Delete", ViewState["KeyValue"].ToString(), "A", ddlReasonMake.SelectedValue.ToString(), txtRemarksMake.Text.Trim()));
                        objTerminal.GridPopulation(grvTerminalID, HttpContext.Current.Session["FinID"].ToString());
                        btnNew.Visible = false;
                    }
                    else
                    {
                        ShowMsg(objTerminal.ManipulateTerminalConfiguration(string.Empty, txtTerminalName.Text, txtTerminalDesc.Text, ddlDeviceType.SelectedValue, "Update", ViewState["KeyValue"].ToString(), "A", ddlReasonMake.SelectedValue.ToString(), txtRemarksMake.Text.Trim()));
                        objTerminal.GridPopulation(grvTerminalID, HttpContext.Current.Session["FinID"].ToString());
                        btnNew.Visible = false;
                    }
                }
                else
                {
                    ShowMsg(objTerminal.ManipulateTerminalConfiguration(string.Empty, txtTerminalName.Text, txtTerminalDesc.Text, ddlDeviceType.SelectedValue, "Update", ViewState["KeyValue"].ToString(), "A", ddlReasonMake.SelectedValue.ToString(), txtRemarksMake.Text.Trim()));
                    objTerminal.GridPopulation(grvTerminalID, HttpContext.Current.Session["FinID"].ToString());
                }
                objTerminal.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Terminal Make Information Saved Successfully");
                ClearAll();
               
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }


        protected void btnSaveTC_Click(object sender, EventArgs e)
        {

            try
            {

                if (RadioOutsource.SelectedIndex == -1)
                {
                    lblTerminalVal.Visible = true;
                    lblTerminalVal.Text = "Please Check Outsource";
                    lblTerminalVal.ForeColor = Color.Red;
                }
                else if (RadioOutsource.SelectedItem.Text == "YES")
                {
                    lblTerminalVal.Text = "";
                    if (Dropoutsource.SelectedItem.Text == "--Select--")
                    {
                        CheckOutsource = "NOTINSERT";
                        lblTerminalVal.Visible = true;
                        lblTerminalVal.Text = "Please Select Outsource";
                        lblTerminalVal.ForeColor = Color.Red;
                    }
                    else
                    {
                        lblTerminalVal.Text = ""; 
                        CheckOutsource = "INSERT";
                    } 

                }
                else if (RadioOutsource.SelectedItem.Text == "NO")
                {
                    CheckOutsource = "INSERT";
                    Dropoutsource.Text = "0";
                }
                if(CheckOutsource == "INSERT") 
                {
                    lblTerminalVal.Text = "";
                    if (RadioOutsource.SelectedItem.Text == "YES")
                    {

                    }
                    else
                    {
                        Dropoutsource.SelectedValue = "0";
                    }
                    objTerminal.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Terminal Information Saving");
                    if (Session["Mode"].ToString() == "M")
                    {
                        if (ViewState["Save_Flag"].ToString() == "Insert")
                        {
                            if (!objTerminal.checkTerminalDetailConfig(HttpContext.Current.Session["FinID"].ToString(), txtTermName.Text, txtTerminalName.Text, txtTermAcct.Text))
                            {
                                ShowMsg(objTerminal.ManipulateTerminalDetailConfiguration(ddlFinName.SelectedValue.ToString(), txtTermName.Text.Trim(), txtTermID.Text.Trim(), txtTermAcct.Text.Trim(), txtTermLoc.Text.Trim(), ddlTermBranchName.SelectedValue, ddlTermType.SelectedItem.ToString(), txtCashLiveDate.Text, "", "", "", ddlNoOfCassette.SelectedItem.ToString(), ddlCassette1.SelectedItem.Text, ddlCassette2.SelectedItem.Text, ddlCassette3.SelectedItem.Text, ddlCassette4.SelectedItem.Text, "Insert", "", "P", string.Empty, string.Empty, RadioOutsource.SelectedItem.Text, ddlterminaltype.SelectedItem.Text, Dropoutsource.SelectedValue));
                                objTerminal.GridPopulation_Terminal(grvTermID, ddlFinName.SelectedValue.ToString());
                                ddlRegion.Enabled = false;
                                ddlGroupName.Enabled = false;
                                ddlAgent.Enabled = false;

                                btnNewTC.Visible = true;
                                btnNewTC.Enabled = true;
                                btnEditTC.Visible = false;
                                btnSaveTC.Visible = false;
                                btnDeleteTC.Visible = false;
                                txtFinIDDetail.Enabled = false;
                                ddlFinName.Enabled = false;
                                txtTermSno.Enabled = false;
                                txtTermName.Enabled = false;
                                txtTermID.Enabled = false;
                                txtTermAcct.Enabled = false;
                                txtTermLoc.Enabled = false;
                                ddlTermBranchName.Enabled = false;
                                ddlTermType.Enabled = false;
                                txtCashLiveDate.Enabled = false;
                                rblSelectProcess.Enabled = false;
                                ddlGroupName.Enabled = false;
                                ddlRegion.Enabled = false;
                                ddlAgent.Enabled = false;
                                ddlNoOfCassette.Enabled = false;
                                ddlCassette1.Enabled = false;
                                ddlCassette2.Enabled = false;
                                ddlCassette3.Enabled = false;
                                ddlCassette4.Enabled = false;
                                Dropoutsource.Enabled = false;
                                RadioOutsource.Enabled = false;
                                ddlterminaltype.Enabled = true;
                                //RadioTerminal.Enabled = false;
                                lblReasonDetail.Visible = false;
                                ddlReasonDetail.Visible = false;
                                lblRemarksDetail.Visible = false;
                                txtRemarksDetail.Visible = false;
                                clearAllTerminal();


                            }
                            else
                            {
                                lblTerminalVal.Visible = true;
                                lblTerminalVal.Text = "Treminal Details already exist";
                                lblTerminalVal.ForeColor = Color.Red;
                            }
                        }
                        else
                        {
                            ShowMsg(objTerminal.ManipulateTerminalDetailConfiguration(ddlFinName.SelectedValue.ToString(), txtTermName.Text.Trim(), txtTermID.Text.Trim(), txtTermAcct.Text.Trim(), txtTermLoc.Text.Trim(), ddlTermBranchName.SelectedValue, ddlTermType.SelectedItem.ToString(), txtCashLiveDate.Text, "", "", "", ddlNoOfCassette.SelectedItem.ToString(), ddlCassette1.SelectedItem.ToString(), ddlCassette2.SelectedItem.ToString(), ddlCassette3.SelectedItem.ToString(), ddlCassette4.SelectedItem.ToString(), "Update", ViewState["KeyValue"].ToString(), "P", string.Empty, string.Empty, RadioOutsource.SelectedItem.Text, ddlterminaltype.SelectedItem.Text, Dropoutsource.SelectedValue));
                            objTerminal.GridPopulation_Terminal(grvTermID, ddlFinName.SelectedValue.ToString());
                            btnNewTC.Visible = true;
                            btnNewTC.Enabled = true;
                            btnEditTC.Visible = false;
                            btnSaveTC.Visible = false;
                            btnDeleteTC.Visible = false;
                            txtFinIDDetail.Enabled = false;
                            ddlFinName.Enabled = false;
                            txtTermSno.Enabled = false;
                            txtTermName.Enabled = false;
                            txtTermID.Enabled = false;
                            txtTermAcct.Enabled = false;
                            txtTermLoc.Enabled = false;
                            ddlTermBranchName.Enabled = false;
                            ddlTermType.Enabled = false;
                            txtCashLiveDate.Enabled = false;
                            rblSelectProcess.Enabled = false;
                            ddlGroupName.Enabled = false;
                            ddlRegion.Enabled = false;
                            ddlAgent.Enabled = false;
                            ddlNoOfCassette.Enabled = false;
                            ddlCassette1.Enabled = false;
                            ddlCassette2.Enabled = false;
                            ddlCassette3.Enabled = false;
                            ddlCassette4.Enabled = false;
                            Dropoutsource.Enabled = false;
                            RadioOutsource.Enabled = false;
                            ddlterminaltype.Enabled = true;                            
                            lblReasonDetail.Visible = false;
                            ddlReasonDetail.Visible = false;
                            lblRemarksDetail.Visible = false;
                            txtRemarksDetail.Visible = false;
                            clearAllTerminal();

                        }
                    }
                    else if (Session["Mode"].ToString() == "D")
                    {
                        if (ViewState["Save_Flag"].ToString() == "Insert")
                        {
                            if (!objTerminal.checkTerminalDetailConfig(HttpContext.Current.Session["FinID"].ToString(), txtTermName.Text, txtTerminalName.Text, txtTermAcct.Text))
                            {
                                ShowMsg(objTerminal.ManipulateTerminalDetailConfiguration(ddlFinName.SelectedValue.ToString(), txtTermName.Text.Trim(), txtTermID.Text.Trim(), txtTermAcct.Text.Trim(), txtTermLoc.Text.Trim(), ddlTermBranchName.SelectedValue, ddlTermType.SelectedItem.ToString(), txtCashLiveDate.Text, "", "", "", ddlNoOfCassette.SelectedItem.ToString(), ddlCassette1.SelectedItem.Text, ddlCassette2.SelectedItem.Text, ddlCassette3.SelectedItem.Text, ddlCassette4.SelectedItem.Text, "Insert", "", "A", string.Empty, string.Empty, RadioOutsource.SelectedItem.Text, ddlterminaltype.SelectedItem.Text, Dropoutsource.SelectedValue));
                                objTerminal.GridPopulation_Terminal(grvTermID, ddlFinName.SelectedValue.ToString());
                                clearAllTerminal();
                                btnNew.Visible = true;
                                btnSave.Visible = false;
                                btnCancel.Visible = true;

                            }
                            else
                            {
                                lblTerminalVal.Visible = true;
                                lblTerminalVal.Text = "Terminal Details already exist";
                                lblTerminalVal.ForeColor = Color.Red;
                            }
                        }
                        else
                        {
                            ShowMsg(objTerminal.ManipulateTerminalDetailConfiguration(ddlFinName.SelectedValue.ToString(), txtTermName.Text.Trim(), txtTermID.Text.Trim(), txtTermAcct.Text.Trim(), txtTermLoc.Text.Trim(), ddlTermBranchName.SelectedValue, ddlTermType.SelectedItem.ToString(), txtCashLiveDate.Text, "", "", "", ddlNoOfCassette.SelectedItem.ToString(), ddlCassette1.SelectedItem.ToString(), ddlCassette2.SelectedItem.ToString(), ddlCassette3.SelectedItem.ToString(), ddlCassette4.SelectedItem.ToString(), "Update", ViewState["KeyValue"].ToString(), "A", string.Empty, string.Empty, RadioOutsource.SelectedItem.Text, ddlterminaltype.SelectedItem.Text, Dropoutsource.SelectedValue));
                            objTerminal.GridPopulation_Terminal(grvTermID, ddlFinName.SelectedValue.ToString());
                            clearAllTerminal();
                            btnNewTC.Visible = true;
                            btnSaveTC.Visible = false;
                            btnDeleteTC.Visible = false;
                            btnCancelTC.Visible = true;


                        }
                    }
                    else if (Session["Mode"].ToString() == "C")
                    {
                        string aaaa = ViewState["DelFlag"].ToString();
                        string bbbb = aaaa.ToString();
                        if (ViewState["DelFlag"].ToString() == "P")
                        {
                            ShowMsg(objTerminal.ManipulateTerminalDetailConfiguration(ddlFinName.SelectedValue.ToString(), txtTermName.Text.Trim(), txtTermID.Text.Trim(), txtTermAcct.Text.Trim(), txtTermLoc.Text.Trim(), ddlTermBranchName.SelectedValue.ToString(), ddlTermType.SelectedItem.ToString(), txtCashLiveDate.Text, "", "", "", ddlNoOfCassette.SelectedItem.ToString(), ddlCassette1.SelectedItem.ToString(), ddlCassette2.SelectedItem.ToString(), ddlCassette3.SelectedItem.ToString(), ddlCassette4.SelectedItem.ToString(), "Delete", ViewState["KeyValue"].ToString(), "A", string.Empty, string.Empty, RadioOutsource.SelectedItem.Text, ddlterminaltype.SelectedItem.Text, Dropoutsource.SelectedValue));
                            objTerminal.GridPopulation_Terminal(grvTermID, ddlFinName.SelectedValue.ToString());
                            clearAllTerminal();
                            if (Session["Mode"].ToString() == "C")
                            {
                                btnCancelTC.Visible = false;
                                btnNewTC.Visible = false;
                                ddlReasonDetail.Text = "0";
                                txtRemarksDetail.Text = "";
                            }
                        }
                        else
                        {

                            ShowMsg(objTerminal.ManipulateTerminalDetailConfiguration(ddlFinName.SelectedValue.ToString(), txtTermName.Text.Trim(), txtTermID.Text.Trim(), txtTermAcct.Text.Trim(), txtTermLoc.Text.Trim(), ddlTermBranchName.SelectedValue.ToString(), ddlTermType.SelectedItem.ToString(), txtCashLiveDate.Text, "", "", "", ddlNoOfCassette.SelectedItem.ToString(), ddlCassette1.SelectedItem.ToString(), ddlCassette2.SelectedItem.ToString(), ddlCassette3.SelectedItem.ToString(), ddlCassette4.SelectedItem.ToString(), "Update", ViewState["KeyValue"].ToString(), "A", string.Empty, string.Empty, RadioOutsource.SelectedItem.Text, ddlterminaltype.SelectedItem.Text, Dropoutsource.SelectedValue));
                            objTerminal.GridPopulation_Terminal(grvTermID, ddlFinName.SelectedValue.ToString());
                            clearAllTerminal();
                            if (Session["Mode"].ToString() == "C")
                            {
                                btnCancelTC.Visible = false;
                                btnNewTC.Visible = false;
                                ddlReasonDetail.Text = "0";
                                txtRemarksDetail.Text = "";
                            }
                        }
                    }

                    else
                    {
                        ShowMsg(objTerminal.ManipulateTerminalDetailConfiguration(ddlFinName.SelectedValue.ToString(), txtTermName.Text.Trim(), txtTermID.Text.Trim(), txtTermAcct.Text.Trim(), txtTermLoc.Text.Trim(), ddlTermBranchName.SelectedValue, ddlTermType.SelectedItem.ToString(), txtCashLiveDate.Text, ddlGroupName.SelectedItem.ToString(), ddlRegion.SelectedItem.ToString(), ddlAgent.SelectedItem.ToString(), ddlNoOfCassette.SelectedItem.ToString(), ddlCassette1.SelectedItem.ToString(), ddlCassette2.SelectedItem.ToString(), ddlCassette3.SelectedItem.ToString(), ddlCassette4.SelectedItem.ToString(), "Update", ViewState["KeyValue"].ToString(), "A", string.Empty, string.Empty, RadioOutsource.SelectedItem.Text, ddlterminaltype.SelectedItem.Text, Dropoutsource.SelectedValue));
                        objTerminal.GridPopulation_Terminal(grvTermID, ddlFinName.SelectedValue.ToString());
                        clearAllTerminal();
                    }
                    objTerminal.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Terminal Information Saved Successfully");
                    clearAllTerminal();
                    if (Session["Mode"].ToString() == "C")
                    {
                        btnCancelTC.Visible = false;
                        btnNewTC.Visible = false;
                        ddlReasonDetail.Text = "0";
                        txtRemarksDetail.Text = "";
                    }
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
                objTerminal.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Terminal Make Information Deleting");
                if (Session["Mode"].ToString() == "C")
                {
                    lblReasonMake.Visible = true;
                    ddlReasonMake.Visible = true;
                    ddlReasonMake.Enabled = true;
                    txtRemarksMake.Enabled = true;
                    txtRemarksMake.Visible = true;
                    lblRemarksMake.Visible = true;
                    if (ddlReasonMake.SelectedItem.Text == "--Select--" && txtRemarksMake.Text == string.Empty)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Enter Remark and select Reasoncode');", true);
                        return;
                    }
                    else
                    {
                        if (ViewState["DelFlag"].ToString() == "P")
                        {
                            ShowMsg(objTerminal.ManipulateTerminalConfiguration(string.Empty, txtTerminalName.Text, txtTerminalDesc.Text, ddlDeviceType.SelectedValue, "Delete", ViewState["KeyValue"].ToString(), "R", ddlReasonMake.SelectedValue.ToString(), txtRemarksMake.Text.Trim()));
                            objTerminal.GridPopulation(grvTerminalID, HttpContext.Current.Session["FinID"].ToString());
                            ClearAll();
                            btnSave.Visible = true;
                            btnSave.Text = "Authorize";
                            btnSave.Enabled = true;
                            btnDelete.Visible = true;
                            btnDelete.Enabled = true;
                            btnDelete.Text = "De-Authorize";
                        }

                        else
                        {
                            ShowMsg(objTerminal.ManipulateTerminalConfiguration(string.Empty, txtTerminalName.Text, txtTerminalDesc.Text, ddlDeviceType.SelectedValue, "Update", ViewState["KeyValue"].ToString(), "R", ddlReasonMake.SelectedValue.ToString(), txtRemarksMake.Text.Trim()));
                            objTerminal.GridPopulation(grvTerminalID, HttpContext.Current.Session["FinID"].ToString());
                            ClearAll();
                            btnSave.Visible = true;
                            btnSave.Text = "Authorize";
                            btnSave.Enabled = true;
                            btnDelete.Visible = true;
                            btnDelete.Enabled = true;
                            btnDelete.Text = "De-Authorize";
                            btnNew.Visible = false;
                            btnCancel.Visible = false;

                        }                     
                    }
                }

                else if (Session["Mode"].ToString() == "D")
                {
                    ShowMsg(objTerminal.ManipulateTerminalConfiguration(string.Empty, txtTerminalName.Text, txtTerminalDesc.Text, ddlDeviceType.SelectedValue, "Delete", ViewState["KeyValue"].ToString(), "A", string.Empty, string.Empty));
                    objTerminal.GridPopulation(grvTerminalID, HttpContext.Current.Session["FinID"].ToString());
                    ClearAll();


                }

                else if (Session["Mode"].ToString() == "M")
                {
                    ShowMsg(objTerminal.ManipulateTerminalConfiguration(string.Empty, txtTerminalName.Text, txtTerminalDesc.Text, ddlDeviceType.SelectedValue, "Delete", ViewState["KeyValue"].ToString(), "P", string.Empty, string.Empty));
                    objTerminal.GridPopulation(grvTerminalID, HttpContext.Current.Session["FinID"].ToString());
                    lblTerminalVal.Visible = true;
                    ClearAll();
                }
                objTerminal.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Terminal Make Information Deleted");
            }



            catch (Exception ex)
            {
                objTerminal.Write("Error Catched: On Deleting the TerminalMake Config,'" + ex.Message.ToString() + "'", Session["LogFileName"].ToString());
                objTerminal.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "TerminalMake Details", ex.Message.ToString());
            }
        }



        protected void btnDeleteTC_Click(object sender, EventArgs e)
        {

            {

                try
                {
                    objTerminal.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Terminal Information Deleting");
                    if (Session["Mode"].ToString() == "C")
                    {
                        lblReasonMake.Visible = true;
                        ddlReasonMake.Visible = true;
                        ddlReasonMake.Enabled = true;
                        txtRemarksMake.Enabled = true;
                        txtRemarksMake.Visible = true;
                        lblRemarksMake.Visible = true;
                        if (ddlReasonDetail.SelectedItem.Text == "--Select--" && txtRemarksDetail.Text == "")
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Enter Remark and select Reasoncode');", true);
                            return;
                        }
                        else
                        {


                            if (ViewState["DelFlag"].ToString() == "P")
                            {
                               
                                ShowMsg(objTerminal.ManipulateTerminalDetailConfiguration(ddlFinName.SelectedValue.ToString(), txtTermName.Text.Trim(), txtTermID.Text.Trim(), txtTermAcct.Text.Trim(), txtTermLoc.Text.Trim(), ddlTermBranchName.SelectedValue, ddlTermType.SelectedItem.ToString(), txtCashLiveDate.Text, "", "", "", ddlNoOfCassette.SelectedItem.ToString(), ddlCassette1.SelectedItem.ToString(), ddlCassette2.SelectedItem.ToString(), ddlCassette3.SelectedItem.ToString(), ddlCassette4.SelectedItem.ToString(), "Delete", ViewState["KeyValue"].ToString(), "R", string.Empty, string.Empty, RadioOutsource.SelectedItem.Text, ddlterminaltype.SelectedItem.Text, Dropoutsource.SelectedValue));
                            }
                            else
                            {
                                ShowMsg(objTerminal.ManipulateTerminalDetailConfiguration(ddlFinName.SelectedValue.ToString(), txtTermName.Text.Trim(), txtTermID.Text.Trim(), txtTermAcct.Text.Trim(), txtTermLoc.Text.Trim(), ddlTermBranchName.SelectedValue, ddlTermType.SelectedItem.ToString(), txtCashLiveDate.Text, "", "", "", ddlNoOfCassette.SelectedItem.ToString(), ddlCassette1.SelectedItem.ToString(), ddlCassette2.SelectedItem.ToString(), ddlCassette3.SelectedItem.ToString(), ddlCassette4.SelectedItem.ToString(), "Update", ViewState["KeyValue"].ToString(), "R", ddlReasonDetail.SelectedValue, txtRemarksDetail.Text, RadioOutsource.SelectedItem.Text, ddlterminaltype.SelectedItem.Text, Dropoutsource.SelectedValue));
                                
                               
                            }

                            objTerminal.GridPopulation_Terminal(grvTermID, HttpContext.Current.Session["FinID"].ToString());
                            clearAllTerminal();
                            if (Session["Mode"].ToString() == "C")
                            {
                                btnCancelTC.Visible = false;
                                btnNewTC.Visible = false;
                                ddlReasonDetail.Text="0";
                                txtRemarksDetail.Text="";
                            }
                            else
                            {
                                clearAllTerminal();
                                btnSave.Visible = true;
                                btnSave.Text = "Authorize";
                                btnSave.Enabled = true;
                                btnDelete.Visible = true;
                                btnDelete.Enabled = true;
                                btnDelete.Text = "De-Authorize";
                            }


                        }
                    }

                    else if (Session["Mode"].ToString() == "D")
                    {
                        ShowMsg(objTerminal.ManipulateTerminalDetailConfiguration(ddlFinName.SelectedValue.ToString(), txtTermName.Text.Trim(), txtTermID.Text.Trim(), txtTermAcct.Text.Trim(), txtTermLoc.Text.Trim(), ddlTermBranchName.SelectedValue, ddlTermType.SelectedItem.ToString(), txtCashLiveDate.Text, "", "", "", ddlNoOfCassette.SelectedItem.ToString(), ddlCassette1.SelectedItem.ToString(), ddlCassette2.SelectedItem.ToString(), ddlCassette3.SelectedItem.ToString(), ddlCassette4.SelectedItem.ToString(), "Delete", ViewState["KeyValue"].ToString(), "A", string.Empty, string.Empty, RadioOutsource.SelectedItem.Text, ddlterminaltype.SelectedItem.Text, Dropoutsource.SelectedValue));
                       
                        objTerminal.GridPopulation_Terminal(grvTermID, HttpContext.Current.Session["FinID"].ToString());
                        clearAllTerminal();

                    }

                    else if (Session["Mode"].ToString() == "M")
                    {

                        
                        ShowMsg(objTerminal.ManipulateTerminalDetailConfiguration(ddlFinName.SelectedValue.ToString(), txtTermName.Text.Trim(), txtTermID.Text.Trim(), txtTermAcct.Text.Trim(), txtTermLoc.Text.Trim(), ddlTermBranchName.SelectedValue, ddlTermType.SelectedItem.ToString(), txtCashLiveDate.Text, "", "", "", ddlNoOfCassette.SelectedItem.ToString(), ddlCassette1.SelectedItem.ToString(), ddlCassette2.SelectedItem.ToString(), ddlCassette3.SelectedItem.ToString(), ddlCassette4.SelectedItem.ToString(), "Delete", ViewState["KeyValue"].ToString(), "P", string.Empty, string.Empty, RadioOutsource.SelectedItem.Text, ddlterminaltype.SelectedItem.Text, Dropoutsource.SelectedValue));
                        objTerminal.GridPopulation_Terminal(grvTermID, HttpContext.Current.Session["FinID"].ToString());
                        lblTerminalVal.Visible = true;
                        clearAllTerminal();
                    }
                    objTerminal.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Terminal Information Deleted Successfully");
                }                
                catch (Exception ex)
                {
                    objTerminal.Write("Error Catched: On Deleting the Terminal Detail Configuration,'" + ex.Message.ToString() + "'", Session["LogFileName"].ToString());
                    objTerminal.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Terminal Details", ex.Message.ToString());
                }
            }
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {

            Response.Redirect("Recon.aspx", false);
        }
        protected void btnCancelTC_Click(object sender, EventArgs e)
        {

            Response.Redirect("Recon.aspx", false);
        }

        protected void grvTerminalID_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {

                lblTerminalVal.Text = string.Empty;
                string getFinID = "";
                ViewState["Save_Flag"] = "Update";
                getFinID = Session["FinID"].ToString();
                ddlFinName.ClearSelection();
                ddlFinName.Items.FindByText(grvTerminalID.Rows[grvTerminalID.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "")).Selected = true;
                txtTerminalName.Text = grvTerminalID.Rows[grvTerminalID.SelectedIndex].Cells[1].Text.Trim();
                txtTerminalDesc.Text = grvTerminalID.Rows[grvTerminalID.SelectedIndex].Cells[2].Text.Trim();

                ddlDeviceType.ClearSelection();
                ddlDeviceType.Items.FindByValue(grvTerminalID.Rows[grvTerminalID.SelectedIndex].Cells[3].Text.Replace("&nbsp;", "")).Selected = true;
                ViewState["KeyValue"] = grvTerminalID.Rows[grvTerminalID.SelectedIndex].Cells[4].Text.Replace("&nbsp;", "");
                ViewState["DelFlag"] = grvTerminalID.Rows[grvTerminalID.SelectedIndex].Cells[12].Text.Replace("&nbsp;", "");                
                objTerminal.Write("On grvTerminalID_SelectedIndexChanged Showed the Terminal Details in the corresponding Controls,'" + txtTerminalName.Text.Trim() + "','" + txtTerminalDesc.Text.Trim() + "'", Session["LogFileName"].ToString());
                lockTextBoxes();
                if (HttpContext.Current.Session["MODE"].ToString() == "C")
                {
                    btnNew.Visible = false;
                    btnEdit.Visible = false;
                    btnSave.Visible = true;
                    btnSave.Enabled = true;
                    btnSave.Text = "Authorize";
                    btnDelete.Visible = true;
                    btnDelete.Enabled = true;
                    btnDelete.Text = "De-Authorize";
                    lblReasonMake.Visible = true;
                    ddlReasonMake.Visible = true;
                    lblRemarksMake.Visible = true;
                    txtRemarksMake.Visible = true;
                    ViewState["Save_Flag"] = "Update";



                }
                else
                {
                    btnNew.Visible = false;
                    btnEdit.Visible = true;
                    btnEdit.Enabled = true;
                    btnSave.Visible = false;
                    btnCancel.Enabled = true;                    
                    lblFinIDMake.Visible = false;
                    txtFinIDMake.Visible = false;
                    lblReasonMake.Visible = false;
                    ddlReasonMake.Visible = false;
                    lblRemarksMake.Visible = false;
                    txtRemarksMake.Visible = false;
                    btnDelete.Visible = true;
                    ddlDeviceType.Enabled = false;
                    txtTerminalName.Enabled = false;
                    txtTerminalDesc.Enabled = false;
                    ViewState["Save_Flag"] = "Update";
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objTerminal.Write("GenConfig:-Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }

        }
        protected void grvTermID_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblTerminalVal.Text = string.Empty;
            lblTerminalVal.Visible = false;
            string getFinID = "";
            getFinID = Session["FinID"].ToString();
            ViewState["Save_Flag"] = "Update";
            objTerminal.BindTerminalType(ddlTermType, HttpContext.Current.Session["FinID"].ToString(), PageName);           
            lockTerminalTextBoxes();
            BindddlCassette();
            BindOutsource();
            BindTerminalType();
            lblTerminalVal.Text = string.Empty;
            lblTerminalVal.Text = string.Empty;
            if (HttpContext.Current.Session["MODE"].ToString() == "C")
            {
                btnNewTC.Visible = false;
                btnEditTC.Visible = false;
                btnSaveTC.Visible = true;
                btnSaveTC.Text = "Authorize";
                btnSaveTC.Enabled = true;
                btnDeleteTC.Visible = true;
                btnDeleteTC.Enabled = true;
                btnDeleteTC.Text = "De-Authorize";
                lblReasonDetail.Visible = true;
                ddlReasonDetail.Visible = true;
                lblRemarksDetail.Visible = true;
                txtRemarksDetail.Visible = true;
            }
            else
            {
                btnNewTC.Visible = false;
                btnNewTC.Enabled = false;
                btnEditTC.Enabled = true;
                btnEditTC.Visible = true;
                btnSaveTC.Visible = false;
                btnSaveTC.Enabled = false;
                btnCancelTC.Enabled = true;
                btnCancelTC.Visible = true;
                btnDeleteTC.Visible = true;
                btnDeleteTC.Enabled = true;
                lblFinIDDetail.Visible = false;
                txtFinIDDetail.Visible = false;
                lblReasonDetail.Visible = false;
                ddlReasonDetail.Visible = false;
                lblRemarksDetail.Visible = false;
                txtRemarksDetail.Visible = false;
                lblTerminalVal.Visible = false;
                ViewState["Save_Flag"] = "Update";
            }
            ddlFinName.ClearSelection();
            ddlFinName.Items.FindByText(grvTermID.Rows[grvTermID.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "")).Selected = true;
            txtTermName.Text = grvTermID.Rows[grvTermID.SelectedIndex].Cells[1].Text.Trim();
            txtTermID.Text = grvTermID.Rows[grvTermID.SelectedIndex].Cells[2].Text.Trim();
            ViewState["Term_ID"] = grvTermID.Rows[grvTermID.SelectedIndex].Cells[2].Text.Trim();
            txtTermLoc.Text = grvTermID.Rows[grvTermID.SelectedIndex].Cells[3].Text.Replace("&nbsp;", "");
            txtTermAcct.Text = grvTermID.Rows[grvTermID.SelectedIndex].Cells[4].Text.Replace("&nbsp;", "");
            ViewState["Term_Acct"] = grvTermID.Rows[grvTermID.SelectedIndex].Cells[4].Text.Trim();
            ddlTermBranchName.ClearSelection();
            ddlTermBranchName.Items.FindByText(grvTermID.Rows[grvTermID.SelectedIndex].Cells[5].Text.Replace("&nbsp;", "")).Selected = true;
            ddlTermType.ClearSelection();
            ddlTermType.Items.FindByText(grvTermID.Rows[grvTermID.SelectedIndex].Cells[6].Text.Replace("&nbsp;", "")).Selected = true;
            ddlNoOfCassette.ClearSelection();
            ddlNoOfCassette.Items.FindByText(grvTermID.Rows[grvTermID.SelectedIndex].Cells[7].Text.Replace("&nbsp;", "")).Selected = true;
            ddlCassette1.ClearSelection();
            ddlCassette1.Items.FindByText(grvTermID.Rows[grvTermID.SelectedIndex].Cells[8].Text.Replace("&nbsp;", "")).Selected = true;
            ddlCassette2.ClearSelection();
            ddlCassette2.Items.FindByText(grvTermID.Rows[grvTermID.SelectedIndex].Cells[9].Text.Replace("&nbsp;", "")).Selected = true;
            ddlCassette3.ClearSelection();
            ddlCassette3.Items.FindByText(grvTermID.Rows[grvTermID.SelectedIndex].Cells[10].Text.Replace("&nbsp;", "")).Selected = true;
            ddlCassette4.ClearSelection();
            ddlCassette4.Items.FindByText(grvTermID.Rows[grvTermID.SelectedIndex].Cells[11].Text.Replace("&nbsp;", "")).Selected = true;       
            ViewState["KeyValue"] = grvTermID.Rows[grvTermID.SelectedIndex].Cells[12].Text.Replace("&nbsp;", "");
            ViewState["DelFlag"] = grvTermID.Rows[grvTermID.SelectedIndex].Cells[20].Text.Replace("&nbsp;", "");
            string Outsource;
            Outsource = grvTermID.Rows[grvTermID.SelectedIndex].Cells[21].Text.Trim();
            ddlterminaltype.ClearSelection();
            ddlterminaltype.Items.FindByText(grvTermID.Rows[grvTermID.SelectedIndex].Cells[22].Text.Replace("&nbsp;", "")).Selected = true;
        
            if (Outsource != "")
            {
                if (Outsource.ToString() == "YES")
                {
                    RadioOutsource.ClearSelection();
                    Label12.Visible = true;
                    Dropoutsource.Visible = true;
                    Dropoutsource.Enabled = false;
                    Dropoutsource.ClearSelection();
                    Dropoutsource.Items.FindByText(grvTermID.Rows[grvTermID.SelectedIndex].Cells[23].Text.Replace("&nbsp;", "")).Selected = true;
                    RadioOutsource.Items.FindByValue("1").Selected = true;
                }
                else
                {
                    Dropoutsource.ClearSelection();
                    RadioOutsource.Items.FindByValue("2").Selected = true;
                    Label12.Visible = false;
                    Dropoutsource.Visible = false;
                }
            }
        }
        protected void grvTerminalID_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            
            if (e.Row.RowType == DataControlRowType.Header)
            {
            }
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
        protected void grvTermID_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            //if (e.Row.RowType == DataControlRowType.DataRow || e.Row.RowType == DataControlRowType.Header)
            //    e.Row.Cells[17].Style.Add("display", "none");
            if (e.Row.RowType == DataControlRowType.Header)
            {
            }
            if (Session["MODE"].ToString() == "M")
            {
                //e.Row.Cells[19].Style.Add("display", "none");
                //e.Row.Cells[20].Style.Add("display", "none");
                //e.Row.Cells[21].Style.Add("display", "none");
                //e.Row.Cells[22].Style.Add("display", "none");
            }
            else if (Session["MODE"].ToString() == "C")
            {
                //e.Row.Cells[21].Style.Add("display", "none");
                //e.Row.Cells[22].Style.Add("display", "none");
            }
            else if (Session["MODE"].ToString() == "D")
            {
                //e.Row.Cells[17].Style.Add("display", "none");
                //e.Row.Cells[18].Style.Add("display", "none");
                //e.Row.Cells[19].Style.Add("display", "none");
                //e.Row.Cells[20].Style.Add("display", "none");
                //e.Row.Cells[21].Style.Add("display", "none");
                //e.Row.Cells[22].Style.Add("display", "none");
                //e.Row.Cells[23].Style.Add("display", "none");
                //e.Row.Cells[24].Style.Add("display", "none");
            }
        }
        public void BindddlCassette()
        {
            objTerminal.Bindcaste(Session["FinId"].ToString(), ddlCassette1);
            objTerminal.Bindcaste(Session["FinId"].ToString(), ddlCassette2);
            objTerminal.Bindcaste(Session["FinId"].ToString(), ddlCassette3);
            objTerminal.Bindcaste(Session["FinId"].ToString(), ddlCassette4);
        }
        public void BindOutsource()
        {
            objTerminal.BindOutsource(Session["FinId"].ToString(), Dropoutsource);
        }
        public void BindTerminalType()
        {
            objTerminal.BindTerminalType(Session["FinId"].ToString(), ddlterminaltype);
        }
        protected void ddlNoOfCassette_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlCassette1.Enabled = false;
            ddlCassette2.Enabled = false;
            ddlCassette3.Enabled = false;
            ddlCassette4.Enabled = false;
            if (ddlNoOfCassette.SelectedItem.Text == "1")
            {
                ddlCassette1.Enabled = true;
            }
            else if (ddlNoOfCassette.SelectedItem.Text == "2")
            {
                ddlCassette1.Enabled = true;
                ddlCassette2.Enabled = true;
               
            }
            else if (ddlNoOfCassette.SelectedItem.Text == "3")
            {
                ddlCassette1.Enabled = true;
                ddlCassette2.Enabled = true;
                ddlCassette3.Enabled = true;
                
            }
            else if (ddlNoOfCassette.SelectedItem.Text == "4")
            {
                ddlCassette1.Enabled = true;
                ddlCassette2.Enabled = true;
                ddlCassette3.Enabled = true;
                ddlCassette4.Enabled = true;
            }
            else if (ddlNoOfCassette.SelectedItem.Text == "0")
            {
                ddlCassette1.Enabled = false;
                ddlCassette2.Enabled = false;
                ddlCassette3.Enabled = false;
                ddlCassette4.Enabled = false;
            }
        }
        protected void txtRemarksMake_TextChanged(object sender, EventArgs e)
        {
            string a = ddlReasonMake.SelectedItem.Text;
            string ac = ddlReasonDetail.SelectedItem.Text;
            string cc = txtRemarksMake.Text;
        }
        protected void txtTermID_TextChanged(object sender, EventArgs e)
        {           
           if (!objTerminal.checkTerminalid(HttpContext.Current.Session["FinID"].ToString(), txtTermID.Text))
           {
               txtTermID.Text = "";
               lblTerminalVal.Visible = true;
               lblTerminalVal.Text = "Terminal Details already exist";
               lblTerminalVal.ForeColor = Color.Red;
               
           }
           else
           {
               lblTerminalVal.Text = "";
               lblTerminalVal.Visible = false;
           }
        }
        protected void RadioOutsource_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (RadioOutsource.SelectedValue == "1")
            {
                Label12.Visible = true;
                Dropoutsource.Visible = true;
                BindOutsource();
            }
            else
            {
                Label12.Visible = false;
                Dropoutsource.Visible = false;
            }
        }
        protected void Btnexport_Click(object sender, EventArgs e)
        {
            char quates = '\'';
            Response.ClearContent();
            Response.Buffer = true;
            DataTable dt = new DataTable();
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "\"" + "TerminalConfiguration" + ".xls" + "\""));
            Response.ContentType = "application/ms-excel";
            dt = objTerminal.GetTerminalDetails(grvTermID, HttpContext.Current.Session["FinID"].ToString());   
            string str = string.Empty;
            foreach (DataColumn dtcol in dt.Columns)
            {
                Response.Write(str + dtcol.ColumnName);
                str = "\t";
            }
            Response.Write("\n");
            foreach (DataRow dr in dt.Rows)
            {
                str = "";
                for (int j = 0; j < dt.Columns.Count; j++)
                {
                    Response.Write(str + quates.ToString().Trim() + Convert.ToString(dr[j]));
                    str = "\t";
                }
                Response.Write("\n");
            }
            Response.End();
        }

    }

 }
