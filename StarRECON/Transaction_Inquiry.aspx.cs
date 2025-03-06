using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;
using System.Data;

namespace StarRECON
{
    public partial class Transaction_Inquiry : System.Web.UI.Page
    {
        private string ScreenName = "Transaction Inquiry Page";
        BL_Transation_Inquiry objTxn = new BL_Transation_Inquiry();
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
                    //lockTextBoxes();
                    grvTran.Visible = true;

                    btnCancelInt.Attributes.Add("onclick", "return confirm('Do you want to Cancel Bin Details');");


                    lblPAN.Visible = true;
                    lblRRN.Visible = true;
                    lblAuth.Visible = true;
                    lblTerminal.Visible = true;
                    lblTrace.Visible = true;
                    txtPAN.Visible = true;
                    txtRRN.Visible = true;
                    txtAuth.Visible = true;
                    txtTerminal.Visible = true;
                    txtTrace.Visible = true;


                    lblfe.Visible = true;
                    lblbo.Visible = true;
                    txtfe.Visible = true;
                    txtbo.Visible = true;
                    /////GIZEPAY///
                    txtTxnCode.Visible = false;
                    txtExternrefnum.Visible = false;
                    txtInternrefnum.Visible = false;
                    lblTxnCode.Visible = false;
                    lblExternnum.Visible = false;
                    lblInternnum.Visible = false;

                    txtInputter.Visible = false;
                    lblCreditAccount.Visible = false;
                    lblInputter.Visible = false;
                    txtCreditAccount.Visible = false;


                    lbldebitacc.Visible = false;
                    lblcreditref.Visible = false;
                    lbldebitref.Visible = false;
                    txtdebitacc.Visible = false;
                    txtcreditref.Visible = false;
                    txtdebitref.Visible = false;
                    ////p2p
                    lblp2pacc.Visible = false;
                    lblp2pref.Visible = false;
                    txtp2pacc.Visible = false;
                    txtp2pref.Visible = false;


                    ////Inward rtgs
                    lblirtref.Visible = false;
                    lblirtprocess.Visible = false;
                    lblirtrcrdsts.Visible = false;
                    txtirtref.Visible = false;
                    txtirtprocess.Visible = false;
                    txtirtrcrdsts.Visible = false;

                    //Outward rtgs
                    lblortgsref.Visible = false;
                    lblortgsdbtacc.Visible = false;
                    lblortgsdih_id.Visible = false;
                    txtortgsref.Visible = false;
                    txtortgsdbtacc.Visible = false;
                    txtortgsdih_id.Visible = false;


                    //outward cheque
                    lblochqref.Visible = false;
                    lblochqpayacc.Visible = false;
                    lblochqno.Visible = false;
                    lblochqrecacc.Visible = false;
                    txtochqref.Visible = false;
                    txtochqpayacc.Visible = false;
                    txtochqno.Visible = false;
                    txtochqrecacc.Visible = false;


                    //Inward Cheque
                    lblichqref.Visible = false;
                    lblichqpayacc.Visible = false;
                    lblichqrecacc.Visible = false;
                    lblichqno.Visible = false;
                    txtichqref.Visible = false;
                    txtichqpayacc.Visible = false;
                    txtichqrecacc.Visible = false;
                    txtichqno.Visible = false;


                    //Topup
                    lbltopref.Visible = false;
                    lbltopsendmob.Visible = false;
                    lbltoprecmob.Visible = false;
                    txttopref.Visible = false;
                    txttopsendmob.Visible = false;
                    txttoprecmob.Visible = false;


                    //payment
                    lblAuthorize.Visible = false;
                    lblTerLoc.Visible = false;
                    lblMerName.Visible = false;
                    txtAuthorize.Visible = false;
                    txtTerLoc.Visible = false;
                    txtMerName.Visible = false;



                    //Telebirr
                    lblFTRefe.Visible = false;
                    lblTeleRefe.Visible = false;
                    lblPhone.Visible = false;
                    txtTeleRefe.Visible = false;
                    txtFTRefe.Visible = false;
                    txtPhone.Visible = false;

                    //cashgo

                    lblp2pacc.Visible = false;
                    lblp2pref.Visible = false;
                    txtp2pacc.Visible = false;
                    txtp2pref.Visible = false;



                    //dstv
                    lblbankds.Visible = false;
                    lblsmartds.Visible = false;
                    txtbnkrefds.Visible = false;
                    txtsmartds.Visible = false;

                    //wxprx
                    lblrefwx.Visible = false;
                    lblaccwx.Visible = false;
                    txtrefwx.Visible = false;
                    txtaccwx.Visible = false;
                    lblamount.Visible = false;
                    txtamount.Visible = false;


                    objTxn.BindFinancialWithPFinId(ddlFinName, Session["FinID"].ToString(), Session["PFinId"].ToString(), ScreenName, true);
                    //objTxn.GridPopulation(grvBin, Session["FinId"].ToString());
                    objTxn.BindReasonCode(ddlReason, Session["FinId"].ToString(), ScreenName);


                    if (Session["Mode"].ToString() == "C")
                    {
                        //lblReason.Visible = true;
                        //ddlReason.Visible = true;
                        //ddlReason.Enabled = true;
                        //txtRemarks.Enabled = true;
                        //txtRemarks.Visible = true;
                        //lblRemark.Visible = true;
                    }
                    else
                    {
                        lblReason.Visible = false;
                        ddlReason.Visible = false;
                        ddlReason.Enabled = false;
                        txtRemarks.Enabled = false;
                        txtRemarks.Visible = false;
                        lblRemark.Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objTxn.Write("FinDetailConfig:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }



        protected void btnCancel_Click(object sender, EventArgs e)
        {
            clearAll();
            lockTextBoxes();
            Response.Redirect("Recon.aspx", false);
        }

        protected void ddlTxntype_SelectedIndexChanged(object sender, EventArgs e)
        {
            Lblsearch.Visible = true;
            txtSearch.Visible = true;
            lblamount.Visible = false;
            txtamount.Visible = false;
            grvTran.Visible = false;
            if (ddlTxntype.SelectedItem.Value == "1")
            {
                lblPAN.Visible = false;
                lblRRN.Visible = false;
                lblAuth.Visible = false;
                lblTerminal.Visible = false;
                lblTrace.Visible = false;
                txtPAN.Visible = false;
                txtRRN.Visible = false;
                txtAuth.Visible = false;
                txtTerminal.Visible = false;
                txtTrace.Visible = false;



                lblfe.Visible = false;
                lblbo.Visible = false;
                txtfe.Visible = false;
                txtbo.Visible = false;

                /////GIZEPAY///
                txtTxnCode.Visible = true;
                txtExternrefnum.Visible = true;
                txtInternrefnum.Visible = true;
                lblTxnCode.Visible = true;
                lblExternnum.Visible = true;
                lblInternnum.Visible = true;

                txtInputter.Visible = true;
                lblCreditAccount.Visible = true;
                lblInputter.Visible = true;
                txtCreditAccount.Visible = true;

                lbldebitacc.Visible = true;
                lblcreditref.Visible = true;
                lbldebitref.Visible = true;
                txtdebitacc.Visible = true;
                txtcreditref.Visible = true;
                txtdebitref.Visible = true;

                ////p2p
                lblp2pacc.Visible = false;
                lblp2pref.Visible = false;
                txtp2pacc.Visible = false;
                txtp2pref.Visible = false;


                ////Inward rtgs
                lblirtref.Visible = false;
                lblirtprocess.Visible = false;
                lblirtrcrdsts.Visible = false;
                txtirtref.Visible = false;
                txtirtprocess.Visible = false;
                txtirtrcrdsts.Visible = false;


                ////Outward rtgs
                lblortgsref.Visible = false;
                lblortgsdbtacc.Visible = false;
                lblortgsdih_id.Visible = false;
                txtortgsref.Visible = false;
                txtortgsdbtacc.Visible = false;
                txtortgsdih_id.Visible = false;


                //outward cheque
                lblochqref.Visible = false;
                lblochqpayacc.Visible = false;
                lblochqno.Visible = false;
                lblochqrecacc.Visible = false;
                txtochqref.Visible = false;
                txtochqpayacc.Visible = false;
                txtochqno.Visible = false;
                txtochqrecacc.Visible = false;


                //Inward Cheque
                lblichqref.Visible = false;
                lblichqpayacc.Visible = false;
                lblichqrecacc.Visible = false;
                lblichqno.Visible = false;
                txtichqref.Visible = false;
                txtichqpayacc.Visible = false;
                txtichqrecacc.Visible = false;
                txtichqno.Visible = false;


                //Topup
                lbltopref.Visible = false;
                lbltopsendmob.Visible = false;
                lbltoprecmob.Visible = false;
                txttopref.Visible = false;
                txttopsendmob.Visible = false;
                txttoprecmob.Visible = false;


                //payment
                lblAuthorize.Visible = false;
                lblTerLoc.Visible = false;
                lblMerName.Visible = false;
                txtAuthorize.Visible = false;
                txtTerLoc.Visible = false;
                txtMerName.Visible = false;


                //Telebirr
                lblFTRefe.Visible = false;
                lblTeleRefe.Visible = false;
                lblPhone.Visible = false;
                txtTeleRefe.Visible = false;
                txtFTRefe.Visible = false;
                txtPhone.Visible = false;


                //dstv
                lblbankds.Visible = false;
                lblsmartds.Visible = false;
                txtbnkrefds.Visible = false;
                txtsmartds.Visible = false;

                //wxprx
                lblrefwx.Visible = false;
                lblaccwx.Visible = false;
                txtrefwx.Visible = false;
                txtaccwx.Visible = false;

                //cashgo

                lblp2pacc.Visible = false;
                lblp2pref.Visible = false;
                txtp2pacc.Visible = false;
                txtp2pref.Visible = false;

            }
            else if (ddlTxntype.SelectedItem.Value == "0")
            {
                lblPAN.Visible = true;
                lblRRN.Visible = true;
                lblAuth.Visible = true;
                lblTerminal.Visible = true;
                lblTrace.Visible = true;
                txtPAN.Visible = true;
                txtRRN.Visible = true;
                txtAuth.Visible = true;
                txtTerminal.Visible = true;
                txtTrace.Visible = true;

                lblfe.Visible = true;
                lblbo.Visible = true;
                txtfe.Visible = true;
                txtbo.Visible = true;
                //grvTran.DataSource = null;
                //grvTran.DataBind();
                /////GIZEPAY///
                txtTxnCode.Visible = false;
                txtExternrefnum.Visible = false;
                txtInternrefnum.Visible = false;
                lblTxnCode.Visible = false;
                lblExternnum.Visible = false;
                lblInternnum.Visible = false;

                txtInputter.Visible = false;
                lblCreditAccount.Visible = false;
                lblInputter.Visible = false;
                txtCreditAccount.Visible = false;

                lbldebitacc.Visible = false;
                lblcreditref.Visible = false;
                lbldebitref.Visible = false;
                txtdebitacc.Visible = false;
                txtcreditref.Visible = false;
                txtdebitref.Visible = false;

                ////p2p
                lblp2pacc.Visible = false;
                lblp2pref.Visible = false;
                txtp2pacc.Visible = false;
                txtp2pref.Visible = false;



                ////Inward rtgs
                lblirtref.Visible = false;
                lblirtprocess.Visible = false;
                lblirtrcrdsts.Visible = false;
                txtirtref.Visible = false;
                txtirtprocess.Visible = false;
                txtirtrcrdsts.Visible = false;


                ////Outward rtgs
                lblortgsref.Visible = false;
                lblortgsdbtacc.Visible = false;
                lblortgsdih_id.Visible = false;
                txtortgsref.Visible = false;
                txtortgsdbtacc.Visible = false;
                txtortgsdih_id.Visible = false;


                //outward cheque
                lblochqref.Visible = false;
                lblochqpayacc.Visible = false;
                lblochqno.Visible = false;
                lblochqrecacc.Visible = false;
                txtochqref.Visible = false;
                txtochqpayacc.Visible = false;
                txtochqno.Visible = false;
                txtochqrecacc.Visible = false;


                //Inward Cheque
                lblichqref.Visible = false;
                lblichqpayacc.Visible = false;
                lblichqrecacc.Visible = false;
                lblichqno.Visible = false;
                txtichqref.Visible = false;
                txtichqpayacc.Visible = false;
                txtichqrecacc.Visible = false;
                txtichqno.Visible = false;


                //Topup
                lbltopref.Visible = false;
                lbltopsendmob.Visible = false;
                lbltoprecmob.Visible = false;
                txttopref.Visible = false;
                txttopsendmob.Visible = false;
                txttoprecmob.Visible = false;


                //payment
                lblAuthorize.Visible = false;
                lblTerLoc.Visible = false;
                lblMerName.Visible = false;
                txtAuthorize.Visible = false;
                txtTerLoc.Visible = false;
                txtMerName.Visible = false;


                //Telebirr
                lblFTRefe.Visible = false;
                lblTeleRefe.Visible = false;
                lblPhone.Visible = false;
                txtTeleRefe.Visible = false;
                txtFTRefe.Visible = false;
                txtPhone.Visible = false;

                //dstv
                lblbankds.Visible = false;
                lblsmartds.Visible = false;
                txtbnkrefds.Visible = false;
                txtsmartds.Visible = false;

                //wxprx
                lblrefwx.Visible = false;
                lblaccwx.Visible = false;
                txtrefwx.Visible = false;
                txtaccwx.Visible = false;

                //cashgo

                lblp2pacc.Visible = false;
                lblp2pref.Visible = false;
                txtp2pacc.Visible = false;
                txtp2pref.Visible = false;

            }
            else if (ddlTxntype.SelectedItem.Value == "2")
            {
                lblPAN.Visible = false;
                lblRRN.Visible = false;
                lblAuth.Visible = false;
                lblTerminal.Visible = false;
                lblTrace.Visible = false;
                txtPAN.Visible = false;
                txtRRN.Visible = false;
                txtAuth.Visible = false;
                txtTerminal.Visible = false;
                txtTrace.Visible = false;


                lblfe.Visible = false;
                lblbo.Visible = false;
                txtfe.Visible = false;
                txtbo.Visible = false;
                /////GIZEPAY///
                txtTxnCode.Visible = false;
                txtExternrefnum.Visible = false;
                txtInternrefnum.Visible = false;
                lblTxnCode.Visible = false;
                lblExternnum.Visible = false;
                lblInternnum.Visible = false;

                txtInputter.Visible = false;
                lblCreditAccount.Visible = false;
                lblInputter.Visible = false;
                txtCreditAccount.Visible = false;

                lbldebitacc.Visible = false;
                lblcreditref.Visible = false;
                lbldebitref.Visible = false;
                txtdebitacc.Visible = false;
                txtcreditref.Visible = false;
                txtdebitref.Visible = false;

                ////p2p
                lblp2pacc.Visible = true;
                lblp2pref.Visible = true;
                txtp2pacc.Visible = true;
                txtp2pref.Visible = true;

                //grdp2p.DataSource = null;
                //grdp2p.DataBind();

                ////Inward rtgs
                lblirtref.Visible = false;
                lblirtprocess.Visible = false;
                lblirtrcrdsts.Visible = false;
                txtirtref.Visible = false;
                txtirtprocess.Visible = false;
                txtirtrcrdsts.Visible = false;


                ////Outward rtgs
                lblortgsref.Visible = false;
                lblortgsdbtacc.Visible = false;
                lblortgsdih_id.Visible = false;
                txtortgsref.Visible = false;
                txtortgsdbtacc.Visible = false;
                txtortgsdih_id.Visible = false;


                //outward cheque
                lblochqref.Visible = false;
                lblochqpayacc.Visible = false;
                lblochqno.Visible = false;
                lblochqrecacc.Visible = false;
                txtochqref.Visible = false;
                txtochqpayacc.Visible = false;
                txtochqno.Visible = false;
                txtochqrecacc.Visible = false;


                //Inward Cheque
                lblichqref.Visible = false;
                lblichqpayacc.Visible = false;
                lblichqrecacc.Visible = false;
                lblichqno.Visible = false;
                txtichqref.Visible = false;
                txtichqpayacc.Visible = false;
                txtichqrecacc.Visible = false;
                txtichqno.Visible = false;

                //Topup
                lbltopref.Visible = false;
                lbltopsendmob.Visible = false;
                lbltoprecmob.Visible = false;
                txttopref.Visible = false;
                txttopsendmob.Visible = false;
                txttoprecmob.Visible = false;


                //payment
                lblAuthorize.Visible = false;
                lblTerLoc.Visible = false;
                lblMerName.Visible = false;
                txtAuthorize.Visible = false;
                txtTerLoc.Visible = false;
                txtMerName.Visible = false;


                //Telebirr
                lblFTRefe.Visible = false;
                lblTeleRefe.Visible = false;
                lblPhone.Visible = false;
                txtTeleRefe.Visible = false;
                txtFTRefe.Visible = false;
                txtPhone.Visible = false;

                //dstv
                lblbankds.Visible = false;
                lblsmartds.Visible = false;
                txtbnkrefds.Visible = false;
                txtsmartds.Visible = false;

                //wxprx
                lblrefwx.Visible = false;
                lblaccwx.Visible = false;
                txtrefwx.Visible = false;
                txtaccwx.Visible = false;

                //cashgo

            }
            else if (ddlTxntype.SelectedItem.Value == "3")
            {
                lblPAN.Visible = false;
                lblRRN.Visible = false;
                lblAuth.Visible = false;
                lblTerminal.Visible = false;
                lblTrace.Visible = false;
                txtPAN.Visible = false;
                txtRRN.Visible = false;
                txtAuth.Visible = false;
                txtTerminal.Visible = false;
                txtTrace.Visible = false;

                lblfe.Visible = false;
                lblbo.Visible = false;
                txtfe.Visible = false;
                txtbo.Visible = false;
                /////GIZEPAY///
                txtTxnCode.Visible = false;
                txtExternrefnum.Visible = false;
                txtInternrefnum.Visible = false;
                lblTxnCode.Visible = false;
                lblExternnum.Visible = false;
                lblInternnum.Visible = false;

                txtInputter.Visible = false;
                lblCreditAccount.Visible = false;
                lblInputter.Visible = false;
                txtCreditAccount.Visible = false;

                lbldebitacc.Visible = false;
                lblcreditref.Visible = false;
                lbldebitref.Visible = false;
                txtdebitacc.Visible = false;
                txtcreditref.Visible = false;
                txtdebitref.Visible = false;

                ////p2p
                lblp2pacc.Visible = false;
                lblp2pref.Visible = false;
                txtp2pacc.Visible = false;
                txtp2pref.Visible = false;

                //grdp2p.DataSource = null;
                //grdp2p.DataBind();

                ////Inward rtgs
                lblirtref.Visible = true;
                lblirtprocess.Visible = true;
                lblirtrcrdsts.Visible = true;
                txtirtref.Visible = true;
                txtirtprocess.Visible = true;
                txtirtrcrdsts.Visible = true;

                ////Outward rtgs
                lblortgsref.Visible = false;
                lblortgsdbtacc.Visible = false;
                lblortgsdih_id.Visible = false;
                txtortgsref.Visible = false;
                txtortgsdbtacc.Visible = false;
                txtortgsdih_id.Visible = false;


                //outward cheque
                lblochqref.Visible = false;
                lblochqpayacc.Visible = false;
                lblochqno.Visible = false;
                lblochqrecacc.Visible = false;
                txtochqref.Visible = false;
                txtochqpayacc.Visible = false;
                txtochqno.Visible = false;
                txtochqrecacc.Visible = false;


                //Inward Cheque
                lblichqref.Visible = false;
                lblichqpayacc.Visible = false;
                lblichqrecacc.Visible = false;
                lblichqno.Visible = false;
                txtichqref.Visible = false;
                txtichqpayacc.Visible = false;
                txtichqrecacc.Visible = false;
                txtichqno.Visible = false;


                //Topup
                lbltopref.Visible = false;
                lbltopsendmob.Visible = false;
                lbltoprecmob.Visible = false;
                txttopref.Visible = false;
                txttopsendmob.Visible = false;
                txttoprecmob.Visible = false;


                //payment
                lblAuthorize.Visible = false;
                lblTerLoc.Visible = false;
                lblMerName.Visible = false;
                txtAuthorize.Visible = false;
                txtTerLoc.Visible = false;
                txtMerName.Visible = false;


                //Telebirr
                lblFTRefe.Visible = false;
                lblTeleRefe.Visible = false;
                lblPhone.Visible = false;
                txtTeleRefe.Visible = false;
                txtFTRefe.Visible = false;
                txtPhone.Visible = false;

                //dstv
                lblbankds.Visible = false;
                lblsmartds.Visible = false;
                txtbnkrefds.Visible = false;
                txtsmartds.Visible = false;

                //wxprx
                lblrefwx.Visible = false;
                lblaccwx.Visible = false;
                txtrefwx.Visible = false;
                txtaccwx.Visible = false;

                //cashgo

                lblp2pacc.Visible = false;
                lblp2pref.Visible = false;
                txtp2pacc.Visible = false;
                txtp2pref.Visible = false;


            }
            else if (ddlTxntype.SelectedItem.Value == "4")
            {


                lblPAN.Visible = false;
                lblRRN.Visible = false;
                lblAuth.Visible = false;
                lblTerminal.Visible = false;
                lblTrace.Visible = false;
                txtPAN.Visible = false;
                txtRRN.Visible = false;
                txtAuth.Visible = false;
                txtTerminal.Visible = false;
                txtTrace.Visible = false;

                lblfe.Visible = false;
                lblbo.Visible = false;
                txtfe.Visible = false;
                txtbo.Visible = false;
                /////GIZEPAY///
                txtTxnCode.Visible = false;
                txtExternrefnum.Visible = false;
                txtInternrefnum.Visible = false;
                lblTxnCode.Visible = false;
                lblExternnum.Visible = false;
                lblInternnum.Visible = false;

                txtInputter.Visible = false;
                lblCreditAccount.Visible = false;
                lblInputter.Visible = false;
                txtCreditAccount.Visible = false;

                lbldebitacc.Visible = false;
                lblcreditref.Visible = false;
                lbldebitref.Visible = false;
                txtdebitacc.Visible = false;
                txtcreditref.Visible = false;
                txtdebitref.Visible = false;

                ////p2p
                lblp2pacc.Visible = false;
                lblp2pref.Visible = false;
                txtp2pacc.Visible = false;
                txtp2pref.Visible = false;

                //grdp2p.DataSource = null;
                //grdp2p.DataBind();

                ////Inward rtgs
                lblirtref.Visible = false;
                lblirtprocess.Visible = false;
                lblirtrcrdsts.Visible = false;
                txtirtref.Visible = false;
                txtirtprocess.Visible = false;
                txtirtrcrdsts.Visible = false;

                ////Outward rtgs
                lblortgsref.Visible = true;
                lblortgsdbtacc.Visible = true;
                lblortgsdih_id.Visible = true;
                txtortgsref.Visible = true;
                txtortgsdbtacc.Visible = true;
                txtortgsdih_id.Visible = true;


                //outward cheque
                lblochqref.Visible = false;
                lblochqpayacc.Visible = false;
                lblochqno.Visible = false;
                lblochqrecacc.Visible = false;
                txtochqref.Visible = false;
                txtochqpayacc.Visible = false;
                txtochqno.Visible = false;
                txtochqrecacc.Visible = false;


                //Inward Cheque
                lblichqref.Visible = false;
                lblichqpayacc.Visible = false;
                lblichqrecacc.Visible = false;
                lblichqno.Visible = false;
                txtichqref.Visible = false;
                txtichqpayacc.Visible = false;
                txtichqrecacc.Visible = false;
                txtichqno.Visible = false;


                //Topup
                lbltopref.Visible = false;
                lbltopsendmob.Visible = false;
                lbltoprecmob.Visible = false;
                txttopref.Visible = false;
                txttopsendmob.Visible = false;
                txttoprecmob.Visible = false;


                //payment
                lblAuthorize.Visible = false;
                lblTerLoc.Visible = false;
                lblMerName.Visible = false;
                txtAuthorize.Visible = false;
                txtTerLoc.Visible = false;
                txtMerName.Visible = false;


                //Telebirr
                lblFTRefe.Visible = false;
                lblTeleRefe.Visible = false;
                lblPhone.Visible = false;
                txtTeleRefe.Visible = false;
                txtFTRefe.Visible = false;
                txtPhone.Visible = false;

                //dstv
                lblbankds.Visible = false;
                lblsmartds.Visible = false;
                txtbnkrefds.Visible = false;
                txtsmartds.Visible = false;

                //wxprx
                lblrefwx.Visible = false;
                lblaccwx.Visible = false;
                txtrefwx.Visible = false;
                txtaccwx.Visible = false;

                //cashgo

                lblp2pacc.Visible = false;
                lblp2pref.Visible = false;
                txtp2pacc.Visible = false;
                txtp2pref.Visible = false;
            }

            else if (ddlTxntype.SelectedItem.Value == "5")
            {
                lblPAN.Visible = false;
                lblRRN.Visible = false;
                lblAuth.Visible = false;
                lblTerminal.Visible = false;
                lblTrace.Visible = false;
                txtPAN.Visible = false;
                txtRRN.Visible = false;
                txtAuth.Visible = false;
                txtTerminal.Visible = false;
                txtTrace.Visible = false;

                lblfe.Visible = false;
                lblbo.Visible = false;
                txtfe.Visible = false;
                txtbo.Visible = false;
                /////GIZEPAY///
                txtTxnCode.Visible = false;
                txtExternrefnum.Visible = false;
                txtInternrefnum.Visible = false;
                lblTxnCode.Visible = false;
                lblExternnum.Visible = false;
                lblInternnum.Visible = false;

                txtInputter.Visible = false;
                lblCreditAccount.Visible = false;
                lblInputter.Visible = false;
                txtCreditAccount.Visible = false;

                lbldebitacc.Visible = false;
                lblcreditref.Visible = false;
                lbldebitref.Visible = false;
                txtdebitacc.Visible = false;
                txtcreditref.Visible = false;
                txtdebitref.Visible = false;
                ////p2p
                lblp2pacc.Visible = false;
                lblp2pref.Visible = false;
                txtp2pacc.Visible = false;
                txtp2pref.Visible = false;

                //grdp2p.DataSource = null;
                //grdp2p.DataBind();

                ////Inward rtgs
                lblirtref.Visible = false;
                lblirtprocess.Visible = false;
                lblirtrcrdsts.Visible = false;
                txtirtref.Visible = false;
                txtirtprocess.Visible = false;
                txtirtrcrdsts.Visible = false;

                ////Outward rtgs
                lblortgsref.Visible = false;
                lblortgsdbtacc.Visible = false;
                lblortgsdih_id.Visible = false;
                txtortgsref.Visible = false;
                txtortgsdbtacc.Visible = false;
                txtortgsdih_id.Visible = false;


                //outward cheque
                lblochqref.Visible = true;
                lblochqpayacc.Visible = true;
                lblochqno.Visible = true;
                lblochqrecacc.Visible = true;
                txtochqref.Visible = true;
                txtochqpayacc.Visible = true;
                txtochqno.Visible = true;
                txtochqrecacc.Visible = true;

                //Inward Cheque
                lblichqref.Visible = false;
                lblichqpayacc.Visible = false;
                lblichqrecacc.Visible = false;
                lblichqno.Visible = false;
                txtichqref.Visible = false;
                txtichqpayacc.Visible = false;
                txtichqrecacc.Visible = false;
                txtichqno.Visible = false;


                //Topup
                lbltopref.Visible = false;
                lbltopsendmob.Visible = false;
                lbltoprecmob.Visible = false;
                txttopref.Visible = false;
                txttopsendmob.Visible = false;
                txttoprecmob.Visible = false;


                //payment
                lblAuthorize.Visible = false;
                lblTerLoc.Visible = false;
                lblMerName.Visible = false;
                txtAuthorize.Visible = false;
                txtTerLoc.Visible = false;
                txtMerName.Visible = false;



                //Telebirr
                lblFTRefe.Visible = false;
                lblTeleRefe.Visible = false;
                lblPhone.Visible = false;
                txtTeleRefe.Visible = false;
                txtFTRefe.Visible = false;
                txtPhone.Visible = false;

                //dstv
                lblbankds.Visible = false;
                lblsmartds.Visible = false;
                txtbnkrefds.Visible = false;
                txtsmartds.Visible = false;

                //wxprx
                lblrefwx.Visible = false;
                lblaccwx.Visible = false;
                txtrefwx.Visible = false;
                txtaccwx.Visible = false;

                //cashgo

                lblp2pacc.Visible = false;
                lblp2pref.Visible = false;
                txtp2pacc.Visible = false;
                txtp2pref.Visible = false;
            }
            else if (ddlTxntype.SelectedItem.Value == "6")
            {
                lblPAN.Visible = false;
                lblRRN.Visible = false;
                lblAuth.Visible = false;
                lblTerminal.Visible = false;
                lblTrace.Visible = false;
                txtPAN.Visible = false;
                txtRRN.Visible = false;
                txtAuth.Visible = false;
                txtTerminal.Visible = false;
                txtTrace.Visible = false;

                lblfe.Visible = false;
                lblbo.Visible = false;
                txtfe.Visible = false;
                txtbo.Visible = false;
                /////GIZEPAY///
                txtTxnCode.Visible = false;
                txtExternrefnum.Visible = false;
                txtInternrefnum.Visible = false;
                lblTxnCode.Visible = false;
                lblExternnum.Visible = false;
                lblInternnum.Visible = false;

                txtInputter.Visible = false;
                lblCreditAccount.Visible = false;
                lblInputter.Visible = false;
                txtCreditAccount.Visible = false;

                lbldebitacc.Visible = false;
                lblcreditref.Visible = false;
                lbldebitref.Visible = false;
                txtdebitacc.Visible = false;
                txtcreditref.Visible = false;
                txtdebitref.Visible = false;
                ////p2p
                lblp2pacc.Visible = false;
                lblp2pref.Visible = false;
                txtp2pacc.Visible = false;
                txtp2pref.Visible = false;

                //grdp2p.DataSource = null;
                //grdp2p.DataBind();

                ////Inward rtgs
                lblirtref.Visible = false;
                lblirtprocess.Visible = false;
                lblirtrcrdsts.Visible = false;
                txtirtref.Visible = false;
                txtirtprocess.Visible = false;
                txtirtrcrdsts.Visible = false;

                ////Outward rtgs
                lblortgsref.Visible = false;
                lblortgsdbtacc.Visible = false;
                lblortgsdih_id.Visible = false;
                txtortgsref.Visible = false;
                txtortgsdbtacc.Visible = false;
                txtortgsdih_id.Visible = false;


                //outward cheque
                lblochqref.Visible = false;
                lblochqpayacc.Visible = false;
                lblochqno.Visible = false;
                lblochqrecacc.Visible = false;
                txtochqref.Visible = false;
                txtochqpayacc.Visible = false;
                txtochqno.Visible = false;
                txtochqrecacc.Visible = false;

                //Inward Cheque
                lblichqref.Visible = true;
                lblichqpayacc.Visible = true;
                lblichqrecacc.Visible = true;
                lblichqno.Visible = true;
                txtichqref.Visible = true;
                txtichqpayacc.Visible = true;
                txtichqrecacc.Visible = true;
                txtichqno.Visible = true;


                //Topup
                lbltopref.Visible = false;
                lbltopsendmob.Visible = false;
                lbltoprecmob.Visible = false;
                txttopref.Visible = false;
                txttopsendmob.Visible = false;
                txttoprecmob.Visible = false;


                //payment
                lblAuthorize.Visible = false;
                lblTerLoc.Visible = false;
                lblMerName.Visible = false;
                txtAuthorize.Visible = false;
                txtTerLoc.Visible = false;
                txtMerName.Visible = false;



                //Telebirr
                lblFTRefe.Visible = false;
                lblTeleRefe.Visible = false;
                lblPhone.Visible = false;
                txtTeleRefe.Visible = false;
                txtFTRefe.Visible = false;
                txtPhone.Visible = false;

                //dstv
                lblbankds.Visible = false;
                lblsmartds.Visible = false;
                txtbnkrefds.Visible = false;
                txtsmartds.Visible = false;

                //wxprx
                lblrefwx.Visible = false;
                lblaccwx.Visible = false;
                txtrefwx.Visible = false;
                txtaccwx.Visible = false;

                //cashgo

                lblp2pacc.Visible = false;
                lblp2pref.Visible = false;
                txtp2pacc.Visible = false;
                txtp2pref.Visible = false;

            }

            else if (ddlTxntype.SelectedItem.Value == "7")
            {
                lblPAN.Visible = false;
                lblRRN.Visible = false;
                lblAuth.Visible = false;
                lblTerminal.Visible = false;
                lblTrace.Visible = false;
                txtPAN.Visible = false;
                txtRRN.Visible = false;
                txtAuth.Visible = false;
                txtTerminal.Visible = false;
                txtTrace.Visible = false;

                lblfe.Visible = false;
                lblbo.Visible = false;
                txtfe.Visible = false;
                txtbo.Visible = false;
                /////GIZEPAY///
                txtTxnCode.Visible = false;
                txtExternrefnum.Visible = false;
                txtInternrefnum.Visible = false;
                lblTxnCode.Visible = false;
                lblExternnum.Visible = false;
                lblInternnum.Visible = false;

                txtInputter.Visible = false;
                lblCreditAccount.Visible = false;
                lblInputter.Visible = false;
                txtCreditAccount.Visible = false;

                lbldebitacc.Visible = false;
                lblcreditref.Visible = false;
                lbldebitref.Visible = false;
                txtdebitacc.Visible = false;
                txtcreditref.Visible = false;
                txtdebitref.Visible = false;
                ////p2p
                lblp2pacc.Visible = false;
                lblp2pref.Visible = false;
                txtp2pacc.Visible = false;
                txtp2pref.Visible = false;

                //grdp2p.DataSource = null;
                //grdp2p.DataBind();

                ////Inward rtgs
                lblirtref.Visible = false;
                lblirtprocess.Visible = false;
                lblirtrcrdsts.Visible = false;
                txtirtref.Visible = false;
                txtirtprocess.Visible = false;
                txtirtrcrdsts.Visible = false;

                ////Outward rtgs
                lblortgsref.Visible = false;
                lblortgsdbtacc.Visible = false;
                lblortgsdih_id.Visible = false;
                txtortgsref.Visible = false;
                txtortgsdbtacc.Visible = false;
                txtortgsdih_id.Visible = false;


                //outward cheque
                lblochqref.Visible = false;
                lblochqpayacc.Visible = false;
                lblochqno.Visible = false;
                lblochqrecacc.Visible = false;
                txtochqref.Visible = false;
                txtochqpayacc.Visible = false;
                txtochqno.Visible = false;
                txtochqrecacc.Visible = false;

                //Inward Cheque
                lblichqref.Visible = false;
                lblichqpayacc.Visible = false;
                lblichqrecacc.Visible = false;
                lblichqno.Visible = false;
                txtichqref.Visible = false;
                txtichqpayacc.Visible = false;
                txtichqrecacc.Visible = false;
                txtichqno.Visible = false;


                //Topup
                lbltopref.Visible = true;
                lbltopsendmob.Visible = true;
                lbltoprecmob.Visible = true;
                txttopref.Visible = true;
                txttopsendmob.Visible = true;
                txttoprecmob.Visible = true;



                //payment
                lblAuthorize.Visible = false;
                lblTerLoc.Visible = false;
                lblMerName.Visible = false;
                txtAuthorize.Visible = false;
                txtTerLoc.Visible = false;
                txtMerName.Visible = false;


                //Telebirr
                lblFTRefe.Visible = false;
                lblTeleRefe.Visible = false;
                lblPhone.Visible = false;
                txtTeleRefe.Visible = false;
                txtFTRefe.Visible = false;
                txtPhone.Visible = false;

                //dstv
                lblbankds.Visible = false;
                lblsmartds.Visible = false;
                txtbnkrefds.Visible = false;
                txtsmartds.Visible = false;

                //wxprx
                lblrefwx.Visible = false;
                lblaccwx.Visible = false;
                txtrefwx.Visible = false;
                txtaccwx.Visible = false;

                //cashgo

                lblp2pacc.Visible = false;
                lblp2pref.Visible = false;
                txtp2pacc.Visible = false;
                txtp2pref.Visible = false;

            }
            else if (ddlTxntype.SelectedItem.Value == "9")
            {
                lblPAN.Visible = true;
                lblRRN.Visible = false;
                lblAuth.Visible = false;
                lblTerminal.Visible = false;
                lblTrace.Visible = false;
                txtPAN.Visible = true;
                txtRRN.Visible = false;
                txtAuth.Visible = false;
                txtTerminal.Visible = false;
                txtTrace.Visible = false;

                lblfe.Visible = false;
                lblbo.Visible = false;
                txtfe.Visible = false;
                txtbo.Visible = false;
                /////GIZEPAY///
                txtTxnCode.Visible = false;
                txtExternrefnum.Visible = false;
                txtInternrefnum.Visible = false;
                lblTxnCode.Visible = false;
                lblExternnum.Visible = false;
                lblInternnum.Visible = false;

                txtInputter.Visible = false;
                lblCreditAccount.Visible = false;
                lblInputter.Visible = false;
                txtCreditAccount.Visible = false;

                lbldebitacc.Visible = false;
                lblcreditref.Visible = false;
                lbldebitref.Visible = false;
                txtdebitacc.Visible = false;
                txtcreditref.Visible = false;
                txtdebitref.Visible = false;
                ////p2p
                lblp2pacc.Visible = false;
                lblp2pref.Visible = false;
                txtp2pacc.Visible = false;
                txtp2pref.Visible = false;

                //grdp2p.DataSource = null;
                //grdp2p.DataBind();

                ////Inward rtgs
                lblirtref.Visible = false;
                lblirtprocess.Visible = false;
                lblirtrcrdsts.Visible = false;
                txtirtref.Visible = false;
                txtirtprocess.Visible = false;
                txtirtrcrdsts.Visible = false;

                ////Outward rtgs
                lblortgsref.Visible = false;
                lblortgsdbtacc.Visible = false;
                lblortgsdih_id.Visible = false;
                txtortgsref.Visible = false;
                txtortgsdbtacc.Visible = false;
                txtortgsdih_id.Visible = false;


                //outward cheque
                lblochqref.Visible = false;
                lblochqpayacc.Visible = false;
                lblochqno.Visible = false;
                lblochqrecacc.Visible = false;
                txtochqref.Visible = false;
                txtochqpayacc.Visible = false;
                txtochqno.Visible = false;
                txtochqrecacc.Visible = false;

                //Inward Cheque
                lblichqref.Visible = false;
                lblichqpayacc.Visible = false;
                lblichqrecacc.Visible = false;
                lblichqno.Visible = false;
                txtichqref.Visible = false;
                txtichqpayacc.Visible = false;
                txtichqrecacc.Visible = false;
                txtichqno.Visible = false;


                //Topup
                lbltopref.Visible = false;
                lbltopsendmob.Visible = false;
                lbltoprecmob.Visible = false;
                txttopref.Visible = false;
                txttopsendmob.Visible = false;
                txttoprecmob.Visible = false;


                //payment
                lblAuthorize.Visible = true;
                lblTerLoc.Visible = true;
                lblMerName.Visible = true;
                txtAuthorize.Visible = true;
                txtTerLoc.Visible = true;
                txtMerName.Visible = true;



                //Telebirr
                lblFTRefe.Visible = false;
                lblTeleRefe.Visible = false;
                lblPhone.Visible = false;
                txtTeleRefe.Visible = false;
                txtFTRefe.Visible = false;
                txtPhone.Visible = false;


                //dstv
                lblbankds.Visible = false;
                lblsmartds.Visible = false;
                txtbnkrefds.Visible = false;
                txtsmartds.Visible = false;

                //wxprx
                lblrefwx.Visible = false;
                lblaccwx.Visible = false;
                txtrefwx.Visible = false;
                txtaccwx.Visible = false;

                //cashgo

                lblp2pacc.Visible = false;
                lblp2pref.Visible = false;
                txtp2pacc.Visible = false;
                txtp2pref.Visible = false;
            }

            else if (ddlTxntype.SelectedItem.Value == "10")
            {
                lblPAN.Visible = false;
                lblRRN.Visible = false;
                lblAuth.Visible = false;
                lblTerminal.Visible = false;
                lblTrace.Visible = false;
                txtPAN.Visible = false;
                txtRRN.Visible = false;
                txtAuth.Visible = false;
                txtTerminal.Visible = false;
                txtTrace.Visible = false;

                lblfe.Visible = false;
                lblbo.Visible = false;
                txtfe.Visible = false;
                txtbo.Visible = false;
                /////GIZEPAY///
                txtTxnCode.Visible = false;
                txtExternrefnum.Visible = false;
                txtInternrefnum.Visible = false;
                lblTxnCode.Visible = false;
                lblExternnum.Visible = false;
                lblInternnum.Visible = false;

                txtInputter.Visible = false;
                lblCreditAccount.Visible = false;
                lblInputter.Visible = false;
                txtCreditAccount.Visible = false;


                lbldebitacc.Visible = false;
                lblcreditref.Visible = false;
                lbldebitref.Visible = false;
                txtdebitacc.Visible = false;
                txtcreditref.Visible = false;
                txtdebitref.Visible = false;
                ////p2p
                lblp2pacc.Visible = false;
                lblp2pref.Visible = false;
                txtp2pacc.Visible = false;
                txtp2pref.Visible = false;

                //grdp2p.DataSource = null;
                //grdp2p.DataBind();

                ////Inward rtgs
                lblirtref.Visible = false;
                lblirtprocess.Visible = false;
                lblirtrcrdsts.Visible = false;
                txtirtref.Visible = false;
                txtirtprocess.Visible = false;
                txtirtrcrdsts.Visible = false;

                ////Outward rtgs
                lblortgsref.Visible = false;
                lblortgsdbtacc.Visible = false;
                lblortgsdih_id.Visible = false;
                txtortgsref.Visible = false;
                txtortgsdbtacc.Visible = false;
                txtortgsdih_id.Visible = false;


                //outward cheque
                lblochqref.Visible = false;
                lblochqpayacc.Visible = false;
                lblochqno.Visible = false;
                lblochqrecacc.Visible = false;
                txtochqref.Visible = false;
                txtochqpayacc.Visible = false;
                txtochqno.Visible = false;
                txtochqrecacc.Visible = false;

                //Inward Cheque
                lblichqref.Visible = false;
                lblichqpayacc.Visible = false;
                lblichqrecacc.Visible = false;
                lblichqno.Visible = false;
                txtichqref.Visible = false;
                txtichqpayacc.Visible = false;
                txtichqrecacc.Visible = false;
                txtichqno.Visible = false;

                //Topup
                lbltopref.Visible = false;
                lbltopsendmob.Visible = false;
                lbltoprecmob.Visible = false;
                txttopref.Visible = false;
                txttopsendmob.Visible = false;
                txttoprecmob.Visible = false;


                //payment
                lblAuthorize.Visible = false;
                lblTerLoc.Visible = false;
                lblMerName.Visible = false;
                txtAuthorize.Visible = false;
                txtTerLoc.Visible = false;
                txtMerName.Visible = false;


                //Telebirr
                lblFTRefe.Visible = true;
                lblTeleRefe.Visible = true;
                lblPhone.Visible = true;
                txtTeleRefe.Visible = true;
                txtFTRefe.Visible = true;
                txtPhone.Visible = true;

                //dstv
                lblbankds.Visible = false;
                lblsmartds.Visible = false;
                txtbnkrefds.Visible = false;
                txtsmartds.Visible = false;

                //wxprx
                lblrefwx.Visible = false;
                lblaccwx.Visible = false;
                txtrefwx.Visible = false;
                txtaccwx.Visible = false;

                //cashgo

                lblp2pacc.Visible = false;
                lblp2pref.Visible = false;
                txtp2pacc.Visible = false;
                txtp2pref.Visible = false;

            }

            else if (ddlTxntype.SelectedItem.Value == "11")
            {
                lblPAN.Visible = false;
                lblRRN.Visible = false;
                lblAuth.Visible = false;
                lblTerminal.Visible = false;
                lblTrace.Visible = false;
                txtPAN.Visible = false;
                txtRRN.Visible = false;
                txtAuth.Visible = false;
                txtTerminal.Visible = false;
                txtTrace.Visible = false;
                grvTran.Visible = false;
              
                grvTran.DataSource = null;
                grvTran.DataBind();
                lblfe.Visible = false;
                lblbo.Visible = false;
                txtfe.Visible = false;
                txtbo.Visible = false;
                /////GIZEPAY///
                txtTxnCode.Visible = false;
                txtExternrefnum.Visible = false;
                txtInternrefnum.Visible = false;
                lblTxnCode.Visible = false;
                lblExternnum.Visible = false;
                lblInternnum.Visible = false;
                
                txtInputter.Visible = false;
                lblCreditAccount.Visible = false;
                lblInputter.Visible = false;
                txtCreditAccount.Visible = false;
               
                lbldebitacc.Visible = false;
                lblcreditref.Visible = false;
                lbldebitref.Visible = false;
                txtdebitacc.Visible = false;
                txtcreditref.Visible = false;
                txtdebitref.Visible = false;

                ////p2p
                lblp2pacc.Visible = false;
                lblp2pref.Visible = false;
                txtp2pacc.Visible = false;
                txtp2pref.Visible = false;
              

                //grdp2p.DataSource = null;
                //grdp2p.DataBind();

                //cashgo

                lblp2pacc.Visible = true;
                lblp2pref.Visible = true;
                txtp2pacc.Visible = true;
                txtp2pref.Visible = true;




                ////Inward rtgs
                lblirtref.Visible = false;
                lblirtprocess.Visible = false;
                lblirtrcrdsts.Visible = false;
                txtirtref.Visible = false;
                txtirtprocess.Visible = false;
                txtirtrcrdsts.Visible = false;
                

                ////Outward rtgs
                lblortgsref.Visible = false;
                lblortgsdbtacc.Visible = false;
                lblortgsdih_id.Visible = false;
                txtortgsref.Visible = false;
                txtortgsdbtacc.Visible = false;
                txtortgsdih_id.Visible = false;
              

                //outward cheque
                lblochqref.Visible = false;
                lblochqpayacc.Visible = false;
                lblochqno.Visible = false;
                lblochqrecacc.Visible = false;
                txtochqref.Visible = false;
                txtochqpayacc.Visible = false;
                txtochqno.Visible = false;
                txtochqrecacc.Visible = false;
               

                //Inward Cheque
                lblichqref.Visible = false;
                lblichqpayacc.Visible = false;
                lblichqrecacc.Visible = false;
                lblichqno.Visible = false;
                txtichqref.Visible = false;
                txtichqpayacc.Visible = false;
                txtichqrecacc.Visible = false;
                txtichqno.Visible = false;
               
                //Topup
                lbltopref.Visible = false;
                lbltopsendmob.Visible = false;
                lbltoprecmob.Visible = false;
                txttopref.Visible = false;
                txttopsendmob.Visible = false;
                txttoprecmob.Visible = false;
                

                //payment
                lblAuthorize.Visible = false;
                lblTerLoc.Visible = false;
                lblMerName.Visible = false;
                txtAuthorize.Visible = false;
                txtTerLoc.Visible = false;
                txtMerName.Visible = false;
              

                //Telebirr
                lblFTRefe.Visible = false;
                lblTeleRefe.Visible = false;
                lblPhone.Visible = false;
                txtTeleRefe.Visible = false;
                txtFTRefe.Visible = false;
                txtPhone.Visible = false;
              
                //dstv
                lblbankds.Visible = false;
                lblsmartds.Visible = false;
                txtbnkrefds.Visible = false;
                txtsmartds.Visible = false;

                //wxprx
                lblrefwx.Visible = false;
                lblaccwx.Visible = false;
                txtrefwx.Visible = false;
                txtaccwx.Visible = false;
            }
            else if (ddlTxntype.SelectedItem.Value == "12")
            {
                lblPAN.Visible = false;
                lblRRN.Visible = false;
                lblAuth.Visible = false;
                lblTerminal.Visible = false;
                lblTrace.Visible = false;
                txtPAN.Visible = false;
                txtRRN.Visible = false;
                txtAuth.Visible = false;
                txtTerminal.Visible = false;
                txtTrace.Visible = false;
                grvTran.Visible = false;
          
                grvTran.DataSource = null;
                grvTran.DataBind();
                lblfe.Visible = false;
                lblbo.Visible = false;
                txtfe.Visible = false;
                txtbo.Visible = false;
                /////GIZEPAY///
                txtTxnCode.Visible = false;
                txtExternrefnum.Visible = false;
                txtInternrefnum.Visible = false;
                lblTxnCode.Visible = false;
                lblExternnum.Visible = false;
                lblInternnum.Visible = false;
             
                txtInputter.Visible = false;
                lblCreditAccount.Visible = false;
                lblInputter.Visible = false;
                txtCreditAccount.Visible = false;
              
                lbldebitacc.Visible = false;
                lblcreditref.Visible = false;
                lbldebitref.Visible = false;
                txtdebitacc.Visible = false;
                txtcreditref.Visible = false;
                txtdebitref.Visible = false;

                ////p2p
                lblp2pacc.Visible = false;
                lblp2pref.Visible = false;
                txtp2pacc.Visible = false;
                txtp2pref.Visible = false;
               

                //grdp2p.DataSource = null;
                //grdp2p.DataBind();

                //cashgo

                lblp2pacc.Visible = false;
                lblp2pref.Visible = false;
                txtp2pacc.Visible = false;
                txtp2pref.Visible = false;




                ////Inward rtgs
                lblirtref.Visible = false;
                lblirtprocess.Visible = false;
                lblirtrcrdsts.Visible = false;
                txtirtref.Visible = false;
                txtirtprocess.Visible = false;
                txtirtrcrdsts.Visible = false;
                

                ////Outward rtgs
                lblortgsref.Visible = false;
                lblortgsdbtacc.Visible = false;
                lblortgsdih_id.Visible = false;
                txtortgsref.Visible = false;
                txtortgsdbtacc.Visible = false;
                txtortgsdih_id.Visible = false;
            

                //outward cheque
                lblochqref.Visible = false;
                lblochqpayacc.Visible = false;
                lblochqno.Visible = false;
                lblochqrecacc.Visible = false;
                txtochqref.Visible = false;
                txtochqpayacc.Visible = false;
                txtochqno.Visible = false;
                txtochqrecacc.Visible = false;
               

                //Inward Cheque
                lblichqref.Visible = false;
                lblichqpayacc.Visible = false;
                lblichqrecacc.Visible = false;
                lblichqno.Visible = false;
                txtichqref.Visible = false;
                txtichqpayacc.Visible = false;
                txtichqrecacc.Visible = false;
                txtichqno.Visible = false;
                
                //Topup
                lbltopref.Visible = false;
                lbltopsendmob.Visible = false;
                lbltoprecmob.Visible = false;
                txttopref.Visible = false;
                txttopsendmob.Visible = false;
                txttoprecmob.Visible = false;
                

                //payment
                lblAuthorize.Visible = false;
                lblTerLoc.Visible = false;
                lblMerName.Visible = false;
                txtAuthorize.Visible = false;
                txtTerLoc.Visible = false;
                txtMerName.Visible = false;
             

                //Telebirr
                lblFTRefe.Visible = false;
                lblTeleRefe.Visible = false;
                lblPhone.Visible = false;
                txtTeleRefe.Visible = false;
                txtFTRefe.Visible = false;
                txtPhone.Visible = false;
               
                //dstv
                lblbankds.Visible = true;
                lblsmartds.Visible = true;
                txtbnkrefds.Visible = true;
                txtsmartds.Visible = true;

                //wxprx
                lblrefwx.Visible = false;
                lblaccwx.Visible = false;
                txtrefwx.Visible = false;
                txtaccwx.Visible = false;
            }
            else if (ddlTxntype.SelectedItem.Value == "13")
            {
                lblPAN.Visible = false;
                lblRRN.Visible = false;
                lblAuth.Visible = false;
                lblTerminal.Visible = false;
                lblTrace.Visible = false;
                txtPAN.Visible = false;
                txtRRN.Visible = false;
                txtAuth.Visible = false;
                txtTerminal.Visible = false;
                txtTrace.Visible = false;
                grvTran.Visible = false;
          
                grvTran.DataSource = null;
                grvTran.DataBind();
                lblfe.Visible = false;
                lblbo.Visible = false;
                txtfe.Visible = false;
                txtbo.Visible = false;
                /////GIZEPAY///
                txtTxnCode.Visible = false;
                txtExternrefnum.Visible = false;
                txtInternrefnum.Visible = false;
                lblTxnCode.Visible = false;
                lblExternnum.Visible = false;
                lblInternnum.Visible = false;
              
                txtInputter.Visible = false;
                lblCreditAccount.Visible = false;
                lblInputter.Visible = false;
                txtCreditAccount.Visible = false;
             
                lbldebitacc.Visible = false;
                lblcreditref.Visible = false;
                lbldebitref.Visible = false;
                txtdebitacc.Visible = false;
                txtcreditref.Visible = false;
                txtdebitref.Visible = false;

                ////p2p
                lblp2pacc.Visible = false;
                lblp2pref.Visible = false;
                txtp2pacc.Visible = false;
                txtp2pref.Visible = false;
              

                //grdp2p.DataSource = null;
                //grdp2p.DataBind();

                //cashgo

                lblp2pacc.Visible = false;
                lblp2pref.Visible = false;
                txtp2pacc.Visible = false;
                txtp2pref.Visible = false;




                ////Inward rtgs
                lblirtref.Visible = false;
                lblirtprocess.Visible = false;
                lblirtrcrdsts.Visible = false;
                txtirtref.Visible = false;
                txtirtprocess.Visible = false;
                txtirtrcrdsts.Visible = false;
             

                ////Outward rtgs
                lblortgsref.Visible = false;
                lblortgsdbtacc.Visible = false;
                lblortgsdih_id.Visible = false;
                txtortgsref.Visible = false;
                txtortgsdbtacc.Visible = false;
                txtortgsdih_id.Visible = false;
                

                //outward cheque
                lblochqref.Visible = false;
                lblochqpayacc.Visible = false;
                lblochqno.Visible = false;
                lblochqrecacc.Visible = false;
                txtochqref.Visible = false;
                txtochqpayacc.Visible = false;
                txtochqno.Visible = false;
                txtochqrecacc.Visible = false;
             

                //Inward Cheque
                lblichqref.Visible = false;
                lblichqpayacc.Visible = false;
                lblichqrecacc.Visible = false;
                lblichqno.Visible = false;
                txtichqref.Visible = false;
                txtichqpayacc.Visible = false;
                txtichqrecacc.Visible = false;
                txtichqno.Visible = false;
                
                //Topup
                lbltopref.Visible = false;
                lbltopsendmob.Visible = false;
                lbltoprecmob.Visible = false;
                txttopref.Visible = false;
                txttopsendmob.Visible = false;
                txttoprecmob.Visible = false;
           
              

                //payment
                lblAuthorize.Visible = false;
                lblTerLoc.Visible = false;
                lblMerName.Visible = false;
                txtAuthorize.Visible = false;
                txtTerLoc.Visible = false;
                txtMerName.Visible = false;
                

                //Telebirr
                lblFTRefe.Visible = false;
                lblTeleRefe.Visible = false;
                lblPhone.Visible = false;
                txtTeleRefe.Visible = false;
                txtFTRefe.Visible = false;
                txtPhone.Visible = false;
               
                //dstv
                lblbankds.Visible = false;
                lblsmartds.Visible = false;
                txtbnkrefds.Visible = false;
                txtsmartds.Visible = false;

                //wxprx
                lblrefwx.Visible = true;
                lblaccwx.Visible = true;
                txtrefwx.Visible = true;
                txtaccwx.Visible = true;
            }

            else if (ddlTxntype.SelectedItem.Value == "14" || ddlTxntype.SelectedItem.Value == "15" || ddlTxntype.SelectedItem.Value == "16")
            {
                lblPAN.Visible = true;
                lblRRN.Visible = true;
                lblAuth.Visible = true;
                lblTerminal.Visible = true;
                lblTrace.Visible = false;
                txtPAN.Visible = true;
                txtRRN.Visible = true;
                txtAuth.Visible = true;
                txtTerminal.Visible = true;
                txtTrace.Visible = false;
                grvTran.Visible = false;

                grvTran.DataSource = null;
                grvTran.DataBind();
                lblfe.Visible = false;
                lblbo.Visible = false;
                txtfe.Visible = false;
                txtbo.Visible = false;
                /////GIZEPAY///
                txtTxnCode.Visible = false;
                txtExternrefnum.Visible = false;
                txtInternrefnum.Visible = false;
                lblTxnCode.Visible = false;
                lblExternnum.Visible = false;
                lblInternnum.Visible = false;

                txtInputter.Visible = false;
                lblCreditAccount.Visible = false;
                lblInputter.Visible = false;
                txtCreditAccount.Visible = false;

                lbldebitacc.Visible = false;
                lblcreditref.Visible = false;
                lbldebitref.Visible = false;
                txtdebitacc.Visible = false;
                txtcreditref.Visible = false;
                txtdebitref.Visible = false;

                ////p2p
                lblp2pacc.Visible = false;
                lblp2pref.Visible = false;
                txtp2pacc.Visible = false;
                txtp2pref.Visible = false;


                //grdp2p.DataSource = null;
                //grdp2p.DataBind();

                //cashgo

                lblp2pacc.Visible = false;
                lblp2pref.Visible = false;
                txtp2pacc.Visible = false;
                txtp2pref.Visible = false;




                ////Inward rtgs
                lblirtref.Visible = false;
                lblirtprocess.Visible = false;
                lblirtrcrdsts.Visible = false;
                txtirtref.Visible = false;
                txtirtprocess.Visible = false;
                txtirtrcrdsts.Visible = false;


                ////Outward rtgs
                lblortgsref.Visible = false;
                lblortgsdbtacc.Visible = false;
                lblortgsdih_id.Visible = false;
                txtortgsref.Visible = false;
                txtortgsdbtacc.Visible = false;
                txtortgsdih_id.Visible = false;


                //outward cheque
                lblochqref.Visible = false;
                lblochqpayacc.Visible = false;
                lblochqno.Visible = false;
                lblochqrecacc.Visible = false;
                txtochqref.Visible = false;
                txtochqpayacc.Visible = false;
                txtochqno.Visible = false;
                txtochqrecacc.Visible = false;


                //Inward Cheque
                lblichqref.Visible = false;
                lblichqpayacc.Visible = false;
                lblichqrecacc.Visible = false;
                lblichqno.Visible = false;
                txtichqref.Visible = false;
                txtichqpayacc.Visible = false;
                txtichqrecacc.Visible = false;
                txtichqno.Visible = false;

                //Topup
                lbltopref.Visible = false;
                lbltopsendmob.Visible = false;
                lbltoprecmob.Visible = false;
                txttopref.Visible = false;
                txttopsendmob.Visible = false;
                txttoprecmob.Visible = false;



                //payment
                lblAuthorize.Visible = false;
                lblTerLoc.Visible = false;
                lblMerName.Visible = false;
                txtAuthorize.Visible = false;
                txtTerLoc.Visible = false;
                txtMerName.Visible = false;


                //Telebirr
                lblFTRefe.Visible = false;
                lblTeleRefe.Visible = false;
                lblPhone.Visible = false;
                txtTeleRefe.Visible = false;
                txtFTRefe.Visible = false;
                txtPhone.Visible = false;

                //dstv
                lblbankds.Visible = false;
                lblsmartds.Visible = false;
                txtbnkrefds.Visible = false;
                txtsmartds.Visible = false;

                //wxprx
                lblrefwx.Visible = false;
                lblaccwx.Visible = false;
                txtrefwx.Visible = false;
                txtaccwx.Visible = false;
            }
            else if (ddlTxntype.SelectedItem.Value == "17" || ddlTxntype.SelectedItem.Value == "18" || ddlTxntype.SelectedItem.Value == "19")
            {
                lblPAN.Visible = true;
                lblRRN.Visible = false;
                lblAuth.Visible = false;
                lblTerminal.Visible = false;
                lblTrace.Visible = false;
                txtPAN.Visible = true;
                txtRRN.Visible = false;
                txtAuth.Visible = false;
                txtTerminal.Visible = false;
                txtTrace.Visible = false;
                grvTran.Visible = false;
                lblamount.Visible = true;
                txtamount.Visible = true;
                grvTran.DataSource = null;
                grvTran.DataBind();
                lblfe.Visible = false;
                lblbo.Visible = false;
                txtfe.Visible = false;
                txtbo.Visible = false;
                /////GIZEPAY///
                txtTxnCode.Visible = false;
                txtExternrefnum.Visible = false;
                txtInternrefnum.Visible = false;
                lblTxnCode.Visible = false;
                lblExternnum.Visible = false;
                lblInternnum.Visible = false;

                txtInputter.Visible = false;
                lblCreditAccount.Visible = false;
                lblInputter.Visible = false;
                txtCreditAccount.Visible = false;

                lbldebitacc.Visible = false;
                lblcreditref.Visible = false;
                lbldebitref.Visible = false;
                txtdebitacc.Visible = false;
                txtcreditref.Visible = false;
                txtdebitref.Visible = false;

                ////p2p
                lblp2pacc.Visible = false;
                lblp2pref.Visible = false;
                txtp2pacc.Visible = false;
                txtp2pref.Visible = false;


                //grdp2p.DataSource = null;
                //grdp2p.DataBind();

                //cashgo

                lblp2pacc.Visible = false;
                lblp2pref.Visible = false;
                txtp2pacc.Visible = false;
                txtp2pref.Visible = false;




                ////Inward rtgs
                lblirtref.Visible = false;
                lblirtprocess.Visible = false;
                lblirtrcrdsts.Visible = false;
                txtirtref.Visible = false;
                txtirtprocess.Visible = false;
                txtirtrcrdsts.Visible = false;


                ////Outward rtgs
                lblortgsref.Visible = false;
                lblortgsdbtacc.Visible = false;
                lblortgsdih_id.Visible = false;
                txtortgsref.Visible = false;
                txtortgsdbtacc.Visible = false;
                txtortgsdih_id.Visible = false;


                //outward cheque
                lblochqref.Visible = false;
                lblochqpayacc.Visible = false;
                lblochqno.Visible = false;
                lblochqrecacc.Visible = false;
                txtochqref.Visible = false;
                txtochqpayacc.Visible = false;
                txtochqno.Visible = false;
                txtochqrecacc.Visible = false;


                //Inward Cheque
                lblichqref.Visible = false;
                lblichqpayacc.Visible = false;
                lblichqrecacc.Visible = false;
                lblichqno.Visible = false;
                txtichqref.Visible = false;
                txtichqpayacc.Visible = false;
                txtichqrecacc.Visible = false;
                txtichqno.Visible = false;

                //Topup
                lbltopref.Visible = false;
                lbltopsendmob.Visible = false;
                lbltoprecmob.Visible = false;
                txttopref.Visible = false;
                txttopsendmob.Visible = false;
                txttoprecmob.Visible = false;



                //payment
                lblAuthorize.Visible = false;
                lblTerLoc.Visible = false;
                lblMerName.Visible = false;
                txtAuthorize.Visible = false;
                txtTerLoc.Visible = false;
                txtMerName.Visible = false;


                //Telebirr
                lblFTRefe.Visible = false;
                lblTeleRefe.Visible = false;
                lblPhone.Visible = false;
                txtTeleRefe.Visible = false;
                txtFTRefe.Visible = false;
                txtPhone.Visible = false;

                //dstv
                lblbankds.Visible = false;
                lblsmartds.Visible = false;
                txtbnkrefds.Visible = false;
                txtsmartds.Visible = false;

                //wxprx
                lblrefwx.Visible = false;
                lblaccwx.Visible = false;
                txtrefwx.Visible = false;
                txtaccwx.Visible = false;
            }
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {

            if ((ddlTxntype.SelectedItem.Value == "0") || (ddlTxntype.SelectedItem.Value == "8"))
            {
                objTxn.ManipulateBinConfiguration(grvTran, ddlFinName.SelectedValue, ddlTxntype.SelectedItem.Text.ToString().Trim(), txtStartTransactionDate.Text.ToUpper(), txtEndTransactionDate.Text.ToUpper(), txtPAN.Text, txtRRN.Text, txtAuth.Text, txtTerminal.Text, txtTrace.Text, txtfe.Text, txtbo.Text);
            } //objTxn.GridPopulation(grvBin, ddlFinName.SelectedValue);
            else if (ddlTxntype.SelectedItem.Value == "1")
            {

                objTxn.ManipulateGizeConfiguration(grvTran, ddlFinName.SelectedValue, txtStartTransactionDate.Text.ToUpper(), txtEndTransactionDate.Text.ToUpper(), txtCreditAccount.Text, txtInputter.Text, txtTxnCode.Text, txtInternrefnum.Text, txtExternrefnum.Text, txtdebitacc.Text, txtcreditref.Text, txtdebitref.Text);

            }
            else if (ddlTxntype.SelectedItem.Value == "2")
            {
                objTxn.ManipulateP2PConfiguration(grvTran, ddlFinName.SelectedValue, txtStartTransactionDate.Text.ToUpper(), txtEndTransactionDate.Text.ToUpper(), txtp2pref.Text, txtp2pacc.Text);
            }
            else if (ddlTxntype.SelectedItem.Value == "3")
            {
                objTxn.ManipulateINWRDRTGSConfiguration(grvTran, ddlFinName.SelectedValue, txtStartTransactionDate.Text.ToUpper(), txtEndTransactionDate.Text.ToUpper(), txtirtref.Text, txtirtprocess.Text, txtirtrcrdsts.Text);
            }

            else if (ddlTxntype.SelectedItem.Value == "4")
            {
                objTxn.ManipulateOUTWRDRTGSConfiguration(grvTran, ddlFinName.SelectedValue, txtStartTransactionDate.Text.ToUpper(), txtEndTransactionDate.Text.ToUpper(), txtortgsref.Text, txtortgsdbtacc.Text, txtortgsdih_id.Text);
            }

            else if (ddlTxntype.SelectedItem.Value == "5")
            {
                objTxn.ManipulateOUTWRDCHEQUEConfiguration(grvTran, ddlFinName.SelectedValue, txtStartTransactionDate.Text.ToUpper(), txtEndTransactionDate.Text.ToUpper(), txtochqref.Text, txtochqpayacc.Text, txtochqno.Text, txtochqrecacc.Text);
            }

            else if (ddlTxntype.SelectedItem.Value == "6")
            {
                objTxn.ManipulateINWRDCHEQUEConfiguration(grvTran, ddlFinName.SelectedValue, txtStartTransactionDate.Text.ToUpper(), txtEndTransactionDate.Text.ToUpper(), txtichqref.Text, txtichqpayacc.Text, txtichqno.Text, txtichqrecacc.Text);
            }
            else if (ddlTxntype.SelectedItem.Value == "7")
            {
                objTxn.ManipulateTOPUPConfiguration(grvTran, ddlFinName.SelectedValue, txtStartTransactionDate.Text.ToUpper(), txtEndTransactionDate.Text.ToUpper(), txttopref.Text, txttopsendmob.Text, txttoprecmob.Text);
            }
            else if (ddlTxntype.SelectedItem.Value == "9")
            {
                objTxn.ManipulatePaymentGateConfiguration(grvTran, ddlFinName.SelectedValue, txtStartTransactionDate.Text.ToUpper(), txtEndTransactionDate.Text.ToUpper(), txtPAN.Text, txtAuthorize.Text, txtTerLoc.Text, txtMerName.Text);
            }
            else if (ddlTxntype.SelectedItem.Value == "10")
            {
                objTxn.ManipulateTeleBirrConfiguration(grvTran, ddlFinName.SelectedValue, txtStartTransactionDate.Text.ToUpper(), txtEndTransactionDate.Text.ToUpper(), txtFTRefe.Text, txtTeleRefe.Text, txtPhone.Text);
            }
            else if (ddlTxntype.SelectedItem.Value == "11")
            {
                objTxn.ManipulateCashGoConfiguration(grvTran, ddlFinName.SelectedValue, txtStartTransactionDate.Text.ToUpper(), txtEndTransactionDate.Text.ToUpper(), txtp2pref.Text, txtp2pacc.Text);
            }
            else if (ddlTxntype.SelectedItem.Value == "12")
            {
                objTxn.ManipulateDSTVConfiguration(grvTran, ddlFinName.SelectedValue, txtStartTransactionDate.Text.ToUpper(), txtEndTransactionDate.Text.ToUpper(), txtbnkrefds.Text, txtsmartds.Text);
            }
            else if (ddlTxntype.SelectedItem.Value == "13")
            {
                objTxn.ManipulateWXPRXConfiguration(grvTran, ddlFinName.SelectedValue, txtStartTransactionDate.Text.ToUpper(), txtEndTransactionDate.Text.ToUpper(), txtrefwx.Text, txtaccwx.Text);
            }
            else if (ddlTxntype.SelectedItem.Value == "14")
            {
                objTxn.Manipulateprepaid(grvTran, ddlFinName.SelectedValue, ddlTxntype.SelectedItem.Text.ToString().Trim(), txtStartTransactionDate.Text.ToUpper(), txtEndTransactionDate.Text.ToUpper(), "58597220", txtRRN.Text, txtAuth.Text, txtTerminal.Text, txtPAN.Text);
            }
            else if (ddlTxntype.SelectedItem.Value == "15")
            {
                objTxn.Manipulateprepaid(grvTran, ddlFinName.SelectedValue, ddlTxntype.SelectedItem.Text.ToString().Trim(), txtStartTransactionDate.Text.ToUpper(), txtEndTransactionDate.Text.ToUpper(), "42457600", txtRRN.Text, txtAuth.Text, txtTerminal.Text, txtPAN.Text);
            }
            else if (ddlTxntype.SelectedItem.Value == "16")
            {
                objTxn.Manipulateprepaid(grvTran, ddlFinName.SelectedValue, ddlTxntype.SelectedItem.Text.ToString().Trim(), txtStartTransactionDate.Text.ToUpper(), txtEndTransactionDate.Text.ToUpper(), "42457601", txtRRN.Text, txtAuth.Text, txtTerminal.Text, txtPAN.Text);
            }
            else if (ddlTxntype.SelectedItem.Value == "17")
            {
                objTxn.Manipulateprepaidload(grvTran, ddlFinName.SelectedValue, ddlTxntype.SelectedItem.Text.ToString().Trim(), txtStartTransactionDate.Text.ToUpper(), txtEndTransactionDate.Text.ToUpper(), "58597220", txtPAN.Text, txtamount.Text);
            }
            else if (ddlTxntype.SelectedItem.Value == "18")
            {
                objTxn.Manipulateprepaidload(grvTran, ddlFinName.SelectedValue, ddlTxntype.SelectedItem.Text.ToString().Trim(), txtStartTransactionDate.Text.ToUpper(), txtEndTransactionDate.Text.ToUpper(), "42457600", txtPAN.Text, txtamount.Text);
            }
            else if (ddlTxntype.SelectedItem.Value == "19")
            {
                objTxn.Manipulateprepaidload(grvTran, ddlFinName.SelectedValue, ddlTxntype.SelectedItem.Text.ToString().Trim(), txtStartTransactionDate.Text.ToUpper(), txtEndTransactionDate.Text.ToUpper(), "42457601", txtPAN.Text, txtamount.Text);
            }
            grvTran.Visible = true;

        }

        private void ShowMsg(string Msg)
        {
            lblMsg.Visible = true;
            if (Msg.Contains("^")) { lblMsg.ForeColor = System.Drawing.Color.Red; }
            else { lblMsg.ForeColor = System.Drawing.Color.Green; }
            if (Session["Mode"].ToString() == "M")
            {
                lblMsg.Text = Msg.ToString().Replace("^", "");
            }
            else if (Session["Mode"].ToString() == "C")
            {
                if (ddlReason.SelectedValue == "0")
                { lblMsg.Text = Msg.ToString().Replace("^", ""); }
                else
                { lblMsg.Text = Msg.ToString().Replace("^", ""); }
            }
            else
            { lblMsg.Text = Msg.ToString().Replace("^", ""); }
        }
        //protected void grvBin_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        lblMsg.Text = string.Empty;
        //        ViewState["Save_Flag"] = "Update";
        //        ddlFinName.ClearSelection();
        //        ddlFinName.Items.FindByText(grvBin.Rows[grvBin.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "")).Selected = true;
        //        //ddlEntityName.ClearSelection();
        //        //objTxn.BindEntityForBin(ddlEntityName, ddlFinName.SelectedValue, ScreenName);
        //        //ddlEntityName.Items.FindByText(grvBin.Rows[grvBin.SelectedIndex].Cells[1].Text.Replace("&nbsp;", "")).Selected = true;
        //        //txtBinID.Text = grvBin.Rows[grvBin.SelectedIndex].Cells[2].Text.Replace("&nbsp;", "");
        //        //ddlCardType.ClearSelection();
        //        //ddlCardType.Items.FindByText(grvBin.Rows[grvBin.SelectedIndex].Cells[3].Text.Replace("&nbsp;", "")).Selected = true;
        //        ViewState["KeyValue"] = grvBin.Rows[grvBin.SelectedIndex].Cells[11].Text.Replace("&nbsp;", "");
        //        ViewState["DelFlag"] = grvBin.Rows[grvBin.SelectedIndex].Cells[13].Text.Replace("&nbsp;", "");
        //        Session["Status"] = grvBin.SelectedRow.Cells[5].Text;
        //        //objTxn.Write("On grvInstitution_SelectedIndexChanged Showed the Institution Details in the corresponding Controls,'" + ddlFinName.SelectedValue.Trim() + "','" + ddlEntityName.SelectedValue.Trim() + "','" + txtBinID.Text + "'", Session["LogFileName"].ToString());
        //        lockTextBoxes();



        //            btnCancelInt.Visible = true;

        //    }
        //    catch (Exception ex)
        //    {
        //        if (!ex.Message.Contains("Thread was being aborted"))
        //        {
        //            objTxn.Write("GenConfig:-Exception: " + ex.Message, Session["LogFileName"].ToString());
        //        }
        //    }
        //}
        void lockTextBoxes()
        {

            if (ddlTxntype.SelectedItem.Value == "1")
            {

                //    if (Session["Mode"].ToString() == "M")
                //    {
                //        btnNewInt.Visible = true;
                //        btnNewInt.Enabled = true;
                //        btnEditInt.Visible = false;
                //        btnSaveInt.Visible = false;
                //        btnDeleteInt.Visible = false;

                //        ddlFinName.Enabled = false;
                //        txtBinID.Enabled = false;
                //        ddlEntityName.Enabled = false;
                //        ddlCardType.Enabled = false;
                //    }
                //    else if (Session["Mode"].ToString() == "C")
                //    {
                //        btnSaveInt.Visible = true;
                //        btnDeleteInt.Visible = true;
                //        btnSaveInt.Text = "Authorize";
                //        btnDeleteInt.Text = "De-Authorize";
                //        btnNewInt.Visible = false;
                //        btnEditInt.Visible = false;
                //        ddlFinName.Enabled = true;
                //        btnCancelInt.Visible = false;

                //        ddlFinName.Enabled = false;
                //        txtBinID.Enabled = false;
                //        ddlEntityName.Enabled = false;
                //        ddlCardType.Enabled = false;

                //        lblReason.Visible = false;
                //        ddlReason.Visible = false;
                //        ddlReason.Enabled = false;
                //        txtRemarks.Enabled = false;
                //        txtRemarks.Visible = false;
                //        lblRemark.Visible = false;

                //        ddlReason.SelectedIndex = -1;
                //        txtRemarks.Text = string.Empty;


                //    }
                //    else
                //    {
                //        btnEditInt.Visible = false;
                //        btnDeleteInt.Visible = false;
                //        btnSaveInt.Visible = false;
                //        ddlFinName.Enabled = false;
                //        txtBinID.Enabled = false;
                //        ddlEntityName.Enabled = false;
                //        ddlCardType.Enabled = false;
                //        btnNewInt.Visible = true;
                //    }

            }
        }
        void unlockTextBoxes()
        {


        }
        private void clearAll()
        {
            lockTextBoxes();
            objTxn.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());
            ddlFinName.Focus();
            //txtBinID.Text = "";
            //grvBin.Enabled = true;
            //grvBin.SelectedIndex = -1;
            ddlFinName.SelectedValue = "0";
            // ddlEntityName.SelectedValue = "0";
            // //txtBinID.Enabled = false;
            // //ddlCardType.SelectedValue = "0";
            // ddlEntityName.Enabled = false;
            //// ddlCardType.Enabled = false;
            txtRemarks.Text = string.Empty;

        }

        protected void ddlFinName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlFinName.SelectedValue != "0")
            {
                //grvBin.Enabled = true;
                //grvBin.SelectedIndex = -1;
                //objTxn.BindEntityForBin(ddlEntityName, ddlFinName.SelectedValue, ScreenName);
            }
            else
            {
                //ddlEntityName.SelectedIndex = -1;
                // ddlCardType.SelectedIndex = -1;
                // txtBinID.Text = string.Empty;
            }
            //grvBin.Visible = true;
            //objTxn.GridPopulation(grvBin, ddlFinName.SelectedValue);
        }

        //Btnexport_Click

        protected void Btnexport_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            if ((ddlTxntype.SelectedItem.Value == "0") || (ddlTxntype.SelectedItem.Value == "8"))
            {
                dt = objTxn.ManipulateBinConfiguration(grvTran, ddlFinName.SelectedValue, ddlTxntype.SelectedItem.Text.ToString().Trim(), txtStartTransactionDate.Text.ToUpper(), txtEndTransactionDate.Text.ToUpper(), txtPAN.Text, txtRRN.Text, txtAuth.Text, txtTerminal.Text, txtTrace.Text, txtfe.Text, txtbo.Text);
            } //objTxn.GridPopulation(grvBin, ddlFinName.SelectedValue);
            else if (ddlTxntype.SelectedItem.Value == "1")
            {

                dt = objTxn.ManipulateGizeConfiguration(grvTran, ddlFinName.SelectedValue, txtStartTransactionDate.Text.ToUpper(), txtEndTransactionDate.Text.ToUpper(), txtCreditAccount.Text, txtInputter.Text, txtTxnCode.Text, txtInternrefnum.Text, txtExternrefnum.Text, txtdebitacc.Text, txtcreditref.Text, txtdebitref.Text);

            }
            else if (ddlTxntype.SelectedItem.Value == "2")
            {
                dt = objTxn.ManipulateP2PConfiguration(grvTran, ddlFinName.SelectedValue, txtStartTransactionDate.Text.ToUpper(), txtEndTransactionDate.Text.ToUpper(), txtp2pref.Text, txtp2pacc.Text);
            }
            else if (ddlTxntype.SelectedItem.Value == "3")
            {
                dt = objTxn.ManipulateINWRDRTGSConfiguration(grvTran, ddlFinName.SelectedValue, txtStartTransactionDate.Text.ToUpper(), txtEndTransactionDate.Text.ToUpper(), txtirtref.Text, txtirtprocess.Text, txtirtrcrdsts.Text);
            }

            else if (ddlTxntype.SelectedItem.Value == "4")
            {
                dt = objTxn.ManipulateOUTWRDRTGSConfiguration(grvTran, ddlFinName.SelectedValue, txtStartTransactionDate.Text.ToUpper(), txtEndTransactionDate.Text.ToUpper(), txtortgsref.Text, txtortgsdbtacc.Text, txtortgsdih_id.Text);
            }

            else if (ddlTxntype.SelectedItem.Value == "5")
            {
                dt = objTxn.ManipulateOUTWRDCHEQUEConfiguration(grvTran, ddlFinName.SelectedValue, txtStartTransactionDate.Text.ToUpper(), txtEndTransactionDate.Text.ToUpper(), txtochqref.Text, txtochqpayacc.Text, txtochqno.Text, txtochqrecacc.Text);
            }

            else if (ddlTxntype.SelectedItem.Value == "6")
            {
                dt = objTxn.ManipulateINWRDCHEQUEConfiguration(grvTran, ddlFinName.SelectedValue, txtStartTransactionDate.Text.ToUpper(), txtEndTransactionDate.Text.ToUpper(), txtichqref.Text, txtichqpayacc.Text, txtichqno.Text, txtichqrecacc.Text);
            }
            else if (ddlTxntype.SelectedItem.Value == "7")
            {
                dt = objTxn.ManipulateTOPUPConfiguration(grvTran, ddlFinName.SelectedValue, txtStartTransactionDate.Text.ToUpper(), txtEndTransactionDate.Text.ToUpper(), txttopref.Text, txttopsendmob.Text, txttoprecmob.Text);
            }
            else if (ddlTxntype.SelectedItem.Value == "9")
            {
                dt = objTxn.ManipulatePaymentGateConfiguration(grvTran, ddlFinName.SelectedValue, txtStartTransactionDate.Text.ToUpper(), txtEndTransactionDate.Text.ToUpper(), txtPAN.Text, txtAuthorize.Text, txtTerLoc.Text, txtMerName.Text);
            }
            else if (ddlTxntype.SelectedItem.Value == "10")
            {
                dt = objTxn.ManipulateTeleBirrConfiguration(grvTran, ddlFinName.SelectedValue, txtStartTransactionDate.Text.ToUpper(), txtEndTransactionDate.Text.ToUpper(), txtFTRefe.Text, txtTeleRefe.Text, txtPhone.Text);
            }
            else if (ddlTxntype.SelectedItem.Value == "11")
            {
                dt = objTxn.ManipulateCashGoConfiguration(grvTran, ddlFinName.SelectedValue, txtStartTransactionDate.Text.ToUpper(), txtEndTransactionDate.Text.ToUpper(), txtp2pref.Text, txtp2pacc.Text);
            }
            else if (ddlTxntype.SelectedItem.Value == "12")
            {
                dt = objTxn.ManipulateDSTVConfiguration(grvTran, ddlFinName.SelectedValue, txtStartTransactionDate.Text.ToUpper(), txtEndTransactionDate.Text.ToUpper(), txtbnkrefds.Text, txtsmartds.Text);
            }
            else if (ddlTxntype.SelectedItem.Value == "13")
            {
                dt = objTxn.ManipulateWXPRXConfiguration(grvTran, ddlFinName.SelectedValue, txtStartTransactionDate.Text.ToUpper(), txtEndTransactionDate.Text.ToUpper(), txtrefwx.Text, txtaccwx.Text);
            }


            char quates = '\'';
            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "\"" + "Transaction Enquiry Status" + ".xls" + "\""));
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