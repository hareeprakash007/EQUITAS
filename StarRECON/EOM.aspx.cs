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
using Recon_TaskOperations;
namespace StarRecon
{
    public partial class EOM : System.Web.UI.Page
    {
        BL_BRS_EOM objCur = new BL_BRS_EOM();
        BL_Task_Extract_Upload objTask = new BL_Task_Extract_Upload();

        public string freezeStatus = "unknown";

        public string freezeDate = "---";

        string eomDirLocPath = "";
        
        string ScreenName = "EOM";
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
                    objTask.createDirectory(new string[] { "EOM" }, "Files");
                    objTask.createDirectory(new string[] { HttpContext.Current.Session["UserName"].ToString() }, @"Files\EOM\");
                    
                }
                RefreshIt();
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }


        private void RefreshIt()
        {
            eomDirLocPath = Server.MapPath(@"Files\EOM\") + HttpContext.Current.Session["UserName"].ToString() + "\\";
            freezeStatus = objCur.GetFreezeReleaseStatus();
            freezeDate = objCur.GetFreezedDate();
            btnFreeze.Enabled = (freezeStatus != "Freezed");
            btnRelease.Enabled = (freezeStatus == "Freezed");
            btnGenerateRpt.Enabled = (freezeStatus == "Freezed");
            objCur.GridPopulation(grvEOMRpt, eomDirLocPath);
        }

        public static string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return System.Convert.ToBase64String(plainTextBytes);
        }

        public static string Base64Decode(string base64EncodedData)
        {
            var base64EncodedBytes = System.Convert.FromBase64String(base64EncodedData);
            return System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
        }

        protected void btnFreeze_Click(object sender, EventArgs e)
        {
            string freezeEOM=objCur.FreezeEOM();
            if (freezeEOM == "")
            {
                RefreshIt();
                ShowAlertMsg("Freezed successfully!");
            }
            else{
                ShowAlertMsg("Error occurred! We could not freeze EOM.");
            }
        }


        protected void btnRelease_Click(object sender, EventArgs e)
        {
            string releaseEOM=objCur.ReleaseEOM();
            if (releaseEOM=="")
            {
                RefreshIt();
                ShowAlertMsg("Released successfully!");
            }
            else{
                ShowAlertMsg("Error occurred! We could not release EOM.");
            }
            
        }

        protected void btnGenerateRpt_Click(object sender, EventArgs e)
        {
            string genRptEOM = objCur.GenerateRptEOM(eomDirLocPath);
            if (genRptEOM == "")
            {
                RefreshIt();
                ShowAlertMsg("Generated successfully! You can download it from listed table.");
            }
            else
            {
                ShowAlertMsg("Error occurred! We could not generate EOM report.");
            }
        }

        private void ShowAlertMsg(string Msg)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
        }


        protected void grvEOMRpt_SelectedIndexChanged(object sender, EventArgs e)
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

        protected void grvEOMRpt_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                //e.Row.Cells[5].Text = "Select For Edit/Delete";
            }
            else
            {
                if(e.Row.DataItem!=null){
                    if (e.Row.Cells[1].Text.Trim() != "")
                    {
                        e.Row.Cells[1].Text = "<a href=\"Download.aspx?typeDwld=EOM&f=" + Base64Encode(e.Row.Cells[1].Text.Trim()) + "\" target=\"_blank\">Download</a>";
                    }
                    else
                    {
                        e.Row.Cells[1].Text = "Download";
                    }
                }
            }
        }
    }
}