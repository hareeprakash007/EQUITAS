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
using System.Diagnostics;
namespace StarRecon
{
    public partial class FIleWatcherCheck : System.Web.UI.Page
    {
        FILECHECKER objCur = new FILECHECKER();
        BL_Task_Extract_Upload objTask = new BL_Task_Extract_Upload();

        public string fWStatus = "unknown";

        public string freezeDate = "---";

        string eomDirLocPath = "";

        string ScreenName = "FIleWatcherCheck";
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
                    RefreshIt();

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


        private void RefreshIt()
        {
            string consoleAppName = "Filesystemwatcher";
            bool isRunning = Process.GetProcessesByName(consoleAppName).Any();

            if (isRunning)
            {
                fWStatus = "File System Watcher Already Running";
            }

            else
            {
                fWStatus = "File System watcher not running";
            }
          
        }


        protected void btnFWON_Click(object sender, EventArgs e)
        {
            string consoleAppPath = objCur.GetFilewatcherpath();
            string consoleAppName = "Filesystemwatcher";
            bool isRunning = Process.GetProcessesByName(consoleAppName).Any();
            if (consoleAppPath != "" && isRunning==false)
            {
                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = consoleAppPath,
                    UseShellExecute = false
                };
                Process process = Process.Start(startInfo);
                fWStatus = "File System watcher started running";

            }
            else if (consoleAppPath != "" && isRunning)
            {
                ShowAlertMsg("File watcher Already Running");
            }
            else{
                ShowAlertMsg("Error occurred! We could not Find the FIlewatcher Path.");
            }
        }


        protected void btnFWOFF_Click(object sender, EventArgs e)
        {
            string consoleAppName = "Filesystemwatcher";
            Process[] runningProcesses = Process.GetProcessesByName(consoleAppName);
            foreach (Process proc in runningProcesses)
            {
                // Check if the process has not exited
                if (!proc.HasExited)
                {
                    // Kill the process
                    proc.Kill();
                    fWStatus = "File System watcher stopped running";
                }
            }
            
        }


        private void ShowAlertMsg(string Msg)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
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

      
    }
}