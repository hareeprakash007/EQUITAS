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
    public partial class Download : System.Web.UI.Page
    {

        BL_BRS_DOWNLOAD objCur = new BL_BRS_DOWNLOAD();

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
                Response.Clear();
                string urlPathQuery = HttpContext.Current.Request.Url.AbsoluteUri;
                Uri myUri = new Uri(urlPathQuery);
                string typeDwld = HttpUtility.ParseQueryString(myUri.Query).Get("typeDwld");
                string f = HttpUtility.ParseQueryString(myUri.Query).Get("f");
                Response.ContentType = "text/html; charset=utf-8";
                if (typeDwld != "" && typeDwld != null && f != "" && f != null)
                {
                    f = Base64Decode(f);
                    string dwldPath = objCur.GetDownloadFileLocation(typeDwld);
                    if (dwldPath != "")
                    {
                        dwldPath = dwldPath.Replace("{USERNAME}", HttpContext.Current.Session["UserName"].ToString());

                        if (File.Exists(Server.MapPath(dwldPath + f)))
                        {
                            System.IO.FileInfo dFile = new System.IO.FileInfo(Server.MapPath(dwldPath + f));

                            Response.Clear();
                            Response.AddHeader("Content-Disposition", "attachment; filename=" + f);
                            Response.AddHeader("Content-Length", dFile.Length.ToString());
                            Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                            Response.WriteFile(dFile.FullName);

                            Response.Write("<html><head><title>Invalid Request</title></head><body>File found. Please try again later. " + dwldPath + f + "|" + typeDwld + "</body></html>");
                        }
                        else
                        {
                            Response.Write("<html><head><title>Invalid Request</title></head><body>Error occurred. Please try again later. " + dwldPath + f + "|" + typeDwld + "</body></html>");
                        }
                        
                    }
                    else
                    {
                        Response.Write("<html><head><title>Invalid Request</title></head><body>Invalid Request. Please try again later...!!! " + f + "|" + typeDwld + "</body></html>");
                    }
                    
                }
                else
                {
                    Response.Write("<html><head><title>Invalid Request</title></head><body>Invalid Request. Please try again later.</body></html>");
                
                }
                Response.End();
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
            Response.Clear();
            Response.ContentType = "text/html; charset=utf-8";
            Response.Write("<html><head><title>Invalid Request</title></head><body>Invalid Request. Please try again later.</body></html>");
            Response.End();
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


    }
}