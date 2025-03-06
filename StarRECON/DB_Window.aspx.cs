using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Common;
using System.Data;
using ReconDAL;
using ClosedXML.Excel;
using System.IO;
using System.Text.RegularExpressions;
using Recon_Users;
using System.Globalization;
using Excel;
using SpireXLS = Spire.Xls;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using System.Xml;

namespace StarRecon
{
    public partial class DB_Window : System.Web.UI.Page
    {
         ActivityLog objAct = new ActivityLog();
         BL_User_Details ObjUser = new BL_User_Details();
        string Qry = string.Empty;
        string Msg = string.Empty;
        string TABLENAME = string.Empty;
        string TABLENAME1 = string.Empty;
        string TBLName = string.Empty;
        string newName = string.Empty;
        string Status = string.Empty;
        string sFilter = string.Empty;
        string currentName = string.Empty;
        public string ScreenName = "Data Retrival";
        string DownloadFilesPath;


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
                    BtnExecute.Visible = false;
                    Get_GV_Default();
                }
                string path = Server.MapPath(@"Files\DataRetrival\");

                if (!(Directory.Exists(path)))
                {
                    Directory.CreateDirectory(path);
                    
                }  
            }
            catch (Exception ex)
            {
              
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objAct.Write("Data Retrival :-Exception: " + ex.Message);
                }
            }
        }
        protected void btnEnter_Click(object sender, EventArgs e)
        {
            Qry = txtQuery.Text.ToUpper();

            if (ddlStatementType.SelectedItem.Text =="SELECT")
            {
                if (Qry.StartsWith("SELECT"))
                {
                    BtnExecute.Visible = true; 
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Pls Enter Valid Query')", true);
                }
            }
            if (ddlStatementType.SelectedItem.Text == "UPDATE")
            {
                if (Qry.StartsWith("UPDATE"))
                {
                    BtnExecute.Visible = true; 
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Pls Enter Valid Query')", true);
                }
            }
            if (ddlStatementType.SelectedItem.Text == "Others")
            {
                BtnExecute.Visible = true;
            }        
        }
        protected void Btnexport_Click(object sender, EventArgs e)
        {
            if (txtStartTransactionDate.Text !="" && txtEndTransactionDate.Text !="")
            {
                DataTable dt = new DataTable();
                //String Qry = "";
                try
                {
                    if ((HttpContext.Current.Session["General_DB"].ToString()) == "1")
                    {
                        Qry = "select * from RECON_DATA_RETRIVAL_ACTIVITY where USER_ACTIVITY_DATE between '" + txtStartTransactionDate.Text + "' and '" + txtEndTransactionDate.Text + "'";
                        OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                        DAL.ReturnDataTable(Qry, CommandType.Text, dt);

                    }
                    else if ((HttpContext.Current.Session["General_DB"].ToString()) == "2")
                    {
                        Qry = "select * from RECON_DATA_RETRIVAL_ACTIVITY where USER_ACTIVITY_DATE between '" + txtStartTransactionDate.Text + "' and '" + txtEndTransactionDate.Text + "'";
                        SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                        DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                    }

                    gvfile.Visible = true;
                    gvfile.DataSource = dt;
                    gvfile.DataBind();
                }
                catch (Exception Ex)
                {
                    Clear();
                    ShowMsg(Ex.Message.Replace("'", "").Replace(@"\", ""));
                }
            }
            else
            {
                ShowMsg("Pls Select date...!");
            }
               
        }
        protected void BtnExecute_Click(object sender, EventArgs e)
        {

                try
                {
                    if (ddlStatementType.SelectedItem.Text == "UPDATE")
                    {
                        try
                        {
                            DataSet DS = new DataSet();
                            Qry = txtQuery.Text;
                            string GetDBdate = string.Empty;
                            if ((HttpContext.Current.Session["General_DB"].ToString()) == "1")
                            {
                                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                                string LOGIN_USER = HttpContext.Current.Session["UserName"].ToString();
                                DAL.ExecuteDML(Qry, CommandType.Text);

                                //string[] sStatList = Qry.Split(' ');
                                //string sFilter = "";
                                //foreach (string p in sStatList)
                                //{
                                //    sFilter = sFilter + " " + ("" + p.Replace("'", " ") + " ");
                                //}
                                sFilter = Qry.Replace("'", "").Replace(@"\", "");    

                                DATA_RETRIVAL_ACTIVITY("UPDATE", sFilter, LOGIN_USER, "", "Success");
                                Clear();

                            }
                            else if ((HttpContext.Current.Session["General_DB"].ToString()) == "2")
                            {
                                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);

                                string LOGIN_USER = HttpContext.Current.Session["UserName"].ToString();

                                DAL.ExecuteDML(Qry, CommandType.Text);

                                //string[] sStatList = Qry.Split(' ');

                                //string sFilter = "";
                                //foreach (string p in sStatList)
                                //{
                                //    sFilter = sFilter + " " + ("" + p.Replace("'", " ") + " ");
                                //}
                                sFilter = Qry.Replace("'", "").Replace(@"\", "");    
                                DATA_RETRIVAL_ACTIVITY("UPDATE", sFilter, LOGIN_USER, "", "Success");
                                Clear();
                            }
                            Get_GV_Update();
                            ShowMsg("Query Executed successfully...!");
                        }
                        catch (Exception Ex)
                        { 
                            string LOGIN_USER = HttpContext.Current.Session["UserName"].ToString();
                            ShowMsg("Query Execution Failed...!");
                            lblMsg.Text = Ex.Message.Replace("'", "").Replace(@"\", "");                         
                            Qry = txtQuery.Text.ToUpper();
                            sFilter = Qry.Replace("'", "").Replace(@"\", "");    
                            DATA_RETRIVAL_ACTIVITY("UPDATE", sFilter, LOGIN_USER, TABLENAME1, "Failed.. " + lblMsg.Text);
                            Clear();
                            Get_GV_Update();
                   
                        }
                    }

                    if (ddlStatementType.SelectedItem.Text == "SELECT")
                    {
                        try
                        {
                            DataTable dt = new DataTable();
                            String Qry = "";
                            if ((HttpContext.Current.Session["General_DB"].ToString()) == "1")
                            {
                                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                                Qry = txtQuery.Text;
                                string LOGIN_USER = HttpContext.Current.Session["UserName"].ToString();
                                //DATA_RETRIVAL_ACTIVITY("SELECT", Qry, LOGIN_USER, currentName);
                                DAL.ReturnDataTable(Qry, CommandType.Text, dt);

                            }
                            else if ((HttpContext.Current.Session["General_DB"].ToString()) == "2")
                            {
                                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                                Qry = txtQuery.Text;
                                string LOGIN_USER = HttpContext.Current.Session["UserName"].ToString();
                                //DATA_RETRIVAL_ACTIVITY("SELECT", Qry, LOGIN_USER, currentName);
                                DAL.ReturnDataTable(Qry, CommandType.Text, dt);

                            }

                            DataTable dt1 = dt;

                            if (dt1 != null && dt1.Rows.Count > 0)
                            {
                                HttpResponse Response = HttpContext.Current.Response;
                                using (XLWorkbook wb = new XLWorkbook())
                                {
                                    Qry = txtQuery.Text.ToUpper();
                                    wb.Worksheets.Add(dt1, "Customers");
                                    int pos = Qry.IndexOf("FROM");
                                    if (pos >= 0)
                                    {
                                        string beforeFounder = Qry.Remove(0, pos);
                                        TABLENAME = beforeFounder.Trim().Replace("FROM", "").ToString().Trim();
                                    }
                                    int pos1 = TABLENAME.IndexOf("WHERE");
                                    if (pos1 >= 0)
                                    {
                                        TABLENAME = TABLENAME.Substring(0, TABLENAME.LastIndexOf("WHERE"));
                                    }
                                    string expectedExtention1 = ".xlsx";
                                    int count = 0;
                                    var dir = Server.MapPath(@"Files\DataRetrival\");
                                    var fileExt = System.IO.Path.GetExtension(expectedExtention1);
                                    var currentName = System.IO.Path.Combine(dir, TABLENAME + fileExt);
                                    while (File.Exists(currentName))
                                    {
                                        count++;
                                        currentName = System.IO.Path.Combine(Server.MapPath(@"Files\DataRetrival\"), TABLENAME + "(" + count.ToString() + ")" + fileExt);
                                    }
                                    Stream excelStream = File.Create(Path.GetFullPath(currentName));
                                    wb.SaveAs(excelStream);
                                    excelStream.Dispose();
                                    string LOGIN_USER = HttpContext.Current.Session["UserName"].ToString();
                                    string Qry3 = currentName;
                                    int pos2 = Qry3.IndexOf("\\DataRetrival\\");
                                    if (pos2 >= 0)
                                    {
                                        string beforeFounder = Qry3.Remove(0, pos2);
                                        TABLENAME1 = beforeFounder.Trim().Replace("\\DataRetrival\\", "").ToString().Trim();
                                    }
                                    sFilter = Qry.Replace("'", "").Replace(@"\", "");    
                                    DATA_RETRIVAL_ACTIVITY("SELECT", sFilter, LOGIN_USER, TABLENAME1, "Success");
                                    //DATA_RETRIVAL_ACTIVITY("SELECT", "Downloaded successfully...!", LOGIN_USER, TABLENAME1);
                                    ShowMsg("Query Executed successfully...!");
                                    Get_GV_Select();
                                    Clear();
                                }

                            }
                        }
                        catch (Exception Ex)
                        {
                            string LOGIN_USER = HttpContext.Current.Session["UserName"].ToString();
                            ShowMsg("Query Execution Failed...!");
                            lblMsg.Text = Ex.Message.Replace("'", "").Replace(@"\", "");
                            Qry = txtQuery.Text.ToUpper();
                            sFilter = Qry.Replace("'", "").Replace(@"\", "");    
                            DATA_RETRIVAL_ACTIVITY("SELECT", sFilter, LOGIN_USER, TABLENAME1, "Failed.. " + lblMsg.Text);
                            Clear();
                            Get_GV_Select();
                        }
                   
                    }
             
                    if (ddlStatementType.SelectedItem.Text == "Others")
                    {
                        Qry = txtQuery.Text;
                   try {
                        if (Qry.StartsWith("ALTER"))
                        {

                            DataSet DS = new DataSet();
                            Qry = txtQuery.Text;
                            //string GetDBdate = string.Empty;
                            if ((HttpContext.Current.Session["General_DB"].ToString()) == "1")
                            {
                                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                                string LOGIN_USER = HttpContext.Current.Session["UserName"].ToString();
                                DAL.ExecuteDML(Qry, CommandType.Text);
                                sFilter = Qry.Replace("'", "").Replace(@"\", "");
                                DATA_RETRIVAL_ACTIVITY("PROC", sFilter, LOGIN_USER, "", "Success");
                                Clear();

                            }
                            else if ((HttpContext.Current.Session["General_DB"].ToString()) == "2")
                            {
                                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);

                                string LOGIN_USER = HttpContext.Current.Session["UserName"].ToString();

                                DAL.ExecuteDML(Qry, CommandType.Text);

                                sFilter = Qry.Replace("'", "").Replace(@"\", "");    

                                DATA_RETRIVAL_ACTIVITY("PROC", sFilter, LOGIN_USER, "", "Success");
                                Clear();
                            }
                            Get_GV_Proc();
                            ShowMsg("Proc Altered successfully...!");
                           
                        }
                        else if(Qry !=" ")
                        {
                        DataTable dt = new DataTable();

                            if ((HttpContext.Current.Session["General_DB"].ToString()) == "1")
                            {
                                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                                Qry = txtQuery.Text;
                                string LOGIN_USER = HttpContext.Current.Session["UserName"].ToString();
                                //DATA_RETRIVAL_ACTIVITY("SELECT", Qry, LOGIN_USER, currentName);
                                DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                                DataTable dt1 = dt;
                                HttpResponse Response = HttpContext.Current.Response;
                                using (XLWorkbook wb = new XLWorkbook())
                                {
                                    Qry = txtQuery.Text.ToUpper();
                                    wb.Worksheets.Add(dt1, "Customers");

                                    int pos = Qry.IndexOf("PROC_");
                                    if (pos >= 0)
                                    {
                                        string beforeFounder = Qry.Remove(0, pos);
                                        TABLENAME = beforeFounder;
                                        //TABLENAME = beforeFounder.Trim().Replace("PROC_", "").ToString().Trim();
                                    }
                                    int pos1 = TABLENAME.IndexOf("]");
                                    if (pos1 >= 0)
                                    {
                                        TABLENAME = TABLENAME.Substring(0, TABLENAME.LastIndexOf("]"));
                                    }

                                    string expectedExtention1 = ".xlsx";
                                    int count = 0;
                                    var dir = Server.MapPath(@"Files\DataRetrival\");
                                    var fileExt = System.IO.Path.GetExtension(expectedExtention1);
                                    var currentName = System.IO.Path.Combine(dir, TABLENAME + fileExt);

                                    while (File.Exists(currentName))
                                    {
                                        count++;
                                        currentName = System.IO.Path.Combine(Server.MapPath(@"Files\DataRetrival\"), TABLENAME + "(" + count.ToString() + ")" + fileExt);
                                    }

                                    Stream excelStream = File.Create(Path.GetFullPath(currentName));
                                    wb.SaveAs(excelStream);
                                    excelStream.Dispose();
                                    //string LOGIN_USER = HttpContext.Current.Session["UserName"].ToString();
                                    string Qry3 = currentName;
                                    int pos2 = Qry3.IndexOf("\\DataRetrival\\");
                                    if (pos2 >= 0)
                                    {
                                        string beforeFounder = Qry3.Remove(0, pos2);
                                        TABLENAME1 = beforeFounder.Trim().Replace("\\DataRetrival\\", "").ToString().Trim();
                                    }
                                    sFilter = Qry.Replace("'", "").Replace(@"\", "");

                                    DATA_RETRIVAL_ACTIVITY("PROC", sFilter, LOGIN_USER, TABLENAME1, "Success");
                                    Clear();
                                    Get_GV_Proc();
                                    ShowMsg("Proc Executed successfully...!");
                                }

                            }
                            else if ((HttpContext.Current.Session["General_DB"].ToString()) == "2")
                            {
                                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                                Qry = txtQuery.Text;
                                string LOGIN_USER = HttpContext.Current.Session["UserName"].ToString();
                                //DATA_RETRIVAL_ACTIVITY("SELECT", Qry, LOGIN_USER, currentName);
                                DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                                DataTable dt1 = dt;
                                HttpResponse Response = HttpContext.Current.Response;
                                using (XLWorkbook wb = new XLWorkbook())
                                {
                                    Qry = txtQuery.Text.ToUpper();
                                    wb.Worksheets.Add(dt1, "Customers");

                                    int pos = Qry.IndexOf("PROC_");
                                    if (pos >= 0)
                                    {
                                        string beforeFounder = Qry.Remove(0, pos);
                                        TABLENAME = beforeFounder;
                                        //TABLENAME = beforeFounder.Trim().Replace("PROC_", "").ToString().Trim();
                                    }
                                    int pos1 = TABLENAME.IndexOf("]");
                                    if (pos1 >= 0)
                                    {
                                        TABLENAME = TABLENAME.Substring(0, TABLENAME.LastIndexOf("]"));
                                    }

                                    string expectedExtention1 = ".xlsx";
                                    int count = 0;
                                    var dir = Server.MapPath(@"Files\DataRetrival\");
                                    var fileExt = System.IO.Path.GetExtension(expectedExtention1);
                                    var currentName = System.IO.Path.Combine(dir, TABLENAME + fileExt);

                                    while (File.Exists(currentName))
                                    {
                                        count++;
                                        currentName = System.IO.Path.Combine(Server.MapPath(@"Files\DataRetrival\"), TABLENAME + "(" + count.ToString() + ")" + fileExt);
                                    }

                                    Stream excelStream = File.Create(Path.GetFullPath(currentName));
                                    wb.SaveAs(excelStream);
                                    excelStream.Dispose();
                                    //string LOGIN_USER = HttpContext.Current.Session["UserName"].ToString();
                                    string Qry3 = currentName;
                                    int pos2 = Qry3.IndexOf("\\DataRetrival\\");
                                    if (pos2 >= 0)
                                    {
                                        string beforeFounder = Qry3.Remove(0, pos2);
                                        TABLENAME1 = beforeFounder.Trim().Replace("\\DataRetrival\\", "").ToString().Trim();
                                    }
                                    sFilter = Qry.Replace("'", "").Replace(@"\", "");

                                    DATA_RETRIVAL_ACTIVITY("PROC", sFilter, LOGIN_USER, TABLENAME1, "Success");
                                    Clear();
                                    Get_GV_Proc();
                                    ShowMsg("Proc Executed successfully...!");
                                  }
                       
                            }
                        }
                   }
                   catch (Exception Ex)
                   {
                       string LOGIN_USER = HttpContext.Current.Session["UserName"].ToString();
                       ShowMsg("Query Execution Failed...!");
                       lblMsg.Text = Ex.Message.Replace("'", "").Replace(@"\", "");
                       Qry = txtQuery.Text.ToUpper();
                       sFilter = Qry.Replace("'", "").Replace(@"\", "");    
                       DATA_RETRIVAL_ACTIVITY("PROC", sFilter, LOGIN_USER, TABLENAME1, "Failed.. " + lblMsg.Text);
                       Clear();
                       Get_GV_Proc();
                   }
                 }
              }
                catch (Exception Ex)
                {
                    string LOGIN_USER = HttpContext.Current.Session["UserName"].ToString();
                    //Clear();
                    ShowMsg("Operation Failed...!");
                    Qry = txtQuery.Text.ToUpper();
                    sFilter = Qry.Replace("'", "").Replace(@"\", "");
                    lblMsg.Text = Ex.Message.Replace("'", "").Replace(@"\", "");
                    DATA_RETRIVAL_ACTIVITY("PROC", sFilter, LOGIN_USER, TABLENAME1, "Failed.. " + lblMsg.Text);
                    Clear();
                }
            
        }
        protected void gvfile_RowCommand(object sender, GridViewCommandEventArgs e)
        {
         
            try
            {
                switch (e.CommandName)
                {
                    case "DownloadFile":
                        {
                            DownloadFilesPath = Server.MapPath(@"Files\DataRetrival\");

                            if (File.Exists(DownloadFilesPath + e.CommandArgument.ToString()))
                            {
                                Response.Clear();
                                Response.ContentType = "application/octet-stream";
                                Response.AppendHeader("Content-Disposition", "attachment;filename=\"" + e.CommandArgument.ToString().Trim() + "\"");
                                Response.TransmitFile(DownloadFilesPath + e.CommandArgument.ToString());
                                //Response.End();
                                Response.Flush();
                                Response.SuppressContent = true;
                                HttpContext.Current.ApplicationInstance.CompleteRequest();
                            }
                            break;
                        }

                    case "ViewFile":
                        {
                            DownloadFilesPath = Server.MapPath(@"Files\DataRetrival\");

                            if (File.Exists(DownloadFilesPath + e.CommandArgument.ToString()))
                            {
                                try
                                {
                                    SpireXLS.Workbook workbook = new SpireXLS.Workbook();
                                    workbook.LoadFromFile(DownloadFilesPath + e.CommandArgument.ToString());

                                    SpireXLS.Worksheet sheet = workbook.Worksheets[0];

                                    DataTable datatable = sheet.ExportDataTable();
                                    if (datatable != null)
                                    {
                                        CreateGridView(datatable);
                                        this.ModalPopupViewFile.Show();
                                    }

                                    else
                                    {
                                        ShowMsg("No data available");
                                    }
                                        

                                 
                                }
                                catch (Exception ex)
                                {
                                    ShowMsg("error while reading excel file");
                                }
                            }
                            break;
                        }
                }
            }
            catch (Exception Ex)
            {
                objAct.Write("Exception : " + Ex.Message.Replace("'", "").Replace(@"\", ""));
                ShowMsg(Ex.Message.Replace("'", "").Replace(@"\", ""));
            }
        }
        protected void Get_GV_Default()
        {
            DataTable dt = new DataTable();
            //String Qry = "";
            try
            {
                if ((HttpContext.Current.Session["General_DB"].ToString()) == "1")
                {
                    Qry = "select S_NO, TO_CHAR(TO_DATE(USER_ACTIVITY_DATE)) AS USER_ACTIVITY_DATE,OPERATION,USER_ACTIVITY,FILE_NAME,STATUS  from RECON_DATA_RETRIVAL_ACTIVITY where USER_ACTIVITY_DATE between '" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "'  and '" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "'";
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);

                }
                else if ((HttpContext.Current.Session["General_DB"].ToString()) == "2")
                {
                    Qry = "select S_NO, CONVERT(varchar,USER_ACTIVITY_DATE,6) AS USER_ACTIVITY_DATE,OPERATION,USER_ACTIVITY,FILE_NAME,STATUS from RECON_DATA_RETRIVAL_ACTIVITY where USER_ACTIVITY_DATE between '" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "'  and '" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "'";
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                }
                gvfile.Visible = true;
                gvfile.DataSource = dt;
                gvfile.DataBind();
            }
            catch (Exception Ex)
            {
                Clear();
                ShowMsg(Ex.Message.Replace("'", "").Replace(@"\", ""));
            }

        }
        protected void Get_GV_search()
        {
            DataTable dt = new DataTable();
            //String Qry = "";
            try
            {
                if ((HttpContext.Current.Session["General_DB"].ToString()) == "1")
                {
                    Qry = "select * from RECON_DATA_RETRIVAL_ACTIVITY where USER_ACTIVITY_DATE between '" + txtStartTransactionDate.Text + "' and '" + txtEndTransactionDate.Text + "'";
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);

                }
                else if ((HttpContext.Current.Session["General_DB"].ToString()) == "2")
                {
                    Qry = "select * from RECON_DATA_RETRIVAL_ACTIVITY where USER_ACTIVITY_DATE between '" + txtStartTransactionDate.Text + "' and '" + txtEndTransactionDate.Text + "'";
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session); 
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                }

                gvfile.Visible = true;
                gvfile.DataSource = dt;
                gvfile.DataBind();
            }
            catch (Exception Ex)
            {
                Clear();
                ShowMsg(Ex.Message.Replace("'", "").Replace(@"\", ""));
            }
           
        }
        protected void Get_GV_Select()
        {
            DataTable dt = new DataTable();
            //String Qry = "";
            try
            {
                if ((HttpContext.Current.Session["General_DB"].ToString()) == "1")
                {
                   // Qry = "select S_NO, CONVERT(varchar,USER_ACTIVITY_DATE,6) AS USER_ACTIVITY_DATE,OPERATION,USER_ACTIVITY,FILE_NAME,STATUS from RECON_DATA_RETRIVAL_ACTIVITY where operation = 'SELECT' and USER_ACTIVITY_DATE between '" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "'  and '" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "'";
                    Qry = "select S_NO, TO_CHAR(TO_DATE(USER_ACTIVITY_DATE)) AS USER_ACTIVITY_DATE,OPERATION,USER_ACTIVITY,FILE_NAME,STATUS from RECON_DATA_RETRIVAL_ACTIVITY where operation = 'SELECT' and USER_ACTIVITY_DATE between '" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "'  and '" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "'";
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                }
                else if ((HttpContext.Current.Session["General_DB"].ToString()) == "2")
                {
                    Qry = "select S_NO, CONVERT(varchar,USER_ACTIVITY_DATE,6) AS USER_ACTIVITY_DATE,OPERATION,USER_ACTIVITY,FILE_NAME,STATUS from RECON_DATA_RETRIVAL_ACTIVITY where operation = 'SELECT' and USER_ACTIVITY_DATE between '" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "'  and '" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "'";
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                }
                gvfile.Visible = true;
                gvfile.DataSource = dt;
                gvfile.DataBind();
            }
            catch (Exception Ex)
            {
                Clear();
                ShowMsg(Ex.Message.Replace("'", "").Replace(@"\", ""));
            }

            
        }
        protected void Get_GV_Update()
        {
            DataTable dt = new DataTable();
            //String Qry = "";
            try
            {
                if ((HttpContext.Current.Session["General_DB"].ToString()) == "1")
                {
                    Qry = "select S_NO, TO_CHAR(TO_DATE(USER_ACTIVITY_DATE)) AS USER_ACTIVITY_DATE,OPERATION,USER_ACTIVITY,FILE_NAME,STATUS from RECON_DATA_RETRIVAL_ACTIVITY where operation = 'UPDATE' and USER_ACTIVITY_DATE between '" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "'  and '" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "'";
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                }
                else if ((HttpContext.Current.Session["General_DB"].ToString()) == "2")
                {
                    Qry = "select S_NO, CONVERT(varchar,USER_ACTIVITY_DATE,6) AS USER_ACTIVITY_DATE,OPERATION,USER_ACTIVITY,FILE_NAME,STATUS from RECON_DATA_RETRIVAL_ACTIVITY where operation = 'UPDATE' and USER_ACTIVITY_DATE between '" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "'  and '" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "'";
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                }
                gvfile.Visible = true;
                gvfile.DataSource = dt;
                gvfile.DataBind();
            }
            catch (Exception Ex)
            {
                Clear();
                ShowMsg(Ex.Message.Replace("'", "").Replace(@"\", ""));
            }
            
        }
        protected void Get_GV_Proc()
        {
            DataTable dt = new DataTable();
            //String Qry = "";
            try
            {
                if ((HttpContext.Current.Session["General_DB"].ToString()) == "1")
                {
                    Qry = "select S_NO, TO_CHAR(TO_DATE(USER_ACTIVITY_DATE)) AS USER_ACTIVITY_DATE,OPERATION,USER_ACTIVITY,FILE_NAME,STATUS from RECON_DATA_RETRIVAL_ACTIVITY where operation = 'PROC' and USER_ACTIVITY_DATE between '" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "'  and '" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "'";
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                }
                else if ((HttpContext.Current.Session["General_DB"].ToString()) == "2")
                {
                    Qry = "select S_NO, CONVERT(varchar,USER_ACTIVITY_DATE,6) AS USER_ACTIVITY_DATE,OPERATION,USER_ACTIVITY,FILE_NAME,STATUS from RECON_DATA_RETRIVAL_ACTIVITY where operation = 'PROC' and USER_ACTIVITY_DATE between '" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "'  and '" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "'";
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                }
                gvfile.Visible = true;
                gvfile.DataSource = dt;
                gvfile.DataBind();
            }
            catch (Exception Ex)
            {
                Clear();
                ShowMsg(Ex.Message.Replace("'", "").Replace(@"\", ""));
            }

        }
        protected void DATA_RETRIVAL_ACTIVITY(string PageName, string ActivityMsg, string LOGIN_USER, string TABLENAME1, string Status)
        {
            try
            {
                // string InsertQuery = "INSERT INTO RECON_AUDIT_TRAIL (USER_ID,USER_GROUP,USER_ACTIVITY_DATE,USER_ACTIVITY_TIME,SCREEN_NAME,USER_ACTIVITY,FIN_ID) VALUES ('" + HttpContext.Current.Session["UserId"].ToString() + "','" + HttpContext.Current.Session["UserGroup"].ToString() + "','" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "','" + Microsoft.VisualBasic.Strings.Format(DateTime.Now, "HH:MM:ss") + "','" + GetScreenDesc(PageName) + "','" + ActivityMsg + "','" + HttpContext.Current.Session["FinID"].ToString() + "')";

                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    string InsertQuery = "INSERT INTO RECON_DATA_RETRIVAL_ACTIVITY (S_NO,USER_ID,USER_GROUP,USER_ACTIVITY_DATE,OPERATION,USER_ACTIVITY,FIN_ID,LOGIN_USER,FILE_NAME,STATUS) VALUES (S_NO_Seq.nextval,'" + HttpContext.Current.Session["UserId"].ToString() + "','" + HttpContext.Current.Session["UserGroup"].ToString() + "','" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "' ,'" + PageName + "','" + ActivityMsg + "','" + HttpContext.Current.Session["FinID"].ToString() + "','" + LOGIN_USER + "','" + TABLENAME1 + "','" + Status + "')";
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ExecuteDML(InsertQuery, CommandType.Text);
                }
                else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                {
                    string InsertQuery = "INSERT INTO RECON_DATA_RETRIVAL_ACTIVITY (USER_ID,USER_GROUP,USER_ACTIVITY_DATE,OPERATION,USER_ACTIVITY,FIN_ID,LOGIN_USER,FILE_NAME,STATUS) VALUES ('" + HttpContext.Current.Session["UserId"].ToString() + "','" + HttpContext.Current.Session["UserGroup"].ToString() + "','" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "' ,'" + PageName + "','" + ActivityMsg + "','" + HttpContext.Current.Session["FinID"].ToString() + "','" + LOGIN_USER + "','" + TABLENAME1 + "','" + Status + "')";
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    DAL.ExecuteDML(InsertQuery, CommandType.Text);
                }
            }
            catch (Exception Ex)
            {
                objAct.Write(PageName + "-DATA_RETRIVAL_ACTIVITY Exception :-" + Ex.Message);
                Clear();
                ShowMsg(Ex.Message.Replace("'", "").Replace(@"\", ""));
            }
        }
        protected void ddlStatementType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlStatementType.SelectedItem.Text == "--Choose--")
            {
                Get_GV_Default();
                lblMsg.Text = string.Empty;

            }
            else if (ddlStatementType.SelectedItem.Text == "SELECT")
            {
                Get_GV_Select();
                lblMsg.Text = string.Empty;
                BtnExecute.Visible = false;
            }
            else if (ddlStatementType.SelectedItem.Text == "UPDATE")
            {
                Get_GV_Update();
                lblMsg.Text = string.Empty;
                BtnExecute.Visible = false;
            }
            else if (ddlStatementType.SelectedItem.Text == "Others")
            {
                Get_GV_Proc();
                lblMsg.Text = string.Empty;
                BtnExecute.Visible = false;
            }
        }
        protected void ReadMore_Click(object sender, EventArgs e)
        {
            //Read More Link Button from Gridview on Click
            LinkButton lb = (LinkButton)sender;
            GridViewRow row = lb.NamingContainer as GridViewRow;
            //Finding the description Text Lable
            Label qst = row.FindControl("Label20") as Label;
            // Setting Link Button Text 
            lb.Text = (lb.Text == "Read More...") ? "Hide..." : "Read More...";
            //Swaping tooltip value to text and vices versa as Tooltip has all charecters
            string temp = qst.Text;
            qst.Text = qst.ToolTip;
            qst.ToolTip = temp;
        }
        protected bool SetVisibility(object Act, int length)
        {
            return Act.ToString().Length > length;
        }
        private void ShowMsg(string Msg)
        {
            string alertmsg = string.Empty;
            alertmsg = Msg.ToString();
            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + alertmsg + "');", true);
        }
        void Clear()
        {
            try
            {

                //chkAvailability.Enabled = true;                
                ddlStatementType.SelectedIndex = 0;
                txtQuery.Text = "";
                //ddlFinancialId.SelectedIndex = 0;

            }
            catch (Exception Ex)
            {
                Clear();
                ShowMsg(Ex.Message.Replace("'", "").Replace(@"\", ""));
            }
        }

        private void CreateGridView(DataTable dt)
    {
       
     
              
                    if (dt.Rows.Count > 0)
                    {
                        for (int i = 0; i < dt.Columns.Count; i++)
                        {
                            BoundField boundField = new BoundField();
                            boundField.DataField = dt.Columns[i].ColumnName.ToString();
                            boundField.HeaderText = dt.Columns[i].ColumnName.ToString();
                            GridView1.Columns.Add(boundField);
                        }
                    }



                    BindGridView(GridView1, dt);
    }

        private void BindGridView(GridView gv, DataTable dt)
        {
            gv.DataSource = dt;
            gv.DataBind();
        }



        }
    }
