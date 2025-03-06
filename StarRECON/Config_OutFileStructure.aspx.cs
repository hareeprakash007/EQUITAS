using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;
using System.Data.SqlClient;
using System.Data.OracleClient;
using System.Data;
using Recon_Common;
using Recon_TaskOperations;
using System.Collections;
using System.Web.Security;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Globalization;

namespace StarRecon
{
    public partial class OutFileStructConfig : System.Web.UI.Page
    {
        string tblName = string.Empty;
        string recordType = string.Empty;
        BL_Config_OutFile objOut = new BL_Config_OutFile();
        string recordTypeOrder = string.Empty ;
        string Msg = string.Empty;
        private string ScreenName = "Output File Structure Configuration";
        string ApproveRejectStatus = string.Empty;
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
                if (!IsPostBack)
                {
                    btnCancel.Attributes.Add("onclick", "return confirm('Do you want to Cancel this OutFile Details');");
                    BindTableName();
                    objOut.Write("OutFileStruConfig Screen", Session["LogFileName"].ToString());
                   // objOut.AuditTrail(Session["UserId"].ToString(), Session["UserGroup"].ToString(), objOut.GetScreenID("FileStructConfig.aspx"), "FS1", "FS1");
                    objOut.populateGrid(HttpContext.Current.Session["FinID"].ToString(), grvFileStruct);
                    objOut.BindReasonCode(ddlReason, HttpContext.Current.Session["FinId"].ToString(), ScreenName);
                    objOut.BindOutFileType(ddlOutFileType, HttpContext.Current.Session["FinID"].ToString(), ScreenName);
                    //txtFieldCharExtract.Enabled = false;
                    if (HttpContext.Current.Session["MODE"].ToString() == "C")
                    {
                        btnNew.Visible = false;
                        btnEdit.Visible = false;
                        btnSave.Visible = true;
                        btnInsert.Visible = false;
                        btnDelete.Text = "De-Authorize";
                        btnSave.Text = "Authorize";
                        btnDelete.Visible = true;
                        btnCancel.Visible = false;
                        txtFinID.Enabled = false;
                        lblFinID.Enabled = false;
                        lblFinID.Visible = false;
                        txtFinID.Visible = false;
                        ddlOutFileType.Enabled = false;
                        ddlRecordDesc.Enabled = false;
                        ddlRecordLenType.Enabled = false;
                        txtFieldCharExtract.Enabled = false;
                        txtRecordLen.Enabled = false;
                        lblReason.Visible = false;
                        ddlReason.Visible = false;
                        lblRemarks.Visible = false;
                        txtRemarks.Visible = false;
                    }
                    else if (HttpContext.Current.Session["MODE"].ToString() == "M")
                    {
                        txtFinID.Visible = false;
                        btnNew.Visible = true;
                        btnInsert.Visible = false;
                        btnEdit.Visible = false;
                        btnSave.Visible = false;
                        btnDelete.Visible = false;
                        txtFinID.Enabled = false;
                        ddlOutFileType.Enabled = false;
                        ddlRecordDesc.Enabled = false;
                        ddlRecordLenType.Enabled = false;
                        txtFieldCharExtract.Enabled = false;
                        txtRecordLen.Enabled = false;
                        lblFinID.Visible = false;
                        lblReason.Visible = false;
                        ddlReason.Visible = false;
                        lblRemarks.Visible = false;
                        txtRemarks.Visible = false;
                        btnInsert.Visible = false;
                    }

                    else if (HttpContext.Current.Session["MODE"].ToString() == "D")
                    {
                        txtFinID.Visible = false;
                        btnNew.Visible = true;
                        btnInsert.Visible = false;
                        btnEdit.Visible = false;
                        btnSave.Visible = false;
                        btnDelete.Visible = false;
                        txtFinID.Enabled = false;
                        ddlOutFileType.Enabled = false;
                        ddlRecordDesc.Enabled = false;
                        ddlRecordLenType.Enabled = false;
                        txtFieldCharExtract.Enabled = false;
                        txtRecordLen.Enabled = false;
                        lblFinID.Visible = false;
                        lblReason.Visible = false;
                        ddlReason.Visible = false;
                        lblRemarks.Visible = false;
                        txtRemarks.Visible = false;
                        btnInsert.Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objOut.Write("OutFileStruConfig:- -Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        protected void btnInsert_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            ddlRecordDesc.Enabled = true;
            try
            {
                int Save_FlagFin = 0;
                if (Session["MODE"].ToString() == "C")
                {
                    btnSave.Visible = true;
                    btnSave.Text = "Authorize";
                    ApproveRejectStatus = "A";
                    Save_FlagFin = 2;
                }
                else
                {
                    Save_FlagFin = Convert.ToInt32(ViewState["Save_FlagFin"].ToString());
                }
                if (objOut.isExistOutFileStructure(Session["FinID"].ToString().ToUpper(), ddlOutFileType.SelectedValue))
                {
                    if (Save_FlagFin == 1)
                    {
                        objOut.Write("OutExtFileNameConfig:- Oracle Connection Open", Session["LogFileName"].ToString());
                        if (Session["MODE"].ToString() == "M")
                        {
                            ApproveRejectStatus = "P";
                       
                       Msg = objOut.Insert(Session["FinID"].ToString(), ddlOutFileType.SelectedValue.ToString(), ddlRecordDesc.SelectedValue.ToString(), ddlRecordLenType.SelectedValue.ToString(), txtRecordLen.Text.Trim(), txtFieldCharExtract.Text.Trim(), RS_txtTableName.Text.Trim(), "Insert", string.Empty, ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text);
                        }                           
                        if (ApproveRejectStatus == "D")
                        {
                            lblOutfileStructVal.Text = "Outfile Structure Details saved Successfully...!";
                            lblOutfileStructVal.ForeColor = System.Drawing.Color.Green;
                        }
                        if (ApproveRejectStatus == "P")
                        {
                            lblOutfileStructVal.Text = "Outfile Structure Details Saved successfully and waiting for authorization...!";
                            lblOutfileStructVal.ForeColor = System.Drawing.Color.Green;
                        }

                        if (Session["MODE"].ToString() == "D")
                        {
                            Msg = objOut.Insert(Session["FinID"].ToString(), ddlOutFileType.SelectedValue.ToString(), ddlRecordDesc.SelectedValue.ToString(), ddlRecordLenType.SelectedValue.ToString(), txtRecordLen.Text.Trim(), txtFieldCharExtract.Text.Trim(), RS_txtTableName.Text.Trim(), "Insert", string.Empty, "A", ddlReason.SelectedValue, txtRemarks.Text);
                            lblOutfileStructVal.Text = "Outfile Structure Deleted Details Saved Successfully...!";
                            lblOutfileStructVal.ForeColor = System.Drawing.Color.Green;
                            objOut.populateGrid(HttpContext.Current.Session["FinID"].ToString(), grvFileStruct);
                            ClearAll();
                            lockTextBoxes();
                            btnNew.Visible = true;
                            grvFileStruct.Visible = true;
                            btnCancel.Visible = true;
                            objOut.Write("OutFile Configuration Screen Updated Successfully", Session["LogFileName"].ToString());
                            ClearAll();
                        
                        }
                        
                        
                        btnNew.Visible = true;
                        btnInsert.Visible = false;
                        btnEdit.Visible = false;
                        btnSave.Visible = false;
                        btnDelete.Visible = false;
                        txtFinID.Enabled = false;
                        ddlOutFileType.Enabled = false;
                        ddlRecordDesc.Enabled = false;
                        ddlRecordLenType.Enabled = false;
                        txtFieldCharExtract.Enabled = false;
                        txtRecordLen.Enabled = false;
                        lblReason.Visible = false;
                        ddlReason.Visible = false;
                        lblRemarks.Visible = false;
                        txtRemarks.Visible = false;
                        objOut.Write("OutFile Configuration Saved Successfully", Session["LogFileName"].ToString());
                        //objOut.populateGrid(Session["FinID"].ToString(),grvFileStruct);
                        objOut.populateGrid(HttpContext.Current.Session["FinID"].ToString(), grvFileStruct);
                        grvFileStruct.Visible = true;
                        cancelFileStructure();
                        btnInsert.Visible = false;
                    }
                }
                else
                {
                    //ShowMsg("Details Already Exist");
                    lblOutfileStructVal.Text = "OutFile Structure Details Already Exist";
                    lblOutfileStructVal.ForeColor = System.Drawing.Color.Red;
                }
            

                
            
        }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objOut.Write("OutFileStruConfig:- -Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                int Save_FlagFin = 0;
                if (Session["MODE"].ToString() == "C")
                {
                    btnSave.Visible = true;
                    btnSave.Text = "Authorize";
                    ApproveRejectStatus = "A";
                    Save_FlagFin = 2;
                }
                else
                {
                    Save_FlagFin = Convert.ToInt32(ViewState["Save_FlagFin"].ToString());
                }
                //if (objOut.isExistOutFileStructure(Session["FinID"].ToString().ToUpper(), ddlOutFileType.SelectedValue))
                //{
                if (Save_FlagFin == 2)
                {
                    if (Session["MODE"].ToString() == "M")
                    {
                        
                        objOut.Write("OutExtFileNameConfig:- Oracle Connection Open", Session["LogFileName"].ToString());
                        Msg = objOut.Save(HttpContext.Current.Session["FinID"].ToString(), grvFileStruct.SelectedRow.Cells[1].Text, grvFileStruct.SelectedRow.Cells[2].Text, grvFileStruct.SelectedRow.Cells[3].Text, txtRecordLen.Text.Trim(), RS_txtTableName.Text.Trim(), txtFieldCharExtract.Text.Trim(), grvFileStruct.SelectedRow.Cells[7].Text, "Update", ViewState["KeyValue"].ToString(), ApproveRejectStatus, string.Empty, txtRemarks.Text);
                        lblOutfileStructVal.Text = "Outfile Structure Details Updated Successfully and waiting for Authorized ...!";
                        lblOutfileStructVal.ForeColor = System.Drawing.Color.Green;
                        objOut.populateGrid(HttpContext.Current.Session["FinID"].ToString(), grvFileStruct);
                        ClearAll();
                        lockTextBoxes();
                        btnNew.Visible = true;
                        grvFileStruct.Visible = true;
                        btnCancel.Visible = true;
                        objOut.Write("OutFile Configuration Screen Updated Successfully", Session["LogFileName"].ToString());
                    }

                    else if (Session["MODE"].ToString() == "D")
                    {
                        ApproveRejectStatus = "D";
                        objOut.Write("OutExtFileNameConfig:- Oracle Connection Open", Session["LogFileName"].ToString());
                        Msg = objOut.Save(HttpContext.Current.Session["FinID"].ToString(), ddlOutFileType.SelectedValue.ToString(), ddlRecordDesc.SelectedValue.ToString(), ddlRecordLenType.SelectedValue.ToString(), txtRecordLen.Text.Trim(), RS_txtTableName.Text.Trim(), txtFieldCharExtract.Text.Trim(), grvFileStruct.SelectedRow.Cells[7].Text, "Update", ViewState["KeyValue"].ToString(), ApproveRejectStatus, string.Empty, txtRemarks.Text);
                        lblOutfileStructVal.Text = "Outfile Structure Deleted Details Authorized Successfully...!";
                        lblOutfileStructVal.ForeColor = System.Drawing.Color.Green;
                        objOut.populateGrid(HttpContext.Current.Session["FinID"].ToString(), grvFileStruct);
                        ClearAll();
                        lockTextBoxes();
                        btnNew.Visible = true;
                        grvFileStruct.Visible = true;
                        btnCancel.Visible = true;
                        objOut.Write("OutFile Configuration Screen Updated Successfully", Session["LogFileName"].ToString());
                    
                    }
                    else if (Session["Mode"].ToString() == "C")
                    {
                        if (ViewState["DelFlag"].ToString() == "P")
                        {
                            ShowMsg(objOut.Delete(Session["FinID"].ToString(), ddlOutFileType.SelectedValue.ToString(), "Update", ViewState["KeyValue"].ToString(), "P", HReason.Value, HRemarks.Value));
                            if (ApproveRejectStatus == "A")
                            {
                                lblOutfileStructVal.Text = "Outfile Structure Deleted Details Authorized Successfully...!";
                                lblOutfileStructVal.ForeColor = System.Drawing.Color.Green;
                                ClearAll();
                                lockTextBoxes();
                                objOut.populateGrid(HttpContext.Current.Session["FinID"].ToString(), grvFileStruct);
                                btnNew.Visible = false;
                                grvFileStruct.Visible = true;
                                btnSave.Text = "Authorize";
                                btnDelete.Text = "De-Authorize";
                                btnSave.Visible = true;
                                btnDelete.Visible = true;
                                btnCancel.Visible = false;
                                objOut.Write("OutFile Configuration Screen Updated Successfully", Session["LogFileName"].ToString());
                            }
                        }

                        else if (ApproveRejectStatus == "A")
                        {
                            ShowMsg(objOut.Save(HttpContext.Current.Session["FinID"].ToString(), ddlOutFileType.SelectedValue.ToString(), ddlRecordDesc.SelectedValue.ToString(), ddlRecordLenType.SelectedValue.ToString(), txtRecordLen.Text.Trim(), RS_txtTableName.Text.Trim(), txtFieldCharExtract.Text.Trim(), grvFileStruct.SelectedRow.Cells[7].Text, "Update", ViewState["KeyValue"].ToString(), ApproveRejectStatus, string.Empty, txtRemarks.Text));
                            if (ApproveRejectStatus == "A")
                            {
                                lblOutfileStructVal.Text = "Outfile Structure Details Authorized Successfully...!";
                                lblOutfileStructVal.ForeColor = System.Drawing.Color.Green;
                                ClearAll();
                                lockTextBoxes();
                                btnNew.Visible = true;
                                grvFileStruct.Visible = true;
                                btnCancel.Visible = true;
                                objOut.Write("OutFile Configuration Screen Updated Successfully", Session["LogFileName"].ToString());
                            }

                        }
                        if (ApproveRejectStatus == "P")
                        {
                            lblOutfileStructVal.Text = "Outfile Structure Detail Yet to Authorize";
                            lblOutfileStructVal.ForeColor = System.Drawing.Color.Green;
                            btnSave.Text = "Update";
                        }

                        if (ApproveRejectStatus == "R")
                        {
                            lblOutfileStructVal.Text = "Outfile Structure Details has been Rejected";
                            lblOutfileStructVal.ForeColor = System.Drawing.Color.Red;
                        }
                    }
                }

                else
                {
                    //ShowMsg("Details Already Exist");
                    lblOutfileStructVal.Text = "Outfile Structure Details Already Exist";
                    lblOutfileStructVal.ForeColor = System.Drawing.Color.Red;
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objOut.Write("OutFileStruConfig:- -Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {
               
                if (HttpContext.Current.Session["MODE"].ToString() == "M")
                {
                    
                   
                    if (ApproveRejectStatus == "A")
                    {
                        ShowMsg(objOut.Delete(Session["FinID"].ToString(), ddlOutFileType.SelectedValue.ToString(), "Delete", ViewState["KeyValue"].ToString(), ApproveRejectStatus, HReason.Value, HRemarks.Value));
                        lblOutfileStructVal.Text = "Outfile Structure Details Deleted Successfully";
                        lblOutfileStructVal.ForeColor = System.Drawing.Color.Red;
                        objOut.populateGrid(HttpContext.Current.Session["FinID"].ToString(), grvFileStruct);
                        ClearAll();
                        lockTextBoxes();
                        cancelFileStructure();
                    }
                    else
                    {
                        ShowMsg(objOut.Delete(Session["FinID"].ToString(), ddlOutFileType.SelectedValue.ToString(), "Delete", ViewState["KeyValue"].ToString(), ApproveRejectStatus, HReason.Value, HRemarks.Value));
                        lblOutfileStructVal.Text = "OutFIle Structure Details Deleted Successfully and waiting for Authorisation...!";
                        lblOutfileStructVal.ForeColor = System.Drawing.Color.Green;
                        objOut.populateGrid(HttpContext.Current.Session["FinID"].ToString(), grvFileStruct);
                        ClearAll();
                        lockTextBoxes();
                        cancelFileStructure();
                    }
                   

                }
                    
                else  if (Session["MODE"].ToString() == "C")
                 {
                btnDelete.Visible = true;
                btnDelete.Text = "De-Authorize";
                ApproveRejectStatus = "R";

                 if (ddlReason.SelectedValue == "0" && txtRemarks.Text == "")
                  {
                    ddlReason.Visible = true;
                    lblReason.Visible = true;
                    lblRemarks.Visible = true;
                    txtRemarks.Visible = true;
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Reason & Remarks');", true);
                    //lblDisputeVal.Text = "Please Select Reason & Remarks";
                    btnSave.Visible = false;
                    return;
                 }
                 else
                 {
                    if  (ViewState["DelFlag"].ToString() == "P")
                    {
                        ShowMsg(objOut.Delete(Session["FinID"].ToString(), ddlOutFileType.SelectedValue.ToString(), "Delete", ViewState["KeyValue"].ToString(), ApproveRejectStatus, HReason.Value, HRemarks.Value));
                        lblOutfileStructVal.Text = "Outfile Structure Details has been Rejected";
                        lblOutfileStructVal.ForeColor = System.Drawing.Color.Red;
                    }
                    
                    else
                    {
                        ShowMsg(objOut.Save(HttpContext.Current.Session["FinID"].ToString(), ddlOutFileType.SelectedValue.ToString(), ddlRecordDesc.SelectedValue.ToString(), ddlRecordLenType.SelectedValue.ToString(), txtRecordLen.Text.Trim(), RS_txtTableName.Text.Trim(), txtFieldCharExtract.Text.Trim(), grvFileStruct.SelectedRow.Cells[7].Text, "Delete", ViewState["KeyValue"].ToString(), ApproveRejectStatus, string.Empty, txtRemarks.Text));
                        lblOutfileStructVal.Text = "Outfile Structure Details has been Rejected";
                        lblOutfileStructVal.ForeColor = System.Drawing.Color.Red;
                    }
                   
                    //objOut.GridPopulate(grvFileStruct, HttpContext.Current.Session["FinID"].ToString());
                    objOut.populateGrid(HttpContext.Current.Session["FinID"].ToString(), grvFileStruct);
                    ClearAll();
                }
                }
                else  if (HttpContext.Current.Session["MODE"].ToString() == "D")
                {
                  ShowMsg(objOut.Delete(Session["FinID"].ToString(), ddlOutFileType.SelectedValue.ToString(), "Delete", ViewState["KeyValue"].ToString(), "A", HReason.Value, HRemarks.Value));
                  lblOutfileStructVal.Text = "Outfile Structure Details Deleted Successfully";
                  lblOutfileStructVal.ForeColor = System.Drawing.Color.Green;
                  objOut.populateGrid(HttpContext.Current.Session["FinID"].ToString(), grvFileStruct);
                  ClearAll();
                  lockTextBoxes();


                }
            
        }
            
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objOut.Write("OutFileStruConfig:- -Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        private void ShowMsg(string Msg)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", false);
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            
                Response.Redirect("Recon.aspx", false);
            
        }
        protected void grvFileStruct_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlRecordDesc.Enabled = false;
            lblOutfileStructVal.Text = "";
            string getFinID = "";
            getFinID = Session["FinID"].ToString();
            objOut.AuditTrail("Config_OutfileStructConfiguration.aspx", "Cancel Button lockTextBoxes() Function Start");
            lockTextBoxes();
            if (HttpContext.Current.Session["MODE"].ToString() == "C")
            {
                btnNew.Visible = false;
                btnEdit.Visible = false;
                btnSave.Visible = true;
                btnSave.Text = "Authorize";
                btnCancel.Visible = false;
                btnDelete.Visible = true;
                btnDelete.Text = "De-Authorize";
                lblReason.Visible = false;
                ddlReason.Visible = false;
                lblRemarks.Visible = false;
                txtRemarks.Visible = false;
            }
            else
            {
                btnNew.Visible = false;
                btnEdit.Visible = true;
                btnInsert.Visible = false;
                btnSave.Visible = false;
                lblFinID.Visible = false;
                txtFinID.Visible = false;
                ddlRecordDesc.Enabled = false;
                ddlRecordLenType.Enabled = false;
               // RS_txtTableName.Enabled = false;\
                btnDelete.Visible = true;
                btnDelete.Enabled = true;
                btnSave.Text = "Update";
                txtFieldCharExtract.Enabled = false;
                lblReason.Visible = false;
                ddlReason.Visible = false;
                lblRemarks.Visible = false;
                txtRemarks.Visible = false;
               
            }
            objOut.Write("OutExtFileNameConfig:- Oracle Connection Open", Session["LogFileName"].ToString());
            //ddlRecordDesc.Enabled = true;
            //txtFieldCharExtract.Enabled = true;
            ddlOutFileType.ClearSelection();
            ddlRecordDesc.ClearSelection();
            ddlRecordLenType.ClearSelection();
           ddlOutFileType.Items.FindByValue(grvFileStruct.SelectedRow.Cells[1].Text).Selected = true;
            ddlRecordDesc.Items.FindByValue(grvFileStruct.SelectedRow.Cells[2].Text).Selected = true;
            ddlRecordLenType.Items.FindByValue(grvFileStruct.SelectedRow.Cells[3].Text).Selected = true;
            txtRecordLen.Text = grvFileStruct.SelectedRow.Cells[4].Text;
            txtFieldCharExtract.Text = grvFileStruct.SelectedRow.Cells[6].Text.Replace("&nbsp;", "");
            RS_txtTableName.Text = grvFileStruct.SelectedRow.Cells[5].Text;
            ViewState["KeyValue"] = grvFileStruct.Rows[grvFileStruct.SelectedIndex].Cells[8].Text.Replace("&nbsp;", "");
            ViewState["DelFlag"] = grvFileStruct.Rows[grvFileStruct.SelectedIndex].Cells[15].Text.Replace("&nbsp;", "");
        }
        protected void grvFileStruct_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            //e.Row.Cells[4].Style.Add("display", "none");
            if (e.Row.RowType == DataControlRowType.Header)
            {

                if (Session["MODE"].ToString() == "M")
                {
                    //e.Row.Cells[5].Style.Add("display", "none");
                    //e.Row.Cells[10].Style.Add("display", "none");
                    //e.Row.Cells[11].Style.Add("display", "none");
                    //e.Row.Cells[12].Style.Add("display", "none");
                    //e.Row.Cells[13].Style.Add("display", "none");
                    //e.Row.Cells[10].Style.Add("display", "none");
                    //e.Row.Cells[11].Style.Add("display", "none");
                }
                else if (Session["MODE"].ToString() == "C")
                {
                    //e.Row.Cells[7].Style.Add("display", "none");
                    //e.Row.Cells[12].Style.Add("display", "none");
                    //e.Row.Cells[13].Style.Add("display", "none");
                }
                else if (Session["MODE"].ToString() == "D")
                {
                    //e.Row.Cells[4].Style.Add("display", "none");
                    //e.Row.Cells[9].Style.Add("display", "none");
                    //e.Row.Cells[10].Style.Add("display", "none");
                    //e.Row.Cells[11].Style.Add("display", "none");
                    //e.Row.Cells[12].Style.Add("display", "none");
                    //e.Row.Cells[13].Style.Add("display", "none");
                    //e.Row.Cells[14].Style.Add("display", "none");
                    //e.Row.Cells[15].Style.Add("display", "none");
                }
                
            }
        }
        private void cancelFileStructure()
        {
            ddlRecordDesc.ClearSelection();
            ddlOutFileType.ClearSelection();
            ddlRecordLenType.ClearSelection();
            txtRecordLen.Text = string.Empty;
            txtFieldCharExtract.Text = string.Empty;
            btnInsert.Visible = true;
            btnCancel.Visible = true;
            btnSave.Visible = false;
            btnDelete.Visible = false;
            ddlRecordDesc.Enabled = true;
            //grvFileStruct.SelectedIndex = -1;
            RS_txtTableName.Text = string.Empty;
        }
        private void PopulateRecordDes()
        {
            ddlRecordDesc.Items.Clear();
            ddlRecordDesc.Items.Add("--Select--");
            ddlRecordDesc.Items.Add(new ListItem("Header", "H"));
            ddlRecordDesc.Items.Add(new ListItem("Detail", "D"));
            ddlRecordDesc.Items.Add(new ListItem("Footer", "F"));
            ////db.SqlCmd.CommandText = "SELECT RECORD_DESC,RECORD_TYPE FROM RECON_OUTPUT_FILE_STRUCTURE_CONFIG WHERE FIN_ID ='" + ddlFinName.SelectedValue.Trim() + "' AND ENTITY_ID='" + ddlEntityName.SelectedValue.Trim() + "' AND DEVICE_TYPE='" + ddlDeviceType.SelectedValue + "' AND FILE_TYPE='" + ddlFileType.SelectedValue.Trim() + "' ORDER BY RECORD_DESC";
            ////db.SqlCmd.CommandText = "SELECT A.FIN_ID,A.ENTITY_ID,A.FILEGEN_ID,A.DEVICE_TYPE,A.RECORD_TYPE,A.RECORD_DESC,A.RECORD_LEN_TYPE,A.RECORD_SEPCHAR_EXTRACT,A.RECORD_LEN, TBL_MAP,A.FIELD_SEPCHAR_EXTRACT,A.FILE_TYPE,A.OUTFILETYPE_ID,A.FILEGEN_TYPE,A.FILENAME_START,A.FILENAME_DATE,A.FILENAME_EXT FROM RECON_OUTPUT_FILE_STRUCTURE_CONFIG A,RECON_FILEGEN_MASTER B WHERE A.FIN_ID='" + ddlFinName.SelectedValue.Trim() + "' AND A.FIN_ID=B.FIN_ID AND A.ENTITY_ID='" + ddlEntityName.SelectedValue.Trim() + "' AND A.DEVICE_TYPE = '" + ddlDeviceType.SelectedValue + "' AND A.FILEGEN_ID='" + ddlFileType.SelectedValue.ToString() + "' AND A.FILEGEN_ID=b.FILEGEN_ID ORDER BY A.RECORD_DESC ";
            //db.SqlCmd.CommandText = "SELECT A.FIN_ID,A.ENTITY_ID,A.FILEGEN_ID,A.DEVICE_TYPE,A.RECORD_TYPE,A.RECORD_DESC,A.RECORD_LEN_TYPE,A.RECORD_SEPCHAR_EXTRACT,A.RECORD_LEN, TBL_MAP,A.FIELD_SEPCHAR_EXTRACT,A.FILE_TYPE,A.OUTFILETYPE_ID,A.FILEGEN_TYPE,A.FILENAME_START,A.FILENAME_DATE,A.FILENAME_EXT FROM RECON_OUTPUT_FILE_STRUCTURE_CONFIG A,RECON_FILEGEN_MASTER B WHERE A.FIN_ID='" + ddlFinName.SelectedValue.Trim() + "' AND A.FIN_ID=B.FIN_ID AND A.ENTITY_ID='" + ddlEntityName.SelectedValue.Trim() + "' AND A.DEVICE_TYPE = '" + ddlDeviceType.SelectedValue + "' AND A.FILEGEN_ID='" + ddlOutFileType.SelectedValue.ToString() + "' AND A.FILEGEN_ID=b.FILEGEN_ID ORDER BY A.RECORD_DESC ";
            //activityLog.Write("FileStruConfig:- on Executing: " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
            //SqlDataReader Dr = db.SqlCmd.ExecuteReader();
            //if (Dr.HasRows == true)
            //{
            //    while (Dr.Read())
            //    {
            //        ddlRecordDesc.Items.Remove(new ListItem(Dr["RECORD_DESC"].ToString().Trim(), Dr["RECORD_TYPE"].ToString().Trim()));
            //    }
            //}
            //Dr.Dispose();
            //Dr.Close();
            if ((HttpContext.Current.Session["General_DB"].ToString()) == "1")
            {
                OracleDataReader Dr = objOut.Oracle_PopulateRecordDes(HttpContext.Current.Session["FinID"].ToString(),"","","");
                if (Dr.HasRows == true)
                {
                    while (Dr.Read())
                    {
                        ddlRecordDesc.Items.Remove(new ListItem(Dr["RECORD_DESC"].ToString().Trim(), Dr["RECORD_TYPE"].ToString().Trim()));
                    }
                }
                Dr.Dispose();
                Dr.Close();
            }
            else
            {
                //SqlDataReader Dr = objOut.PopulateRecordDes(HttpContext.Current.Session["FinID"].ToString(), ddlEntityName.SelectedValue.Trim(), ddlDeviceType.SelectedValue.Trim(), ddlOutFileType.SelectedValue.ToString());
                //if (Dr.HasRows == true)
                //{
                //    while (Dr.Read())
                //    {
                //        ddlRecordDesc.Items.Remove(new ListItem(Dr["RECORD_DESC"].ToString().Trim(), Dr["RECORD_TYPE"].ToString().Trim()));
                //    }
                //}
                //Dr.Dispose();
                //Dr.Close();
            }

        }
        private void populateGrid()
        {
            try
            {
                grvFileStruct.Visible = true;
                ////db.SqlFillDataSet("SELECT FIN_ID,ENTITY_ID,DEVICE_TYPE,RECORD_TYPE,RECORD_DESC,RECORD_LEN_TYPE,RECORD_SEPCHAR_EXTRACT,RECORD_LEN, TBL_MAP,FIELD_SEPCHAR_EXTRACT,FILE_TYPE,OUTFILETYPE_ID,FILEGEN_TYPE,FILENAME_START,FILENAME_DATE,FILENAME_EXT FROM RECON_OUTPUT_FILE_STRUCTURE_CONFIG WHERE FIN_ID='" + ddlFinName.SelectedValue + "' AND ENTITY_ID='" + ddlEntityName.SelectedValue.Trim() + "' AND DEVICE_TYPE = '" + ddlDeviceType.SelectedValue + "' AND FILE_TYPE='" + ddlFileType.SelectedValue.Trim() + "'");
                //db.SqlFillDataSet("SELECT FIN_ID,ENTITY_ID,DEVICE_TYPE,RECORD_TYPE,RECORD_DESC,RECORD_LEN_TYPE,RECORD_SEPCHAR_EXTRACT,RECORD_LEN, TBL_MAP,FIELD_SEPCHAR_EXTRACT,FILE_TYPE,OUTFILETYPE_ID,FILEGEN_TYPE,FILENAME_START,FILENAME_DATE,FILENAME_EXT FROM RECON_OUTPUT_FILE_STRUCTURE_CONFIG WHERE FIN_ID='" + ddlFinName.SelectedValue + "' AND ENTITY_ID='" + ddlEntityName.SelectedValue.Trim() + "' AND DEVICE_TYPE = '" + ddlDeviceType.SelectedValue + "' AND FILE_TYPE='" + ddlOutFileType.SelectedValue.Trim() + "'");
                //if (db.SqlDS.Tables[0].Rows.Count > 0)
                //{
                //    grvFileStruct.DataSource = db.SqlDS.Tables[0];
                //    grvFileStruct.DataBind();
                //}
                //else
                //{
                //    grvFileStruct.Visible = false;
                //}
                ////////DataSet ds = objOut.populateGrid(HttpContext.Current.Session["FinID"].ToString(), ddlEntityName.SelectedItem.ToString(), ddlDeviceType.SelectedValue, ddlFileType.SelectedItem.ToString());
                ////////if (ds.Tables[0].Rows.Count > 0)
                ////////{
                ////////    grvFileStruct.DataSource = ds.Tables[0];
                ////////    grvFileStruct.DataBind();
                ////////}
                ////////else
                ////////{
                ////////    grvFileStruct.Visible = false;
                ////////}
                PopulateRecordDes();
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objOut.Write("OutFileStruConfig:- -Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        //private bool checkDetail(string eventType)
        //{
        //    //db.SqlCmd.CommandText = "SELECT TBL_FLD_MAP FROM RECON_OUTPUT_FILE_FIELD_CONFIG WHERE RECORD_TYPE='" + ddlRecordDesc.SelectedItem.Text.Trim().Substring(0, 1) + "' AND FIN_ID ='" + ddlFinName.SelectedValue.Trim() + "' AND ENTITY_ID='" + ddlEntityName.SelectedValue.Trim() + "' AND DEVICE_TYPE='" + ddlDeviceType.SelectedValue + "'";
        //    //activityLog.Write("FileStruConfig:- on Executing: " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
        //    //SqlDataReader drCheckDetail = db.SqlCmd.ExecuteReader();

        //    if ((HttpContext.Current.Session["General_DB"].ToString()) == "1")
        //    {
        //        OracleDataReader drCheckDetail = objOut.Oracle_checkDetail(HttpContext.Current.Session["FinID"].ToString(),"","", ddlRecordDesc.SelectedValue.Trim());
        //        if (eventType == "Update")
        //        {
        //            while (drCheckDetail.Read())
        //            {
        //                string[] splitTables = drCheckDetail["TBL_FLD_MAP"].ToString().Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
        //                for (int cntSplitTables = 0; cntSplitTables < splitTables.Length; cntSplitTables++)
        //                {
        //                    string[] splitTableName = splitTables[cntSplitTables].ToString().Split(new char[] { '.' }, StringSplitOptions.RemoveEmptyEntries);
        //                    for (int cntCbl = 0; cntCbl < cblTableName.Items.Count; cntCbl++)
        //                    {
        //                        if (splitTableName[0].Trim().ToUpper() == cblTableName.Items[cntCbl].Text)
        //                        {
        //                            if (cblTableName.Items[cntCbl].Selected == false)
        //                            {
        //                                return false;
        //                            }
        //                        }
        //                    }
        //                }
        //            }
        //        }
        //        if (eventType == "Delete")
        //        {
        //            if (drCheckDetail.Read())
        //            {
        //                return false;
        //            }
        //        }
        //        drCheckDetail.Dispose();
        //        //db.SqlCommmandDispose();
        //        return true;
        //    }
        //    else
        //    {
        //        //SqlDataReader drCheckDetail = objOut.checkDetail(HttpContext.Current.Session["FinID"].ToString(), ddlEntityName.SelectedValue.Trim(), ddlDeviceType.SelectedValue.Trim(), ddlRecordDesc.SelectedValue.Trim());
        //        if (eventType == "Update")
        //        {
        //            //while (drCheckDetail.Read())
        //            {
        //                //string[] splitTables = drCheckDetail["TBL_FLD_MAP"].ToString().Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
        //                //for (int cntSplitTables = 0; cntSplitTables < splitTables.Length; cntSplitTables++)
        //                {
        //                    //string[] splitTableName = splitTables[cntSplitTables].ToString().Split(new char[] { '.' }, StringSplitOptions.RemoveEmptyEntries);
        //                    for (int cntCbl = 0; cntCbl < cblTableName.Items.Count; cntCbl++)
        //                    {
        //                        //if (splitTableName[0].Trim().ToUpper() == cblTableName.Items[cntCbl].Text)
        //                        //{
        //                        //    if (cblTableName.Items[cntCbl].Selected == false)
        //                        //    {
        //                        //        return false;
        //                        //    }
        //                        //}
        //                    }
        //                }
        //            }
        //        }
        //        if (eventType == "Delete")
        //        {
        //            //if (drCheckDetail.Read())
        //            //{
        //            //    return false;
        //            //}
        //        }
        //        //drCheckDetail.Dispose();
        //        //db.SqlCommmandDispose();
        //        return true;
        //    }
        //}
        //protected void DDLFileType_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    grvFileStruct.Visible = false;
        //    cancelFileStructure();
        //    if (ddlOutFileType.SelectedValue != "--Select--")
        //    {
        //        string SearchKey = string.Empty;
        //        btnInsert.Visible = true;
        //        btnCancel.Visible = true;
        //        grvFileStruct.Visible = true;
        //        //db.SqlConnectionOpen();
        //        populateGrid();
        //        cblTableName.Items.Clear();
        //        //db.SqlCmd.CommandText = "SELECT ENTITY_TYPE FROM RECON_ENTITY WHERE ENTITY_ID='" + ddlEntityName.SelectedValue + "'";
        //        //string flag = Convert.ToString(db.SqlCmd.ExecuteScalar());
        //       // string flag = objOut.DDLFileType_SelectedIndexChanged(ddlEntityName.SelectedItem.ToString());
        //        //if (flag == "N")
        //           // SearchKey = "MEMBER";
        //        //else
        //            //SearchKey = ddlEntityName.SelectedItem.Text;
        //        ////db.SqlCmd.CommandText = "SELECT NAME[TNAMES] FROM SYSOBJECTS WHERE (TYPE='V' OR TYPE='U') AND NAME LIKE '%" + Session["FinID"] + "'";
        //        //db.SqlCmd.CommandText = "SELECT NAME[TNAMES] FROM SYSOBJECTS WHERE (TYPE='V' OR TYPE='U')";
        //        //SqlDataReader drTblName = db.SqlCmd.ExecuteReader();
        //        //while (drTblName.Read())
        //        //{
        //        //    if (drTblName["TNAMES"].ToString().Contains(","))
        //        //    {
        //        //        string[] splitTables = drTblName["TNAMES"].ToString().Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

        //        //        for (int cntSplitTables = 0; cntSplitTables < splitTables.Length; cntSplitTables++)
        //        //        {
        //        //            if (splitTables[cntSplitTables].ToString().Contains(SearchKey.Trim()))
        //        //                cblTableName.Items.Add(new ListItem(splitTables[cntSplitTables].ToString(), splitTables[cntSplitTables].ToString()));
        //        //        }
        //        //    }
        //        //    else
        //        //    {
        //        //        // if (drTblName["TNAMES"].ToString())//.Contains(SearchKey.Trim()))
        //        //        cblTableName.Items.Add(new ListItem(drTblName["TNAMES"].ToString(), drTblName["TNAMES"].ToString()));
        //        //    }
        //        //}
        //        //drTblName.Dispose();
        //        //db.SqlCommmandDispose();
        //        //db.SqlConnectionClose();
        //        if (HttpContext.Current.Session["General_DB"].ToString() == "1")
        //        {
        //            OracleDataReader drTblName = objOut.Oracle_DDLFileType();
        //            while (drTblName.Read())
        //            {
        //                if (drTblName["TNAME"].ToString().Contains(","))
        //                {
        //                    string[] splitTables = drTblName["TNAME"].ToString().Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

        //                    for (int cntSplitTables = 0; cntSplitTables < splitTables.Length; cntSplitTables++)
        //                    {
        //                        if (splitTables[cntSplitTables].ToString().Contains(SearchKey.Trim()))
        //                            cblTableName.Items.Add(new ListItem(splitTables[cntSplitTables].ToString(), splitTables[cntSplitTables].ToString()));
        //                    }
        //                }
        //                else
        //                {
        //                    // if (drTblName["TNAMES"].ToString())//.Contains(SearchKey.Trim()))
        //                    cblTableName.Items.Add(new ListItem(drTblName["TNAME"].ToString(), drTblName["TNAME"].ToString()));
        //                }
        //            }
        //            drTblName.Dispose();
        //        }
        //        else
        //        {
        //            SqlDataReader drTblName = objOut.DDLFileType();
        //            while (drTblName.Read())
        //            {
        //                if (drTblName["TNAMES"].ToString().Contains(","))
        //                {
        //                    string[] splitTables = drTblName["TNAMES"].ToString().Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

        //                    for (int cntSplitTables = 0; cntSplitTables < splitTables.Length; cntSplitTables++)
        //                    {
        //                        if (splitTables[cntSplitTables].ToString().Contains(SearchKey.Trim()))
        //                            //cblTableName.Items.Add(new ListItem(splitTables[cntSplitTables].ToString(), splitTables[cntSplitTables].ToString()));
        //                    }
        //                }
        //                else
        //                {
        //                    // if (drTblName["TNAMES"].ToString())//.Contains(SearchKey.Trim()))
        //                    //cblTableName.Items.Add(new ListItem(drTblName["TNAMES"].ToString(), drTblName["TNAMES"].ToString()));
        //                }
        //            }
        //            drTblName.Dispose();
        //        }
        //    }
        //}
        protected void ddlRecordLenType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlRecordLenType.SelectedIndex == 2)
                txtFieldCharExtract.Enabled = true;
            else
                txtFieldCharExtract.Enabled = false;
        }
        protected void ddlOutFileType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlOutFileType.SelectedValue != "0")
            {
                grvFileStruct.Enabled = true;

                grvFileStruct.SelectedIndex = -1;

            }
            grvFileStruct.Visible = true;
            objOut.GridPopulate(grvFileStruct, HttpContext.Current.Session["FinID"].ToString()); 
            
        }
        public void BindTableName()
        {
            objOut.GetTableName();
            if (Session["PFinId"].ToString() == "" || Session["PFinId"].ToString() == string.Empty)
            {
                RS_txtTableName.SearchString = "PROC_RECON_SEARCH<%%>," + Session["FinId"].ToString() + "," + Session["FinId"].ToString() + ",TBL_NAME";
            }
            else
            {
                RS_txtTableName.SearchString = "PROC_RECON_SEARCH<%%>," + Session["FinId"].ToString() + "," + Session["PFinId"].ToString() + ",TBL_NAME";
            }
            RS_txtTableName.BindColums = "NAME";
            RS_txtTableName.BindColums = RS_txtTableName.ClientID;
            //RS_txtTableName.GridWidth = 300;
            //RS_txtTableName.GridHeight = 120;
            RS_txtTableName.BindColPosition = 0;

        }
        public void ClearAll()
        {
            lockTextBoxes();
            objOut.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());
            if (HttpContext.Current.Session["MODE"].ToString() == "C")
            {
                txtFinID.Text = string.Empty;
                ddlOutFileType.SelectedIndex = -1;
                ddlRecordDesc.SelectedIndex = -1;
                ddlRecordLenType.SelectedIndex = -1;
                txtFieldCharExtract.Text = string.Empty;
                txtRecordLen.Text = string.Empty;
                lblFinID.Visible = false;
                txtFinID.Visible = false;
                btnNew.Visible = false;
                btnEdit.Visible = false;
                btnSave.Visible = true;
                btnDelete.Visible = false;
                btnSave.Text = "Authorize";
                btnSave.Enabled = false;
                btnCancel.Visible = true;
                btnCancel.Text = "De-Authorize";
                btnCancel.Enabled = false;
                grvFileStruct.Enabled = true;
                grvFileStruct.SelectedIndex = -1;
            }
            else
            {
                ddlOutFileType.Focus();
                txtFinID.Text = string.Empty;
                ddlOutFileType.SelectedIndex = -1;
                ddlRecordDesc.SelectedIndex = -1;
                ddlRecordLenType.SelectedIndex = -1;
                txtFieldCharExtract.Text = string.Empty;
                txtRecordLen.Text = string.Empty;
                lblFinID.Visible = false;
                txtFinID.Visible = false;
                btnNew.Visible = true;
                btnEdit.Visible = false;
                btnCancel.Visible = true;
                btnSave.Visible = false;
                btnDelete.Visible = false;
                grvFileStruct.Enabled = true;
                ddlOutFileType.SelectedIndex = -1;
                txtRecordLen.Text = string.Empty;
               
                grvFileStruct.SelectedIndex = -1;
            }
            btnNew.Visible = true;
            btnEdit.Visible = false;
            btnSave.Visible = false;
            btnDelete.Visible = false;
            ddlOutFileType.SelectedIndex = -1;
            ddlRecordDesc.SelectedIndex = -1;
            ddlOutFileType.SelectedIndex = -1;
            ddlRecordLenType.SelectedIndex = -1;

            txtFieldCharExtract.Text = string.Empty;
            txtRecordLen.Text = string.Empty;
            grvFileStruct.Enabled = true;
        }
        void lockTextBoxes()
        {
            ddlOutFileType.Enabled = false;
            ddlRecordDesc.Enabled = false;
            ddlRecordLenType.Enabled = false;
            txtFieldCharExtract.Enabled = false;
            txtRecordLen.Enabled = false;

            lblReason.Visible = false;
            ddlReason.Visible = false;
            lblRemarks.Visible = false;
            txtRemarks.Visible = false;
        }
        void unlockTextBoxes()
        {
            ddlOutFileType.Enabled = true;
            ddlRecordDesc.Enabled = true;
            ddlRecordLenType.Enabled = true;
            txtFieldCharExtract.Enabled = true;
            txtRecordLen.Enabled = true;

            lblReason.Visible = false;
            ddlReason.Visible = false;
            lblRemarks.Visible = false;
            txtRemarks.Visible = false;
        }
        protected void btnNew_Click(object sender, EventArgs e)
        {
            ClearAll();
            unlockTextBoxes();
            ddlOutFileType.Focus();
            lblReason.Visible = false;
            btnInsert.Text = "Save";
            ddlReason.Visible = false;
            lblRemarks.Visible = false;
            txtRemarks.Visible = false;
            grvFileStruct.Enabled = false;
            //ViewState["Save_Flag"] = "";
            btnNew.Visible = false;
            btnEdit.Visible = false;
            btnInsert.Visible = true;
            btnSave.Visible = false;
            btnDelete.Visible = false;
            //ViewState["Save_Flag"] = "Insert";
            ViewState["Save_FlagFin"] = 1;
        }
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            int Save_Flag = 0;
            unlockTextBoxes();
            grvFileStruct.Enabled = false;
            btnNew.Visible = false;
            btnDelete.Visible = false;
            btnEdit.Visible = false;
            btnSave.Visible = true;
            ddlOutFileType.Enabled = true;
            ddlRecordDesc.Enabled = true;
            ddlRecordLenType.Enabled = true;
            txtFieldCharExtract.Enabled = true;
            txtRecordLen.Enabled = true;
            Save_Flag = 2;
            ViewState["Save_FlagFin"] = Save_Flag;
        }
    }
}