using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;
using Recon_Common;
using ReconDAL;
using System.Data;

namespace StarRecon
{
    public partial class Config_Recon : System.Web.UI.Page
    {
        BL_Config_Recon ObjRecon = new BL_Config_Recon();
        public string ScreenName = "Reconcilation Configuration";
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
                lockTextBoxes(ajaxTabContainer.ActiveTabIndex);
                ObjRecon.Write("PurgeConfig:- Sql Connection Open", Session["LogFileName"].ToString());
                if (!IsPostBack)
                {
                    ObjRecon.Write("Menu Configuration Screen", Session["LogFileName"].ToString());
                    ObjRecon.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "PurgeConfig", "Purge Configuration Screen");
                    ObjRecon.BindFinancial(ddlFinName, ScreenName, true);
                    ObjRecon.BindReasonCode(ddlReason, Session["FinId"].ToString(), ScreenName);
                    ObjRecon.BindReasonCode(ddlReason1, Session["FinId"].ToString(), ScreenName);
                    ObjRecon.BindReasonCode(ddlReason2, Session["FinId"].ToString(), ScreenName);
                    //ObjRecon.BindEntity(ddlEntityName, ddlFinName.SelectedValue, ScreenName);
                    //ObjRecon.BindFinancial(ddlFinNameRule, ScreenName, true);
                    //ObjRecon.BindEntity(ddlentityrulbased, ddlFinName.SelectedValue, ScreenName);
                    //ObjRecon.BindEntity(ddlEntitydate2, ddlFinNameRule.SelectedValue, ScreenName);
                    //ObjRecon.BindEntity(ddlEntitydate4, ddlFinNameRule.SelectedValue, ScreenName);
                    //ObjRecon.BindEntity(ddlpersont2, ddlFinNameRule.SelectedValue, ScreenName);
                    //ObjRecon.BindEntity(ddlpersont4, ddlFinNameRule.SelectedValue, ScreenName);
                    //ObjRecon.BindEntity(ddlentityrange2, ddlFinNameRule.SelectedValue, ScreenName);
                    //ObjRecon.BindEntity(ddlentityAMt2, ddlFinNameRule.SelectedValue, ScreenName);
                    //ObjRecon.BindEntity(ddlentityAMt4, ddlFinNameRule.SelectedValue, ScreenName);
                    ObjRecon.BindTblField(ddlFieldName, "RECON_UPLOAD", ScreenName);
                    ObjRecon.BindFinancial(ddlFinNameDispute, ScreenName, true);
                    ObjRecon.BindFinancial(ddlFinNameRule, ScreenName, true);
                    //ObjRecon.BindEntity(ddlEntityDispute, ddlFinNameDispute.SelectedValue, ScreenName);
                    ddlFinName.Enabled = true;
                    ddlFinNameDispute.Enabled = true;
                    ddlFinNameRule.Enabled = true;
                    //Default Vaules
                    txtlessthandate.Text = "0";
                    txtmorethan.Text = "0";
                    txtamountless.Text = "0";
                    txtamtmore.Text = "0";
                    txtfrmamt.Text = "0";
                    txttoamt.Text = "0";
                    txtamt1.Text = "0";
                    txtamt2.Text = "0";
                }
                lblSLM1.Text = "If " + ddlFieldName.SelectedItem.Text + " in";
                lblmorethan.Text = "If " + ddlFieldName.SelectedItem.Text + " in";
                lblpersentless.Text = "If " + ddlFieldName.SelectedItem.Text + " in";
                lblpersenmorethan.Text = "If " + ddlFieldName.SelectedItem.Text + " in";
                lblrange.Text = "If " + ddlFieldName.SelectedItem.Text + " in";
                lblamontlessthan.Text = "If " + ddlFieldName.SelectedItem.Text + " in";
                lblamtmorethan.Text = "If " + ddlFieldName.SelectedItem.Text + " in";

                //lblfromlessthan.Text = ddlentityrulbased.SelectedItem.Text;
                //lblfrommorethan.Text = ddlentityrulbased.SelectedItem.Text;
                //lblpersentmore.Text = ddlentityrulbased.SelectedItem.Text;
                //lblpersentlessfrom.Text = ddlentityrulbased.SelectedItem.Text;
                //lblrangeless.Text = ddlentityrulbased.SelectedItem.Text;
                //lblamtless.Text = ddlentityrulbased.SelectedItem.Text;
                //lblamtmore.Text = ddlentityrulbased.SelectedItem.Text;

                //ddlFinNameRule.Enabled = false;
                //ddlFinName.Enabled = false;
                //ddlFinNameDispute.Enabled = false;


            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    ObjRecon.Write("GenConfig:-Exception: " + ex.Message, Session["LogFileName"].ToString());
                    
                }
            }
        }
        protected void btnNew_Click(object sender, EventArgs e)
        {
            int Save_Flag = 0;

            ViewState["Save_Flag"] = "";


            ObjRecon.Write("Call the Function clearAll(),", Session["LogFileName"].ToString());


            ObjRecon.Write("Call the Function unlockTextBoxes(),", Session["LogFileName"].ToString());

            //if (ajaxTabContainer.ActiveTabIndex == 0)
            //{


            //}

            //if (ajaxTabContainer.ActiveTabIndex == 2)
            //{

            //}

            Save_Flag = 1;
            ViewState["Save_Flag"] = Save_Flag;
        }
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            if (ajaxTabContainer.ActiveTabIndex == 0)
            {
                unlockTextBoxes(0);
                ObjRecon.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());
                btnEdit.Enabled = false;
                btnSave.Enabled = true;
            }
            if (ajaxTabContainer.ActiveTabIndex == 1)
            {
                unlockTextBoxes(1);
                ObjRecon.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());
                btnEdit.Enabled = false;
                btnSave.Enabled = true;
            }
            if (ajaxTabContainer.ActiveTabIndex == 2)
            {
                unlockTextBoxes(2);
                ObjRecon.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());
                btnEdit.Enabled = false;
                btnSave.Enabled = true;
            }

        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }

            try
            {
                string Msg = string.Empty;
                if (ajaxTabContainer.ActiveTabIndex == 0)
                {
                    //if (ObjRecon.CheckFinEntity(Session["FinID"].ToString(), ddlEntityName.SelectedValue) == false)
                    //{
                    //    Msg = ObjRecon.ManipulatePendingdays(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtPending.Text, txtPurgeMonth.Text, "Insert");
                    //}
                    //else
                    //{
                    //    Msg = ObjRecon.ManipulatePendingdays(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtPending.Text, txtPurgeMonth.Text, "Update");
                    //}
                    //ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + Msg + "');", true);



                    try
                    {
                        if (Session["Mode"].ToString() == "M")
                        {

                            if (!ObjRecon.CheckFinEntity(ddlFinName.SelectedValue, ddlEntityName.SelectedValue))
                                {                                    
                                    ShowMsg(ObjRecon.ManipulatePendingdays(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtPending.Text, txtPurgeMonth.Text, "Insert", string.Empty, string.Empty, string.Empty));
                                    
                                }
                                else
                                {                                    
                                    ShowMsg(ObjRecon.ManipulatePendingdays(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtPending.Text, txtPurgeMonth.Text, "Update", string.Empty, string.Empty, string.Empty));
                                }                           

                           
                        }

                        else if (Session["Mode"].ToString() == "D")
                        {

                            if (ObjRecon.CheckFinEntity(Session["FinID"].ToString(), ddlEntityName.SelectedValue) == false)
                                {
                                    ShowMsg(ObjRecon.ManipulatePendingdays(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtPending.Text, txtPurgeMonth.Text, "Insert", string.Empty, string.Empty, string.Empty));
                                    
                                }
                                else
                                {
                                    ShowMsg(ObjRecon.ManipulatePendingdays(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtPending.Text, txtPurgeMonth.Text, "Update", string.Empty, string.Empty, string.Empty));
                                }
                            
                            
                        }
                        else if (Session["Mode"].ToString() == "C")
                        {

                            ShowMsg(ObjRecon.ManipulatePendingdays(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtPending.Text, txtPurgeMonth.Text, "Update", string.Empty, string.Empty, string.Empty));
                            
                        }
                        else
                        {
                            ShowMsg(ObjRecon.ManipulatePendingdays(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtPending.Text, txtPurgeMonth.Text, "Update", string.Empty, string.Empty, string.Empty));
                        }
                        //clearAll();
                        clearAll(0);
                    }
                    catch (Exception Ex)
                    {
                        ShowMsg(Ex.Message);
                    }






                }
                else if (ajaxTabContainer.ActiveTabIndex == 1)
                {
                    //    if (ObjRecon.CheckexsitsRuleBased(Session["FinID"].ToString(), ddlEntityDispute.SelectedValue, ddlFieldName.SelectedItem.Text) == true)
                    //    {
                    //        Msg = ObjRecon.ManipulateRuleBased(ddlFinNameRule.SelectedValue, ddlentityrulbased.SelectedValue, ddlFieldName.SelectedItem.Text, txtlessthandate.Text, ddlEntitydate2.SelectedValue, txtmorethan.Text, ddlEntitydate4.SelectedValue, txtamountless.Text, ddlpersont2.SelectedValue, txtamtmore.Text, ddlpersont4.SelectedValue, txtfrmamt.Text, txttoamt.Text, ddlentityrange2.SelectedValue, txtamt1.Text, ddlentityAMt2.SelectedValue, txtamt2.Text, ddlentityAMt4.SelectedValue, "Insert");
                    //    }
                    //    else
                    //    {
                    //        Msg = ObjRecon.ManipulateRuleBased(ddlFinNameRule.SelectedValue, ddlentityrulbased.SelectedValue, ddlFieldName.SelectedItem.Text, txtlessthandate.Text, ddlEntitydate2.SelectedValue, txtmorethan.Text, ddlEntitydate4.SelectedValue, txtamountless.Text, ddlpersont2.SelectedValue, txtamtmore.Text, ddlpersont4.SelectedValue, txtfrmamt.Text, txttoamt.Text, ddlentityrange2.SelectedValue, txtamt1.Text, ddlentityAMt2.SelectedValue, txtamt2.Text, ddlentityAMt4.SelectedValue, "Update");
                    //    }
                    //    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + Msg + "');", true);


                    try
                    {
                        if (Session["Mode"].ToString() == "M")
                        {

                            if (!ObjRecon.CheckexsitsRuleBased(Session["FinID"].ToString(), ddlentityrulbased.SelectedValue, ddlFieldName.SelectedItem.Text))
                            {
                                ShowMsg(ObjRecon.ManipulateRuleBased(ddlFinNameRule.SelectedValue, ddlentityrulbased.SelectedValue, ddlFieldName.SelectedItem.Text, txtlessthandate.Text, ddlEntitydate2.SelectedValue, txtmorethan.Text, ddlEntitydate4.SelectedValue, txtamountless.Text, ddlpersont2.SelectedValue, txtamtmore.Text, ddlpersont4.SelectedValue, txtfrmamt.Text, txttoamt.Text, ddlentityrange2.SelectedValue, txtamt1.Text, ddlentityAMt2.SelectedValue, txtamt2.Text, ddlentityAMt4.SelectedValue, "Insert", string.Empty, string.Empty, string.Empty));

                            }
                            else
                            {
                                ShowMsg(ObjRecon.ManipulateRuleBased(ddlFinNameRule.SelectedValue, ddlentityrulbased.SelectedValue, ddlFieldName.SelectedItem.Text, txtlessthandate.Text, ddlEntitydate2.SelectedValue, txtmorethan.Text, ddlEntitydate4.SelectedValue, txtamountless.Text, ddlpersont2.SelectedValue, txtamtmore.Text, ddlpersont4.SelectedValue, txtfrmamt.Text, txttoamt.Text, ddlentityrange2.SelectedValue, txtamt1.Text, ddlentityAMt2.SelectedValue, txtamt2.Text, ddlentityAMt4.SelectedValue, "Update", string.Empty, string.Empty, string.Empty));
                            }


                        }

                        else if (Session["Mode"].ToString() == "D")
                        {

                            //if (ObjRecon.CheckexsitsRuleBased(Session["FinID"].ToString(), ddlEntityDispute.SelectedValue, ddlFieldName.SelectedItem.Text)==false)
                            if (ObjRecon.CheckexsitsRuleBased(Session["FinID"].ToString(), ddlentityrulbased.SelectedValue, ddlFieldName.SelectedItem.Text) == false)
                            {
                                ShowMsg(ObjRecon.ManipulateRuleBased(ddlFinNameRule.SelectedValue, ddlentityrulbased.SelectedValue, ddlFieldName.SelectedItem.Text, txtlessthandate.Text, ddlEntitydate2.SelectedValue, txtmorethan.Text, ddlEntitydate4.SelectedValue, txtamountless.Text, ddlpersont2.SelectedValue, txtamtmore.Text, ddlpersont4.SelectedValue, txtfrmamt.Text, txttoamt.Text, ddlentityrange2.SelectedValue, txtamt1.Text, ddlentityAMt2.SelectedValue, txtamt2.Text, ddlentityAMt4.SelectedValue, "Insert", string.Empty, string.Empty, string.Empty));

                            }
                            else
                            {
                                ShowMsg(ObjRecon.ManipulateRuleBased(ddlFinNameRule.SelectedValue, ddlentityrulbased.SelectedValue, ddlFieldName.SelectedItem.Text, txtlessthandate.Text, ddlEntitydate2.SelectedValue, txtmorethan.Text, ddlEntitydate4.SelectedValue, txtamountless.Text, ddlpersont2.SelectedValue, txtamtmore.Text, ddlpersont4.SelectedValue, txtfrmamt.Text, txttoamt.Text, ddlentityrange2.SelectedValue, txtamt1.Text, ddlentityAMt2.SelectedValue, txtamt2.Text, ddlentityAMt4.SelectedValue, "Update", string.Empty, string.Empty, string.Empty));
                            }


                        }
                        else if (Session["Mode"].ToString() == "C")
                        {

                            ShowMsg(ObjRecon.ManipulateRuleBased(ddlFinNameRule.SelectedValue, ddlentityrulbased.SelectedValue, ddlFieldName.SelectedItem.Text, txtlessthandate.Text, ddlEntitydate2.SelectedValue, txtmorethan.Text, ddlEntitydate4.SelectedValue, txtamountless.Text, ddlpersont2.SelectedValue, txtamtmore.Text, ddlpersont4.SelectedValue, txtfrmamt.Text, txttoamt.Text, ddlentityrange2.SelectedValue, txtamt1.Text, ddlentityAMt2.SelectedValue, txtamt2.Text, ddlentityAMt4.SelectedValue, "Update", string.Empty, string.Empty, string.Empty));

                        }
                        else
                        {
                            ShowMsg(ObjRecon.ManipulateRuleBased(ddlFinNameRule.SelectedValue, ddlentityrulbased.SelectedValue, ddlFieldName.SelectedItem.Text, txtlessthandate.Text, ddlEntitydate2.SelectedValue, txtmorethan.Text, ddlEntitydate4.SelectedValue, txtamountless.Text, ddlpersont2.SelectedValue, txtamtmore.Text, ddlpersont4.SelectedValue, txtfrmamt.Text, txttoamt.Text, ddlentityrange2.SelectedValue, txtamt1.Text, ddlentityAMt2.SelectedValue, txtamt2.Text, ddlentityAMt4.SelectedValue, "Update", string.Empty, string.Empty, string.Empty));
                        }
                        //clearAll();
                        clearAll(1);
                    }
                    catch (Exception Ex)
                    {
                        ShowMsg(Ex.Message);
                    }
                    
                
                }

                else
                {
                    //if (ObjRecon.CheckDisputeFinEntity(Session["FinID"].ToString(), ddlEntityDispute.SelectedValue) == false)
                    //{
                    //    Msg = ObjRecon.ManipulateDisputeManagement(ddlFinNameDispute.SelectedValue, ddlEntityDispute.SelectedValue, txtOutCust.Text, txtOurRep.Text, txtOtherCust.Text, txtOtherRep.Text, txtCredit.Text, txtDebit.Text, "Insert");
                    //}
                    //else
                    //{
                    //    Msg = ObjRecon.ManipulateDisputeManagement(ddlFinNameDispute.SelectedValue, ddlEntityDispute.SelectedValue, txtOutCust.Text, txtOurRep.Text, txtOtherCust.Text, txtOtherRep.Text, txtCredit.Text, txtDebit.Text, "Update");
                    //}
                    //ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + Msg + "');", true);

                    try
                    {
                        if (Session["Mode"].ToString() == "M")
                        {

                            if (!ObjRecon.CheckDisputeFinEntity(Session["FinID"].ToString(), ddlEntityDispute.SelectedValue))
                            {
                                ShowMsg(ObjRecon.ManipulateDisputeManagement(Session["FinID"].ToString(), ddlEntityDispute.SelectedValue, txtOutCust.Text, txtOurRep.Text, txtOtherCust.Text, txtOtherRep.Text, txtCredit.Text, txtDebit.Text, "Insert", string.Empty, string.Empty, string.Empty));

                            }
                            else
                            {
                                ShowMsg(ObjRecon.ManipulateDisputeManagement(Session["FinID"].ToString(), ddlEntityDispute.SelectedValue, txtOutCust.Text, txtOurRep.Text, txtOtherCust.Text, txtOtherRep.Text, txtCredit.Text, txtDebit.Text, "Update", string.Empty, string.Empty, string.Empty));
                            }


                        }

                        else if (Session["Mode"].ToString() == "D")
                        {

                            if (!ObjRecon.CheckDisputeFinEntity(Session["FinID"].ToString(), ddlEntityDispute.SelectedValue))
                            {
                                ShowMsg(ObjRecon.ManipulateDisputeManagement(Session["FinID"].ToString(), ddlEntityDispute.SelectedValue, txtOutCust.Text, txtOurRep.Text, txtOtherCust.Text, txtOtherRep.Text, txtCredit.Text, txtDebit.Text, "Insert", string.Empty, string.Empty, string.Empty));

                            }
                            else
                            {
                                ShowMsg(ObjRecon.ManipulateDisputeManagement(Session["FinID"].ToString(), ddlEntityDispute.SelectedValue, txtOutCust.Text, txtOurRep.Text, txtOtherCust.Text, txtOtherRep.Text, txtCredit.Text, txtDebit.Text, "Update", string.Empty, string.Empty, string.Empty));
                            }


                        }
                        else if (Session["Mode"].ToString() == "C")
                        {

                            ShowMsg(ObjRecon.ManipulateDisputeManagement(Session["FinID"].ToString(), ddlEntityDispute.SelectedValue, txtOutCust.Text, txtOurRep.Text, txtOtherCust.Text, txtOtherRep.Text, txtCredit.Text, txtDebit.Text, "Update", string.Empty, string.Empty, string.Empty));

                        }
                        else
                        {
                            ShowMsg(ObjRecon.ManipulateDisputeManagement(Session["FinID"].ToString(), ddlEntityDispute.SelectedValue, txtOutCust.Text, txtOurRep.Text, txtOtherCust.Text, txtOtherRep.Text, txtCredit.Text, txtDebit.Text, "Update", string.Empty, string.Empty, string.Empty));
                        }
                        //clearAll();
                        clearAll(2);
                    }
                    catch (Exception Ex)
                    {
                        ShowMsg(Ex.Message);
                    }
                }
            }

            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
            }


        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            //{
            //    Session.Abandon();
            //    Response.Redirect("Default.aspx");
            //    return;
            //}
            try
            {

                string Msg = string.Empty;
                if (ajaxTabContainer.ActiveTabIndex == 0)
                {

                    if (Session["Mode"].ToString() == "C")
                    {
                        //string Msg = string.Empty;
                        lblReason.Visible = true;
                        ddlReason.Visible = true;
                        ddlReason.Enabled = true;
                        txtRemarks.Enabled = true;
                        txtRemarks.Visible = true;
                        lblRemark.Visible = true;
                        if (ddlReason.SelectedItem.Text == "--Select--" && txtRemarks.Text == string.Empty)
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Eneter Remarks and Reason');", true);
                            return;
                        }
                        else
                        {
                        //Msg = (ObjRecon.ManipulatePendingdays(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtPending.Text, txtPurgeMonth.Text, "Delete", string.Empty, string.Empty, "A"));
                            ShowMsg(ObjRecon.ManipulatePendingdays(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtPending.Text, txtPurgeMonth.Text, "Delete", ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "R"));

                        }
                    }
                    else
                    {
                    }

                }
                else if (ajaxTabContainer.ActiveTabIndex == 1)
                {
                    if (Session["Mode"].ToString() == "C")
                    {
                        //Msg = (ObjRecon.ManipulateRuleBased(ddlFinNameRule.SelectedValue, ddlentityrulbased.SelectedValue, ddlFieldName.SelectedItem.Text, txtlessthandate.Text, ddlEntitydate2.SelectedValue, txtmorethan.Text, ddlEntitydate4.SelectedValue, txtamountless.Text, ddlpersont2.SelectedValue, txtamtmore.Text, ddlpersont4.SelectedValue, txtfrmamt.Text, txttoamt.Text, ddlentityrange2.SelectedValue, txtamt1.Text, ddlentityAMt2.SelectedValue, txtamt2.Text, ddlentityAMt4.SelectedValue, "Delete", string.Empty, string.Empty, "A"));
                        //ShowMsg(ObjRecon.ManipulateRuleBased(ddlFinNameRule.SelectedValue, ddlentityrulbased.SelectedValue, ddlFieldName.SelectedItem.Text, txtlessthandate.Text, ddlEntitydate2.SelectedValue, txtmorethan.Text, ddlEntitydate4.SelectedValue, txtamountless.Text, ddlpersont2.SelectedValue, txtamtmore.Text, ddlpersont4.SelectedValue, txtfrmamt.Text, txttoamt.Text, ddlentityrange2.SelectedValue, txtamt1.Text, ddlentityAMt2.SelectedValue, txtamt2.Text, ddlentityAMt4.SelectedValue, "Delete", ddlReason1.SelectedValue.ToString(), txtRemarks1.Text.Trim(), "R"));
                       
                            //string Msg = string.Empty;
                            lblReason1.Visible = true;
                            ddlReason1.Visible = true;
                            ddlReason1.Enabled = true;
                            txtRemarks1.Enabled = true;
                            txtRemarks1.Visible = true;
                            lblRemark1.Visible = true;
                            if (ddlReason1.SelectedItem.Text == "--Select--" && txtRemarks1.Text == string.Empty)
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Eneter Remarks and Reason');", true);
                                return;
                            }
                            else
                            {
                                ShowMsg(ObjRecon.ManipulateRuleBased(ddlFinNameRule.SelectedValue, ddlentityrulbased.SelectedValue, ddlFieldName.SelectedItem.Text, txtlessthandate.Text, ddlEntitydate2.SelectedValue, txtmorethan.Text, ddlEntitydate4.SelectedValue, txtamountless.Text, ddlpersont2.SelectedValue, txtamtmore.Text, ddlpersont4.SelectedValue, txtfrmamt.Text, txttoamt.Text, ddlentityrange2.SelectedValue, txtamt1.Text, ddlentityAMt2.SelectedValue, txtamt2.Text, ddlentityAMt4.SelectedValue, "Delete", ddlReason1.SelectedValue.ToString(), txtRemarks1.Text.Trim(), "R"));
                            }
                        }
                        else
                        {
                        }

                    }
                
                if (ajaxTabContainer.ActiveTabIndex == 2)
                {

                    if (Session["Mode"].ToString() == "C")
                    {
                        //string Msg = string.Empty;
                        lblReason2.Visible = true;
                        ddlReason2.Visible = true;
                        ddlReason2.Enabled = true;
                        txtRemarks2.Enabled = true;
                        txtRemarks2.Visible = true;
                        lblRemark2.Visible = true;
                        if (ddlReason2.SelectedItem.Text == "--Select--" && txtRemarks2.Text == string.Empty)
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Eneter Remarks and Reason');", true);
                            return;
                        }
                        else
                        {
                            ShowMsg(ObjRecon.ManipulateDisputeManagement(Session["FinID"].ToString(), ddlEntityDispute.SelectedValue, txtOutCust.Text, txtOurRep.Text, txtOtherCust.Text, txtOtherRep.Text, txtCredit.Text, txtDebit.Text, "Delete", ddlReason2.SelectedValue.ToString(), txtRemarks2.Text.Trim(), "R"));
                           
                        }
                    }
                    else
                    {
                    }

                }
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }


           

        }
        //private void ShowMsg(string Msg)
        //{
            
        //    ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
        //}

        //private void ShowMsg(string Msg)
        //{
        //    ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
        //    lblMsg.Visible = true;
        //    if (Session["Mode"].ToString() == "M")
        //        lblMsg.Text = "Pending Days Yet to Authorize...!";
        //    else if (Session["Mode"].ToString() == "C" )
        //    {
        //        if (ddlReason.SelectedValue == "0" && txtRemarks.Text == null)
        //            lblMsg.Text = "Pending Days Authorized Successfully...!";
        //        else
        //            lblMsg.Text = "Pending Days De-Authorized Successfully...!";
        //    }
        //    else if (Session["Mode"].ToString() == "D")
        //    {
               
        //            lblMsg.Text = "Pending Days Updated Successfully...!";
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

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            if (ajaxTabContainer.ActiveTabIndex == 0)
            {
                clearAll(0);
                Response.Redirect("Recon.aspx", false);
            }
            else if (ajaxTabContainer.ActiveTabIndex == 1)
            {
                clearAll(1);
                Response.Redirect("Recon.aspx", false);
            }
            else
            {
                clearAll(2);
                Response.Redirect("Recon.aspx", false);
            }
            ObjRecon.Write("Call the Function clearAll(),", Session["LogFileName"].ToString());
        }
        protected void ddlEntityDispute_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataSet DS = ObjRecon.PupulateDisputeConfig(ddlFinNameDispute.SelectedValue, ddlEntityDispute.SelectedValue);
            if (DS.Tables[0].Rows.Count != 0)
            {
                txtOutCust.Text = DS.Tables[0].Rows[0][0].ToString();
                txtOurRep.Text = DS.Tables[0].Rows[0][1].ToString();
                txtOtherCust.Text = DS.Tables[0].Rows[0][2].ToString();
                txtOtherRep.Text = DS.Tables[0].Rows[0][3].ToString();
                txtCredit.Text = DS.Tables[0].Rows[0][4].ToString();
                txtDebit.Text = DS.Tables[0].Rows[0][5].ToString();
            }
            else
            {
                txtOutCust.Text = "0";
                txtOurRep.Text = "0";
                txtOtherCust.Text = "0";
                txtOtherRep.Text = "0";
                txtCredit.Text = "0";
                txtDebit.Text = "0";
            }
        }
        void unlockTextBoxes(int ViewIndx)
        {
            if (ViewIndx == 0)
            {
                txtPending.ReadOnly = false;
                txtPurgeMonth.ReadOnly = false;
                //ddlFinName.Enabled = true;
                ddlEntityName.Enabled = true;

                //txtPending.Enabled = false;
                //txtPurgeMonth.Enabled = false;                
                //ddlEntityName.Enabled = true;
            }
            if (ViewIndx == 1)
            {
                txtlessthandate.ReadOnly = false;
                txtmorethan.ReadOnly = false;
                ddlEntitydate2.Enabled = true;
                ddlEntitydate4.Enabled = true;
                txtamountless.ReadOnly = false;
                ddlpersont2.Enabled = true;
                txtamtmore.ReadOnly = false;
                ddlpersont4.Enabled = true;
                txtfrmamt.ReadOnly = false;
                txttoamt.ReadOnly = false;
                ddlentityrange2.Enabled = true;
                txtamt1.ReadOnly = false;
                ddlentityAMt2.Enabled = true;
                txtamt2.ReadOnly = false;
                ddlentityAMt4.Enabled = true;
            }
            else if (ViewIndx == 2)
            {
                txtOutCust.ReadOnly = false;
                txtOtherCust.ReadOnly = false;
                txtOurRep.ReadOnly = false;
                txtOtherRep.ReadOnly = false;
                txtCredit.ReadOnly = false;
                txtDebit.ReadOnly = false;
                ddlEntityDispute.Enabled = true;
            }
            //txtOutCust.Text, txtOurRep.Text, txtOtherCust.Text, txtOtherRep.Text, txtCredit.Text, txtDebit.Text
            
        }
        protected void ddlEntityName_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataSet DS = ObjRecon.PupulatePendingDays1Config(ddlFinName.SelectedValue, ddlEntityName.SelectedValue);
            if (DS.Tables[0].Rows.Count != 0)
            {
                txtPending.Text = DS.Tables[0].Rows[0][0].ToString();
                txtPurgeMonth.Text = DS.Tables[0].Rows[0][1].ToString();

                if (Session["Mode"].ToString() == "M")
                {                    
                    btnDelete.Visible = false;                 
                    
                }
                else if (Session["Mode"].ToString() == "C")
                {                   
                    
                    btnSave.Visible = true;
                    btnSave.Text = "Authorize";
                    btnDelete.Visible = true;
                    btnDelete.Text = "De-Authorize";
                    btnEdit.Visible = false;
                    //btnCancel.Visible = true;
                    lblReason.Visible = true;
                    ddlReason.Visible = true;
                    ddlReason.Enabled = true;
                    txtRemarks.Enabled = true;
                    txtRemarks.Visible = true;
                    lblRemark.Visible = true;

                    if (txtPending.Text == string.Empty && txtPurgeMonth.Text == string.Empty)
                    { 
                    btnSave.Enabled = false;
                    btnDelete.Enabled = false;

                    }
                }
                else
                {                    
                    btnEdit.Visible = true;                    
                    btnCancel.Visible = true;
                    btnDelete.Visible = false; 
                }
            }
            else
            {
                txtPending.Text = "0";
                txtPurgeMonth.Text = "0";
            }
        }


        protected void ddlFieldName_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataSet DS = ObjRecon.PupulateFieldNameConfig(ddlFinNameRule.SelectedValue, ddlentityrulbased.SelectedValue, ddlFieldName.SelectedValue);
            if (DS.Tables[0].Rows.Count != 0)
            {
                
                txtlessthandate.Text= DS.Tables[0].Rows[0][0].ToString();
                ddlEntitydate2.SelectedValue= DS.Tables[0].Rows[0][1].ToString();
                txtmorethan.Text= DS.Tables[0].Rows[0][2].ToString();
                ddlEntitydate4.SelectedValue= DS.Tables[0].Rows[0][3].ToString();
                txtamountless.Text= DS.Tables[0].Rows[0][4].ToString();
                ddlpersont2.SelectedValue= DS.Tables[0].Rows[0][5].ToString();
                txtamtmore.Text= DS.Tables[0].Rows[0][6].ToString();
                ddlpersont4.SelectedValue= DS.Tables[0].Rows[0][7].ToString();
                txtfrmamt.Text= DS.Tables[0].Rows[0][8].ToString();
                txttoamt.Text= DS.Tables[0].Rows[0][9].ToString();
                ddlentityrange2.SelectedValue= DS.Tables[0].Rows[0][10].ToString();
                txtamt1.Text= DS.Tables[0].Rows[0][11].ToString();
                ddlentityAMt2.SelectedValue= DS.Tables[0].Rows[0][12].ToString();
                txtamt2.Text= DS.Tables[0].Rows[0][13].ToString();
                ddlentityAMt4.SelectedValue= DS.Tables[0].Rows[0][14].ToString();
                ddlEntityName.Enabled = false;


            }
            else 
            {
                txtlessthandate.Text = "0";
                //ddlEntitydate2.SelectedValue = ;
                txtmorethan.Text = "0";
                //ddlEntitydate4.SelectedValue = ;
                txtamountless.Text = "0";
                //ddlpersont2.SelectedValue = ;
                txtamtmore.Text = "0";
                //ddlpersont4.SelectedValue = ;
                txtfrmamt.Text = "0";
                txttoamt.Text = "0";
                //ddlentityrange2.SelectedValue = ;
                txtamt1.Text = "0";
                //ddlentityAMt2.SelectedValue = ;
                txtamt2.Text = "0";
                //ddlentityAMt4.SelectedValue = ;
            
            }
        }
        //TO CLEAR THE VALUES IN THIS PAGE
        private void clearAll(int ViewIndx)
        {
            if (ViewIndx == 0)
            {
                lockTextBoxes(0);
                ObjRecon.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());

                txtPending.Text = "0";
                txtPurgeMonth.Text = "0";
                ddlEntityName.SelectedIndex = -1;
            }
            if (ViewIndx == 1)
            {
                lockTextBoxes(1);
                ObjRecon.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());

                ddlentityrulbased.SelectedIndex = -1;
                ddlFieldName.SelectedIndex = -1;
                txtlessthandate.Text = "0";
                ddlEntitydate2.SelectedIndex = -1;
                txtmorethan.Text = "0";
                ddlEntitydate4.SelectedIndex = -1;
                txtamountless.Text = "0";
                ddlpersont2.SelectedIndex = -1;
                txtamtmore.Text = "0";
                ddlpersont4.SelectedIndex = -1;
                txtfrmamt.Text = "0";
                txttoamt.Text = "0";
                ddlentityrange2.SelectedIndex = -1;
                txtamt1.Text = "0";
                ddlentityAMt2.SelectedIndex = -1;
                txtamt2.Text = "0";
                ddlentityAMt4.SelectedIndex = -1;
                ddlReason1.SelectedIndex = -1;
                txtRemarks1.Text = "0";
            }
            if (ViewIndx == 2)
            {
                lockTextBoxes(1);
                ObjRecon.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());

                txtOutCust.Text = "0";
                txtOtherCust.Text = "0";
                txtOurRep.Text = "0";
                txtOtherRep.Text = "0";
                txtCredit.Text = "0";
                txtDebit.Text = "0";
                //ddlFinNameDispute.SelectedIndex = -1;
                ddlEntityDispute.SelectedIndex = -1;
            }


        }
        void lockTextBoxes(int ViewIndx)
        {
            if (ViewIndx == 0)
            {

                txtPending.ReadOnly = true;
                txtPurgeMonth.ReadOnly = true;
                //ddlFinName.Enabled = false;
                ddlEntityName.Enabled = true;

                //Changes by Rajesh
                //txtPending.Enabled = false;
                //txtPurgeMonth.Enabled = false;
                //ddlEntityName.Enabled = true;

                if (Session["Mode"].ToString() == "C")
                {
                    btnSave.Visible = true;                    
                    btnEdit.Visible = false;
                    btnDelete.Visible = true;
                    btnDelete.Text = "De-Authorize";
                    btnSave.Text = "Authorize";
                    ddlFinName.Enabled = true;
                    //ddlReason.Enabled = false;
                    //txtRemarks.Enabled = false;
                    btnCancel.Visible = false;
                    //lblReason.Enabled = false;
                    //lblRemark.Enabled = false;
                }
                else if (Session["Mode"].ToString() == "M")
                {
                    btnEdit.Visible = true;
                    btnSave.Visible = true;
                    btnDelete.Visible = false;
                }
                else
                {
                    btnEdit.Visible = true;
                    btnCancel.Visible = true;
                    btnDelete.Visible = false;
                }
                
                
            }
            else if (ViewIndx == 1)
            {
                //txtOutCust.ReadOnly = true;
                //txtOtherCust.ReadOnly = true;
                //txtOurRep.ReadOnly = true;
                //txtOtherRep.ReadOnly = true;
                //txtCredit.ReadOnly = true;
                //txtDebit.ReadOnly = true;

                txtlessthandate.ReadOnly = true;
                txtmorethan.ReadOnly = true;
                ddlEntitydate2.Enabled = false;
                ddlEntitydate4.Enabled = false;
                txtamountless.ReadOnly = true;
                ddlpersont2.Enabled = false;
                txtamtmore.ReadOnly = true;
                ddlpersont4.Enabled = false;
                txtfrmamt.ReadOnly = true;
                txttoamt.ReadOnly = true;
                ddlentityrange2.Enabled = false;
                txtamt1.ReadOnly = true;
                ddlentityAMt2.Enabled = false;
                txtamt2.ReadOnly = true;
                ddlentityAMt4.Enabled = false;

                //ddlFinNameDispute.Enabled = false;
                ddlEntityDispute.Enabled = true;

                if (Session["Mode"].ToString() == "C")
                {
                    btnSaveRule.Visible = true;
                    btnEditRule.Visible = false;
                    btnDeleteRule.Visible = true;
                    btnDeleteRule.Text = "De-Authorize";
                    btnSaveRule.Text = "Authorize";
                    ddlFinName.Enabled = true;
                    //ddlReason.Enabled = true;
                    //txtRemarks.Enabled = true;
                    btnCancelRule.Visible = false;
                    //lblReason.Enabled = true;
                    //lblRemark.Enabled = true;
                }
                else if (Session["Mode"].ToString() == "M")
                {
                    btnEditRule.Visible = true;
                    btnSaveRule.Visible = true;
                    btnDeleteRule.Visible = false;
                }
                else
                {
                    btnEditRule.Visible = true;
                    btnCancelRule.Visible = true;
                    btnDeleteRule.Visible = false;
                }
            }
            else if (ViewIndx == 2)
            {
                txtOutCust.ReadOnly = true;
                txtOtherCust.ReadOnly = true;
                txtOurRep.ReadOnly = true;
                txtOtherRep.ReadOnly = true;
                txtCredit.ReadOnly = true;
                txtDebit.ReadOnly = true;
                ddlFinName.Enabled = true;

                if (Session["Mode"].ToString() == "C")
                {
                    btnSaveDisp.Visible = true;
                    btnEditDisp.Visible = false;
                    btnDeleteDisp.Visible = true;
                    btnDeleteDisp.Text = "De-Authorize";
                    btnSaveDisp.Text = "Authorize";
                    ddlFinName.Enabled = true;
                    //ddlReason.Enabled = false;
                    //txtRemarks.Enabled = false;
                    btnCancelDisp.Visible = false;
                    //lblReason.Enabled = false;
                    //lblRemark.Enabled = false;
                }
                else if (Session["Mode"].ToString() == "M")
                {
                    btnEditDisp.Visible = true;
                    btnSaveDisp.Visible = true;
                    btnDeleteDisp.Visible = false;
                }
                else
                {
                    btnEditDisp.Visible = true;
                    btnCancelDisp.Visible = true;
                    btnDeleteDisp.Visible = false;
                }
            }

        }


        protected void ddlFinNameRule_SelectedIndexChanged(object sender, EventArgs e)
        {
            ObjRecon.BindEntity(ddlentityrulbased, ddlFinNameRule.SelectedValue, ScreenName);
            ObjRecon.BindEntity(ddlEntitydate2, ddlFinNameRule.SelectedValue, ScreenName);
            ObjRecon.BindEntity(ddlEntitydate4, ddlFinNameRule.SelectedValue, ScreenName);
            ObjRecon.BindEntity(ddlentityAMt2, ddlFinNameRule.SelectedValue, ScreenName);
            ObjRecon.BindEntity(ddlentityAMt4, ddlFinNameRule.SelectedValue, ScreenName);
            ObjRecon.BindEntity(ddlpersont2, ddlFinNameRule.SelectedValue, ScreenName);
            ObjRecon.BindEntity(ddlpersont4, ddlFinNameRule.SelectedValue, ScreenName);
            ObjRecon.BindEntity(ddlentityrange2, ddlFinNameRule.SelectedValue, ScreenName);
        }

        protected void ddlFinName_SelectedIndexChanged(object sender, EventArgs e)
        {
            ObjRecon.BindEntity(ddlEntityName, ddlFinName.SelectedValue, ScreenName);
        }
        protected void ddlFinNameDispute_SelectedIndexChanged(object sender, EventArgs e)
        {
            ObjRecon.BindEntity(ddlEntityDispute, ddlFinNameDispute.SelectedValue, ScreenName);
        }
    }
}