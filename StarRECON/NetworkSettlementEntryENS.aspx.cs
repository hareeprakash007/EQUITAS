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
    public partial class NetworkSettlementEntryENS : System.Web.UI.Page
    {
        Config_Networksettlentry settleentry = new Config_Networksettlentry();
        string PageName = "Nostro Txn Enquiry";
        string gridtotal;
        private DataTable dataTable;
        string ISSUER_1, ACQUIER_1, HOST_1, ISSUER_2, ACQUIER_2, HOST_2, ISSUER_3, ACQUIER_3, HOST_3, ISSUER_4, ACQUIER_4, HOST_4, ISSUER_5, ACQUIER_5, HOST_5, ISSUER_6, ACQUIER_6, HOST_6, ISSUER_7, ACQUIER_7, HOST_7, ISSUER_8, ACQUIER_8, HOST_8, ISSUER_9, ACQUIER_9, HOST_9, ISSUER_10, ACQUIER_10, HOST_10, ISS_FTREFNUM, ACCQ_FTREFNUM, SNO, ISS_FTREFNUMvalue, ACCQ_FTREFNUMvalue, ISS_FTREFNUMcount, ACCQ_FTREFNUMcount;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

            }
        }
        protected void btnfilter_Click(object sender, EventArgs e)
        {
            DataTable count = settleentry.checktxndetails(Session["FinID"].ToString(), txtFromDate.Text, txtToDate.Text, ddlnetworkname.SelectedItem.Text);
            ISS_FTREFNUMcount = count.Compute("count(ISS_FT_REFNUM)", "ISS_FT_REFNUM is not null ").ToString();
            ACCQ_FTREFNUMcount = count.Compute("count(ACQ_FT_REFNUM)", "ACQ_FT_REFNUM is not null ").ToString();
            if (ISS_FTREFNUMcount =="8" &&  ACCQ_FTREFNUMcount=="8")
            {
                lblTerminalVal.Visible = true;
                lblTerminalVal.Text = "Already Settlement entry Posted";
                return;                
            }
            else
            {
                if (count.Rows.Count > 0)
                {
                    settleentry.BindnetworkamountENSupdated(grvMatchedtxn, Session["FinId"].ToString(), txtFromDate.Text, txtToDate.Text, ddlnetworkname.SelectedItem.Text);
                }
                else
                {
                    settleentry.BindnetworkamountENS(grvMatchedtxn, Session["FinId"].ToString(), txtFromDate.Text, txtToDate.Text, ddlnetworkname.SelectedItem.Text);
                }
                grvMatchedtxn.Visible = true;
                //calctotal();
            }
            
            
        }     
        protected void btnsave_Click(object sender, EventArgs e)
        {
            updateftref();
            Calc();
            settleentry.ManipulateSettlementdetailsENS(HttpContext.Current.Session["FinID"].ToString(), txtFromDate.Text, txtToDate.Text, ddlnetworkname.SelectedItem.Text, ISSUER_1, ACQUIER_1, ISSUER_2, ACQUIER_2, ISSUER_3, ACQUIER_3, ISSUER_4, ACQUIER_4, ISSUER_5, ACQUIER_5, ISSUER_6, ACQUIER_6, ISSUER_7, ACQUIER_7, ISSUER_8, ACQUIER_8, ISSUER_9, ACQUIER_9, ISSUER_10, ACQUIER_10);
            lblTerminalVal.Text = "Network Settlement Details saved sucessfully";
            clear();
        }

        public void calctotal()
        {
            Calc();
            txtisssettlement.Text = Convert.ToString(Convert.ToDecimal(ISSUER_1) + Convert.ToDecimal(ISSUER_2) + Convert.ToDecimal(ISSUER_3) + Convert.ToDecimal(ISSUER_4) + Convert.ToDecimal(ISSUER_5) + Convert.ToDecimal(ISSUER_6) + Convert.ToDecimal(ISSUER_7) + Convert.ToDecimal(ISSUER_8) + Convert.ToDecimal(ISSUER_9) + Convert.ToDecimal(ISSUER_10));
            txtacqsettlement.Text = Convert.ToString(Convert.ToDecimal(ACQUIER_1) + Convert.ToDecimal(ACQUIER_2) + Convert.ToDecimal(ACQUIER_3) + Convert.ToDecimal(ACQUIER_4) + Convert.ToDecimal(ACQUIER_5) + Convert.ToDecimal(ACQUIER_6) + Convert.ToDecimal(ACQUIER_7) + Convert.ToDecimal(ACQUIER_8) + Convert.ToDecimal(ACQUIER_9) + Convert.ToDecimal(ACQUIER_10));
            txtSettlements.Text = Convert.ToString(Convert.ToDecimal(txtisssettlement.Text) + Convert.ToDecimal(txtacqsettlement.Text)); 
        }

        protected void btncalc_Click(object sender, EventArgs e)
        {
            Calc();
            txtisssettlement.Text = Convert.ToString(Convert.ToDecimal(ISSUER_1)+  Convert.ToDecimal(ISSUER_2)+ Convert.ToDecimal(ISSUER_3)+ Convert.ToDecimal(ISSUER_4)+ Convert.ToDecimal(ISSUER_5)+ Convert.ToDecimal(ISSUER_6) );
            txtacqsettlement.Text = Convert.ToString(Convert.ToDecimal(ACQUIER_1) + Convert.ToDecimal(ACQUIER_2) + Convert.ToDecimal(ACQUIER_3) + Convert.ToDecimal(ACQUIER_4) + Convert.ToDecimal(ACQUIER_5) + Convert.ToDecimal(ACQUIER_6) );
            txtSettlements.Text = Convert.ToString(Convert.ToDecimal(txtisssettlement.Text) + Convert.ToDecimal(txtacqsettlement.Text));            
        }

        public void clear()
        {
          
            
            ddlnetworkname.SelectedValue = "0";
            grvMatchedtxn.Visible = false;
            txtFromDate.Text = "";
            txtToDate.Text = "";
        }

        public void updateftref()
        {
            foreach (GridViewRow GVR in grvMatchedtxn.Rows)
            {
                Label SNO1 = (Label)GVR.Cells[0].FindControl("SNO");
                SNO=SNO1.Text;
                TextBox ISS_FTREFNUM1 = (TextBox)GVR.Cells[6].FindControl("ISS_FT_REFNUM");
                ISS_FTREFNUM=ISS_FTREFNUM1.Text;
                TextBox ACCQ_FTREFNUM1 = (TextBox)GVR.Cells[11].FindControl("ACQ_FT_REFNUM");
                ACCQ_FTREFNUM=ACCQ_FTREFNUM1.Text;

                settleentry.updateftreference(HttpContext.Current.Session["FinID"].ToString(), txtFromDate.Text, txtToDate.Text, ddlnetworkname.SelectedItem.Text, SNO, ISS_FTREFNUM, ACCQ_FTREFNUM);
                
            }
        }

        public void Calc()
        {
            foreach (GridViewRow gvr in grvMatchedtxn.Rows)
            {
                Label SNO = (Label)gvr.Cells[0].FindControl("SNO");
                string SNOO = SNO.Text;
                if (SNOO == "1")
                {
                    TextBox ISSUER_11 = (TextBox)gvr.Cells[3].FindControl("ISSUER");
                    TextBox ACQUIER_11 = (TextBox)gvr.Cells[8].FindControl("ACQUIER");
                    
                    ISSUER_1 = ISSUER_11.Text;
                    ACQUIER_1 = ACQUIER_11.Text;
                    
                }
                if (SNOO == "2")
                {
                    TextBox ISSUER_22 = (TextBox)gvr.Cells[3].FindControl("ISSUER");
                    TextBox ACQUIER_22 = (TextBox)gvr.Cells[8].FindControl("ACQUIER");
                 
                    ISSUER_2 = ISSUER_22.Text;
                    ACQUIER_2 = ACQUIER_22.Text;
                    
                }
                if (SNOO == "3")
                {
                    TextBox ISSUER_33 = (TextBox)gvr.Cells[3].FindControl("ISSUER");
                    TextBox ACQUIER_33 = (TextBox)gvr.Cells[8].FindControl("ACQUIER");
                   
                    ISSUER_3 = ISSUER_33.Text;
                    ACQUIER_3 = ACQUIER_33.Text;
                    
                }
                if (SNOO == "4")
                {
                    TextBox ISSUER_44 = (TextBox)gvr.Cells[3].FindControl("ISSUER");
                    TextBox ACQUIER_44 = (TextBox)gvr.Cells[8].FindControl("ACQUIER");
                   
                    ISSUER_4 = ISSUER_44.Text;
                    ACQUIER_4 = ACQUIER_44.Text;
                    
                }
                if (SNOO == "5")
                {
                    TextBox ISSUER_55 = (TextBox)gvr.Cells[3].FindControl("ISSUER");
                    TextBox ACQUIER_55 = (TextBox)gvr.Cells[8].FindControl("ACQUIER");
                   
                    ISSUER_5 = ISSUER_55.Text;
                    ACQUIER_5 = ACQUIER_55.Text;
                 
                }
                if (SNOO == "6")
                {
                    TextBox ISSUER_66 = (TextBox)gvr.Cells[3].FindControl("ISSUER");
                    TextBox ACQUIER_66 = (TextBox)gvr.Cells[8].FindControl("ACQUIER");
                    
                    ISSUER_6 = ISSUER_66.Text;
                    ACQUIER_6 = ACQUIER_66.Text;
                  
                }
                if (SNOO == "7")
                {
                    TextBox ISSUER_77 = (TextBox)gvr.Cells[3].FindControl("ISSUER");
                    TextBox ACQUIER_77 = (TextBox)gvr.Cells[8].FindControl("ACQUIER");
                  
                    ISSUER_7 = ISSUER_77.Text;
                    ACQUIER_7 = ACQUIER_77.Text;
                    
                }
                if (SNOO == "8")
                {
                    TextBox ISSUER_88 = (TextBox)gvr.Cells[3].FindControl("ISSUER");
                    TextBox ACQUIER_88 = (TextBox)gvr.Cells[8].FindControl("ACQUIER");
                    
                    ISSUER_8 = ISSUER_88.Text;
                    ACQUIER_8 = ACQUIER_88.Text;
                  
                }
                if (SNOO == "9")
                {
                    TextBox ISSUER_99 = (TextBox)gvr.Cells[3].FindControl("ISSUER");
                    TextBox ACQUIER_99 = (TextBox)gvr.Cells[8].FindControl("ACQUIER");
                    
                    ISSUER_9 = ISSUER_99.Text;
                    ACQUIER_9 = ACQUIER_99.Text;
                    
                }
                if (SNOO == "10")
                {
                    TextBox ISSUER_100 = (TextBox)gvr.Cells[3].FindControl("ISSUER");
                    TextBox ACQUIER_100 = (TextBox)gvr.Cells[8].FindControl("ACQUIER");
                    
                    ISSUER_10 = ISSUER_100.Text;
                    ACQUIER_10 = ACQUIER_100.Text;
                    
                }
            }
        }
        //ACQUIER_SELLEDETAILS


        protected void grvMatchedtxn_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                DataRowView data = (DataRowView)e.Row.DataItem;
                TextBox ISS_FT_REFNUM1 = (TextBox)e.Row.FindControl("ISS_FT_REFNUM");
                TextBox ACQ_FT_REFNUM1 = (TextBox)e.Row.FindControl("ACQ_FT_REFNUM");
                TextBox ACQUIER1 = (TextBox)e.Row.FindControl("ACQUIER");
                TextBox ISSUER1 = (TextBox)e.Row.FindControl("ISSUER");
                ISS_FTREFNUMvalue = Convert.ToString(data["ISS_FT_REFNUM"]);
                ACCQ_FTREFNUMvalue = Convert.ToString(data["ACQ_FT_REFNUM"]);               
                if (ISS_FTREFNUMvalue != "")
                {
                    ISS_FT_REFNUM1.Enabled = false;
                    ISSUER1.Enabled = false;
                }
                if (ACCQ_FTREFNUMvalue != "")
                {
                    ACQ_FT_REFNUM1.Enabled = false;
                    ACQUIER1.Enabled = false;
                }
            }
        }

        protected void Btnexport_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();

            DataTable count = settleentry.checktxndetails(Session["FinID"].ToString(), txtFromDate.Text, txtToDate.Text, ddlnetworkname.SelectedItem.Text);
                if (count.Rows.Count > 0)
                {
                   dt= settleentry.BindnetworkamountENSupdated(grvMatchedtxn, Session["FinId"].ToString(), txtFromDate.Text, txtToDate.Text, ddlnetworkname.SelectedItem.Text);
                }
                else
                {
                   dt= settleentry.BindnetworkamountENS(grvMatchedtxn, Session["FinId"].ToString(), txtFromDate.Text, txtToDate.Text, ddlnetworkname.SelectedItem.Text);
                }                
                //calctotal();
            
            char quates = '\'';
            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "\"" + "Network Settlement Entry" + txtFromDate.Text + "_" + txtToDate.Text + ".xls" + "\""));
            Response.ContentType = "application/ms-excel";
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
    }
}