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
    public partial class NostroPendingEditTxn : System.Web.UI.Page
    {
  
        Config_PendingEdittxn PendingEdittxn = new Config_PendingEdittxn();
        string PageName = "Pending Edit Txn";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (HttpContext.Current.Session["UserName"].ToString() == "DIRECT@123" || HttpContext.Current.Session["UserName"].ToString() == "MESERETTOLCHA")
                {
                    btndelete.Visible = false;
                }
                else
                {
                    btndelete.Visible = false;
                }
                PendingEdittxn.BindEntityNetwork(ddlentityname, Session["FinId"].ToString(), PageName);
                PendingEdittxn.BindACCNO(ddlaccno, Session["FinId"].ToString(), PageName);
            }
        }

        protected void btnSaveTc_Click(object sender, EventArgs e)
        {
            insertdetails();
        }
        protected void btndelete_Click(object sender, EventArgs e)
        {
            deletedetails();
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            clear();
        }

        protected void btnfilter_Click(object sender, EventArgs e)
        {
            string Msg = string.Empty;
            PendingEdittxn.BindNostropendingTxn(grvMatchedtxn, Session["FinId"].ToString(), txtFromDate.Text, txtToDate.Text, ddlentityname.SelectedValue, ddlaccno.SelectedValue);
           
        }
        public void insertdetails()
        {
            string Msg = string.Empty;
            foreach (GridViewRow GVR in grvMatchedtxn.Rows)
            {
                if (((System.Web.UI.WebControls.CheckBox)GVR.FindControl("chkSelect")).Checked)
                {
                    DateTime Valuee, Entryy;
                    Label Valuedate = GVR.FindControl("lblVALUE_DATE") as Label;
                    Valuee = Convert.ToDateTime(Valuedate.Text);
                    Valuedate.Text = Valuee.ToString("dd-MMM-yy");
                    //TextBox drcrflag = GVR.FindControl("txtDR_CR") as TextBox;
                    //TextBox txnamount = GVR.FindControl("txtAMOUNT") as TextBox;
                    TextBox txnref = GVR.FindControl("txtTXN_REF") as TextBox;
                    TextBox ownref = GVR.FindControl("txtOWN_REF") as TextBox;
                    //TextBox Currency = GVR.FindControl("txtCURRENCY") as TextBox;
                    Label Txnuniqueid = GVR.FindControl("lblTXN_UNIQUE_ID") as Label;
                   // PendingEdittxn.Modifypending(ddlentityname.SelectedValue, Valuedate.Text, drcrflag.Text, txnamount.Text, txnref.Text, ownref.Text, Currency.Text, Txnuniqueid.Text, out Msg);
                    PendingEdittxn.Modifypending(ddlentityname.SelectedValue, Valuedate.Text, "", "", txnref.Text, ownref.Text, "", Txnuniqueid.Text, out Msg);
                }                   
            }
            if (Msg != string.Empty)
            {
                ShowMsg(Msg);
            }
            clear();
        }
        private void ShowMsg(string Msg)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
        }
        public void clear()
        {
            txtFromDate.Text = "";
            txtToDate.Text = "";
            txtSearch.Text = "";
            ddlentityname.SelectedValue = "0";
            grvMatchedtxn.DataSource = null;
            grvMatchedtxn.DataBind();
        }


        public void deletedetails()
        {
            string Msg = string.Empty;
            foreach (GridViewRow GVR in grvMatchedtxn.Rows)
            {
                if (((System.Web.UI.WebControls.CheckBox)GVR.FindControl("chkSelect")).Checked)
                {
                    DateTime Valuee, Entryy;
                    Label Valuedate = GVR.FindControl("lblVALUE_DATE") as Label;
                    Valuee = Convert.ToDateTime(Valuedate.Text);
                    Valuedate.Text = Valuee.ToString("dd-MMM-yy");
                    TextBox drcrflag = GVR.FindControl("txtDR_CR") as TextBox;
                    TextBox txnamount = GVR.FindControl("txtAMOUNT") as TextBox;
                    TextBox txnref = GVR.FindControl("txtOWN_REF") as TextBox;
                    TextBox ownref = GVR.FindControl("txtTXN_REF") as TextBox;
                    TextBox Currency = GVR.FindControl("txtCURRENCY") as TextBox;
                    Label Txnuniqueid = GVR.FindControl("lblTXN_UNIQUE_ID") as Label;
                    PendingEdittxn.deletepending(ddlentityname.SelectedValue, Valuedate.Text, drcrflag.Text, txnamount.Text, txnref.Text, ownref.Text, Currency.Text, Txnuniqueid.Text, out Msg);
                }
            }
            if (Msg != string.Empty)
            {
                ShowMsg(Msg);
            }
            clear();
        }

    }
}