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
    public partial class NostroExchangerate : System.Web.UI.Page
    {
        BL_Config_NostroCurr Nostroexchage = new BL_Config_NostroCurr();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                deleteolddata();
                Nostroexchage.GridPopulation(SettlementGrid);
            }
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {

            if (!Nostroexchage.checkSettlementdetails(HttpContext.Current.Session["FinID"].ToString(), txtcurrname.Text, txtexchangerate.Text))
            {
                Nostroexchage.ManipulateSettlementdetails(HttpContext.Current.Session["FinID"].ToString(), txtcurrname.Text, txtexchangerate.Text);
                lblMsg.Text = "Exchange Details saved sucessfully";
                Nostroexchage.GridPopulation(SettlementGrid);
                clear();
            }
            else
            {
                lblMsg.Text = "Exchange Details already exisits";
            }

        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            clear();
        }
        public void clear()
        {
            txtcurrname.Text = "";
            txtexchangerate.Text = "";
        }
        protected void SettlementGrid_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Delete")
            {
                int ID = Convert.ToInt32(e.CommandArgument);
                Delete(ID);
                Nostroexchage.GridPopulation(SettlementGrid);
            }
        }
        public void Delete(int RowID)
        {
            Nostroexchage.deleteSettlementdetails(HttpContext.Current.Session["FinID"].ToString(), RowID);
            Nostroexchage.GridPopulation(SettlementGrid);
            lblMsg.Text = "";
            lblMsg.Text = "Settlement Details Deleted sucessfully";
        }
        public void deleteolddata()
        {
            Nostroexchage.deleteolddate(HttpContext.Current.Session["FinID"].ToString());
        }
        protected void btndelete_Click(object sender, EventArgs e)
        {
            deleteolddata();
        }
    }
}