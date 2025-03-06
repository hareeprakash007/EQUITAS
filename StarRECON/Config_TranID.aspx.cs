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
    public partial class Config_TranID : System.Web.UI.Page
    {
        private string Screen_name = "TranID Configuration";
        BL_Config_TranID ObjTranID = new BL_Config_TranID();
        string Msg = string.Empty;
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
                    ObjTranID.Write("Transaction ID Configuration Screen", Session["LogFileName"].ToString());
                    ObjTranID.AuditTrail(Session["FinID"].ToString(), Session["UserID"].ToString(), Session["UserGroup"].ToString(), "Transaction ID Configuration", "Transaction ID Configuration Screen");
                    ObjTranID.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());
                    ObjTranID.BindFinancialWithPFinId(ddlFinNames, Session["FinID"].ToString(), Session["PFinId"].ToString(), Screen_name, true);
                    ddlFinNames.SelectedValue = "0";
                    ObjTranID.BindReasonCode(ddlReason, Session["FinId"].ToString(), Screen_name);
                    if (HttpContext.Current.Session["PFinId"].ToString() == "")
                        ddlFinNames.Enabled = true;
                    else
                    {
                        ddlFinNames.Enabled = false;
                        ObjTranID.BindEntity(ddlEntityName, ddlFinNames.SelectedValue, Screen_name);

                    }
                }

                if (Session["MODE"].ToString() == "M")
                {

                    ddlEntityName.Enabled = false;

                    ddlReason.Visible = false;
                    lblReason.Visible = false;
                    txtRemarks.Visible = false;
                    lblRemarks.Visible = false;
                    btnDelete.Visible = false;
                    btnEdit.Visible = false;
                    btnNew.Visible = true;
                    btnCancel.Visible = true;
                    btnSave.Visible = false;
                    btnDelete.Visible = false;
                    ddlFinNames.Enabled = true;
                    grvTranID.Visible = false;
                    cblTableFields.Enabled = false;

                }
                //if (Session["MODE"].ToString() == "D")
                //{
                //    //divTranIDGrid.Style.Add("Display", "None");
                //}
                //if (Session["MODE"].ToString() == "M")
                //{
                //    ObjTranID.BindTranIdGrid(grvTranID, ddlFinNames.SelectedValue, ddlEntityName.SelectedValue, Screen_name);
                //}
                if (Session["MODE"].ToString() == "C")
                {
                    //ddlEntityName.Enabled = true;

                    btnSave.Text = "Authorize";
                    btnDelete.Visible = true;
                    btnDelete.Enabled = true;
                    btnDelete.Text = "De-Authorize";
                    cblTableFields.Enabled = false;
                    ddlFinNames.Enabled = true;
                    btnNew.Visible = false;
                    btnSave.Visible = true;
                    btnEdit.Visible = false;
                    btnDelete.Visible = true;
                    btnCancel.Visible = false;

                    ObjTranID.BindTranIdGrid(grvTranID, ddlFinNames.SelectedValue, ddlEntityName.SelectedValue, Screen_name);
                }
                if (Session["MODE"].ToString() == "D")
                {
                    //ddlEntityName.Enabled = true;

                    grvTranID.Visible = false;
                    cblTableFields.Enabled = false;
                    ddlFinNames.Enabled = true;
                    btnNew.Visible = true;
                    btnSave.Visible = false;
                    btnCancel.Visible = false;
                    ddlEntityName.Enabled = false;

                    ddlReason.Visible = false;
                    lblReason.Visible = false;
                    txtRemarks.Visible = false;
                    lblRemarks.Visible = false;
                    btnDelete.Visible = false;
                    btnEdit.Visible = false;
                    btnCancel.Visible = true;
                    ObjTranID.BindTranIdGrid(grvTranID, ddlFinNames.SelectedValue, ddlEntityName.SelectedValue, Screen_name);
                }
                //ViewState["TransID"] = "";
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    ObjTranID.Write("TransIDConfig:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        protected void btnNew_Click(object sender, EventArgs e)
        {
            //clearAll();

            if (Session["MODE"].ToString() == "D")
            {
                btnSave.Visible = true;
                btnDelete.Visible = true;
                btnCancel.Visible = true;
                btnEdit.Visible = true;
            }
            unlockTextBoxes();

            grvTranID.Enabled = false;
            btnNew.Visible = false;
            btnEdit.Visible = false;
            btnSave.Visible = true;
            btnSave.Enabled = true;
            btnDelete.Visible = false;
            btnCancel.Visible = true;
            cblTableFields.Enabled = true;
            cblTableFields.Visible = true;

            ViewState["Save_Flag"] = "Insert";
        }
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            ViewState["Save_Flag"] = "Update";
            unlockTextBoxes();
            //grvBin.SelectedIndex = -1;
            grvTranID.Enabled = false;
            btnNew.Visible = false;
            btnDelete.Visible = false;
            btnEdit.Visible = false;
            btnSave.Visible = true;
            btnCancel.Visible = true;
            cblTableFields.Enabled = true;
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            int Save_Flag = 0;
            string Tbl_fld_Value = "", TranID = "";

            try
            {
                for (int cblTableFieldsCount = 0; cblTableFieldsCount < cblTableFields.Items.Count; cblTableFieldsCount++)
                {

                    if (cblTableFields.Items[cblTableFieldsCount].Selected)
                    {
                        Tbl_fld_Value = Tbl_fld_Value + "||" + cblTableFields.Items[cblTableFieldsCount].Text;
                    }
                }
                Tbl_fld_Value = Tbl_fld_Value.Substring(2, Tbl_fld_Value.Length - 2);
                TranID = ObjTranID.CheckTranid(ddlFinNames.SelectedValue, ddlEntityName.SelectedValue);

                if (Session["MODE"].ToString() == "M")
                {
                    if ((ViewState["TranID"].ToString() == "" || ViewState["TranID"].ToString() == "0") && (TranID == "0" || TranID == null))
                    {
                        Msg = ObjTranID.ManipulateTranIDConfiguration(ddlFinNames.SelectedValue, ddlEntityName.SelectedValue, Tbl_fld_Value, "Insert", "", "P", string.Empty, string.Empty);
                        lblTranIdVal.Text = "Tranaction ID Detail saved Successfully & waiting for Authorization...!";

                    }
                    else if ((ViewState["TranID"].ToString() != "") && (TranID != "0" || TranID != null))
                    {
                        Msg = ObjTranID.ManipulateTranIDConfiguration(ddlFinNames.SelectedValue, ddlEntityName.SelectedValue, Tbl_fld_Value, "Update", ViewState["KeyValue"].ToString(), "P", string.Empty, string.Empty);
                        lblTranIdVal.Visible = true;
                        lblTranIdVal.Text = "TRAN-ID DETAILS HAS BEEN UPDATED SUCCESSFULLY AND WAITING FOR AUTHORIZATION ...!";
                    }
                    else if ((ViewState["TranID"].ToString() == "") && (TranID != null || TranID != "0"))
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Tran Id Already Exists...');", true);

                        return;
                    }
                }

                if (Session["MODE"].ToString() == "C")
                {
                    if (ViewState["DelFlag"].ToString() == "P")
                    {
                        Msg = ObjTranID.ManipulateTranIDConfiguration(ddlFinNames.SelectedValue, ddlEntityName.SelectedValue, Tbl_fld_Value, "Delete", ViewState["KeyValue"].ToString(), "A", string.Empty, string.Empty);
                        lblTranIdVal.Text = " TRAN-ID DETAILS AUTHORIZED SUCCESSFULLY...!";
                    }
                    else
                    {
                        Msg = ObjTranID.ManipulateTranIDConfiguration(ddlFinNames.SelectedValue, ddlEntityName.SelectedValue, Tbl_fld_Value, "Update", ViewState["KeyValue"].ToString(), "A", string.Empty, string.Empty);
                        lblTranIdVal.Text = " TRAN-ID DETAILS AUTHORIZED SUCCESSFULLY...!";
                    }

                }
                if (Session["MODE"].ToString() == "D")
                {

                    if (TranID == "0" || TranID == null)
                    {
                        Msg = ObjTranID.ManipulateTranIDConfiguration(ddlFinNames.SelectedValue, ddlEntityName.SelectedValue, Tbl_fld_Value, "Insert", "", "A", string.Empty, string.Empty);
                        lblTranIdVal.Text = "TRAN-ID DETAILS SAVED SUCCESSFULLY...!";
                    }

                    else if ((ViewState["TranID"].ToString() == "") && (TranID != null || TranID != ""))
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Tran Id Already Exists...');", true);
                        lblTranIdVal.Text = "TRAN ID ALREADY EXISTS...!";
                        clearAll();
                        return;
                    }

                    else if ((TranID != "0" || TranID != null))
                    {

                        Msg = ObjTranID.ManipulateTranIDConfiguration(ddlFinNames.SelectedValue, ddlEntityName.SelectedValue, Tbl_fld_Value, "Update", ViewState["KeyValue"].ToString(), "A", "", "");
                        lblTranIdVal.Text = "TRAN-ID DETAILS SAVED SUCCESSFULLY...!";
                        lblTranIdVal.Visible = true;
                        clearAll();
                    }
                }

                ObjTranID.BindTranIdGrid(grvTranID, ddlFinNames.SelectedValue, ddlEntityName.SelectedValue, Screen_name);
                spanTablename.InnerText = "";
                if (Session["MODE"].ToString() == "C")
                {
                    cblTableFields.ClearSelection();
                }
                grvTranID.Enabled = true;
                ddlReason.Visible = false;
                lblReason.Visible = false;
                txtRemarks.Visible = false;
                lblRemarks.Visible = false;
                ddlEntityName.SelectedIndex = 0;
                ddlFinNames.SelectedIndex = 0;
                ddlFinNames.Enabled = true;
                ddlEntityName.Enabled = false;
                cblTableFields.Items.Clear();
            }



            catch (Exception ex)
            {
                if (Save_Flag == 1)
                {
                    ObjTranID.Write("Error Catched: On Inserting the Transaction ID,'" + ex.Message.ToString() + "'", Session["LogFileName"].ToString());
                    ObjTranID.AuditTrail(Session["FinID"].ToString(), Session["UserNmae"].ToString(), Session["UserGroup"].ToString(), "Transaction ID Configuration", ex.Message.ToString());
                }
                if (Save_Flag == 2)
                {
                    ObjTranID.Write("Error Catched: On Updating the Transaction ID,'" + ex.Message.ToString() + "'", Session["LogFileName"].ToString());
                    ObjTranID.AuditTrail(Session["FinID"].ToString(), Session["UserName"].ToString(), Session["UserGroup"].ToString(), "Transaction ID Configuration", ex.Message.ToString());
                }

            }
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            clearAll();
            ddlReason.Visible = false;
            lblTranIdVal.Text = "";
            lblReason.Visible = false;
            txtRemarks.Visible = false;
            lblRemarks.Visible = false;
            ddlEntityName.Enabled = false;
            ddlFinNames.Enabled = true;
            grvTranID.Visible = false;
            //btnSave.Visible = false;
            // btnNew.Visible = true;
            cblTableFields.Enabled = false;
            if (Session["MODE"].ToString() == "M")
            {
                grvTranID.DataSource = null;
                grvTranID.DataBind();
                btnNew.Visible = true;
                btnSave.Visible = false;
                btnEdit.Visible = false;
                btnDelete.Visible = false;
            }
            if (Session["MODE"].ToString() == "C")
            {
                btnSave.Text = "Authorize";
                btnCancel.Text = "De-Authorize";
                btnSave.Visible = true;
                btnCancel.Visible = true;
                cblTableFields.Enabled = false;
                grvTranID.Visible = true;
                ddlReason.Visible = true;
                lblReason.Visible = true;
                txtRemarks.Visible = true;
                lblRemarks.Visible = true;
                ddlEntityName.Enabled = true;

                string Tbl_fld_Value = "";
                if (ddlReason.SelectedValue == "0" || txtRemarks.Text == "")
                {
                    Msg = "Please Select Reason for De-Authorize and Enter Remarks...!";
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + Msg + "');", true);
                    return;
                }
                for (int cblTableFieldsCount = 0; cblTableFieldsCount < cblTableFields.Items.Count; cblTableFieldsCount++)
                {

                    if (cblTableFields.Items[cblTableFieldsCount].Selected)
                    {
                        Tbl_fld_Value = Tbl_fld_Value + "||" + cblTableFields.Items[cblTableFieldsCount].Text;
                    }
                }
                Tbl_fld_Value = Tbl_fld_Value.Substring(2, Tbl_fld_Value.Length - 2);
                ApproveRejectStatus = "R";
                //Msg = ObjTranID.ManipulateTranIDConfiguration(ddlFinNames.SelectedValue, ddlEntityName.SelectedValue, Tbl_fld_Value, "Update", string.Empty, ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text);
                Msg = ObjTranID.ManipulateTranIDConfiguration(ddlFinNames.SelectedValue, ddlEntityName.SelectedValue, Tbl_fld_Value, "Update", ViewState["KeyValue"].ToString(), "A", ddlReason.SelectedValue, txtRemarks.Text);
                //ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + Msg + "');", true);
                if (ApproveRejectStatus == "R")
                {
                    lblTranIdVal.ForeColor = System.Drawing.Color.Green;
                    lblTranIdVal.Text = "Tran ID Details has been De-Authorized Succuessfully...!";
                    lblTranIdVal.Visible = true;
                }
                ObjTranID.BindTranIdGrid(grvTranID, ddlFinNames.SelectedValue, ddlEntityName.SelectedValue, Screen_name);
                //cblTableFields.Enabled = false;
                //ddlEntityName.Enabled = false;
                //ddlFinNames.Enabled = false;
            }
        }
        private void clearAll()
        {
            ObjTranID.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());
            if (Session["MODE"].ToString() == "C" && (ApproveRejectStatus == "R" || ApproveRejectStatus == "A"))
            {
                grvTranID.Enabled = true;
                grvTranID.SelectedIndex = -1;
                btnSave.Visible = false;
                btnDelete.Visible = false;
                btnEdit.Visible = false;
                btnNew.Visible = false;
                btnCancel.Visible = true;
                ddlFinNames.Enabled = false;
                btnSave.Text = "Authorize";
                btnCancel.Text = "De-Authorize";
                cblTableFields.Enabled = false;
                //ddlFinNames.Enabled = false;
                //ddlEntityName.Enabled = false;
            }
            if (Session["MODE"].ToString() == "M")
            {
                grvTranID.Enabled = true;
                grvTranID.SelectedIndex = -1;


                ddlFinNames.Enabled = false;
                ddlEntityName.Focus();
                spanTablename.InnerText = "";
                cblTableFields.ClearSelection();
                cblTableFields.Items.Clear();
                ddlFinNames.SelectedIndex = -1;
                ddlEntityName.SelectedIndex = -1;
                grvTranID.SelectedIndex = -1;
                ddlReason.Visible = false;
                lblReason.Visible = false;
                txtRemarks.Visible = false;
                lblRemarks.Visible = false;
                //btnNew.Visible = true;
                //btnCancel.Visible = true;
                //btnEdit.Visible = true;
            }
            else if (Session["MODE"].ToString() == "D")
            {
                btnSave.Visible = false;
                btnCancel.Visible = false;
                btnNew.Visible = true;
                btnDelete.Visible = false;
                btnCancel.Visible = true;
                btnEdit.Visible = false;
                ddlEntityName.Focus();
                spanTablename.InnerText = "";
                cblTableFields.ClearSelection();
                cblTableFields.Items.Clear();
                ddlFinNames.SelectedIndex = -1;
                ddlEntityName.SelectedIndex = -1;
                grvTranID.SelectedIndex = -1;
                ddlReason.Visible = false;
                lblReason.Visible = false;
                txtRemarks.Visible = false;
                lblRemarks.Visible = false;
                ddlFinNames.Enabled = false;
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
                btnCancel.Visible = false;


            }
            else
            {
                btnEdit.Visible = false;
                btnDelete.Visible = false;
                btnSave.Visible = false;
            }

        }
        void unlockTextBoxes()
        {
            ddlFinNames.Enabled = true;
            ddlEntityName.Enabled = true;
            cblTableFields.Enabled = true;
            ddlReason.Visible = false;
            lblReason.Visible = false;
            txtRemarks.Visible = false;
            lblRemarks.Visible = false;
        }
        protected void ddlEntityName_SelectedIndexChanged(object sender, EventArgs e)
        {
            // ddlReason.Visible = false;
            // lblReason.Visible = false;
            // txtRemarks.Visible = false;
            // lblRemarks.Visible = false;
            cblTableFields.Visible = true;
            grvTranID.Visible = true;
            grvTranID.Enabled = true;
            btnSave.Enabled = true;
            if (ddlEntityName.SelectedIndex != 0)
            {
                //  ddlReason.Visible = true;
                //  lblReason.Visible = true;
                // txtRemarks.Visible = true;
                // lblRemarks.Visible = true;
                lblTranIdVal.Text = string.Empty;
                cblTableFields.Visible = true;
                grvTranID.Visible = true;
                grvTranID.Enabled = true;

                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    string UploadTbl = string.Empty;
                    string TranID = string.Empty;
                    //OracleDataReader drVal = ObjTranID.Oracle_GetEntityTables(ddlFinNames.SelectedValue, ddlEntityName.SelectedValue, Screen_name);
                    //if (drVal.HasRows)
                    //{
                    //    if (drVal.Read())
                    //    {
                    //        UploadTbl = drVal["ENTITY_UPLOAD_TBLNAME"].ToString();
                    //    }
                    //}
                    //drVal.Dispose();
                    //drVal.Close();
                    UploadTbl = "RECON_UPLOAD";
                    spanTablename.InnerText = "Table Name : " + UploadTbl;
                    ObjTranID.BindTblField(cblTableFields, UploadTbl, Screen_name);
                    ObjTranID.BindTranIdGrid(grvTranID, ddlFinNames.SelectedValue, ddlEntityName.SelectedValue, Screen_name);
                    if (Session["MODE"].ToString() == "C")
                    {
                        btnSave.Text = "Authorize";
                        btnCancel.Text = "De-Authorize";
                        btnSave.Enabled = false;
                        btnCancel.Enabled = false;
                        cblTableFields.Enabled = false;
                    }
                    TranID = ObjTranID.CheckTranid(ddlFinNames.SelectedValue, ddlEntityName.SelectedValue);
                    ViewState["TranID"] = TranID;
                    //if (Session["MODE"].ToString() == "D")
                    //{
                    //    grvTranID.Visible = true;
                    //    // btnSave.Enabled = true;
                    //    //btnSave.Visible = true;
                    //    ObjTranID.BindTblField(cblTableFields, UploadTbl, Screen_name);
                    //    ObjTranID.BindTranIdGrid(grvTranID, ddlFinNames.SelectedValue, ddlEntityName.SelectedValue, Screen_name);
                    //    if (TranID != "")
                    //    {
                    //        string[] tbl_fields_Array;
                    //        tbl_fields_Array = TranID.ToString().Trim().Split(new char[] { '|', '|' }, StringSplitOptions.RemoveEmptyEntries);
                    //        for (int tbl_fields_Array_Cnt = 0; tbl_fields_Array_Cnt < tbl_fields_Array.Length; tbl_fields_Array_Cnt++)
                    //        {
                    //            for (int cblTableFieldsCount = 0; cblTableFieldsCount < cblTableFields.Items.Count; cblTableFieldsCount++)
                    //            {
                    //                if (cblTableFields.Items[cblTableFieldsCount].Text.Trim().ToUpper() == tbl_fields_Array[tbl_fields_Array_Cnt].ToString().Trim().ToUpper())
                    //                {
                    //                    cblTableFields.Items[cblTableFieldsCount].Selected = true;
                    //                    grvTranID.Visible = true;
                    //                }
                    //            }
                    //        }
                    //    }
                    //}
                    //TranID = ObjTranID.CheckTranid(ddlFinNames.SelectedValue, ddlEntityName.SelectedValue);
                    //ViewState["TranID"] = TranID;
                    grvTranID.Visible = true;

                }
                else
                {
                    string UploadTbl = string.Empty;
                    string TranID = string.Empty;
                    //SqlDataReader drVal = ObjTranID.GetEntityTables(Session["FinId"].ToString(), ddlEntityName.SelectedValue, Screen_name);
                    //if (drVal.HasRows)
                    //{
                    //    if (drVal.Read())
                    //    {
                    //        UploadTbl = drVal["ENTITY_UPLOAD_TBLNAME"].ToString();
                    //    }
                    //}
                    //drVal.Dispose();
                    //drVal.Close();
                    UploadTbl="RECON_UPLOAD";
                    spanTablename.InnerText = "Table Name : " + UploadTbl;
                    ObjTranID.BindTblField(cblTableFields, UploadTbl, Screen_name);
                    ObjTranID.BindTranIdGrid(grvTranID, ddlFinNames.SelectedValue, ddlEntityName.SelectedValue, Screen_name);
                    if (Session["MODE"].ToString() == "C")
                    {
                        btnSave.Text = "Authorize";
                        btnCancel.Text = "De-Authorize";
                        btnSave.Enabled = false;
                        btnCancel.Enabled = false;
                        cblTableFields.Enabled = false;
                    }
                    TranID = ObjTranID.CheckTranid(ddlFinNames.SelectedValue, ddlEntityName.SelectedValue);
                    ViewState["TranID"] = TranID;

                    grvTranID.Visible = true;

                }

            }
        }
        protected void ddlFinNames_SelectedIndexChanged(object sender, EventArgs e)
        {
            grvTranID.Visible = false;
            ddlEntityName.Enabled = true;
            if (ddlFinNames.SelectedValue != "")
            {
                ObjTranID.BindEntity(ddlEntityName, ddlFinNames.SelectedValue, Screen_name);
                grvTranID.Visible = false;
            }
            ddlEntityName.Enabled = true;
            //if (Session["MODE"].ToString() != "D")
            // ObjTranID.BindTranIdGrid(grvTranID, ddlFinNames.SelectedValue, ddlEntityName.SelectedValue, Screen_name);
            ddlEntityName.Enabled = true;
            cblTableFields.Visible = false;
            ddlReason.Visible = false;
            lblReason.Visible = false;
            txtRemarks.Visible = false;
            lblRemarks.Visible = false;
            //grvTranID.Visible = true;
        }
        protected void grvTranID_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                //ViewState["FIN"] = grvTranID.Rows[grvTranID.SelectedIndex].Cells[0].Text.Trim();
                ViewState["TransID"] = grvTranID.Rows[grvTranID.SelectedIndex].Cells[5].Text.Trim();
                ViewState["KeyValue"] = grvTranID.Rows[grvTranID.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "");
                ViewState["DelFlag"] = grvTranID.Rows[grvTranID.SelectedIndex].Cells[13].Text.Replace("&nbsp;", "");
                ddlFinNames.ClearSelection();
                ddlFinNames.Items.FindByText(grvTranID.SelectedRow.Cells[2].Text).Selected = true;
                ObjTranID.BindEntity(ddlEntityName, ddlFinNames.SelectedValue, Screen_name);
                ddlEntityName.Items.FindByText(grvTranID.SelectedRow.Cells[4].Text).Selected = true;
                if (ViewState["TranID"].ToString() != "")
                {
                    string[] tbl_fields_Array;
                    //tbl_fields_Array = ViewState["TranID"].ToString().Trim().Split(new char[] { '|', '|' }, StringSplitOptions.RemoveEmptyEntries);
                    string[] delimiterChars = { " || " };
                    tbl_fields_Array = grvTranID.Rows[grvTranID.SelectedIndex].Cells[5].Text.Trim().Split(new string[] { "||", "||" }, StringSplitOptions.RemoveEmptyEntries);
                    for (int tbl_fields_Array_Cnt = 0; tbl_fields_Array_Cnt < tbl_fields_Array.Length; tbl_fields_Array_Cnt++)
                    {
                        for (int cblTableFieldsCount = 0; cblTableFieldsCount < cblTableFields.Items.Count; cblTableFieldsCount++)
                        {
                            if (cblTableFields.Items[cblTableFieldsCount].Text.Trim().ToUpper() == tbl_fields_Array[tbl_fields_Array_Cnt].ToString().Trim().ToUpper())
                            {
                                cblTableFields.Items[cblTableFieldsCount].Selected = true;
                            }
                        }
                    }
                    if (Session["MODE"].ToString() == "M" || Session["MODE"].ToString() == "D")
                    {
                        //ViewState["FIN"] = grvTranID.Rows[grvTranID.SelectedIndex].Cells[0].Text.Trim();
                        ViewState["TransID"] = grvTranID.Rows[grvTranID.SelectedIndex].Cells[5].Text.Trim();
                        ViewState["KeyValue"] = grvTranID.Rows[grvTranID.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "");
                        ddlFinNames.ClearSelection();
                        ddlFinNames.Items.FindByText(grvTranID.SelectedRow.Cells[2].Text).Selected = true;

                        ObjTranID.BindEntity(ddlEntityName, ddlFinNames.SelectedValue, Screen_name);
                        ddlEntityName.Items.FindByText(grvTranID.SelectedRow.Cells[4].Text).Selected = true;
                        if (ViewState["TranID"].ToString() != "")
                        {
                            // string[] tbl_fields_Array;
                            tbl_fields_Array = grvTranID.Rows[grvTranID.SelectedIndex].Cells[5].Text.Trim().Split(new char[] { '|', '|' }, StringSplitOptions.RemoveEmptyEntries);
                            for (int tbl_fields_Array_Cnt = 0; tbl_fields_Array_Cnt < tbl_fields_Array.Length; tbl_fields_Array_Cnt++)
                            {
                                for (int cblTableFieldsCount = 0; cblTableFieldsCount < cblTableFields.Items.Count; cblTableFieldsCount++)
                                {
                                    if (cblTableFields.Items[cblTableFieldsCount].Text.Trim().ToUpper() == tbl_fields_Array[tbl_fields_Array_Cnt].ToString().Trim().ToUpper())
                                    {
                                        cblTableFields.Items[cblTableFieldsCount].Selected = true;
                                    }
                                }
                            }

                            grvTranID.Visible = true;
                            btnEdit.Visible = true;
                            btnDelete.Visible = true;
                            btnSave.Visible = false;
                            btnNew.Visible = false;
                            btnDelete.Enabled = true;
                            lblTranIdVal.Visible = false;
                        }
                    }
                    else if (Session["MODE"].ToString() == "C")
                    {
                        cblTableFields.Enabled = false;
                        btnNew.Visible = false;
                        btnEdit.Visible = false;
                        btnSave.Visible = true;
                        btnSave.Enabled = true;
                        btnCancel.Enabled = false;
                        btnSave.Text = "Authorize";
                        btnSave.Enabled = true;
                        btnDelete.Visible = true;
                        btnDelete.Text = "De-Authorize";
                        // btnDelete.Visible = false;
                        ddlReason.Visible = true;
                        lblReason.Visible = true;
                        txtRemarks.Visible = true;
                        lblRemarks.Visible = true;
                    }
                }

                else
                {
                    ViewState["FIN"] = grvTranID.Rows[grvTranID.SelectedIndex].Cells[0].Text.Trim();
                    ViewState["TransID"] = grvTranID.Rows[grvTranID.SelectedIndex].Cells[4].Text.Trim();
                    ddlFinNames.ClearSelection();
                    ddlFinNames.Items.FindByText(grvTranID.SelectedRow.Cells[1].Text).Selected = true;
                    ObjTranID.BindEntity(ddlEntityName, ddlFinNames.SelectedValue, Screen_name);
                    ddlEntityName.Items.FindByText(grvTranID.SelectedRow.Cells[3].Text).Selected = true;
                    btnNew.Visible = false;
                    btnEdit.Visible = false;
                    btnDelete.Visible = false;
                    btnDelete.Enabled = true;
                    btnCancel.Visible = true;
                    btnSave.Visible = true;
                    btnSave.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                string err = ex.Message;
            }

        }
        protected void grvTranID_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            //if (Session["MODE"].ToString() == "M" || Session["MODE"].ToString() == "C")
            //{
            //    if (e.Row.RowType == DataControlRowType.Header)
            //    {
            //    }

            //    if (Session["MODE"].ToString() == "M")
            //    {
            //        //e.Row.Cells[6].Style.Add("display", "none");
            //        //e.Row.Cells[7].Style.Add("display", "none");
            //        //e.Row.Cells[9].Style.Add("display", "none");
            //    }
            //    else if (Session["MODE"].ToString() == "C")
            //    {


            //    }
            //    else if (Session["MODE"].ToString() == "D")
            //    {
            //        e.Row.Cells[5].Style.Add("display", "none");
            //        e.Row.Cells[6].Style.Add("display", "none");
            //        e.Row.Cells[7].Style.Add("display", "none");
            //        e.Row.Cells[8].Style.Add("display", "none");
            //        e.Row.Cells[9].Style.Add("display", "none");
            //        e.Row.Cells[10].Style.Add("display", "none");
            //        e.Row.Cells[11].Style.Add("display", "none");
            //        e.Row.Cells[12].Style.Add("display", "none");
            //    }
            //    if (e.Row.RowType == DataControlRowType.DataRow)
            //    {
            //        if (Session["MODE"].ToString() == "M" || Session["MODE"].ToString() == "C")
            //        {
            //            if (e.Row.Cells[10].Text == "0")
            //            {
            //                e.Row.Cells[10].Text = "";
            //            }
            //            else
            //            {
            //                string Reason_code = e.Row.Cells[10].ToString();
            //                BL_Config_ReasonCode ObjReason = new BL_Config_ReasonCode();
            //                string Reason = ObjReason.BindReasonForGridCell(Reason_code);
            //                e.Row.Cells[10].Text = Reason;
            //            }
            //        }
            //    }
            //}
        }
        private void ShowMsg(string Msg)
        {
            lblTranIdVal.Visible = true;
            if (Msg.Contains("^")) { lblTranIdVal.ForeColor = System.Drawing.Color.Red; }
            else { lblTranIdVal.ForeColor = System.Drawing.Color.Green; }
            if (Session["Mode"].ToString() == "M")
            {
                lblTranIdVal.Text = Msg.ToString().Replace("^", "");
            }
            else if (Session["Mode"].ToString() == "C")
            {
                if (ddlReason.SelectedValue == "0")
                { lblTranIdVal.Text = Msg.ToString().Replace("^", ""); }
                else
                { lblTranIdVal.Text = Msg.ToString().Replace("^", ""); }
            }
            else
            { lblTranIdVal.Text = Msg.ToString().Replace("^", ""); }
        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {

            try
            {
                if (Session["Mode"].ToString() == "C")
                {
                    lblReason.Visible = true;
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
                        string Tbl_fld_Value = "", TranID = "";
                        for (int cblTableFieldsCount = 0; cblTableFieldsCount < cblTableFields.Items.Count; cblTableFieldsCount++)
                        {

                            if (cblTableFields.Items[cblTableFieldsCount].Selected)
                            {
                                Tbl_fld_Value = Tbl_fld_Value + "||" + cblTableFields.Items[cblTableFieldsCount].Text;
                            }
                        }
                        Tbl_fld_Value = Tbl_fld_Value.Substring(2, Tbl_fld_Value.Length - 2);

                        TranID = ObjTranID.CheckTranid(ddlFinNames.SelectedValue, ddlEntityName.SelectedValue);


                        if (ViewState["DelFlag"].ToString() == "P")
                        {
                            ShowMsg(ObjTranID.ManipulateTranIDConfiguration(ddlFinNames.SelectedValue, ddlEntityName.SelectedValue, "", "Delete", ViewState["KeyValue"].ToString(), "", ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim()));
                            lblTranIdVal.Text = "TRAN-ID DETAILS REJECTED SUCCESSFULLY...!";
                        }
                        else
                        {
                            Msg = ObjTranID.ManipulateTranIDConfiguration(ddlFinNames.SelectedValue, ddlEntityName.SelectedValue, Tbl_fld_Value, "Update", ViewState["KeyValue"].ToString(), "R", ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim());
                            lblTranIdVal.Text = "TRAN-ID DETAILS REJECTED SUCCESSFULLY...!";
                        }

                        ObjTranID.BindTranIdGrid(grvTranID, ddlFinNames.SelectedValue, ddlEntityName.SelectedValue, Screen_name);
                        clearAll();
                    }
                }

                else if (Session["Mode"].ToString() == "D")
                {
                    ShowMsg(ObjTranID.ManipulateTranIDConfiguration(ddlFinNames.SelectedValue, ddlEntityName.SelectedValue, String.Empty, "Delete", ViewState["KeyValue"].ToString(), "A", String.Empty, String.Empty));
                    ObjTranID.BindTranIdGrid(grvTranID, ddlFinNames.SelectedValue, ddlEntityName.SelectedValue, Screen_name);
                    lblTranIdVal.Text = "TRAN-ID DETAILS DELETED SUCCESSFULLY...!";
                    clearAll();
                }

                else if (Session["Mode"].ToString() == "M")
                {
                    ShowMsg(ObjTranID.ManipulateTranIDConfiguration(ddlFinNames.SelectedValue, ddlEntityName.SelectedValue, String.Empty, "Delete", ViewState["KeyValue"].ToString(), "P", String.Empty, String.Empty));
                    ObjTranID.BindTranIdGrid(grvTranID, ddlFinNames.SelectedValue, ddlEntityName.SelectedValue, Screen_name);
                    lblTranIdVal.Text = "TRAN-ID DETAILS DELETED SUCCESSFULLY & WAITING FOR AUTHORIZATION...!";
                    clearAll();
                }
            }



            catch (Exception ex)
            {
                ObjTranID.Write("Error Catched: On Deleting the Institution,'" + ex.Message.ToString() + "'", Session["LogFileName"].ToString());
                ObjTranID.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Financial Details", ex.Message.ToString());
            }
        }
    }

}
