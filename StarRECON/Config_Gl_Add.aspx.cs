using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;
using System.Data;
using System.Drawing;

namespace StarRECON
{
    public partial class Config_Gl_Add : System.Web.UI.Page
    {
        private string ScreenName = "GL ADD";
        BL_Config_GL_Add objectAct = new BL_Config_GL_Add();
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

                    objectAct.BindFinancial(ddlFinName, "Config_Gl_Add.aspx", false);
                    //   objectAct.BindReconType(ddlrecontype, "Config_GL_Account.aspx", false);
                    // objectAct.GridPopulation(GridGLAccount, Session["FinId"].ToString(), string.Empty, string.Empty);



                    if (Session["Mode"].ToString() == "C")
                    {
                        ddlFinName.Enabled = true;
                        // txtGLAccount.Enabled = true;
                        // DropProductType.Enabled = true;
                        // txtStatementAccount.Enabled = true;
                    }
                    else
                    {
                        ddlFinName.Enabled = false;
                        //txtGLAccount.Enabled = false;
                        //DropProductType.Enabled = false;
                        //txtStatementAccount.Enabled = false;
                        //ddlrecontype.Enabled = false;
                        //ddlreporttype.Enabled = false;
                        //txtBankName.Enabled = false;
                        btnNewInt.Visible = true;
                        btnCancelInt.Visible = true;
                        btnEditInt.Visible = false;
                        btnSaveInt.Visible = false;
                        btnDeleteInt.Visible = false;



                    }
                }

            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objectAct.Write("FinDetailConfig:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        protected void btnFilter_Click(object sender, EventArgs e)
        {
            objectAct.GridPopulation(GridGLAccount, Session["FinId"].ToString(), txtGLName.Text, TxtBranch.Text);

        }
        protected void Btnexport_Click(object sender, EventArgs e)
        {
            char quates = '\'';
            Response.ClearContent();
            Response.Buffer = true;
            DataTable dt = new DataTable();
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "\"" + "GLConfiguration" + ".xls" + "\""));
            //Response.AddHeader("content-disposition", "attachment; filename=GLConfiguration.xlsx");
            //Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            Response.ContentType = "application/ms-excel";
            dt = objectAct.GetGLDetails(GridGLAccount, HttpContext.Current.Session["FinID"].ToString());
            string str = string.Empty;
            foreach (DataColumn dtcol in dt.Columns)
            {
                Response.Write(str + dtcol.ColumnName);
                str = "\t";
            }
            Response.Write("\n");
            foreach (DataRow dr in dt.Rows)
            {
                str = "";
                for (int j = 0; j < dt.Columns.Count; j++)
                {
                    Response.Write(str + quates.ToString().Trim() + Convert.ToString(dr[j]));
                    str = "\t";
                }
                Response.Write("\n");
            }
            Response.End();
        }
        protected void btnNew_Click(object sender, EventArgs e)
        {
            // clearAll();
            GridGLAccount.Enabled = false;
            btnNewInt.Visible = false;
            btnEditInt.Visible = false;
            btnSaveInt.Visible = true;
            btnSaveInt.Text = "Save";
            btnDeleteInt.Visible = false;
            ViewState["Save_Flag"] = "Insert";
            unlockTextBoxes();
            lblMsg.Text = string.Empty;

        }
        void unlockTextBoxes()
        {

            ddlFinName.Enabled = true;
            txtGLAccount.Enabled = true;


        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            clearAll();
            //lockTextBoxes();
            Response.Redirect("Recon.aspx", false);
        }
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            ViewState["Save_Flag"] = "Update";
            unlockTextBoxes();
            // grvBin.SelectedIndex = -1;
            GridGLAccount.Enabled = false;
            btnNewInt.Visible = false;
            btnDeleteInt.Visible = false;
            btnEditInt.Visible = false;
            btnSaveInt.Visible = true;
            TxtState.Enabled = true;
            TxtDistrict.Enabled = true;
            TxtBranch.Enabled = true;
            TxtIFSCCode.Enabled = true;
            TxtSolID.Enabled = true;
            TxtMICRCode.Enabled = true;
            txtGLAccount.Enabled = true;
            txtGLName.Enabled = true;
            txtGLClassification.Enabled = true;
            txtDepartment.Enabled = true;
            txtReconOwner.Enabled = true;
            ddlEODZero.Enabled = true;
            btnSaveInt.Text = "Update";
        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {

            try
            {
                if (Session["Mode"].ToString() == "C")
                {
                    ShowMsg(objectAct.ManipulateGLAddConfig(ddlFinName.SelectedValue.ToString(), TxtState.Text, TxtDistrict.Text, TxtBranch.Text, TxtIFSCCode.Text, TxtSolID.Text, TxtMICRCode.Text, string.Empty, string.Empty, string.Empty, string.Empty, txtGLAccount.Text, txtGLName.Text, txtGLClassification.Text, ddlEODZero.SelectedItem.Text, txtDepartment.Text, string.Empty, txtReconOwner.Text, "Delete", string.Empty));
                    objectAct.GridPopulation(GridGLAccount, ddlFinName.SelectedValue, string.Empty, string.Empty);
                    clearAll();

                }

                else if (Session["Mode"].ToString() == "D")
                {
                    ShowMsg(objectAct.ManipulateGLAddConfig(ddlFinName.SelectedValue.ToString(), TxtState.Text, TxtDistrict.Text, TxtBranch.Text, TxtIFSCCode.Text, TxtSolID.Text, TxtMICRCode.Text, string.Empty, string.Empty, string.Empty, string.Empty, txtGLAccount.Text, txtGLName.Text, txtGLClassification.Text, ddlEODZero.SelectedItem.Text, txtDepartment.Text, string.Empty, txtReconOwner.Text, "Delete", string.Empty));
                    objectAct.GridPopulation(GridGLAccount, ddlFinName.SelectedValue, string.Empty, string.Empty);
                    clearAll();
                }

                else if (Session["Mode"].ToString() == "M")
                {
                    ShowMsg(objectAct.ManipulateGLAddConfig(ddlFinName.SelectedValue.ToString(), TxtState.Text, TxtDistrict.Text, TxtBranch.Text, TxtIFSCCode.Text, TxtSolID.Text, TxtMICRCode.Text, string.Empty, string.Empty, string.Empty, string.Empty, txtGLAccount.Text, txtGLName.Text, txtGLClassification.Text, ddlEODZero.SelectedItem.Text, txtDepartment.Text, string.Empty, txtReconOwner.Text, "Delete", string.Empty));
                    objectAct.GridPopulation(GridGLAccount, ddlFinName.SelectedValue, string.Empty, string.Empty);
                    clearAll();
                }
            }




            catch (Exception ex)
            {
                objectAct.Write("Error Catched: On Deleting the Institution,'" + ex.Message.ToString() + "'", Session["LogFileName"].ToString());
                objectAct.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Account Details", ex.Message.ToString());
            }
        }
        private void BindFinancial(DropDownList ddlFinName, string p, bool p_2)
        {
            throw new NotImplementedException();
        }

        private void clearAll()
        {
            GridGLAccount.Enabled = true;
            ddlFinName.Focus();
            txtGLAccount.Text = "";
            ddlFinName.SelectedValue = "0";
            //DropProductType.SelectedValue = "0";
            // txtStatementAccount.Text = "";
            // txtBankName.Text = "";
            ddlFinName.Enabled = false;
            txtGLAccount.Enabled = false;
            //  DropProductType.Enabled = false;
            //  txtStatementAccount.Enabled = false;
            //  txtBankName.Enabled = false;
            btnNewInt.Visible = true;
            btnCancelInt.Visible = true;
            btnEditInt.Visible = false;
            btnSaveInt.Visible = false;
            btnDeleteInt.Visible = false;
            //  ddlrecontype.SelectedValue = "0";
            //  ddlrecontype.Enabled = false;
            //  ddlreporttype.Enabled = false;
            // ddlreporttype.SelectedValue = "0";

        }

        protected void ddlrecontype_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (ddlrecontype.SelectedItem.Text == "BRS")
            //{

            //    ddlreporttype.Enabled = true;

            //}
            //else
            //{
            //    ddlreporttype.Enabled = false;

            //}


        }
        protected void btnSave_Click(object sender, EventArgs e)
        {

            try
            {

                if (Session["MODE"].ToString() == "C")
                {
                    if (ViewState["Save_Flag"].ToString() == "Insert")
                    {
                        if (!objectAct.checkAdd(ddlFinName.SelectedValue, txtGLAccount.Text, txtGLName.Text, txtGLClassification.Text))
                        {
                            ShowMsg(objectAct.ManipulateGLAddConfig(ddlFinName.SelectedValue.ToString(), TxtState.Text, TxtDistrict.Text, TxtBranch.Text, TxtIFSCCode.Text, TxtSolID.Text, TxtMICRCode.Text, string.Empty, string.Empty, string.Empty, string.Empty, txtGLAccount.Text, txtGLName.Text, txtGLClassification.Text, ddlEODZero.SelectedItem.Text, txtDepartment.Text, string.Empty, txtReconOwner.Text, "Insert", string.Empty));
                            objectAct.GridPopulation(GridGLAccount, Session["FinId"].ToString(), string.Empty, string.Empty);
                        }
                        else
                        {
                            lblMsg.Visible = true;
                            lblMsg.Text = "Account Details Already Exist";
                            lblMsg.ForeColor = Color.Red;
                        }
                    }
                    else
                    {

                        ShowMsg(objectAct.ManipulateGLAddConfig(ddlFinName.SelectedValue.ToString(), TxtState.Text, TxtDistrict.Text, TxtBranch.Text, TxtIFSCCode.Text, TxtSolID.Text, TxtMICRCode.Text, string.Empty, string.Empty, string.Empty, string.Empty, txtGLAccount.Text, txtGLName.Text, txtGLClassification.Text, ddlEODZero.SelectedItem.Text, txtDepartment.Text, string.Empty, txtReconOwner.Text, "Update", string.Empty));
                        objectAct.GridPopulation(GridGLAccount, Session["FinId"].ToString(), string.Empty, string.Empty);
                    }

                }

                if (Session["MODE"].ToString() == "M")
                {
                    if (ViewState["Save_Flag"].ToString() == "Insert")
                    {
                        if (!objectAct.checkAdd(ddlFinName.SelectedValue, txtGLAccount.Text, txtGLName.Text, txtGLClassification.Text))
                        {
                            ShowMsg(objectAct.ManipulateGLAddConfig(ddlFinName.SelectedValue.ToString(), TxtState.Text, TxtDistrict.Text, TxtBranch.Text, TxtIFSCCode.Text, TxtSolID.Text, TxtMICRCode.Text, string.Empty, string.Empty, string.Empty, string.Empty, txtGLAccount.Text, txtGLName.Text, txtGLClassification.Text, ddlEODZero.SelectedItem.Text, txtDepartment.Text, string.Empty, txtReconOwner.Text, "Insert", string.Empty));
                            objectAct.GridPopulation(GridGLAccount, Session["FinId"].ToString(), string.Empty, string.Empty);
                        }
                        else
                        {
                            lblMsg.Visible = true;
                            lblMsg.Text = "Account Details Already Exist";
                            lblMsg.ForeColor = Color.Red;
                        }
                    }
                    else
                    {
                        ShowMsg(objectAct.ManipulateGLAddConfig(ddlFinName.SelectedValue.ToString(), TxtState.Text, TxtDistrict.Text, TxtBranch.Text, TxtIFSCCode.Text, TxtSolID.Text, TxtMICRCode.Text, string.Empty, string.Empty, string.Empty, string.Empty, txtGLAccount.Text, txtGLName.Text, txtGLClassification.Text, ddlEODZero.SelectedItem.Text, txtDepartment.Text, string.Empty, txtReconOwner.Text, "Update", string.Empty));
                        objectAct.GridPopulation(GridGLAccount, Session["FinId"].ToString(), string.Empty, string.Empty);
                    }

                }
                if (Session["MODE"].ToString() == "D")
                {
                    if (ViewState["Save_Flag"].ToString() == "Insert")
                    {

                        if (!objectAct.checkAdd(ddlFinName.SelectedValue, txtGLAccount.Text, txtGLName.Text, txtGLClassification.Text))
                        {
                            ShowMsg(objectAct.ManipulateGLAddConfig(ddlFinName.SelectedValue.ToString(), TxtState.Text, TxtDistrict.Text, TxtBranch.Text, TxtIFSCCode.Text, TxtSolID.Text, TxtMICRCode.Text, string.Empty, string.Empty, string.Empty, string.Empty, txtGLAccount.Text, txtGLName.Text, txtGLClassification.Text, ddlEODZero.SelectedItem.Text, txtDepartment.Text, string.Empty, txtReconOwner.Text, "Insert", string.Empty));
                            objectAct.GridPopulation(GridGLAccount, Session["FinId"].ToString(), string.Empty, string.Empty);
                        }
                        else
                        {
                            lblMsg.Visible = true;
                            lblMsg.Text = "Account Details Already Exist";
                            lblMsg.ForeColor = Color.Red;
                        }
                    }
                    else
                    {

                        ShowMsg(objectAct.ManipulateGLAddConfig(ddlFinName.SelectedValue.ToString(), TxtState.Text, TxtDistrict.Text, TxtBranch.Text, TxtIFSCCode.Text, TxtSolID.Text, TxtMICRCode.Text, string.Empty, string.Empty, string.Empty, string.Empty, txtGLAccount.Text, txtGLName.Text, txtGLClassification.Text, ddlEODZero.SelectedItem.Text, txtDepartment.Text, string.Empty, txtReconOwner.Text, "Update", string.Empty));
                        objectAct.GridPopulation(GridGLAccount, Session["FinId"].ToString(), string.Empty, string.Empty);
                    }
                }
                clearAll();
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }
        //  protected void btnSave_Click(object sender, EventArgs e)
        //  {
        //      ShowMsg(objectAct.ManipulateGLAddConfig(ddlFinName.SelectedValue.ToString(), TxtState.Text, TxtDistrict.Text, TxtBranch.Text, TxtIFSCCode.Text, TxtSolID.Text, TxtMICRCode.Text, string.Empty, string.Empty, string.Empty, string.Empty, txtGLAccount.Text, txtGLName.Text, txtGLClassification.Text, ddlEODZero.SelectedItem.Text, txtDepartment.Text, string.Empty, txtReconOwner.Text, "Insert"));
        //          objectAct.GridPopulation(GridGLAccount, Session["FinId"].ToString());     
        //  }

        void lockTextBoxes()
        {
            if (Session["Mode"].ToString() == "D")
            {
                btnNewInt.Visible = false;
                btnNewInt.Enabled = true;
                btnEditInt.Visible = true;
                btnSaveInt.Visible = false;
                btnDeleteInt.Visible = true;
                btnCancelInt.Visible = true;

            }
            else
            {
                btnNewInt.Visible = false;
                btnNewInt.Enabled = false;
                btnEditInt.Visible = false;
                btnSaveInt.Visible = false;
                btnDeleteInt.Visible = false;
            }

        }
        protected void GridGLAdd_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {

                lblMsg.Text = string.Empty;
                ViewState["Save_Flag"] = "Update";

                ddlFinName.ClearSelection();
                //ddlrecontype.ClearSelection();
                //txtStatementAccount.Text = GridGLAccount.Rows[GridGLAccount.SelectedIndex].Cells[2].Text.Replace("&nbsp;", "");
                //txtBankName.Text = GridGLAccount.Rows[GridGLAccount.SelectedIndex].Cells[1].Text.Replace("&nbsp;", "");
                ddlFinName.Items.FindByText(GridGLAccount.Rows[GridGLAccount.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "")).Selected = true;
                //DropProductType.ClearSelection();
                //DropProductType.Items.FindByText(GridGLAccount.Rows[GridGLAccount.SelectedIndex].Cells[4].Text.Replace("&nbsp;", "")).Selected = true;
                //txtGLAccount.Text = GridGLAccount.Rows[GridGLAccount.SelectedIndex].Cells[3].Text.Replace("&nbsp;", "");
                //string created_date = GridGLAccount.Rows[GridGLAccount.SelectedIndex].Cells[5].Text.Replace("&nbsp;", "");
                //ddlrecontype.Items.FindByText(GridGLAccount.Rows[GridGLAccount.SelectedIndex].Cells[7].Text.Replace("&nbsp;", "")).Selected = true;
                //ddlreporttype.ClearSelection();
                //if (GridGLAccount.Rows[GridGLAccount.SelectedIndex].Cells[7].Text.Replace("&nbsp;", "") == "BRS")
                //{
                //    ddlreporttype.Items.FindByText(GridGLAccount.Rows[GridGLAccount.SelectedIndex].Cells[8].Text.Replace("&nbsp;", "")).Selected = true;
                //    ddlreporttype.Enabled = true;
                //}
                //ViewState["KeyValue"] = GridGLAccount.Rows[GridGLAccount.SelectedIndex].Cells[6].Text.Replace("&nbsp;", "");
                //HttpContext.Current.Session["KeyValue"] = GridGLAccount.Rows[GridGLAccount.SelectedIndex].Cells[6].Text.Replace("&nbsp;", "");
                TxtState.Text = GridGLAccount.SelectedRow.Cells[1].Text;
                TxtDistrict.Text = GridGLAccount.SelectedRow.Cells[2].Text;
                TxtBranch.Text = GridGLAccount.SelectedRow.Cells[3].Text;
                TxtIFSCCode.Text = GridGLAccount.SelectedRow.Cells[4].Text;
                TxtSolID.Text = GridGLAccount.SelectedRow.Cells[7].Text;
                TxtMICRCode.Text = GridGLAccount.SelectedRow.Cells[8].Text;
                txtGLAccount.Text = GridGLAccount.SelectedRow.Cells[9].Text;
                txtGLName.Text = GridGLAccount.SelectedRow.Cells[10].Text;
                txtGLClassification.Text = GridGLAccount.SelectedRow.Cells[12].Text;
                txtDepartment.Text = GridGLAccount.SelectedRow.Cells[13].Text;
                txtReconOwner.Text = GridGLAccount.SelectedRow.Cells[14].Text;
                HttpContext.Current.Session["KeyValue"] = GridGLAccount.Rows[GridGLAccount.SelectedIndex].Cells[6].Text.Replace("&nbsp;", "");
                ddlEODZero.ClearSelection();
                ddlEODZero.Items.FindByText(GridGLAccount.Rows[GridGLAccount.SelectedIndex].Cells[12].Text.Replace("&nbsp;", "")).Selected = true;
                //EODZero.Items = GridGLAccount.SelectedRow.Cells[11].Text;
                //txtGLClassification.Text = GridGLAccount.SelectedRow.Cells[10].Text;
                //txtGLClassification.Text = GridGLAccount.SelectedRow.Cells[10].Text;
                //TxtBranch.Text = GridGLAccount.SelectedRow.Cells[3].Text;
                lockTextBoxes();
                //unlockTextBoxes();
                //btnNewInt.Visible = false;
                //btnEditInt.Visible = true;
                //btnDeleteInt.Visible = true;
                //btnCancelInt.Visible = true;
                TxtState.Enabled = false;
                TxtDistrict.Enabled = false;
                TxtBranch.Enabled = false;
                TxtIFSCCode.Enabled = false;
                TxtSolID.Enabled = false;
                TxtMICRCode.Enabled = false;
                txtGLAccount.Enabled = false;
                txtGLName.Enabled = false;
                txtGLClassification.Enabled = false;
                txtDepartment.Enabled = false;
                txtReconOwner.Enabled = false;
                ddlEODZero.Enabled = false;

            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objectAct.Write("GenConfig:-Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }
        protected void GridGLAccount_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            //try
            //{

            //    if (e.Row.RowType == DataControlRowType.Header)
            //    {
            //        if (Session["Mode"].ToString() == "C")
            //        {
            //            e.Row.Cells[9].Text = "Select";
            //        }
            //        else
            //        {
            //            e.Row.Cells[9].Text = "Select For Edit/Delete";
            //        }
            //    }


            //}
            //catch (Exception ex)
            //{
            //    if (!ex.Message.Contains("Thread was being aborted"))
            //    {
            //        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
            //    }
            //}
        }
        private void ShowMsg(string Msg)
        {
            lblMsg.Visible = true;
            if (Msg.Contains("^")) { lblMsg.ForeColor = System.Drawing.Color.Red; }
            else { lblMsg.ForeColor = System.Drawing.Color.Green; }
            if (Session["Mode"].ToString() == "M")
            {
                lblMsg.Text = Msg.ToString().Replace("^", "");
            }
            if (Session["Mode"].ToString() == "C")
            {
                lblMsg.Text = Msg.ToString().Replace("^", "");
            }
            else if (Session["Mode"].ToString() == "D")
            {
            }
            //{
            //    if ((DropProductType.SelectedValue == "0") && (ddlFinName.SelectedValue == "0"))
            //    { lblMsg.Text = Msg.ToString().Replace("^", ""); }
            //    else
            //    { lblMsg.Text = Msg.ToString().Replace("^", ""); }
            //}
            else
            { lblMsg.Text = Msg.ToString().Replace("^", ""); }
        }
    }
}