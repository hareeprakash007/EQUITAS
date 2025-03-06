using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using CrystalDecisions.Web;
using Recon_Reports;
using Microsoft.Reporting.WebForms;
using System.Data.SqlClient;
using System.Data;
using System.IO;
using iTextSharp.text.pdf;
using System.Text;
using System.Reflection;
using System.Runtime.InteropServices;
using Excell = Microsoft.Office.Interop.Excel;
using System.Globalization;
using System.Threading;
using Recon_Configuration;
using ClosedXML.Excel;
using System.Web.Services;
using System.Web.Script.Services;
using System.Net;
using System.Xml;
using Newtonsoft.Json;

namespace StarRECON
{
    public partial class LiabilityCBSposting : System.Web.UI.Page
    {

        BL_LiabilityCBSposting ObjLiabilityCBSposting = new BL_LiabilityCBSposting();
        RECON_CBS_POSTING_API ObjCbsPosting = new RECON_CBS_POSTING_API();
        string Msg = string.Empty;
        string PageName = "Liability CBS Posting Page";
        string AlertMsg = string.Empty;
        string responseContentt = string.Empty;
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
                    DisableControl1();
                    DisableControl2();
                    if (Session["MODE"].ToString() == "C")
                    {
                        ddlProductName.Enabled = false;
                        DisableControl1();
                        EnableControl2();
                        btnDe_Authorize.Visible = true;
                        //DisableControl2();
                        //ObjCbsPosting.gridPopulateFileGenn(GridViewFileGenn);
                    }
                    else if (Session["MODE"].ToString() == "M")
                    {
                        DisableControl2();
                    }
                    else if (Session["MODE"].ToString() == "D")
                    {
                        // ObjCbsPosting.gridPopulateFileGenn(GridViewFileGenn);
                        EnableControl2();//For Check Testing Purpose
                    }
                }
                else
                {
                    RemoveCommasFromTextBoxes(this.Page.Controls);
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    ObjLiabilityCBSposting.Write("Liability Posting Screen:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }

        }

        private void RemoveCommasFromTextBoxes(ControlCollection controls)
        {
            foreach (Control control in controls)
            {
                // Check if the control is a TextBox
                TextBox textBox = control as TextBox;
                if (textBox != null) // Proceed if it's a TextBox
                {
                    // Remove commas from the TextBox value
                    textBox.Text = textBox.Text.Replace(",", "");
                }

                // If there are nested controls (like inside a panel, etc.), recurse
                if (control.HasControls())
                {
                    RemoveCommasFromTextBoxes(control.Controls);
                }
            }
        }


        protected void ddlProductName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlProductName.SelectedItem.Text == "N_NEFT")
            {
                if (Session["MODE"].ToString() == "D" || Session["MODE"].ToString() == "M")
                {
                    EnableControl();
                }
                ObjCbsPosting.BindDebitGL(ddlDebitGL1, Session["FinId"].ToString(), PageName, ddlProductName.SelectedItem.Text);
            }

        }
        protected void ddlProductName_Checker_SelectedIndexChanged(object sender, EventArgs e)
        {
            ObjCbsPosting.BindDebitGL(ddlDebitGL1, Session["FinId"].ToString(), PageName, ddlProname2.SelectedItem.Text);
        }

        private void EnableControl()
        {
            ddlDebitGL.Enabled = true;
            ddlIssAcq.Enabled = true;
            txtStartTxnDate.Enabled = true;
            txtDeviceType.Enabled = true;
            txtRefNUm.Enabled = true;
            txtAccNO.Enabled = true;
            TxtIfscCode.Enabled = true;
            btnFilterSearch.Visible = true;
        }
        private void EnableControl2()
        {
            txtifsc2.Enabled = true;
            txtAcNo2.Enabled = true;
            txtRef2.Enabled = true;
            txtDevice2.Enabled = true;
            ddlAcIs2.Enabled = true;
            txtValudate2.Enabled = true;
            ddlDebitGl2.Enabled = true;
            ddlProname2.Enabled = true;
        }
        private void DisableControl1()
        {

            ddlDebitGL.Enabled = false;
            ddlIssAcq.Enabled = false;
            txtStartTxnDate.Enabled = false;
            txtDeviceType.Enabled = false;
            txtRefNUm.Enabled = false;
            txtAccNO.Enabled = false;
            TxtIfscCode.Enabled = false;
            btnFilterSearch.Visible = false;
        }

        private void DisableControl2()
        {
            txtifsc2.Enabled = false;
            txtAcNo2.Enabled = false;
            txtRef2.Enabled = false;
            txtDevice2.Enabled = false;
            ddlAcIs2.Enabled = false;
            txtValudate2.Enabled = false;
            ddlDebitGl2.Enabled = false;
            ddlProname2.Enabled = false;
        }

        //private void ShowMsg(string Msg)
        //{
        //    lblMsg.Visible = true;
        //    if (Msg.Contains("^")) { lblMsg.ForeColor = System.Drawing.Color.Red; }
        //    else { lblMsg.ForeColor = System.Drawing.Color.Green; }
        //    lblMsg.Text = Msg.ToString().Replace("^", "");

        //}
        protected void btnCbsPosting_Click(object sender, EventArgs e)
        {
            if (btnCbsPosting.Text == "Authorize")
            {
                string strMsg = "";
                foreach (GridViewRow row in GridSearch.Rows)
                {
                    CheckBox chkSelect = (CheckBox)row.FindControl("chkRow1");

                    if (chkSelect != null && chkSelect.Checked)
                    {
                        string txnUniqueID = ((Label)row.FindControl("lblTxnUniqueID")).Text;
                        string valueDate1 = ((Label)row.FindControl("lblValueDate")).Text;
                        //DateTime date = DateTime.ParseExact(valueDate1, "yyyyMMdd", CultureInfo.InvariantCulture);
                        //string valueDate = date.ToString("dd-MMM-yy", CultureInfo.InvariantCulture).ToUpper();

                        string debitCredit = ((Label)row.FindControl("lblDebitCredit")).Text;
                        string txnDate1 = ((Label)row.FindControl("lblTxnDate")).Text;
                        //DateTime date1 = DateTime.ParseExact(txnDate1, "yyyyMMdd", CultureInfo.InvariantCulture);
                        //string txnDate = date.ToString("dd-MMM-yy", CultureInfo.InvariantCulture).ToUpper();

                        string product = ((Label)row.FindControl("lblProduct")).Text;
                        string refNum = ((Label)row.FindControl("lblRefNum")).Text;
                        string amountSource = ((Label)row.FindControl("lblAmountSource")).Text;
                        string acNum1 = ((Label)row.FindControl("lblAcNum1")).Text;
                        string acNum2 = ((Label)row.FindControl("lblAcNum2")).Text;
                        ShowMsg(ObjCbsPosting.GridCBSPostingAuthorizeAdd(txnUniqueID, valueDate1, debitCredit, txnDate1, product, refNum, amountSource, acNum1, acNum2, "", "", "Authorized", "Update"));
                        //ShowMsg(strMsg);
                    }
                }
                ObjCbsPosting.gridPopulateFileGenn(GridSearch, "F2", "", txtStartTxnDate.Text, txtRefNUm.Text, txtAccNO.Text, ddlProductName.SelectedItem.Text, "", TxtIfscCode.Text, "");

            }
            else if (btnCbsPosting.Text == "CBS Posting")
            {
                string strMsg = "";
                foreach (GridViewRow row in GridSearch.Rows)
                {
                    CheckBox chkSelect = (CheckBox)row.FindControl("chkRow1");

                    if (chkSelect != null && chkSelect.Checked)
                    {
                        string txnUniqueID = ((Label)row.FindControl("lblTxnUniqueID")).Text;
                        string valueDate1 = ((Label)row.FindControl("lblValueDate")).Text;
                        //DateTime date = DateTime.ParseExact(valueDate1, "yyyyMMdd", CultureInfo.InvariantCulture);
                        //string valueDate = date.ToString("dd-MMM-yy", CultureInfo.InvariantCulture).ToUpper();

                        string debitCredit = ((Label)row.FindControl("lblDebitCredit")).Text;
                        string txnDate1 = ((Label)row.FindControl("lblTxnDate")).Text;
                        //DateTime date1 = DateTime.ParseExact(txnDate1, "yyyyMMdd", CultureInfo.InvariantCulture);
                        //string txnDate = date.ToString("dd-MMM-yy", CultureInfo.InvariantCulture).ToUpper();

                        string product = ((Label)row.FindControl("lblProduct")).Text;
                        string refNum = ((Label)row.FindControl("lblRefNum")).Text;
                        string amountSource = ((Label)row.FindControl("lblAmountSource")).Text;
                        string acNum1 = ((Label)row.FindControl("lblAcNum1")).Text;
                        string acNum2 = ((Label)row.FindControl("lblAcNum2")).Text;
                        ShowMsg(ObjCbsPosting.GridCBSPostingAuthorizeAdd(txnUniqueID, valueDate1, debitCredit, txnDate1, product, refNum, amountSource, acNum1, acNum2, "", "", "AUTHORIZED", "Update")); ;

                    }
                }
                //ObjCbsPosting.gridPopulateFileGen(GridSearch, "F2", "", HttpContext.Current.Session["Txndate"].ToString(), HttpContext.Current.Session["Refnum"].ToString(), HttpContext.Current.Session["AccountNo"].ToString(), HttpContext.Current.Session["ProductType"].ToString(), "", HttpContext.Current.Session["IFSC_Code"].ToString(), "");
                ObjCbsPosting.gridPopulateFileGenn(GridSearch, "F2", "", txtStartTxnDate.Text, txtRefNUm.Text, txtAccNO.Text, ddlProductName.SelectedItem.Text, "", TxtIfscCode.Text, "");

            }


        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            //string Mode = "M";
            //if (Mode == "M")
            //{
            //    //Session["Mode"].ToString() == "D" || Session["Mode"].ToString() == "M"
            //    DataTable dt = new DataTable();
            //    dt = ObjCbsPosting.gridPopulateFileGen(GridSearch, "F2", "", txtStartTxnDate.Text, txtRefNUm.Text, txtAccNO.Text, ddlProductName.SelectedItem.Text, "", TxtIfscCode.Text, "");
            //}
            //if (Mode == "C")
            //{
            //Session["Mode"].ToString() == "C"
            btnDe_Authorize.Visible = true;
            //btnCbsPosting.Text = "Authorize";
            DataTable dt = new DataTable();
            dt = ObjCbsPosting.gridPopulateFileGenn(GridSearch, "F2", "", txtStartTxnDate.Text, txtRefNUm.Text, txtAccNO.Text, ddlProductName.SelectedItem.Text, "", TxtIfscCode.Text, "");
            //}
        }
        protected void btnDe_Authorize_Click(object sender, EventArgs e)
        {
            string Mode = "C";
            if (Mode == "C")
            {
                string strMsg = "";
                foreach (GridViewRow row in GridSearch.Rows)
                {
                    CheckBox chkSelect = (CheckBox)row.FindControl("chkRow1");

                    if (chkSelect != null && chkSelect.Checked)
                    {
                        string txnUniqueID = ((Label)row.FindControl("lblTxnUniqueID")).Text;
                        string valueDate = ((Label)row.FindControl("lblValueDate")).Text;
                        string debitCredit = ((Label)row.FindControl("lblDebitCredit")).Text;
                        string txnDate = ((Label)row.FindControl("lblTxnDate")).Text;
                        string product = ((Label)row.FindControl("lblProduct")).Text;
                        string refNum = ((Label)row.FindControl("lblRefNum")).Text;
                        string amountSource = ((Label)row.FindControl("lblAmountSource")).Text;
                        string acNum1 = ((Label)row.FindControl("lblAcNum1")).Text;
                        string acNum2 = ((Label)row.FindControl("lblAcNum2")).Text;
                        ShowMsg(ObjCbsPosting.GridCBSPostingAuthorizeAdd(txnUniqueID, valueDate, debitCredit, txnDate, product, refNum, amountSource, acNum1, acNum2, "", "", "TO Be Authorize", "Delete"));

                    }
                }
                ObjCbsPosting.gridPopulateFileGenn(GridSearch, "F2", "", txtStartTxnDate.Text, txtRefNUm.Text, txtAccNO.Text, ddlProductName.SelectedItem.Text, "", TxtIfscCode.Text, "");
            }
        }

        protected void btnSearch_Checker_Click(object sender, EventArgs e)
        {

            DataTable dt = new DataTable();
            dt = ObjCbsPosting.AuthorizedTxns(GridViewFileGenn, "F2", "", txtValudate2.Text, txtRef2.Text, txtAcNo2.Text, ddlProname2.SelectedItem.Text, "", txtifsc2.Text, "");


        }
        protected void btnDownload_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            try
            {
                ObjLiabilityCBSposting.Write("btnExport_Click event is clicked");

                if (Session["Mode"].ToString() == "C")
                {

                    //  dt = ObjLiabilityCBSposting.gridPopulatedt(GridSearch, Session["FinId"].ToString(), Session["AcqIss_Flag"].ToString(), Session["Txndate"].ToString(), Session["Refnum"].ToString(), Session["AccountNo"].ToString(), Session["ProductType"].ToString(), Session["DebitGL"].ToString(), Session["IFSC_Code"].ToString());
                    ExportExcel(dt, Session["ProductType"].ToString());

                }

                if (Session["Mode"].ToString() == "M")
                {

                    //  dt = ObjLiabilityCBSposting.gridPopulatedt(GridSearch, Session["FinId"].ToString(), Session["AcqIss_Flag"].ToString(), Session["Txndate"].ToString(), Session["Refnum"].ToString(), Session["AccountNo"].ToString(), Session["ProductType"].ToString(), Session["DebitGL"].ToString(), Session["IFSC_Code"].ToString());
                    ExportExcel(dt, Session["ProductType"].ToString());

                }

                if (Session["Mode"].ToString() == "D")
                {

                    //  dt = ObjLiabilityCBSposting.gridPopulatedt(GridSearch, Session["FinId"].ToString(), Session["AcqIss_Flag"].ToString(), Session["Txndate"].ToString(), Session["Refnum"].ToString(), Session["AccountNo"].ToString(), Session["ProductType"].ToString(), Session["DebitGL"].ToString(), Session["IFSC_Code"].ToString());
                    ExportExcel(dt, Session["ProductType"].ToString());

                }
            }
            catch (Exception ex)
            {
                ObjLiabilityCBSposting.Write("Exception in CBS POSting Page event : " + ex.Message.ToString());
            }
            finally
            {
                // Response.End();
            }
        }


        protected void BtnFileGenration_Click(object sender, EventArgs e)
        {
            if (ddlDebitGL1.SelectedItem.Text != "--Select--" && ddlDebitGL1.SelectedItem.Text != "")
            {
                // Create a StringBuilder to store the GEFU file content
                StringBuilder gefuContent = new StringBuilder();
                string filePath = Server.MapPath("~/GeneratedFiles/");
                string batchNumber = DateTime.Now.ToString("yyyyMMddHHmm");
                string fileName = "NEFT_IW_OW_" + DateTime.Now.ToString("ddMMyyyy") + "_" + batchNumber + ".txt";

                string hearderfields = "";
                string rec_type = "";
                string date_create = "";
                string bodyLine = "";

                // Body Field variable declaration
                string B_rec_type = "";
                string B_typ_txn = "";
                string B_cod_acct_no = "";
                String B_D_cod_acct_no = "";
                string B_cod_cc_brn = "";
                string B_cod_txn = "";
                string B_dat_txn = "";
                string B_cod_drcr = "";
                string B_dat_value = "";
                string B_txn_currency = "";
                string B_amt_txn_lcy = "";
                string B_amt_txn_tcy = "";
                string B_conv_rate = "";
                string B_reference_no = "";
                string B_ref_doc_no = "";
                string B_txt_txn_desc = "";
                string B_benef_ic = "";
                string B_benef_name = "";
                string B_benef_add1 = "";
                string B_benef_add2 = "";
                string B_benef_add3 = "";
                string B_benef_city = "";
                string B_benef_state = "";
                string B_benef_cntry = "";
                string B_benef_zip = "";
                string B_flg_option = "";
                string B_cod_issuer = "";
                string B_cod_pay_brn = "";
                string B_flg_fdt = "";
                string B_cod_mis_code = "";

                string bodyfields = "";

                double F_sumof_dr_amount = 0;
                double F_sumof_cr_amount = 0;

                int F_sumof_dr_count = 0;
                int F_sumof_cr_count = 0;

                // Footer Field variable declaration
                string footerfields = "";
                string F_rec_type = "";
                string F_no_of_dr = "";
                string F_amt_dr = "";
                string F_no_of_cr = "";
                string F_amt_cr = "";


                // Load the XML document once (not inside the loop)
                XmlDocument XMLDom = new XmlDocument();
                XMLDom.Load(HttpContext.Current.Request.PhysicalApplicationPath + "XmlFiles/NEFT_GEFU_GEN.xml");

                // Retrieve header fields and lengths from XML
                hearderfields = XMLDom.SelectSingleNode("CONFIGURATION/HEADER_MESSAGE/HEADER_MESSAGE_FIELD").InnerText.ToString();
                string[] Header_fld_split = hearderfields.Split(',');

                string fldLength = XMLDom.SelectSingleNode("CONFIGURATION/HEADER_MESSAGE/VALIDLENGTH").InnerText.ToString();
                int[] Header_split = Array.ConvertAll(fldLength.Split(','), int.Parse);

                // Prepare h_input (use appropriate values based on your actual data)
                string[] h_input = new string[2];
                h_input[0] = "1";
                h_input[1] = DateTime.Now.ToString("yyyyMMdd");

                int item1 = 0;

                // Loop through header fields and their corresponding lengths
                for (int i = 0; i < Header_fld_split.Length; i++)
                {
                    // Process based on the header name
                    if (Header_fld_split[i] == "rec_type")
                    {
                        item1 = Header_split[i] - h_input[0].Length;
                        rec_type = h_input[0] + new string(' ', item1); // Padding with spaces
                    }
                    else if (Header_fld_split[i] == "date_create")
                    {
                        item1 = Header_split[i] - h_input[1].Length;
                        date_create = h_input[1] + new string(' ', item1); // Padding with spaces

                        // Combine rec_type and date_create for the final body line
                        bodyLine = rec_type + date_create;

                        // Append the body line to the GEFU content
                        gefuContent.AppendLine(bodyLine);
                    }
                }

                // Iterate over selected rows in GridView
                foreach (GridViewRow row in GridViewFileGenn.Rows)
                {
                    CheckBox chkRow = (CheckBox)row.FindControl("chkRow1");

                    if (chkRow != null && chkRow.Checked)
                    {
                        // Body of the content

                        // Retrieve header fields and lengths from XML
                        bodyfields = XMLDom.SelectSingleNode("CONFIGURATION/BODYMSG/BODYMSG_MESSAGE_FIELD").InnerText.ToString();
                        string[] Bdy_fld_split = bodyfields.Split(',');

                        string Bdy_fldLength = XMLDom.SelectSingleNode("CONFIGURATION/BODYMSG/BDY_VALIDLENGTH").InnerText.ToString();
                        int[] Bdy_split = Array.ConvertAll(Bdy_fldLength.Split(','), int.Parse);

                        // Prepare h_input (use appropriate values based on your actual data)
                        string[] B_input = new string[30];
                        B_input[0] = "2";
                        B_input[1] = "01";
                        B_input[2] = ((Label)row.FindControl("lblAcNum1")).Text; // Need to change
                        B_input[3] = "09999";
                        B_input[4] = "1408"; //Need to Change
                        string txnDateText = ((Label)row.FindControl("lblTxnDate")).Text;
                        DateTime txnDate;
                        if (DateTime.TryParse(txnDateText, out txnDate))
                        {
                            // If the date parsing is successful, format the date as "yyyyMMdd"
                            B_input[5] = txnDate.ToString("yyyyMMdd");
                        }
                        B_input[6] = ((Label)row.FindControl("lblDebitCredit")).Text;
                        string valueDateText = ((Label)row.FindControl("lblValueDate")).Text;
                        DateTime valueDate;
                        if (DateTime.TryParse(valueDateText, out valueDate))
                        {
                            // If the date parsing is successful, format the date as "yyyyMMdd"
                            B_input[7] = valueDate.ToString("yyyyMMdd");
                        }
                        B_input[8] = " ";
                        B_input[9] = ((Label)row.FindControl("lblAmountSource")).Text;
                        B_input[10] = ((Label)row.FindControl("lblAmountSource")).Text;
                        B_input[11] = "1";
                        B_input[12] = "123456789123";
                        B_input[13] = "123456789123";
                        B_input[14] = ((Label)row.FindControl("lblRefNum")).Text;
                        B_input[15] = " ";
                        B_input[16] = " ";
                        B_input[17] = " ";
                        B_input[18] = " ";
                        B_input[19] = " ";
                        B_input[20] = " ";
                        B_input[21] = " ";
                        B_input[22] = " ";
                        B_input[23] = " ";
                        B_input[24] = "30";
                        B_input[25] = " ";
                        B_input[26] = " ";
                        B_input[27] = "N";
                        B_input[28] = " ";

                        // Loop through header fields and their corresponding lengths
                        for (int i = 0; i < Bdy_fld_split.Length; i++)
                        {
                            // Process based on the header name
                            if (Bdy_fld_split[i] == "rec_type")
                            {
                                item1 = Bdy_split[i] - B_input[0].Length;
                                B_rec_type = B_input[0] + new string(' ', item1); // Padding with spaces
                            }
                            if (Bdy_fld_split[i] == "typ_txn")
                            {
                                item1 = Bdy_split[i] - B_input[1].Length;
                                B_typ_txn = B_input[1] + new string(' ', item1); // Padding with spaces
                            }
                            if (Bdy_fld_split[i] == "cod_acct_no")
                            {
                                item1 = Bdy_split[i] - B_input[2].Length;
                                B_cod_acct_no = B_input[2] + new string(' ', item1); // Padding with spaces
                                if (ddlDebitGL1.SelectedItem.Text != "--Select--")
                                {
                                    item1 = Bdy_split[i] - ddlDebitGL1.SelectedItem.Text.Length;
                                    B_D_cod_acct_no = ddlDebitGL1.SelectedItem.Text + new string(' ', item1);
                                }
                                if (txtCreditGL.Text.ToString() != "")
                                {
                                    B_cod_acct_no = "";
                                    item1 = Bdy_split[i] - txtCreditGL.Text.Length;
                                    B_cod_acct_no = txtCreditGL.Text + new string(' ', item1);
                                }
                            }
                            if (Bdy_fld_split[i] == "cod_cc_brn")
                            {
                                item1 = Bdy_split[i] - B_input[3].Length;
                                B_cod_cc_brn = B_input[3] + new string(' ', item1); // Padding with spaces
                            }
                            if (Bdy_fld_split[i] == "cod_txn")
                            {
                                item1 = Bdy_split[i] - B_input[4].Length;
                                B_cod_txn = B_input[4] + new string(' ', item1); // Padding with spaces
                            }
                            if (Bdy_fld_split[i] == "dat_txn")
                            {
                                item1 = Bdy_split[i] - B_input[5].Length;
                                B_dat_txn = B_input[5] + new string(' ', item1); // Padding with spaces
                            }
                            if (Bdy_fld_split[i] == "cod_drcr")
                            {
                                item1 = Bdy_split[i] - B_input[6].Length;
                                B_cod_drcr = B_input[6] + new string(' ', item1); // Padding with spaces
                            }
                            if (Bdy_fld_split[i] == "dat_value")
                            {
                                item1 = Bdy_split[i] - B_input[7].Length;
                                B_dat_value = B_input[7] + new string(' ', item1); // Padding with spaces
                            }
                            if (Bdy_fld_split[i] == "txn_currency")
                            {
                                item1 = Bdy_split[i] - B_input[8].Length;
                                B_txn_currency = B_input[8] + new string(' ', item1); // Padding with spaces
                            }
                            if (Bdy_fld_split[i] == "amt_txn_lcy")
                            {
                                item1 = Bdy_split[i] - B_input[9].Length;
                                B_amt_txn_lcy = B_input[9] + new string(' ', item1); // Padding with spaces
                            }
                            if (Bdy_fld_split[i] == "amt_txn_tcy")
                            {
                                item1 = Bdy_split[i] - B_input[10].Length;
                                B_amt_txn_tcy = B_input[10] + new string(' ', item1); // Padding with spaces
                            }
                            if (Bdy_fld_split[i] == "conv_rate")
                            {
                                item1 = Bdy_split[i] - B_input[11].Length;
                                B_conv_rate = B_input[11] + new string(' ', item1); // Padding with spaces
                            }
                            if (Bdy_fld_split[i] == "reference_no")
                            {
                                item1 = Bdy_split[i] - B_input[12].Length;
                                B_reference_no = B_input[12] + new string(' ', item1); // Padding with spaces
                            }
                            if (Bdy_fld_split[i] == "ref_doc_no")
                            {
                                item1 = Bdy_split[i] - B_input[13].Length;
                                B_ref_doc_no = B_input[13] + new string(' ', item1); // Padding with spaces
                            }
                            if (Bdy_fld_split[i] == "txt_txn_desc")
                            {
                                item1 = Bdy_split[i] - B_input[14].Length;
                                B_txt_txn_desc = B_input[14] + new string(' ', item1); // Padding with spaces
                            }
                            if (Bdy_fld_split[i] == "benef_ic")
                            {
                                item1 = Bdy_split[i] - B_input[15].Length;
                                B_benef_ic = B_input[15] + new string(' ', item1); // Padding with spaces
                            }
                            if (Bdy_fld_split[i] == "benef_name")
                            {
                                item1 = Bdy_split[i] - B_input[16].Length;
                                B_benef_name = B_input[16] + new string(' ', item1); // Padding with spaces
                            }
                            if (Bdy_fld_split[i] == "benef_add1")
                            {
                                item1 = Bdy_split[i] - B_input[17].Length;
                                B_benef_add1 = B_input[17] + new string(' ', item1); // Padding with spaces
                            }
                            if (Bdy_fld_split[i] == "benef_add2")
                            {
                                item1 = Bdy_split[i] - B_input[18].Length;
                                B_benef_add2 = B_input[18] + new string(' ', item1); // Padding with spaces
                            }
                            if (Bdy_fld_split[i] == "benef_add3")
                            {
                                item1 = Bdy_split[i] - B_input[19].Length;
                                B_benef_add3 = B_input[19] + new string(' ', item1); // Padding with spaces
                            }
                            if (Bdy_fld_split[i] == "benef_city")
                            {
                                item1 = Bdy_split[i] - B_input[20].Length;
                                B_benef_city = B_input[20] + new string(' ', item1); // Padding with spaces
                            }
                            if (Bdy_fld_split[i] == "benef_state")
                            {
                                item1 = Bdy_split[i] - B_input[21].Length;
                                B_benef_state = B_input[21] + new string(' ', item1); // Padding with spaces
                            }
                            if (Bdy_fld_split[i] == "benef_cntry")
                            {
                                item1 = Bdy_split[i] - B_input[22].Length;
                                B_benef_cntry = B_input[22] + new string(' ', item1); // Padding with spaces
                            }
                            if (Bdy_fld_split[i] == "benef_zip")
                            {
                                item1 = Bdy_split[i] - B_input[23].Length;
                                B_benef_zip = B_input[23] + new string(' ', item1); // Padding with spaces
                            }
                            if (Bdy_fld_split[i] == "flg_option")
                            {
                                item1 = Bdy_split[i] - B_input[24].Length;
                                B_flg_option = B_input[24] + new string(' ', item1); // Padding with spaces
                            }
                            if (Bdy_fld_split[i] == "cod_issuer")
                            {
                                item1 = Bdy_split[i] - B_input[25].Length;
                                B_cod_issuer = B_input[25] + new string(' ', item1); // Padding with spaces
                            }
                            if (Bdy_fld_split[i] == "cod_pay_brn")
                            {
                                item1 = Bdy_split[i] - B_input[26].Length;
                                B_cod_pay_brn = B_input[26] + new string(' ', item1); // Padding with spaces
                            }
                            if (Bdy_fld_split[i] == "flg_fdt")
                            {
                                item1 = Bdy_split[i] - B_input[27].Length;
                                B_flg_fdt = B_input[27] + new string(' ', item1); // Padding with spaces
                            }
                            if (Bdy_fld_split[i] == "cod_mis_code")
                            {
                                item1 = Bdy_split[i] - B_input[28].Length;
                                B_cod_mis_code = B_input[28] + new string(' ', item1); // Padding with spaces
                                if (ddlDebitGL1.SelectedItem.Text != "--Select--")
                                {
                                    B_cod_drcr = "D";
                                    bodyLine = B_rec_type + B_typ_txn + B_D_cod_acct_no + B_cod_cc_brn + B_cod_txn + B_dat_txn + B_cod_drcr + B_dat_value + B_txn_currency + B_amt_txn_lcy + B_amt_txn_tcy + B_conv_rate + B_reference_no + B_ref_doc_no + B_txt_txn_desc + B_benef_ic + B_benef_name + B_benef_add1 + B_benef_add2 + B_benef_add3 + B_benef_city + B_benef_state + B_benef_cntry + B_benef_zip + B_flg_option + B_cod_issuer + B_cod_pay_brn + B_flg_fdt + B_cod_mis_code;

                                    //Append the body line to the GEFU content
                                    gefuContent.AppendLine(bodyLine);

                                    if (B_cod_drcr == "D")
                                    {
                                        F_sumof_dr_amount += Convert.ToDouble(B_input[9].Replace(".",""));
                                        F_sumof_dr_count++;
                                    }

                                    B_cod_drcr = "C";
                                    bodyLine = B_rec_type + B_typ_txn + B_cod_acct_no + B_cod_cc_brn + B_cod_txn + B_dat_txn + B_cod_drcr + B_dat_value + B_txn_currency + B_amt_txn_lcy + B_amt_txn_tcy + B_conv_rate + B_reference_no + B_ref_doc_no + B_txt_txn_desc + B_benef_ic + B_benef_name + B_benef_add1 + B_benef_add2 + B_benef_add3 + B_benef_city + B_benef_state + B_benef_cntry + B_benef_zip + B_flg_option + B_cod_issuer + B_cod_pay_brn + B_flg_fdt + B_cod_mis_code;

                                    //Append the body line to the GEFU content
                                    gefuContent.AppendLine(bodyLine);

                                    if (B_cod_drcr == "C")
                                    {
                                        F_sumof_cr_amount += Convert.ToDouble(B_input[9].Replace(".", ""));
                                        F_sumof_cr_count++;
                                    }
                                }
                            }

                            //else if (Header_fld_split[i] == "cod_acct_no")
                            //{
                            //    item1 = Bdy_split[i] - B_input[1].Length;
                            //    date_create = h_input[1] + new string(' ', item1); // Padding with spaces

                            //bodyLine = B_rec_type + B_typ_txn + B_cod_acct_no + B_cod_cc_brn + B_cod_txn + B_cod_txn + B_dat_txn;

                            // Append the body line to the GEFU content
                            //gefuContent.AppendLine(bodyLine);
                            //}
                        }
                    }
                }


                // Footer Section (same as before)
                //string footer_rec_type = "3".PadRight(1);
                //string no_of_dr = "1".PadLeft(9, '0');
                //string amt_dr = (1001.10m * 100).ToString("000000000000000");
                //string no_of_cr = "0".PadLeft(9, '0');
                //string amt_cr = "0".PadLeft(15, '0');


                // Retrieve header fields and lengths from XML
                footerfields = XMLDom.SelectSingleNode("CONFIGURATION/FOOTER_MESSAGE/FOOTER_MESSAGE_FIELD").InnerText.ToString();
                string[] Footer_fld_split = footerfields.Split(',');

                string F_fldLength = XMLDom.SelectSingleNode("CONFIGURATION/FOOTER_MESSAGE/FOOTER_VALIDLENGTH").InnerText.ToString();
                int[] Footer_split = Array.ConvertAll(F_fldLength.Split(','), int.Parse);

                // Prepare h_input (use appropriate values based on your actual data)
                string[] f_input = new string[5];
                f_input[0] = "1";
                f_input[1] = Convert.ToString(F_sumof_dr_count);
                f_input[2] = Convert.ToString(F_sumof_dr_amount);
                f_input[3] = Convert.ToString(F_sumof_cr_count);
                f_input[4] = Convert.ToString(F_sumof_cr_amount);

                int item2 = 0;

                // Loop through header fields and their corresponding lengths
                for (int i = 0; i < Footer_fld_split.Length; i++)
                {
                    // Process based on the header name
                    if (Footer_fld_split[i] == "rec_type")
                    {
                        item1 = Footer_split[i] - f_input[0].Length;
                        F_rec_type = f_input[0] + new string(' ', item2); // Padding with spaces
                    }
                    if (Footer_fld_split[i] == "no_of_dr")
                    {
                        item2 = Footer_split[i] - f_input[1].Length;
                        F_no_of_dr = f_input[1] + new string(' ', item2); // Padding with spaces
                    }
                    if (Footer_fld_split[i] == "amt_dr")
                    {
                        item2 = Footer_split[i] - f_input[2].Length;
                        F_amt_dr = f_input[2] + new string(' ', item2); // Padding with spaces
                    }
                    if (Footer_fld_split[i] == "no_of_cr")
                    {
                        item2 = Footer_split[i] - f_input[3].Length;
                        F_no_of_cr = f_input[3] + new string(' ', item2); // Padding with spaces
                    }
                    else if (Footer_fld_split[i] == "amt_cr")
                    {
                        item2 = Footer_split[i] - f_input[4].Length;
                        F_amt_cr = f_input[4] + new string(' ', item2); // Padding with spaces

                        // Combine rec_type and date_create for the final body line
                        bodyLine = F_rec_type + F_no_of_dr + F_amt_dr + F_no_of_cr + F_amt_cr;

                        // Append the body line to the GEFU content
                        gefuContent.AppendLine(bodyLine);
                    }
                }

                // Create the footer line
                //string footerLine = footer_rec_type + no_of_dr + amt_dr + no_of_cr + amt_cr;

                //// Append the footer to the GEFU content
                //gefuContent.AppendLine(footerLine);
                string fullFilePath = filePath + fileName;
                System.IO.File.WriteAllText(fullFilePath, gefuContent.ToString());

                // Trigger file download in the browser
                Response.Clear(); // Clear any previous content in the response
                Response.ContentType = "application/octet-stream"; // This tells the browser to treat the file as a download
                Response.AddHeader("Content-Disposition", "attachment; filename=" + fileName); // Set the filename for download
                Response.Write(gefuContent.ToString()); // Write the content of the file to the response
                Response.End();

                ShowMsg("Successfully generate the GEGU file ...!");
            }
            else
            {
                ShowMsg("Please select the debit GL and generate the GEGU file ...!");
            }
        }

        private void AddElementWithLength(XmlDocument doc, XmlElement parentElement, string elementName, string innerText, string length)
        {
            XmlElement element = doc.CreateElement(elementName);
            element.SetAttribute("length", length);
            element.InnerText = innerText.PadRight(int.Parse(length), ' '); // Ensure the text length matches
            parentElement.AppendChild(element);
        }

        private void ExportExcel(DataTable dt, string ReportName)
        {
            try
            {
                DataTable dt1 = new DataTable();

                dt1 = dt;

                HttpResponse response = HttpContext.Current.Response;
                using (XLWorkbook wb = new XLWorkbook())
                {
                    if (dt1.Rows.Count > 0)
                    {

                        wb.Worksheets.Add(dt1, ReportName);

                    }
                    string ReportFileName = ReportName + ".xlsx";
                    Response.Clear();
                    Response.Buffer = true;
                    Response.Charset = "";
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    Response.AddHeader("content-disposition", "attachment;filename=" + ReportFileName);
                    HttpCookie MyCookie = new HttpCookie("DownloadTokenRpt");
                    DateTime now = DateTime.Now;
                    MyCookie.Value = now.ToString();
                    MyCookie.Expires = now.AddHours(1);
                    MyCookie.HttpOnly = false;
                    Response.Cookies.Add(MyCookie);
                    using (MemoryStream MyMemoryStream = new MemoryStream())
                    {
                        try
                        {
                            wb.SaveAs(MyMemoryStream);
                            MyMemoryStream.WriteTo(Response.OutputStream);
                            Response.Flush();
                            // Response.End();  -- to avoid System.Threading.ThreadAbortException
                            Response.SuppressContent = true;
                            HttpContext.Current.ApplicationInstance.CompleteRequest();
                        }
                        catch (Exception ex1)
                        {
                            ObjLiabilityCBSposting.Write("Exception in Reports page on button Export click event : " + ex1.Message.ToString());
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                ObjLiabilityCBSposting.Write("Exception in CBS POsting screen excel Download : " + ex.Message.ToString());
            }
            finally
            {
                //Response.End();
            }

        }




        private void ShowMsg(string Msg)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
        }

        protected void btnStatus_Click(object sender, EventArgs e)
        {

            try
            {
                GetStatusApiRes();
            }
            catch (Exception Ex)
            {
                ObjLiabilityCBSposting.Write("Exception in CBS POSting Page event : " + Ex.Message.ToString());
            }
        }


        public string GetStatusApiRes()
        {
            string UploadFilePath = string.Empty;
            string devicetype = string.Empty;
            string responseFromServer = string.Empty;
            //string refnum = hdnGLUnique.Value.TrimEnd(',');
            //string[] refnumArray = refnum.Split(',');
            var requestData = new
            {
                //UploadFilePath = refnumArray
                //,
                //devicetype=Session["ProductType"].ToString()
            };

            string apiUrlRequest = "http://localhost:65210/LiabilityCBSposting.aspx/GetStatusApi";
            try
            {
                WebRequest request = WebRequest.Create(apiUrlRequest);
                request.Method = "GET";
                request.ContentType = "application/json";

                using (WebResponse response = request.GetResponse())
                {

                    using (Stream dataStream = response.GetResponseStream())
                    {

                        StreamReader reader = new StreamReader(dataStream);
                        responseFromServer = reader.ReadToEnd();


                        Console.WriteLine(responseFromServer);
                    }
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return responseFromServer;
        }

        [WebMethod, ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = false)]
        public static string GetStatusApi(string[] items)
        {
            BL_LiabilityCBSposting ObjLiabilityCBSposting = new BL_LiabilityCBSposting();
            string RetMsg = "";
            for (int i = 0; i < items.Length; i++)
            {
                //RetMsg = "completed";
                RetMsg = ObjLiabilityCBSposting.checkstatement(items[i]);

            }

            return RetMsg;

        }


        protected void BtnFileupload_Click(object sender, EventArgs e)
        {
            string strMsg = "";
            if (fileUpload.HasFile)
            {
                string fileExtension = Path.GetExtension(fileUpload.FileName).ToLower();
                if (fileExtension == ".xlsx" || fileExtension == ".xls")
                {
                    try
                    {
                        string filePath = Server.MapPath("~/GeneratedFiles/") + fileUpload.FileName;
                        fileUpload.SaveAs(filePath);
                        using (var workbook = new XLWorkbook(filePath))
                        {
                            var worksheet = workbook.Worksheet(1);
                            int rowCount = worksheet.RowsUsed().Count();
                            for (int row = 2; row <= rowCount; row++)
                            {
                                string refNum = worksheet.Cell(row, 1).GetValue<string>();
                                string amountSource = worksheet.Cell(row, 2).GetValue<string>();
                                string acNum1 = worksheet.Cell(row, 3).GetValue<string>();
                                string statusFromCBS = worksheet.Cell(row, 4).GetValue<string>();
                                string statusFromNPCI = worksheet.Cell(row, 5).GetValue<string>();
                                strMsg = ObjCbsPosting.UploadExcelFiles(refNum, amountSource, acNum1, statusFromCBS, statusFromNPCI);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // Handle any errors that occur
                        Response.Write("Error: " + ex.Message);
                    }
                }


            }
        }




        NEFT_API_CBS_POSTING InitiateDigiIFTRequest = new NEFT_API_CBS_POSTING();




        private string GenerateConversationID(string appId)
        {
            string timestamp = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            Random rand = new Random();
            string randomNumber = rand.Next(10000, 99999).ToString();
            return appId + timestamp + randomNumber;
        }
        private string GenerateExternalReferenceId()
        {
            string timestamp = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            Random rand = new Random();
            string randomNumber = rand.Next(10000, 99999).ToString();
            return timestamp + randomNumber;
        }
        BL_Config_KeyField obj = new BL_Config_KeyField();
        string responseContentToken = "";

        protected void btnApiTokenCall_Click(object sender, EventArgs e)
        {
            string tokenUrl = "https://10.107.10.207:9443/oauth2/token";
            string postData = "grant_type=client_credentials";
            string username = "VQfnljWC4flffWcO1_jfrapTssga";
            string password = "JoLcEafaifIGOaGw1Lm6_eZNjNwa";
            string authValue = Convert.ToBase64String(Encoding.ASCII.GetBytes(username + ":" + password));
            BL_Config_KeyField obj = new BL_Config_KeyField();

            // Ensure LogFileName exists in the session
            if (Session["LogFileName"] == null)
            {
                obj.Write("Error: Session LogFileName is null.", "default_log.txt");
                return;
            }

            try
            {
                // Set TLS 1.2 as the security protocol (numeric equivalent of TLS 1.2)
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072; // TLS 1.2

                // Bypass SSL certificate validation (used for untrusted or self-signed certificates)
                ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };

                // Create the HTTP request to get the token
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(tokenUrl);
                request.Method = "POST";
                request.ContentType = "application/x-www-form-urlencoded";
                request.Headers["Authorization"] = "Basic " + authValue;

                // Write POST data to the request stream
                using (StreamWriter writer = new StreamWriter(request.GetRequestStream()))
                {
                    writer.Write(postData);
                }

                // Get the response from the server
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                {
                    responseContentToken = reader.ReadToEnd();

                    // Log the response
                    obj.Write("API RESPONSE: " + responseContentToken, Session["LogFileName"].ToString());
                }
            }
            catch (WebException ex)
            {
                string errorResponse = string.Empty;

                // If there is a response with the exception, read it
                if (ex.Response != null)
                {
                    using (StreamReader reader = new StreamReader(ex.Response.GetResponseStream()))
                    {
                        errorResponse = reader.ReadToEnd();
                    }
                }

                // Log WebException details
                obj.Write("API RESPONSE: " + ex.Message, Session["LogFileName"].ToString());
                obj.Write("Error Response: " + errorResponse, Session["LogFileName"].ToString());
            }
            catch (Exception ex)
            {
                // Log any unexpected errors
                obj.Write("Unexpected Error: " + ex.Message, Session["LogFileName"].ToString());
            }

        }

        protected void btnApiIntCall_Click(object sender, EventArgs e)
        {

            ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;


            string appId = "EQT";
            string conID = GenerateConversationID(appId);
            string exRefID = GenerateExternalReferenceId();
            string chanlID = "RCN";
            string remarks = "NEFT PROCESS CBS POSTING";
            string BalReq = "N";
            string apiUrl = "https://apibanking-uat.equitasbank.com/ift/v1.0.0/create";
            string bearerToken = responseContentToken;


            var requestObj = new
            {
                initiateDigiIFTReq = new
                {
                    msgHdr = new
                    {
                        channelID = chanlID,
                        transactionType = "details",
                        transactionSubType = "MADP",
                        conversationID = conID,
                        externalReferenceId = exRefID,
                        isAsync = false,
                        authInfo = new
                        {
                            branchID = "9999",
                            userID = "DIGIUSER",
                            token = "As1E4dhUj7H46"
                        }
                    },
                    msgBdy = new
                    {
                        fromAccountBranch = "3074",
                        preventiveFRMReq = new
                        {
                            channel = "IB",
                            eventType = "ft"
                        },
                        fromAccount = "107500006",
                        fromAccountCCY = 1,
                        toAccount = "107500005",
                        toAccountCCY = 1,
                        txnAmount = 7300,
                        txnType = 6,
                        glReferenceNo = "70000279",
                        toAccountBranch = "3074",
                        narrative = remarks,
                        balanceRequired = BalReq
                    }
                }
            };

            string requestBody = JsonConvert.SerializeObject(requestObj);

            try
            {

                HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create(apiUrl);
                webRequest.Method = "POST";
                webRequest.ContentType = "application/json";
                webRequest.Headers["Authorization"] = "Bearer " + bearerToken;


                webRequest.Timeout = 60000;
                webRequest.ReadWriteTimeout = 60000;


                using (StreamWriter writer = new StreamWriter(webRequest.GetRequestStream()))
                {
                    writer.Write(requestBody);
                }
                if (Session["LogFileName"] != null)
                {
                    obj.Write("API REQUEST BODY: " + requestBody, Session["LogFileName"].ToString());
                }
                using (HttpWebResponse response = (HttpWebResponse)webRequest.GetResponse())
                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                {
                    string responseContent = reader.ReadToEnd();
                    if (Session["LogFileName"] != null)
                    {
                        obj.Write("API RESPONSE: " + responseContent, Session["LogFileName"].ToString());
                    }
                }
            }
            catch (WebException ex)
            {
                string errorResponse = string.Empty;
                if (ex.Response != null)
                {
                    using (StreamReader reader = new StreamReader(ex.Response.GetResponseStream()))
                    {
                        errorResponse = reader.ReadToEnd();
                    }
                }
                if (Session["LogFileName"] != null)
                {
                    obj.Write("API CATCH ERROR: " + ex.Message, Session["LogFileName"].ToString());
                    obj.Write("Error Response: " + errorResponse, Session["LogFileName"].ToString());
                }
            }
            catch (Exception ex)
            {
                string errorMessage = "Unexpected Error: " + ex.Message;
                string stackTrace = "Stack Trace: " + ex.StackTrace;
                if (Session["LogFileName"] != null)
                {
                    obj.Write(errorMessage, Session["LogFileName"].ToString());
                    obj.Write(stackTrace, Session["LogFileName"].ToString());
                }

            }

        }

        protected void btnApiCall_Click(object sender, EventArgs e)
        {
            string appId = "EQT";
            string conID = GenerateConversationID(appId);
            string exRefID = GenerateExternalReferenceId();
            string chanlID = "RCN";
            string remarks = "NEFT PROCESS CBS POSTING";
            string BalReq = "N";

            string tokenUrl = "https://10.107.10.207:9443/oauth2/token";
            //string tokenUrl = "http://127.0.0.1:5000/oauth2/token";
            string postData = "grant_type=client_credentials";

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(tokenUrl);
            request.Method = "POST";
            request.ContentType = "application/x-www-form-urlencoded";

            string username = "VQfnljWC4flffWcO1_jfrapTssga";
            string password = "JoLcEafaifIGOaGw1Lm6_eZNjNwa";
            string authValue = Convert.ToBase64String(Encoding.ASCII.GetBytes(username + ":" + password));
            request.Headers["Authorization"] = "Basic " + authValue;

            using (StreamWriter writer = new StreamWriter(request.GetRequestStream()))
            {
                writer.Write(postData);
                obj.Write("API RESPONSE:" + postData.ToString(), Session["LogFileName"].ToString());
            }
            try
            {
                HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                {
                    responseContentt = reader.ReadToEnd();
                    obj.Write("API RESPONSE:" + responseContentt.ToString(), Session["LogFileName"].ToString());
                    //Response.Write("Token: " + responseContentt);
                }
            }
            catch (WebException ex)
            {
                using (StreamReader reader = new StreamReader(ex.Response.GetResponseStream()))
                {
                    string errorResponse = reader.ReadToEnd();
                    obj.Write("API RESPONSE:" + ex.Message.ToString(), Session["LogFileName"].ToString());
                    //Response.Write("Error: " + errorResponse);
                }
            }

            string apiUrl = "https://apibanking-uat.equitasbank.com/ift/v1.0.0/create";
            //string apiUrl = "http://127.0.0.1:5000/ift/v1.0.0/create";
            string bearerToken = responseContentt;




            var requestObj = new
            {
                initiateDigiIFTReq = new
                {
                    msgHdr = new
                    {
                        channelID = chanlID,
                        transactionType = "details",
                        transactionSubType = "MADP",
                        conversationID = conID,
                        externalReferenceId = exRefID,
                        isAsync = false,
                        authInfo = new
                        {
                            branchID = "9999",
                            userID = "DIGIUSER",
                            token = "As1E4dhUj7H46"
                        }
                    },
                    msgBdy = new
                    {
                        fromAccountBranch = "3074",
                        preventiveFRMReq = new
                        {
                            channel = "IB",
                            eventType = "ft"
                        },
                        fromAccount = "107500006",
                        fromAccountCCY = 1,
                        toAccount = "107500005",
                        toAccountCCY = 1,
                        txnAmount = 7300,
                        txnType = 6,
                        glReferenceNo = "70000279",
                        toAccountBranch = "3074",
                        narrative = remarks,
                        balanceRequired = BalReq
                    }
                }
            };

            //var requestObj = new NEFT_API_CBS_POSTING.InitiateDigiIFTReq
            //{
            //    msgHdr = new NEFT_API_CBS_POSTING.MsgHdr
            //    {
            //        ChannelID = "NLOS",
            //        TransactionType = "details",
            //        TransactionSubType = "MADP",
            //        ConversationID = "Fu7dGyBs6poxXxvTy0TDJtNwZaI",
            //        ExternalReferenceId = "ID1738401940640",
            //        IsAsync = false,
            //        AuthInfo = new NEFT_API_CBS_POSTING.AuthInfo
            //        {
            //            BranchID = "9999",
            //            UserID = "DIGIUSER",
            //            Token = "As1E4dhUj7H46"
            //        }
            //    },
            //    msgBdy = new NEFT_API_CBS_POSTING.MsgBdy
            //    {
            //        FromAccountBranch = "3074",
            //        PreventiveFRMReq = new NEFT_API_CBS_POSTING.PreventiveFRMReq
            //        {
            //            Channel = "IB",
            //            EventType = "ft"
            //        },
            //        FromAccount = "107500006",
            //        ToAccount = "107500005",
            //        ToAccountCCY = 1,
            //        TxnAmount = 7300,
            //        TxnType = 6,
            //        GlReferenceNo = "70000279",
            //        ToAccountBranch = "3074",
            //        Narrative = "70000279 Cash 7300 20250131 3074",
            //        BalanceRequired = "N"
            //    }
            //};

            string requestBody = JsonConvert.SerializeObject(requestObj);
            HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create(apiUrl);
            webRequest.Method = "POST";
            webRequest.ContentType = "application/json";
            webRequest.Headers["Authorization"] = "Bearer " + bearerToken;
            using (StreamWriter writer = new StreamWriter(webRequest.GetRequestStream()))
            {
                writer.Write(requestBody);
                obj.Write("API RESPONSE:" + requestBody.ToString(), Session["LogFileName"].ToString());
            }

            try
            {
                HttpWebResponse response = (HttpWebResponse)webRequest.GetResponse();
                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                {
                    string responseContent = reader.ReadToEnd();
                    obj.Write("API RESPONSE:" + responseContent.ToString(), Session["LogFileName"].ToString());
                    //Response.Write("Response: " + responseContent);
                }
            }
            catch (WebException ex)
            {
                using (StreamReader reader = new StreamReader(ex.Response.GetResponseStream()))
                {
                    string errorResponse = reader.ReadToEnd();
                    obj.Write("API CATCH:" + ex.Message.ToString(), Session["LogFileName"].ToString());
                    //Response.Write("Error: " + errorResponse);
                }
            }
        }
    }
}

