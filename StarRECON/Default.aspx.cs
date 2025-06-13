using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.OracleClient;

using System.Data.SqlClient;
using Recon_Common;
using Recon_Configuration;
using Recon_TaskOperations;
using System.IO;
using System.Configuration;
using System.Web.Security;
using System.Text.RegularExpressions;
using ReconDAL;
using StarRECON.App_Class;
namespace StarRecon
{

    /// <summary>
    /// Modified By 04-01-2015
    /// Done By Sasi
    /// </summary>
    public partial class Default : System.Web.UI.Page
    {
        Recon_Common.Login login = new Recon_Common.Login(HttpContext.Current.Session);
        private string beforeLoginLog = "";
        private string AlertMessage = "";
        private string ScreenName = "Default Page";
        string Query;
        string FrgtSalt;
        clsMsgBoxConfigcs MsgConfig = new clsMsgBoxConfigcs();
        ChkLicense ChkLic = new ChkLicense();
        protected void Page_Load(object sender, EventArgs e)
        {

            try
            {
                beforeLoginLog = Request.PhysicalApplicationPath + "Log\\" + Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy~") + "B4Logon.txt";
                login.Write(ScreenName + "StarRECON Version : " + LabelVersionDetail.Text, beforeLoginLog);
               // txtFinancial.Text = "CBE";
                if (!IsPostBack)
                {


                    if (Page.Request.Cookies["ASP.NET_SessionId"] != null)
                    {
                        //=====================
                        Session.Clear();
                        Session.Abandon();
                        Session.RemoveAll();

                        if (Request.Cookies["ASP.NET_SessionId"] != null)
                        {
                            Response.Cookies["ASP.NET_SessionId"].Value = string.Empty;
                            Response.Cookies["ASP.NET_SessionId"].Expires = DateTime.Now.AddMonths(-20);
                        }

                        if (Request.Cookies["AuthToken"] != null)
                        {
                            Response.Cookies["AuthToken"].Value = string.Empty;
                            Response.Cookies["AuthToken"].Expires = DateTime.Now.AddMonths(-20);
                        }
                        //=======================
                        ExpireAllCookies();
                        Session.Clear();
                        Session.RemoveAll();
                        Session.Abandon();
                        Response.Cookies["ASP.NET_SessionId"].Secure = true;
                        Response.Cookies["ASP.NET_SessionId"].Expires = DateTime.Now.AddYears(-30);
                        Response.Cookies.Add(new HttpCookie("ASP.NET_SessionId", ""));

                    }
                    //hPFinId.Value = "";
                    //Session["PFinId"] = hPFinId.Value.Trim();
                    AlertMessage = ChkLic.BindFinancial(ddlFinancial, ScreenName, beforeLoginLog);
                    if (AlertMessage.Trim() != "")
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + AlertMessage + "');", true);
                        return;
                    }
                    if (ddlFinancial.Items.Count > 0)
                    {
                        ddlFinancial.SelectedIndex = ddlFinancial.Items.IndexOf(ddlFinancial.Items.FindByText(txtFinancial.Text.ToUpper()));
                    }
                    hdnPubKey.Value = ConfigurationManager.AppSettings["loginPubKey"].ToString();

                }
                login = new Recon_Common.Login(HttpContext.Current.Session);
                //  AssignFinDet(ddlFinancial.SelectedValue);
                AlertMessage = ChkLic.ChkLicenseFile(ScreenName, beforeLoginLog);
                if (AlertMessage.Trim() != "SUCCESS")
                {
                    ImgbtnLogin.Enabled = false;
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + AlertMessage + "');", true);
                    return;
                }

            }
            catch (Exception ex)
            {
                login.Write(ScreenName + "Page Load Exception -->" + ex.Message, beforeLoginLog);
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + MsgConfig.GetXMLValues("ERR_MSG_1") + "');", true);
                return;
            }
        }

        private void ExpireAllCookies()
        {
            if (HttpContext.Current != null)
            {
                int cookieCount = HttpContext.Current.Request.Cookies.Count;
                for (var i = 0; i < cookieCount; i++)
                {
                    var cookie = HttpContext.Current.Request.Cookies[i];
                    if (cookie != null)
                    {
                        var expiredCookie = new HttpCookie(cookie.Name)
                        {
                            Expires = DateTime.Now.AddDays(-1),
                            Domain = cookie.Domain
                        };
                        HttpContext.Current.Response.Cookies.Add(expiredCookie); // overwrite it
                    }
                }

                // clear cookies server side
                HttpContext.Current.Request.Cookies.Clear();
            }
        }
        protected void ddlFinancial_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Session["FinID"] = hfFinId.Value.Trim();
            //Session["FinName"] = hfFinName.Value.Trim();
            //Session["PFinId"] = hPFinId.Value.Trim();

            ////Added by Bala
            //if (ddlFinancial.SelectedItem.ToString() == "--Select--")
            //{
            //    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert(' Please Select Financial...!');", true);
            //    return;
            //}


            //AlertMessage = ChkLic.FinancialChange(hfFinId.Value.Trim(), ScreenName, beforeLoginLog);
            //if (AlertMessage.Trim() != "")
            //{
            //    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + AlertMessage + "');", true);
            //    return;
            //}

            //AlertMessage = login.PopulateLength(ScreenName, beforeLoginLog);
            //if (AlertMessage.Trim() != "SUCCESS")
            //{
            //    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + AlertMessage + "');", true);
            //    return;
            //}

            //txtUserName.MaxLength = Convert.ToInt32(HttpContext.Current.Session["Usr_Max_Len"].ToString().Trim());
            //txtFgtUserName.MaxLength = Convert.ToInt32(HttpContext.Current.Session["Usr_Max_Len"].ToString().Trim());
            //txtPassword.MaxLength = Convert.ToInt32(HttpContext.Current.Session["Pwd_Max_Len"].ToString().Trim());
            //UsrChar.Value = HttpContext.Current.Session["Usr_Char"].ToString().Trim();
            //UsrNumber.Value = HttpContext.Current.Session["Usr_Num"].ToString().Trim();
            //UsrSpl.Value = HttpContext.Current.Session["Usr_Spl"].ToString().Trim();
            //PwdChar.Value = HttpContext.Current.Session["Pwd_Char"].ToString().Trim();
            //PwdNumber.Value = HttpContext.Current.Session["Pwd_Num"].ToString().Trim();
            //PwdSpl.Value = HttpContext.Current.Session["Pwd_Spl"].ToString().Trim();
            //PwdMaxLen.Value = HttpContext.Current.Session["Pwd_Max_Len"].ToString().Trim();
            //PwdMinLen.Value = HttpContext.Current.Session["Pwd_Min_Len"].ToString().Trim();
            //UsrMaxLen.Value = HttpContext.Current.Session["Usr_Max_Len"].ToString().Trim();
            //UsrMinLen.Value = HttpContext.Current.Session["Usr_Min_Len"].ToString().Trim();

            //if (Session.SessionID != "")
            //{
            //    ScriptManager.RegisterStartupScript(this, GetType(), "UserKeyPress", "UserKeyPress('1');", true);
            //    ScriptManager.RegisterStartupScript(this, GetType(), "FgtUserKeyPress", "UserKeyPress('2');", true);
            //    ScriptManager.RegisterStartupScript(this, GetType(), "PwdKeyPress", "PasswordKeyPress('1');", true);
            //    login.BindUserQn(ddlUserQn, ScreenName, beforeLoginLog);
            //    // txtUserName.Focus();
            //}

        }
        protected void AssignFinDet(string FinID)
        {
            Session["FinID"] = ddlFinancial.SelectedValue; //hfFinId.Value.Trim();
            Session["FinName"] = ddlFinancial.SelectedItem.Text;// hfFinName.Value.Trim();
            Session["PFinId"] = hPFinId.Value.Trim();


            AlertMessage = ChkLic.FinancialChange(FinID, ScreenName, beforeLoginLog);
            if (AlertMessage.Trim() != "")
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + AlertMessage + "');", true);
                return;
            }

            AlertMessage = login.PopulateLength(ScreenName, beforeLoginLog);
            if (AlertMessage.Trim() != "SUCCESS")
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + AlertMessage + "');", true);
                return;
            }

            txtUserName.MaxLength = Convert.ToInt32(HttpContext.Current.Session["Usr_Max_Len"].ToString().Trim());
            txtFgtUserName.MaxLength = Convert.ToInt32(HttpContext.Current.Session["Usr_Max_Len"].ToString().Trim());
            txtPassword.MaxLength = Convert.ToInt32(HttpContext.Current.Session["Pwd_Max_Len"].ToString().Trim());
            UsrChar.Value = HttpContext.Current.Session["Usr_Char"].ToString().Trim();
            UsrNumber.Value = HttpContext.Current.Session["Usr_Num"].ToString().Trim();
            UsrSpl.Value = HttpContext.Current.Session["Usr_Spl"].ToString().Trim();
            PwdChar.Value = HttpContext.Current.Session["Pwd_Char"].ToString().Trim();
            PwdNumber.Value = HttpContext.Current.Session["Pwd_Num"].ToString().Trim();
            PwdSpl.Value = HttpContext.Current.Session["Pwd_Spl"].ToString().Trim();
            PwdMaxLen.Value = HttpContext.Current.Session["Pwd_Max_Len"].ToString().Trim();
            PwdMinLen.Value = HttpContext.Current.Session["Pwd_Min_Len"].ToString().Trim();
            UsrMaxLen.Value = HttpContext.Current.Session["Usr_Max_Len"].ToString().Trim();
            UsrMinLen.Value = HttpContext.Current.Session["Usr_Min_Len"].ToString().Trim();

            if (Session.SessionID != "")
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "UserKeyPress", "UserKeyPress('1');", true);
                ScriptManager.RegisterStartupScript(this, GetType(), "FgtUserKeyPress", "UserKeyPress('2');", true);
                ScriptManager.RegisterStartupScript(this, GetType(), "PwdKeyPress", "PasswordKeyPress('1');", true);
                login.BindUserQn(ddlUserQn, ScreenName, beforeLoginLog);
                // txtUserName.Focus();
            }

        }
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {

                AsymmetricAlgo asymmetricAlgo = new AsymmetricAlgo();
                var pvtKey = ConfigurationManager.AppSettings["loginPvtKey"].ToString();
                txtUserName.Text = asymmetricAlgo.Decrypt(pvtKey, txtUserName.Text);
                txtPassword.Text = asymmetricAlgo.Decrypt(pvtKey, txtPassword.Text);
                txtFinancial.Text = asymmetricAlgo.Decrypt(pvtKey, txtFinancial.Text);

                //string LoginFinID = login.ChkLoginFinancial(ScreenName, beforeLoginLog, txtFinancial.Text);

                //if (LoginFinID == "")
                //{
                //    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + MsgConfig.GetXMLValues("L_MSG_19") + "');", true);
                //    return;
                //}

                //AlertMessage = login.ChkLoginDetails(ScreenName, beforeLoginLog, txtUserName.Text.ToUpper(), txtPassword.Text,ddlFinancial.SelectedValue);

                if (ddlFinancial.Items.Count > 0)
                {
                    ddlFinancial.SelectedIndex = ddlFinancial.Items.IndexOf(ddlFinancial.Items.FindByText(txtFinancial.Text.ToUpper()));
                }

                if (ddlFinancial.SelectedIndex == 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + MsgConfig.GetXMLValues("L_MSG_19") + "');", true);
                    txtUserName.Text = string.Empty;
                    txtPassword.Text = string.Empty;
                    return;
                }

                AssignFinDet(ddlFinancial.SelectedValue);

                string dscount = login.checkuser(txtUserName.Text, txtPassword.Text, ddlFinancial.SelectedValue, "Y");
                if (dscount == "0")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + MsgConfig.GetXMLValues("E_MSG_26") + "');", true);
                    return;
                }

                string ValidationChk = login.ChkActiveStatus(txtUserName.Text.Trim().ToUpper());
                if (ValidationChk.ToUpper() == "I")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + MsgConfig.GetXMLValues("E_MSG_24") + "');", true);
                    txtUserName.Text = string.Empty;
                    txtUserName.Focus();
                    // ModalPopUpFgtPwd.Show();
                    return;
                }

                AlertMessage = login.ChkLoginDetails(ScreenName, beforeLoginLog, txtUserName.Text.ToUpper(), txtPassword.Text, ddlFinancial.SelectedValue);

                if (AlertMessage == "SUCCESS")
                {
                    if (Session["LDAP"].ToString() == "Y")
                    {
                        login.Write("LDAP Login");  
                        String adPath = String.Empty;
                        string DomainName = string.Empty;
                        DataTable dt = login.GetLDAPInfo(Session["FinID"].ToString());
                        if (dt.Rows.Count > 0)
                        {
                            adPath = dt.Rows[0]["AD_PATH"].ToString();
                            DomainName = dt.Rows[0]["DOMAIN_NAME"].ToString();
                        }

                        LdapAuthentication adAuth = new LdapAuthentication(adPath);
                        login.Write("Before Login LDAP");
                        try
                        {
                            if (true == adAuth.IsAuthenticated(DomainName, txtUserName.Text, txtPassword.Text))
                            {
                                Session["Username"] = txtUserName.Text;
                                Session["Password"] = txtPassword.Text;
                                login.Write("LDAP Login Success");                                
                            }
                            else
                            {
                                login.Write("Authentication did not succeed. Check user name and password.");
                                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Authentication did not succeed. Check user name and password.');", true);
                                txtUserName.Text = "";
                                txtPassword.Text = "";
                                txtUserName.Focus();
                                return;

                            }
                        }
                        catch (Exception ex)
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Error authenticating.'" + ex.Message + "'');", true);
                            txtUserName.Text = "";
                            txtPassword.Text = "";
                            txtUserName.Focus();
                            return;
                        }
                    }
                }
                if (AlertMessage == "FIRST LOGIN")
                {
                    login.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Default Login Page", "FIRST LOGIN");
                    ModalPopupConfirmDial.Show();
                    ScriptManager.RegisterStartupScript(this, GetType(), "ClearLogin", "ClearLogin();", true);
                }
                else if (AlertMessage == "PASSWORD EXPIRED")
                {
                    login.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Default Login Page", "PASSWORD EXPIRED");
                    login.Write(ScreenName + ":- Session After login --> " + Session.SessionID.ToString());
                    if ((Session["UserName"].ToString() != "") && (Session["Pwd"].ToString() != ""))
                    {
                        EncryptDecrypt.EncryptDecrypt ed = new EncryptDecrypt.EncryptDecrypt();
                        OldPwd.Value = ed.DecryptText(Session["Pwd"].ToString().Trim());
                        txtNewPwd.MaxLength = Convert.ToInt32(HttpContext.Current.Session["Pwd_Max_Len"].ToString().Trim());
                        txtConfirmPwd.MaxLength = Convert.ToInt32(HttpContext.Current.Session["Pwd_Max_Len"].ToString().Trim());
                        ScriptManager.RegisterStartupScript(this, GetType(), "PwdKeyPress1", "PasswordKeyPress('2');", true);
                        ScriptManager.RegisterStartupScript(this, GetType(), "PwdKeyPress2", "PasswordKeyPress('3');", true);
                        ScriptManager.RegisterStartupScript(this, GetType(), "UserCtlNotVisible", "ChgPwdCtlVisibleTrue();", true);

                        if (Session["Pwd_Expiry"].ToString() == "Y")
                            ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + MsgConfig.GetXMLValues("L_MSG_9") + "');", true);
                        return;
                    }
                    else
                    {
                        login.Write(ScreenName + ":- " + MsgConfig.GetXMLValues("L_MSG_8"));
                        txtUserName.Text = "";
                        txtPassword.Text = "";
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + MsgConfig.GetXMLValues("L_MSG_8") + "');", true);
                        return;
                    }
                }
                else if (AlertMessage == "SUCCESS")
                {
                    try
                    {
                        //validate your user here (Forms Auth or Database, for example)
                        // this could be a new "illegal" logon, so we need to check
                        // if these credentials are already in the Cache
                        //string sKey = txtUserName.Text + txtPassword.Text;
                        //string sUser = Convert.ToString(Cache[sKey]);
                        //if (sUser == null || sUser == String.Empty)
                        //{
                        login.UpdateLoginDetails(ScreenName, Session["UserName"].ToString().Trim());
                        // login.PCIComplianceDetails(ScreenName);
                        login.Write(ScreenName + "Page Redirect to Recon page...");
                        // No Cache item, so sesion is either expired or user is new sign-on
                        // Set the cache item and Session hit-test for this user---
                        //TimeSpan SessTimeOut = new TimeSpan(0, 0, HttpContext.Current.Session.Timeout, 0, 0);
                        //HttpContext.Current.Cache.Insert(sKey, sKey, null, DateTime.MaxValue, SessTimeOut, System.Web.Caching.CacheItemPriority.NotRemovable, null);
                        //Session["user"] = txtUserName.Text + txtPassword.Text;
                        login.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Default Login Page", "Login Successfully");
                        //================================

                        string _browserInfo = Request.Browser.Browser
                        + Request.Browser.Version
                        + Request.UserAgent + "~"
                        + Request.ServerVariables["REMOTE_ADDR"];

                        string _sessionValue = Convert.ToString(Session["UserId"]) + "^"
                                                + DateTime.Now.Ticks + "^"
                                                + _browserInfo + "^"
                                                + System.Guid.NewGuid();
                        string guid1 = Guid.NewGuid().ToString();

                        byte[] _encodeAsBytes = System.Text.ASCIIEncoding.ASCII.GetBytes(_sessionValue);
                        string _encryptedString = System.Convert.ToBase64String(_encodeAsBytes);
                        Session["encryptedSession"] = _encryptedString;

                        //=========================

                        Session["LoggedIn"] = txtUserName.Text.Trim();
                        Session["UserName"] = txtUserName.Text.Trim();
                        HttpContext.Current.Session["datacount"] = 0;





                        string guid = Guid.NewGuid().ToString();
                        Session["AuthToken"] = guid;
                        // now create a new cookie with this guid 
                        Response.Cookies.Add(new HttpCookie("AuthToken", guid));
                        if (Request.Cookies["SR_BTID"] != null)
                        {
                            string starRecon_BrowserTabID = Request.Cookies["SR_BTID"].Value;
                            login.UpdateBrowserTab(ScreenName, Session["UserName"].ToString().Trim(), starRecon_BrowserTabID);
                        }
                        Response.Redirect("Recon.aspx", false);
                        //}
                        //else
                        //{
                        //    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('ILLEGAL LOGIN ATTEMPT!!!');", true);
                        //    return;
                        //}

                    }
                    catch (Exception ex)
                    {
                        login.Write(ScreenName + "Financial Exception --> " + ex.Message);
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + MsgConfig.GetXMLValues("ERR_MSG_2") + "');", true);
                        return;
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + AlertMessage + "');", true);
                    txtUserName.Text = "";
                    txtPassword.Text = "";
                    txtUserName.Focus();
                    return;
                }

            }
            catch (Exception ex)
            {
                login.Write(ScreenName + "Login Exception --> " + ex.Message, beforeLoginLog);
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + MsgConfig.GetXMLValues("ERR_MSG_1") + "');", true);
                txtUserName.Text = "";
                txtPassword.Text = "";
                txtUserName.Focus();
                return;
            }
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                SessionClear();
                ScriptManager.RegisterStartupScript(this, GetType(), "LogCtlVisible", "LogCtlVisibleTrue();", true);
            }
            catch (Exception ex)
            {
                login.Write(ScreenName + "Cancel Exception --> " + ex.Message);
                SessionClear();
                ScriptManager.RegisterStartupScript(this, GetType(), "LogCtlVisible", "LogCtlVisibleTrue();", true);
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + MsgConfig.GetXMLValues("ERR_MSG_3") + "');", true);
                return;
            }
        }
        protected void btnChgPwd_Click(object sender, EventArgs e)
        {
            try
            {
                EncryptDecrypt.EncryptDecrypt ed = new EncryptDecrypt.EncryptDecrypt();

                if ((Session["UserName"].ToString() != "") && (Session["Pwd"].ToString() != ""))
                {
                    if (Session["Pwd"].ToString() == ed.EncryptText(txtNewPwd.Text.Trim()))
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + MsgConfig.GetXMLValues("L_MSG_18") + "');", true);
                        return;
                    }
                    string result = login.ChangePwd(txtNewPwd.Text.Trim(), Session["UserId"].ToString(), ScreenName);

                    if (result == "")
                    {
                        SessionClear();
                        ScriptManager.RegisterStartupScript(this, GetType(), "LogCtlVisible", "LogCtlVisibleTrue();", true);
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + MsgConfig.GetXMLValues("L_MSG_10") + "');", true);
                        return;
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + result + "');", true);
                        ModalPopupConfirmDial.Show();

                    }
                }
                else
                {
                    login.Write(ScreenName + ":- " + MsgConfig.GetXMLValues("L_MSG_8"));
                    SessionClear();
                    ScriptManager.RegisterStartupScript(this, GetType(), "LogCtlVisible", "LogCtlVisibleTrue();", true);
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + MsgConfig.GetXMLValues("L_MSG_8") + "');", true);
                    return;
                }
            }
            catch (Exception ex)
            {
                login.Write(ScreenName + "Change Password Exception --> " + ex.Message);
                SessionClear();
                ScriptManager.RegisterStartupScript(this, GetType(), "LogCtlVisible", "LogCtlVisibleTrue();", true);
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + MsgConfig.GetXMLValues("ERR_MSG_3") + "');", true);
                return;
            }
        }
        protected void btnUserSearch_Click(object sender, EventArgs e)
        {
            try
            {
                if (ddlFinancial.SelectedValue == "0")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + MsgConfig.GetXMLValues("E_MSG_7") + "');", true);
                    txtUserName.Text = "";
                    txtPassword.Text = "";
                    txtFinancial.Text = "";
                    txtUserName.Focus();
                    return;
                }
                string UsrExist = login.SearchUserName(txtFgtUserName.Text.Trim().ToUpper(), ScreenName, UserLink.Value, beforeLoginLog);

                if (UserLink.Value == "FgtPwd")
                {
                    if (Convert.ToInt32(UsrExist) > 0)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "PwdCtlVisible", "ShowModalPopFgtPwd();", true);
                        //ModalPopUpFgtPwd.Show();
                    }
                    else
                    {
                        login.Write(ScreenName + "Alert Message --> " + MsgConfig.GetXMLValues("L_MSG_11"), beforeLoginLog);
                        ScriptManager.RegisterStartupScript(this, GetType(), "SearchUsrCtlVisible", "MdlPopFgtPwd();", true);
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + MsgConfig.GetXMLValues("L_MSG_11") + "');", true);
                    }
                    //Commented By Bala - Bcos of Fist level testing bug
                    //ModalPopUpFgtPwd.Show();
                }
                else if (UserLink.Value == "UnlockPwd")
                {
                    if (UsrExist != "SUCCESS")
                    {
                        login.Write(ScreenName + "Alert Message --> " + UsrExist, beforeLoginLog);
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + UsrExist + "');", true);
                        if (UsrExist == MsgConfig.GetXMLValues("L_MSG_11"))
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "UnlockCtlVisible", "MdlPopFgtPwd();", true);
                            //Commented By Bala - Bcos of Fist level testing bug
                            //ModalPopUpFgtPwd.Show();
                        }
                        else
                            ScriptManager.RegisterStartupScript(this, GetType(), "LogCtlVisible", "LogCtlVisibleTrue();", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "UnlockCtlVisible", "ShowModalPopFgtPwd();", true);
                        ModalPopUpFgtPwd.Show();
                    }
                }

            }
            catch (Exception ex)
            {
                login.Write(ScreenName + "Search User Name Exception --> " + ex.Message, beforeLoginLog);
                SessionClear();
                ScriptManager.RegisterStartupScript(this, GetType(), "LogCtlVisible", "LogCtlVisibleTrue();", true);
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + MsgConfig.GetXMLValues("ERR_MSG_4") + "');", true);
                return;
            }
        }
        protected void btnFgtPwd_Click(object sender, EventArgs e)
        {
            try
            {
                //if (ddlFinancial.SelectedValue == "0")
                //{
                //    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + MsgConfig.GetXMLValues("E_MSG_7") + "');", true);
                //    txtUserName.Text = "";
                //    txtPassword.Text = "";
                //    txtFinancial.Text = "";
                //    txtUserName.Focus();
                //    return;
                //}

                if (txtFgtUserName.Text.Trim() == "")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + MsgConfig.GetXMLValues("E_MSG_16") + "');", true);
                    txtFgtUserName.Text = string.Empty;
                    txtFgtUserName.Focus();
                    return;
                }
                else if ((HttpContext.Current.Session["SUPERUSER_NAME"].ToString().Contains(txtFgtUserName.Text) == true) && (UserLink.Value != "UnlockPwd"))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + MsgConfig.GetXMLValues("EM_MSG_9") + "');", true);
                    txtFgtUserName.Text = string.Empty;
                    txtFgtUserName.Focus();
                    return;
                }


                if (UserLink.Value == "UnlockPwd")
                {
                    if (txtFgtPwd.Text.Trim() == "")
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + MsgConfig.GetXMLValues("E_MSG_20") + "');", true);
                        txtFgtUserName.Text = string.Empty;
                        txtFgtUserName.Focus();
                        return;
                    }
                }

                if (txtUserAns.Text.Trim() == "")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + MsgConfig.GetXMLValues("E_MSG_15") + "');", true);
                    txtUserAns.Text = string.Empty;
                    txtUserAns.Focus();
                    return;
                }

                string UserPwd = string.Empty;
                string ValidationChk = string.Empty;

                if (ddlFinancial.Items.Count > 0)
                {
                    ddlFinancial.SelectedIndex = ddlFinancial.Items.IndexOf(ddlFinancial.Items.FindByText(txtUserAns.Text.ToUpper()));
                }

                if (ddlFinancial.SelectedIndex == 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + MsgConfig.GetXMLValues("L_MSG_19") + "');", true);
                    txtUserAns.Text = string.Empty;
                    txtUserAns.Focus();

                    //ModalPopUpFgtPwd.Show();
                    return;
                }

                AssignFinDet(ddlFinancial.SelectedValue);


                //ForgeteCHkFinName
                ValidationChk = login.ForgetePwd(txtFgtUserName.Text.Trim().ToUpper(), ddlUserQn.SelectedValue, txtUserAns.Text.Trim().ToUpper(), ScreenName, "FinChk", beforeLoginLog);         
                if (ValidationChk == "0")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + MsgConfig.GetXMLValues("E_MSG_17") + "');", true);
                    txtUserAns.Text = string.Empty;
                    txtUserAns.Focus();
                    // ModalPopUpFgtPwd.Show();
                    return;
                }

                //ForgeteCHkUsrName
                ValidationChk = login.ForgetePwd(txtFgtUserName.Text.Trim().ToUpper(), ddlUserQn.SelectedValue, txtUserAns.Text.Trim().ToUpper(), ScreenName, "UsrChk", beforeLoginLog);
                if (ValidationChk == "0")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + MsgConfig.GetXMLValues("E_MSG_18") + "');", true);
                    txtFgtUserName.Text = string.Empty;
                    txtFgtUserName.Focus();
                    // ModalPopUpFgtPwd.Show();
                    return;
                }



                //ForgeteCHkFinUsrName
                ValidationChk = login.ForgetePwd(txtFgtUserName.Text.Trim().ToUpper(), ddlUserQn.SelectedValue, ddlFinancial.SelectedValue, ScreenName, "FinUsrChk", beforeLoginLog);
                if (ValidationChk == "0")
                {

                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + MsgConfig.GetXMLValues("E_MSG_16") + "');", true);
                    txtFgtUserName.Text = string.Empty;
                    txtFgtUserName.Focus();
                    return;
                }

                if (UserLink.Value == "UnlockPwd")
                {

                    //ForgeteCHkUsrStatus

                    ValidationChk = login.ForgetePwd(txtFgtUserName.Text.Trim().ToUpper(), ddlUserQn.SelectedValue, txtUserAns.Text.Trim().ToUpper(), ScreenName, "UsrStatusChk", beforeLoginLog);
                    if (ValidationChk == "0")
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + MsgConfig.GetXMLValues("E_MSG_22") + "');", true);
                        txtFgtUserName.Text = string.Empty;
                        txtFgtUserName.Focus();
                        // ModalPopUpFgtPwd.Show();
                        return;
                    }

                    if (ValidationChk == "5")
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + MsgConfig.GetXMLValues("E_MSG_23") + "');", true);
                        txtFgtUserName.Text = string.Empty;
                        txtFgtUserName.Focus();
                        // ModalPopUpFgtPwd.Show();
                        return;
                    }

                    //ForgeteCHkUsrName

                    if (Session["General_DB"].ToString().Trim() == "1")
                    {
                        OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                        Query = "SELECT SALT_VALUE FROM RECON_PWD_SALT WHERE USER_NAME ='" + txtFgtUserName.Text.Trim().ToUpper() + "'";
                        FrgtSalt = DAL.ReturnScalar(Query, CommandType.Text);
                    }
                    if (Session["General_DB"].ToString().Trim() == "2")
                    {
                        SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                        Query = "SELECT SALT_VALUE FROM RECON_PWD_SALT WHERE USER_NAME ='" + txtFgtUserName.Text.Trim().ToUpper() + "'";
                        FrgtSalt = DAL.ReturnScalar(Query, CommandType.Text);
                    }



                    EncryptDecrypt.EncryptDecrypt ed = new EncryptDecrypt.EncryptDecrypt();
                    ValidationChk = login.ForgetePwd(txtFgtUserName.Text.Trim().ToUpper(), ddlUserQn.SelectedValue, txtFgtPwd.Text.Trim(), ScreenName, "PwdChk", beforeLoginLog);
                    if (ValidationChk != ed.SHA512(txtFgtPwd.Text + FrgtSalt))
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + MsgConfig.GetXMLValues("E_MSG_21") + "');", true);
                        txtFgtUserName.Text = string.Empty;
                        txtFgtUserName.Focus();
                        // ModalPopUpFgtPwd.Show();
                        return;
                    }

                    //added by surendran
                     ValidationChk = login.ChkActiveStatus(txtFgtUserName.Text.Trim().ToUpper());                    
                    if (ValidationChk.ToUpper() == "I")
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + MsgConfig.GetXMLValues("E_MSG_24") + "');", true);
                        txtFgtUserName.Text = string.Empty;
                        txtFgtUserName.Focus();
                        // ModalPopUpFgtPwd.Show();
                        return;
                    }
                    
                }

                //ForgeteCHkPwdUsrName
                ValidationChk = login.ForgetePwd(txtFgtUserName.Text.Trim().ToUpper(), ddlUserQn.SelectedValue, ddlFinancial.SelectedValue, ScreenName, "PwdUsrChk", beforeLoginLog);
                if (ValidationChk != "0")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + MsgConfig.GetXMLValues("E_MSG_19") + "');", true);
                    txtFgtUserName.Text = string.Empty;
                    txtFgtUserName.Focus();
                    return;
                }

                UserPwd = login.ForgetePwd(txtFgtUserName.Text.Trim().ToUpper(), ddlUserQn.SelectedValue, txtUserAns.Text.Trim().ToUpper(), ScreenName, UserLink.Value, beforeLoginLog);

                if (UserPwd == "")
                {
                    login.Write(ScreenName + "Alert Message --> " + MsgConfig.GetXMLValues("L_MSG_12"), beforeLoginLog);
                    ScriptManager.RegisterStartupScript(this, GetType(), "PwdCtlVisible", "ShowModalPopFgtPwd();", true);
                    if (UserLink.Value == "FgtPwd")
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + MsgConfig.GetXMLValues("L_MSG_12") + "');", true);
                    else if (UserLink.Value == "UnlockPwd")
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + MsgConfig.GetXMLValues("L_MSG_15") + "');", true);
                    //ModalPopUpFgtPwd.Show();
                }
                else
                    if (UserLink.Value == "FgtPwd")
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + MsgConfig.GetXMLValues("L_MSG_23") + "');", true);
                    else if (UserLink.Value == "UnlockPwd")
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + MsgConfig.GetXMLValues("L_MSG_16") + "');", true);
            }
            catch (Exception ex)
            {
                login.Write(ScreenName + "Change Password Exception --> " + ex.Message, beforeLoginLog);
                SessionClear();
                ScriptManager.RegisterStartupScript(this, GetType(), "LogCtlVisible", "LogCtlVisibleTrue();", true);
                if (UserLink.Value == "FgtPwd")
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + MsgConfig.GetXMLValues("ERR_MSG_5") + "');", true);
                else if (UserLink.Value == "UnlockPwd")
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + MsgConfig.GetXMLValues("ERR_MSG_7") + "');", true);
                return;
            }
        }
        protected void imgbtnFgtClear_Click(object sender, EventArgs e)
        {
            try
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "LogCtlVisible", "ClearFgtPwd();", true);
                txtFgtUserName.Text = string.Empty;
                txtUserAns.Text = string.Empty;
                txtFgtUserName.Enabled = true;
                txtUserAns.Enabled = true;
                //ModalPopUpFgtPwd.Show();
            }
            catch (Exception ex)
            {
                login.Write(ScreenName + "Clear Exception --> " + ex.Message);
                SessionClear();
                ScriptManager.RegisterStartupScript(this, GetType(), "LogCtlVisible", "LogCtlVisibleTrue();", true);
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + MsgConfig.GetXMLValues("ERR_MSG_6") + "');", true);
                return;
            }
        }
        protected void imgbtnPwdNo_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                login.Write(ScreenName + ":- Session After login --> " + Session.SessionID.ToString());
                //login.BindFinancial(ddlFinancial, ScreenName, false);
                ChkLic.BindFinancial(ddlFinancial, ScreenName, beforeLoginLog);
                if (ddlFinancial.Items.Count <= 0)
                {
                    login.Write(ScreenName + ":- No Financial Configure to this user...!");
                    ScriptManager.RegisterStartupScript(this, GetType(), "AlertMsg", "alert('" + MsgConfig.GetXMLValues("L_MSG_7") + "');", true);
                    return;
                }
                ScriptManager.RegisterStartupScript(this, GetType(), "UserCtlNotVisible", "FinCtlVisibleTrue();", true);
            }
            catch (Exception ex)
            {
                login.Write(ScreenName + "Financial Exception --> " + ex.Message);
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + MsgConfig.GetXMLValues("ERR_MSG_2") + "');", true);
                return;
            }
        }
        protected void imgbtnChgPwd_Click(object sender, ImageClickEventArgs e)
        {
            if ((Session["UserName"].ToString() != "") && (Session["Pwd"].ToString() != ""))
            {
                EncryptDecrypt.EncryptDecrypt ed = new EncryptDecrypt.EncryptDecrypt();
                OldPwd.Value = ed.DecryptText(Session["Pwd"].ToString().Trim());
                txtNewPwd.MaxLength = Convert.ToInt32(HttpContext.Current.Session["Pwd_Max_Len"].ToString().Trim());
                txtConfirmPwd.MaxLength = Convert.ToInt32(HttpContext.Current.Session["Pwd_Max_Len"].ToString().Trim());
                ScriptManager.RegisterStartupScript(this, GetType(), "PwdKeyPress", "PasswordKeyPress('2');", true);
                ScriptManager.RegisterStartupScript(this, GetType(), "PwdKeyPress", "PasswordKeyPress('3');", true);
                ScriptManager.RegisterStartupScript(this, GetType(), "UserCtlNotVisible", "ChgPwdCtlVisibleTrue();", true);
            }
        }
        protected void SessionClear()
        {
            Session["BranchCode"] = string.Empty;
            Session["UserId"] = string.Empty;
            Session["UserGroup"] = string.Empty;
            Session["UserName"] = string.Empty;
            Session["UserDateTime"] = string.Empty;
            Session["PwdRenewal"] = string.Empty;
            Session["LogFileName"] = string.Empty;
            Session["Pwd"] = string.Empty;
            Session["Pwd_Expiry"] = string.Empty;
            Session["PwdReminderFlag"] = string.Empty;
            Session["LastViewed"] = string.Empty;
            Session["WelcomeUserName"] = string.Empty;
            Session["FinID"] = string.Empty;
            Session["FinName"] = string.Empty;
            //Session["PCI_ENCRYPT"] = string.Empty;
            //Session["PCI_USERINTERFACE"] = string.Empty;
            //Session["PCI_REPORTS"] = string.Empty;
            //Session["PCI_MASK_CHAR"] = string.Empty;
            //Session["PCI_ALGORITHM"] = string.Empty;
            //Session["PCI_FIELDS"] = string.Empty;
            Session["PAN_START_POS"] = string.Empty;
            Session["PAN_LENGTH"] = string.Empty;
        }
    }
}