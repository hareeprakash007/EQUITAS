using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Data.SqlClient;
using Recon_Configuration;

namespace StarRecon
{
    public partial class Config_File : System.Web.UI.Page
    {
        string Msg = string.Empty;
        string DeleteStatus = string.Empty;
        BL_Config_File obj = new BL_Config_File();
        

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            if (!IsPostBack)
            {                
                HtmlGenericControl DivContent = (HtmlGenericControl)Master.FindControl("DivMasterContent");
                DivContent.Style.Add("height", "600px");
                hfUpdateFlagFileStruct.Value = string.Empty;
                BindInputSource();
                BindFileId();
                obj.ModuleIdPopulation(ddlModuleName);
                BindTxnMode();
                BindRecordDesc();
                BindRecordDeviceType();
                BindRecordDesc_FileField();
                BindDateFormat();
                BindGrid_FileStructure(ddlFileId.SelectedValue);
                BindEncryptMode();
                obj.BindReasonCode(ddlReason, Session["FinId"].ToString(), "");
                obj.BindReasonCode(ddlReasonCode, Session["FinId"].ToString(), "");
                BindGrid_FileField();
                lockbutton();
                //ddlReason.Visible = false;
                //txtRemarks.Visible = false;
                //tdReasonCode.Visible = false;
                //tdReasonCodeColon.Visible = false;
                //tdRemarks.Visible = false;
                //tdRemarksColon.Visible = false;
                //reasoncolon.Visible = false;
                //RemarkColon.Visible = false;
                //ddlReasonCode.Visible = false;
                //txtRemark.Visible = false;
                //reason.Visible = false;
                //Remark.Visible = false;
                Panelreason.Visible = false;
                PanelFilestructurereason.Visible=false;

                if (Session["Mode"].ToString() == "C")
                {
                    //ddlReason.Visible = true;
                    //txtRemarks.Visible = true;
                    //tdReasonCode.Visible = true;
                    //tdReasonCodeColon.Visible = true;
                    //tdRemarks.Visible = true;
                    //tdRemarksColon.Visible = true;
                    //reasoncolon.Visible = true;
                    //RemarkColon.Visible = true;
                    //ddlReasonCode.Visible = true;
                    //txtRemark.Visible = true;
                    btnFileIdClear.Visible = true;
                    BindGrid_FileStructure(ddlFileId.SelectedValue);
                }
                
            }
        }
        /*****File Id **************/
        private void BindFileId()
        {

            DataTable dt = obj.BindFileId(ddlSourceType.SelectedValue, Session["Mode"].ToString());
            ddlFileId.DataSource = dt;
            ddlFileId.DataValueField = "SOURCE_ID";
            ddlFileId.DataTextField = "SOURCE_DESC";
            ddlFileId.DataBind();
            ddlFileId.Items.Insert(0, new ListItem("--New--", "0"));
            ddlFileId.SelectedIndex = 0;
        }
        private void BindInputSource()
        {
            try
            {
                DataTable dt = obj.BindInputSource();
                ddlSourceType.DataSource = dt;
                ddlSourceType.DataTextField = "SOURCE_NAME";
                ddlSourceType.DataValueField = "ID";
                ddlSourceType.DataBind();
                ddlSourceType.Items.FindByText("File").Selected = true;
            }

            catch (Exception ex)
            {
                lblMsg.Text = ex + "Source Name is not configured !!";
            }
        }


        protected void ddlEncrypt_SelectedIndexChanged(object sender, EventArgs e)
        {
        }


        //ddlRecordType
        protected void ddlFileId_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindRecordDesc();
            BindEncryptMode();
            BindGrid_FileStructure(ddlFileId.SelectedValue);
            BindRecordDesc_FileField();
            BindGrid_FileField();
            Status(ddlFileId.SelectedValue);
            ClearFileStructure();
            ScriptManager.RegisterStartupScript(this, GetType(), "ClearFields", "ClearFileField('Client');", true);
        }

        private void Status(string FileId)
        {
            if (FileId != "0")
            {
                DataTable dt = obj.statusfileid(FileId);
                String result = (dt.Rows[0]["STATUS"].ToString());
                if (result == "E")
                {
                    rbtnStatus.Items[0].Selected = true;
                }
                else if (result == "D")
                {
                    rbtnStatus.Items[1].Selected = true;
                }
            }
        }
        protected void btnFileIdClear_Click(object sender, EventArgs e)
        {
            ClearAllControls();
        }
        /**********  File Structure   *************/
        private void BindGrid_FileStructure(string FileId)
        {
            
            DataTable dt = obj.BindGrid_FileStructure(FileId);
            gvFileStructure.DataSource = dt;
            gvFileStructure.DataBind();
        }
        private void BindGrid_FileStructure()
        {
            DataTable dt = obj.BindGrid_FileStructure();
            gvFileStructure.DataSource = dt;
            gvFileStructure.DataBind();
        }
        private void BindTxnMode()
        {
            DataTable dt = obj.BindTxnMode();
            ddlTxnMode.DataSource = dt;
            ddlTxnMode.DataValueField = "MODE_ID";
            ddlTxnMode.DataTextField = "MODE_NAME";
            ddlTxnMode.DataBind();
            ddlTxnMode.Items.Insert(0, new ListItem("--Select--", "0"));
            ddlTxnMode.SelectedIndex = 0;
        }
        private void BindRecordDesc()
        {
            DataTable dt = obj.BindRecordDesc(ddlFileId.SelectedValue);
            ddlRecordType.DataSource = dt;
            ddlRecordType.DataValueField = "RECORD_VAL";
            ddlRecordType.DataTextField = "RECORD_DESC";
            ddlRecordType.DataBind();
            ddlRecordType.Items.Insert(0, new ListItem("--Select--", "0"));
            ddlRecordType.SelectedIndex = 0;
        }

        private void BindRecordDeviceType()
        {
          //  DataTable dt = obj.BindRecordDeviceType();
        //    ddlDeviceType.DataSource = dt;
        //    ddlDeviceType.DataValueField = "DEVICE_ID";
        //    ddlDeviceType.DataTextField = "DEVICE_NAME";
        //    ddlDeviceType.DataBind();
        //    ddlDeviceType.Items.Insert(0, new ListItem("--Select--", "0"));
        //    ddlDeviceType.SelectedIndex = 0;
        }

        private void BindEncryptMode()
        {
            DataTable dt = obj.BindEncryptMode(ddlFileId.SelectedValue);
            ddlEncrypt.DataSource = dt;
            ddlEncrypt.DataValueField = "ENCRYPT_ID";
            ddlEncrypt.DataTextField = "ENCRYPT_NAME";
            ddlEncrypt.DataBind();
            ddlEncrypt.Items.Insert(0, new ListItem("--None--", "0"));
            ddlEncrypt.SelectedIndex = 0;
        }

        protected void btnFileStructSave_Click(object sender, EventArgs e)
        {
            string FileId = string.Empty;
            string ARStatus = string.Empty;

            if (Session["Mode"].ToString() == "M") { ARStatus = "P"; }
            else if (Session["Mode"].ToString() == "C") { ARStatus = "A"; }
            else if (Session["Mode"].ToString() == "D") { ARStatus = "A"; }

            if (hfUpdateFlagFileStruct.Value.Trim() == "")
            {
                if (ddlFileId.SelectedValue.Trim() == "0")
                {
                    ShowMsg(obj.ManipulateFileStruct(string.Empty, string.Empty, txtFileDesc.Text.Trim(), ddlSourceType.SelectedValue.Trim(), rbtnStatus.SelectedValue.Trim(), ddlRecordType.SelectedValue.Trim(), ddlTxnMode.SelectedValue.Trim(), rbtnTxnIdentifier.SelectedValue.Trim(), rbtnRecordMode.SelectedValue.Trim(), ddlTxnSplitBy.SelectedValue.Trim(), txtNoOfLine.Text.Trim(), txtRecordLength.Text.Trim(), txtUploadSeperator.Text.Trim(), txtFieldSeperator.Text.Trim(), txtTxnSeperator.Text.Trim(), txtStartingIdentifier.Text.Trim().ToUpper(), txtEndingIdentifier.Text.Trim().ToUpper(), txtTxnBreakers.Text.Trim().ToUpper(), ddlReason.SelectedValue, txtRemark.Text, "InsertFirst", out FileId, ddlEncrypt.SelectedValue, ARStatus,ddlModuleName.SelectedValue));                    
                    BindFileId();
                    ddlFileId.SelectedValue = FileId;
                    string fieldid = ddlFileId.SelectedValue;
                    if (fieldid == "0")
                    {
                        BindGrid_FileStructure();
                    }
                    else if (fieldid != "0")
                    {
                        BindGrid_FileStructure(ddlFileId.SelectedValue);
                    }
                }
                else
                {
                    ShowMsg(obj.ManipulateFileStruct(string.Empty, ddlFileId.SelectedValue, txtFileDesc.Text.Trim(), ddlSourceType.SelectedValue.Trim(), rbtnStatus.SelectedValue.Trim(), ddlRecordType.SelectedValue.Trim(), ddlTxnMode.SelectedValue.Trim(), rbtnTxnIdentifier.SelectedValue.Trim(), rbtnRecordMode.SelectedValue.Trim(), ddlTxnSplitBy.SelectedValue.Trim(), txtNoOfLine.Text.Trim(), txtRecordLength.Text.Trim(), txtUploadSeperator.Text.Trim(), txtFieldSeperator.Text.Trim(), txtTxnSeperator.Text.Trim(), txtStartingIdentifier.Text.Trim().ToUpper(), txtEndingIdentifier.Text.Trim().ToUpper(), txtTxnBreakers.Text.Trim().ToUpper(), ddlReason.SelectedValue, txtRemark.Text, "Insert", out FileId, ddlEncrypt.SelectedValue, ARStatus, ddlModuleName.SelectedValue));
                    BindGrid_FileStructure(ddlFileId.SelectedValue);
                }
            }
            else
            {
                ShowMsg(obj.ManipulateFileStruct(hfUpdateFlagFileStruct.Value.Trim(), ddlFileId.SelectedValue, txtFileDesc.Text.Trim(), ddlSourceType.SelectedValue.Trim(), rbtnStatus.SelectedValue.Trim(), ddlRecordType.SelectedValue.Trim(), ddlTxnMode.SelectedValue.Trim(), rbtnTxnIdentifier.SelectedValue.Trim(), rbtnRecordMode.SelectedValue.Trim(), ddlTxnSplitBy.SelectedValue.Trim(), txtNoOfLine.Text.Trim(), txtRecordLength.Text.Trim(), txtUploadSeperator.Text.Trim(), txtFieldSeperator.Text.Trim(), txtTxnSeperator.Text.Trim(), txtStartingIdentifier.Text.Trim().ToUpper(), txtEndingIdentifier.Text.Trim().ToUpper(), txtTxnBreakers.Text.Trim().ToUpper(), ddlReason.SelectedValue, txtRemark.Text, "Update", out FileId, ddlEncrypt.SelectedValue, ARStatus, ddlModuleName.SelectedValue));
                BindGrid_FileStructure(ddlFileId.SelectedValue);
            }
            //ShowMsg(Msg);
            hfUpdateFlagFileStruct.Value = string.Empty;
            ClearFileStructure();
            BindRecordDesc();
            BindRecordDesc_FileField();
        }
        protected void gvFileStructure_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            string Key = gvFileStructure.DataKeys[e.RowIndex].Value.ToString();
            string FileId = string.Empty;
            string ARStatus = string.Empty;

            if (Session["Mode"].ToString() == "M") { ARStatus = "P"; }
            else if (Session["Mode"].ToString() == "C") { ARStatus = "A"; }
            else if (Session["Mode"].ToString() == "D") { ARStatus = "A"; }

            Msg = obj.ManipulateFileStruct(Key, ddlFileId.SelectedValue, txtFileDesc.Text.Trim(), ddlSourceType.SelectedValue.Trim(), string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, ddlReason.SelectedValue, txtRemarks.Text, "Delete", out FileId, ddlEncrypt.SelectedValue, ARStatus, ddlModuleName.SelectedValue);
            ShowMsg(Msg);
            hfUpdateFlagFileStruct.Value = string.Empty;
            BindRecordDesc();
            BindRecordDesc_FileField();
            ClearFileStructure();
            BindGrid_FileStructure(ddlFileId.SelectedValue);
            BindGrid_FileField();
        }
        protected void gvFileStructure_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                e.Row.Cells[0].Text = "Edit";
                e.Row.Cells[2].Style.Add("display", "none");
                if (Session["Mode"].ToString() == "C") {
                    e.Row.Cells[1].Style.Add("display", "none");
                    e.Row.Cells[0].Text = "Select";
                }
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[2].Style.Add("display", "none");
                if (Session["Mode"].ToString() == "C") { e.Row.Cells[1].Style.Add("display", "none"); }
                e.Row.Cells[0].Attributes.Add("onclick", "return FillFileStruct('" + e.Row.Cells[2].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[3].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[4].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[5].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[6].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[7].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[8].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[9].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[10].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[11].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[12].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[13].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[14].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[15].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[23].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[24].Text.Replace("&nbsp;", "") + "');");
                //ddlEncrypt.SelectedValue = e.Row.Cells[23].Text.Replace("&nbsp;", "");
                //ViewState["Record Desc"] = e.Row.Cells[2].Text;
            }
            if (Session["Mode"].ToString() == "C") { ddlEncrypt.Enabled = false; }
            else { ddlEncrypt.Enabled = true; }

            
        }
        private void ClearFileStructure()
        {
            ddlRecordType.SelectedIndex = 0;
            ddlTxnMode.SelectedIndex = 0;
            rbtnTxnIdentifier.SelectedValue = "N";
            rbtnRecordMode.SelectedValue = "F";
            ddlTxnSplitBy.SelectedIndex = 0;
            txtNoOfLine.Text = string.Empty;
            txtRecordLength.Text = string.Empty;
            txtUploadSeperator.Text = string.Empty;
            txtFieldSeperator.Text = string.Empty;
            txtTxnSeperator.Text = string.Empty;
            txtStartingIdentifier.Text = string.Empty;
            txtEndingIdentifier.Text = string.Empty;
            txtTxnBreakers.Text = string.Empty;
            btnFileFieldSave.Text = "Save";
            //ddlDeviceType.SelectedIndex = 0;
            //rblFullback.SelectedValue = "N";
            //rblPartialRollback.SelectedValue = "N";
            hfUpdateFlagFileStruct.Value = "";
        }
        /**********  File Field   *************/
        private void BindDateFormat()
        {
            DataTable dt = obj.BindDateFormat();
            ddlDateFormat.DataSource = dt;
            ddlDateFormat.DataValueField = "ID";
            ddlDateFormat.DataTextField = "DATE_FORMAT";
            ddlDateFormat.DataBind();
            ddlDateFormat.Items.Insert(0, new ListItem("None", "0"));
            ddlDateFormat.SelectedIndex = 0;
        }
        private void BindGrid_FileField()
        {
            DataTable dt=new DataTable();
            dt = obj.BindGrid_FileField(ddlFileId.SelectedValue, ddlRecordTypeFileField.SelectedValue);
            gvFileField.DataSource = dt;
            gvFileField.DataBind();
        }
        private void BindRecordDesc_FileField()
        {
            
            DataTable dt = obj.BindRecordDesc_FileField(ddlFileId.SelectedValue);
            ddlRecordTypeFileField.DataSource = dt;
            ddlRecordTypeFileField.DataValueField = "RECORD_VAL";
            ddlRecordTypeFileField.DataTextField = "RECORD_DESC";
            ddlRecordTypeFileField.DataBind();
            ddlRecordTypeFileField.Items.Insert(0, new ListItem("--Select--", "0"));
            ddlRecordTypeFileField.SelectedIndex = 0;
        }
        protected void btnFileFieldSave_Click(object sender, EventArgs e)
        {

            string ARStatus = string.Empty;

            if (Session["Mode"].ToString() == "M") { ARStatus = "P"; }
            else if (Session["Mode"].ToString() == "C") { ARStatus = "A"; }
            else if (Session["Mode"].ToString() == "D") { ARStatus = "A"; }

            if (hfUpdateFlagFileField.Value.Trim() == "")
                ShowMsg(obj.ManipulateFileField(string.Empty, ddlFileId.SelectedValue, ddlRecordTypeFileField.SelectedValue.Trim(), txtFieldOrder.Text.Trim().ToUpper(), txtFieldName.Text.Trim().ToUpper(), ddlFieldFrom.SelectedValue.Trim(), ddlFieldType.SelectedValue.Trim(), ddlFieldLengthBy.SelectedValue.Trim(), txtFieldLength.Text.Trim().ToUpper(), ddlLineNo.SelectedValue.Trim(), txtKeyword.Text.Trim().ToUpper(), ddlKeywordPosition.SelectedValue.Trim(), ddlFieldManip.SelectedItem.Text.Trim(), ddlDateFormat.SelectedItem.Text.Trim(), ddlStartPosBy.SelectedValue.Trim(), txtStartPos.Text.Trim().ToUpper(), ddlFieldAvailability.SelectedValue.Trim(), "Insert",ddlDataTypeChkFlag.SelectedValue,  ARStatus,txtFileDesc.Text.Trim(), ddlSourceType.SelectedValue.Trim()));
            else
                ShowMsg(obj.ManipulateFileField(hfUpdateFlagFileField.Value.Trim(), ddlFileId.SelectedValue, ddlRecordTypeFileField.SelectedValue.Trim(), txtFieldOrder.Text.Trim().ToUpper(), txtFieldName.Text.Trim().ToUpper(), ddlFieldFrom.SelectedValue.Trim(), ddlFieldType.SelectedValue.Trim(), ddlFieldLengthBy.SelectedValue.Trim(), txtFieldLength.Text.Trim().ToUpper(), ddlLineNo.SelectedValue.Trim(), txtKeyword.Text.Trim().ToUpper(), ddlKeywordPosition.SelectedValue.Trim(), ddlFieldManip.SelectedItem.Text.Trim(), ddlDateFormat.SelectedItem.Text.Trim(), ddlStartPosBy.SelectedValue.Trim(), txtStartPos.Text.Trim().ToUpper(), ddlFieldAvailability.SelectedValue.Trim(), "Update", ddlDataTypeChkFlag.SelectedValue, ARStatus,txtFileDesc.Text.Trim(), ddlSourceType.SelectedValue.Trim()));
            hfUpdateFlagFileField.Value = string.Empty;
            BindGrid_FileField();
            txtFieldName.Focus();
            ScriptManager.RegisterStartupScript(this, GetType(), "ClearFields", "ClearFileField('Server');", true);
        }
        protected void gvFileField_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            string Key = gvFileField.DataKeys[e.RowIndex].Value.ToString();
            Msg = obj.ManipulateFileField(Key, ddlFileId.SelectedValue, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, "Delete", ddlDataTypeChkFlag.SelectedValue, "P",txtFileDesc.Text.Trim(), ddlSourceType.SelectedValue.Trim());
            ShowMsg(Msg);
            hfUpdateFlagFileField.Value = string.Empty;
            BindGrid_FileField();
            txtFieldName.Focus();
            ScriptManager.RegisterStartupScript(this, GetType(), "ClearFields", "ClearFileField('Server');", true);
        }
        protected void gvFileField_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                e.Row.Cells[0].Text = "Edit";
                e.Row.Cells[2].Style.Add("display", "none");
                if (Session["Mode"].ToString() == "C")
                {
                    e.Row.Cells[1].Style.Add("display", "none");
                    e.Row.Cells[0].Text = "Select";
                }
                e.Row.Cells[2].Style.Add("display", "none");
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (Session["Mode"].ToString() == "C") { e.Row.Cells[1].Style.Add("display", "none"); }
                e.Row.Cells[2].Style.Add("display", "none");
                e.Row.Cells[0].Attributes.Add("onclick", "return FillFileField('" + e.Row.Cells[2].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[3].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[4].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[5].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[6].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[7].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[8].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[9].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[10].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[11].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[12].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[13].Text.Replace("&nbsp;", "").Replace(@"\", "$") + "','" + e.Row.Cells[14].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[15].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[16].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[17].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[25].Text.Replace("&nbsp;", "") + "','" + e.Row.Cells[26].Text.Replace("&nbsp;", "") + "')");
                
                //DeleteFlag = e.Row.Cells[24].Text.Replace("&nbsp;", "");
            }
            //e.Row.Cells[25].Visible = false;
            //e.Row.Cells[26].Visible = false;
            
        }
        protected void ddlRecordType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlRecordTypeFileField.SelectedValue != "0")
            {
                if (Session["Mode"].ToString() == "M") 
                {
                    ddlEncrypt.Enabled = true; 
                }
                else 
                { 
                    ddlEncrypt.Enabled = false;
                }
                BindGrid_FileField();
                obj.BindLineNo(ddlFileId.SelectedValue, ddlRecordTypeFileField.SelectedValue, ddlLineNo);
                BindGrid_FileStructure(ddlFileId.SelectedValue);

            }
        }
        
        protected void ddlRecordTypeFileField_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblMsg.Text = "";
            if (ddlRecordTypeFileField.SelectedValue != "0")
            {
                if (Session["Mode"].ToString() == "C") 
                {
                    ddlEncrypt.Enabled = false; 
                }
                else 
                { 
                    ddlEncrypt.Enabled = true;
                }
                BindGrid_FileField();
                obj.BindLineNo(ddlFileId.SelectedValue, ddlRecordTypeFileField.SelectedValue, ddlLineNo);
                BindGrid_FileStructure(ddlFileId.SelectedValue);

            }
        }
        /****Common*****************/
        private void ShowMsg(string Msg)
        {
            {
                lblMsg.Visible = true;
                if (Msg.Contains("^")) { lblMsg.ForeColor = System.Drawing.Color.Red; }
                else { lblMsg.ForeColor = System.Drawing.Color.Green; }
                if (Session["Mode"].ToString() == "M")
                {
                    lblMsg.Text = Msg.ToString().Replace("^", "");
                }
                else if (Session["Mode"].ToString() == "C")
                {
                    if (ddlReason.SelectedValue == "0")
                    { lblMsg.Text = Msg.ToString().Replace("^", ""); }
                    else
                    { lblMsg.Text = Msg.ToString().Replace("^", ""); }
                }
                else
                { lblMsg.Text = Msg.ToString().Replace("^", ""); }
            }
        }
        private void ClearAllControls()
        {
            BindFileId();
            ddlFileId.SelectedIndex = 0;
            txtFileDesc.Text = string.Empty;
            rbtnStatus.SelectedIndex = 0;
            ClearFileStructure();
            ScriptManager.RegisterStartupScript(this, GetType(), "ClearFields", "ClearFileField('Client');", true);
            BindRecordDesc();
            BindRecordDesc_FileField();
            BindGrid_FileStructure(ddlFileId.SelectedValue);
            BindGrid_FileField();
        }
        protected void btnFileFieldDeleteAll_Click(object sender, EventArgs e)
        {
            Panelreason.Visible = true;
            if (txtFieldName.Text != string.Empty)
            {
                if ((ddlReason.SelectedValue == "0") && (txtRemarks.Text == string.Empty))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Enter Remark and select Reasoncode');", true);
                    return;
                }
                else 
                {
                    ShowMsg(obj.DeclineField(ddlFileId.SelectedValue, txtFileDesc.Text.Trim(), ddlSourceType.SelectedValue, rbtnStatus.SelectedValue, ddlRecordTypeFileField.SelectedValue, ddlTxnMode.SelectedValue, rbtnTxnIdentifier.SelectedValue, rbtnRecordMode.SelectedValue, ddlTxnSplitBy.SelectedValue, txtNoOfLine.Text.Trim(), txtRecordLength.Text.Trim(), txtUploadSeperator.Text.Trim(), txtFieldSeperator.Text.Trim(), txtTxnSeperator.Text.Trim(), txtStartingIdentifier.Text.Trim(), txtEndingIdentifier.Text.Trim(), txtTxnBreakers.Text.Trim(), txtFieldOrder.Text.Trim(), txtFieldName.Text.Trim(), ddlFieldFrom.SelectedValue, ddlFieldType.SelectedValue, ddlFieldLengthBy.SelectedValue, txtFieldLength.Text.Trim(), ddlLineNo.SelectedValue, txtKeyword.Text.Trim(), ddlKeywordPosition.SelectedValue, ddlFieldManip.SelectedValue, ddlDateFormat.SelectedValue.ToString(), ddlStartPosBy.SelectedValue, txtStartPos.Text.Trim(), ddlFieldAvailability.SelectedValue, ddlReason.SelectedValue, txtRemarks.Text, "Delete"));
                    BindGrid_FileField();
                }
            }
            else
            {
                ShowMsg(obj.Update_Delete_All(ddlFileId.SelectedValue, txtFileDesc.Text.Trim(), ddlSourceType.SelectedValue.ToString(), rbtnStatus.SelectedValue.ToString(), ddlRecordTypeFileField.SelectedValue, ddlTxnMode.SelectedValue.ToString(), rbtnTxnIdentifier.SelectedValue.ToString(), rbtnRecordMode.SelectedValue.ToString(), ddlTxnSplitBy.SelectedValue.ToString(), txtNoOfLine.Text.Trim(), txtRecordLength.Text.Trim(), txtUploadSeperator.Text.Trim(), txtFieldSeperator.Text.Trim(), txtTxnSeperator.Text.Trim(), txtStartingIdentifier.Text.Trim(), txtEndingIdentifier.Text.Trim(), txtTxnBreakers.Text.Trim(), txtFieldOrder.Text.Trim(), txtFieldName.Text.Trim(), ddlFieldFrom.SelectedValue.ToString(), ddlFieldType.SelectedValue.ToString(), ddlFieldLengthBy.SelectedValue.ToString(), txtFieldLength.Text.Trim(), ddlLineNo.SelectedValue.ToString(), txtKeyword.Text.Trim(), ddlKeywordPosition.SelectedValue.ToString(), ddlFieldManip.SelectedValue.ToString(), ddlDateFormat.SelectedValue.ToString(), ddlStartPosBy.SelectedValue.ToString(), txtStartPos.Text.Trim(), ddlFieldAvailability.SelectedValue.ToString(), "Update"));
                //ShowMsg(Msg);
                ClearAllControls();
            }

        }
        protected void btnFileFieldUpdateAll_Click(object sender, EventArgs e)
        {
            string ARStatus = string.Empty;
            if (hfDeleteFlagFileField.Value == "P")
            {
                ShowMsg(obj.ManipulateFileField(hfUpdateFlagFileField.Value.Trim(), ddlFileId.SelectedValue, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, "Delete", ddlDataTypeChkFlag.SelectedValue, "A", txtFileDesc.Text.Trim(), ddlSourceType.SelectedValue.Trim()));
                //ClearAllControls();
            }
            else
            {
                ShowMsg(obj.AuthorizeField(ddlFileId.SelectedValue, txtFileDesc.Text.Trim(), ddlSourceType.SelectedValue, rbtnStatus.SelectedValue, ddlRecordTypeFileField.SelectedValue, ddlTxnMode.SelectedValue, rbtnTxnIdentifier.SelectedValue, rbtnRecordMode.SelectedValue, ddlTxnSplitBy.SelectedValue, txtNoOfLine.Text.Trim(), txtRecordLength.Text.Trim(), txtUploadSeperator.Text.Trim(), txtFieldSeperator.Text.Trim(), txtTxnSeperator.Text.Trim(), txtStartingIdentifier.Text.Trim(), txtEndingIdentifier.Text.Trim(), txtTxnBreakers.Text.Trim(), txtFieldOrder.Text.Trim(), txtFieldName.Text.Trim(), ddlFieldFrom.SelectedValue, ddlFieldType.SelectedValue, ddlFieldLengthBy.SelectedValue, txtFieldLength.Text.Trim(), ddlLineNo.SelectedValue, txtKeyword.Text.Trim(), ddlKeywordPosition.SelectedValue, ddlFieldManip.SelectedValue, ddlDateFormat.SelectedItem.Text.ToString(), ddlStartPosBy.SelectedValue, txtStartPos.Text.Trim(), ddlFieldAvailability.SelectedValue, "Update")); 
            }
                BindGrid_FileField();
            
           // ClearAllControls();
        }
        public void lockbutton()
        {
            if (Session["Mode"].ToString() == "M")
            {
                btnFileFieldDeleteAll.Visible = false;
                ddlFieldAvailability.Enabled = true;
                btnFileStructureAuthorize.Visible = false;
                btnFileFieldUpdateAll.Visible = false;
                PanelFilestructurereason.Visible = true;
            }
            if (Session["Mode"].ToString() == "D")
            {                
                btnFileStructureAuthorize.Visible = false;
                btnFileFieldUpdateAll.Visible = false;
                btnFileFieldDeleteAll.Visible = false;
            }
            if (Session["Mode"].ToString() == "C")
            {
                ddlRecordType.Enabled = false;
                rbtnRecordMode.Enabled = false;
                rbtnTxnIdentifier.Enabled = false;
                txtUploadSeperator.Enabled = false;
                //ddlRecordTypeFileField.Enabled = false;
                ddlLineNo.Enabled = false;
                ddlFieldAvailability.Enabled = false;
                txtFieldLength.Enabled = false;
                txtEndingIdentifier.Enabled = false;
                txtFieldName.Enabled = false;
                txtFieldOrder.Enabled = false;
                txtFieldSeperator.Enabled = false;
                txtFileDesc.Enabled = false;
                ddlFieldLengthBy.Enabled = false;
                ddlKeywordPosition.Enabled = false;
                ddlFieldType.Enabled = false;
                ddlFieldManip.Enabled = false;
                rbtnStatus.Enabled = false;
                txtKeyword.Enabled = false;
                txtNoOfLine.Enabled = false;
                btnFileStructureReject.Visible = true;
                txtRecordLength.Enabled = false;
                txtStartingIdentifier.Enabled = false;
                ddlStartPosBy.Enabled = false;
                ddlFieldFrom.Enabled = false;
                txtStartPos.Enabled = false;
                btnFileIdClear.Visible = false;
                //btnFileStructSave.Text = "Authorize";
                btnFileStructSave.Visible = false;
                ddlTxnMode.Enabled = false;
                btnFileFieldSave.Visible = false;
                btnFileFieldClear.Visible = false;
                btnFileStructClear.Visible = false;
                btnFileFieldClear.Visible = false;
                btnFileFieldUpdateAll.Text = "Authorize";
                btnFileFieldDeleteAll.Text = "De-Authorize";
            }
        }
        protected void btnFileStructAuthorize_Click(object sender, EventArgs e)
        {
            string FileId = ddlFileId.SelectedValue;
            Checkdeleteflag(ddlFileId.SelectedValue);
            if (DeleteStatus == "")
            {
                ShowMsg(obj.ManipulateFileStruct(hfUpdateFlagFileStruct.Value.Trim(), ddlFileId.SelectedValue, string.Empty, ddlSourceType.SelectedValue, rbtnStatus.SelectedValue, ddlRecordType.SelectedValue.Trim(), ddlTxnMode.SelectedValue.Trim(), rbtnTxnIdentifier.SelectedValue.Trim(), rbtnRecordMode.SelectedValue.Trim(), ddlTxnSplitBy.SelectedValue.Trim(), txtNoOfLine.Text.Trim(), txtRecordLength.Text.Trim(), txtUploadSeperator.Text.Trim(), txtFieldSeperator.Text.Trim(), txtTxnSeperator.Text.Trim(), txtStartingIdentifier.Text.Trim().ToUpper(), txtEndingIdentifier.Text.Trim().ToUpper(), txtTxnBreakers.Text.Trim().ToUpper(), ddlReasonCode.SelectedValue, txtRemark.Text, "Update", out FileId, ddlEncrypt.SelectedValue, "A", ddlModuleName.SelectedValue));
                BindGrid_FileStructure(ddlFileId.SelectedValue);
            }
            else if (DeleteStatus == "P")
            {
                ShowMsg(obj.ManipulateFileStruct(hfUpdateFlagFileStruct.Value.Trim(), ddlFileId.SelectedValue, string.Empty, ddlSourceType.SelectedValue, rbtnStatus.SelectedValue, ddlRecordType.SelectedValue.Trim(), ddlTxnMode.SelectedValue.Trim(), rbtnTxnIdentifier.SelectedValue.Trim(), rbtnRecordMode.SelectedValue.Trim(), ddlTxnSplitBy.SelectedValue.Trim(), txtNoOfLine.Text.Trim(), txtRecordLength.Text.Trim(), txtUploadSeperator.Text.Trim(), txtFieldSeperator.Text.Trim(), txtTxnSeperator.Text.Trim(), txtStartingIdentifier.Text.Trim().ToUpper(), txtEndingIdentifier.Text.Trim().ToUpper(), txtTxnBreakers.Text.Trim().ToUpper(), ddlReasonCode.SelectedValue, txtRemark.Text, "Delete", out FileId, ddlEncrypt.SelectedValue, "P", ddlModuleName.SelectedValue));
                BindGrid_FileStructure(ddlFileId.SelectedValue);
            }
        }
        protected void btnFileStructReject_Click(object sender, EventArgs e)
        {
            PanelFilestructurereason.Visible = true;
            ddlReasonCode.Enabled=true;
            txtRemark.Enabled = true;
            if ((ddlReasonCode.SelectedValue == "0") && (txtRemark.Text == string.Empty))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Enter Remark and select Reasoncode');", true);
                return;
            }
            else
            {
                string FileId = ddlFileId.SelectedValue;
                ShowMsg(obj.ManipulateFileStruct(hfUpdateFlagFileStruct.Value.Trim(), ddlFileId.SelectedValue, string.Empty, ddlSourceType.SelectedValue, rbtnStatus.SelectedValue, ddlRecordType.SelectedValue.Trim(), ddlTxnMode.SelectedValue.Trim(), rbtnTxnIdentifier.SelectedValue.Trim(), rbtnRecordMode.SelectedValue.Trim(), ddlTxnSplitBy.SelectedValue.Trim(), txtNoOfLine.Text.Trim(), txtRecordLength.Text.Trim(), txtUploadSeperator.Text.Trim(), txtFieldSeperator.Text.Trim(), txtTxnSeperator.Text.Trim(), txtStartingIdentifier.Text.Trim().ToUpper(), txtEndingIdentifier.Text.Trim().ToUpper(), txtTxnBreakers.Text.Trim().ToUpper(), ddlReasonCode.SelectedValue, txtRemark.Text, "Delete", out FileId, ddlEncrypt.SelectedValue, "R", ddlModuleName.SelectedValue));
                BindGrid_FileStructure(ddlFileId.SelectedValue);
            }
        }
        protected void ddlReasonCode_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlReasonCode.Enabled = true;
            txtRemark.Enabled = true;
        }
        private void Checkdeleteflag(string FileId)
        {
            DeleteStatus = "";
            DataTable dt = obj.BindGrid_FileStructure(FileId);
            DeleteStatus = (dt.Rows[0]["DELETE_STATUS"].ToString());
        }
    }
}