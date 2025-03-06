using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using Recon_Configuration;
using Recon_Common;
namespace StarRecon
{
    public partial class Config_FileFieldMap : System.Web.UI.Page
    {
        BL_Config_FileFieldMap obj = new BL_Config_FileFieldMap();
        ActivityLog log = new ActivityLog();
        string AproveRejStatus = string.Empty;
        string DeleteStatus = string.Empty;
        public string ScreenName = "File Field Mapping";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            if (!IsPostBack)
            {

                HtmlGenericControl DivContent = (HtmlGenericControl)Master.FindControl("DivMasterContent");
                //HtmlGenericControl FontFooter = (HtmlGenericControl)DivContent.FindControl("fontFooter");
                DivContent.Style.Add("height", "600px");
                //FontFooter.Style.Add("top", "660px");
                //FontFooter.Style.Add("left", "500px");
                obj.BindFinancialValue(ddlFinId);
                if (Session["PFinId"].ToString() != "")
                {
                    ddlFinId.SelectedValue = Session["FinId"].ToString();
                    obj.BindEntity(ddlFinId.SelectedValue, ddlEntityName);
                }
                BindSqlFunction(ddlFooterFuncName);
                BindSqlFunction(ddlFunctionName);
                ddlFunctionName.Items.RemoveAt(0);
                ddlFunctionName.Items.Insert(0, new ListItem("None", "None"));
                Session["FunctionFields"] = null;
                Session["ValidationMsg"] = null;
                log.BindReasonCode(ddlReason, Session["FinId"].ToString(), ScreenName);
                ddlEntityName.Enabled = false;
                ddlFileId.Enabled = false;
                ddlRecordType.Enabled = false;
            }
            if (Session["MODE"].ToString() == "M")
            {
                AproveRejStatus = "P";
                Reasonvisiblefalse();
            }
            else if (Session["MODE"].ToString() == "C")
            {
                AproveRejStatus = "A";
                btnSave.Text = "Authorize";
                btnDelete.Text = "De-Authorize";
                Reasonvisibletrue();
            }
            else
            {
                AproveRejStatus = "D";
                Reasonvisiblefalse();
            }
        }
        protected void btnFilter_Click(object sender, EventArgs e)
        {
            try
            {
                log.Write("File Field Mapping btnFilter_Click Started");
                BindControls();
                log.Write("File Field Mapping btnFilter_Click Ended");
            }
            catch (Exception ex)
            {
                log.Write("Exception : "+ex.Message);
            }
        }
        private void BindControls()
        {
            obj.BindFileFields(ddlFileId.SelectedValue, ddlRecordType.SelectedValue, chkbxFileFields);
            obj.BindTableFields(Session["FinId"].ToString(), ddlEntityName.SelectedValue, rbtnTableFields, lblTableName, ddlFileId.SelectedValue, ddlRecordType.SelectedValue);
            DataSet DS = obj.BindMapFields(Session["FinId"].ToString(), ddlEntityName.SelectedValue, ddlFileId.SelectedValue, ddlRecordType.SelectedValue);
            rbtnMappedFieldsTT.DataSource = rbtnMappedFieldsST.DataSource = rbtnMappedFieldsFT.DataSource = DS.Tables[0];
            rbtnMappedFieldsTT.DataTextField = rbtnMappedFieldsST.DataTextField = rbtnMappedFieldsFT.DataTextField = "MAPFIELD";
            rbtnMappedFieldsTT.DataValueField = rbtnMappedFieldsST.DataValueField = rbtnMappedFieldsFT.DataValueField = "MAPFIELD";
            rbtnMappedFieldsFT.DataBind();
            rbtnMappedFieldsST.DataBind();
            rbtnMappedFieldsTT.DataBind();
            gvFunctionFields.DataSource = DS.Tables[1];
            gvFunctionFields.DataBind();
            
            Session["FunctionFields"] = DS.Tables[1];
            if (rbtnMappedFieldsST.Items.Count > 0)
            {
                rbtnMappedFieldsST.Items[0].Selected = true;
                BindSpecificToAdvancedField();
            }
            //gvValidationMsg.DataSource = DS.Tables[2];
            //gvValidationMsg.DataBind();
            // SUMI
            gvValidationMsg.DataSource = DS.Tables[2];
            gvValidationMsg.DataBind();
            //END
            // Session["ValidationMsg"] = DS.Tables[2];
            //SUMI
            Session["ValidationMsg"] = DS.Tables[2];
            //END
            if (rbtnMappedFieldsTT.Items.Count > 0)
            {
                rbtnMappedFieldsTT.Items[0].Selected = true;
                BindSpecificToValidateField();
            }
        }
        protected void ddlFinId_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlEntityName.Enabled = true;
            obj.BindEntity(ddlFinId.SelectedValue, ddlEntityName);
        }
        protected void ddlFileId_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlRecordType.Enabled = true;
            obj.BindRecordDesc(ddlFileId.SelectedValue, ddlRecordType);
        }
        protected void ddlEntityName_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlFileId.Enabled = true;
            obj.BindFileId(ddlEntityName.SelectedValue, Session["FinId"].ToString(), ddlFileId);
        }
        protected void rbtnMappedFieldsST_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                BindSpecificToAdvancedField();
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }
        protected void rbtnMappedFieldsTT_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                BindSpecificToValidateField();
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }
        public void BindSpecificToAdvancedField()
        {
            try
            {
                ddlFooterFuncName.Enabled = true;
                txtFooterOrder.Enabled = true;
                ddlFooterStatus.Enabled = true;
                ddlFooterAfrBfr.Enabled = true;
                spanFieldName.InnerHtml = "<b> for (" + rbtnMappedFieldsST.SelectedItem.Text + ")</b>";
                if (Session["FunctionFields"] == null)
                    MakeDataTable(gvFunctionFields, "FunctionFields");
                else
                {

                    DataTable dt = new DataTable();
                    dt.Dispose();
                    dt = (DataTable)Session["FunctionFields"];
                    DataTable table = dt;
                    if (table.Rows.Count > 0)
                    {

                        //table.DefaultView.RowFilter = "MAPFIELD = '" + rbtnMappedFieldsST.SelectedItem.Text + "'";
                        table.DefaultView.RowFilter = "FIELDNAME = '" + rbtnMappedFieldsST.SelectedItem.Text + "'";
                        table.DefaultView.RowFilter = "FieldName = '" + rbtnMappedFieldsST.SelectedItem.Text + "'";
                        table = table.DefaultView.ToTable();
                    }
                    gvFunctionFields.DataSource = table;
                    gvFunctionFields.DataBind();

                }
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }
        public void BindSpecificToValidateField()
        {
            try
            {

                ddlValidateFunction.Enabled = true;
                txtValidateValue.Enabled = true;
                txtValidateMsg.Enabled = true;
                ddlFunctionName.Enabled = true;
                ddlValidateBy.Enabled = true;
                txtValidateValue.Enabled = true;
                ddlValidateFunction.Enabled = true;
                txtValidateMsg.Enabled = true;
                imgAddMoreTT.Enabled = true;
                spanFieldValidate.InnerHtml = "<b> for (" + rbtnMappedFieldsTT.SelectedItem.Text + ")</b>";
                if (Session["ValidationMsg"] == null)
                    MakeDataTableValidate(gvValidationMsg, "ValidationMsg");
                else
                {
                    DataTable dt = new DataTable();
                    dt = (DataTable)Session["ValidationMsg"];
                    DataTable table = dt;
                    if (table.Rows.Count > 0)
                    {
                        table.DefaultView.RowFilter = "FieldName = '" + rbtnMappedFieldsTT.SelectedItem.Text + "'";
                        table = table.DefaultView.ToTable();
                    }
                    gvValidationMsg.DataSource = table;
                    gvValidationMsg.DataBind();

                }
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }
        protected void imgFrmBwd_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                if (rbtnMappedFieldsFT.Items.Count > 0)
                {
                    for (int i = rbtnMappedFieldsFT.Items.Count - 1; i >= 0; i--)
                    {
                        if (rbtnMappedFieldsFT.Items[i].Selected)
                        {
                            string[] Arr = rbtnMappedFieldsFT.Items[i].Text.Split('-');
                            rbtnTableFields.Items.Add(new ListItem(Arr[1], rbtnMappedFieldsFT.Items[i].Value));
                            rbtnMappedFieldsFT.Items.RemoveAt(i);
                            rbtnMappedFieldsST.Items.RemoveAt(i);
                            rbtnMappedFieldsTT.Items.RemoveAt(i);
                        }
                    }
                }


            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }

        }
        protected void imgFrmFwd_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                if (chkbxFileFields.Items.Count > 0 && rbtnTableFields.Items.Count > 0)
                {
                    string FromText = string.Empty;
                    string ToValue = string.Empty;
                    string To = string.Empty;
                    foreach (ListItem Li in chkbxFileFields.Items)
                    {
                        if (Li.Selected == true)
                        {
                            if (FromText != string.Empty)
                                FromText = FromText + "+" + Li.Text;
                            else
                                FromText = Li.Text;

                        }

                    }
                    foreach (ListItem Li in rbtnTableFields.Items)
                    {
                        if (Li.Selected == true)
                        {
                            To = Li.Text;
                            ToValue = Li.Value;
                        }
                    }
                    if (FromText != string.Empty && To != string.Empty)
                    {
                        rbtnMappedFieldsFT.Items.Add(new ListItem(FromText + " - " + To, ToValue));
                        rbtnMappedFieldsST.Items.Add(new ListItem(FromText + " - " + To, ToValue));
                        rbtnMappedFieldsTT.Items.Add(new ListItem(FromText + " - " + To, ToValue));
                    }
                    for (int i = rbtnTableFields.Items.Count - 1; i >= 0; i--)
                    {
                        if (rbtnTableFields.Items[i].Selected)
                            rbtnTableFields.Items.RemoveAt(i);
                    }
                    chkbxFileFields.ClearSelection();

                }
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }

        }
        protected void imgAddMore_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                DataTable dt = new DataTable();
                if (Session["FunctionFields"] != null)
                {
                    dt = (DataTable)Session["FunctionFields"];
                }
                DataRow drFieldName = dt.NewRow();
                drFieldName["FieldName"] = rbtnMappedFieldsST.SelectedItem.Text;
                drFieldName["FunctionType"] = ddlFooterFuncName.SelectedItem.Text;
                drFieldName["Param1"] = txtFooterParam1.Text;
                drFieldName["Param2"] = txtFooterParam2.Text;
                drFieldName["Param3"] = txtFooterParam3.Text;
                drFieldName["Order"] = txtFooterOrder.Text;
                drFieldName["Status"] = ddlFooterStatus.SelectedItem.Text;
                drFieldName["FuncFlag"] = ddlFooterAfrBfr.SelectedItem.Text;
                drFieldName["ParamCnt"] = ddlFooterFuncName.SelectedValue.Substring(0, 1);
                dt.Rows.Add(drFieldName);
                gvFunctionFields.DataSource = dt;
                gvFunctionFields.DataBind();
                ddlFooterFuncName.SelectedIndex = 0;
                txtFooterParam1.Text = string.Empty;
                txtFooterParam2.Text = string.Empty;
                txtFooterParam3.Text = string.Empty;
                txtFooterOrder.Text = string.Empty;
                ddlFooterStatus.SelectedIndex = 0;
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }
        protected void imgAddMoreTT_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                DataTable dt = new DataTable();
                if (Session["ValidationMsg"] != null)
                {
                    dt = (DataTable)Session["ValidationMsg"];
                }
                DataRow drFieldName = dt.NewRow();
                drFieldName["FieldName"] = rbtnMappedFieldsTT.SelectedItem.Text;
                drFieldName["Function"] = ddlFunctionName.SelectedItem.Text;
                drFieldName["P1"] = txtP1.Text;
                drFieldName["P2"] = txtP2.Text;
                drFieldName["P3"] = txtP3.Text;
                drFieldName["Validate_By"] = ddlValidateBy.SelectedValue;
                drFieldName["Validation_Value"] = txtValidateValue.Text;
                drFieldName["Validation_Function"] = ddlValidateFunction.SelectedValue;
                drFieldName["Validation_Msg"] = txtValidateMsg.Text;

                dt.Rows.Add(drFieldName);
                gvValidationMsg.DataSource = dt;
                gvValidationMsg.DataBind();
                ddlValidateFunction.SelectedIndex = 0;
                txtValidateValue.Text = string.Empty;
                txtValidateMsg.Text = string.Empty;
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }
        protected void gvFunctionFields_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                int key = Convert.ToInt32(gvFunctionFields.DataKeys[e.RowIndex].Values["ID"].ToString());
                DeleteGridRow(key, "FunctionFields", gvFunctionFields);
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }
        public void DeleteGridRow(int key, string tblSession, GridView gv)
        {
            try
            {
                if (Session[tblSession] != null)
                {
                    DataTable dt = (DataTable)Session[tblSession];
                    if (dt.Rows.Count > 0)
                    {
                        DataRow[] rows = dt.Select("ID=" + key);
                        if (rows != null)
                        {
                            foreach (DataRow dr in rows)
                                dt.Rows.Remove(dr);
                        }
                        gv.DataSource = dt;
                        gv.DataBind();
                        if (dt.Rows.Count == 0)
                        {
                            Session[tblSession] = null;
                            MakeDataTable(gv, tblSession);
                        }
                    }
                }
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }
        public void MakeDataTable(GridView gv, string TblSession)
        {
            try
            {
                DataTable dt = new DataTable();
                DataColumn dc = new DataColumn("ID", typeof(int));
                dc.AutoIncrement = true;
                dc.AutoIncrementSeed = 1;
                dc.AutoIncrementStep = 1;
                dt.Columns.Add(dc);
                dt.Columns.Add("FieldName", Type.GetType("System.String"));
                dt.Columns.Add("FunctionType", Type.GetType("System.String"));
                dt.Columns.Add("Param1", Type.GetType("System.String"));
                dt.Columns.Add("Param2", Type.GetType("System.String"));
                dt.Columns.Add("Param3", Type.GetType("System.String"));
                dt.Columns.Add("Order", Type.GetType("System.String"));
                dt.Columns.Add("Status", Type.GetType("System.String"));
                dt.Columns.Add("ParamCnt", Type.GetType("System.String"));
                dt.Columns.Add("FuncFlag", Type.GetType("System.String"));
                Session[TblSession] = dt;
                gv.DataSource = dt;
                gv.DataBind();
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }
        public void MakeDataTableValidate(GridView gv, string TblSession)
        {
            try
            {
                DataTable dt = new DataTable();
                DataColumn dc = new DataColumn("ID", typeof(int));
                dc.AutoIncrement = true;
                dc.AutoIncrementSeed = 1;
                dc.AutoIncrementStep = 1;
                dt.Columns.Add(dc);
                dt.Columns.Add("FieldName", Type.GetType("System.String"));
                dt.Columns.Add("Function", Type.GetType("System.String"));
                dt.Columns.Add("P1", Type.GetType("System.String"));
                dt.Columns.Add("P2", Type.GetType("System.String"));
                dt.Columns.Add("P3", Type.GetType("System.String"));
                dt.Columns.Add("Validate_By", Type.GetType("System.String"));
                dt.Columns.Add("Validation_Value", Type.GetType("System.String"));
                dt.Columns.Add("Validation_Function", Type.GetType("System.String"));
                dt.Columns.Add("Validation_Msg", Type.GetType("System.String"));
                Session[TblSession] = dt;
                gv.DataSource = dt;
                gv.DataBind();
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }
        public void BindFromTblGrid(GridView gv, string tblSession)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = (DataTable)Session[tblSession];
                gv.DataSource = null;
                gv.DataSource = dt;
                gv.DataBind();
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }
        protected void gvFunctionFields_RowEditing(object sender, GridViewEditEventArgs e)
        {
            try
            {
                int key = Convert.ToInt32(gvFunctionFields.DataKeys[e.NewEditIndex].Values["ID"].ToString());
                DataTable dt = (DataTable)Session["FunctionFields"];
                DataRow[] dr = dt.Select("ID=" + key);
                gvFunctionFields.EditIndex = e.NewEditIndex;
                BindFromTblGrid(gvFunctionFields, "FunctionFields");
                DropDownList ddlFuncName = (DropDownList)gvFunctionFields.Rows[e.NewEditIndex].FindControl("ddlFuncName");
                DropDownList ddlStatus = (DropDownList)gvFunctionFields.Rows[e.NewEditIndex].FindControl("ddlStatus");
                DropDownList ddlfuncFlag = (DropDownList)gvFunctionFields.Rows[e.NewEditIndex].FindControl("ddlFuncFlag");
                if (dr != null)
                {
                    ListItem liFuncType = new ListItem(dr[0]["FunctionType"].ToString());
                    ListItem liStatus = new ListItem(dr[0]["Status"].ToString());
                    ddlFuncName.Items.FindByText(liFuncType.Text).Selected = true;
                    ddlStatus.Items.FindByText(liStatus.Text).Selected = true;

                }
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }

        }
        protected void gvFunctionFields_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                int key = Convert.ToInt32(gvFunctionFields.DataKeys[e.RowIndex].Values["ID"].ToString());
                DataTable dt = new DataTable();
                if (Session["FunctionFields"] != null)
                    dt = (DataTable)Session["FunctionFields"];
                DropDownList ddlFuncName = (DropDownList)gvFunctionFields.Rows[e.RowIndex].FindControl("ddlFuncName");
                TextBox txtParam1 = (TextBox)gvFunctionFields.Rows[e.RowIndex].FindControl("txtParam1");
                TextBox txtParam2 = (TextBox)gvFunctionFields.Rows[e.RowIndex].FindControl("txtParam2");
                TextBox txtParam3 = (TextBox)gvFunctionFields.Rows[e.RowIndex].FindControl("txtParam3");
                TextBox txtOrder = (TextBox)gvFunctionFields.Rows[e.RowIndex].FindControl("txtOrder");
                DropDownList ddlStatus = (DropDownList)gvFunctionFields.Rows[e.RowIndex].FindControl("ddlStatus");
                DropDownList ddlfuncFlag = (DropDownList)gvFunctionFields.Rows[e.RowIndex].FindControl("ddlFuncFlag");
                DataRow[] drFieldName = dt.Select("ID=" + key);
                if (drFieldName != null)
                {

                    drFieldName[0]["FieldName"] = rbtnMappedFieldsST.SelectedItem.Text;
                    drFieldName[0]["FunctionType"] = ddlFuncName.SelectedItem.Text;
                    drFieldName[0]["Param1"] = txtParam1.Text;
                    drFieldName[0]["Param2"] = txtParam2.Text;
                    drFieldName[0]["Param3"] = txtParam3.Text;
                    drFieldName[0]["Order"] = txtOrder.Text;
                    drFieldName[0]["Status"] = ddlStatus.SelectedItem.Text;
                    drFieldName[0]["ParamCnt"] = ddlFuncName.SelectedValue.Substring(0, 1);
                    drFieldName[0]["FuncFlag"] = ddlfuncFlag.SelectedItem.Text;
                    gvFunctionFields.EditIndex = -1;
                    gvFunctionFields.DataSource = dt;
                    gvFunctionFields.DataBind();
                }
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }

        }
        protected void gvFunctionFields_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            try
            {
                gvFunctionFields.EditIndex = -1;
                BindFromTblGrid(gvFunctionFields, "FunctionFields");
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }
        protected void gvFunctionFields_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    DropDownList ddl = (DropDownList)e.Row.FindControl("ddlFuncName");
                    if (ddl != null)
                        BindSqlFunction(ddl);
                }
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }
        public void BindSqlFunction(DropDownList ddl)
        {
            try
            {
                DataTable dt = obj.GetSqlFunction();
                ddl.DataSource = dt;
                ddl.DataTextField = "Name";
                ddl.DataValueField = "Id";
                ddl.DataBind();
                ddl.Items.Insert(0, new ListItem("--Select--", "0"));
                for (int i = 0; i < dt.Rows.Count; i++)
                    ddl.Items[i + 1].Attributes.Add("title", dt.Rows[i]["Description"].ToString());
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            string Msg = string.Empty;
            checkdeletestatus();
            if (btnSave.Text == "Authorize" && DeleteStatus == "N")
            { 
                Msg = obj.ManipulateFileFieldMap(Session["FinId"].ToString(), ddlEntityName.SelectedValue, ddlFileId.SelectedValue, "Update", GetFormedQuery(rbtnMappedFieldsST, "FunctionFields"), GetFormedQuery_Validate(rbtnMappedFieldsTT, "ValidationMsg"), ddlRecordType.SelectedValue, AproveRejStatus, Session["UserName"].ToString(), Session["UserName"].ToString(), string.Empty, string.Empty, Session["MODE"].ToString(), ddlReason.SelectedItem.Text, txtRemarks.Text); 
            }
            else if (btnSave.Text == "Authorize" && DeleteStatus=="Y")
            {
                Msg = obj.ManipulateFileFieldMap(Session["FinId"].ToString(), ddlEntityName.SelectedValue, ddlFileId.SelectedValue, "Delete", string.Empty, string.Empty, ddlRecordType.SelectedValue, AproveRejStatus, Session["UserName"].ToString(), Session["UserName"].ToString(), string.Empty, string.Empty, Session["MODE"].ToString(), ddlReason.SelectedItem.Text, txtRemarks.Text);
            }
            else 
            { 
                Msg = obj.ManipulateFileFieldMap(Session["FinId"].ToString(), ddlEntityName.SelectedValue, ddlFileId.SelectedValue, "Insert", GetFormedQuery(rbtnMappedFieldsST, "FunctionFields"), GetFormedQuery_Validate(rbtnMappedFieldsTT, "ValidationMsg"), ddlRecordType.SelectedValue, AproveRejStatus, Session["UserName"].ToString(), Session["UserName"].ToString(), string.Empty, string.Empty, Session["MODE"].ToString(), ddlReason.SelectedItem.Text, txtRemarks.Text); 
            }
            ClearControls();
            BindControls();
            rbtnTableFields.Items.Clear();
            ShowMsg(Msg);
        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            string Msg = string.Empty;
            if ((btnDelete.Text == "De-Authorize") && (Session["MODE"].ToString() == "C"))
            {
                AproveRejStatus = "R";
                if ((ddlReason.SelectedItem.Text != "--Select--") || txtRemarks.Text != "")
                {
                    Msg = obj.ManipulateFileFieldMap(Session["FinId"].ToString(), ddlEntityName.SelectedValue, ddlFileId.SelectedValue, "Update", GetFormedQuery(rbtnMappedFieldsST, "FunctionFields"), GetFormedQuery_Validate(rbtnMappedFieldsTT, "ValidationMsg"), ddlRecordType.SelectedValue, AproveRejStatus, Session["UserName"].ToString(), Session["UserName"].ToString(), string.Empty, string.Empty, Session["MODE"].ToString(), ddlReason.SelectedItem.Text, txtRemarks.Text);
                    ClearControls();
                    BindControls();
                    rbtnTableFields.Items.Clear();
                    ShowMsg(Msg);
                }
                else
                {
                    ShowMsg("Please Enter the Rejected Reason or Remarks");
                }
            }
            else
            {
                Msg = obj.ManipulateFileFieldMap(Session["FinId"].ToString(), ddlEntityName.SelectedValue, ddlFileId.SelectedValue, "Delete", string.Empty, string.Empty, ddlRecordType.SelectedValue, AproveRejStatus, Session["UserName"].ToString(), Session["UserName"].ToString(), string.Empty, string.Empty, Session["MODE"].ToString(), ddlReason.SelectedItem.Text, txtRemarks.Text);
                ClearControls();
                BindControls();
                rbtnTableFields.Items.Clear();
                ShowMsg(Msg);
            }
        }
        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearControls();
            BindControls();

        }
        public string GetFormedQuery(RadioButtonList rbtnList, string TblSession)
        {
            string Qry = string.Empty;
            try
            {

                string Fields = string.Empty;
                string[] FieldsArray = null;
                if (rbtnList.Items.Count > 0)
                {
                    foreach (ListItem Li in rbtnList.Items)
                    {
                        if (Fields == string.Empty)
                            Fields = Li.Text;
                        else
                            Fields = Fields + "|" + Li.Text;
                    }
                    FieldsArray = Fields.Split('|');
                    DataTable dt1 = (DataTable)Session[TblSession];
                    DataTable table = new DataTable();
                    for (int i = 0; i < FieldsArray.Length; i++)
                    {
                        if (dt1 != null)
                        {
                            DataTable dt = dt1.Copy();
                            if (dt.Rows.Count > 0)
                            {
                                dt.DefaultView.RowFilter = "FieldName = '" + FieldsArray[i] + "' AND Status='E'";
                                dt.DefaultView.Sort = "Order ASC";
                                table = dt.DefaultView.ToTable();
                            }
                        }
                        if (table.Rows.Count > 0)
                        {
                            string InnerQuery = string.Empty;
                            bool First = false;
                            string PlainScript = string.Empty;
                            foreach (DataRow dr in table.Rows)
                            {
                                if (First == false)
                                {
                                    if (dr["ParamCnt"].ToString() == "0")
                                        InnerQuery = dr["FunctionType"].ToString() + "(" + dr["FieldName"].ToString().Substring(0, dr["FieldName"].ToString().LastIndexOf('-')).Trim() + ")";
                                    else if (dr["ParamCnt"].ToString() == "1")
                                        InnerQuery = dr["FunctionType"].ToString() + "(" + dr["FieldName"].ToString().Substring(0, dr["FieldName"].ToString().LastIndexOf('-')).Trim() + "," + dr["Param1"].ToString() + ")";
                                    else if (dr["ParamCnt"].ToString() == "2")
                                    {
                                        if (dr["FunctionType"].ToString() != "CONVERT")
                                        {
                                            if (dr["Param2"].ToString() != string.Empty)
                                                InnerQuery = dr["FunctionType"].ToString() + "(" + dr["FieldName"].ToString().Substring(0, dr["FieldName"].ToString().LastIndexOf('-')).Trim() + "," + dr["Param1"].ToString() + "," + dr["Param2"].ToString() + ")";
                                            else
                                                InnerQuery = dr["FunctionType"].ToString() + "(" + dr["FieldName"].ToString().Substring(0, dr["FieldName"].ToString().LastIndexOf('-')).Trim() + "," + dr["Param1"].ToString() + ")";
                                        }
                                        else
                                        {
                                            if (dr["Param2"].ToString() != string.Empty)
                                                InnerQuery = dr["FunctionType"].ToString() + "(" + dr["Param1"].ToString() + "," + dr["FieldName"].ToString().Substring(0, dr["FieldName"].ToString().LastIndexOf('-')).Trim() + "," + dr["Param2"].ToString() + ")";
                                            else
                                                InnerQuery = dr["FunctionType"].ToString() + "(" + dr["Param1"].ToString() + "," + dr["FieldName"].ToString().Substring(0, dr["FieldName"].ToString().LastIndexOf('-')).Trim() + ")";
                                        }
                                    }
                                    else if (dr["ParamCnt"].ToString() == "3")
                                    {
                                        if ((dr["Param1"].ToString() != string.Empty) && (dr["Param2"].ToString() != string.Empty) && (dr["Param3"].ToString() != string.Empty))
                                        {
                                            InnerQuery = dr["FunctionType"].ToString() + "(" + dr["FieldName"].ToString().Substring(0, dr["FieldName"].ToString().LastIndexOf('-')).Trim() + "," + dr["Param1"].ToString() + "," + dr["Param2"].ToString() + "," + dr["Param3"].ToString() + ")";
                                        }
                                    }
                                    PlainScript = dr["FieldName"].ToString() + "^" + dr["FunctionType"].ToString() + "^" + dr["Param1"].ToString() + "^" + dr["Param2"].ToString() + "^" + dr["Param3"].ToString() + "^" + dr["Order"].ToString() + "^" + dr["Status"].ToString() + "^" + dr["ParamCnt"].ToString() + "^" + dr["FuncFlag"].ToString() ;
                                }
                                else
                                {
                                    if (dr["ParamCnt"].ToString() == "0")
                                        InnerQuery = dr["FunctionType"].ToString() + "(" + InnerQuery + ")";
                                    else if (dr["ParamCnt"].ToString() == "1")
                                        InnerQuery = dr["FunctionType"].ToString() + "(" + InnerQuery + "," + dr["Param1"].ToString() + ")";
                                    else if (dr["ParamCnt"].ToString() == "2")
                                    {
                                        if (dr["FunctionType"].ToString() != "CONVERT")
                                        {
                                            if (dr["Param2"].ToString() != string.Empty)
                                                InnerQuery = dr["FunctionType"].ToString() + "(" + InnerQuery + "," + dr["Param1"].ToString() + "," + dr["Param2"].ToString() + ")";
                                            else
                                                InnerQuery = dr["FunctionType"].ToString() + "(" + InnerQuery + "," + dr["Param1"].ToString() + ")";
                                        }
                                        else
                                        {
                                            if (dr["Param2"].ToString() != string.Empty)
                                                InnerQuery = dr["FunctionType"].ToString() + "(" + dr["Param1"].ToString() + "," + InnerQuery + "," + dr["Param2"].ToString() + ")";
                                            else
                                                InnerQuery = dr["FunctionType"].ToString() + "(" + dr["Param1"].ToString() + "," + InnerQuery + ")";
                                        }
                                    }
                                    else if (dr["ParamCnt"].ToString() == "3")
                                    {
                                        if ((dr["Param1"].ToString() != string.Empty) && (dr["Param2"].ToString() != string.Empty) && (dr["Param3"].ToString() != string.Empty))
                                        {
                                            InnerQuery = dr["FunctionType"].ToString() + "(" + dr["FieldName"].ToString().Substring(0, dr["FieldName"].ToString().LastIndexOf('-')).Trim() + "," + dr["Param1"].ToString() + "," + dr["Param2"].ToString() + "," + dr["Param3"].ToString() + ")";
                                        }
                                    }
                                    PlainScript = PlainScript + "$" + dr["FieldName"].ToString() + "^" + dr["FunctionType"].ToString() + "^" + dr["Param1"].ToString() + "^" + dr["Param2"].ToString() + "^" + dr["Param3"].ToString() + "^" + dr["Order"].ToString() + "^" + dr["Status"].ToString() + "^" + dr["ParamCnt"].ToString() + "^" + dr["FuncFlag"].ToString();
                                }
                                First = true;
                            }
                            if (Qry == string.Empty)
                                Qry = FieldsArray[i].Substring(0, FieldsArray[i].LastIndexOf('-')).Trim() + "~" + InnerQuery + "~" + FieldsArray[i].Substring(FieldsArray[i].LastIndexOf('-') + 1).Trim() + "~" + PlainScript;
                            else
                                Qry = Qry + "|" + FieldsArray[i].Substring(0, FieldsArray[i].LastIndexOf('-')).Trim() + "~" + InnerQuery + "~" + FieldsArray[i].Substring(FieldsArray[i].LastIndexOf('-') + 1).Trim() + "~" + PlainScript;
                        }
                        else
                        {
                            if (Qry == string.Empty)
                                Qry = FieldsArray[i].Substring(0, FieldsArray[i].LastIndexOf('-')).Trim() + "~" + FieldsArray[i].Substring(0, FieldsArray[i].LastIndexOf('-')).Trim() + "~" + FieldsArray[i].Substring(FieldsArray[i].LastIndexOf('-') + 1).Trim() + "~";
                            else
                                Qry = Qry + "|" + FieldsArray[i].Substring(0, FieldsArray[i].LastIndexOf('-')).Trim() + "~" + FieldsArray[i].Substring(0, FieldsArray[i].LastIndexOf('-')).Trim() + "~" + FieldsArray[i].Substring(FieldsArray[i].LastIndexOf('-') + 1).Trim() + "~";
                        }
                    }
                }
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);

            }
            return Qry;
        }
        public string GetFormedQuery_Validate(RadioButtonList rbtnList, string TblSession)
        {
            string Qry = string.Empty;
            try
            {

                string Fields = string.Empty;
                string[] FieldsArray = null;
                if (rbtnList.Items.Count > 0)
                {
                    foreach (ListItem Li in rbtnList.Items)
                    {
                        if (Fields == string.Empty)
                            Fields = Li.Text;
                        else
                            Fields = Fields + "|" + Li.Text;
                    }
                    FieldsArray = Fields.Split('|');
                    DataTable dt1 = (DataTable)Session[TblSession];
                    DataTable table = new DataTable();
                    for (int i = 0; i < FieldsArray.Length; i++)
                    {
                        string InnerQuery = string.Empty;
                        if (dt1 != null)
                        {
                            DataTable dt = dt1.Copy();
                            if (dt.Rows.Count > 0)
                            {
                                dt.DefaultView.RowFilter = "FieldName = '" + FieldsArray[i] + "'";
                                dt.DefaultView.Sort = "ID ASC";
                                table = dt.DefaultView.ToTable();
                            }
                        }
                        if (table.Rows.Count > 0)
                        {
                            foreach (DataRow dr in table.Rows)
                            {
                                if (InnerQuery != string.Empty)
                                    InnerQuery = InnerQuery + "~" + dr["FieldName"].ToString() + "^" + dr["Function"].ToString() + "^" + dr["P1"].ToString() + "^" + dr["P2"].ToString() + "^" + dr["P3"].ToString() + "^" + dr["Validate_By"].ToString() + "^" + dr["Validation_Value"].ToString() + "^" + dr["Validation_Function"].ToString() + "^" + dr["Validation_Msg"].ToString();
                                else
                                    InnerQuery = dr["FieldName"].ToString() + "^" + dr["Function"].ToString() + "^" + dr["P1"].ToString() + "^" + dr["P2"].ToString() + "^" + dr["P3"].ToString() + "^" + dr["Validate_By"].ToString() + "^" + dr["Validation_Value"].ToString() + "^" + dr["Validation_Function"].ToString() + "^" + dr["Validation_Msg"].ToString();
                            }
                        }
                        if (Qry == string.Empty)
                            Qry = InnerQuery;
                        else
                            Qry = Qry + "~" + InnerQuery;
                    }
                }
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
            return Qry;
        }
        private void ShowMsg(string Msg)
        {
            lblMsg.Text = Msg;
            //ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
        }
        protected void gvValidationMsg_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                int key = Convert.ToInt32(gvValidationMsg.DataKeys[e.RowIndex].Values["ID"].ToString());

                if (Session["ValidationMsg"] != null)
                {
                    DataTable dt = (DataTable)Session["ValidationMsg"];
                    if (dt.Rows.Count > 0)
                    {
                        DataRow[] rows = dt.Select("ID=" + key);
                        if (rows != null)
                        {
                            foreach (DataRow dr in rows)
                                dt.Rows.Remove(dr);
                        }
                        gvValidationMsg.DataSource = dt;
                        gvValidationMsg.DataBind();
                        if (dt.Rows.Count == 0)
                        {
                            Session["ValidationMsg"] = null;
                            MakeDataTableValidate(gvValidationMsg, "ValidationMsg");
                        }
                    }
                }
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }
        protected void gvValidationMsg_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header || e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[2].Style.Add("display", "none");
            }
        }
        private void ClearControls()
        {
            BindSqlFunction(ddlFooterFuncName);
            BindSqlFunction(ddlFunctionName);
            ddlFunctionName.Items.RemoveAt(0);
            ddlFunctionName.Items.Insert(0, new ListItem("None", "None"));
            Session["FunctionFields"] = null;
            Session["ValidationMsg"] = null;
            log.BindReasonCode(ddlReason, Session["FinId"].ToString(), ScreenName);
            ddlEntityName.Enabled = false;
            ddlFileId.Enabled = false;
            ddlRecordType.Enabled = false;
            ddlEntityName.SelectedIndex = 0;
            ddlFileId.SelectedIndex = 0;
            ddlRecordType.SelectedIndex = 0;
            ddlFinId.SelectedIndex = 0;
            rbtnTableFields.Items.Clear();
        }
        private void Reasonvisibletrue()
        {
            lblRemarks.Visible = true;
            txtRemarks.Visible = true;
            ddlReason.Visible = true;
            lblreason.Visible = true;
            chkbxFileFields.Enabled = false;
            rbtnMappedFieldsFT.Enabled = false;
            rbtnMappedFieldsTT.Enabled = false;
            rbtnTableFields.Enabled = false;
            rbtnMappedFieldsST.Enabled = false;
        }
        private void Reasonvisiblefalse()
        {
            lblRemarks.Visible = false;
            txtRemarks.Visible = false;
            ddlReason.Visible = false;
            lblreason.Visible = false;

            chkbxFileFields.Enabled = true;
            rbtnMappedFieldsFT.Enabled = true;
            rbtnMappedFieldsTT.Enabled = true;
            rbtnTableFields.Enabled = true;
            rbtnMappedFieldsST.Enabled = true;
        }
        public void checkdeletestatus()
        {
            if (!obj.Checkdeletestatus(Session["FinId"].ToString(), ddlEntityName.SelectedValue))
            {
                DeleteStatus = "N";
            }
            else
            {
                DeleteStatus = "Y";
            }
        }
    }
}