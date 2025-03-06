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
using Recon_Common;
using Recon_TaskOperations;
using System.Web.UI.HtmlControls;

namespace StarRecon
{
    public partial class ResponseCodes : System.Web.UI.Page
    {
        BL_Config_ResponseCode objAct = new BL_Config_ResponseCode();
        public string ScreenName = "ResponseCode";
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
                    HtmlGenericControl DivContent = (HtmlGenericControl)Master.FindControl("DivMasterContent");
                    DivContent.Style.Add("height", "500px");
                    objAct.BindEntity(ddlEntity,Session["FinId"].ToString(),"Response Code.aspx");
                    objAct.BindResponse(grvResponseCode);
                }
            }
            catch (Exception ex)
            {
                objAct.Write(ScreenName + "ResponseCode PageLoad Exception" + ex.Message);
            }
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                objAct.DeleteResponse(Session["FinId"].ToString(), ddlEntity.SelectedValue);
                GridViewRow grrow;
                for (int i = 0; i < grvResponseCode.Rows.Count; i++)
                {
                    grrow = grvResponseCode.Rows[i];
                    DropDownList ddl = (DropDownList)grrow.FindControl("ddlResponse");
                    if (ddl.SelectedIndex != 0)
                    {
                        ShowMsg(objAct.InsertResponse(Session["FinId"].ToString(), ddlEntity.SelectedValue, grvResponseCode.Rows[i].Cells[0].Text.Trim(), ddl.SelectedValue));
                    }
                    ddl.SelectedIndex = 0;
                }
                ddlEntity.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                objAct.Write(ScreenName + "ResponseCode Saved" + ex.Message);
            } 
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ddlEntity.SelectedIndex = 0;
            GridViewRow grrow;
            for (int i = 0; i < grvResponseCode.Rows.Count; i++)
            {
                grrow = grvResponseCode.Rows[i];
                DropDownList ddl = (DropDownList)grrow.FindControl("ddlResponse");
                ddl.SelectedIndex = 0;
            }
        }
        protected void ddlEntity_SelectedIndexChanged(object sender, EventArgs e)
        {
            objAct.GridResponse(grvResponseCode, ddlEntity.SelectedValue.ToString());
        }
        protected void grvResponseCode_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            e.Row.Cells[3].Style.Add("display", "none");
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (e.Row.Cells[3].Text.Trim().Replace("&nbsp;", "") != "")
                {
                    DropDownList ddl = (DropDownList)e.Row.FindControl("ddlResponse");
                    ddl.SelectedValue = e.Row.Cells[3].Text.Trim();
                }
            }
        }
        private void ShowMsg(string Msg)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
        }
    }
}
          