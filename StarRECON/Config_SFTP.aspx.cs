using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_TaskOperations;
using System.Data;
namespace StarRECON
{
    public partial class Config_SFTP : System.Web.UI.Page
    {
        PCIDSS.PCIDSS PCI = new PCIDSS.PCIDSS();
        BL_Task_EJRenaming Obj = new BL_Task_EJRenaming();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Btnupdate.Visible = false;
                btnSubmit.Visible = false;
                GetSFTPdetails();
            }
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            lblMsg.Text = string.Empty;
            lblMsg.Text = Obj.ManipulateSFTPConfiguration(txtIPAddress.Text, txtSFTPUsername.Text, txtPassword.Text, txtSFTPFilePath.Text,txtStarRECONPath.Text, rblSFTPStatus.SelectedValue, txtRemarks.Text,"Insert");
            Clear();
        }

        protected void Btnupdate_Click(object sender, EventArgs e)
        {
            lblMsg.Text = string.Empty;
            lblMsg.Text = Obj.ManipulateSFTPConfiguration(txtIPAddress.Text, txtSFTPUsername.Text, txtPassword.Text, txtSFTPFilePath.Text, txtStarRECONPath.Text, rblSFTPStatus.SelectedValue, txtRemarks.Text,"Update");
            Clear();
        }
        public void GetSFTPdetails()
        {
            DataTable DT = new DataTable();
            DT = Obj.GetSFTPDetails();
            if (DT.Rows.Count > 0)
            {
                txtIPAddress.Text = DT.Rows[0]["SRC_IPADDRESS"].ToString();
                txtSFTPUsername.Text = DT.Rows[0]["SRC_USERNAME"].ToString();
                txtSFTPFilePath.Text = DT.Rows[0]["SOURCE_PATH"].ToString();
                txtRemarks.Text = DT.Rows[0]["REMARKS"].ToString();
                Btnupdate.Visible = true;

            }
            else
            {
                btnSubmit.Visible = true;
            }
        }
        public void Clear()
        {
            txtIPAddress.Text = string.Empty;
            txtSFTPUsername.Text = string.Empty;
            txtSFTPFilePath.Text = string.Empty;
            txtRemarks.Text = string.Empty;
            txtPassword.Text = string.Empty;
        }
    }
}