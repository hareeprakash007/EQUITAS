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
    public partial class SettlementStatementProcess : System.Web.UI.Page
    {
        //private string ScreenName = "Settlement Statement Process";
        BL_Config_SettlementStatementProcess objSettStatProc = new BL_Config_SettlementStatementProcess();
        string Msg = string.Empty;
        //string PageName = "";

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
                objSettStatProc.Write("SettlementStatementProcess:- Sql Connection Open", Session["LogFileName"].ToString());
                btnSettlementStatementCancel.Attributes.Add("onclick", "return confirm('Are You Sure,Do You Want To Cancel?');");
                btnSettlementStatementFind.Attributes.Add("onclick", "return confirm('Are You Sure,Do You Want To Find?');");

                if (!IsPostBack)
                {
                    string funValue = populateEntity();
                    if (funValue != "OK")
                    {
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objSettStatProc.Write("SettlementStatementProcess -Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        protected void btnSettlementStatementCancel_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }

            ddlSelectNetworkType.SelectedIndex = -1;
            ddlSettlementType.SelectedIndex = -1;
            txtSettleDate.Text = "";
            ddlSelectNetworkType.Focus();
        }
        protected void btnSettlementStatementFind_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {
                ////OPEN CONNECTION 
                //db.SqlConnectionOpen();
                //activityLog.Write("SettlementStatement:- Sql Connection Open", Session["LogFileName"].ToString());
                //db.SqlTransaction();

                string settleDT = "";
                Session["NETWORK_NAME"] = "";
                Session["SETTLEMENT_TYPE"] = "";
                Session["SETTLEMENT_DATE"] = "";
                Session["SETTLEMENT_ENTITYID"] = "";
                Session["SETTLEMENT_ENTRYDATE"] = "";
                string ErrorMessage;
                ErrorMessage = string.Empty;

                //=========================================================================================
                if ((txtSettleDate.Text == string.Empty) && (txtSettleDate.Text == ""))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Select the Settlement Date...!');", true);
                    return;
                }
                settleDT = txtSettleDate.Text;
                //clsExtractANDUpload extractUpload = new clsExtractANDUpload();
                //if (!validate.IsDate(settleDT))
                //{
                //    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + msgConfig.GetXMLValues("SS_MSG_3") + "');", true);
                //    txtSettleDate.Text = "";
                //    txtSettleDate.Focus();
                //    return;
                //}

                //DateTime SelectDate = new DateTime();
                //SelectDate = Convert.ToDateTime(settleDT.Trim());
                //if (SelectDate > DateTime.Now)
                //{
                //    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + msgConfig.GetXMLValues("SS_MSG_4") + "');", true);
                //    txtSettleDate.Text = "";
                //    txtSettleDate.Focus();
                //    return;
                //}
                //settleDT = extractUpload.DateConversion("dd/MM/yy", settleDT, "dd-MMM-yy");
                settleDT = EJDateConversion("dd/MM/yy", settleDT, "dd-MMM-yy");
                //==========================================================================================

                objSettStatProc.Write("Settlement Statement for " + settleDT, Session["LogFileName"].ToString());

                Session["SETTLEMENT_DATE"] = settleDT.Trim();
                Session["NETWORK_NAME"] = ddlSelectNetworkType.SelectedItem.Text.Trim();
                Session["SETTLEMENT_TYPE"] = ddlSettlementType.SelectedItem.Text.Trim();
                Session["SETTLEMENT_ENTITYID"] = ddlSelectNetworkType.SelectedValue.Trim();
                Session["SETTLEMENT_ENTRYDATE"] = Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yy");
                ////db.SqlCmd.CommandText = "SELECT * FROM RECON_SETTLEMENT_ENTRY WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "'";
                ////SqlDataReader dr = db.SqlCmd.ExecuteReader();
                ////if (dr.Read())
                ////{
                ////    Session["SETTLEMENT_DATE"] = dr["SETTLEMENT_DATE"].ToString().Trim();
                ////    Session["NETWORK_NAME"] = dr["NETWORK_NAME"].ToString().Trim();
                ////    Session["SETTLEMENT_TYPE"] = dr["SETTLEMENT_TYPE"].ToString().Trim();
                ////}
                ////dr.Dispose();
                ////dr.Close();
                ////db.SqlCommmandDispose();
                ////db.SqlConnectionClose();

                Response.Redirect("NetworkwiseDailySettlementStatementProcess.aspx");
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objSettStatProc.Write("SettlementStatementProcess:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        public string EJDateConversion(string dateInputFormat, string dateInput, string dateOutputFormat)
        {
            string dateOutput = dateInput;

            if (dateInputFormat == "JD")//TO CONVERT FROM JULIAN DATE FORMAT
            {
                int IPDate = Convert.ToInt32(dateInput);
                int CalYear;
                if (IPDate <= System.DateTime.Now.DayOfYear)
                    CalYear = System.DateTime.Now.Year;
                else
                    CalYear = System.DateTime.Now.Year - 1;

                int MaxDayinYear = 365;
                if (DateTime.IsLeapYear(CalYear))
                    MaxDayinYear = 366;
                if ((Convert.ToInt32(dateInput) >= 1) && (Convert.ToInt32(dateInput) <= MaxDayinYear))
                {
                    DateTime OutDate = new DateTime(CalYear, 1, 1);
                    OutDate = OutDate.AddDays(IPDate - 1);
                    dateOutput = OutDate.ToString(dateOutputFormat);
                    return dateOutput;
                }
                else
                    return dateOutput;
            }

            string specialchars = ",./':\\-*$#@!~?|+=<>";
            char[] spl = specialchars.ToCharArray();
            int i = -1;

            //TO REMOVE SPECIAL CHARACTORS FROM DATE FORMAT

            do
            {
                i = dateInputFormat.IndexOfAny(spl);
                if (i >= 0)
                    dateInputFormat = dateInputFormat.Remove(i, 1);
            } while (i >= 0);

            //TO REMOVE SPECIAL CHARACTERS FROM INPUT DATE

            i = -1;
            do
            {
                i = dateInput.IndexOfAny(spl);
                if (i >= 0)
                    dateInput = dateInput.Remove(i, 1);
            } while (i >= 0);

            //DATE CONVERSION TO UPLOAD FORMAT
            if (dateInput.Length == dateInputFormat.Length)
            {
                //DATE EXTRACTION FROM INPUT DATE STRING
                string day, month, year;
                day = ""; month = ""; year = "";
                int FirstIndex, LastIndex;
                FirstIndex = dateInputFormat.ToUpper().IndexOf('D');
                LastIndex = dateInputFormat.ToUpper().LastIndexOf('D');
                day = dateInput.Substring(FirstIndex, (LastIndex - FirstIndex) + 1);

                FirstIndex = dateInputFormat.ToUpper().IndexOf('M');
                LastIndex = dateInputFormat.ToUpper().LastIndexOf('M');
                month = dateInput.Substring(FirstIndex, (LastIndex - FirstIndex) + 1);

                FirstIndex = dateInputFormat.ToUpper().IndexOf('Y');
                LastIndex = dateInputFormat.ToUpper().LastIndexOf('Y');
                year = dateInput.Substring(FirstIndex, (LastIndex - FirstIndex) + 1);

                if (month.Length > 2)
                {
                    switch (month.Substring(0, 3).ToUpper())
                    {
                        case "JAN":
                            month = "01";
                            break;
                        case "FEB":
                            month = "02";
                            break;
                        case "MAR":
                            month = "03";
                            break;
                        case "APR":
                            month = "04";
                            break;
                        case "MAY":
                            month = "05";
                            break;
                        case "JUN":
                            month = "06";
                            break;
                        case "JUL":
                            month = "07";
                            break;
                        case "AUG":
                            month = "08";
                            break;
                        case "SEP":
                            month = "09";
                            break;
                        case "OCT":
                            month = "10";
                            break;
                        case "NOV":
                            month = "11";
                            break;
                        case "DEC":
                            month = "12";
                            break;
                    }
                }

                //DATE CONVERSION OF EXPECTED FORMAT:
                if (dateOutputFormat.ToLower() == "ddmmyy")
                { dateOutput = day + month + year; }
                else
                {
                    if (year.Length == 2)
                    {
                        year = (2000 + Convert.ToInt32(year)).ToString();
                    }
                    //DateTime DT = Convert.ToDateTime("" + Convert.ToInt32(day) + "/" + Convert.ToInt32(month) + "/" + Convert.ToInt32(year) + "");
                    DateTime DT = new DateTime(Convert.ToInt32(year), Convert.ToInt32(month), Convert.ToInt32(day));
                    dateOutput = DT.ToString(dateOutputFormat);
                }
            }
            return dateOutput;
        }
        protected void ddlFinName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            string funValue = "";
            try
            {
                funValue = populateEntity();
                if (funValue != "OK")
                {
                    return;
                }
                else
                {
                    ddlFinName.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objSettStatProc.Write("SettlementStatementProcess:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }
        private string populateEntity()
        {
            string Fin_ID = string.Empty;
            string Fin_Desc = string.Empty;
            string ENTITY_ID = string.Empty;

            ddlSelectNetworkType.Items.Clear();
            ddlFinName.Items.Clear();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDataReader drFetchFinID = objSettStatProc.Oracle_SettlementStatement_PopEntity(HttpContext.Current.Session["FinID"].ToString());
                if (drFetchFinID.Read())
                {
                    Fin_ID = drFetchFinID["FIN_ID"].ToString().Trim();
                    Fin_Desc = drFetchFinID["FIN_DESC"].ToString().Trim();
                    ddlFinName.Items.Add(new ListItem(Fin_Desc, Fin_ID));
                }
                drFetchFinID.Dispose();
                if (Fin_ID != "")
                {
                    //TO POPULATE THE ENTITY NAME IN THE DROPDOWNLIST
                    OracleDataReader drPopulateEntityName = objSettStatProc.Oracle_SettlementStatement_PopEntity1(HttpContext.Current.Session["FinID"].ToString());
                    if (!drPopulateEntityName.HasRows)
                    {
                        //activityLog.Write("On populateEntity,'" + msgConfig.GetXMLValues("KF_MSG_6") + "'", Session["LogFileName"].ToString());
                        //ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + msgConfig.GetXMLValues("KF_MSG_6") + "...!');", true);
                        ddlSelectNetworkType.Items.Add(new ListItem("--Select--", "--Select--"));
                        drPopulateEntityName.Dispose();
                        drPopulateEntityName.Close();
                        ddlSelectNetworkType.Focus();
                        return "";
                    }
                    if (drPopulateEntityName.HasRows)
                    {
                        ddlSelectNetworkType.Items.Add("--Select--");
                        while (drPopulateEntityName.Read())
                        {
                            if (drPopulateEntityName["ENTITY_NAME"].ToString().Trim().ToUpper() == "SWITCH")
                            {
                                ddlSelectNetworkType.Items.Add(new ListItem(Fin_Desc.ToString().Trim(), drPopulateEntityName["ENTITY_ID"].ToString()));
                            }
                            else
                            {
                                ddlSelectNetworkType.Items.Add(new ListItem(drPopulateEntityName["ENTITY_NAME"].ToString(), drPopulateEntityName["ENTITY_ID"].ToString()));
                            }
                        }
                        //db.SqlCommmandDispose();
                        drPopulateEntityName.Dispose();
                        drPopulateEntityName.Close();

                        ddlSelectNetworkType.SelectedIndex = 0;
                    }
                }
                else
                {
                    ddlFinName.Items.Clear();
                    return "";
                }
                return "OK";
            }
            else
            {
                SqlDataReader drFetchFinID = objSettStatProc.SettlementStatement_PopEntity(HttpContext.Current.Session["FinID"].ToString());
                if (drFetchFinID.Read())
                {
                    Fin_ID = drFetchFinID["FIN_ID"].ToString().Trim();
                    Fin_Desc = drFetchFinID["FIN_DESC"].ToString().Trim();
                    ddlFinName.Items.Add(new ListItem(Fin_Desc, Fin_ID));
                }
                drFetchFinID.Dispose();
                if (Fin_ID != "")
                {
                    //TO POPULATE THE ENTITY NAME IN THE DROPDOWNLIST
                    SqlDataReader drPopulateEntityName = objSettStatProc.SettlementStatement_PopEntity1(HttpContext.Current.Session["FinID"].ToString());
                    if (!drPopulateEntityName.HasRows)
                    {
                        //activityLog.Write("On populateEntity,'" + msgConfig.GetXMLValues("KF_MSG_6") + "'", Session["LogFileName"].ToString());
                        //ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + msgConfig.GetXMLValues("KF_MSG_6") + "...!');", true);
                        ddlSelectNetworkType.Items.Add(new ListItem("--Select--", "--Select--"));
                        drPopulateEntityName.Dispose();
                        drPopulateEntityName.Close();
                        ddlSelectNetworkType.Focus();
                        return "";
                    }
                    if (drPopulateEntityName.HasRows)
                    {
                        ddlSelectNetworkType.Items.Add("--Select--");
                        while (drPopulateEntityName.Read())
                        {
                            if (drPopulateEntityName["ENTITY_NAME"].ToString().Trim().ToUpper() == "SWITCH")
                            {
                                ddlSelectNetworkType.Items.Add(new ListItem(Fin_Desc.ToString().Trim(), drPopulateEntityName["ENTITY_ID"].ToString()));
                            }
                            else
                            {
                                ddlSelectNetworkType.Items.Add(new ListItem(drPopulateEntityName["ENTITY_NAME"].ToString(), drPopulateEntityName["ENTITY_ID"].ToString()));
                            }
                        }
                        //db.SqlCommmandDispose();
                        drPopulateEntityName.Dispose();
                        drPopulateEntityName.Close();

                        ddlSelectNetworkType.SelectedIndex = 0;
                    }
                }
                else
                {
                    ddlFinName.Items.Clear();
                    return "";
                }
                return "OK";
            }
        }

    }
}