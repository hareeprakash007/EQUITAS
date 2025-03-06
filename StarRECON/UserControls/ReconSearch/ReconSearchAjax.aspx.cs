using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.Data;
using System.Data.OracleClient;

using ReconDAL;
using Recon_Common;
namespace StarRecon.UserControls.ReconSearch
{
    public partial class ReconSearchAjax : System.Web.UI.Page
    {
        ActivityLog objAct = new ActivityLog();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.QueryString["sql"] != null)
            {
                string sql;
                string search;
                string BindObject;
                string BindCol;
                string txtSearch;
                string PalGridID = "";
                string QsHid = "";
                sql = Request.QueryString["sql"].ToString();
                search = Request.QueryString["Search"].ToString();
                BindObject = Request.QueryString["BObj"].ToString();
                BindCol = Request.QueryString["BCol"].ToString();
                txtSearch = Request.QueryString["txtSearch"].ToString();
                PalGridID = Request.QueryString["PalGridID"].ToString();
                QsHid = Request.QueryString["Qshid"].ToString();
                //Searchmethod(sql, search, BindObject, BindCol, txtSearch, PalGridID, QsHid);
            }

        }
        //public void Searchmethod(string sql, string Search, string BObj, string BCol, string txtSearch, string palGridID, string QsHid)
        //{
        //    try
        //    {

        //        if (Search.Trim().Length > 0)
        //        {
        //            //ReconDAL.DataAccessLayer FrameWork = new DataAccessLayer(Session);                 
        //            //string HScript = string.Empty ;
        //            StringBuilder Hscr = new StringBuilder();
        //            string SqlQuery = string.Empty;
        //            SqlQuery = "";
        //            //int Found;
        //            if (QsHid == "")
        //            {
        //                Search = Search.Replace("'", "");
        //                sql = sql.Replace("<%", " '" + Search);
        //                sql = sql.Replace("%>", "%' ");
        //            }
        //            else
        //            {
        //                if (QsHid.Contains("<**>"))
        //                {
        //                    Search = Search.Replace("'", "");
        //                    sql = QsHid;
        //                    sql = sql.Replace("<*", " '" + Search);
        //                    sql = sql.Replace("*>", "%' ");
        //                }
        //                else
        //                {
        //                    sql = QsHid;
        //                }
        //            }

        //            DataSet ds = new DataSet();
        //            if (HttpContext.Current.Session["General_DB"].ToString() == "2")
        //            {
        //                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
        //                DAL.ReturnDataSet(sql, CommandType.Text, ds);
        //            }
        //            else
        //            {
        //                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
        //                string[] paramArr = sql.Replace("Proc_Recon_Search", "").Split(',');
        //                OracleParameter[] param = new OracleParameter[6];
        //                param[0] = new OracleParameter("SearchString", Search);
        //                param[1] = new OracleParameter("FinId", paramArr[1]);
        //                param[2] = new OracleParameter("PFinId", paramArr[2]);
        //                param[3] = new OracleParameter("Flow", paramArr[3]);
        //                param[4] = new OracleParameter("DisputeType", (paramArr.Length == 4 ? paramArr[3] : ""));
        //                param[5] = new OracleParameter("GridOut", OracleType.Cursor);
        //                param[5].Direction = ParameterDirection.Output;
        //                DAL.ReturnDataSet("Proc_Recon_Search", CommandType.StoredProcedure, ds, param);
        //            }

        //            string Dataval = string.Empty;

        //            Hscr.Append("<Table width='100%'  cellspacing='0' id='SGrid1_" + txtSearch.ToString() + "' >");
        //            int j = 0;
        //            Hscr.Append("<TR>");
        //            for (int i = 0; i < ds.Tables[0].Columns.Count; i++)
        //            {
        //                Hscr.Append("<TD nowrap='nowrap' class='Freezing'>" + ds.Tables[0].Columns[i].ColumnName + "</TD>");
        //            }
        //            Hscr.Append("</TR>");
        //            foreach (DataRow dr in ds.Tables[0].Rows)
        //            {
        //                if (j % 2 == 0)
        //                {
        //                    Hscr.Append("<TR ");
        //                    if (j == 0)
        //                        Hscr.Append("style='background-color:skyblue' ");
        //                    Hscr.Append("onclick=" + "\"" + "selectRow(this,'" + BObj + "','" + BCol + "','" + txtSearch + "','" + palGridID + "');" + "\"" + " class='QSGrid-AlternateRow-Hand'>");
        //                }
        //                else
        //                    Hscr.Append("<TR onclick=" + "\"" + "selectRow(this,'" + BObj + "','" + BCol + "','" + txtSearch + "','" + palGridID + "');" + "\"" + " class='QSGrid-Row-Hand'>");
        //                for (int i = 0; i < ds.Tables[0].Columns.Count; i++)
        //                {
        //                    Hscr.Append("<TD style='border-right: #b5c2a9 0px solid; border-top: #b5c2a9 0px solid; border-left: #f4f2f3 2px solid; border-bottom: #b5c2a9 0px solid;' nowrap='nowrap'>" + dr[i] + "</TD>");
        //                }
        //                j++;
        //                Hscr.Append("</TR>");
        //            }
        //            Hscr.Append("</Table>");
        //            Response.Write(Hscr.ToString());
        //        }
        //    }
        //    catch (Exception Ex)
        //    {
        //        ShowMsg(Ex.Message);
        //    }
        //}

        private void ShowMsg(string Msg)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
        }

    }
}