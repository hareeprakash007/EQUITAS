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
using iTextSharp.text.html.simpleparser;
using ClosedXML.Excel;
using StarRecon;

namespace StarRECON
{
    public partial class LiabilityManulRecon : System.Web.UI.Page
    {
        BL_LIABILITY_Manual_Reconcile objManRec = new BL_LIABILITY_Manual_Reconcile();
        ActivityLog acv = new ActivityLog();
        string PageName = "Liability Manual Reconciliation";
        string NGRTGS_unique_id = string.Empty, GL_unique_id = string.Empty, AlertMsg = string.Empty;
        string NGRTGSENTITY, NGRTGSSEQ_VAR, GLENTITY, GLSEQ_VAR;
        int RecCnt = 0;
        GridViewRow row = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Normal);
        public string totalNGRTGSCount = "0";
        public string totalGLCount = "0";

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
                objManRec.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), PageName, "Manual Reconciliation Page Loaded");
                //objManRec.SetTxnViewerKeyToSession(Session["FinId"].ToString());
                HtmlGenericControl DivContent = (HtmlGenericControl)Master.FindControl("DivMasterContent");
                DivContent.Style.Add("height", "680px");
                objManRec.BindChildBank(ddlBankType, Session["FinId"].ToString(), PageName, false);
                objManRec.BindProductType(ddlProductType, Session["FinId"].ToString(), Session["UserId"].ToString(), PageName, false);
                UserMode.Value = Session["Mode"].ToString();
                GLAcc1.Visible = false;
                ddlManualrecontype.Enabled = false;
                lblNGRTGSAmount.Text = "Total Amount";
                lblGLAmount.Text = "Total Amount";
                lblNGRTGS.Text = " DETAILS :";
                lblGL.Text = " DETAILS :";
            }
            else
            {
                if (!string.IsNullOrEmpty(hdnNGRTGSAmount.Value))
                    lblNGRTGSamt.Text = hdnNGRTGSAmount.Value;
                if (!string.IsNullOrEmpty(hdnGLAmount.Value))
                    lblGLamt.Text = hdnGLAmount.Value;
                if (!string.IsNullOrEmpty(hdnNGRTGSCount.Value))
                    lblcount.Text = hdnNGRTGSCount.Value;
                if (!string.IsNullOrEmpty(hdnGLCount.Value))
                    Label1.Text = hdnGLCount.Value;
                if (!string.IsNullOrEmpty(hdnAmtDiffer.Value))
                    Label3.Text = hdnAmtDiffer.Value;
            }


        }

        protected void PageSize_Changed(object sender, EventArgs e)
        {
            //Filter(1);
        }
        protected void Page_Changed(object sender, EventArgs e)
        {


        }
        protected void gvTxn_OnPageIndexChanging(object sender, GridViewPageEventArgs e)
        {

        }
     
        protected void gvTxnOnDataBound(object sender, EventArgs e)
        {
            if (this.gvTxn.Rows.Count == 0)
            {

                totalNGRTGSCount = "" + 0;
            }

        }
        protected void GridView1OnDataBound(object sender, EventArgs e)
        {
            if (this.GridView1.Rows.Count == 0)
            {
                totalGLCount = "" + 0;
            }
            if (this.GridView1.Rows.Count > 0)
            {
                GridView1.UseAccessibleHeader = true;
                GridView1.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
        }
        protected void GridView1_OnPageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridView1.PageIndex = e.NewPageIndex;

        }
        protected void btnGridClear_Click(object sender, EventArgs e)
        {
            Filter(1);

        }
        protected void btnReset_Click(object sender, EventArgs e)
        {
            Response.Redirect("LiabilityManulRecon.aspx");
            hdnNGRTGSAmount.Value = "0";
            hdnGLAmount.Value = "0";

            lblGLamt.Text = "0";
            hdnGLUnique.Value = "";
            hdngv1idfr.Value = "";
            hdngv1crdr.Value = "";
            hdngvtcrdb.Value = "";
            hdngvtidfr.Value = "";
            hdnNGRTGSUnique.Value = "";
            hdnGLCount.Value = "";
            hdnNGRTGSCount.Value = "";
            hdnNGRTGSAmount.Value = "0.00";
            hdnGLAmount.Value = "0.00";
            hdnAmtDiffer.Value = "0.00";
            lblGLamt.Text = "0";
            lblNGRTGSamt.Text = "0";
            Label3.Text = "0";
            lblcount.Text = "0";
            Label1.Text = "0";
            txtEndTxnDate.Text = "";
            txtStartTxnDate.Text = "";
            ddlManualrecontype.SelectedValue = "--Select--";
            if (objManRec.AccountNumber != "")
                ddlAccountNo.SelectedValue = "";
            GridView1.DataSource = null;
            GridView1.DataBind();
            gvTxn.DataSource = null;
            gvTxn.DataBind();
        }
        private void Filter(int PageIndex, string searchColumn = null, string searchTxt = null)
        {
            try
            {


            }
            catch (Exception ex)
            {
                throw ex;
            }


            hdngv1remark.Value = "";
            hdngvtremark.Value = "";
            hdnGLUnique.Value = "";
            hdngv1idfr.Value = "";
            hdngv1crdr.Value = "";
            hdngvtcrdb.Value = "";
            hdngvtidfr.Value = "";
            hdnNGRTGSUnique.Value = "";
            hdnGLCount.Value = "";
            hdnNGRTGSCount.Value = "";
            hdnNGRTGSAmount.Value = "0.00";
            hdnGLAmount.Value = "0.00";
            hdnAmtDiffer.Value = "0.00";
            hdnNGRTGS_entity.Value = "";
            hdnGL_entity.Value = "";
            lblGLamt.Text = "0";
            lblGLamt.Text = "0";
            lblNGRTGSamt.Text = "0";
            Label3.Text = "0";
            lblcount.Text = "0";
            Label1.Text = "0";
            txtSearch.Text = "";
            lblGLamt.Text = "0";
            GridView1.DataSource = null;
            GridView1.DataBind();
            gvTxn.DataSource = null;
            gvTxn.DataBind();
        }

        private void Filter1(int PageIndex, string searchColumn = null, string searchTxt = null)
        {
            hdngv1remark.Value = "";
            hdngvtremark.Value = "";
            hdnGLUnique.Value = "";
            hdngv1idfr.Value = "";
            hdngv1crdr.Value = "";
            hdngvtcrdb.Value = "";
            hdngvtidfr.Value = "";
            hdnNGRTGSUnique.Value = "";
            hdnGLCount.Value = "";
            hdnNGRTGSCount.Value = "";
            hdnNGRTGSAmount.Value = "0.00";
            hdnGLAmount.Value = "0.00";
            hdnAmtDiffer.Value = "0.00";
            hdnNGRTGS_entity.Value = "";
            hdnGL_entity.Value = "";
            lblGLamt.Text = "0";
            lblGLamt.Text = "0";
            lblNGRTGSamt.Text = "0";
            Label3.Text = "0";
            lblcount.Text = "0";
            Label1.Text = "0";
            txtSearch.Text = "";
            lblGLamt.Text = "0";
        }
        protected void gvTxn_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (this.gvTxn.Rows.Count > 0)
            {
                gvTxn.UseAccessibleHeader = true;
                gvTxn.HeaderRow.TableSection = TableRowSection.TableHeader;

            }
        }
        protected void btnManualRecon_Click(object sender, EventArgs e)
        {
            string Present = string.Empty;
            try
            {

                string AmountDiff = hdnAmtDiffer.Value.Replace(",", "");
                string type = hdngvtidfr.Value.Replace(",", "");
                string type1 = hdngv1idfr.Value.Replace(",", "");
                string chkcredit = hdngvtcrdb.Value.Trim(',');
                string chkcredit1 = hdngv1crdr.Value.Trim(',');
                string cntstmt = objManRec.checkswitchtable(hdnNGRTGSUnique.Value.Trim(','), hdnNGRTGS_entity.Value.Trim(','));
                string cntstmt1 = objManRec.checkatmtable(hdnGLUnique.Value.Trim(','), hdnGL_entity.Value.Trim(','));
                int countstmt = Convert.ToInt32(cntstmt);
                int countledger = Convert.ToInt32(cntstmt1);
                string[] cdcount = new string[100];
                string[] cdcount1 = new string[100];
                cdcount = chkcredit.Split(',');
                cdcount1 = chkcredit1.Split(',');
                string credit = hdngvtcrdb.Value.Replace(",", "");
                string credit1 = hdngv1crdr.Value.Replace(",", "");
                string cc = hdngvtremark.Value;
                string dd = hdngv1remark.Value;

                if (AmountDiff != "0.00")
                {
                    AlertMsg = "The Difference amount Should be Zero.Kindly make it zero";
                }

                //if ((countstmt != cdcount.Length) || (countledger != cdcount1.Length))
                //{
                //    AlertMsg = AlertMsg + "Transaction already selected by another person";
                //}

                if ((AlertMsg == ""))
                {
                    ManipulateBR("MR", hdnNGRTGSUnique.Value.Trim(','), hdnGLUnique.Value.Trim(','), hdnNGRTGS_entity.Value.Trim(','), hdnGL_entity.Value.Trim(','), hdngvtremark.Value.Trim(','), hdngv1remark.Value.Trim(','));
                    AlertMsg = "Manual Recon Complete Successfully.";
                    txtSearch.Text = "";

                    lblEntity.Visible = false;

                    hdnGLUnique.Value = "";
                    hdnNGRTGSUnique.Value = "";
                    hdngv1idfr.Value = "";
                    hdngv1crdr.Value = "";
                    hdngvtcrdb.Value = "";
                    hdngvtidfr.Value = "";
                    hdnGLCount.Value = "";
                    hdnNGRTGSCount.Value = "";
                    hdnNGRTGSAmount.Value = "0.00";
                    hdnGLAmount.Value = "0.00";
                    hdnAmtDiffer.Value = "0.00";
                    lblGLamt.Text = "0";
                    lblNGRTGSamt.Text = "0";
                    Label3.Text = "0";
                    lblcount.Text = "0";
                    Label1.Text = "0";
                    txtSearch.Text = "";
                    txtRemarks.Text = "";

                    if (AlertMsg != "")
                    {
                        ShowMsg(AlertMsg);

                    }
                }
                else
                {
                    if (AlertMsg != "")
                    {
                        ShowMsg(AlertMsg);
                        Filter(1);
                    }
                }

            }

            catch (Exception ex)
            {
                ex.ToString();
            }

        }
        protected void gvTxn_RowCreated(object sender, GridViewRowEventArgs e)
        {


        }
        protected void GridView1_OnRowDataBound(Object sender, GridViewRowEventArgs e)
        {
            if (this.GridView1.Rows.Count > 0)
            {
                GridView1.UseAccessibleHeader = true;
                GridView1.HeaderRow.TableSection = TableRowSection.TableHeader;

            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {

                if (e.Row.Cells[3].Text == "2222")
                {
                    e.Row.BackColor = System.Drawing.Color.Blue;
                }
            }
        }
        protected void ddlAccountNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlProductType.SelectedItem.Text != "--Select--" && ddlManualrecontype.SelectedItem.Text != "Select Prod Type")
            {
                string[] Entityname = ddlManualrecontype.SelectedItem.Text.Split(' ');
                string entity1 = Entityname[0];
                string entity2 = Entityname[2];
                gridview1bind(entity1);
                Filter1(1);

            }
        }
        protected void gvTxnbind1(string entityname)
        {

            string columnName = string.Empty;
            objManRec.AccountNumber = "";
            objManRec.AccountNumber1 = "";
            objManRec.TxnFromDate = txtStartTxnDate.Text.Trim();
            objManRec.TxnToDate = txtEndTxnDate.Text.Trim();
            objManRec.ManualReconType = ddlManualrecontype.SelectedValue;
            objManRec.ProductType = ddlProductType.SelectedItem.Text;
            objManRec.entityName = entityname;

            int PageIndex = 0;
            DataTable dt = objManRec.BindTxnRootGrid(HttpContext.Current.Session["FinId"].ToString(), ddlManualrecontype.SelectedValue, PageIndex, Convert.ToInt32(ddlPageSize.SelectedValue), out RecCnt, Session["Mode"].ToString(), objManRec.entityName);
            gvTxn.DataSource = dt;
            gvTxn.DataBind();
            totalNGRTGSCount = "" + (dt.Rows.Count);
            totalGLCount = "" + (GridView1.Rows.Count);
            //lblcount.Text = "0";
            //hdnNGRTGSAmount.Value = "0";
            //lblNGRTGSamt.Text = "0";
            //hdnNGRTGSUnique.Value = "";

            //hdnNGRTGSCount.Value = "";
            //hdnNGRTGSAmount.Value = "0.00";
            //hdngvtcrdb.Value = "";
            //hdngvtidfr.Value = "";
            //Label3.Text = "0";

        }
        private void gridview1bind(string entityname)
        {
            string columnName = string.Empty;
            objManRec.AccountNumber = "";
            objManRec.TxnFromDate = txtStartTxnDate.Text.Trim();
            objManRec.TxnToDate = txtEndTxnDate.Text.Trim();
            objManRec.ManualReconType = ddlManualrecontype.SelectedValue;
            objManRec.ProductType = ddlProductType.SelectedItem.Text;
            objManRec.entityName = entityname;
            if (ddlAccountNo.SelectedValue != "0" && ddlAccountNo.SelectedValue != "")
            {
                objManRec.AccountNumber = ddlAccountNo.SelectedItem.Text;
            }
            int PageIndex = 0;
            DataTable dt = objManRec.BindTxnRootGrid(HttpContext.Current.Session["FinId"].ToString(), ddlManualrecontype.SelectedValue, PageIndex, Convert.ToInt32(ddlPageSize.SelectedValue), out RecCnt, Session["Mode"].ToString(), objManRec.entityName);

            GridView1.DataSource = dt;
            GridView1.DataBind();


            totalGLCount = "" + (dt.Rows.Count);
            totalNGRTGSCount = "" + (gvTxn.Rows.Count);

            //hdnGLAmount.Value = "0";
            //lblGLamt.Text = "0";
            //hdnGLUnique.Value = "";
            //hdnGLCount.Value = "";
            //hdnGLAmount.Value = "0.00";
            //lblGLamt.Text = "0";
            //hdngv1idfr.Value = "";
            //hdngv1crdr.Value = "";
            //hdnAmtDiffer.Value = "0.00";
            //Label1.Text = "0";

            //Label3.Text = "0";

        }
        protected void ddlManualrecontype_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlAccountNo.Items.Clear();
            gvTxn.DataSource = null;
            gvTxn.DataBind();
            GridView1.DataSource = null;
            GridView1.DataBind();
            if (ddlProductType.SelectedItem.Text != "--Select--" && ddlManualrecontype.SelectedItem.Text != "Select Prod Type")
            {
                string[] Entityname = ddlManualrecontype.SelectedItem.Text.Split(' ');
                lblNGRTGSAmount.Text = Entityname[0] + " Total Amount";
                lblGLAmount.Text = Entityname[2] + " Total Amount";
                lblNGRTGS.Text = Entityname[0] + " DETAILS :";
                lblGL.Text = Entityname[2] + " DETAILS :";
                string entity1 = Entityname[0];
                string entity2 = Entityname[2];
                //if (entity1 != entity2)
                //{
                //    GLAcc1.Visible = false;
                //    gvTxnbind1(entity1);
                //    gridview1bind(entity2);
                //}
                //else
                //{
                //    GLAcc1.Visible = true;
                //    objManRec.BindAccountNumber(ddlAccountNo, ddlProductType.SelectedItem.Text, Session["FinId"].ToString(), PageName, false);

                //}
                if (entity1 != entity2)
                {
                    GLAcc1.Visible = false;
                    gvTxnbind1(entity1);
                    gridview1bind(entity2);
                }
                else if (ddlProductType.SelectedItem.Text == "N_RTGS")
                {

                    GLAcc1.Visible = true;
                    objManRec.BindAccountNumber(ddlAccountNo, ddlProductType.SelectedItem.Text, Session["FinId"].ToString(), PageName, false);

                }
                else
                {
                    Entityname = ddlManualrecontype.SelectedItem.Text.Split(' ');
                    entity1 = Entityname[0];
                    entity2 = Entityname[2];
                    gridview1bind(entity1);
                    Filter1(1);
                    GLAcc1.Visible = false;

                }
            }
            Filter1(1);


        }
        protected void ddlProductType_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlManualrecontype.Enabled = true;
            ddlManualrecontype.Items.Clear();
            if (ddlProductType.SelectedItem.Text != "--Select--")
            {
                objManRec.BindManualReconType(ddlManualrecontype, ddlProductType.SelectedItem.Text, Session["FinId"].ToString(), PageName, false);
                // objManRec.BindManualReconType(ddlDownloadRpt, ddlProductType.SelectedItem.Text, Session["FinId"].ToString(), PageName, false);
            }
            Filter1(1);

        }
        protected void ddlBankType_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
        private void ShowMsg(string Msg)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
        }
        private void ManipulateBR(string Type, string NGRTGSUnique, string ledgerUnique, string NGRTGSEntity, string ledgerEntity, string NGRTGSremark, string ledgerremark)
        {
            try
            {
                string NetworkName = string.Empty;
                string TxnIdentifier = string.Empty;
                string Device = string.Empty;
                switch (Type)
                {
                    #region ManualReconciliation
                    case "MR":
                        {
                            string Msg = string.Empty;
                            NGRTGSENTITY = NGRTGSEntity;
                            NGRTGSSEQ_VAR = NGRTGSUnique;
                            GLENTITY = ledgerEntity;
                            GLSEQ_VAR = ledgerUnique;

                            if (NGRTGSENTITY != "" && NGRTGSSEQ_VAR != "" && GLENTITY != "" && GLSEQ_VAR != "")
                            {

                                NGRTGSSEQ_VAR = NGRTGSSEQ_VAR.TrimEnd(',');
                                GLSEQ_VAR = GLSEQ_VAR.TrimEnd(',');
                                objManRec.BRManipulateTransaction(NGRTGSENTITY, NGRTGSSEQ_VAR, GLENTITY, GLSEQ_VAR, txtRemarks.Text.ToString().Trim(), ddlManualrecontype.SelectedValue, NGRTGSremark, ledgerremark, out Msg);

                            }
                            else if (GLENTITY != "" && GLSEQ_VAR != "")
                            {
                                NGRTGSSEQ_VAR = NGRTGSSEQ_VAR.TrimEnd(',');
                                GLSEQ_VAR = GLSEQ_VAR.TrimEnd(',');
                                objManRec.BRManipulateTransaction("", "", GLENTITY, GLSEQ_VAR, txtRemarks.Text.ToString().Trim(), ddlManualrecontype.SelectedValue, NGRTGSremark, ledgerremark, out Msg);
                            }
                        }
                        break;
                    #endregion
                }
                Filter(1);

            }
            catch (Exception Ex) { ShowMsg(Ex.Message); }
        }
        protected void btnDownload_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            objManRec.TxnFromDate = txtStartTxnDate.Text.Trim();
            objManRec.TxnToDate = txtEndTxnDate.Text.Trim();
            objManRec.ManualReconType = ddlManualrecontype.SelectedValue;
            objManRec.ProductType = ddlProductType.SelectedItem.Text;
            int PageIndex = 0;
            try
            {
                objManRec.Write("btnExport_Click event is clicked");
                if (ddlManualrecontype.SelectedIndex == 0)
                {

                }
                else
                {
                    if (ddlAccountNo.SelectedValue != "0" && ddlAccountNo.SelectedValue != "")
                    {
                        objManRec.AccountNumber = ddlAccountNo.SelectedItem.Text;
                    }


                    if (ddlProductType.SelectedItem.Text != "--Select--" && ddlManualrecontype.SelectedItem.Text != "Select Prod Type")
                    {
                        string[] Entityname = ddlManualrecontype.SelectedItem.Text.Split(' ');
                        //string reportnametemp = ddlManualrecontype.SelectedItem.Text.Replace(" ", "");
                        string ReportName = Entityname[0];
                        string ReportName2 = Entityname[2];
                        if (ReportName != ReportName2)
                        {
                            GLAcc1.Visible = false;
                            string columnName = string.Empty;
                            objManRec.AccountNumber = "";
                            objManRec.AccountNumber1 = "";
                            objManRec.entityName = ReportName;
                            dt = objManRec.BindTxnRootGrid(HttpContext.Current.Session["FinId"].ToString(), ddlManualrecontype.SelectedValue, PageIndex, Convert.ToInt32(ddlPageSize.SelectedValue), out RecCnt, Session["Mode"].ToString(), objManRec.entityName);
                            dt1 = objManRec.BindTxnRootGrid(HttpContext.Current.Session["FinId"].ToString(), ddlManualrecontype.SelectedValue, PageIndex, Convert.ToInt32(ddlPageSize.SelectedValue), out RecCnt, Session["Mode"].ToString(), ReportName2);
                            ExportExcel(ReportName, dt, ReportName2, dt1);

                        }
                        else
                        {

                            dt1 = objManRec.BindTxnRootGrid(HttpContext.Current.Session["FinId"].ToString(), ddlManualrecontype.SelectedValue, PageIndex, Convert.ToInt32(ddlPageSize.SelectedValue), out RecCnt, Session["Mode"].ToString(), ReportName);
                            ExportExcel(ReportName, dt, ReportName2, dt1);
                        }

                    }


                }

            }
            catch (Exception ex)
            {
                objManRec.Write("Exception in BR Manual Pending excel Download: " + ex.Message.ToString());
            }

        }
        private void ExportExcel(string ReportName, DataTable dt, string reportName2, DataTable dt2)
        {
            try
            {
                DataTable dt1 = new DataTable();
                DataTable dt3 = new DataTable();
                dt1 = dt;
                dt3 = dt2;
                HttpResponse response = HttpContext.Current.Response;
                using (XLWorkbook wb = new XLWorkbook())
                {
                    if (dt1.Rows.Count > 0 && dt3.Rows.Count > 0)
                    {

                        wb.Worksheets.Add(dt1, ReportName);
                        wb.Worksheets.Add(dt3, reportName2);
                    }
                    else if (dt3.Rows.Count > 0)
                    {
                        wb.Worksheets.Add(dt3, ReportName);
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
                            objManRec.Write("Exception in Reports page on button Export click event : " + ex1.Message.ToString());
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                objManRec.Write("Exception in BR Manual Pending excel Download : " + ex.Message.ToString());
            }
            finally
            {
                //Response.End();
            }

        }



    }
}