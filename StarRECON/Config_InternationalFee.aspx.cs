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
namespace StarRECON
{
    public partial class Config_InternationalFee : System.Web.UI.Page
    {
        //New Object Initialization for classes
        BL_Config_FeeDOMINTER objFee = new BL_Config_FeeDOMINTER();
        ActivityLog objAct = new ActivityLog();
        public string Fee_Config_Type;
        private string PageName = "Config DomesticFee";
        public static string FEE_TYPE = "I";
        public int SaveFlag = 1;
        public string ScreenName = "Fee Configuration Page";
        string ApproveRejectStatus = string.Empty;
        string Device1 = string.Empty;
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
                    tbldetails.Disabled = true;
                    string group_type = string.Empty;
                    objAct.BindFinancial(ddlFinName, PageName, true);
                    objAct.BindCurrencyCode(ddlISSCUR, Session["FinId"].ToString(), PageName);
                    objAct.BindCurrencyCode(ddlACQCUR, Session["FinId"].ToString(), PageName);
                    objAct.BindFeeTxnType(ddlTxnType, Session["FinId"].ToString(), PageName);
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
                    objFee.FEE_CONFIG_TYPE = "F";
                    libEntity.SelectedValue = "0";
                    //
                    objFee.BindReasonCode(ddlReason, HttpContext.Current.Session["FinId"].ToString(), ScreenName);
                    if (HttpContext.Current.Session["MODE"].ToString() == "C")
                    {
                        btnEdit.Visible = false;
                        btnSave.Visible = true;
                        btnCancel.Text = "De-Authorize";
                        btnSave.Text = "Authorize";
                        lblReason.Visible = false;
                        ddlReason.Visible = false;
                        lblRemarks.Visible = false;
                        txtRemarks.Visible = false;
                        btnEdit.Visible = false;
                        btnUpdate.Visible = false;
                        BtnDelete.Visible = false;
                        txtDate.Enabled = false;
                        txtAcquirer.Enabled = false;
                        txtIssuer.Enabled = false;
                        ddlISSCUR.Enabled = false;
                        ddlACQCUR.Enabled = false;
                        IssTax.Enabled = false;
                        ACQTax.Enabled = false;
                        txtAcqSwitchingFee.Enabled = false;
                        txtIssuerSwitchingFee.Enabled = false;
                        txtAcqSwitchingFeeTax.Enabled = false;
                        txtIssuerSwitchingFeeTax.Enabled = false;

                    }
                    else
                    {
                        //GridBind(); 
                        //btnSave.Enabled = true;
                        btnSave.Visible = false;
                        btnEdit.Visible = true;
                        btnCancel.Visible = false;
                        IssTax.ReadOnly = false;
                        txtAcquirer.ReadOnly = false;
                        txtIssuer.ReadOnly = false;
                        //txtGroupName.Enabled = false;
                        //txtGroupDesc.Enabled = false;
                        lblReason.Visible = false;
                        ddlReason.Visible = false;
                        lblRemarks.Visible = false;
                        txtRemarks.Visible = false;
                        ddlTxnType.Enabled = false;
                        ddlFinName.Enabled = false;
                        libEntity.Enabled = false;
                        txtDate.Enabled = false;
                        IssTax.Enabled = false;
                        txtAcquirer.Enabled = false;
                        txtIssuer.Enabled = false;
                        ddlACQCUR.Enabled = false;
                        ddlISSCUR.Enabled = false;
                        ACQTax.Enabled = false;
                        txtAcqSwitchingFee.Enabled = false;
                        txtIssuerSwitchingFee.Enabled = false;
                        txtAcqSwitchingFeeTax.Enabled = false;
                        txtIssuerSwitchingFeeTax.Enabled = false;
                        btnUpdate.Visible = false;
                        btnUpdate.Enabled = false;
                    }
                }
            }
            catch (Exception Ex)
            {
                if (!Ex.Message.Contains("Thread was being aborted"))
                {
                    objFee.Write("Exception Page Load " + ScreenName + Ex.ToString());
                }
            }
        }

        protected void grvFeeConfig_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlTxnType.Enabled = false;
            txtDate.Enabled = false;
            txtAcquirer.Enabled = false;
            txtIssuer.Enabled = false;
            ddlISSCUR.Enabled = false;
            ddlACQCUR.Enabled = false;
            IssTax.Enabled = false;
            ACQTax.Enabled = false;
            txtAcqSwitchingFee.Enabled = false;
            txtIssuerSwitchingFee.Enabled = false;
            txtAcqSwitchingFeeTax.Enabled = false;
            txtIssuerSwitchingFeeTax.Enabled = false;
            objAct.BindFinancial(ddlFinName, PageName, false);
            objAct.BindCurrencyCode(ddlISSCUR, Session["FinId"].ToString(), PageName);
            objAct.BindCurrencyCode(ddlACQCUR, Session["FinId"].ToString(), PageName);
            objAct.BindFeeTxnType(ddlTxnType, Session["FinId"].ToString(), PageName);
            ddlFinName.ClearSelection();
            libEntity.ClearSelection();
            ddlISSCUR.ClearSelection();
            ddlACQCUR.ClearSelection();
            ViewState["ddlTxnType.SelectedValue"] = grvFeeConfig.SelectedRow.Cells[2].Text;
            ViewState["Fee_Type"] = grvFeeConfig.SelectedRow.Cells[1].Text;
            lblDomesticFeeVal.Text = "";


            if (HttpContext.Current.Session["MODE"].ToString() == "C")
            {
                btnEdit.Visible = false;
                btnSave.Visible = true;
                btnSave.Text = "Authorize";
                btnCancel.Visible = true;
                btnCancel.Enabled = true;
                btnCancel.Text = "De-Authorize";
                lblReason.Visible = false;
                ddlReason.Visible = false;
                lblRemarks.Visible = false;
                txtRemarks.Visible = false;
                ViewState["SaveFlag"] = "Update";
                btnEdit.Visible = false;
                btnUpdate.Visible = false;
                btnUpdate.Enabled = false;
            }
            else
            {
                //btnNew.Visible = false;
                ddlTxnType.Enabled = true;
                txtDate.Enabled = true;
                txtAcquirer.Enabled = true;
                txtIssuer.Enabled = true;
                ddlISSCUR.Enabled = true;
                ddlACQCUR.Enabled = true;
                IssTax.Enabled = true;
                ACQTax.Enabled = true;
                txtAcqSwitchingFee.Enabled = true;
                txtIssuerSwitchingFee.Enabled = true;
                txtAcqSwitchingFeeTax.Enabled = true;
                txtIssuerSwitchingFeeTax.Enabled = true;
                btnEdit.Visible = true;
                btnSave.Visible = false;
                btnCancel.Enabled = true;
                lblReason.Visible = false;
                ddlReason.Visible = false;
                lblRemarks.Visible = false;
                txtRemarks.Visible = false;
                btnEdit.Visible = false;
                btnUpdate.Visible = true;
                btnUpdate.Enabled = true;
                ViewState["SaveFlag"] = "Update";
            }
            libEntity.Items.Add(grvFeeConfig.SelectedRow.Cells[2].Text);
            libEntity.Items.FindByText(grvFeeConfig.SelectedRow.Cells[2].Text).Selected = true;
            ddlFinName.Items.FindByText(grvFeeConfig.SelectedRow.Cells[1].Text).Selected = true;
            ddlTxnType.Items.FindByValue(grvFeeConfig.SelectedRow.Cells[3].Text).Selected = true;
            txtAcqSwitchingFee.Text = grvFeeConfig.SelectedRow.Cells[12].Text;
            txtIssuerSwitchingFee.Text = grvFeeConfig.SelectedRow.Cells[13].Text;
            txtAcqSwitchingFeeTax.Text = grvFeeConfig.SelectedRow.Cells[14].Text;
            txtIssuerSwitchingFeeTax.Text = grvFeeConfig.SelectedRow.Cells[15].Text;
            IssTax.Text = grvFeeConfig.SelectedRow.Cells[11].Text;
            ACQTax.Text = grvFeeConfig.SelectedRow.Cells[10].Text;
            txtDate.Text = grvFeeConfig.SelectedRow.Cells[8].Text.ToString();
            txtAcquirer.Text = grvFeeConfig.SelectedRow.Cells[4].Text;
            txtIssuer.Text = grvFeeConfig.SelectedRow.Cells[5].Text;
            ddlACQCUR.Items.FindByValue(grvFeeConfig.SelectedRow.Cells[6].Text).Selected = true;
            ddlISSCUR.Items.FindByValue(grvFeeConfig.SelectedRow.Cells[7].Text).Selected = true;
            ViewState["Slno"] = grvFeeConfig.SelectedRow.Cells[16].Text;
            ViewState["KeyValue"] = grvFeeConfig.Rows[grvFeeConfig.SelectedIndex].Cells[17].Text.Replace("&nbsp;", "");
            ViewState["DeleteFlag"] = grvFeeConfig.Rows[grvFeeConfig.SelectedIndex].Cells[18].Text.Replace("&nbsp;", "");
            ViewState["Save_FlagFin"] = 2;

            string aaaa = ViewState["DeleteFlag"].ToString();
            string bbbb = aaaa.ToString();

        }
        protected void ddlTxnType_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            GetFeeInfo(ddlTxnType.SelectedValue, libEntity.SelectedValue.ToString());
            lblDomesticFeeVal.Text = "";
            clearfee();


        }
        protected void GetFeeInfo(string TxnType, string Entity_ID)
        {
            try
            {
                objFee.FEE_CONFIG_TYPE = "F";
                Fee_Config_Type = objFee.FEE_CONFIG_TYPE;
                DataTable dt = objFee.GetFeeDetail(Fee_Config_Type, ddlTxnType.SelectedValue, FEE_TYPE, libEntity.SelectedValue.ToString(), ddlFinName.SelectedValue);
                grvFeeConfig.DataSource = dt;
                grvFeeConfig.DataBind();
            }
            catch (Exception Ex)
            {
                objFee.Write("Exception GetFeeInfo" + ScreenName + Ex.ToString());
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                objFee.FEE_CONFIG_TYPE = "F";
                Fee_Config_Type = objFee.FEE_CONFIG_TYPE;
                if (Session["MODE"].ToString() == "M")
                {
                    ApproveRejectStatus = "P";
                    objFee.updateFee(Fee_Config_Type, ddlFinName.SelectedValue.ToString(), libEntity.SelectedValue.ToString(), ddlTxnType.SelectedValue, Device1, ddlACQCUR.SelectedValue.ToString(), ddlISSCUR.SelectedValue.ToString(), txtAcquirer.Text, txtIssuer.Text, "GENERAL", txtDate.Text, FEE_TYPE, ACQTax.Text, IssTax.Text, ViewState["KeyValue"].ToString(), ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text, (Convert.ToInt32(ViewState["Slno"])), txtAcqSwitchingFee.Text, txtIssuerSwitchingFee.Text, txtAcqSwitchingFeeTax.Text, txtIssuerSwitchingFeeTax.Text);
                    lblDomesticFeeVal.Text = "International Fee Details Updated Successfully And Waiting or Authorization";
                    lblDomesticFeeVal.ForeColor = System.Drawing.Color.Green;
                    Initial();


                }
                else
                {
                    ApproveRejectStatus = "D";
                    objFee.updateFee(Fee_Config_Type, ddlFinName.SelectedValue.ToString(), libEntity.SelectedValue.ToString(), ddlTxnType.SelectedValue, Device1, ddlACQCUR.SelectedValue.ToString(), ddlISSCUR.SelectedValue.ToString(), txtAcquirer.Text, txtIssuer.Text, "GENERAL", txtDate.Text, FEE_TYPE, ACQTax.Text, IssTax.Text, ViewState["KeyValue"].ToString(), ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text, (Convert.ToInt32(ViewState["Slno"])), txtAcqSwitchingFee.Text, txtIssuerSwitchingFee.Text, txtAcqSwitchingFeeTax.Text, txtIssuerSwitchingFeeTax.Text);
                    lblDomesticFeeVal.Text = "International Fee Details Updated Successfully";
                    lblDomesticFeeVal.ForeColor = System.Drawing.Color.Green;
                    Initial();
                    btnUpdate.Enabled = false;
                    btnUpdate.Visible = false;
                    btnEdit.Visible = true;
                    btnEdit.Enabled = true;
                }
            }
            catch (Exception Ex)
            {
                objFee.Write("Exception in International Fee btnUpdate_Click" + Ex.ToString());
            }

        }
        public void checkerinitail()
        {
            btnSave.Visible = false;
            btnUpdate.Visible = false;
            btnEdit.Visible = false;
            BtnDelete.Visible = false;
            btnCancel.Visible = false;
        }
        private void Initial()
        {
            grvFeeConfig.DataSource = null;
            grvFeeConfig.DataBind();
            DataTable dt = objFee.GetFeeDetail(Fee_Config_Type, ddlTxnType.SelectedValue, FEE_TYPE, libEntity.SelectedValue.ToString(), ddlFinName.SelectedValue);
            grvFeeConfig.DataSource = dt;
            if (dt.Rows.Count > 0)
                grvFeeConfig.DataBind();
            libEntity.SelectedValue = "0";
            CancelStructure();
            ddlFinName.Enabled = false;
            libEntity.Enabled = false;
            txtDate.Enabled = false;
            ddlTxnType.Enabled = false;
            IssTax.Enabled = false;
            txtAcquirer.Enabled = false;
            txtIssuer.Enabled = false;
            ddlACQCUR.Enabled = false;
            ddlISSCUR.Enabled = false;
            ACQTax.Enabled = false;
            txtAcqSwitchingFee.Enabled = false;
            txtIssuerSwitchingFee.Enabled = false;
            txtAcqSwitchingFeeTax.Enabled = false;
            txtIssuerSwitchingFeeTax.Enabled = false;
            txtAcquirer.Text = string.Empty;
            txtIssuer.Text = string.Empty;
            ACQTax.Text = string.Empty;
            txtAcqSwitchingFee.Text = string.Empty;
            txtIssuerSwitchingFee.Text = string.Empty;
            txtAcqSwitchingFeeTax.Text = string.Empty;
            txtIssuerSwitchingFeeTax.Text = string.Empty;
            txtDate.Text = "";
            libEntity.Enabled = false;
            IssTax.Text = "";
            txtAcquirer.Text = "";
            txtIssuer.Text = "";
        }
        //protected void btnDeAuthorize_Click(object sender, EventArgs e)
        //{



        //}
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                objFee.FEE_CONFIG_TYPE = "F";
                Fee_Config_Type = objFee.FEE_CONFIG_TYPE;
                string Device = string.Empty;
                if (Session["MODE"].ToString() == "C")
                {
                    btnSave.Visible = true;
                    btnSave.Text = "Authorize";
                }
                if (objFee.IsFeeExist(Fee_Config_Type, ddlFinName.SelectedValue.ToString(), libEntity.SelectedValue.ToString().ToString(), ddlTxnType.SelectedValue, txtAcquirer.Text, txtIssuer.Text, txtDate.Text, FEE_TYPE, IssTax.Text, ACQTax.Text, txtAcqSwitchingFee.Text, txtIssuerSwitchingFee.Text, txtAcqSwitchingFeeTax.Text, txtIssuerSwitchingFeeTax.Text))
                {
                    if (Session["MODE"].ToString() == "M")
                    {
                        ApproveRejectStatus = "P";
                        objFee.ManipulateFee(Fee_Config_Type, ddlFinName.SelectedValue.ToString(), libEntity.SelectedValue.ToString(), ddlTxnType.SelectedValue, Device, txtAcquirer.Text, txtIssuer.Text, ddlISSCUR.SelectedValue.ToString(), ddlACQCUR.SelectedValue.ToString(), "GENERAL", txtDate.Text, FEE_TYPE, IssTax.Text, ACQTax.Text, string.Empty, ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text, txtAcqSwitchingFee.Text, txtIssuerSwitchingFee.Text, txtAcqSwitchingFeeTax.Text, txtIssuerSwitchingFeeTax.Text);
                        lblDomesticFeeVal.Text = "International Fee Details Saved Successfully And Waiting or Authorization";
                        lblDomesticFeeVal.ForeColor = System.Drawing.Color.Green;
                        Initial();


                    }
                    else if (Session["MODE"].ToString() == "C")
                    {
                        if (ViewState["DeleteFlag"].ToString() != "P")
                        {
                            showupdate();
                        }
                        else
                        {
                            ViewState["SaveFlag"] = "2";
                        }
                        ApproveRejectStatus = "A";
                        string aaaa = ViewState["SaveFlag"].ToString();
                        string bbbbb = ViewState["DeleteFlag"].ToString();
                        if (ViewState["SaveFlag"].ToString() == "INSERT")
                        {
                            objFee.ManipulateFee(Fee_Config_Type, ddlFinName.SelectedValue.ToString(), libEntity.SelectedValue.ToString(), ddlTxnType.SelectedValue, Device, txtAcquirer.Text, txtIssuer.Text, ddlISSCUR.SelectedValue.ToString(), ddlACQCUR.SelectedValue.ToString(), "GENERAL", txtDate.Text, FEE_TYPE, IssTax.Text, ACQTax.Text, string.Empty, ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text, txtAcqSwitchingFee.Text, txtIssuerSwitchingFee.Text, txtAcqSwitchingFeeTax.Text, txtIssuerSwitchingFeeTax.Text);
                            lblDomesticFeeVal.Text = "International Fee Details Successfully Authorized";
                            lblDomesticFeeVal.ForeColor = System.Drawing.Color.Green;
                            Initial();
                            checkerinitail();
                        }
                        else if (ViewState["SaveFlag"].ToString() == "Update")
                        {
                            ApproveRejectStatus = "A";
                            objFee.updateFee(Fee_Config_Type, ddlFinName.SelectedValue.ToString(), libEntity.SelectedValue.ToString(), ddlTxnType.SelectedValue, Device1, ddlACQCUR.SelectedValue.ToString(), ddlISSCUR.SelectedValue.ToString(), txtAcquirer.Text, txtIssuer.Text, "GENERAL", txtDate.Text, FEE_TYPE, ACQTax.Text, IssTax.Text, ViewState["KeyValue"].ToString(), ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text, Convert.ToInt32(ViewState["Slno"]), txtAcqSwitchingFee.Text, txtIssuerSwitchingFee.Text, txtAcqSwitchingFeeTax.Text, txtIssuerSwitchingFeeTax.Text);
                            lblDomesticFeeVal.Text = "International Fee Details Successfully Authorized";
                            lblDomesticFeeVal.ForeColor = System.Drawing.Color.Green;
                            Initial();
                            checkerinitail();
                        }
                        else if (ViewState["DeleteFlag"].ToString() == "P")
                        {
                            ApproveRejectStatus = "A";
                            objFee.DeleteFee(Fee_Config_Type, ddlFinName.SelectedValue.ToString(), libEntity.SelectedValue.ToString(), ddlTxnType.SelectedValue, Device1, ddlACQCUR.SelectedValue.ToString(), ddlISSCUR.SelectedValue.ToString(), txtAcquirer.Text, txtIssuer.Text, "GENERAL", txtDate.Text, FEE_TYPE, ACQTax.Text, IssTax.Text, ViewState["KeyValue"].ToString(), ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text, Convert.ToInt32(ViewState["Slno"]), txtAcqSwitchingFee.Text, txtIssuerSwitchingFee.Text, txtAcqSwitchingFeeTax.Text, txtIssuerSwitchingFeeTax.Text);
                            lblDomesticFeeVal.Text = "International Fee Details Successfully Authorized";
                            lblDomesticFeeVal.ForeColor = System.Drawing.Color.Green;
                            Initial();
                            checkerinitail();
                        }

                    }
                    else
                    {
                        if (Session["MODE"].ToString() == "D")
                        {
                            ApproveRejectStatus = "D";
                            objFee.ManipulateFee(Fee_Config_Type, ddlFinName.SelectedValue.ToString(), libEntity.SelectedValue.ToString(), ddlTxnType.SelectedValue, Device, txtAcquirer.Text, txtIssuer.Text, ddlISSCUR.SelectedValue.ToString(), ddlACQCUR.SelectedValue.ToString(), "GENERAL", txtDate.Text, FEE_TYPE, IssTax.Text, ACQTax.Text, string.Empty, ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text, txtAcqSwitchingFee.Text, txtIssuerSwitchingFee.Text, txtAcqSwitchingFeeTax.Text, txtIssuerSwitchingFeeTax.Text);
                            lblDomesticFeeVal.Text = "International Fee Details Saved Successfully";
                            lblDomesticFeeVal.ForeColor = System.Drawing.Color.Green;
                            Initial();
                            libEntity.Enabled = true;
                            btnEdit.Visible = true;
                            btnEdit.Enabled = true;
                            btnSave.Visible = false;
                            btnSave.Enabled = false;
                        }
                    }
                }
                else
                {
                    lblDomesticFeeVal.Text = "Details Already Exist";
                    lblDomesticFeeVal.ForeColor = System.Drawing.Color.Red;
                }

            }
            catch (Exception Ex)
            {
                objFee.Write("Exception in International Fee btnSave_Click" + Ex.ToString());
            }
        }
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            btnUpdate.Visible = false;
            btnUpdate.Enabled = false;
            btnSave.Visible = true;
            btnSave.Enabled = true;
            btnCancel.Visible = true;
            btnCancel.Enabled = true;
            btnEdit.Visible = false;
            txtAcquirer.Enabled = true;
            txtIssuer.Enabled = true;
            txtDate.Enabled = true;
            IssTax.Enabled = true;
            ddlTxnType.Enabled = true;
            ddlISSCUR.Enabled = true;
            ddlACQCUR.Enabled = true;
            ddlFinName.Enabled = true;
            libEntity.Enabled = true;
            ACQTax.Enabled = true;
            txtAcqSwitchingFee.Enabled = true;
            txtIssuerSwitchingFee.Enabled = true;
            txtAcqSwitchingFeeTax.Enabled = true;
            txtIssuerSwitchingFeeTax.Enabled = true;

            lblReason.Visible = false;
            ddlReason.Visible = false;
            lblRemarks.Visible = false;
            txtRemarks.Visible = false;
            ViewState["Save_FlagFin"] = 1;
            lblDomesticFeeVal.Text = "";
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            if (Session["MODE"].ToString() == "C")
            {
                btnCancel.Visible = true;
                btnCancel.Text = "De-Authorize";
                ApproveRejectStatus = "R";

                if (ddlReason.SelectedValue == "0" && txtRemarks.Text == "")
                {
                    ddlReason.Visible = true;
                    lblReason.Visible = true;
                    lblRemarks.Visible = true;
                    txtRemarks.Visible = true;
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Reason & Remarks');", true);
                    btnSave.Visible = false;
                    return;
                }
                else
                {
                    objFee.FEE_CONFIG_TYPE = "F";
                    Fee_Config_Type = objFee.FEE_CONFIG_TYPE;
                    string Device = string.Empty;
                    if (ViewState["DeleteFlag"].ToString() != "P")
                    {
                        showupdate();
                    }
                    else
                    {
                        ViewState["SaveFlag"] = "2";
                    }
                    ApproveRejectStatus = "R";
                    string aaaa = ViewState["SaveFlag"].ToString();
                    string bbbbb = ViewState["DeleteFlag"].ToString();
                    if (ViewState["SaveFlag"].ToString() == "INSERT")
                    {

                    }
                    else if (ViewState["SaveFlag"].ToString() == "Update")
                    {
                        ApproveRejectStatus = "R";
                        objFee.updateFee(Fee_Config_Type, ddlFinName.SelectedValue.ToString(), libEntity.SelectedValue.ToString(), ddlTxnType.SelectedValue, Device1, ddlACQCUR.SelectedValue.ToString(), ddlISSCUR.SelectedValue.ToString(), txtAcquirer.Text, txtIssuer.Text, "GENERAL", txtDate.Text, FEE_TYPE, ACQTax.Text, IssTax.Text, ViewState["KeyValue"].ToString(), ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text, Convert.ToInt32(ViewState["Slno"]), txtAcqSwitchingFee.Text, txtIssuerSwitchingFee.Text, txtAcqSwitchingFeeTax.Text, txtIssuerSwitchingFeeTax.Text);
                        lblDomesticFeeVal.Text = "International Fee Details Successfully Rejected";
                        lblDomesticFeeVal.ForeColor = System.Drawing.Color.Green;
                        Initial();
                        checkerinitail();
                    }
                    else if (ViewState["DeleteFlag"].ToString() == "P")
                    {
                        ApproveRejectStatus = "R";
                        objFee.DeleteFee(Fee_Config_Type, ddlFinName.SelectedValue.ToString(), libEntity.SelectedValue.ToString(), ddlTxnType.SelectedValue, Device1, ddlACQCUR.SelectedValue.ToString(), ddlISSCUR.SelectedValue.ToString(), txtAcquirer.Text, txtIssuer.Text, "GENERAL", txtDate.Text, FEE_TYPE, ACQTax.Text, IssTax.Text, ViewState["KeyValue"].ToString(), ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text, Convert.ToInt32(ViewState["Slno"]), txtAcqSwitchingFee.Text, txtIssuerSwitchingFee.Text, txtAcqSwitchingFeeTax.Text, txtIssuerSwitchingFeeTax.Text);
                        lblDomesticFeeVal.Text = "International Fee Details Successfully Rejected";
                        lblDomesticFeeVal.ForeColor = System.Drawing.Color.Green;
                        Initial();
                        checkerinitail();
                    }
                    GridBind();
                }
                btnEdit.Visible = false;
            }
            else
            {
                ddlReason.SelectedIndex = -1;
                libEntity.SelectedIndex = -1;
                txtRemarks.Text = string.Empty;
                libEntity.SelectedValue = "0";
                CancelStructure();
                btnEdit.Visible = false;
                btnSave.Visible = true;
                ddlFinName.ClearSelection();

                txtDate.Enabled = true;
                txtAcquirer.Enabled = true;
                txtIssuer.Enabled = true;
                IssTax.Enabled = true;
                ddlISSCUR.Enabled = true;
                ddlACQCUR.Enabled = true;
                ACQTax.Enabled = false;
                txtAcqSwitchingFee.Enabled = false;
                txtIssuerSwitchingFee.Enabled = false;
                txtAcqSwitchingFeeTax.Enabled = false;
                txtIssuerSwitchingFeeTax.Enabled = false;

                ddlFinName.Enabled = false;
                libEntity.Enabled = false;
                txtDate.Enabled = false;
                IssTax.Enabled = false;
                txtAcquirer.Enabled = false;
                txtIssuer.Enabled = false;
                ddlACQCUR.Enabled = false;
                ddlISSCUR.Enabled = false;
                btnSave.Visible = false;
                btnEdit.Enabled = true;
                btnEdit.Visible = true;
                btnUpdate.Visible = false;
                btnUpdate.Enabled = false;
                lblDomesticFeeVal.Text = "";
                clearfee();
            }
        }
        private void CancelStructure()
        {
            txtAcquirer.Text = string.Empty;
            txtIssuer.Text = string.Empty;
            grvFeeConfig.SelectedIndex = -1;
            txtDate.Text = string.Empty;
            IssTax.Text = string.Empty;
            ddlACQCUR.ClearSelection();
            ddlISSCUR.ClearSelection();
            ddlTxnType.ClearSelection();
            ddlFinName.ClearSelection();
            libEntity.Items.Clear();
        }
        protected void libEntity_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetFeeInfo("WDL", libEntity.SelectedValue.ToString());
            objAct.BindFeeTxnType(ddlTxnType, Session["FinId"].ToString(), PageName);
            lblDomesticFeeVal.Text = "";
            clearfee();

        }
        private void clearfee()
        {
            txtAcqSwitchingFee.Text = "0";
            txtAcqSwitchingFeeTax.Text = "0";
            txtAcquirer.Text = "0";
            txtDate.Text = "";
            txtIssuer.Text = "0";
            txtIssuerSwitchingFee.Text = "0";
            txtIssuerSwitchingFeeTax.Text = "0";
            ddlACQCUR.SelectedIndex = -1;
            ddlISSCUR.SelectedIndex = -1;
        }
        private void ShowMsg(string Msg)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
        }
        private void GridBind()
        {
            objFee.FEE_CONFIG_TYPE = "D";
            string Fee_Config_Type = objFee.FEE_CONFIG_TYPE;
            DataTable dt = objFee.GetFeeDetail(Fee_Config_Type, ddlTxnType.SelectedValue, FEE_TYPE, libEntity.SelectedValue.ToString(), ddlFinName.SelectedValue);
            grvFeeConfig.DataSource = dt;
            if (dt.Rows.Count > 0)
                grvFeeConfig.DataBind();
        }
        protected void ddlFinName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlFinName.SelectedItem.ToString() == "--Select--")
            {
                libEntity.Items.Clear();
                libEntity.Enabled = false;
            }
            ViewState["Fin_ID"] = ddlFinName.SelectedValue.ToString();
            if (ddlFinName.SelectedValue != "0")
                objAct.BindEntity(libEntity, ddlFinName.SelectedValue, PageName);
            libEntity.SelectedValue = "0";
            objAct.BindCurrencyCode(ddlACQCUR, ddlFinName.SelectedValue, PageName);
            objAct.BindCurrencyCode(ddlISSCUR, ddlFinName.SelectedValue, PageName);
            lblDomesticFeeVal.Text = "";
            clearfee();
        }
        protected void BtnDelete_Click(object sender, EventArgs e)
        {
            objFee.FEE_CONFIG_TYPE = "F";
            Fee_Config_Type = objFee.FEE_CONFIG_TYPE;
            string Device = string.Empty;
            if (objFee.IsFeeExist(Fee_Config_Type, ddlFinName.SelectedValue.ToString(), libEntity.SelectedValue.ToString(), ddlTxnType.SelectedValue, txtAcquirer.Text, txtIssuer.Text, txtDate.Text, FEE_TYPE, IssTax.Text, ACQTax.Text, txtAcqSwitchingFee.Text, txtIssuerSwitchingFee.Text, txtAcqSwitchingFeeTax.Text, txtIssuerSwitchingFeeTax.Text))
            {
                lblDomesticFeeVal.Text = "Details Not Exist";
                lblDomesticFeeVal.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                if (Session["MODE"].ToString() == "M")
                {
                    ApproveRejectStatus = "P";
                    objFee.DeleteFee(Fee_Config_Type, ddlFinName.SelectedValue.ToString(), libEntity.SelectedValue.ToString(), ddlTxnType.SelectedValue, Device1, ddlACQCUR.SelectedValue.ToString(), ddlISSCUR.SelectedValue.ToString(), txtAcquirer.Text, txtIssuer.Text, "GENERAL", txtDate.Text, FEE_TYPE, ACQTax.Text, IssTax.Text, ViewState["KeyValue"].ToString(), ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text, Convert.ToInt32(ViewState["Slno"]), txtAcqSwitchingFee.Text, txtIssuerSwitchingFee.Text, txtAcqSwitchingFeeTax.Text, txtIssuerSwitchingFeeTax.Text);
                    lblDomesticFeeVal.Text = "International Fee Details Deleted Successfully And Waiting or Authorization";
                    lblDomesticFeeVal.ForeColor = System.Drawing.Color.Green;
                    Initial();
                }
                //else if (Session["MODE"].ToString() == "C")
                //{
                //    ApproveRejectStatus = "A";
                //    objFee.DeleteFee(Fee_Config_Type, ddlFinName.SelectedValue.ToString(), libEntity.SelectedValue.ToString(), ddlTxnType.SelectedValue, Device1, ddlACQCUR.SelectedValue.ToString(), ddlISSCUR.SelectedValue.ToString(), txtAcquirer.Text, txtIssuer.Text, "GENERAL", txtDate.Text, FEE_TYPE, ACQTax.Text, IssTax.Text, ViewState["KeyValue"].ToString(), ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text, Convert.ToInt32(ViewState["Slno"]), txtAcqSwitchingFee.Text, txtIssuerSwitchingFee.Text, txtAcqSwitchingFeeTax.Text, txtIssuerSwitchingFeeTax.Text);
                //    lblDomesticFeeVal.Text = "Domestic Fee Details Successfully Authorized";
                //    lblDomesticFeeVal.ForeColor = System.Drawing.Color.Green;
                //    Initial();
                //    checkerinitail();
                //}
                else
                {
                    ApproveRejectStatus = "D";
                    objFee.DeleteFee(Fee_Config_Type, ddlFinName.SelectedValue.ToString(), libEntity.SelectedValue.ToString(), ddlTxnType.SelectedValue, Device1, ddlACQCUR.SelectedValue.ToString(), ddlISSCUR.SelectedValue.ToString(), txtAcquirer.Text, txtIssuer.Text, "GENERAL", txtDate.Text, FEE_TYPE, ACQTax.Text, IssTax.Text, ViewState["KeyValue"].ToString(), ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text, Convert.ToInt32(ViewState["Slno"]), txtAcqSwitchingFee.Text, txtIssuerSwitchingFee.Text, txtAcqSwitchingFeeTax.Text, txtIssuerSwitchingFeeTax.Text);
                    lblDomesticFeeVal.Text = "International Fee Details Removed Successfully";
                    lblDomesticFeeVal.ForeColor = System.Drawing.Color.Green;
                    Initial();
                    btnUpdate.Visible = false;
                    btnUpdate.Enabled = false;
                    btnEdit.Visible = true;
                    btnEdit.Enabled = true;
                }

            }
        }
        public void showupdate()
        {
            if (!objFee.checkfee(Fee_Config_Type, ddlTxnType.SelectedValue, FEE_TYPE, libEntity.SelectedValue.ToString()))
            {
                ViewState["SaveFlag"] = "Update";
            }
            else
            {
                ViewState["SaveFlag"] = "INSERT";
            }
        }

    }
}