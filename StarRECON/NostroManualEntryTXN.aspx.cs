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

namespace StarRECON
{
    public partial class NostroManualEntryTXN : System.Web.UI.Page
    {
        Config_Manualentry manualentry = new Config_Manualentry();
        string PageName = "Manual Entry";
        decimal Diff;
        Decimal totamount;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                SetInitialRow();
                txtHtxnref.Text = "0";
                manualentry.BindEntityNetwork(ddlentityname, Session["FinId"].ToString(), PageName);
                manualentry.BindAccno(ddlaccnum, Session["FinId"].ToString(), PageName);
                GridProduct.Visible = false;
            }
        }
        private void SetInitialRow()
        {
            DataTable dt = new DataTable();
            DataRow dr = null;
            dt.Columns.Add(new DataColumn("RowNumber", typeof(string)));
            dt.Columns.Add(new DataColumn("Column1", typeof(string)));
            dt.Columns.Add(new DataColumn("Column2", typeof(string)));
            dt.Columns.Add(new DataColumn("Column3", typeof(string)));
            dt.Columns.Add(new DataColumn("Column4", typeof(string)));
            dt.Columns.Add(new DataColumn("Column5", typeof(string)));
            dt.Columns.Add(new DataColumn("Column6", typeof(string)));
            dt.Columns.Add(new DataColumn("Column7", typeof(string)));
            dt.Columns.Add(new DataColumn("Column8", typeof(string)));

            dr = dt.NewRow();
            dr["RowNumber"] = 1;
            dr["Column1"] = string.Empty;
            dr["Column2"] = string.Empty;
            dr["Column3"] = string.Empty;
            dr["Column4"] = string.Empty;
            dr["Column5"] = string.Empty;
            dr["Column6"] = string.Empty;
            dr["Column7"] = string.Empty;
            dr["Column8"] = string.Empty;
            dt.Rows.Add(dr);
            ViewState["CurrentTable"] = dt;
            GridProduct.DataSource = dt;
            GridProduct.DataBind();
        }
        private void AddNewRowToGrid()
        {
            int rowIndex = 0;
            if (ViewState["CurrentTable"] != null)
            {
                DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable"];
                DataRow drCurrentRow = null;
                if (dtCurrentTable.Rows.Count > 0)
                {
                    for (int i = 1; i <= dtCurrentTable.Rows.Count; i++)
                    {
                        //extract the TextBox values
                        drCurrentRow = dtCurrentTable.NewRow();
                        drCurrentRow["RowNumber"] = i + 1;
                        TextBox box1 = (TextBox)GridProduct.Rows[rowIndex].Cells[1].FindControl("txtvaluedate");
                        TextBox box2 = (TextBox)GridProduct.Rows[rowIndex].Cells[2].FindControl("txtentrydate");
                        TextBox box3 = (TextBox)GridProduct.Rows[rowIndex].Cells[3].FindControl("txtdrcrflag");
                        TextBox box4 = (TextBox)GridProduct.Rows[rowIndex].Cells[4].FindControl("txtamount");
                        TextBox box5 = (TextBox)GridProduct.Rows[rowIndex].Cells[5].FindControl("txttranstype");
                        TextBox box6 = (TextBox)GridProduct.Rows[rowIndex].Cells[7].FindControl("txtownref");
                        TextBox box7 = (TextBox)GridProduct.Rows[rowIndex].Cells[6].FindControl("txttxnref");
                        TextBox box8 = (TextBox)GridProduct.Rows[rowIndex].Cells[8].FindControl("txtsupplyinfo");
                        dtCurrentTable.Rows[i - 1]["Column1"] = box1.Text;
                        dtCurrentTable.Rows[i - 1]["Column2"] = box2.Text;
                        dtCurrentTable.Rows[i - 1]["Column3"] = box3.Text;
                        dtCurrentTable.Rows[i - 1]["Column4"] = box4.Text;
                        dtCurrentTable.Rows[i - 1]["Column5"] = box5.Text;
                        dtCurrentTable.Rows[i - 1]["Column6"] = box6.Text;
                        dtCurrentTable.Rows[i - 1]["Column7"] = box7.Text;
                        dtCurrentTable.Rows[i - 1]["Column8"] = box8.Text;
                        
                        //check1.Text = "";
                        rowIndex++;
                    }
                    dtCurrentTable.Rows.Add(drCurrentRow);
                    ViewState["CurrentTable"] = dtCurrentTable;

                    GridProduct.DataSource = dtCurrentTable;
                    GridProduct.DataBind();
                }
            }
            else
            {
                Response.Write("ViewState is null");
            }
            //Set Previous Data on Postbacks
            SetPreviousData();
        }
        private void SetPreviousData()
        {
            int rowIndex = 0;
            if (ViewState["CurrentTable"] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable"];
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        TextBox box1 = (TextBox)GridProduct.Rows[rowIndex].Cells[1].FindControl("txtvaluedate");
                        TextBox box2 = (TextBox)GridProduct.Rows[rowIndex].Cells[2].FindControl("txtentrydate");
                        TextBox box3 = (TextBox)GridProduct.Rows[rowIndex].Cells[3].FindControl("txtdrcrflag");
                        TextBox box4 = (TextBox)GridProduct.Rows[rowIndex].Cells[4].FindControl("txtamount");
                        TextBox box5 = (TextBox)GridProduct.Rows[rowIndex].Cells[5].FindControl("txttranstype");
                        TextBox box6 = (TextBox)GridProduct.Rows[rowIndex].Cells[7].FindControl("txtownref");
                        TextBox box7 = (TextBox)GridProduct.Rows[rowIndex].Cells[6].FindControl("txttxnref");
                        TextBox box8 = (TextBox)GridProduct.Rows[rowIndex].Cells[8].FindControl("txtsupplyinfo");
                        box1.Text = dt.Rows[i]["Column1"].ToString();
                        box2.Text = dt.Rows[i]["Column2"].ToString();
                        box3.Text = dt.Rows[i]["Column3"].ToString();
                        box4.Text = dt.Rows[i]["Column4"].ToString();
                        box5.Text = dt.Rows[i]["Column5"].ToString();
                        box6.Text = dt.Rows[i]["Column6"].ToString();
                        box7.Text = dt.Rows[i]["Column7"].ToString();
                        box8.Text = dt.Rows[i]["Column8"].ToString();
                        rowIndex++;
                    }
                }
            }
        }

        protected void ButtonAdd_Click(object sender, EventArgs e)
        {
                AddNewRowToGrid();
                SumTotal();
        }

        protected void GridProduct_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int index = Convert.ToInt32(e.RowIndex);
            DataTable dt = (DataTable)ViewState["CurrentTable"];
            dt.Rows[index].Delete();
            ViewState["CurrentTable"] = dt;
            Deleteaddnewrow();
            SumTotal();
        }

        public void Deleteaddnewrow()
        {
            int rowIndex = 0;

            if (ViewState["CurrentTable"] != null)
            {
                DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable"];
                //DataRow drCurrentRow = null;
                if (dtCurrentTable.Rows.Count > 0)
                {
                    for (int i = 1; i <= dtCurrentTable.Rows.Count; i++)
                    {
                        //extract the TextBox values
                        TextBox box1 = (TextBox)GridProduct.Rows[rowIndex].Cells[1].FindControl("txtvaluedate");
                        TextBox box2 = (TextBox)GridProduct.Rows[rowIndex].Cells[2].FindControl("txtentrydate");
                        TextBox box3 = (TextBox)GridProduct.Rows[rowIndex].Cells[3].FindControl("txtdrcrflag");
                        TextBox box4 = (TextBox)GridProduct.Rows[rowIndex].Cells[4].FindControl("txtamount");
                        TextBox box5 = (TextBox)GridProduct.Rows[rowIndex].Cells[5].FindControl("txttranstype");
                        TextBox box6 = (TextBox)GridProduct.Rows[rowIndex].Cells[7].FindControl("txtownref");
                        TextBox box7 = (TextBox)GridProduct.Rows[rowIndex].Cells[6].FindControl("txttxnref");
                        TextBox box8 = (TextBox)GridProduct.Rows[rowIndex].Cells[8].FindControl("txtsupplyinfo");
                        //drCurrentRow = dtCurrentTable.NewRow();
                        //drCurrentRow["RowNumber"] = i + 1;

                        dtCurrentTable.Rows[i - 1]["Column1"] = box1.Text;
                        dtCurrentTable.Rows[i - 1]["Column2"] = box2.Text;
                        dtCurrentTable.Rows[i - 1]["Column3"] = box3.Text;
                        dtCurrentTable.Rows[i - 1]["Column4"] = box4.Text;
                        dtCurrentTable.Rows[i - 1]["Column5"] = box5.Text;
                        dtCurrentTable.Rows[i - 1]["Column6"] = box6.Text;
                        dtCurrentTable.Rows[i - 1]["Column7"] = box7.Text;
                        dtCurrentTable.Rows[i - 1]["Column8"] = box8.Text;
                        //previousproductname = box1.Text;
                        //check();
                        rowIndex++;
                    }
                    //dtCurrentTable.Rows.Add(drCurrentRow);
                    // ViewState["CurrentTable"] = dtCurrentTable;

                    GridProduct.DataSource = dtCurrentTable;
                    GridProduct.DataBind();
                }
                else
                {
                    SetInitialRow();
                }
            }

            //Set Previous Data on Postbacks
            SetPreviousData();

        }

        protected void ddlentityname_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridProduct.Visible = true;
        }

        protected void ddlaccnum_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            string Msg = string.Empty;
            dt = manualentry.BindNostrocurrencycode(ddlaccnum.SelectedValue);
            if (dt.Rows.Count > 0)
            {
                txthcurrency.Text = dt.Rows[0]["CURRENCY_CODE"].ToString();
            }
            else
            {
                Msg = "No currency value.";
                if (Msg != string.Empty)
                {
                    ShowMsg(Msg);
                }
            }
        }
        protected void txthcloseamount_OnTextChanged(object sender, EventArgs e)
        {

            calculatecloseandopen();
           // SumTotal();
        }
        protected void SumTotal()
        {

            if (txthopenflag.Text == "C" && txthcloseflag.Text == "C")
            {
                Diff = Convert.ToDecimal("-" + txthcloseamount.Text) - Convert.ToDecimal("-" + txthopenamount.Text);
            }
            else if (txthopenflag.Text == "D" && txthcloseflag.Text == "D")
            {
                Diff = Convert.ToDecimal(txthcloseamount.Text) - Convert.ToDecimal(txthopenamount.Text);
            }
            else if (txthopenflag.Text == "D" && txthcloseflag.Text == "C")
            {
                Diff = Convert.ToDecimal("-" + txthcloseamount.Text) - Convert.ToDecimal(txthopenamount.Text);
            }
            else if (txthopenflag.Text == "C" && txthcloseflag.Text == "D")
            {
                Diff = Convert.ToDecimal(txthcloseamount.Text) - Convert.ToDecimal("-" + txthopenamount.Text);
            }
            totamount = Diff;
            foreach (GridViewRow gvr in GridProduct.Rows)
            {
                TextBox lblAmount = (TextBox)gvr.Cells[4].FindControl("txtamount");
                TextBox lbldrcrflag = (TextBox)gvr.Cells[4].FindControl("txtdrcrflag");
                if (lbldrcrflag.Text == "D")
                {
                    if (lblAmount.Text != "")
                    {
                        totamount = totamount + Convert.ToDecimal("-"+lblAmount.Text);
                    }
                }
                if (lbldrcrflag.Text == "C")
                {
                    if (lblAmount.Text != "")
                    {
                        totamount = totamount + Convert.ToDecimal(lblAmount.Text);
                    }
                }

            }
            LblDiffamt.Text = totamount.ToString();
        }
        protected void btnSaveTC_Click(object sender, EventArgs e)
        {
            calculatecloseandopen();
            SumTotal();
            string Msg = string.Empty;
            if (LblDiffamt.Text == "0.00" || LblDiffamt.Text == "0")
            {
                insertdetails();
            }
            else
            {
                Msg = "Still Amount Difference";
                if (Msg != string.Empty)
                {
                    ShowMsg(Msg);
                }
            }
        }
        public void insertdetails()
        {
          
            string Msg = string.Empty;
            int closebal = 0;
            foreach (GridViewRow GVR in GridProduct.Rows)
            {                
                DateTime Valuee,Entryy,openbaldate,closebaldate;
                string opendate, closedate;
                TextBox Valuedate = GVR.FindControl("txtvaluedate") as TextBox;
                Valuee=Convert.ToDateTime(Valuedate.Text);
                Valuedate.Text = Valuee.ToString("dd-MMM-yy");
                TextBox entrydate = GVR.FindControl("txtentrydate") as TextBox;
                if (entrydate.Text != "")
                {
                    Entryy = Convert.ToDateTime(entrydate.Text);
                    entrydate.Text = Entryy.ToString("yyyyMMdd");
                }               
                TextBox drcrflag = GVR.FindControl("txtdrcrflag") as TextBox;
                TextBox txnamount = GVR.FindControl("txtamount") as TextBox;
                TextBox txntype = GVR.FindControl("txttranstype") as TextBox;
                TextBox txnref = GVR.FindControl("txttxnref") as TextBox;
                TextBox ownref = GVR.FindControl("txtownref") as TextBox;
                TextBox suupplyinfo = GVR.FindControl("txtsupplyinfo") as TextBox;
                string State_seqno=Txtstateno.Text+"/"+Txtseqnum.Text;
                openbaldate = Convert.ToDateTime(txthopendate.Text);
                opendate = openbaldate.ToString("yyMMdd");
                closebaldate = Convert.ToDateTime(txthclosedate.Text);
                closedate = closebaldate.ToString("yyMMdd");

                if (txnref.Text == "")
                {
                    txnref.Text = ".";
                }
                if (ownref.Text == "")
                {
                    ownref.Text = ".";
                }
                if (closebal == 0)
                {
                    manualentry.ManualEntry(ddlentityname.SelectedValue, Valuedate.Text, entrydate.Text, drcrflag.Text, txnamount.Text, txntype.Text, txnref.Text, ownref.Text, suupplyinfo.Text, txtHtxnref.Text, ddlaccnum.SelectedValue, txthcurrency.Text, txthopenflag.Text, opendate, txthopenamount.Text, txthcloseflag.Text, closedate, txthcloseamount.Text, State_seqno, out Msg);
                    closebal = 1;
                }
                else
                {
                    manualentry.ManualEntry(ddlentityname.SelectedValue, Valuedate.Text, entrydate.Text, drcrflag.Text, txnamount.Text, txntype.Text, txnref.Text, ownref.Text, suupplyinfo.Text, txtHtxnref.Text, ddlaccnum.SelectedValue, txthcurrency.Text, txthopenflag.Text, opendate, txthopenamount.Text, "", "", "", State_seqno, out Msg);
                }
            }
            clear();
            if (Msg != string.Empty)
            {
                ShowMsg(Msg);
            }
            
    
        }
        private void ShowMsg(string Msg)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
        }
        public void clear()
        {
            foreach (GridViewRow GVR in GridProduct.Rows)
            {

                TextBox Valuedate = GVR.FindControl("txtvaluedate") as TextBox;
                TextBox entrydate = GVR.FindControl("txtentrydate") as TextBox;
                TextBox drcrflag = GVR.FindControl("txtdrcrflag") as TextBox;
                TextBox txnamount = GVR.FindControl("txtamount") as TextBox;
                TextBox txntype = GVR.FindControl("txttranstype") as TextBox;
                TextBox txnref = GVR.FindControl("txttxnref") as TextBox;
                TextBox ownref = GVR.FindControl("txtownref") as TextBox;
                TextBox suupplyinfo = GVR.FindControl("txtsupplyinfo") as TextBox;
                Valuedate.Text = "";
                entrydate.Text = "";
                drcrflag.Text = "";
                txnamount.Text = "";
                txntype.Text = "";
                txnref.Text = "";
                ownref.Text = "";
                suupplyinfo.Text = "";
            }
            txtHtxnref.Text="";
            ddlaccnum.SelectedValue = "0";
            txthcurrency.Text="";
            txthopenflag.Text="";
            txthopendate.Text=""; 
            txthopenamount.Text=""; 
            txthcloseflag.Text=""; 
            txthclosedate.Text="";
            txthcloseamount.Text = "";
        }

        protected void txtamount_OnTextChanged(object sender, EventArgs e)
        {
           SumTotal();
        }

        public void calculatecloseandopen()
        {
            if (txthopenflag.Text == "C" && txthcloseflag.Text == "C")
            {
                Diff = Convert.ToDecimal("-" + txthcloseamount.Text) - Convert.ToDecimal("-" + txthopenamount.Text);
            }
            else if (txthopenflag.Text == "D" && txthcloseflag.Text == "D")
            {
                Diff = Convert.ToDecimal(txthcloseamount.Text) - Convert.ToDecimal(txthopenamount.Text);
            }
            else if (txthopenflag.Text == "D" && txthcloseflag.Text == "C")
            {
                Diff = Convert.ToDecimal("-" + txthcloseamount.Text) - Convert.ToDecimal(txthopenamount.Text);
            }
            else if (txthopenflag.Text == "C" && txthcloseflag.Text == "D")
            {
                Diff = Convert.ToDecimal(txthcloseamount.Text) - Convert.ToDecimal("-" + txthopenamount.Text);
            }
            LblDiffamt.Text = Diff.ToString();
        }

        
    }
}