using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;
using System.Data.SqlClient;
using System.Data.OracleClient;

namespace StarRecon
{
    public partial class Config_Account : System.Web.UI.Page
    {
        private string ScreenName = "Account Configuration Page";
        BL_Config_Account objAccount = new BL_Config_Account();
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
                    ddlFinName.DataBind();
                    ddlFinName.SelectedValue = Session["FinID"].ToString().Trim();
                    objAccount.NetworkNamePopulate(HttpContext.Current.Session["FinID"].ToString(), ScreenName); 
                    objAccount.Write("AccConfig", Session["LogFileName"].ToString());
                    objAccount.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "AccConfig", "Account Configuration Screen");

                    //Network Account
                    btnNew.Visible = true;
                    btnEdit.Visible = false;
                    btnSave.Visible = false;
                    btnDelete.Visible = false;

                    ddlNetworkName.Enabled = false;//Lock
                    txtAcctNo.ReadOnly = true;
                }
                objAccount.GridPopulation(grvNetAcct, HttpContext.Current.Session["FinID"].ToString());
                grvNetAcct.DataBind();
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objAccount.Write("ExConfig -Exception: " + ex.Message, Session["LogFileName"].ToString());

                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        private void NetworkNamePopulate()
        {
            ddlNetworkName.Items.Clear();
            if ((HttpContext.Current.Session["General_DB"]).ToString() == "1")
            {
                OracleDataReader dr = objAccount.Oracle_NetworkNamePopulate(HttpContext.Current.Session["FinID"].ToString(),ScreenName);
                while (dr.Read())
                {
                    ddlNetworkName.Items.Add(new ListItem(dr[1].ToString(), dr[0].ToString()));
                }
                dr.Close();
            }
            else
            {
                SqlDataReader dr = objAccount.NetworkNamePopulate(HttpContext.Current.Session["FinID"].ToString(), ScreenName);
                while (dr.Read())
                {
                    ddlNetworkName.Items.Add(new ListItem(dr[1].ToString(), dr[0].ToString()));
                }
                dr.Close();
            }
        }
        //private string gridPopulate()
        //{
        //    //SqlNetworkAcct.SelectCommand = SqlNetworkAcct.SelectCommand + " AND A.FIN_ID = '" + ddlFinName.SelectedValue + "'";
        //    //grvNetAcct.DataBind();
        //    //return "";
        //}
        protected void btnNew_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            //int Save_Flag = 0;
            clearAll();
            objAccount.Write("Call the Function clearAll(),", Session["LogFileName"].ToString());
            unlockTextBoxes();
            objAccount.Write("Call the Function unlockTextBoxes(),", Session["LogFileName"].ToString());
            ViewState["Save_Flag"] = "";
            btnSave.Visible = true;
            btnDelete.Visible = false;
            btnNew.Visible = false;
            btnEdit.Visible = false;
            grvNetAcct.Enabled = false;
            ddlNetworkName.Enabled = true;
            txtAcctNo.Text = "";
            txtAcctNo.ReadOnly = false;
            //Save_Flag = 1;
            ViewState["Save_Flag"] = "Insert";
        }
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            //int Save_Flag = 0;
            unlockTextBoxes();
            objAccount.Write("Call the Function unlockTextBoxes(),", Session["LogFileName"].ToString());
            ViewState["Save_Flag"] = "";
            btnSave.Visible = true;
            btnDelete.Visible = false;
            btnNew.Visible = false;
            btnEdit.Visible = false;
            grvNetAcct.Enabled = false;
            //Save_Flag = 2;
            ViewState["Save_Flag"] = "Update";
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
                if (ViewState["Save_Flag"].ToString() == "Insert")
                {
                    objAccount.AuditTrail("Config_Account.aspx", "Save Button checkAccountConfig() Function Start for Insert");
                    if (!objAccount.checkAccountConfig(HttpContext.Current.Session["FinID"].ToString(), ddlNetworkName.SelectedItem.ToString()))
                    {
                        objAccount.AuditTrail("Config_Account.aspx", "Save Button ManipulateAccountConfiguration() Function Start for Insert");
                        Msg = objAccount.ManipulateAccountConfiguration(HttpContext.Current.Session["FinID"].ToString(), ddlNetworkName.SelectedItem.ToString(),txtAcctNo.Text.Trim(), "Insert", string.Empty);
                        objAccount.AuditTrail("Config_Account.aspx", "Save Button ManipulateAccountConfiguration() Function End for Insert");
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Account details is already Exists ');", true);
                    }
                }
                else
                {
                    objAccount.AuditTrail("Config_Account.aspx", "Save Button checkGroupConfig() Function Start  for Update");
                    if (!objAccount.checkAccountConfig(HttpContext.Current.Session["FinID"].ToString(), ddlNetworkName.SelectedItem.ToString()))
                    {
                        objAccount.AuditTrail("Config_Account.aspx", "Save Button ManipulateAccountConfiguration() Function Start for Update");
                        Msg = objAccount.ManipulateAccountConfiguration(HttpContext.Current.Session["FinID"].ToString(),ddlNetworkName.SelectedItem.ToString(),txtAcctNo.Text.Trim(), "Update", ViewState["KeyValue"].ToString());
                        objAccount.AuditTrail("Config_Account.aspx", "Save Button ManipulateAccountConfiguration() Function Start for Update");
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Account details is already Exists ');", true);
                    }
                }
                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + Msg + "');", true);
                objAccount.GridPopulation(grvNetAcct, HttpContext.Current.Session["FinID"].ToString());
                clearAll();
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objAccount.Write("AccountConfig:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                objAccount.AuditTrail("Config_Account.aspx", "Delete Button Config_Account Class Function Start");
                Msg = objAccount.ManipulateAccountConfiguration(string.Empty, string.Empty, string.Empty, "Delete", ViewState["KeyValue"].ToString());
                objAccount.AuditTrail("Config_Account.aspx", "Delete Button ManipulateAccountConfiguration Class Function End");
                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + Msg + "');", true);
                objAccount.AuditTrail("Config_Account.aspx", "Delete Button GridPopulation Class Function Start");
                objAccount.GridPopulation(grvNetAcct, HttpContext.Current.Session["FinID"].ToString());
                objAccount.AuditTrail("Config_Account.aspx", "Delete Button GridPopulation Class Function End");
                objAccount.AuditTrail("Config_Account.aspx", "Delete Button ClearAll Function Start");
                clearAll();
                objAccount.AuditTrail("Config_Account.aspx", "Delete Button ClearAll Function End");
            }
            catch (Exception ex)
            {
                objAccount.Write("Error Catched: On Deleting the Account Config,'" + ex.Message.ToString() + "'", Session["LogFileName"].ToString());
                objAccount.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Account Configuration", ex.Message.ToString());
            }
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            clearAll();
            objAccount.Write("Call the Function clearAll(),", Session["LogFileName"].ToString());
        }
        protected void grvNetAcct_SelectedIndexChanged(object sender, EventArgs e)
        {
            lockTextBoxes();
            objAccount.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());
            //ddlNetworkName.fi
            ddlNetworkName.ClearSelection();

            ddlNetworkName.Items.FindByText(grvNetAcct.Rows[grvNetAcct.SelectedIndex].Cells[1].Text.Trim()).Selected = true;
            txtAcctNo.Text = grvNetAcct.Rows[grvNetAcct.SelectedIndex].Cells[2].Text.Trim();

            btnNew.Visible = false;
            btnEdit.Visible = true;
            btnSave.Visible = false;
            btnDelete.Visible = true;
            grvNetAcct.Enabled = false;
        }
        private void clearAll()
        {
            lockTextBoxes();
            objAccount.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());

            btnNew.Visible = true;
            btnEdit.Visible = false;
            btnSave.Visible = false;
            btnDelete.Visible = false;

            txtAcctNo.Text = "";
            ddlNetworkName.Enabled = false;
            ddlNetworkName.SelectedIndex = -1;
            grvNetAcct.Enabled = true;
            grvNetAcct.SelectedIndex = -1;
        }
        void lockTextBoxes()
        {
            ddlNetworkName.Enabled = false;
            txtAcctNo.ReadOnly = true;
        }
        void unlockTextBoxes()
        {
            ddlNetworkName.Enabled = true;
            txtAcctNo.ReadOnly = false;
        }

    }
}