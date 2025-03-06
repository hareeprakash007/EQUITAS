using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;
using StarRECON.App_Class;
using System.Data;
using ReconDAL;
using System.Drawing;

namespace StarRECON
{
    public partial class BR_Branch_Configuration : System.Web.UI.Page
    {
        //CheckBranchCodeAvailability(string branchCode)
        public static string json = string.Empty;
        BL_Config_Entity obj = new BL_Config_Entity();
        BR_BRANCH_CONFIG objBrConfig = new BR_BRANCH_CONFIG();
        //BRBranchConfiguration objBrConfig = new BRBranchConfiguration();
        protected void Page_Load(object sender, EventArgs e)
        {
            //if (Request.QueryString["branchCode"] != null)
            //    CheckBranchCodeAvailability(Request.QueryString["branchCode"]);
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            if (!IsPostBack)
            {
                obj.FinIdPopulation(ddlFinancialId);
                obj.Bankname(ddlfin);
                ddlFinancialId.SelectedValue = "0";
                objBrConfig.BranchConfigurationGrid(gvBranchConfig, HttpContext.Current.Session["FinID"].ToString());
                objBrConfig.BranchNonEsfbGrid(grvnonesfb);
                lockTextBoxes();
                lockTextBoxes2();

            }
        }

        private void ClearAll()
        {
            lockTextBoxes();
            objBin.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());
            ddlFinancialId.Focus();
            //ddlFinancialId.SelectedValue = "ESFB";

            txtBIC.Text = "";
            txtBranchName.Text = "";
            txtAddress.Text = "";
            txtContactNumber.Text = "";
            txtAgentID.Text = "";
            txtFlexCode.Text = "";
            txtRomName.Text = "";
            txtOpsRegion.Text = "";
            txtBRCity.Text = "";
            txtBRState.Text = "";

            gvBranchConfig.Enabled = true;
            gvBranchConfig.SelectedIndex = -1;



        }

        private void ClearAll2()
        {
            lockTextBoxes2();
            ddlfin.Focus();
            txtdpbrid.Text = "";
            txtclbrid.Text = "";
            grvnonesfb.Enabled = true;
            grvnonesfb.SelectedIndex = -1;

        }
            

        



        protected void btnNew_Click(object sender, EventArgs e)
        {
            //clearAll();
            lblMsg.Text = "";
            this.ddlFinancialId.ClearSelection();
            gvBranchConfig.Enabled = false;
            btnNewInt.Visible = false;
            btnEditInt.Visible = false;
            btnSaveInt.Visible = true;
            btnSaveInt.Text = "Save";
            btnDeleteInt.Visible = false;
            ViewState["Save_Flag"] = "Insert";
            unlockTextBoxes();
        }

        protected void btnnew2_Click(object sender, EventArgs e)
        {
            lblMsg.Text = "";
            this.ddlfin.ClearSelection();
            grvnonesfb.Enabled = false;
            btnnew2.Visible = false;
            btnedit2.Visible = false;
            btnsave2.Visible = true;
            btnsave2.Text = "Save";
            btndelete2.Visible = false;
            ViewState["Save_Flag"] = "Insert";
            unlockTextBoxes2();
        }


        void lockTextBoxes()
        {
            btnNewInt.Visible = true;
            btnNewInt.Enabled = true;
            btnEditInt.Visible = false;
            btnSaveInt.Visible = false;
            btnDeleteInt.Visible = false;

            ddlFinancialId.Enabled = false;
            txtBIC.Enabled = false;
            txtBranchName.Enabled = false;
            txtAddress.Enabled = false;

            txtContactNumber.Enabled = false;
            txtAgentID.Enabled = false;
            txtFlexCode.Enabled = false;
            txtRomName.Enabled = false;
            txtOpsRegion.Enabled = false;
            txtBRCity.Enabled = false;
            txtBRState.Enabled = false;

        }
        void lockTextBoxes2()
        {


            //non esfb

            btnnew2.Visible = true;
            btnedit2.Visible = false;
            btnsave2.Visible = false;
            btndelete2.Visible = false;
            //btncancel2.Visible = false;

            ddlfin.Enabled = false;
            txtdpbrid.Enabled = false;
            txtclbrid.Enabled = false;

        }
        void unlockTextBoxes()
        {

            ddlFinancialId.Enabled = true;
         

        }

        void unlockTextBoxes2()
        {
            ddlfin.Enabled = true;
        }



        void unlockTextBoxesEdit()
        {

            txtBIC.Enabled = false;
            txtBranchName.Enabled = true;
            txtAddress.Enabled = true;

            txtContactNumber.Enabled = true;
            txtAgentID.Enabled = true;
            txtFlexCode.Enabled = true;
            txtRomName.Enabled = true;
            txtOpsRegion.Enabled = true;
            txtBRCity.Enabled = true;
            txtBRState.Enabled = true;
            txtclbrid.Enabled = true;
            txtdpbrid.Enabled = true;


        }

        void unlockTextBoxesEdit2()
        {


            txtclbrid.Enabled = true;
            txtdpbrid.Enabled = true;


        }



        protected void ddlFinName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlFinancialId.SelectedValue != "0")
            {
                gvBranchConfig.Enabled = true;
                txtBIC.Enabled = true;
                txtBranchName.Enabled = true;
                txtAddress.Enabled = true;
                txtContactNumber.Enabled = true;
                txtAgentID.Enabled = true;
                txtFlexCode.Enabled = true;
                txtRomName.Enabled = true;
                txtOpsRegion.Enabled = true;
                txtBRCity.Enabled = true;
                txtBRState.Enabled = true;
                gvBranchConfig.Visible = true;
            }
        }


        protected void ddlfin_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlfin.SelectedValue != "0")
            {
                grvnonesfb.Enabled = true;
                txtclbrid.Enabled = true;
                txtdpbrid.Enabled = true;
                grvnonesfb.Visible = true;
            }
        }


        protected void btnCancel_Click(object sender, EventArgs e)
        {
            //clearAll();
            lockTextBoxes();
            Response.Redirect("Recon.aspx", false);
        }

        protected void btncancel2_Click(object sender, EventArgs e)
        {
            //clearAll();
            lockTextBoxes2();
            Response.Redirect("Recon.aspx", false);
        }


        private void ShowMsg(string Msg)
        {
            lblMsg.Visible = true;
            if (Msg.Contains("^")) { lblMsg.ForeColor = System.Drawing.Color.Red; }
            else { lblMsg.ForeColor = System.Drawing.Color.Green; }
            lblMsg.Text = Msg.ToString().Replace("^", "");
            //if (Session["Mode"].ToString() == "M")
            //{
            //    lblMsg.Text = Msg.ToString().Replace("^", "");
            //}
            //else if (Session["Mode"].ToString() == "C")
            //{
            //    if (ddlReason.SelectedValue == "0")
            //    { lblMsg.Text = Msg.ToString().Replace("^", ""); }
            //    else
            //    { lblMsg.Text = Msg.ToString().Replace("^", ""); }
            //}
            //else
            //{ lblMsg.Text = Msg.ToString().Replace("^", ""); }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (ViewState["Save_Flag"].ToString() == "Insert")
                {
                    if (objBrConfig.CheckBranchCode(txtBIC.Text))
                    {

                        lblMsg.Visible = true;
                        lblMsg.Text = "Branch Code Already Exist";
                        lblMsg.ForeColor = Color.Red;

                    }
                    else
                    {

                        ShowMsg(objBrConfig.InsertBrBranchConfig(ddlFinancialId.SelectedValue, txtBIC.Text, txtBranchName.Text, txtAddress.Text, txtContactNumber.Text, txtAgentID.Text, txtFlexCode.Text, txtRomName.Text, txtOpsRegion.Text, txtBRCity.Text, txtBRState.Text));
                        ClearAll();
                        objBrConfig.BranchConfigurationGrid(gvBranchConfig, HttpContext.Current.Session["FinID"].ToString());
                    }


                }
                else if (ViewState["Save_Flag"].ToString() == "Update")
                {
                    ShowMsg(objBrConfig.UpdateBrBranchConfig(ddlFinancialId.SelectedValue, txtBIC.Text, txtBranchName.Text, txtAddress.Text, txtContactNumber.Text, txtAgentID.Text, txtFlexCode.Text, txtRomName.Text, txtOpsRegion.Text, txtBRCity.Text, txtBRState.Text));
                    ClearAll();
                    objBrConfig.BranchConfigurationGrid(gvBranchConfig, HttpContext.Current.Session["FinID"].ToString());
                }
                
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }


        protected void btnsave2_Click(object sender, EventArgs e)
        {
            try
            {
                if (ViewState["Save_Flag"].ToString() == "Insert")
                {
                    if (objBrConfig.CheckDepBranchCode(txtdpbrid.Text))
                    {

                        lblMsg.Visible = true;
                        lblMsg.Text = "Deposit Branch Code Already Exist";
                        lblMsg.ForeColor = Color.Red;

                    }
                    else
                    {

                        ShowMsg(objBrConfig.InsertCollBranchConfig(ddlfin.SelectedValue, txtclbrid.Text, txtdpbrid.Text));
                        ClearAll2();
                        objBrConfig.BranchNonEsfbGrid(grvnonesfb);
                    }


                }
                else if (ViewState["Save_Flag"].ToString() == "Update")
                {
                    if (objBrConfig.CheckDepBranchCode(txtdpbrid.Text))
                    {

                        lblMsg.Visible = true;
                        lblMsg.Text = "Deposit Branch Code Already Exist";
                        lblMsg.ForeColor = Color.Red;

                    }
                    else
                    {
                        ShowMsg(objBrConfig.UpdateCollBranchConfig(ddlfin.SelectedValue, txtclbrid.Text, txtdpbrid.Text, hdnsno.Value));
                        ClearAll2();
                        objBrConfig.BranchNonEsfbGrid(grvnonesfb);
                    }
                }

            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }

        BL_Config_Bin objBin = new BL_Config_Bin();
        protected void grvBrConfig_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                lblMsg.Text = string.Empty;
                ViewState["Save_Flag"] = "Update";
                ddlFinancialId.ClearSelection();
                string s = gvBranchConfig.Rows[gvBranchConfig.SelectedIndex].Cells[0].Text;
                //string s1 = "ESFB";
                if (s == "F2")
                {
                    ddlFinancialId.Items.FindByText("ESFB").Selected = true;

                }



                //ddlFinancialId.Items.FindByText(gvBranchConfig.Rows[gvBranchConfig.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "")).Selected = true;

                txtBIC.Text = gvBranchConfig.Rows[gvBranchConfig.SelectedIndex].Cells[1].Text.Replace("&nbsp;", "");
                txtBranchName.Text = gvBranchConfig.Rows[gvBranchConfig.SelectedIndex].Cells[2].Text.Replace("&nbsp;", "");
                txtAddress.Text = gvBranchConfig.Rows[gvBranchConfig.SelectedIndex].Cells[3].Text.Replace("&nbsp;", "");
                txtContactNumber.Text = gvBranchConfig.Rows[gvBranchConfig.SelectedIndex].Cells[4].Text.Replace("&nbsp;", "");
                txtAgentID.Text = gvBranchConfig.Rows[gvBranchConfig.SelectedIndex].Cells[5].Text.Replace("&nbsp;", "");
                txtFlexCode.Text = gvBranchConfig.Rows[gvBranchConfig.SelectedIndex].Cells[6].Text.Replace("&nbsp;", "");
                txtRomName.Text = gvBranchConfig.Rows[gvBranchConfig.SelectedIndex].Cells[7].Text.Replace("&nbsp;", "");
                txtOpsRegion.Text = gvBranchConfig.Rows[gvBranchConfig.SelectedIndex].Cells[8].Text.Replace("&nbsp;", "");
                txtBRCity.Text = gvBranchConfig.Rows[gvBranchConfig.SelectedIndex].Cells[9].Text.Replace("&nbsp;", "");
                txtBRState.Text = gvBranchConfig.Rows[gvBranchConfig.SelectedIndex].Cells[10].Text.Replace("&nbsp;", "");


                //objBin.Write("On grvInstitution_SelectedIndexChanged Showed the Institution Details in the corresponding Controls,'" + ddlFinName.SelectedValue.Trim() + "','" + ddlEntityName.SelectedValue.Trim() + "','" + txtBinID.Text + "'", Session["LogFileName"].ToString());
                lockTextBoxes();
                btnNewInt.Visible = false;
                btnEditInt.Visible = true;
                btnDeleteInt.Visible = true;
                btnCancelInt.Visible = true;
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objBin.Write("GenConfig:-Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }


        protected void grvnonesfb_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                lblMsg.Text = string.Empty;
                ViewState["Save_Flag"] = "Update";
                ddlfin.ClearSelection();


                hdnsno.Value = grvnonesfb.Rows[grvnonesfb.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "");
                ddlfin.Items.FindByText(grvnonesfb.Rows[grvnonesfb.SelectedIndex].Cells[1].Text.Replace("&nbsp;", "")).Selected = true;

                txtdpbrid.Text = grvnonesfb.Rows[grvnonesfb.SelectedIndex].Cells[2].Text.Replace("&nbsp;", "");
                txtclbrid.Text = grvnonesfb.Rows[grvnonesfb.SelectedIndex].Cells[3].Text.Replace("&nbsp;", "");
      


                //objBin.Write("On grvInstitution_SelectedIndexChanged Showed the Institution Details in the corresponding Controls,'" + ddlFinName.SelectedValue.Trim() + "','" + ddlEntityName.SelectedValue.Trim() + "','" + txtBinID.Text + "'", Session["LogFileName"].ToString());
                lockTextBoxes2();
                btnnew2.Visible = false;
                btnedit2.Visible = true;
                btndelete2.Visible = true;
                btncancel2.Visible = true;
                //ddlfin.Enabled = false;
                //txtdpbrid.Enabled = false;
                //txtclbrid.Enabled = false;
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objBin.Write("GenConfig:-Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }

        protected void btnEdit_Click(object sender, EventArgs e)
        {
            lblMsg.Text = "";
            ViewState["Save_Flag"] = "Update";
            unlockTextBoxesEdit();
            //grvBin.SelectedIndex = -1;
            gvBranchConfig.Enabled = false;
            btnNewInt.Visible = false;
            btnDeleteInt.Visible = false;
            btnEditInt.Visible = false;
            btnSaveInt.Visible = true;
            btnSaveInt.Text = "Update";
        }

        protected void btnedit2_Click(object sender, EventArgs e)
        {
            lblMsg.Text = "";
            ViewState["Save_Flag"] = "Update";
            unlockTextBoxesEdit2();
            //grvBin.SelectedIndex = -1;
            grvnonesfb.Enabled = false;
            btnnew2.Visible = false;
            btndelete2.Visible = false;
            btnedit2.Visible = false;
            btnsave2.Visible = true;
            btnsave2.Text = "Update";
        }


        protected void btnDelete_Click(object sender, EventArgs e)
        {

            try
            {
                lblMsg.Text = "";
                ShowMsg(objBrConfig.DeleteBrBranchConfig(txtBIC.Text));
                ClearAll();
                objBrConfig.BranchConfigurationGrid(gvBranchConfig, HttpContext.Current.Session["FinID"].ToString());
            }
            catch (Exception ex)
            {
                objBin.Write("Error Catched: On Deleting the Institution,'" + ex.Message.ToString() + "'", Session["LogFileName"].ToString());
                objBin.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Financial Details", ex.Message.ToString());
            }
        }

        protected void btndelete2_Click(object sender, EventArgs e)
        {

            try
            {
                lblMsg.Text = "";
                ShowMsg(objBrConfig.DeletecollBranchConfig(txtclbrid.Text));
                ClearAll2();
                objBrConfig.BranchNonEsfbGrid(grvnonesfb);
            }
            catch (Exception ex)
            {
                objBin.Write("Error Catched: On Deleting the Institution,'" + ex.Message.ToString() + "'", Session["LogFileName"].ToString());
                objBin.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Financial Details", ex.Message.ToString());
            }
        }
        //string strSql = "";
        //public string CheckBranchCodeAvailability(string branchCode)
        //{

        //    System.Threading.Thread.Sleep(200);
        //    DataTable dt = new DataTable();
        //    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
        //    strSql = "select * from RECON_CONFIG_BR_BRANCH where BIC='" + branchCode + "'";
        //    DAL.ReturnDataTable(strSql, CommandType.Text, dt);
        //    if (dt.Rows.Count > 0)
        //    {

        //        DataTable Dt1 = new DataTable();
        //        strSql = "select * from RECON_CONFIG_BR_BRANCH where BIC='" + branchCode + "'";
        //        DAL.ReturnDataTable(strSql, CommandType.Text, Dt1);
        //        json = JsonConvert.SerializeObject(Dt1);
        //        return json;
        //    }
        //    else
        //    {
        //        //return json(0);
        //    }
        //    //byte[] bytes = getByteArray();

        //    //json = JsonConvert.SerializeObject(bytes);
        //    return json;
        //}


    }
}