using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.OracleClient;
using System.Data.SqlClient;
using ReconDAL;
using Recon_Configuration;
using System.Xml;
using System.IO;
using System.Text;
using System.Web.UI.HtmlControls;
using Recon_Common;
using System.Text.RegularExpressions;
using System.Drawing;
namespace StarRecon
{
    public partial class CurrencyConfig : System.Web.UI.Page
    {
        BL_Config_Currency objCur = new BL_Config_Currency();
        ActivityLog objAct = new ActivityLog();
        string ScreenName = "Currency config";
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
                HtmlGenericControl DivContent = (HtmlGenericControl)Master.FindControl("DivMasterContent");
                DivContent.Style.Add("height", "600px");
                if (!IsPostBack)
                {
                    btnCancel.Attributes.Add("onclick", "return confirm('Do you want to Cancel Currency Details');");
                    lockTextBoxes();
                    objAct.BindFinancial(ddlFinName, "CurrencyConfig.aspx",false);
                    objCur.BindReasonCode(ddlReason,Session["FinId"].ToString(), "ConfigCurrency");
                    objCur.GridPopulation(grvCurrencyConfig,Session["FinId"].ToString());

                    if (Session["Mode"].ToString() == "C")
                    {
                        lblReason.Visible = false;
                        ddlReason.Visible = false;
                        ddlReason.Enabled = false;
                        txtRemarks.Enabled = false;
                        txtRemarks.Visible = false;
                        lblRemark.Visible = false;
                    }
                    else
                    {
                        lblReason.Visible = false;
                        ddlReason.Visible = false;
                        ddlReason.Enabled = false;
                        txtRemarks.Enabled = false;
                        txtRemarks.Visible = false;
                        lblRemark.Visible = false;
                        txtCurAlias.Enabled = false;
                        txtCurCode.Enabled = false;
                        txtCurCountry.Enabled = false;
                        txtCurDesc.Enabled = false;
                        txtCurId.Enabled = false;
                        txtCurName.Enabled = false;
                        ddlFinName.Enabled = false;
                        btnEdit.Visible = false;
                        btnSave.Visible = false;
                        btnDelete.Visible = false;


                    }
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            unlockTextBoxes();
            objCur.Write("Call the Function unlockTextBoxes(),", Session["LogFileName"].ToString());
            grvCurrencyConfig.Enabled = false;
            btnNew.Visible = false;
            btnDelete.Visible = false;
            btnEdit.Visible = false;
            btnSave.Visible = true;
            btnSave.Text = "Update";
            ddlFinName.Enabled = true;
            txtCurAlias.Enabled = true;
            txtCurAlias.ReadOnly = false;
            txtCurCode.Enabled = true;
            txtCurCode.ReadOnly = false;
            txtCurCountry.Enabled = true;
            txtCurCountry.ReadOnly = false;
            txtCurDesc.Enabled = true;
            txtCurDesc.ReadOnly = false;
            txtCurName.Enabled = true;
            txtCurName.ReadOnly = false;
            grvCurrencyConfig.Enabled = false;
            //ViewState["Save_Flag"] = "Update";

            //if (Session["PFinId"] == "")
            //    ddlFinName.Enabled = true;
            //else
            //    ddlFinName.Enabled = false;
            //cblCurrAlias.Enabled = true;
            ////btnEditCur.Enabled = false;
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
           string Save_Flag = "";
           Save_Flag = ViewState["Save_Flag"].ToString();
           //txtCurAlias.Enabled = false;
           //txtCurCode.Enabled = false;
           //txtCurCountry.Enabled = false;
           //txtCurDesc.Enabled = false;
           //txtCurId.Enabled = false;
           //txtCurName.Enabled = false;
           //ddlFinName.Enabled = false;
           //btnSave.Visible = false;
           //btnNew.Visible = true;
           if (Session["Mode"].ToString() == "M")
           {
               if (Save_Flag == "Insert")
               {
                   if (!objCur.IsCurDetailExist(ddlFinName.SelectedValue.ToString(), txtCurName.Text.ToUpper(), txtCurAlias.Text.ToUpper(), txtCurCountry.Text.ToUpper(), txtCurCode.Text.ToString(), txtCurDesc.Text.ToUpper()))
                   {

                       ShowMsg(objCur.InsertCurrency(ddlFinName.SelectedValue.ToString(), txtCurCode.Text, txtCurName.Text.ToUpper(), txtCurCountry.Text.ToUpper(), txtCurAlias.Text.ToUpper(), txtCurDesc.Text.ToUpper(), Session["UserName"].ToString(), string.Empty, string.Empty, string.Empty, string.Empty));
                       objCur.GridPopulation(grvCurrencyConfig, ddlFinName.SelectedValue);
                       ddlFinName.Enabled = false;
                   }
                   else
                   {

                       lblMsg.Visible = true;
                       lblMsg.Text = "Currency Details Already Exist for this Currency code...!";
                       lblMsg.ForeColor = Color.Red;
                   }
               }
               else
               {
                   //if (!objCur.IsCurDetailExist(ddlFinName.SelectedValue.ToString(), txtCurName.Text.ToUpper(), txtCurAlias.Text.ToUpper(), txtCurCountry.Text.ToUpper(), txtCurCode.Text.ToString(), txtCurDesc.Text.ToUpper()))
                   //{
                       ShowMsg(objCur.UpdateCurrency(txtCurCode.Text, txtCurName.Text, txtCurCountry.Text, txtCurAlias.Text, txtCurDesc.Text, ViewState["CurCode"].ToString(), Session["FinID"].ToString(), Session["UserName"].ToString(), string.Empty));
                       objCur.GridPopulation(grvCurrencyConfig, ddlFinName.SelectedValue);
                   //}
                   //else
                   //{
                   //    lblMsg.Visible = true;
                   //    lblMsg.Text = "Currency Details Already Exist for this Currency code...!";
                   //    lblMsg.ForeColor = Color.Red;
                   //}
               }
           }

           else if (Session["Mode"].ToString() == "D")
           {
               if (Save_Flag == "Insert")
               {

                   if (!objCur.IsCurDetailExist(ddlFinName.SelectedValue.ToString(), txtCurName.Text.ToUpper(), txtCurAlias.Text.ToUpper(), txtCurCountry.Text.ToUpper(), txtCurCode.Text.ToString(), txtCurDesc.Text.ToUpper()))
                   {

                       ShowMsg(objCur.InsertCurrency(ddlFinName.SelectedValue.ToString(), txtCurCode.Text, txtCurName.Text.ToUpper(), txtCurCountry.Text.ToUpper(), txtCurAlias.Text.ToUpper(), txtCurDesc.Text.ToUpper(), Session["UserName"].ToString(), string.Empty, string.Empty, string.Empty, string.Empty));
                       objCur.GridPopulation(grvCurrencyConfig, ddlFinName.SelectedValue);
                       txtCurAlias.Enabled = false;
                       txtCurCode.Enabled = false;
                       txtCurCountry.Enabled = false;
                       txtCurDesc.Enabled = false;
                       txtCurId.Enabled = false;
                       txtCurName.Enabled = false;
                       ddlFinName.Enabled = false;
                       btnSave.Visible = false;
                       btnNew.Visible = true;
                       btnCancel.Visible = true;

                   }
                   else
                   {

                       lblMsg.Visible = true;
                       lblMsg.Text = "Currency Details Already Exist for this Currency code...!";
                       lblMsg.ForeColor = Color.Red;
                   }
               }

               else
               {

                   ShowMsg(objCur.UpdateCurrency(txtCurCode.Text, txtCurName.Text, txtCurCountry.Text, txtCurAlias.Text, txtCurDesc.Text, ViewState["CurCode"].ToString(), Session["FinID"].ToString(), Session["UserName"].ToString(), string.Empty));
                   objCur.GridPopulation(grvCurrencyConfig, ddlFinName.SelectedValue);
               }
           }



           else if (Session["Mode"].ToString() == "C")
           {
               if (ViewState["DelFlag"].ToString() == "P")
               {
                   ShowMsg(objCur.DeleteCurrency(txtCurCode.Text, txtCurName.Text, txtCurCountry.Text, txtCurAlias.Text, txtCurDesc.Text, ViewState["CurCode"].ToString(), Session["FinID"].ToString(), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text, "A"));
                   objCur.GridPopulation(grvCurrencyConfig, ddlFinName.SelectedValue);
               }
               else
               {
                   ShowMsg(objCur.UpdateCurrency(txtCurCode.Text, txtCurName.Text, txtCurCountry.Text, txtCurAlias.Text, txtCurDesc.Text, ViewState["CurCode"].ToString(), Session["FinID"].ToString(), Session["UserName"].ToString(), "A"));
                   objCur.GridPopulation(grvCurrencyConfig, ddlFinName.SelectedValue);
               }
           }






           else
           {
               ShowMsg(objCur.UpdateCurrency(txtCurCode.Text, txtCurName.Text, txtCurCountry.Text, txtCurAlias.Text, txtCurDesc.Text, ViewState["CurCode"].ToString(), Session["FinID"].ToString(), Session["UserName"].ToString(), string.Empty));
               objCur.GridPopulation(grvCurrencyConfig, ddlFinName.SelectedValue);
           }
            
            ClearAll();
            lockTextBoxes();
        }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    if ((Session["Mode"].ToString() != "M"))
            //    {
            //        lblReason.Visible = true;
            //        ddlReason.Visible = true;
            //        txtRemarks.Visible = true;
            //        lblRemark.Visible = true;

            //        if (ddlReason.SelectedItem.Text == "--Select--" && txtRemarks.Text == string.Empty)
            //        {
            //            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Eneter Remarks and Reason');", true);
            //            //grvCurrencyConfig.SelectedIndex = -1;
            //            return;
            //        }
            //        else
            //        {
            //            ShowMsg(objCur.DeleteCurrency(txtCurCode.Text, txtCurName.Text, txtCurCountry.Text, txtCurAlias.Text, txtCurDesc.Text, ViewState["CurCode"].ToString(), Session["FinID"].ToString(), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text));
            //            objCur.GridPopulation(grvCurrencyConfig, ddlFinName.SelectedValue);
            //            ClearAll();
            //            btnSave.Enabled = false;

            //        }
            //        lblReason.Visible = false;
            //        ddlReason.Visible = false;
            //        txtRemarks.Visible = false;
            //        lblRemark.Visible = false;
            //    }
                
            //}
            //catch (Exception Ex)
            //{
            //    ShowMsg(Ex.Message);
            //}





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
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Enter Remark and select Reasoncode...!');", true);
                        return;
                    }
                    else
                    {


                        if (ViewState["DelFlag"].ToString() == "P")                        
                        {
                            ShowMsg(objCur.DeleteCurrency(txtCurCode.Text, txtCurName.Text, txtCurCountry.Text, txtCurAlias.Text, txtCurDesc.Text, ViewState["CurCode"].ToString(), Session["FinID"].ToString(), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text,"DD"));
                            
                        }
                        else
                        {
                            ShowMsg(objCur.DeleteCurrency(txtCurCode.Text, txtCurName.Text, txtCurCountry.Text, txtCurAlias.Text, txtCurDesc.Text, ViewState["CurCode"].ToString(), Session["FinID"].ToString(), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text,"R"));
                            
                        }
                        objCur.GridPopulation(grvCurrencyConfig, ddlFinName.SelectedValue);
                        ClearAll();
                    }
                }

                else if (Session["Mode"].ToString() == "D")
                {
                    ShowMsg(objCur.DeleteCurrency(txtCurCode.Text, txtCurName.Text, txtCurCountry.Text, txtCurAlias.Text, txtCurDesc.Text, ViewState["CurCode"].ToString(), Session["FinID"].ToString(), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text,"A"));
                    
                    objCur.GridPopulation(grvCurrencyConfig, ddlFinName.SelectedValue);
                    ClearAll();
                }

                else if (Session["Mode"].ToString() == "M")
                {
                    ShowMsg(objCur.DeleteCurrency(txtCurCode.Text, txtCurName.Text, txtCurCountry.Text, txtCurAlias.Text, txtCurDesc.Text, ViewState["CurCode"].ToString(), Session["FinID"].ToString(), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text,"P"));
                    
                    objCur.GridPopulation(grvCurrencyConfig, ddlFinName.SelectedValue);
                    ClearAll();
                }
            }              


            catch (Exception ex)
            {
                objCur.Write("Error Catched: On Deleting the Institution,'" + ex.Message.ToString() + "'", Session["LogFileName"].ToString());
                objCur.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Financial Details", ex.Message.ToString());
            }
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        
            
            {
                Response.Redirect("Recon.aspx", false);
            }
        
        protected void grvCurrencyConfig_SelectedIndexChanged(object sender, EventArgs e)
        {
           
            try
            {
                lblMsg.Text = string.Empty;
                ViewState["CurCode"] = string.Empty;
                ViewState["CurName"] = string.Empty;
                ViewState["CurAlias"] = string.Empty;
                ViewState["CurDesc"] = string.Empty;
                objCur.BindFinancial(ddlFinName,ScreenName, false);
                ddlFinName.ClearSelection();
                ddlFinName.Items.FindByText(grvCurrencyConfig.SelectedRow.Cells[0].Text).Selected = true;
                Session["KEY"] = grvCurrencyConfig.SelectedRow.Cells[1].Text;
                txtCurCode.Text = grvCurrencyConfig.Rows[grvCurrencyConfig.SelectedIndex].Cells[2].Text.Trim();
                txtCurName.Text = grvCurrencyConfig.Rows[grvCurrencyConfig.SelectedIndex].Cells[3].Text.Trim();
                txtCurCountry.Text = grvCurrencyConfig.Rows[grvCurrencyConfig.SelectedIndex].Cells[4].Text.Trim();
                txtCurAlias.Text = grvCurrencyConfig.Rows[grvCurrencyConfig.SelectedIndex].Cells[5].Text.Trim();
                ViewState["DelFlag"] = grvCurrencyConfig.Rows[grvCurrencyConfig.SelectedIndex].Cells[15].Text.Replace("&nbsp;", "");
                if (grvCurrencyConfig.Rows[grvCurrencyConfig.SelectedIndex].Cells[6].Text.Trim() != "&nbsp;")
                {
                    txtCurDesc.Text = grvCurrencyConfig.Rows[grvCurrencyConfig.SelectedIndex].Cells[6].Text.Trim();
                }
                Session["Status"] = grvCurrencyConfig.SelectedRow.Cells[7].Text;
                ViewState["CurCode"] = txtCurCode.Text;
                ViewState["CurName"] = txtCurName.Text;
                ViewState["CurAlias"] = txtCurAlias.Text;
                ViewState["Save_Flag"] = "Update";
                lockTextBoxes();
                if (Session["Mode"].ToString() == "M")
                {
                    btnEdit.Visible = true;
                    btnNew.Visible = false;
                    btnDelete.Visible = true;
                    btnDelete.Text = "Delete";

                }
                else if (Session["Mode"].ToString() == "C")
                {
                    btnNew.Visible = false;
                    btnEdit.Visible = false;
                    btnSave.Visible = true;
                    btnSave.Text = "Authorize";
                    btnDelete.Visible = true;
                    btnDelete.Text = "De-Authorize";
                    lblReason.Visible = true;
                    ddlReason.Visible = true;
                    ddlReason.Enabled = true;
                    txtRemarks.Enabled = true;
                    txtRemarks.Visible = true;
                    lblRemark.Visible = true;
                    //btnCancel.Visible = true;
                }
                else
                {
                    //btnEdit.Visible = false;
                    //btnNew.Visible = false;
                    btnNew.Visible = false;
                    btnEdit.Visible = true;
                    btnEdit.Enabled = true;
                    btnDelete.Visible = true;
                    btnCancel.Visible = true;
                    btnSave.Visible = false;
                    ddlFinName.Enabled = false;
                    txtCurCode.Enabled = false;
                    txtCurAlias.Enabled = false;
                    txtCurCountry.Enabled = false;
                    txtCurName.Enabled = false;
                    txtCurDesc.Enabled = false;

                }

            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }
        //TO CLEAR THE VALUES IN THIS PAGE
        private void clearAll(int viewIndx)
        {
            if (viewIndx == 0)
            {
                btnEdit.Visible = false;
                btnSave.Visible = false;
                btnDelete.Visible = false;
                txtCurName.Text = "";
                txtCurAlias.Text = "";
                txtCurCode.Text = "";
                txtCurCountry.Text = "";
                txtCurDesc.Text = "";
                txtCurCode.Focus();
                //ddlFinName.SelectedIndex = 0;
                grvCurrencyConfig.Enabled = true;
                grvCurrencyConfig.SelectedIndex = -1;
                ViewState["Save_Flag"] = "1";
            }
            if (viewIndx == 1)
            {
                //btnEditCur.Enabled = false;
            }
        }
        protected void ddlFinName_SelectedIndexChanged(object sender, EventArgs e)
        {
            
                if (ddlFinName.SelectedValue != "0")
                {
                    grvCurrencyConfig.Enabled = true;
                    grvCurrencyConfig.SelectedIndex = -1;
                   
                }
                grvCurrencyConfig.Visible = true;
                objCur.GridPopulation(grvCurrencyConfig, ddlFinName.SelectedValue);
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

        public void ClearAll()
        {
            ddlFinName.ClearSelection();
            txtCurName.Text = string.Empty;
            txtCurDesc.Text = string.Empty;
            txtCurCountry.Text = string.Empty;
            txtCurCode.Text = string.Empty;
            txtCurAlias.Text = string.Empty;
            grvCurrencyConfig.SelectedIndex = -1;
            grvCurrencyConfig.Enabled = true;
            ViewState["Save_Flag"] = "1";
            txtCurId.ReadOnly = true;
            txtCurCode.ReadOnly = true;
            txtCurName.ReadOnly = true;
            txtCurCountry.ReadOnly = true;
            txtCurAlias.ReadOnly = true;
            txtCurDesc.ReadOnly = true;
            ddlReason.ClearSelection();
            txtRemarks.Text = string.Empty;
        }
        void lockTextBoxes()
        {
            if (Session["Mode"].ToString() == "M")
            {
                ddlFinName.Enabled = false;
                btnNew.Visible = true;
                btnEdit.Visible = false;
                btnCancel.Visible = true;
                btnDelete.Visible = false;
                btnSave.Visible = false;
                txtCurId.Enabled = false;
                txtCurCode.Enabled = false;
                txtCurName.Enabled = false;
                txtCurCountry.Enabled = false;
                txtCurAlias.Enabled = false;
                txtCurDesc.Enabled = false;
            }
            else if (Session["Mode"].ToString() == "C")
            {
                btnNew.Visible = false;
                btnEdit.Visible = false;
                btnSave.Text = "Authorize";
                btnSave.Visible = true;
                btnDelete.Visible = true;
                btnDelete.Text = "De-Authorize";
                btnCancel.Visible = true;
                txtCurAlias.Enabled = false;
                txtCurCode.Enabled = false;
                txtCurCountry.Enabled = false;
                txtCurDesc.Enabled = false;
                txtCurId.Enabled = false;
                txtCurName.Enabled = false;
                btnCancel.Visible = false;
                ddlFinName.Enabled = false;
            }
        }
        void unlockTextBoxes()
        {
            ddlFinName.Enabled = true;
            txtCurId.Enabled = true;
            txtCurCode.Enabled = true;
            txtCurName.Enabled = true;
            txtCurCountry.Enabled = true;
            txtCurAlias.Enabled = true;
            txtCurDesc.Enabled = true;
        }

        #region
        //ADDED BY SUMI
        //DATED 02-07-2014
        //protected void btnSaveCur_Click(object sender, EventArgs e)
        //{
        //    if (HttpContext.Current.Session["Checked_CurrencyCode"] != null)
        //    {
        //        string currencycode = HttpContext.Current.Session["Checked_CurrencyCode"].ToString();
        //        string[] listOfWords = currencycode.Split(',').Select(i => i.Trim()).ToArray();
        //        objCur.DeleteCurrencyFin(ddlFinName.SelectedValue);
        //        foreach (var items in listOfWords)
        //        {
        //            ShowMsg(objCur.InsertCurrencyFin(Session["FinId"].ToString(), items));
        //        }
        //        objCur.populateCurAlias(cblCurrAlias);
        //        SelectData();
        //        //ClearAll();
        //        cblCurrAlias.SelectedIndex = 0;
        //        btnSave.Visible = false;
        //    }
        //    else
        //    {
        //        ShowMsg("CURRENCY DETAILS HAS BEEN SAVED SUCCESSFULLY..");
        //    }
        //}

        protected void btnCancelCur_Click(object sender, EventArgs e)
        {
            ClearAll();
            //cblCurrAlias.SelectedIndex = 0;
            //btnEditCur.Enabled = true;
            //btnEditCur.Visible = true;
            btnEdit.Visible = false;
            btnDelete.Visible = false;
            //btnSaveCur.Visible = false;
            ddlFinName.Enabled = false;
            ddlFinName.Focus();
            ddlFinName.SelectedValue = "0";
            //cblCurrAlias.Enabled = false;
            //cblCurrAlias.SelectedValue = "0";
        }

        //protected void //btnEditCur_Click(object sender, EventArgs e)
        //{
        //    int Save_Flag = 0;

        //    txtCurAlias.ReadOnly = false;
        //    txtCurCode.ReadOnly = false;
        //    txtCurCountry.ReadOnly = false;
        //    txtCurDesc.ReadOnly = false;
        //    txtCurName.ReadOnly = false;
        //    grvCurrencyConfig.Enabled = false;
        //    btnDelete.Visible = false;
        //    //btnEditCur.Visible = false;
        //    btnSaveCur.Visible = true;
        //    if (Session["PFinId"] == "")
        //        ddlFinName.Enabled = true;
        //    else
        //        ddlFinName.Enabled = false;
        //    cblCurrAlias.Enabled = true;
        //    //btnEditCur.Enabled = false;
        //    btnSaveCur.Enabled = true;
        //}

        protected void cblCurrAlias_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                //string selected = "";
                //selected = cblCurrAlias.Items
                //           .Cast<ListItem>()
                //           .Where(li => li.Selected)
                //           .Aggregate(selected, (current,item) => current + (item.Value + ','));
                //selected = selected.TrimEnd(',');


                ////IEnumerable<int> allChecked = chkBoxList.Items
                ////                        .Cast<ListItem>()
                ////                        .Where(item => item.Selected)
                ////                        .Select(item => int.Parse(item.Value));
                ////List<string> selectedValues = cblCurrAlias.Items.Cast<ListItem>()
                //// .Where(li => li.Selected)
                ////.Select(li => li.Value)
                ////.ToList();

                //HttpContext.Current.Session["Checked_CurrencyCode"] = selected;
            }
            catch (Exception ex)
            {

                ex.Message.ToString();
            }
        }

        #endregion

        protected void btnNew_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            ClearAll();
            unlockTextBoxes();
            ddlFinName.Enabled = true;
            txtCurCode.Focus();
            grvCurrencyConfig.Enabled = false;
            btnNew.Visible = false;
            btnEdit.Visible = false;
            btnSave.Visible = true;
            btnCancel.Visible = true;
            btnDelete.Visible = false;
            txtCurAlias.ReadOnly = false;
            txtCurCode.ReadOnly = false;
            txtCurCountry.ReadOnly = false;
            txtCurDesc.ReadOnly = false;
            txtCurName.ReadOnly = false;
            ViewState["Save_Flag"] = "Insert";
            btnSave.Text = "Save";
        }

        protected void grvCurrencyConfig_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                if (Session["Mode"].ToString() == "C")
                {
                    e.Row.Cells[14].Text = "Select";
                    e.Row.Cells[15].Visible = true;
                }
                else
                {
                    e.Row.Cells[14].Text = "Select For Edit/Delete";
                }
            }

            //e.Row.Cells[15].Visible = false;
            //e.Row.Cells[1].Style.Add("display", "none");
        }

        protected void ddlReason_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlReason.Enabled = true;
            txtRemarks.Enabled = true;
        }
    }
}