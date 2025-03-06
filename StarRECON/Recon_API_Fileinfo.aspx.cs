using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;
using System.Drawing;

namespace StarRECON
{
    public partial class Recon_API_Fileinfo : System.Web.UI.Page
    {
        private string ScreenName = "Recon API Fileinfo";
        BL_Recon_API_Fileinfo objRecAPIFINFO = new BL_Recon_API_Fileinfo();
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

                    objRecAPIFINFO.AuditTrail(Session["FinID"].ToString(), Session["UserName"].ToString(), Session["UserGroup"].ToString(), "Recon API Fileinfo screen", "Page Loading");
                    objRecAPIFINFO.Write("Recon API Fileinfo page Loading", Session["LogFileName"].ToString());
                    locktxtbox();
                    ViewState["Save_Flag"] = "";
                    //objRecAPIFINFO.BindFinancialWithPFinId(ddlFinName, Session["FinID"].ToString(), Session["PFinId"].ToString(), ScreenName, false);
                    //objRecAPIFINFO.gridPopulate(grvRecAPIFInfo, Session["FinId"].ToString());
                    objRecAPIFINFO.gridPopulate(grvRecAPIFInfo);
                    objRecAPIFINFO.bindDevicename(ddlRecontype);
                   
                    //bindDevicename_Select
                }
            }
            catch (Exception ex)
            {
                objRecAPIFINFO.Write("Error Catched: On Deleting the Institution,'" + ex.Message.ToString() + "'", Session["LogFileName"].ToString());
                objRecAPIFINFO.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Recon API Fileinfo screen", ex.Message.ToString());    
            }


        }
        private void locktxtbox()
        {
            //ddlFinName.Enabled = false;
            ddlRecontype.Enabled = false;
            txtFilename.Enabled = false;
            txtCyclelist.Enabled = false;
            rdbfileStatus.Enabled = false;
            //RdEnable.Enabled = false;
            //RdDisable.Enabled = false;
            //fileStatus.Enabled = false;
            txtCyclelist.Enabled = false;
            txtDateformat.Enabled = false;
            txtOrgfname.Enabled = false;
            btnNew.Visible = true;         
            btnSave.Visible = false;
            btnDelete.Visible = false;
            btnCancel.Visible = false;

        }
        protected void ddlOnSelect_FinName(object sender, EventArgs e)
        {

            ddlRecontype.Enabled = true;
            objRecAPIFINFO.bindDevicename(ddlRecontype);



        }
        protected void ddlOnSelect_ReconType(object sender, EventArgs e)
        {
            txtFilename.Enabled = true;
            txtCyclelist.Enabled = true;
           // RdEnable.Enabled = true;
           // RdDisable.Enabled = true;
            rdbfileStatus.Enabled = true;
            //txtCyclelist.Enabled = true;
            txtDateformat.Enabled = true;
            txtOrgfname.Enabled = true;
            //txtDeviceid.Text = objRecAPIFINFO.bindDeviceId(ddlDevicename.SelectedItem.Text);

        }

        protected void btnNew_Click(object sender, EventArgs e)
        {
           
            ViewState["Save_Flag"] = "Insert";
            //ddlFinName.Enabled = true;
            ddlRecontype.Enabled = true;
            objRecAPIFINFO.bindDevicename(ddlRecontype);
            btnSave.Visible = true;
            btnNew.Visible = false;
            btnDelete.Visible = false;
            btnCancel.Visible = true;
        }

     
        protected void btnSave_Click(object sender, EventArgs e)
        {


            if (ViewState["Save_Flag"].ToString() == "Insert")
            {
                if (!objRecAPIFINFO.checkRecAPIFInfo(ddlRecontype.SelectedItem.Text, txtFilename.Text, txtCyclelist.Text, rdbfileStatus.SelectedItem.Value, txtDateformat.Text, txtOrgfname.Text))
                {
                    objRecAPIFINFO.ManipulateRecAPIFINFOConfiguration(string.Empty,ddlRecontype.SelectedItem.Text,txtFilename.Text, txtCyclelist.Text,rdbfileStatus.SelectedItem.Value,txtDateformat.Text,txtOrgfname.Text, "Insert");
                    objRecAPIFINFO.gridPopulate(grvRecAPIFInfo);
                    lblMsg.Visible = true;
                    lblMsg.Text = "Recon API Fileinfo Saved Successfully";
                    btnSave.Visible = false;
                    btnNew.Visible = true;
                    Clear();
                    locktxtbox();
                    ////ddlFinName.Enabled = false;
                    //ddlRecontype.Enabled = false;
                    //txtFilename.Enabled = false;
                    //txtCyclelist.Enabled = false;
                    ////RdEnable.Enabled = false;
                    ////RdDisable.Enabled = false;
                    //rdbfileStatus.Enabled = false;
                    //txtCyclelist.Enabled = false;
                    //txtDateformat.Enabled = false;
                    //txtOrgfname.Enabled = false;
                }
                else
                {
                    lblMsg.Visible = true;
                    lblMsg.Text = "Recon API Fileinfo Already Exist";
                    lblMsg.ForeColor = Color.Red;
                    //btnNew.Visible = true;
                    //btnSave.Visible = false;
                    Clear();
                    locktxtbox();
                    
                }
            }
            else
            {
                //string SNO = objRecAPIFINFO.GetSNO(ddlRecontype.SelectedItem.Text, txtFilename.Text, txtCyclelist.Text, rdbfileStatus.SelectedItem.Value, txtDateformat.Text, txtOrgfname.Text, "Update");
               
                objRecAPIFINFO.ManipulateRecAPIFINFOConfiguration(txtSNO.Text,ddlRecontype.SelectedItem.Text,txtFilename.Text, txtCyclelist.Text,rdbfileStatus.SelectedItem.Value,txtDateformat.Text,txtOrgfname.Text, "Update");
                objRecAPIFINFO.gridPopulate(grvRecAPIFInfo);
                    lblMsg.Visible = true;
                    lblMsg.Text = "Recon API Fileinfo Updated Successfully";
                    Clear();
                    locktxtbox();
                    //btnNew.Visible = true;
                    //btnSave.Visible = false;
                    //ddlRecontype.Enabled = false;
                    //txtFilename.Enabled = false;
                    //txtCyclelist.Enabled = false;
                    ////RdEnable.Enabled = false;
                    ////RdDisable.Enabled = false;
                    //rdbfileStatus.Enabled = false;
                    //txtCyclelist.Enabled = false;
                    //txtDateformat.Enabled = false;
                    //txtOrgfname.Enabled = false;
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            //string SNO = objRecAPIFINFO.GetSNO(ddlRecontype.SelectedItem.Text, txtFilename.Text, txtCyclelist.Text, rdbfileStatus.SelectedItem.Value, txtDateformat.Text, txtOrgfname.Text, "Delete");
            objRecAPIFINFO.ManipulateRecAPIFINFOConfiguration(txtSNO.Text,ddlRecontype.SelectedItem.Text, txtFilename.Text, txtCyclelist.Text, rdbfileStatus.SelectedItem.Value, txtDateformat.Text, txtOrgfname.Text, "Delete");
            objRecAPIFINFO.gridPopulate(grvRecAPIFInfo);
            lblMsg.Visible = true;
            lblMsg.Text = "Recon API Fileinfo Deleted Successfully";
            Clear();
            locktxtbox();
           // btnNew.Visible = true;
           // btnSave.Visible = false;
           // btnDelete.Visible = false;
           // //ddlFinName.Enabled = false;
           // ddlRecontype.Enabled = false;
           // txtFilename.Enabled = false;
           // txtCyclelist.Enabled = false;
           //// RdEnable.Enabled = false;
           //// RdDisable.Enabled = false;
           // rdbfileStatus.Enabled = false;
           // txtCyclelist.Enabled = false;
           // txtDateformat.Enabled = false;
           // txtOrgfname.Enabled = false;
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Clear();
            locktxtbox();
            //btnNew.Visible = true;
           // btnSave.Visible = false;
           // btnDelete.Visible = false;
           // //ddlFinName.Enabled = false;
           // ddlRecontype.Enabled = false;
           // txtFilename.Enabled = false;
           // txtCyclelist.Enabled = false;
           //// RdEnable.Enabled = false;
           // //RdDisable.Enabled = false;
           // rdbfileStatus.Enabled = false;
           // txtCyclelist.Enabled = false;
           // txtDateformat.Enabled = false;
           // txtOrgfname.Enabled = false;

        }

        protected void grvRecAPIFInfo_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                //objRecAPIFINFO.bindDevicename_Select(ddlRecontype);
                btnSave.Text = "Update";
                //txtRecbackdate.Enabled = true;
                btnSave.Visible = false;
                btnNew.Visible = false;
                btnSave.Visible = true;
                lblMsg.Text = string.Empty;
                ViewState["Save_Flag"] = "Update";
                //ddlFinName.ClearSelection();
                ddlRecontype.ClearSelection();
                //ddlFinName.Items.FindByText(grvRecAPIFInfo.Rows[grvRecAPIFInfo.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "")).Selected = false;
                txtSNO.Text = grvRecAPIFInfo.Rows[grvRecAPIFInfo.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "");
                ddlRecontype.Items.FindByText(grvRecAPIFInfo.Rows[grvRecAPIFInfo.SelectedIndex].Cells[1].Text.Replace("&nbsp;", "")).Selected = true;
                txtFilename.Text = grvRecAPIFInfo.Rows[grvRecAPIFInfo.SelectedIndex].Cells[2].Text.Replace("&nbsp;", "");
                txtCyclelist.Text = grvRecAPIFInfo.Rows[grvRecAPIFInfo.SelectedIndex].Cells[3].Text.Replace("&nbsp;", "");
                rdbfileStatus.SelectedValue = grvRecAPIFInfo.Rows[grvRecAPIFInfo.SelectedIndex].Cells[4].Text.Replace("&nbsp;", "");
                txtDateformat.Text = grvRecAPIFInfo.Rows[grvRecAPIFInfo.SelectedIndex].Cells[5].Text.Replace("&nbsp;", "");
                txtOrgfname.Text = grvRecAPIFInfo.Rows[grvRecAPIFInfo.SelectedIndex].Cells[6].Text.Replace("&nbsp;", "");
                btnDelete.Visible = true;
                btnCancel.Visible = true;
                txtCyclelist.Enabled = true;
                txtDateformat.Enabled = true;
                txtFilename.Enabled = true;
                txtOrgfname.Enabled = true;
                rdbfileStatus.Enabled = true;
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objRecAPIFINFO.Write("GenConfig:-Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }
        protected void Clear()
        {
            //ddlFinName.SelectedIndex = 0;
            txtSNO.Text = "";
            ddlRecontype.SelectedIndex = 0;
            txtFilename.Text = "";
            txtCyclelist.Text = "";
           // RdEnable.GroupName= "";
           // RdDisable.GroupName = "";
            rdbfileStatus.SelectedIndex = 0;
            txtCyclelist.Text = "";
            txtDateformat.Text = "";
            txtOrgfname.Text="";



            //txtDeviceid.Text = "";
            //txtRecbackdate.Text = "";
           
        }
    }
}