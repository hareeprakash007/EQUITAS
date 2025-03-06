using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Data.OracleClient;
using Microsoft.Reporting.WebForms;
using Recon_TaskOperations;
using System.Data;
using System.Text;
using System.IO;
using Recon_Common;
using ReconDAL;
using iTextSharp;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Threading.Tasks;
using iTextSharp.text;
using iTextSharp.text.html.simpleparser;
using StarRecon;
using Recon_Configuration;
using System.Globalization;

namespace StarRECON
{
    public partial class BRManualEntryTXN : System.Web.UI.Page
    {
        Config_Manualentry manualentry = new Config_Manualentry();
        string PageName = "Manual Entry";
        decimal Diff;
        Decimal totamount;
        public string oc_type = "";

        public bool amtdiff = false;

        public string formView = "";   // ENTITY=>file ,  OPEN_CLOSE=>open_close

        public string fileViewFormIn = "dynamic";  //  dynamic and static 

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (formView == "file")
                {
                    manualentry.BindBREntityNetwork(ddlentityname, Session["FinId"].ToString(), PageName);
                    manualentry.BindManualEntryList(gvManualEntry, Session["FinId"].ToString(), PageName);
                    ViewState["Save_Flag"] = "Manage";
                    ResetMyPage();
                }
                else if (formView == "open_close")
                {

                }

            }
        }

        private void _MakerRole()
        {
            switch (ViewState["Save_Flag"].ToString())
            {
                case "New":
                case "Insert":
                    ddlentityname.Enabled = true;
                    btnNewInt.Visible = false;
                    btnEditInt.Visible = false;
                    btnSaveInt.Visible = true;
                    btnSaveInt.Text = "Save";
                    btnDeleteInt.Visible = false;
                    btnCancelInt.Visible = true;
                    solutions.CssClass = "";
                    solutions_static.CssClass = "";
                    break;
                case "View":
                    ddlentityname.Enabled = false;
                    btnNewInt.Visible = false;
                    btnEditInt.Visible = true;
                    btnSaveInt.Visible = false;
                    btnDeleteInt.Visible = true;
                    btnCancelInt.Visible = true;
                    solutions.CssClass = "tbl_entity_entry";
                    solutions_static.CssClass = "tbl_entity_entry";
                    break;
                case "Update":
                    ddlentityname.Enabled = false;
                    btnNewInt.Visible = false;
                    btnEditInt.Visible = false;
                    btnSaveInt.Visible = true;
                    btnSaveInt.Text = "Update";
                    btnDeleteInt.Visible = false;
                    btnCancelInt.Visible = true;
                    solutions.CssClass = "";
                    solutions_static.CssClass = "";
                    break;
                case "Manage":
                default:
                    btnNewInt.Visible = true;
                    btnEditInt.Visible = false;
                    btnSaveInt.Visible = false;
                    btnDeleteInt.Visible = false;
                    btnCancelInt.Visible = false;
                    gvManualEntry.Enabled = true;
                    gvManualEntry.SelectedIndex = -1;
                    ddlentityname.ClearSelection();
                    ddlentityname.Focus();
                    ddlentityname.SelectedValue = "0";
                    ddlentityname.Enabled = false;
                    solutions.CssClass = "tbl_entity_entry";
                    solutions_static.CssClass = "tbl_entity_entry";
                    break;
            }
        }

        private void _CheckRole()
        {
            btnSaveInt.Text = "Authorize";
            btnDeleteInt.Text = "De-Authorize";
            ddlentityname.Enabled = false;
            switch (ViewState["Save_Flag"].ToString())
            {
                case "View":
                    btnNewInt.Visible = false;
                    btnEditInt.Visible = false;
                    btnSaveInt.Visible = true;
                    btnDeleteInt.Visible = true;
                    btnCancelInt.Visible = false;
                    solutions.CssClass = "tbl_entity_entry";
                    solutions_static.CssClass = "tbl_entity_entry";
                    break;
                case "Manage":
                default:
                    btnNewInt.Visible = false;
                    btnEditInt.Visible = false;
                    btnSaveInt.Visible = false;
                    btnDeleteInt.Visible = false;
                    btnCancelInt.Visible = false;
                    gvManualEntry.Enabled = true;
                    gvManualEntry.SelectedIndex = -1;
                    ddlentityname.ClearSelection();
                    ddlentityname.Focus();
                    ddlentityname.SelectedValue = "0";
                    solutions.CssClass = "tbl_entity_entry";
                    solutions_static.CssClass = "tbl_entity_entry";
                    break;
            }
        }

        private void _DirectRole()
        {
            switch (ViewState["Save_Flag"].ToString())
            {
                case "New":
                case "Insert":
                    ddlentityname.Enabled = true;
                    btnNewInt.Visible = false;
                    btnEditInt.Visible = false;
                    btnSaveInt.Visible = true;
                    btnSaveInt.Text = "Save";
                    btnDeleteInt.Visible = false;
                    btnCancelInt.Visible = true;
                    solutions.CssClass = "";
                    solutions_static.CssClass = "";
                    break;
                case "View":
                    ddlentityname.Enabled = false;
                    btnNewInt.Visible = false;
                    btnEditInt.Visible = true;
                    btnSaveInt.Visible = false;
                    btnDeleteInt.Visible = true;
                    btnCancelInt.Visible = true;
                    solutions.CssClass = "tbl_entity_entry";
                    solutions_static.CssClass = "tbl_entity_entry";
                    break;
                case "Update":
                    ddlentityname.Enabled = false;
                    btnNewInt.Visible = false;
                    btnEditInt.Visible = false;
                    btnSaveInt.Visible = true;
                    btnSaveInt.Text = "Update";
                    btnDeleteInt.Visible = false;
                    btnCancelInt.Visible = true;
                    solutions.CssClass = "";
                    solutions_static.CssClass = "";
                    break;
                case "Manage":
                default:
                    btnNewInt.Visible = true;
                    btnEditInt.Visible = false;
                    btnSaveInt.Visible = false;
                    btnDeleteInt.Visible = false;
                    btnCancelInt.Visible = false;
                    gvManualEntry.Enabled = true;
                    gvManualEntry.SelectedIndex = -1;
                    ddlentityname.ClearSelection();
                    ddlentityname.Focus();
                    ddlentityname.SelectedValue = "0";
                    ddlentityname.Enabled = false;
                    solutions.CssClass = "tbl_entity_entry";
                    solutions_static.CssClass = "tbl_entity_entry";
                    break;
            }
        }

        private void ResetMyPage()
        {
            formView = "file";
            if (Session["Mode"].ToString() == "M")
            {
                _MakerRole();
            }
            else if (Session["Mode"].ToString() == "C")
            {
                _CheckRole();
            }
            else
            {
                _DirectRole();
            }
        }

        private void ResetMyPage2()
        {
            formView = "open_close";
            oc_type = ddlopengltype.SelectedValue;
            ddlopengltype.ClearSelection();
            ddltxndate.Items.Clear();
            ddlaccno.Items.Clear();
            if (oc_type == "oc_stmt")
            {
                gvManualEntry_opengl.DataSource = null;
                gvManualEntry_opengl.DataBind();
                GridView1.DataSource = null;
                GridView1.DataBind();
            }
            else if (oc_type == "oc_gl")
            {
                gvManualEntry_opengl_1.DataSource = null;
                gvManualEntry_opengl_1.DataBind();
                GridView1_1.DataSource = null;
                GridView1_1.DataBind();
            }
            else if (oc_type == "RADIANT_V" || oc_type == "RADIANT_S")
            {
                gvradiant.DataSource = null;
                gvradiant.DataBind();
                GridView2.DataSource = null;
                GridView2.DataBind();
            }
            else if (oc_type == "WORLDLI")
            {
                gvworldline.DataSource = null;
                gvworldline.DataBind();
                GridView3.DataSource = null;
                GridView3.DataBind();
            }
            
            oc_type = "";
        }



        private void ResetMyPage3()
        {
            formView = "radiant-worldline";
            oc_type = ddlopengltype.SelectedValue;
            ddlopengltype.ClearSelection();
            ddltxndate.Items.Clear();
            ddlaccno.Items.Clear();
            ddlstmtdate.Items.Clear();
            ddluniqueid.Items.Clear();
            ddlcrtype.Items.Clear();
            amtdiff = false;
          
            if (oc_type == "RADIANT_V" || oc_type == "RADIANT_S")
            {
                gvradiant.DataSource = null;
                gvradiant.DataBind();
                GridView2.DataSource = null;
                GridView2.DataBind();
            }
            else if (oc_type == "WORLDLI")
            {
                gvworldline.DataSource = null;
                gvworldline.DataBind();
                GridView3.DataSource = null;
                GridView3.DataBind();
            }

            oc_type = "";
        }

        protected void btnNew_Click(object sender, EventArgs e)
        {
            ViewState["Save_Flag"] = "Insert";
            hfExistingTxnUniqueId.Value = "";
            ResetMyPage();
        }

        protected void btnEdit_Click(object sender, EventArgs e)
        {
            ViewState["Save_Flag"] = "Update";
            ResetMyPage();
            LoadEntityDDL(ddlentityname.SelectedValue, LoadMappedFromDbToForm(hfExistingTxnUniqueId.Value));
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            /********
             * A - APPROVED - DIRECT ADMIN ENTRY APPROVED AUTOMATICALLY
             * CA - CHECKER APPROVED
             * R - REJECTED - CHECKER REJECTS MAKER ENTRY
             * P - PENDING  - MAKER ADDS/UPDATES ENTRY
             * D - DELETED  - DIRECT ADMIN DELETED ENTRY
             * DP - DELETE PENDING - MAKER REQUEST ENTRY TO DELETE
             * DA - DELETE  APPROVED - MAKER REQUEST ENTRY APPROVED BY CHECKER
             */
            try
            {
                if (Session["Mode"].ToString() == "C")
                {

                    if (ViewState["DelFlag"].ToString() == "P")
                    {
                        if (hfExistingTxnUniqueId.Value != "")
                        {
                            manualentry.DeleteManualEntry(hfExistingTxnUniqueId.Value, "R");
                            manualentry.BindManualEntryList(gvManualEntry, Session["FinId"].ToString(), PageName);
                            ViewState["Save_Flag"] = "Manage";
                            ResetMyPage();
                            ShowMsg("Entry rejected!");
                        }
                        else
                        {
                            ShowMsg("Error occurred! Could not delete!");
                        }
                    }
                    else
                    {
                        if (hfExistingTxnUniqueId.Value != "")
                        {
                            manualentry.DeleteManualEntry(hfExistingTxnUniqueId.Value, "R");
                            manualentry.BindManualEntryList(gvManualEntry, Session["FinId"].ToString(), PageName);
                            ViewState["Save_Flag"] = "Manage";
                            ResetMyPage();
                            ShowMsg("Entry rejected!");
                        }
                        else
                        {
                            ShowMsg("Error occurred! Could not delete!");
                        }
                    }
                }

                else if (Session["Mode"].ToString() == "D")
                {
                    if (hfExistingTxnUniqueId.Value != "")
                    {
                        manualentry.DeleteManualEntry(hfExistingTxnUniqueId.Value, "D");
                        manualentry.BindManualEntryList(gvManualEntry, Session["FinId"].ToString(), PageName);
                        ViewState["Save_Flag"] = "Manage";
                        ResetMyPage();
                        ShowMsg("Entry deleted!");
                    }
                    else
                    {
                        ShowMsg("Error occurred! Could not delete!");
                    }
                }

                else if (Session["Mode"].ToString() == "M")
                {
                    if (hfExistingTxnUniqueId.Value != "")
                    {
                        manualentry.DeleteManualEntry(hfExistingTxnUniqueId.Value, "DP");
                        manualentry.BindManualEntryList(gvManualEntry, Session["FinId"].ToString(), PageName);
                        ViewState["Save_Flag"] = "Manage";
                        ResetMyPage();
                        ShowMsg("Entry deleted!");
                    }
                    else
                    {
                        ShowMsg("Error occurred! Could not delete!");
                    }
                }
            }
            catch (Exception ex)
            {
                //objBin.Write("Error Catched: On Deleting the Institution,'" + ex.Message.ToString() + "'", Session["LogFileName"].ToString());
                //objBin.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Financial Details", ex.Message.ToString());
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            if (ViewState["Save_Flag"].ToString() == "Insert" || ViewState["Save_Flag"].ToString() == "View")
            {
                ViewState["Save_Flag"] = "Manage";
                ResetMyPage();
            }
            else
            {
                ViewState["Save_Flag"] = "View";
                SelectMode();
            }
        }

        protected void btnAddNew2_Click(object sender, EventArgs e)
        {
            ShowMsg("Manual entry added successfully");
        }


        protected void btnAddrdwl_Click(object sender, EventArgs e)
        {
            var newRecord_AccNo = "";
            var newRecord_TxnDate = "";
            decimal newRecord_DebitAmt = 0;
            decimal newRecord_CreditAmt = 0;
            decimal newRecord_SumOfDebitAmt = 0;
            decimal newRecord_SumOfCreditAmt = 0;
            decimal newRecord_OpeningBalAmt = 0;
            decimal newRecord_ClosingBalAmt = 0;
            decimal diffAmt = 0;
            var newRecord_MatchFlg = "";
            string returnManualEntry = "";
            var entityFileId = "";
            bool difference = false;

            if (ddlopengltype.SelectedValue == "RADIANT_V" || ddlopengltype.SelectedValue == "RADIANT_S")
            {
                entityFileId = "123";
            }
            else
            {
                entityFileId = "124";
            }
            Dictionary<string, string> formKeyVal = new Dictionary<string, string>();
            Dictionary<string, string> formKeyVal2 = new Dictionary<string, string>();
            string fullQry = "";
                     DataTable dt = new DataTable();
                     dt = manualentry.Getradiandiffer(ddltxndate.SelectedValue, ddlaccno.SelectedValue, Session["FinId"].ToString(), PageName, ddlopengltype.SelectedValue, ddlstmtdate.SelectedValue, ddlcrtype.SelectedValue, ddluniqueid.SelectedValue);
                     if (dt.Rows[0]["DIFFERENCE"].ToString() != "0")
                {
                    difference = true;
                }

                     if (difference == true)
            {

                
                //Request.Form.AllKeys.Where(key => key.Contains("manualEntry")).ToList().ForEach(x => formKeyVal.Add(x, Request.Form[x]));
                List<string> temp = Request.Form.AllKeys.Where(key => key.Contains("manualEntry")).ToList();

                foreach (string key in temp)
                {
                    string[] tempKeyArr = key.Split('$');
                    string tempKey = tempKeyArr.Last().Replace("manualEntry__", "");
                    string tempVal = Request.Form[key];
                    formKeyVal.Add(tempKey, tempVal);
                }

               
                DataTable dt2 = manualentry.BindMappedFieldsForManual(entityFileId, Session["FinId"].ToString(), PageName);
                if (dt2.Rows.Count > 0)
                {
                    for (int i = 0; i < dt2.Rows.Count; i++)
                    {
                        KeyValuePair<string, string> kvpair = formKeyVal.FirstOrDefault(x => x.Key == dt2.Rows[i]["FILE_FLD"].ToString().Replace(" ", "_"));
                        formKeyVal2.Add(dt2.Rows[i]["TBL_FLD"].ToString().Replace(" ", "_"), kvpair.Value.Replace(" ", "_"));
                    }
                }


               
                string manual_status_key = "MANUAL_STATUS";
                string manual_status_val = "";

                manual_status_val = "A";

                string insertQueryPrefix = "INSERT INTO RECON_UPLOAD_MANUAL (TXN_UNIQUE_ID,FIN_ID,ENTITY_ID,TRANSACTION_ID,MANUAL_FILE_ID," + manual_status_key + ",";
                string insertQueryTblName = "";
                string insertQueryIntermediate = ") VALUES (SEQ_TXN_UNIQUE_ID.NEXTVAL,'" + Session["FinId"].ToString() + "','##ENTITYID##','##TRANID##','" + entityFileId + "','" + manual_status_val + "',";
                string insertQueryTblValues = "";

                for (int k = 0; k < formKeyVal2.Count; k++)
                {
                    var tempKeyVal = formKeyVal2.ElementAt(k);
                    if (tempKeyVal.Key != "TXN_UNIQUE_ID")
                    {
                        insertQueryTblName += "," + tempKeyVal.Key;
                        if (tempKeyVal.Value != "" && tempKeyVal.Value != null)
                        {
                            insertQueryTblValues += ",'" + tempKeyVal.Value + "'";

                        }
                        else
                        {
                            insertQueryTblValues += ",NULL";
                        }
                    }
                }

                insertQueryTblName = insertQueryTblName.Remove(0, 1);
                insertQueryTblValues = insertQueryTblValues.Remove(0, 1);
                fullQry = insertQueryPrefix + insertQueryTblName + insertQueryIntermediate + insertQueryTblValues + ")";
            }

            string entityId = manualentry.GetEntityId(entityFileId);

            if (entityId != "")
            {

                string tranID = manualentry.GetTranId(entityFileId, Session["FinId"].ToString());

                if (tranID != "")
                {
                    string[] tranIdQry = tranID.Split(new[] { "||" }, StringSplitOptions.None);

                    for (int l = 0; l < tranIdQry.Length; l++)
                    {
                        var tempKeyVal = formKeyVal2.FirstOrDefault(x => x.Key == tranIdQry[l]);
                        if (tempKeyVal.Value != "" && tempKeyVal.Value != null)
                        {
                            tranIdQry[l] = tempKeyVal.Value;
                        }
                        else
                        {
                            tranIdQry[l] = "";
                        }
                    }

                    string constructedTranId = string.Join("", tranIdQry);
                   

                    fullQry = fullQry.Replace("##TRANID##", constructedTranId).Replace("##ENTITYID##", entityId);
                    if (difference == true)
                    {
                        returnManualEntry = manualentry.MakeManualBRWLTXNEntry(fullQry, ddltxndate.SelectedValue, ddlaccno.SelectedValue, ddlopengltype.SelectedValue);
                    }
                

                    if (returnManualEntry != "")
                    {
                        ShowMsg(returnManualEntry);
                    }
                    else
                    {
                        if (ddlopengltype.SelectedValue == "RADIANT_V" || ddlopengltype.SelectedValue == "RADIANT_S")
                        {
                            newRecord_AccNo = ddlaccno.SelectedValue;
                            newRecord_TxnDate = ddltxndate.SelectedValue;
                            if (difference == true)
                            {
                                foreach (GridViewRow row in GridView2.Rows)
                                {
                                    if (row.RowType == DataControlRowType.DataRow)
                                    {
                                        TextBox tb1 = (row.Cells[2].FindControl("rd_wl_db") as TextBox);
                                        newRecord_DebitAmt = Convert.ToDecimal(tb1.Text);
                                        TextBox tb2 = (row.Cells[3].FindControl("rd_wl_cr") as TextBox);
                                        newRecord_CreditAmt = Convert.ToDecimal(tb2.Text);
                                    }
                                }
                            }

                            DataTable dtTemp = manualentry.Getradiantval(ddltxndate.SelectedValue, ddlaccno.SelectedValue, Session["FinId"].ToString(), ddlopengltype.SelectedValue, PageName, ddlstmtdate.SelectedValue, ddlcrtype.SelectedValue, ddluniqueid.SelectedValue);
                            if (dtTemp.Rows.Count > 0)
                            {
                                decimal tempbkstamt = 0;
                                decimal tempradiantamt = 0;
                                decimal tempOldClosingAmt = 0;
                                decimal tempOldOpeningAmt = 0;
                                decimal tempOldYesterdayOpeningAmt = 0;
                                // Amount Exchange If Negative found
                                if (difference == true)
                                {
                                    if (newRecord_DebitAmt < 0)
                                    {
                                        newRecord_CreditAmt = -(newRecord_DebitAmt);
                                        newRecord_DebitAmt = 0;
                                    }

                                    if (newRecord_CreditAmt < 0)
                                    {
                                        newRecord_DebitAmt = -(newRecord_CreditAmt);
                                        newRecord_CreditAmt = 0;
                                    }
                                }
                                else
                                {
                                    newRecord_DebitAmt = 0;
                                    newRecord_CreditAmt = 0;
                                }
                                tempbkstamt = Convert.ToDecimal(dtTemp.Rows[0]["AMOUNT"].ToString());
                                tempradiantamt = Convert.ToDecimal(dtTemp.Rows[0]["CUML_AMOUNT"].ToString());
                               // tempOldOpeningAmt = Convert.ToDecimal(dtTemp.Rows[0]["OPENING_BAL"].ToString());
                               // tempOldSumOfCreditAmt = Convert.ToDecimal(dtTemp.Rows[0]["CREDIT_SUM_AMT"].ToString());
                               // tempOldSumOfDebitAmt = Convert.ToDecimal(dtTemp.Rows[0]["DEBIT_SUM_AMT"].ToString());
                                newRecord_SumOfDebitAmt = tempbkstamt - tempradiantamt;
                               // newRecord_SumOfCreditAmt = tempbkstamt + newRecord_CreditAmt;
                                //newRecord_ClosingBalAmt = tempOldYesterdayOpeningAmt - newRecord_SumOfDebitAmt + newRecord_SumOfCreditAmt;
                                if (newRecord_DebitAmt > 0)
                                {
                                    diffAmt = newRecord_SumOfDebitAmt - newRecord_DebitAmt;
                                }
                                else
                                {
                                    diffAmt = newRecord_SumOfDebitAmt + newRecord_CreditAmt;
                                }
                                if (diffAmt == 0)
                                {
                                    DataTable dt3 = manualentry.AddAndUpdateradiantwl(ddltxndate.SelectedValue, ddlaccno.SelectedValue, ddlopengltype.SelectedValue, Session["FinId"].ToString(), PageName, ddlstmtdate.SelectedValue, ddlcrtype.SelectedValue, ddluniqueid.SelectedValue);
                                    //taDaTable dt3 = manualentry.checkglOpenClose(ddltxndate.SelectedValue, Session["FinId"].ToString(), PageName);
                                    if (dt3.Rows.Count == 0)
                                    {

                                        ShowMsg("Manual entry added successfully and  File moved for reconcillation!");
                                        ResetMyPage3();
                                    }
                                    else if (dt3.Rows.Count > 0)
                                    {
                                        ShowMsg("Manual entry not added");
                                    }
                                    else
                                    {
                                        ShowMsg("Manual entry not added");
                                    }
                                }
                                else
                                {
                                    ShowMsg("Error occurred! Amounts does not match!");
                                }
                            }
                            else
                            {
                                ShowMsg("Error occurred! The record is not found!");
                            }
                        }
                        else
                        {
                            newRecord_AccNo = ddlaccno.SelectedValue;
                            newRecord_TxnDate = ddltxndate.SelectedValue;
                            if (difference == true)
                            {
                                foreach (GridViewRow row in GridView3.Rows)
                                {
                                    if (row.RowType == DataControlRowType.DataRow)
                                    {
                                        TextBox tb1 = (row.Cells[4].FindControl("rd_wl_db1") as TextBox);
                                        newRecord_DebitAmt = Convert.ToDecimal(tb1.Text);
                                        TextBox tb2 = (row.Cells[5].FindControl("rd_wl_cr1") as TextBox);
                                        newRecord_CreditAmt = Convert.ToDecimal(tb2.Text);
                                    }
                                }
                            }

                            DataTable dtTemp = manualentry.Getradiantval(ddltxndate.SelectedValue, ddlaccno.SelectedValue, Session["FinId"].ToString(), ddlopengltype.SelectedValue, PageName, ddlstmtdate.SelectedValue, ddlcrtype.SelectedValue, ddluniqueid.SelectedValue);
                            if (dtTemp.Rows.Count > 0)
                            {
                                decimal tempbkstamt = 0;
                                decimal tempradiantamt = 0;
                                decimal tempOldClosingAmt = 0;
                                decimal tempOldOpeningAmt = 0;
                                decimal tempOldYesterdayOpeningAmt = 0;
                                // Amount Exchange If Negative found
                                if (difference == true)
                                {
                                if (newRecord_DebitAmt < 0)
                                {
                                    newRecord_CreditAmt = -(newRecord_DebitAmt);
                                    newRecord_DebitAmt = 0;
                                }

                                if (newRecord_CreditAmt < 0)
                                {
                                    newRecord_DebitAmt = -(newRecord_CreditAmt);
                                    newRecord_CreditAmt = 0;
                                }

                                }
                                else
                                {
                                    newRecord_DebitAmt = 0;
                                    newRecord_CreditAmt = 0;
                                }
                                tempbkstamt = Convert.ToDecimal(dtTemp.Rows[0]["AMOUNT"].ToString());
                                tempradiantamt = Convert.ToDecimal(dtTemp.Rows[0]["CUML_AMOUNT"].ToString());
                                // tempOldOpeningAmt = Convert.ToDecimal(dtTemp.Rows[0]["OPENING_BAL"].ToString());
                                // tempOldSumOfCreditAmt = Convert.ToDecimal(dtTemp.Rows[0]["CREDIT_SUM_AMT"].ToString());
                                // tempOldSumOfDebitAmt = Convert.ToDecimal(dtTemp.Rows[0]["DEBIT_SUM_AMT"].ToString());
                                newRecord_SumOfDebitAmt = tempbkstamt - tempradiantamt;
                               // newRecord_SumOfCreditAmt = tempradiantamt + newRecord_CreditAmt;
                                //newRecord_ClosingBalAmt = tempOldYesterdayOpeningAmt - newRecord_SumOfDebitAmt + newRecord_SumOfCreditAmt;
                                if (newRecord_DebitAmt > 0)
                                {
                                    diffAmt = newRecord_SumOfDebitAmt - newRecord_DebitAmt;
                                }
                                else
                                {
                                    diffAmt = newRecord_SumOfDebitAmt + newRecord_CreditAmt;
                                }
                                if (diffAmt == 0)
                                {
                                    DataTable dt3 = manualentry.AddAndUpdateradiantwl(ddltxndate.SelectedValue, ddlaccno.SelectedValue, ddlopengltype.SelectedValue, Session["FinId"].ToString(), PageName, ddlstmtdate.SelectedValue, ddlcrtype.SelectedValue, ddluniqueid.SelectedValue);
                                    //taDaTable dt3 = manualentry.checkglOpenClose(ddltxndate.SelectedValue, Session["FinId"].ToString(), PageName);
                                    if (dt3.Rows.Count == 0)
                                    {
                                        
                                        ShowMsg("Manual entry added successfully and File moved for reconcillation!");
                                        ResetMyPage3();
                                    }
                                    else if ( dt3.Rows.Count > 0)
                                    {
                                        ShowMsg("Manual entry not added");
                                    }
                                    else
                                    {
                                        ShowMsg("Manual entry not added");
                                    }
                                }
                                else
                                {
                                    ShowMsg("Error occurred! Amounts does not match!");
                                }
                            }
                            else
                            {
                                ShowMsg("Error occurred! The record is not found!");
                            }
                        }
                    }

                }
                else
                {
                    ShowMsg("Error occurred! Tran id is not found");
                }

            }
            else
            {
                ShowMsg("Error occurred! Entity is not found");
            }
          
        }

        protected void btnAddNew_Click(object sender, EventArgs e)
        {
            var newRecord_AccNo = "";
            var newRecord_TxnDate = "";
            decimal newRecord_DebitAmt = 0;
            decimal newRecord_CreditAmt = 0;
            decimal newRecord_SumOfDebitAmt = 0;
            decimal newRecord_SumOfCreditAmt = 0;
            decimal newRecord_OpeningBalAmt = 0;
            decimal newRecord_ClosingBalAmt = 0;
            decimal diffAmt = 0;
            var newRecord_MatchFlg = "";
            var entityFileId = "";

            if (ddlopengltype.SelectedValue == "oc_stmt")
            {
                entityFileId = "97";
            }
            else
            {
                entityFileId = "107";
            }

            // Insert into respective tables

            Dictionary<string, string> formKeyVal = new Dictionary<string, string>();
            //Request.Form.AllKeys.Where(key => key.Contains("manualEntry")).ToList().ForEach(x => formKeyVal.Add(x, Request.Form[x]));
            List<string> temp = Request.Form.AllKeys.Where(key => key.Contains("manualEntry")).ToList();

            foreach (string key in temp)
            {
                string[] tempKeyArr = key.Split('$');
                string tempKey = tempKeyArr.Last().Replace("manualEntry__", "");
                string tempVal = Request.Form[key];
                formKeyVal.Add(tempKey, tempVal);
            }

            Dictionary<string, string> formKeyVal2 = new Dictionary<string, string>();
            DataTable dt2 = manualentry.BindMappedFieldsForManual(entityFileId, Session["FinId"].ToString(), PageName);
            if (dt2.Rows.Count > 0)
            {
                for (int i = 0; i < dt2.Rows.Count; i++)
                {
                    KeyValuePair<string, string> kvpair = formKeyVal.FirstOrDefault(x => x.Key == dt2.Rows[i]["FILE_FLD"].ToString().Replace(" ", "_"));
                    formKeyVal2.Add(dt2.Rows[i]["TBL_FLD"].ToString().Replace(" ", "_"), kvpair.Value.Replace(" ", "_"));
                }
            }


            string fullQry = "";
            string manual_status_key = "MANUAL_STATUS";
            string manual_status_val = "";

            manual_status_val = "A";

            string insertQueryPrefix = "INSERT INTO RECON_UPLOAD_MANUAL (TXN_UNIQUE_ID,FIN_ID,ENTITY_ID,TRANSACTION_ID,MANUAL_FILE_ID," + manual_status_key + ",";
            string insertQueryTblName = "";
            string insertQueryIntermediate = ") VALUES (SEQ_TXN_UNIQUE_ID.NEXTVAL,'" + Session["FinId"].ToString() + "','##ENTITYID##','##TRANID##','" + entityFileId + "','" + manual_status_val + "',";
            string insertQueryTblValues = "";

            for (int k = 0; k < formKeyVal2.Count; k++)
            {
                var tempKeyVal = formKeyVal2.ElementAt(k);
                if (tempKeyVal.Key != "TXN_UNIQUE_ID")
                {
                    insertQueryTblName += "," + tempKeyVal.Key;
                    if (tempKeyVal.Value != "" && tempKeyVal.Value != null)
                    {
                        insertQueryTblValues += ",'" + tempKeyVal.Value + "'";

                    }
                    else
                    {
                        insertQueryTblValues += ",NULL";
                    }
                }
            }

            insertQueryTblName = insertQueryTblName.Remove(0, 1);
            insertQueryTblValues = insertQueryTblValues.Remove(0, 1);
            fullQry = insertQueryPrefix + insertQueryTblName + insertQueryIntermediate + insertQueryTblValues + ")";

            string entityId = manualentry.GetEntityId(entityFileId);

            if (entityId != "")
            {

                string tranID = manualentry.GetTranId(entityFileId, Session["FinId"].ToString());

                if (tranID != "")
                {
                    string[] tranIdQry = tranID.Split(new[] { "||" }, StringSplitOptions.None);

                    for (int l = 0; l < tranIdQry.Length; l++)
                    {
                        var tempKeyVal = formKeyVal2.FirstOrDefault(x => x.Key == tranIdQry[l]);
                        if (tempKeyVal.Value != "" && tempKeyVal.Value != null)
                        {
                            tranIdQry[l] = tempKeyVal.Value;
                        }
                        else
                        {
                            tranIdQry[l] = "";
                        }
                    }

                    string constructedTranId = string.Join("", tranIdQry);

                    fullQry = fullQry.Replace("##TRANID##", constructedTranId).Replace("##ENTITYID##", entityId);

                    string returnManualEntry = manualentry.MakeManualBRWLTXNEntry(fullQry, ddltxndate.SelectedValue, ddlaccno.SelectedValue, ddlopengltype.SelectedValue);

                    if (returnManualEntry != "")
                    {
                        ShowMsg(returnManualEntry);
                    }
                    else
                    {
                        if (ddlopengltype.SelectedValue == "oc_stmt")
                        {
                            newRecord_AccNo = ddlaccno.SelectedValue;
                            newRecord_TxnDate = ddltxndate.SelectedValue;
                            foreach (GridViewRow row in GridView1.Rows)
                            {
                                if (row.RowType == DataControlRowType.DataRow)
                                {
                                    TextBox tb1 = (row.Cells[2].FindControl("oc_me_add_da") as TextBox);
                                    newRecord_DebitAmt = Convert.ToDecimal(tb1.Text);
                                    TextBox tb2 = (row.Cells[3].FindControl("oc_me_add_ca") as TextBox);
                                    newRecord_CreditAmt = Convert.ToDecimal(tb2.Text);
                                }
                            }

                            DataTable dtTemp = manualentry.GetStmtOpenClose(ddltxndate.SelectedValue, ddlaccno.SelectedValue, Session["FinId"].ToString(), "STMT", PageName);
                            if (dtTemp.Rows.Count > 0)
                            {
                                decimal tempOldSumOfCreditAmt = 0;
                                decimal tempOldSumOfDebitAmt = 0;
                                decimal tempOldClosingAmt = 0;
                                decimal tempOldOpeningAmt = 0;
                                decimal tempOldYesterdayOpeningAmt = 0;
                                // Amount Exchange If Negative found
                                if (newRecord_DebitAmt < 0)
                                {
                                    newRecord_CreditAmt = -(newRecord_DebitAmt);
                                    newRecord_DebitAmt = 0;
                                }

                                if (newRecord_CreditAmt < 0)
                                {
                                    newRecord_DebitAmt = -(newRecord_CreditAmt);
                                    newRecord_CreditAmt = 0;
                                }
                                tempOldYesterdayOpeningAmt = Convert.ToDecimal(dtTemp.Rows[0]["YESTERDAY_CLOSING_BAL"].ToString());
                                tempOldClosingAmt = Convert.ToDecimal(dtTemp.Rows[0]["CLOSING_BAL"].ToString());
                                tempOldOpeningAmt = Convert.ToDecimal(dtTemp.Rows[0]["OPENING_BAL"].ToString());
                                tempOldSumOfCreditAmt = Convert.ToDecimal(dtTemp.Rows[0]["CREDIT_SUM_AMT"].ToString());
                                tempOldSumOfDebitAmt = Convert.ToDecimal(dtTemp.Rows[0]["DEBIT_SUM_AMT"].ToString());
                                newRecord_SumOfDebitAmt = tempOldSumOfDebitAmt + newRecord_DebitAmt;
                                newRecord_SumOfCreditAmt = tempOldSumOfCreditAmt + newRecord_CreditAmt;
                                newRecord_ClosingBalAmt = tempOldYesterdayOpeningAmt - newRecord_SumOfDebitAmt + newRecord_SumOfCreditAmt;
                                diffAmt = tempOldOpeningAmt - newRecord_ClosingBalAmt;
                                if (diffAmt == 0)
                                {
                                    string result = manualentry.AddAndUpdateManualEntry(newRecord_CreditAmt.ToString("0.##"), newRecord_DebitAmt.ToString("0.##"), newRecord_SumOfCreditAmt.ToString("0.##"), newRecord_SumOfDebitAmt.ToString("0.##"), tempOldOpeningAmt.ToString("0.##"), newRecord_ClosingBalAmt.ToString("0.##"), ddltxndate.SelectedValue, ddlaccno.SelectedValue, "STMT", Session["FinId"].ToString(), PageName);
                                    DataTable dt = manualentry.checkStmtOpenClose(ddltxndate.SelectedValue, Session["FinId"].ToString(), PageName);
                                   
                                    if (result == ""&&dt.Rows.Count == 0)
                                    {
                                         manualentry.movement(ddltxndate.SelectedValue, "STMT");
                                        ShowMsg("Manual entry added successfully and moved for reconcillation!");
                                        ResetMyPage2();
                                    }
                                    else if (result == ""&&dt.Rows.Count > 0)
                                    {
                                        ShowMsg("Manual entry added successfully");
                                        ResetMyPage2();
                                    }
                                    else
                                    {
                                        ShowMsg(result);
                                    }
                                }
                                else
                                {
                                    ShowMsg("Error occurred! Amounts does not match!");
                                }
                            }
                            else
                            {
                                ShowMsg("Error occurred! The record is not found!");
                            }
                        }
                        else {
                            newRecord_AccNo = ddlaccno.SelectedValue;
                            newRecord_TxnDate = ddltxndate.SelectedValue;
                            foreach (GridViewRow row in GridView1_1.Rows)
                            {
                                if (row.RowType == DataControlRowType.DataRow)
                                {
                                    TextBox tb1 = (row.Cells[2].FindControl("oc_me_add_da") as TextBox);
                                    newRecord_DebitAmt = Convert.ToDecimal(tb1.Text);
                                    TextBox tb2 = (row.Cells[3].FindControl("oc_me_add_ca") as TextBox);
                                    newRecord_CreditAmt = Convert.ToDecimal(tb2.Text);
                                }
                            }

                            DataTable dtTemp = manualentry.GetStmtOpenClose(ddltxndate.SelectedValue, ddlaccno.SelectedValue, Session["FinId"].ToString(), "GL", PageName);
                            if (dtTemp.Rows.Count > 0)
                            {
                                decimal tempOldSumOfCreditAmt = 0;
                                decimal tempOldSumOfDebitAmt = 0;
                                decimal tempOldClosingAmt = 0;
                                decimal tempOldOpeningAmt = 0;
                                decimal tempOldYesterdayOpeningAmt = 0;
                                // Amount Exchange If Negative found
                                if (newRecord_DebitAmt < 0)
                                {
                                    newRecord_CreditAmt = -(newRecord_DebitAmt);
                                    newRecord_DebitAmt = 0;
                                }

                                if (newRecord_CreditAmt < 0)
                                {
                                    newRecord_DebitAmt = -(newRecord_CreditAmt);
                                    newRecord_CreditAmt = 0;
                                }
                                tempOldYesterdayOpeningAmt = Convert.ToDecimal(dtTemp.Rows[0]["YESTERDAY_CLOSING_BAL"].ToString());
                                tempOldClosingAmt = Convert.ToDecimal(dtTemp.Rows[0]["CLOSING_BALANCE"].ToString());
                                tempOldOpeningAmt = Convert.ToDecimal(dtTemp.Rows[0]["LCY_BALANCE"].ToString());
                                tempOldSumOfCreditAmt = Convert.ToDecimal(dtTemp.Rows[0]["CREDIT"].ToString());
                                tempOldSumOfDebitAmt = Convert.ToDecimal(dtTemp.Rows[0]["DEBIT"].ToString());
                                newRecord_SumOfDebitAmt = tempOldSumOfDebitAmt + newRecord_DebitAmt;
                                newRecord_SumOfCreditAmt = tempOldSumOfCreditAmt + newRecord_CreditAmt;
                                newRecord_ClosingBalAmt = tempOldYesterdayOpeningAmt - newRecord_SumOfDebitAmt + newRecord_SumOfCreditAmt;
                                diffAmt = tempOldOpeningAmt - newRecord_ClosingBalAmt;
                                if (diffAmt == 0)
                                {
                                    string result = manualentry.AddAndUpdateManualEntry(newRecord_CreditAmt.ToString("0.##"), newRecord_DebitAmt.ToString("0.##"), newRecord_SumOfCreditAmt.ToString("0.##"), newRecord_SumOfDebitAmt.ToString("0.##"), tempOldOpeningAmt.ToString("0.##"), newRecord_ClosingBalAmt.ToString("0.##"), ddltxndate.SelectedValue, ddlaccno.SelectedValue, "GL" , Session["FinId"].ToString(), PageName);
                                    DataTable dt3 = manualentry.checkglOpenClose(ddltxndate.SelectedValue, Session["FinId"].ToString(), PageName, ddlaccno.SelectedValue);
                                    if (result == "" && dt3.Rows.Count == 0)
                                    {
                                        manualentry.movement(ddltxndate.SelectedValue, "GL");
                                        ShowMsg("Manual entry added successfully and '" + ddltxndate.SelectedValue + "' File moved for reconcillation!");
                                        ResetMyPage2();
                                    }
                                    else if (result == "" && dt3.Rows.Count > 0)
                                    {
                                        ShowMsg("Manual entry added successfully");
                                    }
                                    else
                                    {
                                        ShowMsg(result);
                                    }
                                }
                                else
                                {
                                    ShowMsg("Error occurred! Amounts does not match!");
                                }
                            }
                            else
                            {
                                ShowMsg("Error occurred! The record is not found!");
                            }
                        }
                    }

                }
                else
                {
                    ShowMsg("Error occurred! Tran id is not found");
                }

            }
            else
            {
                ShowMsg("Error occurred! Entity is not found");
            }
            // ------------
        }

        private string ChangeDateFormat(string inputFormat, string outputFormat, string inputDate)
        {
            DateTime dateTime;
            if (DateTime.TryParseExact(inputDate, inputFormat, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out dateTime))
            {
                return dateTime.ToString(outputFormat);
            }
            return inputDate;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (ddlentityname.SelectedValue != "st_opn_clse" && ddlentityname.SelectedValue != "gl_opn_clse")
            {
                // dynamic fields
                if (Session["Mode"].ToString() == "C")
                {
                    if (hfExistingTxnUniqueId.Value != "")
                    {
                        string fullQry = "";
                        string updateQueryPrefix = "UPDATE RECON_UPLOAD_MANUAL SET MANUAL_STATUS='CA' ";
                        string updateQueryIntermediate = "";
                        string updateQuerySuffix = "WHERE TXN_UNIQUE_ID='" + hfExistingTxnUniqueId.Value + "'";

                        fullQry = updateQueryPrefix + updateQueryIntermediate + updateQuerySuffix;
                        string returnManualEntry = manualentry.MakeManualBREntry(fullQry);

                        if (returnManualEntry != "")
                        {
                            ShowMsg(returnManualEntry);
                        }
                        else
                        {
                            string msgSuffix = "";

                            ShowMsg("Manual entry approved successfully!" + msgSuffix);

                            manualentry.ApprovedManualEntry(hfExistingTxnUniqueId.Value, hfExistingEntityId.Value);

                            manualentry.BindManualEntryList(gvManualEntry, Session["FinId"].ToString(), PageName);
                            ViewState["Save_Flag"] = "Manage";
                            ResetMyPage();
                        }

                    }
                }
                else if (Session["Mode"].ToString() == "M" || Session["Mode"].ToString() == "D")
                {
                    var tbb = solutions.Controls.OfType<TextBox>().Select(textBox => textBox.Text);
                    Dictionary<string, string> formKeyVal = new Dictionary<string, string>();
                    //Request.Form.AllKeys.Where(key => key.Contains("manualEntry")).ToList().ForEach(x => formKeyVal.Add(x, Request.Form[x]));
                    List<string> temp = Request.Form.AllKeys.Where(key => key.Contains("manualEntry")).ToList();

                    foreach (string key in temp)
                    {
                        string[] tempKeyArr = key.Split('$');
                        string tempKey = tempKeyArr.Last().Replace("manualEntry__", "");
                        string tempVal = Request.Form[key];
                        formKeyVal.Add(tempKey, tempVal);
                    }

                    Dictionary<string, string> formKeyVal2 = new Dictionary<string, string>();
                    DataTable dt2 = manualentry.BindMappedFieldsForManual(ddlentityname.SelectedValue, Session["FinId"].ToString(), PageName);
                    if (dt2.Rows.Count > 0)
                    {
                        for (int i = 0; i < dt2.Rows.Count; i++)
                        {
                            KeyValuePair<string, string> kvpair = formKeyVal.FirstOrDefault(x => x.Key == dt2.Rows[i]["FILE_FLD"].ToString().Replace(" ", "_"));
                            formKeyVal2.Add(dt2.Rows[i]["TBL_FLD"].ToString().Replace(" ", "_"), kvpair.Value.Replace(" ", "_"));
                        }
                    }


                    string fullQry = "";
                    string manual_status_key = "MANUAL_STATUS";
                    string manual_status_val = "";

                    if (Session["Mode"].ToString() == "M")
                    {
                        manual_status_val = "P";
                    }
                    else if (Session["Mode"].ToString() == "D")
                    {
                        manual_status_val = "A";
                    }
                    else
                    {
                        manual_status_val = "P";
                    }

                    if (ViewState["Save_Flag"].ToString() == "Insert")
                    {
                        string insertQueryPrefix = "INSERT INTO RECON_UPLOAD_MANUAL (TXN_UNIQUE_ID,FIN_ID,ENTITY_ID,TRANSACTION_ID,MANUAL_FILE_ID," + manual_status_key + ",";
                        string insertQueryTblName = "";
                        string insertQueryIntermediate = ") VALUES (SEQ_TXN_UNIQUE_ID.NEXTVAL,'" + Session["FinId"].ToString() + "','##ENTITYID##','##TRANID##','" + ddlentityname.SelectedValue + "','" + manual_status_val + "',";
                        string insertQueryTblValues = "";

                        for (int k = 0; k < formKeyVal2.Count; k++)
                        {
                            var tempKeyVal = formKeyVal2.ElementAt(k);
                            if (tempKeyVal.Key != "TXN_UNIQUE_ID")
                            {
                                insertQueryTblName += "," + tempKeyVal.Key;
                                if (tempKeyVal.Value != "" && tempKeyVal.Value != null)
                                {
                                    insertQueryTblValues += ",'" + tempKeyVal.Value + "'";

                                }
                                else
                                {
                                    insertQueryTblValues += ",NULL";
                                }
                            }
                        }

                        insertQueryTblName = insertQueryTblName.Remove(0, 1);
                        insertQueryTblValues = insertQueryTblValues.Remove(0, 1);
                        fullQry = insertQueryPrefix + insertQueryTblName + insertQueryIntermediate + insertQueryTblValues + ")";
                    }
                    else
                    {
                        if (hfExistingTxnUniqueId.Value != "")
                        {
                            string updateQueryPrefix = "UPDATE RECON_UPLOAD_MANUAL SET TRANSACTION_ID='##TRANID##',MANUAL_STATUS='" + manual_status_val + "',";
                            string updateQueryIntermediate = "";
                            string updateQuerySuffix = " WHERE TXN_UNIQUE_ID='" + hfExistingTxnUniqueId.Value + "'";

                            for (int k = 0; k < formKeyVal2.Count; k++)
                            {
                                var tempKeyVal = formKeyVal2.ElementAt(k);
                                if (tempKeyVal.Key != "TXN_UNIQUE_ID")
                                {
                                    var tempVal = "";
                                    if (tempKeyVal.Value != "" && tempKeyVal.Value != null)
                                    {
                                        tempVal = "'" + tempKeyVal.Value + "'";
                                    }
                                    else
                                    {
                                        tempVal += "NULL";
                                    }
                                    updateQueryIntermediate += "," + tempKeyVal.Key + "=" + tempVal + "";
                                }
                            }
                            updateQueryIntermediate = updateQueryIntermediate.Remove(0, 1);
                            fullQry = updateQueryPrefix + updateQueryIntermediate + updateQuerySuffix;
                        }

                    }


                    string entityId = manualentry.GetEntityId(ddlentityname.SelectedValue);

                    if (entityId != "")
                    {


                        string tranID = manualentry.GetTranId(ddlentityname.SelectedValue, Session["FinId"].ToString());

                        if (tranID != "")
                        {
                            string[] tranIdQry = tranID.Split(new[] { "||" }, StringSplitOptions.None);

                            for (int l = 0; l < tranIdQry.Length; l++)
                            {
                                var tempKeyVal = formKeyVal2.FirstOrDefault(x => x.Key == tranIdQry[l]);
                                if (tempKeyVal.Value != "" && tempKeyVal.Value != null)
                                {
                                    tranIdQry[l] = tempKeyVal.Value;
                                }
                                else
                                {
                                    tranIdQry[l] = "";
                                }
                            }

                            string constructedTranId = string.Join("", tranIdQry);

                            if (ViewState["Save_Flag"].ToString() == "Insert")
                            {
                                fullQry = fullQry.Replace("##TRANID##", constructedTranId).Replace("##ENTITYID##", entityId);
                            }
                            else
                            {
                                fullQry = fullQry.Replace("##TRANID##", constructedTranId);
                            }



                            string returnManualEntry = manualentry.MakeManualBREntry(fullQry);

                            if (returnManualEntry != "")
                            {
                                ShowMsg(returnManualEntry);
                            }
                            else
                            {
                                string msgSuffix = "";
                                if (Session["Mode"].ToString() == "M")
                                {
                                    msgSuffix = " and, waiting for approval!!";
                                }
                                else if (Session["Mode"].ToString() == "D")
                                {
                                    msgSuffix = "";
                                    manualentry.ApprovedManualEntry(hfExistingTxnUniqueId.Value, hfExistingEntityId.Value);
                                }
                                if (ViewState["Save_Flag"].ToString() == "Insert")
                                {
                                    ShowMsg("Manual entry added successfully!" + msgSuffix);
                                }
                                else
                                {
                                    ShowMsg("Manual entry updated successfully!" + msgSuffix);
                                }
                                manualentry.BindManualEntryList(gvManualEntry, Session["FinId"].ToString(), PageName);
                                ViewState["Save_Flag"] = "Manage";
                                ResetMyPage();
                            }

                        }
                        else
                        {
                            ShowMsg("Error occurred! Tran id is not found");
                        }

                    }
                    else
                    {
                        ShowMsg("Error occurred! Entity is not found");
                    }
                }
            }
            else {
                Dictionary<string, string> formKeyVal = new Dictionary<string, string>();
                List<string> temp = Request.Form.AllKeys.Where(key => key.Contains("manualEntry")).ToList();
                foreach (string key in temp)
                {
                    string[] tempKeyArr = key.Split('$');
                    string tempKey = tempKeyArr.Last().Replace("manualEntry__", "");
                    string tempVal = Request.Form[key];
                    formKeyVal.Add(tempKey, tempVal);
                }

                string tblNameForOpenClose = (ddlentityname.SelectedValue == "st_opn_clse") ? "RECON_BKST_CL_BAL_F2" : "RECON_GL_OPENCLOSE";

                string insertQueryPrefix = "INSERT INTO " + tblNameForOpenClose + " (";
                string insertQueryColName = "";
                string insertQueryIntermediate = ") VALUES (";
                string insertQueryColValues = "";

                string fullQry = "";

                for (int k = 0; k < formKeyVal.Count; k++)
                {
                    var tempKeyVal = formKeyVal.ElementAt(k);
                    insertQueryColName += "," + tempKeyVal.Key;
                    if (tempKeyVal.Value != "" && tempKeyVal.Value != null)
                    {
                        insertQueryColValues += ",'" + tempKeyVal.Value + "'";

                    }
                    else
                    {
                        insertQueryColValues += ",NULL";
                    }
                }

                insertQueryColName = insertQueryColName.Remove(0, 1);
                insertQueryColValues = insertQueryColValues.Remove(0, 1);
                fullQry = insertQueryPrefix + insertQueryColName + insertQueryIntermediate + insertQueryColValues + ")";

                string returnManualEntry = manualentry.MakeManualBREntry(fullQry);

                if (returnManualEntry != "")
                {
                    ShowMsg(returnManualEntry);
                }
                else
                {
                    if (ViewState["Save_Flag"].ToString() == "Insert")
                    {
                        ShowMsg("Manual entry added successfully!");
                    }
                    else
                    {
                        ShowMsg("Manual entry updated successfully!");
                    }
                    manualentry.BindManualEntryList(gvManualEntry, Session["FinId"].ToString(), PageName);
                    ViewState["Save_Flag"] = "Manage";
                    ResetMyPage();
                }
            }
        }

        private void LoadEntityDDL(string selEntityName, Dictionary<string, string> mappedValues = null, bool enableAllFields = true)
        {
            DataTable dt = manualentry.BindBRVirtualField(selEntityName, Session["FinId"].ToString(), PageName);

            Dictionary<string, string> formKeyVal2 = new Dictionary<string, string>();
            DataTable dt2 = manualentry.BindMappedFieldsForManual(selEntityName, Session["FinId"].ToString(), PageName);

            if (dt2.Rows.Count > 0)
            {

                for (int i = 0; i < dt2.Rows.Count; i++)
                {
                    if (formKeyVal2.Count(x => x.Key == dt2.Rows[i]["FILE_FLD"].ToString().Replace(" ", "_")) == 0)
                    {
                        int fieldDuplicateCount = dt2.AsEnumerable().Count(x => x.Field<string>("FILE_FLD") == dt2.Rows[i]["FILE_FLD"].ToString());

                        if (fieldDuplicateCount > 1)
                        {
                            DataRow fieldDataRow1 = dt2.AsEnumerable().FirstOrDefault(x => x.Field<string>("FILE_FLD") == dt2.Rows[i]["FILE_FLD"].ToString() && x.Field<string>("DATA_TYPE") == "DATE");
                            DataRow fieldDataRow2 = dt2.AsEnumerable().FirstOrDefault(x => x.Field<string>("FILE_FLD") == dt2.Rows[i]["FILE_FLD"].ToString() && x.Field<string>("DATA_TYPE") != "DATE");
                            if (fieldDataRow1 != null)
                            {
                                if (fieldDataRow1.Field<string>("FLD_FUNC_SCRIPT") != "" && fieldDataRow1.Field<string>("FLD_FUNC_SCRIPT") != null)
                                {
                                    formKeyVal2.Add(fieldDataRow2.Field<string>("FILE_FLD").ToString().Replace(" ", "_"), fieldDataRow2.Field<string>("DATA_TYPE").ToString() + "^" + fieldDataRow2.Field<decimal>("DATA_CHAR_LENGTH").ToString() + "^" + fieldDataRow2.Field<string>("NULLABLE").ToString());
                                }
                                else
                                {
                                    formKeyVal2.Add(fieldDataRow1.Field<string>("FILE_FLD").ToString().Replace(" ", "_"), fieldDataRow1.Field<string>("DATA_TYPE").ToString() + "^" + fieldDataRow1.Field<decimal>("DATA_CHAR_LENGTH").ToString() + "^" + fieldDataRow1.Field<string>("NULLABLE").ToString());
                                }
                            }
                            else if (fieldDataRow2 != null)
                            {
                                formKeyVal2.Add(fieldDataRow2.Field<string>("FILE_FLD").ToString().Replace(" ", "_"), fieldDataRow2.Field<string>("DATA_TYPE").ToString() + "^" + fieldDataRow2.Field<decimal>("DATA_CHAR_LENGTH").ToString() + "^" + fieldDataRow2.Field<string>("NULLABLE").ToString());
                            }
                        }
                        else
                        {
                            formKeyVal2.Add(dt2.Rows[i]["FILE_FLD"].ToString().Replace(" ", "_"), dt2.Rows[i]["DATA_TYPE"].ToString() + "^" + dt2.Rows[i]["DATA_CHAR_LENGTH"].ToString() + "^" + dt2.Rows[i]["NULLABLE"].ToString());
                        }
                    }
                }
            }


            //if (dt2.Rows.Count > 0)
            //{
            //    for (int i = 0; i < dt2.Rows.Count; i++)
            //    {
            //        if (formKeyVal2.Count(x => x.Key == dt2.Rows[i]["FILE_FLD"].ToString().Replace(" ", "_")) == 0)
            //        {
            //            formKeyVal2.Add(dt2.Rows[i]["FILE_FLD"].ToString().Replace(" ", "_"), dt2.Rows[i]["DATA_TYPE"].ToString() + "^" + dt2.Rows[i]["DATA_CHAR_LENGTH"].ToString() + "^" + dt2.Rows[i]["NULLABLE"].ToString());
            //        }
            //    }

            //    for (int i = 0; i < dt2.Rows.Count; i++)
            //    {
            //        if (formKeyVal2.Count(x => x.Key == dt2.Rows[i]["FILE_FLD"].ToString().Replace(" ", "_")) == 0)
            //        {
            //            formKeyVal2.Add(dt2.Rows[i]["FILE_FLD"].ToString().Replace(" ", "_"), dt2.Rows[i]["DATA_TYPE"].ToString() + "^" + dt2.Rows[i]["DATA_CHAR_LENGTH"].ToString() + "^" + dt2.Rows[i]["NULLABLE"].ToString());
            //        }
            //    }
            //}

            string Msg = string.Empty;

            if (dt.Rows.Count > 0)
            {
                TableRow row = new TableRow();
                int k = 0;
                for (int i = 0; i < dt.Rows.Count * 2; i++)
                {
                    if (i % 6 == 0)
                    {
                        row = new TableRow();
                    }
                    TableCell cell = new TableCell();

                    if ((i + 1) % 2 == 0)
                    {
                        KeyValuePair<string, string> kvpair = formKeyVal2.FirstOrDefault(x => x.Key == dt.Rows[k]["FIELD_NAME"].ToString().Replace(" ", "_"));
                        string[] fld_Fields = kvpair.Value.Split('^');
                        string fld_DataType = fld_Fields[0];
                        string fld_CharLen = fld_Fields[1];
                        string fld_Nullable = fld_Fields[2];

                        TextBox tb = new TextBox();
                        tb.CssClass = "txt inputofmanualentry";
                        tb.Attributes.Add("data-manual-optionable", (dt.Rows[k]["FIELD_AVAILABILITY"].ToString() == "O") ? "true" : "false");
                        //tb.MaxLength = Convert.ToInt32(dt.Rows[k]["FIELD_LENGTH"].ToString());
                        int lengthOfTheUploadField = Convert.ToInt32(fld_CharLen);
                        int lengthOfTheFileField = Convert.ToInt32(dt.Rows[k]["FIELD_LENGTH"].ToString());

                        tb.MaxLength = (lengthOfTheFileField <= lengthOfTheUploadField) ? lengthOfTheFileField : lengthOfTheUploadField;
                        tb.ID = "manualEntry__" + dt.Rows[k]["FIELD_NAME"].ToString().Replace(" ", "_") + "";

                        if (mappedValues != null)
                        {
                            var tempKeyValForTb = mappedValues.FirstOrDefault(x => x.Key == dt.Rows[k]["FIELD_NAME"].ToString().Replace(" ", "_"));
                            if (fld_DataType == "DATE")
                            {
                                tb.Text = tempKeyValForTb.Value.Substring(0, 9);
                            }
                            else
                            {
                                tb.Text = tempKeyValForTb.Value;
                            }


                        }

                        if (fld_DataType == "DATE")
                        {
                            tb.CssClass = "txt inputofmanualentry manual_entry_datepicker";
                        }
                        else
                        {
                            switch (dt.Rows[k]["FIELD_TYPE"].ToString())
                            {
                                case "A":
                                    //  alpha numeric
                                    break;
                                case "N":
                                    //  numeric
                                    tb.Attributes.Add("onBlur", "return manualValidation_Numeric(this.value);");
                                    break;
                                case "D":
                                    //  date
                                    tb.CssClass = "txt inputofmanualentry manual_entry_datepicker";
                                    break;
                                case "S":
                                    //  special char
                                    break;
                                case "M":
                                    //  alpha numeric special char
                                    break;
                            }
                        }

                        tb.Enabled = enableAllFields;

                        cell.Controls.Add(tb);
                        if (dt.Rows[k]["FIELD_AVAILABILITY"].ToString() == "M")
                        {
                            var fontTag = new HtmlGenericControl("font");
                            fontTag.InnerHtml = "*";
                            fontTag.Attributes.Add("style", "color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;");
                            cell.Controls.Add(fontTag);
                        }
                        k++;
                    }
                    else
                    {
                        Label lbl = new Label();
                        lbl.CssClass = "lbl";
                        lbl.Text = dt.Rows[k]["FIELD_NAME"].ToString();
                        cell.Controls.Add(lbl);
                    }
                    row.Cells.Add(cell);
                    if ((i + 1) % 6 == 0 || i == (dt.Rows.Count * 2) - 1)
                    {
                        solutions.Rows.Add(row);
                        TableRow row1 = new TableRow();
                        TableRow row2 = new TableRow();
                        TableRow row3 = new TableRow();
                        solutions.Rows.Add(row1);
                        solutions.Rows.Add(row2);
                        solutions.Rows.Add(row3);
                    }
                }
            }
            else
            {
                Msg = "There is no file field map configuration done for this source/file";
                if (Msg != string.Empty)
                {
                    ShowMsg(Msg);
                }
            }
            formView = "file";
        }

        private void LoadEntityDDLForOpenClose(string selEntityName, Dictionary<string, string> ignoreFields)
        {
            DataTable dt = manualentry.BindBRVirtualField(selEntityName, Session["FinId"].ToString(), PageName);

            Dictionary<string, string> formKeyVal2 = new Dictionary<string, string>();
            DataTable dt2 = manualentry.BindMappedFieldsForManual(selEntityName, Session["FinId"].ToString(), PageName);

            if (dt2.Rows.Count > 0)
            {

                for (int i = 0; i < dt2.Rows.Count; i++)
                {
                    if (formKeyVal2.Count(x => x.Key == dt2.Rows[i]["FILE_FLD"].ToString().Replace(" ", "_")) == 0)
                    {
                        int fieldDuplicateCount = dt2.AsEnumerable().Count(x => x.Field<string>("FILE_FLD") == dt2.Rows[i]["FILE_FLD"].ToString());

                        if (fieldDuplicateCount > 1)
                        {
                            DataRow fieldDataRow1 = dt2.AsEnumerable().FirstOrDefault(x => x.Field<string>("FILE_FLD") == dt2.Rows[i]["FILE_FLD"].ToString() && x.Field<string>("DATA_TYPE") == "DATE");
                            DataRow fieldDataRow2 = dt2.AsEnumerable().FirstOrDefault(x => x.Field<string>("FILE_FLD") == dt2.Rows[i]["FILE_FLD"].ToString() && x.Field<string>("DATA_TYPE") != "DATE");
                            if (fieldDataRow1 != null)
                            {
                                if (fieldDataRow1.Field<string>("FLD_FUNC_SCRIPT") != "" && fieldDataRow1.Field<string>("FLD_FUNC_SCRIPT") != null)
                                {
                                    formKeyVal2.Add(fieldDataRow2.Field<string>("FILE_FLD").ToString().Replace(" ", "_"), fieldDataRow2.Field<string>("DATA_TYPE").ToString() + "^" + fieldDataRow2.Field<decimal>("DATA_CHAR_LENGTH").ToString() + "^" + fieldDataRow2.Field<string>("NULLABLE").ToString());
                                }
                                else
                                {
                                    formKeyVal2.Add(fieldDataRow1.Field<string>("FILE_FLD").ToString().Replace(" ", "_"), fieldDataRow1.Field<string>("DATA_TYPE").ToString() + "^" + fieldDataRow1.Field<decimal>("DATA_CHAR_LENGTH").ToString() + "^" + fieldDataRow1.Field<string>("NULLABLE").ToString());
                                }
                            }
                            else if (fieldDataRow2 != null)
                            {
                                formKeyVal2.Add(fieldDataRow2.Field<string>("FILE_FLD").ToString().Replace(" ", "_"), fieldDataRow2.Field<string>("DATA_TYPE").ToString() + "^" + fieldDataRow2.Field<decimal>("DATA_CHAR_LENGTH").ToString() + "^" + fieldDataRow2.Field<string>("NULLABLE").ToString());
                            }
                        }
                        else
                        {
                            formKeyVal2.Add(dt2.Rows[i]["FILE_FLD"].ToString().Replace(" ", "_"), dt2.Rows[i]["DATA_TYPE"].ToString() + "^" + dt2.Rows[i]["DATA_CHAR_LENGTH"].ToString() + "^" + dt2.Rows[i]["NULLABLE"].ToString());
                        }
                    }
                }
            }


            //if (dt2.Rows.Count > 0)
            //{
            //    for (int i = 0; i < dt2.Rows.Count; i++)
            //    {
            //        if (formKeyVal2.Count(x => x.Key == dt2.Rows[i]["FILE_FLD"].ToString().Replace(" ", "_")) == 0)
            //        {
            //            formKeyVal2.Add(dt2.Rows[i]["FILE_FLD"].ToString().Replace(" ", "_"), dt2.Rows[i]["DATA_TYPE"].ToString() + "^" + dt2.Rows[i]["DATA_CHAR_LENGTH"].ToString() + "^" + dt2.Rows[i]["NULLABLE"].ToString());
            //        }
            //    }

            //    for (int i = 0; i < dt2.Rows.Count; i++)
            //    {
            //        if (formKeyVal2.Count(x => x.Key == dt2.Rows[i]["FILE_FLD"].ToString().Replace(" ", "_")) == 0)
            //        {
            //            formKeyVal2.Add(dt2.Rows[i]["FILE_FLD"].ToString().Replace(" ", "_"), dt2.Rows[i]["DATA_TYPE"].ToString() + "^" + dt2.Rows[i]["DATA_CHAR_LENGTH"].ToString() + "^" + dt2.Rows[i]["NULLABLE"].ToString());
            //        }
            //    }
            //}

            string Msg = string.Empty;

            if (dt.Rows.Count > 0)
            {
                TableRow row = new TableRow();
                int k = 0;
                for (int i = 0; i < dt.Rows.Count * 2; i++)
                {
                    if (i % 6 == 0)
                    {
                        row = new TableRow();
                    }
                    TableCell cell = new TableCell();

                    if ((i + 1) % 2 == 0)
                    {
                        KeyValuePair<string, string> kvpair = formKeyVal2.FirstOrDefault(x => x.Key == dt.Rows[k]["FIELD_NAME"].ToString().Replace(" ", "_"));
                        string[] fld_Fields = kvpair.Value.Split('^');
                        string fld_DataType = fld_Fields[0];
                        string fld_CharLen = fld_Fields[1];
                        string fld_Nullable = fld_Fields[2];

                        TextBox tb = new TextBox();
                        tb.CssClass = "txt inputofmanualentry";
                        tb.Attributes.Add("data-manual-optionable", (dt.Rows[k]["FIELD_AVAILABILITY"].ToString() == "O") ? "true" : "false");
                        //tb.MaxLength = Convert.ToInt32(dt.Rows[k]["FIELD_LENGTH"].ToString());
                        int lengthOfTheUploadField = Convert.ToInt32(fld_CharLen);
                        int lengthOfTheFileField = Convert.ToInt32(dt.Rows[k]["FIELD_LENGTH"].ToString());

                        tb.MaxLength = (lengthOfTheFileField <= lengthOfTheUploadField) ? lengthOfTheFileField : lengthOfTheUploadField;
                        tb.ID = "manualEntry__" + dt.Rows[k]["FIELD_NAME"].ToString().Replace(" ", "_") + "";
                        
                        if(ignoreFields.Count(x => x.Key == dt.Rows[k]["FIELD_NAME"].ToString().Replace(" ", "_"))>0){
                            KeyValuePair<string, string> kvpairIgnoreFields = ignoreFields.FirstOrDefault(x => x.Key == dt.Rows[k]["FIELD_NAME"].ToString().Replace(" ", "_"));
                            tb.ReadOnly = true;
                            tb.Enabled = true;
                            tb.Text = kvpairIgnoreFields.Value;
                        }

                        if (fld_DataType == "DATE")
                        {
                            tb.CssClass = "txt inputofmanualentry manual_entry_datepicker";
                        }
                        else
                        {
                            switch (dt.Rows[k]["FIELD_TYPE"].ToString())
                            {
                                case "A":
                                    //  alpha numeric
                                    break;
                                case "N":
                                    //  numeric
                                    tb.Attributes.Add("onBlur", "return manualValidation_Numeric(this.value);");
                                    break;
                                case "D":
                                    //  date
                                    tb.CssClass = "txt inputofmanualentry manual_entry_datepicker";
                                    break;
                                case "S":
                                    //  special char
                                    break;
                                case "M":
                                    //  alpha numeric special char
                                    break;
                            }
                        }


                        cell.Controls.Add(tb);
                        if (dt.Rows[k]["FIELD_AVAILABILITY"].ToString() == "M")
                        {
                            var fontTag = new HtmlGenericControl("font");
                            fontTag.InnerHtml = "*";
                            fontTag.Attributes.Add("style", "color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;");
                            cell.Controls.Add(fontTag);
                        }
                        k++;
                    }
                    else
                    {
                        Label lbl = new Label();
                        lbl.CssClass = "lbl";
                        lbl.Text = dt.Rows[k]["FIELD_NAME"].ToString();
                        cell.Controls.Add(lbl);
                    }
                    row.Cells.Add(cell);
                    if ((i + 1) % 6 == 0 || i == (dt.Rows.Count * 2) - 1)
                    {
                        tbl_gl_entry.Rows.Add(row);
                        TableRow row1 = new TableRow();
                        TableRow row2 = new TableRow();
                        TableRow row3 = new TableRow();
                        solutions.Rows.Add(row1);
                        solutions.Rows.Add(row2);
                        solutions.Rows.Add(row3);
                    }
                }
            }
            else
            {
                Msg = "There is no file field map configuration done for this source/file";
                if (Msg != string.Empty)
                {
                    ShowMsg(Msg);
                }
            }
            formView = "open_close";
        }



        private void LoadEntityDDLForrdntwl(string selEntityName, Dictionary<string, string> mappedValues=null, Dictionary<string, string> ignoreFields=null)
        {
            DataTable dt = manualentry.BindBRVirtualField(selEntityName, Session["FinId"].ToString(), PageName);

            Dictionary<string, string> formKeyVal2 = new Dictionary<string, string>();
            DataTable dt2 = manualentry.BindMappedFieldsForManual(selEntityName, Session["FinId"].ToString(), PageName);

            if (dt2.Rows.Count > 0)
            {

                for (int i = 0; i < dt2.Rows.Count; i++)
                {
                    if (formKeyVal2.Count(x => x.Key == dt2.Rows[i]["FILE_FLD"].ToString().Replace(" ", "_")) == 0)
                    {
                        int fieldDuplicateCount = dt2.AsEnumerable().Count(x => x.Field<string>("FILE_FLD") == dt2.Rows[i]["FILE_FLD"].ToString());

                        if (fieldDuplicateCount > 1)
                        {
                            DataRow fieldDataRow1 = dt2.AsEnumerable().FirstOrDefault(x => x.Field<string>("FILE_FLD") == dt2.Rows[i]["FILE_FLD"].ToString() && x.Field<string>("DATA_TYPE") == "DATE");
                            DataRow fieldDataRow2 = dt2.AsEnumerable().FirstOrDefault(x => x.Field<string>("FILE_FLD") == dt2.Rows[i]["FILE_FLD"].ToString() && x.Field<string>("DATA_TYPE") != "DATE");
                            if (fieldDataRow1 != null)
                            {
                                if (fieldDataRow1.Field<string>("FLD_FUNC_SCRIPT") != "" && fieldDataRow1.Field<string>("FLD_FUNC_SCRIPT") != null)
                                {
                                    formKeyVal2.Add(fieldDataRow2.Field<string>("FILE_FLD").ToString().Replace(" ", "_"), fieldDataRow2.Field<string>("DATA_TYPE").ToString() + "^" + fieldDataRow2.Field<decimal>("DATA_CHAR_LENGTH").ToString() + "^" + fieldDataRow2.Field<string>("NULLABLE").ToString());
                                }
                                else
                                {
                                    formKeyVal2.Add(fieldDataRow1.Field<string>("FILE_FLD").ToString().Replace(" ", "_"), fieldDataRow1.Field<string>("DATA_TYPE").ToString() + "^" + fieldDataRow1.Field<decimal>("DATA_CHAR_LENGTH").ToString() + "^" + fieldDataRow1.Field<string>("NULLABLE").ToString());
                                }
                            }
                            else if (fieldDataRow2 != null)
                            {
                                formKeyVal2.Add(fieldDataRow2.Field<string>("FILE_FLD").ToString().Replace(" ", "_"), fieldDataRow2.Field<string>("DATA_TYPE").ToString() + "^" + fieldDataRow2.Field<decimal>("DATA_CHAR_LENGTH").ToString() + "^" + fieldDataRow2.Field<string>("NULLABLE").ToString());
                            }
                        }
                        else
                        {
                            formKeyVal2.Add(dt2.Rows[i]["FILE_FLD"].ToString().Replace(" ", "_"), dt2.Rows[i]["DATA_TYPE"].ToString() + "^" + dt2.Rows[i]["DATA_CHAR_LENGTH"].ToString() + "^" + dt2.Rows[i]["NULLABLE"].ToString());
                        }
                    }
                }
            }


            //if (dt2.Rows.Count > 0)
            //{
            //    for (int i = 0; i < dt2.Rows.Count; i++)
            //    {
            //        if (formKeyVal2.Count(x => x.Key == dt2.Rows[i]["FILE_FLD"].ToString().Replace(" ", "_")) == 0)
            //        {
            //            formKeyVal2.Add(dt2.Rows[i]["FILE_FLD"].ToString().Replace(" ", "_"), dt2.Rows[i]["DATA_TYPE"].ToString() + "^" + dt2.Rows[i]["DATA_CHAR_LENGTH"].ToString() + "^" + dt2.Rows[i]["NULLABLE"].ToString());
            //        }
            //    }

            //    for (int i = 0; i < dt2.Rows.Count; i++)
            //    {
            //        if (formKeyVal2.Count(x => x.Key == dt2.Rows[i]["FILE_FLD"].ToString().Replace(" ", "_")) == 0)
            //        {
            //            formKeyVal2.Add(dt2.Rows[i]["FILE_FLD"].ToString().Replace(" ", "_"), dt2.Rows[i]["DATA_TYPE"].ToString() + "^" + dt2.Rows[i]["DATA_CHAR_LENGTH"].ToString() + "^" + dt2.Rows[i]["NULLABLE"].ToString());
            //        }
            //    }
            //}

            string Msg = string.Empty;

            if (dt.Rows.Count > 0)
            {
                TableRow row = new TableRow();
                int k = 0;
                for (int i = 0; i < dt.Rows.Count * 2; i++)
                {
                    if (i % 6 == 0)
                    {
                        row = new TableRow();
                    }
                    TableCell cell = new TableCell();

                    if ((i + 1) % 2 == 0)
                    {
                        KeyValuePair<string, string> kvpair = formKeyVal2.FirstOrDefault(x => x.Key == dt.Rows[k]["FIELD_NAME"].ToString().Replace(" ", "_"));
                        string[] fld_Fields = kvpair.Value.Split('^');
                        string fld_DataType = fld_Fields[0];
                        string fld_CharLen = fld_Fields[1];
                        string fld_Nullable = fld_Fields[2];

                        TextBox tb = new TextBox();
                        tb.CssClass = "txt inputofmanualentry";
                        tb.Attributes.Add("data-manual-optionable", (dt.Rows[k]["FIELD_AVAILABILITY"].ToString() == "O") ? "true" : "false");
                        //tb.MaxLength = Convert.ToInt32(dt.Rows[k]["FIELD_LENGTH"].ToString());
                        int lengthOfTheUploadField = Convert.ToInt32(fld_CharLen);
                        int lengthOfTheFileField = Convert.ToInt32(dt.Rows[k]["FIELD_LENGTH"].ToString());

                        tb.MaxLength = (lengthOfTheFileField <= lengthOfTheUploadField) ? lengthOfTheFileField : lengthOfTheUploadField;
                        tb.ID = "manualEntry__" + dt.Rows[k]["FIELD_NAME"].ToString().Replace(" ", "_") + "";

                       

                        if (mappedValues != null)
                        {
                            var tempKeyValForTb = mappedValues.FirstOrDefault(x => x.Key == dt.Rows[k]["FIELD_NAME"].ToString().Replace(" ", "_"));

                            if (fld_DataType == "DATE")
                            {
                                if (tempKeyValForTb.Value.Length > 8)
                                {
                                    tb.Text = tempKeyValForTb.Value.Substring(0, 9);
                                }
                                else
                                {
                                    tb.Text = ChangeDateFormat("dd-MM-yy","dd-MMM-yy",tempKeyValForTb.Value);
                                }
                            }
                            else
                            {
                                tb.Text = tempKeyValForTb.Value;
                            }


                        }

                        if (ignoreFields.Count(x => x.Key == dt.Rows[k]["FIELD_NAME"].ToString().Replace(" ", "_")) > 0)
                        {
                            KeyValuePair<string, string> kvpairIgnoreFields = ignoreFields.FirstOrDefault(x => x.Key == dt.Rows[k]["FIELD_NAME"].ToString().Replace(" ", "_"));
                            tb.ReadOnly = true;
                            tb.Enabled = true;
                            tb.Text = kvpairIgnoreFields.Value;
                        }

                        if (fld_DataType == "DATE")
                        {
                            tb.CssClass = "txt inputofmanualentry manual_entry_datepicker";
                        }
                        else
                        {
                            switch (dt.Rows[k]["FIELD_TYPE"].ToString())
                            {
                                case "A":
                                    //  alpha numeric
                                    break;
                                case "N":
                                    //  numeric
                                    tb.Attributes.Add("onBlur", "return manualValidation_Numeric(this.value);");
                                    break;
                                case "D":
                                    //  date
                                    tb.CssClass = "txt inputofmanualentry manual_entry_datepicker";
                                    break;
                                case "S":
                                    //  special char
                                    break;
                                case "M":
                                    //  alpha numeric special char
                                    break;
                            }
                        }


                        cell.Controls.Add(tb);
                        if (dt.Rows[k]["FIELD_AVAILABILITY"].ToString() == "M")
                        {
                            var fontTag = new HtmlGenericControl("font");
                            fontTag.InnerHtml = "*";
                            fontTag.Attributes.Add("style", "color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;");
                            cell.Controls.Add(fontTag);
                        }
                        k++;
                    }
                    else
                    {
                        Label lbl = new Label();
                        lbl.CssClass = "lbl";
                        lbl.Text = dt.Rows[k]["FIELD_NAME"].ToString();
                        cell.Controls.Add(lbl);
                    }
                    row.Cells.Add(cell);
                    if ((i + 1) % 6 == 0 || i == (dt.Rows.Count * 2) - 1)
                    {
                        tbl_gl_entry.Rows.Add(row);
                        TableRow row1 = new TableRow();
                        TableRow row2 = new TableRow();
                        TableRow row3 = new TableRow();
                        solutions.Rows.Add(row1);
                        solutions.Rows.Add(row2);
                        solutions.Rows.Add(row3);
                    }
                }
            }
            else
            {
                Msg = "There is no file field map configuration done for this source/file";
                if (Msg != string.Empty)
                {
                    ShowMsg(Msg);
                }
            }
            formView = "radiant-worldline";
        }

        /* 
         
                                    List<string> mandatoryFields_StOpnClse,
                                    List<string> mandatoryFields_GlOpnClse,
                                    Dictionary<string, string> dataFields_StOpnClse,
                                    Dictionary<string, string> dataFields_GlOpnClse,
                                    Dictionary<string, string> autoFields_StOpnClse,
                                    Dictionary<string, string> autoFields_GlOpnClse
         */

        private void LoadStaticForm(string selEntityName, 
                                    Dictionary<string, staticFormFieldAttributes> staticFormFieldAttr_st,
                                    Dictionary<string, staticFormFieldAttributes> staticFormFieldAttr_gl)
        {
            DataTable dt = manualentry.BindStaticFieldsForOpenClose(selEntityName, PageName);

            string Msg = string.Empty;

            if (dt.Rows.Count > 0)
            {
                TableRow row = new TableRow();
                int k = 0;
                for (int i = 0; i < dt.Rows.Count * 2; i++)
                {
                    if (i % 6 == 0)
                    {
                        row = new TableRow();
                    }
                    TableCell cell = new TableCell();

                    if ((i + 1) % 2 == 0)
                    {
                        KeyValuePair<string, staticFormFieldAttributes> kvpair = new KeyValuePair<string, staticFormFieldAttributes>();

                        if (selEntityName == "st_opn_clse")
                        {
                            kvpair = staticFormFieldAttr_st.FirstOrDefault(x => x.Key == dt.Rows[k]["COLUMN_NAME"].ToString().Replace(" ", "_"));
                        }
                        else
                        {
                            kvpair = staticFormFieldAttr_gl.FirstOrDefault(x => x.Key == dt.Rows[k]["COLUMN_NAME"].ToString().Replace(" ", "_"));
                        }

                        staticFormFieldAttributes staticFieldAttr = kvpair.Value;
                        
                        string fld_DataType = dt.Rows[k]["DATA_TYPE"].ToString();
                        string fld_CharLen = dt.Rows[k]["DATA_CHAR_LENGTH"].ToString();
                        string fld_Nullable = dt.Rows[k]["NULLABLE"].ToString();

                       
                        //tb.Attributes.Add("data-manual-optionable", (dt.Rows[k]["FIELD_AVAILABILITY"].ToString() == "O") ? "true" : "false");
                        //tb.MaxLength = Convert.ToInt32(dt.Rows[k]["FIELD_LENGTH"].ToString());
                        int lengthOfTheUploadField = Convert.ToInt32(fld_CharLen);

                        if (staticFieldAttr.fieldType == staticFormFieldType.DROPDOWN)
                        {
                            DropDownList ddl = new DropDownList();
                            ddl.CssClass = "txt inputofmanualentry";
                            ddl.ID = "manualEntry__" + dt.Rows[k]["COLUMN_NAME"].ToString().Replace(" ", "_") + "";
                            ddl.Attributes.Add("data-manual-optionable", (staticFieldAttr.isMandatory) ? "false" : "true");
                            staticFieldAttr.dropDownListAction(ddl);
                            cell.Controls.Add(ddl);
                        }
                        else
                        {
                            TextBox tb = new TextBox();
                            tb.CssClass = "txt inputofmanualentry";

                            tb.MaxLength = lengthOfTheUploadField;
                            tb.ID = "manualEntry__" + dt.Rows[k]["COLUMN_NAME"].ToString().Replace(" ", "_") + "";

                            if (staticFieldAttr.fieldType == staticFormFieldType.DATE)
                            {
                                tb.CssClass = "txt inputofmanualentry manual_entry_datepicker";
                            }

                            tb.Attributes.Add("data-manual-optionable", (staticFieldAttr.isMandatory) ? "false" : "true");

                            if(staticFieldAttr.hasDefaultValue){
                                tb.Text = staticFieldAttr.defaultValue;
                            }

                            if(staticFieldAttr.isReadOnly){
                                tb.ReadOnly = true;
                            }

                            cell.Controls.Add(tb);
                        }

                        if (staticFieldAttr.isMandatory )
                        {
                            var fontTag = new HtmlGenericControl("font");
                            fontTag.InnerHtml = "*";
                            fontTag.Attributes.Add("style", "color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;");
                            cell.Controls.Add(fontTag);
                        }

                        k++;
                    }
                    else
                    {
                        Label lbl = new Label();
                        lbl.CssClass = "lbl";
                        lbl.Text = dt.Rows[k]["COLUMN_NAME"].ToString();
                        cell.Controls.Add(lbl);
                    }
                    row.Cells.Add(cell);
                    if ((i + 1) % 6 == 0 || i == (dt.Rows.Count * 2) - 1)
                    {
                        solutions_static.Rows.Add(row);
                        TableRow row1 = new TableRow();
                        TableRow row2 = new TableRow();
                        TableRow row3 = new TableRow();
                        solutions_static.Rows.Add(row1);
                        solutions_static.Rows.Add(row2);
                        solutions_static.Rows.Add(row3);
                    }
                }
            }
            else
            {
                Msg = "There is no file field map configuration done for this source/file";
                if (Msg != string.Empty)
                {
                    ShowMsg(Msg);
                }
            }
        }

        private Dictionary<string, string> LoadMappedFromDbTordntwlForm(string fileId)
        {
            Dictionary<string, string> formKeyVal4 = new Dictionary<string, string>();
            DataTable dt_manual = manualentry.Getradiantfieldval(ddltxndate.SelectedValue, ddlaccno.SelectedValue, Session["FinId"].ToString(), PageName, ddlopengltype.SelectedValue);
            if (dt_manual.Rows.Count > 0)
            {
                //string fileId = dt_manual.Rows[0]["MANUAL_FILE_ID"].ToString();

                Dictionary<string, string> formKeyVal3 = new Dictionary<string, string>();
                DataRow drow = dt_manual.Rows[0];
                for (int i = 0; i < dt_manual.Columns.Count; i++)
                {
                   
                    if(drow.ItemArray[i].ToString().Contains("|"))
                    {
                        if (ddlopengltype.SelectedValue == "WORLDLI")
                        {
                            if (dt_manual.Columns[i].ColumnName == "RESERVE_1")
                            {
                                string[] arrayres1 = drow.ItemArray[i].ToString().Split('|');
                                string fields = "H_PAN,TXN_SETTLED_DATE,RESERVE_1,RESERVE_3";
                                string[] array1 = fields.Split(',').ToArray();
                                for (int j = 0; j < arrayres1.Length; j++)
                                {
                                    formKeyVal3.Add(array1[j], arrayres1[j]);
                                }
                            }

                            if (dt_manual.Columns[i].ColumnName == "RESERVE_2")
                            {
                                string[] arrayres1 = drow.ItemArray[i].ToString().Split('|');
                                string fields = "RESERVE_6,RESERVE_4";
                                string[] array1 = fields.Split(',').ToArray();
                                for (int j = 0; j < arrayres1.Length; j++)
                                {
                                    formKeyVal3.Add(array1[j], arrayres1[j]);
                                }
                            }
                            if (dt_manual.Columns[i].ColumnName == "RESERVE_3")
                            {
                                string[] arrayres1 = drow.ItemArray[i].ToString().Split('|');
                                string fields = "RESERVE_5,REFNUM,REFNUM_2,RESERVE_11";
                                string[] array1 = fields.Split(',').ToArray();
                                for (int j = 0; j < arrayres1.Length; j++)
                                {
                                    formKeyVal3.Add(array1[j], arrayres1[j]);
                                }
                            }
                        }
                    }
                    else
                    {
                    //formKeyVal3.Add(dt_manual.Columns[i].ColumnName, dt_manual.Rows[0][dt_manual.Columns[i].ColumnName].ToString());
                    formKeyVal3.Add(dt_manual.Columns[i].ColumnName, drow.ItemArray[i].ToString());
                    }
                }

 //               ddlentityname.Items.FindByValue(fileId).Selected = true;

                Dictionary<string, string> formKeyVal2 = new Dictionary<string, string>();
                DataTable dt2 = manualentry.BindMappedFieldsForManual(fileId, Session["FinId"].ToString(), PageName);

                if (dt2.Rows.Count > 0)
                {

                    for (int i = 0; i < dt2.Rows.Count; i++)
                    {
                        if (formKeyVal2.Count(x => x.Key == dt2.Rows[i]["FILE_FLD"].ToString().Replace(" ", "_")) == 0)
                        {
                            int fieldDuplicateCount = dt2.AsEnumerable().Count(x => x.Field<string>("FILE_FLD") == dt2.Rows[i]["FILE_FLD"].ToString());

                            if (fieldDuplicateCount > 1)
                            {
                                DataRow fieldDataRow1 = dt2.AsEnumerable().FirstOrDefault(x => x.Field<string>("FILE_FLD") == dt2.Rows[i]["FILE_FLD"].ToString() && x.Field<string>("DATA_TYPE") == "DATE");
                                DataRow fieldDataRow2 = dt2.AsEnumerable().FirstOrDefault(x => x.Field<string>("FILE_FLD") == dt2.Rows[i]["FILE_FLD"].ToString() && x.Field<string>("DATA_TYPE") != "DATE");
                                if (fieldDataRow1 != null)
                                {
                                    if (fieldDataRow1.Field<string>("FLD_FUNC_SCRIPT") != "" && fieldDataRow1.Field<string>("FLD_FUNC_SCRIPT") != null)
                                    {
                                        formKeyVal2.Add(fieldDataRow2.Field<string>("FILE_FLD").ToString().Replace(" ", "_"), fieldDataRow2.Field<string>("TBL_FLD").ToString());
                                    }
                                    else
                                    {
                                        formKeyVal2.Add(fieldDataRow1.Field<string>("FILE_FLD").ToString().Replace(" ", "_"), fieldDataRow1.Field<string>("TBL_FLD").ToString());
                                    }
                                }
                                else if (fieldDataRow2 != null)
                                {
                                    formKeyVal2.Add(fieldDataRow2.Field<string>("FILE_FLD").ToString().Replace(" ", "_"), fieldDataRow2.Field<string>("TBL_FLD").ToString());
                                }
                            }
                            else
                            {
                                formKeyVal2.Add(dt2.Rows[i]["FILE_FLD"].ToString().Replace(" ", "_"), dt2.Rows[i]["TBL_FLD"].ToString().Replace(" ", "_"));
                            }
                        }
                    }
                }



                for (int j = 0; j < formKeyVal2.Count; j++)
                {
                    var tempKeyVal = formKeyVal2.ElementAt(j);
                    var tempKeyVal2 = formKeyVal3.FirstOrDefault(x => x.Key == tempKeyVal.Value);
                    formKeyVal4.Add(tempKeyVal.Key, tempKeyVal2.Value);
                }
            }
            return formKeyVal4;
        }
        
        private Dictionary<string, string> LoadMappedFromDbToForm(string uniqueId)
        {
            Dictionary<string, string> formKeyVal4 = new Dictionary<string, string>();
            DataTable dt_manual = manualentry.GetManualFields(uniqueId, Session["FinId"].ToString(), PageName);
            if (dt_manual.Rows.Count > 0)
            {
                string fileId = dt_manual.Rows[0]["MANUAL_FILE_ID"].ToString();

                Dictionary<string, string> formKeyVal3 = new Dictionary<string, string>();
                DataRow drow = dt_manual.Rows[0];
                for (int i = 0; i < dt_manual.Columns.Count; i++)
                {
                    //formKeyVal3.Add(dt_manual.Columns[i].ColumnName, dt_manual.Rows[0][dt_manual.Columns[i].ColumnName].ToString());
                    formKeyVal3.Add(dt_manual.Columns[i].ColumnName, drow.ItemArray[i].ToString());
                }

                ddlentityname.Items.FindByValue(fileId).Selected = true;

                Dictionary<string, string> formKeyVal2 = new Dictionary<string, string>();
                DataTable dt2 = manualentry.BindMappedFieldsForManual(fileId, Session["FinId"].ToString(), PageName);

                if (dt2.Rows.Count > 0)
                {

                    for (int i = 0; i < dt2.Rows.Count; i++)
                    {
                        if (formKeyVal2.Count(x => x.Key == dt2.Rows[i]["FILE_FLD"].ToString().Replace(" ", "_")) == 0)
                        {
                            int fieldDuplicateCount = dt2.AsEnumerable().Count(x => x.Field<string>("FILE_FLD") == dt2.Rows[i]["FILE_FLD"].ToString());

                            if (fieldDuplicateCount > 1)
                            {
                                DataRow fieldDataRow1 = dt2.AsEnumerable().FirstOrDefault(x => x.Field<string>("FILE_FLD") == dt2.Rows[i]["FILE_FLD"].ToString() && x.Field<string>("DATA_TYPE") == "DATE");
                                DataRow fieldDataRow2 = dt2.AsEnumerable().FirstOrDefault(x => x.Field<string>("FILE_FLD") == dt2.Rows[i]["FILE_FLD"].ToString() && x.Field<string>("DATA_TYPE") != "DATE");
                                if (fieldDataRow1 != null)
                                {
                                    if (fieldDataRow1.Field<string>("FLD_FUNC_SCRIPT") != "" && fieldDataRow1.Field<string>("FLD_FUNC_SCRIPT") != null)
                                    {
                                        formKeyVal2.Add(fieldDataRow2.Field<string>("FILE_FLD").ToString().Replace(" ", "_"), fieldDataRow2.Field<string>("TBL_FLD").ToString());
                                    }
                                    else
                                    {
                                        formKeyVal2.Add(fieldDataRow1.Field<string>("FILE_FLD").ToString().Replace(" ", "_"), fieldDataRow1.Field<string>("TBL_FLD").ToString());
                                    }
                                }
                                else if (fieldDataRow2 != null)
                                {
                                    formKeyVal2.Add(fieldDataRow2.Field<string>("FILE_FLD").ToString().Replace(" ", "_"), fieldDataRow2.Field<string>("TBL_FLD").ToString());
                                }
                            }
                            else
                            {
                                formKeyVal2.Add(dt2.Rows[i]["FILE_FLD"].ToString().Replace(" ", "_"), dt2.Rows[i]["TBL_FLD"].ToString().Replace(" ", "_"));
                            }
                        }
                    }
                }



                for (int j = 0; j < formKeyVal2.Count; j++)
                {
                    var tempKeyVal = formKeyVal2.ElementAt(j);
                    var tempKeyVal2 = formKeyVal3.FirstOrDefault(x => x.Key == tempKeyVal.Value);
                    formKeyVal4.Add(tempKeyVal.Key, tempKeyVal2.Value);
                }
            }
            return formKeyVal4;
        }

        public enum staticFormFieldType
        {
            TEXT = 1,
            DATE = 2,
            DROPDOWN =3
        }

        public class staticFormFieldAttributes {
            public string fieldName { get; set; }
            public staticFormFieldType fieldType { get; set; }
            public string defaultValue { get; set; }
            public bool isMandatory { get; set; }
            public bool hasDefaultValue { get; set; }
            public bool isReadOnly { get; set; }
            public Action<DropDownList> dropDownListAction { get; set; }

            public staticFormFieldAttributes() {
                this.hasDefaultValue = false;
                this.isReadOnly=false;
                this.fieldType = staticFormFieldType.TEXT;
                this.isMandatory = false;
                this.dropDownListAction = null;
            }
        }

        protected void ddlentityname_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlentityname.SelectedValue != "st_opn_clse" && ddlentityname.SelectedValue != "gl_opn_clse")
            {
                fileViewFormIn = "dynamic";
                LoadEntityDDL(ddlentityname.SelectedValue);
            }
            else
            {
                fileViewFormIn = "static";
                formView = "file";
                string finId = Session["FinId"].ToString();
                LoadStaticForm(ddlentityname.SelectedValue,
                    new Dictionary<string, staticFormFieldAttributes>(){
                        {
                            "FIN_ID",
                            new staticFormFieldAttributes(){
                                fieldName="FIN_ID",
                                isReadOnly=true,
                                hasDefaultValue=true,
                                defaultValue=finId
                            }
                        },
                        {
                            "TXN_DATE",
                            new staticFormFieldAttributes(){
                                fieldName="TXN_DATE",
                                fieldType=staticFormFieldType.DATE,
                                isMandatory=true
                            }
                        },
                        {
                            "ACC_NO",
                            new staticFormFieldAttributes(){
                                fieldName="ACC_NO",
                                fieldType=staticFormFieldType.DROPDOWN,
                                isMandatory=true,
                                dropDownListAction=delegate(DropDownList ddl){
                                    DataTable dt = manualentry.BindAccNosForOpenClose("st_opn_clse", finId, PageName);
                                    ddl.DataSource = dt;
                                    ddl.DataTextField = "ACC_NOS";
                                    ddl.DataValueField = "ACC_NOS";
                                    ddl.DataBind();
                                    ddl.Items.Insert(0, new System.Web.UI.WebControls.ListItem("--Select--", ""));
                                }
                            }
                        },
                        {
                            "CREDIT_AMT",
                            new staticFormFieldAttributes(){
                                fieldName="CREDIT_AMT",
                                hasDefaultValue=true,
                                defaultValue="0"
                            }
                        },
                        {
                            "DEBIT_AMT",
                            new staticFormFieldAttributes(){
                                fieldName="DEBIT_AMT",
                                hasDefaultValue=true,
                                defaultValue="0"
                            }
                        },
                        {
                            "DEBIT_SUM_AMT",
                            new staticFormFieldAttributes(){
                                fieldName="DEBIT_SUM_AMT",
                                hasDefaultValue=true,
                                defaultValue="0"
                            }
                        },
                        {
                            "CREDIT_SUM_AMT",
                            new staticFormFieldAttributes(){
                                fieldName="CREDIT_SUM_AMT",
                                hasDefaultValue=true,
                                defaultValue="0"
                            }
                        },
                        {
                            "OPENING_BAL",
                            new staticFormFieldAttributes(){
                                fieldName="OPENING_BAL",
                                isMandatory=true,
                                hasDefaultValue=true,
                                defaultValue="0"
                            }
                        },
                        {
                            "CLOSING_BAL",
                            new staticFormFieldAttributes(){
                                fieldName="CLOSING_BAL",
                                hasDefaultValue=true,
                                defaultValue="0"
                            }
                        },
                        {
                            "MATCH_FLG",
                            new staticFormFieldAttributes(){
                                fieldName="MATCH_FLG",
                                isReadOnly=true,
                                hasDefaultValue=true,
                                defaultValue="M"
                            }
                        },
                        //{
                        //    "FNAME",
                        //    new staticFormFieldAttributes(){
                        //        fieldName="FNAME",
                        //        isReadOnly=true,
                        //        hasDefaultValue=true,
                        //        defaultValue="MANUAL"
                        //    }
                        //},

                         {
                            "FNAME",
                            new staticFormFieldAttributes(){
                                fieldName="FNAME",
                                 fieldType=staticFormFieldType.DROPDOWN,
                                isMandatory=true,
                                dropDownListAction=delegate(DropDownList ddl){
                                    DataTable dt = manualentry.BindFNAME(ddlentityname.SelectedValue, finId, PageName);
                                    ddl.DataSource = dt;
                                    ddl.DataTextField = "FNAME";
                                    ddl.DataValueField = "FNAME";
                                    ddl.DataBind();
                                    ddl.Items.Insert(0, new System.Web.UI.WebControls.ListItem("--Select--", ""));
                                }
                            }
                        },
                        
                    },
                    new Dictionary<string, staticFormFieldAttributes>(){
                        {
                            "TXN_DATE",
                            new staticFormFieldAttributes(){
                                fieldName="TXN_DATE",
                                fieldType=staticFormFieldType.DATE,
                                isMandatory=true
                            }
                        },
                        {
                            "BRANCH_CODE",
                            new staticFormFieldAttributes(){
                                fieldName="BRANCH_CODE",
                                isReadOnly=true,
                                hasDefaultValue=true,
                                defaultValue="0"
                            }
                        },
                        {
                            "GL_CODE",
                            new staticFormFieldAttributes(){
                                fieldName="GL_CODE",
                                fieldType=staticFormFieldType.DROPDOWN,
                                isMandatory=true,
                                dropDownListAction=delegate(DropDownList ddl){
                                    DataTable dt = manualentry.BindAccNosForOpenClose("gl_opn_clse", finId, PageName);
                                    ddl.DataSource = dt;
                                    ddl.DataTextField = "ACC_NOS";
                                    ddl.DataValueField = "ACC_NOS";
                                    ddl.DataBind();
                                    ddl.Items.Insert(0, new System.Web.UI.WebControls.ListItem("--Select--", ""));
                                }
                            }
                        },
                        {
                            "GL_NAME",
                            new staticFormFieldAttributes(){
                                fieldName="GL_NAME",
                                isMandatory=true
                            }
                        },
                        {
                            "CREDIT",
                            new staticFormFieldAttributes(){
                                fieldName="CREDIT",
                                hasDefaultValue=true,
                                defaultValue="0"
                            }
                        },
                        {
                            "DEBIT",
                            new staticFormFieldAttributes(){
                                fieldName="DEBIT",
                                hasDefaultValue=true,
                                defaultValue="0"
                            }
                        },
                        {
                            "LCY_MOVEMENT",
                            new staticFormFieldAttributes(){
                                fieldName="LCY_MOVEMENT",
                                hasDefaultValue=true,
                                defaultValue="0"
                            }
                        },
                        {
                            "LCY_BALANCE",
                            new staticFormFieldAttributes(){
                                fieldName="LCY_BALANCE",
                                isMandatory=true,
                                hasDefaultValue=true,
                                defaultValue="0"
                            }
                        },
                        {
                            "CLOSING_BALANCE",
                            new staticFormFieldAttributes(){
                                fieldName="CLOSING_BALANCE",
                                hasDefaultValue=true,
                                defaultValue="0"
                            }
                        },
                        {
                            "MATCH_FLG",
                            new staticFormFieldAttributes(){
                                fieldName="MATCH_FLG",
                                isReadOnly=true,
                                hasDefaultValue=true,
                                defaultValue="M"
                            }
                        },
                        //{
                        //    "FNAME",
                        //    new staticFormFieldAttributes(){
                        //        fieldName="FNAME",
                        //        isReadOnly=true,
                        //        hasDefaultValue=true,
                        //        defaultValue="MANUAL"
                        //    }
                        //}

                            {
                            "FNAME",
                            new staticFormFieldAttributes(){
                                fieldName="FNAME",
                                 fieldType=staticFormFieldType.DROPDOWN,
                                isMandatory=true,
                                dropDownListAction=delegate(DropDownList ddl){
                                    DataTable dt = manualentry.BindFNAME(ddlentityname.SelectedValue, finId, PageName);
                                    ddl.DataSource = dt;
                                    ddl.DataTextField = "FNAME";
                                    ddl.DataValueField = "FNAME";
                                    ddl.DataBind();
                                    ddl.Items.Insert(0, new System.Web.UI.WebControls.ListItem("--Select--", ""));
                                }
                            }
                        }
                    });

            }

        }
        protected void rbListChooseMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            formView = rbListChooseMode.SelectedValue;
            if (formView == "file")
            {
                manualentry.BindBREntityNetwork(ddlentityname, Session["FinId"].ToString(), PageName);
                manualentry.BindManualEntryList(gvManualEntry, Session["FinId"].ToString(), PageName);
                ViewState["Save_Flag"] = "Manage";
                ResetMyPage();
            }
            else if (formView == "open_close")
            {

            }
        }

        protected void ddlopengltype_SelectedIndexChanged(object sender, EventArgs e)
        {
            formView = "open_close";
            if (ddlopengltype.SelectedValue == "oc_stmt")
            {
                manualentry.BindStmtOpenClose(ddltxndate, ddlaccno, Session["FinId"].ToString(), PageName);
                gvManualEntry_opengl.DataSource = null;
                gvManualEntry_opengl.DataBind();
                GridView1.DataSource = null;
                GridView1.DataBind();
            }
            else if (ddlopengltype.SelectedValue == "oc_gl")
            {
                manualentry.BindGLOpenClose(ddltxndate, ddlaccno, Session["FinId"].ToString(), PageName);
                gvManualEntry_opengl_1.DataSource = null;
                gvManualEntry_opengl_1.DataBind();
                GridView1_1.DataSource = null;
                GridView1_1.DataBind();
            }
            else if (ddlopengltype.SelectedValue == "RADIANT_V")
            {
                manualentry.Bindradiant(ddltxndate, ddlaccno, Session["FinId"].ToString(), PageName, ddlopengltype.SelectedValue);
                gvradiant.DataSource = null;
                gvradiant.DataBind();
                GridView2.DataSource = null;
                GridView2.DataBind();
            }

            else if (ddlopengltype.SelectedValue == "RADIANT_S")
            {
                manualentry.Bindradiant(ddltxndate, ddlaccno, Session["FinId"].ToString(), PageName, ddlopengltype.SelectedValue);
                gvradiant.DataSource = null;
                gvradiant.DataBind();
                GridView2.DataSource = null;
                GridView2.DataBind();
            }
            else
            {
                manualentry.Bindworldline(ddltxndate, ddlaccno, Session["FinId"].ToString(), PageName, ddlopengltype.SelectedValue);
                gvworldline.DataSource = null;
                gvworldline.DataBind();
                GridView3.DataSource = null;
                GridView3.DataBind();
            }
            oc_type = ddlopengltype.SelectedValue;
            ddlaccno.Items.Clear();
        }

        protected void ddltxndate_SelectedIndexChanged(object sender, EventArgs e)
        {
            formView = "open_close";
            oc_type = ddlopengltype.SelectedValue;
            if (ddlopengltype.SelectedValue == "oc_stmt")
            {
                manualentry.BindStmtOpenClose(ddlaccno, 2, ddltxndate.SelectedValue, Session["FinId"].ToString(), PageName);
                gvManualEntry_opengl.DataSource = null;
                gvManualEntry_opengl.DataBind();
                GridView1.DataSource = null;
                GridView1.DataBind();
            }
            else if (ddlopengltype.SelectedValue == "oc_gl")
            {
                manualentry.BindGLOpenClose(ddlaccno, 2, ddltxndate.SelectedValue, Session["FinId"].ToString(), PageName);
                gvManualEntry_opengl_1.DataSource = null;
                gvManualEntry_opengl_1.DataBind();
                GridView1_1.DataSource = null;
                GridView1_1.DataBind();
            }
            else if (ddlopengltype.SelectedValue == "RADIANT_V")
            {
                manualentry.Bindradiantacc(ddlaccno, 2, ddltxndate.SelectedValue, Session["FinId"].ToString(), PageName, ddlopengltype.SelectedValue);
                gvradiant.DataSource = null;
                gvradiant.DataBind();
                GridView2.DataSource = null;
                GridView2.DataBind();
            }
            else if (ddlopengltype.SelectedValue == "RADIANT_S")
            {
                manualentry.Bindradiantacc(ddlaccno, 2, ddltxndate.SelectedValue, Session["FinId"].ToString(), PageName, ddlopengltype.SelectedValue);
                gvradiant.DataSource = null;
                gvradiant.DataBind();
                GridView2.DataSource = null;
                GridView2.DataBind();
            }
            else
            {
                manualentry.Bindworldlineacc(ddlaccno, 2, ddltxndate.SelectedValue, Session["FinId"].ToString(), PageName, ddlopengltype.SelectedValue);
                gvworldline.DataSource = null;
                gvworldline.DataBind();
                GridView3.DataSource = null;
                GridView3.DataBind();
            }
            oc_type = ddlopengltype.SelectedValue;
            //ddlaccno.Items.Clear();
        }

        protected void ddlstmtdate_SelectedIndexChanged(object sender, EventArgs e)
        {
            formView = "open_close";
            oc_type = ddlopengltype.SelectedValue;
              if (ddlopengltype.SelectedValue == "RADIANT_V")
            {
                manualentry.Bindradiantwltype(ddlcrtype, ddltxndate.SelectedValue, ddlaccno.SelectedValue, Session["FinId"].ToString(), PageName, ddlopengltype.SelectedValue);
                gvradiant.DataSource = null;
                gvradiant.DataBind();
                GridView2.DataSource = null;
                GridView2.DataBind();
            }

            else if (ddlopengltype.SelectedValue == "RADIANT_S")
            {
                manualentry.Bindradiantwltype(ddlcrtype, ddltxndate.SelectedValue, ddlaccno.SelectedValue, Session["FinId"].ToString(), PageName, ddlopengltype.SelectedValue);
                gvradiant.DataSource = null;
                gvradiant.DataBind();
                GridView2.DataSource = null;
                GridView2.DataBind();
            }
            else
            {
                manualentry.Bindradiantwltype(ddlcrtype, ddltxndate.SelectedValue, ddlaccno.SelectedValue, Session["FinId"].ToString(), PageName, ddlopengltype.SelectedValue);
                gvworldline.DataSource = null;
                gvworldline.DataBind();
                GridView3.DataSource = null;
                GridView3.DataBind();
            }
            oc_type = ddlopengltype.SelectedValue;
           // ddlaccno.Items.Clear();
        }

        protected void ddlcrtype_SelectedIndexChanged(object sender, EventArgs e)
        {
            formView = "open_close";
            oc_type = ddlopengltype.SelectedValue;
             if (ddlopengltype.SelectedValue == "RADIANT_V" || ddlopengltype.SelectedValue == "RADIANT_S")
            {
                manualentry.BindStmtuniqueid(ddluniqueid, ddltxndate.SelectedValue, ddlaccno.SelectedValue, Session["FinId"].ToString(), PageName, ddlopengltype.SelectedValue, ddlcrtype.SelectedValue,ddlstmtdate.SelectedValue);
                gvradiant.DataSource = null;
                gvradiant.DataBind();
                GridView2.DataSource = null;
                GridView2.DataBind();
                oc_type = ddlopengltype.SelectedValue;

            }

            else
            {
                manualentry.BindStmtuniqueid(ddluniqueid, ddltxndate.SelectedValue, ddlaccno.SelectedValue, Session["FinId"].ToString(), PageName, ddlopengltype.SelectedValue, ddlcrtype.SelectedValue, ddlstmtdate.SelectedValue);
                gvworldline.DataSource = null;
                gvworldline.DataBind();
                GridView3.DataSource = null;
                GridView3.DataBind();
                oc_type = ddlopengltype.SelectedValue;
            
            }
        }

        protected void ddluniqueid_SelectedIndexChanged(object sender, EventArgs e)
        {
            formView = "open_close";
            oc_type = ddlopengltype.SelectedValue;

             if (ddlopengltype.SelectedValue == "RADIANT_V")
            {
                manualentry.Bindradiantamt(gvradiant, ddltxndate.SelectedValue, ddlaccno.SelectedValue, Session["FinId"].ToString(), PageName, ddlopengltype.SelectedValue, ddlstmtdate.SelectedValue, ddlcrtype.SelectedValue, ddluniqueid.SelectedValue);
                manualentry.Bindradiantamt(GridView2, ddltxndate.SelectedValue, ddlaccno.SelectedValue, Session["FinId"].ToString(), PageName, ddlopengltype.SelectedValue, ddlstmtdate.SelectedValue, ddlcrtype.SelectedValue, ddluniqueid.SelectedValue);
                //LoadEntityDDLForOpenClose(, List<string> ignoreFields)
                string dynFormGenFrom = ddlopengltype.SelectedValue == "WORLDLI" ? "124" : "123";

               DataTable dt= manualentry.Getradiantfieldval(ddltxndate.SelectedValue, ddlaccno.SelectedValue, Session["FinId"].ToString(), PageName, ddlopengltype.SelectedValue);
               DataTable dt2 = new DataTable();
                dt2 = manualentry.Getradiandiffer(ddltxndate.SelectedValue, ddlaccno.SelectedValue, Session["FinId"].ToString(), PageName, ddlopengltype.SelectedValue, ddlstmtdate.SelectedValue, ddlcrtype.SelectedValue, ddluniqueid.SelectedValue);
                if (dt2.Rows[0]["DIFFERENCE"].ToString() != "0")
                {
                    LoadEntityDDLForrdntwl(dynFormGenFrom, LoadMappedFromDbTordntwlForm(dynFormGenFrom), new Dictionary<string, string>() { 
                     {"PICKUP_DATE",ddlstmtdate.SelectedValue},
                    {"CLIENT_CODE",ddlaccno.SelectedValue}
                });
                }
                else
                {
                    formView = "radiant-worldline";
                    amtdiff = true;
                }

            }
            else if (ddlopengltype.SelectedValue == "RADIANT_S")
            {
                manualentry.Bindradiantamt(gvradiant, ddltxndate.SelectedValue, ddlaccno.SelectedValue, Session["FinId"].ToString(), PageName, ddlopengltype.SelectedValue, ddlstmtdate.SelectedValue, ddlcrtype.SelectedValue, ddluniqueid.SelectedValue);
                manualentry.Bindradiantamt(GridView2, ddltxndate.SelectedValue, ddlaccno.SelectedValue, Session["FinId"].ToString(), PageName, ddlopengltype.SelectedValue, ddlstmtdate.SelectedValue, ddlcrtype.SelectedValue, ddluniqueid.SelectedValue);
                //LoadEntityDDLForOpenClose(, List<string> ignoreFields)
                string dynFormGenFrom = ddlopengltype.SelectedValue == "WORLDLI" ? "124" : "123";
                DataTable dt = manualentry.Getradiantfieldval(ddltxndate.SelectedValue, ddlaccno.SelectedValue, Session["FinId"].ToString(), PageName, ddlopengltype.SelectedValue);
                DataTable dt2 = new DataTable();
                dt2 = manualentry.Getradiandiffer(ddltxndate.SelectedValue, ddlaccno.SelectedValue, Session["FinId"].ToString(), PageName, ddlopengltype.SelectedValue, ddlstmtdate.SelectedValue, ddlcrtype.SelectedValue, ddluniqueid.SelectedValue);
                if (dt2.Rows[0]["DIFFERENCE"].ToString() != "0")
                {
                LoadEntityDDLForrdntwl(dynFormGenFrom,LoadMappedFromDbTordntwlForm(dynFormGenFrom), new Dictionary<string, string>() { 
                  
                    {"PICKUP_DATE",ddlstmtdate.SelectedValue},
                    {"CLIENT_CODE",ddlaccno.SelectedValue}
                });
                }
                else
                {
                    formView = "radiant-worldline";
                    amtdiff = true;
                }

            }

            else
            {
                manualentry.Bindradiantamt(gvworldline, ddltxndate.SelectedValue, ddlaccno.SelectedValue, Session["FinId"].ToString(), PageName, ddlopengltype.SelectedValue, ddlstmtdate.SelectedValue, ddlcrtype.SelectedValue, ddluniqueid.SelectedValue);
                manualentry.Bindradiantamt(GridView3, ddltxndate.SelectedValue, ddlaccno.SelectedValue, Session["FinId"].ToString(), PageName, ddlopengltype.SelectedValue, ddlstmtdate.SelectedValue, ddlcrtype.SelectedValue, ddluniqueid.SelectedValue);
                //LoadEntityDDLForOpenClose(, List<string> ignoreFields)
                string dynFormGenFrom = ddlopengltype.SelectedValue == "WORLDLI" ? "124" : "123";
                  DataTable dt2 = new DataTable();
                dt2 = manualentry.Getradiandiffer(ddltxndate.SelectedValue, ddlaccno.SelectedValue, Session["FinId"].ToString(), PageName, ddlopengltype.SelectedValue, ddlstmtdate.SelectedValue, ddlcrtype.SelectedValue, ddluniqueid.SelectedValue);
                if (dt2.Rows[0]["DIFFERENCE"].ToString() != "0")
                {
                LoadEntityDDLForrdntwl(dynFormGenFrom,LoadMappedFromDbTordntwlForm(dynFormGenFrom), new Dictionary<string, string>() { 
                   {"PICKUP_DATE",ddlstmtdate.SelectedValue},
                    {"CLIENT_CODE",ddlaccno.SelectedValue},
                    {"TRANSACTION_NO","FEE"},
                    {"DESCRIPTION","FEE"},
                      {"FNAME",ddltxndate.SelectedValue}
                });

                }
                else
                {
                    formView = "radiant-worldline";
                    amtdiff = true;
                }
            }
        }
        protected void ddlaccno_SelectedIndexChanged(object sender, EventArgs e)
        {
            formView = "open_close";
            oc_type = ddlopengltype.SelectedValue;
            if (ddlopengltype.SelectedValue == "oc_stmt")
            {
                //manualentry.BindStmtOpenClose(ddltxndate, 1, ddlaccno.SelectedValue, Session["FinId"].ToString(), PageName);
                manualentry.BindStmtOpenClose(gvManualEntry_opengl, ddltxndate.SelectedValue, ddlaccno.SelectedValue, Session["FinId"].ToString(), PageName);
                manualentry.BindStmtOpenClose(GridView1, ddltxndate.SelectedValue, ddlaccno.SelectedValue, Session["FinId"].ToString(), PageName);
                //LoadEntityDDLForOpenClose(, List<string> ignoreFields)
                string dynFormGenFrom = ddlopengltype.SelectedValue == "oc_stmt" ? "97" : "107";
                LoadEntityDDLForOpenClose(dynFormGenFrom, new Dictionary<string,string>() { 
                   { "DEBIT_AMOUNT", "0"},
                   { "CREDIT_AMOUNT", "0"},
                   { "TRANDATE", ddltxndate.SelectedValue},
                   { "ACCOUNT_NUMBER", ddlaccno.SelectedValue},
                   { "CLOSING_BALANCE", "0"}
                });
            }
            else if (ddlopengltype.SelectedValue == "oc_gl")
            {
                //manualentry.BindStmtOpenClose(ddltxndate, 1, ddlaccno.SelectedValue, Session["FinId"].ToString(), PageName);
                manualentry.BindGLOpenClose(gvManualEntry_opengl_1, ddltxndate.SelectedValue, ddlaccno.SelectedValue, Session["FinId"].ToString(), PageName);
                manualentry.BindGLOpenClose(GridView1_1, ddltxndate.SelectedValue, ddlaccno.SelectedValue, Session["FinId"].ToString(), PageName);
                //LoadEntityDDLForOpenClose(, List<string> ignoreFields)
                string dynFormGenFrom = ddlopengltype.SelectedValue == "oc_stmt" ? "97" : "107";
                LoadEntityDDLForOpenClose(dynFormGenFrom, new Dictionary<string, string>() { 
                    {"DR_VALUE", "0"},
                    {"CR_VALUE", "0" },
                    {"TRN_DT",ddltxndate.SelectedValue},
                    {"GL_CODE",ddlaccno.SelectedValue}
                });
            }

            else if (ddlopengltype.SelectedValue == "RADIANT_V" || ddlopengltype.SelectedValue == "RADIANT_S")
            {
                manualentry.BindStmtcreditdate(ddlstmtdate, ddltxndate.SelectedValue, ddlaccno.SelectedValue, Session["FinId"].ToString(), PageName, ddlopengltype.SelectedValue);
                gvradiant.DataSource = null;
                gvradiant.DataBind();
                GridView2.DataSource = null;
                GridView2.DataBind();
                oc_type = ddlopengltype.SelectedValue;

            }

            else
            {
                manualentry.BindStmtcreditdate(ddlstmtdate, ddltxndate.SelectedValue, ddlaccno.SelectedValue, Session["FinId"].ToString(), PageName, ddlopengltype.SelectedValue);
                gvworldline.DataSource = null;
                gvworldline.DataBind();
                GridView3.DataSource = null;
                GridView3.DataBind();
                oc_type = ddlopengltype.SelectedValue;
            
            }

           
           
        }

        protected void gvManualEntry_RowCreated(object sender, GridViewRowEventArgs e)
        {

        }

        protected void gvManualEntry_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {

        }

        protected void gvManualEntry_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        private void SelectMode()
        {
            try
            {
                ViewState["Save_Flag"] = "View";
                solutions.CssClass = "tbl_entity_entry";
                solutions_static.CssClass = "tbl_entity_entry";
                ddlentityname.ClearSelection();
                string uniqueId = gvManualEntry.Rows[gvManualEntry.SelectedIndex].Cells[0].Text;
                hfExistingTxnUniqueId.Value = uniqueId;

                DataTable dt_manual = manualentry.GetManualFields(uniqueId, Session["FinId"].ToString(), PageName);
                if (dt_manual.Rows.Count > 0)
                {
                    string fileId = dt_manual.Rows[0]["MANUAL_FILE_ID"].ToString();
                    ViewState["DelFlag"] = dt_manual.Rows[0]["MANUAL_STATUS"].ToString();
                    hfExistingFileId.Value = fileId;
                    hfExistingEntityId.Value = dt_manual.Rows[0]["ENTITY_ID"].ToString();
                    LoadEntityDDL(fileId, LoadMappedFromDbToForm(uniqueId), false);
                }
                ResetMyPage();
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    //objBin.Write("GenConfig:-Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }

        }

        protected void gvManualEntry_SelectedIndexChanged(object sender, EventArgs e)
        {
            SelectMode();
        }

        protected void gvManualEntry_opengl_RowCreated(object sender, GridViewRowEventArgs e)
        {

        }

        protected void gvManualEntry_opengl_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {

        }

        protected void gvManualEntry_opengl_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void gvManualEntry_opengl_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void gvManualEntry_opengl_DataBound(object sender, EventArgs e)
        {
            if (ddlopengltype.SelectedValue == "oc_stmt")
            {
                if (this.gvManualEntry_opengl.Rows.Count == 0)
                    this.gvManualEntry_opengl.Visible = false;
                else
                    this.gvManualEntry_opengl.Visible = true;

                if (this.GridView1.Rows.Count == 0)
                    this.GridView1.Visible = false;
                else
                    this.GridView1.Visible = true;
            }
            else
            {
                if (this.gvManualEntry_opengl_1.Rows.Count == 0)
                    this.gvManualEntry_opengl_1.Visible = false;
                else
                    this.gvManualEntry_opengl_1.Visible = true;

                if (this.GridView1_1.Rows.Count == 0)
                    this.GridView1_1.Visible = false;
                else
                    this.GridView1_1.Visible = true;
            }
        }


        protected void gvradiant_RowCreated(object sender, GridViewRowEventArgs e)
        {

        }

        protected void gvradiant_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {

        }

        protected void gvradiant_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void gvradiant_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void gvradiant_DataBound(object sender, EventArgs e)
        {
            if (ddlopengltype.SelectedValue == "RADIANT_V" || ddlopengltype.SelectedValue == "RADIANT_S")
            {
                if (this.gvradiant.Rows.Count == 0)
                    this.gvradiant.Visible = false;
                else
                    this.gvradiant.Visible = true;

                if (this.GridView2.Rows.Count == 0)
                    this.GridView2.Visible = false;
                else
                    this.GridView2.Visible = true;
            }
            else
            {
                if (this.gvworldline.Rows.Count == 0)
                    this.gvworldline.Visible = false;
                else
                    this.gvworldline.Visible = true;

                if (this.GridView3.Rows.Count == 0)
                    this.GridView3.Visible = false;
                else
                    this.GridView3.Visible = true;
            }
        }

        private void ShowMsg(string Msg)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
        }
    }
}