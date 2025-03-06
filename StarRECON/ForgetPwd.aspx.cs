using System;
using System.Collections.Generic;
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
using System.Xml;
using System.Text; 
namespace StarRecon
{
    public partial class ForgetPwd : System.Web.UI.Page
    {
        BL_Config_Financial ObjFin = new BL_Config_Financial();
        ActivityLog log = new ActivityLog();
        public string ScreenName = "Reset Forget Password";
        string ApproveRejectStatus = string.Empty;
        static Random random = new Random();
        string msg = string.Empty;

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
                btnCancel1Fin.Attributes.Add("onclick", "return confirm('Do you want to Cancel');");

                if (!IsPostBack)

                {
                    ObjFin.BindReasonCode(ddlReason, HttpContext.Current.Session["FinId"].ToString(), ScreenName);
                    lblFinID.Visible = false;
                    txtFinID.Visible = false;
                    grvFinancialInstitutions.Visible = true;
                    pnlFinDetail.Visible = false;
                    btnCancel1Fin.Visible = true;
                    btnCancelFin.Visible = false;
                    btnCancelFin.Text = "De-Authorize";
                    ddlReason.Visible = false;
                    lblReason.Visible = false;
                    lblRemarks.Visible = false;
                    txtRemarks.Visible = false;
                    if (Request.QueryString["Mode"].ToString() == "1")
                    {
                        ObjFin.ResetGridPopulation(grvFinancialInstitutions, Request.QueryString["Mode"].ToString(), Session["ISSUPERADMIN"].ToString());
                        clearAll();
                        unlockTextBoxes();
                        ApproveRejectStatus = "P";
                        txtFinName.Focus();
                        btnNewFin.Visible = false;
                        btnEditFin.Visible = false;
                        btnCancel1Fin.Visible = true;
                        btnSaveFin.Visible = false;
                        lblReason.Visible = false;
                        ddlReason.Visible = false;
                        lblRemarks.Visible = false;
                        txtRemarks.Visible = false;
                        btnDeleteFin.Visible = false;
                        ViewState["Save_FlagFin"] = 1;
                        ObjFin.AuditTrail(Session["FinID"].ToString(), Session["UserName"].ToString(), Session["UserGroup"].ToString(), "Financial Configurtion", "New Click");
                    }
                    else if ((HttpContext.Current.Session["MODE"].ToString() == "C") || (Request.QueryString["Mode"].ToString() == "4"))
                    {
                        btnNewFin.Visible = false;
                        btnEditFin.Visible = false;
                        btnCancelFin.Visible = false;
                        btnSaveFin.Visible = false;
                        btnCancelFin.Text = "De-Authorize";
                        btnSaveFin.Text = "Authorize";
                        txtFinID.Enabled = false;
                        txtFinName.Enabled = false;
                        txtFinDesc.Enabled = false;
                        btnDeleteFin.Visible = false;
                        ObjFin.ResetGridPopulation(grvFinancialInstitutions, Request.QueryString["Mode"].ToString(), Session["ISSUPERADMIN"].ToString());
                        ObjFin.BindReasonCode(ddlReason, HttpContext.Current.Session["FinId"].ToString(), ScreenName);
                        btnCancel1Fin.Visible = true;
                    }
                    else
                    {
                        btnNewFin.Visible = true;
                        btnEditFin.Visible = false;
                        btnSaveFin.Visible = false;
                        btnDeleteFin.Visible = false;
                        txtFinID.Enabled = false;
                        txtFinName.Enabled = false;
                        txtFinDesc.Enabled = false;
                        lblReason.Visible = false;
                        ddlReason.Visible = false;
                        lblRemarks.Visible = false;
                        txtRemarks.Visible = false;
                    }
                    ObjFin.AuditTrail(Session["FinID"].ToString(), Session["UserName"].ToString(), Session["UserGroup"].ToString(), "Financial Configurtion", "Loaded");
                }
                
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    ObjFin.Write("FinDetailConfig:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        protected void btnNew_Click(object sender, EventArgs e)
        {
            clearAll();
            unlockTextBoxes();
            txtFinName.Focus();
            btnNewFin.Visible = false;
            btnEditFin.Visible = false;
            btnSaveFin.Visible = true;
            lblReason.Visible = false;
            ddlReason.Visible = false;
            lblRemarks.Visible = false;
            txtRemarks.Visible = false;
            btnDeleteFin.Visible = false;
            ViewState["Save_FlagFin"] = 1;
            ObjFin.AuditTrail(Session["FinID"].ToString(), Session["UserName"].ToString(), Session["UserGroup"].ToString(), "Financial Configurtion", "New Click");
        }
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            List<int> vals = GenerateRandom(10);
            txtFinDesc.Text = vals[0].ToString();
            btnEditFin.Visible = false;
            ddlReason.Visible = true;
            lblReason.Visible = true;
            lblRemarks.Visible = true;
            txtRemarks.Visible = true;
            btnSaveFin.Visible = true;
            btnCancelFin.Visible = true;
            btnCancel1Fin.Visible = true;
            ViewState["Save_FlagFin"] = 2;
            txtFinName.Enabled = false;
            ObjFin.AuditTrail(Session["FinID"].ToString(), Session["UserName"].ToString(), Session["UserGroup"].ToString(), "Financial Configurtion", "Edit Click");
            if (Session["MODE"].ToString() == "D")
            {
                btnCancelFin.Visible = false;
            }
        }

        public static List<int> GenerateRandom(int count)
        {
            // generate count random values.
            HashSet<int> candidates = new HashSet<int>();
            
            for (Int32 top = Int32.MaxValue - count; top < Int32.MaxValue; top++)
            {
                //Console.WriteLine(top);
                // May strike a duplicate.
                if (!candidates.Add(random.Next(top + 1)))
                {
                    candidates.Add(top);
                }
            }

            // load them in to a list.
            List<int> result = candidates.ToList();

            // shuffle the results:
            int i = result.Count;
            while (i > 1)
            {
                i--;
                int k = random.Next(i + 1);
                int value = result[k];
                result[k] = result[i];
                result[i] = value;
            }
            return result;
        }    

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                ApproveRejectStatus = "P";
                if (HttpContext.Current.Session["MODE"].ToString() == "D" || HttpContext.Current.Session["MODE"].ToString() == "M")
                {
                    
                    ShowMsg(ObjFin.Manipulate(ViewState["FinID"].ToString(), string.Empty, string.Empty, "Delete", "", "F", HReason.Value, HRemarks.Value,""));
                    if (ApproveRejectStatus == "D")
                    {
                        lblFinancialVal.Text = "Financial Details Deleted Successfully";
                    }
                    if (ApproveRejectStatus == "M")
                    {
                        lblFinancialVal.Text = "Financial has been Deleted Successfully  and waiting for Authorization...!";
                    }
                    ObjFin.ResetGridPopulation(grvFinancialInstitutions, Request.QueryString["Mode"].ToString(), Session["ISSUPERADMIN"].ToString());
                    
                    clearAll();
                    lockTextBoxes();
                    ObjFin.AuditTrail(Session["FinID"].ToString(), Session["UserName"].ToString(), Session["UserGroup"].ToString(), "Financial Configurtion", "Deleted");
                    btnNewFin.Visible = false;
                    btnDeleteFin.Visible = false;
                }
            }
            catch (Exception ex)
            {
                log.Write(ScreenName + "Delete Financial" + ex.Message);
            }
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (grvFinancialInstitutions.Rows.Count <= 0)
                {

                    lblFinancialVal.Text = "No Rows Selected...!";
                }

                
                
                if ((Session["MODE"].ToString() == "C") || (Request.QueryString["Mode"].ToString() == "4"))
                {
                    btnSaveFin.Visible = true;
                    btnSaveFin.Text = "Authorize";
                    btnCancelFin.Visible = true;
                    btnCancelFin.Text = "De-Authorize";
                    ApproveRejectStatus = "A";
                    btnDeleteFin.Visible = false;
                }
                if ((Request.QueryString["Mode"].ToString() == "1"))
                {
                    msg = ObjFin.FrgtPwdManipulate(txtFinID.Text.Trim(), txtFinName.Text.Trim().ToUpper(), txtFinDesc.Text, Session["UserName"].ToString(), "Update", "P", "", "", Request.QueryString["Mode"].ToString());
                    lblFinancialVal.Text = msg;
                }
                else if (Request.QueryString["Mode"].ToString() == "4")
                {
                    HttpContext.Current.Session["MODE"] = "C";
                    btnSaveFin.Enabled = true;
                    btnCancelFin.Enabled = true;
                    btnSaveFin.Text = "Authorize";
                    btnCancelFin.Text = "De-Authorize";
                    msg = ObjFin.FrgtPwdManipulate(txtFinID.Text.Trim(), txtFinName.Text.Trim().ToUpper(), txtFinDesc.Text, Session["UserName"].ToString(), "Update", "A", "", "", Request.QueryString["Mode"].ToString());
                    lblFinancialVal.Text = msg;
                }
                ObjFin.ResetGridPopulation(grvFinancialInstitutions, Request.QueryString["Mode"].ToString(), Session["ISSUPERADMIN"].ToString());
                clearAll();
                lockTextBoxes();
                if (grvFinancialInstitutions.Rows.Count <= 0) { btnSaveFin.Visible = false; }
                btnSaveFin.Visible = false;
                btnNewFin.Visible = false;
                btnCancelFin.Visible = false;
                btnCancel1Fin.Visible = true;
            }
            catch (Exception ex)
            {
                log.Write(ScreenName + "Financial Saved Successfully..." + ex.Message);
            }
        }
        protected void grvFinancialInstitutions_SelectedIndexChanged(object sender, EventArgs e)
        {
            lockTextBoxes();
            if ((HttpContext.Current.Session["MODE"].ToString() == "C") || (Request.QueryString["Mode"].ToString() == "4"))
            {
                btnNewFin.Visible = false;
                //btnSaveFin.Visible = true;
                btnSaveFin.Text = "Authorize";
                btnDeleteFin.Visible = false;
                //btnCancelFin.Visible = true;
                btnCancelFin.Text = "De-Authorize";
                btnEditFin.Text = "Generate Key";
                btnEditFin.Visible = true;
                
                ViewState["Save_FlagFin"] = 2;
                pnlFinDetail.Visible = true;
            }

            if ((HttpContext.Current.Session["MODE"].ToString() == "D"))
            {
                btnEditFin.Text = "Generate Key";
                btnEditFin.Visible = true;
                pnlFinDetail.Visible = true;
                btnSaveFin.Visible = false;
                
            }
            else
            {
                btnNewFin.Visible = false;
                btnEditFin.Visible = false;
                btnSaveFin.Visible = true;
                btnDeleteFin.Visible = false;
                lblFinID.Visible = false;
                txtFinID.Visible = false;
                lblReason.Visible = false;
                ddlReason.Visible = false;
                lblRemarks.Visible = false;
                txtRemarks.Visible = false;
                // pnlFinDetail.Visible = false;
                btnCancel1Fin.Visible = true;
                btnSaveFin.Visible = true;
                ViewState["Save_FlagFin"] = 2;
            }
            txtFinID.Text = grvFinancialInstitutions.Rows[grvFinancialInstitutions.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "");
            txtFinName.Text = grvFinancialInstitutions.Rows[grvFinancialInstitutions.SelectedIndex].Cells[1].Text.Replace("&nbsp;", "");
            txtFinDesc.Text = grvFinancialInstitutions.Rows[grvFinancialInstitutions.SelectedIndex].Cells[2].Text.Replace("&nbsp;", "");
            HStatus.Value = grvFinancialInstitutions.Rows[grvFinancialInstitutions.SelectedIndex].Cells[11].Text.Replace("&nbsp;", "");

            ViewState["Fin_Name"] = txtFinName.Text;
            ViewState["FinID"] = txtFinID.Text;
        }

        protected void grvFinancialInstitutions_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                if (Request.QueryString["Mode"].ToString() == "1")
                {
                    e.Row.Cells[11].Text = "Select For Request Process";
                }
                else if (Request.QueryString["Mode"].ToString() == "4")
                {
                    e.Row.Cells[11].Text = "Select For Authorize";
                }
                else
                {
                    e.Row.Cells[11].Text = "Select";
                }
            }
            
                else if (HttpContext.Current.Session["MODE"].ToString() == "D")
                {
                    e.Row.Cells[4].Style.Add("display", "none");
                    e.Row.Cells[5].Style.Add("display", "none");
                    e.Row.Cells[6].Style.Add("display", "none");
                    e.Row.Cells[7].Style.Add("display", "none");
                    e.Row.Cells[8].Style.Add("display", "none");
                    e.Row.Cells[9].Style.Add("display", "none");
                    e.Row.Cells[10].Style.Add("display", "none");
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    BL_Config_ReasonCode ObjReason = new BL_Config_ReasonCode();
                    string Reason_code = e.Row.Cells[9].ToString();
                    string Reason = ObjReason.BindReasonForGridCell(Reason_code);
                    e.Row.Cells[9].Text = Reason;
                }
                e.Row.Cells[11].Visible = true;
                if (Request.QueryString["Mode"].ToString() == "1")
                {
                    e.Row.Cells[0].Visible = false;
                }
               
        }
        private void clearAll()
        {
            lockTextBoxes();
            if (HttpContext.Current.Session["MODE"].ToString() == "C")
            {
                txtFinID.Text = string.Empty;
                txtFinName.Text = string.Empty;
                txtFinDesc.Text = string.Empty;
                lblFinID.Visible = false;
                txtFinID.Visible = false;
                btnNewFin.Visible = false;
                btnEditFin.Visible = false;
                btnSaveFin.Visible = true;
                btnDeleteFin.Visible = false;
                btnSaveFin.Text = "Authorize";
                ddlReason.SelectedValue = "0";
                txtRemarks.Text = "";
                btnSaveFin.Enabled = true;
                btnCancelFin.Visible = true;
                btnCancelFin.Text = "Reject";
                btnCancelFin.Enabled = false;
                grvFinancialInstitutions.Enabled = true;
                grvFinancialInstitutions.SelectedIndex = -1;
            }
            

            else
            {
                txtFinName.Focus();
                txtFinID.Text = string.Empty;
                txtFinName.Text = string.Empty;
                txtFinDesc.Text = string.Empty;
                lblFinID.Visible = false;
                txtFinID.Visible = false;
                btnNewFin.Visible = true;
                btnEditFin.Visible = false;
                btnSaveFin.Visible = false;
                btnDeleteFin.Visible = false;
                grvFinancialInstitutions.Enabled = true;
                grvFinancialInstitutions.SelectedIndex = -1;
            }

            if (Request.QueryString["Mode"].ToString() == "1")
            {
                unlockTextBoxes();
                ApproveRejectStatus = "P";
                txtFinName.Focus();
                btnNewFin.Visible = false;
                btnEditFin.Visible = false;
                btnSaveFin.Visible = true;
                lblReason.Visible = false;
                ddlReason.Visible = false;
                lblRemarks.Visible = false;
                txtRemarks.Visible = false;
                btnDeleteFin.Visible = false;
                ViewState["Save_FlagFin"] = 1;
            }

        }
        void lockTextBoxes()
        {
            txtFinName.ReadOnly = true;
            txtFinDesc.ReadOnly = true;
            txtFinID.Enabled = false;
            txtFinName.Enabled = false;
            txtFinDesc.Enabled = false;
            lblReason.Visible = false;
            ddlReason.Visible = false;
            lblRemarks.Visible = false;
            txtRemarks.Visible = false;


        }
        void unlockTextBoxes()
        {
            txtFinName.ReadOnly = false;
            txtFinDesc.ReadOnly = false;
            txtFinID.Enabled = false;
            txtFinName.Enabled = true;
            txtFinDesc.Enabled = true;
            lblReason.Visible = false;
            ddlReason.Visible = false;
            lblRemarks.Visible = false;
            txtRemarks.Visible = false;
        }
        private void ShowMsg(string Msg)
        {
            lblFinancialVal.Text = Msg;
        }
        protected void btnCancel1Fin_Click(object sender, EventArgs e)
        {
            Response.Redirect("Recon.aspx", false);
        }
        protected void btnCancelFin_Click(object sender, EventArgs e)
        {

            if (txtFinName.Text.Trim() == "")
            {
                lblFinancialVal.Text = "Please Select Financial Name...!";
                return;
            }

            if ((Session["MODE"].ToString() == "C") || (Request.QueryString["Mode"].ToString() == "4") || (Request.QueryString["Mode"].ToString() == "5"))
            {
                btnDeleteFin.Visible = false;
                btnCancelFin.Visible = true;
                btnCancelFin.Text = "De-Authorize";
                ApproveRejectStatus = "R";
                if (ddlReason.SelectedValue == "0" && txtRemarks.Text == "")
                {
                   
                    //ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Reason & Remarks');", true);
                    lblFinancialVal.Text = "Please Select Reason or Remarks...!";
                    return;
                }
                else
                {
                    HttpContext.Current.Session["MODE"] = "C";
                    btnSaveFin.Enabled = true;
                    btnCancelFin.Enabled = true;
                    btnSaveFin.Text = "Authorize";
                    btnCancelFin.Text = "De-Authorize";
                    msg = ObjFin.FrgtPwdManipulate(txtFinID.Text.Trim(), txtFinName.Text.Trim().ToUpper(), "", Session["UserName"].ToString(), "Update", "R", "", "", Request.QueryString["Mode"].ToString());
                    lblFinancialVal.Text = msg;
                    ObjFin.ResetGridPopulation(grvFinancialInstitutions, Request.QueryString["Mode"].ToString(), Session["ISSUPERADMIN"].ToString());
                }
            }
                
            clearAll();
            lockTextBoxes();
            btnSaveFin.Visible = false;
            btnNewFin.Visible = false;
            btnCancelFin.Visible = false;
            btnCancel1Fin.Visible = true;
        }

    }
}