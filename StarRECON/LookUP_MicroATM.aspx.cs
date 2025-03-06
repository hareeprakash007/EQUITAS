using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;
using System.Drawing;

namespace StarRECON
{
    public partial class LookUP_MicroATM : System.Web.UI.Page
    {
        private string ScreenName = "Micro ATM Configuration Page";
        MicroATM objMicroATM = new MicroATM();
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
                    lockTextBoxes();
                    objMicroATM.GridPopulation(grvBin, Session["FinId"].ToString());
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objMicroATM.Write("MicroATMConfig:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }

        }
        void lockTextBoxes()
        {
            btnEditInt.Visible = false;
            btnDeleteInt.Visible = false;
            btnSaveInt.Visible = false;
            txtPartner.Enabled = false;
            txtInterchange.Enabled = false;
            txtBankShare.Enabled = false;
            txtCardAcceptorID.Enabled = false;
            txtTDS.Enabled = false;
            btnNewInt.Visible = true;
        }

        private void clearAll()
        {
            lockTextBoxes();
            objMicroATM.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());
            txtPartner.Focus();
            txtPartner.Text = "";
            grvBin.Enabled = true;
            grvBin.SelectedIndex = -1;
            txtInterchange.Text = "";
            txtBankShare.Text = "";
            txtCardAcceptorID.Text = "";
            txtTDS.Text = "";
        }
        void unlockTextBoxes()
        {

            txtPartner.Enabled = true;
            txtInterchange.Enabled = true;
            txtBankShare.Enabled = true;
            txtCardAcceptorID.Enabled = true;
            txtTDS.Enabled = true;

        }
        protected void btnNew_Click(object sender, EventArgs e)
        {
            clearAll();
            grvBin.Enabled = false;
            btnNewInt.Visible = false;
            btnEditInt.Visible = false;
            btnSaveInt.Visible = true;
            btnSaveInt.Text = "Save";
            btnDeleteInt.Visible = false;
            ViewState["Save_Flag"] = "Insert";
            unlockTextBoxes();
            lblMsg.Text = string.Empty;
        }

        protected void btnEdit_Click(object sender, EventArgs e)
        {
            ViewState["Save_Flag"] = "Update";
            unlockTextBoxes();
            //grvBin.SelectedIndex = -1;
            grvBin.Enabled = false;
            btnNewInt.Visible = false;
            btnDeleteInt.Visible = false;
            btnEditInt.Visible = false;
            btnSaveInt.Visible = true;
            btnSaveInt.Text = "Update";
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            
            try
            {
                if (Session["Mode"].ToString() == "M")
                {

                    objMicroATM.GridPopulation(grvBin, Session["FinId"].ToString());
                }
                else if (Session["Mode"].ToString() == "D")
                {
                    if (ViewState["Save_Flag"].ToString() == "Insert")
                    {
                        //if (!objMicroATM.checkMicroATM())
                        //{
                        ShowMsg(objMicroATM.InsertMicroATMDetails(txtPartner.Text, txtInterchange.Text, txtBankShare.Text, txtCardAcceptorID.Text, txtTDS.Text, "Insert", string.Empty));
                        objMicroATM.GridPopulation(grvBin, Session["FinId"].ToString());
                        //}
                        //else
                        //{
                        //    lblMsg.Visible = true;
                        //    lblMsg.Text = "Process Details Already Exist";
                        //    lblMsg.ForeColor = Color.Red;
                        //}
                    }
                    else if (ViewState["Save_Flag"].ToString() == "Update")
                    {
                        ShowMsg(objMicroATM.InsertMicroATMDetails(txtPartner.Text, txtInterchange.Text, txtBankShare.Text, txtCardAcceptorID.Text, txtTDS.Text, "Update", ViewState["KeyValue"].ToString()));
                        objMicroATM.GridPopulation(grvBin, Session["FinId"].ToString());
                    }
                }
                else if (Session["Mode"].ToString() == "C")
                {
                    objMicroATM.GridPopulation(grvBin, Session["FinId"].ToString());
                }
                else
                {
                    objMicroATM.GridPopulation(grvBin, Session["FinId"].ToString());
                }
                clearAll();
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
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
                 lblMsg.Text = Msg.ToString().Replace("^", ""); 
                 
            }
            else
            { lblMsg.Text = Msg.ToString().Replace("^", ""); }
        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {


            clearAll();
            lockTextBoxes();


        }
        protected void grvBin_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                if (Session["Mode"].ToString() == "C")
                {
                    e.Row.Cells[6].Text = "Select";
                }
                else
                {
                    e.Row.Cells[6].Text = "Select For Edit";
                }
            }


        }
        protected void grvBin_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                lblMsg.Text = string.Empty;
                ViewState["Save_Flag"] = "Update";


                txtPartner.Text = grvBin.Rows[grvBin.SelectedIndex].Cells[1].Text.Replace("&nbsp;", "");
                txtInterchange.Text = grvBin.Rows[grvBin.SelectedIndex].Cells[2].Text.Replace("&nbsp;", "");
                txtBankShare.Text = grvBin.Rows[grvBin.SelectedIndex].Cells[3].Text.Replace("&nbsp;", "");
                txtCardAcceptorID.Text = grvBin.Rows[grvBin.SelectedIndex].Cells[4].Text.Replace("&nbsp;", "");
                txtTDS.Text = grvBin.Rows[grvBin.SelectedIndex].Cells[5].Text.Replace("&nbsp;", "");
                ViewState["KeyValue"] = grvBin.Rows[grvBin.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "");
                string Keyy = ViewState["KeyValue"].ToString();
                objMicroATM.Write("");
                lockTextBoxes();

                btnNewInt.Visible = false;
                btnEditInt.Visible = true;
                btnDeleteInt.Visible = false;
                btnCancelInt.Visible = true;
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objMicroATM.Write("Micro ATM:-Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }
    }
}