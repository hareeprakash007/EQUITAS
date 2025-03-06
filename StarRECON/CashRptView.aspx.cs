using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

namespace StarRecon
{
    public partial class CashRptView : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            iframeExtractRejectReason.Attributes.Add("src", "Files\\EJFCRCASH\\Files\\" + Request.QueryString["Disp_ID"].ToString() + ".pdf");
            //iframeUploadRejectReason.Attributes.Add("src", "Upload\\Log\\" + Request.QueryString["rejectreason"].ToString()); 
        }
    }
}