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
using System.Net;
using Recon_Common;
using Recon_TaskOperations;
using System.Web.UI.HtmlControls;
using System.Collections;

namespace StarRecon
{
    public partial class Config_Database : System.Web.UI.Page
    {
        BL_Config_Database obj = new BL_Config_Database();
        SqlConnection SqlCon = new SqlConnection();
        SqlCommand SqlCmd = new SqlCommand();
        OracleConnection OraCon = new OracleConnection();
        OracleCommand OraCmd = new OracleCommand();
        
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
                DivContent.Style.Add("height", "700px");
                //FontFooter.Style.Add("top", "760px");
                //FontFooter.Style.Add("left", "500px");
                Session["MapTblFields"] = null;
                BindInputSourceType();
                BindDBId();
                BindSqlFunction(ddlFooterFuncName);
            }
        }
        private void BindDBId()
        {
            DataTable dt = obj.BindDBId(ddlsrctype.SelectedValue);
            ddldbid.DataSource = dt;
            ddldbid.DataValueField = "SOURCE_ID";
            ddldbid.DataTextField = "SOURCE_DESC";
            ddldbid.DataBind();
            ddldbid.Items.Insert(0, new ListItem("--New--", "0"));
            ddldbid.SelectedIndex = 0;
        }
        private void BindInputSourceType()
        {
            DataTable dt = obj.BindInputSourceType();
            ddlsrctype.DataSource = dt;
            ddlsrctype.DataTextField = "SOURCE_NAME";
            ddlsrctype.DataValueField = "ID";
            ddlsrctype.DataBind();
            ddlsrctype.Items.FindByText("Database").Selected = true;
        }
        private void srctable(string dbdetails, string ServerType, string SearchKey)
        {
            if (rblsrcdbtype.SelectedValue.ToString() == "SQL")
            {
                DataTable dt = obj.srctable(dbdetails, ServerType, SearchKey);
                ddlsrctable.DataSource = dt;
                ddlsrctable.DataTextField = "NAME";
                ddlsrctable.DataValueField = "NAME";
                ddlsrctable.DataBind();
                // ddlsrctable.Items.Insert(0, new ListItem("--New--", "0"));
            }
            if (rblsrcdbtype.SelectedValue.ToString() == "ORACLE")
            {
                DataTable dt = obj.Desttable(dbdetails, ServerType, SearchKey);
                ddldesttab.DataSource = dt;
                ddldesttab.DataTextField = "TNAME";
                ddldesttab.DataValueField = "TNAME";
                ddldesttab.DataBind();
                //ddldesttab.Items.Insert(0, new ListItem("--New--", "0"));
            }
        }
        private void Desttable(string dbdetails, string ServerType, string SearchKey)
        {
            if (rbldestdbtype.SelectedValue.ToString() == "SQL")
            {
                DataTable dt = obj.srctable(dbdetails, ServerType, SearchKey);
                ddlsrctable.DataSource = dt;
                ddlsrctable.DataTextField = "NAME";
                ddlsrctable.DataValueField = "NAME";
                ddlsrctable.DataBind();
                //ddlsrctable.Items.Insert(0, new ListItem("--New--", "0"));
            }
            if (rbldestdbtype.SelectedValue.ToString() == "ORACLE")
            {
                DataTable dt = obj.Desttable(dbdetails, ServerType, SearchKey);
                ddldesttab.DataSource = dt;
                ddldesttab.DataTextField = "TNAME";
                ddldesttab.DataValueField = "TNAME";
                ddldesttab.DataBind();
                //ddldesttab.Items.Insert(0, new ListItem("--New--", "0"));
            }
        }
        protected void ddldblid_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {
                if (ddldbid.SelectedItem.Text.ToString().Trim() != "--New--")
                {
                    DataSet ds = obj.Populatedbdetails(ddldbid.SelectedValue.ToString().Trim());
                    txtdbdesc.Text = ds.Tables[0].Rows[0]["SOURCE_DESC"].ToString();
                    rblsrcstatus.SelectedValue = ds.Tables[0].Rows[0]["STATUS"].ToString();

                    DataRow[] dr = ds.Tables[1].Select("DB_DIRECTION='SOURCE'");

                    rblsrcdbtype.SelectedValue = dr[0]["DB_SERVER_TYPE"].ToString();
                    txtsrcdbsername.Text = dr[0]["DB_SERVER_NAME"].ToString();
                    txtsrcdbname.Text = dr[0]["DB_NAME"].ToString();
                    dbsrcusername.Text = dr[0]["DB_UID"].ToString();
                    txtsrcdbpwd.Text = dr[0]["DB_PWD"].ToString();

                    DataRow[] drdest = ds.Tables[1].Select("DB_DIRECTION='DESTINATION'");

                    rbldestdbtype.SelectedValue = drdest[0]["DB_SERVER_TYPE"].ToString();
                    txtdestdbsername.Text = drdest[0]["DB_SERVER_NAME"].ToString();
                    txtdestdbname.Text = drdest[0]["DB_NAME"].ToString();
                    txtdestdbusername.Text = drdest[0]["DB_UID"].ToString();
                    txtdestdbpwd.Text = drdest[0]["DB_PWD"].ToString();

                    srctable(SrcDBConnectionTesting(), rblsrcdbtype.SelectedValue, "");
                    Desttable(DestDBConnectionTesting(), rbldestdbtype.SelectedValue, "");

                    ddlsrctable.ClearSelection();
                    ddldesttab.ClearSelection();
                    ddlsrctable.Items.FindByText(ds.Tables[2].Rows[0]["SOURCE_TBL"].ToString()).Selected = true;
                    ddldesttab.Items.FindByText(ds.Tables[2].Rows[0]["DEST_TBL"].ToString()).Selected = true;
                    FormDataTable(ds.Tables[2].Rows[0]["SOURCE_FIELDS_SCRIPT"].ToString());
                    DataTable dtsorcefields = obj.populatesrctablefields(SrcDBConnectionTesting(), ddlsrctable.SelectedItem.Text, rblsrcdbtype.SelectedValue, ddldbid.SelectedValue);
                    cblsrctabfields.DataSource = dtsorcefields;
                    cblsrctabfields.DataTextField = "name";
                    cblsrctabfields.DataValueField = "name";
                    cblsrctabfields.DataBind();

                    DataTable dtdestfields = obj.populateDestablefields(DestDBConnectionTesting(), ddldesttab.SelectedItem.Text, rbldestdbtype.SelectedValue, ddldbid.SelectedValue);
                    rbldesttabfields.DataSource = dtdestfields;
                    rbldesttabfields.DataTextField = "COLUMN_NAME";
                    rbldesttabfields.DataValueField = "COLUMN_NAME";
                    rbldesttabfields.DataBind();
                }
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
            finally
            {
            }
        }
        public string SrcDBConnectionTesting()
        {
            try
            {
                string dbdetails = string.Empty;
                if (rblsrcdbtype.Text == "SQL")
                {
                    dbdetails = "Server=" + txtsrcdbsername.Text.Trim() + ";User id=" + dbsrcusername.Text.Trim() + ";password=" + txtsrcdbpwd.Text.Trim() + ";database=" + txtsrcdbname.Text.Trim();
                    SqlCon.ConnectionString = dbdetails;
                    SqlCon.Open();
                    SqlCon.Close();

                }
                if (rblsrcdbtype.Text == "ORACLE")
                {
                    dbdetails = "Server=" + txtsrcdbsername.Text.Trim() + ";User ID=" + dbsrcusername.Text.Trim() + ";Password=" + txtsrcdbpwd.Text.Trim() + ";Data Source=" + txtsrcdbname.Text.Trim();
                    OraCon.ConnectionString = dbdetails;
                    OraCon.Open();
                    OraCon.Close();
                }

                return dbdetails;

            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
                //ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Source DataBase connection is not succeeded');", true);
                return "";
            }
            finally
            {

            }
        }
        public string DestDBConnectionTesting()
        {
            try
            {
                string dbdetails = string.Empty;
                if (rbldestdbtype.Text == "SQL")
                {
                    dbdetails = "Server=" + txtdestdbsername.Text.Trim() + ";User id=" + txtdestdbusername.Text.Trim() + ";password=" + txtdestdbpwd.Text.Trim() + ";database=" + txtdestdbname.Text.Trim();
                    SqlCon.ConnectionString = dbdetails;
                    SqlCon.Open();
                    SqlCon.Close();
                }
                if (rbldestdbtype.Text == "ORACLE")
                {
                    dbdetails = "Server=" + txtdestdbsername.Text.Trim() + ";User ID=" + txtdestdbusername.Text.Trim() + ";Password=" + txtdestdbpwd.Text.Trim() + ";Data Source=" + txtdestdbname.Text.Trim();
                    OraCon.ConnectionString = dbdetails;
                    OraCon.Open();
                    OraCon.Close();
                }


                return dbdetails;
            }

            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
                return "";
            }
            finally
            {

            }
        }
        protected void btnsrctest_Click(object sender, EventArgs e)
        {
            if (SrcDBConnectionTesting() != "")
            {
                srctable(SrcDBConnectionTesting(), rblsrcdbtype.SelectedValue, "");
                ViewState["srcsuccss"] = "1";
                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Source DataBase connection is succeeded');", true);
            }
            else
            {
                ViewState["srcsuccss"] = "0";
                ScriptManager.RegisterStartupScript(this, GetType(), "Informationdwdfed", "alert('Source DataBase connection is not succeeded');", true);
            }
        }
        protected void btndesttest_Click(object sender, EventArgs e)
        {
            if (DestDBConnectionTesting() != "")
            {
                Desttable(DestDBConnectionTesting(), rbldestdbtype.SelectedValue, "");
                ViewState["Dessuccss"] = "1";
                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Destination DataBase connection is succeeded');", true);
            }
            else
            {
                ViewState["Dessuccss"] = "0";
                ScriptManager.RegisterStartupScript(this, GetType(), "Informationdwdfed", "alert('Destination DataBase connection is not succeeded');", true);
            }
        }
        protected void btnsrctblsrch_Click(object sender, EventArgs e)
        {
            if ((ViewState["srcsuccss"] != null))
            {
                if ((ViewState["srcsuccss"].ToString() == "1"))
                {
                    if (rblsrcdbtype.Text == "SQL")
                    {
                        srctable(SrcDBConnectionTesting(), rblsrcdbtype.SelectedValue, txtsrcsearchtbl.Text.ToString());
                    }
                    if (rblsrcdbtype.Text == "ORACLE")
                    {
                        srctable(SrcDBConnectionTesting(), rblsrcdbtype.SelectedValue, txtsrcsearchtbl.Text.ToString());
                    }
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "Update", "alert('Source and Destination Connection is failed!!!');", true);
            }
        }
        protected void btndestabsearch_Click(object sender, EventArgs e)
        {
            if ((ViewState["Dessuccss"] != null))
            {
                if ((ViewState["Dessuccss"].ToString() == "1"))
                {
                    if (rbldestdbtype.Text == "SQL")
                    {
                        Desttable(DestDBConnectionTesting(), rbldestdbtype.SelectedValue, txtdesttabname.Text.ToString());
                    }
                    if (rbldestdbtype.Text == "ORACLE")
                    {
                        Desttable(DestDBConnectionTesting(), rbldestdbtype.SelectedValue, txtdesttabname.Text.ToString());
                    }
                }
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
                string Type = string.Empty;
                if (ddldbid.SelectedItem.Text.ToString() == "--New--")
                {
                    Type = "Insert";
                }
                if (ddldbid.SelectedItem.Text.ToString() != "--New--")
                {
                    Type = "Update";
                }
                string plainContent = string.Empty;
                string MapFuncation = GetFormedQuery(rblmapsqlfun, "MapTblFields", out plainContent);
                ShowMsg(obj.ManipulateDBConfiguration(ddlsrctype.SelectedValue.ToString().Trim(), ddldbid.SelectedValue.ToString().Trim(), txtdbdesc.Text.ToString(), rblsrcstatus.SelectedValue.ToString().Trim(), rblsrcdbtype.SelectedValue.ToString().Trim(), txtsrcdbsername.Text.ToString().Trim(), txtsrcdbname.Text.ToString().Trim(), dbsrcusername.Text.ToString().Trim(), txtsrcdbpwd.Text.ToString().Trim(), rbldestdbtype.SelectedValue.ToString().Trim(), txtdestdbsername.Text.ToString().Trim(), txtdestdbname.Text.ToString().Trim(), txtdestdbusername.Text.ToString().Trim(), txtdestdbpwd.Text.ToString().Trim(), ddlsrctable.SelectedItem.Text.ToString().Trim(), ddldesttab.SelectedValue.ToString().Trim(), MapFuncation, Type, plainContent));
                clearall();
                BindInputSourceType();
                BindDBId();
                BindSqlFunction(ddlFooterFuncName);
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
            finally
            {

            }
        }
        protected void BtnDelete_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {
                string Type = string.Empty;
                if (ddldbid.SelectedItem.Text.ToString() != "--New--")
                {
                    Type = "Delete";
                }
                ShowMsg(obj.ManipulateDBConfiguration(string.Empty, ddldbid.SelectedValue.ToString().Trim(), string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, Type, string.Empty));
                clearall();
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
            finally
            {

            }
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            clearall();
        }
        protected void btndbcancel_Click(object sender, EventArgs e)
        {
            clearall();
        }
        protected void btndbconback_Click(object sender, EventArgs e)
        {
            clearall();
        }
        protected void btnmaptabcancel_Click(object sender, EventArgs e)
        {
            clearall();
        }
        protected void BtnsqlfnCancel_Click(object sender, EventArgs e)
        {
            clearall();
        }
        protected void ddlsrctable_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dtfields = obj.PopulateSrcDestTableFields(rblsrcdbtype.SelectedValue, SrcDBConnectionTesting(), ddlsrctable.SelectedItem.Text.ToString());
            if (rblsrcdbtype.SelectedValue.ToString() == "SQL")
            {
                cblsrctabfields.DataSource = dtfields;
                cblsrctabfields.DataTextField = "name";
                cblsrctabfields.DataValueField = "Value";
                cblsrctabfields.DataBind();
            }
            if (rblsrcdbtype.SelectedValue.ToString() == "ORACLE")
            {
                cblsrctabfields.DataSource = dtfields;
                cblsrctabfields.DataTextField = "COLUMN_NAME";
                cblsrctabfields.DataValueField = "Value";
                cblsrctabfields.DataBind();
            }
        }
        protected void ddldesttab_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dtfields = obj.PopulateSrcDestTableFields(rbldestdbtype.SelectedValue, DestDBConnectionTesting(), ddldesttab.SelectedValue.ToString());
            if (rbldestdbtype.SelectedValue.ToString() == "SQL")
            {
                rbldesttabfields.DataSource = dtfields;
                rbldesttabfields.DataTextField = "name";
                rbldesttabfields.DataValueField = "Value";
                rbldesttabfields.DataBind();
            }
            if (rbldestdbtype.SelectedValue.ToString() == "ORACLE")
            {
                rbldesttabfields.DataSource = dtfields;
                rbldesttabfields.DataTextField = "COLUMN_NAME";
                rbldesttabfields.DataValueField = "Value";
                rbldesttabfields.DataBind();
            }
        }
        protected void imgAddMore_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                DataTable dt = new DataTable();
                if (Session["MapTblFields"] != null)
                {
                    dt = (DataTable)Session["MapTblFields"];
                }
                DataRow drFieldName = dt.NewRow();
                //drFieldName["FieldName"] = rbldesttabfields.SelectedItem.Text;
                drFieldName["FieldName"] = rblmapsqlfun.SelectedItem.Text;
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
                ShowMsg(Ex.Message);
                //obj.WriteLog("AutoKeyConfig-AddAdvancedFrmTblEvent:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
            }
        }
        protected void rblmapsqlfun_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                BindSpecificFromAdvancedField();
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
                //obj.WriteLog("AutoKeyConfig-radioAdvancedFrmTblEvent:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
            }
        }
        public void BindSpecificFromAdvancedField()
        {
            try
            {
                ddlFooterFuncName.Enabled = true;
                txtFooterOrder.Enabled = true;
                ddlFooterStatus.Enabled = true;
                spanFieldName.InnerHtml = "<b> for (" + rblmapsqlfun.SelectedItem.Text + ")</b>";
                if (Session["MapTblFields"] == null)
                    MakeDataTable(gvFromTblFields, "MapTblFields");
                else
                {
                    DataTable dt = new DataTable();
                    dt = (DataTable)Session["MapTblFields"];
                    DataTable table = dt;
                    if (table.Rows.Count > 0)
                    {
                        table.DefaultView.RowFilter = "FieldName = '" + rblmapsqlfun.SelectedItem.Text + "'";
                        table = table.DefaultView.ToTable();
                    }
                    gvFromTblFields.DataSource = table;
                    gvFromTblFields.DataBind();
                }
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
                //obj.WriteLog("KeyConfig-BindSpecificFromAdvancedField:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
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
                ShowMsg(Ex.Message);
                //obj.WriteLog("KeyConfig-MakeDataTable:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
            }
        }
        public string GetFormedQuery(RadioButtonList rbtnList, string TblSession, out string PlainText)
        {
            string Qry = string.Empty;
            string PlainScript = string.Empty;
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
                                if (PlainScript != string.Empty)
                                    PlainScript = PlainScript + "~" + dr["FieldName"].ToString() + "^" + dr["FunctionType"].ToString() + "^" + dr["Param1"].ToString() + "^" + dr["Param2"].ToString() + "^" + dr["Param3"].ToString() + "^" + dr["Order"].ToString() + "^" + dr["Status"].ToString() + "^" + dr["ParamCnt"].ToString();
                                else
                                    PlainScript = dr["FieldName"].ToString() + "^" + dr["FunctionType"].ToString() + "^" + dr["Param1"].ToString() + "^" + dr["Param2"].ToString() + "^" + dr["Param3"].ToString() + "^" + dr["Order"].ToString() + "^" + dr["Status"].ToString() + "^" + dr["ParamCnt"].ToString();
                            }
                            if (Qry == string.Empty)
                                Qry = InnerQuery + "~" + FieldsArray[i].Substring(0, FieldsArray[i].LastIndexOf('-')).Trim();
                            else
                                Qry = Qry + "|" + InnerQuery + "~" + FieldsArray[i].Substring(0, FieldsArray[i].LastIndexOf('-')).Trim();
                        }
                        else
                        {
                            if (Qry == string.Empty)
                                Qry = FieldsArray[i].Substring(0, FieldsArray[i].LastIndexOf('-')).Trim() + "~" + FieldsArray[i].Substring(FieldsArray[i].LastIndexOf('-') + 1).Trim();
                            else
                                Qry = Qry + "|" + FieldsArray[i].Substring(0, FieldsArray[i].LastIndexOf('-')).Trim() + "~" + FieldsArray[i].Substring(FieldsArray[i].LastIndexOf('-') + 1).Trim();
                        }
                    }



                }
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
                //obj.WriteLog("KeyConfig-GetFormedQuery:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
            }
            PlainText = PlainScript;
            return Qry;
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
                //obj.WriteLog("KeyConfig-BindSqlFunction:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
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
                ShowMsg(Ex.Message);
                //obj.WriteLog("AutoKeyConfig-AdvancedFrmTblGridRowDataEvent:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
            }
        }
        protected void gvFromTblFields_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                int key = Convert.ToInt32(gvFromTblFields.DataKeys[e.RowIndex].Values["ID"].ToString());
                DeleteGridRow(key, "MapTblFields", gvFromTblFields);
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
                // obj.WriteLog("AutoKeyConfig-AdvancedFrmTblGridDeleteEvent:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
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
                // obj.WriteLog("KeyConfig-DeleteGridRow:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
            }
        }
        protected void gvFromTblFields_RowEditing(object sender, GridViewEditEventArgs e)
        {
            try
            {
                int key = Convert.ToInt32(gvFromTblFields.DataKeys[e.NewEditIndex].Values["ID"].ToString());
                DataTable dt = (DataTable)Session["MapTblFields"];
                DataRow[] dr = dt.Select("ID=" + key);
                gvFromTblFields.EditIndex = e.NewEditIndex;
                BindFromTblGrid(gvFromTblFields, "MapTblFields");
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
                ShowMsg(Ex.Message);
                //obj.WriteLog("AutoKeyConfig-AdvancedFrmTblGridEditEvent:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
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
                //obj.WriteLog("KeyConfig-BindFromTblGrid:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
            }
        }
        protected void gvFromTblFields_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                int key = Convert.ToInt32(gvFromTblFields.DataKeys[e.RowIndex].Values["ID"].ToString());
                DataTable dt = new DataTable();
                if (Session["MapTblFields"] != null)
                    dt = (DataTable)Session["MapTblFields"];
                DropDownList ddlFuncName = (DropDownList)gvFromTblFields.Rows[e.RowIndex].FindControl("ddlFuncName");
                TextBox txtParam1 = (TextBox)gvFromTblFields.Rows[e.RowIndex].FindControl("txtParam1");
                TextBox txtParam2 = (TextBox)gvFromTblFields.Rows[e.RowIndex].FindControl("txtParam2");
                TextBox txtParam3 = (TextBox)gvFromTblFields.Rows[e.RowIndex].FindControl("txtParam3");
                TextBox txtOrder = (TextBox)gvFromTblFields.Rows[e.RowIndex].FindControl("txtOrder");
                DropDownList ddlStatus = (DropDownList)gvFromTblFields.Rows[e.RowIndex].FindControl("ddlStatus");
                DataRow[] drFieldName = dt.Select("ID=" + key);
                if (drFieldName != null)
                {
                    drFieldName[0]["FieldName"] = rblmapsqlfun.SelectedItem.Text;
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
                ShowMsg(Ex.Message);
                //obj.WriteLog("AutoKeyConfig-AdvancedFrmTblGridUpdateEvent:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
            }

        }
        protected void gvFromTblFields_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            try
            {
                gvFromTblFields.EditIndex = -1;
                BindFromTblGrid(gvFromTblFields, "MapTblFields");
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
                //obj.WriteLog("AutoKeyConfig-AdvancedFrmTblGridCancelEvent:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
            }
        }
        protected void BtnMapBack_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                if (rblMapFields.Items.Count > 0)
                {
                    for (int i = rblMapFields.Items.Count - 1; i >= 0; i--)
                    {
                        if (rblMapFields.Items[i].Selected)
                        {
                            string[] Arr = rblMapFields.Items[i].Text.Split('-');
                            rbldesttabfields.Items.Add(new ListItem(Arr[1], Arr[1]));
                            rblMapFields.Items.RemoveAt(i);
                            rblmapsqlfun.Items.RemoveAt(i);
                        }
                    }
                }
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
            sortListBox();
        }
        protected void btnMapForward_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                if (cblsrctabfields.Items.Count > 0 && rbldesttabfields.Items.Count > 0)
                {
                    string From = string.Empty;
                    string To = string.Empty;
                    foreach (ListItem Li in cblsrctabfields.Items)
                    {
                        if (Li.Selected == true)
                        {
                            if (From != string.Empty)
                                From = From + "+" + Li.Text;
                            else
                                From = Li.Text;
                        }
                    }
                    foreach (ListItem Li in rbldesttabfields.Items)
                    {
                        if (Li.Selected == true)
                        {
                            To = Li.Text;
                        }
                    }
                    if (From != string.Empty && To != string.Empty)
                    {
                        rblMapFields.Items.Add(new ListItem(From + " - " + To, From + " - " + To));
                        rblmapsqlfun.Items.Add(new ListItem(From + " - " + To, From + " - " + To));
                    }
                    for (int i = rbldesttabfields.Items.Count - 1; i >= 0; i--)
                    {
                        if (rbldesttabfields.Items[i].Selected)
                            rbldesttabfields.Items.RemoveAt(i);
                    }
                }
                cblsrctabfields.ClearSelection();
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
            // sortListBox();
        }
        public void sortListBox()
        {
            SortedList lListItems = new SortedList();

            //add listbox items to SortedList 
            foreach (ListItem lItem in cblsrctabfields.Items)
            {
                lListItems.Add(lItem.Value, lItem);
            }

            //clear list box
            cblsrctabfields.Items.Clear();

            //add sorted items to listbox
            for (int i = 0; i < lListItems.Count; i++)
            {
                cblsrctabfields.Items.Add((ListItem)lListItems[lListItems.GetKey(i)]);
            }
        }
        private void ShowMsg(string Msg)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
        }
        public void clearall()
        {
            ddldbid.SelectedIndex = 0;
            txtdbdesc.Text = "";

            rblsrcdbtype.SelectedValue = "SQL";
            rblsrcdbtype.SelectedValue = "ORACLE";
            txtsrcdbsername.Text = "";
            txtsrcdbname.Text = "";
            dbsrcusername.Text = "";
            txtsrcdbpwd.Text = "";

            rbldestdbtype.SelectedValue = "SQL";
            rbldestdbtype.SelectedValue = "ORACLE";
            txtdestdbsername.Text = "";
            txtdestdbname.Text = "";
            txtdestdbusername.Text = "";
            txtdestdbpwd.Text = "";

            txtsrcsearchtbl.Text = "";
            txtdesttabname.Text = "";
            ddlsrctable.ClearSelection();
            ddldesttab.ClearSelection();
            ddlsrctable.Items.Clear();
            ddldesttab.Items.Clear();
            cblsrctabfields.Items.Clear();
            rbldesttabfields.Items.Clear();
            rblMapFields.Items.Clear();
            rblmapsqlfun.Items.Clear();
            Session["MapTblFields"] = null;
            gvFromTblFields.DataSource = null;
            gvFromTblFields.DataBind();
            cblsrctabfields.DataTextField = "";
            rbldesttabfields.DataTextField = "";
            rblMapFields.DataTextField = "";
            rblmapsqlfun.DataTextField = "";
        }
        public void FormDataTable(string Content)
        {
            try
            {
                string[] SplitArr1 = Content.Split('~');
                MakeDataTable(gvFromTblFields, "MapTblFields");
                DataTable dtFrm = (DataTable)Session["MapTblFields"];
                foreach (string Val in SplitArr1)
                {
                    string[] FieldChk1 = Val.Split('^');

                    DataRow dr = dtFrm.NewRow();
                    dr["FieldName"] = FieldChk1[0];
                    dr["FunctionType"] = FieldChk1[1];
                    dr["Param1"] = FieldChk1[2];
                    dr["Param2"] = FieldChk1[3];
                    dr["Param3"] = FieldChk1[4];
                    dr["Order"] = FieldChk1[5];
                    dr["Status"] = FieldChk1[6];
                    dr["ParamCnt"] = FieldChk1[7];
                    dtFrm.Rows.Add(dr);
                    rblMapFields.Items.Add(FieldChk1[0]);
                    rblmapsqlfun.Items.Add(FieldChk1[0]);
                }
                Session["MapTblFields"] = dtFrm;
                BindSpecificFromAdvancedField();
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }
    }
}