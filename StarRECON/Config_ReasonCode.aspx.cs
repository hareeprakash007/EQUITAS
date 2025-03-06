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
    public partial class Config_ReasonCode : System.Web.UI.Page
    {
        BL_Config_ReasonCode ObjReason = new BL_Config_ReasonCode();
        ActivityLog ObjAct = new ActivityLog();
        string ApproveRejectStatus = String.Empty;
        string Message = string.Empty;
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
                    btnCancel.Attributes.Add("onclick", "return confirm('Do you want to Cancel Reason Details');");
                    if (Session["MODE"].ToString() == "C")
                    {
                        lockTextBoxes();

                        ObjReason.GridPopulation(grvRemarks, HttpContext.Current.Session["FinID"].ToString());
                        ObjReason.BindReasonCode(ddlReason, Session["FinId"].ToString(), "");
                        btnNew.Visible = false;
                        btnEdit.Visible = false;
                        btnSave.Visible = true;
                        btnCancel.Visible = false;
                        btnSave.Text = "Authorize";
                        btnDelete.Text = "De-Authorize";
                        btnDelete.Visible = true;
                        lbl1reason.Visible = false;
                        ddlReason.Visible = false;
                        lblRemarks.Visible = false;
                        txtRemarks.Visible = false;
                        lblReason.Visible = true;

                    }
                    else
                    {
                        lockTextBoxes();
                        //TO DISPLAY GRIDVIEW IN PAGELOAD
                        ObjReason.GridPopulation(grvRemarks, HttpContext.Current.Session["FinID"].ToString());
                        // ObjReason.BindReasonCode(ddlReason, HttpContext.Current.Session["FinID"].ToString(), "");
                        btnNew.Visible = true;
                        btnEdit.Visible = false;
                        btnSave.Visible = false;
                        btnDelete.Visible = false;
                        lbl1reason.Visible = false;
                        ddlReason.Visible = false;
                        lblRemarks.Visible = false;
                        txtRemarks.Visible = false;
                        grvRemarks.Visible = true;
                    }
                    ObjReason.AuditTrail(Session["FinID"].ToString(), Session["UserName"].ToString(), Session["UserGroup"].ToString(), "ReasonCode Configurtion", "Loaded");
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {

                }
            }
        }
        void lockTextBoxes()
        {

            DisablePostngFields();
        }
        void unlockTextBoxes()
        {
            txtReason.Enabled = true;

        }
        public void EnablePostngFields()
        {

        }
        public void DisablePostngFields()
        {

            //ddlPostingCBS.SelectedValue="N";
            //ddlPostingGL.SelectedValue = "N";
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
            if (Session["MODE"].ToString() == "C")
            {
                lockTextBoxes();
                DisablePostngFields();
                btnNew.Visible = false;
                btnEdit.Visible = false;
                btnSave.Visible = true;
                btnSave.Text = "Authorize";
                btnDelete.Text = "De-Authorize";
                btnDelete.Visible = true;
                btnCancel.Visible = false;
                txtReason.Text = string.Empty;
                txtReason.Enabled = false;
                grvRemarks.Enabled = true;
                grvRemarks.SelectedIndex = -1;

            }
            else
            {
                lockTextBoxes();
                DisablePostngFields();
                btnNew.Visible = true;
                btnEdit.Visible = false;

                btnSave.Visible = false;
                btnDelete.Visible = false;
                txtReason.Text = string.Empty;
                txtReason.Enabled = false;                
                grvRemarks.Enabled = true;
                grvRemarks.SelectedIndex = -1;
            }

        }
        protected void btnNew_Click(object sender, EventArgs e)
        {
            if (Session["MODE"].ToString() == "M" || Session["MODE"].ToString() == "D")
            {
                //int Save_Flag = 0;
                txtReason.Enabled = true;
                unlockTextBoxes();
                //txtGroupID.Focus();
                txtReason.Focus();
                grvRemarks.Enabled = false;
                btnNew.Visible = false;
                btnEdit.Visible = false;
                btnSave.Visible = true;
                btnDelete.Visible = false;
                //Save_Flag = 1;
                ViewState["Save_Flag"] = "Insert";
                ViewState["DelFlag"] = "P";
            }
        }
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            
            if (HttpContext.Current.Session["MODE"].ToString() == "C")
            {

                unlockTextBoxes();
                ViewState["Save_Flag"] = "";


                btnNew.Visible = false;
                //btnDelete.Visible = false;
                btnEdit.Visible = false;
                btnSave.Visible = true;
                btnSave.Text = "Authorize";
                btnDelete.Text = "De-Authorize";
                btnDelete.Visible = true;
                btnCancel.Visible = false;
                txtReason.Enabled = false;
                //btnCancel.Visible = true;
                
                ViewState["Save_Flag"] = "Update";
                ViewState["DelFlag"] = "P";
            }
            else
            {

                unlockTextBoxes();
                grvRemarks.Enabled = false;
                // ViewState["Save_Flag"] = "";

                btnNew.Visible = false;
                btnDelete.Visible = false;
                btnSave.Text = "Update";
                btnEdit.Visible = false;
                btnSave.Visible = true;
                txtReason.Enabled = true;
                
                ViewState["Save_Flag"] = "Update";
            }
        }




        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (Session["Mode"].ToString() == "M")
                {
                    if (ViewState["Save_Flag"].ToString() == "Insert")
                    {
                        if (!ObjReason.checkREASON(HttpContext.Current.Session["FinID"].ToString(), txtReason.Text))
                        {

                            //string FinId, string Reason_Code,string Reason, string Type,string ApproveRejectStatus, string Key, string REASONCODE, string REMARKS )
                            ShowMsg(ObjReason.ManipulateReasonConfiguration(HttpContext.Current.Session["FinID"].ToString(), txtReason.Text, "Insert", "", string.Empty, string.Empty, string.Empty));
                            ObjReason.GridPopulation(grvRemarks, HttpContext.Current.Session["FinID"].ToString());
                            lblMsg.Visible = true;
                        }
                        else
                        {
                            lblMsg.Visible = true;
                            lblMsg.Text = "Reason Details Already Exist";
                            lblMsg.ForeColor = Color.Red;
                        }
                    }

                    else
                    {
                        //ViewState["KeyValue"].ToString();
                        //ShowMsg(ObjReason.ManipulateReasonConfiguration(HttpContext.Current.Session["FinID"].ToString(), txtReason.Text, "Update", ViewState["KeyValue"].ToString(), "P", string.Empty, string.Empty));
                        ShowMsg(ObjReason.ManipulateReasonConfiguration(HttpContext.Current.Session["FinID"].ToString(), txtReason.Text, "Update", ViewState["KeyValue"].ToString(), string.Empty, string.Empty, string.Empty));
                        ObjReason.GridPopulation(grvRemarks, HttpContext.Current.Session["FinID"].ToString());
                        lblMsg.Visible = true;
                    }
                }

                else if (Session["Mode"].ToString() == "D")
                {
                    if (ViewState["Save_Flag"].ToString() == "Insert")
                    {
                        if (!ObjReason.checkREASON(HttpContext.Current.Session["FinID"].ToString(), txtReason.Text))
                        {
                            ShowMsg(ObjReason.ManipulateReasonConfiguration(HttpContext.Current.Session["FinID"].ToString(), txtReason.Text, "Insert", "", "A", string.Empty, string.Empty));
                            ObjReason.GridPopulation(grvRemarks, HttpContext.Current.Session["FinID"].ToString());
                            lblMsg.Visible = true;
                        }
                        else
                        {
                            lblMsg.Visible = true;
                            lblMsg.Text = "Reason Details Already Exist";
                            lblMsg.ForeColor = Color.Red;
                        }
                    }
                    else
                    {
                        ShowMsg(ObjReason.ManipulateReasonConfiguration(HttpContext.Current.Session["FinID"].ToString(), txtReason.Text, "Update", ViewState["KeyValue"].ToString(), "A", string.Empty, string.Empty));
                        ObjReason.GridPopulation(grvRemarks, HttpContext.Current.Session["FinID"].ToString());
                        lblMsg.Visible = true;
                    }
                }
                else if (Session["Mode"].ToString() == "C")
                {
                    if (ViewState["DelFlag"].ToString() == "P")
                    {
                        ShowMsg(ObjReason.ManipulateReasonConfiguration(HttpContext.Current.Session["FinID"].ToString(), txtReason.Text, "Delete", ViewState["KeyValue"].ToString(), "A", string.Empty, string.Empty));
                        ObjReason.GridPopulation(grvRemarks, HttpContext.Current.Session["FinID"].ToString());
                        lblMsg.Visible = true;
                    }
                    else
                    {
                        ShowMsg(ObjReason.ManipulateReasonConfiguration(HttpContext.Current.Session["FinID"].ToString(), txtReason.Text, "Update", ViewState["KeyValue"].ToString(), string.Empty, string.Empty, string.Empty));
                        ObjReason.GridPopulation(grvRemarks, HttpContext.Current.Session["FinID"].ToString());
                        lblMsg.Visible = true;
                    }
                }
                else
                {
                    ShowMsg(ObjReason.ManipulateReasonConfiguration(HttpContext.Current.Session["FinID"].ToString(), txtReason.Text, "Update", ViewState["KeyValue"].ToString(), string.Empty, ddlReason.SelectedValue, txtRemarks.Text));
                    ObjReason.GridPopulation(grvRemarks, HttpContext.Current.Session["FinID"].ToString());
                    lblMsg.Visible = true;
                }
                ClearAll();
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }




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
        //protected void btnSave_Click(object sender, EventArgs e)
        //{
        //    //TO CHECK SESSION IS EMPTY
        //    if (Session["UserName"] == null)
        //    {
        //        Session.Abandon();
        //        Response.Redirect("Default.aspx");
        //        return;
        //    }
        //    int Save_Flag = 0;
        //    try
        //    {
        //        Save_Flag = Convert.ToInt32(ViewState["Save_Flag"].ToString());
        //        if (Session["MODE"].ToString() == "M" || Session["MODE"].ToString() == "D")
        //        {
        //            if (Save_Flag == 1)
        //            {
        //                //TO CHECK REASON IS ALREADY OCCUR
        //                if (ObjReason.IsReasonExist(txtReason.Text.Trim(), Session["FinID"].ToString()))
        //                {
        //                    lblMsg.ForeColor = System.Drawing.Color.Red;
        //                    lblMsg.Text = "Reason Code Already Exists...!";
        //                    ObjReason.AuditTrail(Session["FinID"].ToString(), Session["UserName"].ToString(), Session["UserGroup"].ToString(), "ReasonCode Configurtion", "Already Exists");
        //                }
        //                else
        //                {
        //                    //TO INSERT THE NEW REASON CODE IN RECON_RESONCODECONFIG TABLE

        //                        ObjReason.FIN_ID = Session["FinID"].ToString();
        //                        ObjReason.REASON = txtReason.Text;

        //                      ApproveRejectStatus = "A";
        //                        if (Session["MODE"].ToString() == "M")
        //                                ApproveRejectStatus = "P";
        //                        if (Session["MODE"].ToString() == "D")
        //                                ApproveRejectStatus = "D";

        //                       // Message = ObjReason.InsertReason(ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text);

        //                        if (ApproveRejectStatus == "P")
        //                        {
        //                            //string Fin_ID,string Reason_Code,string Reason, string AppRejStatus,string Key, string Reason_cd, string remarks)
        //                            Message = ObjReason.InsertReason(string.Empty, string.Empty, txtReason.Text, "P", "", string.Empty, string.Empty);
        //                            ObjReason.AuditTrail(Session["FinID"].ToString(), Session["UserName"].ToString(), Session["UserGroup"].ToString(), "ReasonCode Configurtion", "Yet to Authorize");
        //                            lblMsg.Visible = true;

        //                        }
        //                        if (ApproveRejectStatus == "D")
        //                        {
        //                            lblMsg.ForeColor = System.Drawing.Color.Green;
        //                            lblMsg.Text = "Reason Code Details yet to Authorize";
        //                            ObjReason.AuditTrail(Session["FinID"].ToString(), Session["UserName"].ToString(), Session["UserGroup"].ToString(), "ReasonCode Configurtion", "Yet to Authorize");
        //                        }

        //                        ObjReason.GridPopulate(grvRemarks, Session["FinID"].ToString());
        //                        ClearAll();
        //                    }

        //                }
        //            }
        //            if (Save_Flag == 2 && Session["MODE"].ToString() == "M")
        //            {
        //                ObjReason.FIN_ID = Session["FinID"].ToString();
        //                ObjReason.REASON = txtReason.Text;

        //                ObjReason.REASON_CODE = ViewState["REASON_CODE"].ToString();
        //                ApproveRejectStatus = "P";

        //                        Message = ObjReason.UpdateReason();


        //                //ShowMsg(Message);
        //                if (ApproveRejectStatus == "P")
        //                {
        //                    ObjReason.AuditTrail(Session["FinID"].ToString(), Session["UserName"].ToString(), Session["UserGroup"].ToString(), "ReasonCode Configurtion", "Yet to Authorize");
        //                    lblMsg.ForeColor = System.Drawing.Color.Green;
        //                    lblMsg.Text = "Reason Code Details yet to Authorize";
        //                }
        //                ObjReason.GridPopulate(grvRemarks, Session["FinID"].ToString());
        //                ClearAll();
        //            }

        //        if (Session["MODE"].ToString() == "C" || Session["MODE"].ToString() == "D")
        //        {
        //            if (Session["MODE"].ToString() == "D")
        //            {
        //                if (Save_Flag == 2)
        //                {
        //                    //TO UPDATE THE EXISTING REASON CODE IN RECON_RESONCODECONFIG TABLE

        //                        ObjReason.FIN_ID = Session["FinID"].ToString();
        //                        ObjReason.REASON = txtReason.Text;

        //                        ObjReason.REASON_CODE = ViewState["REASON_CODE"].ToString();

        //                                Message = ObjReason.UpdateReason();


        //                        //ShowMsg(Message);
        //                        if (ApproveRejectStatus == "D")
        //                        {
        //                            ObjReason.AuditTrail(Session["FinID"].ToString(), Session["UserName"].ToString(), Session["UserGroup"].ToString(), "ReasonCode Configurtion", "Updated");
        //                            lblMsg.ForeColor = System.Drawing.Color.Green;
        //                            lblMsg.Text = "Reason Code Details Updated Successfully";
        //                        }
        //                        ObjReason.GridPopulate(grvRemarks, Session["FinID"].ToString());
        //                        ClearAll();
        //                    }



        //                }
        //            }
        //            if (Session["MODE"].ToString() == "C")
        //            {
        //                btnSave.Text = "Authorize";
        //                btnCancel.Text = "Reject";
        //                btnSave.Visible = true;
        //                btnCancel.Visible = true;
        //                ApproveRejectStatus = "A";
        //                lbl1reason.Visible = false;
        //                ddlReason.Visible = false;
        //                lblRemarks.Visible = false;
        //                txtRemarks.Visible = false;
        //                Message = ObjReason.UpdateReasonChecker(ViewState["REASON_CODE"].ToString(), ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text, "");
        //                ObjReason.GridPopulate(grvRemarks, Session["FinID"].ToString());
        //                //ShowMsg(Message);
        //                if (ApproveRejectStatus == "A")
        //                {
        //                    ObjReason.AuditTrail(Session["FinID"].ToString(), Session["UserName"].ToString(), Session["UserGroup"].ToString(), "ReasonCode Configurtion", "Authorized");
        //                    lblMsg.ForeColor = System.Drawing.Color.Green;
        //                    lblMsg.Text = "Reason Code Details Approved Successfully";
        //                }
        //            }
        //        }
        //    catch (Exception Ex)
        //    {
        //        lblMsg.ForeColor = System.Drawing.Color.Red;
        //        lblMsg.Text = Ex.Message;
        //    }
        //    finally
        //    {
        //    }

        //}


        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (Session["Mode"].ToString() == "C")
                {
                    lblReason.Visible = true;
                    lbl1reason.Visible = true;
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
                            ShowMsg(ObjReason.ManipulateReasonConfiguration(string.Empty, txtReason.Text, "Delete", ViewState["KeyValue"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "DD"));
                            lblMsg.Visible = true;
                        }
                        else
                        {
                            ShowMsg(ObjReason.ManipulateReasonConfiguration(string.Empty, txtReason.Text, "Delete", ViewState["KeyValue"].ToString(), "R", ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim()));
                            lblMsg.Visible = true;
                        }
                        ObjReason.GridPopulation(grvRemarks, HttpContext.Current.Session["FinID"].ToString());
                        ClearAll();
                        txtReason.Enabled = false;
                        txtRemarks.Text = string.Empty;
                        txtRemarks.Enabled = false;
                        ddlReason.Enabled = false;
                        
                    }
                }

                else if (Session["Mode"].ToString() == "D")
                {
                    ShowMsg(ObjReason.ManipulateReasonConfiguration(HttpContext.Current.Session["FinID"].ToString(), txtReason.Text, "Delete", ViewState["KeyValue"].ToString(), "", ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim()));
                    ObjReason.GridPopulation(grvRemarks, HttpContext.Current.Session["FinID"].ToString());
                    lblMsg.Visible = true;
                    ClearAll();
                }

                else if (Session["Mode"].ToString() == "M")
                {
                    ShowMsg(ObjReason.ManipulateReasonConfiguration(string.Empty, txtReason.Text, "Delete", ViewState["KeyValue"].ToString(), string.Empty, string.Empty, "P"));
                    ObjReason.GridPopulation(grvRemarks, HttpContext.Current.Session["FinID"].ToString());
                    lblMsg.Visible = true;
                    ClearAll();
                }
            }

            catch (Exception ex)
            {
                ObjReason.Write("Error Catched: On Deleting the Institution,'" + ex.Message.ToString() + "'", Session["LogFileName"].ToString());
                ObjReason.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Financial Details", ex.Message.ToString());
            }
        }

        //protected void btnDelete_Click(object sender, EventArgs e)
        //{
        //    if (Session["UserName"] == null)
        //    {
        //        Session.Abandon();
        //        Response.Redirect("Default.aspx");
        //        return;
        //    }
        //    try
        //    {
        //        if (Session["MODE"].ToString() == "D")
        //        {
        //            //TO DELETE THE RECORD IN THE RECON_ENTITY TABLE
        //            ShowMsg(ObjReason.DeleteReasonCode(ViewState["REASON_CODE"].ToString(), HFinID.Value));
        //            //Message = ObjReason.DeleteReasonCode(ViewState["REASON_CODE"].ToString(), HFinID.Value);
        //            if (ApproveRejectStatus == "D")
        //            {
        //                ObjReason.AuditTrail(Session["FinID"].ToString(), Session["UserName"].ToString(), Session["UserGroup"].ToString(), "ReasonCode Configurtion", "Deleted");
        //                lblMsg.Text = "Reason Code Details Deleted Successfully";
        //            }
        //            ObjReason.GridPopulate(grvRemarks, Session["FinID"].ToString());
        //            grvRemarks.SelectedIndex = -1;
        //            ClearAll();
        //        }
        //    }
        //    catch (Exception Ex)
        //    {
        //        ShowMsg(Ex.Message);
        //    }
        //    finally
        //    {
        //    }
        //}


        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ClearAll();
            lockTextBoxes();
            txtReason.Enabled = false;
            Response.Redirect("Recon.aspx");

        }
        //protected void btnCancel_Click(object sender, EventArgs e)
        //{
        //    ClearAll();
        //    if (Session["MODE"].ToString() == "C")
        //    {
        //        lbl1reason.Visible = true;
        //        ddlReason.Visible = true;
        //        lblRemarks.Visible = true;
        //        txtRemarks.Visible = true;
        //        ApproveRejectStatus = "R";
        //        btnSave.Text = "Authorize";
        //        btnCancel.Text = "De-Authorize";
        //        btnSave.Visible = true;
        //        btnCancel.Visible = true;
        //        if (ddlReason.SelectedValue == "0" || txtRemarks.Text == "")
        //        {
        //            lblMsg.ForeColor = System.Drawing.Color.Red;
        //            lblMsg.Text = "Please Select Reason for De-Authorize and Enter Remarks";
        //            //Message = "Please Select Reason for De-Authorize and Enter Remarks";
        //            //ShowMsg(Message);
        //            return;
        //        }

        //        Message = ObjReason.UpdateReasonChecker(ViewState["REASON_CODE"].ToString(), ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text, HStatus.Value);
        //        //ShowMsg(Message);
        //        if (ApproveRejectStatus == "R")
        //        {
        //            lblMsg.ForeColor = System.Drawing.Color.Red;
        //            lblMsg.Text = "Reason Code Details has been De-Authorized";
        //            ddlReason.SelectedValue = "0";
        //            txtRemarks.Text = "";

        //            ObjReason.AuditTrail(Session["FinID"].ToString(), Session["UserName"].ToString(), Session["UserGroup"].ToString(), "ReasonCode Configurtion", "Declained");
        //        }
        //        ObjReason.GridPopulation(grvRemarks, Session["FinID"].ToString());
        //    }
        //}
        protected void grvRemarks_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (Session["MODE"].ToString() == "C")
                {
                    lockTextBoxes();
                    lblReason.Visible = false;
                    ddlReason.Visible = false;
                    txtRemarks.Visible = false;
                    lblRemarks.Visible = false;
                    btnDelete.Text = "De-Authorize";
                    btnDelete.Visible = true;
                    btnCancel.Visible = false;
                    btnDelete.Enabled = true;
                    btnEdit.Visible = false;
                    btnNew.Visible = false;
                    btnSave.Visible = true;
                    btnSave.Text = "Authorize";
                    ViewState["DelFlag"] = "P";
                    
                }
                else
                {
                    lockTextBoxes();
                    btnNew.Visible = false;
                    btnEdit.Visible = true;
                    btnSave.Visible = false;
                    btnDelete.Visible = true;
                    btnDelete.Enabled = true;
                    ViewState["Save_Flag"] = "Update";
                    ViewState["DelFlag"] = "P";
                }
                ViewState["Save_Flag"] = "Update";
                ViewState["KeyValue"] = grvRemarks.Rows[grvRemarks.SelectedIndex].Cells[1].Text.Trim();
                ViewState["DelFlag"] = grvRemarks.Rows[grvRemarks.SelectedIndex].Cells[10].Text.Trim();
                HFinID.Value = grvRemarks.Rows[grvRemarks.SelectedIndex].Cells[0].Text.Trim();
                txtReason.Text = grvRemarks.Rows[grvRemarks.SelectedIndex].Cells[2].Text.Trim();

                HStatus.Value = grvRemarks.Rows[grvRemarks.SelectedIndex].Cells[8].Text.Trim();

                // ViewState["Save_Flag"] = 2;



            }
            catch (Exception ex)
            {
                string err = ex.Message;
            }

        }
        protected void ddlPostingFlag_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }

        }

        protected void grvRemarks_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
            }

            if (Session["MODE"].ToString() == "M")
            {
                //e.Row.Cells[9].Style.Add("display", "none");
                //e.Row.Cells[10].Style.Add("display", "none");
                //e.Row.Cells[11].Style.Add("display", "none");
                //e.Row.Cells[12].Style.Add("display", "none");
                //e.Row.Cells[13].Style.Add("display", "none");
                //e.Row.Cells[14].Style.Add("display", "none");

            }
            else if (Session["MODE"].ToString() == "C")
            {

            }
            else if (Session["MODE"].ToString() == "D")
            {
                //e.Row.Cells[8].Style.Add("display", "none");
                //e.Row.Cells[9].Style.Add("display", "none");
                //e.Row.Cells[10].Style.Add("display", "none");
                //e.Row.Cells[11].Style.Add("display", "none");
                //e.Row.Cells[12].Style.Add("display", "none");
                //e.Row.Cells[13].Style.Add("display", "none");
                //e.Row.Cells[14].Style.Add("display", "none");
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (Session["MODE"].ToString() == "M" || Session["MODE"].ToString() == "C")
                {
                    //if (e.Row.Cells[13].Text == "0")
                    //{
                    //    e.Row.Cells[13].Text = "";
                    //}
                    //else
                    //{
                    //    string Reason_code = e.Row.Cells[13].Text.ToString();
                    //   string Reason = ObjReason.BindReasonForGridCell(Reason_code);
                    //    e.Row.Cells[13].Text = Reason;
                }
            }
        }
    }
}

