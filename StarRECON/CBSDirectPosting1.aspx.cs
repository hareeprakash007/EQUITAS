using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
//using StarRECON.DirectPosting11;
using System.Configuration;
//using sampleCLib;
using Recon_Common;
using System.Text.RegularExpressions;
using System.Drawing;
using System.Data;
using ReconDAL;
using System.Data.OracleClient;
using System.ServiceModel;
using System.Net;

namespace StarRECON
{
    public partial class CBSDirectPosting1 : System.Web.UI.Page
    {
        ActivityLog objAct = new ActivityLog();
        Recon_Reports.Reports objRpt = new Recon_Reports.Reports();
        string DRAmount, CRAmount, balancing = "N", drcrflag;
        string errNotify = string.Empty;
        string warningNotify = string.Empty;
        string errordetails = string.Empty;
        string msgID = string.Empty;
        string ACC;
        private static string OutFilesPath;
        string Query;
        int id123;
        string Msgid, txntypee;
        //string DRAmount, CRAmount, balancing = "Y";
        decimal diff;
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
                txtpostnum.Text = DateTime.Now.ToString("ddMMyyHHmmss");
                objAct.BindFinancial(ddlFinName, "directposting.aspx", false);
                GridPopulation(grvdirectposting, "F2");

            }
        }
        protected void btngettxn_Click(object sender, EventArgs e)
        {
            try
            {
                string Txncount = string.Empty;
                Txncount = Checkpostingid(txtpostnum.Text);
                if (Txncount == "1")
                {
                    lblMsg.Visible = true;
                    lblMsg.Text = "Already Posting number present please enter new posting number";
                    clear();
                    return;
                }

                int count = CheckTranscation(txtfromdate.Text, Txttodate.Text, Dropdevicetype.SelectedItem.Text, Dropnetwork.SelectedItem.Text, ddltxntype.SelectedItem.Text);
                if (count == 0)
                {
                    getGridInfo("GET");
                }
                else
                {
                    lblMsg.Visible = true;
                    lblMsg.Text = "Already Transcation Posted";
                    clear();
                    return;
                }

                //  DataTable Txnheader = new DataTable();
                DataTable Txndetail = new DataTable();
                DataTable TxndetailFE = new DataTable();
                DataTable TxndetailCOMM = new DataTable();
                DataTable TxndetailCharge = new DataTable();
                DataTable Txndetailretation = new DataTable();
                DataTable TxndetailCashadvance = new DataTable();
                //Txnheader = GetTxnheader();
                if (Dropdevicetype.SelectedItem.Text == "ATM")
                {
                    if (Dropnetwork.SelectedItem.Text == "VISA" || Dropnetwork.SelectedItem.Text == "MASTER" || Dropnetwork.SelectedItem.Text == "CUP" || Dropnetwork.SelectedItem.Text == "AMEX")
                    {
                        if (ddltxntype.SelectedItem.Text == "PRINCIPAL")
                        {
                            Txndetail = GetTxndetails(txtfromdate.Text, Txttodate.Text, Dropnetwork.SelectedItem.Text);

                        }
                        if (ddltxntype.SelectedItem.Text == "FEE")
                        {
                            Txndetail = GetTxndetailsFee(txtfromdate.Text, Txttodate.Text, Dropnetwork.SelectedItem.Text);

                        }
                        if (ddltxntype.SelectedItem.Text == "COMM")
                        {
                            Txndetail = GetTxndetailscomm(txtfromdate.Text, Txttodate.Text, Dropnetwork.SelectedItem.Text);

                        }
                    }
                }
                if (Dropdevicetype.SelectedItem.Text == "POS")
                {
                    if (Dropnetwork.SelectedItem.Text == "VISA" || Dropnetwork.SelectedItem.Text == "MASTER" || Dropnetwork.SelectedItem.Text == "CUP" || Dropnetwork.SelectedItem.Text == "AMEX")
                    {
                        if (ddltxntype.SelectedItem.Text == "PRINCIPAL")
                        {
                            Txndetail = GetTxndetailsPOS(txtfromdate.Text, Txttodate.Text, Dropnetwork.SelectedItem.Text);

                        }
                        if (ddltxntype.SelectedItem.Text == "FEE")
                        {
                            Txndetail = GetTxndetailsPOSFee(txtfromdate.Text, Txttodate.Text, Dropnetwork.SelectedItem.Text);

                        }
                        if (ddltxntype.SelectedItem.Text == "COMM")
                        {
                            Txndetail = GetTxndetailsPOScomm(txtfromdate.Text, Txttodate.Text, Dropnetwork.SelectedItem.Text);

                        }
                        if (ddltxntype.SelectedItem.Text == "CHARGE")
                        {
                            Txndetail = GetTxndetailsPOScharge(txtfromdate.Text, Txttodate.Text, Dropnetwork.SelectedItem.Text);

                        }
                        if (ddltxntype.SelectedItem.Text == "CASHADVANCEFEE")
                        {
                            Txndetail = GetTxndetailscashadvance(txtfromdate.Text, Txttodate.Text, Dropnetwork.SelectedItem.Text);

                        }
                        if (ddltxntype.SelectedItem.Text == "RETATION")
                        {
                            Txndetail = GetTxndetailsRetation(txtfromdate.Text, Txttodate.Text, Dropnetwork.SelectedItem.Text);

                        }
                    }
                }
                if (Dropdevicetype.SelectedItem.Text == "LOCAL_POS")
                {
                    if (Dropnetwork.SelectedItem.Text == "VISA" || Dropnetwork.SelectedItem.Text == "ENS" || Dropnetwork.SelectedItem.Text == "IFB" || Dropnetwork.SelectedItem.Text == "AMEX")
                    {
                        if (ddltxntype.SelectedItem.Text == "PRINCIPAL")
                        {
                            Txndetail = GetTxndetailsPOSLOCALPRI(txtfromdate.Text, Txttodate.Text, Dropnetwork.SelectedItem.Text);

                        }
                        if (ddltxntype.SelectedItem.Text == "COMM")
                        {
                            Txndetail = GetTxndetailsPOSLOCALCOMM(txtfromdate.Text, Txttodate.Text, Dropnetwork.SelectedItem.Text);

                        }
                    }
                }
                if (Dropdevicetype.SelectedItem.Text == "CHEQUE")
                {
                    Txndetail = GetTxndetailsCHEQUE(txtfromdate.Text, Txttodate.Text);

                }

                if (Dropnetwork.SelectedItem.Text == "LOCALREFUND")
                {
                    txtinstno.Text = randomnumber(0, 10000000).ToString();
                    Txndetail = LOCALREFUND(txtfromdate.Text, Txttodate.Text);


                }
                if (Dropnetwork.SelectedItem.Text == "LOCALNOTDEDUCTED")
                {
                    txtinstno.Text = randomnumber(0, 10000000).ToString();
                    Txndetail = LOCALNOTDEDUCTED(txtfromdate.Text, Txttodate.Text);


                }
                if (Dropnetwork.SelectedItem.Text == "ENSRVSLTICKET")
                {
                    txtinstno.Text = randomnumber(0, 10000000).ToString();
                    Txndetail = ENSRVSLTICKET(txtfromdate.Text, Txttodate.Text);


                }
                if (Dropnetwork.SelectedItem.Text == "ENSCHARGEBACK")
                {
                    Txndetail = ENSCHARGEBACK(txtfromdate.Text, Txttodate.Text);

                }
                if (Dropnetwork.SelectedItem.Text == "ENSOFFUS")
                {
                    Txndetail = ENSOFFUS(txtfromdate.Text, Txttodate.Text);

                }

                if (Dropnetwork.SelectedItem.Text == "ENSOFFUSTKT")
                {
                    if (ddltxntype.SelectedItem.Text == "PRINCIPAL")
                    {
                        Txndetail = ENSOFFUSTKT(txtfromdate.Text, Txttodate.Text, "TXN_AMT");

                    }
                    if (ddltxntype.SelectedItem.Text == "COMM")
                    {
                        Txndetail = ENSOFFUSTKT(txtfromdate.Text, Txttodate.Text, "COMM");

                    }
                    if (ddltxntype.SelectedItem.Text == "BALANCE_ENQ")
                    {
                        Txndetail = ENSOFFUSTKT(txtfromdate.Text, Txttodate.Text, "BAL");

                    }
                }
                if (Dropnetwork.SelectedItem.Text == "ENSONUS")
                {
                    Txndetail = ENSONUS(txtfromdate.Text, Txttodate.Text);

                }
                Gridtxn.Visible = true;
                Gridtxn.DataSource = Txndetail;
                Gridtxn.DataBind();

                if (Txndetail.Rows.Count == 0)
                {
                    lblMsg.Visible = true;
                    lblMsg.Text = "No Transcation Details";
                }

            }
            catch (Exception ex)
            {
                ex.ToString();
                Write(ex.ToString());
                lblMsg.Text = ex.ToString();
            }
        }
        protected void Btnexport_Click(object sender, EventArgs e)
        {
            try
            {
                //  DataTable Txnheader = new DataTable();
                DataTable Txndetail = new DataTable();
                DataTable TxndetailFE = new DataTable();
                DataTable TxndetailCOMM = new DataTable();
                DataTable TxndetailCharge = new DataTable();
                DataTable Txndetailretation = new DataTable();
                DataTable TxndetailCashadvance = new DataTable();
                //Txnheader = GetTxnheader();
                if (Dropdevicetype.SelectedItem.Text == "ATM")
                {
                    if (Dropnetwork.SelectedItem.Text == "VISA" || Dropnetwork.SelectedItem.Text == "MASTER" || Dropnetwork.SelectedItem.Text == "CUP" || Dropnetwork.SelectedItem.Text == "AMEX")
                    {
                        if (ddltxntype.SelectedItem.Text == "PRINCIPAL")
                        {
                            Txndetail = GetTxndetails(txtfromdate.Text, Txttodate.Text, Dropnetwork.SelectedItem.Text);
                            export(Txndetail, "PRINCIPAL");
                        }
                        if (ddltxntype.SelectedItem.Text == "FEE")
                        {
                            TxndetailFE = GetTxndetailsFee(txtfromdate.Text, Txttodate.Text, Dropnetwork.SelectedItem.Text);
                            export(TxndetailFE, "FEE");
                        }
                        if (ddltxntype.SelectedItem.Text == "COMM")
                        {
                            TxndetailCOMM = GetTxndetailscomm(txtfromdate.Text, Txttodate.Text, Dropnetwork.SelectedItem.Text);
                            export(TxndetailCOMM, "COMM");
                        }
                    }
                }
                if (Dropdevicetype.SelectedItem.Text == "POS")
                {
                    if (Dropnetwork.SelectedItem.Text == "VISA" || Dropnetwork.SelectedItem.Text == "MASTER" || Dropnetwork.SelectedItem.Text == "CUP" || Dropnetwork.SelectedItem.Text == "AMEX")
                    {
                        if (ddltxntype.SelectedItem.Text == "PRINCIPAL")
                        {
                            Txndetail = GetTxndetailsPOS(txtfromdate.Text, Txttodate.Text, Dropnetwork.SelectedItem.Text);
                            export(Txndetail, "PRINCIPAL");
                        }
                        if (ddltxntype.SelectedItem.Text == "FEE")
                        {
                            TxndetailFE = GetTxndetailsPOSFee(txtfromdate.Text, Txttodate.Text, Dropnetwork.SelectedItem.Text);
                            export(TxndetailFE, "FEE");
                        }
                        if (ddltxntype.SelectedItem.Text == "COMM")
                        {
                            TxndetailCOMM = GetTxndetailsPOScomm(txtfromdate.Text, Txttodate.Text, Dropnetwork.SelectedItem.Text);
                            export(TxndetailCOMM, "COMM");
                        }
                        if (ddltxntype.SelectedItem.Text == "CHARGE")
                        {
                            TxndetailCharge = GetTxndetailsPOScharge(txtfromdate.Text, Txttodate.Text, Dropnetwork.SelectedItem.Text);
                            export(TxndetailCharge, "CHARGE");
                        }
                        if (ddltxntype.SelectedItem.Text == "CASHADVANCEFEE")
                        {
                            TxndetailCashadvance = GetTxndetailscashadvance(txtfromdate.Text, Txttodate.Text, Dropnetwork.SelectedItem.Text);
                            export(TxndetailCashadvance, "CASHADVANCEFEE");
                        }
                        if (ddltxntype.SelectedItem.Text == "RETATION")
                        {
                            Txndetailretation = GetTxndetailsRetation(txtfromdate.Text, Txttodate.Text, Dropnetwork.SelectedItem.Text);
                            export(Txndetailretation, "RETATION");
                        }
                    }
                }
                if (Dropdevicetype.SelectedItem.Text == "LOCAL_POS")
                {
                    if (Dropnetwork.SelectedItem.Text == "VISA" || Dropnetwork.SelectedItem.Text == "ENS" || Dropnetwork.SelectedItem.Text == "CUP" || Dropnetwork.SelectedItem.Text == "AMEX")
                    {
                        if (ddltxntype.SelectedItem.Text == "PRINCIPAL")
                        {
                            Txndetail = GetTxndetailsPOSLOCALPRI(txtfromdate.Text, Txttodate.Text, Dropnetwork.SelectedItem.Text);
                            export(Txndetail, "LOCALPRINCIPAL");
                        }
                        if (ddltxntype.SelectedItem.Text == "COMM")
                        {
                            TxndetailCOMM = GetTxndetailsPOSLOCALCOMM(txtfromdate.Text, Txttodate.Text, Dropnetwork.SelectedItem.Text);
                            export(TxndetailCOMM, "LOCALCOMM");
                        }
                    }
                }
                if (Dropdevicetype.SelectedItem.Text == "CHEQUE")
                {
                    Txndetail = GetTxndetailsCHEQUE(txtfromdate.Text, Txttodate.Text);
                    export(Txndetail, "CHEQUE");
                }

                if (Dropnetwork.SelectedItem.Text == "LOCALREFUND")
                {
                    txtinstno.Text = randomnumber(0, 10000000).ToString();
                    Txndetail = LOCALREFUND(txtfromdate.Text, Txttodate.Text);
                    export(Txndetail, "LOCALREFUND");

                }
                if (Dropnetwork.SelectedItem.Text == "LOCALNOTDEDUCTED")
                {
                    txtinstno.Text = randomnumber(0, 10000000).ToString();
                    Txndetail = LOCALNOTDEDUCTED(txtfromdate.Text, Txttodate.Text);
                    export(Txndetail, "LOCALNOTDEDUCTED");

                }
                if (Dropnetwork.SelectedItem.Text == "ENSRVSLTICKET")
                {
                    txtinstno.Text = randomnumber(0, 10000000).ToString();
                    Txndetail = ENSRVSLTICKET(txtfromdate.Text, Txttodate.Text);
                    export(Txndetail, "ENSRVSLTICKET");

                }
                if (Dropnetwork.SelectedItem.Text == "ENSCHARGEBACK")
                {
                    Txndetail = ENSCHARGEBACK(txtfromdate.Text, Txttodate.Text);
                    export(Txndetail, "ENSCHARGEBACK");
                }
                if (Dropnetwork.SelectedItem.Text == "ENSOFFUS")
                {
                    Txndetail = ENSOFFUS(txtfromdate.Text, Txttodate.Text);
                    export(Txndetail, "ENSOFFUS");
                }

                if (Dropnetwork.SelectedItem.Text == "ENSOFFUSTKT")
                {
                    if (ddltxntype.SelectedItem.Text == "PRINCIPAL")
                    {
                        Txndetail = ENSOFFUSTKT(txtfromdate.Text, Txttodate.Text, "TXN_AMT");
                        export(Txndetail, "ENSOFFUSTKT_TXN_AMT");
                    }
                    if (ddltxntype.SelectedItem.Text == "COMM")
                    {
                        Txndetail = ENSOFFUSTKT(txtfromdate.Text, Txttodate.Text, "COMM");
                        export(Txndetail, "ENSOFFUSTKT_COMM");
                    }
                    if (ddltxntype.SelectedItem.Text == "BALANCE_ENQ")
                    {
                        Txndetail = ENSOFFUSTKT(txtfromdate.Text, Txttodate.Text, "BAL");
                        export(Txndetail, "ENSOFFUSTKT_BAL");
                    }
                }
                if (Dropnetwork.SelectedItem.Text == "ENSONUS")
                {
                    Txndetail = ENSONUS(txtfromdate.Text, Txttodate.Text);
                    export(Txndetail, "ENSONUS");
                }

                if (Txndetail.Rows.Count == 0)
                {
                    lblMsg.Text = "No Transcation Details";
                }

            }
            catch (Exception ex)
            {
                ex.ToString();
                Write(ex.ToString());

            }

        }
        public void export(DataTable dt, string txntype)
        {
            char quates = '\'';
            Response.ClearContent();
            //Response.ClearHeaders();
            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "\"" + "ExportTranscation_" + Dropdevicetype.SelectedItem.Text + Dropnetwork.SelectedItem.Text + "_" + txntype + "_" + txtfromdate.Text + "_" + Txttodate.Text + ".xls" + "\""));
            Response.ContentType = "application/ms-excel";
            // dt = IPM.DetailExcel(txtFromDate.Text, txtToDate.Text);
            string str = string.Empty;
            string result = string.Empty;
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
            //Response.Flush();
            ////Response.SuppressContent = true;
            //HttpContext.Current.ApplicationInstance.CompleteRequest();
            Response.End();
        }
        protected void Dropnetwork_SelectedIndexChanged(object sender, EventArgs e)
        {
            Gridtxn.DataSource = null;
            Gridtxn.DataBind();
        }
        protected void Dropdevicetype_SelectedIndexChanged(object sender, EventArgs e)
        {
            Gridtxn.DataSource = null;
            Gridtxn.DataBind();
        }
        protected void ddltxntype_SelectedIndexChanged(object sender, EventArgs e)
        {
            Gridtxn.DataSource = null;
            Gridtxn.DataBind();
        }
        public string Checkpostingid(string postingid)
        {
            string result = string.Empty;
            DataTable dt = new DataTable();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string Query = "select * from RECON_DIRECT_POSTING where POSTING_ID =  '" + postingid + "'";
            DAL.ReturnDataTable(Query, CommandType.Text, dt);
            if (dt.Rows.Count > 0)
            {
                result = "1";
                return result;
            }
            else
            {
                result = "0";
            }
            return result;
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dtCustomers = new DataTable("POSTING");
                if (Gridtxn.Rows.Count != 0)
                {
                    int count = CheckTranscation(txtfromdate.Text, Txttodate.Text, Dropdevicetype.SelectedItem.Text, Dropnetwork.SelectedItem.Text, ddltxntype.SelectedItem.Text);
                    if (count == 0)
                    {
                        getGridInfo("Save");

                    }
                    else
                    {
                        lblMsg.Visible = true;
                        lblMsg.Text = "Already Transcation Posted";
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
                Write(ex.ToString());
                lblMsg.Text = ex.ToString();
                return;
            }
            GridPopulation(grvdirectposting, "F2");
            clear();
            ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Posting Created has been Sucessfully');", true);
        }
        private void getGridInfo(string save)
        {

            DataTable dt = new DataTable();
            DataRow dr;
            dt.Columns.Add(new System.Data.DataColumn("SNO", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("DR_CR", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("BR_CODE", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("ACORGL", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("ACCOUNT", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("CCY", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("AMOUNT", typeof(decimal)));
            dt.Columns.Add(new System.Data.DataColumn("INSTRUMENT_NO", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("TXN_CODE", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("LCY_AMOUNT", typeof(decimal)));
            dt.Columns.Add(new System.Data.DataColumn("ADDL_TEXT", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("CUSTOMER", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("EXCH_RATE", typeof(String)));
            foreach (GridViewRow row in Gridtxn.Rows)
            {
                Label SNO = (Label)row.FindControl("SNO");
                Label DR_CR = (Label)row.FindControl("DR_CR");
                Label BR_CODE = (Label)row.FindControl("BR_CODE");
                Label ACORGL = (Label)row.FindControl("ACORGL");
                Label ACCOUNT = (Label)row.FindControl("ACCOUNT");
                Label CCY = (Label)row.FindControl("CCY");
                Label AMOUNT = (Label)row.FindControl("AMOUNT");
                TextBox INSTRUMENT_NO = (TextBox)row.FindControl("INSTRUMENT_NO");
                Label TXN_CODE = (Label)row.FindControl("TXN_CODE");
                Label LCY_AMOUNT = (Label)row.FindControl("LCY_AMOUNT");
                TextBox ADDL_TEXT = (TextBox)row.FindControl("ADDL_TEXT");
                Label CUSTOMER = (Label)row.FindControl("CUSTOMER");
                Label EXCH_RATE = (Label)row.FindControl("EXCH_RATE");
                dr = dt.NewRow();
                dr[0] = SNO.Text;
                dr[1] = DR_CR.Text;
                dr[2] = BR_CODE.Text;
                dr[3] = ACORGL.Text;
                dr[4] = ACCOUNT.Text;
                dr[5] = CCY.Text;
                dr[6] = AMOUNT.Text;
                dr[7] = INSTRUMENT_NO.Text;
                dr[8] = TXN_CODE.Text;
                dr[9] = LCY_AMOUNT.Text;
                dr[10] = ADDL_TEXT.Text;
                dr[11] = CUSTOMER.Text;
                dr[12] = EXCH_RATE.Text;
                dt.Rows.Add(dr);
            }
            if (save == "Save")
            {
                Tempdirectposting(dt);
                //txndiff(dt, ddltxntype.SelectedItem.Text);
                GettemptxnDetails();
                //XMML(dt, ddltxntype.SelectedItem.Text);
            }

        }
        //=================100 ROWS DATA ================================================
        public void Tempdirectposting(DataTable dt)
        {
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                string Qry = string.Empty;
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Qry = "INSERT INTO RECON_DIRECT_TXNDETAILS_TEMP (  FIN_ID,POSTING_ID,FILE_NAME,SNO,DR_CR,BR_CODE,ACORGL,ACCOUNT,CCY,AMOUNT,INSTRUMENT_NO,TXN_CODE,LCY_AMOUNT,ADDL_TEXT,CUSTOMER,EXCH_RATE,USER_ID)";
                Qry = Qry + "VALUES('F2','" + txtpostnum.Text + "','0',(SELECT NVL(MAX(SNO+1),1) FROM RECON_DIRECT_TXNDETAILS_TEMP WHERE POSTING_ID='" + txtpostnum.Text + "' AND USER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "' ) ,'" + dt.Rows[i]["DR_CR"].ToString() + "','" + dt.Rows[i]["BR_CODE"].ToString() + "','" + dt.Rows[i]["ACORGL"].ToString() + "','" + dt.Rows[i]["ACCOUNT"].ToString() + "','" + dt.Rows[i]["CCY"].ToString() + "','" + dt.Rows[i]["AMOUNT"].ToString() + "','" + dt.Rows[i]["INSTRUMENT_NO"].ToString() + "','" + dt.Rows[i]["TXN_CODE"].ToString() + "','" + dt.Rows[i]["LCY_AMOUNT"].ToString() + "','" + dt.Rows[i]["ADDL_TEXT"].ToString() + "','" + dt.Rows[i]["CUSTOMER"].ToString() + "','" + dt.Rows[i]["EXCH_RATE"].ToString() + "','" + HttpContext.Current.Session["UserName"].ToString() + "')";
                DAL.ExecuteDML(Qry, CommandType.Text);
            }
            txndiff(dt, ddltxntype.SelectedItem.Text);
        }
        public void txndiff(DataTable dt, string TXNTYPE)
        {

            DataTable Txndetaildiff = new DataTable();
            if (TXNTYPE == "RETATION")
            {
                DRAmount = dt.Compute("sum(LCY_AMOUNT)", "DR_CR='D'").ToString();
                CRAmount = dt.Compute("sum(LCY_AMOUNT)", "DR_CR='C'").ToString();
            }
            else
            {
                DRAmount = dt.Compute("sum(AMOUNT)", "DR_CR='D'").ToString();
                CRAmount = dt.Compute("sum(AMOUNT)", "DR_CR='C'").ToString();
            }
            if (Dropdevicetype.SelectedItem.Text == "LOCAL" && Dropnetwork.SelectedItem.Text == "AMEX")
            {
                DRAmount = CRAmount;

                foreach (DataRow dr in dt.Rows) // search whole table
                {
                    if (dr["DR_CR"].ToString() == "D") // if id==2
                    {
                        dr["AMOUNT"] = DRAmount;
                        dr["LCY_AMOUNT"] = DRAmount;
                        break;
                    }
                }


            }
            Write("DRAmount" + DRAmount);
            Write("CRAmount" + CRAmount);
            if (Dropdevicetype.SelectedItem.Text == "POS" && TXNTYPE == "RETATION")
            {
                DRAmount = CRAmount;

                foreach (DataRow dr in dt.Rows) // search whole table
                {
                    if (dr["DR_CR"].ToString() == "D") // if id==2
                    {
                        dr["AMOUNT"] = DRAmount;
                        dr["LCY_AMOUNT"] = DRAmount;
                        break;
                    }
                }


            }

            Write("12345678");
            diff = Convert.ToDecimal(DRAmount) - Convert.ToDecimal(CRAmount);
            //DRAmount = CRAmount;
            Write("456546456");


            if (Convert.ToDecimal(CRAmount) > Convert.ToDecimal(DRAmount))
            {
                drcrflag = "D";
                foreach (DataRow row in dt.Rows)
                {
                    if (row["DR_CR"].ToString() == "C")
                    {
                        ACC = row["ACCOUNT"].ToString();
                    }
                }
            }
            else if (Convert.ToDecimal(DRAmount) > Convert.ToDecimal(CRAmount))
            {
                drcrflag = "C";
                // ACC = dt.Compute("ACCOUNT", "DR_CR='D'").ToString();
                foreach (DataRow row in dt.Rows)
                {
                    if (row["DR_CR"].ToString() == "D")
                    {
                        ACC = row["ACCOUNT"].ToString();
                    }
                }

            }
            if (DRAmount == CRAmount || diff == 0)
            {
                balancing = "Y";
            }
            else
            {

                Txndetaildiff = GetTxndetailsdiff(txtfromdate.Text, Txttodate.Text, Dropnetwork.SelectedItem.Text, diff, drcrflag, ACC);
                // XMML(Txndetaildiff);
                if (Txndetaildiff.Rows.Count > 0)
                {
                    for (int i = 0; i < Txndetaildiff.Rows.Count; i++)
                    {
                        string Qry = string.Empty;
                        OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                        Qry = "INSERT INTO RECON_DIRECT_TXNDETAILS_TEMP (FIN_ID,POSTING_ID,FILE_NAME,SNO,DR_CR,BR_CODE,ACORGL,ACCOUNT,CCY,AMOUNT,INSTRUMENT_NO,TXN_CODE,LCY_AMOUNT,ADDL_TEXT,CUSTOMER,EXCH_RATE,USER_ID)";
                        Qry = Qry + "VALUES('F2','" + txtpostnum.Text + "','0',(SELECT NVL(MAX(SNO+1),1) FROM RECON_DIRECT_TXNDETAILS_TEMP WHERE POSTING_ID='" + txtpostnum.Text + "' AND USER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "'),'" + Txndetaildiff.Rows[i]["DR_CR"].ToString() + "','" + Txndetaildiff.Rows[i]["BR_CODE"].ToString() + "','" + Txndetaildiff.Rows[i]["ACORGL"].ToString() + "','" + Txndetaildiff.Rows[i]["ACCOUNT"].ToString() + "','" + Txndetaildiff.Rows[i]["CCY"].ToString() + "','" + Txndetaildiff.Rows[i]["AMOUNT"].ToString() + "','" + Txndetaildiff.Rows[i]["INSTRUMENT_NO"].ToString() + "','" + Txndetaildiff.Rows[i]["TXN_CODE"].ToString() + "','" + Txndetaildiff.Rows[i]["LCY_AMOUNT"].ToString() + "','" + Txndetaildiff.Rows[i]["ADDL_TEXT"].ToString() + "','" + Txndetaildiff.Rows[i]["CUSTOMER"].ToString() + "','" + Txndetaildiff.Rows[i]["EXCH_RATE"].ToString() + "','" + HttpContext.Current.Session["UserName"].ToString() + "')";
                        DAL.ExecuteDML(Qry, CommandType.Text);
                    }
                }
            }
        }
        public DataTable GettemptxnDetails()
        {
            DataTable dt = new DataTable();
            if ((HttpContext.Current.Session["General_DB"].ToString()) == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                String QUERY = String.Empty;
                if (Dropnetwork.SelectedItem.Text == "LOCALREFUND" || Dropnetwork.SelectedItem.Text == "LOCALNOTDEDUCTED" || Dropnetwork.SelectedItem.Text == "ENSRVSLTICKET" || Dropnetwork.SelectedItem.Text == "ENSCHARGEBACK")
                {
                    //QUERY = "select * from  RECON_DIRECT_TXNDETAILS_TEMP WHERE rownum <= 100 AND POSTING_ID='" + txtpostnum.Text + "' AND USER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "' AND TXN_STATUS IS NULL AND ADDL_TEXT!='DIFF' order by SNO ASC";
                    QUERY = "select * from  RECON_DIRECT_TXNDETAILS_TEMP WHERE TXN_STATUS IS NULL    AND TXN_CODE IN ( select TXN_CODE from  RECON_DIRECT_TXNDETAILS_TEMP  where rownum <= 100 AND POSTING_ID='" + txtpostnum.Text + "' AND USER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "' AND TXN_STATUS IS NULL ) AND POSTING_ID='" + txtpostnum.Text + "' AND USER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "' AND TXN_STATUS IS NULL";
                }
                else
                {
                    if (Dropdevicetype.SelectedItem.Text == "CHEQUE")
                    {
                        QUERY = "select * from  RECON_DIRECT_TXNDETAILS_TEMP WHERE rownum <= 100 AND POSTING_ID='" + txtpostnum.Text + "' AND USER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "' AND TXN_STATUS IS NULL  ";
                    }
                    else if (Dropnetwork.SelectedItem.Text == "ENSONUS" || Dropnetwork.SelectedItem.Text == "ENSOFFUS")
                    {
                        QUERY = "select * from  RECON_DIRECT_TXNDETAILS_TEMP WHERE rownum <= 100 AND POSTING_ID='" + txtpostnum.Text + "' AND USER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "' AND TXN_STATUS IS NULL  ";
                    }
                    else if (ddltxntype.SelectedItem.Text == "FEE" || ddltxntype.SelectedItem.Text == "CHARGE")
                    {
                        QUERY = "select * from  RECON_DIRECT_TXNDETAILS_TEMP WHERE rownum = 1 AND POSTING_ID='" + txtpostnum.Text + "' AND USER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "' AND TXN_STATUS IS NULL AND DR_CR='C'   UNION select * from  RECON_DIRECT_TXNDETAILS_TEMP WHERE rownum <= 99 AND POSTING_ID='" + txtpostnum.Text + "' AND DR_CR='D' AND USER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "' AND TXN_STATUS IS NULL ";
                    }
                    else if (ddltxntype.SelectedItem.Text != "FEE")
                    {
                        QUERY = "select * from  RECON_DIRECT_TXNDETAILS_TEMP WHERE rownum = 1 AND POSTING_ID='" + txtpostnum.Text + "' AND USER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "' AND TXN_STATUS IS NULL AND DR_CR='D'   UNION select * from  RECON_DIRECT_TXNDETAILS_TEMP WHERE rownum <= 99 AND POSTING_ID='" + txtpostnum.Text + "' AND DR_CR='C' AND USER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "' AND TXN_STATUS IS NULL ";
                    }
                }
                DAL.ReturnDataTable(QUERY, CommandType.Text, dt);
                if (dt.Rows.Count > 1)
                {
                    XMML(dt, ddltxntype.SelectedItem.Text);
                }
            }
            return dt;
        }
        public DataTable GettemptxnDetailsDIFF()
        {
            DataTable dt = new DataTable();
            if ((HttpContext.Current.Session["General_DB"].ToString()) == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                String QUERY = String.Empty;
                QUERY = "select * from  RECON_DIRECT_TXNDETAILS_TEMP WHERE rownum <= 100 AND POSTING_ID='" + txtpostnum.Text + "' AND USER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "' AND TXN_STATUS IS NULL AND ADDL_TEXT='DIFF' order by DR_CR DESC";
                DAL.ReturnDataTable(QUERY, CommandType.Text, dt);
                if (dt.Rows.Count > 1)
                {
                    XMML(dt, ddltxntype.SelectedItem.Text + "DIFF");
                }
            }
            return dt;
        }
        //PROC_DIRECTPOSTING_ENSCHARGE
        public DataTable LOCALREFUND(string frmdate, string todate)
        {
            DataTable dt = new DataTable();
            //PROC_DIRECTPOSTING_LOCALREFUND
            //PROC_DIRECTPOSTING_NOTDEDUCTED
            Query = "PROC_DIRECTPOSTING_LOCALREFUND";
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            OracleParameter[] param = new OracleParameter[3];
            param[0] = new OracleParameter("P_Settlementfromdate", frmdate);
            param[1] = new OracleParameter("P_Settlementtodate", todate);
            param[2] = new OracleParameter("P_DETAILSOUT", OracleType.Cursor, 7000);
            param[2].Size = 255;
            param[2].Direction = ParameterDirection.Output;
            DAL.ReturnDataTable(Query, CommandType.StoredProcedure, dt, param);
            return dt;
        }
        public DataTable ENSRVSLTICKET(string frmdate, string todate)
        {
            DataTable dt = new DataTable();
            //PROC_DIRECTPOSTING_LOCALREFUND
            //PROC_DIRECTPOSTING_NOTDEDUCTED
            Query = "PROC_DIRECTPOSTING_ENSRVSL";
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            OracleParameter[] param = new OracleParameter[3];
            param[0] = new OracleParameter("P_Settlementfromdate", frmdate);
            param[1] = new OracleParameter("P_Settlementtodate", todate);
            param[2] = new OracleParameter("P_DETAILSOUT", OracleType.Cursor, 7000);
            param[2].Size = 255;
            param[2].Direction = ParameterDirection.Output;
            DAL.ReturnDataTable(Query, CommandType.StoredProcedure, dt, param);
            return dt;
        }
        public DataTable ENSCHARGEBACK(string frmdate, string todate)
        {
            DataTable dt = new DataTable();
            //PROC_DIRECTPOSTING_LOCALREFUND
            //PROC_DIRECTPOSTING_NOTDEDUCTED
            Query = "PROC_DIRECTPOSTING_ENSCHARGE";
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            OracleParameter[] param = new OracleParameter[3];
            param[0] = new OracleParameter("P_Settlementfromdate", frmdate);
            param[1] = new OracleParameter("P_Settlementtodate", todate);
            param[2] = new OracleParameter("P_DETAILSOUT", OracleType.Cursor, 7000);
            param[2].Size = 255;
            param[2].Direction = ParameterDirection.Output;
            DAL.ReturnDataTable(Query, CommandType.StoredProcedure, dt, param);
            return dt;
        }
        public DataTable LOCALNOTDEDUCTED(string frmdate, string todate)
        {
            DataTable dt = new DataTable();
            //PROC_DIRECTPOSTING_LOCALREFUND
            //PROC_DIRECTPOSTING_NOTDEDUCTED
            Query = "PROC_DIRECTPOSTING_NOTDEDUCTED";
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            OracleParameter[] param = new OracleParameter[3];
            param[0] = new OracleParameter("P_Settlementfromdate", frmdate);
            param[1] = new OracleParameter("P_Settlementtodate", todate);
            param[2] = new OracleParameter("P_DETAILSOUT", OracleType.Cursor, 7000);
            param[2].Size = 255;
            param[2].Direction = ParameterDirection.Output;
            DAL.ReturnDataTable(Query, CommandType.StoredProcedure, dt, param);
            return dt;
        }
        public DataTable ENSOFFUS(string frmdate, string todate)
        {
            DataTable dt = new DataTable();
            //PROC_DIRECTPOSTING_LOCALREFUND
            //PROC_DIRECTPOSTING_NOTDEDUCTED
            Query = "PROC_DIRECTPOSTING_ENSOFFUS";
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            OracleParameter[] param = new OracleParameter[3];
            param[0] = new OracleParameter("P_Settlementfromdate", frmdate);
            param[1] = new OracleParameter("P_Settlementtodate", todate);
            param[2] = new OracleParameter("P_DETAILSOUT", OracleType.Cursor, 7000);
            param[2].Size = 255;
            param[2].Direction = ParameterDirection.Output;
            DAL.ReturnDataTable(Query, CommandType.StoredProcedure, dt, param);
            return dt;
        }
        public DataTable ENSONUS(string frmdate, string todate)
        {
            DataTable dt = new DataTable();
            //PROC_DIRECTPOSTING_LOCALREFUND
            //PROC_DIRECTPOSTING_NOTDEDUCTED
            Query = "PROC_DIRECTPOSTING_ENSONUS";
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            OracleParameter[] param = new OracleParameter[3];
            param[0] = new OracleParameter("P_Settlementfromdate", frmdate);
            param[1] = new OracleParameter("P_Settlementtodate", todate);
            param[2] = new OracleParameter("P_DETAILSOUT", OracleType.Cursor, 7000);
            param[2].Size = 255;
            param[2].Direction = ParameterDirection.Output;
            DAL.ReturnDataTable(Query, CommandType.StoredProcedure, dt, param);
            return dt;
        }
        public DataTable ENSOFFUSTKT(string frmdate, string todate, string txntype)
        {
            DataTable dt = new DataTable();
            //PROC_DIRECTPOSTING_TICKET_PR
            //PROC_DIRECTPOSTING_TICKET_FE
            Query = "PROC_DIRECTPOSTING_ENSOFFUSTKT";
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            OracleParameter[] param = new OracleParameter[4];
            param[0] = new OracleParameter("P_Settlementfromdate", frmdate);
            param[1] = new OracleParameter("P_Settlementtodate", todate);
            param[2] = new OracleParameter("P_txntype", txntype);
            param[3] = new OracleParameter("P_DETAILSOUT", OracleType.Cursor, 7000);
            param[3].Size = 255;
            param[3].Direction = ParameterDirection.Output;
            DAL.ReturnDataTable(Query, CommandType.StoredProcedure, dt, param);
            return dt;
        }
        public DataTable GetTxndetails(string frmdate, string todate, string networkname)
        {
            DataTable dt = new DataTable();
            //PROC_DIRECTPOSTING_TICKET_PR
            //PROC_DIRECTPOSTING_TICKET_FE
            Query = "PROC_DIRECTPOSTING_TICKET_PR";
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            OracleParameter[] param = new OracleParameter[4];
            param[0] = new OracleParameter("P_Settlementfromdate", frmdate);
            param[1] = new OracleParameter("P_Settlementtodate", todate);
            param[2] = new OracleParameter("P_Networkname", networkname);
            param[3] = new OracleParameter("P_DETAILSOUT", OracleType.Cursor, 7000);
            param[3].Size = 255;
            param[3].Direction = ParameterDirection.Output;
            DAL.ReturnDataTable(Query, CommandType.StoredProcedure, dt, param);
            return dt;
        }
        public DataTable GetTxndetailsFee(string frmdate, string todate, string networkname)
        {
            DataTable dt = new DataTable();
            //PROC_DIRECTPOSTING_TICKET_PR
            //PROC_DIRECTPOSTING_TICKET_FE
            Query = "PROC_DIRECTPOSTING_TICKET_FE";
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            OracleParameter[] param = new OracleParameter[4];
            param[0] = new OracleParameter("P_Settlementfromdate", frmdate);
            param[1] = new OracleParameter("P_Settlementtodate", todate);
            param[2] = new OracleParameter("P_Networkname", networkname);
            param[3] = new OracleParameter("P_DETAILSOUT", OracleType.Cursor, 7000);
            param[3].Size = 255;
            param[3].Direction = ParameterDirection.Output;
            DAL.ReturnDataTable(Query, CommandType.StoredProcedure, dt, param);
            return dt;
        }
        public DataTable GetTxndetailscomm(string frmdate, string todate, string networkname)
        {
            DataTable dt = new DataTable();
            //PROC_DIRECTPOSTING_TICKET_PR
            //PROC_DIRECTPOSTING_TICKET_FE
            Query = "PROC_DIRECTPOSTING_TICKET_CO";
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            OracleParameter[] param = new OracleParameter[4];
            param[0] = new OracleParameter("P_Settlementfromdate", frmdate);
            param[1] = new OracleParameter("P_Settlementtodate", todate);
            param[2] = new OracleParameter("P_Networkname", networkname);
            param[3] = new OracleParameter("P_DETAILSOUT", OracleType.Cursor, 7000);
            param[3].Size = 255;
            param[3].Direction = ParameterDirection.Output;
            DAL.ReturnDataTable(Query, CommandType.StoredProcedure, dt, param);
            return dt;
        }
        public DataTable GetTxndetailsCHEQUE(string frmdate, string todate)
        {
            DataTable dt = new DataTable();
            //PROC_DIRECTPOSTING_TICKET_PR
            //PROC_DIRECTPOSTING_TICKET_FE
            Query = "PROC_DIRECT_CHEQUE";
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            OracleParameter[] param = new OracleParameter[3];
            param[0] = new OracleParameter("P_Settlementfromdate", frmdate);
            param[1] = new OracleParameter("P_Settlementtodate", todate);
            param[2] = new OracleParameter("P_DETAILSOUT", OracleType.Cursor, 7000);
            param[2].Size = 255;
            param[2].Direction = ParameterDirection.Output;
            DAL.ReturnDataTable(Query, CommandType.StoredProcedure, dt, param);
            return dt;
        }
        public DataTable GetTxndetailsPOS(string frmdate, string todate, string networkname)
        {
            DataTable dt = new DataTable();
            //PROC_DIRECTPOSTING_TICKET_PR
            //PROC_DIRECTPOSTING_TICKET_FE
            Query = "PROC_DIRECT_TICKET_POSPR";
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            OracleParameter[] param = new OracleParameter[4];
            param[0] = new OracleParameter("P_Settlementfromdate", frmdate);
            param[1] = new OracleParameter("P_Settlementtodate", todate);
            param[2] = new OracleParameter("P_Networkname", networkname);
            param[3] = new OracleParameter("P_DETAILSOUT", OracleType.Cursor, 7000);
            param[3].Size = 255;
            param[3].Direction = ParameterDirection.Output;
            DAL.ReturnDataTable(Query, CommandType.StoredProcedure, dt, param);
            return dt;
        }
        public DataTable GetTxndetailsPOSFee(string frmdate, string todate, string networkname)
        {
            DataTable dt = new DataTable();
            //PROC_DIRECTPOSTING_TICKET_PR
            //PROC_DIRECTPOSTING_TICKET_FE
            Query = "PROC_DIRECT_TICKET_POSFE";
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            OracleParameter[] param = new OracleParameter[4];
            param[0] = new OracleParameter("P_Settlementfromdate", frmdate);
            param[1] = new OracleParameter("P_Settlementtodate", todate);
            param[2] = new OracleParameter("P_Networkname", networkname);
            param[3] = new OracleParameter("P_DETAILSOUT", OracleType.Cursor, 7000);
            param[3].Size = 255;
            param[3].Direction = ParameterDirection.Output;
            DAL.ReturnDataTable(Query, CommandType.StoredProcedure, dt, param);
            return dt;
        }
        public DataTable GetTxndetailsPOScomm(string frmdate, string todate, string networkname)
        {
            DataTable dt = new DataTable();
            //PROC_DIRECTPOSTING_TICKET_PR
            //PROC_DIRECTPOSTING_TICKET_FE
            Query = "PROC_DIRECT_TICKET_POSCO";
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            OracleParameter[] param = new OracleParameter[4];
            param[0] = new OracleParameter("P_Settlementfromdate", frmdate);
            param[1] = new OracleParameter("P_Settlementtodate", todate);
            param[2] = new OracleParameter("P_Networkname", networkname);
            param[3] = new OracleParameter("P_DETAILSOUT", OracleType.Cursor, 7000);
            param[3].Size = 255;
            param[3].Direction = ParameterDirection.Output;
            DAL.ReturnDataTable(Query, CommandType.StoredProcedure, dt, param);
            return dt;
        }
        public DataTable GetTxndetailsPOScharge(string frmdate, string todate, string networkname)
        {
            DataTable dt = new DataTable();
            //PROC_DIRECTPOSTING_TICKET_PR
            //PROC_DIRECTPOSTING_TICKET_FE
            Query = "PROC_DIRECT_TICKET_POSCHARGE";
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            OracleParameter[] param = new OracleParameter[4];
            param[0] = new OracleParameter("P_Settlementfromdate", frmdate);
            param[1] = new OracleParameter("P_Settlementtodate", todate);
            param[2] = new OracleParameter("P_Networkname", networkname);
            param[3] = new OracleParameter("P_DETAILSOUT", OracleType.Cursor, 7000);
            param[3].Size = 255;
            param[3].Direction = ParameterDirection.Output;
            DAL.ReturnDataTable(Query, CommandType.StoredProcedure, dt, param);
            return dt;
        }
        public DataTable GetTxndetailsPOSLOCALPRI(string frmdate, string todate, string networkname)
        {
            DataTable dt = new DataTable();
            //PROC_DIRECTPOSTING_TICKET_PR
            //PROC_DIRECTPOSTING_TICKET_FE
            Query = "PROC_DIRECT_LOCALPOS_PR";
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            OracleParameter[] param = new OracleParameter[4];
            param[0] = new OracleParameter("P_Settlementfromdate", frmdate);
            param[1] = new OracleParameter("P_Settlementtodate", todate);
            param[2] = new OracleParameter("P_Networkname", networkname);
            param[3] = new OracleParameter("P_DETAILSOUT", OracleType.Cursor, 7000);
            param[3].Size = 255;
            param[3].Direction = ParameterDirection.Output;
            DAL.ReturnDataTable(Query, CommandType.StoredProcedure, dt, param);
            return dt;
        }
        public DataTable GetTxndetailsPOSLOCALCOMM(string frmdate, string todate, string networkname)
        {
            DataTable dt = new DataTable();
            //PROC_DIRECTPOSTING_TICKET_PR
            //PROC_DIRECTPOSTING_TICKET_FE
            Query = "PROC_DIRECT_LOCALPOS_COMM";
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            OracleParameter[] param = new OracleParameter[4];
            param[0] = new OracleParameter("P_Settlementfromdate", frmdate);
            param[1] = new OracleParameter("P_Settlementtodate", todate);
            param[2] = new OracleParameter("P_Networkname", networkname);
            param[3] = new OracleParameter("P_DETAILSOUT", OracleType.Cursor, 7000);
            param[3].Size = 255;
            param[3].Direction = ParameterDirection.Output;
            DAL.ReturnDataTable(Query, CommandType.StoredProcedure, dt, param);
            return dt;
        }
        public DataTable GetTxndetailsRetation(string frmdate, string todate, string networkname)
        {
            DataTable dt = new DataTable();
            //PROC_DIRECTPOSTING_TICKET_PR
            //PROC_DIRECTPOSTING_TICKET_FE
            Query = "PROC_DIRECT_RETATION_POS";
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            OracleParameter[] param = new OracleParameter[4];
            param[0] = new OracleParameter("P_Settlementfromdate", frmdate);
            param[1] = new OracleParameter("P_Settlementtodate", todate);
            param[2] = new OracleParameter("P_Networkname", networkname);
            param[3] = new OracleParameter("P_DETAILSOUT", OracleType.Cursor, 7000);
            param[3].Size = 255;
            param[3].Direction = ParameterDirection.Output;
            DAL.ReturnDataTable(Query, CommandType.StoredProcedure, dt, param);
            return dt;
        }
        public DataTable GetTxndetailscashadvance(string frmdate, string todate, string networkname)
        {
            DataTable dt = new DataTable();
            //PROC_DIRECTPOSTING_TICKET_PR
            //PROC_DIRECTPOSTING_TICKET_FE
            Query = "PROC_DIRECT_TICKET_POSCAFE";
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            OracleParameter[] param = new OracleParameter[4];
            param[0] = new OracleParameter("P_Settlementfromdate", frmdate);
            param[1] = new OracleParameter("P_Settlementtodate", todate);
            param[2] = new OracleParameter("P_Networkname", networkname);
            param[3] = new OracleParameter("P_DETAILSOUT", OracleType.Cursor, 7000);
            param[3].Size = 255;
            param[3].Direction = ParameterDirection.Output;
            DAL.ReturnDataTable(Query, CommandType.StoredProcedure, dt, param);
            return dt;
        }
        public DataTable GetTxndetailsdiff(string frmdate, string todate, string networkname, decimal amount, string drcr, string accno)
        {
            DataTable dt = new DataTable();
            //PROC_DIRECTPOSTING_TICKET_PR
            //PROC_DIRECTPOSTING_TICKET_FE
            Query = "PROC_DIRECTPOSTING_TICKET_DIF";
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            OracleParameter[] param = new OracleParameter[7];
            param[0] = new OracleParameter("P_Settlementfromdate", frmdate);
            param[1] = new OracleParameter("P_Settlementtodate", todate);
            param[2] = new OracleParameter("P_Networkname", networkname);
            param[3] = new OracleParameter("P_Amount", amount);
            param[4] = new OracleParameter("P_DR_CR", drcr);
            param[5] = new OracleParameter("P_ACC_NO", accno);
            param[6] = new OracleParameter("P_DETAILSOUT", OracleType.Cursor, 7000);
            param[6].Size = 255;
            param[6].Direction = ParameterDirection.Output;
            DAL.ReturnDataTable(Query, CommandType.StoredProcedure, dt, param);
            return dt;
        }
        public DataTable GetPOSETBREtENTIONTxndetails(string fromdate, string todate, string networkname, string acqiss, string devicetype, string Retation, string TxnType)
        {
            DataTable dt = new DataTable();
            return dt;
        }
        public DataTable GetTxnheader()
        {
            DataTable dt = new DataTable();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string Query = string.Empty;
            Query = "SELECT LPAD(NVL(MAX(SNO)+1,1),3,0) AS BATCH_NO FROM RECON_DIRECTPOSTING_MASTER WHERE upper(TO_CHAR(TO_DATE(SUBSTR(CREATED_DATE,0,6),'DDMMYY'),'DD-MON-YY'))= upper(TO_CHAR(TO_DATE(sysdate,'DD-MM-YY'),'DD-MON-YY'))";
            DAL.ReturnDataTable(Query, CommandType.Text, dt);
            return dt;
        }

        public void GridPopulation(GridView GV, string FINID)
        {
            DataTable dt = new DataTable();
            string Query = string.Empty;
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                //Query = "SELECT * FROM RECON_DIRECT_POSTING ";
                //DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }

            if (dt.Rows.Count > 0)
            {
                GV.DataSource = dt;
                GV.DataBind();
            }
            else
            {
                GV.DataSource = dt;
                GV.DataBind();
            }
        }
        public void exportexcel(DataTable dt)
        {
        }
        protected void grvdirectposting_RowCommand(object sender, GridViewCommandEventArgs e)
        {

            string fileName = string.Empty;
            string fileExtension = string.Empty;
            string Folderdate = string.Empty;
            string FilePath = string.Empty;
            string Fromdate = string.Empty;
            string Todate = string.Empty;
            GridViewRow row;
            if (e.CommandName == "Select")
            {
                row = grvdirectposting.Rows[grvdirectposting.SelectedIndex + 1];
            }
            else
            {
                GridViewRow gvr = (GridViewRow)((Control)e.CommandSource).NamingContainer;
                int rowIndex = gvr.RowIndex;
                row = grvdirectposting.Rows[rowIndex];

            }
            fileName = row.Cells[8].Text;
            string postingno = row.Cells[3].Text;
            Folderdate = Convert.ToDateTime(DateTime.Now).ToString("dd-MMM-yyyy");
            //fileName = grdrow.Cells[0].Text;
            fileExtension = ".XML";
            FilePath = Server.MapPath("Files\\POSTING\\REQUEST\\") + fileName;
            switch (e.CommandName)
            {
                case "DownloadBaseIIFile":
                    {
                        Stream download = null;
                        try
                        {
                            if (File.Exists(FilePath))
                            {
                                Response.Clear();
                                Response.BufferOutput = true;

                                // Set Response.ContentType
                                Response.ContentType = GetContentType(fileExtension);

                                // Append header
                                Response.AppendHeader("Content-Disposition", "attachment; filename=" + fileName);

                                // Write the file to the Response
                                const int bufferLength = 10000;
                                byte[] buffer = new Byte[bufferLength];
                                int length = 0;

                                FileStream fileStream = new FileStream(FilePath, FileMode.Open, FileAccess.Read);

                                download = fileStream;

                                do
                                {
                                    if (Response.IsClientConnected)
                                    {
                                        length = download.Read(buffer, 0, bufferLength);
                                        Response.OutputStream.Write(buffer, 0, length);
                                        buffer = new Byte[bufferLength];
                                    }
                                    else
                                    {
                                        length = -1;
                                    }
                                }
                                while (length > 0);

                                Response.Flush();
                                Response.End();
                            }
                            else
                            {

                                download = null;

                            }
                        }
                        finally
                        {
                            if (download != null)
                            {

                                download.Close();

                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Requested Files are not Found!!')", true);
                            }
                        }
                    }
                    break;
                case "Delete":
                    {
                        Delete(postingno, fileName);
                        Deletetxndetails(postingno, fileName);
                        lblMsg.Text = " file deleted Sucessfully    " + fileName;
                        GridPopulation(grvdirectposting, "F2");
                    }
                    break;
                case "DownloadExcelIFile":
                    {
                        char quates = '\'';
                        Response.ClearContent();
                        Response.Buffer = true;
                        DataTable dt = new DataTable();
                        Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "\"" + "ExportTranscation_" + fileName + ".xls" + "\""));
                        Response.ContentType = "application/ms-excel";
                        dt = GetTXNDETAILS(postingno, fileName);
                        string str = string.Empty;
                        string result = string.Empty;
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
                    break;
            }
        }
        public void Deletetxndetails(string postingno, string filename)
        {
            string Qry = string.Empty;
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Qry = "delete from  RECON_DIRECT_TXNDETAILS   WHERE POSTING_ID='" + postingno + "' and FILE_NAME ='" + filename + "'";
            DAL.ExecuteDML(Qry, CommandType.Text);
        }
        protected void grvdirectposting_OnRowDataBound(object sender, GridViewRowEventArgs e)
        {
            lblMsg.Text = "";
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                GridViewRow row = e.Row;

                LinkButton lbldelete = row.FindControl("lnkDelete") as LinkButton;
                string str = null;
                string status = null;
                str = e.Row.Cells[13].Text;
                status = e.Row.Cells[14].Text;
                if (str.Contains("A") == true && status.Contains("2Successfully"))
                {
                    lbldelete.Visible = false;
                }
                else
                {
                    lbldelete.Visible = true;
                }

            }

        }
        protected void lbldelete_Click(object sender, EventArgs e)
        {
            lblMsg.Text = "";
            LinkButton lnkbtn = sender as LinkButton;
            //getting particular row linkbutton
            GridViewRow gvrow = lnkbtn.NamingContainer as GridViewRow;
            //getting userid of particular row
            string userid = grvdirectposting.DataKeys[gvrow.RowIndex].Value.ToString();
            // Delete(userid);
            GridPopulation(grvdirectposting, Session["FinId"].ToString());
            lblMsg.Text = "Direct Posting Deleted Sucessfully";
        }
        public void Delete(string postingno, string filename)
        {
            string Qry = string.Empty;
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Qry = "DELETE FROM RECON_DIRECT_POSTING  WHERE POSTING_ID='" + postingno + "' and FILE_NAME ='" + filename + "'";
            DAL.ExecuteDML(Qry, CommandType.Text);
        }
        public void clear()
        {
            txtfromdate.Text = "";
            Txttodate.Text = "";
            dropacqiss.SelectedValue = "0";
            Dropdevicetype.SelectedValue = "0";
            Dropnetwork.SelectedValue = "0";
            ddlFinName.SelectedValue = "0";
            Dropdevicetype.SelectedValue = "0";
            ddltxntype.SelectedValue = "0";
            txtinstno.Text = "";
            txtpostnum.Text = DateTime.Now.ToString("ddMMyyHHmmss");
            Gridtxn.Visible = false;
        }
        public int CheckTranscation(string fromdate, string todate, string devicetype, string network, string txntype)
        {
            DataTable dt = new DataTable();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string Query = string.Empty;
            int result;
            Query = "SELECT COUNT(1) FROM RECON_DIRECT_POSTING WHERE POST_FRM_DATE='" + fromdate + "' AND POST_TO_DATE='" + todate + "' AND NETWORK_NAME='" + network + "' AND DEVICE_TYPE='" + devicetype + "' AND TXN_TYPE='" + txntype + "'";
            result = Convert.ToInt32(DAL.ReturnScalar(Query, CommandType.Text));
            return result;
        }
        private int randomnumber(int min, int max)
        {
            Random rnum = new Random();
            return rnum.Next(min, max);
        }
        public void XMML(DataTable dt, string TXNTYPE)
        {
            try
            {
                if (dt.Rows.Count > 1)
                {
                    //STR0063727
                    //STR0000005
                    Write("123456");
                    txntypee = TXNTYPE;
                    DataTable Txndetaildiff = new DataTable();
                    Msgid = randomnumber(0, 10000000).ToString();
                    string Batchno = randomnumber(0, 1000).ToString().PadLeft(3, '0');
                    Batchno = "r" + Batchno;
                    string SNO;

                    int sequenceNumber = 1;
                    string valuedate = System.DateTime.Today.ToString("yyyy-MM-dd");
                    Msgid = "STR" + Msgid;

                    string INSTRUMENT_NO, TXN_CODE, ADDL_TEXT;
                    INSTRUMENT_NO = txtinstno.Text;
                    TXN_CODE = "";
                    string aaa = "0";
                    if (TXNTYPE == "RETATION")
                    {
                        // DRAmount = dt.Compute("sum(LCY_AMOUNT)", "DR_CR='D' and ADDL_TEXT not in ( 'DIFF') ").ToString();
                        // CRAmount = dt.Compute("sum(LCY_AMOUNT)", "DR_CR='C' and ADDL_TEXT not in ( 'DIFF') ").ToString();
                        DRAmount = dt.Compute("sum(LCY_AMOUNT)", "DR_CR='D'").ToString();
                        CRAmount = dt.Compute("sum(LCY_AMOUNT)", "DR_CR='C'").ToString();
                    }
                    else
                    {
                        DRAmount = dt.Compute("sum(AMOUNT)", "DR_CR='D' ").ToString();
                        CRAmount = dt.Compute("sum(AMOUNT)", "DR_CR='C' ").ToString();
                        //DRAmount = dt.Compute("sum(AMOUNT)", "DR_CR='D' and ADDL_TEXT not in ( 'DIFF')").ToString();
                        //CRAmount = dt.Compute("sum(AMOUNT)", "DR_CR='C' and ADDL_TEXT not in ( 'DIFF')").ToString();
                    }


                    if (Dropnetwork.SelectedItem.Text == "LOCALREFUND" || Dropnetwork.SelectedItem.Text == "LOCALNOTDEDUCTED" || Dropnetwork.SelectedItem.Text == "ENSRVSLTICKET" || Dropnetwork.SelectedItem.Text == "ENSCHARGEBACK")
                    {
                    }

                    else if (Dropdevicetype.SelectedItem.Text == "CHEQUE" || Dropnetwork.SelectedItem.Text == "ENSONUS" || Dropnetwork.SelectedItem.Text == "ENSOFFUS")
                    {
                        DRAmount = CRAmount;
                    }
                    else
                    {


                        //if (Dropdevicetype.SelectedItem.Text == "POS" && TXNTYPE == "RETATION")
                        // {
                        //DRAmount = CRAmount;

                        foreach (DataRow dr in dt.Rows) // search whole table
                        {
                            if (ddltxntype.SelectedItem.Text == "FEE" || ddltxntype.SelectedItem.Text == "CHARGE")
                            {
                                CRAmount = DRAmount;
                                if (dr["DR_CR"].ToString() == "C" && dr["ADDL_TEXT"].ToString() != "DIFF") // if id==2
                                {
                                    dr["AMOUNT"] = CRAmount;
                                    dr["LCY_AMOUNT"] = CRAmount;
                                    break;
                                }

                            }
                            else if (ddltxntype.SelectedItem.Text != "FEE")
                            {
                                DRAmount = CRAmount;
                                if (dr["DR_CR"].ToString() == "D" && dr["ADDL_TEXT"].ToString() != "DIFF") // if id==2
                                {
                                    dr["AMOUNT"] = DRAmount;
                                    dr["LCY_AMOUNT"] = DRAmount;
                                    break;
                                }

                            }

                            //if (dr["DR_CR"].ToString() == "D" && dr["ADDL_TEXT"].ToString() == "DIFF") // if id==2
                            //{
                            //    dr["AMOUNT"] = DRAmount;
                            //    dr["LCY_AMOUNT"] = DRAmount;
                            //    break;
                            //}
                            //if (dr["DR_CR"].ToString() == "C" && dr["ADDL_TEXT"].ToString() == "DIFF") // if id==2
                            //{
                            //    dr["AMOUNT"] = DRAmount;
                            //    dr["LCY_AMOUNT"] = DRAmount;
                            //    break;
                            //}

                        }
                    }


                    //}

                    //Write("12345678" );
                    //diff = Convert.ToDecimal(DRAmount) - Convert.ToDecimal(CRAmount);
                    ////DRAmount = CRAmount;
                    //Write("456546456");
                    //if (Convert.ToDecimal(CRAmount) > Convert.ToDecimal(DRAmount))
                    //{
                    //    drcrflag = "D";
                    //}
                    //else if (Convert.ToDecimal(DRAmount) > Convert.ToDecimal(CRAmount))
                    //{
                    //    drcrflag = "C";
                    //}
                    //if (DRAmount == CRAmount)
                    //{
                    //    balancing = "Y";
                    //}
                    //else
                    //{
                    //    Txndetaildiff = GetTxndetailsdiff(txtfromdate.Text, Txttodate.Text, Dropnetwork.SelectedItem.Text, diff, drcrflag);
                    //    // XMML(Txndetaildiff);

                    //}
                    //decimal totalamount;
                    //if (drcrflag == "D")
                    //{
                    //    totalamount = Convert.ToDecimal(DRAmount) + (Math.Abs(diff));
                    //    DRAmount = totalamount.ToString();
                    //}
                    //if (drcrflag == "C")
                    //{
                    //    totalamount = Convert.ToDecimal(CRAmount) + (Math.Abs(diff));
                    //    CRAmount = totalamount.ToString();
                    //}
                    //Server.MapPath("Files\\POSTING\\REQUEST\\") 
                    //  XmlTextWriter xmlwriter = new XmlTextWriter(@"C:\MailSent\Logger\" + Msgid + "_" + TXNTYPE + "_" + Dropnetwork.SelectedItem.Text + ".XML", Encoding.UTF8);
                    //XmlTextWriter xmlwriter = new XmlTextWriter(HttpContext.Current.Request.PhysicalApplicationPath + "Files\\POSTING\\REQUEST\\" + Msgid + "_" + TXNTYPE + "_" + Dropnetwork.SelectedItem.Text + ".XML", Encoding.UTF8);
                    Write("6864545313");
                    XmlTextWriter xmlwriter = new XmlTextWriter(Server.MapPath("Files\\POSTING\\REQUEST\\") + Msgid + "_" + TXNTYPE + "_" + Dropnetwork.SelectedItem.Text + ".XML", Encoding.UTF8);
                    Write("1236+56516515145678");
                    xmlwriter.Formatting = Formatting.Indented;

                    xmlwriter.WriteStartDocument();



                    // xmlwriter.WriteComment("Programmatically writing XML");
                    string str = "\"How to add doublequotes\"";
                    string aaaaa = str;
                    string Text1 = @"""http://www.w3.org/2001/XMLSchema-instance""";
                    Text1 = Text1.Replace("\\", "").Replace("\"", "");
                    string Text2 = @"""http://www.w3.org/2001/XMLSchema""";
                    Text2 = Text2.Replace("\\", "").Replace("\"", "");
                    string header = @"""http://schemas.xmlsoap.org/soap/envelope/""";
                    header = header.Replace("\\", "").Replace("\"", "");
                    string Text3 = @"""http://fcubs.ofss.com/service/FCUBSDEService""";
                    Text3 = Text3.Replace("\\", "").Replace("\"", "");
                    string Text5 = @"""http://fcubs.ofss.com/service/FCUBSDEService""";
                    Text5 = Text5.Replace("\\", "").Replace("\"", "");
                    string text4 = "ns1:FCUBS_HEADER";
                    xmlwriter.WriteStartElement("soap:Envelope");
                    xmlwriter.WriteAttributeString("xmlns:soap", header);

                    xmlwriter.WriteStartElement("soap:Body");

                    xmlwriter.WriteStartElement("ns1:CREATEMJRNLBOOK_FSFS_REQ");
                    xmlwriter.WriteAttributeString("xmlns:ns1", Text3);

                    //xmlwriter.WriteStartElement("CREATEMJRNLBOOK_FSFS_REQ");
                    //xmlwriter.WriteAttributeString("xmlns:xsi", Text1);
                    //xmlwriter.WriteAttributeString("xmlns:xsd", Text2);          
                    xmlwriter.WriteStartElement(text4);

                    // xmlwriter.WriteAttributeString("xmlns=", Text3);
                    xmlwriter.WriteElementString("ns1:SOURCE", "STARRECON");
                    xmlwriter.WriteElementString("ns1:UBSCOMP", "FCUBS");
                    xmlwriter.WriteElementString("ns1:MSGID", Msgid);
                    xmlwriter.WriteElementString("ns1:CORRELID", Msgid);
                    xmlwriter.WriteElementString("ns1:USERID", "STARRECONN");
                    if (Dropdevicetype.SelectedItem.Text != "CHEQUE")
                    {
                        xmlwriter.WriteElementString("ns1:BRANCH", "040");
                    }
                    else if (Dropdevicetype.SelectedItem.Text == "CHEQUE")
                    {
                        xmlwriter.WriteElementString("ns1:BRANCH", "000");
                    }
                    xmlwriter.WriteElementString("ns1:MODULEID", "DE");
                    xmlwriter.WriteElementString("ns1:SERVICE", "FCUBSDEService");
                    xmlwriter.WriteElementString("ns1:OPERATION", "CreateMjrnlbook");
                    xmlwriter.WriteElementString("ns1:SOURCE_OPERATION", "CreateMjrnlbook");
                    xmlwriter.WriteElementString("ns1:MSGSTAT", "SUCCESS");
                    xmlwriter.WriteEndElement();
                    xmlwriter.WriteStartElement("ns1:FCUBS_BODY");
                    // xmlwriter.WriteAttributeString("xmlns=", Text5);
                    xmlwriter.WriteStartElement("ns1:Detbs-Jrnl-Txn-Master-Full");
                    xmlwriter.WriteElementString("ns1:BATCH_NO", Batchno);
                    xmlwriter.WriteElementString("ns1:CURR_NO", "1");
                    xmlwriter.WriteElementString("ns1:VALUE_DATE", valuedate);
                    if (Dropdevicetype.SelectedItem.Text != "CHEQUE")
                    {
                        xmlwriter.WriteElementString("ns1:BRANCH_CODE", "040");
                    }
                    else if (Dropdevicetype.SelectedItem.Text == "CHEQUE")
                    {
                        xmlwriter.WriteElementString("ns1:BRANCH_CODE", "000");
                    }

                    xmlwriter.WriteElementString("ns1:CCY", "ETB");
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {

                        //======================INSTUMENT RANDOM NUMBER===========================

                        if (aaa == "0")
                        {
                            Random generator = new Random();
                            string iddd = generator.Next(1, 10000).ToString("D4");
                            id123 = Convert.ToInt32(iddd);
                        }
                        aaa = "1";
                        INSTRUMENT_NO = string.Empty;
                        INSTRUMENT_NO = "";
                        Write("BEFORE" + INSTRUMENT_NO);
                        //int NoDigits = 5;
                        //Random rnd = new Random();
                        //INSTRUMENT_NO = rnd.Next((int)Math.Pow(10, (NoDigits - 1)), (int)Math.Pow(10, NoDigits) - 1).ToString();
                        //INSTRUMENT_NO = INSTRUMENT_NO + 1;

                        INSTRUMENT_NO = string.Format("{0}", id123.ToString().PadLeft(5, '0'));
                        id123 = id123 + 1;
                        Write("AFTER" + INSTRUMENT_NO);
                        //===================================================================
                        if (dt.Rows[i]["DR_CR"].ToString() == "D")
                        {
                            TXN_CODE = "012";
                        }
                        if (dt.Rows[i]["DR_CR"].ToString() == "C")
                        {
                            TXN_CODE = "013";
                        }

                        xmlwriter.WriteStartElement("ns1:Detbs-Jrnl-Txn-Detail");
                        // xmlwriter.WriteElementString("ns1:SERIAL_NO", dt.Rows[i]["SNO"].ToString());

                        // string id = string.Format("{0}", sequenceNumber.ToString().PadLeft(5, '0'));
                        string id = sequenceNumber.ToString();
                        sequenceNumber = sequenceNumber + 1;
                        xmlwriter.WriteElementString("ns1:SERIAL_NO", id);
                        xmlwriter.WriteElementString("ns1:DR_CR", dt.Rows[i]["DR_CR"].ToString());
                        xmlwriter.WriteElementString("ns1:BRANCH_CODE", dt.Rows[i]["BR_CODE"].ToString());
                        xmlwriter.WriteElementString("ns1:ACORGL", dt.Rows[i]["ACORGL"].ToString());
                        xmlwriter.WriteElementString("ns1:ACCOUNT", dt.Rows[i]["ACCOUNT"].ToString());
                        xmlwriter.WriteElementString("ns1:CCY", dt.Rows[i]["CCY"].ToString());
                        xmlwriter.WriteElementString("ns1:AMOUNT", dt.Rows[i]["AMOUNT"].ToString());
                        //150500001
                        if (dt.Rows[i]["ACCOUNT"].ToString() == "150500001" || dt.Rows[i]["ACCOUNT"].ToString() == "150500002")
                        {
                            xmlwriter.WriteElementString("ns1:INSTRUMENT_NO", INSTRUMENT_NO);
                        }
                        else if (Dropnetwork.SelectedItem.Text == "ENSRVSLTICKET")
                        {
                            if (dt.Rows[i]["DR_CR"].ToString() == "D")
                            {
                                xmlwriter.WriteElementString("ns1:INSTRUMENT_NO", INSTRUMENT_NO);
                            }
                        }
                        else
                        {
                            INSTRUMENT_NO = dt.Rows[i]["INSTRUMENT_NO"].ToString();
                            xmlwriter.WriteElementString("ns1:INSTRUMENT_NO", INSTRUMENT_NO);
                        }
                        xmlwriter.WriteElementString("ns1:TXN_CODE", TXN_CODE);
                        xmlwriter.WriteElementString("ns1:LCY_AMOUNT", dt.Rows[i]["LCY_AMOUNT"].ToString());
                        if (txtaddltext.Text == "")
                        {
                            ADDL_TEXT = dt.Rows[i]["ADDL_TEXT"].ToString();
                            xmlwriter.WriteElementString("ns1:ADDL_TEXT", dt.Rows[i]["ADDL_TEXT"].ToString());
                        }
                        else
                        {
                            ADDL_TEXT = txtaddltext.Text.ToString();
                            xmlwriter.WriteElementString("ns1:ADDL_TEXT", txtaddltext.Text.ToString());
                        }
                        if (dt.Rows[i]["ACORGL"].ToString() == "A")
                        {
                            xmlwriter.WriteElementString("ns1:CUSTOMER", dt.Rows[i]["CUSTOMER"].ToString());
                        }
                        xmlwriter.WriteElementString("ns1:EXCH_RATE", dt.Rows[i]["EXCH_RATE"].ToString());
                        xmlwriter.WriteEndElement();

                        //=======================INSERT SCRIPT========================================
                        string Filename = Msgid + "_" + TXNTYPE + "_" + Dropnetwork.SelectedItem.Text + ".XML";
                        string Qry = string.Empty;
                        OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                        Qry = "INSERT INTO RECON_DIRECT_TXNDETAILS (  FIN_ID,POSTING_ID,FILE_NAME,SNO,DR_CR,BR_CODE,ACORGL,ACCOUNT,CCY,AMOUNT,INSTRUMENT_NO,TXN_CODE,LCY_AMOUNT,ADDL_TEXT,CUSTOMER,EXCH_RATE)";
                        Qry = Qry + "VALUES('F2','" + txtpostnum.Text + "','" + Filename + "','" + id + "','" + dt.Rows[i]["DR_CR"].ToString() + "','" + dt.Rows[i]["BR_CODE"].ToString() + "','" + dt.Rows[i]["ACORGL"].ToString() + "','" + dt.Rows[i]["ACCOUNT"].ToString() + "','" + dt.Rows[i]["CCY"].ToString() + "','" + dt.Rows[i]["AMOUNT"].ToString() + "','" + INSTRUMENT_NO + "','" + TXN_CODE + "','" + dt.Rows[i]["LCY_AMOUNT"].ToString() + "','" + ADDL_TEXT + "','" + dt.Rows[i]["CUSTOMER"].ToString() + "','" + dt.Rows[i]["EXCH_RATE"].ToString() + "')";
                        DAL.ExecuteDML(Qry, CommandType.Text);
                        //===============================================================
                        if (Dropnetwork.SelectedItem.Text == "LOCALREFUND" || Dropnetwork.SelectedItem.Text == "LOCALNOTDEDUCTED" || Dropnetwork.SelectedItem.Text == "ENSRVSLTICKET" || Dropnetwork.SelectedItem.Text == "ENSCHARGEBACK")
                        {
                            string Qry1 = string.Empty;
                            Qry1 = "UPDATE RECON_DIRECT_TXNDETAILS_TEMP SET TXN_STATUS='Y' WHERE POSTING_ID='" + txtpostnum.Text + "' AND USER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "' AND SNO='" + dt.Rows[i]["SNO"].ToString() + "' ";
                            DAL.ExecuteDML(Qry1, CommandType.Text);
                        }
                        else
                        {
                            if (Dropnetwork.SelectedItem.Text == "ENSONUS" || Dropnetwork.SelectedItem.Text == "ENSOFFUS" || Dropdevicetype.SelectedItem.Text == "CHEQUE")
                            {
                                string Qry1 = string.Empty;
                                Qry1 = "UPDATE RECON_DIRECT_TXNDETAILS_TEMP SET TXN_STATUS='Y' WHERE POSTING_ID='" + txtpostnum.Text + "' AND USER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "' AND SNO='" + dt.Rows[i]["SNO"].ToString() + "' ";
                                DAL.ExecuteDML(Qry1, CommandType.Text);
                            }
                            else if (ddltxntype.SelectedItem.Text == "FEE" || ddltxntype.SelectedItem.Text == "CHARGE")
                            {
                                if (dt.Rows[i]["DR_CR"].ToString() != "C")
                                {
                                    string Qry1 = string.Empty;
                                    Qry1 = "UPDATE RECON_DIRECT_TXNDETAILS_TEMP SET TXN_STATUS='Y' WHERE POSTING_ID='" + txtpostnum.Text + "' AND USER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "' AND SNO='" + dt.Rows[i]["SNO"].ToString() + "' ";
                                    DAL.ExecuteDML(Qry1, CommandType.Text);
                                }
                            }
                            else if (ddltxntype.SelectedItem.Text != "FEE")
                            {
                                if (dt.Rows[i]["DR_CR"].ToString() != "D")
                                {
                                    string Qry1 = string.Empty;
                                    Qry1 = "UPDATE RECON_DIRECT_TXNDETAILS_TEMP SET TXN_STATUS='Y' WHERE POSTING_ID='" + txtpostnum.Text + "' AND USER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "' AND SNO='" + dt.Rows[i]["SNO"].ToString() + "' ";
                                    DAL.ExecuteDML(Qry1, CommandType.Text);
                                }
                            }

                        }
                    }
                    xmlwriter.WriteStartElement("ns1:Devws-Batch-Master");
                    xmlwriter.WriteElementString("ns1:BATCH_NUMBER", Batchno);
                    xmlwriter.WriteElementString("ns1:DESCRIPTION", Batchno);
                    xmlwriter.WriteElementString("ns1:DEBIT", DRAmount);
                    xmlwriter.WriteElementString("ns1:CREDIT", CRAmount);
                    xmlwriter.WriteElementString("ns1:BALANCING", "Y");
                    xmlwriter.WriteEndElement();
                    xmlwriter.WriteEndElement();
                    xmlwriter.WriteEndElement();
                    xmlwriter.WriteEndElement();
                    xmlwriter.WriteEndElement();
                    xmlwriter.WriteEndDocument();
                    xmlwriter.Flush();
                    xmlwriter.Close();
                    txtinstno.Text = "";
                    //SendDataUsingHttps();
                    Insertmaster();
                    GettemptxnDetails();
                    GettemptxnDetailsDIFF();

                }
            }
            catch (Exception ex)
            {
                ex.ToString();
                Write(ex.ToString());
            }

        }
        public void httprequest()
        {
            WebRequest req = null;
            WebResponse rsp = null;
            try
            {
                //string fileName = Server.MapPath("~\\HotelValuedAvailRQ.xml");
                string fileName = @"C:\MailSent\Logger\REQUEST.xml";
                // string uri = "http://172.30.1.29:7005/ws_utc/?wsdlUrl=http://172.30.1.29:7005/FCUBSDEService/FCUBSDEService?wsdl";
                string uri = "http://172.30.1.29:7005/FCUBSDEService/FCUBSDEService?xsd=1";
                req = WebRequest.Create(uri);
                //req.Proxy = WebProxy.GetDefaultProxy(); // Enable if using proxy
                req.Method = "POST";        // Post method
                req.ContentType = "text/xml";     // content type
                // Wrap the request stream with a text-based writer
                StreamWriter writer = new StreamWriter(req.GetRequestStream());
                // Write the XML text into the stream
                writer.WriteLine(this.GetTextFromXMLFile(fileName));
                writer.Close();
                // Send the data to the webserver
                rsp = (HttpWebResponse)req.GetResponse();
                // rsp = req.GetResponse(); //I am getting error over here
                StreamReader sr = new StreamReader(rsp.GetResponseStream());
                string result = sr.ReadToEnd();
                sr.Close();
                Write(result);
                // Response.Write(result);

            }
            catch (WebException webEx)
            {
                Write("webEx  " + webEx.ToString());
                // Response.Write(webEx.Message.ToString());
                // Response.Write(webEx.StackTrace.ToString());
            }
            catch (Exception ex)
            {
                Write("ex  " + ex.ToString());
                // Response.Write(ex.Message.ToString());
                // Response.Write(ex.StackTrace.ToString());
            }
            finally
            {
                if (req != null) req.GetRequestStream().Close();
                if (rsp != null) rsp.GetResponseStream().Close();
            }
        }
        public void Insertmaster()
        {
            string filename1 = Msgid + "_" + txntypee + "_" + Dropnetwork.SelectedItem.Text + ".XML";
            string Qry = string.Empty;
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Qry = "INSERT INTO RECON_DIRECT_POSTING (FIN_ID,POSTING_ID,POST_FRM_DATE,POST_TO_DATE,POST_GENERATE_DATE,FILE_NAME,NETWORK_NAME,DEVICE_TYPE,DEBIT_AMOUNT,CREDIT_AMOUNT,STATUS,ERROR_STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,TXN_TYPE)";
            Qry = Qry + "VALUES('F2','" + txtpostnum.Text + "','" + txtfromdate.Text + "','" + Txttodate.Text + "','" + DateTime.Now.ToString("dd-MMM-yy") + "','" + filename1 + "','" + Dropnetwork.SelectedItem.Text + "','" + Dropdevicetype.SelectedItem.Text + "','" + DRAmount + "','" + CRAmount + "','P','-','" + HttpContext.Current.Session["UserName"].ToString() + "','','" + DateTime.Now.ToString("dd-MMM-yy") + "','" + ddltxntype.SelectedItem.Text + "')";
            DAL.ExecuteDML(Qry, CommandType.Text);
        }
        public void Write(string messgeText)
        {
            string LogPath = @"C:\MailSent\Logger\LogFile.txt";
            using (StreamWriter w = File.AppendText(LogPath))
            {
                w.WriteLine("{0} {1} : {2} ", DateTime.Now.ToLongTimeString(), DateTime.Now.ToLongDateString(), messgeText);
                w.Flush();
                w.Close();
            }
        }
        private string GetTextFromXMLFile(string file)
        {
            StreamReader reader = new StreamReader(file);
            string ret = reader.ReadToEnd();
            reader.Close();
            return ret;
        }
        private string GetContentType(string fileExtension)
        {
            if (string.IsNullOrEmpty(fileExtension))
                return string.Empty;

            string contentType = string.Empty;
            switch (fileExtension)
            {
                case ".htm":
                case ".html":
                    contentType = "text/HTML";
                    break;

                case ".txt":
                    contentType = "text/plain";
                    break;
                case ".XML":
                    contentType = "text/xml";
                    break;
                case ".doc":
                case ".rtf":
                case ".docx":
                    contentType = "Application/msword";
                    break;

                case ".xls":
                case ".xlsx":
                    contentType = "Application/x-msexcel";
                    break;

                case ".jpg":
                case ".jpeg":
                    contentType = "image/jpeg";
                    break;

                case ".gif":
                    contentType = "image/GIF";
                    break;

                case ".pdf":
                    contentType = "application/pdf";
                    break;
            }

            return contentType;
        }
        public void grvdirectposting_RowDeleting(Object sender, GridViewDeleteEventArgs e)
        {

        }
        public DataTable GetTXNDETAILS(string postno, string filename)
        {
            DataTable dt = new DataTable();
            string Query = string.Empty;
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "SELECT * FROM RECON_DIRECT_TXNDETAILS  WHERE POSTING_ID='" + postno + "' and FILE_NAME='" + filename + "'";
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }

            return dt;
        }
    }
}