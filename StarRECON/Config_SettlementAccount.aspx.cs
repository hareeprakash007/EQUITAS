using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;
using System.Linq;
using System.Data;
using System.Data.OracleClient;
using System.Data.SqlClient;
using ReconDAL;
using System.Xml;
using System.IO;
using System.Text;
using System.Net;
using Recon_Common;
using System.Web.UI.HtmlControls;
using System.Collections;
using Settlement;

namespace StarRecon
{
    public partial class Config_SettlementAccount : System.Web.UI.Page
    {
        //private string ScreenName = "Configuration Settlement Account Page";
        BL_ConfigSettlementAccount objConfigSettAccount = new BL_ConfigSettlementAccount();
        string Msg = string.Empty;
        string PageName = string.Empty;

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
                    PnlDisable();
                    objConfigSettAccount.BindFinancialForSettlementAcc(ddlFinName, "Config_SettlementAccount.aspx.cs", true);
                    
                    //string funValue = populateFinancial();
                    objConfigSettAccount.Write("ConfigurationSettlementAccount", Session["LogFileName"].ToString());
                    objConfigSettAccount.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "TerMakeConfig", "TERMAKECONFIG");
                    lockTextBoxes();
                    objConfigSettAccount.Write("ConfigurationSettlementAccount:Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());
                   
                    ViewState["Save_Flag"] = 0;
                    ViewState["Flag"] = string.Empty;

                  
                    //}
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    //objSettAccount.Write("SettlementAccount -Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        public void gridPopulate()
        {
            if ((ddlDevice.SelectedItem.Text != "--Select--") && (ddlNetworkpopulate.SelectedItem.Text != "--Select--"))
            {
                DataSet ds = objConfigSettAccount.ConfigSettAccount_gridPopulate(ddlFinName.SelectedValue, ddlNetworkpopulate.SelectedItem.ToString().Trim(), ddlDevice.SelectedItem.ToString().Trim());
                ds.Tables[0].TableName = "RECON_SETTLEMENT";
                if (ds.Tables["RECON_SETTLEMENT"].Rows.Count == 0)
                {
                    PopulateGrid();
                }
                else
                {
                    grdSettAcc.DataSource = ds.Tables[0].DefaultView;
                    grdSettAcc.DataBind();
                    grdSettAcc.Columns[6].Visible = true;
                }
            }
        }
        public void PopulateGrid()
        {
            grdSettAcc.DataSource = null;
            grdSettAcc.DataBind();
            DataSet ds = objConfigSettAccount.ConfigSettAccount_PopulateGrid();
            ds.Tables[0].TableName = "RECON_SETTLE_STATEMENT_ACCNO";
            if (ds.Tables["RECON_SETTLE_STATEMENT_ACCNO"].Rows.Count == 0)
            {
                ds.Tables["RECON_SETTLE_STATEMENT_ACCNO"].Rows.Add(ds.Tables["RECON_SETTLE_STATEMENT_ACCNO"].NewRow());
            }
            grdSettAcc.DataSource = ds.Tables["RECON_SETTLE_STATEMENT_ACCNO"];
            grdSettAcc.DataBind();
            grdSettAcc.Visible = true;
            grdSettAcc.Columns[6].Visible = false;
            //db.SqlDSClose();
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
                if (ddlDevice.SelectedValue == "--Select--")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Please select Device Type...!');", true);
                    return;
                }

                if (ddlNetworkpopulate.SelectedValue == "--Select--")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Please select Network...!');", true);
                    return;
                }
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    string getFinID = "";
                    //int Save_Flag = 0;
                    string Flag = string.Empty;

                    getFinID = Session["FinID"].ToString();

                    //Save_Flag = Convert.ToInt32(ViewState["Save_Flag"].ToString());
                    if (ViewState["Save_Flag"].ToString() == "Insert")
                    {
                        OracleDataReader drChkOrder = objConfigSettAccount.Oracle_ConfigSettAccount_SaveButton(ddlFinName.SelectedValue, ddlNetworkpopulate.SelectedItem.ToString().Trim(), ddlDevice.SelectedItem.ToString().Trim(), txtDisplayOrder.Text.Trim());
                        if (drChkOrder.Read())
                        {
                            drChkOrder.Close();
                            drChkOrder.Dispose();
                            txtDisplayOrder.Text = "";
                            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('DISPLAY ORDER ALREADY EXIST...!');", true);
                            return;
                        }
                        drChkOrder.Close();
                        drChkOrder.Dispose();

                        //TO INSERTING THE VALUES IN RECON_SETTLE_STATEMENT_ACCNO TABLE
                        objConfigSettAccount.ConfigSettAccount_Insert(ddlFinName.SelectedValue, ddlNetworkpopulate.SelectedItem.ToString(), ddlSettAccDesc.SelectedItem.ToString().Trim(), txtSettAccNum.Text.Trim(), txtBranchCode.Text.ToString().Trim(), txtDisplayOrder.Text.Trim(), ddlDevice.SelectedItem.ToString().Trim());
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('SETTLEMENT ACCOUNT DETAILS INSERTED SUCCESSFULLY');", true);
                        ClearAll();
                        objConfigSettAccount.Write("Call the Function ClearAll(),", Session["LogFileName"].ToString());
                    }
                    if (ViewState["Save_Flag"].ToString() == "Update")
                    {
                        //TO UPDATING THE VALUES IN RECON_SETTLE_STATEMENT_ACCNO TABLE
                        objConfigSettAccount.ConfigSettAccount_Update(getFinID.ToString().Trim(), ddlNetworkpopulate.SelectedItem.ToString().Trim(), ddlSettAccDesc.SelectedItem.ToString().Trim(), txtSettAccNum.Text.Trim(), txtBranchCode.Text.Trim(), txtDisplayOrder.Text.Trim(), ddlDevice.SelectedItem.ToString().Trim());
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('SETTLEMENT ACCOUNT DETAILS UPDATED SUCCESSFULLY...');", true);
                        ClearAll();
                        objConfigSettAccount.Write("ConfigurationSettlementAccount :Call the Function clearAll(),", Session["LogFileName"].ToString());
                    }
                    Flag = string.Empty;
                    ViewState["Flag"] = Flag;
                    btnNew.Enabled = true;
                    ddlNetworkpopulate.Enabled = true;
                    gridPopulate();
                    if (ddlSettAccDesc.Items.Count >= 0)
                    {
                        ddlSettAccDesc.SelectedIndex = 1;
                    }
                }
                else
                {
                    string getFinID = "";
                    //int Save_Flag = 0;
                    string Flag = string.Empty;

                    getFinID = Session["FinID"].ToString();
                    //Save_Flag = Convert.ToInt32(ViewState["Save_Flag"].ToString());
                    if (ViewState["Save_Flag"].ToString() == "Insert")
                    {
                        SqlDataReader drChkOrder = objConfigSettAccount.ConfigSettAccount_SaveButton(ddlFinName.SelectedValue, ddlNetworkpopulate.SelectedItem.ToString(), ddlDevice.SelectedItem.ToString().Trim(), txtDisplayOrder.Text.Trim());
                        if (drChkOrder.Read())
                        {
                            drChkOrder.Close();
                            drChkOrder.Dispose();
                            txtDisplayOrder.Text = "";
                            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('DISPLAY ORDER ALREADY EXIST...!');", true);
                            return;
                        }
                        drChkOrder.Close();
                        drChkOrder.Dispose();

                        //TO INSERTING THE VALUES IN RECON_SETTLE_STATEMENT_ACCNO TABLE
                        objConfigSettAccount.ConfigSettAccount_Insert(ddlFinName.SelectedValue, ddlNetworkpopulate.SelectedItem.ToString(), ddlSettAccDesc.SelectedItem.ToString().Trim(), txtSettAccNum.Text.Trim(), txtBranchCode.Text.ToString().Trim(), txtDisplayOrder.Text.Trim(), ddlDevice.SelectedItem.ToString().Trim());
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('SETTLEMENT ACCOUNT DETAILS INSERTED SUCCESSFULLY');", true);
                        ClearAll();
                        objConfigSettAccount.Write("Call the Function ClearAll(),", Session["LogFileName"].ToString());
                    }
                    if (ViewState["Save_Flag"].ToString() == "Update")
                    {
                        //TO UPDATING THE VALUES IN RECON_SETTLE_STATEMENT_ACCNO TABLE
                        objConfigSettAccount.ConfigSettAccount_Update(getFinID.ToString().Trim(), ddlNetworkpopulate.SelectedItem.ToString().Trim(), ddlSettAccDesc.SelectedItem.ToString().Trim(), txtSettAccNum.Text.Trim(), txtBranchCode.Text.Trim(), txtDisplayOrder.Text.Trim(), ddlDevice.SelectedItem.ToString().Trim());
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('SETTLEMENT ACCOUNT DETAILS UPDATED SUCCESSFULLY...');", true);
                        ClearAll();
                        objConfigSettAccount.Write("ConfigurationSettlementAccount :Call the Function clearAll(),", Session["LogFileName"].ToString());
                    }
                    Flag = string.Empty;
                    ViewState["Flag"] = Flag;
                    btnNew.Enabled = true;
                    ddlNetworkpopulate.Enabled = true;
                    gridPopulate();
                    if (ddlSettAccDesc.Items.Count >= 0)
                    {
                        ddlSettAccDesc.SelectedIndex = 1;
                    }
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objConfigSettAccount.Write("ConfigurationSettlementAccount:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        protected void ddlFinName_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                //funValue = populateFinancial();
                //if (funValue != "OK")
                //{
                //    return;
                //}
                //else
                //{
                //    ddlFinName.Enabled = false;
                //}
                if (ddlFinName.SelectedValue != "0")
                {
                    ddlSettAccDesc.Items.Add("--Select--");
                    ddlNetworkpopulate.Items.Add("--Select--");
                    PopulateGrid();
                    ddlSettAccDesc.Enabled = false;
                    gridPopulate();
                    btnNew.Visible = true;
                    btnEdit.Visible = false;
                    btnSave.Visible = false;
                    btnDelete.Visible = false;
                }
            }
            catch (Exception ex)
            {
                objConfigSettAccount.Write("Error Catched: On ddlFinNameInt_SelectedIndexChanged,'" + ex.Message.ToString() + "'", Session["LogFileName"].ToString());
                objConfigSettAccount.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "ConfigSettAccount : Dropdown Financial Details", ex.Message.ToString());
            }
        }
        protected void ddlDevice_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    ClearAll();
                    PopulateGrid();

                    ddlNetworkpopulate.Items.Clear();
                    ddlNetworkpopulate.Enabled = true;
                    ddlSettAccDesc.Items.Clear();
                    ddlSettAccDesc.Items.Add("--Select--");

                    //TO POPULATE THE ENTITY NAME IN THE DROPDOWNLIST
                    OracleDataReader drpopulateFinancialName = objConfigSettAccount.Oracle_ConfigSettAccount_ddlDevice_SelectedIndexChanged(ddlFinName.SelectedValue, ddlDevice.SelectedItem.ToString().Trim());
                    if (!drpopulateFinancialName.HasRows)
                    {
                        if (ddlDevice.SelectedItem.Text != "--Select--")
                        {
                            objConfigSettAccount.Write("On populateNetwork :- Entity is not configure for this device type", Session["LogFileName"].ToString());
                            ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Entity is not configure for this device type...!');", true);
                        }
                        ddlNetworkpopulate.Items.Add(new ListItem("--Select--", "--Select--"));
                        drpopulateFinancialName.Dispose();
                        drpopulateFinancialName.Close();
                        ddlNetworkpopulate.Focus();
                        return;
                    }
                    if (drpopulateFinancialName.HasRows)
                    {
                        ddlNetworkpopulate.Items.Add(new ListItem("--Select--", "--Select--"));
                        while (drpopulateFinancialName.Read())
                        {
                            if (drpopulateFinancialName["ENTITY_NAME"].ToString().Trim().ToUpper() == "SWITCH")
                            {
                                ddlNetworkpopulate.Items.Add(new ListItem(ddlFinName.SelectedItem.Text.ToString().Trim(), drpopulateFinancialName["ENTITY_ID"].ToString()));
                            }
                            else
                            {
                                ddlNetworkpopulate.Items.Add(new ListItem(drpopulateFinancialName["ENTITY_NAME"].ToString(), drpopulateFinancialName["ENTITY_ID"].ToString()));
                            }
                        }
                        drpopulateFinancialName.Dispose();
                        drpopulateFinancialName.Close();
                        ddlNetworkpopulate.SelectedIndex = 0;
                    }
                }
                else
                {
                    ClearAll();
                    PopulateGrid();

                    ddlNetworkpopulate.Items.Clear();
                    ddlNetworkpopulate.Enabled = true;
                    ddlSettAccDesc.Items.Clear();
                    ddlSettAccDesc.Items.Add("--Select--");

                    //TO POPULATE THE ENTITY NAME IN THE DROPDOWNLIST
                    SqlDataReader drpopulateFinancialName = objConfigSettAccount.ConfigSettAccount_ddlDevice_SelectedIndexChanged(HttpContext.Current.Session["FinID"].ToString(), ddlDevice.SelectedItem.ToString().Trim());
                    if (!drpopulateFinancialName.HasRows)
                    {
                        if (ddlDevice.SelectedItem.Text != "--Select--")
                        {
                            objConfigSettAccount.Write("On populateNetwork :- Entity is not configure for this device type", Session["LogFileName"].ToString());
                            ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Entity is not configure for this device type...!');", true);
                        }
                        ddlNetworkpopulate.Items.Add(new ListItem("--Select--", "--Select--"));
                        drpopulateFinancialName.Dispose();
                        drpopulateFinancialName.Close();
                        ddlNetworkpopulate.Focus();
                        return;
                    }
                    if (drpopulateFinancialName.HasRows)
                    {
                        ddlNetworkpopulate.Items.Add(new ListItem("--Select--", "--Select--"));
                        while (drpopulateFinancialName.Read())
                        {
                            if (drpopulateFinancialName["ENTITY_NAME"].ToString().Trim().ToUpper() == "SWITCH")
                            {
                                ddlNetworkpopulate.Items.Add(new ListItem(ddlFinName.SelectedItem.Text.ToString().Trim(), drpopulateFinancialName["ENTITY_ID"].ToString()));
                            }
                            else
                            {
                                ddlNetworkpopulate.Items.Add(new ListItem(drpopulateFinancialName["ENTITY_NAME"].ToString(), drpopulateFinancialName["ENTITY_ID"].ToString()));
                            }
                        }
                        drpopulateFinancialName.Dispose();
                        drpopulateFinancialName.Close();
                        ddlNetworkpopulate.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                objConfigSettAccount.Write("Error Catched: On ddlFinNameInt_SelectedIndexChanged,'" + ex.Message.ToString() + "'", Session["LogFileName"].ToString());
                objConfigSettAccount.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Financial Details", ex.Message.ToString());
                //ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + msgConfig.GetXMLValues("ERR_MSG_1") + "');", true);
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
            string Flag = string.Empty;
            try
            {
                //TO DELETE THE RECORD IN THE RECON_SETTLE_STATEMENT_ACCNO TABLE
                //db.SqlCmd.CommandText = "DELETE FROM RECON_SETTLE_STATEMENT_ACCNO WHERE FIN_ID = '" + Session["FinID"].ToString().Trim() + "' AND SETTLE_ACCNO = '" + txtSettAccNum.Text.Trim() + "' AND BRANCH_CODE = '" + txtBranchCode.Text.Trim() + "' AND NETWORK_NAME='" + ddlNetworkpopulate.SelectedItem.Text.Trim() + "' AND DEVICE_TYPE='" + ddlDevice.SelectedItem.Text.Trim() + "'";
                //objConfigSettAccount.Write("ConfigSettlementAccount:- on Deleting: " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                //db.SqlCmd.ExecuteNonQuery();
                //db.SqlCommmandDispose();
                //db.SqlTxnCommit();
                objConfigSettAccount.ConfigSettAccount_Delete(HttpContext.Current.Session["FinID"].ToString(), txtSettAccNum.Text.Trim(), txtBranchCode.Text.Trim(), ddlNetworkpopulate.SelectedItem.ToString().Trim(), ddlDevice.SelectedItem.ToString().Trim());
                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('SETTLEMENT ACCOUNT DETAILS DELETE SUCCESSFULLY');", true);

                //BIND THE VALUES TO THE GRID
                //grvTerminalID.SelectedIndex = -1;
                Flag = string.Empty;
                ViewState["Flag"] = Flag;
                gridPopulate();
                PopulateAccountDescription();
                ddlNetworkpopulate.Enabled = true;
                ClearAll();
                objConfigSettAccount.Write("ConfigSettlementAccount: Call the Function clearAll(),", Session["LogFileName"].ToString());
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objConfigSettAccount.Write("ConfigSettlementAccount:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        protected void btnOK_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {
                if (txtSettAccName.Text == null)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Enter Account Name...!');", true);
                    return;
                }
                else
                {
                    if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                    {
                        //TO CHECK TERMINAL_NAME IS ALREADY OCCUR IN RECON_TERMINALMAKE_CONFIG TABLE
                        OracleDataReader DR = objConfigSettAccount.Oracle_ConfigSettAccount_OK(HttpContext.Current.Session["FinID"].ToString(), ddlNetworkpopulate.SelectedItem.Text.ToString().Trim(), txtSettAccName.Text.Trim().ToUpper());
                        if (DR.Read())
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('ACCOUNT DESCRIPTION ALREADY EXIST...!');", true);
                            return;
                        }
                        DR.Dispose();
                        ViewState["Flag"] = txtSettAccName.Text.ToString().Trim();
                        PopulateAccountDescription();
                        Disable();
                        PnlDisable();
                        txtSettAccName.Text = "";
                        ddlNetworkpopulate.Enabled = false;
                        ddlSettAccDesc.Enabled = true;
                        btnCancel.Enabled = true;
                        unlockTextBoxes();
                    }
                    else
                    {
                        //TO CHECK TERMINAL_NAME IS ALREADY OCCUR IN RECON_TERMINALMAKE_CONFIG TABLE
                        SqlDataReader DR = objConfigSettAccount.ConfigSettAccount_OK(HttpContext.Current.Session["FinID"].ToString(), ddlNetworkpopulate.SelectedItem.Text.ToString().Trim(), txtSettAccName.Text.Trim().ToUpper());
                        if (DR.Read())
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('ACCOUNT DESCRIPTION ALREADY EXIST...!');", true);
                            return;
                        }
                        DR.Dispose();
                        ViewState["Flag"] = txtSettAccName.Text.ToString().Trim();
                        PopulateAccountDescription();
                        Disable();
                        PnlDisable();
                        txtSettAccName.Text = "";
                        ddlNetworkpopulate.Enabled = false;
                        ddlSettAccDesc.Enabled = true;
                        btnCancel.Enabled = true;
                        unlockTextBoxes();
                    }
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objConfigSettAccount.Write("ConfigSettlementAccount:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        public void PopulateAccountDescription()
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                ddlSettAccDesc.Items.Clear();
                ddlSettAccDesc.Items.Add("--Select--");
                OracleDataReader drAccDesc = objConfigSettAccount.Oracle_ConfigSettAccount_PopulateAccountDescription(ddlFinName.SelectedValue, ddlNetworkpopulate.SelectedItem.Text.Trim());
                if (drAccDesc.HasRows)
                {
                    while (drAccDesc.Read())
                    {
                        ddlSettAccDesc.Items.Add(drAccDesc["DESCRIPTION"].ToString().Trim());
                    }
                }
                drAccDesc.Close();
                drAccDesc.Dispose();
                if (ViewState["Flag"].ToString() != string.Empty)
                {
                    ddlSettAccDesc.Items.Add(ViewState["Flag"].ToString().Trim());
                    ddlSettAccDesc.SelectedValue = ViewState["Flag"].ToString().Trim();
                }
                else
                {
                    if (ddlSettAccDesc.Items.Count > 1)
                    {
                        ddlSettAccDesc.SelectedIndex = 1;
                    }
                }
            }
            else
            {
                ddlSettAccDesc.Items.Clear();
                ddlSettAccDesc.Items.Add("--Select--");
                SqlDataReader drAccDesc = objConfigSettAccount.ConfigSettAccount_PopulateAccountDescription(ddlFinName.SelectedValue, ddlNetworkpopulate.SelectedItem.Text.Trim());
                if (drAccDesc.HasRows)
                {
                    while (drAccDesc.Read())
                    {
                        ddlSettAccDesc.Items.Add(drAccDesc["DESCRIPTION"].ToString().Trim());
                    }
                }
                drAccDesc.Close();
                drAccDesc.Dispose();
                if (ViewState["Flag"].ToString() != string.Empty)
                {
                    ddlSettAccDesc.Items.Add(ViewState["Flag"].ToString().Trim());
                    ddlSettAccDesc.SelectedValue = ViewState["Flag"].ToString().Trim();
                }
                else
                {
                    if (ddlSettAccDesc.Items.Count > 1)
                    {
                        ddlSettAccDesc.SelectedIndex = 1;
                    }
                }
            }
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ddlNetworkpopulate.Items.Clear();
            ddlNetworkpopulate.Items.Add("--Select--");
            ddlNetworkpopulate.Enabled = true;
            ddlSettAccDesc.Items.Clear();
            ddlSettAccDesc.Items.Add("--Select--");
            ddlDevice.SelectedIndex = 0;
            ddlNetworkpopulate.Enabled = false;
            btnNew.Enabled = true;
            PopulateAccountDescription();
            PopulateGrid();
            ClearAll();
        }
        protected void grdSettAcc_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string getFinID = "";
                
                lockTextBoxes();
                objConfigSettAccount.Write("ConfigurationSettlementAccount: Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());

                btnNew.Visible = false;
                btnEdit.Visible = true;
                btnSave.Visible = false;
                btnDelete.Visible = true;

                ddlFinName.SelectedItem.Text = grdSettAcc.Rows[grdSettAcc.SelectedIndex].Cells[0].Text.Trim();
                getFinID = ddlFinName.SelectedItem.Value;
                ddlNetworkpopulate.SelectedItem.Text = grdSettAcc.Rows[grdSettAcc.SelectedIndex].Cells[1].Text.Trim();
                ddlSettAccDesc.SelectedValue = grdSettAcc.Rows[grdSettAcc.SelectedIndex].Cells[2].Text.Trim();
                ddlDevice.SelectedValue = grdSettAcc.Rows[grdSettAcc.SelectedIndex].Cells[6].Text.Trim();
                txtSettAccNum.Text = grdSettAcc.Rows[grdSettAcc.SelectedIndex].Cells[3].Text.Trim();
                txtBranchCode.Text = grdSettAcc.Rows[grdSettAcc.SelectedIndex].Cells[4].Text.Trim();
                txtDisplayOrder.Text = grdSettAcc.Rows[grdSettAcc.SelectedIndex].Cells[5].Text.Trim();
                objConfigSettAccount.Write("ConfigurationSettlementAccount: On grdSettAcc_SelectedIndexChanged Showed the Group Details in the corresponding Controls,'" + ddlNetworkpopulate.SelectedItem.Text.Trim() + "','" + ddlSettAccDesc.SelectedItem.Text.Trim().ToUpper() + "','" + txtSettAccNum.Text.Trim() + "','" + txtBranchCode.Text.Trim() + "','" + txtDisplayOrder.Text.Trim() + "'", Session["LogFileName"].ToString());
                ddlSettAccDesc.Enabled = false;
                ddlNetworkpopulate.Enabled = false;
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objConfigSettAccount.Write("ConfigurationSettlementAccount:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        protected void btnExit_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            ddlSettAccDesc.Enabled = false;
            ddlNetworkpopulate.Enabled = true;
            btnNew.Enabled = true;
            btnCancel.Enabled = true;
            ClearAll();
            PnlDisable();
            objConfigSettAccount.Write("Call the Function clearAll(),", Session["LogFileName"].ToString());
        }
        protected void ddlNetworkpopulate_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlNetworkpopulate.SelectedItem.Text == "--Select--")
            {
                ddlSettAccDesc.Items.Clear();
                ddlSettAccDesc.Items.Add("--Select--");
                ClearAll();
                gridPopulate();
            }
            else
            {
                gridPopulate();
                PopulateAccountDescription();
            }
        }
        protected void btnNew_Click(object sender, EventArgs e)
        {
            
            ClearAll();
            objConfigSettAccount.Write("ConfigurationSettlementAccount : Call the Function clearAll(),", Session["LogFileName"].ToString());
            unlockTextBoxes();
            objConfigSettAccount.Write("ConfigurationSettlementAccount : Call the Function unlockTextBoxes(),", Session["LogFileName"].ToString());
            ViewState["Save_Flag"] = "";
            Enable();
            CtlDisable();
            pnlFieldName.Visible = true;
            ViewState["Save_Flag"] = "";
            ViewState["Save_Flag"] = "Insert";
            PnlEnable();
            ddlNetworkpopulate.Enabled = false;
            btnNew.Enabled = false;
            btnCancel.Enabled = false;
            txtSettAccName.Focus();
        }
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            unlockTextBoxes();
            objConfigSettAccount.Write("ConfigurationSettlementAccount: Call the Function unlockTextBoxes(),", Session["LogFileName"].ToString());
            grdSettAcc.Enabled = false;
            ViewState["Save_Flag"] = "";

            btnNew.Visible = false;
            btnDelete.Visible = false;
            btnEdit.Visible = false;
            btnSave.Visible = true;

            ddlNetworkpopulate.Enabled = false;
            txtSettAccNum.ReadOnly = false;
            txtBranchCode.ReadOnly = false;
            txtDisplayOrder.ReadOnly = true;
            ViewState["Save_Flag"] = "";
            ViewState["Save_Flag"] = "Update";
        }
        protected void ddlSettAccDesc_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        public void ClearAll()
        {
            lockTextBoxes();
            objConfigSettAccount.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());
            Enable();
            ddlSettAccDesc.Enabled = false;
            txtSettAccNum.Text = "";
            txtBranchCode.Text = "";
            txtDisplayOrder.Text = "";
            txtSettAccName.Text = "";
            grdSettAcc.Enabled = true;
            grdSettAcc.SelectedIndex = -1;
        }
        void lockTextBoxes()
        {
            //ddlNetworkpopulate
            txtSettAccNum.ReadOnly = true;
            txtBranchCode.ReadOnly = true;
            txtDisplayOrder.ReadOnly = true;
            txtSettAccName.ReadOnly = true;
            ddlFinName.Enabled = false;
            ddlDevice.Enabled = false;
            ddlNetworkpopulate.Enabled = false;
        }
        void unlockTextBoxes()
        {
            //ddlNetworkpopulate
            txtSettAccNum.ReadOnly = false;
            txtBranchCode.ReadOnly = false;
            txtDisplayOrder.ReadOnly = false;
            txtSettAccName.ReadOnly = false;
            if (HttpContext.Current.Session["PFinId"].ToString() == "")
            {
                ddlFinName.SelectedValue = "0";
                ddlFinName.Enabled = true;
            }
            else
            {
                ddlFinName.SelectedValue = Session["FinID"].ToString().Trim();
                ddlFinName.Enabled = false;
            }
            ddlDevice.Enabled = true;
        }
        public void Enable()
        {
            btnNew.Visible = true;
            btnSave.Visible = false;
            btnEdit.Visible = false;
            btnDelete.Visible = false;
        }
        public void Disable()
        {
            btnNew.Visible = false;
            btnSave.Visible = true;
            btnEdit.Visible = false;
            btnDelete.Visible = false;
        }
        public void CtlDisable()
        {
            ddlSettAccDesc.Enabled = false;
            ddlSettAccDesc.Enabled = false;
            grdSettAcc.Enabled = false;
        }
        public void CtlEnable()
        {
            ddlSettAccDesc.Enabled = true;
            ddlSettAccDesc.Enabled = true;
            grdSettAcc.Enabled = true;
        }
        public void PnlDisable()
        {
            idFieldPlace.Visible = false;
            lblSettlAccName.Visible = false;
            pnlFieldName.Visible = false;
        }
        public void PnlEnable()
        {
            idFieldPlace.Visible = true;
            lblSettlAccName.Visible = true;
            pnlFieldName.Visible = true;
        }
        //private string populateFinancial()
        //{
        //    if (HttpContext.Current.Session["General_DB"].ToString() == "1")
        //    {
        //        string Fin_ID = string.Empty;
        //        string Fin_Desc = string.Empty;
        //        ddlNetworkpopulate.Items.Clear();
        //        ddlFinName.Items.Clear();
        //        OracleDataReader drFetchFinID = objConfigSettAccount.Oracle_ConfigSettAccount_populateFinancial(ddlFinName.SelectedValue);
        //        if (drFetchFinID.Read())
        //        {
        //            Fin_ID = drFetchFinID["FIN_ID"].ToString().Trim();
        //            Fin_Desc = drFetchFinID["FIN_DESC"].ToString().Trim();
        //            ddlFinName.Items.Add(new ListItem(Fin_Desc, Fin_ID));
        //        }
        //        drFetchFinID.Dispose();
        //        if (Fin_ID == "")
        //        {
        //            ddlFinName.Items.Clear();
        //            return "";
        //        }
        //        return "OK";
        //    }
        //    else
        //    {
        //        string Fin_ID = string.Empty;
        //        string Fin_Desc = string.Empty;
        //        ddlNetworkpopulate.Items.Clear();
        //        ddlFinName.Items.Clear();
        //        SqlDataReader drFetchFinID = objConfigSettAccount.ConfigSettAccount_populateFinancial(HttpContext.Current.Session["FinID"].ToString());
        //        if (drFetchFinID.Read())
        //        {
        //            Fin_ID = drFetchFinID["FIN_ID"].ToString().Trim();
        //            Fin_Desc = drFetchFinID["FIN_DESC"].ToString().Trim();
        //            ddlFinName.Items.Add(new ListItem(Fin_Desc, Fin_ID));
        //        }
        //        drFetchFinID.Dispose();
        //        if (Fin_ID == "")
        //        {
        //            ddlFinName.Items.Clear();
        //            return "";
        //        }
        //        return "OK";
        //    }
        //}
       
    }
}