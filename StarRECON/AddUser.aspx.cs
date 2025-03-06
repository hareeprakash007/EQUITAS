using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Common;
using Recon_Configuration;
using Recon_Users;
using System.Data.SqlClient;
using System.Drawing;
using System.Security.Principal;
using System.Text.RegularExpressions;
using System.Linq;

namespace StarRecon
{
    public partial class AddUser : System.Web.UI.Page
    {
        public string ScreenName = "User Details";
        string WCndtQuery = string.Empty;
        string LDAPFLAG = string.Empty;
        BL_User_Details ObjUser = new BL_User_Details();
        ActivityLog objAct = new ActivityLog();
        ChkLicense chklic = new ChkLicense();
        LDAPUSERDetdails ObjLDAPUSER = new LDAPUSERDetdails();
        public int UserValue = 0;
        public int PassValue = 0;
        EncryptDecrypt.EncryptDecrypt endn = new EncryptDecrypt.EncryptDecrypt();
        string AproveRejStatus = string.Empty;
        public static bool IsValidEmailId(string InputEmail)
        {
            Regex regex = new Regex(@"\A(?:[A-Za-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[A-Za-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[A-Za-z0-9](?:[A-Za-z0-9-]*[A-Za-z0-9])?\.)+[A-Za-z0-9](?:[A-Za-z0-9-]*[A-Za-z0-9])?)\Z");
            Match match = regex.Match(InputEmail);
            if (match.Success)
                return true;
            else
                return false;
        }
        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            if (!String.IsNullOrEmpty(txtUser.Text))
            {
                string UserName = txtUser.Text;
                DataTable dt1 = new DataTable();
                dt1 = ObjUser.GetUserDetailss(UserName);
                if (dt1.Rows.Count > 0)
                {
                    DataRow row = dt1.Rows[0];
                    string UserID = row["USER_ID"].ToString();
                    string User_Name = row["USER_NAME"].ToString();
                    string UserType = row["LDAP_FLAG"].ToString();
                    if (UserType == "" || UserType == "N")
                    {
                        rbluserauthendication.SelectedValue = "A";
                        //ddlUserName.Items.Clear();
                        string FinId = HttpContext.Current.Session["FinId"].ToString();
                        ddlFinancialId.SelectedValue = FinId;
                        //  ddlUserName.SelectedValue = User_Name;
                        ddlUserName.SelectedItem.Text = User_Name;

                        ddlProfile.Items.Clear();
                        ObjUser.BindProfileUser(ddlProfile, FinId);

                        BindUserDetails(UserID);

                    }
                    else
                    {
                        rbluserauthendication.SelectedValue = "L";

                        BindUserDetails(UserID);
                    }
                }
                else
                {
                    lblMsg.Text = "The user is not available";
                }


            }

        }
        public void BindUserDetails(string Username, string Option)
        {
            DataTable dt3 = new DataTable();
            DataTable dt4 = new DataTable();
            DataTable dt5 = new DataTable();
            //dt3 = ObjUser.BindMenusbyGroup(ddlProfile.SelectedValue, ScreenName, "M");
            //dt4 = ObjUser.BindMenusbyGroup(ddlProfile.SelectedValue, ScreenName, "C");
            //dt5 = ObjUser.BindMenusbyGroup(ddlProfile.SelectedValue, ScreenName, "D");
            string zone = string.Empty;
            string district = string.Empty;
            if (Option == "Select")
            {
                zone = ObjUser.BindZoneUser(chkZone, Session["FinId"].ToString(), ddlUserName.SelectedValue, ScreenName);
            }
            if (!string.IsNullOrEmpty(zone))
                ObjUser.BindDistricts(chkDistrict, zone, Session["FinId"].ToString(), ScreenName);

            district = ObjUser.BindDistrictUser(chkDistrict, Session["FinId"].ToString(), ddlUserName.SelectedValue, ScreenName);
            if (!string.IsNullOrEmpty(district))
                ObjUser.BindBranches(ChkBranch, district, Session["FinId"].ToString(), ScreenName);
            ObjUser.BindBranchUser(ChkBranch, Session["FinId"].ToString(), ddlUserName.SelectedValue, ScreenName);
            pnlTreeview.Enabled = false;
            Panel1.Enabled = false;
            Panel2.Enabled = false;
            if (Request.QueryString["Mode"].ToString() == "2")
            {
                pnlTreeview.Enabled = true;
                Panel1.Enabled = true;
                Panel2.Enabled = true;
            }

            tvMainMenu.Nodes.Clear();
            tvSubMenu.Nodes.Clear();
            tvDirectMenu.Nodes.Clear();

            //Assign Maker Menus to Maker TreeView
            ////BindTreeView(dt, tvMainMenu);
            ////CheckTreeView(dt, tvMainMenu);
            //Assign Checker Menus to Checker TreeView
            ////BindTreeView(dt1, tvSubMenu);
            ////CheckTreeView(dt1, tvSubMenu);
            //Assign Direct Menus to Direct TreeView
            ////BindTreeView(dt2, tvDirectMenu);
            ////CheckTreeView(dt2, tvDirectMenu);



            tvMainMenu.ExpandAll();
            tvSubMenu.ExpandAll();
            tvDirectMenu.ExpandAll();
        }
        public void BindUserDetails(string strUserID)
        {
            try
            {
                string cblBranch = string.Empty;
                DataTable dt = new DataTable();
                string UsrDetails = string.Empty;
                string[] dataSplit;
                txtFirstName.Text = string.Empty;
                txtLastName.Text = string.Empty;
                txtMailId.Text = string.Empty;
                txtUserDescription.Text = string.Empty;
                txtMaker.Text = string.Empty;
                txtChecker.Text = string.Empty;
                txtMakerDt.Text = string.Empty;
                txtCheckerDt.Text = string.Empty;
                txtlblAuthStatus.Text = string.Empty;
                txtRecon.Text = string.Empty;
                txtRecon.Enabled = false;
                txtMaker.Enabled = false;
                txtChecker.Enabled = false;
                txtMakerDt.Enabled = false;
                txtCheckerDt.Enabled = false;
                txtlblAuthStatus.Enabled = false;

                ddlProfile.SelectedIndex = 0;
                tvDirectMenu.Nodes.Clear();
                tvMainMenu.Nodes.Clear();
                tvSubMenu.Nodes.Clear();
                lblMsg.Text = string.Empty;
                if (txtUser.Text.ToString() != null)
                {
                    ddlProfile.Enabled = true;
                    dt = ObjUser.GetUserDetails(strUserID, ScreenName, Request.QueryString["Mode"].ToString());
                    if (dt.Rows.Count > 0)
                    {
                        DataRow[] dr1 = dt.Select("usertype='None'");
                        DataRow[] dr2 = dt.Select("usertype='Branch'");
                        DataRow[] dr3 = dt.Select("usertype='Merchant'");
                        if (dr1.Length > 0)
                        {

                            if (ddlProfile.Items.Count > 0)
                            {
                                ddlProfile.SelectedIndex = ddlProfile.Items.IndexOf(ddlProfile.Items.FindByValue(dt.Rows[0][2].ToString()));
                            }

                            //ddlProfile.SelectedValue = dt.Rows[0][2].ToString();
                            if (ddlProfile.SelectedIndex > 0) { BindUserDetails(txtUser.Text, "Select"); }
                            txtMailId.Text = dt.Rows[0][1].ToString();
                            txtMaker.Text = dt.Rows[0][8].ToString();
                            txtChecker.Text = dt.Rows[0][9].ToString();
                            txtMakerDt.Text = dt.Rows[0][10].ToString();
                            txtCheckerDt.Text = dt.Rows[0][11].ToString();
                            RdpStatus.SelectedValue = dt.Rows[0]["ACTIVE_STATUS"].ToString();
                            cblBranch = dt.Rows[0]["DEVICE_ID"].ToString();
                            string pattern = @"([^,]+)";
                            string replacement = "'$1'";

                            string deviceid = Regex.Replace(cblBranch, pattern, replacement);
                            txtRecon.Text = ObjUser.GetDevicename(deviceid, Session["FinId"].ToString());
                            ddlRecon.Visible = false;
                            txtRecon.Visible = true;
                            if (dt.Rows[0][12].ToString() == "A")
                            {

                                txtlblAuthStatus.Text = "Authorized";
                            }
                            if (dt.Rows[0][12].ToString() == "R")
                            {

                                txtlblAuthStatus.Text = "De-Authorized";
                            }
                            if (dt.Rows[0][12].ToString() == "P")
                            {

                                txtlblAuthStatus.Text = "Waiting for Authorization";
                            }

                            UsrDetails = dt.Rows[0][0].ToString();
                            dataSplit = UsrDetails.Split(new char[] { '^' }, StringSplitOptions.RemoveEmptyEntries);
                            if (dataSplit.Length == 3)
                            {
                                txtFirstName.Text = dataSplit[0].ToString();
                                txtLastName.Text = dataSplit[1].ToString();
                                txtUserDescription.Text = dataSplit[2].ToString();
                            }
                            else if (dataSplit.Length == 2)
                            {
                                txtFirstName.Text = dataSplit[0].ToString();
                                txtLastName.Text = dataSplit[1].ToString();
                                txtUserDescription.Text = string.Empty;
                            }
                            else if (dataSplit.Length == 1)
                            {
                                txtFirstName.Text = string.Empty;
                                txtLastName.Text = string.Empty;
                                txtUserDescription.Text = dataSplit[0].ToString();
                            }
                            else
                            {
                                txtFirstName.Text = string.Empty;
                                txtLastName.Text = string.Empty;
                                txtUserDescription.Text = string.Empty;
                            }

                            ddlsecqus.SelectedValue = endn.DecryptText(dt.Rows[0][3].ToString());
                            txtsecans.Text = endn.DecryptText(dt.Rows[0][4].ToString());

                            ddlOptions.ClearSelection();
                            ddlOptions.Items.FindByText(dt.Rows[0][7].ToString()).Selected = true;
                            if (Request.QueryString["Mode"].ToString() == "2") pnlUserRegister.Enabled = true;
                            if ((Request.QueryString["Mode"].ToString() == "4") || (Request.QueryString["Mode"].ToString() == "5"))
                            {
                                txtRemarks.Enabled = true;
                                ddlReason.Enabled = true;
                                pnlUserRegister.Enabled = true;
                                ddlProfile.Enabled = false;
                            }
                        }
                        else if (dr2.Length > 0)
                        {
                            ddlProfile.SelectedValue = dt.Rows[0][2].ToString();
                            txtMailId.Text = dt.Rows[0][1].ToString();
                            txtUserDescription.Text = dt.Rows[0][0].ToString();
                            ddlsecqus.SelectedValue = endn.DecryptText(dt.Rows[0][3].ToString());
                            txtsecans.Text = endn.DecryptText(dt.Rows[0][4].ToString());
                            ddlOption.Visible = true;
                            ddlOptions.ClearSelection();
                            ddlOptions.Items.FindByText(dt.Rows[0][7].ToString()).Selected = true;
                            ObjUser.GetBranchInfo(ddlOption);
                            ddlOption.ClearSelection();
                            ddlOption.Items.FindByValue(dt.Rows[0][6].ToString()).Selected = true;
                        }
                        else if (dr3.Length > 0)
                        {
                            ddlProfile.SelectedValue = dt.Rows[0][2].ToString();
                            txtMailId.Text = dt.Rows[0][1].ToString();
                            txtUserDescription.Text = dt.Rows[0][0].ToString();
                            ddlsecqus.SelectedValue = endn.DecryptText(dt.Rows[0][3].ToString());
                            txtsecans.Text = endn.DecryptText(dt.Rows[0][4].ToString());
                            ddlOption.Visible = true;
                            ddlOptions.ClearSelection();
                            ddlOptions.Items.FindByText(dt.Rows[0][8].ToString()).Selected = true;
                            ObjUser.GetMerchantInfo(ddlOption);
                            ddlOption.ClearSelection();
                            ddlOption.Items.FindByValue(dt.Rows[0][5].ToString()).Selected = true;
                        }
                    }
                }
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }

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
                btnCancel.Attributes.Add("onclick", "return confirm('Do you want to Cancel this User Details');");
                if (rbluserauthendication.SelectedValue == "L")
                {
                    LDAPFLAG = "Y";
                }
                else
                {
                    LDAPFLAG = "N";
                }
                ObjUser.Write("add user screen appear", Session["LogFileName"].ToString());
                if (!IsPostBack)
                {
                    txtRecon.Visible = false;
                    rbluserauthendication.Enabled = true;
                    ddlFinancialId.Enabled = true;
                    ddlFinancialId.SelectedIndex = 0;
                    ddlProfile.Enabled = false;
                    ddlOptions.Enabled = false;
                    ddlUserName.Enabled = false;
                    txtUserName.Enabled = false;
                    txtUserName.Text = string.Empty;
                    tvMainMenu.Enabled = false;
                    tvSubMenu.Enabled = false;
                    tvDirectMenu.Enabled = false;
                    txtFirstName.Enabled = false;
                    txtLastName.Enabled = false;
                    UsrChar.Value = Session["Usr_Char"].ToString();
                    UsrNumber.Value = Session["Usr_Num"].ToString();
                    UsrSpl.Value = Session["Usr_Spl"].ToString();
                    PwdChar.Value = Session["Pwd_Char"].ToString();
                    PwdNumber.Value = Session["Pwd_Num"].ToString();
                    PwdSpl.Value = Session["Pwd_Spl"].ToString();
                    PwdMaxLen.Value = Session["Pwd_Max_Len"].ToString();
                    PwdMinLen.Value = Session["Pwd_Min_Len"].ToString();
                    UsrMinLen.Value = Session["Usr_Min_Len"].ToString();
                    UsrMaxLen.Value = Session["Usr_Max_Len"].ToString();
                    ObjUser.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Create User", "AU:-Add User Screen");
                    ValidateUserPwd();
                    Panel1.Enabled = false;
                    pnlTreeview.Enabled = false;
                    Panel2.Enabled = false;
                    tvMainMenu.ExpandAll();
                    tvSubMenu.ExpandAll();
                    ObjUser.BinddllFinID(ddlFinancialId, ScreenName, "");
                    ObjUser.BindUser(ddlFinancialId.SelectedValue, ScreenName);

                    ddlUserName.Items.Clear();
                    ObjUser.BindUserLoadPage(ddlUserName, ScreenName, ddlProfile.SelectedValue);
                    if (txtUserName.Text.ToString().Trim().ToUpper() == "HMAUSER")
                    {
                        ObjUser.BindProfileall(ddlProfile, ScreenName);
                    }
                    tvMainMenu.CollapseAll();
                    tvSubMenu.CollapseAll();
                    ObjUser.BindFinancial(ScreenName);
                    ddlProfile.Items.Clear();
                    ddlProfile.Items.Insert(0, new ListItem("--Select--", "--Select--"));
                    ddlUserName.Items.Clear();
                    ddlUserName.Items.Insert(0, new ListItem("--Select--", "--Select--"));
                    ObjUser.BindUserQn(ddlsecqus, ScreenName, Session["LogFileName"].ToString());
                    txtUserName.Focus();
                    pnlUserRegister.Enabled = false;
                    btnApprove.Visible = false;
                    btnReject.Visible = false;
                    Reasonvisiblefalse();
                    chkAvailability.Visible = false;
                    ddlFinancialId.SelectedIndex = 0;

                    //Add
                    if (Request.QueryString["Mode"].ToString() == "1")
                    {
                        txtUserName.Text = string.Empty;
                        Clear();
                        trNewUser.Visible = true;
                        trEditUser.Visible = false;
                        if (Session["MODE"].ToString() == "C")
                        {
                            trNewUser.Visible = false;
                            trEditUser.Visible = true;
                        }

                        txtUserName.Enabled = true;
                        txtUserName.ReadOnly = false;
                        //txtFirstName.Enabled = false;
                        //txtLastName.Enabled = false;
                        chkAvailability.Enabled = true;
                        UsrMode1EnabledTrue();
                        //Page.Title = "Add User";
                        Page.Title = "StarRECON";
                        DivSubtitle.InnerText = "Check UserName Availability";
                        btnAdd.Visible = true;
                        btnCancel.Visible = true;
                        BtnDelete.Visible = false;
                        btnUpdate.Visible = false;
                        pnlUserRegister.Enabled = true;
                        chkAvailability.Visible = true;
                        lblMaker.Visible = false;
                        txtMaker.Visible = false;
                        lblMakerDt.Visible = false;
                        txtMakerDt.Visible = false;
                        lblChecker.Visible = false;
                        txtChecker.Visible = false;
                        lblCheckerDt.Visible = false;
                        txtCheckerDt.Visible = false;
                        lblAuthStatus.Visible = false;
                        txtlblAuthStatus.Visible = false;
                    }
                    //Edit
                    else if (Request.QueryString["Mode"].ToString() == "2")
                    {
                        //Page.Title = "Edit User";
                        Page.Title = "StarRECON";
                        DivSubtitle.InnerText = "Choose UserName to Edit";
                        trNewUser.Visible = false;
                        trEditUser.Visible = true;
                        txtFirstName.Enabled = true;
                        txtLastName.Enabled = true;
                        btnAdd.Visible = false;
                        btnUpdate.Visible = true;
                        btnCancel.Visible = true;
                        btnAdd.Visible = false;
                        BtnDelete.Visible = false;
                        trPassword.Visible = false;
                        trConfirmPassword.Visible = false;
                        ConPass.Visible = false;
                        UsePass.Visible = false;
                        lblMaker.Visible = true;
                        txtMaker.Visible = true;
                        lblMakerDt.Visible = true;
                        txtMakerDt.Visible = true;
                        lblChecker.Visible = true;
                        txtChecker.Visible = true;
                        lblCheckerDt.Visible = true;
                        txtCheckerDt.Visible = true;
                        lblAuthStatus.Visible = true;
                        txtlblAuthStatus.Visible = true;
                    }
                    //Delete
                    else if (Request.QueryString["Mode"].ToString() == "3")
                    {
                        //Page.Title = "Delete User";
                        Page.Title = "StarRECON";
                        DivSubtitle.InnerText = "Choose UserName to Delete";
                        trNewUser.Visible = false;
                        trEditUser.Visible = true;
                        btnAdd.Visible = false;
                        btnUpdate.Visible = false;
                        BtnDelete.Visible = true;
                        btnCancel.Visible = true;
                        trPassword.Visible = false;
                        trConfirmPassword.Visible = false;
                        trPassword.Visible = false;
                        trConfirmPassword.Visible = false;
                        ConPass.Visible = false;
                        UsePass.Visible = false;
                        lblMaker.Visible = true;
                        txtMaker.Visible = true;
                        lblMakerDt.Visible = true;
                        txtMakerDt.Visible = true;
                        lblChecker.Visible = true;
                        txtChecker.Visible = true;
                        lblCheckerDt.Visible = true;
                        txtCheckerDt.Visible = true;
                        lblAuthStatus.Visible = true;
                        txtlblAuthStatus.Visible = true;
                    }
                    //Authorize
                    else if (Request.QueryString["Mode"].ToString() == "4")
                    {
                        UsrMode1EnabledTrue();
                        Reasonvisibletrue();
                        //Page.Title = "Authorize / De-Authorize User";
                        Page.Title = "StarRECON";
                        DivSubtitle.InnerText = "Choose UserName to Delete Authorize/De-Authorize";
                        btnAdd.Visible = false;
                        BtnDelete.Visible = false;
                        btnApprove.Visible = true;
                        btnReject.Visible = true;
                        AproveRejStatus = "A";
                        trPassword.Visible = false;
                        trConfirmPassword.Visible = false;
                        ConPass.Visible = false;
                        UsePass.Visible = false;
                        Reasonvisibletrue();
                        trNewUser.Visible = false;
                        trEditUser.Visible = true;
                        pnlUserRegister.Enabled = false;
                        ddlFinancialId.Enabled = true;
                        Reasonvisibletrue();
                        ddlReason.Enabled = true;
                        txtRemarks.Enabled = true;
                        lblMaker.Visible = true;
                        txtMaker.Visible = true;
                        lblMakerDt.Visible = true;
                        txtMakerDt.Visible = true;
                        lblChecker.Visible = true;
                        txtChecker.Visible = true;
                        lblCheckerDt.Visible = true;
                        txtCheckerDt.Visible = true;
                        lblAuthStatus.Visible = true;
                        txtlblAuthStatus.Visible = true;
                    }
                    //Delete Authorize
                    else if (Request.QueryString["Mode"].ToString() == "5")
                    {
                        UsrMode1EnabledTrue();
                        Reasonvisibletrue();
                        //Page.Title = "Authorize / De-Authorize User";
                        Page.Title = "StarRECON";
                        DivSubtitle.InnerText = "Choose UserName to Authorize/De-Authorize";
                        btnAdd.Visible = false;
                        BtnDelete.Visible = false;
                        btnApprove.Visible = true;
                        btnReject.Visible = true;
                        AproveRejStatus = "A";
                        trPassword.Visible = false;
                        trConfirmPassword.Visible = false;
                        ConPass.Visible = false;
                        UsePass.Visible = false;
                        Reasonvisibletrue();
                        trNewUser.Visible = false;
                        trEditUser.Visible = true;
                        pnlUserRegister.Enabled = false;
                        ddlFinancialId.Enabled = true;
                        Reasonvisibletrue();
                        ddlReason.Enabled = true;
                        txtRemarks.Enabled = true;
                        lblMaker.Visible = true;
                        txtMaker.Visible = true;
                        lblMakerDt.Visible = true;
                        txtMakerDt.Visible = true;
                        lblChecker.Visible = true;
                        txtChecker.Visible = true;
                        lblCheckerDt.Visible = true;
                        txtCheckerDt.Visible = true;
                        lblAuthStatus.Visible = true;
                        txtlblAuthStatus.Visible = true;
                    }
                    //View
                    else if (Request.QueryString["Mode"].ToString() == "6")
                    {
                        //Page.Title = "View User";
                        Page.Title = "StarRECON";
                        DivSubtitle.InnerText = "Choose UserName to View";
                        trNewUser.Visible = false;
                        trEditUser.Visible = true;
                        txtUser.Visible = true;
                        LinkButton1.Visible = true;
                        btnAdd.Visible = false;
                        btnUpdate.Visible = false;
                        btnCancel.Visible = true;
                        btnAdd.Visible = false;
                        BtnDelete.Visible = false;
                        trPassword.Visible = false;
                        trConfirmPassword.Visible = false;
                        ConPass.Visible = false;
                        UsePass.Visible = false;
                        ddlUserName.Visible = true;
                        lblUserName.Visible = true;
                        lblMakerDt.Visible = true;
                        txtMakerDt.Visible = true;
                        lblChecker.Visible = true;
                        txtChecker.Visible = true;
                        lblCheckerDt.Visible = true;
                        txtCheckerDt.Visible = true;
                        lblAuthStatus.Visible = true;
                        txtlblAuthStatus.Visible = true;

                    }
                    else
                    {
                        if (Session["MODE"].ToString() == "M")
                        {
                            AproveRejStatus = "P";
                            Reasonvisiblefalse();
                            lblMaker.Visible = true;
                            txtMaker.Visible = true;
                            lblMakerDt.Visible = true;
                            txtMakerDt.Visible = true;
                            lblChecker.Visible = true;
                            txtChecker.Visible = true;
                            lblCheckerDt.Visible = true;
                            txtCheckerDt.Visible = true;
                            lblAuthStatus.Visible = true;
                            txtlblAuthStatus.Visible = true;
                        }
                        else if (Session["MODE"].ToString() == "C")
                        {
                            btnAdd.Visible = false;
                            BtnDelete.Visible = false;
                            btnApprove.Visible = true;
                            btnReject.Visible = true;
                            AproveRejStatus = "A";
                            trPassword.Visible = false;
                            trConfirmPassword.Visible = false;
                            ConPass.Visible = false;
                            UsePass.Visible = false;
                            Reasonvisibletrue();
                            ObjUser.BindUser(ddlUserName.SelectedValue, ScreenName);
                            lblMaker.Visible = true;
                            txtMaker.Visible = true;
                            lblMakerDt.Visible = true;
                            txtMakerDt.Visible = true;
                            lblChecker.Visible = true;
                            txtChecker.Visible = true;
                            lblCheckerDt.Visible = true;
                            txtCheckerDt.Visible = true;
                            lblAuthStatus.Visible = true;
                            txtlblAuthStatus.Visible = true;
                        }
                        else
                        {
                            AproveRejStatus = "D";
                            Reasonvisiblefalse();

                            lblMaker.Visible = true;
                            txtMaker.Visible = true;
                            lblMakerDt.Visible = true;
                            txtMakerDt.Visible = true;
                            lblChecker.Visible = true;
                            txtChecker.Visible = true;
                            lblCheckerDt.Visible = true;
                            txtCheckerDt.Visible = true;
                            lblAuthStatus.Visible = true;
                            txtlblAuthStatus.Visible = true;
                        }

                    }
                    objAct.BindReasonCode(ddlReason, Session["FinId"].ToString(), ScreenName);
                    // BindProfileDet(ddlProfile);
                    ObjUser.BindZone(chkZone, Session["FinId"].ToString(), ScreenName);

                    if (Request.QueryString["Mode"].ToString() != "1")
                    {
                        ObjUser.BindZone(chkZone, Session["FinId"].ToString(), ScreenName);
                        ObjUser.BindDistricts(chkDistrict, string.Empty, Session["FinId"].ToString(), ScreenName);
                        ObjUser.BindBranches(ChkBranch, string.Empty, Session["FinId"].ToString(), ScreenName);
                    }

                    txtUserName.Enabled = false;
                    objAct.LabelMessage(lblMsg, "", "");
                }



            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
                EnabledFalse();
            }

        }
        protected void ddlFinancialId_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlProfile.Items.Clear();
            ObjUser.BindProfileUser(ddlProfile, ddlFinancialId.SelectedValue);
            if (ddlProfile.Items.Count > 0) ddlProfile.SelectedIndex = 0;
            tvDirectMenu.Nodes.Clear();
            tvMainMenu.Nodes.Clear();
            tvSubMenu.Nodes.Clear();
            txtUserName.Text = string.Empty;
            //txtUserName.ReadOnly = true;
            txtFirstName.Text = string.Empty;
            txtLastName.Text = string.Empty;
            txtMailId.Text = string.Empty;
            txtUserDescription.Text = string.Empty;
            ddlUserName.Items.Clear();
            ddlUserName.Enabled = true;
            lblMsg.Text = string.Empty;
            txtMaker.Text = string.Empty;
            txtChecker.Text = string.Empty;
            txtMakerDt.Text = string.Empty;
            txtCheckerDt.Text = string.Empty;
            txtlblAuthStatus.Text = string.Empty;
            if (Request.QueryString["Mode"].ToString() == "1")
            {
            }
            else if (Request.QueryString["Mode"].ToString() == "2")
            {

                WCndtQuery = " WHERE ((A.USER_DELETEFLAG ='1' AND STATUS IN ('A','R','P')) OR (A.USER_DELETEFLAG ='0' AND STATUS = 'R')) AND A.USER_ID IN (SELECT USER_ID FROM RECON_USER_FIN WHERE FIN_ID='" + ddlFinancialId.SelectedValue + "') AND A.LDAP_FLAG='" + LDAPFLAG + "'";
                ObjUser.BindUser(ddlUserName, ScreenName, "RECON_USER_INFORMATION_TEMP", WCndtQuery);
            }
            else if (Request.QueryString["Mode"].ToString() == "3")
            {
                WCndtQuery = " WHERE A.USER_DELETEFLAG=1 AND A.USER_ID IN (SELECT USER_ID FROM RECON_USER_FIN WHERE FIN_ID='" + ddlFinancialId.SelectedValue + "') AND A.LDAP_FLAG='" + LDAPFLAG + "'";
                ObjUser.BindUser(ddlUserName, ScreenName, "RECON_USER_INFORMATION_TEMP", WCndtQuery);
            }
            else if (Request.QueryString["Mode"].ToString() == "4")
            {
                WCndtQuery = " WHERE A.MAKER_ID <> '" + Session["UserName"].ToString() + "' AND ((A.USER_DELETEFLAG ='1' AND STATUS IN ('P')) OR (A.USER_DELETEFLAG ='0' AND STATUS = 'R')) AND A.USER_ID IN (SELECT USER_ID FROM RECON_USER_FIN WHERE FIN_ID='" + ddlFinancialId.SelectedValue + "') AND A.LDAP_FLAG='" + LDAPFLAG + "'";
                ObjUser.BindUser(ddlUserName, ScreenName, "RECON_USER_INFORMATION_TEMP", WCndtQuery);
            }
            else if (Request.QueryString["Mode"].ToString() == "5")
            {
                WCndtQuery = " WHERE A.USER_DELETEFLAG ='0' AND STATUS ='P' AND A.DELETE_MAKER_ID <> '" + Session["UserName"].ToString() + "' AND  A.USER_ID IN (SELECT USER_ID FROM RECON_USER_FIN WHERE FIN_ID='" + ddlFinancialId.SelectedValue + "') AND A.LDAP_FLAG='" + LDAPFLAG + "'";
                //WCndtQuery = " WHERE A.USER_DELETEFLAG ='0' AND A.DELETE_MAKER_ID <> '" + Session["UserName"].ToString() + "' AND  A.USER_ID IN (SELECT USER_ID FROM RECON_USER_FIN WHERE FIN_ID='" + ddlFinancialId.SelectedValue + "')";
                ObjUser.BindUser(ddlUserName, ScreenName, "RECON_USER_INFORMATION_TEMP", WCndtQuery);
            }
            else if (Request.QueryString["Mode"].ToString() == "6")
            {
                WCndtQuery = " WHERE ((A.USER_DELETEFLAG ='1' AND STATUS IN ('A','R')) OR (A.USER_DELETEFLAG ='0' AND STATUS IN ('P','R')) OR (STATUS = 'P')) AND A.USER_ID IN (SELECT USER_ID FROM RECON_USER_FIN WHERE FIN_ID='" + ddlFinancialId.SelectedValue + "') AND A.LDAP_FLAG='" + LDAPFLAG + "'";
                ObjUser.BindUser(ddlUserName, ScreenName, "RECON_USER_INFORMATION_TEMP", WCndtQuery);
            }



            txtUserName.Enabled = true;

        }
        public void CreateNode(TreeNode node, DataTable Dt)
        {
            DataRow[] Rows = Dt.Select("MENU_PID =" + node.Value);
            if (Rows.Length == 0) { return; }
            for (int i = 0; i < Rows.Length; i++)
            {
                TreeNode Childnode = new TreeNode(Rows[i]["MENU_NAME"].ToString(), Rows[i]["MENU_ID"].ToString());
                Childnode.SelectAction = TreeNodeSelectAction.Expand;
                node.ChildNodes.Add(Childnode);
                CreateNode(Childnode, Dt);
            }
        }
        public void CreateUnNode(TreeNode node, DataTable Dt1)
        {
            if (Session["MENU_PID_UNBIND_CASE"].ToString() != "" || Session["MENU_PID_UNBIND_CASE"].ToString() != null)
            {
                Session["NODE_VALUE"] = node.Value;
                if (Session["MENU_PID_UNBIND_CASE"].ToString() != node.Value)
                {
                    DataRow[] Rows = Dt1.Select("MENU_PID =" + node.Value);
                    if (Rows.Length == 0) { return; }
                    for (int i = 0; i < Rows.Length; i++)
                    {
                        TreeNode Childnode = new TreeNode(Rows[i]["MENU_NAME"].ToString(), Rows[i]["MENU_ID"].ToString());
                        Childnode.SelectAction = TreeNodeSelectAction.Expand;
                        node.ChildNodes.Add(Childnode);
                        CreateUnNode(Childnode, Dt1);

                    }
                }

            }
            else
            {
                DataRow[] Rows = Dt1.Select("MENU_PID =" + node.Value);
                if (Rows.Length == 0) { return; }
                for (int i = 0; i < Rows.Length; i++)
                {
                    TreeNode Childnode = new TreeNode(Rows[i]["MENU_NAME"].ToString(), Rows[i]["MENU_ID"].ToString());
                    Childnode.SelectAction = TreeNodeSelectAction.Expand;
                    node.ChildNodes.Add(Childnode);
                    CreateUnNode(Childnode, Dt1);

                }
                tvSubMenu.Nodes.Add(node);
            }
        }
        void BindTreeView(DataTable dt, TreeView tvMainMenu)
        {
            try
            {
                DataRow[] Rows = dt.Select("MENU_PID IS NULL");
                for (int i = 0; i < Rows.Length; i++)
                {
                    TreeNode root = new TreeNode(Rows[i]["MENU_NAME"].ToString(), Rows[i]["MENU_ID"].ToString());
                    root.SelectAction = TreeNodeSelectAction.Expand;
                    CreateNode(root, dt);
                    tvMainMenu.Nodes.Add(root);
                    Session["BIND_MENU_DATATABLE"] = dt;
                    //tvSubMenu.Nodes.Add(root);
                }
            }
            catch (Exception Ex) { throw Ex; }
        }
        void BindTreeViewChecker(DataTable dt)
        {
            try
            {
                DataRow[] Rows = dt.Select("MENU_PID IS NULL");
                for (int i = 0; i < Rows.Length; i++)
                {
                    TreeNode root = new TreeNode(Rows[i]["MENU_NAME"].ToString(), Rows[i]["MENU_ID"].ToString());
                    root.SelectAction = TreeNodeSelectAction.Expand;
                    CreateNode(root, dt);
                    tvSubMenu.Nodes.Add(root);
                    Session["BIND_MENU_DATATABLE"] = dt;
                    //tvSubMenu.Nodes.Add(root);
                }
            }
            catch (Exception Ex) { throw Ex; }
        }
        void BindView(DataTable dt1)
        {
            try
            {
                DataTable dtt = new DataTable();
                dtt = (DataTable)Session["BIND_MENU_DATATABLE"];
                DataRow[] Rows = dt1.Select("MENU_PID IS NULL");
                for (int i = 0; i < Rows.Length; i++)
                {
                    TreeNode root = new TreeNode(Rows[i]["MENU_NAME"].ToString(), Rows[i]["MENU_ID"].ToString());
                    Session["MENU_PID_UNBIND_CASE"] = "";
                    root.SelectAction = TreeNodeSelectAction.Expand;
                    CreateUnNode(root, dt1);
                    tvSubMenu.Nodes.Add(root);
                }

                foreach (DataRow drow in dtt.Rows)
                {
                    if (drow["MENU_PID"].ToString() == null || drow["MENU_PID"].ToString() == string.Empty)
                    {
                        foreach (DataRow dr in dt1.Rows)
                        {
                            if (drow["MENU_ID"].ToString() == (dr["MENU_PID"].ToString()))
                            {
                                TreeNode root = new TreeNode(drow["MENU_NAME"].ToString(), drow["MENU_ID"].ToString());
                                root.SelectAction = TreeNodeSelectAction.Expand;
                                CreateUnNode(root, dt1);
                                if (Session["NODE_VALUE"].ToString() != drow["MENU_ID"].ToString())
                                {
                                    tvSubMenu.Nodes.Add(root);
                                }
                                Session["MENU_PID_UNBIND_CASE"] = drow["MENU_ID"].ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception Ex) { throw Ex; }
        }
        protected void chkAvailability_Click(object sender, EventArgs e)
        {
            string message = "";
            string text = HiddenFieldGetValue.Value;

            //foreach (ListItem item in ddlRecon.Items)
            //{
            //    if (item.Selected)
            //    {
            //        message += item.Value + ",";
            //    }
            //}
            ;
            string Alert = string.Empty;
            lblMsg.Text = string.Empty;
            if (ddlFinancialId.SelectedIndex == 0)
            {
                objAct.LabelMessage(lblMsg, "Please Select Financial Name...!", "");
                txtUserName.Text = "";
                return;
            }

            else if (txtUserName.Text.Trim() == "")
            {
                objAct.LabelMessage(lblMsg, "Please Enter User Name...!", "");
                return;
            }
            try
            {
                if (rbluserauthendication.SelectedValue == "L")
                {
                    String adPath = String.Empty;
                    String username = String.Empty;
                    String password = String.Empty;
                    string DomainName = string.Empty;
                    string DomainUsernameName = string.Empty;
                    DataTable DT = new DataTable();
                    DataTable dt = ObjLDAPUSER.BindADPath(Session["FinID"].ToString());
                    ObjUser.Write("DT" + dt.Rows.Count);
                    if (dt.Rows.Count > 0)
                    {
                        adPath = dt.Rows[0]["AD_PATH"].ToString();
                        DomainName = dt.Rows[0]["DOMAIN_NAME"].ToString();
                    }
                    ObjUser.Write("adPath " + adPath);
                    ObjUser.Write("DomainName " + DomainName);
                    DomainUsernameName = DomainName + @"\" + Session["Username"].ToString();
                    LDAPCheckUSER ObjLDAPCheckUSER = new LDAPCheckUSER(adPath);
                    ObjUser.Write("Authentication sucess");
                    //if (ObjLDAPCheckUSER.CheckUserTEST(txtUserName.Text, ddlFinancialId.SelectedValue, ScreenName))
                    if (ObjLDAPCheckUSER.CheckUser(txtUserName.Text, adPath, DomainUsernameName, Session["Password"].ToString(), ddlFinancialId.SelectedValue, ScreenName))
                    {
                        ObjUser.Write("LDAP USER SUCESS");
                        if (ObjUser.CheckUser(txtUserName.Text, ddlFinancialId.SelectedValue, ScreenName))
                        {
                            ObjUser.Write("TBLE USER SUCESS");
                            ObjUser.Write("DomainName " + DomainName);
                            ObjUser.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Create Profile", "Available Profile Name");
                            pnlUserRegister.Enabled = true;
                            ObjUser.BindProfileUser(ddlProfile, ddlFinancialId.SelectedValue);
                            EnabledTrue();
                            txtUserName.ReadOnly = true;
                            ddlFinancialId.Enabled = false;
                            chkAvailability.Enabled = false;
                            btnAdd.Enabled = true;

                            ddlRecon.Items.Clear();
                            ObjUser.BindDevicetype(ddlRecon, Session["FinId"].ToString(), ScreenName);
                            if (rbluserauthendication.SelectedValue == "L")
                            {
                                txtPassword.Enabled = false;
                                txtConfirmPassword.Enabled = false;
                            }
                        }
                        else
                        {
                            objAct.LabelMessage(lblMsg, "User Already Exist..Please Try again with another username", "");
                            txtUserName.Text = string.Empty;
                            txtUserName.Enabled = true;
                        }

                    }
                    else
                    {
                        //objAct.LabelMessage(lblMsg, "No user details in LDAP Authendication", "");
                        objAct.LabelMessage(lblMsg, "User not found in Active Directory", "");

                        txtUserName.Text = string.Empty;
                        txtUserName.Enabled = true;
                    }
                }
                else if (rbluserauthendication.SelectedValue == "A")
                {
                    if (txtUserName.Text.ToString().Trim().ToUpper() == "HMAUSER")
                    {
                        objAct.LabelMessage(lblMsg, "You cannot create User Account by this UserName", "");
                        txtUserName.Text = "";
                        txtUserName.Focus();
                        return;
                    }
                    Alert = ObjUser.CheckLicenseMaxUser(ddlFinancialId.SelectedValue, ScreenName);
                    if (Alert != "")
                    {
                        objAct.LabelMessage(lblMsg, Alert, "");
                        txtUserName.Text = "";
                        txtUserName.Focus();
                        return;
                    }
                    if (ObjUser.IsUserNameExist(txtUserName.Text.Trim().ToUpper(), ddlFinancialId.SelectedValue))
                    {
                        //ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + "User Available!" + "');", true);
                        objAct.LabelMessage(lblMsg, "User Available...!", "S");
                        bool flag = UName_Pwd_Validation(txtUserName.Text, "N");
                        if (!flag)
                        {
                            txtUserName.Enabled = true;
                            txtUserName.Text = string.Empty;
                            txtUserName.Focus();
                            return;
                        }
                        if (ObjUser.CheckUser(txtUserName.Text.ToUpper(), ddlFinancialId.SelectedValue, ScreenName))
                        {
                            ObjUser.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Create Profile", "Available Profile Name");
                            pnlUserRegister.Enabled = true;
                            ObjUser.BindProfileUser(ddlProfile, ddlFinancialId.SelectedValue);
                            EnabledTrue();
                            txtUserName.ReadOnly = true;
                            ddlFinancialId.Enabled = false;
                            chkAvailability.Enabled = false;
                            btnAdd.Enabled = true;
                            Panel1.Enabled = true;
                            Panel2.Enabled = true;
                            pnlTreeview.Enabled = true;
                            ddlRecon.Items.Clear();
                            ObjUser.BindDevicetype(ddlRecon, Session["FinId"].ToString(), ScreenName);
                        }
                    }
                    else
                    {
                        objAct.LabelMessage(lblMsg, "User Already Exist..Please Try again with another username", "");
                        txtUserName.Text = string.Empty;
                        txtUserName.Enabled = true;
                    }
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    ObjUser.Write("AddUser:-Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }

        }
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                string Msg = string.Empty;
                AproveRejStatus = "P";

                //if (txtPassword.Text.Trim() == "")
                //{
                //    objAct.LabelMessage(lblMsg, "Password should not be null...!", "");
                //    return;
                //}

                //if (txtConfirmPassword.Text.Trim() == "")
                //{
                //    objAct.LabelMessage(lblMsg, "Confirm Password should not be null...!", "");
                //    return;
                //}

                if (ddlFinancialId.SelectedIndex == 0)
                {
                    objAct.LabelMessage(lblMsg, "Please Select Financial Name...!", "");
                    return;
                }
                else if (ddlUserName.SelectedIndex == 0)
                {
                    objAct.LabelMessage(lblMsg, "Please Select User Name...!", "");
                    return;
                }
                else if (txtFirstName.Text.Trim() == "")
                {
                    objAct.LabelMessage(lblMsg, "Please Enter First Name...!", "");
                    return;
                }

                else if (txtLastName.Text.Trim() == "")
                {
                    objAct.LabelMessage(lblMsg, "Please Enter Last Name...!", "");
                    return;
                }
                else if (txtUserDescription.Text.Trim() == "")
                {
                    objAct.LabelMessage(lblMsg, "Please enter User Description...!", "");
                    return;
                }
                else if ((txtMailId.Text.Trim().Contains("@.") == true) || (txtMailId.Text.Trim().Contains(".@") == true))
                {
                    objAct.LabelMessage(lblMsg, "Please Enter Valid MailID...!", "");
                    return;
                }
                else if ((txtMailId.Text.Trim().Contains("@") == false) || (txtMailId.Text.Trim().Contains(".") == false))
                {
                    objAct.LabelMessage(lblMsg, "Please Enter Valid MailID...!", "");
                    return;
                }
                else if (txtMailId.Text.Trim() == "")
                {
                    objAct.LabelMessage(lblMsg, "MailID should not be null...!", "");
                    return;
                }

                //else if ((tvMainMenu.CheckedNodes.Count <= 0) && (tvSubMenu.CheckedNodes.Count <= 0) && (tvDirectMenu.CheckedNodes.Count <= 0))
                //{
                //    objAct.LabelMessage(lblMsg, "Please Choose Profile...!", "");
                //    return;
                //}
                else
                {

                    if (Session["MODE"].ToString() == "D")
                    {
                        AproveRejStatus = "A";
                        Msg = ObjUser.ManipulateUserConfig(ScreenName, ddlProfile.SelectedValue, ddlUserName.SelectedValue, ddlUserName.SelectedItem.Text, string.Empty, txtMailId.Text, chkZone, chkDistrict, ChkBranch, txtFirstName.Text.ToUpper() + "^" + txtLastName.Text.ToUpper() + "^" + txtUserDescription.Text, ddlsecqus.SelectedValue, txtsecans.Text, Session["FinID"].ToString(), "Update", tvMainMenu, tvSubMenu, tvDirectMenu, ddlFinancialId, (ddlOptions.SelectedValue == "1" ? ddlOption.SelectedValue : ""), (ddlOptions.SelectedValue == "2" ? ddlOption.SelectedValue : ""), AproveRejStatus, Session["UserName"].ToString(), Session["UserName"].ToString(), string.Empty, string.Empty, Session["MODE"].ToString(), ddlReason.SelectedItem.Text, txtRemarks.Text, Request.QueryString["Mode"].ToString(), LDAPFLAG, RdpStatus.SelectedValue, HiddenFieldGetValue.Value);
                    }
                    else
                    {
                        AproveRejStatus = "P";
                        Msg = ObjUser.ManipulateUserConfig(ScreenName, ddlProfile.SelectedValue, ddlUserName.SelectedValue, ddlUserName.SelectedItem.Text, string.Empty, txtMailId.Text, chkZone, chkDistrict, ChkBranch, txtFirstName.Text.ToUpper() + "^" + txtLastName.Text.ToUpper() + "^" + txtUserDescription.Text, ddlsecqus.SelectedValue, txtsecans.Text, Session["FinID"].ToString(), "Update", tvMainMenu, tvSubMenu, tvDirectMenu, ddlFinancialId, (ddlOptions.SelectedValue == "1" ? ddlOption.SelectedValue : ""), (ddlOptions.SelectedValue == "2" ? ddlOption.SelectedValue : ""), AproveRejStatus, Session["UserName"].ToString(), Session["UserName"].ToString(), string.Empty, string.Empty, Session["MODE"].ToString(), ddlReason.SelectedItem.Text, txtRemarks.Text, Request.QueryString["Mode"].ToString(), LDAPFLAG, RdpStatus.SelectedValue, HiddenFieldGetValue.Value);
                    }

                }

                String UserEmail = txtMailId.Text;
                if (IsValidEmailId(UserEmail))
                {
                    //objAct.LabelMessage(lblMsg, "This email is correct format...!", "");
                    //return;

                }
                else
                {
                    objAct.LabelMessage(lblMsg, "This email isn't correct formate...!", "");
                    return;

                }

                ObjUser.Write("User Updated successfully", Session["LogFileName"].ToString());
                ddlOptions.ClearSelection();
                btnAdd.Enabled = false;
                objAct.LabelMessage(lblMsg, Msg, "S");
                Clear();
                ddlFinancialId.SelectedIndex = 0;
                ddlProfile.Enabled = false;
                ddlProfile.SelectedIndex = 0;
                ddlUserName.SelectedIndex = 0;
                ddlUserName.Enabled = false;
            }
            catch (Exception ex)
            {
                ObjUser.Write("AddUser:- Exception: " + ex.Message + "", Session["LogFileName"].ToString());
                objAct.LabelMessage(lblMsg, ex.Message.ToString(), "");
            }

        }
        private void ShowMsg(string Msg)
        {
            objAct.LabelMessage(lblMsg, Msg, "");
        }
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            string Msg = string.Empty;
            string UserId = string.Empty;
            try
            {
                bool drVal = ObjUser.CheckUser(txtUserName.Text, ddlFinancialId.SelectedValue, ScreenName);
                Boolean lstFinFlag = false;

                if (ddlFinancialId.SelectedIndex > 0)
                {
                    lstFinFlag = true;
                }
                if (txtFirstName.Text.Trim() == "")
                {
                    objAct.LabelMessage(lblMsg, "Please Enter First Name...!", "");
                    return;
                }

                if (txtLastName.Text.Trim() == "")
                {
                    objAct.LabelMessage(lblMsg, "Please Enter Last Name...!", "");
                    return;
                }
                if (ddlProfile.SelectedIndex == 0)
                {
                    objAct.LabelMessage(lblMsg, "Please Choose Profile Name...!", "");
                    return;
                }
                if (rbluserauthendication.SelectedValue == "A")
                {
                    if (txtPassword.Text.Trim() == "")
                    {
                        objAct.LabelMessage(lblMsg, "Please Enter Password...!", "");
                        return;
                    }
                    if (txtConfirmPassword.Text.Trim() == "")
                    {
                        objAct.LabelMessage(lblMsg, "Please Enter Confirm Password...!", "");
                        return;
                    }
                }
                if (txtMailId.Text.Trim() == "")
                {
                    objAct.LabelMessage(lblMsg, "Please Enter MailID...!", "");
                    return;
                }
                String UserEmail = txtMailId.Text;
                if (IsValidEmailId(UserEmail))
                {
                    //objAct.LabelMessage(lblMsg, "This email is correct format...!", "");
                    //return;

                }
                else
                {
                    objAct.LabelMessage(lblMsg, "This email isn't correct formate...!", "");
                    return;

                }

                //if ((txtMailId.Text.Trim().Contains("@") == false) || (txtMailId.Text.Trim().Contains(".") == false))
                //{
                //    objAct.LabelMessage(lblMsg, "Please Enter Valid MailID...!", "");
                //    return;
                //}

                //if ((txtMailId.Text.Trim().Contains("@.") == true) || (txtMailId.Text.Trim().Contains(".@") == true))
                //{
                //    objAct.LabelMessage(lblMsg, "Please Enter Valid MailID...!", "");
                //    return;
                //}

                if (txtUserDescription.Text.Trim() == "")
                {
                    objAct.LabelMessage(lblMsg, "Please Enter User Description...!", "");
                    return;
                }

                //if (ObjUser.CheckUser(txtUserName.Text, ddlFinancialId.SelectedValue, ScreenName) == "0")
                //{
                //    //ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + "user name already exist but currently not in use!" + "');", true);
                //    objAct.LabelMessage(lblMsg, "User Name already exist in InActive Mode...!", "");
                //    return;
                //}
                //if (ObjUser.CheckUser(txtUserName.Text, ddlFinancialId.SelectedValue, ScreenName) == "1")
                //{
                //    ObjUser.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Create Profile", "Unavailable Profile Name");
                //    objAct.LabelMessage(lblMsg, "User Name Already Exist...!", "");
                //    return;
                //}
                if ((tvMainMenu.CheckedNodes.Count <= 0) && (tvSubMenu.CheckedNodes.Count <= 0) && (tvDirectMenu.CheckedNodes.Count <= 0))
                {
                    objAct.LabelMessage(lblMsg, "Please Choose a Menu", "");
                    return;
                }
                if (lstFinFlag == false)
                {
                    objAct.LabelMessage(lblMsg, "Please Select Financial", "");
                    return;
                }

                else
                {
                    if (rbluserauthendication.SelectedValue == "A")
                    {
                        ObjUser.Write(ScreenName + ":- MaxOfUserId() Start...");
                        bool fla = UName_Pwd_Validation(txtPassword.Text, "P");

                        if (!fla)
                        {
                            txtPassword.Focus();
                            return;
                        }
                        ObjUser.Write(ScreenName + ":- MaxOfUserId() Start..." + "User ID " + UserId);
                        if (txtPassword.Text.Trim() != txtConfirmPassword.Text.Trim())
                        {
                            objAct.LabelMessage(lblMsg, "Password & Confirm Password should not different...!", "");
                            return;
                        }
                    }
                    UserId = ObjUser.MaxOfUserId(ScreenName);
                    if (Session["MODE"].ToString() == "M")
                    {
                        AproveRejStatus = "P";
                        Msg = ObjUser.ManipulateUserConfig(ScreenName, ddlProfile.SelectedValue, UserId, txtUserName.Text.ToUpper(), txtPassword.Text, txtMailId.Text, chkZone, chkDistrict, ChkBranch, txtFirstName.Text.ToUpper() + "^" + txtLastName.Text.ToUpper() + "^" + txtUserDescription.Text, ddlsecqus.SelectedValue, txtsecans.Text, Session["FinID"].ToString(), "Insert", tvMainMenu, tvSubMenu, tvDirectMenu, ddlFinancialId, (ddlOptions.SelectedValue == "1" ? ddlOption.SelectedValue : ""), (ddlOptions.SelectedValue == "2" ? ddlOption.SelectedValue : ""), AproveRejStatus, Session["UserName"].ToString(), Session["UserName"].ToString(), string.Empty, string.Empty, Session["MODE"].ToString(), ddlReason.SelectedItem.Text, txtRemarks.Text, Request.QueryString["Mode"].ToString(), LDAPFLAG, RdpStatus.SelectedValue, HiddenFieldGetValue.Value);
                    }
                    else if (Session["MODE"].ToString() == "D")
                    {
                        AproveRejStatus = "A";
                        Msg = ObjUser.ManipulateUserConfig(ScreenName, ddlProfile.SelectedValue, UserId, txtUserName.Text.ToUpper(), txtPassword.Text, txtMailId.Text, chkZone, chkDistrict, ChkBranch, txtFirstName.Text.ToUpper() + "^" + txtLastName.Text.ToUpper() + "^" + txtUserDescription.Text, ddlsecqus.SelectedValue, txtsecans.Text, Session["FinID"].ToString(), "Insert", tvMainMenu, tvSubMenu, tvDirectMenu, ddlFinancialId, (ddlOptions.SelectedValue == "1" ? ddlOption.SelectedValue : ""), (ddlOptions.SelectedValue == "2" ? ddlOption.SelectedValue : ""), AproveRejStatus, Session["UserName"].ToString(), Session["UserName"].ToString(), string.Empty, string.Empty, Session["MODE"].ToString(), ddlReason.SelectedItem.Text, txtRemarks.Text, Request.QueryString["Mode"].ToString(), LDAPFLAG, RdpStatus.SelectedValue, HiddenFieldGetValue.Value);
                    }
                    else if (ddlUserName.SelectedValue != "--Select--")
                    {
                        if (ObjUser.CheckedAuthrisedinfo(ddlUserName.SelectedValue) == false)
                            Msg = ObjUser.ManipulateUserConfig(ScreenName, ddlProfile.SelectedValue, UserId, txtUserName.Text.ToUpper(), txtPassword.Text, txtMailId.Text, chkZone, chkDistrict, ChkBranch, txtFirstName.Text.ToUpper() + "^" + txtLastName.Text.ToUpper() + "^" + txtUserDescription.Text, ddlsecqus.SelectedValue, txtsecans.Text, Session["FinID"].ToString(), "Insert", tvMainMenu, tvSubMenu, tvDirectMenu, ddlFinancialId, (ddlOptions.SelectedValue == "1" ? ddlOption.SelectedValue : ""), (ddlOptions.SelectedValue == "2" ? ddlOption.SelectedValue : ""), AproveRejStatus, Session["UserName"].ToString(), Session["UserName"].ToString(), string.Empty, string.Empty, Session["MODE"].ToString(), ddlReason.SelectedItem.Text, txtRemarks.Text, Request.QueryString["Mode"].ToString(), LDAPFLAG, RdpStatus.SelectedValue, HiddenFieldGetValue.Value);
                        else
                        {
                            objAct.LabelMessage(lblMsg, "User Has already Approved", "");
                            return;
                        }
                    }
                    ObjUser.Write("AP:- User Created successfully", Session["LogFileName"].ToString());
                    ObjUser.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Create Profile", "Profile Added Successfully");
                }
                ObjUser.Write("User Created successfully", Session["LogFileName"].ToString());
                btnAdd.Enabled = false;
                objAct.LabelMessage(lblMsg, Msg, "S");
                Clear();
                ddlFinancialId.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                ObjUser.Write("AddUser:- Exception: " + ex.Message + "", Session["LogFileName"].ToString());
                objAct.LabelMessage(lblMsg, ex.Message.ToString(), "");
            }

        }
        protected void BtnDelete_Click(object sender, EventArgs e)
        {
            if (ddlFinancialId.SelectedIndex == 0)
            {
                objAct.LabelMessage(lblMsg, "Please Select Financial Name...!", "");
                txtUserName.Text = "";
                return;
            }
            if (ddlUserName.SelectedIndex == 0)
            {
                objAct.LabelMessage(lblMsg, "Please Select User Name...!", "");
                txtUserName.Text = "";
                return;
            }
            string Msg = string.Empty;
            try
            {
                AproveRejStatus = "P";
                Msg = ObjUser.ManipulateUserConfig(ScreenName, ddlProfile.SelectedValue, ddlUserName.SelectedValue, txtUserName.Text, txtPassword.Text, txtMailId.Text, chkZone, chkDistrict, ChkBranch, txtFirstName.Text.ToUpper() + "^" + txtLastName.Text.ToUpper() + "^" + txtUserDescription.Text, ddlsecqus.SelectedValue, txtsecans.Text, Session["FinID"].ToString(), "Delete", tvMainMenu, tvSubMenu, tvDirectMenu, ddlFinancialId, (ddlOptions.SelectedValue == "1" ? ddlOption.SelectedValue : ""), (ddlOptions.SelectedValue == "2" ? ddlOption.SelectedValue : ""), AproveRejStatus, Session["UserName"].ToString(), Session["UserName"].ToString(), string.Empty, string.Empty, Session["MODE"].ToString(), ddlReason.SelectedItem.Text, txtRemarks.Text, Request.QueryString["Mode"].ToString(), LDAPFLAG, RdpStatus.SelectedValue, HiddenFieldGetValue.Value);
                WCndtQuery = "WHERE A.USER_DELETEFLAG=1 AND  A.STATUS='A' AND A.USER_GROUP IN(SELECT GROUP_ID FROM RECON_GROUP_INFORMATION WHERE  FIN_ID IN(SELECT DISTINCT FIN_ID FROM RECON_USER_FIN))";
                ObjUser.BindUser(ddlUserName, ScreenName, "RECON_USER_INFORMATION", WCndtQuery);
                ObjUser.Write("AP:- User Deleted successfully", Session["LogFileName"].ToString());
                ObjUser.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Create Profile", "Profile Added Successfully");
                btnAdd.Enabled = false;
                objAct.LabelMessage(lblMsg, Msg, "S");
                Clear();
                ddlFinancialId.SelectedIndex = 0;
                ddlUserName.Enabled = false;
            }
            catch (Exception ex)
            {
                ObjUser.Write("DeleteUser:- Exception: " + ex.Message + "", Session["LogFileName"].ToString());
                objAct.LabelMessage(lblMsg, ex.Message.ToString(), "");
            }

        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                Clear();
                btnAdd.Enabled = false;
                ddlFinancialId.SelectedIndex = 0;
                ddlFinancialId.Enabled = false;
                ddlProfile.Enabled = false;
                Response.Redirect("Recon.aspx", false);
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    ObjUser.Write("AddUser:-Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }
        protected void btnApprove_Click(object sender, EventArgs e)
        {
            string Msg = string.Empty;
            try
            {
                if (Request.QueryString["Mode"].ToString() == "1")
                {

                    //if (ddlFinancialId.SelectedIndex == 0)
                    //{
                    //    lblProfileVal.Text = "Please Choose Financial Name.....";
                    //    lblProfileVal.ForeColor = System.Drawing.Color.Red;
                    //    return;
                    //}

                    //if (ddlProfileName.SelectedIndex == 0)
                    //{
                    //    lblProfileVal.Text = "Please Choose Profile Name.....";
                    //    lblProfileVal.ForeColor = System.Drawing.Color.Red;
                    //    return;
                    //}


                    if (ddlUserName.SelectedValue != "--Select--")
                    {
                        if (ObjUser.CheckedAuthrisedinfo(ddlUserName.SelectedValue) == false)
                        {
                            AproveRejStatus = "A";
                            Msg = ObjUser.ManipulateUserConfig(ScreenName, ddlProfile.SelectedValue, ddlUserName.SelectedValue, ddlUserName.SelectedItem.Text, txtPassword.Text, txtMailId.Text, chkZone, chkDistrict, ChkBranch, txtFirstName.Text.ToUpper() + "^" + txtLastName.Text.ToUpper() + "^" + txtUserDescription.Text, ddlsecqus.SelectedValue, txtsecans.Text, Session["FinID"].ToString(), "Insert", tvMainMenu, tvSubMenu, tvDirectMenu, ddlFinancialId, (ddlOptions.SelectedValue == "1" ? ddlOption.SelectedValue : ""), (ddlOptions.SelectedValue == "2" ? ddlOption.SelectedValue : ""), AproveRejStatus, Session["UserName"].ToString(), Session["UserName"].ToString(), string.Empty, string.Empty, Session["MODE"].ToString(), ddlReason.SelectedItem.Text, txtRemarks.Text, Request.QueryString["Mode"].ToString(), LDAPFLAG, RdpStatus.SelectedValue, HiddenFieldGetValue.Value);
                        }
                        else
                        {
                            objAct.LabelMessage(lblMsg, "User Has already Approved", "");
                            return;
                        }
                    }

                }
                else if (Request.QueryString["Mode"].ToString() == "3")
                {
                    if (ddlUserName.SelectedValue != "--Select--")
                    {
                        if (ObjUser.CheckedAuthrisedinfo(ddlUserName.SelectedValue) == false)
                            Msg = ObjUser.ManipulateUserConfig(ScreenName, ddlProfile.SelectedValue, ddlUserName.SelectedValue, ddlUserName.SelectedItem.Text, txtPassword.Text, txtMailId.Text, chkZone, chkDistrict, ChkBranch, txtFirstName.Text.ToUpper() + "^" + txtLastName.Text.ToUpper() + "^" + txtUserDescription.Text, ddlsecqus.SelectedValue, txtsecans.Text, Session["FinID"].ToString(), "Delete", tvMainMenu, tvSubMenu, tvDirectMenu, ddlFinancialId, (ddlOptions.SelectedValue == "1" ? ddlOption.SelectedValue : ""), (ddlOptions.SelectedValue == "2" ? ddlOption.SelectedValue : ""), AproveRejStatus, Session["UserName"].ToString(), Session["UserName"].ToString(), string.Empty, string.Empty, Session["MODE"].ToString(), ddlReason.SelectedItem.Text, txtRemarks.Text, Request.QueryString["Mode"].ToString(), LDAPFLAG, RdpStatus.SelectedValue, HiddenFieldGetValue.Value);
                        else
                        {
                            objAct.LabelMessage(lblMsg, "User Has already Approved", "");
                            return;
                        }
                    }

                }

                else if (Request.QueryString["Mode"].ToString() == "4")
                {
                    if (ddlFinancialId.SelectedIndex == 0)
                    {
                        objAct.LabelMessage(lblMsg, "Please Select Financial Name...!", "");
                        txtUserName.Text = "";
                        return;
                    }
                    if (ddlUserName.SelectedIndex == 0)
                    {
                        objAct.LabelMessage(lblMsg, "Please Select User Name...!", "");
                        txtUserName.Text = "";
                        return;
                    }
                    if (ddlUserName.SelectedValue != "--Select--")
                    {
                        AproveRejStatus = "A";
                        if (ObjUser.CheckedAuthrisedinfo(ddlUserName.SelectedValue) == false)

                            Msg = ObjUser.ManipulateUserConfig(ScreenName, ddlProfile.SelectedValue, ddlUserName.SelectedValue, ddlUserName.SelectedItem.Text, txtPassword.Text, txtMailId.Text, chkZone, chkDistrict, ChkBranch, txtFirstName.Text.ToUpper() + "^" + txtLastName.Text.ToUpper() + "^" + txtUserDescription.Text, ddlsecqus.SelectedValue, txtsecans.Text, Session["FinID"].ToString(), "Insert", tvMainMenu, tvSubMenu, tvDirectMenu, ddlFinancialId, (ddlOptions.SelectedValue == "1" ? ddlOption.SelectedValue : ""), (ddlOptions.SelectedValue == "2" ? ddlOption.SelectedValue : ""), AproveRejStatus, Session["UserName"].ToString(), Session["UserName"].ToString(), string.Empty, string.Empty, "C", ddlReason.SelectedItem.Text, txtRemarks.Text, Request.QueryString["Mode"].ToString(), LDAPFLAG, RdpStatus.SelectedValue, HiddenFieldGetValue.Value);
                        else
                        {
                            objAct.LabelMessage(lblMsg, "User Has already Approved", "");
                            return;
                        }
                    }

                }

                else if (Request.QueryString["Mode"].ToString() == "5")
                {
                    if (ddlUserName.SelectedValue != "--Select--")
                    {
                        AproveRejStatus = "G";
                        if (ObjUser.CheckedAuthrisedinfo(ddlUserName.SelectedValue) == false)

                            Msg = ObjUser.ManipulateUserConfig(ScreenName, ddlProfile.SelectedValue, ddlUserName.SelectedValue, ddlUserName.SelectedItem.Text, txtPassword.Text, txtMailId.Text, chkZone, chkDistrict, ChkBranch, txtFirstName.Text.ToUpper() + "^" + txtLastName.Text.ToUpper() + "^" + txtUserDescription.Text, ddlsecqus.SelectedValue, txtsecans.Text, Session["FinID"].ToString(), "Insert", tvMainMenu, tvSubMenu, tvDirectMenu, ddlFinancialId, (ddlOptions.SelectedValue == "1" ? ddlOption.SelectedValue : ""), (ddlOptions.SelectedValue == "2" ? ddlOption.SelectedValue : ""), AproveRejStatus, Session["UserName"].ToString(), Session["UserName"].ToString(), string.Empty, string.Empty, "C", ddlReason.SelectedItem.Text, txtRemarks.Text, Request.QueryString["Mode"].ToString(), LDAPFLAG, RdpStatus.SelectedValue, HiddenFieldGetValue.Value);
                        else
                        {
                            objAct.LabelMessage(lblMsg, "User Has already Approved", "");
                            return;
                        }
                    }

                }
                else
                {
                    if (ddlUserName.SelectedValue != "--Select--")
                    {
                        if (ObjUser.CheckedAuthrisedinfo(ddlUserName.SelectedValue) == false)
                            Msg = ObjUser.ManipulateUserConfig(ScreenName, ddlProfile.SelectedValue, ddlUserName.SelectedValue, ddlUserName.SelectedItem.Text, txtPassword.Text, txtMailId.Text, chkZone, chkDistrict, ChkBranch, txtFirstName.Text.ToUpper() + "^" + txtLastName.Text.ToUpper() + "^" + txtUserDescription.Text, ddlsecqus.SelectedValue, txtsecans.Text, Session["FinID"].ToString(), "Update", tvMainMenu, tvSubMenu, tvDirectMenu, ddlFinancialId, (ddlOptions.SelectedValue == "1" ? ddlOption.SelectedValue : ""), (ddlOptions.SelectedValue == "2" ? ddlOption.SelectedValue : ""), AproveRejStatus, Session["UserName"].ToString(), Session["UserName"].ToString(), string.Empty, string.Empty, Session["MODE"].ToString(), ddlReason.SelectedItem.Text, txtRemarks.Text, Request.QueryString["Mode"].ToString(), LDAPFLAG, RdpStatus.SelectedValue, HiddenFieldGetValue.Value);
                        else
                        {
                            objAct.LabelMessage(lblMsg, "User Has already Approved", "");
                            return;
                        }
                    }
                }
                ObjUser.Write("AP:- User added successfully", Session["LogFileName"].ToString());
                ObjUser.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Create Profile", "Profile Added Successfully");

                ObjUser.Write("User added successfully", Session["LogFileName"].ToString());
                btnAdd.Enabled = false;
                // ShowMsg(Msg);
                objAct.LabelMessage(lblMsg, Msg, "S");

                ddlUserName.Items.Clear();
                WCndtQuery = "WHERE A.USER_DELETEFLAG=1 AND  A.STATUS='P' AND MAKER_ID <> '" + Session["UserName"].ToString() + "' AND A.USER_GROUP IN(SELECT GROUP_ID FROM RECON_GROUP_INFORMATION WHERE  FIN_ID IN(SELECT DISTINCT FIN_ID FROM RECON_USER_FIN WHERE USER_ID='" + HttpContext.Current.Session["UserId"].ToString() + "'))";
                ObjUser.BindUser(ddlUserName, ScreenName, "RECON_USER_INFORMATION_TEMP", WCndtQuery);
                Clear();

            }
            catch (Exception ex)
            {
                objAct.LabelMessage(lblMsg, ex.Message, "");
            }

        }
        protected void btnReject_Click(object sender, EventArgs e)
        {
            string Msg = string.Empty;
            try
            {
                if (ddlFinancialId.SelectedIndex == 0)
                {
                    objAct.LabelMessage(lblMsg, "Please Select Financial Name...!", "");
                    ddlUserName.SelectedIndex = 0;
                    return;
                }
                if (ddlUserName.SelectedIndex == 0)
                {
                    objAct.LabelMessage(lblMsg, "Please Select User Name...!", "");
                    return;
                }
                if ((Request.QueryString["Mode"].ToString() == "4") || (Request.QueryString["Mode"].ToString() == "5"))
                {
                    if (ddlReason.SelectedValue == "0" && txtRemarks.Text == "")
                    {

                        lblRemarks.Visible = true;
                        ddlReason.Visible = true;
                        txtRemarks.Visible = true;
                        objAct.LabelMessage(lblMsg, "Please Select Reason or Enter Remarks to De-Authorize this Profile...!", "");

                        return;
                    }
                }

                if (Request.QueryString["Mode"].ToString() == "1")
                {
                    if (ddlUserName.SelectedValue != "--Select--")
                    {
                        AproveRejStatus = "P";
                        if (ObjUser.CheckedAuthrisedinfo(ddlUserName.SelectedValue) == false)
                            Msg = ObjUser.ManipulateUserConfig(ScreenName, ddlProfile.SelectedValue, ddlUserName.SelectedValue, ddlUserName.SelectedItem.Text, txtPassword.Text, txtMailId.Text, chkZone, chkDistrict, ChkBranch, txtFirstName.Text.ToUpper() + "^" + txtLastName.Text.ToUpper() + "^" + txtUserDescription.Text, ddlsecqus.SelectedValue, txtsecans.Text, Session["FinID"].ToString(), "Insert", tvMainMenu, tvSubMenu, tvDirectMenu, ddlFinancialId, (ddlOptions.SelectedValue == "1" ? ddlOption.SelectedValue : ""), (ddlOptions.SelectedValue == "2" ? ddlOption.SelectedValue : ""), AproveRejStatus, Session["UserName"].ToString(), Session["UserName"].ToString(), string.Empty, string.Empty, Session["MODE"].ToString(), ddlReason.SelectedItem.Text, txtRemarks.Text, Request.QueryString["Mode"].ToString(), LDAPFLAG, RdpStatus.SelectedValue, HiddenFieldGetValue.Value);
                        else
                        {
                            objAct.LabelMessage(lblMsg, "User Has already Approved", "");
                            return;
                        }
                    }
                }
                else if ((Request.QueryString["Mode"].ToString() == "4") || (Request.QueryString["Mode"].ToString() == "5"))
                {
                    if (ddlUserName.SelectedValue != "--Select--")
                    {
                        AproveRejStatus = "R";
                        if (ObjUser.CheckedAuthrisedinfo(ddlUserName.SelectedValue) == false)
                            Msg = ObjUser.ManipulateUserConfig(ScreenName, ddlProfile.SelectedValue, ddlUserName.SelectedValue, ddlUserName.SelectedItem.Text, txtPassword.Text, txtMailId.Text, chkZone, chkDistrict, ChkBranch, txtFirstName.Text.ToUpper() + "^" + txtLastName.Text.ToUpper() + "^" + txtUserDescription.Text, ddlsecqus.SelectedValue, txtsecans.Text, Session["FinID"].ToString(), "Insert", tvMainMenu, tvSubMenu, tvDirectMenu, ddlFinancialId, (ddlOptions.SelectedValue == "1" ? ddlOption.SelectedValue : ""), (ddlOptions.SelectedValue == "2" ? ddlOption.SelectedValue : ""), AproveRejStatus, Session["UserName"].ToString(), Session["UserName"].ToString(), string.Empty, string.Empty, Session["MODE"].ToString(), ddlReason.SelectedItem.Text, txtRemarks.Text, Request.QueryString["Mode"].ToString(), LDAPFLAG, RdpStatus.SelectedValue, HiddenFieldGetValue.Value);
                        else
                        {
                            objAct.LabelMessage(lblMsg, "User Has already Approved", "");
                            return;
                        }
                    }
                }
                else
                {
                    if (ddlUserName.SelectedValue != "--Select--")
                    {
                        AproveRejStatus = "P";
                        if (ObjUser.CheckedAuthrisedinfo(ddlUserName.SelectedValue) == false)
                            Msg = ObjUser.ManipulateUserConfig(ScreenName, ddlProfile.SelectedValue, ddlUserName.SelectedValue, ddlUserName.SelectedItem.Text, txtPassword.Text, txtMailId.Text, chkZone, chkDistrict, ChkBranch, txtFirstName.Text.ToUpper() + "^" + txtLastName.Text.ToUpper() + "^" + txtUserDescription.Text, ddlsecqus.SelectedValue, txtsecans.Text, Session["FinID"].ToString(), "Update", tvMainMenu, tvSubMenu, tvDirectMenu, ddlFinancialId, (ddlOptions.SelectedValue == "1" ? ddlOption.SelectedValue : ""), (ddlOptions.SelectedValue == "2" ? ddlOption.SelectedValue : ""), AproveRejStatus, Session["UserName"].ToString(), Session["UserName"].ToString(), string.Empty, string.Empty, Session["MODE"].ToString(), ddlReason.SelectedItem.Text, txtRemarks.Text, Request.QueryString["Mode"].ToString(), LDAPFLAG, RdpStatus.SelectedValue, HiddenFieldGetValue.Value);
                        else
                        {
                            objAct.LabelMessage(lblMsg, "User Has already Approved", "");
                            return;
                        }
                    }
                }


                ObjUser.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Create Profile", "Profile Added Successfully");
                btnAdd.Enabled = false;
                objAct.LabelMessage(lblMsg, Msg, "S");
                ddlUserName.Items.Clear();
                WCndtQuery = "WHERE A.USER_DELETEFLAG=1 AND  A.STATUS='P' AND MAKER_ID <> '" + Session["UserName"].ToString() + "' AND A.USER_GROUP IN(SELECT GROUP_ID FROM RECON_GROUP_INFORMATION WHERE  FIN_ID IN(SELECT DISTINCT FIN_ID FROM RECON_USER_FIN WHERE USER_ID='" + HttpContext.Current.Session["UserId"].ToString() + "'))";
                ObjUser.BindUser(ddlUserName, ScreenName, "RECON_USER_INFORMATION_TEMP", WCndtQuery);
                Clear();
            }
            catch (Exception ex)
            {
                objAct.LabelMessage(lblMsg, ex.Message, "");
            }

        }
        protected void ddlUserName_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = new DataTable();
                string UsrDetails = string.Empty;
                string[] dataSplit;
                txtFirstName.Text = string.Empty;
                txtLastName.Text = string.Empty;
                txtMailId.Text = string.Empty;
                txtUserDescription.Text = string.Empty;
                txtMaker.Text = string.Empty;
                txtChecker.Text = string.Empty;
                txtMakerDt.Text = string.Empty;
                txtCheckerDt.Text = string.Empty;
                txtlblAuthStatus.Text = string.Empty;

                txtMaker.Enabled = false;
                txtChecker.Enabled = false;
                txtMakerDt.Enabled = false;
                txtCheckerDt.Enabled = false;
                txtlblAuthStatus.Enabled = false;
                ddlRecon.Items.Clear();
                ObjUser.BindDevicetype(ddlRecon,Session["FinId"].ToString(), ScreenName);
  
                ddlProfile.SelectedIndex = 0;
                tvDirectMenu.Nodes.Clear();
                tvMainMenu.Nodes.Clear();
                tvSubMenu.Nodes.Clear();
                lblMsg.Text = string.Empty;
                if (ddlUserName.SelectedValue.ToString() != "--Select--")
                {
                    ddlProfile.Enabled = true;
                    dt = ObjUser.GetUserDetails(ddlUserName.SelectedValue, ScreenName, Request.QueryString["Mode"].ToString());
                    if (dt.Rows.Count > 0)
                    {
                        DataRow[] dr1 = dt.Select("usertype='None'");
                        DataRow[] dr2 = dt.Select("usertype='Branch'");
                        DataRow[] dr3 = dt.Select("usertype='Merchant'");
                        if (dr1.Length > 0)
                        {

                            if (ddlProfile.Items.Count > 0)
                            {
                                ddlProfile.SelectedIndex = ddlProfile.Items.IndexOf(ddlProfile.Items.FindByValue(dt.Rows[0][2].ToString()));
                            }
                            string cblBranch = string.Empty;
                            string viewDevicename = string.Empty;
                            //ddlProfile.SelectedValue = dt.Rows[0][2].ToString();
                            if (ddlProfile.SelectedIndex > 0) { BindUserDet(ddlUserName, "Select"); }
                            txtMailId.Text = dt.Rows[0][1].ToString();
                            txtMaker.Text = dt.Rows[0][8].ToString();
                            txtChecker.Text = dt.Rows[0][9].ToString();
                            txtMakerDt.Text = dt.Rows[0][10].ToString();
                            txtCheckerDt.Text = dt.Rows[0][11].ToString();
                            RdpStatus.SelectedValue = dt.Rows[0]["ACTIVE_STATUS"].ToString();
                            cblBranch = dt.Rows[0]["DEVICE_ID"].ToString();
                            string pattern = @"([^,]+)";
                            string replacement = "'$1'";

                            string deviceid = Regex.Replace(cblBranch, pattern, replacement);

                            txtRecon.Text = ObjUser.GetDevicename(deviceid, Session["FinId"].ToString());
                          
                            if (Request.QueryString["Mode"].ToString() == "2")
                            {
                                pnlUserRegister.Enabled = true;
                                ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "myFunc('" + cblBranch + "','E');", true);
                            }

                            if (Request.QueryString["Mode"].ToString() == "3")
                            {
                                pnlUserRegister.Enabled = true;
                                ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "myFunc('" + cblBranch + "','D');", true);
                                ddlRecon.Visible = false;
                                txtRecon.Visible = true;
                                txtRecon.Enabled = false;
                            }
                            if (Request.QueryString["Mode"].ToString() == "6")
                            {

                                pnlUserRegister.Enabled = true;
                                ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "myFunc('" + cblBranch + "','D');", true);
                                //   ddlRecon.Enabled = false;
                                pnlUserRegister.Enabled = false;
                                ddlRecon.Visible = false;
                                txtRecon.Visible = true;
                                txtRecon.Enabled = false;
                            }
                            if ((Request.QueryString["Mode"].ToString() == "4") || (Request.QueryString["Mode"].ToString() == "5"))
                            {
                                ddlRecon.Visible = false;
                                txtRecon.Visible = true;
                                txtRecon.Enabled = false;
                                txtRemarks.Enabled = true;
                                ddlReason.Enabled = true;
                                pnlUserRegister.Enabled = true;
                                ddlProfile.Enabled = false;
                                ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "myFunc('" + cblBranch + "','D');", true);
                            }


                            if (dt.Rows[0][12].ToString() == "A")
                            {

                                txtlblAuthStatus.Text = "Authorized";
                            }
                            if (dt.Rows[0][12].ToString() == "R")
                            {

                                txtlblAuthStatus.Text = "De-Authorized";
                            }
                            if (dt.Rows[0][12].ToString() == "P")
                            {

                                txtlblAuthStatus.Text = "Waiting for Authorization";
                            }

                            UsrDetails = dt.Rows[0][0].ToString();
                            dataSplit = UsrDetails.Split(new char[] { '^' }, StringSplitOptions.RemoveEmptyEntries);
                            if (dataSplit.Length == 3)
                            {
                                txtFirstName.Text = dataSplit[0].ToString();
                                txtLastName.Text = dataSplit[1].ToString();
                                txtUserDescription.Text = dataSplit[2].ToString();
                            }
                            else if (dataSplit.Length == 2)
                            {
                                txtFirstName.Text = dataSplit[0].ToString();
                                txtLastName.Text = dataSplit[1].ToString();
                                txtUserDescription.Text = string.Empty;
                            }
                            else if (dataSplit.Length == 1)
                            {
                                txtFirstName.Text = string.Empty;
                                txtLastName.Text = string.Empty;
                                txtUserDescription.Text = dataSplit[0].ToString();
                            }
                            else
                            {
                                txtFirstName.Text = string.Empty;
                                txtLastName.Text = string.Empty;
                                txtUserDescription.Text = string.Empty;
                            }

                            ddlsecqus.SelectedValue = endn.DecryptText(dt.Rows[0][3].ToString());
                            txtsecans.Text = endn.DecryptText(dt.Rows[0][4].ToString());

                            ddlOptions.ClearSelection();
                            ddlOptions.Items.FindByText(dt.Rows[0][7].ToString()).Selected = true;
                            if (Request.QueryString["Mode"].ToString() == "2") pnlUserRegister.Enabled = true;
                            if ((Request.QueryString["Mode"].ToString() == "4") || (Request.QueryString["Mode"].ToString() == "5"))
                            {
                                txtRemarks.Enabled = true;
                                ddlReason.Enabled = true;
                                pnlUserRegister.Enabled = true;
                                ddlProfile.Enabled = false;
                            }
                        }
                        else if (dr2.Length > 0)
                        {
                            ddlProfile.SelectedValue = dt.Rows[0][2].ToString();
                            txtMailId.Text = dt.Rows[0][1].ToString();
                            txtUserDescription.Text = dt.Rows[0][0].ToString();
                            ddlsecqus.SelectedValue = endn.DecryptText(dt.Rows[0][3].ToString());
                            txtsecans.Text = endn.DecryptText(dt.Rows[0][4].ToString());
                            ddlOption.Visible = true;
                            ddlOptions.ClearSelection();
                            ddlOptions.Items.FindByText(dt.Rows[0][7].ToString()).Selected = true;
                            ObjUser.GetBranchInfo(ddlOption);
                            ddlOption.ClearSelection();
                            ddlOption.Items.FindByValue(dt.Rows[0][6].ToString()).Selected = true;
                        }
                        else if (dr3.Length > 0)
                        {
                            ddlProfile.SelectedValue = dt.Rows[0][2].ToString();
                            txtMailId.Text = dt.Rows[0][1].ToString();
                            txtUserDescription.Text = dt.Rows[0][0].ToString();
                            ddlsecqus.SelectedValue = endn.DecryptText(dt.Rows[0][3].ToString());
                            txtsecans.Text = endn.DecryptText(dt.Rows[0][4].ToString());
                            ddlOption.Visible = true;
                            ddlOptions.ClearSelection();
                            ddlOptions.Items.FindByText(dt.Rows[0][8].ToString()).Selected = true;
                            ObjUser.GetMerchantInfo(ddlOption);
                            ddlOption.ClearSelection();
                            ddlOption.Items.FindByValue(dt.Rows[0][5].ToString()).Selected = true;
                        }
                    }
                    else
                    {
                        if ((Request.QueryString["Mode"].ToString() == "4") || (Request.QueryString["Mode"].ToString() == "5"))
                        {

                            string cblBranch = "";
                            pnlUserRegister.Enabled = true;

                            ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "myFunc('" + cblBranch + "','D');", true);
                            pnlUserRegister.Enabled = false;
                        }

                    }
                }
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }
        protected void ddlProfile_SelectedIndexChanged(object sender, EventArgs e)
        {

            try
            {

                if (ddlProfile.SelectedValue == "--Select--")
                {
                    objAct.LabelMessage(lblMsg, "Select Profile Name", "");
                    tvMainMenu.Nodes.Clear();
                    tvDirectMenu.Nodes.Clear();
                    tvSubMenu.Nodes.Clear();

                    return;
                }
                BindProfileDet(ddlProfile);
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    ObjUser.Write("AddUser:-Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }

        }
        public void BindProfileDet(DropDownList ddlProfile)
        {
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            DataTable dt2 = new DataTable();
            dt = ObjUser.BindMenusbyGroup(ddlProfile.SelectedValue, ScreenName, "M");
            dt1 = ObjUser.BindMenusbyGroup(ddlProfile.SelectedValue, ScreenName, "C");
            dt2 = ObjUser.BindMenusbyGroup(ddlProfile.SelectedValue, ScreenName, "D");

            tvMainMenu.Nodes.Clear();
            tvSubMenu.Nodes.Clear();
            tvDirectMenu.Nodes.Clear();

            //Assign Maker Menus to Maker TreeView
            BindTreeView(dt, tvMainMenu);
            CheckTreeView(dt, tvMainMenu);
            //Assign Checker Menus to Checker TreeView
            BindTreeView(dt1, tvSubMenu);
            CheckTreeView(dt1, tvSubMenu);
            //Assign Direct Menus to Direct TreeView
            BindTreeView(dt2, tvDirectMenu);
            CheckTreeView(dt2, tvDirectMenu);

            Panel1.Enabled = true;
            pnlTreeview.Enabled = true;

            tvMainMenu.ExpandAll();
            tvSubMenu.ExpandAll();
            tvDirectMenu.ExpandAll();
        }

        public void BindUserDet(DropDownList ddlUserName, string Option)
        {
            DataTable dt3 = new DataTable();
            DataTable dt4 = new DataTable();
            DataTable dt5 = new DataTable();
            //dt3 = ObjUser.BindMenusbyGroup(ddlProfile.SelectedValue, ScreenName, "M");
            //dt4 = ObjUser.BindMenusbyGroup(ddlProfile.SelectedValue, ScreenName, "C");
            //dt5 = ObjUser.BindMenusbyGroup(ddlProfile.SelectedValue, ScreenName, "D");
            string zone = string.Empty;
            string district = string.Empty;
            if (Option == "Select")
            {
                zone = ObjUser.BindZoneUser(chkZone, Session["FinId"].ToString(), ddlUserName.SelectedValue, ScreenName);
            }
            if (!string.IsNullOrEmpty(zone))
                ObjUser.BindDistricts(chkDistrict, zone, Session["FinId"].ToString(), ScreenName);

            district = ObjUser.BindDistrictUser(chkDistrict, Session["FinId"].ToString(), ddlUserName.SelectedValue, ScreenName);
            if (!string.IsNullOrEmpty(district))
                ObjUser.BindBranches(ChkBranch, district, Session["FinId"].ToString(), ScreenName);
            ObjUser.BindBranchUser(ChkBranch, Session["FinId"].ToString(), ddlUserName.SelectedValue, ScreenName);
            pnlTreeview.Enabled = false;
            Panel1.Enabled = false;
            Panel2.Enabled = false;
            if (Request.QueryString["Mode"].ToString() == "2")
            {
                pnlTreeview.Enabled = true;
                Panel1.Enabled = true;
                Panel2.Enabled = true;
            }

            tvMainMenu.Nodes.Clear();
            tvSubMenu.Nodes.Clear();
            tvDirectMenu.Nodes.Clear();

            //Assign Maker Menus to Maker TreeView
            ////BindTreeView(dt, tvMainMenu);
            ////CheckTreeView(dt, tvMainMenu);
            //Assign Checker Menus to Checker TreeView
            ////BindTreeView(dt1, tvSubMenu);
            ////CheckTreeView(dt1, tvSubMenu);
            //Assign Direct Menus to Direct TreeView
            ////BindTreeView(dt2, tvDirectMenu);
            ////CheckTreeView(dt2, tvDirectMenu);



            tvMainMenu.ExpandAll();
            tvSubMenu.ExpandAll();
            tvDirectMenu.ExpandAll();
        }

        protected void lstFinancial_SelectIndexChanged(object sender, EventArgs e)
        {
            ObjUser.BindProfileUser(ddlProfile, ddlFinancialId.SelectedValue);
            tvMainMenu.Nodes.Clear();
            tvSubMenu.Nodes.Clear();
        }

        protected void ddlOptions_SelectIndexChanged(object sender, EventArgs e)
        {
            if (ddlOptions.SelectedValue == "0")
            {
                ddlOption.Visible = false;
            }
            else
            {
                ddlOption.Visible = true;
                if (ddlOptions.SelectedValue == "1")
                {
                    ObjUser.GetBranchInfo(ddlOption);
                }
                else
                {
                    ObjUser.GetMerchantInfo(ddlOption);
                }
            }
        }
        private void CheckTreeView(DataTable dt, TreeView tvMainMenu)
        {
            foreach (TreeNode node in tvMainMenu.Nodes)
            {
                DataRow[] dr1 = dt.Select("Menu_id=" + node.Value);
                if (dr1.Length > 0)
                    node.Checked = true;
                if (node.ChildNodes.Count > 0)
                {
                    foreach (TreeNode childNode1 in node.ChildNodes)
                    {
                        DataRow[] dr2 = dt.Select("Menu_id=" + childNode1.Value);
                        if (dr2.Length > 0)
                            childNode1.Checked = true;
                        if (childNode1.ChildNodes.Count > 0)
                        {
                            foreach (TreeNode childNode2 in childNode1.ChildNodes)
                            {
                                DataRow[] dr3 = dt.Select("Menu_id=" + childNode2.Value);
                                if (dr3.Length > 0)
                                    childNode2.Checked = true;
                                if (childNode2.ChildNodes.Count > 0)
                                {
                                    foreach (TreeNode childNode3 in childNode2.ChildNodes)
                                    {
                                        DataRow[] dr4 = dt.Select("Menu_id=" + childNode3.Value);
                                        if (dr4.Length > 0)
                                            childNode3.Checked = true;
                                        if (childNode3.ChildNodes.Count > 0)
                                        {
                                            foreach (TreeNode childNode4 in childNode3.ChildNodes)
                                            {
                                                DataRow[] dr5 = dt.Select("Menu_id=" + childNode4.Value);
                                                if (dr5.Length > 0)
                                                    childNode4.Checked = true;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

            }
        }
        private void CheckTreeViewChecker(DataTable dt)
        {
            foreach (TreeNode node in tvSubMenu.Nodes)
            {
                DataRow[] dr1 = dt.Select("Menu_id=" + node.Value);
                if (dr1.Length > 0)
                    node.Checked = true;
                if (node.ChildNodes.Count > 0)
                {
                    foreach (TreeNode childNode1 in node.ChildNodes)
                    {
                        DataRow[] dr2 = dt.Select("Menu_id=" + childNode1.Value);
                        if (dr2.Length > 0)
                            childNode1.Checked = true;
                        if (childNode1.ChildNodes.Count > 0)
                        {
                            foreach (TreeNode childNode2 in childNode1.ChildNodes)
                            {
                                DataRow[] dr3 = dt.Select("Menu_id=" + childNode2.Value);
                                if (dr3.Length > 0)
                                    childNode2.Checked = true;
                                if (childNode2.ChildNodes.Count > 0)
                                {
                                    foreach (TreeNode childNode3 in childNode2.ChildNodes)
                                    {
                                        DataRow[] dr4 = dt.Select("Menu_id=" + childNode3.Value);
                                        if (dr4.Length > 0)
                                            childNode3.Checked = true;
                                        if (childNode3.ChildNodes.Count > 0)
                                        {
                                            foreach (TreeNode childNode4 in childNode3.ChildNodes)
                                            {
                                                DataRow[] dr5 = dt.Select("Menu_id=" + childNode4.Value);
                                                if (dr5.Length > 0)
                                                    childNode4.Checked = true;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

            }
        }
        void Clear()
        {
            try
            {
                // HiddenFieldGetValue.Value = "";
                txtUserName.ReadOnly = false;
                txtUserName.Text = "";
                chkAvailability.Enabled = true;
                ddlsecqus.SelectedIndex = 0;
                txtsecans.Text = "";
                txtPassword.Text = "";
                txtConfirmPassword.Text = "";
                ddlsecqus.SelectedIndex = 0;
                txtsecans.Text = "";
                txtMailId.Text = "";
                ddlProfile.SelectedIndex = 0;
                txtUserDescription.Text = "";
                tvMainMenu.Nodes.Clear();
                tvSubMenu.Nodes.Clear();
                tvDirectMenu.Nodes.Clear();
                pnlUserRegister.Enabled = false;
                ddlOption.Visible = false;
                txtUserName.Focus();
                ddlReason.SelectedIndex = 0;
                txtRemarks.Text = "";
                ddlFinancialId.SelectedIndex = 0;
                ddlProfile.SelectedIndex = 0;
                ddlProfile.Enabled = false;
                txtUserName.Enabled = false;
                ddlFinancialId.Enabled = true;
                txtFirstName.Text = string.Empty;
                txtLastName.Text = string.Empty;
                //txtFirstName.Enabled = false;
                //txtLastName.Enabled = false;
                txtChecker.Text = string.Empty;
                txtCheckerDt.Text = string.Empty;
                txtMaker.Text = string.Empty;
                txtMakerDt.Text = string.Empty;
                txtlblAuthStatus.Text = string.Empty;
                rbluserauthendication.Enabled = true;
                ChkBranch.ClearSelection();
                chkDistrict.ClearSelection();
                chkZone.ClearSelection();
                Panel1.Enabled = false;
                Panel2.Enabled = false;
                pnlTreeview.Enabled = false;
                ddlRecon.Items.Clear();
                txtRecon.Text = "";
            }
            catch (Exception ex)
            {
                ShowMsg(ex.Message.ToString());
            }
        }
        protected bool UName_Pwd_Validation(string Value, string UNameORPwdFlag)
        {
            string _Char = "", _Num = "", _Spl = "", Msg = "";

            if (UNameORPwdFlag == "P")
            {
                Msg = "Password";

                if (Value.Length < Convert.ToInt32(Session["Pwd_Min_Len"].ToString()) || Value.Length > Convert.ToInt32(Session["Pwd_Max_Len"].ToString()))
                {
                    objAct.LabelMessage(lblMsg, "Password Length must be " + Session["Pwd_Min_Len"].ToString() + " to " + Session["Pwd_Max_Len"].ToString() + " Characters", "");
                    return false;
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
                    objAct.LabelMessage(lblMsg, "User Name Length must be " + Session["Usr_Min_Len"].ToString() + " to " + Session["Usr_Max_Len"].ToString() + " Characters", "");
                    return false;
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
                objAct.LabelMessage(lblMsg, "" + Msg + " Should be Proper Values..!", "");
                return false;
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
                return false;
            }

            //msg population
            switch (pwd_type)
            {
                case "111":
                    if (!(char_flag == true && num_flag == true && spl_flag == true))
                    {
                        objAct.LabelMessage(lblMsg, "" + Msg + " Should be combination of Alphabets,Numerics and Special Characters..!", "");
                        txtPassword.Focus();
                        return false;
                    }
                    break;
                case "110":
                    if (!(char_flag == true && num_flag == true && spl_flag == true))
                    {
                        objAct.LabelMessage(lblMsg, "" + Msg + " Should be combination of Alphabets and Numerics..!", "");
                        txtPassword.Focus();
                        return false;
                    }
                    break;
                case "101":
                    if (!(char_flag == true && num_flag == true && spl_flag == true))
                    {
                        objAct.LabelMessage(lblMsg, "" + Msg + " Should be Combination of Alphabets and Special Characters..!", "");
                        txtPassword.Focus();
                        return false;
                    }
                    break;
                case "011":
                    if (!(char_flag == true && num_flag == true && spl_flag == true))
                    {
                        objAct.LabelMessage(lblMsg, "" + Msg + " Should be Combination of Numbers and Special Characters..!", "");
                        txtPassword.Focus();
                        return false;
                    }
                    break;
                case "100":
                    if (!(char_flag == true && num_flag == true && spl_flag == true))
                    {
                        objAct.LabelMessage(lblMsg, "" + Msg + " Should be contain only Alphabets..!", "");
                        txtPassword.Focus();
                        return false;
                    }
                    break;
                case "010":
                    if ((char_flag == true && num_flag == true && spl_flag == true))
                    {
                        objAct.LabelMessage(lblMsg, "" + Msg + " Should be contain only Numbers..!", "");
                        txtPassword.Focus();
                        return false;
                    }
                    break;
                case "001":
                    if (!(char_flag == true && num_flag == true && spl_flag == true))
                    {
                        objAct.LabelMessage(lblMsg, "" + Msg + " Should be contain only Special Characters..!", "");
                        txtPassword.Focus();
                        return false;
                    }
                    break;

            }
            return true;
        }

        public void EnabledFalse()
        {
            txtUserName.Enabled = true;
            chkAvailability.Enabled = false;
            pnlUserRegister.Enabled = false;
            btnAdd.Enabled = false;
            lblFinancial.Enabled = false;
        }
        public void EnabledTrue()
        {
            txtUserName.Enabled = false;
            chkAvailability.Enabled = true;
            pnlUserRegister.Enabled = true;
            btnAdd.Enabled = false;
            lblFinancial.Enabled = true;
            txtConfirmPassword.Enabled = true;
            txtMailId.Enabled = true;
            txtPassword.Enabled = true;
            txtRemarks.Enabled = true;
            //txtsecans.Enabled = true;
            txtUserDescription.Enabled = true;
            ddlOption.Enabled = true;
            ddlProfile.Enabled = true;
            //ddlsecqus.Enabled = true;
            txtFirstName.Enabled = true;
            txtLastName.Enabled = true;
        }

        public void UsrMode1EnabledTrue()
        {
            txtUserName.Enabled = true;
            chkAvailability.Enabled = true;
            pnlUserRegister.Enabled = true;
            txtConfirmPassword.Enabled = false;
            txtMailId.Enabled = false;
            txtPassword.Enabled = false;
            txtRemarks.Enabled = false;
            txtsecans.Enabled = false;
            txtUserDescription.Enabled = false;
            ddlOption.Enabled = false;
            ddlProfile.Enabled = false;
            ddlsecqus.Enabled = false;


            btnAdd.Enabled = false;
            lblFinancial.Enabled = true;
        }

        public void ValidateUserPwd()
        {
            string Msg = string.Empty;
            string Message = string.Empty;
            if (UsrChar.Value == "1")
                Msg = Msg + "[A-Z]";
            if (UsrNumber.Value == "1")
                Msg = Msg + "[0-9]";
            if (UsrSpl.Value == "1")
                Msg = Msg + "[@#$%^^&]";
            //User.InnerText = " Contain:" + Msg;

            if (PwdChar.Value == "1")
                Message = Message + "[A-Z]";
            if (PwdNumber.Value == "1")
                Message = Message + "[0-9]";
            if (PwdSpl.Value == "1")
                Message = Message + "[@#$^_-]";
            UsePass.InnerText = "Contain:" + Message;
            ConPass.InnerText = "Contain:" + Message;
            //switch (UsrChar.Value+UsrNumber.Value+UsrSpl.Value)
            //{
            //    case "111":
            //        User.InnerText="Contains[A-Z][0-9][!@#$%^]";
            //        break;
            //    case "101":
            //        User.InnerText="Contains[A-Z][!@#$%^&]";
            //        break;
            //    case"001":
            //        User.InnerText="Contains[!@#$%^&]";
            //        break;

            //}
        }
        private void Reasonvisibletrue()
        {
            lblRemarks.Visible = true;
            txtRemarks.Visible = true;
            ddlReason.Visible = true;
            lblreason.Visible = true;
        }
        private void Reasonvisiblefalse()
        {
            lblRemarks.Visible = false;
            txtRemarks.Visible = false;
            ddlReason.Visible = false;
            lblreason.Visible = false;
        }
        protected void rbluserauthendication_SelectedIndexChanged(object sender, EventArgs e)
        {
            Clear();
        }
        protected void chkZone_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string selected = "";
                int number = 0;
                string newList = "";
                selected = chkZone.Items.Cast<ListItem>().Where(li => li.Selected).
                    Aggregate(selected, (current, item) => current + (item.Value + ','));
                selected = selected.TrimEnd(',');
                string list = selected.ToString();
                foreach (string item in list.Split(new char[] { ',' }))
                {
                    if (number > 0)
                    {
                        newList = newList + "," + "'" + item + "'";
                    }
                    else
                    {
                        newList = "'" + item + "'";
                    }
                    number++;
                }
                HttpContext.Current.Session["Checked_Zone"] = selected;
                //HttpContext.Current.Session["Checked_ZoneUse"] = selected;
                DataTable Dt = new DataTable();
                if (chkZone.SelectedIndex >= 0 && selected.ToString() != String.Empty)
                {
                    Dt.Rows.Clear();
                    Dt = ObjUser.BindDistricts(chkDistrict, newList.ToString(), Session["FinId"].ToString(), ScreenName);
                    Session["District_Bind"] = Dt;
                    chkDistrict.DataTextField = "AGENT_DESC";
                    chkDistrict.DataValueField = "AGENT_ID";
                    chkDistrict.DataSource = Dt;
                    chkDistrict.DataBind();
                }

                else
                {

                    //   Dt = objRpt.BindTerminal(chkTerminalId, Session["UnChecked_Branch"].ToString(), Session["FinId"].ToString(), PageName);
                    Dt = ObjUser.BindDistricts(chkDistrict, Session["Checked_Zone"].ToString(), Session["FinId"].ToString(), ScreenName);
                    Session["District_UnBind"] = Dt;
                    if (Dt.Rows.Count > 0)
                    {
                        DataTable dtnew = new DataTable();
                        dtnew = (DataTable)Session["District_Bind"];
                        foreach (DataRow drow in Dt.Rows)
                        {
                            foreach (DataRow dr in dtnew.Rows)
                            {
                                if (dr[0].ToString() == drow[0].ToString())
                                {
                                    String item = dr[0].ToString();
                                    chkDistrict.Items.Remove(item);
                                }
                            }
                        }
                    }
                }
                if (Request.QueryString["Mode"].ToString() == "2") { BindUserDet(ddlUserName, "Unselect"); }
            }
            catch (Exception ex)
            {
                ObjUser.Write("Exception in Reports page on chkZone_SelectedIndexChanged event : " + ex.Message.ToString());

            }
        }
        protected void ChkBranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string selected = "";
                int number = 0;
                string newList = "";
                selected = ChkBranch.Items.Cast<ListItem>().Where(li => li.Selected).
                    Aggregate(selected, (current, item) => current + (item.Value + ','));
                selected = selected.TrimEnd(',');
                string list = selected.ToString();
                foreach (string item in list.Split(new char[] { ',' }))
                {
                    if (number > 0)
                    {
                        newList = newList + "," + "'" + item + "'";
                    }
                    else
                    {
                        newList = "'" + item + "'";
                    }
                    number++;
                }
                HttpContext.Current.Session["Checked_Branch"] = selected;
                DataTable Dt = new DataTable();

            }
            catch (Exception ex)
            {
                ObjUser.Write("Exception in Reports page on chkZone_SelectedIndexChanged event : " + ex.Message.ToString());

            }
        }
        protected void chkDistrict_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string selected = "";
                int number = 0;
                string newList = "";
                selected = chkDistrict.Items.Cast<ListItem>().Where(li => li.Selected).
                    Aggregate(selected, (current, item) => current + (item.Value + ','));
                selected = selected.TrimEnd(',');
                string list = selected.ToString();
                foreach (string item in list.Split(new char[] { ',' }))
                {
                    if (number > 0)
                    {
                        newList = newList + "," + "'" + item + "'";
                    }
                    else
                    {
                        newList = "'" + item + "'";
                    }
                    number++;
                }
                HttpContext.Current.Session["Checked_District"] = selected;
                DataTable Dt = new DataTable();
                if (chkZone.SelectedIndex >= 0 && selected.ToString() != String.Empty)
                {
                    Dt.Rows.Clear();
                    Dt = ObjUser.BindBranches(ChkBranch, newList.ToString(), Session["FinId"].ToString(), ScreenName);
                    Session["Branch_Bind"] = Dt;
                    ChkBranch.DataTextField = "BRANCH_NAME";
                    ChkBranch.DataValueField = "BIC";
                    ChkBranch.DataSource = Dt;
                    ChkBranch.DataBind();
                }

                else
                {

                    //   Dt = objRpt.BindTerminal(chkTerminalId, Session["UnChecked_Branch"].ToString(), Session["FinId"].ToString(), PageName);
                    Dt = ObjUser.BindBranches(ChkBranch, Session["Checked_District"].ToString(), Session["FinId"].ToString(), ScreenName);
                    Session["Branch_UnBind"] = Dt;
                    if (Dt.Rows.Count > 0)
                    {
                        DataTable dtnew = new DataTable();
                        dtnew = (DataTable)Session["Branch_Bind"];
                        foreach (DataRow drow in Dt.Rows)
                        {
                            foreach (DataRow dr in dtnew.Rows)
                            {
                                if (dr[0].ToString() == drow[0].ToString())
                                {
                                    String item = dr[0].ToString();
                                    ChkBranch.Items.Remove(item);
                                }
                            }
                        }
                    }
                }

                if (Request.QueryString["Mode"].ToString() == "2")
                {
                    //if (chkZone.SelectedItem)
                    //{
                    //////////////BindUserDet(ddlUserName,"Unselect");
                    //}
                }

            }
            catch (Exception ex)
            {
                ObjUser.Write("Exception in Reports page on chkDistrict_SelectedIndexChanged event : " + ex.Message.ToString());

            }
        }



        protected void chkAllBranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string selected = "";
                int number = 0;
                string newList = "";
                selected = ChkBranch.Items.Cast<ListItem>().Where(li => li.Selected).
                    Aggregate(selected, (current, item) => current + (item.Value + ','));
                selected = selected.TrimEnd(',');
                string list = selected.ToString();
                foreach (string item in list.Split(new char[] { ',' }))
                {
                    if (number > 0)
                    {
                        newList = newList + "," + "'" + item + "'";
                    }
                    else
                    {
                        newList = "'" + item + "'";
                    }
                    number++;
                }
                HttpContext.Current.Session["Checked_Branch"] = selected;
            }
            catch (Exception ex)
            {
                ObjUser.Write("Exception in Reports page on chkAllBranch_SelectedIndexChanged event : " + ex.Message.ToString());

            }
        }
    }
}