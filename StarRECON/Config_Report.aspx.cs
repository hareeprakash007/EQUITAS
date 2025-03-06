using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections;
using System.Data.SqlClient;
using System.Data;
using System.Xml;
using System.Text;
using System.IO;
using Recon_Configuration;
using System.Text.RegularExpressions;

namespace StarRecon
{
    public partial class Config_Report : System.Web.UI.Page
    {
        BL_Config_Report ObjReport = new BL_Config_Report();
        private string Screen_Name = "Report Configuration";
        static Boolean AlreadyExists = false;
        string FinID = string.Empty;
        string table = string.Empty;
        string query = string.Empty;
        string ReportName = string.Empty;
        string SQLquery = string.Empty;
        //TextBox txtBox;
        //int cntFields = 0;
        //int cnt = 0;

        ArrayList AlaiseAllField = new ArrayList();
        ArrayList AlaiseAllValue = new ArrayList();


        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            FinID = Session["FinID"].ToString();
            //string subjectString = "1810221022C102789,57NMSCSET CLG 22-10-20";
            //string finalvalue = Regex.Replace(subjectString, "[A-Za-z ]", "");
            ////string resultString = Regex.Match(subjectString, @"[0-9]+(,[0-9]+)*,?").Value;
            //string suren = finalvalue;
            try
            {
                ObjReport.Write("GroupConfig:- Configuration screen Opened", Session["LogFileName"].ToString());
                if (!IsPostBack)
                {
                    txtReportName.Style.Add("text-transform", "uppercase");
                    DisableControls();
                    MakeDataTableSQLCondition(grvSQLcondition, "SQLCon");
                    MakeDataTableGROUPCondition(grvgroupconfig, "GroupCon");
                    clearAll();
                    ObjReport.Write("Report Configuration Screen", Session["LogFileName"].ToString());
                    ObjReport.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Report Configuration", "Report Configuration Screen");
                    table = "";
                    ObjReport.BindGroupName(Session["FinID"].ToString(), ddlGroupName);
                    ObjReport.BindTableName(rblTableName, Screen_Name);
                    txtReportName.ReadOnly = true;//Lock
                    ddlFileName.Enabled = false;
                    txtReportDesc.ReadOnly = true;
                    ddlGroupName.Enabled = false;
                    rblReportStatus.Enabled = false;
                    rblTableName.Enabled = false;
                   // ViewState["AlaiseName"] = string.Empty;

                    btnNew.Visible = true;
                    btnCancel.Visible = true;
                    btnEdit.Visible = false;
                    btnSave.Visible = false;
                    btnProToNxt.Visible = false;
                    btnDelete.Visible = false;

                    //For Report Details Configuration
                    ObjReport.BindReportName(ddlReportName, Screen_Name);
                    ObjReport.GridPopulation(grvReportConfig, Session["FinID"].ToString());

                    ddlReports.Enabled = true;
                    ddlheaderflag.Enabled = true;
                    ddlfooterflag.Enabled = true;
                    ddldateflag.Enabled = true;
                    ddlauthor.Enabled = true;

                    txtheadertext.Enabled = false;
                    txtfootertext.Enabled = false;
                    ddldateformat.Enabled = false;
                    txtauthname.Enabled = false;

                    btnSavRDC.Visible = true;
                    btnProToNtRDC.Visible = false;
                    btndelRDC.Visible = false;
                    btncanRDC.Visible = true;
                    btnswap.Visible = false;
                    btnUP.Visible = false;
                    btnDOWN.Visible = false;

                    //For SQL Condition Configuration
                    ObjReport.BindReportName(ddlReports, Screen_Name);

                    DDLRptname.Enabled = true;
                    imgSqlUpdate.Visible = false;
                    imggrpbtnUpdate.Visible = false;

                    btnNewSQL.Visible = false;
                    btnEditSQL.Visible = false;
                    btnSaveSQL.Visible = true;
                    BtnProToNtSQL.Visible = true;
                    btnDeleteSQL.Visible = false;
                    btnCancelSQL.Visible = true;

                    //For Report Header Configuration
                   // btnheadPTN.Visible = false;
                   // BtnheadSav.Visible = true;
                   // ddlrptxml.Enabled = true;
                    ObjReport.BindReportName(DDLRptname, Screen_Name);
                  //  BtnheadDte.Visible = false;

                    //For Report-SQL Configuration
                    ddlReportName.Enabled = true;
                    ObjReport.BindReportName(ddlReportName, Screen_Name);

                    btnNewRS.Visible = false;
                    btnEditRS.Visible = false;
                    btnSaveRS.Visible = true;
                    btnDeleteRS.Visible = false;
                }
                grvReportConfig.DataBind();
            }

            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    ObjReport.Write("GroupConfig:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }
        protected void ddlReports_Selected(object sender, EventArgs e)
        {
            if (ddlReports.SelectedValue == "--Select--")
            {
                ddlheaderflag.Items.Clear();
                ddlfooterflag.Items.Clear();
                ddldateflag.Items.Clear();
                ddlauthor.Items.Clear();
                ddlheaderflag.Enabled = false;
                ddlfooterflag.Enabled = false;
                ddldateflag.Enabled = false;
                ddlauthor.Enabled = false;
            }

            else
            {
                ddlheaderflag.Enabled = true;
                ddlfooterflag.Enabled = true;
                ddldateflag.Enabled = true;
                ddlauthor.Enabled = true;
            }
            cblselectfields.ClearSelection();
            rblalias.ClearSelection();
            cblselectfields.Items.Clear();
            rblalias.Items.Clear();

            table = ObjReport.ddlrportnamechange(ddlReports.SelectedItem.Text, Screen_Name);
            ObjReport.BindTblField(cbtablefield, table, Screen_Name);
            sortListBox();

            checkreportdetails();
        }

        protected void DDLRptname_SelectedIndexChanged(object sender, EventArgs e)
        {
            table = ObjReport.ddlrportnamechange(DDLRptname.SelectedItem.Text, Screen_Name);
            ObjReport.BindTblField(ddlcondifields, table, Screen_Name);
            sortListBox();
            Session["SQLCon"] = ObjReport.gridSQLCondition(DDLRptname.SelectedItem.Value).Tables[0];
            Session["GroupCon"] = ObjReport.gridGroupCondition(DDLRptname.SelectedItem.Value).Tables[0] ;
            grvSQLcondition.DataSource = (DataTable)Session["SQLCon"];
            grvgroupconfig.DataSource = (DataTable)Session["GroupCon"];
            grvSQLcondition.DataBind();
            grvgroupconfig.DataBind();
            //grvSQLConfig.Visible = true;
            //ddlarithmatic.Enabled = false;
            //ddlcondifields.Enabled = false;
            //ddlcondioperator.Enabled = false;
            //ddldefault.Enabled = false;
            //ddlstatus.Enabled = false;
        }
        protected void ddlheaderflag_Selected(object sender, EventArgs e)
        {
            if ((ddlheaderflag.SelectedValue == "--Select--") || (ddlheaderflag.SelectedValue == "NO"))
            {
                txtheadertext.Enabled = false;
            }
            else
            {
                txtheadertext.Enabled = true;
            }
        }
        protected void ddlfooterflag_Selected(object sender, EventArgs e)
        {
            if ((ddlfooterflag.SelectedValue == "--Select--") || (ddlfooterflag.SelectedValue == "NO"))
            {
                txtfootertext.Enabled = false;
            }
            else
            {
                txtfootertext.Enabled = true;
            }
        }
        protected void ddldateflag_Selected(object sender, EventArgs e)
        {
            if ((ddldateflag.SelectedValue == "--Select--") || (ddldateflag.SelectedValue == "NO"))
            {
                ddldateformat.Enabled = false;
            }
            else
            {
                ddldateformat.Enabled = true;
            }
        }
        protected void ddlauthor_Selected(object sender, EventArgs e)
        {
            if ((ddlauthor.SelectedValue == "None") || (ddlauthor.SelectedValue == "--Select--"))
            {
                txtauthname.Enabled = false;
            }
            else
            {
                txtauthname.Enabled = true;
            }
        }
        private void checkreportdetails()
        {
            try
            {

                AlreadyExists = false;
                //  ObjReport.Write("Open Recon connection,", Session["LogFileName"].ToString());
                //SqlDataReader fetchdate = ObjReport.CheckBoxCheeckingFields(ddlReports.SelectedValue, Screen_Name);
                DataSet ds = ObjReport.CheckBoxCheeckingFields(ddlReports.SelectedValue, Screen_Name);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    //while (fetchdate.Read())
                    //{
                        txtheadertext.Enabled = true;
                        txtfootertext.Enabled = true;
                        ddldateformat.Enabled = true;
                        txtauthname.Enabled = true;
                        cbtablefield.Visible = true;
                        cblselectfields.Visible = true;
                        rblalias.Visible = true;
                        AlreadyExists = true;
                        ddlheaderflag.Text = ds.Tables[0].Rows[0]["HEADER_FLAG"].ToString();
                        txtheadertext.Text = ds.Tables[0].Rows[0]["HEADER_TEXT"].ToString();
                        ddlfooterflag.Text = ds.Tables[0].Rows[0]["FOOTER_FLAG"].ToString();
                        txtfootertext.Text = ds.Tables[0].Rows[0]["FOOTER_TEXT"].ToString();
                        ddldateflag.Text = ds.Tables[0].Rows[0]["DATE_FLAG"].ToString();
                        ddldateformat.Text = ds.Tables[0].Rows[0]["DATE_FORMAT"].ToString();
                        ddlauthor.Text =ds.Tables[0].Rows[0]["AUTH_FLAG"].ToString();
                        txtauthname.Text = ds.Tables[0].Rows[0]["AUTH_NAME"].ToString();
                        string[] spl = ds.Tables[0].Rows[0]["TABLE_FIELDS"].ToString().Split(new char[] { '|' }, StringSplitOptions.RemoveEmptyEntries);
                    //fetchdate[9].ToString().Split(new char[] { '|' }, StringSplitOptions.RemoveEmptyEntries);
                        for (int check = 0; check < cbtablefield.Items.Count; check++)
                        {
                            for (int j = 0; j < spl.Length; j++)
                            {
                                if (cbtablefield.Items[check].Text == spl[j].ToString())
                                {
                                    cbtablefield.Items[check].Selected = true;
                                }
                            }
                        }

                        for (int check = 0; check < cbtablefield.Items.Count; check++)
                        {

                            if (cbtablefield.Items[check].Selected == true)
                            {
                                cblselectfields.Items.Add(cbtablefield.Items[check]);
                                rblalias.Items.Add(cbtablefield.Items[check]);
                                cbtablefield.Items.Remove(cbtablefield.Items[check]);
                                check--;
                            }
                        }

                        btnswap.Visible = true;
                        btnUP.Visible = true;
                        btnDOWN.Visible = true;
                    }
            
                    if (AlreadyExists == false)
                    {
                        ddlheaderflag.SelectedIndex = -1;
                        ddlfooterflag.SelectedIndex = -1;
                        ddlauthor.SelectedIndex = -1;

                        txtheadertext.Text = "";
                        txtfootertext.Text = "";
                        ddldateflag.SelectedIndex = -1;
                        ddldateformat.SelectedIndex = -1;
                        txtauthname.Text = "";
                        cblselectfields.Items.Clear();
                        rblalias.Items.Clear();

                        rblalias.Visible = true;
                        txtheadertext.Enabled = false;
                        txtfootertext.Enabled = false;
                        ddldateformat.Enabled = false;
                        txtauthname.Enabled = false;

                        cbtablefield.Visible = true;
                        btnswap.Visible = false;
                        btnUP.Visible = false;
                        btnDOWN.Visible = false;
                    }

                    cblselectfields.ClearSelection();
                    rblalias.ClearSelection();
                }
           // }

            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
                //  ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + msgConfig.GetXMLValues("ERR_MSG_1") + "');", true);
            }
        }
        private void ShowMsg(string Msg)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
        }
        protected void btnSwap_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < cbtablefield.Items.Count; i++)
            {
                if (cbtablefield.Items[i].Selected == true)
                {
                    cblselectfields.Items.Add(new ListItem(cbtablefield.Items[i].Text.ToString().Trim(), cbtablefield.Items[i].Value.ToString().Trim()));
                    rblalias.Items.Add(new ListItem(cbtablefield.Items[i].Text.ToString().Trim(), cbtablefield.Items[i].Value.ToString().Trim()));

                }
            }

            for (int i = cbtablefield.Items.Count - 1; i >= 0; i--)
            {
                if (cbtablefield.Items[i].Selected == true)
                {
                    cbtablefield.Items.Remove(cbtablefield.Items[i]);
                }
            }

            for (int i = 0; i < cblselectfields.Items.Count; i++)
            {
                if (cblselectfields.Items[i].Selected == true)
                {
                    cbtablefield.Items.Add(new ListItem(cblselectfields.Items[i].Text.ToString().Trim(), cblselectfields.Items[i].Value.ToString().Trim()));

                }
            }

            for (int i = cblselectfields.Items.Count - 1; i >= 0; i--)
            {
                if (cblselectfields.Items[i].Selected == true)
                {
                    cblselectfields.Items.Remove(cblselectfields.Items[i]);
                    rblalias.Items.Remove(rblalias.Items[i]);
                }
            }

            sortListBox();
        }
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < cbtablefield.Items.Count; i++)
            {
                if (cbtablefield.Items[i].Selected == true)
                {
                    cblselectfields.Items.Add(new ListItem(cbtablefield.Items[i].Text.ToString().Trim(), cbtablefield.Items[i].Value.ToString().Trim()));
                    rblalias.Items.Add(new ListItem(cbtablefield.Items[i].Text.ToString().Trim(), cbtablefield.Items[i].Value.ToString().Trim()));
                }
            }
            for (int i = cbtablefield.Items.Count - 1; i >= 0; i--)
            {
                if (cbtablefield.Items[i].Selected == true)
                {
                    cbtablefield.Items.Remove(cbtablefield.Items[i]);
                }
            }

            cblselectfields.Visible = true;
        }
        protected void btnRemove_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < cblselectfields.Items.Count; i++)
            {
                if (cblselectfields.Items[i].Selected == true)
                {
                    cbtablefield.Items.Add(new ListItem(cblselectfields.Items[i].Text.ToString().Trim(), cblselectfields.Items[i].Value.ToString().Trim()));
                }
            }

            for (int i = cblselectfields.Items.Count - 1; i >= 0; i--)
            {
                if (cblselectfields.Items[i].Selected == true)
                {
                    cblselectfields.Items.Remove(cblselectfields.Items[i]);
                    rblalias.Items.Remove(rblalias.Items[i]);
                }
            }
            sortListBox();
        }
        protected void btnUP_Click(object sender, EventArgs e)
        {
            Boolean Flag1;
            Boolean Flag2;

            int i = cblselectfields.SelectedIndex;
            string selectItems = cblselectfields.SelectedItem.Text;

            Flag1 = cblselectfields.Items[i].Selected;

            if (cblselectfields.SelectedIndex == 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Cant move to UP');", true);
            }

            else
            {
                int j = cblselectfields.SelectedIndex - 1;
                string ChangeItems = cblselectfields.Items[j].Text;
                Flag2 = cblselectfields.Items[j].Selected;

                cblselectfields.Items[j].Text = selectItems;
                cblselectfields.Items[i].Text = ChangeItems;
                cblselectfields.Items[j].Selected = Flag1;
                cblselectfields.Items[i].Selected = Flag2;

                rblalias.Items[j].Text = selectItems;
                rblalias.Items[i].Text = ChangeItems;
            }
        }
        protected void btnDown_Click(object sender, EventArgs e)
        {
            Boolean Flag1;
            Boolean Flag2;

            int i = cblselectfields.SelectedIndex;
            string selectItems = cblselectfields.SelectedItem.Text;
            Flag1 = cblselectfields.Items[i].Selected;


            int j = cblselectfields.SelectedIndex + 1;
            if (cblselectfields.Items.Count <= j)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Cant move to Down');", true);
            }
            else
            {
                string ChangeItems = cblselectfields.Items[j].Text;
                Flag2 = cblselectfields.Items[j].Selected;

                cblselectfields.Items[j].Text = selectItems;
                cblselectfields.Items[i].Text = ChangeItems;
                cblselectfields.Items[j].Selected = Flag1;
                cblselectfields.Items[i].Selected = Flag2;

                rblalias.Items[j].Text = selectItems;
                rblalias.Items[i].Text = ChangeItems;
            }
        }
        protected void btnBack_Click(object sender, EventArgs e)
        {

            if (ajaxTabContainer.ActiveTabIndex == 1)
            {
                ajaxTabContainer.ActiveTabIndex = 0;
                //clearAll();
            }
            else if (ajaxTabContainer.ActiveTabIndex == 2)
            {
                ajaxTabContainer.ActiveTabIndex = 1;
                if (!string.IsNullOrEmpty(txtReportName.Text))
                {
                    ddlReports.SelectedItem.Text = txtReportName.Text;
                    ddlReports_Selected(this, EventArgs.Empty);
                }     
                //clearAll();
            }
            else if (ajaxTabContainer.ActiveTabIndex == 3)
            {
                ajaxTabContainer.ActiveTabIndex = 2;
               // clearAll();
            }
            //else if (ajaxTabContainer.ActiveTabIndex == 4)
            //{
            //    ajaxTabContainer.ActiveTabIndex = 3;
            //    clearAll();
            //}

        }
        public void sortListBox()
        {
            SortedList lListItems = new SortedList();

            //add listbox items to SortedList 
            foreach (ListItem lItem in cbtablefield.Items)
            {
                lListItems.Add(lItem.Value, lItem);
            }

            //clear list box
            cbtablefield.Items.Clear();

            //add sorted items to listbox
            for (int i = 0; i < lListItems.Count; i++)
            {
                cbtablefield.Items.Add((ListItem)lListItems[lListItems.GetKey(i)]);
            }

        }
        protected void btnNew_Click(object sender, EventArgs e)
        {
            int Save_Flag = 0;

            ViewState["Save_Flag"] = "";

            clearAll();

            ObjReport.Write("Call the Function clearAll(),", Session["LogFileName"].ToString());

            unlockTextBoxes();
            ObjReport.Write("Call the Function unlockTextBoxes(),", Session["LogFileName"].ToString());
            ddlFileName.Text = "MemberPending.rpt";
            if (ajaxTabContainer.ActiveTabIndex == 0)
            {
                txtReportName.Focus();
                txtReportName.Enabled = true;              
                ddlFileName.Visible = true;
                ddlFileName.Enabled = false;
                grvReportConfig.Enabled = btnNew.Visible = btnEdit.Visible = btnDelete.Visible = false;
                btnSave.Visible = true;

            }

            if (ajaxTabContainer.ActiveTabIndex == 2)
            {
                btnNewSQL.Visible = btnEditSQL.Visible = btnDeleteSQL.Visible = false;
                btnSaveSQL.Visible = btnCancelSQL.Visible = true;
                ddlarithmatic.Enabled = true;
                ddlcondifields.Enabled = true;
                ddlcondioperator.Enabled = true;
                ddldefault.Enabled = true;
                ddlstatus.Enabled = true;
            }

            Save_Flag = 1;
            ViewState["Save_Flag"] = Save_Flag;
        }
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            //int Save_Flag = 2;

            //ViewState["Save_Flag"] = "";

            //unlockTextBoxes();
            //ObjReport.Write("Call the Function unlockTextBoxes(),", Session["LogFileName"].ToString());

            //if (ajaxTabContainer.ActiveTabIndex  == 0)
            //{
            //    txtReportName.Enabled = grvReportConfig.Enabled = btnNew.Visible = btnDelete.Visible = btnEdit.Visible = false;
            //    btnSave.Visible = true;
            //}
            //if (ajaxTabContainer.ActiveTabIndex  == 2)
            //{
            //    btnNewSQL.Visible = btnDeleteSQL.Visible = btnEditSQL.Visible = false;
            //    btnSaveSQL.Visible = true;
            //    DDLRptname.Enabled = false;
            //    ddlarithmatic.Enabled = true;
            //    ddlcondioperator.Enabled = true;
            //    ddlcondifields.Enabled = true;
            //    ddldefault.Enabled = true;
            //    ddlstatus.Enabled = true;
            //}

            //if (ajaxTabContainer.ActiveTabIndex  == 4)
            //{
            //    btnNewRS.Visible = btnDeleteRS.Visible = btnEditRS.Visible = false;
            //    btnSaveRS.Visible = true;
            //    divButtonRptSQL.Style.Add("left", "30px");
            //}

            //Save_Flag = 2;
            //ViewState["Save_Flag"] = Save_Flag;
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
            string checkReportName = string.Empty;
            string status = string.Empty;
            string tableName = string.Empty;
            string reportName = string.Empty;
            string reportFileName = string.Empty;
            string reportID = string.Empty;
            string Report_ID = string.Empty;
            string Sql_ID = string.Empty;
            string getReportName = string.Empty;
            string Reportfields = string.Empty;
            string TabName = string.Empty;
            string RPTID = string.Empty;
            string aliasname = string.Empty;
            string TableFields = string.Empty;

            try
            {
                string Msg = string.Empty;
                btnProToNxt.Visible = false;
                btnProToNtRDC.Visible = false;
               // btnheadPTN.Visible = false;
                //OPEN CONNECTION 

                ObjReport.Write("Open Recon connection,", Session["LogFileName"].ToString());

                if (ajaxTabContainer.ActiveTabIndex == 0)
                {
                    //FOR TABLE NAME COLLECTION
                    for (int rblTableNameCnt = 0; rblTableNameCnt < rblTableName.Items.Count; rblTableNameCnt++)
                    {
                        if (rblTableName.Items[rblTableNameCnt].Selected == true)
                        {
                            tableName = tableName + "," + rblTableName.Items[rblTableNameCnt].Text.Trim().ToUpper();
                        }
                    }
                    if (string.IsNullOrEmpty(tableName))
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please select one table name...!');", true);
                    }
                    else
                    {
                        tableName = tableName.Remove(0, 1);
                        Save_Flag = Convert.ToInt32(ViewState["Save_Flag"].ToString());
                    }

                    if (Save_Flag == 1)
                    {
                        //TO CHECK REPORT NAME,FILE NAME IS ALREADY OCCUR
                        if (ObjReport.ValidateReportName(txtReportName.Text, Screen_Name) == false)
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Report Name Already Exist...!');", true);
                            txtReportName.Focus();
                            return;
                        }

                        //TO INSERT THE NEW REPORT IN RECON_REPORTS TABLE
                        Msg = ObjReport.ManipulateReportName_Config(Session["FinID"].ToString(), "", txtReportName.Text, txtReportDesc.Text, ddlFileName.Text, rblReportStatus.SelectedValue, ddlGroupName.SelectedValue, rblTableName.SelectedItem.Text, "Insert");

                        ObjReport.Write("Call the Function '" + Msg + "',", Session["LogFileName"].ToString());
                        ObjReport.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Report Configuration", "Report Info Inserted Successfully");

                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + Msg + "...!');", true);
                        ObjReport.GridPopulation(grvReportConfig, Session["FinID"].ToString());

                    }

                    if (Save_Flag == 2)
                    {
                        reportName = ViewState["reportName"].ToString();
                        reportFileName = ViewState["fileName"].ToString();
                        reportID = ViewState["reportID"].ToString();

                        //TO UPDATE THE EXISTING REPORT IN RECON_REPORTS TABLE
                        Msg = ObjReport.ManipulateReportName_Config(Session["FinID"].ToString(), "", txtReportName.Text, txtReportDesc.Text, ddlFileName.Text, rblReportStatus.SelectedValue, ddlGroupName.SelectedValue, rblTableName.SelectedItem.Text, "Update");
                        ObjReport.Write("Call the Function '" + Msg + "',", Session["LogFileName"].ToString());
                        ObjReport.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Report Configuration", "Report Info Updated Successfully");
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + Msg + "...!');", true);
                 
                    grvReportConfig.Enabled = true;
                    ObjReport.GridPopulation(grvReportConfig, Session["FinID"].ToString());

                    //BIND THE VALUES TO THE GRID            
                    Session["DYNAMIC_REPORTNAME"] = txtReportName.Text;
                    clearAll();
                    ObjReport.BindReportName(ddlReports, Screen_Name);
                    ddlReports.DataBind();
                    ddlReports.SelectedItem.Text = Session["DYNAMIC_REPORTNAME"].ToString();
                    ReportMapTables();
                    checkreportdetails();
                    btnProToNxt.Visible = true;
                    btnSave.Visible = false;
                    }
                }


                if (ajaxTabContainer.ActiveTabIndex == 1)
                {
                    Save_Flag = 1;


                    if (Save_Flag == 1)
                    {
                        ViewState["Save_Flag"] = Save_Flag;
                        string Fields = "";
                        string AlaiseFields = "";

                        for (int tablefieldArryCnt = 0; tablefieldArryCnt < cblselectfields.Items.Count; tablefieldArryCnt++)
                        {
                            Fields = Fields + "||" + cblselectfields.Items[tablefieldArryCnt].Text.ToString().Trim();

                            if (string.IsNullOrEmpty(ViewState["AlaiseName"].ToString()))
                            {
                                AlaiseFields = Fields;
                                //AlaiseFields = AlaiseFields + "||";
                            }
                            else
                            {
                                string tempVal = " ";
                                AlaiseAllValue = (ArrayList)ViewState["AlaiseName"];

                                if ((ArrayList)ViewState["AlaiseName"] == null)
                                {
                                    AlaiseFields = AlaiseFields + "||" + " ";
                                }
                                else
                                {
                                    for (int c = 0; c < AlaiseAllValue.Count; c++)
                                    {
                                        if (AlaiseAllValue[c].ToString().Contains(cblselectfields.Items[tablefieldArryCnt].Text + "|"))
                                        {
                                            tempVal = AlaiseAllValue[c].ToString().Replace(cblselectfields.Items[tablefieldArryCnt].Text + "|", "").ToString();
                                        }
                                    }
                                }
                                AlaiseFields = AlaiseFields + "||" + tempVal;
                            }
                        }

                        AlaiseFields = AlaiseFields.Trim();

                        if (AlreadyExists == false)
                        {
                            Msg = ObjReport.ManipulateReportDetails_Config(Session["FinID"].ToString(), ddlReports.SelectedValue, ddlheaderflag.SelectedItem.Text, txtheadertext.Text, ddlfooterflag.SelectedItem.Text, txtfootertext.Text, ddldateflag.SelectedItem.Text, ddldateformat.SelectedItem.Text, ddlauthor.SelectedItem.Text, txtauthname.Text, Fields, AlaiseFields, "Insert");
                        }
                        else
                        {
                            AlreadyExists = true;
                            Msg = ObjReport.ManipulateReportDetails_Config(Session["FinID"].ToString(), ddlReports.SelectedValue, ddlheaderflag.SelectedItem.Text, txtheadertext.Text, ddlfooterflag.SelectedItem.Text, txtfootertext.Text, ddldateflag.SelectedItem.Text, ddldateformat.SelectedItem.Text, ddlauthor.SelectedItem.Text, txtauthname.Text, Fields, AlaiseFields, "Update");
                        }
                    }

                    ObjReport.Write("Call the Function clearAll(),", Session["LogFileName"].ToString());
                    //Move to Next page
                    Session["DYNAMIC_REPORTNAME"] = ddlReports.SelectedItem.Text;
                   // clearAll();
                    ObjReport.BindReportName(DDLRptname, Screen_Name);
                    ddlgroupfieldspoppulation();
                    DDLRptname.SelectedItem.Text = Session["DYNAMIC_REPORTNAME"].ToString();
                    //ddlrportnamechange();
                    //btnSavRDC.Visible = false;
                    //btnProToNtRDC.Visible = true;
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Report Field configuration saved successfully...!');", true);
                }

                if (ajaxTabContainer.ActiveTabIndex == 2)
                {
                    query = string.Empty;
                    if (cblstConfig.Items[1].Selected == true)
                    {
                        DataTable ddt = (DataTable)Session["GroupCon"];
                        int grvcount = ddt.Rows.Count;

                        if (ddlgroupfields.Items.Count != grvcount)
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please add all selected fields in Group condition ...!');", true);
                            return;
                        }
                    }

                    if (cblstConfig.Items[0].Selected == true)
                    {
                        //Deleteing the RECON_SQLQUERY
                        ObjReport.DelSQLConditionQuery(Session["FinID"].ToString(), DDLRptname.SelectedItem.Value);
                        ObjReport.Write("On Deleting Table RECON_SQLQUERY,SQL - " + query, Session["LogFileName"].ToString());

                        DataTable dt = (DataTable)Session["SQLCon"];
                        ObjReport.InsertSQLCondition(Session["FinID"].ToString(), DDLRptname.SelectedItem.Value, DDLRptname.SelectedItem.Value, dt);
                    }
                    if (cblstConfig.Items[1].Selected == true)
                    {
                        //Deleteing the RECON_GROUP_QUERY
                        ObjReport.DelGroupConditionQuery(Session["FinID"].ToString(), DDLRptname.SelectedItem.Value);
                        ObjReport.Write("On Deleting Table RECON_GROUP_QUERY,SQL - " + query, Session["LogFileName"].ToString());

                        DataTable dtGroup = (DataTable)Session["GroupCon"];
                        ObjReport.InsertGroupCondition(Session["FinID"].ToString(), DDLRptname.SelectedItem.Value, DDLRptname.SelectedValue, dtGroup);
                    }

                    //BIND THE VALUES TO THE GRID
                    DDLRptname.DataBind();
                  //  ddlrptxml.DataBind();
                    ddlReportName.DataBind();

                    //Move to Next page
                    Session["DYNAMIC_REPORTNAME"] = DDLRptname.SelectedItem.Text;
                    clearAll();
                   // ObjReport.BindReportName(ddlrptxml, Screen_Name);
                   // ddlrptxml.Items.FindByText(Session["DYNAMIC_REPORTNAME"].ToString()).Selected = true;
                    //ddlrptxml.Text = Session["DYNAMIC_REPORTNAME"].ToString();
                    //ReportTablefields();
                    btnSaveSQL.Visible = true;
                    BtnProToNtSQL.Visible = true;
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Report Condition configuration saved successfully...!');", true);

                }


                //if (ajaxTabContainer.ActiveTabIndex == 3)
                //{
                //    BtnheadSav.Visible = true;
                //    string TableName = "";
                //    Session["RGRName"] = ddlrptxml.SelectedItem.Text;

                //    //VALIDATION FOR THE GIVEN DATAS
                //    if (ddlrptxml.SelectedValue == "--Select--")
                //    {
                //        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please select the Report Name...!');", true);
                //        return;
                //    }



                //    string Table = ObjReport.GetReportTables(ddlrptxml, Screen_Name);

                //    if (File.Exists(Request.PhysicalApplicationPath + "XmlFiles/FieldNames_" + ddlrptxml.SelectedValue + ".xml"))
                //    {
                //        File.Delete(Request.PhysicalApplicationPath + "XmlFiles/FieldNames_" + ddlrptxml.SelectedValue + ".xml");
                //    }

                //    using (FileStream fs = File.Open(Request.PhysicalApplicationPath + "XmlFiles/FieldNames_" + ddlrptxml.SelectedValue + ".xml", FileMode.CreateNew, FileAccess.Write, FileShare.Read))
                //    {
                //        XmlTextWriter writer = new XmlTextWriter(fs, Encoding.ASCII);
                //        writer.WriteStartDocument();
                //        writer.Formatting = Formatting.Indented;
                //        writer.WriteStartElement("TableInfo");
                //        writer.WriteStartElement("RID" + ddlrptxml.SelectedValue);
                //        writer.WriteElementString("RptTableName", TableName);
                //        writer.WriteElementString("TableName", TableName);
                //        writer.WriteElementString("FinID", FinID);
                //        writer.WriteElementString("Pan", ddlpan.SelectedValue);
                //        writer.WriteElementString("Refnum", yesnorefno.SelectedValue);
                //        writer.WriteElementString("AmtSrc", ddlyesnoamtsrc.SelectedValue);
                //        writer.WriteElementString("TxnDate", "NO");
                //        writer.WriteElementString("TxnSettlDate", "NO");
                //        writer.WriteElementString("NetworkName", ddlyesnonetwrkname.SelectedValue);
                //        writer.WriteElementString("MemBankName", ddlyesnomembank.SelectedValue);
                //        writer.WriteElementString("TxnFilterType", ddlyntxnfiltype.SelectedValue);
                //        writer.WriteElementString("val", "NO");
                //        writer.WriteElementString("valMem", "NO");
                //        writer.WriteElementString("valHost", "NO");
                //        writer.WriteElementString("ValAtmEJ", "NO");
                //        writer.WriteElementString("TerminalID", ddlynTerminalID.SelectedValue);
                //        writer.WriteElementString("ReconType", ddlynrecontype.SelectedValue);
                //        writer.WriteElementString("MerchantName", ddlynMerchantName.SelectedValue);
                //        writer.WriteElementString("POSID", ddlynPOSID.SelectedValue);
                //        writer.WriteElementString("TxnType", ddlyesnotxntype.SelectedValue);
                //        writer.WriteElementString("ResCode", yesnorescode.SelectedValue);
                //        writer.WriteElementString("Reversal", "NO");
                //        writer.WriteElementString("Device", ddlynDevice.SelectedValue);
                //        writer.WriteElementString("TxnTypeas", "NO");
                //        writer.WriteElementString("CurrencyCode", ddlyncurrcode.SelectedValue);
                //        writer.WriteElementString("OnOff", ddlynOnOff.SelectedValue);
                //        writer.WriteElementString("DemInter", ddlynDemInter.SelectedValue);
                //        writer.WriteElementString("DisputeStatus", ddlynDisputeStatus.SelectedValue);
                //        writer.WriteElementString("ReasonCode", ddlynReasonCode.SelectedValue);
                //        writer.WriteElementString("LOGO", "NO");
                //        writer.WriteEndElement();
                //        writer.Close();
                //    }

                //    Session["DYNAMIC_REPORTNAME"] = ddlrptxml.SelectedItem.Text;
                //    clearAll();
                //    ObjReport.BindReportName(ddlReportName, Screen_Name);
                //    ddlReportName.Items.FindByText(Session["DYNAMIC_REPORTNAME"].ToString()).Selected = true;
                //   // ddlReportName.Text = Session["DYNAMIC_REPORTNAME"].ToString();
                //    BtnheadSav.Visible = false;
                //    btnheadPTN.Visible = true;
                //}

                if (ajaxTabContainer.ActiveTabIndex == 3)
                {
                    Session["RGRName"] = ddlReportName.SelectedItem.Text;

                    //VALIDATION FOR THE GIVEN DATAS

                    if (ddlReportName.SelectedValue == "--Select--")
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('dsfdsfd...!');", true);
                        return;
                    }

                    //TO GET REPORT ID FROM RECON_REPORTS
                    //query = string.Empty;
                    //query = "SELECT REPORT_ID,REPORT_GROUP_ID FROM RECON_REPORTS_BACK WHERE REPORT_NAME='" + ddlReportName.SelectedItem.Text.Trim() + "'";
                    //db.SqlCmd.CommandText = query;
                    //SqlDataReader drGetReportID = db.SqlCmd.ExecuteReader();
                    //ObjReport.Write("On ddlSQLQueryID_SelectedIndexChanged,SQL - " + query, Session["LogFileName"].ToString());
                    //if (drGetReportID.Read() == true)
                    //{
                    //    getReportID = Convert.ToInt32(drGetReportID["REPORT_ID"].ToString());
                    //    Group_id = Convert.ToInt32(drGetReportID["REPORT_GROUP_ID"].ToString());
                    //    ObjReport.Write("On ddlSQLQueryID_SelectedIndexChanged,GET REPORT ID FROM RECON_REPORTS- '" + getReportID + "' ", Session["LogFileName"].ToString());
                    //}

                    //db.SqlCommmandDispose();
                    //drGetReportID.Close();
                    //drGetReportID.Dispose();

                    //TO CHECK REPORT-SQL Query IS ALREADY OCCUR IN RECON_REPORT_SQLQUERY TABLE

                    DataSet DsSql = new DataSet();
                    DsSql = ObjReport.Getdata(ddlReportName.SelectedItem.Value);
                    if (DsSql.Tables[0].Rows.Count > 0)
                    {
                        Reportfields = DsSql.Tables[0].Rows[0]["TABLE_FIELDS"].ToString();
                        aliasname = DsSql.Tables[0].Rows[0]["ALIAS_NAME"].ToString();
                        Reportfields = Reportfields.Replace("||", ",");
                        Reportfields = Reportfields.ToString().Trim().Substring(1, Reportfields.Length - 1);
                        string[] ReportFieldsSplit;
                        ReportFieldsSplit = Reportfields.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                        aliasname = aliasname.Substring(2).ToString();
                        aliasname = aliasname.Replace("||", "^");
                        string[] ReportAliasNameSplit;
                        ReportAliasNameSplit = aliasname.Split(new char[] { '^' });                       
                        for (int count = 0; count < ReportFieldsSplit.Length; count++)
                        {
                            if (ReportAliasNameSplit[count].Trim() == "")
                            {
                                TableFields = TableFields + "," + ReportFieldsSplit[count].Trim() + "";
                            }
                            else
                            {
                                TableFields = TableFields + "," + ReportFieldsSplit[count].Trim() + " AS " + ReportAliasNameSplit[count].Trim() + "";
                            }
                        }
                        if (TableFields.Trim() != "")
                        {
                            TableFields = TableFields.Substring(1);
                        }
                    }
                    DataTable dt = new DataTable();
                    dt = ObjReport.GetTableName(ddlReportName.SelectedItem.Value);
                    if(dt.Rows.Count>0)
                    {
                        TabName = dt.Rows[0]["TABLE_NAME"].ToString();
                    }
                   
                    //SqlDataReader Tablename = db.SqlCmd.ExecuteReader();
                    //while (Tablename.Read())
                    //{
                    //    TabName = Tablename["TABLE_NAME"].ToString();
                    //}

                    //Tablename.Close();
                    //Tablename.Dispose();

                    string ARITHMATIC_OPERATOR = string.Empty;
                    string CONDITIONAL_FIELDS = string.Empty;
                    string CONDITIONAL_OPERATOR = string.Empty;
                    string CONDITIOAL_VALUE = string.Empty;
                    string WHERECON = string.Empty;
                    query = string.Empty;
                    DataTable SqlDt = new DataTable();
                    SqlDt = ObjReport.GetSqlQuery(ddlReportName.SelectedItem.Value);
                    if (SqlDt.Rows.Count > 0)
                    {
                        ARITHMATIC_OPERATOR = SqlDt.Rows[0]["ArithOp"].ToString();
                        CONDITIONAL_FIELDS = SqlDt.Rows[0]["ConditionalFd"].ToString();
                        CONDITIONAL_OPERATOR = SqlDt.Rows[0]["ConditionalOp"].ToString();
                        CONDITIOAL_VALUE = SqlDt.Rows[0]["ConditionalVe"].ToString();
                        WHERECON = WHERECON + " " + ARITHMATIC_OPERATOR + " " + CONDITIONAL_FIELDS + " " + CONDITIONAL_OPERATOR + " " + "''" + CONDITIOAL_VALUE + "''";
                    }
                   
                    //db.SqlCmd.CommandText = query;
                    //SqlDataReader Conwhere = db.SqlCmd.ExecuteReader();
                    //while (Conwhere.Read())
                    //{
                    //    ARITHMATIC_OPERATOR = Conwhere["ARITHMATIC_OPE"].ToString();
                    //    CONDITIONAL_FIELDS = Conwhere["CONDITIONAL_FIELD"].ToString();
                    //    CONDITIONAL_OPERATOR = Conwhere["CONDITIONAL_OPE"].ToString();
                    //    CONDITIOAL_VALUE = Conwhere["CONDITIOAL_VAL"].ToString();
                    //    WHERECON = WHERECON + " " + ARITHMATIC_OPERATOR + " " + CONDITIONAL_FIELDS + " " + CONDITIONAL_OPERATOR + " " + "''" + CONDITIOAL_VALUE + "''";
                    //}
                    //Conwhere.Close();
                    //Conwhere.Dispose();
                    ////SQLquery = "SELECT" + " " + TableFields + " " + "FROM" + " " + TabName + " " + WHERECON;
                    //db.SqlCommmandDispose();

                    //string GROPFIELD = string.Empty;
                    string GROUPCON = string.Empty;
                    query = string.Empty;
                    DataSet GroupDt = new DataSet();
                    GroupDt = ObjReport.gridGroupCondition(ddlReportName.SelectedItem.Value);
                    if (GroupDt.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow dr in GroupDt.Tables[0].Rows)                       
                            GROUPCON+= dr["GroupField"].ToString()+",";
                    }
                    if (GROUPCON != "")
                    SQLquery = "SELECT" + " " + TableFields + " " + "FROM" + " " + TabName + " " + WHERECON + " " + "GROUP BY" + " " + GROUPCON;
                    else
                        SQLquery = "SELECT" + " " + TableFields + " " + "FROM" + " " + TabName + " " + WHERECON + "";
                    query = string.Empty;
                    DataTable CheckSqlQuery = new DataTable();
                    CheckSqlQuery = ObjReport.CheckSqlQuery(ddlReportName.SelectedItem.Value);                   
                    
                        //TO INSERT THE NEW REPORT-SQL RELATION
                        ObjReport.InsertReportSqlQuery(FinID, ddlReportName.SelectedItem.Value, SQLquery.TrimEnd(','));
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Report finished successfully...!');", true);      
                }                
            }

            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }

            grvReportConfig.DataBind();
        }
        protected void btnProToNxt_Click(object sender, EventArgs e)
        {
            if (ajaxTabContainer.ActiveTabIndex  == 0)
            {
                ajaxTabContainer.ActiveTabIndex  = 1;               
                if (!string.IsNullOrEmpty(txtReportName.Text))
                {
                    ddlReports.SelectedItem.Text = txtReportName.Text;
                    ddlReports_Selected(this, EventArgs.Empty);
                }              
            
                btnProToNtRDC.Visible = true;
            }
            else if (ajaxTabContainer.ActiveTabIndex == 1)
            {
                ajaxTabContainer.ActiveTabIndex = 2;
                if (!string.IsNullOrEmpty(txtReportName.Text))
                {
                    DDLRptname.SelectedItem.Text = txtReportName.Text;
                    DDLRptname_SelectedIndexChanged(this, EventArgs.Empty);
                }
                BtnProToNtSQL.Visible = true;
            }
            else if (ajaxTabContainer.ActiveTabIndex == 2)
            {
               
                ajaxTabContainer.ActiveTabIndex = 3;
                ObjReport.BindReportName(ddlReportName, Screen_Name);
                if (!string.IsNullOrEmpty(txtReportName.Text))
                {
                    ddlReportName.SelectedItem.Text = txtReportName.Text;
                }        
            }
            else if (ajaxTabContainer.ActiveTabIndex == 3)
            {
                ajaxTabContainer.ActiveTabIndex = 4;
            }
        }

        private void ReportMapTables()
        {
            string TableName = string.Empty;

            try
            {
                TableName = ObjReport.GetReportTables(ddlReports, Screen_Name);
                ObjReport.BindTblField(cbtablefield, TableName, Screen_Name);
                sortListBox();

            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + ex + "');", true);
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            //int checkReportID = 0, checkSQLID = 0, getReportID = 0;

            try
            {
               string message=ObjReport.DeleteDynamicReport(ViewState["reportID"].ToString());
               ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Deleted was successfully...!');", true);
               ObjReport.GridPopulation(grvReportConfig, Session["FinID"].ToString());

            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
            ObjReport.GridPopulation(grvReportConfig, Session["FinID"].ToString());
            grvReportConfig.DataBind();
            txtReportName.Text = string.Empty;
            ddlFileName.Text=string.Empty;
            ddlGroupName.ClearSelection();
            txtReportDesc.Text = string.Empty;
            rblReportStatus.ClearSelection();

        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("Config_Report.aspx");
            //clearAll();
            ObjReport.Write("Call the Function clearAll(),", Session["LogFileName"].ToString());
        }
        protected void grvReportConfig_SelectedIndexChanged(object sender, EventArgs e)
        {
            string status = "";
            string[] tableNameArry;

            lockTextBoxes();
           // ObjReport.GridPopulation(grvReportConfig, Session["FinID"].ToString());
            btnNew.Visible = false;
            btnEdit.Visible = true;
            btnSave.Visible = false;
            btnDelete.Visible = true;
            btnProToNxt.Visible = true;

            try
            {
                ViewState["reportID"] = "";
                ViewState["reportName"] = "";
                ViewState["fileName"] = "";
                 ObjReport.GridPopulation(grvReportConfig, Session["FinID"].ToString());
               // string reportname = grvReportConfig.Rows[grvReportConfig.SelectedIndex].Cells[0].Text.Trim();

                txtReportName.Text = grvReportConfig.Rows[grvReportConfig.SelectedIndex].Cells[1].Text.Replace("&nbsp;", "");
                txtReportDesc.Text = grvReportConfig.Rows[grvReportConfig.SelectedIndex].Cells[2].Text.Replace("&nbsp;", "");
                ddlFileName.Text = grvReportConfig.Rows[grvReportConfig.SelectedIndex].Cells[3].Text.Trim();
                status = grvReportConfig.Rows[grvReportConfig.SelectedIndex].Cells[4].Text.Trim();
                //ddlGroupName.Items.FindByText(grvReportConfig.Rows[grvReportConfig.SelectedIndex].Cells[5].Text.Replace("&nbsp;", "")).Selected = true;
                ddlGroupName.Items.FindByValue(grvReportConfig.Rows[grvReportConfig.SelectedIndex].Cells[5].Text.Replace("&nbsp;", "")).Selected = true;
                ViewState["reportID"] = grvReportConfig.Rows[grvReportConfig.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "");

                if (status.ToUpper().Trim() == "E")
                {
                    rblReportStatus.SelectedIndex = 0;
                }
                else if (status.ToUpper().Trim() == "D")
                {
                    rblReportStatus.SelectedIndex = 1;
                }
                ddlGroupName.ClearSelection();
               // ddlGroupName.Items.FindByText(grvReportConfig.Rows[grvReportConfig.SelectedIndex].Cells[5].Text.Replace("&nbsp;", "")).Selected = true;
                tableNameArry = grvReportConfig.Rows[grvReportConfig.SelectedIndex].Cells[6].Text.Trim().Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

                //FOR TABLE NAME
                for (int tableNameArryCnt = 0; tableNameArryCnt < tableNameArry.Length; tableNameArryCnt++)
                {
                    for (int rblTableNameCnt = 0; rblTableNameCnt < rblTableName.Items.Count; rblTableNameCnt++)
                    {
                        if (rblTableName.Items[rblTableNameCnt].Text.Trim().ToUpper() == tableNameArry[tableNameArryCnt].ToString().Trim().ToUpper())
                        {
                            rblTableName.Items[rblTableNameCnt].Selected = true;
                        }
                    }
                }

                ViewState["reportName"] = grvReportConfig.Rows[grvReportConfig.SelectedIndex].Cells[1].Text.Trim();

                ObjReport.Write("On grvReportConfig_SelectedIndexChanged Showed the Menu Details in the corresponding Controls,'" + ViewState["reportID"] + "','" + txtReportName.Text + "','" + ddlFileName.Text + "','" + ddlGroupName.SelectedIndex + "','" + txtReportDesc.Text + "','" + status + "'", Session["LogFileName"].ToString());
            }
            catch (Exception ex)
            {
                ObjReport.Write("Error Catched: On grvReportConfig_SelectedIndexChanged,'" + ex.Message.ToString() + "'", Session["LogFileName"].ToString());
                ObjReport.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Report Configuration", ex.Message.ToString());
                // ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + msgConfig.GetXMLValues("ERR_MSG_1") + "');", true);
            }
        }
        protected void imgAddMore_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                DataTable SQLdt = new DataTable();
                if (Session["SQLCon"] != null)
                {
                    SQLdt = (DataTable)Session["SQLCon"];
                }
                else
                {
                    MakeDataTableSQLCondition(grvSQLcondition, "SQLCon");
                }
                SQLdt = (DataTable)Session["SQLCon"];
                DataRow[] dr = SQLdt.Select("ArithOp='WHERE'");
                if (dr.Length > 0 && dr != null && ddlarithmatic.SelectedItem.Text == "WHERE")
                {
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "Insert", "alert('Already Where condition is configured');", true);
                    return;
                }
                if ((dr.Length <= 0) && ddlarithmatic.SelectedItem.Text != "WHERE")
                {
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "Insert", "alert('Please add WHERE condition First');", true);
                    return;
                }
                DataRow drFieldName = SQLdt.NewRow();
                drFieldName["ArithOp"] = ddlarithmatic.SelectedItem.Text;
                drFieldName["ConditionalFd"] = ddlcondifields.SelectedItem.Text;
                drFieldName["ConditionalOp"] = ddlcondioperator.Text;
                drFieldName["ConditionalVe"] = ddldefault.Text;
                drFieldName["Status"] = ddlstatus.Text;
                SQLdt.Rows.Add(drFieldName);
                Session["SQLCon"] = SQLdt;
                grvSQLcondition.DataSource = SQLdt;
                grvSQLcondition.DataBind();
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
                //obj.WriteLog("AutoKeyConfig-AddAdvancedFrmTblEvent:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
            }
        }
        protected void ImgGroup_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                DataTable dt = new DataTable();
                if (Session["GroupCon"] != null)
                {
                    dt = (DataTable)Session["GroupCon"];
                }
                else
                {
                    MakeDataTableGROUPCondition(grvSQLcondition, "GroupCon");
                }
                dt = (DataTable)Session["GroupCon"];
                DataRow[] dr = dt.Select("GroupField='" + ddlgroupfields.SelectedItem.Text + "'");
                if (dr != null && dr.Length > 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('This group is already configured..! So Please choose some other Group');", true);
                    return;
                }
                DataRow drFieldName = dt.NewRow();
                drFieldName["GroupField"] = ddlgroupfields.SelectedItem.Text;
                drFieldName["priority"] = ddlpriority.SelectedItem.Text;
                drFieldName["Status"] = ddlgroupstatus.Text;
                dt.Rows.Add(drFieldName);
                Session["GroupCon"] = dt;
                grvgroupconfig.DataSource = dt;
                grvgroupconfig.DataBind();
                if (Session["SQLCon"] != null)
                {
                    DataTable dt1 = new DataTable();
                    dt1 = (DataTable)Session["SQLCon"];
                    grvSQLcondition.DataSource = dt1;
                    grvSQLcondition.DataBind();
                }
              //  grvSQLcondition.DataBind();
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
                //obj.WriteLog("AutoKeyConfig-AddAdvancedFrmTblEvent:" + Ex.Message.ToString(), Session["LogFileName"].ToString());
            }
        }
        public void MakeDataTableSQLCondition(GridView gv, string TblSession)
        {
            try
            {
                DataTable dt = new DataTable();
                DataColumn dc = new DataColumn("ID", typeof(int));
                dc.AutoIncrement = true;
                dc.AutoIncrementSeed = 1;
                dc.AutoIncrementStep = 1;
                dt.Columns.Add(dc);
                dt.Columns.Add("ArithOp", Type.GetType("System.String"));
                dt.Columns.Add("ConditionalFd", Type.GetType("System.String"));
                dt.Columns.Add("ConditionalOp", Type.GetType("System.String"));
                dt.Columns.Add("ConditionalVe", Type.GetType("System.String"));
                dt.Columns.Add("Status", Type.GetType("System.String"));
                Session[TblSession] = dt;
                gv.DataSource = dt;
                gv.DataBind();
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }
        public void MakeDataTableGROUPCondition(GridView gv, string TblSession)
        {
            try
            {
                DataTable dt = new DataTable();
                DataColumn dc = new DataColumn("ID", typeof(int));
                dc.AutoIncrement = true;
                dc.AutoIncrementSeed = 1;
                dc.AutoIncrementStep = 1;
                dt.Columns.Add(dc);
                dt.Columns.Add("GroupField", Type.GetType("System.String"));
                dt.Columns.Add("priority", Type.GetType("System.String"));
                dt.Columns.Add("Status", Type.GetType("System.String"));
                Session[TblSession] = dt;
                gv.DataSource = dt;
                gv.DataBind();
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }
        protected void grvReportSQLConfig_SelectedIndexChanged(object sender, EventArgs e)
        {
            lockTextBoxes();
            ObjReport.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());

            btnNewRS.Visible = false;
            btnEditRS.Visible = true;
            btnSaveRS.Visible = false;
            btnDeleteRS.Visible = true;
            try
            {
               
            }

            catch (Exception ex)
            {
                ObjReport.Write("Error Catched: On grvReportSQLConfig_SelectedIndexChanged,'" + ex.Message.ToString() + "'", Session["LogFileName"].ToString());
                ObjReport.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Report Configuration", ex.Message.ToString());
                //ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + msgConfig.GetXMLValues("ERR_MSG_1") + "');", true);
            }

        }
        //TO CLEAR THE VALUES IN THIS PAGE
        private void clearAll()
        {
            lockTextBoxes();
            ObjReport.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());

            if (ajaxTabContainer.ActiveTabIndex == 0)
            {
                btnNew.Visible = true;
                btnEdit.Visible = false;
                btnSave.Visible = false;
                btnDelete.Visible = false;

                txtReportName.Text = "";
                txtReportDesc.Text = "";
                ddlFileName.Text = "";
                txtReportName.Focus();

                grvReportConfig.Enabled = true;

                ddlGroupName.Visible = true;
                lblGroupName.Visible = true;

                grvReportConfig.SelectedIndex = -1;
                ddlGroupName.SelectedIndex = -1;
                rblReportStatus.SelectedIndex = -1;
                rblTableName.SelectedIndex = -1;

            }

            if (ajaxTabContainer.ActiveTabIndex == 1)
            {
                btnSavRDC.Visible = true;
                btndelRDC.Visible = false;
                btncanRDC.Visible = true;

                //ddlReports.SelectedIndex = -1;
                ddlheaderflag.SelectedIndex = -1;
                ddlfooterflag.SelectedIndex = -1;
                ddlauthor.SelectedIndex = -1;

                txtheadertext.Enabled = txtfootertext.Enabled = ddldateformat.Enabled = txtauthname.Enabled = false;

                txtheadertext.Text = "";
                txtfootertext.Text = "";
                ddldateflag.SelectedIndex = -1;
                ddldateformat.SelectedIndex = -1;
                txtauthname.Text = "";

                cblselectfields.Visible = false;
                cbtablefield.Visible = false;
                rblalias.Visible = false;
                cblselectfields.ClearSelection();
                cblselectfields.Items.Clear();
                rblalias.ClearSelection();
                rblalias.Items.Clear();

            }

            if (ajaxTabContainer.ActiveTabIndex == 2)
            {
                DDLRptname.Enabled = true;
                //DDLRptname.SelectedIndex = -1;
                ddlarithmatic.SelectedIndex = -1;
                ddlcondifields.SelectedIndex = -1;
                ddlcondioperator.SelectedIndex = -1;
                ddldefault.Text = "";
                ddlstatus.SelectedIndex = -1;

                btnNewSQL.Visible = false;
                btnEditSQL.Visible = false;
                btnSaveSQL.Visible = false;
                BtnProToNtSQL.Visible = true;
                btnDeleteSQL.Visible = false;
                btnCancelSQL.Visible = true;
                ddlGroupName.SelectedIndex = -1;
            }


            if (ajaxTabContainer.ActiveTabIndex == 3)
            {
                ddlReportName.Focus();
                ddlReportName.Enabled = true;

                btnNewRS.Visible = false;
                btnEditRS.Visible = false;
                btnSaveRS.Visible = true;
                btnDeleteRS.Visible = false;
                ddlReportName.SelectedIndex = -1;
            }
        }
        void lockTextBoxes()
        {
            if (ajaxTabContainer.ActiveTabIndex == 0)
            {
                txtReportName.ReadOnly = true;
                ddlFileName.Enabled = false; ;
                txtReportDesc.ReadOnly = true;
                ddlGroupName.Enabled = false;
                rblReportStatus.Enabled = false;
                rblTableName.Enabled = false;
            }
        }
        void unlockTextBoxes()
        {
            if (ajaxTabContainer.ActiveTabIndex == 0)
            {
                txtReportName.ReadOnly = false;
                ddlFileName.Enabled = true;
                txtReportDesc.ReadOnly = false;
                ddlGroupName.Enabled = true;
                rblReportStatus.Enabled = true;
                rblTableName.Enabled = true;
            }
        }

        protected void ddlReportsxml_Selected(object sender, EventArgs e)
        {
            //ReportTablefields();
        }
        //private void ReportTablefields()
        //{
        //    try
        //    {
        //        if (ddlrptxml.SelectedValue == "--Select--")
        //        {
        //            ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('No Records Found');", true);
        //        }
        //        table = ObjReport.ddlrportnamechange(ddlrptxml.SelectedItem.Text, Screen_Name);

        //        ObjReport.BindTblField(ddltablefields, table, Screen_Name);
        //        ObjReport.BindTblField(ddlrefno, table, Screen_Name);
        //        ObjReport.BindTblField(ddlrespcode, table, Screen_Name);
        //        ObjReport.BindTblField(ddlamount, table, Screen_Name);
        //        ObjReport.BindTblField(ddlnetwrkname, table, Screen_Name);
        //        ObjReport.BindTblField(ddltxntype, table, Screen_Name);
        //        ObjReport.BindTblField(ddlmembankname, table, Screen_Name);
        //        ObjReport.BindTblField(memrescode, table, Screen_Name);
        //        ObjReport.BindTblField(ddltxntypefil, table, Screen_Name);
        //        ObjReport.BindTblField(ddltxnnature, table, Screen_Name);
        //        ObjReport.BindTblField(ddlterminalid, table, Screen_Name);
        //        ObjReport.BindTblField(ddldevitype, table, Screen_Name);
        //        ObjReport.BindTblField(ddlmercgate, table, Screen_Name);
        //        ObjReport.BindTblField(ddlcurrencode, table, Screen_Name);
        //        ObjReport.BindTblField(ddlmercname, table, Screen_Name);
        //        ObjReport.BindTblField(ddlonofftxn, table, Screen_Name);
        //        ObjReport.BindTblField(ddlposid, table, Screen_Name);
        //        ObjReport.BindTblField(ddlindotxn, table, Screen_Name);
        //        ObjReport.BindTblField(ddldisstatus, table, Screen_Name);
        //        ObjReport.BindTblField(ddlresoncode, table, Screen_Name);
        //        ObjReport.BindTblField(ddlrecontype, table, Screen_Name);
        //        sortListBox();

        //    }

        //    catch (Exception Ex)
        //    {
        //        ShowMsg(Ex.Message);
        //        //ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + msgConfig.GetXMLValues("ERR_MSG_1") + "');", true);
        //    }


        //}
        protected void btnDivSave_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {

                string check = txtaliasname.Text.ToString();
                AlaiseAllValue.Clear();
                AlaiseAllField.Clear();

                if (txtaliasname.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Enter the Alias Name...!');", true);
                    return;
                }

                // if (ViewState["AlaiseName"] == "")
                if (ViewState["AlaiseName"] == null)
                {
                    AlaiseAllValue.Add(rblalias.SelectedItem.Text + "|" + txtaliasname.Text);
                    ViewState["AlaiseName"] = AlaiseAllValue;
                }
                else
                {
                    AlaiseAllValue = (ArrayList)ViewState["AlaiseName"];
                    bool upd = false;
                    for (int c = 0; c < AlaiseAllValue.Count; c++)
                    {
                        if (AlaiseAllValue[c].ToString().Contains(rblalias.SelectedItem.Text + "|"))
                        {
                            AlaiseAllValue[c] = rblalias.SelectedItem.Text + "|" + txtaliasname.Text;
                            upd = true;
                        }
                    }
                    if (upd == false)
                    {
                        AlaiseAllValue.Add(rblalias.SelectedItem.Text + "|" + txtaliasname.Text);
                    }

                    ViewState["AlaiseName"] = AlaiseAllValue;
                }
                divaliasname.Visible = false;
                ddlReports.Enabled = false;
                cblselectfields.Enabled = true;
                cbtablefield.Enabled = true;
                rblalias.Enabled = true;
                btnUP.Visible = false;
                btnDOWN.Visible = false;
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
            }
            finally
            {
                ObjReport.Write("GenConfig:- Oracle Connection Close", Session["LogFileName"].ToString());
            }
        }
        public void DisableControls()
        {
            ddlarithmatic.Enabled = false;
            ddlcondifields.Enabled = false;
            ddlcondioperator.Enabled = false;
            ddldefault.Enabled = false;
            ddlstatus.Enabled = false;
            imgAddMore.Enabled = false;
            grvSQLcondition.Enabled = false;
            ddlgroupfields.Enabled = false;
            ddlpriority.Enabled = false;
            ddlgroupstatus.Enabled = false;
            ImgGroup.Enabled = false;
            grvgroupconfig.Enabled = false;
        }
        protected void cblstConfig_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {

                if (ddlReports.SelectedItem.Text != "--Select--")
                {
                    if (!cblstConfig.Items[0].Selected)
                    {
                        ddlarithmatic.Enabled = false;
                        ddlcondifields.Enabled = false;
                        ddlcondioperator.Enabled = false;
                        ddldefault.Enabled = false;
                        ddlstatus.Enabled = false;
                        imgAddMore.Enabled = false;
                        grvSQLcondition.Enabled = false;
                        grvSQLcondition.DataSource = null;
                        grvSQLcondition.DataBind();
                        table = ObjReport.ddlrportnamechange(ddlReports.SelectedItem.Text, Screen_Name);
                        ObjReport.BindTblField(ddlcondifields, table, Screen_Name);

                    }
                    else
                    {
                        ddlarithmatic.Enabled = true;
                        ddlcondifields.Enabled = true;
                        ddlcondioperator.Enabled = true;
                        ddldefault.Enabled = true;
                        ddlstatus.Enabled = true;
                        imgAddMore.Enabled = true;
                        string ReportNameCON = DDLRptname.SelectedItem.Text.ToString();

                        string query = string.Empty;


                        DataSet ds = ObjReport.gridSQLCondition(DDLRptname.SelectedValue);
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            grvSQLcondition.DataSource = ds.Tables[0];
                            Session["SQLCon"] = ds.Tables[0];
                            grvSQLcondition.DataBind();
                        }
                        else
                        {
                            if (Session["SQLCon"] == null)
                            {
                                grvSQLcondition.DataSource = null;
                                grvSQLcondition.DataBind();
                            }
                            else
                            {
                                grvSQLcondition.DataSource = (DataTable)Session["SQLCon"];
                                grvSQLcondition.DataBind();
                            }
                        }
                        grvSQLcondition.Enabled = true;
                    }
                    if (!cblstConfig.Items[1].Selected)
                    {
                        ddlgroupfields.Enabled = false;
                        ddlpriority.Enabled = false;
                        ddlgroupstatus.Enabled = false;
                        ImgGroup.Enabled = false;
                        grvgroupconfig.Enabled = false;
                        grvgroupconfig.DataSource = null;
                        grvgroupconfig.DataBind();
                    }
                    else
                    {
                        ddlgroupfieldspoppulation();
                        ddlgroupfields.Enabled = true;
                        ddlpriority.Enabled = true;
                        ddlgroupstatus.Enabled = true;
                        ImgGroup.Enabled = true;
                        grvgroupconfig.Enabled = true;
                        string ReportNameCON = DDLRptname.SelectedItem.Text.ToString();
                        string query = string.Empty;

                        DataSet ds = ObjReport.gridGroupCondition(DDLRptname.SelectedValue);

                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            grvgroupconfig.DataSource = ds.Tables[0];
                            Session["GroupCon"] = ds.Tables[0];
                            grvgroupconfig.DataBind();
                        }
                        else
                        {
                            if (Session["GroupCon"] == null)
                            {
                                grvgroupconfig.DataSource = null;
                                grvgroupconfig.DataBind();
                            }
                            else
                            {
                                grvgroupconfig.DataSource = (DataTable)Session["GroupCon"];
                                grvgroupconfig.DataBind();
                            }
                        }
                        grvgroupconfig.Enabled = true;
                    }
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
            }
            finally
            {
                ObjReport.Write("GenConfig:- Oracle Connection Close", Session["LogFileName"].ToString());
            }

        }
        protected void btnExit_Click(object sender, EventArgs e)
        {
            divaliasname.Visible = false;
            txtaliasname.Text = "";
            cblselectfields.Enabled = true;
            cbtablefield.Enabled = true;
            rblalias.Enabled = true;
        }
        protected void rblalias_SelectedIndexChanged(object sender, EventArgs e)
        {
            divaliasname.Visible = true;
            cblselectfields.Enabled = false;
            cbtablefield.Enabled = false;
            rblalias.Enabled = false;
            string AliasField = rblalias.SelectedItem.Text.ToString().Trim();
            lblAliasfield.Text = AliasField;
            txtaliasname.Enabled = false;
            if (ViewState["AlaiseName"] == null)
                txtaliasname.Text = "column1";
            else
            {
              
                ArrayList a=(ArrayList)ViewState["AlaiseName"];
                int b=a.ToArray().Count()+1;
                txtaliasname.Text = "column" + b;
            }
        }
        protected void grvSQLcondition_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                int key = Convert.ToInt32(grvSQLcondition.DataKeys[e.RowIndex].Values["ID"].ToString());
                DeleteGridRow(key, "SQLCon", grvSQLcondition);
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }
        protected void grvGroupcondition_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                int key = Convert.ToInt32(grvgroupconfig.DataKeys[e.RowIndex].Values["ID"].ToString());
                DeleteGridRow(key, "GroupCon", grvgroupconfig);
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
                            MakeDataTableSQLCondition(grvSQLcondition, "SQLCon");
                            MakeDataTableGROUPCondition(grvgroupconfig, "GroupCon");

                        }
                    }
                }
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }
        protected void grvSQLcondition_RowEditing(object sender, GridViewEditEventArgs e)
        {
            try
            {
                imgSqlUpdate.Visible = true;
                imgAddMore.Visible = false;
                int key = Convert.ToInt32(grvSQLcondition.DataKeys[e.NewEditIndex].Values["ID"].ToString());
                ViewState["UpdateId"] = key;
                Label lblParam0 = (Label)grvSQLcondition.Rows[e.NewEditIndex].FindControl("lblParam0");
                Label lblParam1 = (Label)grvSQLcondition.Rows[e.NewEditIndex].FindControl("lblParam1");
                Label lblParam2 = (Label)grvSQLcondition.Rows[e.NewEditIndex].FindControl("lblParam2");
                Label lblParam3 = (Label)grvSQLcondition.Rows[e.NewEditIndex].FindControl("lblParam3");
                Label lblParam4 = (Label)grvSQLcondition.Rows[e.NewEditIndex].FindControl("lblParam4");
                ListItem liParam0 = new ListItem(lblParam0.Text.ToString());
                ddlarithmatic.SelectedValue = liParam0.Text;
                ListItem liParam1 = new ListItem(lblParam1.Text.ToString());
                ddlcondifields.SelectedValue = liParam1.Text;
                ListItem liParam2 = new ListItem(lblParam2.Text.ToString());
                ddlcondioperator.SelectedValue = liParam2.Text;
                ListItem liParam3 = new ListItem(lblParam3.Text.ToString());
                ddldefault.Text = liParam3.Text;
                ListItem liParam4 = new ListItem(lblParam4.Text.ToString());
                ddlstatus.SelectedValue = liParam4.Text;
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }
        protected void grvGroupcondition_RowEditing(object sender, GridViewEditEventArgs e)
        {
            try
            {
                imggrpbtnUpdate.Visible = true;
                ImgGroup.Visible = false;
                int key = Convert.ToInt32(grvgroupconfig.DataKeys[e.NewEditIndex].Values["ID"].ToString());
                ViewState["UpdateId"] = key;
                hfUpdateId.Value = key.ToString();
                Label lblParam0 = (Label)grvgroupconfig.Rows[e.NewEditIndex].FindControl("lblgrpfield");
                Label lblParam1 = (Label)grvgroupconfig.Rows[e.NewEditIndex].FindControl("lblpriority");
                Label lblParam2 = (Label)grvgroupconfig.Rows[e.NewEditIndex].FindControl("lblgroupstatus");
                ListItem liParam0 = new ListItem(lblParam0.Text.ToString());
                ddlgroupfields.SelectedValue = liParam0.Text;
                ListItem liParam1 = new ListItem(lblParam1.Text.ToString());
                ddlpriority.SelectedValue = liParam1.Text;
                ListItem liParam2 = new ListItem(lblParam2.Text.ToString());
                ddlgroupstatus.SelectedValue = liParam2.Text;
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }
        protected void btnSQLConConfig_RowUpdating(object sender, EventArgs e)
        {
            try
            {
                int key = 0;
                if (ViewState["UpdateId"] != null)
                {
                    key = (int)ViewState["UpdateId"];
                }

                DataTable dt = new DataTable();
                if (Session["SQLCon"] != null)
                    dt = (DataTable)Session["SQLCon"];

                DataRow[] drFieldName = dt.Select("ID=" + key);
                if (drFieldName != null)
                {
                    drFieldName[0]["ArithOp"] = ddlarithmatic.SelectedItem.Text;
                    drFieldName[0]["ConditionalFd"] = ddlcondifields.SelectedItem.Text;
                    drFieldName[0]["ConditionalOp"] = ddlcondioperator.SelectedItem.Text;
                    drFieldName[0]["ConditionalVe"] = ddldefault.Text;
                    drFieldName[0]["Status"] = ddlstatus.SelectedItem.Text;
                }
                grvSQLcondition.DataSource = dt;
                grvSQLcondition.DataBind();
                Session["SQLCon"] = dt;
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }

        }
        protected void btnGrpConConfig_RowUpdating(object sender, EventArgs e)
        {
            try
            {
                int key = 0;
                if (ViewState["UpdateId"] != null)
                {
                    key = (int)ViewState["UpdateId"];
                }

                DataTable dt = new DataTable();
                if (Session["GroupCon"] != null)
                    dt = (DataTable)Session["GroupCon"];

                DataRow[] drFieldName = dt.Select("ID=" + key);
                if (drFieldName != null)
                {
                    drFieldName[0]["GroupField"] = ddlgroupfields.SelectedItem.Text;
                    drFieldName[0]["priority"] = ddlpriority.SelectedItem.Text;
                    drFieldName[0]["Status"] = ddlgroupstatus.SelectedItem.Text;
                }
                grvgroupconfig.DataSource = dt;
                grvgroupconfig.DataBind();
                Session["GroupCon"] = dt;
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }

        }
        public void ddlgroupfieldspoppulation()
        {
            try
            {
                ObjReport.Write("Open Recon connection,", Session["LogFileName"].ToString());
                string Reportfields = string.Empty;
                Reportfields = ObjReport.GetReportGroupFields(Session["FinID"].ToString(), ddlReports.SelectedValue);
                Reportfields = Reportfields.Replace("||", ",");
                Reportfields = Reportfields.ToString().Trim().Substring(1, Reportfields.Length - 1);
                string[] ReportFieldsSplit;
                ReportFieldsSplit = Reportfields.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                ddlgroupfields.DataSource = ReportFieldsSplit;
                ddlgroupfields.DataBind();
                sortListBox();
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
                // ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + msgConfig.GetXMLValues("ERR_MSG_1") + "');", true);
            }


        }
        protected void ajaxTabContainer_ActiveTabChanged(object sender, EventArgs e)
        {
            if (ajaxTabContainer.ActiveTabIndex == 0)
            {
                ObjReport.GridPopulation(grvReportConfig, Session["FinID"].ToString());
                grvReportConfig.DataBind();
            }
            else if (ajaxTabContainer.ActiveTabIndex == 1)
            {

                if (!string.IsNullOrEmpty(txtReportName.Text))
                {
                    ddlReports.SelectedItem.Text = txtReportName.Text;
                    ddlReports_Selected(this, EventArgs.Empty);
                }
            }
            else if (ajaxTabContainer.ActiveTabIndex == 2)
            {
                if (!string.IsNullOrEmpty(txtReportName.Text))
                {
                    DDLRptname.SelectedItem.Text = txtReportName.Text;
                    DDLRptname_SelectedIndexChanged(this, EventArgs.Empty);
                }
               
            }          
            else if (ajaxTabContainer.ActiveTabIndex == 3)
            {
                ObjReport.BindReportName(ddlReportName, Screen_Name);
                if (!string.IsNullOrEmpty(txtReportName.Text))
                {
                    ddlReportName.SelectedItem.Text = txtReportName.Text;
                }
            }
            else
            {
            }
        }
        //protected void txtReportName_TextChanged(object sender, EventArgs e)
        //{
        //    string filename=txtReportName.Text;
        //    ddlFileName.Text = filename+".rpt";
        //}
    }
}


