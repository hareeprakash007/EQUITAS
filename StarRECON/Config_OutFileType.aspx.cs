using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using Recon_Common;
using Recon_Configuration;
using System.Data;
using System.Drawing;
using System.Globalization;

namespace StarRecon
{
    public partial class Config_OutFileType : System.Web.UI.Page
    {
        public string ScreenName = "OutFile Name Configuration Page";
        BL_Config_OutFile objFile = new BL_Config_OutFile();
        ActivityLog objAct = new ActivityLog();
        ChkLicense objChk = new ChkLicense();
        public string PageName = "FileType";
        string Msg = string.Empty;
        string ApproveRejectStatus = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                lblOutfileTypeVal.Text = "";
                btnCancelFin.Attributes.Add("onclick", "return confirm('Do you want to Cancel this OutFile Details');");
                objChk.BindFinancial(ddlFinName, PageName, "");
                //ddlFinName.Items.FindByText(Session["FinName"].ToString()).Selected = true;
                ddlFinName.Items.Clear();
                ddlFinName.Items.Insert(0, "Select");
                lockTextBoxes();
                objFile.BindFinancialWithPFinId(ddlFinName, Session["FinID"].ToString(), Session["PFinId"].ToString(), ScreenName, false);
                objFile.GridPopulate(grvFileType, HttpContext.Current.Session["FinID"].ToString());
                objFile.BindReasonCode(ddlReason, HttpContext.Current.Session["FinId"].ToString(), ScreenName);
                DataTable dt = objFile.BindDateFormat();
                ddlDate.DataSource = dt;
                ddlDate.DataValueField = "ID";
                ddlDate.DataTextField = "DATE_FORMAT";
                ddlDate.DataBind();
                ddlDate.Items.Insert(0, new ListItem("None", "0"));
                ddlDate.SelectedIndex = 0;
                //ddlDate.Items.Clear();
                //ddlDate.Items.Insert(0, "None");
                string[] formatList = DateTimeFormatInfo.CurrentInfo.GetAllDateTimePatterns('d');
                foreach (string format in formatList)
                {
                    ddlDate.Items.Add(format);
                }
                if (HttpContext.Current.Session["MODE"].ToString() == "C")
                {
                    btnNewFin.Visible = false;
                    btnEditFin.Visible = false;
                    btnSaveFin.Visible = true;
                    btnDeleteFin.Visible=true;
                    btnDeleteFin.Text="De-Authorize";
                    btnDeleteFin.Enabled=true;
                    btnSaveFin.Text = "Authorize";
                    btnCancelFin.Visible = false;
                    //btnDeleteFin.Visible = false;
                    txtFinID.Enabled = false;
                    txtFileName.Enabled = false;
                    txtFileDesc.Enabled = false;
                    txtStart.Enabled = false;
                    ddlDate.Enabled = false;
                    txtExt.Enabled = false;
                    lblReason.Visible = false;
                    ddlReason.Visible = false;
                    lblRemarks.Visible = false;
                    txtRemarks.Visible = false;
                }
                else
                {
                    btnNewFin.Visible = true;
                    btnEditFin.Visible = false;
                    btnSaveFin.Visible = false;
                    btnDeleteFin.Visible = false;
                    txtFinID.Enabled = false;
                    txtFileName.Enabled = false;
                    btnCancelFin.Visible = true;
                    btnCancelFin.Enabled = true;
                    txtFileDesc.Enabled = false;
                    txtStart.Enabled = false;
                    ddlDate.Enabled = false;
                    txtExt.Enabled = false;
                    lblReason.Visible = false;
                    ddlReason.Visible = false;
                    lblRemarks.Visible = false;
                    txtRemarks.Visible = false;
                    ddlFinName.SelectedIndex = -1;
                    
                }
            }
        }
        
        public void ClearAll()
        {
            lockTextBoxes();
            objFile.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());
            if (HttpContext.Current.Session["MODE"].ToString() == "C")
            {
                txtFinID.Text = string.Empty;
                txtFileName.Text = string.Empty;
                txtFileDesc.Text = string.Empty;
                txtExt.Text = string.Empty;
                lblFinID.Visible = false;
                txtFinID.Visible = false;
                btnNewFin.Visible = false;
                btnEditFin.Visible = false;
                btnSaveFin.Visible = true;
                btnDeleteFin.Visible = false;
                btnSaveFin.Text = "Authorize";
                btnSaveFin.Enabled = false;
                btnDeleteFin.Visible = true;
                btnDeleteFin.Text = "De-Authorize";
                btnCancelFin.Visible = false;
                grvFileType.Enabled = true;
                grvFileType.SelectedIndex = -1;
                ddlDate.SelectedIndex = -1;
                txtStart.Text = string.Empty;
                ddlFinName.SelectedIndex = -1;
            }
            else
            {
                txtFileName.Focus();
                txtFinID.Text = string.Empty;
                txtFileDesc.Text = string.Empty;
                txtExt.Text = string.Empty;
                lblFinID.Visible = false;
                txtFinID.Visible = false;
                btnNewFin.Visible = true;
                btnEditFin.Visible = false;
                btnSaveFin.Visible = false;
                btnDeleteFin.Visible = false;
                grvFileType.Enabled = true;
                grvFileType.SelectedIndex = -1;
                txtFileName.Text = string.Empty;
                txtStart.Text = string.Empty;
            } 
            
            ddlFinName.SelectedIndex = -1;
            ddlDate.SelectedIndex = -1;
            grvFileType.Enabled = true;
        }
        void lockTextBoxes()
        {
            ddlFinName.Enabled = false;
            ddlDate.Enabled = false;
            txtExt.Enabled = false;
            txtFileDesc.Enabled = false;
            txtFileName.Enabled = false;
            txtStart.Enabled = false;
            txtExt.ReadOnly = true;
            txtFileDesc.ReadOnly = true;
            txtFileName.ReadOnly = true;
            txtStart.ReadOnly = true;
            lblReason.Visible = false;
            ddlReason.Visible = false;
            lblRemarks.Visible = false;
            txtRemarks.Visible = false;
        }
        void unlockTextBoxes()
        {
            ddlFinName.Enabled = true;
            ddlDate.Enabled = true;
            txtExt.Enabled = true;
            txtFileDesc.Enabled = true;
            txtFileName.Enabled = true;
            txtStart.Enabled = true;
            txtExt.ReadOnly = false;
            txtFileDesc.ReadOnly = false;
            txtFileName.ReadOnly = false;
            txtStart.ReadOnly = false;
            lblReason.Visible = false;
            ddlReason.Visible = false;
            lblRemarks.Visible = false;
            txtRemarks.Visible = false;
        }
        protected void btnNew_Click(object sender, EventArgs e)
        {
            ClearAll();
            unlockTextBoxes();
            txtFileName.Focus();
            btnSaveFin.Visible = true;
            btnNewFin.Visible = false;
            btnCancelFin.Visible = true;
            grvFileType.Enabled = false;
            lblReason.Visible = false;
            ddlReason.Visible = false;
            lblRemarks.Visible = false;
            txtRemarks.Visible = false;
            ViewState["Save_FlagFin"] = 1;
        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (Session["MODE"].ToString() == "C")
            {
                btnDeleteFin.Text = "De-Authorize";
                btnDeleteFin.Visible = true;
                btnDeleteFin.Enabled = true;

                ApproveRejectStatus = "R";

                if (ddlReason.SelectedValue == "0" && txtRemarks.Text == "")
                {
                    ddlReason.Visible = true;
                    lblReason.Visible = true;
                    lblRemarks.Visible = true;
                    txtRemarks.Visible = true;
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Reason & Remarks');", true);
                    
                    btnSaveFin.Visible = false;
                    return;
                }
                else
                {

                    if (ViewState["DelFlag"].ToString() == "P")
                    {
                        if (ViewState["Status"].ToString() == "P")
                        {
                            Msg = objFile.DeleteFileType(ViewState["FinID"].ToString(), txtFileName.Text, txtFileDesc.Text, txtStart.Text.Trim(), ddlDate.SelectedValue.ToString(), txtExt.Text.Trim(), grvFileType.SelectedRow.Cells[1].Text, "Delete", ViewState["KeyValue"].ToString(), "R", ddlReason.SelectedValue, txtRemarks.Text);
                            lblOutfileTypeVal.Text = "Outfile Type Deleted Details has been De-Authorized Succesfully...!";
                            lblOutfileTypeVal.ForeColor = System.Drawing.Color.Red;
                        }
                        else
                        {
                            Msg = objFile.DeleteFileType(ViewState["FinID"].ToString(), txtFileName.Text, txtFileDesc.Text, txtStart.Text.Trim(), ddlDate.SelectedValue.ToString(), txtExt.Text.Trim(), grvFileType.SelectedRow.Cells[1].Text, "Update", ViewState["KeyValue"].ToString(), "R", ddlReason.SelectedValue, txtRemarks.Text);
                            lblOutfileTypeVal.Text = "Outfile Type Deleted Details has been De-Authorized Succesfully...!";
                            lblOutfileTypeVal.ForeColor = System.Drawing.Color.Red;
                        }
                    }
                    else
                    {

                        Msg = objFile.UpdateFileType(ViewState["FinID"].ToString(), txtFileName.Text, txtFileDesc.Text, txtStart.Text.Trim(), ddlDate.SelectedValue.ToString(), txtExt.Text.Trim(),  "Delete", ViewState["KeyValue"].ToString(), "R", ddlReason.SelectedValue, txtRemarks.Text);
                        lblOutfileTypeVal.Text = "Outfile Type Details has been De-Authorized Succesfully...!";
                        lblOutfileTypeVal.ForeColor = System.Drawing.Color.Red;
                        btnSaveFin.Text = "Authorize";
                        btnSaveFin.Visible = true;
                        btnNewFin.Visible = false;
                        btnDeleteFin.Visible = true;
                        btnDeleteFin.Text = "De-Authorize";

                    }
                    objFile.GridPopulate(grvFileType, HttpContext.Current.Session["FinID"].ToString());
                    btnNewFin.Visible = false;
                    btnSaveFin.Visible = true;
                    btnSaveFin.Text = "Authorize";
                    btnSaveFin.Enabled = true;
                    btnDeleteFin.Visible = true;
                    btnDeleteFin.Enabled = true;
                }
            }
            else if (Session["Mode"].ToString() == "M")
            {
                Msg = objFile.DeleteFileType(ViewState["FinID"].ToString(), txtFileName.Text, txtFileDesc.Text, txtStart.Text.Trim(), ddlDate.SelectedValue.ToString(), txtExt.Text.Trim(), grvFileType.SelectedRow.Cells[1].Text, "Delete", ViewState["KeyValue"].ToString(),"P", ddlReason.SelectedValue, txtRemarks.Text);
                objFile.GridPopulate(grvFileType, HttpContext.Current.Session["FinID"].ToString());
                lblOutfileTypeVal.Text = "Outfile Type Details has been Deleted Succesfully and waiting for Authorization...!";
                lblOutfileTypeVal.ForeColor = System.Drawing.Color.Red;
                ClearAll();
            }

            else if (Session["Mode"].ToString() == "D")
            {
                Msg = objFile.DeleteFileType(ViewState["FinID"].ToString(), txtFileName.Text, txtFileDesc.Text, txtStart.Text.Trim(), ddlDate.SelectedValue.ToString(), txtExt.Text.Trim(), grvFileType.SelectedRow.Cells[1].Text, "Delete", ViewState["KeyValue"].ToString(), "P", ddlReason.SelectedValue, txtRemarks.Text);
                objFile.GridPopulate(grvFileType, HttpContext.Current.Session["FinID"].ToString());
                lblOutfileTypeVal.Text = "Outfile Type Details has been Deleted Succesfully Authorization...!";
                lblOutfileTypeVal.ForeColor = System.Drawing.Color.Red;
                ClearAll();
            }


            ClearAll();
            //lockTextBoxes();
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                int Save_FlagFin = 0;
                if (Session["MODE"].ToString() == "C")
                {
                    btnSaveFin.Visible = true;
                    btnSaveFin.Text = "Authorize";
                   
                    Save_FlagFin = 2;
                }
                else
                {
                    Save_FlagFin = Convert.ToInt32(ViewState["Save_FlagFin"].ToString());
                }
                    
                 if (Save_FlagFin == 1)
                    {
                        if (Session["Mode"].ToString() == "M")
                    {
                        if (!objFile.isExistFileType(Session["FinID"].ToString().ToUpper(), txtFileName.Text.Trim()))
                        {
                            Msg = objFile.InsertFileType(Session["FinID"].ToString().ToUpper(), txtFileName.Text.Trim().ToUpper(), txtFileDesc.Text.Trim().ToUpper(), txtStart.Text.Trim().ToUpper(), ddlDate.SelectedValue.ToString().ToUpper(), txtExt.Text.Trim().ToUpper(), "Insert", string.Empty, "P", ddlReason.SelectedValue, txtRemarks.Text);
                            lblOutfileTypeVal.Text = "Outfile Type Detail Saved Successfully and waiting for Authorization...!";
                            lblOutfileTypeVal.ForeColor = System.Drawing.Color.Green;
                            btnNewFin.Visible = true;
                            btnCancelFin.Enabled = true;
                            btnSaveFin.Enabled = false;
                            btnSaveFin.Visible = false;
                            ClearAll();

                        }
                        else
                        {
                            lblOutfileTypeVal.Visible = true;
                            lblOutfileTypeVal.Text = "OutFile type Details Already Exist";
                            lblOutfileTypeVal.ForeColor = Color.Red;
                        }
                    }

                        else if (Session["MODE"].ToString() == "D")
                        {

                            if (!objFile.isExistFileType(Session["FinID"].ToString().ToUpper(), txtFileName.Text.Trim()))
                            {
                                Msg = objFile.InsertFileType(Session["FinID"].ToString().ToUpper(), txtFileName.Text.Trim().ToUpper(), txtFileDesc.Text.Trim().ToUpper(), txtStart.Text.Trim().ToUpper(), ddlDate.SelectedValue.ToString().ToUpper(), txtExt.Text.Trim().ToUpper(), "Insert", string.Empty, "A", ddlReason.SelectedValue, txtRemarks.Text);
                                lblOutfileTypeVal.Text = "Outfile Type Details Saved Successfully...!";
                                lblOutfileTypeVal.ForeColor = System.Drawing.Color.Green;
                                btnNewFin.Visible = true;
                                btnCancelFin.Enabled = true;
                                btnSaveFin.Enabled = false;
                                btnSaveFin.Visible = false;
                            }
                            else
                            {
                                lblOutfileTypeVal.Visible = true;
                                lblOutfileTypeVal.Text = "OutFile type Details Already Exist";
                                lblOutfileTypeVal.ForeColor = Color.Red;
                            }
                        }

                            if (ApproveRejectStatus == "D")
                        {
                            lblOutfileTypeVal.Text = "Outfile Type Details Inserted Successfully";
                            lblOutfileTypeVal.ForeColor = System.Drawing.Color.Green;
                        }
                        if (ApproveRejectStatus == "P")
                        {
                            lblOutfileTypeVal.Text = "Outfile Type Details Saved Successfully and waiting for Authorization...!";
                            lblOutfileTypeVal.ForeColor = System.Drawing.Color.Green;
                        }
                        lockTextBoxes();
                        objFile.GridPopulate(grvFileType, ddlFinName.SelectedValue.ToString());
                        btnSaveFin.Visible = false;
                        btnDeleteFin.Visible = false;
                        btnCancelFin.Visible = true;
                        btnNewFin.Visible = true;
                        grvFileType.SelectedIndex = -1;
                        ClearAll();
                    }
                    if (Save_FlagFin == 2)
                    {
                        if (Session["MODE"].ToString() == "M")
                        {
                            ApproveRejectStatus = "P";
                                                                             

                            Msg = objFile.UpdateFileType(Session["FinID"].ToString().ToUpper(), txtFileName.Text.Trim().ToUpper(), txtFileDesc.Text.Trim().ToUpper(), txtStart.Text.Trim().ToUpper(), grvFileType.SelectedRow.Cells[5].Text, txtExt.Text.Trim().ToUpper(), "Update", ViewState["KeyValue"].ToString(), ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text);
                            
                           
                        }
                        else if (Session["MODE"].ToString() == "D")
                        {
                            ApproveRejectStatus = "D";
                            Msg = objFile.UpdateFileType(ViewState["FinID"].ToString(), txtFileName.Text, txtFileDesc.Text, txtStart.Text.Trim(), grvFileType.SelectedRow.Cells[5].Text, txtExt.Text.Trim(), "Update", ViewState["KeyValue"].ToString(), "A", string.Empty, txtRemarks.Text);
                        }

                        else if (Session["Mode"].ToString() == "C")
                        {
                            if (ViewState["DelFlag"].ToString() == "P")
                            {
                                if (ViewState["Status"].ToString() == "P")
                                {
                                    Msg = objFile.DeleteFileType(ViewState["FinID"].ToString(), txtFileName.Text, txtFileDesc.Text, txtStart.Text.Trim(), ddlDate.SelectedValue.ToString(), txtExt.Text.Trim(), grvFileType.SelectedRow.Cells[1].Text, "Delete", ViewState["KeyValue"].ToString(), "A", ddlReason.SelectedValue, txtRemarks.Text);
                                    lblOutfileTypeVal.Text = "Outfile Type Deleted Details Authorized Successfully...!";
                                    lblOutfileTypeVal.ForeColor = System.Drawing.Color.Green;
                                }
                                else
                                {
                                    Msg = objFile.DeleteFileType(ViewState["FinID"].ToString(), txtFileName.Text, txtFileDesc.Text, txtStart.Text.Trim(), ddlDate.SelectedValue.ToString(), txtExt.Text.Trim(), grvFileType.SelectedRow.Cells[1].Text, "Update", ViewState["KeyValue"].ToString(), "A", ddlReason.SelectedValue, txtRemarks.Text);
                                    lblOutfileTypeVal.Text = "Outfile Type Deleted Details Authorized Successfully...!";
                                    lblOutfileTypeVal.ForeColor = System.Drawing.Color.Green;
                                    btnSaveFin.Enabled = true;
                                    btnSaveFin.Visible = true;
                                    btnSaveFin.Text = "Authorize";
                                    btnDeleteFin.Text = "De-Authorize";
                                    btnDeleteFin.Visible = true;
                                }
                            }
                            else
                            {
                                Msg = objFile.UpdateFileType(ViewState["FinID"].ToString(), txtFileName.Text, txtFileDesc.Text, txtStart.Text.Trim(), ddlDate.SelectedValue.ToString(), txtExt.Text.Trim(),"Update", ViewState["KeyValue"].ToString(), ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text);
                                lblOutfileTypeVal.Text = "Outfile Type Details Authorized Successfully...!";
                                lblOutfileTypeVal.ForeColor = System.Drawing.Color.Green;
                                btnNewFin.Visible = false;
                                btnCancelFin.Enabled = false;
                                btnSaveFin.Enabled = true;
                                btnSaveFin.Visible = true;
                                ClearAll();
                            }
                        }
                            //ApproveRejectStatus = "P";
                        
                  

                        ClearAll();
                        lockTextBoxes();
                        if (ApproveRejectStatus == "D")
                        {
                            lblOutfileTypeVal.Text = "Outfile Type Details Updated Successfully";
                            lblOutfileTypeVal.ForeColor = System.Drawing.Color.Green;
                            btnNewFin.Visible = true;
                            btnCancelFin.Enabled = true;
                            btnSaveFin.Enabled = false;
                            btnSaveFin.Visible = false;
                        }
                        if (ApproveRejectStatus == "P")
                        {
                            lblOutfileTypeVal.Text = "Outfile Type Detail Updated successfully and waiting for authorization...!";
                            lblOutfileTypeVal.ForeColor = System.Drawing.Color.Green;
                            ClearAll();
                            lockTextBoxes();
                            btnNewFin.Visible = true;
                            btnCancelFin.Enabled = true;
                            btnSaveFin.Enabled = false;
                            btnSaveFin.Visible = false;
                        }
                       
                        if (ApproveRejectStatus == "R")
                        {
                            lblOutfileTypeVal.Text = "Outfile Type Details has been Rejected";
                            lblOutfileTypeVal.ForeColor = System.Drawing.Color.Red;
                            btnNewFin.Visible = true;
                            btnCancelFin.Enabled = true;
                            btnSaveFin.Enabled = false;
                            btnSaveFin.Visible = false;
                        }
                        
                        objFile.GridPopulate(grvFileType, ddlFinName.SelectedValue.ToString());
                        //btnSaveFin.Visible = false;
                        //btnDeleteFin.Visible = false;
                        //btnCancelFin.Visible = true;
                        //btnNewFin.Visible = true;
                        //grvFileType.SelectedIndex = -1;
                       
                        //btnNewFin.Enabled = false;
                        //btnCancelFin.Enabled = false;
                        //btnSaveFin.Enabled = true;
                    }
                
               
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }
        
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            unlockTextBoxes();
            ViewState["Save_FlagFin"] = 2;
            grvFileType.Enabled = false;
            btnNewFin.Visible = false;
            btnDeleteFin.Visible = false;
            btnEditFin.Visible = false;
            btnSaveFin.Visible = true;
            btnSaveFin.Enabled = true;
            btnCancelFin.Enabled = true;
            txtFileName.ReadOnly = false;
            txtFileDesc.ReadOnly = false;
            txtStart.ReadOnly = false;
            txtExt.ReadOnly = false;
            //ddlDate.Enabled = true;
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("Recon.aspx", false);
        }
        protected void grvFileType_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            lblOutfileTypeVal.Text = "";
            string getFinID = "";
            getFinID = Session["FinID"].ToString();
            objFile.AuditTrail("Config_OutfileTypeConfiguration.aspx", "Cancel Button lockTextBoxes() Function Start");
            lockTextBoxes();
            if (HttpContext.Current.Session["MODE"].ToString() == "C")
            {
                btnNewFin.Visible = false;
                btnEditFin.Visible = false;
                btnSaveFin.Visible = true;
                 btnDeleteFin.Visible=true;
                    btnDeleteFin.Text="De-Authorize";
                    btnDeleteFin.Enabled=true;
                    btnSaveFin.Text = "Authorize";
                    btnCancelFin.Visible = false;
                lblReason.Visible = false;
                ddlReason.Visible = false;
                lblRemarks.Visible = false;
                txtRemarks.Visible = false;
            }
            else
            {
                btnNewFin.Visible = false;
                btnEditFin.Visible = true;
                btnSaveFin.Visible = false;
                btnCancelFin.Enabled = true;
                lblFinID.Visible = true;
                txtFinID.Visible = true;
                lblReason.Visible = false;
                ddlReason.Visible = false;
                lblRemarks.Visible = false;
                txtRemarks.Visible = false;
                btnDeleteFin.Visible = true;
                btnDeleteFin.Enabled = true;
            }
            //unlockTextBoxes();
            ddlFinName.SelectedItem.Text = Session["FinName"].ToString();
            ddlFinName.SelectedItem.Text = grvFileType.SelectedRow.Cells[0].Text.ToString();
           
            txtFileName.Text = grvFileType.SelectedRow.Cells[2].Text.ToString();
            txtFileDesc.Text = grvFileType.SelectedRow.Cells[3].Text.ToString();
            txtStart.Text = grvFileType.SelectedRow.Cells[4].Text.ToString();
            ddlDate.SelectedItem.Text=grvFileType.SelectedRow.Cells[5].Text.ToString();
           txtExt.Text = grvFileType.SelectedRow.Cells[6].Text.ToString();
            ViewState["KeyValue"] = grvFileType.Rows[grvFileType.SelectedIndex].Cells[7].Text.Replace("&nbsp;", "");
            ViewState["DelFlag"] = grvFileType.Rows[grvFileType.SelectedIndex].Cells[16].Text.Replace("&nbsp;", "");
            ViewState["FinID"] = ddlFinName.SelectedValue.ToString();
            ViewState["Status"] = grvFileType.Rows[grvFileType.SelectedIndex].Cells[8].Text.Replace("&nbsp;", "");
            txtRemarks.Text = grvFileType.SelectedRow.Cells[14].Text.Replace("&nbsp;", "");
        }
        protected void grvFileType_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            //e.Row.Cells[4].Style.Add("display", "none");
            if (e.Row.RowType == DataControlRowType.Header)
            {

                if (Session["MODE"].ToString() == "M")
                {
                    //e.Row.Cells[9].Style.Add("display", "none");
                    //e.Row.Cells[10].Style.Add("display", "none");
                    //e.Row.Cells[11].Style.Add("display", "none");
                    //e.Row.Cells[12].Style.Add("display", "none");
                    //e.Row.Cells[12].Text = "Select For Edit/Delete";
                }
                else if (Session["MODE"].ToString() == "C")
                {
                    //e.Row.Cells[7].Style.Add("display", "none");
                    //e.Row.Cells[11].Style.Add("display", "none");
                    //e.Row.Cells[12].Style.Add("display", "none");
                }
                else if (Session["MODE"].ToString() == "D")
                {
                    //e.Row.Cells[8].Style.Add("display", "none");
                    //e.Row.Cells[9].Style.Add("display", "none");
                    //e.Row.Cells[10].Style.Add("display", "none");
                    //e.Row.Cells[11].Style.Add("display", "none");
                    //e.Row.Cells[12].Style.Add("display", "none");
                    //e.Row.Cells[13].Style.Add("display", "none");
                    //e.Row.Cells[14].Style.Add("display", "none");
                }
            }
        }
        private void ShowMsg(string Msg)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
        }
        protected void ddlFinName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlFinName.SelectedValue != "0")
            {
                grvFileType.Enabled = true;

                grvFileType.SelectedIndex = -1;
                
            }
            grvFileType.Visible = true;
            objFile.GridPopulate(grvFileType, HttpContext.Current.Session["FinID"].ToString()); 

        }
    }
}