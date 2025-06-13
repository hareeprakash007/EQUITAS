using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;
using System.Web.Configuration;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Data.OracleClient;
using System.Configuration;
using ReconDAL;
using System.Collections.Specialized;
using StarRECON.App_Class;

namespace StarRecon
{
    public class Global : System.Web.HttpApplication
    {
        HttpApplication _app;
        HttpContext _ctx;
        void Application_Start(object sender, EventArgs e)
        {

            // Code that runs on application startup

        }
        void Application_BeginRequest(Object source, EventArgs e)
        {
            _app = (HttpApplication)source;
            _ctx = _app.Context;
            //TOUNCOMMET IMPLEMENT IN UAT
            // Allow base URLs and expected query parameters while blocking malformed patterns
            //if (Regex.IsMatch(requestUrl, @"\.aspx\/.+$"))
            //{
            //    HttpContext.Current.Response.StatusCode = 404; // Block malformed requests
            //    HttpContext.Current.Response.End();
            //}

            //if (Request.QueryString["_method"] != null)
            //{
            //    Response.StatusCode = 403; // Forbidden
            //    Response.End();
            //}

            //if (Request.Headers["X-HTTP-Method-Override"] != null)
            //{
            //    Response.StatusCode = 403; // Forbidden
            //    Response.End();

        }
        void Application_End(object sender, EventArgs e)
        {
            //  Code that runs on application shutdown

        }

        void Application_Error(object sender, EventArgs e)
        {
            // Code that runs when an unhandled error occurs
            AppLog appLog = new AppLog();
            bool isNotFoundError = false;
            try
            {
                Exception LastOneError = Server.GetLastError();

                if (LastOneError != null)
                {
                    if (LastOneError.ToString().Contains("does not exist."))
                    {
                        isNotFoundError = true;
                        // page not found
                        appLog.SystemLog(AppLog.LogType.LOG_NOTFOUND,AppLog.LogSeverity.L_SERVERITY_MEDIUM, "AppErr", LastOneError.Message, LastOneError.StackTrace);
                    }
                    else
                    {
                        appLog.SystemLog(AppLog.LogType.LOG_UNKNOWN, AppLog.LogSeverity.L_SERVERITY_HIGH, "AppErr", LastOneError.Message, LastOneError.StackTrace);
                    }
                }
            }
            catch (Exception ex)
            {
                appLog.SystemLog(AppLog.LogType.LOG_ERROR, AppLog.LogSeverity.L_SERVERITY_HIGH, "AppErr", ex.Message, ex.StackTrace);
            }

            string cTheFile = HttpContext.Current.Request.Path;

            //if (!cTheFile.EndsWith("Error.aspx") && !cTheFile.EndsWith("NotFound.aspx"))
            //{
            //    if (isNotFoundError)
            //    {
            //        Server.Transfer("~/NotFound.aspx");
            //    }
            //    else
            //    {
            //        Server.Transfer("~/Error.aspx");
            //    }
            //}
                
        }

        void Session_Start(object sender, EventArgs e)
        {
            try
            {
                if (Request.IsSecureConnection == true)
                {
                    Response.Cookies["ASP.NET_SessionId"].Secure = true;
                }
            }
            catch (Exception)
            {
            }

            // Code that runs when a new session is started

        }


        void Session_End(object sender, EventArgs e)    
        {
            try
            {
                string[] Query = new string[2];
                Query[0] = "UPDATE RECON_USER_LOG_INFORMATION SET USER_LOGOUT_TIME=CURRENT_TIMESTAMP,USER_LOGINSTATUS=0 WHERE USER_ID='" + Session["UserId"].ToString() + "' and USER_LOGINSTATUS=1";
                Query[1] = "update RECON_USER_INFORMATION set user_loginstatus=0 where USER_ID='" + Session["UserId"].ToString() + "' and user_loginstatus=1";
                if (Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(Session);
                    DAL.ExecuteDML(Query[0], CommandType.Text);
                    DAL.ExecuteDML(Query[1], CommandType.Text);
                }
                else
                {
                    SqlDAL sDAL = new SqlDAL(Session);
                    sDAL.ExecuteDML(Query[0], CommandType.Text);
                    sDAL.ExecuteDML(Query[1], CommandType.Text);
                }

                Session.Clear();
                Session.RemoveAll();
                Session.Abandon();

                //HttpContext.Current.Response.Cookies.Add(new HttpCookie("ASP.NET_SessionId", ""));
                //Response.Cookies["ASP.NET_SessionId"].Expires = DateTime.Now.AddDays(-1);
                // System.Web.HttpContext = new HttpContext();
                // System.Web.HttpContext.Current.Response.Cookies.Add(new HttpCookie("ASP.NET_SessionId", ""));
                // System.Web.HttpContext.Current.Request
                //Server.ClearError();
                ////HttpContext.Current.ClearError();
                ////Response.Redirect("~/Default.aspx",false);
                //Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                ex.Message.ToString();

            }
        }

        //protected void Application_PreRequestHandlerExecute(Object sender, EventArgs e)
        //{
        //    HttpContext context = HttpContext.Current;
        //    if (context != null && context.Session != null)
        //    {
        //        // Let's write a message to show this got fired---
        //        //Response.Write("SessionID: " + Session.SessionID.ToString() + "User key: " + (string)Session["user"]);
        //        if (Session["user"] != null) // e.g. this is after an initial logon
        //        {
        //            string sKey = (string)Session["user"];
        //            // Accessing the Cache Item extends the Sliding Expiration automatically
        //            string sUser = (string)HttpContext.Current.Cache[sKey];
        //        }
        //    }
        //}
        //protected void Application_BeginRequest()
        //{
        //    Response.Cache.SetCacheability(HttpCacheability.NoCache);
        //    Response.Cache.SetExpires(DateTime.UtcNow.AddHours(-1));
        //    Response.Cache.SetNoStore();
        //}


        protected void Application_AcquireRequestState(object sender, EventArgs e)
        {
            if (Request.Cookies["AuthToken"] != null)
            {
                var value = Request.Cookies["AuthToken"].Value;
            }
            SessionStateSection sessionStateSection = (SessionStateSection)ConfigurationManager.GetSection("system.web/sessionState");
            string _sessionIPAddress = string.Empty;
            string _encryptedString = string.Empty;
            //string _sessionBrowserInfo = string.Empty;
            if (HttpContext.Current.Session != null)
            {
                _encryptedString = Convert.ToString(Session["encryptedSession"]);
                byte[] _encodedAsBytes = System.Convert.FromBase64String(_encryptedString);
                string _decryptedString = System.Text.ASCIIEncoding.ASCII.GetString(_encodedAsBytes);

                char[] _separator = new char[] { '^' };
                if (_decryptedString != string.Empty && _decryptedString != "" && _decryptedString != null)
                {
                    string[] _splitStrings = _decryptedString.Split(_separator);
                    if (_splitStrings.Count() > 0)
                    {
                        //string UserId = _splitStrings[0];
                        //string Ticks = _splitStrings[1];
                        //string dummyGuid = _splitStrings[3];

                        if (_splitStrings[2].Count() > 0)
                        {
                            string[] _userBrowserInfo = _splitStrings[2].Split('~');
                            if (_userBrowserInfo.Count() > 0)
                            {
                                //_sessionBrowserInfo = _userBrowserInfo[0];
                                _sessionIPAddress = _userBrowserInfo[1];
                            }
                        }
                    }

                }

                string _currentUseripAddress;
                if (string.IsNullOrEmpty(Request.ServerVariables["HTTP_X_FORWARDED_FOR"]))
                {
                    _currentUseripAddress = Request.ServerVariables["REMOTE_ADDR"];
                }
                else
                {
                    _currentUseripAddress =
                    Request.ServerVariables["HTTP_X_FORWARDED_FOR"].Split(",".ToCharArray(), StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
                }

                System.Net.IPAddress result;
                if (!System.Net.IPAddress.TryParse(_currentUseripAddress, out result))
                {
                    result = System.Net.IPAddress.None;
                }

                if (_sessionIPAddress != "" && _sessionIPAddress != string.Empty)
                {
                    //Same way we can validate browser info also...
                    //string _currentBrowserInfo = Request.Browser.Browser + Request.Browser.Version + Request.UserAgent;
                    if (_sessionIPAddress != _currentUseripAddress)
                    {
                        Session.RemoveAll();
                        Session.Clear();
                        Session.Abandon();
                        Response.Cookies["ASP.NET_SessionId"].Expires = DateTime.Now.AddSeconds(-30);
                        Response.Cookies.Add(new HttpCookie("ASP.NET_SessionId", ""));
                        Response.Redirect("Default.aspx");
                    }
                    else
                    {
                        //Valid User
                    }
                }
                string absolutePath = _ctx.Request.Url.AbsolutePath;

                if (absolutePath.ToUpper() == "/EXTRACTANDUPLOAD.ASPX")
                {
                    Session.Timeout = 120; // set session timeout for 2 hours, when ExtractANDUpload.aspx page loaded
                }
                else
                {
                    var sessionSection = (SessionStateSection)WebConfigurationManager.GetSection("system.web/sessionState");
                    int timeout = (int)sessionSection.Timeout.TotalMinutes;
                    Session.Timeout = timeout; // set session timeout, when other page loaded

                }
            }
            
        }
    }
}
