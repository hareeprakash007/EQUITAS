using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;
using System.Data.SqlClient;
using System.Data.OracleClient;


namespace StarRecon
{
    public partial class Config_MemBank : System.Web.UI.Page
    {
        string Msg = string.Empty;
        BL_Config_MemBank ObjMemBank = new BL_Config_MemBank();
        private string Screen_Name = "Member Bank Configuration";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Server.Transfer("Default.aspx");
            }
            try
            {
                if (!IsPostBack)
                {
                    lockTextBoxes();
                    ObjMemBank.gridMemBankPopulate(grvMemBankConfig, string.Empty);
                    ObjMemBank.gridMemBINPopulate(grvMemBinConfig, string.Empty);
                    ObjMemBank.gridMapBINPopulate(grvMapBinConfig, Session["FinID"].ToString());
                    ObjMemBank.BindMemBankName(ddlBName, Screen_Name);
                    ObjMemBank.BindMemBankName(ddlMapBName, Screen_Name);
                    ObjMemBank.BindOtherEntity(ddlMapNWName, Session["FinID"].ToString(), Screen_Name);
                    btnNewMBC.Visible = true;
                    btnEditMBC.Visible = false;
                    btnSaveMBC.Visible = false;
                    btnDeleteMBC.Visible = false;

                    btnNewBIN.Visible = true;
                    btnEditBIN.Visible = false;
                    btnSaveBIN.Visible = false;
                    btnDeleteBIN.Visible = false;

                    btnNewMAP.Visible = true;
                    btnEditMAP.Visible = false;
                    btnSaveMAP.Visible = false;
                    btnDeleteMAP.Visible = false;
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    ObjMemBank.Write("MemBankConfig:- -Exception: " + ex.Message, Session["LogFileName"].ToString());

                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        protected void btnNew_Click(object sender, EventArgs e)
        {
            if (ajaxTabContainer.ActiveTabIndex == 0)
            {
                clearAll();
                ObjMemBank.Write("Call the Function clearAll(0)", Session["LogFileName"].ToString());
                unlockTextBoxes();
                ObjMemBank.Write("Call the Function unlockTextBoxes(0)", Session["LogFileName"].ToString());
                txtBIC.Focus();
                grvMemBankConfig.Enabled = false;
                btnNewMBC.Visible = false;
                btnEditMBC.Visible = false;
                btnSaveMBC.Visible = true;
                btnDeleteMBC.Visible = false;
                ViewState["Save_Flag"] = "Insert";
            }
            if (ajaxTabContainer.ActiveTabIndex == 1)
            {
                clearAll();
                ObjMemBank.Write("Call the Function clearAll(1)", Session["LogFileName"].ToString());
                unlockTextBoxes();
                ObjMemBank.Write("Call the Function unlockTextBoxes(1)", Session["LogFileName"].ToString());
                grvMemBinConfig.Enabled = false;
                btnNewBIN.Visible = false;
                btnEditBIN.Visible = false;
                btnSaveBIN.Visible = true;
                btnDeleteBIN.Visible = false;
                ViewState["Save_Flag"] = "Insert";
            }
            if (ajaxTabContainer.ActiveTabIndex == 2)
            {
                clearAll();
                ObjMemBank.Write("Call the Function clearAll(2)", Session["LogFileName"].ToString());
                unlockTextBoxes();
                ObjMemBank.Write("Call the Function unlockTextBoxes(2)", Session["LogFileName"].ToString());
                grvMapBinConfig.Enabled = false;
                btnNewMAP.Visible = false;
                btnEditMAP.Visible = false;
                btnSaveMAP.Visible = true;
                btnDeleteMAP.Visible = false;
                ViewState["Save_Flag"] = "Insert";
            }
        }
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            if (ajaxTabContainer.ActiveTabIndex == 0)
            {
                unlockTextBoxes();
                ObjMemBank.Write("Call the Function unlockTextBoxes(),", Session["LogFileName"].ToString());

                grvMemBankConfig.Enabled = false;

                btnNewMBC.Visible = false;
                btnDeleteMBC.Visible = false;
                btnEditMBC.Visible = false;
                btnSaveMBC.Visible = true;

                txtBIC.ReadOnly = true;
                txtBankName.ReadOnly = false;
                txtAliasName.ReadOnly = false;
                txtDesc.ReadOnly = false;

                ViewState["Save_Flag"] = "Update";
            }
            if (ajaxTabContainer.ActiveTabIndex == 1)
            {
                unlockTextBoxes();
                ObjMemBank.Write("Call the Function unlockTextBoxes(1),", Session["LogFileName"].ToString());
                grvMemBinConfig.Enabled = false;

                btnNewBIN.Visible = false;
                btnDeleteBIN.Visible = false;
                btnEditBIN.Visible = false;
                btnSaveBIN.Visible = true;

                ddlBName.Enabled = false;
                txtBIC.ReadOnly = true;
                txtBinNum.ReadOnly = false;

                ViewState["Save_Flag"] = "Update";
            }
            if (ajaxTabContainer.ActiveTabIndex == 2)
            {
                unlockTextBoxes();
                ObjMemBank.Write("Call the Function unlockTextBoxes(2),", Session["LogFileName"].ToString());
                grvMapBinConfig.Enabled = false;

                btnNewMAP.Visible = false;
                btnDeleteMAP.Visible = false;
                btnEditMAP.Visible = false;
                btnSaveMAP.Visible = true;

                ddlMapBName.Enabled = false;
                ViewState["Save_Flag"] = "Update";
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
            string Msg = string.Empty;
            try
            {
                if (ajaxTabContainer.ActiveTabIndex == 0)
                {
                    if (ViewState["Save_Flag"].ToString() == "Insert")
                    {
                        Msg = ObjMemBank.CheckMemBankinformation(txtBIC.Text, txtBankName.Text, txtAliasName.Text, string.Empty, string.Empty, "0");
                        if (Msg == "")
                        {
                            Msg = ObjMemBank.ManipulateMemBankBinConfig(txtBankName.Text, txtBIC.Text, txtAliasName.Text, txtDesc.Text, string.Empty, string.Empty, ViewState["Save_Flag"].ToString(), "0");
                        }
                    }
                    else
                    {
                        Msg = ObjMemBank.CheckMemBankinformation(string.Empty, txtBankName.Text, txtAliasName.Text, string.Empty, string.Empty, "0");
                        if (Msg == "")
                        {
                            Msg = ObjMemBank.ManipulateMemBankBinConfig(txtBankName.Text, txtBIC.Text, txtAliasName.Text, txtDesc.Text, string.Empty, string.Empty, ViewState["Save_Flag"].ToString(), "0");
                        }
                    }
                }
                else if (ajaxTabContainer.ActiveTabIndex == 1)
                {
                    if (ViewState["Save_Flag"].ToString() == "Insert")
                    {
                        Msg = ObjMemBank.CheckMemBankinformation(txtBaIC.Text, ddlBName.SelectedItem.Text, txtAlName.Text, txtBinNum.Text, string.Empty, "1");
                        if (Msg == "")
                        {
                            Msg = ObjMemBank.ManipulateMemBankBinConfig(ddlBName.SelectedItem.Text, txtBaIC.Text, txtAlName.Text, string.Empty, txtBinNum.Text, string.Empty, ViewState["Save_Flag"].ToString(), "1");
                        }
                    }
                    else
                    {
                        Msg = ObjMemBank.CheckMemBankinformation(txtBaIC.Text, ddlBName.SelectedItem.Text, txtAlName.Text, txtBinNum.Text, string.Empty, "1");
                        if (Msg == "")
                        {
                            Msg = ObjMemBank.ManipulateMemBankBinConfig(ddlBName.SelectedItem.Text, txtBaIC.Text, txtAlName.Text, string.Empty, txtBinNum.Text, string.Empty, ViewState["Save_Flag"].ToString(), "1");
                        }
                    }
                }
                else
                {
                    if (ViewState["Save_Flag"].ToString() == "Insert")
                    {
                        Msg = ObjMemBank.CheckMemBankinformation(txtMapBICode.Text, string.Empty, string.Empty, txtMapNWBin.Text, Session["FinID"].ToString(), "2");
                        if (Msg == "")
                        {
                            Msg = ObjMemBank.ManipulateMemBankBinConfig(string.Empty, txtMapBICode.Text, string.Empty, string.Empty, txtMapNWBin.Text, Session["FinID"].ToString(), ViewState["Save_Flag"].ToString(), "2");
                        }
                    }
                    else
                    {
                        Msg = ObjMemBank.CheckMemBankinformation(txtMapBICode.Text, string.Empty, string.Empty, txtMapNWBin.Text, Session["FinID"].ToString(), "2");
                        if (Msg == "")
                        {
                            Msg = ObjMemBank.ManipulateMemBankBinConfig(string.Empty, txtMapBICode.Text, string.Empty, string.Empty, txtMapNWBin.Text, Session["FinID"].ToString(), ViewState["Save_Flag"].ToString(), "2");
                        }
                    }
                }
                ObjMemBank.gridMemBankPopulate(grvMemBankConfig, string.Empty);
                ObjMemBank.gridMemBINPopulate(grvMemBinConfig, string.Empty);
                ObjMemBank.gridMapBINPopulate(grvMapBinConfig, Session["FinID"].ToString());
                ObjMemBank.BindMemBankName(ddlBName, Screen_Name);
                ObjMemBank.BindMemBankName(ddlMapBName, Screen_Name);
                ObjMemBank.BindOtherEntity(ddlMapNWName, Session["FinID"].ToString(), Screen_Name);
                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + Msg + "');", true);
                ObjMemBank.BindMemBankName(ddlBName, Screen_Name);
                clearAll();
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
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
            string FinID = "";
            FinID = Session["FinID"].ToString();
            if (ajaxTabContainer.ActiveTabIndex == 0)
            {
                Msg = ObjMemBank.ManipulateMemBankBinConfig(txtBankName.Text, txtBIC.Text, txtAliasName.Text, txtDesc.Text, string.Empty, string.Empty, "Delete", "0");
            }
            else if (ajaxTabContainer.ActiveTabIndex == 1)
            {
                Msg = ObjMemBank.ManipulateMemBankBinConfig(ddlBName.SelectedItem.Text, txtBaIC.Text, txtAlName.Text, string.Empty, txtBinNum.Text, string.Empty, "Delete", "1");
            }
            else
            {
                Msg = ObjMemBank.ManipulateMemBankBinConfig(string.Empty, txtMapBICode.Text, string.Empty, string.Empty, txtMapNWBin.Text, Session["FinID"].ToString(), "Delete", "2");
            }
            ObjMemBank.gridMemBankPopulate(grvMemBankConfig, string.Empty);
            ObjMemBank.gridMemBINPopulate(grvMemBinConfig, string.Empty);
            ObjMemBank.gridMapBINPopulate(grvMapBinConfig, Session["FinID"].ToString());
            clearAll();
            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + Msg + "');", true);

        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            if (ajaxTabContainer.ActiveTabIndex == 0)
            {
                clearAll();
                ObjMemBank.Write("Call the Function clearAll(),", Session["LogFileName"].ToString());
            }
            if (ajaxTabContainer.ActiveTabIndex == 1)
            {
                ddlBName.SelectedIndex = 0;
                clearAll();
                ObjMemBank.Write("Call the Function clearAll(),", Session["LogFileName"].ToString());
            }
            if (ajaxTabContainer.ActiveTabIndex == 2)
            {
                ddlMapBName.SelectedIndex = 0;
                ddlMapNWName.SelectedIndex = 0;
                clearAll();
                ObjMemBank.Write("Call the Function clearAll(),", Session["LogFileName"].ToString());
            }
        }
        protected void grvMemBankConfig_SelectedIndexChanged(object sender, EventArgs e)
        {
            lockTextBoxes();
            ObjMemBank.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());

            btnNewMBC.Visible = false;
            btnEditMBC.Visible = true;
            btnSaveMBC.Visible = false;
            btnDeleteMBC.Visible = true;

            lblBIC.Visible = true;
            txtBIC.Visible = true;

            try
            {
                txtBIC.Text = grvMemBankConfig.Rows[grvMemBankConfig.SelectedIndex].Cells[0].Text.Trim();
                txtBankName.Text = grvMemBankConfig.Rows[grvMemBankConfig.SelectedIndex].Cells[1].Text.Trim();
                txtAliasName.Text = grvMemBankConfig.Rows[grvMemBankConfig.SelectedIndex].Cells[2].Text.Trim();
                txtDesc.Text = grvMemBankConfig.Rows[grvMemBankConfig.SelectedIndex].Cells[3].Text.Trim();

                ViewState["BIC"] = txtBIC.Text;
                ObjMemBank.Write("MemBankConfig:- On grvMemBankConfig_SelectedIndexChanged Showed the Bank Details in the corresponding Controls,'" + txtBIC.Text.Trim() + "','" + txtBankName.Text.Trim() + "','" + txtAliasName.Text.Trim() + "','" + txtDesc.Text.Trim() + "'", Session["LogFileName"].ToString());
            }
            catch (Exception ex)
            {
                ObjMemBank.Write("Error Catched:MemBankConfig:- On grvMemBankConfig_SelectedIndexChanged,'" + ex.Message.ToString() + "'", Session["LogFileName"].ToString());
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + ex.Message + "');", true);
            }
        }
        private void clearAll()
        {
            if (ajaxTabContainer.ActiveTabIndex == 0)
            {
                lockTextBoxes();
                ObjMemBank.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());

                btnNewMBC.Visible = true;
                btnEditMBC.Visible = false;
                btnSaveMBC.Visible = false;
                btnDeleteMBC.Visible = false;

                txtBIC.Text = "";
                txtBankName.Text = "";
                txtAliasName.Text = "";
                txtDesc.Text = "";
                grvMemBankConfig.Enabled = true;
            }
            if (ajaxTabContainer.ActiveTabIndex == 1)
            {
                lockTextBoxes();
                ObjMemBank.Write("Call the Function lockTextBoxesBIN(),", Session["LogFileName"].ToString());

                btnNewBIN.Visible = true;
                btnEditBIN.Visible = false;
                btnSaveBIN.Visible = false;
                btnDeleteBIN.Visible = false;

                txtBaIC.Text = "";
                txtAlName.Text = "";
                txtBinNum.Text = "";

                grvMemBinConfig.Enabled = true;
            }
            if (ajaxTabContainer.ActiveTabIndex == 2)
            {
                lockTextBoxes();
                ObjMemBank.Write("Call the Function lockTextBoxes(2),", Session["LogFileName"].ToString());

                btnNewMAP.Visible = true;
                btnEditMAP.Visible = false;
                btnSaveMAP.Visible = false;
                btnDeleteMAP.Visible = false;
                txtMapBICode.Text = "";
                txtMapNWBin.Text = "";

                grvMapBinConfig.Enabled = true;
            }
        }
        private void lockTextBoxes()
        {
            if (ajaxTabContainer.ActiveTabIndex == 0)
            {
                txtBIC.ReadOnly = true;
                txtBankName.ReadOnly = true;
                txtAliasName.ReadOnly = true;
                txtDesc.ReadOnly = true;
            }
            if (ajaxTabContainer.ActiveTabIndex == 1)
            {
                ddlBName.Enabled = false;
                txtBaIC.ReadOnly = true;
                txtAlName.ReadOnly = true;
                txtBinNum.ReadOnly = true;
            }

            if (ajaxTabContainer.ActiveTabIndex == 2)
            {
                ddlMapBName.Enabled = false;
                ddlMapNWName.Enabled = false;
            }
        }
        private void unlockTextBoxes()
        {
            if (ajaxTabContainer.ActiveTabIndex == 0)
            {
                txtBIC.ReadOnly = false;
                txtBankName.ReadOnly = false;
                txtAliasName.ReadOnly = false;
                txtDesc.ReadOnly = false;
            }

            if (ajaxTabContainer.ActiveTabIndex == 1)
            {
                ddlBName.Enabled = true;
                txtBaIC.ReadOnly = true;
                txtDesc.ReadOnly = true;
                txtBinNum.ReadOnly = false;
            }

            if (ajaxTabContainer.ActiveTabIndex == 2)
            {
                ddlMapBName.Enabled = true;
                ddlMapNWName.Enabled = true;
            }
        }
        protected void grvMemBinConfig_SelectedIndexChanged(object sender, EventArgs e)
        {
            lockTextBoxes();
            ObjMemBank.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());

            btnNewBIN.Visible = false;
            btnEditBIN.Visible = true;
            btnSaveBIN.Visible = false;
            btnDeleteBIN.Visible = true;

            try
            {
                ddlBName.ClearSelection();
                txtBaIC.Text = grvMemBinConfig.Rows[grvMemBinConfig.SelectedIndex].Cells[0].Text.Trim();
                ddlBName.Items.FindByText(grvMemBinConfig.Rows[grvMemBinConfig.SelectedIndex].Cells[1].Text).Selected = true;
                txtAlName.Text = grvMemBinConfig.Rows[grvMemBinConfig.SelectedIndex].Cells[2].Text.Trim();
                txtBinNum.Text = grvMemBinConfig.Rows[grvMemBinConfig.SelectedIndex].Cells[3].Text.Trim();
                ObjMemBank.Write("MemBankConfig:-On grvMemBinConfig_SelectedIndexChanged Showed the Bank Details in the corresponding Controls,'" + txtBIC.Text.Trim() + "','" + txtBankName.Text.Trim() + "','" + txtAliasName.Text.Trim() + "','" + txtDesc.Text.Trim() + "'", Session["LogFileName"].ToString());
            }
            catch (Exception ex)
            {
                ObjMemBank.Write("Error Catched:MemBankConfig:- On grvMemBinConfig_SelectedIndexChanged,'" + ex.Message.ToString() + "'", Session["LogFileName"].ToString());
                ObjMemBank.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Bank Configuration", ex.Message.ToString());
            }

        }
        protected void ddlMapBName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                txtMapBICode.Text = "";
                if (ddlMapBName.SelectedItem.Text != "--Select--")
                {
                    txtBaIC.Text = ddlBName.SelectedValue.ToString();
                    OracleDataReader dr = ObjMemBank.Oracle_PopulateBankInformation(ddlMapBName.SelectedValue, Screen_Name);
                    if (dr.HasRows)
                    {
                        if (dr.Read())
                        {
                            txtMapBICode.Text = dr["MEM_BANK_ID"].ToString();
                        }
                    }
                    dr.Dispose();
                    dr.Close();
                }
            }
            else
            {
                txtMapBICode.Text = "";
                if (ddlMapBName.SelectedItem.Text != "--Select--")
                {
                    txtBaIC.Text = ddlBName.SelectedValue.ToString();
                    SqlDataReader dr = ObjMemBank.PopulateBankInformation(ddlMapBName.SelectedValue, Screen_Name);
                    if (dr.HasRows)
                    {
                        if (dr.Read())
                        {
                            txtMapBICode.Text = dr["MEM_BANK_ID"].ToString();
                        }
                    }
                    dr.Dispose();
                    dr.Close();
                }
            }
        }
        protected void ddlMapNWName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                txtMapNWBin.Text = "";
                if (ddlMapNWName.SelectedItem.Text != "--Select--")
                {
                    OracleDataReader dr = ObjMemBank.Oracle_PopulateNetworkBIN(ddlMapNWName.SelectedValue, Screen_Name);
                    if (dr.HasRows)
                    {
                        if (dr.Read())
                        {
                            txtMapNWBin.Text = dr["BIN"].ToString();
                        }
                    }
                }
            }
            else
            {
                txtMapNWBin.Text = "";
                if (ddlMapNWName.SelectedItem.Text != "--Select--")
                {
                    SqlDataReader dr = ObjMemBank.PopulateNetworkBIN(ddlMapNWName.SelectedValue, Screen_Name);
                    if (dr.HasRows)
                    {
                        if (dr.Read())
                        {
                            txtMapNWBin.Text = dr["BIN"].ToString();
                        }
                    }
                    //txtMapNWBin.Enabled = true;
                }
            }
        }
        protected void grvMapBinConfig_SelectedIndexChanged(object sender, EventArgs e)
        {
            lockTextBoxes();
            ObjMemBank.Write("Call the Function lockTextBoxes(3),", Session["LogFileName"].ToString());

            btnNewMAP.Visible = false;
            btnEditMAP.Visible = true;
            btnSaveMAP.Visible = false;
            btnDeleteMAP.Visible = true;

            try
            {
                ddlMapBName.ClearSelection();
                ddlMapNWName.ClearSelection();
                ddlMapBName.Items.FindByText(grvMapBinConfig.Rows[grvMapBinConfig.SelectedIndex].Cells[4].Text).Selected = true;
                txtMapBICode.Text = grvMapBinConfig.Rows[grvMapBinConfig.SelectedIndex].Cells[3].Text.Trim();
                ddlMapNWName.Items.FindByText(grvMapBinConfig.Rows[grvMapBinConfig.SelectedIndex].Cells[1].Text).Selected = true;
                txtMapNWBin.Text = grvMapBinConfig.Rows[grvMapBinConfig.SelectedIndex].Cells[2].Text.Trim();
                ObjMemBank.Write("On grvMapBinConfig_SelectedIndexChanged Showed the Bank Details in the corresponding Controls,'" + txtBIC.Text.Trim() + "','" + txtBankName.Text.Trim() + "','" + txtAliasName.Text.Trim() + "','" + txtDesc.Text.Trim() + "'", Session["LogFileName"].ToString());
            }
            catch (Exception ex)
            {
                ObjMemBank.Write("Error Catched:MemBankConfig:- On grvMapBinConfig_SelectedIndexChanged,'" + ex.Message.ToString() + "'", Session["LogFileName"].ToString());
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + ex + "');", true);
            }
        }
        protected void ddlBName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                txtBaIC.Text = "";
                txtAlName.Text = "";
                txtBinNum.Text = "";
                if (ddlBName.SelectedItem.Text != "--Select--")
                {
                    txtBaIC.Text = ddlBName.SelectedValue.ToString();
                    OracleDataReader dr = ObjMemBank.Oracle_PopulateBankInformation(ddlBName.SelectedValue, Screen_Name);
                    if (dr.HasRows)
                    {
                        if (dr.Read())
                        {
                            txtAlName.Text = dr["MEM_BANK_ALIAS"].ToString();
                            txtBaIC.Text = ddlBName.SelectedValue;
                        }
                    }
                }
            }
            else
            {
                txtBaIC.Text = "";
                txtAlName.Text = "";
                txtBinNum.Text = "";
                if (ddlBName.SelectedItem.Text != "--Select--")
                {
                    txtBaIC.Text = ddlBName.SelectedValue.ToString();
                    SqlDataReader dr = ObjMemBank.PopulateBankInformation(ddlBName.SelectedValue, Screen_Name);
                    if (dr.HasRows)
                    {
                        if (dr.Read())
                        {
                            txtAlName.Text = dr["MEM_BANK_ALIAS"].ToString();
                            txtBaIC.Text = ddlBName.SelectedValue;
                        }
                    }
                }
            }
        }
        protected void ajaxTabContainer_ActiveTabChanged(object sender, EventArgs e)
        {
            if (ajaxTabContainer.ActiveTabIndex == 0)
            {
                lockTextBoxes();
            }
            else if (ajaxTabContainer.ActiveTabIndex == 0)
            {
                lockTextBoxes();
            }
            else
            {
                lockTextBoxes();
            }
        }
    }
}