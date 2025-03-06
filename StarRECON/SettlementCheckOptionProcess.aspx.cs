using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;
using System.Linq;
using System.Data;
using System.Data.OracleClient;
using System.Data.SqlClient;
using ReconDAL;
using System.Xml;
using System.IO;
using System.Text;
using System.Net;
using Recon_Common;
using System.Web.UI.HtmlControls;
using System.Collections;
using Settlement;

namespace StarRecon
{
    public partial class SettlementCheckOptionProcess : System.Web.UI.Page
    {
        //private string ScreenName = "Settlement Check Option Process";
        BL_Config_SettlementCheckOptionProcess objSettChkOptProc = new BL_Config_SettlementCheckOptionProcess();
        string Msg = string.Empty;
        //string PageName = string.Empty ;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Server.Transfer("Default.aspx");
            }
            btnFind.Attributes.Add("onclick", "return confirm('Are You Sure,Do You Want To Find?');");
            try
            {
                if (!IsPostBack)
                {
                    objSettChkOptProc.Write("SettlementChkOptionProcess Screen", Session["LogFileName"].ToString());
                    objSettChkOptProc.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Settlement Statement Entry Option", "Settlement Statement Entry Option Screen");
                    Session["SS_Final_Amount"] = "";
                    populateFinancialName();
                    ddlFinName.SelectedItem.Text = Session["FinName"].ToString().Trim();
                    populateEntity();
                    txtSettleDate.Text = "";
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objSettChkOptProc.Write("SettlementChkOptionProcess -Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ClearAll();
            objSettChkOptProc.Write("Call the Function ClearAll(),", Session["LogFileName"].ToString());
        }
        private void ClearAll()
        {
            txtSettleDate.Text = "";
            ddlEntityName.SelectedIndex = -1;
        }
        private string populateFinancialName()
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDataReader drFinancialName = objSettChkOptProc.Oracle_SettlementChkOption_PopFin();
                ddlFinName.Items.Add("--Select--");
                while (drFinancialName.Read() == true)
                {
                    ddlFinName.Items.Add(drFinancialName["FIN_NAME"].ToString());
                }
                drFinancialName.Close();
                drFinancialName.Dispose();
                ddlFinName.SelectedIndex = 0;
                return "OK";
            }
            else
            {
                SqlDataReader drFinancialName = objSettChkOptProc.SettlementChkOption_PopFin();
                ddlFinName.Items.Add("--Select--");
                while (drFinancialName.Read() == true)
                {
                    ddlFinName.Items.Add(drFinancialName["FIN_NAME"].ToString());
                }
                drFinancialName.Close();
                drFinancialName.Dispose();
                ddlFinName.SelectedIndex = 0;
                return "OK";
            }
        }
        private string populateEntity()
        {
            string FIN_ID = "";
            FIN_ID = Session["FinID"].ToString().Trim();
            ddlEntityName.Items.Clear();

            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                //TO POPULATE THE ENTITY NAME IN THE DROPDOWNLIST
                OracleDataReader drPopulateEntityName = objSettChkOptProc.Oracle_SettlementChkOption_PopEntity(HttpContext.Current.Session["FinID"].ToString());
                if (!drPopulateEntityName.HasRows)
                {
                    //activityLog.Write("On populateEntity,'" + msgConfig.GetXMLValues("KF_MSG_6") + "'", Session["LogFileName"].ToString());
                    //ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + msgConfig.GetXMLValues("KF_MSG_6") + "...!');", true);
                    ddlEntityName.Items.Add("--Select--");
                    drPopulateEntityName.Dispose();
                    drPopulateEntityName.Close();
                    ddlEntityName.Focus();
                    return "";
                }
                if (drPopulateEntityName.HasRows)
                {
                    ddlEntityName.Items.Add("--Select--");
                    while (drPopulateEntityName.Read())
                    {
                        ddlEntityName.Items.Add(drPopulateEntityName["ENTITY_NAME"].ToString());
                    }
                    ddlEntityName.SelectedIndex = 1;
                    drPopulateEntityName.Dispose();
                    drPopulateEntityName.Close();
                }
                return "OK";
            }
            else
            {
                //TO POPULATE THE ENTITY NAME IN THE DROPDOWNLIST
                SqlDataReader drPopulateEntityName = objSettChkOptProc.SettlementChkOption_PopEntity(HttpContext.Current.Session["FinID"].ToString());
                if (!drPopulateEntityName.HasRows)
                {
                    //activityLog.Write("On populateEntity,'" + msgConfig.GetXMLValues("KF_MSG_6") + "'", Session["LogFileName"].ToString());
                    //ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + msgConfig.GetXMLValues("KF_MSG_6") + "...!');", true);
                    ddlEntityName.Items.Add("--Select--");
                    drPopulateEntityName.Dispose();
                    drPopulateEntityName.Close();
                    ddlEntityName.Focus();
                    return "";
                }
                if (drPopulateEntityName.HasRows)
                {
                    ddlEntityName.Items.Add("--Select--");
                    while (drPopulateEntityName.Read())
                    {
                        ddlEntityName.Items.Add(drPopulateEntityName["ENTITY_NAME"].ToString());
                    }
                    ddlEntityName.SelectedIndex = 1;
                    drPopulateEntityName.Dispose();
                    drPopulateEntityName.Close();
                }
                return "OK";
            }
        }
        protected void btnFind_Click(object sender, EventArgs e)
        {
            try
            {
                string FIN_ID = "", ENTITY_ID = "", final_amount = "";
                DateTime settleDate, NowDate;
                settleDate = Convert.ToDateTime(txtSettleDate.Text.Trim());
                DateTime dateOnlySettle = settleDate.Date;
                NowDate = DateTime.Now;
                DateTime dateOnlyNow = NowDate.Date;
                if (settleDate > NowDate)
                {
                    //ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + msgConfig.GetXMLValues("SSOP_MSG_4") + "...!');", true);
                    return;
                }
                FIN_ID = Session["FinID"].ToString().Trim();
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    //ENTITY_ID = upload.findEntityID(ddlEntityName.SelectedItem.Text.Trim(), FIN_ID.Trim());
                    OracleDataReader drEntityID = objSettChkOptProc.Oracle_findEntityID(ddlEntityName.SelectedItem.Text.Trim(), FIN_ID.Trim());
                    if (drEntityID.Read())
                    {
                        ENTITY_ID = drEntityID["ENTITY_ID"].ToString();
                    }
                    else
                    {
                        ENTITY_ID = "";
                    }
                    drEntityID.Dispose();
                }
                else
                {
                    //ENTITY_ID = upload.findEntityID(ddlEntityName.SelectedItem.Text.Trim(), FIN_ID.Trim());
                    SqlDataReader drEntityID = objSettChkOptProc.findEntityID(ddlEntityName.SelectedItem.Text.Trim(), FIN_ID.Trim());
                    if (drEntityID.Read())
                    {
                        ENTITY_ID = drEntityID["ENTITY_ID"].ToString();
                    }
                    else
                    {
                        ENTITY_ID = "";
                    }
                    drEntityID.Dispose();
                }

                Session["SS_Final_Amount"] = "";
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    //OracleDataReader drSSFinalAmt = objSettChkOptProc.Oracle_SettlementChkOption_ButtonFind(HttpContext.Current.Session["FinID"].ToString(), ENTITY_ID, txtSettleDate.Text.Trim());
                    OracleDataReader drSSFinalAmt = objSettChkOptProc.Oracle_SettlementChkOption_ButtonFind(HttpContext.Current.Session["FinID"].ToString(), ENTITY_ID, txtSettleDate.Text.Trim());
                    if (drSSFinalAmt.Read())
                    {
                        final_amount = drSSFinalAmt["FINAL_AMOUNT"].ToString().Trim();
                        Session["SS_Final_Amount"] = drSSFinalAmt["FINAL_AMOUNT"].ToString().Trim();
                    }
                    drSSFinalAmt.Dispose();
                    drSSFinalAmt.Close();

                    Session["SS_Entity_Name"] = "";
                    Session["SS_Entity_Name"] = "";
                    Session["SS_Settle_Date"] = "";

                    Session["SS_Entity_Name"] = ddlEntityName.SelectedItem.Text.Trim();
                    Session["SS_Entity_ID"] = ENTITY_ID.Trim();
                    Session["SS_Settle_Date"] = txtSettleDate.Text.Trim();
                    Session["option_Value"] = false;

                    string details_settle = "";
                    details_settle = ddlEntityName.SelectedItem.Text.Trim() + "," + ENTITY_ID.Trim() + "," + txtSettleDate.Text.Trim();

                    Response.Redirect("SettlementEntryProcess.aspx", false);
                    //Response.Redirect("SettlementEntry.aspx", false);
                    //Response.Redirect("SettlementEntry.aspx?ent_name=" + ddlEntityName.SelectedItem.Text.Trim() + "&ent_id=" + ENTITY_ID.Trim() + "&settle_date=" + txtSettleDate.Text.Trim() + "&final_amount=" + final_amount.Trim() + "&fin_id=" + Session["FinID"].ToString().Trim());
                }
                else
                {
                    SqlDataReader drSSFinalAmt = objSettChkOptProc.SettlementChkOption_ButtonFind(HttpContext.Current.Session["FinID"].ToString(), ENTITY_ID, txtSettleDate.Text.Trim());
                    if (drSSFinalAmt.Read())
                    {
                        final_amount = drSSFinalAmt["FINAL_AMOUNT"].ToString().Trim();
                        Session["SS_Final_Amount"] = drSSFinalAmt["FINAL_AMOUNT"].ToString().Trim();
                    }
                    drSSFinalAmt.Dispose();
                    drSSFinalAmt.Close();

                    Session["SS_Entity_Name"] = "";
                    Session["SS_Entity_Name"] = "";
                    Session["SS_Settle_Date"] = "";

                    Session["SS_Entity_Name"] = ddlEntityName.SelectedItem.Text.Trim();
                    Session["SS_Entity_ID"] = ENTITY_ID.Trim();
                    Session["SS_Settle_Date"] = txtSettleDate.Text.Trim();
                    Session["option_Value"] = false;

                    string details_settle = "";
                    details_settle = ddlEntityName.SelectedItem.Text.Trim() + "," + ENTITY_ID.Trim() + "," + txtSettleDate.Text.Trim();

                    Response.Redirect("SettlementEntryProcess.aspx", false);
                    //Response.Redirect("SettlementEntry.aspx", false);
                    //Response.Redirect("SettlementEntry.aspx?ent_name=" + ddlEntityName.SelectedItem.Text.Trim() + "&ent_id=" + ENTITY_ID.Trim() + "&settle_date=" + txtSettleDate.Text.Trim() + "&final_amount=" + final_amount.Trim() + "&fin_id=" + Session["FinID"].ToString().Trim());
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objSettChkOptProc.Write("SettlementchkOptionProcess:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
    }
}