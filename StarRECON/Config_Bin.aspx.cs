using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;
using System.Data;
using System.Drawing;

namespace StarRecon
{
    public partial class Config_Bin : System.Web.UI.Page
    {
        private string ScreenName = "Bin Configuration Page";
        BL_Config_Bin objBin = new BL_Config_Bin();
        string Msg = string.Empty;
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
                    lockTextBoxes();
                   
                    btnCancelInt.Attributes.Add("onclick", "return confirm('Do you want to Cancel Bin Details');");

                    

                   

                   
                    objBin.BindFinancialWithPFinId(ddlFinName, Session["FinID"].ToString(), Session["PFinId"].ToString(), ScreenName, false);
                    objBin.GridPopulation(grvBin,Session["FinId"].ToString());
                    objBin.BindReasonCode(ddlReason, Session["FinId"].ToString(), ScreenName);
                    objBin.BindCardType(ddlCardType, ScreenName);

                    if (Session["Mode"].ToString() == "C")
                    {
                        //lblReason.Visible = true;
                        //ddlReason.Visible = true;
                        //ddlReason.Enabled = true;
                        //txtRemarks.Enabled = true;
                        //txtRemarks.Visible = true;
                        //lblRemark.Visible = true;
                    }
                    else
                    {
                        lblReason.Visible = false;
                        ddlReason.Visible = false;
                        ddlReason.Enabled = false;
                        txtRemarks.Enabled = false;
                        txtRemarks.Visible = false;
                        lblRemark.Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objBin.Write("FinDetailConfig:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        protected void btnNew_Click(object sender, EventArgs e)
        {
            clearAll();
            grvBin.Enabled = false;
            btnNewInt.Visible = false;
            btnEditInt.Visible = false;
            btnSaveInt.Visible = true;
            btnSaveInt.Text = "Save";
            btnDeleteInt.Visible = false;
            ViewState["Save_Flag"] = "Insert";
            unlockTextBoxes();
            lblMsg.Text = string.Empty;

        }
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            ViewState["Save_Flag"] = "Update";
            unlockTextBoxes();
            //grvBin.SelectedIndex = -1;
            grvBin.Enabled = false;
            btnNewInt.Visible = false;
            btnDeleteInt.Visible = false;
            btnEditInt.Visible = false;
            btnSaveInt.Visible = true;
            btnSaveInt.Text = "Update";
        }
      
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            
            try
            {
                if (Session["Mode"].ToString() == "C")
                {
                    lblReason.Visible = true;
                    ddlReason.Visible = true;
                    ddlReason.Enabled = true;
                    txtRemarks.Enabled = true;
                    txtRemarks.Visible = true;
                    lblRemark.Visible = true;
                    if (ddlReason.SelectedItem.Text == "--Select--" && txtRemarks.Text == string.Empty)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Enter Remark and select Reasoncode');", true);
                        return;
                    }
                    else
                    {
                        

                        if (ViewState["DelFlag"].ToString() == "P") 
                        {
                            ShowMsg(objBin.ManipulateBinConfiguration(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtBinID.Text, ddlCardType.SelectedValue,"Delete", ViewState["KeyValue"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(),"DA")); 
                        }
                        else 
                        {
                            ShowMsg(objBin.ManipulateBinConfiguration(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtBinID.Text, ddlCardType.SelectedValue, "Delete", ViewState["KeyValue"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "R")); 
                        }
                        objBin.GridPopulation(grvBin, ddlFinName.SelectedValue);
                        clearAll();
                    }
                }

                else if (Session["Mode"].ToString() == "D")
                {
                    ShowMsg(objBin.ManipulateBinConfiguration(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtBinID.Text, ddlCardType.SelectedValue, "Delete", ViewState["KeyValue"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "A")); 
                        objBin.GridPopulation(grvBin, ddlFinName.SelectedValue);
                        clearAll();
                }

                else if (Session["Mode"].ToString() == "M")
                     {
                         ShowMsg(objBin.ManipulateBinConfiguration(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtBinID.Text, ddlCardType.SelectedValue, "Delete", ViewState["KeyValue"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "P")); 
                        objBin.GridPopulation(grvBin, ddlFinName.SelectedValue);
                        clearAll();
                     }
                }
        
                //ShowMsg(objBin.ManipulateBinConfiguration(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtBinID.Text, ddlCardType.SelectedValue, "Delete", ViewState["KeyValue"].ToString(),ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim()));
                //objBin.GridPopulation(grvBin, ddlFinName.SelectedValue);
                //clearAll();
                //lblReason.Visible = false;
                //ddlReason.Visible = false;
                //lblRemark.Visible = false;
                //txtRemarks.Visible = false;
                //txtRemarks.Text = string.Empty;
                //ddlReason.SelectedValue = "0";

            
            catch (Exception ex)
            {
                objBin.Write("Error Catched: On Deleting the Institution,'" + ex.Message.ToString() + "'", Session["LogFileName"].ToString());
                objBin.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Financial Details", ex.Message.ToString());
            }
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            clearAll();
            lockTextBoxes();
            Response.Redirect("Recon.aspx", false);
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (Session["Mode"].ToString() == "M")
                {
                    if (ViewState["Save_Flag"].ToString() == "Insert")
                    {
                        if (!objBin.checkBIN(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtBinID.Text, ddlCardType.SelectedValue))
                        {
                            ShowMsg(objBin.ManipulateBinConfiguration(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtBinID.Text, ddlCardType.SelectedValue, "Insert", string.Empty, string.Empty, string.Empty,string.Empty));
                            objBin.GridPopulation(grvBin, ddlFinName.SelectedValue);
                        }
                        else
                        {
                            lblMsg.Visible = true;
                            lblMsg.Text = "Bin Details Already Exist";
                            lblMsg.ForeColor = Color.Red;
                        }
                    }

                    else
                    {
                        //if (!objBin.checkBIN(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtBinID.Text, ddlCardType.SelectedValue))
                        //{
                        ShowMsg(objBin.ManipulateBinConfiguration(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtBinID.Text, ddlCardType.SelectedValue, "Update", ViewState["KeyValue"].ToString(), string.Empty, string.Empty, string.Empty));
                        objBin.GridPopulation(grvBin, ddlFinName.SelectedValue);
                        //}
                        //else
                        //{
                        //    lblMsg.Visible = true;
                        //    lblMsg.Text = "Bin Details Already Exist";
                        //    lblMsg.ForeColor = Color.Red;
                        //}
                    }
                }

                else if (Session["Mode"].ToString() == "D")
                {
                    if (ViewState["Save_Flag"].ToString() == "Insert")
                    {
                        if (!objBin.checkBIN(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtBinID.Text, ddlCardType.SelectedValue))
                        {
                            ShowMsg(objBin.ManipulateBinConfiguration(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtBinID.Text, ddlCardType.SelectedValue, "Insert", string.Empty, string.Empty, string.Empty, string.Empty));
                            objBin.GridPopulation(grvBin, ddlFinName.SelectedValue);
                        }
                        else
                        {
                            lblMsg.Visible = true;
                            lblMsg.Text = "Bin Details Already Exist";
                            lblMsg.ForeColor = Color.Red;
                        }
                    }

                    else
                    {
                        ShowMsg(objBin.ManipulateBinConfiguration(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtBinID.Text, ddlCardType.SelectedValue, "Update", ViewState["KeyValue"].ToString(), string.Empty, string.Empty, string.Empty));
                        objBin.GridPopulation(grvBin, ddlFinName.SelectedValue);
                    }
                }
                else if (Session["Mode"].ToString() == "C")
                {
                    if (ViewState["DelFlag"].ToString() == "P")
                    {
                        ShowMsg(objBin.ManipulateBinConfiguration(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtBinID.Text, ddlCardType.SelectedValue, "Delete", ViewState["KeyValue"].ToString(), string.Empty, string.Empty, "A"));
                        objBin.GridPopulation(grvBin, ddlFinName.SelectedValue);
                    }
                    else
                    {
                        ShowMsg(objBin.ManipulateBinConfiguration(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtBinID.Text, ddlCardType.SelectedValue, "Update", ViewState["KeyValue"].ToString(), string.Empty, string.Empty, string.Empty));
                        objBin.GridPopulation(grvBin, ddlFinName.SelectedValue);
                    }
                }
                else
                {
                    ShowMsg(objBin.ManipulateBinConfiguration(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtBinID.Text, ddlCardType.SelectedValue, "Update", ViewState["KeyValue"].ToString(), string.Empty, string.Empty, string.Empty));
                    objBin.GridPopulation(grvBin, ddlFinName.SelectedValue);
                }
                clearAll();
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }

        private void ShowMsg(string Msg)
        {
            lblMsg.Visible = true;
            if (Msg.Contains("^")) { lblMsg.ForeColor = System.Drawing.Color.Red; }
            else { lblMsg.ForeColor = System.Drawing.Color.Green; }
            if (Session["Mode"].ToString() == "M")
            {
                lblMsg.Text = Msg.ToString().Replace("^","");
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
        protected void grvBin_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                lblMsg.Text = string.Empty;
                ViewState["Save_Flag"]= "Update";
                ddlFinName.ClearSelection();
                ddlFinName.Items.FindByText(grvBin.Rows[grvBin.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "")).Selected = true;
                ddlEntityName.ClearSelection();
                objBin.BindEntityForBin(ddlEntityName, ddlFinName.SelectedValue, ScreenName);
                ddlEntityName.Items.FindByText(grvBin.Rows[grvBin.SelectedIndex].Cells[1].Text.Replace("&nbsp;", "")).Selected = true;
                txtBinID.Text = grvBin.Rows[grvBin.SelectedIndex].Cells[2].Text.Replace("&nbsp;", "");
                ddlCardType.ClearSelection();
                ddlCardType.Items.FindByText(grvBin.Rows[grvBin.SelectedIndex].Cells[3].Text.Replace("&nbsp;", "")).Selected = true;
                ViewState["KeyValue"] = grvBin.Rows[grvBin.SelectedIndex].Cells[11].Text.Replace("&nbsp;", "");
                ViewState["DelFlag"] = grvBin.Rows[grvBin.SelectedIndex].Cells[13].Text.Replace("&nbsp;", "");
                Session["Status"] = grvBin.SelectedRow.Cells[5].Text;
                objBin.Write("On grvInstitution_SelectedIndexChanged Showed the Institution Details in the corresponding Controls,'" + ddlFinName.SelectedValue.Trim() + "','" + ddlEntityName.SelectedValue.Trim() + "','" + txtBinID.Text + "'", Session["LogFileName"].ToString());
                lockTextBoxes();

                if (Session["Mode"].ToString() == "M")
                {
                    btnNewInt.Visible = false;
                    btnDeleteInt.Visible = true;
                    btnDeleteInt.Text = "Delete";
                    btnEditInt.Visible = true;
                }
                else if (Session["Mode"].ToString() == "C")
                {
                    btnNewInt.Visible = false;
                    btnEditInt.Visible = false;
                    btnSaveInt.Visible = true;
                    btnSaveInt.Text = "Authorize";
                    btnDeleteInt.Visible = true;
                    btnDeleteInt.Text = "De-Authorize";

                    lblReason.Visible = true;
                    ddlReason.Visible = true;
                    ddlReason.Enabled = true;
                    txtRemarks.Enabled = true;
                    txtRemarks.Visible = true;
                    lblRemark.Visible = true;
                   
                }
                else
                {
                    btnNewInt.Visible = false;
                    btnEditInt.Visible = true;
                    btnDeleteInt.Visible = true;
                    btnCancelInt.Visible = true;
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objBin.Write("GenConfig:-Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }
        void lockTextBoxes()
        {
            if (Session["Mode"].ToString() == "M")
            {
                btnNewInt.Visible = true;
                btnNewInt.Enabled = true;
                btnEditInt.Visible = false;
                btnSaveInt.Visible = false;
                btnDeleteInt.Visible = false;

                ddlFinName.Enabled = false;
                txtBinID.Enabled = false;
                ddlEntityName.Enabled = false;
                ddlCardType.Enabled = false;
            }
            else if (Session["Mode"].ToString() == "C")
            {
                btnSaveInt.Visible = true;
                btnDeleteInt.Visible = true;
                btnSaveInt.Text = "Authorize";
                btnDeleteInt.Text = "De-Authorize";
                btnNewInt.Visible = false;
                btnEditInt.Visible = false;
                ddlFinName.Enabled = true;
                btnCancelInt.Visible = false;

                ddlFinName.Enabled = false;
                txtBinID.Enabled = false;
                ddlEntityName.Enabled = false;
                ddlCardType.Enabled = false;

                lblReason.Visible = false;
                ddlReason.Visible = false;
                ddlReason.Enabled = false;
                txtRemarks.Enabled = false;
                txtRemarks.Visible = false;
                lblRemark.Visible = false;

                ddlReason.SelectedIndex = -1;
                txtRemarks.Text = string.Empty;

                
            }
            else
            {
                btnEditInt.Visible = false;
                btnDeleteInt.Visible = false;
                btnSaveInt.Visible = false;
                ddlFinName.Enabled = false;
                txtBinID.Enabled = false;
                ddlEntityName.Enabled = false;
                ddlCardType.Enabled = false;
                btnNewInt.Visible = true;
            }
            
        }
        void unlockTextBoxes()
        {
           
                ddlFinName.Enabled = true;
                txtBinID.Enabled = true;
                ddlEntityName.Enabled = true;
                ddlCardType.Enabled = true;
            
        }
        private void clearAll()
        {
            lockTextBoxes();
            objBin.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());
            ddlFinName.Focus();
            txtBinID.Text = "";
            grvBin.Enabled = true;
            grvBin.SelectedIndex = -1;
            ddlFinName.SelectedValue = "0";
            ddlEntityName.SelectedValue = "0";
            txtBinID.Enabled = false;
            ddlCardType.SelectedValue = "0";
            ddlEntityName.Enabled = false;
            ddlCardType.Enabled = false;
            txtRemarks.Text = string.Empty;
            
        }
        protected void grvBin_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                if (Session["Mode"].ToString() == "C")
                {
                    e.Row.Cells[12].Text = "Select";
                }
                else
                {
                    e.Row.Cells[12].Text = "Select For Edit/Delete";
                }
            }

            
        }
        protected void ddlFinName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlFinName.SelectedValue != "0")
            {
                grvBin.Enabled = true;
                grvBin.SelectedIndex = -1;
                objBin.BindEntityForBin(ddlEntityName, ddlFinName.SelectedValue, ScreenName);
            }
            else
            {
                ddlEntityName.SelectedIndex = -1;
                ddlCardType.SelectedIndex = -1;
                txtBinID.Text = string.Empty;
            }
            grvBin.Visible = true;
            objBin.GridPopulation(grvBin, ddlFinName.SelectedValue);
        }
       
    }
}