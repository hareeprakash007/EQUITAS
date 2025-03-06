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
using System.Web.UI.HtmlControls;

namespace StarRecon
{
    public partial class KeyFieldConfiguration : System.Web.UI.Page
    {
        BL_Config_KeyField obj = new BL_Config_KeyField();
        BL_Task_Manual_Reconcile objManRec = new BL_Task_Manual_Reconcile();
        string PageName = "Key Field Configuration";
        string ApproveRejectStauts = string.Empty;
        string deletestatus = string.Empty;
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
                    obj.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), PageName, "Key Field Configuration Page Load");
                    HtmlGenericControl DivContent = (HtmlGenericControl)Master.FindControl("DivMasterContent");
                    //HtmlGenericControl FontFooter = (HtmlGenericControl)DivContent.FindControl("fontFooter");
                    obj.BindReasonCode(ddlReason, HttpContext.Current.Session["FinId"].ToString(), PageName);
                    DivContent.Style.Add("height", "720px");
                    //FontFooter.Style.Add("top", "820px");
                    Session["FromTblFields"] = null;
                    Session["ToTblFields"] = null;
                    PopulateFields();
                    BindSqlFunction(ddlFooterFuncName);
                    BindSqlFunction(ddlToFuncName);
                    lblReason.Visible = false;
                    ddlReason.Visible = false;
                    lblremarks.Visible = false;
                    txtRemarks.Visible = false;
                    if (Session["MODE"].ToString() == "C")
                    {
                        btnClear.Visible = true;
                        btnClear.Text = "Decline";
                        btnSave.Visible = true;
                        btnSave.Text = "Authorize";
                        lblReason.Visible = false;
                        ddlReason.Visible = false;
                        lblremarks.Visible = false;
                        txtRemarks.Visible = false;
                        //obj.BindGridKeyField(gvKeyField, ddlFinNames.SelectedValue);
                    }
                }
            }
            catch (Exception Ex)
            {
                obj.Write("AutoKeyConfig-PageLoad:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
            }
        }
        private void PopulateFields()
        {
            try
            {
                obj.BindFinancial(ddlFinNames, PageName, true);
                if (HttpContext.Current.Session["PFinId"].ToString() == "")
                {
                    ddlFinNames.Enabled = true;
                    ddlFinNames.SelectedValue = "0";
                }
                else
                {
                    ddlFinNames.Enabled = false;
                }
            }
            catch (Exception Ex)
            {
                obj.Write("AutoKeyConfig-BindControls:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
            }
        }
        private void GenerateMapTables()
        {
            DataTable dt = new DataTable();
            try
            {
                string[] EntitySplit, FromTblSplit, ToTblSplit;
                string EntityFromTbl, EntityToTbl;
                rblFromTable.Items.Clear();
                rblToTable.Items.Clear();
                EntitySplit = ddlMappingEntityName.SelectedItem.Text.Replace("VS", "-").Split('-');
                if (EntitySplit.Length < 2)
                    return;
                dt = obj.GenerateMapTables(EntitySplit);
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        EntityFromTbl = dr["FROM_TABLE"].ToString().Trim();
                        if (EntityFromTbl.Contains(","))
                        {
                            FromTblSplit = EntityFromTbl.Trim().Split(',');
                            for (int FromTblSplitCnt = 0; FromTblSplitCnt < FromTblSplit.Length; FromTblSplitCnt++)
                            {
                                rblFromTable.Items.Add(FromTblSplit[FromTblSplitCnt].ToString().Trim());
                            }
                        }
                        else
                        {
                            rblFromTable.Items.Add(EntityFromTbl.Trim());
                        }

                        EntityToTbl = dr["TO_TABLE"].ToString().Trim();
                        if (EntityToTbl.Contains(","))
                        {
                            ToTblSplit = EntityToTbl.Trim().Split(',');
                            for (int ToTblSplitCnt = 0; ToTblSplitCnt < ToTblSplit.Length; ToTblSplitCnt++)
                            {
                                rblToTable.Items.Add(ToTblSplit[ToTblSplitCnt].ToString().Trim());
                            }
                        }
                        else
                        {
                            rblToTable.Items.Add(EntityToTbl.Trim());
                        }
                    }
                }
            }
            catch (Exception Ex)
            {
                obj.Write("AutoKeyConfig-GenerateMapTables:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
            }
        }
        protected void ddlMappingEntityName_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                rblFromTable.Items.Clear();
                rblToTable.Items.Clear();
                cblFromTableFields.Items.Clear();
                cblToTableFields.Items.Clear();
                rbtnFromTblFields.Items.Clear();
                rbtnToTableFields.Items.Clear();
                lblKeyfieldVal.Text = "";
                GenerateMapTables();
                
            }
            catch (Exception Ex)
            {
                obj.Write("AutoKeyConfig-ddlMapEntityEvent:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
            }
        }
        public void checkstatus()
        {
            try
            {
                if (!obj.checkmappingentitydetails(Session["FinID"].ToString(), ddlMappingEntityName.SelectedValue))
                {
                    lblKeyfieldVal.Text = "";
                    GenerateMapTables();
                }
                else
                {
                    lblKeyfieldVal.Text = "Keyfield Details Already Exists...!";
                }                
                
            }  
            catch (Exception Ex)
            {
                obj.Write("AutoKeyConfig-radioFrmTblEvent:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
            }
        }
        protected void rblFromTable_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                obj.GenerateTableFields(rblFromTable.SelectedItem.Text.Trim(), cblFromTableFields);
            }
            catch (Exception Ex)
            {
                obj.Write("AutoKeyConfig-radioFrmTblEvent:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
            }
        }
        protected void rblToTable_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                obj.GenerateTableFields(rblToTable.SelectedItem.Text.Trim(), cblToTableFields);
            }
            catch (Exception Ex)
            {
                obj.Write("AutoKeyConfig-radioToTblEvent:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
            }
        }
        protected void imgFrmBwd_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                DataTable dt = null;
                DataRow[] dr = null;
                if (rbtnFromTblFields.Items.Count > 0)
                {
                    if (Session["FromTblFields"] != null)
                        dt = (DataTable)Session["FromTblFields"];
                    foreach (ListItem Li in rbtnFromTblFields.Items)
                    {
                        if (Li.Selected == true)
                        {
                            cblFromTableFields.Items.Add(Li.Text);
                            rbtnFromTblFields.Items.Remove(Li.Text);
                            if (dt.Rows.Count > 0)
                            {
                                dr = dt.Select("FieldName='" + Li.Text + "'");
                            }
                            break;
                        }
                    }
                    if (dr != null)
                    {
                        foreach (DataRow drList in dr)
                            dt.Rows.Remove(drList);
                    }
                    if (rbtnFromTblFields != null && rbtnFromTblFields.Items.Count > 0)
                    {
                        rbtnFromTblFields.Items[0].Selected = true;
                        BindSpecificFromAdvancedField();
                    }
                    else
                        BindFromTblGrid(gvFromTblFields, "FromTblFields");
                }
            }
            catch (Exception Ex)
            {
                obj.Write("AutoKeyConfig-imgFrmBackEvent:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
            }
        }
        protected void imgFrmFwd_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                if (cblFromTableFields.Items.Count > 0)
                {
                    foreach (
                        ListItem Li in cblFromTableFields.Items)
                    {
                        if (Li.Selected == true)
                            rbtnFromTblFields.Items.Add(Li.Text);

                    }
                    for (int i = cblFromTableFields.Items.Count - 1; i >= 0; i--)
                    {
                        if (cblFromTableFields.Items[i].Selected)
                            cblFromTableFields.Items.RemoveAt(i);
                    }
                }
            }
            catch (Exception Ex)
            {
                obj.Write("AutoKeyConfig-imgFrmFwdEvent:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
            }
        }
        protected void rbtnFromTblFields_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                BindSpecificFromAdvancedField();
            }
            catch (Exception Ex)
            {
                obj.Write("AutoKeyConfig-radioAdvancedFrmTblEvent:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
            }
        }
        protected void imgAddMore_Click(object sender, ImageClickEventArgs e)
        {
            try{
                DataTable dt = new DataTable();
                if (Session["FromTblFields"] != null){
                    dt = (DataTable)Session["FromTblFields"];
                }
                DataRow drFieldName = dt.NewRow();
                drFieldName["FieldName"] = rbtnFromTblFields.SelectedItem.Text;
                drFieldName["FunctionType"] = ddlFooterFuncName.SelectedItem.Text;
                drFieldName["Param1"] = txtFooterParam1.Text;
                drFieldName["Param2"] = txtFooterParam2.Text;
                drFieldName["Param3"] = txtFooterParam3.Text;
                drFieldName["Order"] = txtFooterOrder.Text;
                drFieldName["Status"] = ddlFooterStatus.SelectedItem.Text;
                drFieldName["ParamCnt"] = ddlFooterFuncName.SelectedValue.Substring(0, 1);
                dt.Rows.Add(drFieldName);
                gvFromTblFields.DataSource = dt;
                gvFromTblFields.DataBind();
                ddlFooterFuncName.SelectedIndex = 0;
                txtFooterParam1.Text = string.Empty;
                txtFooterParam2.Text = string.Empty;
                txtFooterParam3.Text = string.Empty;
                txtFooterOrder.Text = string.Empty;
                ddlFooterStatus.SelectedIndex = 0;
            }
            catch (Exception Ex)
            {
                obj.Write("AutoKeyConfig-AddAdvancedFrmTblEvent:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
            }
        }
        protected void gvFromTblFields_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                int key = Convert.ToInt32(gvFromTblFields.DataKeys[e.RowIndex].Values["ID"].ToString());
                DeleteGridRow(key, "FromTblFields", gvFromTblFields);
            }
            catch (Exception Ex)
            {
                obj.Write("AutoKeyConfig-AdvancedFrmTblGridDeleteEvent:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
            }
        }
        protected void gvFromTblFields_RowEditing(object sender, GridViewEditEventArgs e)
        {
            try
            {
                int key = Convert.ToInt32(gvFromTblFields.DataKeys[e.NewEditIndex].Values["ID"].ToString());
                DataTable dt = (DataTable)Session["FromTblFields"];
                DataRow[] dr = dt.Select("ID=" + key);
                gvFromTblFields.EditIndex = e.NewEditIndex;
                BindFromTblGrid(gvFromTblFields, "FromTblFields");
                DropDownList ddlFuncName = (DropDownList)gvFromTblFields.Rows[e.NewEditIndex].FindControl("ddlFuncName");
                DropDownList ddlStatus = (DropDownList)gvFromTblFields.Rows[e.NewEditIndex].FindControl("ddlStatus");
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
                obj.Write("AutoKeyConfig-AdvancedFrmTblGridEditEvent:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
            }
        }
        protected void gvFromTblFields_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                int key = Convert.ToInt32(gvFromTblFields.DataKeys[e.RowIndex].Values["ID"].ToString());
                DataTable dt = new DataTable();
                if (Session["FromTblFields"] != null)
                    dt = (DataTable)Session["FromTblFields"];
                DropDownList ddlFuncName = (DropDownList)gvFromTblFields.Rows[e.RowIndex].FindControl("ddlFuncName");
                TextBox txtParam1 = (TextBox)gvFromTblFields.Rows[e.RowIndex].FindControl("txtParam1");
                TextBox txtParam2 = (TextBox)gvFromTblFields.Rows[e.RowIndex].FindControl("txtParam2");
                TextBox txtParam3 = (TextBox)gvFromTblFields.Rows[e.RowIndex].FindControl("txtParam3");
                TextBox txtOrder = (TextBox)gvFromTblFields.Rows[e.RowIndex].FindControl("txtOrder");
                DropDownList ddlStatus = (DropDownList)gvFromTblFields.Rows[e.RowIndex].FindControl("ddlStatus");
                DataRow[] drFieldName = dt.Select("ID=" + key);
                if (drFieldName != null)
                {
                    drFieldName[0]["FieldName"] = rbtnFromTblFields.SelectedItem.Text;
                    drFieldName[0]["FunctionType"] = ddlFuncName.SelectedItem.Text;
                    drFieldName[0]["Param1"] = txtParam1.Text;
                    drFieldName[0]["Param2"] = txtParam2.Text;
                    drFieldName[0]["Param3"] = txtParam3.Text;
                    drFieldName[0]["Order"] = txtOrder.Text;
                    drFieldName[0]["Status"] = ddlStatus.SelectedItem.Text;
                    drFieldName[0]["ParamCnt"] = ddlFuncName.SelectedValue.Substring(0, 1);
                    gvFromTblFields.EditIndex = -1;
                    gvFromTblFields.DataSource = dt;
                    gvFromTblFields.DataBind();
                }
            }
            catch (Exception Ex)
            {
                obj.Write("AutoKeyConfig-AdvancedFrmTblGridUpdateEvent:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
            }
        }
        protected void gvFromTblFields_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            try
            {
                gvFromTblFields.EditIndex = -1;
                BindFromTblGrid(gvFromTblFields, "FromTblFields");
            }
            catch (Exception Ex)
            {
                obj.Write("AutoKeyConfig-AdvancedFrmTblGridCancelEvent:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
            }
        }
        protected void gvFromTblFields_RowDataBound(object sender, GridViewRowEventArgs e)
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
                obj.Write("AutoKeyConfig-AdvancedFrmTblGridRowDataEvent:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
            }
        }
        protected void imgToFwd_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                if (cblToTableFields.Items.Count > 0)
                {
                    foreach (ListItem Li in cblToTableFields.Items)
                    {
                        if (Li.Selected == true)
                        {
                            rbtnToTableFields.Items.Add(Li.Text);
                            cblToTableFields.Items.Remove(Li.Text);
                        }
                    }
                    for (int i = cblToTableFields.Items.Count - 1; i >= 0; i--)
                    {
                        if (cblToTableFields.Items[i].Selected)
                            cblToTableFields.Items.RemoveAt(i);
                    }
                }
            }
            catch (Exception Ex)
            {
                obj.Write("AutoKeyConfig-imgToTblFwdEvent:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
            }
        }
        protected void imgToBwd_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                DataTable dt = null;
                DataRow[] dr = null;
                if (rbtnToTableFields.Items.Count > 0)
                {
                    if (Session["ToTblFields"] != null)
                        dt = (DataTable)Session["ToTblFields"];
                    foreach (ListItem Li in rbtnToTableFields.Items)
                    {
                        if (Li.Selected == true)
                        {
                            cblToTableFields.Items.Add(Li.Text);
                            rbtnToTableFields.Items.Remove(Li.Text);
                            if (dt.Rows.Count > 0)
                            {
                                dr = dt.Select("FieldName='" + Li.Text + "'");
                            }
                            break;
                        }
                    }
                    if (dr != null)
                    {
                        foreach (DataRow drList in dr)
                            dt.Rows.Remove(drList);
                    }

                    if (rbtnToTableFields != null && rbtnToTableFields.Items.Count > 0)
                    {
                        rbtnToTableFields.Items[0].Selected = true;
                        BindSpecificToAdvancedField();
                    }
                    else
                        BindFromTblGrid(gvToTblFields, "ToTblFields");
                }
            }
            catch (Exception Ex)
            {
                obj.Write("AutoKeyConfig-imgToTblBackEvent:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
            }
        }
        protected void rbtnToTableFields_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                BindSpecificToAdvancedField();
            }
            catch (Exception Ex)
            {
                obj.Write("AutoKeyConfig-radioAdvancedToTblEvent:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
            }
        }
        public void BindSpecificFromAdvancedField()
        {
            try
            {
                ddlFooterFuncName.Enabled = true;
                txtFooterOrder.Enabled = true;
                ddlFooterStatus.Enabled = true;
                spanFieldName.InnerHtml = "<b> for (" + rbtnFromTblFields.SelectedItem.Text + ")</b>";
                if (Session["FromTblFields"] == null)
                    MakeDataTable(gvFromTblFields, "FromTblFields");
                else
                {
                    DataTable dt = new DataTable();
                    dt = (DataTable)Session["FromTblFields"];
                    DataTable table = dt;
                    if (table.Rows.Count > 0)
                    {
                        table.DefaultView.RowFilter = "FieldName = '" + rbtnFromTblFields.SelectedItem.Text + "'";
                        table = table.DefaultView.ToTable();
                    }
                    gvFromTblFields.DataSource = table;
                    gvFromTblFields.DataBind();
                }
            }
            catch (Exception Ex)
            {
                obj.Write("KeyConfig-BindSpecificFromAdvancedField:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
            }
        }
        public void BindSpecificToAdvancedField()
        {
            try
            {

                ddlToFuncName.Enabled = true;
                txtToOrder.Enabled = true;
                ddlToStatus.Enabled = true;
                spanToFieldName.InnerHtml = "<b> for (" + rbtnToTableFields.SelectedItem.Text + ")</b>";
                if (Session["ToTblFields"] == null)
                    MakeDataTable(gvToTblFields, "ToTblFields");
                else
                {
                    DataTable dt = new DataTable();
                    dt = (DataTable)Session["ToTblFields"];
                    DataTable table = dt;
                    if (table.Rows.Count > 0)
                    {
                        table.DefaultView.RowFilter = "FieldName = '" + rbtnToTableFields.SelectedItem.Text + "'";
                        table = table.DefaultView.ToTable();
                    }
                    gvToTblFields.DataSource = table;
                    gvToTblFields.DataBind();
                }
            }
            catch (Exception Ex)
            {
                obj.Write("KeyConfig-BindSpecificToAdvancedField:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
            }
        }
        protected void imgToAddMore_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                DataTable dt = new DataTable();
                if (Session["ToTblFields"] != null)
                {
                    dt = (DataTable)Session["ToTblFields"];
                }
                DataRow drFieldName = dt.NewRow();
                drFieldName["FieldName"] = rbtnToTableFields.SelectedItem.Text;
                drFieldName["FunctionType"] = ddlToFuncName.SelectedItem.Text;
                drFieldName["Param1"] = txtToParam1.Text;
                drFieldName["Param2"] = txtToParam2.Text;
                drFieldName["Param3"] = txtToParam3.Text;
                drFieldName["Order"] = txtToOrder.Text;
                drFieldName["Status"] = ddlToStatus.SelectedItem.Text;
                drFieldName["ParamCnt"] = ddlToFuncName.SelectedValue.Substring(0, 1);
                dt.Rows.Add(drFieldName);
                gvToTblFields.DataSource = dt;
                gvToTblFields.DataBind();
                ddlToFuncName.SelectedIndex = 0;
                txtToParam1.Text = string.Empty;
                txtToParam2.Text = string.Empty;
                txtToParam3.Text = string.Empty;
                txtToOrder.Text = string.Empty;
                ddlToStatus.SelectedIndex = 0;
            }
            catch (Exception Ex)
            {
                obj.Write("KeyConfig-imgAddMoreToTblEvent:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
            }
        }
        protected void gvToTblFields_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                int key = Convert.ToInt32(gvToTblFields.DataKeys[e.RowIndex].Values["ID"].ToString());
                DataTable dt = new DataTable();
                if (Session["ToTblFields"] != null)
                    dt = (DataTable)Session["ToTblFields"];
                DropDownList ddlFuncName = (DropDownList)gvToTblFields.Rows[e.RowIndex].FindControl("ddlFuncName");
                TextBox txtParam1 = (TextBox)gvToTblFields.Rows[e.RowIndex].FindControl("txtParam1");
                TextBox txtParam2 = (TextBox)gvToTblFields.Rows[e.RowIndex].FindControl("txtParam2");
                TextBox txtParam3 = (TextBox)gvToTblFields.Rows[e.RowIndex].FindControl("txtParam3");
                TextBox txtOrder = (TextBox)gvToTblFields.Rows[e.RowIndex].FindControl("txtOrder");
                DropDownList ddlStatus = (DropDownList)gvToTblFields.Rows[e.RowIndex].FindControl("ddlStatus");
                DataRow[] drFieldName = dt.Select("ID=" + key);
                if (drFieldName != null)
                {
                    drFieldName[0]["FieldName"] = rbtnFromTblFields.SelectedItem.Text;
                    drFieldName[0]["FunctionType"] = ddlFuncName.SelectedItem.Text;
                    drFieldName[0]["Param1"] = txtParam1.Text;
                    drFieldName[0]["Param2"] = txtParam2.Text;
                    drFieldName[0]["Param3"] = txtParam3.Text;
                    drFieldName[0]["Order"] = txtOrder.Text;
                    drFieldName[0]["Status"] = ddlStatus.SelectedItem.Text;
                    drFieldName[0]["ParamCnt"] = ddlFuncName.SelectedValue.Substring(0, 1);
                    gvToTblFields.EditIndex = -1;
                    gvToTblFields.DataSource = dt;
                    gvToTblFields.DataBind();
                }
            }
            catch (Exception Ex)
            {
                obj.Write("KeyConfig-AdvancedToTblGridUpdate:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
            }
        }
        protected void gvToTblFields_RowEditing(object sender, GridViewEditEventArgs e)
        {
            try
            {
                int key = Convert.ToInt32(gvToTblFields.DataKeys[e.NewEditIndex].Values["ID"].ToString());
                DataTable dt = (DataTable)Session["ToTblFields"];
                DataRow[] dr = dt.Select("ID=" + key);
                gvToTblFields.EditIndex = e.NewEditIndex;
                BindFromTblGrid(gvToTblFields, "ToTblFields");
                DropDownList ddlFuncName = (DropDownList)gvToTblFields.Rows[e.NewEditIndex].FindControl("ddlFuncName");
                DropDownList ddlStatus = (DropDownList)gvToTblFields.Rows[e.NewEditIndex].FindControl("ddlStatus");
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
                obj.Write("KeyConfig-AdvancedToTblGridEdit:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
            }
        }
        protected void gvToTblFields_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                int key = Convert.ToInt32(gvToTblFields.DataKeys[e.RowIndex].Values["ID"].ToString());
                DeleteGridRow(key, "ToTblFields", gvToTblFields);
            }
            catch (Exception Ex)
            {
                obj.Write("KeyConfig-AdvancedToTblGridDelete:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
            }
        }
        protected void gvToTblFields_RowDataBound(object sender, GridViewRowEventArgs e)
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
                obj.Write("KeyConfig-AdvancedToTblGridRowData:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
            }
        }
        protected void gvToTblFields_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            try
            {
                gvToTblFields.EditIndex = -1;
                BindFromTblGrid(gvToTblFields, "ToTblFields");
            }
            catch (Exception Ex)
            {
                obj.Write("KeyConfig-AdvancedToTblGridRowCancel:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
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
                obj.Write("KeyConfig-BindSqlFunction:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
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
                obj.Write("KeyConfig-BindFromTblGrid:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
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
                Session[TblSession] = dt;
                gv.DataSource = dt;
                gv.DataBind();
            }
            catch (Exception Ex)
            {
                obj.Write("KeyConfig-MakeDataTable:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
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
                obj.Write("KeyConfig-DeleteGridRow:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
            }
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                   string recontype = string.Empty;
                obj.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), PageName, "Key Field Configuration Saving");
                string FromKeyVal = string.Empty, ToKeyValue = string.Empty, KeyDesc = string.Empty, KeyStatus = string.Empty, FrmTblName = string.Empty, ToTblName = string.Empty;
                if (checkTwoWay.Checked)
                {
                  
                    recontype = "2";
                }
                if (checkThreeWay.Checked)
                {
                    
                    recontype = "3";
                }
                if (checkFourWay.Checked)
                {
                  
                    recontype = "4";
                }
                if (btnSave.Text == "Save")
                {
                    KeyDesc = txtKeyFieldDesc.Text;
                    if (rblKeyFieldStatus.Items[0].Selected == true)
                        KeyStatus = "E";
                    else
                        KeyStatus = "D";
                    FromKeyVal = GetFormedQuery(rbtnFromTblFields, "FromTblFields");
                    ToKeyValue = GetFormedQuery(rbtnToTableFields, "ToTblFields");
                  
                    if (Session["MODE"].ToString() == "M")
                    {
                        ApproveRejectStauts = "P";
                        obj.QueryKeyField(Session["FinId"].ToString(), FromKeyVal, ToKeyValue, ddlMappingEntityName.SelectedValue, txtFrmWhereClause.Text, txtToWhereClause.Text, KeyDesc, KeyStatus, "", GetOriginal(), "Insert", ApproveRejectStauts, Session["UserName"].ToString(), ddlReason.SelectedValue, txtRemarks.Text, "M", ddlTxnType.SelectedItem.Text,recontype);

                        lblKeyfieldVal.Text = "KeyField Details Saved Successfully and Waiting for Authorization...!";
                    }
                    else if (Session["MODE"].ToString() == "D")
                    {
                        ApproveRejectStauts = "D";

                         obj.QueryKeyField(Session["FinId"].ToString(), FromKeyVal, ToKeyValue, ddlMappingEntityName.SelectedValue, txtFrmWhereClause.Text, txtToWhereClause.Text, KeyDesc, KeyStatus, "", GetOriginal(), "Insert", "A", Session["UserName"].ToString(), ddlReason.SelectedValue, txtRemarks.Text, "D", ddlTxnType.SelectedItem.Text,recontype);

                        lblKeyfieldVal.Text = "Keyfield Details  saved successfully...!";
                    }
                }
                else if (btnSave.Text == "Update" || btnSave.Text == "Authorize")
                {
                    if (Session["MODE"].ToString() == "M")
                    {
                        KeyDesc = txtKeyFieldDesc.Text;
                        if (rblKeyFieldStatus.Items[0].Selected == true)
                            KeyStatus = "E";
                        else
                            KeyStatus = "D";
                        FromKeyVal = GetFormedQuery(rbtnFromTblFields, "FromTblFields");
                        ToKeyValue = GetFormedQuery(rbtnToTableFields, "ToTblFields");
                        ApproveRejectStauts = "P";
                        if (hfEditId.Value != string.Empty)
                            obj.QueryKeyField(Session["FinId"].ToString(), FromKeyVal, ToKeyValue, ddlMappingEntityName.SelectedValue, txtFrmWhereClause.Text, txtToWhereClause.Text, KeyDesc, KeyStatus, hfEditId.Value.ToString(), GetOriginal(), "Update", ApproveRejectStauts, Session["UserName"].ToString(), ddlReason.SelectedValue, txtRemarks.Text, "M", ddlTxnType.SelectedItem.Text, recontype);
                        hfEditId.Value = string.Empty;
                        btnSave.Text = "Save";
                        //ScriptManager.RegisterStartupScript(Page, this.GetType(), "Update", "alert('Selected key Yet to Authorize...');", true);
                        lblKeyfieldVal.Text = "KeyField Details Saved Successfully and Waiting for Authorization...!";
                    }
                    if (Session["MODE"].ToString() == "C")
                    {
                        KeyDesc = txtKeyFieldDesc.Text;
                        if (rblKeyFieldStatus.Items[0].Selected == true)
                            KeyStatus = "E";
                        else
                            KeyStatus = "D";
                        FromKeyVal = GetFormedQuery(rbtnFromTblFields, "FromTblFields");
                        ToKeyValue = GetFormedQuery(rbtnToTableFields, "ToTblFields");
                        ApproveRejectStauts = "A";
                        if (hfEditId.Value != string.Empty)
                            if (Session["Deletestatus"].ToString() == "P")
                            {
                                obj.QueryKeyField(Session["FinId"].ToString(), FromKeyVal, ToKeyValue, ddlMappingEntityName.SelectedValue, txtFrmWhereClause.Text, txtToWhereClause.Text, KeyDesc, KeyStatus, hfEditId.Value.ToString(), GetOriginal(), "Delete", ApproveRejectStauts, Session["UserName"].ToString(), ddlReason.SelectedValue, txtRemarks.Text, "C", ddlTxnType.SelectedItem.Text, recontype);
                            }
                            else
                            {
                                obj.QueryKeyField(Session["FinId"].ToString(), FromKeyVal, ToKeyValue, ddlMappingEntityName.SelectedValue, txtFrmWhereClause.Text, txtToWhereClause.Text, KeyDesc, KeyStatus, hfEditId.Value.ToString(), GetOriginal(), "Update", ApproveRejectStauts, Session["UserName"].ToString(), ddlReason.SelectedValue, txtRemarks.Text, "C", ddlTxnType.SelectedItem.Text, recontype);
                            }
                        hfEditId.Value = string.Empty;
                        btnSave.Text = "Authorize";
                        btnSave.Text = "Decline";
                        lblReason.Visible = false;
                        lblremarks.Visible = false;
                        txtRemarks.Visible = false;
                        ddlReason.Visible = false;
                        //ScriptManager.RegisterStartupScript(Page, this.GetType(), "Update", "alert('Selected key has been Authorized... ');", true);
                        lblKeyfieldVal.Text = "KeyField Details Authorized Successfully...!";
                    }
                    if (Session["MODE"].ToString() == "D")
                    {
                        KeyDesc = txtKeyFieldDesc.Text;
                        if (rblKeyFieldStatus.Items[0].Selected == true)
                            KeyStatus = "E";
                        else
                            KeyStatus = "D";
                        FromKeyVal = GetFormedQuery(rbtnFromTblFields, "FromTblFields");
                        ToKeyValue = GetFormedQuery(rbtnToTableFields, "ToTblFields");
                        ApproveRejectStauts = "D";

                        if (hfEditId.Value != string.Empty)
                            obj.QueryKeyField(Session["FinId"].ToString(), FromKeyVal, ToKeyValue, ddlMappingEntityName.SelectedValue, txtFrmWhereClause.Text, txtToWhereClause.Text, KeyDesc, KeyStatus, hfEditId.Value.ToString(), GetOriginal(), "Update", "A", Session["UserName"].ToString(), ddlReason.SelectedValue, txtRemarks.Text, "D", ddlTxnType.SelectedItem.Text, recontype);
                        hfEditId.Value = string.Empty;
                        btnSave.Text = "Save";
                        lblKeyfieldVal.Text = "KeyField Details Updated Successfully...!";
                    }
                }
                obj.BindGridKeyField(gvKeyField, ddlFinNames.SelectedValue);
                ClearAll();
                obj.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), PageName, "Key Field Configuration Saved Successfully");
            }
            catch (Exception Ex)
            {
                obj.Write("KeyConfig-KeySaveEvent:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
            }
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
                            foreach (DataRow dr in table.Rows)
                            {
                                if (First == false)
                                {
                                    if (dr["ParamCnt"].ToString() == "0")
                                        InnerQuery = dr["FunctionType"].ToString() + "($." + dr["FieldName"].ToString() + ")";
                                    else if (dr["ParamCnt"].ToString() == "1")
                                        InnerQuery = dr["FunctionType"].ToString() + "($." + dr["FieldName"].ToString() + "," + dr["Param1"].ToString() + ")";
                                    else if (dr["ParamCnt"].ToString() == "2")
                                    {
                                        if (dr["FunctionType"].ToString() != "CONVERT")
                                        {
                                            if (dr["Param2"].ToString() != string.Empty)
                                                InnerQuery = dr["FunctionType"].ToString() + "($." + dr["FieldName"].ToString() + "," + dr["Param1"].ToString() + "," + dr["Param2"].ToString() + ")";
                                            else
                                                InnerQuery = dr["FunctionType"].ToString() + "($." + dr["FieldName"].ToString() + "," + dr["Param1"].ToString() + ")";
                                        }
                                        else
                                        {
                                            if (dr["Param2"].ToString() != string.Empty)
                                                InnerQuery = dr["FunctionType"].ToString() + "(" + dr["Param1"].ToString() + ",$." + dr["FieldName"].ToString() + "," + dr["Param2"].ToString() + ")";
                                            else
                                                InnerQuery = dr["FunctionType"].ToString() + "(" + dr["Param1"].ToString() + ",$." + dr["FieldName"].ToString() + ")";
                                        }
                                    }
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
                                }
                                First = true;
                            }
                            if (Qry == string.Empty)
                                Qry = InnerQuery;
                            else
                                Qry = Qry + "||" + InnerQuery;
                        }
                        else
                        {
                            if (Qry == string.Empty)
                                Qry = "$."+FieldsArray[i];
                            else
                                Qry = Qry + "||$." + FieldsArray[i];
                        }
                    }
                }
            }
            catch (Exception Ex)
            {
                obj.Write("KeyConfig-GetFormedQuery:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
            }
            return Qry;
        }
        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearAll();
        }
        public void ClearAll()
        {
            try
            {
                if (Session["MODE"].ToString() == "C" && ApproveRejectStauts!="A")
                {
                    lblReason.Visible = false;
                    ddlReason.Visible = false;
                    lblremarks.Visible = false;
                    txtRemarks.Visible = false;
                    btnSave.Visible = true;
                    btnSave.Text = "Authorize";
                    btnClear.Visible = true;
                    btnClear.Text = "Decline";
                    if (ddlReason.SelectedValue == "0" && txtRemarks.Text == "")
                    {
                        ddlReason.Visible = true;
                        lblReason.Visible = true;
                        lblremarks.Visible = true;
                        txtRemarks.Visible = true;
                        ddlReason.Enabled = true;
                        lblReason.Enabled = true;
                        lblremarks.Enabled = true;
                        txtRemarks.Enabled = true;
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Reason & Remarks');", true);
                        return;
                    }
                    else
                    {
                        if (hfEditId.Value != string.Empty)
                            ApproveRejectStauts = "R";
                        obj.QueryKeyField(Session["FinId"].ToString(), "", "", ddlMappingEntityName.SelectedValue, txtFrmWhereClause.Text, txtToWhereClause.Text, "", "", hfEditId.Value.ToString(), GetOriginal(), "Update", ApproveRejectStauts, Session["UserName"].ToString(), ddlReason.SelectedValue, txtRemarks.Text, "C", ddlTxnType.SelectedItem.Text, checkFourWay.ClientID);
                            //ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Key that you have created has been Rejected...');", true);
                            lblKeyfieldVal.ForeColor = System.Drawing.Color.Red;
                            lblKeyfieldVal.Text = "Key that you have created has been Declined...";
                             hfEditId.Value = string.Empty;
                             obj.BindGridKeyField(gvKeyField, ddlFinNames.SelectedValue);
                             ddlMappingEntityName.SelectedIndex = 0;
                             txtKeyFieldDesc.Text = string.Empty;
                             rblKeyFieldStatus.Items[0].Selected = true;
                             rblFromTable.Items.Clear();
                             rblToTable.Items.Clear();
                             cblFromTableFields.Items.Clear();
                             cblToTableFields.Items.Clear();
                             rbtnFromTblFields.Items.Clear();
                             rbtnToTableFields.Items.Clear();
                             spanFieldName.InnerText = string.Empty;
                             spanToFieldName.InnerText = string.Empty;
                             ddlFooterFuncName.SelectedIndex = 0;
                             txtFooterParam1.Text = string.Empty;
                             txtFooterParam2.Text = string.Empty;
                             txtFooterParam3.Text = string.Empty;
                             txtFooterOrder.Text = string.Empty;
                             ddlFooterStatus.SelectedIndex = 0;
                             ddlToFuncName.SelectedIndex = 0;
                             txtToParam1.Text = string.Empty;
                             txtToParam2.Text = string.Empty;
                             txtToParam3.Text = string.Empty;
                             txtToOrder.Text = string.Empty;
                             ddlToStatus.SelectedIndex = 0;
                             Session["FromTblFields"] = null;
                             Session["ToTblFields"] = null;
                             MakeDataTable(gvFromTblFields, "FromTblFields");
                             MakeDataTable(gvToTblFields, "ToTblFields");
                             hfEditId.Value = string.Empty;
                             txtFrmWhereClause.Text = string.Empty;
                             txtToWhereClause.Text = string.Empty;
                             btnSave.Text = "Authorize";
                             btnClear.Visible = true;
                             btnClear.Text = "Reject";
                             if (checkTwoWay.Checked)
                             {
                                 checkTwoWay.Checked = false;
                             } 
                             if (checkThreeWay.Checked)
                             {
                                 checkThreeWay.Checked = false;
                             }
                             if (checkFourWay.Checked)
                             {
                                 checkFourWay.Checked = false;
                             }
                    }
                }
                else
                {
                    if (Session["MODE"].ToString() == "C")
                    {
                        btnSave.Text = "Authorize";
                        btnClear.Text = "Decline";
                    }
                    else
                        btnSave.Text = "Save";
                    ddlMappingEntityName.SelectedIndex = 0;
                    txtKeyFieldDesc.Text = string.Empty;
                    rblKeyFieldStatus.Items[0].Selected = true;
                    rblFromTable.Items.Clear();
                    rblToTable.Items.Clear();
                    cblFromTableFields.Items.Clear();
                    cblToTableFields.Items.Clear();
                    rbtnFromTblFields.Items.Clear();
                    rbtnToTableFields.Items.Clear();
                    spanFieldName.InnerText = string.Empty;
                    spanToFieldName.InnerText = string.Empty;
                    ddlFooterFuncName.SelectedIndex = 0;
                    txtFooterParam1.Text = string.Empty;
                    txtFooterParam2.Text = string.Empty;
                    txtFooterParam3.Text = string.Empty;
                    txtFooterOrder.Text = string.Empty;
                    ddlFooterStatus.SelectedIndex = 0;
                    ddlToFuncName.SelectedIndex = 0;
                    txtToParam1.Text = string.Empty;
                    txtToParam2.Text = string.Empty;
                    txtToParam3.Text = string.Empty;
                    txtToOrder.Text = string.Empty;
                    ddlToStatus.SelectedIndex = 0;
                    Session["FromTblFields"] = null;
                    Session["ToTblFields"] = null;
                    MakeDataTable(gvFromTblFields, "FromTblFields");
                    MakeDataTable(gvToTblFields, "ToTblFields");
                    hfEditId.Value = string.Empty;
                    txtFrmWhereClause.Text = string.Empty;
                    txtToWhereClause.Text = string.Empty;
                    //DataTable dt=new DataTable();
                    //gvKeyField.DataSource = dt;
                    //gvKeyField.DataBind();
                    if (checkTwoWay.Checked)
                    {
                        checkTwoWay.Checked = false;
                    }
                    if (checkThreeWay.Checked)
                    {
                        checkThreeWay.Checked = false;
                    }
                    if (checkFourWay.Checked)
                    {
                        checkFourWay.Checked = false;
                    }
                }
            }
            catch (Exception Ex)
            {
                obj.Write("KeyConfig-ClearAll:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
            }
        }
        protected void gvKeyField_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            string recontype = string.Empty;
            obj.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), PageName, "Key Field Configuration Binding Started");
            int rowIndex = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "EditKey")
            {
                try
                {
                    ClearAll();
                   // hfEditId.Value = gvKeyField.DataKeys[rowIndex].Values["KEYID"].ToString();
                    hfEditId.Value = gvKeyField.Rows[rowIndex].Cells[1].Text;
                    //hfEditId.Value = gvKeyField.DataKeys[rowIndex].Values["KeyId"].ToString();
                    ddlMappingEntityName.SelectedValue = gvKeyField.Rows[rowIndex].Cells[3].Text;
                    txtKeyFieldDesc.Text = gvKeyField.Rows[rowIndex].Cells[11].Text.Replace("&nbsp;", "");
                    if (rblFromTable.Items.Count > 0 && rblToTable.Items.Count > 0)
                    {
                        ListItem LiFrmTbl = new ListItem(gvKeyField.Rows[rowIndex].Cells[5].Text);
                        rblFromTable.Items.FindByText(LiFrmTbl.Text).Selected = true;
                        ListItem LiToTbl = new ListItem(gvKeyField.Rows[rowIndex].Cells[6].Text);
                        rblToTable.Items.FindByText(LiToTbl.Text).Selected = true;
                    }
                    else
                    {
                        GenerateMapTables();
                        ListItem LiFrmTbl = new ListItem(gvKeyField.Rows[rowIndex].Cells[5].Text);
                        rblFromTable.Items.FindByText(LiFrmTbl.Text).Selected = true;
                        ListItem LiToTbl = new ListItem(gvKeyField.Rows[rowIndex].Cells[6].Text);
                        rblToTable.Items.FindByText(LiToTbl.Text).Selected = true;
                    }
                    txtFrmWhereClause.Text = gvKeyField.Rows[rowIndex].Cells[9].Text.Replace("&nbsp;", "");
                    txtToWhereClause.Text = gvKeyField.Rows[rowIndex].Cells[10].Text.Replace("&nbsp;", "");
                    obj.GenerateTableFields(rblFromTable.SelectedItem.Text.Trim(), cblFromTableFields);
                    obj.GenerateTableFields(rblToTable.SelectedItem.Text.Trim(), cblToTableFields);
                    string PlainText = gvKeyField.Rows[rowIndex].Cells[13].Text;
                    deletestatus = gvKeyField.Rows[rowIndex].Cells[21].Text;
                    recontype = gvKeyField.Rows[rowIndex].Cells[22].Text;
                    if(recontype =="2")
                    {
                         checkTwoWay.Checked = true;
                    }else if(recontype =="3")
                    {
                         checkThreeWay.Checked = true;
                         checkTwoWay.Checked = true;
                    }else if(recontype =="4")
                    {
                         checkFourWay.Checked = true;
                         checkThreeWay.Checked = true;
                         checkTwoWay.Checked = true;
                    }
                   
                    Session["Deletestatus"] = deletestatus;
                    gvKeyField.EditIndex = -1;
                    FormDataTable(PlainText);
                    if (Session["MODE"].ToString() == "C")
                    {
                        ddlMappingEntityName.Enabled = false;
                        txtKeyFieldDesc.Enabled = false;
                        rblKeyFieldStatus.Enabled = false;
                        rblFromTable.Enabled = false;
                        rblToTable.Enabled = false;
                        cblFromTableFields.Enabled = false;
                        cblToTableFields.Enabled = false;
                        rbtnFromTblFields.Enabled = false;
                        rbtnToTableFields.Enabled = false;
                        ddlFooterFuncName.Enabled = false;
                        txtFooterParam1.Enabled = false;
                        txtFooterParam2.Enabled = false;
                        txtFooterParam3.Enabled = false;
                        txtFooterOrder.Enabled = false;
                        ddlFooterStatus.Enabled = false;
                        ddlToFuncName.Enabled = false;
                        txtToParam1.Enabled = false;
                        txtToParam2.Enabled = false;
                        txtToParam3.Enabled = false;
                        txtToOrder.Enabled = false;
                        ddlToStatus.Enabled = false;
                        txtFrmWhereClause.Enabled = false;
                        txtToWhereClause.Enabled = false;
                        btnSave.Text = "Authorize";
                        btnClear.Text = "Decline";                        
                        
                    }
                    else
                    {
                        //ClearAll();
                        btnSave.Text = "Update";
                    }                 
                }
                catch (Exception Ex)
                {
                    obj.Write("KeyConfig-KeyGridRowEdit:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
                }
            }
            else
            {
                try
                {
                    string key = gvKeyField.DataKeys[rowIndex].Values["KeyId"].ToString();
                    obj.QueryKeyField(Session["FinId"].ToString(), "", "", "", "", "", "", "", key, string.Empty, "Delete", "", Session["UserName"].ToString(), "", "", Session["MODE"].ToString(), ddlTxnType.SelectedItem.Text, "");
                    obj.BindGridKeyField(gvKeyField,ddlFinNames.SelectedValue);
                    ClearAll();
                    //ScriptManager.RegisterStartupScript(Page, this.GetType(), "Delete", "alert('Selected key deleted successfully');", true);
                    if (Session["MODE"].ToString() == "D")
                    {
                        lblKeyfieldVal.Text = "Selected key deleted successfully";
                    }
                    else
                    {
                        lblKeyfieldVal.Text = "KeyField Details Deleted Successfully and Waiting for Authorization...!";
                    }
                }
                catch (Exception Ex)
                {
                    obj.Write("KeyConfig-GridKeyRowEdit:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
                }
            }
            obj.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), PageName, "Key Field Configuration Binding Ended");
        }
        public string GetOriginal()
        {
            string Qry = string.Empty;
            try
            {

                DataTable dtFrm = (DataTable)Session["FromTblFields"];
                DataTable dtTo = (DataTable)Session["ToTblFields"];
                if (dtFrm != null)
                {
                    foreach (DataRow dr in dtFrm.Rows)
                    {
                        if (Qry == string.Empty)
                            Qry = dr["FieldName"].ToString() + "~" + dr["FunctionType"].ToString() + "~" + dr["Param1"].ToString() + "~" + dr["Param2"].ToString() + "~" + dr["Param3"].ToString() + "~" + dr["Order"].ToString() + "~" + dr["Status"].ToString() + "~" + dr["ParamCnt"].ToString();
                        else
                            Qry = Qry + "^" + dr["FieldName"].ToString() + "~" + dr["FunctionType"].ToString() + "~" + dr["Param1"].ToString() + "~" + dr["Param2"].ToString() + "~" + dr["Param3"].ToString() + "~" + dr["Order"].ToString() + "~" + dr["Status"].ToString() + "~" + dr["ParamCnt"].ToString();
                    }
                }
                Qry = Qry + "|";
                if (dtTo != null)
                {
                    foreach (DataRow dr in dtTo.Rows)
                    {
                        if (Qry == string.Empty)
                            Qry = dr["FieldName"].ToString() + "~" + dr["FunctionType"].ToString() + "~" + dr["Param1"].ToString() + "~" + dr["Param2"].ToString() + "~" + dr["Param3"].ToString() + "~" + dr["Order"].ToString() + "~" + dr["Status"].ToString() + "~" + dr["ParamCnt"].ToString();
                        else
                            Qry = Qry + "^" + dr["FieldName"].ToString() + "~" + dr["FunctionType"].ToString() + "~" + dr["Param1"].ToString() + "~" + dr["Param2"].ToString() + "~" + dr["Param3"].ToString() + "~" + dr["Order"].ToString() + "~" + dr["Status"].ToString() + "~" + dr["ParamCnt"].ToString();
                    }
                }
                Qry = Qry + "|";
                if (rbtnToTableFields != null)
                {
                    foreach (ListItem LiFrm in rbtnFromTblFields.Items)
                        Qry = Qry + "^" + LiFrm.Text;
                }
                Qry = Qry + "|";
                if (rbtnToTableFields != null)
                {
                    foreach (ListItem LiTo in rbtnToTableFields.Items)
                        Qry = Qry + "^" + LiTo.Text;
                }
            }
            catch (Exception Ex)
            {
                obj.Write("KeyConfig-GetOriginal:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
            }

            return Qry;
        }
        public void FormDataTable(string Content)
        {
            try
            {
                string[] SplitArr1 = Content.Split('|');
                if (SplitArr1[0] != string.Empty)
                {
                    string[] FieldChk1 = SplitArr1[0].Split('^');
                    MakeDataTable(gvFromTblFields, "FromTblFields");
                    DataTable dtFrm = (DataTable)Session["FromTblFields"];

                    foreach (string CurVal in FieldChk1)
                    {
                        if (CurVal != string.Empty)
                        {
                            string[] FieldChk2 = CurVal.Split('~');
                            DataRow dr = dtFrm.NewRow();
                            dr["FieldName"] = FieldChk2[0];
                            dr["FunctionType"] = FieldChk2[1];
                            dr["Param1"] = FieldChk2[2];
                            dr["Param2"] = FieldChk2[3];
                            dr["Param3"] = FieldChk2[4];
                            dr["Order"] = FieldChk2[5];
                            dr["Status"] = FieldChk2[6];
                            dr["ParamCnt"] = FieldChk2[7];
                            dtFrm.Rows.Add(dr);
                        }
                    }
                }
                if (SplitArr1[1] != string.Empty)
                {
                    string[] FieldChk1 = SplitArr1[1].Split('^');
                    MakeDataTable(gvToTblFields, "ToTblFields");
                    DataTable dtTo = (DataTable)Session["ToTblFields"];
                    foreach (string CurVal in FieldChk1)
                    {
                        if (CurVal != string.Empty)
                        {
                            string[] FieldChk2 = CurVal.Split('~');
                            DataRow dr = dtTo.NewRow();
                            dr["FieldName"] = FieldChk2[0];
                            dr["FunctionType"] = FieldChk2[1];
                            dr["Param1"] = FieldChk2[2];
                            dr["Param2"] = FieldChk2[3];
                            dr["Param3"] = FieldChk2[4];
                            dr["Order"] = FieldChk2[5];
                            dr["Status"] = FieldChk2[6];
                            dr["ParamCnt"] = FieldChk2[7];
                            dtTo.Rows.Add(dr);
                        }
                    }
                }
                if (SplitArr1[2] != string.Empty)
                {
                    string[] FieldChk = SplitArr1[2].Split('^');
                    foreach (string ChkVal in FieldChk)
                    {
                        if (ChkVal != string.Empty)
                        {
                            rbtnFromTblFields.Items.Add(new ListItem(ChkVal));
                            cblFromTableFields.Items.Remove(new ListItem(ChkVal));
                        }
                    }
                }

                if (SplitArr1[3] != string.Empty)
                {
                    string[] FieldChk = SplitArr1[3].Split('^');
                    foreach (string ChkVal in FieldChk)
                    {
                        if (ChkVal != string.Empty)
                        {
                            rbtnToTableFields.Items.Add(new ListItem(ChkVal));
                            cblToTableFields.Items.Remove(new ListItem(ChkVal));
                        }
                    }
                }
                if (rbtnFromTblFields != null && rbtnFromTblFields.Items.Count > 0)
                    rbtnFromTblFields.Items[0].Selected = true;
                if (rbtnToTableFields != null && rbtnToTableFields.Items.Count > 0)
                    rbtnToTableFields.Items[0].Selected = true;
                BindSpecificFromAdvancedField();
                BindSpecificToAdvancedField();
            }
            catch (Exception Ex)
            {
                obj.Write("KeyConfig-FormDataTable:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
            }

        }
        protected void gvKeyField_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (Session["MODE"].ToString() == "M")
                {
                    //e.Row.Cells[13].Visible = false;
                    //e.Row.Cells[15].Visible = false;
                    //e.Row.Cells[16].Visible = false;
                    //e.Row.Cells[18].Visible = false;
                } 
                if (Session["MODE"].ToString() == "C")
                {
                    //e.Row.Cells[22].Visible = true;
                    ImageButton imgDelete = (ImageButton)e.Row.FindControl("imgDelete");
                    imgDelete.Visible = false;
                }
                if (Session["MODE"].ToString() == "D")
                {
                    e.Row.Cells[14].Visible = true;
                    e.Row.Cells[15].Visible = true;
                    e.Row.Cells[16].Visible = true;
                    e.Row.Cells[18].Visible = true;
                    e.Row.Cells[19].Visible = true;
                    e.Row.Cells[20].Visible = true;
                }

            }
            catch (Exception Ex)
            {
                obj.Write("KeyConfig-ManRecGridRowData:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
            }
        }
        protected void ddlFinNames_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlFinNames.SelectedValue != "")
                obj.GenerateMappingEntity(ddlMappingEntityName,ddlFinNames.SelectedValue);
            //obj.BindKeyFieldTxnType(ddlTxnType, Session["FinId"].ToString(), PageName);
            objManRec.BindDevicetype(ddlTxnType, Session["FinId"].ToString(), PageName);
            obj.BindGridKeyField(gvKeyField, ddlFinNames.SelectedValue);
        }
        protected void gvKeyField_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}