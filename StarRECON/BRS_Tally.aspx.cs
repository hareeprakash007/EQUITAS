using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.OracleClient;
using System.Data.SqlClient;
using ReconDAL;
using Recon_Configuration;
using System.Xml;
using System.IO;
using System.Text;
using System.Web.UI.HtmlControls;
using Recon_Common;
using System.Text.RegularExpressions;
using System.Drawing;
namespace StarRecon
{
    public partial class BRS_Tally : System.Web.UI.Page
    {
        BL_BRS_TALLY objCur = new BL_BRS_TALLY();
        
        string ScreenName = "Manage Menu";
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
                HtmlGenericControl DivContent = (HtmlGenericControl)Master.FindControl("DivMasterContent");
                DivContent.Style.Add("height", "600px");
                if (!IsPostBack)
                {
                    objCur.GridPopulation(grvMenuConfig);
                   objCur.GridPopamtmissmatch1(gramtmiss1);
                    objCur.GridPopamtmissmatch2(gramtmiss2);
                    objCur.GridPopamtmissmatch3(gramtmiss3);
                    objCur.GridPoptxnpresent1(gvpresent1);
                    objCur.GridPoptxnpresent2(gvpresent2);
                    objCur.GridPoptxnpresent3(gvpresent3);
                    objCur.GridPopterminalpres1(grterminalmiss1);
                    objCur.GridPopterminalpres2(grterminalmiss2);


                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }

        protected void grvMenuConfig_SelectedIndexChanged(object sender, EventArgs e)
        {

            try
            {

            }
            
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }


        protected void gramtmiss1_SelectedIndexChanged(object sender, EventArgs e)
        {

            try
            {

            }

            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }
        protected void gramtmiss2_SelectedIndexChanged(object sender, EventArgs e)
        {

            try
            {

            }

            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }
        protected void gramtmiss3_SelectedIndexChanged(object sender, EventArgs e)
        {

            try
            {

            }

            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }

        protected void gvpresent2_SelectedIndexChanged(object sender, EventArgs e)
        {

            try
            {

            }

            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }

        protected void gvpresent1_SelectedIndexChanged(object sender, EventArgs e)
        {

            try
            {

            }

            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }
        protected void gvpresent3_SelectedIndexChanged(object sender, EventArgs e)
        {

            try
            {

            }

            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }

        protected void grterminalmiss2_SelectedIndexChanged(object sender, EventArgs e)
        {

            try
            {

            }

            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }

        protected void btnstmtrollback_Click(object sender, EventArgs e)
        {
            objCur.stmtencrollback(hdnencdupUnique.Value.Trim(','), hdnencdupentity.Value.Trim(','));
            objCur.GridPopamtmissmatch1(gramtmiss1);
             ShowMsg("Rollback done successfully");
             hdnencdupUnique.Value = "";
             hdnencdupentity.Value = "";
           
        }

        protected void btnencrollback_Click(object sender, EventArgs e)
        {
            objCur.stmtencrollback(hdngldupUnique.Value.Trim(','), hdngldupentity.Value.Trim(','));
            objCur.GridPopamtmissmatch2(gramtmiss2);
            ShowMsg("Rollback done successfully");
            hdnencdupUnique.Value = "";
            hdnencdupentity.Value = "";
        }

        protected void btnglrollback_Click(object sender, EventArgs e)
        {
            objCur.stmtencrollback(hdnStmtdupUnique.Value.Trim(','), hdnStmtdupentity.Value.Trim(','));
            objCur.GridPopamtmissmatch3(gramtmiss3);
            ShowMsg("Rollback done successfully");
            hdnencdupUnique.Value = "";
            hdnencdupentity.Value = "";
        }

        protected void grterminalmiss1_SelectedIndexChanged(object sender, EventArgs e)
        {

            try
            {

            }

            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }


        protected void gramtmiss1_RowDataBound(object sender, EventArgs e)
        {

            try
            {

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
            else
            {
                lblMsg.ForeColor = System.Drawing.Color.Green;
                lblMsg.Text = Msg.ToString().Replace("^", "");
            }
        }
       

        public void ClearAll()
        {
          
        }

        void lockTextBoxes()
        {
          
               
        }

        void unlockTextBoxes()
        {
           
        }
        
        protected void grvMenuConfig_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                //e.Row.Cells[5].Text = "Select For Edit/Delete";
            }
            else
            {
                if (e.Row.Cells[1].Text.Trim() == "YES")
                {
                    e.Row.Cells[1].Text = "<div class=\"ind-container\"><span class=\"indicator-button indicator-button-green\">&check;</span></div>";
                }
                else if (e.Row.Cells[1].Text.Trim() == "NOT")
                {
                    e.Row.Cells[1].Text = "<div class=\"ind-container\"><span class=\"indicator-button indicator-button-yellow\">&#33;</span></div>";
                }
                else
                {
                    e.Row.Cells[1].Text = "<div class=\"ind-container\"><span class=\"indicator-button indicator-button-red\">&times;</span></div>";
                }

                if (e.Row.Cells[2].Text.Trim() == "YES")
                {
                    e.Row.Cells[2].Text = "<div class=\"ind-container\"><span class=\"indicator-button indicator-button-green\">&check;</span></div>";
                }
                else if (e.Row.Cells[2].Text.Trim() == "NOT")
                {
                    e.Row.Cells[2].Text = "<div class=\"ind-container\"><span class=\"indicator-button indicator-button-yellow\">&#33;</span></div>";
                }
                else
                {
                    e.Row.Cells[2].Text = "<div class=\"ind-container\"><span class=\"indicator-button indicator-button-red\">&times;</span></div>";
                }

                if (e.Row.Cells[3].Text.Trim() == "YES")
                {
                    e.Row.Cells[3].Text = "<div class=\"ind-container\"><span class=\"indicator-button indicator-button-green\">&check;</span></div>";
                }
                else if (e.Row.Cells[3].Text.Trim() == "NOT")
                {
                    e.Row.Cells[3].Text = "<div class=\"ind-container\"><span class=\"indicator-button indicator-button-yellow\">&#33;</span></div>";
                }
                else
                {
                    e.Row.Cells[3].Text = "<div class=\"ind-container\"><span class=\"indicator-button indicator-button-red\">&times;</span></div>";
                }

                if (e.Row.Cells[4].Text.Trim() == "YES")
                {
                    e.Row.Cells[4].Text = "<div class=\"ind-container\"><span class=\"indicator-button indicator-button-green\">&check;</span></div>";
                }
                else if (e.Row.Cells[4].Text.Trim() == "NOT")
                {
                    e.Row.Cells[4].Text = "<div class=\"ind-container\"><span class=\"indicator-button indicator-button-yellow\">&#33;</span></div>";
                }
                else
                {
                    e.Row.Cells[4].Text = "<div class=\"ind-container\"><span class=\"indicator-button indicator-button-red\">&times;</span></div>";
                }

                if (e.Row.Cells[5].Text.Trim() == "INCOMPLETED")
                {
                    e.Row.Cells[5].Text = "<div style=\"text-align:center; color:red;font-weight:bold\">INCOMPLETED</div>";
                }
                else
                {
                    e.Row.Cells[5].Text = "<div style=\"text-align:center;\">" + e.Row.Cells[5].Text + "</div>";
                }
            }
        }
    }
}