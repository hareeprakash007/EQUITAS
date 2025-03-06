using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using Recon_Configuration;
using System.Drawing;
using System.Data;


namespace StarRECON
{
    public partial class Config_UPI_Lite_Tally : System.Web.UI.Page
    {
        private string ScreenName = "UPI Lite Balance Tally";
        Upi_lite_balance objupi = new Upi_lite_balance();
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
                    lockboxes();
                    lblLRN.Visible = true;
                    txtLRN.Visible = true;
                    ViewState["SettlementToDate"] = "";


                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objupi.Write("FinDetailConfig:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }

        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {

            DataTable dt = new DataTable();
            string Fdate = txtDate.Text;
            string LRN = txtLRN.Text;
            if (grvupilite.Rows.Count > 1)
            {
                objupi.updateupilite(txtDate.Text, txtLRN.Text, txtNPCI.Text, txtLITEBALANCE.Text, txtDIFFERENCE.Text, txtRemarks.Text);
                Clear();
                dt = objupi.grvpopulation(grvupilite, Fdate, string.Empty);
                
                unlockboxes();
                grvupilite.SelectedIndex = -1;

            }
            else if (grvupilite.Rows.Count == 1)
            {
                objupi.updateupilite(txtDate.Text, txtLRN.Text, txtNPCI.Text, txtLITEBALANCE.Text, txtDIFFERENCE.Text, txtRemarks.Text);
                Clear();
                dt = objupi.grvpopulation(grvupilite, Fdate, LRN);
                lockboxes();
                txtDate.Enabled = true;
                lblLRN.Visible = true;
                txtLRN.Visible = true;
                txtLRN.Enabled = true;
                btnFilter.Visible = true;
                grvupilite.Visible = false;
            }
            Clear();
            txtDate.Text = string.Empty;
            txtRemarks.Enabled = false;
            lblMsg.Visible = true;
            lblMsg.Text = "UPI Lite Balance Amount Tallied...!";
            lblMsg.ForeColor = System.Drawing.Color.Green;

        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            ViewState["SettlementToDate"] = txtDate.Text;
            objupi.grvpopulation(grvupilite, txtDate.Text, txtLRN.Text);
            lockboxes();
            txtDate.Text = string.Empty;
            txtLRN.Text = string.Empty;
            lblLRN.Visible = true;
            txtLRN.Visible = true;




        }
        protected void grvupilite_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                unlockboxes();
                Disableboxes();
                txtDate.Text = grvupilite.Rows[grvupilite.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "");
                txtLRN.Text = grvupilite.Rows[grvupilite.SelectedIndex].Cells[1].Text.Replace("&nbsp;", "");
                txtNPCI.Text = grvupilite.Rows[grvupilite.SelectedIndex].Cells[2].Text.Replace("&nbsp;", "");
                txtLITEBALANCE.Text = grvupilite.Rows[grvupilite.SelectedIndex].Cells[3].Text.Replace("&nbsp;", "");
                txtDIFFERENCE.Text = grvupilite.Rows[grvupilite.SelectedIndex].Cells[4].Text.Replace("&nbsp;", "");
                txtRemarks.Text = grvupilite.Rows[grvupilite.SelectedIndex].Cells[5].Text.Replace("&nbsp;", "");
                btnupdate.Visible = true;
                txtRemarks.Enabled = true;
                btnFilter.Visible = false;

            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objupi.Write("GenConfig:-Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }

        }
        public void Disableboxes()
        {
            txtDate.Enabled = false;
            txtLRN.Enabled = false;
            txtNPCI.Enabled = false;
            txtLITEBALANCE.Enabled = false;
            txtDIFFERENCE.Enabled = false;
            txtRemarks.Enabled = false;

        }
        public void lockboxes()
        {
            lblLRN.Visible = false;
            txtLRN.Visible = false;
            lblNPCIAMOUNT.Visible = false;
            txtNPCI.Visible = false;
            lblLITEBALANCE.Visible = false;
            txtLITEBALANCE.Visible = false;
            lblDifference.Visible = false;
            txtDIFFERENCE.Visible = false;
            lblRemarks.Visible = false;
            txtRemarks.Visible = false;
            btnupdate.Visible = false;
        }
        public void unlockboxes()
        {
            lblLRN.Visible = true;
            txtLRN.Visible = true;
            lblNPCIAMOUNT.Visible = true;
            txtNPCI.Visible = true;
            lblLITEBALANCE.Visible = true;
            txtLITEBALANCE.Visible = true;
            lblDifference.Visible = true;
            txtDIFFERENCE.Visible = true;
            lblRemarks.Visible = true;
            txtRemarks.Visible = true;

        }
        public void Clear()
        {
            txtDate.Text = string.Empty;
            txtDIFFERENCE.Text = string.Empty;
            txtLITEBALANCE.Text = string.Empty;
            txtLRN.Text = string.Empty;
            txtNPCI.Text = string.Empty;
            txtRemarks.Text = string.Empty;
        }
    }
}