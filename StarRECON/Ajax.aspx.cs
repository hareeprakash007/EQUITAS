using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ReconDAL;
using System.Data;
using System.Data.SqlClient;
using System.Data.OracleClient;
namespace StarRecon
{
    public partial class Ajax : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            
            string content = string.Empty;
            if (Request.QueryString["Tbl"] != null)
            {
                DataTable dt=new DataTable();
                if(HttpContext.Current.Session["General_DB"].ToString()=="1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable("SELECT Column_Name FROM user_tab_columns WHERE table_Name ='" + Request.QueryString["Tbl"] + "'",CommandType.Text,dt);
                }
                else if(HttpContext.Current.Session["General_DB"].ToString()=="2")
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable("SELECT NAME FROM sys.columns WHERE object_id = OBJECT_ID('" + Request.QueryString["Tbl"] + "')",CommandType.Text,dt);
                }
                foreach(DataRow dr in dt.Rows)
                {
                    if (content == "")
                        content = dr[0].ToString();
                    else
                        content = content + "|" + dr[0].ToString();
                }

            }
            Response.Write(content);
        }
    }
}
