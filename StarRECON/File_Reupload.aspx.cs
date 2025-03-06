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
    public partial class File_Reupload : System.Web.UI.Page
    {
        BL_FILE_REUPLOAD objCur = new BL_FILE_REUPLOAD();
        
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
                    objCur.GridPopulation(grvFilesUpload);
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

        protected void grvFilesUpload_SelectedIndexChanged(object sender, EventArgs e)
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

        protected void grvFilesUpload_RowDataBound(object sender, GridViewRowEventArgs e)
        {
         
        }

        protected void btn_reupload_Click(object sender, EventArgs e)
        {

            GridViewRow gvRow = (GridViewRow)(sender as Control).Parent.Parent;
            int index = gvRow.RowIndex;

            string user_id = grvFilesUpload.Rows[index].Cells[1].Text;
            string table_name = grvFilesUpload.Rows[index].Cells[3].Text;
            string upload_fname = grvFilesUpload.Rows[index].Cells[4].Text;
            try
            {
                objCur.FilReupload(user_id, table_name, upload_fname);
                objCur.GridPopulation(grvFilesUpload);
            }
            catch(Exception ex)
            {
                ShowMsg(ex.Message);
               // ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
            }

        }
    }
}