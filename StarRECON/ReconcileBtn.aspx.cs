using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_TaskOperations;
using Recon_Common;
using System.Data.SqlClient;
using ReconDAL;
using System.Data;
namespace StarRecon
{
    public partial class ReconcileBtn : System.Web.UI.Page
    {
        ActivityLog log = new ActivityLog();
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (this.IsPostBack)
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    DAL.ExecuteDML("Proc_reconcile_engine", CommandType.Text);
                    Session["ReconMsg"] = "Success";
                    
                 /*   BL_Task_Reconcile Reconcile = new BL_Task_Reconcile(HttpContext.Current.Session);
                    log.Write("Reconciliation Page:-" + "Reconcile Button Click Event Start...!");
                    log.AuditTrail("Task_Reconcile.aspx", "Reconcile Button Click Event Start");
                    
                    
                    if (Reconcile.Reconcilation("Reconcile Page") == "Success")
                    {
                        log.Write("Reconciliation Page:-" + "Reconcilation Completed...!");
                        Session["ReconMsg"] = "Success";
                    }
                    else
                    {
                        log.Write("Reconciliation Page:-" + "Reconcilation Failure...!");
                        Session["ReconMsg"] = "Failure";
                    }

                    log.AuditTrail("Task_Reconcile.aspx", "Reconcile Button Click Event Completed");
                    log.Write("Reconciliation Page:-" + "Reconcile Button Click Event Completed...!");*/
                }
            }
            catch (Exception ex)
            {
                Session["ReconMsg"] = "Failure";
                log.Write("Exception in Reconciliation Page:-" + ex.Message + "...!");
            }
            finally
            {
              /*  if (Session["ConnectionObj"] != null)
                {
                    SqlConnection con = (SqlConnection)Session["ConnectionObj"];
                    if (con.State == 0)
                        con.Open();
                    else
                        con.Close();
                }*/
            }
        }
      
    }
}