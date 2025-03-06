using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using CrystalDecisions.Web;
using CrystalDecisions.Reporting.WebControls;
using System.Web.UI.WebControls;
using Microsoft.Reporting.WebForms;
using InfoSoftGlobal;
namespace StarRecon
{
    public partial class RptViewer : System.Web.UI.Page
    {
        Recon_Reports.Reports ObjRpts = new Recon_Reports.Reports();

        protected void page_init(object sender, EventArgs e)
        {
            try
            {
                if (HttpContext.Current.Session["UserName"] == null)
                {
                    Session.Abandon();
                    Response.Redirect("Default.aspx");
                    return;
                }

                if (!IsPostBack == true)
                {
                    ObjRpts.Write("RptViewer Page load event started");
                    if (Session["ReportType"].ToString() == "R")
                        divSSRS.Style.Add("display", "inline");
                    else if (Session["ReportType"].ToString() == "C")
                        divCrystal.Style.Add("display", "inline");
                    Session.Remove("ReportOutput");
                    ObjRpts.RenderReport(CryViewer, RptsViewer, DivMasterContent);

                    ObjRpts.Write("RptViewer Page load event Ened");
                }
                this.CryViewer.ReportSource = Session["ReportOutput"];

            }
            catch (Exception ex)
            {
                ObjRpts.Write("Exception in RptViewer page : " + ex.Message.ToString());
            }
        }

        protected void Page_Unload(object sender, EventArgs e)
        {
            try
            {
                if (HttpContext.Current.Session["UserName"] == null)
                {
                    Session.Abandon();
                    Response.Redirect("Default.aspx");
                    return;
                }
                ObjRpts.Write("Exception in RptViewer page Page_Unload event Started: ");
                this.CryViewer.Dispose();
                this.CryViewer = null;
                GC.Collect();
                ObjRpts.Write("Exception in RptViewer page Page_Unload event ended: ");
            }
            catch (Exception ex)
            {
                ObjRpts.Write("Exception in RptViewer page Page_Unload event : " + ex.Message.ToString());
            }
        }

    }
}