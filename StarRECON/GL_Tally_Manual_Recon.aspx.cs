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
using Newtonsoft.Json;
namespace StarRECON
{
    /// <summary>
    /// New
    /// </summary>
    public partial class GL_Tally_Manual_Recon : System.Web.UI.Page
    {
        private string ScreenName = "GL Tally Manual Recon Screen";
       GL_Tally_Manual_Recon_BL objglManRec = new GL_Tally_Manual_Recon_BL();
       public static BL_GL_Tally_Manual_Recon objManStatic = new BL_GL_Tally_Manual_Recon();
        ActivityLog activityLog = new ActivityLog();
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

                    objglManRec.BindGLInput(ddlGlinput);
                    //objglManRec.BindBranch(ddlBranchName);
                    if (Session["MODE"].ToString() == "D")
                    {

                        btnAuthorize.Visible = false;
                        btnDeAuthorize.Visible = false;
                        Div1.Visible = true;
                        Div2.Visible = true;
                        Div3.Visible = false;
                    }
                    else if (Session["MODE"].ToString() == "M")
                    {

                        btnAuthorize.Visible = false;
                        btnDeAuthorize.Visible = false;
                        Div1.Visible = true;
                        Div2.Visible = true;
                        Div3.Visible = false;
                    }
                    else if (Session["MODE"].ToString() == "C")
                    {
                        btnAuthorize.Visible = true;
                        btnDeAuthorize.Visible = true;
                        btnSave.Visible = false;
                        Div1.Visible = false;
                        Div2.Visible = false;
                        Div3.Visible = true;
                        btnAddRow.Visible = false;
                        DataTable dt1 = new DataTable();
                        dt1 = objglManRec.BranchConfigurationGrid(GridviewChecker);
                        GridviewChecker.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {

                objglManRec.Write("GL Tally Manual Recon Screen:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);


            }
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            try
            {
                objglManRec.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Transaction Split screen: Filter button clicked");
                objglManRec.Write("Transaction Split Screen :- Filter Button Clicked ----  : ", Session["LogFileName"].ToString());
                
                 string GLInput = string.Empty;
                string BranchName =string.Empty;
                string status = ddlStatus.SelectedValue;
                string From_Date = txtStartTxnDate.Text;
                DataTable dt1 = new DataTable();
                if (ddlGlinput.SelectedItem.Text != "Select")
                {
                    GLInput = ddlGlinput.SelectedItem.Text;
                    objglManRec.BindBranch(ddlBranchName);
                }
                else
                {
                    GLInput="";
                }
                 if (ddlBranchName.SelectedItem.Text != "Select")
                {
                    BranchName = ddlBranchName.SelectedItem.Text;
                }
                else
                {
                    BranchName="";
                }
                if (Session["MODE"].ToString() == "D" || Session["MODE"].ToString() == "M")
                {
                    Div2.Visible = true;
                    dt1 = objglManRec.gridfilter(GridTxnSplit, BranchName, GLInput, From_Date, status, "D");
                    GridTxnSplit.DataBind();
                    if (dt1.Rows.Count > 0)
                    {

                        string lcyBalance = dt1.Rows[0]["LCY_BALANCE"].ToString();


                    }
                }
                else if (Session["MODE"].ToString() == "C")
                {
                    // Div2.Visible = false;
                    dt1 = objglManRec.gridfilter(GridviewChecker, BranchName, GLInput,  From_Date, status, "C");
                    GridviewChecker.DataBind();

                }

            }
            catch (Exception ex)
            {

                objglManRec.Write("GL Tally Manual Recon Screen:- Filter Button Exception: " + ex.Message, Session["LogFileName"].ToString());
                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);

            }


        }
        public void ClearFields()
        {
            ddlGlinput.SelectedIndex = 0;
            ddlBranchName.SelectedIndex = 0;
            ddlStatus.SelectedIndex = 0;
            txtStartTxnDate.Text = "";
        }
        [System.Web.Services.WebMethod]
        public static string GetServerDate(string list)
        {
            string totalAmount = string.Empty;
            
            DataTable dt = new DataTable();
            dt = JsonConvert.DeserializeObject<DataTable>(list);
            if (dt.Rows.Count > 0)
            {

                for (int i = 0; i < dt.Rows.Count; i++)
                {

                    totalAmount = objManStatic.gettotalamount(dt.Rows[i]["branchcode"].ToString(), dt.Rows[i]["glcode"].ToString(), dt.Rows[i]["glname"].ToString(), dt.Rows[i]["credit"].ToString(), dt.Rows[i]["debit"].ToString(), dt.Rows[i]["lcybls"].ToString(), Convert.ToDateTime(dt.Rows[i]["txndate"].ToString()).ToString("dd-MMM-yy"));

                }
            }
             
           
            return totalAmount;
        }
        
  
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                objglManRec.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "GL Tally Manual Recon Screen: Save Button Clicked");
                objglManRec.Write("GL Tally Manual Recon Screen :- Save Button Clicked ----  : ", Session["LogFileName"].ToString());

                string AlertMsg = string.Empty;
                string GLentryJSON = txtgetJsonvalue.Text;
                DataTable dt = new DataTable();
                dt = JsonConvert.DeserializeObject<DataTable>(GLentryJSON);
                if (dt.Rows.Count > 0)
                {

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {

                        objglManRec.SplitTransaction(dt.Rows[i]["totaldifference"].ToString(), Session["FinId"].ToString(), Session["UserName"].ToString(), dt.Rows[i]["branchcode"].ToString(), dt.Rows[i]["glcode"].ToString(), dt.Rows[i]["glname"].ToString(), dt.Rows[i]["credit"].ToString(), dt.Rows[i]["debit"].ToString(), dt.Rows[i]["lcybls"].ToString(), Convert.ToDateTime(dt.Rows[i]["valudedate"].ToString()).ToString("dd-MMM-yy"), dt.Rows[i]["remarks"].ToString(), dt.Rows[i]["otherremarks"].ToString(), texttotalvalue.Text, "D", txtStartTxnDate.Text);

                    }
                }
                AlertMsg = "  Transaction saved successfully!";

                Div2.Visible = false;
                ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + AlertMsg + "');", true);
                // ClearFields();
            }
            catch (Exception ex)
            {

                objglManRec.Write("GL Tally Manual Recon Screen:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);

            }
        }
        protected void btnDeAuthorize_Click(object sender, EventArgs e)
        {
            objglManRec.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "GL Tally Manual Recon Screen: De-Authorize Button Clicked");
            objglManRec.Write("GL Tally Manual Recon Screen :- De-Authorize Button Clicked ----  : ", Session["LogFileName"].ToString());

            try
            {
                string branchcode = string.Empty;
                string glcode = string.Empty;
                string txn_date = string.Empty;
                string glname = string.Empty;
                string credit = string.Empty;
                string debit = string.Empty;
                string lcybalance = string.Empty;
                string parent_txn_date = string.Empty;   
                string AlertMsg = string.Empty;
                foreach (GridViewRow GvRow1 in GridviewChecker.Rows)
                {
                   
                    if (((System.Web.UI.WebControls.CheckBox)GvRow1.FindControl("checkData")).Checked)
                    {
                         branchcode = GvRow1.Cells[1].Text.Replace("&nbsp;", "");
                         glcode = GvRow1.Cells[2].Text.Replace("&nbsp;", "");
                         txn_date = GvRow1.Cells[7].Text.Replace("&nbsp;", "");
                         glname = GvRow1.Cells[3].Text.Replace("&nbsp;", "");
                         credit = GvRow1.Cells[4].Text.Replace("&nbsp;", "");
                         debit = GvRow1.Cells[5].Text.Replace("&nbsp;", "");
                         lcybalance = GvRow1.Cells[6].Text.Replace("&nbsp;", "");
                                               
                         parent_txn_date = GvRow1.Cells[9].Text.Replace("&nbsp;", "");
                       
                         objglManRec.SplitTransaction("", Session["FinId"].ToString(), Session["UserName"].ToString(), branchcode, glcode, glname, credit, debit, lcybalance, txn_date, "", "", "", "R", parent_txn_date);

                    }
                }

                AlertMsg = "DeAuthorized successfully!!";
                ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + AlertMsg + "');", true);
                DataTable dt1 = new DataTable();
                dt1 = objglManRec.BranchConfigurationGrid(GridviewChecker);
                GridviewChecker.DataBind();
            }
            catch (Exception ex)
            {

                objglManRec.Write("GL Tally Manual Recon Screen:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);

            }

        }
        protected void btnAuthorize_Click(object sender, EventArgs e)
        {
            objglManRec.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "GL Tally Manual Recon screen: Authorize Button Clicked");
            objglManRec.Write("GL Tally Manual Recon Screen :- Authorize Button Clicked ----  : ", Session["LogFileName"].ToString());

            try
            {
                string branchcode = string.Empty;
                string glcode = string.Empty;
                string txn_date = string.Empty;
                string glname = string.Empty;
                string credit = string.Empty;
                string debit = string.Empty;
                string lcybalance = string.Empty;
                string parent_txn_date = string.Empty;   
                string AlertMsg = string.Empty;
                foreach (GridViewRow GvRow1 in GridviewChecker.Rows)
                {

                    if (((System.Web.UI.WebControls.CheckBox)GvRow1.FindControl("checkData")).Checked)
                    {
                         branchcode = GvRow1.Cells[1].Text.Replace("&nbsp;", "");
                         glcode = GvRow1.Cells[2].Text.Replace("&nbsp;", "");
                         txn_date = GvRow1.Cells[7].Text.Replace("&nbsp;", "");
                         glname = GvRow1.Cells[3].Text.Replace("&nbsp;", "");
                         credit = GvRow1.Cells[4].Text.Replace("&nbsp;", "");
                         debit = GvRow1.Cells[5].Text.Replace("&nbsp;", "");
                         lcybalance = GvRow1.Cells[6].Text.Replace("&nbsp;", "");
                         parent_txn_date = GvRow1.Cells[9].Text.Replace("&nbsp;", "");
                         objglManRec.SplitTransaction("", Session["FinId"].ToString(), Session["UserName"].ToString(), branchcode, glcode, glname, credit, debit, lcybalance, txn_date, "", "", "", "A", parent_txn_date);

                    }
                }

                AlertMsg = "Authorized successfully!!";
                ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + AlertMsg + "');", true);
                DataTable dt1 = new DataTable();
                dt1 = objglManRec.BranchConfigurationGrid(GridviewChecker);
                GridviewChecker.DataBind();
            }
            catch (Exception ex)
            {

                objglManRec.Write("GL Tally Manual Recon Screen:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);

            }
        }


        protected void btnCancel_Click(object sender, EventArgs e)
        {
            objglManRec.Write("GL Tally Manual Recon Screen :- Cancel Button Clicked ----  : ", Session["LogFileName"].ToString());
            objglManRec.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "GL Tally Manual Recon Screen: Cancel Button Clicked");
            Response.Redirect("Recon.aspx", false);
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

            }
            else
            { lblMsg.Text = Msg.ToString().Replace("^", ""); }
        }

      
        private void ShowMsg2(string Msg, bool error = false)
        {
            lblMsg.Visible = true;
            if (error)
            {
                lblMsg.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                lblMsg.ForeColor = System.Drawing.Color.Green;
            }

            lblMsg.Text = Msg.ToString();
        }

        private void ClearMsg()
        {
            lblMsg.Visible = false;
            lblMsg.Text = "";
        }



    }
}