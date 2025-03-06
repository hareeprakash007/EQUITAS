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

namespace StarRECON
{
    public partial class LiabilityTransactionSearch : System.Web.UI.Page
    {
        private string ScreenName = "Liability Transaction Search";
        Liability_Txn_Search objLiaSearch = new Liability_Txn_Search();
        string Msg = string.Empty;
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
                    if (Session["Mode"].ToString() == "M")
                    {
                        //objLiaSearch.BindReconType(ddlReconType, "Liability Transaction Search", false);
                        visibleFn();

                    }
                    if (Session["Mode"].ToString() == "C")
                    {
                        //objLiaSearch.BindReconType(ddlReconType, "Liability Transaction Search", false);
                        visibleFn();

                    }
                    if (Session["Mode"].ToString() == "D")
                    {
                        //objLiaSearch.BindReconType(ddlReconType, "Liability Transaction Search", false);
                        visibleFn();

                    }
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objLiaSearch.Write("BRSEARCH:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }

        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ClearAll();
        }
        protected void btnDownload_Click(object sender, EventArgs e)
        {
            objLiaSearch.Write("btnExport_Click event is clicked");
            if (ddlDownloadRpt.SelectedIndex == 0)
            {

            }
            else
            {
                objLiaSearch.gridLiabilityPopulate(GridBRSearch, Session["ddlReconType"].ToString(), Session["txtStartSettlementDate"].ToString(), Session["txtRefNum"].ToString(), Session["txtAmt"].ToString(), Session["ddlIsacq"].ToString(), Session["txtTxnseqNo"].ToString());
                //objLiaSearch.gridLiabilityPopulate(GridBRSearch, ddlReconType.SelectedItem.Text, txtStartSettlementDate.Text, txtRefNum.Text, txtAmt.Text, ddlIsacq.SelectedValue);
                ExportExcel();
            }
        }
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            if (ddlReconType.SelectedValue != "0")
            {
                ddlReconType.SelectedItem.Text = ddlReconType.SelectedItem.Text;
            }
            else
            {

                ddlReconType.SelectedItem.Text = "";
            }

            objLiaSearch.gridLiabilityPopulate(GridBRSearch, ddlReconType.SelectedItem.Text, txtStartSettlementDate.Text, txtRefNum.Text, txtAmt.Text, ddlIsacq.SelectedValue, txtTxnseqNo.Text);
            ddlEnable();
            ClearAll();
        }
        private void ClearAll()
        {
            ddlReconType.SelectedValue = "0";
            txtStartSettlementDate.Text = "";
            txtRefNum.Text = "";
            txtAmt.Text = "";
            ddlIsacq.SelectedValue = "";
            txtTxnseqNo.Text = "";
        }

        private void ddlEnable()
        {
            ddlDownloadRpt.Visible = true;
            btnDownload.Visible = true;
            ddlDownloadRpt.Items.Clear();
            ddlDownloadRpt.Items.Add(new ListItem("Download As", ""));
            ddlDownloadRpt.Items.Add(new ListItem("EXCEL", "EXCEL"));
            ddlDownloadRpt.Items.Add(new ListItem("CSV", "CSV"));
            ddlDownloadRpt.Items.Add(new ListItem("XLS", "XLS"));
            ddlDownloadRpt.SelectedIndex = 0;
        }
        private void visibleFn()
        {
            btnSearch.Visible = true;
            btnCancel.Visible = true;
            ddlDownloadRpt.Visible = false;
            btnDownload.Visible = false;

        }
        private void ExportExcel()
        {
            DataSet DS = objLiaSearch.fillDs();
            HttpResponse response = HttpContext.Current.Response;
            DataTable dt = DS.Tables[0];
            dt.Columns[0].ColumnName = "TXN_UNIQUE_ID";
            dt.Columns[1].ColumnName = "TXN_SEQ_NO";
            dt.Columns[2].ColumnName = "REFNUM";
            dt.Columns[3].ColumnName = "TRANSACTION_ID";
            dt.Columns[4].ColumnName = "AMOUNT_SOURCE";
            dt.Columns[5].ColumnName = "TXN_DATE";
            dt.Columns[6].ColumnName = "ACQ_ISS_FLAG";
            dt.Columns[7].ColumnName = "DEBITORACCOUNTNO";
            dt.Columns[8].ColumnName = "CREDITORACCOUNT";
            dt.Columns[9].ColumnName = "TYPE";
            dt.Columns[10].ColumnName = "STATUS";

            //string fileName = "SearchReport";
            //string fileName = Session["ddlReconType"].ToString() + "" + Session["txtStartSettlementDate"].ToString() + "" + Session["txtRefNum"].ToString() + "" + Session["txtAmt"].ToString() + "" + Session["ddlIsacq"].ToString();
            // Create a dynamic file name           
            List<string> fileNameParts = new List<string>();

            if (Session["ddlReconType"] != null && !string.IsNullOrEmpty(Session["ddlReconType"].ToString()))
                fileNameParts.Add(Session["ddlReconType"].ToString());

            if (Session["txtStartSettlementDate"] != null && !string.IsNullOrEmpty(Session["txtStartSettlementDate"].ToString()))
                fileNameParts.Add(Session["txtStartSettlementDate"].ToString());

            if (Session["txtRefNum"] != null && !string.IsNullOrEmpty(Session["txtRefNum"].ToString()))
                fileNameParts.Add(Session["txtRefNum"].ToString());

            if (Session["txtAmt"] != null && !string.IsNullOrEmpty(Session["txtAmt"].ToString()))
                fileNameParts.Add(Session["txtAmt"].ToString());

            if (Session["ddlIsacq"] != null && !string.IsNullOrEmpty(Session["ddlIsacq"].ToString()))
                fileNameParts.Add(Session["ddlIsacq"].ToString());

            if (Session["txtTxnseqNo"] != null && !string.IsNullOrEmpty(Session["txtTxnseqNo"].ToString()))
                fileNameParts.Add(Session["txtTxnseqNo"].ToString());

            string fileName = string.Join("_", fileNameParts);
            string fileExtension = ddlDownloadRpt.SelectedItem.Text.ToLower();
            string contentType = "";
            StringBuilder sb = new StringBuilder();

            switch (fileExtension)
            {
                case "excel":
                case "xls":
                    contentType = "application/vnd.ms-excel";
                    fileName += ".xls";
                    break;
                case "csv":
                    contentType = "text/csv";
                    fileName += ".csv";
                    break;
                default:
                    throw new Exception("Invalid file type selected.");
            }

            response.ClearContent();
            response.Buffer = true;
            response.AddHeader("content-disposition", string.Format("attachment; filename={0}", fileName)); // Fixed line
            response.ContentType = contentType;

            if (fileExtension == "csv")
            {
                // Write CSV headers
                //sb.Append(string.Join(",", dt.Columns.Cast<DataColumn>().Select(column => column.ColumnName)));
                //sb.AppendLine();
                sb.Append(string.Join(",", dt.Columns.Cast<DataColumn>().Select(column => column.ColumnName)));
                sb.AppendLine();

                // Write CSV rows
                foreach (DataRow row in dt.Rows)
                {
                    //sb.Append(string.Join(",", row.ItemArray.Select(field => field.ToString().Replace(",", ";"))));
                    sb.Append(String.Join(",", row.ItemArray.Select(field => "\"" + field.ToString().Replace("\"", "\"\"") + "\"")));
                    sb.AppendLine();
                }

                response.Write(sb.ToString());
            }
            else
            {
                // Write Excel headers
                response.Write(string.Join("\t", dt.Columns.Cast<DataColumn>().Select(column => column.ColumnName)));
                response.Write("\n");

                // Write Excel rows
                foreach (DataRow row in dt.Rows)
                {
                    var formattedRow = row.ItemArray.Select((field, index) => index == 1 ? "=" + "\"" + field.ToString() + "\"" : field.ToString());
                    response.Write(String.Join("\t", formattedRow));
                    response.Write("\n");
                }
            }

            response.Flush();
            response.End();
        }

        ////oldd
        //private void ExportExcel()
        //{

        //    DataSet DS = objLiaSearch.fillDs();

        //    HttpResponse response = HttpContext.Current.Response;

        //    if (ddlDownloadRpt.SelectedItem.Text == "EXCEL")
        //    {

        //        char quates = '\'';
        //        Response.ClearContent();
        //        Response.Buffer = true;
        //        Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "\"" + "SearchReport" + ".xls" + "\""));
        //        Response.ContentType = "application/ms-excel";
        //        DataTable dt = DS.Tables[0];
        //        string str = string.Empty;
        //        //dt.Columns.Remove("FIN_ID");
        //        dt.Columns[0].ColumnName = "TXN_UNIQUE_ID";
        //        dt.Columns[1].ColumnName = "TXN_SEQ_NO";
        //        dt.Columns[2].ColumnName = "REFNUM";
        //        dt.Columns[3].ColumnName = "AMOUNT_SOURCE";
        //        dt.Columns[4].ColumnName = "TXN_DATE";
        //        dt.Columns[5].ColumnName = "ACQ_ISS_FLAG";
        //        dt.Columns[6].ColumnName = "DEBITORACCOUNTNO";
        //        dt.Columns[7].ColumnName = "CREDITORACCOUNT";
        //        dt.Columns[8].ColumnName = "OWNERADDRESS";
        //        dt.Columns[9].ColumnName = "STATUS";


        //        foreach (DataColumn dtcol in dt.Columns)
        //        {


        //            Response.Write(str + dtcol.ColumnName);

        //            str = "\t";
        //        }
        //        Response.Write("\n");
        //        foreach (DataRow dr in dt.Rows)
        //        {

        //            str = "";
        //            for (int j = 0; j < dt.Columns.Count; j++)
        //            {

        //                Response.Write(str + quates.ToString().Trim() + Convert.ToString(dr[j]));
        //                str = "\t";
        //            }
        //            Response.Write("\n");
        //        }



        //    }
        //    else if (ddlDownloadRpt.SelectedItem.Text == "XLS")
        //    {

        //        char quates = '\'';
        //        Response.ClearContent();
        //        Response.Buffer = true;
        //        Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "\"" + "SearchReport" + ".xls" + "\""));
        //        Response.ContentType = "application/ms-excel";
        //        DataTable dt = DS.Tables[0];
        //        string str = string.Empty;
        //        //dt.Columns.Remove("FIN_ID");
        //        dt.Columns[0].ColumnName = "TXN_UNIQUE_ID";
        //        dt.Columns[1].ColumnName = "TXN_SEQ_NO";
        //        dt.Columns[2].ColumnName = "REFNUM";
        //        dt.Columns[3].ColumnName = "AMOUNT_SOURCE";
        //        dt.Columns[4].ColumnName = "TXN_DATE";
        //        dt.Columns[5].ColumnName = "ACQ_ISS_FLAG";
        //        dt.Columns[6].ColumnName = "DEBITORACCOUNTNO";
        //        dt.Columns[7].ColumnName = "CREDITORACCOUNT";
        //        dt.Columns[8].ColumnName = "OWNERADDRESS";
        //        dt.Columns[9].ColumnName = "STATUS";
        //        foreach (DataColumn dtcol in dt.Columns)
        //        {
        //            Response.Write(str + dtcol.ColumnName);
        //            str = "\t";
        //        }
        //        Response.Write("\n");
        //        foreach (DataRow dr in dt.Rows)
        //        {

        //            str = "";
        //            for (int j = 0; j < dt.Columns.Count; j++)
        //            {

        //                Response.Write(str + quates.ToString().Trim() + Convert.ToString(dr[j]));
        //                str = "\t";
        //            }
        //            Response.Write("\n");
        //        }

        //    }
        //    else if (ddlDownloadRpt.SelectedItem.Text == "CSV")
        //    {
        //        HttpContext.Current.Response.Clear();

        //        HttpContext.Current.Response.Buffer = true;
        //        HttpContext.Current.Response.AddHeader("content-disposition", "attachment;filename=\"" + "SearchReport" + ".csv" + "\"");
        //        HttpContext.Current.Response.Charset = string.Empty;
        //        HttpContext.Current.Response.ContentType = "application/text";

        //        StringBuilder sb = new StringBuilder();

        //        DataTable dt = DS.Tables[0];
        //        //dt.Columns.Remove("FIN_ID");
        //        dt.Columns[0].ColumnName = "TXN_UNIQUE_ID";
        //        dt.Columns[1].ColumnName = "TXN_SEQ_NO";
        //        dt.Columns[2].ColumnName = "REFNUM";
        //        dt.Columns[3].ColumnName = "AMOUNT_SOURCE";
        //        dt.Columns[4].ColumnName = "TXN_DATE";
        //        dt.Columns[5].ColumnName = "ACQ_ISS_FLAG";
        //        dt.Columns[6].ColumnName = "DEBITORACCOUNTNO";
        //        dt.Columns[7].ColumnName = "CREDITORACCOUNT";
        //        dt.Columns[8].ColumnName = "OWNERADDRESS";
        //        dt.Columns[9].ColumnName = "STATUS";
        //        for (int k = 0; k < dt.Columns.Count; k++)
        //        {
        //            sb.Append(dt.Columns[k].ColumnName + ',');
        //        }

        //        sb.Append("\r\n");
        //        for (int i = 0; i < dt.Rows.Count; i++)
        //        {
        //            for (int k = 0; k < dt.Columns.Count; k++)
        //            {
        //                sb.Append(dt.Rows[i][k].ToString().Replace(",", ";") + ',');
        //            }

        //            sb.Append("\r\n");

        //        }

        //        HttpContext.Current.Response.Output.Write(sb.ToString());
        //        HttpContext.Current.Response.Flush();
        //        HttpContext.Current.Response.End();
        //    }
        //    response.Flush();
        //    response.Clear();
        //}
    }
}