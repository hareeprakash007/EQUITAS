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
using System.Web.UI.WebControls;
using Recon_Configuration;

namespace StarRECON
{
    public partial class NostroTxnEnquiry : System.Web.UI.Page
    {
        Config_NostroTxnEnquiry NostroTxnEqy = new Config_NostroTxnEnquiry();
        string PageName = "Nostro Txn Enquiry";
        private DataTable dataTable;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

                NostroTxnEqy.BindEntityNetwork(ddlentityname, Session["FinId"].ToString(), PageName);
                NostroTxnEqy.BindACCNO(ddlaccno, Session["FinId"].ToString(), PageName);
            }
        }
        protected void btnfilter_Click(object sender, EventArgs e)
        {
            string Msg = string.Empty;
            NostroTxnEqy.BindNOSTROTXNENQIRY(grvMatchedtxn, Session["FinId"].ToString(), txtFromDate.Text, txtToDate.Text, ddlentityname.SelectedValue, ddlaccno.SelectedValue);
        }
        protected void Btnexport_Click(object sender, EventArgs e)
        {
            
            char quates = '\'';
            Response.ClearContent();
            Response.Buffer = true;
            DataTable dt = new DataTable();
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "\"" + "Nostro Txn Enquiry" + "_" + txtFromDate.Text + " to " + txtToDate.Text + ".xls" + "\""));
            Response.ContentType = "application/ms-excel";
            dt = NostroTxnEqy.BindExportNOSTROTXNENQIRY( Session["FinId"].ToString(), txtFromDate.Text, txtToDate.Text, ddlentityname.SelectedValue, ddlaccno.SelectedValue);
            string str = string.Empty;
            foreach (DataColumn dtcol in dt.Columns)
            {
                Response.Write(str + dtcol.ColumnName);
                str = "\t";
            }
            Response.Write("\n");
            foreach (DataRow dr in dt.Rows)
            {
                str = "";
                for (int j = 0; j < dt.Columns.Count; j++)
                {
                    Response.Write(str + quates.ToString().Trim() + Convert.ToString(dr[j]));
                    str = "\t";
                }
                Response.Write("\n");
            }
            Response.End();
        }

        public string SortDireaction
        {
            get
            {
                if (ViewState["SortDireaction"] == null)
                    return string.Empty;
                else
                    return ViewState["SortDireaction"].ToString();
            }
            set
            {
                ViewState["SortDireaction"] = value;
            }
        }
        private string _sortDirection;
        protected void grvMatchedtxn_Sorting(object sender, GridViewSortEventArgs e)
        {
            SetSortDirection(SortDireaction);
            dataTable = NostroTxnEqy.BindExportNOSTROTXNENQIRY(Session["FinId"].ToString(), txtFromDate.Text, txtToDate.Text, ddlentityname.SelectedValue, ddlaccno.SelectedValue);
            if (dataTable != null)
            {
                //Sort the data.
                dataTable.DefaultView.Sort = e.SortExpression + " " + _sortDirection;
                grvMatchedtxn.DataSource = dataTable;
                grvMatchedtxn.DataBind();
                SortDireaction = _sortDirection;
                int columnIndex = 0;
                foreach (DataControlFieldHeaderCell headerCell in grvMatchedtxn.HeaderRow.Cells)
                {
                    if (headerCell.ContainingField.SortExpression == e.SortExpression)
                    {
                        columnIndex = grvMatchedtxn.HeaderRow.Cells.GetCellIndex(headerCell);
                    }
                }               
            }
        }
        protected void SetSortDirection(string sortDirection)
        {
            if (sortDirection == "ASC")
            {
                _sortDirection = "DESC";
                // sortImage.ImageUrl = "view_sort_ascending.png";

            }
            else
            {
                _sortDirection = "ASC";
                // sortImage.ImageUrl = "view_sort_descending.png";
            }
        }

        public DataTable  gridtodata()
        {
            DataTable dt = new DataTable();
            for (int i = 0; i < grvMatchedtxn.Columns.Count; i++)
            {
                dt.Columns.Add("column" + i.ToString());
            }
            foreach (GridViewRow row in grvMatchedtxn.Rows)
            {
                DataRow dr = dt.NewRow();
                for (int j = 0; j < grvMatchedtxn.Columns.Count; j++)
                {
                    dr["column" + j.ToString()] = row.Cells[j].Text;
                }

                dt.Rows.Add(dr);
            }
            return dt;
        }
    }
}