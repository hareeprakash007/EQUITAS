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
namespace StarRecon
{
    public partial class MasterPage : System.Web.UI.MasterPage
    {
        ActivityLog activityLog = new ActivityLog();
        BL_MasterPage objMaster = new BL_MasterPage();
        ChkLicense objChk = new ChkLicense();
        Recon_Common.Login login = new Recon_Common.Login(HttpContext.Current.Session);
        clsMsgBoxConfigcs MsgConfig = new clsMsgBoxConfigcs();
        protected string ScreenName = "Master Page";
        protected void Page_Load(object sender, EventArgs e)
        {
            BL_MasterPage.Validate(this.Page, forgeryToken);
            string value = string.Empty;
            if (Request.Cookies["AuthToken"] != null)
            {
                value = Request.Cookies["AuthToken"].Value;
            }
            if (Session["AuthToken"]==null)
            {
                checksession();
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            if (Session["AuthToken"].ToString() == value)
            {
            }
            else if (value == "")
            {
                checksession();
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            else if (value == "null" || value == "Null")
            {
                checksession();
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            else
            {
                checksession();
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            string ses = string.Empty;
            string tabID = string.Empty;
            ses = objMaster.GetSessionID();
            tabID = objMaster.GetCurrTabID();
            if (ses != "" && tabID!="")
            {
                if (ses != Session.SessionID.ToString())
                {
                    Session.Abandon();
                    Response.Redirect("Default.aspx");
                    return;
                }
                if (Request.Cookies["SR_BTID"] != null)
                {
                    string starRecon_BrowserTabID = Request.Cookies["SR_BTID"].Value;
                    if (tabID != starRecon_BrowserTabID)
                    {
                        //Session.Abandon();
                        Response.Redirect("SessionExpired.aspx");
                        return;
                    }
                }
                
            }
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {
                if (Request.UserAgent.IndexOf("AppleWebKit") > 0)
                {
                    Request.Browser.Adapters.Clear();
                }
                if (!IsPostBack)
                {
                    try
                    {
                        lblWelcomeUser.Text = "Welcome " + Session["UserName"].ToString();
                        lblLastLogin.Text = lblLastLogin.Text + "     " + Session["LastViewed"].ToString() + "...!";
                        lblCurrFin.Text = lblCurrFin.Text + "     " + Session["FinName"].ToString();

                        if (Session["SETUPCHKEXPIRY"].ToString() == "Y" && Session["SETUPEXPIRYALERT"].ToString() == "Y")
                        {
                            lblSetup.Visible = true;
                            lblSetup.Text = "Alert Message :- StarRECON Trail Version will expire on " + Session["SETUPEXPIRYDATE"].ToString().Trim() + "...!";
                            objMaster.Write("MasterPage->PageLoad-> StarRECON License Expiry Alert->" + lblSetup.Text);
                        }
                        


                        string FileDate = objMaster.GetMaxFileDate();
                        if (FileDate != string.Empty)
                        {
                            lblFileDate.Text = " Last File Processing Date : " + Convert.ToDateTime(FileDate).Date.ToString("dd/MM/yyyy") + "...!";
                            // objMaster.Write("MasterPage->PageLoad->" + lblFileDate.Text);
                            //lblFileDate.Visible = true;
                            lblFileDate.Visible = false;//No need to Display the date in marquee
                        }
                        GenerateMenu(objMaster.GetMenus(Session["UserGroup"].ToString()));
                    }
                    catch (Exception ex)
                    {
                        objMaster.Write("Master Page Exception Log" + ex);
                        //checksession();
                        //Session.Abandon();
                        Response.Redirect("Default.aspx");
                    }

                }
                if (Session["LDAP"].ToString() == "N")
                {

                    if (Session["PwdReminder"].ToString() != "")
                    {
                        lblPwdExpiryMSG.Visible = true;
                        lblPwdExpiryMSG.Text = "Alert Message :- Your Password will expire on " + Session["PwdReminder"].ToString().Trim() + "...!";
                        objMaster.Write("MasterPage->PageLoad-> PwdExpiryMSG Expiry Alert->" + lblPwdExpiryMSG.Text);
                    }
                    else
                    {
                        lblPwdExpiryMSG.Visible = false;
                    }
                    txtNewPwd.MaxLength = Convert.ToInt32(HttpContext.Current.Session["Pwd_Max_Len"].ToString().Trim());
                    txtConfirmPwd.MaxLength = Convert.ToInt32(HttpContext.Current.Session["Pwd_Max_Len"].ToString().Trim());
                    PwdChar.Value = HttpContext.Current.Session["Pwd_Char"].ToString().Trim();
                    PwdNumber.Value = HttpContext.Current.Session["Pwd_Num"].ToString().Trim();
                    PwdSpl.Value = HttpContext.Current.Session["Pwd_Spl"].ToString().Trim();
                    PwdMaxLen.Value = HttpContext.Current.Session["Pwd_Max_Len"].ToString().Trim();
                    PwdMinLen.Value = HttpContext.Current.Session["Pwd_Min_Len"].ToString().Trim();
                    EncryptDecrypt.EncryptDecrypt ed = new EncryptDecrypt.EncryptDecrypt();
                    OldPwd.Value = ed.DecryptText(Session["Pwd"].ToString().Trim());
                    ScriptManager.RegisterStartupScript(this, GetType(), "PwdKeyPress1", "PasswordKeyPress('1');", true);
                    ScriptManager.RegisterStartupScript(this, GetType(), "PwdKeyPress2", "PasswordKeyPress('2');", true);
                }
                if (ddlFinancial.Items.Count <= 0)
                {
                    login.Write(ScreenName + ":- No Financial Configure to this user...!");
                    ScriptManager.RegisterStartupScript(this, GetType(), "AlertMsg", "alert('" + MsgConfig.GetXMLValues("L_MSG_7") + "');", true);
                    return;
                }
            }
            catch (Exception ex)
            {
                activityLog.Write("MasterPage->PageLoad->Exception->" + ex.Message.ToString());
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + ex.Message.ToString().Replace("'", "") + "');", true);
            }

        }
        public void checksession()
        {
            if (Session["LoggedIn"] != null && Session["AuthToken"] != null
           && Request.Cookies["AuthToken"] != null)
            {
                if (!Session["AuthToken"].ToString().Equals(
                   Request.Cookies["AuthToken"].Value))
                {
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
                    objMaster.UpdateLogOut();
                    login.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Report Page", Session["UserName"].ToString() + "-" + "User Logout");
                }
            }
        }
        protected void lnkbtnLogOut_Click(object sender, EventArgs e)
        {
            try
            {
                objMaster.UpdateLogOut();
            }
            catch (Exception ex)
            {
                activityLog.Write("MasterPage->LogOut->Exception->" + ex.Message);
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + ex.Message.ToString() + "');", true);
            }
            finally
            {
                Session.Clear();
                Session.RemoveAll();
                Session.Abandon();
                Response.Cookies["ASP.NET_SessionId"].Expires = DateTime.Now.AddYears(-30);
                Response.Cookies.Add(new HttpCookie("ASP.NET_SessionId", ""));
                ScriptManager.RegisterStartupScript(this, GetType(), "DeleteCookie", "DeleteCookie();", true);
                Response.Redirect("Default.aspx", false);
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

                    if (Session["Pwd"].ToString() != ed.EncryptText(txtOldPwd.Text.Trim()))
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + MsgConfig.GetXMLValues("L_MSG_20") + "');", true);
                        return;
                    }

                    string fla = UName_Pwd_Validation(txtNewPwd.Text, "P");
                    if (fla != "SUCCESS")
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + fla + "');", true);
                        return;
                    }

                    string result = login.ChangePwd(txtNewPwd.Text.Trim(), Session["UserId"].ToString(), ScreenName);
                    if (result == "")
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + MsgConfig.GetXMLValues("L_MSG_10") + "');", true);
                        return;
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + result + "');", true);
                        return;
                    }
                    //ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + MsgConfig.GetXMLValues("L_MSG_10") + "');", true);
                    //Response.Redirect("Default.aspx", false);
                }
                else
                {
                    login.Write(ScreenName + ":- " + MsgConfig.GetXMLValues("L_MSG_8"));
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + MsgConfig.GetXMLValues("L_MSG_8") + "');", true);
                    return;
                }
            }
            catch (Exception ex)
            {
                login.Write(ScreenName + "Change Password Exception --> " + ex.Message);
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + MsgConfig.GetXMLValues("ERR_MSG_3") + "');", true);
                return;
            }
        }

        protected string UName_Pwd_Validation(string Value, string UNameORPwdFlag)
        {
            string _Char = string.Empty, _Num = string.Empty, _Spl = string.Empty, Msg = string.Empty, Result = string.Empty;

            if (UNameORPwdFlag == "P")
            {
                Msg = "Password";

                if (Value.Length < Convert.ToInt32(Session["Pwd_Min_Len"].ToString()) || Value.Length > Convert.ToInt32(Session["Pwd_Max_Len"].ToString()))
                {
                    Result = "Password Length must be " + Session["Pwd_Min_Len"].ToString() + " to " + Session["Pwd_Max_Len"].ToString() + " Characters";
                    return Result;
                }

                _Char = Session["Pwd_Char"].ToString();
                _Num = Session["Pwd_Num"].ToString();
                _Spl = Session["Pwd_Spl"].ToString();
            }
            else if (UNameORPwdFlag == "N")
            {
                Msg = "User Name";
                if (Value.Length < Convert.ToInt32(Session["Usr_Min_Len"].ToString()) || Value.Length > Convert.ToInt32(Session["Usr_Max_Len"].ToString()))
                {
                    Result = "User Name Length must be " + Session["Usr_Min_Len"].ToString() + " to " + Session["Usr_Max_Len"].ToString() + " Characters";
                    return Result;
                }
                _Char = Session["Usr_Char"].ToString();
                _Num = Session["Usr_Num"].ToString();
                _Spl = Session["Usr_Spl"].ToString();
            }


            bool junk_flag = true;

            foreach (char chk in Value)
            {
                if (!"abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890.,~!@#$%^&*?|".Contains(chk.ToString()))
                {
                    junk_flag = false;
                    break;
                }
            }
            if (!junk_flag)
            {
                Result = Msg + " Should be Proper Values..!";
                return Result;
            }
            bool char_flag = false;
            if (_Char == "1")
            {
                //USER NAME SHOULD HAVE ALPHABETS
                foreach (char chk in Value)
                {
                    if ("abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ".Contains(chk.ToString()))
                    {
                        char_flag = true;
                        break;
                    }
                }
            }
            else
            {
                char_flag = true;
                foreach (char chk in Value)
                {
                    if ("abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ".Contains(chk.ToString()))
                    {
                        char_flag = false;
                        break;
                    }
                }
            }
            bool num_flag = false;
            if (_Num == "1")
            {
                foreach (char chk in Value)
                {
                    if ("1234567890".Contains(chk.ToString()))
                    {
                        num_flag = true;
                        break;
                    }
                }
            }
            else
            {
                num_flag = true;
                foreach (char chk in Value)
                {
                    if ("1234567890".Contains(chk.ToString()))
                    {
                        num_flag = false;
                        break;
                    }
                }
            }

            bool spl_flag = false;
            if (_Spl == "1")
            {
                foreach (char chk in Value)
                {
                    if (".,~!@#$%^&*?|".Contains(chk.ToString()))
                    {
                        spl_flag = true;
                        break;
                    }
                }
            }
            else
            {
                spl_flag = true;
                foreach (char chk in Value)
                {
                    if ("~!@#$%^&*?|".Contains(chk.ToString()))
                    {
                        spl_flag = false;
                        break;
                    }
                }
            }//USR_CHAR,USR_NUMBER,USR_SPECIAL
            string pwd_type = _Char + _Num + _Spl;

            if (pwd_type == "000")
            {
                //Pls Config pwd
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Please do " + Msg + " Configuration Properly..!');", true);
                return Result;
            }

            //msg population
            switch (pwd_type)
            {
                case "111":
                    if (!(char_flag == true && num_flag == true && spl_flag == true))
                    {
                        Result = "" + Msg + " Should be combination of Alphabets,Numerics and Special Characters..!";
                        return Result;
                    }
                    break;
                case "110":
                    if (!(char_flag == true && num_flag == true && spl_flag == true))
                    {
                        Result = "" + Msg + " Should be combination of Alphabets and Numerics..!";
                        return Result;
                    }
                    break;
                case "101":
                    if (!(char_flag == true && num_flag == true && spl_flag == true))
                    {
                        Result = "" + Msg + " Should be Combination of Alphabets and Special Characters..!";
                        return Result;
                    }
                    break;
                case "011":
                    if (!(char_flag == true && num_flag == true && spl_flag == true))
                    {
                        Result = "" + Msg + " Should be Combination of Numbers and Special Characters..!";
                        return Result;
                    }
                    break;
                case "100":
                    if (!(char_flag == true && num_flag == true && spl_flag == true))
                    {
                        Result = "" + Msg + " Should be contain only Alphabets..!";
                        return Result;
                    }
                    break;
                case "010":
                    if ((char_flag == true && num_flag == true && spl_flag == true))
                    {
                        Result = "" + Msg + " Should be contain only Numbers..!";
                        return Result;
                    }
                    break;
                case "001":
                    if (!(char_flag == true && num_flag == true && spl_flag == true))
                    {
                        Result = "" + Msg + " Should be contain only Special Characters..!";
                        return Result;
                    }
                    break;

            }
            return "SUCCESS";
        }

        protected void btnChgFinancial_Click(object sender, EventArgs e)
        {
            try
            {
                Session["FinID"] = ddlFinancial.SelectedValue.Trim();
                Session["FinName"] = ddlFinancial.SelectedItem.Text.Trim();
                lblCurrFin.Text = lblCurrFin.Text + "     " + Session["FinName"].ToString();
                //login.PCIComplianceDetails(ScreenName);
                login.Write(ScreenName + " :- Current Login Financial" + Session["FinName"]);
                Response.Redirect("Recon.aspx", false);
            }
            catch (Exception ex)
            {
                login.Write(ScreenName + "Financial Exception --> " + ex.Message);
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + MsgConfig.GetXMLValues("ERR_MSG_2") + "');", true);
                return;
            }
        }

        public void GenerateMenu(DataTable dt)
        {
            try
            {
                string ReqURL = this.Request.RawUrl;
                string hostRURL = HttpContext.Current.Request.Url.Host;
                string hostUrlReferrer = HttpContext.Current.Request.UrlReferrer.Host;
                if (hostRURL != hostUrlReferrer)
                {
                    checksession();
                    Session.Abandon();
                    Response.Redirect("Default.aspx");
                    return;
                }
                objMaster.Write("Getting URL : " + ReqURL);
                int Findindex = ReqURL.LastIndexOf('/');
                string Url = ReqURL.Substring(Findindex);
                string MyReferrer = Request.UrlReferrer.ToString();
                objMaster.Write("MyReferrer: " + MyReferrer);
                DataRow dr = dt.AsEnumerable().Where(row => row.Field<string>("MENU_URL").Contains(Url.Replace("/", ""))).FirstOrDefault();
                if (dr == null)
                {
                    checksession();
                    Session.Abandon();
                    Response.Redirect("Default.aspx");
                    return;
                }
                if (dr != null)
                {
                    objMaster.Write("Requested Menu Id : " + dr.ItemArray[0].ToString());
                    objMaster.Write("Requested Menu Name : " + dr.ItemArray[1].ToString());
                    Session["MenuId"] = dr.ItemArray[0].ToString();
                    Session["MODE"] = dr.ItemArray[6].ToString();
                    objMaster.UpdateMenuTable(Session["MODE"].ToString());
                    if (ReqURL.Contains("Mode=1"))
                    { spanPageTitle.InnerText = dr["MENU_DESC"].ToString().Trim(); }
                    else if (ReqURL.Contains("Mode=2"))
                    { spanPageTitle.InnerText = dr["MENU_DESC"].ToString().Replace("Create", "Edit").Replace("Add", "Edit").Trim(); }
                    else if (ReqURL.Contains("Mode=3"))
                    { spanPageTitle.InnerText = dr["MENU_DESC"].ToString().Replace("Create", "Delete").Replace("Add", "Delete").Trim(); }
                    else if (ReqURL.Contains("Mode=4"))
                    { spanPageTitle.InnerText = dr["MENU_DESC"].ToString().Replace("Create", "Authorize/De-Authorize").Replace("ADD", "Authorize/De-Authorize").Trim(); }
                    else if (ReqURL.Contains("Mode=5"))
                    { spanPageTitle.InnerText = dr["MENU_DESC"].ToString().Replace("Create", "Delete Authorize/De-Authorize").Replace("Add", "Delete Authorize/De-Authorize").Trim(); }
                    else if (ReqURL.Contains("Mode=6"))
                    { spanPageTitle.InnerText = dr["MENU_DESC"].ToString().Replace("Create", "View").Replace("Add", "View").Trim(); }
                    else
                    { spanPageTitle.InnerText = dr["MENU_DESC"].ToString().Trim(); }

                    if (dr["MENU_DESC"].ToString().Trim() == "Three-Way Recon Report")
                        spanPageTitle.InnerText = "Reports";
                    if (dr["MENU_URL"].ToString().Trim() == "Recon.aspx")
                        spanPageTitle.InnerText = "Home Page";
                }
                string Qry = string.Empty;
                Qry = "<ul class=\"menu\">";
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow drMain in dt.Rows)
                    {
                        if (drMain["MENU_PID"].ToString() == "")
                        {
                            Qry = Qry + "<li><a href=\"" + drMain["MENU_URL"] + "\" class=\"parent\"><span>" + drMain["MENU_NAME"] + "</span></a>";
                            DataRow[] drSubFilter1 = dt.Select("MENU_PID=" + drMain["MENU_ID"].ToString(), "MENU_ORDER ASC");
                            if (drSubFilter1 != null)
                            {
                                if (drSubFilter1.Length > 0)
                                {
                                    Qry = Qry + "<div><ul>";
                                    foreach (DataRow drSub1 in drSubFilter1)
                                    {
                                        DataRow[] drSubFilter2 = dt.Select("MENU_PID=" + drSub1["MENU_ID"].ToString(), "MENU_ORDER ASC");
                                        if (drSubFilter2 != null && drSubFilter2.Length > 0)
                                            Qry = Qry + "<li><a href=\"" + drSub1["MENU_URL"] + "\" class=\"parent\"><span>" + drSub1["MENU_NAME"] + "</span></a>";
                                        else
                                            Qry = Qry + "<li><a href=\"" + drSub1["MENU_URL"] + "\"><span>" + drSub1["MENU_NAME"] + "</span></a>";

                                        if (drSubFilter2 != null)
                                        {
                                            if (drSubFilter2.Length > 0)
                                            {
                                                Qry = Qry + "<div><ul>";
                                                foreach (DataRow drSub2 in drSubFilter2)
                                                {

                                                    DataRow[] drSubFilter3 = dt.Select("MENU_PID=" + drSub2["MENU_ID"].ToString(), "MENU_ORDER ASC");
                                                    if (drSubFilter3 != null && drSubFilter3.Length > 0)
                                                        Qry = Qry + "<li><a href=\"" + drSub2["MENU_URL"] + "\" class=\"parent\"><span>" + drSub2["MENU_NAME"] + "</span></a>";
                                                    else
                                                        Qry = Qry + "<li><a href=\"" + drSub2["MENU_URL"] + "\"><span>" + drSub2["MENU_NAME"] + "</span></a>";

                                                    if (drSubFilter3 != null)
                                                    {
                                                        if (drSubFilter3.Length > 0)
                                                        {
                                                            Qry = Qry + "<div><ul>";

                                                            foreach (DataRow drSub3 in drSubFilter3)
                                                            {

                                                                DataRow[] drSubFilter4 = dt.Select("MENU_PID=" + drSub3["MENU_ID"].ToString(), "MENU_ORDER ASC");
                                                                if (drSubFilter4 != null && drSubFilter4.Length > 0)
                                                                    Qry = Qry + "<li><a href=\"" + drSub3["MENU_URL"] + "\" class=\"parent\"><span>" + drSub3["MENU_NAME"] + "</span></a>";
                                                                else
                                                                    Qry = Qry + "<li><a href=\"" + drSub3["MENU_URL"] + "\"><span>" + drSub3["MENU_NAME"] + "</span></a>";

                                                                if (drSubFilter4 != null)
                                                                {
                                                                    if (drSubFilter4.Length > 0)
                                                                    {
                                                                        Qry = Qry + "<div><ul>";
                                                                        foreach (DataRow drSub4 in drSubFilter4)
                                                                        {
                                                                            Qry = Qry + "<li><a href=\"" + drSub4["MENU_URL"] + "\"><span>" + drSub4["MENU_NAME"] + "</span></a></li>";
                                                                        }
                                                                        Qry = Qry + "</ul></div>";
                                                                    }
                                                                }
                                                                Qry = Qry + "</li>";
                                                            }

                                                            Qry = Qry + "</ul></div>";
                                                        }
                                                    }
                                                    Qry = Qry + "</li>";
                                                }
                                                Qry = Qry + "</ul></div>";
                                            }
                                        }
                                        Qry = Qry + "</li>";
                                    }
                                    Qry = Qry + "</ul></div>";
                                }
                            }
                            Qry = Qry + "</li>";
                        }

                    }
                    Qry = Qry + "</ul>";
                    menu.InnerHtml = Qry;
                }
                objMaster.Write("GenerateMenu Ended Successfully");
            }
            catch (Exception ex)
            {
                objMaster.Write(ScreenName + "Exception GenerateMenu here --> " + ex.Message);
                checksession();
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
        }


        //public void GenerateMenu(DataTable dt)
        //{
        //    try
        //    {
        //        string ReqURL = this.Request.RawUrl;
        //        //  objMaster.Write("Getting URL : " + ReqURL);
        //        int Findindex = ReqURL.LastIndexOf('/');
        //        string Url = ReqURL.Substring(Findindex);
        //        DataRow dr = dt.AsEnumerable().Where(row => row.Field<string>("MENU_URL").Contains(Url.Replace("/", ""))).FirstOrDefault();
        //        if (dr != null)
        //        {
        //            //objMaster.Write("Requested Menu Id : " + dr.ItemArray[0].ToString());
        //            //objMaster.Write("Requested Menu Name : " + dr.ItemArray[1].ToString());
        //            Session["MenuId"] = dr.ItemArray[0].ToString();
        //            Session["MODE"] = dr.ItemArray[6].ToString();
        //            objMaster.UpdateMenuTable(Session["MODE"].ToString());
        //            if (ReqURL.Contains("Mode=1"))
        //            { spanPageTitle.InnerText = dr["MENU_DESC"].ToString().Trim(); }
        //            else if (ReqURL.Contains("Mode=2"))
        //            { spanPageTitle.InnerText = dr["MENU_DESC"].ToString().Replace("Create", "Edit").Replace("Add", "Edit").Trim(); }
        //            else if (ReqURL.Contains("Mode=3"))
        //            { spanPageTitle.InnerText = dr["MENU_DESC"].ToString().Replace("Create", "Delete").Replace("Add", "Delete").Trim(); }
        //            else if (ReqURL.Contains("Mode=4"))
        //            { spanPageTitle.InnerText = dr["MENU_DESC"].ToString().Replace("Create", "Authorize/De-Authorize").Replace("ADD", "Authorize/De-Authorize").Trim(); }
        //            else if (ReqURL.Contains("Mode=5"))
        //            { spanPageTitle.InnerText = dr["MENU_DESC"].ToString().Replace("Create", "Delete Authorize/De-Authorize").Replace("Add", "Delete Authorize/De-Authorize").Trim(); }
        //            else if (ReqURL.Contains("Mode=6"))
        //            { spanPageTitle.InnerText = dr["MENU_DESC"].ToString().Replace("Create", "View").Replace("Add", "View").Trim(); }
        //            else
        //            { spanPageTitle.InnerText = dr["MENU_DESC"].ToString().Trim(); }

        //            if (dr["MENU_DESC"].ToString().Trim() == "Three-Way Recon Report")
        //                spanPageTitle.InnerText = "Reports";
        //            if (dr["MENU_URL"].ToString().Trim() == "Recon.aspx")
        //                spanPageTitle.InnerText = "Home Page";
        //        }
        //        string Qry = string.Empty;
        //        Qry = "<ul class=\"menu\">";
        //        if (dt.Rows.Count > 0)
        //        {
        //            foreach (DataRow drMain in dt.Rows)
        //            {
        //                if (drMain["MENU_PID"].ToString() == "")
        //                {
        //                    Qry = Qry + "<li><a href=\"" + drMain["MENU_URL"] + "\" class=\"parent\"><span>" + drMain["MENU_NAME"] + "</span></a>";
        //                    DataRow[] drSubFilter1 = dt.Select("MENU_PID=" + drMain["MENU_ID"].ToString(), "MENU_ORDER ASC");
        //                    if (drSubFilter1 != null)
        //                    {
        //                        if (drSubFilter1.Length > 0)
        //                        {
        //                            Qry = Qry + "<div><ul>";
        //                            foreach (DataRow drSub1 in drSubFilter1)
        //                            {
        //                                DataRow[] drSubFilter2 = dt.Select("MENU_PID=" + drSub1["MENU_ID"].ToString(), "MENU_ORDER ASC");
        //                                if (drSubFilter2 != null && drSubFilter2.Length > 0)
        //                                    Qry = Qry + "<li><a href=\"" + drSub1["MENU_URL"] + "\" class=\"parent\"><span>" + drSub1["MENU_NAME"] + "</span></a>";
        //                                else
        //                                    Qry = Qry + "<li><a href=\"" + drSub1["MENU_URL"] + "\"><span>" + drSub1["MENU_NAME"] + "</span></a>";

        //                                if (drSubFilter2 != null)
        //                                {
        //                                    if (drSubFilter2.Length > 0)
        //                                    {
        //                                        Qry = Qry + "<div><ul>";
        //                                        foreach (DataRow drSub2 in drSubFilter2)
        //                                        {

        //                                            DataRow[] drSubFilter3 = dt.Select("MENU_PID=" + drSub2["MENU_ID"].ToString(), "MENU_ORDER ASC");
        //                                            if (drSubFilter3 != null && drSubFilter3.Length > 0)
        //                                                Qry = Qry + "<li><a href=\"" + drSub2["MENU_URL"] + "\" class=\"parent\"><span>" + drSub2["MENU_NAME"] + "</span></a>";
        //                                            else
        //                                                Qry = Qry + "<li><a href=\"" + drSub2["MENU_URL"] + "\"><span>" + drSub2["MENU_NAME"] + "</span></a>";

        //                                            if (drSubFilter3 != null)
        //                                            {
        //                                                if (drSubFilter3.Length > 0)
        //                                                {
        //                                                    Qry = Qry + "<div><ul>";

        //                                                    foreach (DataRow drSub3 in drSubFilter3)
        //                                                    {

        //                                                        DataRow[] drSubFilter4 = dt.Select("MENU_PID=" + drSub3["MENU_ID"].ToString(), "MENU_ORDER ASC");
        //                                                        if (drSubFilter4 != null && drSubFilter4.Length > 0)
        //                                                            Qry = Qry + "<li><a href=\"" + drSub3["MENU_URL"] + "\" class=\"parent\"><span>" + drSub3["MENU_NAME"] + "</span></a>";
        //                                                        else
        //                                                            Qry = Qry + "<li><a href=\"" + drSub3["MENU_URL"] + "\"><span>" + drSub3["MENU_NAME"] + "</span></a>";

        //                                                        if (drSubFilter4 != null)
        //                                                        {
        //                                                            if (drSubFilter4.Length > 0)
        //                                                            {
        //                                                                Qry = Qry + "<div><ul>";
        //                                                                foreach (DataRow drSub4 in drSubFilter4)
        //                                                                {
        //                                                                    Qry = Qry + "<li><a href=\"" + drSub4["MENU_URL"] + "\"><span>" + drSub4["MENU_NAME"] + "</span></a></li>";
        //                                                                }
        //                                                                Qry = Qry + "</ul></div>";
        //                                                            }
        //                                                        }
        //                                                        Qry = Qry + "</li>";
        //                                                    }

        //                                                    Qry = Qry + "</ul></div>";
        //                                                }
        //                                            }
        //                                            Qry = Qry + "</li>";
        //                                        }
        //                                        Qry = Qry + "</ul></div>";
        //                                    }
        //                                }
        //                                Qry = Qry + "</li>";
        //                            }
        //                            Qry = Qry + "</ul></div>";
        //                        }
        //                    }
        //                    Qry = Qry + "</li>";
        //                }

        //            }
        //            Qry = Qry + "</ul>";
        //            menu.InnerHtml = Qry;
        //        }
        //        // objMaster.Write("GenerateMenu Ended Successfully");
        //    }
        //    catch (Exception ex)
        //    {
        //        objMaster.Write(ScreenName + "Exception GenerateMenu here --> " + ex.Message);
        //    }
        //}
    }
}
