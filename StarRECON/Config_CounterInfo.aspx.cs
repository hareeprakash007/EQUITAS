using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;
namespace StarRECON
{
    public partial class Config_CounterInfo : System.Web.UI.Page
    {
        BL_Config_Terminal_Counter obj = new BL_Config_Terminal_Counter();
        public string PageName = "Config_CounterInfo";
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
                    obj.BindFinancial(ddlFinName, PageName, true);
                    obj.BindTerminalId(ddlTerminal, Session["FinId"].ToString(), PageName);
                    obj.BindCassetteDenomination(ddlCassette1, Session["FinId"].ToString(), PageName);
                    obj.BindCassetteDenomination(ddlCassette2, Session["FinId"].ToString(), PageName);
                    obj.BindCassetteDenomination(ddlCassette3, Session["FinId"].ToString(), PageName);
                    obj.BindCassetteDenomination(ddlCassette4, Session["FinId"].ToString(), PageName);
                }
            }
            catch (Exception ex)
            {
                obj.Write("Exception : " + ex.ToString());
            }
        }
    }
}
