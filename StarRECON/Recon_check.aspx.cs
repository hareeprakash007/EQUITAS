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
    public partial class Recon_check : System.Web.UI.Page
    {
        BL_RECON_CHECK objCur = new BL_RECON_CHECK();
        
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
                    objCur.GridPopulation(grvReconcheck);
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

        protected void grvReconcheck_SelectedIndexChanged(object sender, EventArgs e)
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
            lblmsg2.Visible = true;
            if (Msg.Contains("^")) { lblmsg2.ForeColor = System.Drawing.Color.Red; }
            else
            {
                lblmsg2.ForeColor = System.Drawing.Color.Red;
                lblmsg2.Text = Msg.ToString().Replace("^", "");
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

        protected void grvReconcheck_RowDataBound(object sender, GridViewRowEventArgs e)
        {
         
        }

        protected void btnreconrun_Click(object sender, EventArgs e)
        {

            GridViewRow gvRow = (GridViewRow)(sender as Control).Parent.Parent;
            int index = gvRow.RowIndex;

            string FIN_ID = grvReconcheck.Rows[index].Cells[0].Text;
            string PROCEDURE_NAME = grvReconcheck.Rows[index].Cells[1].Text;
            string TYPE = grvReconcheck.Rows[index].Cells[2].Text;
            try
            {
                objCur.RUN_RECON(FIN_ID, PROCEDURE_NAME, TYPE);
                objCur.GridPopulation(grvReconcheck);
            }
            catch(Exception ex)
            {
                ShowMsg(ex.Message);
               // ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
            }

        }

        protected void btnreason_Click(object sender, EventArgs e)
        {

            GridViewRow gvRow = (GridViewRow)(sender as Control).Parent.Parent;
            int index = gvRow.RowIndex;
            DataTable dt = new DataTable();
            string FIN_ID = grvReconcheck.Rows[index].Cells[0].Text;
            string PROCEDURE_NAME = grvReconcheck.Rows[index].Cells[1].Text;
            string TYPE = grvReconcheck.Rows[index].Cells[2].Text;
            try
            {
               dt= objCur.REASON_CHECK(FIN_ID, PROCEDURE_NAME, TYPE);
              for(int i=0;i<dt.Rows.Count;i++)
               {
                   txterror.Text += dt.Rows[i]["message"].ToString() + "\n ";
                 
               }
              this.ModalPopupViewFile.Show();
            }
            catch (Exception ex)
            {
                ShowMsg(ex.Message);
                // ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
            }

        }
    }
}