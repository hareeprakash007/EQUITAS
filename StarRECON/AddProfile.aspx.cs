using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;
using Recon_Users;
using System.Data.SqlClient;
using Recon_Common;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Text;
using System.Linq;
namespace StarRecon
{
    public partial class AddProfile : System.Web.UI.Page
    {
        private string ScreenName = "Profile Configuration";
        BL_User_Profile objAddProfile = new BL_User_Profile();
        BL_User_Details objDet = new BL_User_Details();
        BL_Config_Financial ObjFin = new BL_Config_Financial();
        ChkLicense chklic = new ChkLicense();
        DataTable dttbl = new DataTable();
        string Msg = string.Empty;
        string UpdateChecked = string.Empty;
        string AppRejStatus = "";
        string MakerProfile = "";
        string CheckerProfile = "";
        string DirectProfile = "";
        string Flag = "";
        string UpdateFlag = "";
        string UpdateFlag2 = "";
        string UpdateFlag3 = "";
        string message;
        string Usermode;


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
                btnCancel1.Attributes.Add("onclick", "return confirm('Do you want to Cancel this Profile Details');");
                objAddProfile.Write("AP:- Add profile screen appear", Session["LogFileName"].ToString());
                if (!IsPostBack)
                {
                    objAddProfile.AuditTrail(Session["FinID"].ToString(), Session["UserName"].ToString(), Session["UserGroup"].ToString(), "Create Profile", "AP:-Add Profile Screen");
                    txtProfileName.Focus();
                    ObjFin.BindReasonCode(ddlReason, HttpContext.Current.Session["FinId"].ToString(), ScreenName);
                    //objDet.BinddllFinID(ddlFinancialId, ScreenName, HttpContext.Current.Session["FinId"].ToString());                   
                    //ddlFinancialId.SelectedIndex = 0;
                    objDet.BinddllFinID(ddlFinancialId, ScreenName, "");
                    //ddlFinancialId.SelectedIndex = 0;
                    //ddlFinancialId.Items.Clear();
                    //ddlFinancialId.Items.Insert(0, new ListItem("--Select--", "--Select--"));
                    //ddlFinancialId.SelectedIndex = 0;
                    //AddColumns();
                    //ObjFin.BindFinancialWithPFinId(ddlFinancialId, Session["FinID"].ToString(), Session["PFinId"].ToString(), ScreenName, false);
                    //chklic.BindFinancial(ddlFinancialId, ScreenName, "");
                    objAddProfile.BindProfileList(ddlProfileName, ddlFinancialId.SelectedValue, Session["UserName"].ToString(), Request.QueryString["Mode"].ToString(), Session["ISSUPERADMIN"].ToString());
                    ddlProfileName.Items.Clear();
                    ddlProfileName.Items.Insert(0, new ListItem("--Select--", "--Select--"));
                    ddlProfileName.SelectedIndex = 0;
                    txtProfileDescription.Enabled = false;
                    AddColumns();
                    lblReason.Visible = false;
                    ddlReason.Visible = false;
                    txtRemarks.Visible = false;
                    lblRemarks.Visible = false;
                    ddlMode1.Enabled = false;
                    ddlMode2.Enabled = false;
                    ddlMode3.Enabled = false;
                    btnDone.Enabled = true;
                    tvMainMenu1.Nodes.Clear();
                    tvMainMenu2.Nodes.Clear();
                    tvMainMenu3.Nodes.Clear();
                    btnReset.Enabled = true;
                    BtnChkClear.Enabled = true;
                    btnClear.Enabled = true;
                    BtnChkDone.Enabled = true;
                    BtnChkReset.Enabled = true;
                    if (Request.QueryString["Mode"] != null)
                    {
                        //Add
                        if (Request.QueryString["Mode"].ToString() == "1")
                        {
                            //Page.Title = "Create Profile";
                            Page.Title = "StarRECON";
                            divProfileCaption.InnerText = "Check Profile Name Availability";
                            ddlMode1.Enabled = false;
                            ddlMode2.Enabled = false;
                            ddlMode3.Enabled = false;
                            btnCancel.Visible = false;
                            txtProfileDescription.Enabled = false;
                            btnDone.Enabled = false;
                            btnReset.Enabled = false;
                            BtnChkClear.Enabled = false;
                            btnClear.Enabled = false;
                            BtnChkDone.Enabled = false;
                            BtnChkReset.Enabled = false;
                            txtMakeruser.Visible = false;
                            txtMakerdate.Visible = false;
                            txtCheckeruser.Visible = false;
                            txtStatus.Visible = false;
                            txtAuthorizedate.Visible = false;
                            lblMakerdate.Visible = false;
                            lblMakeruser.Visible = false;
                            lblCheckeruser.Visible = false;
                            lblAuthorizedate.Visible = false;
                            lblStatus.Visible = false;
                            txtProfileName.Enabled = false;


                        }
                        //Update
                        else if (Request.QueryString["Mode"].ToString() == "2")
                        {
                            Page.Title = "StarRECON";
                            //Page.Title = "Edit Profile";
                            btnSave.Visible = false;
                            btnUpdate.Visible = true;
                            btnCancel.Visible = false;
                            chkAvailability.Visible = false;
                            divProfileCaption.InnerText = "Choose Your Profile to Edit";
                            trddlProfileName.Visible = true;
                            trtxtProfileName.Visible = false;
                            tvMainMenu1.Enabled = false;
                            tvMainMenu2.Enabled = false;
                            tvMainMenu3.Enabled = false;
                            ddlProfileName.Enabled = false;
                        }
                        //Delete
                        else if (Request.QueryString["Mode"].ToString() == "3")
                        {
                            //Page.Title = "Delete Profile";
                            Page.Title = "StarRECON";
                            divProfileCaption.InnerText = "Choose Your Profile to Delete";
                            trddlProfileName.Visible = true;
                            trtxtProfileName.Visible = false;
                            btnDelete.Visible = true;
                            btnCancel.Visible = false;
                            btnSave.Visible = false;
                            ddlProfileName.Visible = true;
                            ddlProfileName.Enabled = false;
                            chkAvailability.Visible = false;
                            ddlMode1.Enabled = false;
                            ddlMode2.Enabled = false;
                            ddlMode3.Enabled = false;
                            btnDone.Visible = false;
                            btnClear.Visible = false;
                            btnReset.Visible = false;
                            BtnChkClear.Visible = false;
                            BtnChkDone.Visible = false;
                            BtnChkReset.Visible = false;
                            HtmlGenericControl spanTitle = (HtmlGenericControl)Master.FindControl("spanPageTitle");
                            spanTitle.InnerText = "Delete Profile";
                        }
                        //View
                        else if (Request.QueryString["Mode"].ToString() == "6")
                        {
                            //Page.Title = "View Profile";
                            Page.Title = "StarRECON";
                            divProfileCaption.InnerText = "Choose Your Profile to View";
                            trddlProfileName.Visible = true;
                            trtxtProfileName.Visible = false;
                            btnDelete.Visible = false;
                            btnCancel.Visible = false;
                            btnSave.Visible = false;
                            ddlProfileName.Visible = true;
                            ddlProfileName.Enabled = false;
                            chkAvailability.Visible = false;
                            ddlMode1.Enabled = false;
                            ddlMode2.Enabled = false;
                            ddlMode3.Enabled = false;
                            btnDone.Visible = false;
                            btnClear.Visible = false;
                            btnReset.Visible = false;
                            BtnChkClear.Visible = false;
                            BtnChkDone.Visible = false;
                            BtnChkReset.Visible = false;
                            lblProfileDescription.Enabled = false;
                            txtMakeruser.Visible = true;
                            txtMakerdate.Visible = true;
                            txtCheckeruser.Visible = true;
                            txtStatus.Visible = true;
                            txtAuthorizedate.Visible = true;

                            objAddProfile.BindProfileList(ddlProfileName, ddlFinancialId.SelectedValue, Session["UserName"].ToString(), Request.QueryString["Mode"].ToString(), Session["ISSUPERADMIN"].ToString());
                            HtmlGenericControl spanTitle = (HtmlGenericControl)Master.FindControl("spanPageTitle");
                            spanTitle.InnerText = "View Profile";
                        }
                        //Choose Profile to Authorize/De-Authorize
                        else if (Request.QueryString["Mode"].ToString() == "4")
                        {
                            Clear();
                            //Page.Title = string.Empty;
                            Page.Title = "StarRECON";
                            btnUpdate.Visible = true;
                            btnSave.Visible = false;
                            btnCancel.Visible = true;
                            btnUpdate.Text = "Authorize";
                            btnCancel.Visible = true;
                            btnCancel.Text = "De-Authorize";
                            chkAvailability.Visible = false;
                            divProfileCaption.InnerText = "Choose Profile to Authorize/De-Authorize";
                            trddlProfileName.Visible = true;
                            trtxtProfileName.Visible = false;
                            btnDone.Visible = false;
                            btnClear.Visible = false;
                            btnReset.Visible = false;
                            BtnChkClear.Visible = false;
                            BtnChkDone.Visible = false;
                            BtnChkReset.Visible = false;
                            ddlMode1.Enabled = false;
                            ddlProfileName.Enabled = false;
                            //lblReason.Visible = true;
                            //lblRemarks.Visible = true;
                            //ddlReason.Visible = true;
                            //txtRemarks.Visible = true;
                            btnUpdate.Enabled = true;
                        }
                        //Choose Profile to Authorize/De-Authorize
                        else if (Request.QueryString["Mode"].ToString() == "5")
                        {
                            Clear();
                            btnUpdate.Enabled = true;
                            Page.Title = "StarRECON";
                            btnUpdate.Visible = true;
                            btnSave.Visible = false;
                            btnCancel.Visible = true;
                            btnUpdate.Text = "Authorize";
                            btnCancel.Visible = true;
                            btnCancel.Text = "De-Authorize";
                            chkAvailability.Visible = false;
                            divProfileCaption.InnerText = "Choose Profile to Delete Authorize/De-Authorize";
                            trddlProfileName.Visible = true;
                            trtxtProfileName.Visible = false;
                            btnDone.Visible = false;
                            btnClear.Visible = false;
                            btnReset.Visible = false;
                            BtnChkClear.Visible = false;
                            BtnChkDone.Visible = false;
                            BtnChkReset.Visible = false;
                            ddlMode1.Enabled = false;
                            ddlProfileName.Enabled = false;
                            //lblReason.Visible = true;
                            //lblRemarks.Visible = true;
                            //ddlReason.Visible = true;
                            //txtRemarks.Visible = true;
                        }
                    }
                    ddlMode2.Enabled = false;
                    ddlMode3.Enabled = false;
                    chkIsSuperAdmin.Visible = false;
                    lblIsSuperAdmin.Visible = false;
                    //TblMakerCheckerMenuList.Enabled = false;
                    objAddProfile.Write("AP:- Bind main menu names in radio button list for assign privilege to profile", Session["LogFileName"].ToString());
                }
            }
            catch (Exception ex)
            {
                objAddProfile.Write("AP- Exception: " + ex.Message + "", Session["LogFileName"].ToString());
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + ex.Message.ToString() + "');", true);
            }

        }
        private void AddColumns()
        {
            dttbl.Columns.Add("Menu_Id");
            Session["Temp_DataTable"] = dttbl;
        }

        private void AddColumnsDT(DataTable dttbl)
        {
            dttbl.Columns.Add("Menu_Id");
            Session["Temp_DataTable"] = dttbl;
        }
        private void AddColumnsDTChecked(DataTable dttbl)
        {
            dttbl.Columns.Add("Menu_Id");
            Session["CheckedNodes"] = dttbl;
        }
        protected void chkAvailability_Click(object sender, EventArgs e)
        {
            try
            {
                ddlMode1.Enabled = false;
                ddlMode2.Enabled = false;
                ddlMode3.Enabled = false;

                txtProfileDescription.Enabled = true;
                if (Session["UserName"].ToString().Trim().ToUpper() != "HMAUSER")
                {
                    if (txtProfileName.Text.ToString().Trim().ToUpper() == "HMA")
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('You cannot create Profile by this Profile Name...');", true);
                        txtProfileName.Text = "";
                        txtProfileName.Focus();
                        return;
                    }
                }

                if (ddlFinancialId.SelectedIndex == 0)
                {
                    lblProfileVal.Text = "Please Select Financial Name...!";
                    txtProfileName.Text = string.Empty;
                    txtProfileName.Enabled = true;
                    return;
                }

                if (txtProfileName.Text.Trim() == "")
                {
                    lblProfileVal.Text = "Please Enter Profile Name...!";
                    txtProfileName.Text = string.Empty;
                    txtProfileName.Enabled = true;
                    return;
                }


                //if (chkIsSuperAdmin.Checked == false)
                // {
                if (!objAddProfile.CheckProfileName(ddlFinancialId.SelectedValue, txtProfileName.Text.ToUpper().Trim(), ScreenName))
                {
                    objAddProfile.AuditTrail(Session["FinID"].ToString(), Session["UserName"].ToString(), Session["UserGroup"].ToString(), "Create Profile", "Unavailable Profile Name");
                    ddlMode1.Enabled = false;
                    ddlMode2.Enabled = false;
                    tvMainMenu1 = null;
                    tvMainMenu2 = null;
                    txtProfileDescription.Text = string.Empty;
                    txtProfileDescription.Enabled = false;
                    //ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + "Profile name already exist!" + "');", true);
                    lblProfileVal.Text = "Profile Name already exist...!";
                    lblProfileVal.ForeColor = System.Drawing.Color.Red;
                    return;
                }
                else
                {
                    btnDone.Enabled = true;
                    btnReset.Enabled = true;
                    BtnChkClear.Enabled = true;
                    btnClear.Enabled = true;
                    BtnChkDone.Enabled = true;
                    BtnChkReset.Enabled = true;
                    ddlFinancialId.Enabled = false;
                    lblProfileVal.Text = "Profile Name Available...!";
                    lblProfileVal.ForeColor = System.Drawing.Color.Green;
                    objAddProfile.AuditTrail(Session["FinID"].ToString(), Session["UserName"].ToString(), Session["UserGroup"].ToString(), "Create Profile", "Available Profile Name");
                    EnableControls();
                    //BindTreeView(objAddProfile.GetMenus());
                    //tvMainMenu1.CollapseAll();
                    tvMainMenu1.Enabled = false;
                    tvMainMenu1.Visible = true;
                    txtProfileName.ReadOnly = true;
                    chkAvailability.Enabled = false;
                    ddlMode1.SelectedIndex = 1;
                    ddlMode1.Enabled = false;
                    Flag = "M";
                    ProfileMenuAccess(Flag);

                    ddlMode2.SelectedIndex = 1;
                    ddlMode2.Enabled = false;
                    Flag = "C";
                    ProfileMenuAccess(Flag);

                    ddlMode3.SelectedIndex = 1;
                    ddlMode3.Enabled = false;
                    Flag = "D";
                    ProfileMenuAccess(Flag);

                }
                // }
                lblReason.Visible = false;
                ddlReason.Visible = false;
                txtRemarks.Visible = false;
                lblRemarks.Visible = false;
                txtProfileName.Enabled = false;
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objAddProfile.Write("AP -Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (ddlFinancialId.SelectedIndex == 0)
                {
                    lblProfileVal.Text = "Please Choose Financial Name...!";
                    lblProfileVal.ForeColor = System.Drawing.Color.Red;
                    return;
                }
                else if (ddlProfileName.SelectedIndex == 0)
                {
                    lblProfileVal.Text = "Please Choose Profile Name...!";
                    lblProfileVal.ForeColor = System.Drawing.Color.Red;
                    return;
                }


                if (ddlProfileName.SelectedValue != "--Select--")
                {
                    if (ddlMode1.SelectedValue != "")
                    {
                        if (ddlMode1.SelectedValue == "M")
                            MakerProfile = "M";
                        else if (ddlMode1.SelectedValue == "C")
                            MakerProfile = "C";
                        else if (ddlMode1.SelectedValue == "D")
                            MakerProfile = "D";
                    }
                    if (ddlMode2.SelectedValue != "")
                    {
                        if (ddlMode2.SelectedValue == "M")
                            CheckerProfile = "M";
                        else if (ddlMode2.SelectedValue == "C")
                            CheckerProfile = "C";
                        else if (ddlMode2.SelectedValue == "D")
                            CheckerProfile = "D";
                    }
                    if (ddlMode3.SelectedValue != "")
                    {
                        if (ddlMode3.SelectedValue == "M")
                            DirectProfile = "M";
                        else if (ddlMode3.SelectedValue == "C")
                            DirectProfile = "C";
                        else if (ddlMode3.SelectedValue == "D")
                            DirectProfile = "D";
                    }

                    if (chkIsSuperAdmin.Checked == true)
                        HSuperAdmin.Value = "YES";
                    else
                        HSuperAdmin.Value = "NO";

                    if ((Request.QueryString["Mode"] != "4") && (Request.QueryString["Mode"] != "5"))
                    {
                        if ((tvMainMenu1.CheckedNodes.Count <= 0) && (tvMainMenu2.CheckedNodes.Count <= 0) && (tvMainMenu3.CheckedNodes.Count <= 0))
                        {
                            //ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Please Choose a Menu for the Profile...!');", true);
                            lblProfileVal.Text = "Please Choose a Menu for the Profile...!";
                            return;
                        }
                    }

                    if (HttpContext.Current.Session["MODE"].ToString() == "M")
                        AppRejStatus = "P";
                    else if (HttpContext.Current.Session["MODE"].ToString() == "D")
                        AppRejStatus = "D";
                    if (Request.QueryString["Mode"] == "2")
                    {
                        if (HttpContext.Current.Session["MODE"].ToString() == "D")
                        {
                            AppRejStatus = "A";
                            ShowMsg(objAddProfile.ManipulateProfileConfig(ddlProfileName.SelectedValue, string.Empty, string.Empty, txtProfileDescription.Text, Session["FinID"].ToString(), "Update", tvMainMenu1, MakerProfile, tvMainMenu2, CheckerProfile, tvMainMenu3, DirectProfile, HSuperAdmin.Value, AppRejStatus, string.Empty, string.Empty));
                            objAddProfile.Write("AP:- profile Authorized", Session["LogFileName"].ToString());
                            lblProfileVal.Text = "Profile has been Authorized....";
                        }
                        else
                        {

                            AppRejStatus = "P";
                            ShowMsg(objAddProfile.ManipulateProfileConfig(ddlProfileName.SelectedValue, string.Empty, string.Empty, txtProfileDescription.Text, Session["FinID"].ToString(), "Update", tvMainMenu1, MakerProfile, tvMainMenu2, CheckerProfile, tvMainMenu3, DirectProfile, HSuperAdmin.Value, AppRejStatus, string.Empty, string.Empty));
                            objAddProfile.Write("AP:- profile Pending For Authorization....", Session["LogFileName"].ToString());
                            lblProfileVal.Text = "Profile has been Updated Successfully & waiting For Authorization....";
                        }
                    }
                    if ((Request.QueryString["Mode"] == "4") || (Request.QueryString["Mode"] == "5"))
                    {
                        AppRejStatus = "A";
                        string Msg = objAddProfile.ManuplateAutDecProfileConfig(ddlProfileName.SelectedValue, string.Empty, HSuperAdmin.Value, AppRejStatus, ddlReason.SelectedValue, txtRemarks.Text, Request.QueryString["Mode"].ToString());
                        objAddProfile.Write("AP:- profile Has been Authorized....", Session["LogFileName"].ToString());
                        // if (Session["ISSUPERADMIN"].ToString() == "YES")
                        objAddProfile.BindProfileForAuth(ddlProfileName, ddlFinancialId.SelectedValue);
                        Msg = "Profile has been Authorized Successfully...!";
                        if (Request.QueryString["Mode"] == "5")
                        {
                            lblProfileVal.Text = "Deleted Profile has been Authorized Successfully...!";
                            lblProfileVal.ForeColor = System.Drawing.Color.Green;

                        }
                        else { lblProfileVal.Text = Msg.ToString(); }
                    }
                    objAddProfile.AuditTrail(Session["FinID"].ToString(), Session["UserName"].ToString(), Session["UserGroup"].ToString(), "Create Profile", "Profile Added Successfully");
                    txtProfileName.ReadOnly = false;
                    chkAvailability.Enabled = true;
                    txtProfileName.Focus();
                    ddlProfileName.Enabled = false;
                    ddlProfileName.Enabled = false;
                    tvMainMenu1.Nodes.Clear();
                    tvMainMenu2.Nodes.Clear();
                    tvMainMenu3.Nodes.Clear();
                    tvMainMenu1.Enabled = false;
                    tvMainMenu2.Enabled = false;
                    tvMainMenu3.Enabled = false;
                    DisableControls();
                    lblReason.Visible = false;
                    ddlReason.Visible = false;
                    txtRemarks.Visible = false;
                    lblRemarks.Visible = false;
                    ddlMode1.SelectedIndex = 0;
                    ddlMode2.SelectedIndex = 0;
                    ddlMode3.SelectedIndex = 0;
                    ddlFinancialId.SelectedIndex = 0;
                    ddlProfileName.SelectedIndex = 0;
                    txtProfileDescription.Text = string.Empty;
                    txtAuthorizedate.Text = string.Empty;
                    txtCheckeruser.Text = string.Empty;
                    txtMakerdate.Text = string.Empty;
                    txtMakeruser.Text = string.Empty;
                    txtStatus.Text = string.Empty;
                }
            }
            catch (Exception Ex)
            {
                objAddProfile.Write("AP- Exception: " + Ex.Message + "", Session["LogFileName"].ToString());
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + Ex.Message.ToString() + "');", true);
            }
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (Request.QueryString["Mode"].ToString() == "1")
                {



                    if ((tvMainMenu1.CheckedNodes.Count <= 0) && (tvMainMenu2.CheckedNodes.Count <= 0) && (tvMainMenu3.CheckedNodes.Count <= 0))
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Please Choose a Menu for the Profile...!');", true);
                        return;
                    }
                    objAddProfile.Write("AP-Save Btn Click Fn Start", Session["LogFileName"].ToString());
                    string GroupId = objAddProfile.MaxOfGroupId(ddlFinancialId.SelectedValue, ScreenName);
                    //if (ddlProfileName.SelectedValue == "0")
                    //    ddlProfileName.SelectedItem.Text = "--Select--";
                    if (ddlProfileName.SelectedValue == "--Select--" || ddlProfileName.SelectedItem.Text == "--Select--")
                    {
                        if (HttpContext.Current.Session["MODE"].ToString() != "D")
                        {
                            if (Request.QueryString["Mode"].ToString() == "1" || Request.QueryString["Mode"].ToString() == "2" || Request.QueryString["Mode"].ToString() == "3")
                            {
                                AppRejStatus = "P";
                            }
                            if (HttpContext.Current.Session["MODE"].ToString() == "4")
                            {
                                AppRejStatus = "A";
                            }
                        }

                        if (HttpContext.Current.Session["MODE"].ToString() == "D")
                        {
                            if (Request.QueryString["Mode"].ToString() == "1" || Request.QueryString["Mode"].ToString() == "2" || Request.QueryString["Mode"].ToString() == "3")
                            {
                                AppRejStatus = "A";
                            }
                            if (HttpContext.Current.Session["MODE"].ToString() == "4")
                            {
                                AppRejStatus = "D";
                            }
                        }
                        if (ddlMode1.SelectedValue != "")
                        {
                            if (ddlMode1.SelectedValue == "M")
                                MakerProfile = "M";
                            else if (ddlMode1.SelectedValue == "C")
                                MakerProfile = "C";
                            else if (ddlMode1.SelectedValue == "D")
                                MakerProfile = "D";
                        }
                        if (ddlMode2.SelectedValue != "")
                        {
                            if (ddlMode2.SelectedValue == "M")
                                CheckerProfile = "M";
                            else if (ddlMode2.SelectedValue == "C")
                                CheckerProfile = "C";
                            else if (ddlMode1.SelectedValue == "D")
                                CheckerProfile = "D";
                        }
                        if (ddlMode3.SelectedValue != "")
                        {
                            if (ddlMode3.SelectedValue == "M")
                                DirectProfile = "M";
                            else if (ddlMode3.SelectedValue == "C")
                                DirectProfile = "C";
                            else if (ddlMode3.SelectedValue == "D")
                                DirectProfile = "D";
                        }

                        if (chkIsSuperAdmin.Checked == true)
                            HSuperAdmin.Value = "YES";
                        else
                            HSuperAdmin.Value = "NO";

                        message = objAddProfile.ManipulateProfileConfig(GroupId, txtProfileName.Text.ToUpper().Trim(), string.Empty, txtProfileDescription.Text, ddlFinancialId.SelectedValue.ToString(), "Insert", tvMainMenu1, MakerProfile, tvMainMenu2, CheckerProfile, tvMainMenu3, DirectProfile, HSuperAdmin.Value, AppRejStatus, string.Empty, string.Empty);

                        objAddProfile.BindProfileList(ddlProfileName, ddlFinancialId.SelectedValue, Session["UserName"].ToString(), Request.QueryString["Mode"].ToString(), Session["ISSUPERADMIN"].ToString());

                    }

                    objAddProfile.Write("AP:- profile added successfully", Session["LogFileName"].ToString());
                    objAddProfile.AuditTrail(Session["FinID"].ToString(), Session["UserName"].ToString(), Session["UserGroup"].ToString(), "Create Profile", "Profile Added Successfully");
                    if (message != "Duplicate Menu is not Allowed")
                    {
                        txtProfileName.ReadOnly = false;
                        chkAvailability.Enabled = true;
                        txtProfileName.Enabled = true;
                        ddlFinancialId.Enabled = true;
                        txtProfileDescription.Enabled = false;
                        txtProfileDescription.Text = "";
                        txtProfileName.Text = "";

                        ddlFinancialId.SelectedIndex = 0;
                        //txtProfileName.Focus();
                        tvMainMenu1.Enabled = false;
                        tvMainMenu2.Enabled = false;
                        ddlMode1.SelectedValue = "";
                        ddlMode2.SelectedValue = "";
                        ddlMode3.SelectedValue = "";
                        tvMainMenu3.Nodes.Clear();
                        tvMainMenu1.Nodes.Clear();
                        tvMainMenu2.Nodes.Clear();
                        //tvMainMenu3.Nodes.Clear();
                        lblReason.Visible = false;
                        ddlReason.Visible = false;
                        txtRemarks.Visible = false;
                        lblRemarks.Visible = false;
                        DisableControls();
                        ddlMode2.Enabled = false;
                        ddlMode1.Enabled = false;
                    }
                    DivMaker.InnerText = "Maker  Menu Configurations";
                    DivChecker.InnerText = "Checker Menu Configurations";
                    if (AppRejStatus == "A")
                    {
                        if (message == "Duplicate Menu is not Allowed")
                        {

                            lblProfileVal.Text = message;
                        }
                        else
                        {

                            lblProfileVal.Text = "Profile has been Created and Authorized";
                        }

                    }
                    else
                    {
                        if (message == "Duplicate Menu is not Allowed")
                        {

                            lblProfileVal.Text = message;
                        }
                        else
                        {
                            lblProfileVal.Text = "Profile has been Created and waiting for Authorization";
                        }
                    }


                    lblProfileVal.ForeColor = System.Drawing.Color.Green;
                    txtProfileName.Enabled = true;
                    txtProfileDescription.Text = string.Empty;
                    txtAuthorizedate.Text = string.Empty;
                    txtCheckeruser.Text = string.Empty;
                    txtMakerdate.Text = string.Empty;
                    txtMakeruser.Text = string.Empty;
                    txtStatus.Text = string.Empty;
                }

            }
            catch (Exception ex)
            {
                objAddProfile.Write("AP- Exception: " + ex.Message + "", Session["LogFileName"].ToString());
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + ex.Message.ToString() + "');", true);
            }
        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {

            if (ddlFinancialId.SelectedIndex == 0)
            {
                lblProfileVal.Text = "Please Choose Financial Name.....";
                lblProfileVal.ForeColor = System.Drawing.Color.Red;
                return;
            }

            if (ddlProfileName.SelectedIndex == 0)
            {
                lblProfileVal.Text = "Please Choose Profile Name.....";
                lblProfileVal.ForeColor = System.Drawing.Color.Red;
                return;
            }

            if ((tvMainMenu1.CheckedNodes.Count <= 0) && (tvMainMenu2.CheckedNodes.Count <= 0) && (tvMainMenu3.CheckedNodes.Count <= 0))
            {
                //ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Please Choose a Menu for the Profile...!');", true);
                lblProfileVal.Text = "Please Choose a Menu for the Profile...!";
                return;
            }
            if (objAddProfile.CheckProfileMapUser(ddlFinancialId.SelectedValue, ddlProfileName.SelectedValue, ScreenName))
            {

                if (HttpContext.Current.Session["MODE"].ToString() == "D")
                {
                    ShowMsg(objAddProfile.ManipulateProfileConfig(ddlProfileName.SelectedValue, string.Empty, string.Empty, string.Empty, Session["FinID"].ToString(), "Delete", tvMainMenu1, "", tvMainMenu2, "", tvMainMenu3, "", "", "A", "", ""));
                    lblProfileVal.Text = "Profile has been Deleted...";
                }
                else
                {
                    ShowMsg(objAddProfile.ManipulateProfileConfig(ddlProfileName.SelectedValue, string.Empty, string.Empty, string.Empty, Session["FinID"].ToString(), "Delete", tvMainMenu1, "", tvMainMenu2, "", tvMainMenu3, "", "", "P", "", ""));
                    lblProfileVal.Text = "Profile has been Deleted and Waiting for Authorization.....";
                }
            }
            else
            {
                lblProfileVal.Text = "Profile Can't be deleted, User Exists for this Profile...!";
            }
            ddlProfileName.SelectedIndex = -1;
            ddlProfileName.Enabled = false;
            txtProfileName.Focus();
            ddlFinancialId.SelectedIndex = 0;
            tvMainMenu2.Enabled = false;
            //BindTreeView(objAddProfile.GetMenus());
            tvMainMenu1.Enabled = false;
            ddlMode1.SelectedValue = "";
            ddlMode2.SelectedValue = "";
            ddlMode3.SelectedValue = "";
            txtProfileDescription.Text = "";
            tvMainMenu1.Nodes.Clear();
            tvMainMenu2.Nodes.Clear();
            tvMainMenu3.Nodes.Clear();
            DisableControls();
            txtProfileDescription.Text = string.Empty;
            txtAuthorizedate.Text = string.Empty;
            txtCheckeruser.Text = string.Empty;
            txtMakerdate.Text = string.Empty;
            txtMakeruser.Text = string.Empty;
            txtStatus.Text = string.Empty;
        }

        protected void btnCancel1_Click(object sender, EventArgs e)
        {
            Response.Redirect("Recon.aspx", false);
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {


            if (ddlFinancialId.SelectedIndex == 0)
            {
                lblProfileVal.Text = "Please Choose Financial Name...!";
                lblProfileVal.ForeColor = System.Drawing.Color.Red;
                return;
            }
            else if (ddlProfileName.SelectedIndex == 0)
            {
                lblProfileVal.Text = "Please Choose Profile Name...!";
                lblProfileVal.ForeColor = System.Drawing.Color.Red;
                return;
            }

            chkAvailability.Enabled = true;
            if (Request.QueryString["Mode"].ToString() == "1")
            {
                DisableControls();
                txtProfileName.Enabled = true;
                txtProfileName.Text = "";
                ddlFinancialId.SelectedIndex = 0;
                txtProfileDescription.Text = "";
            }
            //tvMainMenu1.Enabled = false;
            if (Request.QueryString["Mode"].ToString() == "2")
            {
                ddlProfileName.ClearSelection();
                ddlProfileName.Enabled = false;
                ddlFinancialId.SelectedIndex = 0;
                ddlProfileName.Enabled = false;
                txtProfileDescription.Text = "";
                txtProfileDescription.Enabled = false;
                tvMainMenu1.Nodes.Clear();
                tvMainMenu2.Nodes.Clear();
                ddlMode1.SelectedValue = "";
                lblProfileVal.Text = "";
                ddlMode2.Enabled = false;
                ddlMode1.Enabled = false;
                ddlMode2.SelectedValue = "";
                tvMainMenu3.Nodes.Clear();
                DisableControls();
                //BindTreeView(objAddProfile.GetMenus());
            }
            else if (Request.QueryString["Mode"].ToString() == "1" || Request.QueryString["Mode"].ToString() == "3")
            {
                ddlProfileName.ClearSelection();
                DisableControls();
                tvMainMenu1.Nodes.Clear();
                ddlFinancialId.SelectedIndex = 0;
                tvMainMenu2.Nodes.Clear();
                tvMainMenu3.Nodes.Clear();
                ddlMode2.Enabled = false;
                ddlMode1.Enabled = false;
                lblProfileVal.Text = "";
                ddlProfileName.Enabled = false;
                txtProfileDescription.Enabled = false;
                ddlMode1.SelectedValue = "";
                ddlMode2.SelectedValue = "";
                DivMaker.InnerText = "Maker/Checker Menu Configurations";
                DivChecker.InnerText = "Maker/Checker Menu Configurations";
                //BindTreeView(objAddProfile.GetMenus());
                txtProfileName.Focus();
                if (Request.QueryString["Mode"].ToString() == "3")
                {
                    btnDone.Visible = false;
                    btnReset.Visible = false;
                    btnClear.Visible = false;
                }
            }
            if ((Request.QueryString["Mode"].ToString() == "4") || (Request.QueryString["Mode"].ToString() == "5"))
            {
                if (ddlReason.SelectedValue == "0" && txtRemarks.Text == "")
                {
                    lblReason.Visible = true;
                    lblRemarks.Visible = true;
                    ddlReason.Visible = true;
                    txtRemarks.Visible = true;
                    lblProfileVal.Text = "Please Select Reason or Enter Remarks to De-Authorize this Profile...!";
                    lblProfileVal.ForeColor = System.Drawing.Color.Red;
                    return;
                }
                else
                {
                    if (chkIsSuperAdmin.Checked == true)
                        HSuperAdmin.Value = "YES";
                    else
                        HSuperAdmin.Value = "NO";
                    AppRejStatus = "R";
                    ddlFinancialId.Enabled = false;
                    ddlProfileName.Enabled = false;
                    string Msg = objAddProfile.ManuplateAutDecProfileConfig(ddlProfileName.SelectedValue, txtProfileName.Text.ToUpper(), HSuperAdmin.Value, AppRejStatus, ddlReason.SelectedValue, txtRemarks.Text, Request.QueryString["Mode"].ToString());
                    objAddProfile.BindProfileForAuth(ddlProfileName, ddlFinancialId.SelectedValue);
                    lblProfileVal.Text = "Profile has been De-Authorized Successfully...!";
                    lblProfileVal.ForeColor = System.Drawing.Color.Green;
                    txtProfileName.ReadOnly = false;
                    chkAvailability.Enabled = true;
                    txtProfileName.Focus();
                    ddlProfileName.Enabled = false;
                    ddlProfileName.Enabled = false;
                    tvMainMenu1.Nodes.Clear();
                    tvMainMenu2.Nodes.Clear();
                    tvMainMenu3.Nodes.Clear();
                    tvMainMenu1.Enabled = false;
                    tvMainMenu2.Enabled = false;
                    tvMainMenu3.Enabled = false;
                    DisableControls();
                    lblReason.Visible = false;
                    ddlReason.SelectedIndex = 0;
                    ddlReason.Visible = false;
                    txtRemarks.Visible = false;
                    lblRemarks.Visible = false;
                    ddlMode1.SelectedIndex = 0;
                    ddlMode2.SelectedIndex = 0;
                    ddlMode3.SelectedIndex = 0;
                    ddlFinancialId.Enabled = true;
                    ddlFinancialId.SelectedIndex = 0;
                    txtProfileDescription.Text = string.Empty;
                    txtAuthorizedate.Text = string.Empty;
                    txtCheckeruser.Text = string.Empty;
                    txtMakerdate.Text = string.Empty;
                    txtMakeruser.Text = string.Empty;
                    txtStatus.Text = string.Empty;
                    Clear();
                }
            }
            btnSave.Enabled = true;
        }
        void EnableControls()
        {
            txtProfileDescription.Enabled = true;
            chkAvailability.Enabled = true;
            txtProfileName.Enabled = true;
            btnSave.Enabled = true;
        }
        void DisableControls()
        {
            if (Session["MODE"].ToString() != "C")
            {
                ddlFinancialId.SelectedIndex = 0;
                ddlMode1.Enabled = false;
                ddlMode2.Enabled = false;
                txtProfileName.Text = string.Empty;
                tvMainMenu1 = null;
                tvMainMenu2 = null;
                tvMainMenu3 = null;
                txtProfileDescription.Text = string.Empty;
                txtProfileDescription.Enabled = false;
                btnSave.Enabled = false;
                txtProfileName.Enabled = false;
            }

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
                node.SelectAction = TreeNodeSelectAction.SelectExpand;
            }
        }
        private void BindTreeView(DataTable dt, String Flag, string usermode)
        {
            try
            {


                if (Request.QueryString["Mode"].ToString() == "1")
                {
                    DataRow[] Rows = dt.Select("MENU_PID IS NULL");
                    for (int i = 0; i < Rows.Length; i++)
                    {
                        TreeNode root = new TreeNode(Rows[i]["MENU_NAME"].ToString(), Rows[i]["MENU_ID"].ToString());
                        root.SelectAction = TreeNodeSelectAction.Expand;
                        CreateNode(root, dt);
                        //if (ddlMode1.SelectedValue != "" && ddlMode2.SelectedValue == "" && ddlMode3.SelectedValue == "")
                        //{

                        if (Flag == "M") tvMainMenu1.Nodes.Add(root);
                        if (Flag == "C") tvMainMenu2.Nodes.Add(root);
                        if (Flag == "D") tvMainMenu3.Nodes.Add(root);
                        Session["BIND_MENU_DATATABLE1"] = dt;
                        //}
                    }
                }

                else
                {

                    DataRow[] Rows = dt.Select("MENU_PID IS NULL");

                    if (ddlProfileName.SelectedValue != "0")
                    {


                        if (usermode == "M")
                        {

                            for (int i = 0; i < Rows.Length; i++)
                            {
                                TreeNode root = new TreeNode(Rows[i]["MENU_NAME"].ToString(), Rows[i]["MENU_ID"].ToString());
                                root.SelectAction = TreeNodeSelectAction.Expand;
                                CreateNode(root, dt);
                                tvMainMenu1.Nodes.Add(root);
                                Session["BIND_MENU_DATATABLE1"] = dt;
                            }
                        }
                        else if (usermode == "C")
                        {
                            for (int j = 0; j < Rows.Length; j++)
                            {
                                TreeNode root = new TreeNode(Rows[j]["MENU_NAME"].ToString(), Rows[j]["MENU_ID"].ToString());
                                root.SelectAction = TreeNodeSelectAction.Expand;
                                CreateNode(root, dt);
                                tvMainMenu2.Nodes.Add(root);
                                Session["BIND_MENU_DATATABLE2"] = dt;
                            }
                        }
                        else if (usermode == "D")
                        {
                            for (int k = 0; k < Rows.Length; k++)
                            {
                                TreeNode root = new TreeNode(Rows[k]["MENU_NAME"].ToString(), Rows[k]["MENU_ID"].ToString());
                                root.SelectAction = TreeNodeSelectAction.Expand;
                                CreateNode(root, dt);
                                tvMainMenu3.Nodes.Add(root);
                                Session["BIND_MENU_DATATABLE3"] = dt;
                            }
                        }
                    }

                }

            }
            catch (Exception Ex) { throw Ex; }
        }
        private void BindTreeViewForSuperAdmin(DataTable dt)
        {
            try
            {
                DataRow[] Rows = dt.Select("MENU_PID IS NULL");
                if (ddlMode1.SelectedValue != "0" && Flag == "M")
                {
                    for (int i = 0; i < Rows.Length; i++)
                    {
                        TreeNode root = new TreeNode(Rows[i]["MENU_NAME"].ToString(), Rows[i]["MENU_ID"].ToString());
                        root.SelectAction = TreeNodeSelectAction.Expand;
                        CreateNode(root, dt);
                        tvMainMenu1.Nodes.Add(root);
                    }
                }
                if (ddlMode2.SelectedValue != "0" && Flag == "C")
                {
                    for (int j = 0; j < Rows.Length; j++)
                    {
                        TreeNode root = new TreeNode(Rows[j]["MENU_NAME"].ToString(), Rows[j]["MENU_ID"].ToString());
                        root.SelectAction = TreeNodeSelectAction.Expand;
                        CreateNode(root, dt);
                        tvMainMenu2.Nodes.Add(root);
                        Session["BIND_MENU_PROFILETABLE2"] = dt;
                    }
                }
                if (ddlMode3.SelectedValue != "0" && Flag == "D")
                {
                    for (int k = 0; k < Rows.Length; k++)
                    {
                        TreeNode root = new TreeNode(Rows[k]["MENU_NAME"].ToString(), Rows[k]["MENU_ID"].ToString());
                        root.SelectAction = TreeNodeSelectAction.Expand;
                        CreateNode(root, dt);
                        tvMainMenu3.Nodes.Add(root);
                        Session["BIND_MENU_PROFILETABLE3"] = dt;
                    }
                }
                if (chkIsSuperAdmin.Checked == true)
                {
                    for (int i = 0; i < Rows.Length; i++)
                    {
                        TreeNode root = new TreeNode(Rows[i]["MENU_NAME"].ToString(), Rows[i]["MENU_ID"].ToString());
                        root.SelectAction = TreeNodeSelectAction.Expand;
                        CreateNode(root, dt);
                        tvMainMenu1.Nodes.Add(root);
                    }
                    for (int j = 0; j < Rows.Length; j++)
                    {
                        TreeNode root = new TreeNode(Rows[j]["MENU_NAME"].ToString(), Rows[j]["MENU_ID"].ToString());
                        root.SelectAction = TreeNodeSelectAction.Expand;
                        CreateNode(root, dt);
                        tvMainMenu2.Nodes.Add(root);
                    }
                }
            }
            catch (Exception Ex) { throw Ex; }
        }
        private void BindTreeViewForSuperAdminUpdate(DataTable dt)
        {
            try
            {
                DataRow[] Rows = dt.Select("MENU_PID IS NULL");
                if (ddlMode1.SelectedValue != "0" || UpdateFlag != "")
                {
                    for (int i = 0; i < Rows.Length; i++)
                    {
                        TreeNode root = new TreeNode(Rows[i]["MENU_NAME"].ToString(), Rows[i]["MENU_ID"].ToString());
                        root.SelectAction = TreeNodeSelectAction.Expand;
                        CreateNode(root, dt);
                        tvMainMenu1.Nodes.Add(root);
                    }
                }
                if (ddlMode2.SelectedValue != "0" || UpdateFlag2 != "")
                {
                    for (int j = 0; j < Rows.Length; j++)
                    {
                        TreeNode root = new TreeNode(Rows[j]["MENU_NAME"].ToString(), Rows[j]["MENU_ID"].ToString());
                        root.SelectAction = TreeNodeSelectAction.Expand;
                        CreateNode(root, dt);
                        tvMainMenu2.Nodes.Add(root);
                        Session["BIND_MENU_DATATABLE2"] = dt;
                    }
                }
                if (ddlMode3.SelectedValue != "0" || UpdateFlag3 != "")
                {
                    for (int k = 0; k < Rows.Length; k++)
                    {
                        TreeNode root = new TreeNode(Rows[k]["MENU_NAME"].ToString(), Rows[k]["MENU_ID"].ToString());
                        root.SelectAction = TreeNodeSelectAction.Expand;
                        CreateNode(root, dt);
                        tvMainMenu3.Nodes.Add(root);
                        Session["BIND_MENU_DATATABLE3"] = dt;
                    }
                }
                if (chkIsSuperAdmin.Checked == true)
                {
                    for (int i = 0; i < Rows.Length; i++)
                    {
                        TreeNode root = new TreeNode(Rows[i]["MENU_NAME"].ToString(), Rows[i]["MENU_ID"].ToString());
                        root.SelectAction = TreeNodeSelectAction.Expand;
                        CreateNode(root, dt);
                        tvMainMenu1.Nodes.Add(root);
                    }
                    for (int j = 0; j < Rows.Length; j++)
                    {
                        TreeNode root = new TreeNode(Rows[j]["MENU_NAME"].ToString(), Rows[j]["MENU_ID"].ToString());
                        root.SelectAction = TreeNodeSelectAction.Expand;
                        CreateNode(root, dt);
                        tvMainMenu2.Nodes.Add(root);
                    }
                }
            }
            catch (Exception Ex) { throw Ex; }
        }
        protected void ddlProfileName_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            ddlProfileName.Enabled = true;
            ddlMode1.SelectedIndex = 0;
            ddlMode2.SelectedIndex = 0;
            ddlMode3.SelectedIndex = 0;
            tvMainMenu1.Nodes.Clear();
            tvMainMenu2.Nodes.Clear();
            tvMainMenu3.Nodes.Clear();
            txtProfileDescription.Text = string.Empty;
            txtMakeruser.Text = string.Empty;
            txtMakerdate.Text = string.Empty;
            txtCheckeruser.Text = string.Empty;
            txtAuthorizedate.Text = string.Empty;
            txtStatus.Text = string.Empty;
            txtDeleteStatus.Text = string.Empty;
            if (ddlProfileName.SelectedIndex != 0)
            {

                DataTable dt = objAddProfile.GetGroupDetails(ddlFinancialId.SelectedValue, ddlProfileName.SelectedValue, ScreenName);

                if (dt.Rows.Count > 0)
                {
                    //if (dt.Rows[0][5].ToString() == "YES")
                    //{
                    //    chkIsSuperAdmin.Checked = true;
                    //}


                    txtMakeruser.Text = dt.Rows[0][7].ToString();
                    txtMakerdate.Text = dt.Rows[0][9].ToString();
                    txtCheckeruser.Text = dt.Rows[0][8].ToString();
                    txtAuthorizedate.Text = dt.Rows[0][10].ToString();
                    txtStatus.Text = string.Empty;
                    if (dt.Rows[0][6].ToString() == "A") { txtStatus.Text = "Authorized"; }
                    else if (dt.Rows[0][6].ToString() == "R") { txtStatus.Text = "Rejected"; }
                    else if (dt.Rows[0][6].ToString() == "G") { txtStatus.Text = "Deleted"; }
                    else { txtStatus.Text = "Waiting for Authorization"; }
                    if (dt.Rows[0][13].ToString() == "0") { txtDeleteStatus.Text = "Profile Waiting for Delete Autorization"; }
                    else if (dt.Rows[0][13].ToString() == "2") { txtDeleteStatus.Text = "Deleted"; }
                    else { txtDeleteStatus.Text = ""; }

                    txtProfileDescription.Text = dt.Rows[0][1].ToString();
                    if (dt.Rows[0][2].ToString() != "")
                        ddlMode1.SelectedValue = dt.Rows[0][2].ToString();
                    else
                        ddlMode1.SelectedValue = "";
                    if (dt.Rows[0][3].ToString() != "")
                        ddlMode2.SelectedValue = dt.Rows[0][3].ToString();
                    else
                        ddlMode2.SelectedValue = "";
                    if (dt.Rows[0][4].ToString() != "")
                        ddlMode3.SelectedValue = dt.Rows[0][4].ToString();
                    else
                        ddlMode3.SelectedValue = "";

                    txtProfileDescription.Text = dt.Rows[0][1].ToString();
                    if (dt.Rows[0][2].ToString() != "")
                        ddlMode1.SelectedValue = dt.Rows[0][2].ToString();
                    else
                        ddlMode1.SelectedValue = "";




                    if (ddlMode1.SelectedValue != "")
                    {
                        if (ddlMode1.SelectedValue == "M")
                        {
                            UpdateFlag = "M";
                            DivMaker.InnerText = "Menu Configuration List for Maker Profile";
                        }
                        else if (ddlMode1.SelectedValue == "D")
                        {
                            UpdateFlag = "D";
                            DivMaker.InnerText = "Menu Configuration List for Direct Profile";
                        }
                    }
                    if (ddlMode2.SelectedValue != "")
                    {
                        if (ddlMode2.SelectedValue == "C")
                        {
                            UpdateFlag2 = "C";
                            DivChecker.InnerText = "Menu Configuration List for Checker Profile";
                        }
                    }
                    if (ddlMode3.SelectedValue != "")
                    {
                        if (ddlMode3.SelectedValue == "M")
                            UpdateFlag3 = "M";
                        else if (ddlMode3.SelectedValue == "C")
                            UpdateFlag3 = "C";
                        else if (ddlMode3.SelectedValue == "D")
                            UpdateFlag3 = "D";
                    }
                    if (chkIsSuperAdmin.Checked == true)
                    {
                        BindTreeViewForSuperAdmin(objAddProfile.GetMenusForSuperAdmin());
                        if (ddlMode1.SelectedValue != "")
                            CheckTreeView1(objAddProfile.GetMenusForSuperAdmin());
                        else
                            tvMainMenu1.Nodes.Clear();
                        if (ddlMode2.SelectedValue != "")
                            CheckTreeView2(objAddProfile.GetMenusForSuperAdmin());
                        else
                            tvMainMenu2.Nodes.Clear();
                        if (ddlMode3.SelectedValue != "")
                            CheckTreeView3(objAddProfile.GetMenusForSuperAdmin());
                        else
                            tvMainMenu3.Nodes.Clear();
                    }
                    else
                    {
                        DataTable dtusermode = new DataTable();
                        Usermode = "";
                        dtusermode = objAddProfile.GetMenumode(ddlFinancialId.SelectedValue, ddlProfileName.SelectedValue, ScreenName);
                        Usermode = dtusermode.Rows[0]["USER_MODE"].ToString();
                        BindTreeView(objAddProfile.GetMenus1(), "", Usermode);
                        tvMainMenu1.Enabled = false;
                        tvMainMenu2.Enabled = false;
                        tvMainMenu3.Enabled = false;
                        if (Usermode == "M")
                        {
                            tvMainMenu1.Enabled = true;
                            if (ddlMode1.SelectedValue != "")
                            {
                                if (ddlMode1.SelectedValue == "M")
                                {
                                    DataTable dt1 = new DataTable();

                                    dt1 = objAddProfile.GetMenuDescrpitons(ddlFinancialId.SelectedValue, ddlProfileName.SelectedValue, UpdateFlag, ScreenName, Request.QueryString["Mode"].ToString());
                                    if (dt1.Rows.Count > 0)
                                    {
                                        CheckTreeView1(dt1);
                                    }
                                    else
                                    {
                                        if (Request.QueryString["Mode"].ToString() != "2")
                                        {

                                            tvMainMenu1.Nodes.Clear();
                                        }
                                    }
                                }
                            }
                            else { tvMainMenu1.Nodes.Clear(); }

                        }
                        else if (Usermode == "C")
                        {
                            tvMainMenu2.Enabled = true;
                            if (ddlMode2.SelectedValue != "")
                            {

                                if (ddlMode2.SelectedValue == "C")
                                {
                                    DataTable dt2 = new DataTable();

                                    dt2 = objAddProfile.GetMenuDescrpitons(ddlFinancialId.SelectedValue, ddlProfileName.SelectedValue, UpdateFlag2, ScreenName, Request.QueryString["Mode"].ToString());
                                    if (dt2.Rows.Count > 0) CheckTreeView2(dt2);
                                    else
                                    {
                                        if (Request.QueryString["Mode"].ToString() != "2")
                                        {
                                            tvMainMenu2.Nodes.Clear();
                                        }
                                    }
                                }
                            }
                            else { tvMainMenu2.Nodes.Clear(); }
                        }

                        else if (Usermode == "D")
                        {
                            tvMainMenu3.Enabled = true;
                            if (ddlMode3.SelectedValue != "")
                            {
                                if (ddlMode3.SelectedValue == "D")
                                {
                                    DataTable dt3 = new DataTable();

                                    dt3 = objAddProfile.GetMenuDescrpitons(ddlFinancialId.SelectedValue, ddlProfileName.SelectedValue, UpdateFlag3, ScreenName, Request.QueryString["Mode"].ToString());
                                    if (dt3.Rows.Count > 0) CheckTreeView3(dt3);
                                    else
                                    {
                                        if (Request.QueryString["Mode"].ToString() != "2")
                                        {
                                            tvMainMenu3.Nodes.Clear();
                                        }
                                    }
                                }
                            }
                            else { tvMainMenu3.Nodes.Clear(); }

                        }
                    }
                    EnableControls();
                    tvMainMenu1.Enabled = false;
                    tvMainMenu2.Enabled = false;
                    tvMainMenu3.Enabled = false;
                    if (Usermode == "M")
                    {
                        tvMainMenu1.Enabled = true;
                    }
                    else if (Usermode == "C")
                    {
                        tvMainMenu2.Enabled = true;
                    }
                    else if (Usermode == "D")
                    {
                        tvMainMenu3.Enabled = true;
                    }



                }
                // CheckTreeView1(objAddProfile.GetMenusinGroup(ddlFinancialId.SelectedValue, ddlProfileName.SelectedValue, ScreenName));
                if (Request.QueryString["Mode"].ToString() == "3")
                {
                    tvMainMenu1.Enabled = false;
                    tvMainMenu2.Enabled = false;
                    tvMainMenu3.Enabled = false;
                    btnDone.Visible = false;
                    ddlMode1.Enabled = false;
                    ddlMode2.Enabled = false;
                    ddlMode3.Enabled = false;
                    txtProfileDescription.Enabled = false;
                    btnReset.Visible = false;
                    btnClear.Visible = false;
                }
                if (Request.QueryString["Mode"].ToString() == "2")
                {

                    tvMainMenu1.Enabled = true;
                    tvMainMenu2.Enabled = true;
                    tvMainMenu3.Enabled = true;
                }
                if (Request.QueryString["Mode"].ToString() == "4")
                {
                    lblProfileVal.Text = "Profile Pending For Authorization....";
                    ddlMode1.Enabled = false;
                    ddlMode2.Enabled = false;
                    ddlMode3.Enabled = false;
                    txtProfileDescription.Enabled = false;
                    tvMainMenu3.Enabled = false;
                    tvMainMenu2.Enabled = false;
                    tvMainMenu1.Enabled = false;

                    tvMainMenu1.ExpandAll();
                    tvMainMenu2.ExpandAll();
                    tvMainMenu3.ExpandAll();
                    //tvMainMenu.ExpandAll();
                    //tvSubMenu.ExpandAll();
                    //tvDirectMenu.ExpandAll();
                    
                    //tvMainMenu1.Nodes[0].Expand();
                    //tvMainMenu1.Nodes[1].Expand();
                    //tvMainMenu1.Nodes[2].Expand();
                    //tvMainMenu1.Nodes[3].Expand();
                    //tvMainMenu1.Nodes[4].Expand();
                    //tvMainMenu1.Nodes[5].Expand();

                    //tvMainMenu2.Nodes[0].Expand();
                    //tvMainMenu2.Nodes[1].Expand();
                    //tvMainMenu2.Nodes[2].Expand();
                    //tvMainMenu2.Nodes[3].Expand();
                    //tvMainMenu2.Nodes[4].Expand();
                    //tvMainMenu2.Nodes[5].Expand();

                    //tvMainMenu3.Nodes[0].Expand();
                    //tvMainMenu3.Nodes[1].Expand();
                    //tvMainMenu3.Nodes[2].Expand();
                    //tvMainMenu3.Nodes[3].Expand();
                    //tvMainMenu3.Nodes[4].Expand();
                    //tvMainMenu3.Nodes[5].Expand();
                }
                if (Request.QueryString["Mode"].ToString() == "5")
                {
                    lblProfileVal.Text = "Delete Profile Pending For Authorization....";
                    ddlMode1.Enabled = false;
                    ddlMode2.Enabled = false;
                    ddlMode3.Enabled = false;
                    lblProfileDescription.Enabled = false;
                    txtProfileDescription.Enabled = false;
                    tvMainMenu3.Enabled = false;
                    tvMainMenu2.Enabled = false;
                    tvMainMenu1.Enabled = false;
                }
                if (Request.QueryString["Mode"].ToString() == "6")
                {
                    lblProfileVal.Text = "View Profile....";
                    ddlMode1.Enabled = false;
                    ddlMode2.Enabled = false;
                    ddlMode3.Enabled = false;
                    lblProfileDescription.Enabled = false;
                    txtProfileDescription.Enabled = false;
                    tvMainMenu3.Enabled = false;
                    tvMainMenu2.Enabled = false;
                    tvMainMenu1.Enabled = false;
                    txtMakeruser.Enabled = false;
                    txtMakerdate.Enabled = false;
                    txtCheckeruser.Enabled = false;
                    txtAuthorizedate.Enabled = false;
                    txtStatus.Enabled = false;
                }
            }
            lblProfileVal.Text = string.Empty;
        }

        private void BindProfileChangeIndex(DropDownList ddlProfile, string RecFlag)
        {
            DataTable dt = objAddProfile.GetGroupDetails(ddlFinancialId.SelectedValue, ddlProfileName.SelectedValue, ScreenName);

            if (dt.Rows.Count > 0)
            {

                txtProfileDescription.Text = dt.Rows[0][1].ToString();

                if (dt.Rows[0][3].ToString() != "")
                    ddlMode2.SelectedValue = dt.Rows[0][3].ToString();
                else
                    ddlMode2.SelectedValue = "";


                EnableControls();
            }
        }

        private void CheckTreeView1(DataTable dt)
        {
            DataTable dt1 = new DataTable();

            if (dt.Columns.Contains("Menu_id") == true)
            {
                foreach (TreeNode node in tvMainMenu1.Nodes)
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
        }
        private void CheckTreeView2(DataTable dt)
        {
            DataTable dt1 = new DataTable();
            if (dt.Columns.Contains("Menu_id") == true)
            {
                foreach (TreeNode node in tvMainMenu2.Nodes)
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
        }
        private void CheckTreeView3(DataTable dt)
        {
            DataTable dt1 = new DataTable();
            if (dt.Columns.Contains("Menu_id") == true)
            {
                foreach (TreeNode node in tvMainMenu3.Nodes)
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
        }
        protected void ddlFinancialId_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlProfileName.Enabled = true;
            tvMainMenu1.Nodes.Clear();
            tvMainMenu2.Nodes.Clear();
            tvMainMenu3.Nodes.Clear();
            ddlMode1.Enabled = false;
            lblProfileVal.Text = string.Empty;
            ddlProfileName.SelectedItem.Text = "--Select--";
            ddlMode1.SelectedIndex = 0;
            ddlMode2.SelectedIndex = 0;
            ddlMode3.SelectedIndex = 0;
            txtProfileDescription.Text = string.Empty;
            txtMakeruser.Text = string.Empty;
            txtMakerdate.Text = string.Empty;
            txtCheckeruser.Text = string.Empty;
            txtAuthorizedate.Text = string.Empty;
            txtStatus.Text = string.Empty;

            // BindTreeView(objAddProfile.GetMenus());
            //Profile Name Disble By Rajesh on 24-0-2015
            if (ddlFinancialId.SelectedIndex == 0)
            {
                ddlProfileName.Enabled = false;
                txtProfileName.Text = string.Empty;
                txtProfileName.Enabled = false;
            }
            else
            {
                ddlProfileName.Enabled = true;
                if (Request.QueryString["Mode"].ToString() == "1")
                {
                    txtProfileName.Enabled = true;
                }
                else { txtProfileName.Enabled = false; }
                objAddProfile.BindProfileList(ddlProfileName, ddlFinancialId.SelectedValue, Session["UserName"].ToString(), Request.QueryString["Mode"].ToString(), Session["ISSUPERADMIN"].ToString());
                ddlProfileName.ClearSelection();
                tvMainMenu1.Enabled = false;
                tvMainMenu2.Enabled = false;
                txtProfileDescription.Enabled = false;
                txtProfileDescription.Text = "";
                ddlMode1.SelectedValue = "";
                ddlMode2.SelectedValue = "";
                ddlMode3.SelectedValue = "";
                txtProfileName.ReadOnly = false;
                chkIsSuperAdmin.Checked = false;
                chkAvailability.Enabled = true;
                txtProfileDescription.Text = string.Empty;


                //if (Request.QueryString["Mode"].ToString() == "4" && Session["MODE"].ToString() != "D")
                //    objAddProfile.BindProfilePendingForAuth(ddlProfileName, ddlFinancialId.SelectedValue, "2");

                //if (Session["MODE"].ToString() == "M" && Request.QueryString["Mode"].ToString() == "4")
                //    objAddProfile.BindProfilePendingForAuth(ddlProfileName, ddlFinancialId.SelectedValue, "1");
                //if(Session["ISSUPERADMIN"].ToString()=="YES")
                //    objAddProfile.BindProfilePendingForAuth(ddlProfileName, ddlFinancialId.SelectedValue, "1");
                if (Request.QueryString["Mode"].ToString() == "4")
                {
                    ddlMode1.Enabled = false;
                    ddlProfileName.Enabled = true;
                }
            }
        }
        private void ShowMsg(string Msg)
        {
            //ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
        }

        private void ProfileMenuAccess(string Flag)
        {
            if (Flag == "M")
            {
                tvMainMenu1.Nodes.Clear();
                tvMainMenu1.Enabled = true;
                tvMainMenu1.Visible = true;
                BindTreeView(objAddProfile.ShowAllMenusSuperAdmins(Flag), Flag, Usermode);
                //DivMaker.InnerText = "Menu Configuration List for Maker User";
            }
            if (Flag == "C")
            {
                tvMainMenu2.Nodes.Clear();
                tvMainMenu2.Enabled = true;
                tvMainMenu2.Visible = true;
                BindTreeView(objAddProfile.ShowAllMenusSuperAdmins(Flag), Flag, Usermode);
                //DivMaker.InnerText = "Menu Configuration List for Checker User";
            }
            if (Flag == "D")
            {
                tvMainMenu3.Nodes.Clear();
                tvMainMenu3.Enabled = true;
                tvMainMenu3.Visible = true;
                BindTreeView(objAddProfile.ShowAllMenusSuperAdmins(Flag), Flag, Usermode);
                //DivMaker.InnerText = "Menu Configuration List for Direct User";
            }

        }

        protected void ddlMode1_SelectedIndexChanged(object sender, EventArgs e)
        {
            Flag = "M";
            ProfileMenuAccess(Flag);
        }
        protected void ddlMode2_SelectedIndexChanged(object sender, EventArgs e)
        {
            Flag = "C";
            ProfileMenuAccess(Flag);
        }
        protected void ddlMode3_SelectedIndexChanged(object sender, EventArgs e)
        {
            Flag = "D";
            ProfileMenuAccess(Flag);
        }
        protected void chkIsSuperAdmin_CheckedChanged(Object sender, EventArgs e)
        {
            if (chkIsSuperAdmin.Checked == true)
            {
                if (!objAddProfile.CheckProfileName(ddlFinancialId.SelectedValue, txtProfileName.Text.ToUpper(), ScreenName))
                {
                    objAddProfile.AuditTrail(Session["FinID"].ToString(), Session["UserName"].ToString(), Session["UserGroup"].ToString(), "Create Profile", "Unavailable Profile Name");
                    DisableControls();
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + "Profile name already exist!" + "');", true);
                    return;
                }
                else
                {
                    objAddProfile.AuditTrail(Session["FinID"].ToString(), Session["UserName"].ToString(), Session["UserGroup"].ToString(), "Create Profile", "Available Profile Name");
                    EnableControls();
                    BindTreeViewForSuperAdmin(objAddProfile.GetMenusForSuperAdmin());
                    tvMainMenu1.CollapseAll();
                    tvMainMenu1.Enabled = false;
                    tvMainMenu2.Enabled = false;
                    tvMainMenu3.Enabled = false;
                    tvMainMenu1.Visible = true;
                    tvMainMenu2.Visible = true;
                    tvMainMenu3.Visible = true;
                    txtProfileName.ReadOnly = true;
                    ddlMode2.Enabled = false;
                }
            }

        }
        protected void tvMainMenu1_SelectedNodeChanged(Object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add(tvMainMenu1.SelectedNode.Value.ToString());
            Session["SelectedNode"] = dt;
        }
        protected void btnDone_Click(object sender, EventArgs e)
        {
            try
            {
                if (ddlMode1.SelectedValue == "M" || ddlMode1.SelectedValue == "D")
                {
                    if (tvMainMenu1.CheckedNodes.Count == 0)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('Menus not selected for Checker Privilege, Are you sure want to continue...!'" + ddlMode2.SelectedItem.Text + "');", true);
                    }

                    if (ddlMode1.SelectedValue != "")
                    {
                        //tvMainMenu1.ExpandAll();
                        tvMainMenu1.Enabled = false;
                        ddlMode1.Enabled = false;
                        ddlMode2.Enabled = false;
                        ddlMode2.SelectedIndex = 1;
                        tvMainMenu2.Nodes.Clear();
                        tvMainMenu3.Nodes.Clear();
                        DataTable dtbl = new DataTable();
                        Session["Temp_DataTable"] = null;
                        Session["CheckedNodes"] = null;
                        AddColumnsDT(dtbl);
                        if ((DataTable)Session["Temp_DataTable"] != null)
                        {
                            foreach (TreeNode tNode in tvMainMenu1.CheckedNodes)
                            {
                                string TVALUE = tNode.Value;
                                dtbl.Rows.Add(TVALUE);
                            }
                        }
                        Session["Temp_DataTable"] = dtbl;
                        Flag = "C";
                        ProfileMenuAccess("C");
                    }
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }
        protected void btnReset_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dtbl = new DataTable();
                Session["Temp_DataTable"] = null;
                AddColumnsDT(dtbl);
                if ((DataTable)Session["Temp_DataTable"] != null)
                {
                    foreach (TreeNode tNode in tvMainMenu2.CheckedNodes)
                    {
                        string TVALUE = tNode.Value;
                        dtbl.Rows.Add(TVALUE);
                    }
                }
                Session["Temp_DataTable"] = dtbl;
                if (Request.QueryString["Mode"].ToString() == "2")
                {
                    Flag = "M";
                    ProfileMenuAccess("M");
                    if (ddlMode1.SelectedValue != "")
                    {

                        if (ddlMode1.SelectedValue == "M")
                        {
                            DataTable dt2 = new DataTable();
                            dt2 = objAddProfile.GetMenuDescrpitons(ddlFinancialId.SelectedValue, ddlProfileName.SelectedValue, "M", ScreenName, Request.QueryString["Mode"].ToString());
                            if (dt2.Rows.Count > 0) CheckTreeView1(dt2);
                            else tvMainMenu1.Nodes.Clear();
                        }
                    }
                    else { tvMainMenu1.Nodes.Clear(); }
                }
                if (tvMainMenu1.Nodes != null)
                {
                    //tvMainMenu1.ExpandAll();
                    tvMainMenu1.Enabled = true;
                    ddlMode2.SelectedValue = "";
                    if (tvMainMenu2.Nodes != null)
                    {
                        tvMainMenu2.Nodes.Clear();
                        ddlMode2.Enabled = false;
                        ddlMode2.SelectedValue = "";
                    }
                    if (tvMainMenu3.Nodes != null)
                    {
                        tvMainMenu3.Nodes.Clear();
                        ddlMode3.Enabled = false;
                        ddlMode3.SelectedValue = "";
                    }
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }
        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                tvMainMenu2.Nodes.Clear();
                tvMainMenu3.Nodes.Clear();
                ddlMode2.Enabled = false;
                ddlMode3.Enabled = false;
                ddlMode2.SelectedIndex = 0;
                ddlMode3.SelectedIndex = 0;
                if (tvMainMenu1.Nodes != null)
                {
                    foreach (TreeNode tvn in tvMainMenu1.Nodes)
                    {
                        tvn.Checked = false;
                    }
                    foreach (TreeNode tvNode in tvMainMenu1.Nodes)
                    {
                        CheckChildren(tvNode, false);
                    }
                }
                tvMainMenu1.Enabled = true;
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }
        private void CheckChildren(TreeNode rootNode, bool isChecked)
        {
            foreach (TreeNode node in rootNode.ChildNodes)
            {
                CheckChildren(node, isChecked);
                node.Checked = isChecked;
            }
        }

        //Added For Checker Menu
        protected void BtnChkDone_Click(object sender, EventArgs e)
        {
            try
            {
                if (ddlMode2.SelectedValue == "M" || ddlMode2.SelectedValue == "D" || ddlMode2.SelectedValue == "C")
                {
                    if (tvMainMenu2.CheckedNodes.Count == 0)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('Menus not selected for Checker Privilege, Are you sure want to continue...!'" + ddlMode2.SelectedItem.Text + "');", true);
                    }

                    if (ddlMode2.SelectedValue != "")
                    {
                        //tvMainMenu2.ExpandAll();
                        tvMainMenu2.Enabled = false;
                        ddlMode2.Enabled = false;
                        ddlMode3.Enabled = false;
                        ddlMode3.SelectedIndex = 1;
                        tvMainMenu3.Nodes.Clear();
                        DataTable dtbl = new DataTable();
                        DataTable dtb2 = new DataTable();

                        Session["Temp_DataTable"] = null;
                        AddColumnsDT(dtbl);
                        if ((DataTable)Session["Temp_DataTable"] != null)
                        {
                            foreach (TreeNode tNode in tvMainMenu2.CheckedNodes)
                            {
                                string TVALUE = tNode.Value;
                                dtbl.Rows.Add(TVALUE);
                            }
                        }
                        Session["CheckedNodes"] = null;
                        AddColumnsDTChecked(dtb2);
                        if ((DataTable)Session["CheckedNodes"] != null)
                        {
                            foreach (TreeNode tNode in tvMainMenu1.CheckedNodes)
                            {
                                string TVALUE = tNode.Value;
                                dtb2.Rows.Add(TVALUE);
                            }
                        }
                        Session["CheckedNodes"] = dtb2;
                        Flag = "D";
                        ProfileMenuAccess("D");
                    }
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }
        protected void BtnChkReset_Click(object sender, EventArgs e)
        {
            try
            {

                //tvMainMenu1.ExpandAll();
                tvMainMenu1.Enabled = false;
                ddlMode1.Enabled = false;
                ddlMode2.Enabled = false;
                ddlMode2.SelectedIndex = 1;
                tvMainMenu2.Enabled = true;
                tvMainMenu3.Nodes.Clear();

                DataTable dtbl = new DataTable();
                Session["Temp_DataTable"] = null;
                AddColumnsDT(dtbl);
                if ((DataTable)Session["Temp_DataTable"] != null)
                {
                    foreach (TreeNode tNode in tvMainMenu3.CheckedNodes)
                    {
                        string TVALUE = tNode.Value;
                        dtbl.Rows.Add(TVALUE);
                    }
                }
                Session["Temp_DataTable"] = dtbl;

                if (Request.QueryString["Mode"].ToString() == "2")
                {
                    tvMainMenu2.Nodes.Clear();
                    Flag = "C";
                    ProfileMenuAccess("C");
                    ddlMode3.SelectedValue = "";
                    ddlMode3.Enabled = false;


                    if (ddlMode2.SelectedValue != "")
                    {

                        if (ddlMode2.SelectedValue == "C")
                        {
                            DataTable dt2 = new DataTable();
                            dt2 = objAddProfile.GetMenuDescrpitons(ddlFinancialId.SelectedValue, ddlProfileName.SelectedValue, "C", ScreenName, Request.QueryString["Mode"].ToString());
                            if (dt2.Rows.Count > 0) CheckTreeView2(dt2);
                            else tvMainMenu2.Nodes.Clear();
                        }
                    }
                    else { tvMainMenu2.Nodes.Clear(); }
                }

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }

        void Clear()
        {
            try
            {

                //chkAvailability.Enabled = true;                
                ddlReason.SelectedIndex = 0;
                txtRemarks.Text = "";
                ddlFinancialId.SelectedIndex = 0;

            }
            catch (Exception ex)
            {
                ShowMsg(ex.Message.ToString());
            }
        }
        protected void BtnChkClear_Click(object sender, EventArgs e)
        {
            try
            {
                //tvMainMenu1.ExpandAll();
                tvMainMenu1.Enabled = false;
                tvMainMenu2.Enabled = true;
                ddlMode1.Enabled = false;
                ddlMode2.Enabled = false;
                ddlMode2.SelectedIndex = 1;

                tvMainMenu3.Nodes.Clear();
                if (Request.QueryString["Mode"].ToString() == "2")
                {
                    tvMainMenu2.Nodes.Clear();
                    Flag = "C";
                    ProfileMenuAccess("C");
                }
                ddlMode3.SelectedValue = "";
                ddlMode3.Enabled = false;
                if (tvMainMenu2.Nodes != null)
                {
                    foreach (TreeNode tvn in tvMainMenu2.Nodes)
                    {
                        tvn.Checked = false;
                    }
                    foreach (TreeNode tvNode in tvMainMenu2.Nodes)
                    {
                        CheckChildren(tvNode, false);
                    }
                }
                tvMainMenu2.Enabled = true;
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }
    }
}

