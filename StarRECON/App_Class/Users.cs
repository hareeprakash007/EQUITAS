using System;
using System.Data;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using ReconDAL;
using System.Data.SqlClient;
using System.Data.OracleClient;
using Recon_Common;
using System.IO;
using EncryptDecrypt;
using System.Drawing;
using System.Net.Mail;
using System.Net;
using System.DirectoryServices;
namespace Recon_Users
{

    public class BL_User : ActivityLog
    {
        public BL_User()
        {
            //
            // TODO: Add constructor logic here
            //
        }
    }
    //MAKER CHECKER BY Sasi DATED:29-01-2015
    public class BL_User_Profile : ActivityLog
    {

        string Qry;
        public BL_User_Profile()
        {
            Qry = string.Empty;
        }
        private void BindTreeView(DataTable dt)
        {
            try
            {
                DataRow[] Rows = dt.Select("MENU_PID IS NULL");
                for (int i = 0; i < Rows.Length; i++)
                {
                    TreeNode root = new TreeNode(Rows[i]["MENU_NAME"].ToString(), Rows[i]["MENU_ID"].ToString());
                    root.SelectAction = TreeNodeSelectAction.Expand;
                    CreateNode(root, dt);
                    //tvMainMenu.Nodes.Add(root);
                }
            }
            catch (Exception Ex) { throw Ex; }
        }
        public void CreateNode(TreeNode node, DataTable Dt)
        {
            DataRow[] Rows = Dt.Select("MENU_PID =" + node.Value);
            if (Rows.Length == 0) { return; }
            for (int i = 0; i < Rows.Length; i++)
            {
                TreeNode Childnode = new TreeNode(Rows[i]["MENU_NAME"].ToString(), Rows[i]["MENU_ID"].ToString());
                Childnode.SelectAction = TreeNodeSelectAction.Expand;
                node.ChildNodes.Add(Childnode);
                CreateNode(Childnode, Dt);
            }
        }

        public DataTable GetGroupDetails(string FinId, string ProfileId, string PageName)
        {
            string Query = string.Empty;
            DataTable dt = new DataTable();
            Write(PageName + ":- GetGroupDetails() Start...");
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    Qry = "Select Group_Mailid,Group_desc,MAKER_MODE,CKECKER_MODE,DIRECT_MODE,IS_SUPER_ADMIN,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS,GROUP_DELETEFLAG From recon_GRoup_information_TEMP WHERE Group_Id='" + ProfileId + "' AND FIN_ID='" + FinId + "'";
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                }
                else
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    Qry = "Select Group_Mailid,Group_desc,MAKER_MODE,CKECKER_MODE,DIRECT_MODE,IS_SUPER_ADMIN,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS,GROUP_DELETEFLAG From recon_GRoup_information_TEMP WHERE Group_Id='" + ProfileId + "' AND FIN_ID='" + FinId + "'";
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                }
                Write(PageName + ":- GetGroupDetails() in Dropdownlist Completed...");
                Write(PageName + ":- GetGroupDetails() End...");
            }
            catch (Exception Ex)
            {
                Write("GetGroupDetails Group Fields Information-Populate Menu Names:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
            return dt;

        }
        //Added By Sumi Dated:17-11-2014
        //public DataTable GetMenuDescrpitons(string FinId, string ProfileId, string UpdateFlag, string PageName, string UserMode)
        //{
        //    string Query = string.Empty;
        //    DataTable dt = new DataTable();
        //    Write(PageName + ":- GetGroupDetails() Start...");
        //    try
        //    {
        //        if (HttpContext.Current.Session["General_DB"].ToString() == "1")
        //        {
        //            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
        //            if (HttpContext.Current.Session["MODE"].ToString() == "D")
        //                Qry = "Select DISTINCT A.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO A INNER JOIN RECON_GROUP_INFORMATION B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON A.MENU_ID=C.MENU_ID WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND A.STATUS IN ('A') AND A.MAKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "' AND A.USER_MODE='" + UpdateFlag + "' group by A.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
        //            else if (HttpContext.Current.Session["MODE"].ToString() == "M" && (UserMode == "3"))
        //                //Qry = "Select DISTINCT A.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON A.MENU_ID=C.MENU_ID WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND A.STATUS IN ('P','A','R') AND A.MAKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "' AND A.USER_MODE='" + UpdateFlag + "' group by A.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
        //                Qry = "Select DISTINCT A.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON A.MENU_ID=C.MENU_ID WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND A.STATUS IN ('P','A','R') AND A.USER_MODE='" + UpdateFlag + "' group by A.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
        //            else if (HttpContext.Current.Session["MODE"].ToString() == "M" && (UserMode == "6"))
        //                //Qry = "Select DISTINCT A.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON A.MENU_ID=C.MENU_ID WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND A.STATUS IN ('P','A','R') AND A.MAKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "' AND A.USER_MODE='" + UpdateFlag + "' group by A.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
        //                Qry = "Select DISTINCT A.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON A.MENU_ID=C.MENU_ID WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND A.STATUS IN ('P','A','R') AND A.USER_MODE='" + UpdateFlag + "' group by A.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
        //            else if (HttpContext.Current.Session["MODE"].ToString() == "M" && (UserMode == "5"))
        //                //Qry = "Select DISTINCT A.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON A.MENU_ID=C.MENU_ID WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND A.STATUS IN ('P','A','R') AND A.MAKER_ID <>'" + HttpContext.Current.Session["UserName"].ToString() + "'  AND B.GROUP_DELETEFLAG = 0 AND A.USER_MODE='" + UpdateFlag + "' group by A.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
        //                Qry = "Select DISTINCT A.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON A.MENU_ID=C.MENU_ID WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND A.STATUS IN ('P','A','R') AND B.DELETE_MAKER_ID <>'" + HttpContext.Current.Session["UserName"].ToString() + "'  AND B.GROUP_DELETEFLAG = 0 AND A.USER_MODE='" + UpdateFlag + "' group by A.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
        //            else if ((HttpContext.Current.Session["MODE"].ToString() == "M" && (UserMode == "2")) || (UserMode == "6"))
        //                Qry = "Select DISTINCT A.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON A.MENU_ID=C.MENU_ID WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND A.STATUS IN ('P','A','R') AND A.USER_MODE='" + UpdateFlag + "' group by A.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
        //            else if ((UserMode == "2") || (UserMode == "6"))
        //                Qry = "Select DISTINCT A.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON A.MENU_ID=C.MENU_ID WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND A.STATUS IN ('P','A','R') AND A.USER_MODE='" + UpdateFlag + "' group by A.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
        //            else if (UserMode == "3")
        //                Qry = "Select DISTINCT A.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON A.MENU_ID=C.MENU_ID WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND A.STATUS IN ('P','A','R') AND A.USER_MODE='" + UpdateFlag + "' group by A.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
        //            else if (UserMode == "4")
        //                //Qry = "Select DISTINCT A.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON A.MENU_ID=C.MENU_ID WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND A.STATUS IN ('P') AND A.MAKER_ID !='" + HttpContext.Current.Session["UserName"].ToString() + "' AND B.GROUP_DELETEFLAG = 1 AND A.USER_MODE='" + UpdateFlag + "' group by A.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
        //                //Qry = "Select DISTINCT A.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON A.MENU_ID=C.MENU_ID WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND A.STATUS IN ('P') AND A.MAKER_ID !='" + HttpContext.Current.Session["UserName"].ToString() + "' AND A.USER_MODE='" + UpdateFlag + "' group by A.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
        //                Qry = "Select DISTINCT A.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON A.MENU_ID=C.MENU_ID WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND B.STATUS IN ('P') AND A.MAKER_ID !='" + HttpContext.Current.Session["UserName"].ToString() + "' AND A.USER_MODE='" + UpdateFlag + "' group by A.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
        //            else if (UserMode == "5")
        //                Qry = "Select DISTINCT A.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON A.MENU_ID=C.MENU_ID WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND B.GROUP_DELETEFLAG IN (0) AND A.MAKER_ID !='" + HttpContext.Current.Session["UserName"].ToString() + "' AND A.USER_MODE='" + UpdateFlag + "' group by A.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
        //            DAL.ReturnDataTable(Qry, CommandType.Text, dt);
        //        }
        //        else
        //        {
        //            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
        //            if (HttpContext.Current.Session["MODE"].ToString() == "D")
        //                Qry = "Select DISTINCT A.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO A INNER JOIN RECON_GROUP_INFORMATION B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON A.MENU_ID=C.MENU_ID WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND A.STATUS IN ('A') AND A.MAKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "' AND A.USER_MODE='" + UpdateFlag + "' group by A.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
        //            else if (HttpContext.Current.Session["MODE"].ToString() == "M" && (UserMode == "3"))
        //                //Qry = "Select DISTINCT A.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON A.MENU_ID=C.MENU_ID WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND A.STATUS IN ('P','A','R') AND A.MAKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "' AND A.USER_MODE='" + UpdateFlag + "' group by A.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
        //                Qry = "Select DISTINCT A.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON A.MENU_ID=C.MENU_ID WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND A.STATUS IN ('P','A','R') AND A.USER_MODE='" + UpdateFlag + "' group by A.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
        //            else if (HttpContext.Current.Session["MODE"].ToString() == "M" && (UserMode == "6"))
        //                //Qry = "Select DISTINCT A.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON A.MENU_ID=C.MENU_ID WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND A.STATUS IN ('P','A','R') AND A.MAKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "' AND A.USER_MODE='" + UpdateFlag + "' group by A.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
        //                Qry = "Select DISTINCT A.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON A.MENU_ID=C.MENU_ID WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND A.STATUS IN ('P','A','R') AND A.USER_MODE='" + UpdateFlag + "' group by A.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
        //            else if (HttpContext.Current.Session["MODE"].ToString() == "M" && (UserMode == "5"))
        //                //Qry = "Select DISTINCT A.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON A.MENU_ID=C.MENU_ID WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND A.STATUS IN ('P','A','R') AND A.MAKER_ID <>'" + HttpContext.Current.Session["UserName"].ToString() + "'  AND B.GROUP_DELETEFLAG = 0 AND A.USER_MODE='" + UpdateFlag + "' group by A.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
        //                Qry = "Select DISTINCT A.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON A.MENU_ID=C.MENU_ID WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND A.STATUS IN ('P','A','R') AND B.DELETE_MAKER_ID <>'" + HttpContext.Current.Session["UserName"].ToString() + "'  AND B.GROUP_DELETEFLAG = 0 AND A.USER_MODE='" + UpdateFlag + "' group by A.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
        //            else if ((HttpContext.Current.Session["MODE"].ToString() == "M" && (UserMode == "2")) || (UserMode == "6"))
        //                Qry = "Select DISTINCT A.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON A.MENU_ID=C.MENU_ID WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND A.STATUS IN ('P','A','R') AND A.USER_MODE='" + UpdateFlag + "' group by A.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
        //            else if ((UserMode == "2") || (UserMode == "6"))
        //                Qry = "Select DISTINCT A.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON A.MENU_ID=C.MENU_ID WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND A.STATUS IN ('P','A','R') AND A.USER_MODE='" + UpdateFlag + "' group by A.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
        //            else if (UserMode == "3")
        //                Qry = "Select DISTINCT A.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON A.MENU_ID=C.MENU_ID WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND A.STATUS IN ('P','A','R') AND A.USER_MODE='" + UpdateFlag + "' group by A.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
        //            else if (UserMode == "4")
        //                //Qry = "Select DISTINCT A.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON A.MENU_ID=C.MENU_ID WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND A.STATUS IN ('P') AND A.MAKER_ID !='" + HttpContext.Current.Session["UserName"].ToString() + "' AND B.GROUP_DELETEFLAG = 1 AND A.USER_MODE='" + UpdateFlag + "' group by A.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
        //                //Qry = "Select DISTINCT A.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON A.MENU_ID=C.MENU_ID WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND A.STATUS IN ('P') AND A.MAKER_ID !='" + HttpContext.Current.Session["UserName"].ToString() + "' AND A.USER_MODE='" + UpdateFlag + "' group by A.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
        //                Qry = "Select DISTINCT A.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON A.MENU_ID=C.MENU_ID WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND B.STATUS IN ('P') AND A.MAKER_ID !='" + HttpContext.Current.Session["UserName"].ToString() + "' AND A.USER_MODE='" + UpdateFlag + "' group by A.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
        //            else if (UserMode == "5")
        //                Qry = "Select DISTINCT A.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON A.MENU_ID=C.MENU_ID WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND B.GROUP_DELETEFLAG IN (0) AND A.MAKER_ID !='" + HttpContext.Current.Session["UserName"].ToString() + "' AND A.USER_MODE='" + UpdateFlag + "' group by A.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
        //            DAL.ReturnDataTable(Qry, CommandType.Text, dt);
        //        }
        //        Write(PageName + ":- GetGroupDetails() in Dropdownlist Completed...");
        //        Write(PageName + ":- GetGroupDetails() End...");
        //    }
        //    catch (Exception Ex)
        //    {
        //        Write("GetGroupDetails Group Fields Information-Populate Menu Names:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
        //        return null;
        //    }
        //    return dt;

        //}

        public DataTable GetMenuDescrpitons(string FinId, string ProfileId, string UpdateFlag, string PageName, string UserMode)
        {
            string Query = string.Empty;
            DataTable dt = new DataTable();
            Write(PageName + ":- GetGroupDetails() Start...");
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DataTable dt1 = new DataTable();
                    string MenuID = string.Empty;
                    Query = "Select MENU_ID FROM RECON_GROUP_PRIVILEGE_INFO WHERE GROUP_ID='" + ProfileId + "'";
                    DAL.ReturnDataTable(Query, CommandType.Text, dt1);
                    if (dt1.Rows.Count > 0)
                    {
                        MenuID = dt1.Rows[0]["MENU_ID"].ToString();
                    }
                    if (HttpContext.Current.Session["MODE"].ToString() == "D")
                        Qry = "Select DISTINCT C.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO A INNER JOIN RECON_GROUP_INFORMATION B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON C.MENU_ID IN (" + MenuID + ")   WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND A.STATUS IN ('A')  group by C.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
                    else if (HttpContext.Current.Session["MODE"].ToString() == "M" && (UserMode == "3"))
                        //Qry = "Select DISTINCT A.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON A.MENU_ID=C.MENU_ID WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND A.STATUS IN ('P','A','R') AND A.MAKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "' AND A.USER_MODE='" + UpdateFlag + "' group by A.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
                        Qry = "Select DISTINCT C.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON C.MENU_ID IN (" + MenuID + ") WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND A.STATUS IN ('P','A','R')  group by C.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
                    else if (HttpContext.Current.Session["MODE"].ToString() == "M" && (UserMode == "6"))
                        //Qry = "Select DISTINCT A.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON A.MENU_ID=C.MENU_ID WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND A.STATUS IN ('P','A','R') AND A.MAKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "' AND A.USER_MODE='" + UpdateFlag + "' group by A.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
                        Qry = "Select DISTINCT C.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON C.MENU_ID IN (" + MenuID + ") WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND A.STATUS IN ('P','A','R')  group by C.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
                    else if (HttpContext.Current.Session["MODE"].ToString() == "M" && (UserMode == "5"))
                        //Qry = "Select DISTINCT A.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON A.MENU_ID=C.MENU_ID WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND A.STATUS IN ('P','A','R') AND A.MAKER_ID <>'" + HttpContext.Current.Session["UserName"].ToString() + "'  AND B.GROUP_DELETEFLAG = 0 AND A.USER_MODE='" + UpdateFlag + "' group by A.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
                        Qry = "Select DISTINCT C.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON C.MENU_ID IN (" + MenuID + ") WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND A.STATUS IN ('P','A','R') AND B.DELETE_MAKER_ID <>'" + HttpContext.Current.Session["UserName"].ToString() + "'  AND B.GROUP_DELETEFLAG = 0  group by C.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
                    else if ((HttpContext.Current.Session["MODE"].ToString() == "M" && (UserMode == "2")) || (UserMode == "6"))
                        Qry = "Select DISTINCT C.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON C.MENU_ID IN (" + MenuID + ") WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND A.STATUS IN ('P','A','R')  group by C.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
                    else if ((UserMode == "2") || (UserMode == "6"))
                        Qry = "Select DISTINCT C.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON C.MENU_ID IN (" + MenuID + ") WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND A.STATUS IN ('P','A','R')  group by C.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
                    else if (UserMode == "3")
                        Qry = "Select DISTINCT C.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON  C.MENU_ID IN (" + MenuID + ") WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND A.STATUS IN ('P','A','R')  group by C.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
                    else if (UserMode == "4")
                        //Qry = "Select DISTINCT A.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON A.MENU_ID=C.MENU_ID WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND A.STATUS IN ('P') AND A.MAKER_ID !='" + HttpContext.Current.Session["UserName"].ToString() + "' AND B.GROUP_DELETEFLAG = 1 AND A.USER_MODE='" + UpdateFlag + "' group by A.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
                        //Qry = "Select DISTINCT A.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON A.MENU_ID=C.MENU_ID WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND A.STATUS IN ('P') AND A.MAKER_ID !='" + HttpContext.Current.Session["UserName"].ToString() + "' AND A.USER_MODE='" + UpdateFlag + "' group by A.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
                        Qry = "Select DISTINCT C.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON  C.MENU_ID IN (" + MenuID + ") WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND B.STATUS IN ('P') AND A.MAKER_ID !='" + HttpContext.Current.Session["UserName"].ToString() + "'  group by C.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
                    else if (UserMode == "5")
                        Qry = "Select DISTINCT C.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON C.MENU_ID IN (" + MenuID + ") WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND B.GROUP_DELETEFLAG IN (0) AND A.MAKER_ID !='" + HttpContext.Current.Session["UserName"].ToString() + "' group by C.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                }
                else
                {
                    DataTable dt1 = new DataTable();
                    string MenuID = string.Empty;
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    Query = "Select MENU_ID FROM RECON_GROUP_PRIVILEGE_INFO WHERE GROUP_ID='" + ProfileId + "'";
                    DAL.ReturnDataTable(Query, CommandType.Text, dt1);
                    if (dt1.Rows.Count > 0)
                    {
                        MenuID = dt1.Rows[0]["MENU_ID"].ToString();
                    }
                    if (HttpContext.Current.Session["MODE"].ToString() == "D")
                        Qry = "Select DISTINCT C.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO A INNER JOIN RECON_GROUP_INFORMATION B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON C.MENU_ID IN (" + MenuID + ") WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND A.STATUS IN ('A') AND A.MAKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "' group by C.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
                    else if (HttpContext.Current.Session["MODE"].ToString() == "M" && (UserMode == "3"))
                        //Qry = "Select DISTINCT A.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON A.MENU_ID=C.MENU_ID WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND A.STATUS IN ('P','A','R') AND A.MAKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "' AND A.USER_MODE='" + UpdateFlag + "' group by A.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
                        Qry = "Select DISTINCT C.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON C.MENU_ID IN (" + MenuID + ") WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND A.STATUS IN ('P','A','R')   group by C.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
                    else if (HttpContext.Current.Session["MODE"].ToString() == "M" && (UserMode == "6"))
                        //Qry = "Select DISTINCT A.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON A.MENU_ID=C.MENU_ID WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND A.STATUS IN ('P','A','R') AND A.MAKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "' AND A.USER_MODE='" + UpdateFlag + "' group by A.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
                        Qry = "Select DISTINCT C.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON C.MENU_ID IN (" + MenuID + ") WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND A.STATUS IN ('P','A','R')  group by C.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
                    else if (HttpContext.Current.Session["MODE"].ToString() == "M" && (UserMode == "5"))
                        //Qry = "Select DISTINCT A.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON A.MENU_ID=C.MENU_ID WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND A.STATUS IN ('P','A','R') AND A.MAKER_ID <>'" + HttpContext.Current.Session["UserName"].ToString() + "'  AND B.GROUP_DELETEFLAG = 0 AND A.USER_MODE='" + UpdateFlag + "' group by A.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
                        Qry = "Select DISTINCT C.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON C.MENU_ID IN (" + MenuID + ") WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND A.STATUS IN ('P','A','R') AND B.DELETE_MAKER_ID <>'" + HttpContext.Current.Session["UserName"].ToString() + "'  AND B.GROUP_DELETEFLAG = 0 AND A.USER_MODE='" + UpdateFlag + "' group by A.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
                    else if ((HttpContext.Current.Session["MODE"].ToString() == "M" && (UserMode == "2")) || (UserMode == "6"))
                        Qry = "Select DISTINCT C.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON C.MENU_ID IN (" + MenuID + ") WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND A.STATUS IN ('P','A','R')  group by C.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
                    else if ((UserMode == "2") || (UserMode == "6"))
                        Qry = "Select DISTINCT C.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON C.MENU_ID IN (" + MenuID + ") WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND A.STATUS IN ('P','A','R')  group by C.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
                    else if (UserMode == "3")
                        Qry = "Select DISTINCT C.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON C.MENU_ID IN (" + MenuID + ") WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND A.STATUS IN ('P','A','R')  group by C.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
                    else if (UserMode == "4")
                        //Qry = "Select DISTINCT A.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON A.MENU_ID=C.MENU_ID WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND A.STATUS IN ('P') AND A.MAKER_ID !='" + HttpContext.Current.Session["UserName"].ToString() + "' AND B.GROUP_DELETEFLAG = 1 AND A.USER_MODE='" + UpdateFlag + "' group by A.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
                        //Qry = "Select DISTINCT A.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON A.MENU_ID=C.MENU_ID WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND A.STATUS IN ('P') AND A.MAKER_ID !='" + HttpContext.Current.Session["UserName"].ToString() + "' AND A.USER_MODE='" + UpdateFlag + "' group by A.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
                        Qry = "Select DISTINCT C.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON C.MENU_ID IN (" + MenuID + ") WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND B.STATUS IN ('P') AND A.MAKER_ID !='" + HttpContext.Current.Session["UserName"].ToString() + "'  group by C.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
                    else if (UserMode == "5")
                        Qry = "Select DISTINCT C.MENU_ID, C.MENU_NAME, C.MENU_URL, C.MENU_PID,C.MENU_DESC,C.MENU_ORDER FROM RECON_GROUP_PRIVILEGE_INFO_TMP A INNER JOIN RECON_GROUP_INFORMATION_TEMP B ON A.GROUP_ID=B.GROUP_ID INNER JOIN RECON_MENU_INFORMATION C ON C.MENU_ID IN (" + MenuID + ") WHERE B.Group_Id='" + ProfileId + "' AND B.FIN_ID='" + FinId + "' AND B.GROUP_DELETEFLAG IN (0) AND A.MAKER_ID !='" + HttpContext.Current.Session["UserName"].ToString() + "'  group by C.MENU_ID, C.MENU_NAME, C.MENU_URL,  C.MENU_PID,C.MENU_DESC,C.MENU_ORDER ORDER BY MENU_ORDER";
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                }
                Write(PageName + ":- GetGroupDetails() in Dropdownlist Completed...");
                Write(PageName + ":- GetGroupDetails() End...");
            }
            catch (Exception Ex)
            {
                Write("GetGroupDetails Group Fields Information-Populate Menu Names:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
            return dt;

        }
        public DataTable GetMenumode(string FinId, string ProfileId, string PageName)
        {
            DataTable dt = new DataTable();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Qry = "SELECT USER_MODE FROM RECON_GROUP_PRIVILEGE_INFO_TMP WHERE GROUP_ID='" + ProfileId + "'";
                DAL.ReturnDataTable(Qry, CommandType.Text, dt);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Qry = "SELECT USER_MODE FROM RECON_GROUP_PRIVILEGE_INFO_TMP WHERE GROUP_ID='" + ProfileId + "'";
                DAL.ReturnDataTable(Qry, CommandType.Text, dt);
            }
            return dt;
        }
        public DataTable GetMenusinGroup(string FinId, string ProfileId, string PageName)
        {
            DataTable dt = new DataTable();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Qry = "SELECT DISTINCT MENU_ID FROM RECON_GROUP_PRIVILEGE_INFO WHERE GROUP_ID='" + ProfileId + "'";
                DAL.ReturnDataTable(Qry, CommandType.Text, dt);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Qry = "SELECT DISTINCT MENU_ID FROM RECON_GROUP_PRIVILEGE_INFO WHERE GROUP_ID='" + ProfileId + "'";
                DAL.ReturnDataTable(Qry, CommandType.Text, dt);
            }
            return dt;
        }
        public Boolean CheckProfile(string FinID, string ProfileName, string ScreenName)
        {
            Write(ScreenName + ":- CheckProfile() Start...");
            int count = 0;
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Qry = "SELECT GROUP_DELETEFLAG FROM RECON_GROUP_INFORMATION WHERE GROUP_NAME = UPPER('" + ProfileName + "') AND FIN_ID='" + FinID + "'";
                count = Convert.ToInt32(DAL.ReturnScalar(Qry, CommandType.Text));
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Qry = "SELECT GROUP_DELETEFLAG FROM RECON_GROUP_INFORMATION WHERE UPPER(GROUP_NAME) = '" + ProfileName + "' AND FIN_ID='" + FinID + "'";
                count = Convert.ToInt32(DAL.ReturnScalar(Qry, CommandType.Text));
            }
            Write(ScreenName + " CheckProfile(Query) -->" + Qry.ToString());
            Write(ScreenName + ":- CheckProfile() End...");
            if (count == 0)
                return false;
            else
                return true;

        }
        public Boolean CheckProfileName(string FinID, string ProfileName, string ScreenName)
        {
            Write(ScreenName + ":- CheckProfile() Start...");
            int count = 0;
            int cnt = 0;
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Qry = "SELECT COUNT(1) FROM RECON_GROUP_INFORMATION_TEMP WHERE GROUP_NAME = UPPER('" + ProfileName + "') AND FIN_ID='" + FinID + "'";
                string Query = "SELECT COUNT(1) FROM RECON_GROUP_INFORMATION WHERE GROUP_NAME = UPPER('" + ProfileName + "') AND FIN_ID='" + FinID + "'";
                count = Convert.ToInt32(DAL.ReturnScalar(Qry, CommandType.Text));
                cnt = Convert.ToInt32(DAL.ReturnScalar(Query, CommandType.Text));
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Qry = "SELECT COUNT(1) FROM RECON_GROUP_INFORMATION_TEMP WHERE GROUP_NAME = UPPER('" + ProfileName + "') AND FIN_ID='" + FinID + "'";
                string Query = "SELECT COUNT(1) FROM RECON_GROUP_INFORMATION WHERE GROUP_NAME = UPPER('" + ProfileName + "') AND FIN_ID='" + FinID + "'";
                count = Convert.ToInt32(DAL.ReturnScalar(Qry, CommandType.Text));
                cnt = Convert.ToInt32(DAL.ReturnScalar(Query, CommandType.Text));
            }
            Write(ScreenName + " CheckProfile(Query) -->" + Qry.ToString());
            Write(ScreenName + ":- CheckProfile() End...");
            if (count == 0 && cnt == 0)
                return true;
            else
                return false;

        }
        public string MaxOfGroupId(string FinID, string ScreenName)
        {

            Write(ScreenName + ":- MaxOfGroupId() Start...");
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                //Qry = "SELECT NVL(MAX(GROUP_ID)+1,1) FROM RECON_GROUP_INFORMATION_TEMP";
                Qry = "SELECT RECON_PROFILEID_SEQ.NEXTVAL FROM DUAL";
                return DAL.ReturnScalar(Qry, CommandType.Text);
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Qry = "SELECT ISNULL(MAX((GROUP_ID)+1),1) FROM RECON_GROUP_INFORMATION_TEMP";
                return DAL.ReturnScalar(Qry, CommandType.Text);
            }
        }
        public bool CheckProfileMapUser(string FinID, string GroupID, string ScreenName)
        {
            int count = 0;

            Write(ScreenName + ":- CheckProfileMapUser() Start...");
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Qry = "SELECT COUNT(*) FROM RECON_USER_INFORMATION WHERE USER_GROUP='" + GroupID + "' AND USER_DELETEFLAG='1'";
                count = Convert.ToInt32(DAL.ReturnScalar(Qry, CommandType.Text));
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Qry = "SELECT COUNT(*) FROM RECON_USER_INFORMATION WHERE USER_GROUP='" + GroupID + "' AND USER_DELETEFLAG='1'";
                count = Convert.ToInt32(DAL.ReturnScalar(Qry, CommandType.Text));
            }
            Write(ScreenName + " MaxOfGroupId(Query) -->" + Qry.ToString());
            Write(ScreenName + ":- CheckProfileMapUser() End...");
            if (count == 0)
                return true;
            else
                return false;
        }
        //public string ManipulateProfileConfig(string GroupID, string ProfileName, string MailID, string ProfileDesc, string FinId, string Type, TreeView tv1, string M, TreeView tv2, string C, TreeView tv3, string D, string IsSuperAdmin, string AppRejStatus, string Reason, string Remarks)
        //{

        //    string Msg = string.Empty;
        //    string TypeOfUser = "";
        //    int duplicate;
        //    string delete_Query = string.Empty;


        //    try
        //    {
        //        if (HttpContext.Current.Session["General_DB"].ToString() == "1")
        //        {
        //            if (HttpContext.Current.Session["ISSUPERADMIN"].ToString() == "YES")
        //                TypeOfUser = "YES";
        //            if (HttpContext.Current.Session["ISSUPERADMIN"].ToString() == "NO")
        //                TypeOfUser = "NO";
        //            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
        //            if (Type == "Insert")
        //            {
        //                //Added by Baburaj for Direct user  Accesss on 02-06-2015
        //                if ((AppRejStatus == "A") && (D == "D"))
        //                {

        //                    DAL.ExecuteDML("INSERT INTO RECON_GROUP_INFORMATION_TEMP(GROUP_ID,GROUP_NAME,GROUP_MAILID,GROUP_DESC,GROUP_DELETEFLAG,DATEOFUPDATE,FIN_ID,MAKER_MODE,CKECKER_MODE,DIRECT_MODE,IS_SUPER_ADMIN,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS,SUPERADMIN_MAKER) VALUES ('" + GroupID + "','" + ProfileName + "','" + MailID + "', '" + ProfileDesc + "','1',SYSDATE,'" + FinId + "','" + M + "','" + C + "','" + D + "','" + IsSuperAdmin + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "','" + TypeOfUser + "')", CommandType.Text);
        //                    DAL.ExecuteDML("INSERT INTO RECON_GROUP_INFORMATION(GROUP_ID,GROUP_NAME,GROUP_MAILID,GROUP_DESC,GROUP_DELETEFLAG,DATEOFUPDATE,FIN_ID,MAKER_MODE,CKECKER_MODE,DIRECT_MODE,IS_SUPER_ADMIN,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS,SUPERADMIN_MAKER) VALUES ('" + GroupID + "','" + ProfileName + "','" + MailID + "', '" + ProfileDesc + "','1',SYSDATE,'" + FinId + "','" + M + "','" + C + "','" + D + "','" + IsSuperAdmin + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "','" + TypeOfUser + "')", CommandType.Text);
        //                    foreach (TreeNode tNode in tv1.CheckedNodes)
        //                    {
        //                        duplicate = Convert.ToInt32(DAL.ReturnScalar(" select Recon_Checkduplicatemenu('" + GroupID + "','" + tNode.Value + "') from dual", CommandType.Text));
        //                        if (duplicate == 0)
        //                        {


        //                            DAL.ExecuteDML("DELETE FROM RECON_GROUP_PRIVILEGE_INFO_TMP WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
        //                            DAL.ExecuteDML("DELETE FROM RECON_GROUP_PRIVILEGE_INFO WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
        //                            DAL.ExecuteDML("DELETE FROM RECON_GROUP_INFORMATION_TEMP WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
        //                            DAL.ExecuteDML("DELETE FROM RECON_GROUP_INFORMATION WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);

        //                            return Msg = "Duplicate Menu is not Allowed";

        //                        }
        //                        else
        //                        {
        //                            DAL.ExecuteDML("INSERT INTO RECON_GROUP_PRIVILEGE_INFO_TMP(GROUP_ID,MENU_ID,USER_MODE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + GroupID + "','" + tNode.Value + "','" + M + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "')", CommandType.Text);
        //                            DAL.ExecuteDML("INSERT INTO RECON_GROUP_PRIVILEGE_INFO(GROUP_ID,MENU_ID,USER_MODE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + GroupID + "','" + tNode.Value + "','" + M + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "')", CommandType.Text);
        //                            Msg = "Group Configuration Authorized";
        //                        }
        //                    }
        //                    foreach (TreeNode tNode in tv2.CheckedNodes)
        //                    {
        //                        duplicate = Convert.ToInt32(DAL.ReturnScalar(" select Recon_Checkduplicatemenu('" + GroupID + "','" + tNode.Value + "') from dual", CommandType.Text));
        //                        if (duplicate == 0)
        //                        {
        //                            DAL.ExecuteDML("DELETE FROM RECON_GROUP_PRIVILEGE_INFO_TMP WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
        //                            DAL.ExecuteDML("DELETE FROM RECON_GROUP_PRIVILEGE_INFO WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
        //                            DAL.ExecuteDML("DELETE FROM RECON_GROUP_INFORMATION_TEMP WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
        //                            DAL.ExecuteDML("DELETE FROM RECON_GROUP_INFORMATION WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);

        //                            return Msg = "Duplicate Menu is not Allowed";

        //                        }
        //                        else
        //                        {
        //                            DAL.ExecuteDML("INSERT INTO RECON_GROUP_PRIVILEGE_INFO_TMP(GROUP_ID,MENU_ID,USER_MODE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + GroupID + "','" + tNode.Value + "','" + C + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "')", CommandType.Text);
        //                            DAL.ExecuteDML("INSERT INTO RECON_GROUP_PRIVILEGE_INFO(GROUP_ID,MENU_ID,USER_MODE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + GroupID + "','" + tNode.Value + "','" + C + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "')", CommandType.Text);
        //                            Msg = "Group Configuration Authorized";
        //                        }
        //                    }
        //                    foreach (TreeNode tNode in tv3.CheckedNodes)
        //                    {
        //                        duplicate = Convert.ToInt32(DAL.ReturnScalar(" select Recon_Checkduplicatemenu('" + GroupID + "','" + tNode.Value + "') from dual", CommandType.Text));
        //                        if (duplicate == 0)
        //                        {

        //                            DAL.ExecuteDML("DELETE FROM RECON_GROUP_PRIVILEGE_INFO_TMP WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
        //                            DAL.ExecuteDML("DELETE FROM RECON_GROUP_PRIVILEGE_INFO WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
        //                            DAL.ExecuteDML("DELETE FROM RECON_GROUP_INFORMATION_TEMP WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
        //                            DAL.ExecuteDML("DELETE FROM RECON_GROUP_INFORMATION WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);


        //                            return Msg = "Duplicate Menu is not Allowed";

        //                        }
        //                        else
        //                        {

        //                            DAL.ExecuteDML("INSERT INTO RECON_GROUP_PRIVILEGE_INFO_TMP(GROUP_ID,MENU_ID,USER_MODE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + GroupID + "','" + tNode.Value + "','" + D + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "')", CommandType.Text);
        //                            DAL.ExecuteDML("INSERT INTO RECON_GROUP_PRIVILEGE_INFO(GROUP_ID,MENU_ID,USER_MODE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + GroupID + "','" + tNode.Value + "','" + D + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "')", CommandType.Text);
        //                            Msg = "Group Configuration Authorized";
        //                        }
        //                    }

        //                }
        //                //ended by Baburaj for Direct user  Accesss on 02-06-2015
        //                else
        //                {
        //                    DAL.ExecuteDML("INSERT INTO RECON_GROUP_INFORMATION_TEMP(GROUP_ID,GROUP_NAME,GROUP_MAILID,GROUP_DESC,GROUP_DELETEFLAG,DATEOFUPDATE,FIN_ID,MAKER_MODE,CKECKER_MODE,DIRECT_MODE,IS_SUPER_ADMIN,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS,SUPERADMIN_MAKER) VALUES ('" + GroupID + "','" + ProfileName + "','" + MailID + "', '" + ProfileDesc + "','1',SYSDATE,'" + FinId + "','" + M + "','" + C + "','" + D + "','" + IsSuperAdmin + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "','" + TypeOfUser + "')", CommandType.Text);
        //                    DAL.ExecuteDML("DELETE FROM RECON_GROUP_PRIVILEGE_INFO_TMP where group_id='" + GroupID + "'", CommandType.Text);
        //                    foreach (TreeNode tNode in tv1.CheckedNodes)
        //                    {
        //                        duplicate = Convert.ToInt32(DAL.ReturnScalar(" select Recon_Checkduplicatemenu('" + GroupID + "','" + tNode.Value + "') from dual", CommandType.Text));
        //                        if (duplicate == 0)
        //                        {
        //                            DAL.ExecuteDML("DELETE FROM RECON_GROUP_INFORMATION_TEMP WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);

        //                            return Msg = "Duplicate Menu is not Allowed";

        //                        }
        //                        else
        //                        {


        //                            DAL.ExecuteDML("INSERT INTO RECON_GROUP_PRIVILEGE_INFO_TMP(GROUP_ID,MENU_ID,USER_MODE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + GroupID + "','" + tNode.Value + "','" + M + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "')", CommandType.Text);
        //                        }
        //                    }
        //                    foreach (TreeNode tNode in tv2.CheckedNodes)
        //                    {
        //                        duplicate = Convert.ToInt32(DAL.ReturnScalar(" select Recon_Checkduplicatemenu('" + GroupID + "','" + tNode.Value + "') from dual", CommandType.Text));
        //                        if (duplicate == 0)
        //                        {
        //                            DAL.ExecuteDML("DELETE FROM RECON_GROUP_INFORMATION_TEMP WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);

        //                            return Msg = "Duplicate Menu is not Allowed";

        //                        }
        //                        else
        //                        {


        //                            DAL.ExecuteDML("INSERT INTO RECON_GROUP_PRIVILEGE_INFO_TMP(GROUP_ID,MENU_ID,USER_MODE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + GroupID + "','" + tNode.Value + "','" + C + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "')", CommandType.Text);
        //                        }
        //                    }
        //                    foreach (TreeNode tNode in tv3.CheckedNodes)
        //                    {
        //                        duplicate = Convert.ToInt32(DAL.ReturnScalar(" select Recon_Checkduplicatemenu('" + GroupID + "','" + tNode.Value + "') from dual", CommandType.Text));
        //                        if (duplicate == 0)
        //                        {
        //                            DAL.ExecuteDML("DELETE FROM RECON_GROUP_INFORMATION_TEMP WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);

        //                            return Msg = "Duplicate Menu is not Allowed";

        //                        }
        //                        else
        //                        {
        //                            DAL.ExecuteDML("INSERT INTO RECON_GROUP_PRIVILEGE_INFO_TMP(GROUP_ID,MENU_ID,USER_MODE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + GroupID + "','" + tNode.Value + "','" + D + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "')", CommandType.Text);
        //                        }
        //                    }
        //                    Msg = "Group Configuration Yet to Authorize...";
        //                }

        //            }
        //            else if (Type == "Delete")
        //            {

        //                if (AppRejStatus == "A")
        //                {
        //                    DAL.ExecuteDML("UPDATE RECON_GROUP_INFORMATION_TEMP SET GROUP_DELETEFLAG ='0' ,DELETE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "',DELETE_MAKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "',SUPERADMIN_MAKER='" + TypeOfUser + "' WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
        //                    DAL.ExecuteDML("UPDATE RECON_GROUP_INFORMATION_TEMP SET GROUP_DELETEFLAG ='0' ,DELETE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "',DELETE_MAKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "',SUPERADMIN_MAKER='" + TypeOfUser + "' WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
        //                    DAL.ExecuteDML("UPDATE RECON_GROUP_PRIVILEGE_INFO_TMP SET DELETE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "' WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
        //                    DAL.ExecuteDML("UPDATE RECON_GROUP_PRIVILEGE_INFO SET DELETE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "' WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
        //                }
        //                else
        //                {
        //                    DAL.ExecuteDML("UPDATE RECON_GROUP_INFORMATION_TEMP SET GROUP_DELETEFLAG ='0' ,DELETE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "',DELETE_MAKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "',SUPERADMIN_MAKER='" + TypeOfUser + "' WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
        //                    DAL.ExecuteDML("UPDATE RECON_GROUP_PRIVILEGE_INFO_TMP SET DELETE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "' WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);


        //                    Msg = "THE GROUP INFORMATION YOU HAVE DELETED IS YET TO AUTHORIZE...!";
        //                }
        //            }
        //            //Added by Baburaj for Direct user  Accesss on 02-06-2015
        //            else if ((Type == "Update") && (AppRejStatus == "A") && (D == "D"))
        //            {
        //                DAL.ExecuteDML("UPDATE RECON_GROUP_INFORMATION_TEMP SET MAKER_MODE = '" + M.ToString().Trim() + "',CKECKER_MODE = '" + C.ToString().Trim() + "',DIRECT_MODE = '" + D.ToString().Trim() + "', CHECKER_ID ='" + HttpContext.Current.Session["UserName"].ToString() + "',AUTHORIZE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "', MAKER_ID = '" + HttpContext.Current.Session["UserName"].ToString() + "', GROUP_MAILID='" + MailID + "',Group_desc='" + ProfileDesc + "',STATUS='" + AppRejStatus + "',CREATED_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "',REASON_CODE='" + Reason + "',REMARKS='" + Remarks + "',SUPERADMIN_MAKER='" + TypeOfUser + "' WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
        //                DAL.ExecuteDML("UPDATE RECON_GROUP_INFORMATION SET MAKER_MODE = '" + M.ToString().Trim() + "',CKECKER_MODE = '" + C.ToString().Trim() + "',DIRECT_MODE = '" + D.ToString().Trim() + "', CHECKER_ID ='" + HttpContext.Current.Session["UserName"].ToString() + "',AUTHORIZE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "', MAKER_ID = '" + HttpContext.Current.Session["UserName"].ToString() + "', GROUP_MAILID='" + MailID + "',Group_desc='" + ProfileDesc + "',STATUS='" + AppRejStatus + "',CREATED_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "',REASON_CODE='" + Reason + "',REMARKS='" + Remarks + "',SUPERADMIN_MAKER='" + TypeOfUser + "' WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
        //                DAL.BeginTransaction();
        //                DAL.ExecuteDML("DELETE FROM RECON_GROUP_PRIVILEGE_INFO_TMP WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
        //                DAL.ExecuteDML("DELETE FROM RECON_GROUP_PRIVILEGE_INFO WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
        //                DAL.CommitTransaction();
        //                foreach (TreeNode tNode in tv1.CheckedNodes)
        //                {
        //                    DAL.ExecuteDML("INSERT INTO RECON_GROUP_PRIVILEGE_INFO_TMP(GROUP_ID,MENU_ID,USER_MODE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + GroupID + "','" + tNode.Value + "','" + M + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "')", CommandType.Text);
        //                    DAL.ExecuteDML("INSERT INTO RECON_GROUP_PRIVILEGE_INFO(GROUP_ID,MENU_ID,USER_MODE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + GroupID + "','" + tNode.Value + "','" + M + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "')", CommandType.Text);
        //                }
        //                foreach (TreeNode tNode in tv2.CheckedNodes)
        //                {
        //                    DAL.ExecuteDML("INSERT INTO RECON_GROUP_PRIVILEGE_INFO_TMP(GROUP_ID,MENU_ID,USER_MODE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + GroupID + "','" + tNode.Value + "','" + C + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "')", CommandType.Text);
        //                    DAL.ExecuteDML("INSERT INTO RECON_GROUP_PRIVILEGE_INFO(GROUP_ID,MENU_ID,USER_MODE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + GroupID + "','" + tNode.Value + "','" + C + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "')", CommandType.Text);
        //                }
        //                foreach (TreeNode tNode in tv3.CheckedNodes)
        //                {
        //                    DAL.ExecuteDML("INSERT INTO RECON_GROUP_PRIVILEGE_INFO_TMP(GROUP_ID,MENU_ID,USER_MODE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + GroupID + "','" + tNode.Value + "','" + D + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "')", CommandType.Text);
        //                    DAL.ExecuteDML("INSERT INTO RECON_GROUP_PRIVILEGE_INFO(GROUP_ID,MENU_ID,USER_MODE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + GroupID + "','" + tNode.Value + "','" + D + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "')", CommandType.Text);
        //                }

        //                Msg = "THE GROUP INFORMATION HAS BEEN UPDATED...";
        //                return Msg;
        //            }

        //             //ended by Baburaj for Direct user  Accesss on 02-06-2015

        //            else
        //            {
        //                DAL.ExecuteDML("UPDATE RECON_GROUP_INFORMATION_TEMP SET MAKER_MODE = '" + M.ToString().Trim() + "',CKECKER_MODE = '" + C.ToString().Trim() + "',DIRECT_MODE = '" + D.ToString().Trim() + "', CHECKER_ID ='',AUTHORIZE_DATE='', MAKER_ID = '" + HttpContext.Current.Session["UserName"].ToString() + "', GROUP_MAILID='" + MailID + "',Group_desc='" + ProfileDesc + "',STATUS='" + AppRejStatus + "',CREATED_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "',REASON_CODE='" + Reason + "',REMARKS='" + Remarks + "',SUPERADMIN_MAKER='" + TypeOfUser + "' WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
        //                DAL.BeginTransaction();
        //                DAL.ExecuteDML("DELETE FROM RECON_GROUP_PRIVILEGE_INFO_TMP WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
        //                DAL.CommitTransaction();
        //                foreach (TreeNode tNode in tv1.CheckedNodes)
        //                    DAL.ExecuteDML("INSERT INTO RECON_GROUP_PRIVILEGE_INFO_TMP(GROUP_ID,MENU_ID,USER_MODE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + GroupID + "','" + tNode.Value + "','" + M + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "')", CommandType.Text);
        //                foreach (TreeNode tNode in tv2.CheckedNodes)
        //                    DAL.ExecuteDML("INSERT INTO RECON_GROUP_PRIVILEGE_INFO_TMP(GROUP_ID,MENU_ID,USER_MODE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + GroupID + "','" + tNode.Value + "','" + C + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "')", CommandType.Text);
        //                foreach (TreeNode tNode in tv3.CheckedNodes)
        //                    DAL.ExecuteDML("INSERT INTO RECON_GROUP_PRIVILEGE_INFO_TMP(GROUP_ID,MENU_ID,USER_MODE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + GroupID + "','" + tNode.Value + "','" + D + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "')", CommandType.Text);
        //                DataTable dtUser = new DataTable();
        //                //Temp--Should Delete When we inter-connect
        //                DAL.ReturnDataTable("SELECT USER_ID FROM RECON_USER_INFORMATION WHERE USER_GROUP='" + GroupID + "' AND USER_DELETEFLAG ='1'", CommandType.Text, dtUser);
        //                foreach (DataRow dr in dtUser.Rows)
        //                {
        //                    DAL.BeginTransaction();
        //                    DAL.ExecuteDML("DELETE FROM RECON_USER_PRIVILEGE_INFO WHERE USER_ID='" + dr["USER_ID"].ToString() + "'", CommandType.Text);
        //                    DAL.CommitTransaction();
        //                    foreach (TreeNode tNode in tv1.CheckedNodes)
        //                        DAL.ExecuteDML("INSERT INTO RECON_USER_PRIVILEGE_INFO(USER_ID,MENU_ID) VALUES('" + dr["USER_ID"].ToString() + "','" + tNode.Value + "')", CommandType.Text);
        //                }
        //                Msg = "THE GROUP INFORMATION YOU HAVE UPDATED IS YET TO AUTHORIZE.....";
        //            }
        //            return Msg;
        //        }

        //        else if ((HttpContext.Current.Session["General_DB"].ToString() == "2"))
        //        {

        //            if (HttpContext.Current.Session["ISSUPERADMIN"].ToString() == "YES")
        //                TypeOfUser = "YES";
        //            if (HttpContext.Current.Session["ISSUPERADMIN"].ToString() == "NO")
        //                TypeOfUser = "NO";
        //            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
        //            if (Type == "Insert")
        //            {
        //                //Added by Baburaj for Direct user  Accesss on 02-06-2015
        //                if ((AppRejStatus == "A") && (D == "D"))
        //                {

        //                    DAL.ExecuteDML("INSERT INTO RECON_GROUP_INFORMATION_TEMP(GROUP_ID,GROUP_NAME,GROUP_MAILID,GROUP_DESC,GROUP_DELETEFLAG,DATEOFUPDATE,FIN_ID,MAKER_MODE,CKECKER_MODE,DIRECT_MODE,IS_SUPER_ADMIN,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS,SUPERADMIN_MAKER) VALUES ('" + GroupID + "','" + ProfileName + "','" + MailID + "', '" + ProfileDesc + "','1','" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "','" + FinId + "','" + M + "','" + C + "','" + D + "','" + IsSuperAdmin + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "','" + TypeOfUser + "')", CommandType.Text);
        //                    DAL.ExecuteDML("INSERT INTO RECON_GROUP_INFORMATION(GROUP_ID,GROUP_NAME,GROUP_MAILID,GROUP_DESC,GROUP_DELETEFLAG,DATEOFUPDATE,FIN_ID,MAKER_MODE,CKECKER_MODE,DIRECT_MODE,IS_SUPER_ADMIN,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS,SUPERADMIN_MAKER) VALUES ('" + GroupID + "','" + ProfileName + "','" + MailID + "', '" + ProfileDesc + "','1','" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "','" + FinId + "','" + M + "','" + C + "','" + D + "','" + IsSuperAdmin + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "','" + TypeOfUser + "')", CommandType.Text);
        //                    foreach (TreeNode tNode in tv1.CheckedNodes)
        //                    {
        //                        duplicate = Convert.ToInt32(DAL.ReturnScalar(" select DBO.Recon_Checkduplicatemenu('" + GroupID + "','" + tNode.Value + "') ", CommandType.Text));
        //                        if (duplicate == 0)
        //                        {


        //                            DAL.ExecuteDML("DELETE FROM RECON_GROUP_PRIVILEGE_INFO_TMP WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
        //                            DAL.ExecuteDML("DELETE FROM RECON_GROUP_PRIVILEGE_INFO WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
        //                            DAL.ExecuteDML("DELETE FROM RECON_GROUP_INFORMATION_TEMP WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
        //                            DAL.ExecuteDML("DELETE FROM RECON_GROUP_INFORMATION WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);

        //                            return Msg = "Duplicate Menu is not Allowed";

        //                        }
        //                        else
        //                        {
        //                            DAL.ExecuteDML("INSERT INTO RECON_GROUP_PRIVILEGE_INFO_TMP(GROUP_ID,MENU_ID,USER_MODE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + GroupID + "','" + tNode.Value + "','" + M + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "')", CommandType.Text);
        //                            DAL.ExecuteDML("INSERT INTO RECON_GROUP_PRIVILEGE_INFO(GROUP_ID,MENU_ID,USER_MODE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + GroupID + "','" + tNode.Value + "','" + M + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "')", CommandType.Text);
        //                            Msg = "Group Configuration Authorized";
        //                        }
        //                    }
        //                    foreach (TreeNode tNode in tv2.CheckedNodes)
        //                    {
        //                        duplicate = Convert.ToInt32(DAL.ReturnScalar(" select DBO.Recon_Checkduplicatemenu('" + GroupID + "','" + tNode.Value + "') ", CommandType.Text));
        //                        if (duplicate == 0)
        //                        {
        //                            DAL.ExecuteDML("DELETE FROM RECON_GROUP_PRIVILEGE_INFO_TMP WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
        //                            DAL.ExecuteDML("DELETE FROM RECON_GROUP_PRIVILEGE_INFO WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
        //                            DAL.ExecuteDML("DELETE FROM RECON_GROUP_INFORMATION_TEMP WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
        //                            DAL.ExecuteDML("DELETE FROM RECON_GROUP_INFORMATION WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);

        //                            return Msg = "Duplicate Menu is not Allowed";

        //                        }
        //                        else
        //                        {
        //                            DAL.ExecuteDML("INSERT INTO RECON_GROUP_PRIVILEGE_INFO_TMP(GROUP_ID,MENU_ID,USER_MODE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + GroupID + "','" + tNode.Value + "','" + C + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "')", CommandType.Text);
        //                            DAL.ExecuteDML("INSERT INTO RECON_GROUP_PRIVILEGE_INFO(GROUP_ID,MENU_ID,USER_MODE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + GroupID + "','" + tNode.Value + "','" + C + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "')", CommandType.Text);
        //                            Msg = "Group Configuration Authorized";
        //                        }
        //                    }
        //                    foreach (TreeNode tNode in tv3.CheckedNodes)
        //                    {
        //                        duplicate = Convert.ToInt32(DAL.ReturnScalar(" select DBO.Recon_Checkduplicatemenu('" + GroupID + "','" + tNode.Value + "') ", CommandType.Text));
        //                        if (duplicate == 0)
        //                        {

        //                            DAL.ExecuteDML("DELETE FROM RECON_GROUP_PRIVILEGE_INFO_TMP WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
        //                            DAL.ExecuteDML("DELETE FROM RECON_GROUP_PRIVILEGE_INFO WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
        //                            DAL.ExecuteDML("DELETE FROM RECON_GROUP_INFORMATION_TEMP WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
        //                            DAL.ExecuteDML("DELETE FROM RECON_GROUP_INFORMATION WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);


        //                            return Msg = "Duplicate Menu is not Allowed";

        //                        }
        //                        else
        //                        {

        //                            DAL.ExecuteDML("INSERT INTO RECON_GROUP_PRIVILEGE_INFO_TMP(GROUP_ID,MENU_ID,USER_MODE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + GroupID + "','" + tNode.Value + "','" + D + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "')", CommandType.Text);
        //                            DAL.ExecuteDML("INSERT INTO RECON_GROUP_PRIVILEGE_INFO(GROUP_ID,MENU_ID,USER_MODE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + GroupID + "','" + tNode.Value + "','" + D + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "')", CommandType.Text);
        //                            Msg = "Group Configuration Authorized";
        //                        }
        //                    }

        //                }
        //                //ended by Baburaj for Direct user  Accesss on 02-06-2015
        //                else
        //                {
        //                    DAL.ExecuteDML("INSERT INTO RECON_GROUP_INFORMATION_TEMP(GROUP_ID,GROUP_NAME,GROUP_MAILID,GROUP_DESC,GROUP_DELETEFLAG,DATEOFUPDATE,FIN_ID,MAKER_MODE,CKECKER_MODE,DIRECT_MODE,IS_SUPER_ADMIN,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS,SUPERADMIN_MAKER) VALUES ('" + GroupID + "','" + ProfileName + "','" + MailID + "', '" + ProfileDesc + "','1','" + System.DateTime.Now.ToString("dd-MMM-yy") + "','" + FinId + "','" + M + "','" + C + "','" + D + "','" + IsSuperAdmin + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "','" + TypeOfUser + "')", CommandType.Text);
        //                    DAL.ExecuteDML("DELETE FROM RECON_GROUP_PRIVILEGE_INFO_TMP where group_id='" + GroupID + "'", CommandType.Text);
        //                    foreach (TreeNode tNode in tv1.CheckedNodes)
        //                    {
        //                        duplicate = Convert.ToInt32(DAL.ReturnScalar(" select DBO.Recon_Checkduplicatemenu('" + GroupID + "','" + tNode.Value + "') ", CommandType.Text));
        //                        if (duplicate == 0)
        //                        {
        //                            DAL.ExecuteDML("DELETE FROM RECON_GROUP_INFORMATION_TEMP WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);

        //                            return Msg = "Duplicate Menu is not Allowed";

        //                        }
        //                        else
        //                        {


        //                            DAL.ExecuteDML("INSERT INTO RECON_GROUP_PRIVILEGE_INFO_TMP(GROUP_ID,MENU_ID,USER_MODE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + GroupID + "','" + tNode.Value + "','" + M + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "')", CommandType.Text);
        //                        }
        //                    }
        //                    foreach (TreeNode tNode in tv2.CheckedNodes)
        //                    {
        //                        duplicate = Convert.ToInt32(DAL.ReturnScalar(" select DBO.Recon_Checkduplicatemenu('" + GroupID + "','" + tNode.Value + "') ", CommandType.Text));
        //                        if (duplicate == 0)
        //                        {
        //                            DAL.ExecuteDML("DELETE FROM RECON_GROUP_INFORMATION_TEMP WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);

        //                            return Msg = "Duplicate Menu is not Allowed";

        //                        }
        //                        else
        //                        {


        //                            DAL.ExecuteDML("INSERT INTO RECON_GROUP_PRIVILEGE_INFO_TMP(GROUP_ID,MENU_ID,USER_MODE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + GroupID + "','" + tNode.Value + "','" + C + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "')", CommandType.Text);
        //                        }
        //                    }
        //                    foreach (TreeNode tNode in tv3.CheckedNodes)
        //                    {
        //                        duplicate = Convert.ToInt32(DAL.ReturnScalar(" select DBO.Recon_Checkduplicatemenu('" + GroupID + "','" + tNode.Value + "') ", CommandType.Text));
        //                        if (duplicate == 0)
        //                        {
        //                            DAL.ExecuteDML("DELETE FROM RECON_GROUP_INFORMATION_TEMP WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);

        //                            return Msg = "Duplicate Menu is not Allowed";

        //                        }
        //                        else
        //                        {
        //                            DAL.ExecuteDML("INSERT INTO RECON_GROUP_PRIVILEGE_INFO_TMP(GROUP_ID,MENU_ID,USER_MODE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + GroupID + "','" + tNode.Value + "','" + D + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "')", CommandType.Text);
        //                        }
        //                    }
        //                    Msg = "Group Configuration Yet to Authorize...";
        //                }

        //            }
        //            else if (Type == "Delete")
        //            {

        //                if (AppRejStatus == "A")
        //                {
        //                    DAL.ExecuteDML("UPDATE RECON_GROUP_INFORMATION_TEMP SET GROUP_DELETEFLAG ='0' ,DELETE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "',DELETE_MAKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "',SUPERADMIN_MAKER='" + TypeOfUser + "' WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
        //                    DAL.ExecuteDML("UPDATE RECON_GROUP_INFORMATION_TEMP SET GROUP_DELETEFLAG ='0' ,DELETE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "',DELETE_MAKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "',SUPERADMIN_MAKER='" + TypeOfUser + "' WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
        //                    DAL.ExecuteDML("UPDATE RECON_GROUP_PRIVILEGE_INFO_TMP SET DELETE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "' WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
        //                    DAL.ExecuteDML("UPDATE RECON_GROUP_PRIVILEGE_INFO SET DELETE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "' WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
        //                }
        //                else
        //                {
        //                    DAL.ExecuteDML("UPDATE RECON_GROUP_INFORMATION_TEMP SET GROUP_DELETEFLAG ='0' ,DELETE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "',DELETE_MAKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "',SUPERADMIN_MAKER='" + TypeOfUser + "' WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
        //                    DAL.ExecuteDML("UPDATE RECON_GROUP_PRIVILEGE_INFO_TMP SET DELETE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "' WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);


        //                    Msg = "THE GROUP INFORMATION YOU HAVE DELETED IS YET TO AUTHORIZE...!";
        //                }
        //            }
        //            //Added by Baburaj for Direct user  Accesss on 02-06-2015
        //            else if ((Type == "Update") && (AppRejStatus == "A") && (D == "D"))
        //            {
        //                DAL.ExecuteDML("UPDATE RECON_GROUP_INFORMATION_TEMP SET MAKER_MODE = '" + M.ToString().Trim() + "',CKECKER_MODE = '" + C.ToString().Trim() + "',DIRECT_MODE = '" + D.ToString().Trim() + "', CHECKER_ID ='" + HttpContext.Current.Session["UserName"].ToString() + "',AUTHORIZE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "', MAKER_ID = '" + HttpContext.Current.Session["UserName"].ToString() + "', GROUP_MAILID='" + MailID + "',Group_desc='" + ProfileDesc + "',STATUS='" + AppRejStatus + "',CREATED_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "',REASON_CODE='" + Reason + "',REMARKS='" + Remarks + "',SUPERADMIN_MAKER='" + TypeOfUser + "' WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
        //                DAL.ExecuteDML("UPDATE RECON_GROUP_INFORMATION SET MAKER_MODE = '" + M.ToString().Trim() + "',CKECKER_MODE = '" + C.ToString().Trim() + "',DIRECT_MODE = '" + D.ToString().Trim() + "', CHECKER_ID ='" + HttpContext.Current.Session["UserName"].ToString() + "',AUTHORIZE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "', MAKER_ID = '" + HttpContext.Current.Session["UserName"].ToString() + "', GROUP_MAILID='" + MailID + "',Group_desc='" + ProfileDesc + "',STATUS='" + AppRejStatus + "',CREATED_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "',REASON_CODE='" + Reason + "',REMARKS='" + Remarks + "',SUPERADMIN_MAKER='" + TypeOfUser + "' WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
        //                DAL.BeginTransaction();
        //                DAL.ExecuteDML("DELETE FROM RECON_GROUP_PRIVILEGE_INFO_TMP WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
        //                DAL.ExecuteDML("DELETE FROM RECON_GROUP_PRIVILEGE_INFO WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
        //                DAL.CommitTransaction();
        //                foreach (TreeNode tNode in tv1.CheckedNodes)
        //                {
        //                    DAL.ExecuteDML("INSERT INTO RECON_GROUP_PRIVILEGE_INFO_TMP(GROUP_ID,MENU_ID,USER_MODE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + GroupID + "','" + tNode.Value + "','" + M + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "')", CommandType.Text);
        //                    DAL.ExecuteDML("INSERT INTO RECON_GROUP_PRIVILEGE_INFO(GROUP_ID,MENU_ID,USER_MODE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + GroupID + "','" + tNode.Value + "','" + M + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "')", CommandType.Text);
        //                }
        //                foreach (TreeNode tNode in tv2.CheckedNodes)
        //                {
        //                    DAL.ExecuteDML("INSERT INTO RECON_GROUP_PRIVILEGE_INFO_TMP(GROUP_ID,MENU_ID,USER_MODE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + GroupID + "','" + tNode.Value + "','" + C + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "')", CommandType.Text);
        //                    DAL.ExecuteDML("INSERT INTO RECON_GROUP_PRIVILEGE_INFO(GROUP_ID,MENU_ID,USER_MODE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + GroupID + "','" + tNode.Value + "','" + C + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "')", CommandType.Text);
        //                }
        //                foreach (TreeNode tNode in tv3.CheckedNodes)
        //                {
        //                    DAL.ExecuteDML("INSERT INTO RECON_GROUP_PRIVILEGE_INFO_TMP(GROUP_ID,MENU_ID,USER_MODE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + GroupID + "','" + tNode.Value + "','" + D + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "')", CommandType.Text);
        //                    DAL.ExecuteDML("INSERT INTO RECON_GROUP_PRIVILEGE_INFO(GROUP_ID,MENU_ID,USER_MODE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + GroupID + "','" + tNode.Value + "','" + D + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "')", CommandType.Text);
        //                }

        //                Msg = "THE GROUP INFORMATION HAS BEEN UPDATED...";
        //                return Msg;
        //            }

        //             //ended by Baburaj for Direct user  Accesss on 02-06-2015

        //            else
        //            {
        //                DAL.ExecuteDML("UPDATE RECON_GROUP_INFORMATION_TEMP SET MAKER_MODE = '" + M.ToString().Trim() + "',CKECKER_MODE = '" + C.ToString().Trim() + "',DIRECT_MODE = '" + D.ToString().Trim() + "', CHECKER_ID ='',AUTHORIZE_DATE='', MAKER_ID = '" + HttpContext.Current.Session["UserName"].ToString() + "', GROUP_MAILID='" + MailID + "',Group_desc='" + ProfileDesc + "',STATUS='" + AppRejStatus + "',CREATED_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "',REASON_CODE='" + Reason + "',REMARKS='" + Remarks + "',SUPERADMIN_MAKER='" + TypeOfUser + "' WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
        //                DAL.BeginTransaction();
        //                DAL.ExecuteDML("DELETE FROM RECON_GROUP_PRIVILEGE_INFO_TMP WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
        //                DAL.CommitTransaction();
        //                foreach (TreeNode tNode in tv1.CheckedNodes)
        //                    DAL.ExecuteDML("INSERT INTO RECON_GROUP_PRIVILEGE_INFO_TMP(GROUP_ID,MENU_ID,USER_MODE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + GroupID + "','" + tNode.Value + "','" + M + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "')", CommandType.Text);
        //                foreach (TreeNode tNode in tv2.CheckedNodes)
        //                    DAL.ExecuteDML("INSERT INTO RECON_GROUP_PRIVILEGE_INFO_TMP(GROUP_ID,MENU_ID,USER_MODE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + GroupID + "','" + tNode.Value + "','" + C + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "')", CommandType.Text);
        //                foreach (TreeNode tNode in tv3.CheckedNodes)
        //                    DAL.ExecuteDML("INSERT INTO RECON_GROUP_PRIVILEGE_INFO_TMP(GROUP_ID,MENU_ID,USER_MODE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + GroupID + "','" + tNode.Value + "','" + D + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "')", CommandType.Text);
        //                DataTable dtUser = new DataTable();
        //                //Temp--Should Delete When we inter-connect
        //                DAL.ReturnDataTable("SELECT USER_ID FROM RECON_USER_INFORMATION WHERE USER_GROUP='" + GroupID + "' AND USER_DELETEFLAG ='1'", CommandType.Text, dtUser);
        //                foreach (DataRow dr in dtUser.Rows)
        //                {
        //                    DAL.BeginTransaction();
        //                    DAL.ExecuteDML("DELETE FROM RECON_USER_PRIVILEGE_INFO WHERE USER_ID='" + dr["USER_ID"].ToString() + "'", CommandType.Text);
        //                    DAL.CommitTransaction();
        //                    foreach (TreeNode tNode in tv1.CheckedNodes)
        //                        DAL.ExecuteDML("INSERT INTO RECON_USER_PRIVILEGE_INFO(USER_ID,MENU_ID) VALUES('" + dr["USER_ID"].ToString() + "','" + tNode.Value + "')", CommandType.Text);
        //                }
        //                Msg = "THE GROUP INFORMATION YOU HAVE UPDATED IS YET TO AUTHORIZE.....";
        //            }

        //        }
        //        return Msg;
        //    }

        //    catch (Exception ex)
        //    {
        //        return ex.Message.ToString();
        //    }
        //}

        public string ManipulateProfileConfig(string GroupID, string ProfileName, string MailID, string ProfileDesc, string FinId, string Type, TreeView tv1, string M, TreeView tv2, string C, TreeView tv3, string D, string IsSuperAdmin, string AppRejStatus, string Reason, string Remarks)
        {

            string Msg = string.Empty;
            string TypeOfUser = "";
            int duplicate;
            string ShowMessage = string.Empty;
            string delete_Query = string.Empty;


            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    if (HttpContext.Current.Session["ISSUPERADMIN"].ToString() == "YES")
                        TypeOfUser = "YES";
                    if (HttpContext.Current.Session["ISSUPERADMIN"].ToString() == "NO")
                        TypeOfUser = "NO";
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    if (Type == "Insert")
                    {
                        //Added by Baburaj for Direct user  Accesss on 02-06-2015
                        if ((AppRejStatus == "A") && (D == "D"))
                        {
                            foreach (TreeNode tNode in tv1.CheckedNodes)
                            {
                                duplicate = Convert.ToInt32(DAL.ReturnScalar(" SELECT COUNT(A.MENU_ID) FROM  RECON_GROUP_PRIVILEGE_INFO_TMP A,RECON_MENU_INFORMATION B WHERE A.MENU_ID=B.MENU_ID AND GROUP_ID='" + GroupID + "' AND A.MENU_ID= '" + tNode.Value + "' AND B.MENU_PID IS NOT NULL", CommandType.Text));
                                if (duplicate != 0)
                                {
                                    DAL.ExecuteDML("DELETE FROM RECON_GROUP_PRIVILEGE_INFO_TMP WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                                    DAL.ExecuteDML("DELETE FROM RECON_GROUP_PRIVILEGE_INFO WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                                    DAL.ExecuteDML("DELETE FROM RECON_GROUP_INFORMATION_TEMP WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                                    DAL.ExecuteDML("DELETE FROM RECON_GROUP_INFORMATION WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                                    return Msg = "Duplicate Menu is not Allowed";

                                }
                                else
                                {
                                    ShowMessage += tNode.Value + ",";
                                }

                            }
                            foreach (TreeNode tNode in tv2.CheckedNodes)
                            {
                                duplicate = Convert.ToInt32(DAL.ReturnScalar(" SELECT COUNT(A.MENU_ID) FROM  RECON_GROUP_PRIVILEGE_INFO_TMP A,RECON_MENU_INFORMATION B WHERE A.MENU_ID=B.MENU_ID AND GROUP_ID='" + GroupID + "' AND A.MENU_ID= '" + tNode.Value + "' AND B.MENU_PID IS NOT NULL", CommandType.Text));
                                if (duplicate != 0)
                                {
                                    DAL.ExecuteDML("DELETE FROM RECON_GROUP_PRIVILEGE_INFO_TMP WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                                    DAL.ExecuteDML("DELETE FROM RECON_GROUP_PRIVILEGE_INFO WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                                    DAL.ExecuteDML("DELETE FROM RECON_GROUP_INFORMATION_TEMP WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                                    DAL.ExecuteDML("DELETE FROM RECON_GROUP_INFORMATION WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                                    return Msg = "Duplicate Menu is not Allowed";

                                }
                                else
                                {
                                    ShowMessage += tNode.Value + ",";
                                }
                            }
                            foreach (TreeNode tNode in tv3.CheckedNodes)
                            {

                                duplicate = Convert.ToInt32(DAL.ReturnScalar(" SELECT COUNT(A.MENU_ID) FROM  RECON_GROUP_PRIVILEGE_INFO_TMP A,RECON_MENU_INFORMATION B WHERE A.MENU_ID=B.MENU_ID AND GROUP_ID='" + GroupID + "' AND A.MENU_ID= '" + tNode.Value + "' AND B.MENU_PID IS NOT NULL", CommandType.Text));
                                if (duplicate != 0)
                                {
                                    DAL.ExecuteDML("DELETE FROM RECON_GROUP_PRIVILEGE_INFO_TMP WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                                    DAL.ExecuteDML("DELETE FROM RECON_GROUP_PRIVILEGE_INFO WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                                    DAL.ExecuteDML("DELETE FROM RECON_GROUP_INFORMATION_TEMP WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                                    DAL.ExecuteDML("DELETE FROM RECON_GROUP_INFORMATION WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                                    return Msg = "Duplicate Menu is not Allowed";

                                }
                                else
                                {
                                    ShowMessage += tNode.Value + ",";
                                }
                            }
                            string outputText = ShowMessage.Remove(ShowMessage.Length - 1, 1);
                            string Menuselected = outputText.ToString();
                            DAL.ExecuteDML("INSERT INTO RECON_GROUP_INFORMATION_TEMP(GROUP_ID,GROUP_NAME,GROUP_MAILID,GROUP_DESC,GROUP_DELETEFLAG,DATEOFUPDATE,FIN_ID,MAKER_MODE,CKECKER_MODE,DIRECT_MODE,IS_SUPER_ADMIN,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS,SUPERADMIN_MAKER) VALUES ('" + GroupID + "','" + ProfileName + "','" + MailID + "', '" + ProfileDesc + "','1',SYSDATE,'" + FinId + "','" + M + "','" + C + "','" + D + "','" + IsSuperAdmin + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "','" + TypeOfUser + "')", CommandType.Text);
                            DAL.ExecuteDML("INSERT INTO RECON_GROUP_INFORMATION(GROUP_ID,GROUP_NAME,GROUP_MAILID,GROUP_DESC,GROUP_DELETEFLAG,DATEOFUPDATE,FIN_ID,MAKER_MODE,CKECKER_MODE,DIRECT_MODE,IS_SUPER_ADMIN,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS,SUPERADMIN_MAKER) VALUES ('" + GroupID + "','" + ProfileName + "','" + MailID + "', '" + ProfileDesc + "','1',SYSDATE,'" + FinId + "','" + M + "','" + C + "','" + D + "','" + IsSuperAdmin + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "','" + TypeOfUser + "')", CommandType.Text);
                            DAL.ExecuteDML("INSERT INTO RECON_GROUP_PRIVILEGE_INFO_TMP(GROUP_ID,MENU_ID,USER_MODE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + GroupID + "','" + Menuselected + "','" + D + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "')", CommandType.Text);
                            DAL.ExecuteDML("INSERT INTO RECON_GROUP_PRIVILEGE_INFO(GROUP_ID,MENU_ID,USER_MODE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + GroupID + "','" + Menuselected + "','" + D + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "')", CommandType.Text);
                            Msg = "Group Configuration Authorized";

                        }
                        //ended by Baburaj for Direct user  Accesss on 02-06-2015
                        else
                        {
                            foreach (TreeNode tNode in tv1.CheckedNodes)
                            {
                                duplicate = Convert.ToInt32(DAL.ReturnScalar(" SELECT COUNT(A.MENU_ID) FROM  RECON_GROUP_PRIVILEGE_INFO_TMP A,RECON_MENU_INFORMATION B WHERE A.MENU_ID=B.MENU_ID AND GROUP_ID='" + GroupID + "' AND A.MENU_ID= '" + tNode.Value + "' AND B.MENU_PID IS NOT NULL", CommandType.Text));
                                if (duplicate != 0)
                                {
                                    DAL.ExecuteDML("DELETE FROM RECON_GROUP_INFORMATION_TEMP WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                                    return Msg = "Duplicate Menu is not Allowed";
                                }
                                else
                                {
                                    ShowMessage += tNode.Value + ",";
                                }
                            }
                            foreach (TreeNode tNode in tv2.CheckedNodes)
                            {
                                duplicate = Convert.ToInt32(DAL.ReturnScalar(" SELECT COUNT(A.MENU_ID) FROM  RECON_GROUP_PRIVILEGE_INFO_TMP A,RECON_MENU_INFORMATION B WHERE A.MENU_ID=B.MENU_ID AND GROUP_ID='" + GroupID + "' AND A.MENU_ID= '" + tNode.Value + "' AND B.MENU_PID IS NOT NULL", CommandType.Text));
                                if (duplicate != 0)
                                {
                                    DAL.ExecuteDML("DELETE FROM RECON_GROUP_INFORMATION_TEMP WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                                    return Msg = "Duplicate Menu is not Allowed";
                                }
                                else
                                {
                                    ShowMessage += tNode.Value + ",";
                                }
                            }
                            foreach (TreeNode tNode in tv3.CheckedNodes)
                            {
                                duplicate = Convert.ToInt32(DAL.ReturnScalar(" SELECT COUNT(A.MENU_ID) FROM  RECON_GROUP_PRIVILEGE_INFO_TMP A,RECON_MENU_INFORMATION B WHERE A.MENU_ID=B.MENU_ID AND GROUP_ID='" + GroupID + "' AND A.MENU_ID= '" + tNode.Value + "' AND B.MENU_PID IS NOT NULL", CommandType.Text));
                                if (duplicate != 0)
                                {
                                    DAL.ExecuteDML("DELETE FROM RECON_GROUP_INFORMATION_TEMP WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                                    return Msg = "Duplicate Menu is not Allowed";
                                }
                                else
                                {
                                    ShowMessage += tNode.Value + ",";
                                }
                            }
                            string outputText = ShowMessage.Remove(ShowMessage.Length - 1, 1);
                            string Menuselected = outputText.ToString();
                            DAL.ExecuteDML("INSERT INTO RECON_GROUP_INFORMATION_TEMP(GROUP_ID,GROUP_NAME,GROUP_MAILID,GROUP_DESC,GROUP_DELETEFLAG,DATEOFUPDATE,FIN_ID,MAKER_MODE,CKECKER_MODE,DIRECT_MODE,IS_SUPER_ADMIN,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS,SUPERADMIN_MAKER) VALUES ('" + GroupID + "','" + ProfileName + "','" + MailID + "', '" + ProfileDesc + "','1',SYSDATE,'" + FinId + "','" + M + "','" + C + "','" + D + "','" + IsSuperAdmin + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "','" + TypeOfUser + "')", CommandType.Text);
                            DAL.ExecuteDML("DELETE FROM RECON_GROUP_PRIVILEGE_INFO_TMP where group_id='" + GroupID + "'", CommandType.Text);
                            DAL.ExecuteDML("INSERT INTO RECON_GROUP_PRIVILEGE_INFO_TMP(GROUP_ID,MENU_ID,USER_MODE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + GroupID + "','" + Menuselected + "','" + D + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "')", CommandType.Text);
                            Msg = "Group Configuration Yet to Authorize...";
                        }

                    }
                    else if (Type == "Delete")
                    {

                        if (AppRejStatus == "A")
                        {
                            DAL.ExecuteDML("UPDATE RECON_GROUP_INFORMATION_TEMP SET GROUP_DELETEFLAG ='0' ,DELETE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "',DELETE_MAKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "',SUPERADMIN_MAKER='" + TypeOfUser + "' WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                            DAL.ExecuteDML("UPDATE RECON_GROUP_INFORMATION_TEMP SET GROUP_DELETEFLAG ='0' ,DELETE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "',DELETE_MAKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "',SUPERADMIN_MAKER='" + TypeOfUser + "' WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                            DAL.ExecuteDML("UPDATE RECON_GROUP_PRIVILEGE_INFO_TMP SET DELETE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "' WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                            DAL.ExecuteDML("UPDATE RECON_GROUP_PRIVILEGE_INFO SET DELETE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "' WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                        }
                        else
                        {
                            DAL.ExecuteDML("UPDATE RECON_GROUP_INFORMATION_TEMP SET GROUP_DELETEFLAG ='0' ,DELETE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "',DELETE_MAKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "',SUPERADMIN_MAKER='" + TypeOfUser + "' WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                            DAL.ExecuteDML("UPDATE RECON_GROUP_PRIVILEGE_INFO_TMP SET DELETE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "' WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);


                            Msg = "THE GROUP INFORMATION YOU HAVE DELETED IS YET TO AUTHORIZE...!";
                        }
                    }
                    //Added by Baburaj for Direct user  Accesss on 02-06-2015
                    else if ((Type == "Update") && (AppRejStatus == "A") && (D == "D"))
                    {
                        DAL.ExecuteDML("UPDATE RECON_GROUP_INFORMATION_TEMP SET MAKER_MODE = '" + M.ToString().Trim() + "',CKECKER_MODE = '" + C.ToString().Trim() + "',DIRECT_MODE = '" + D.ToString().Trim() + "', CHECKER_ID ='" + HttpContext.Current.Session["UserName"].ToString() + "',AUTHORIZE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "', MAKER_ID = '" + HttpContext.Current.Session["UserName"].ToString() + "', GROUP_MAILID='" + MailID + "',Group_desc='" + ProfileDesc + "',STATUS='" + AppRejStatus + "',CREATED_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "',REASON_CODE='" + Reason + "',REMARKS='" + Remarks + "',SUPERADMIN_MAKER='" + TypeOfUser + "' WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                        DAL.ExecuteDML("UPDATE RECON_GROUP_INFORMATION SET MAKER_MODE = '" + M.ToString().Trim() + "',CKECKER_MODE = '" + C.ToString().Trim() + "',DIRECT_MODE = '" + D.ToString().Trim() + "', CHECKER_ID ='" + HttpContext.Current.Session["UserName"].ToString() + "',AUTHORIZE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "', MAKER_ID = '" + HttpContext.Current.Session["UserName"].ToString() + "', GROUP_MAILID='" + MailID + "',Group_desc='" + ProfileDesc + "',STATUS='" + AppRejStatus + "',CREATED_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "',REASON_CODE='" + Reason + "',REMARKS='" + Remarks + "',SUPERADMIN_MAKER='" + TypeOfUser + "' WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                        DAL.BeginTransaction();
                        DAL.ExecuteDML("DELETE FROM RECON_GROUP_PRIVILEGE_INFO_TMP WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                        DAL.ExecuteDML("DELETE FROM RECON_GROUP_PRIVILEGE_INFO WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                        DAL.CommitTransaction();
                        foreach (TreeNode tNode in tv1.CheckedNodes)
                        {
                            ShowMessage += tNode.Value + ",";
                        }
                        foreach (TreeNode tNode in tv2.CheckedNodes)
                        {
                            ShowMessage += tNode.Value + ",";
                        }
                        foreach (TreeNode tNode in tv3.CheckedNodes)
                        {

                            ShowMessage += tNode.Value + ",";
                        }
                        string outputText = ShowMessage.Remove(ShowMessage.Length - 1, 1);
                        string duplicate1 = string.Join(",", outputText.Split(',').Distinct().ToArray());
                        string Menuselected = duplicate1.ToString();
                        DAL.ExecuteDML("INSERT INTO RECON_GROUP_PRIVILEGE_INFO_TMP(GROUP_ID,MENU_ID,USER_MODE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + GroupID + "','" + Menuselected + "','" + D + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "')", CommandType.Text);
                        DAL.ExecuteDML("INSERT INTO RECON_GROUP_PRIVILEGE_INFO(GROUP_ID,MENU_ID,USER_MODE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + GroupID + "','" + Menuselected + "','" + D + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "')", CommandType.Text);
                        Msg = "THE GROUP INFORMATION HAS BEEN UPDATED...";
                        return Msg;
                    }
                    //ended by Baburaj for Direct user  Accesss on 02-06-2015

                    else
                    {
                        foreach (TreeNode tNode in tv1.CheckedNodes)
                        {
                            ShowMessage += tNode.Value + ",";
                        }
                        foreach (TreeNode tNode in tv2.CheckedNodes)
                        {
                            ShowMessage += tNode.Value + ",";
                        }
                        foreach (TreeNode tNode in tv3.CheckedNodes)
                        {

                            ShowMessage += tNode.Value + ",";
                        }
                        string outputText = ShowMessage.Remove(ShowMessage.Length - 1, 1);
                        string Menuselected = outputText.ToString();
                        DAL.ExecuteDML("UPDATE RECON_GROUP_INFORMATION_TEMP SET MAKER_MODE = '" + M.ToString().Trim() + "',CKECKER_MODE = '" + C.ToString().Trim() + "',DIRECT_MODE = '" + D.ToString().Trim() + "', CHECKER_ID ='',AUTHORIZE_DATE='', MAKER_ID = '" + HttpContext.Current.Session["UserName"].ToString() + "', GROUP_MAILID='" + MailID + "',Group_desc='" + ProfileDesc + "',STATUS='" + AppRejStatus + "',CREATED_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "',REASON_CODE='" + Reason + "',REMARKS='" + Remarks + "',SUPERADMIN_MAKER='" + TypeOfUser + "' WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                        DAL.ExecuteDML("DELETE FROM RECON_GROUP_PRIVILEGE_INFO_TMP WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                        DAL.ExecuteDML("INSERT INTO RECON_GROUP_PRIVILEGE_INFO_TMP(GROUP_ID,MENU_ID,USER_MODE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + GroupID + "','" + Menuselected + "','" + D + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "')", CommandType.Text);
                        Msg = "THE GROUP INFORMATION YOU HAVE UPDATED IS YET TO AUTHORIZE.....";
                    }
                    return Msg;
                }

                else if ((HttpContext.Current.Session["General_DB"].ToString() == "2"))
                {

                    if (HttpContext.Current.Session["ISSUPERADMIN"].ToString() == "YES")
                        TypeOfUser = "YES";
                    if (HttpContext.Current.Session["ISSUPERADMIN"].ToString() == "NO")
                        TypeOfUser = "NO";
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    if (Type == "Insert")
                    {
                        //Added by Baburaj for Direct user  Accesss on 02-06-2015
                        if ((AppRejStatus == "A") && (D == "D"))
                        {


                            foreach (TreeNode tNode in tv1.CheckedNodes)
                            {
                                duplicate = Convert.ToInt32(DAL.ReturnScalar(" select DBO.Recon_Checkduplicatemenu('" + GroupID + "','" + tNode.Value + "') ", CommandType.Text));
                                if (duplicate == 0)
                                {
                                    DAL.ExecuteDML("DELETE FROM RECON_GROUP_PRIVILEGE_INFO_TMP WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                                    DAL.ExecuteDML("DELETE FROM RECON_GROUP_PRIVILEGE_INFO WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                                    DAL.ExecuteDML("DELETE FROM RECON_GROUP_INFORMATION_TEMP WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                                    DAL.ExecuteDML("DELETE FROM RECON_GROUP_INFORMATION WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                                    return Msg = "Duplicate Menu is not Allowed";

                                }
                                else
                                {
                                    ShowMessage += tNode.Value + ",";
                                }

                            }
                            foreach (TreeNode tNode in tv2.CheckedNodes)
                            {
                                duplicate = Convert.ToInt32(DAL.ReturnScalar(" select DBO.Recon_Checkduplicatemenu('" + GroupID + "','" + tNode.Value + "') ", CommandType.Text));
                                if (duplicate == 0)
                                {
                                    DAL.ExecuteDML("DELETE FROM RECON_GROUP_PRIVILEGE_INFO_TMP WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                                    DAL.ExecuteDML("DELETE FROM RECON_GROUP_PRIVILEGE_INFO WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                                    DAL.ExecuteDML("DELETE FROM RECON_GROUP_INFORMATION_TEMP WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                                    DAL.ExecuteDML("DELETE FROM RECON_GROUP_INFORMATION WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                                    return Msg = "Duplicate Menu is not Allowed";

                                }
                                else
                                {
                                    ShowMessage += tNode.Value + ",";
                                }
                            }
                            foreach (TreeNode tNode in tv3.CheckedNodes)
                            {

                                duplicate = Convert.ToInt32(DAL.ReturnScalar(" select DBO.Recon_Checkduplicatemenu('" + GroupID + "','" + tNode.Value + "') ", CommandType.Text));
                                if (duplicate == 0)
                                {
                                    DAL.ExecuteDML("DELETE FROM RECON_GROUP_PRIVILEGE_INFO_TMP WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                                    DAL.ExecuteDML("DELETE FROM RECON_GROUP_PRIVILEGE_INFO WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                                    DAL.ExecuteDML("DELETE FROM RECON_GROUP_INFORMATION_TEMP WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                                    DAL.ExecuteDML("DELETE FROM RECON_GROUP_INFORMATION WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                                    return Msg = "Duplicate Menu is not Allowed";

                                }
                                else
                                {
                                    ShowMessage += tNode.Value + ",";
                                }
                            }
                            string outputText = ShowMessage.Remove(ShowMessage.Length - 1, 1);
                            string duplicate1 = string.Join(",", outputText.Split(',').Distinct().ToArray());
                            string Menuselected = duplicate1.ToString();
                            DAL.ExecuteDML("INSERT INTO RECON_GROUP_INFORMATION_TEMP(GROUP_ID,GROUP_NAME,GROUP_MAILID,GROUP_DESC,GROUP_DELETEFLAG,DATEOFUPDATE,FIN_ID,MAKER_MODE,CKECKER_MODE,DIRECT_MODE,IS_SUPER_ADMIN,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS,SUPERADMIN_MAKER) VALUES ('" + GroupID + "','" + ProfileName + "','" + MailID + "', '" + ProfileDesc + "','1','" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "','" + FinId + "','" + M + "','" + C + "','" + D + "','" + IsSuperAdmin + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "','" + TypeOfUser + "')", CommandType.Text);
                            DAL.ExecuteDML("INSERT INTO RECON_GROUP_INFORMATION(GROUP_ID,GROUP_NAME,GROUP_MAILID,GROUP_DESC,GROUP_DELETEFLAG,DATEOFUPDATE,FIN_ID,MAKER_MODE,CKECKER_MODE,DIRECT_MODE,IS_SUPER_ADMIN,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS,SUPERADMIN_MAKER) VALUES ('" + GroupID + "','" + ProfileName + "','" + MailID + "', '" + ProfileDesc + "','1','" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "','" + FinId + "','" + M + "','" + C + "','" + D + "','" + IsSuperAdmin + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "','" + TypeOfUser + "')", CommandType.Text);
                            DAL.ExecuteDML("INSERT INTO RECON_GROUP_PRIVILEGE_INFO_TMP(GROUP_ID,MENU_ID,USER_MODE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + GroupID + "','" + Menuselected + "','" + D + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "')", CommandType.Text);
                            DAL.ExecuteDML("INSERT INTO RECON_GROUP_PRIVILEGE_INFO(GROUP_ID,MENU_ID,USER_MODE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + GroupID + "','" + Menuselected + "','" + D + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "')", CommandType.Text);
                            Msg = "Group Configuration Authorized";

                        }
                        //ended by Baburaj for Direct user  Accesss on 02-06-2015
                        else
                        {

                            foreach (TreeNode tNode in tv1.CheckedNodes)
                            {
                                duplicate = Convert.ToInt32(DAL.ReturnScalar(" select DBO.Recon_Checkduplicatemenu('" + GroupID + "','" + tNode.Value + "') ", CommandType.Text));
                                if (duplicate == 0)
                                {
                                    DAL.ExecuteDML("DELETE FROM RECON_GROUP_INFORMATION_TEMP WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                                    return Msg = "Duplicate Menu is not Allowed";
                                }
                                else
                                {
                                    ShowMessage += tNode.Value + ",";
                                }
                            }
                            foreach (TreeNode tNode in tv2.CheckedNodes)
                            {
                                duplicate = Convert.ToInt32(DAL.ReturnScalar(" select DBO.Recon_Checkduplicatemenu('" + GroupID + "','" + tNode.Value + "') ", CommandType.Text));
                                if (duplicate == 0)
                                {
                                    DAL.ExecuteDML("DELETE FROM RECON_GROUP_INFORMATION_TEMP WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                                    return Msg = "Duplicate Menu is not Allowed";
                                }
                                else
                                {
                                    ShowMessage += tNode.Value + ",";
                                }
                            }
                            foreach (TreeNode tNode in tv3.CheckedNodes)
                            {
                                duplicate = Convert.ToInt32(DAL.ReturnScalar(" select DBO.Recon_Checkduplicatemenu('" + GroupID + "','" + tNode.Value + "') ", CommandType.Text));
                                if (duplicate == 0)
                                {
                                    DAL.ExecuteDML("DELETE FROM RECON_GROUP_INFORMATION_TEMP WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                                    return Msg = "Duplicate Menu is not Allowed";
                                }
                                else
                                {
                                    ShowMessage += tNode.Value + ",";
                                }
                            }
                            string outputText = ShowMessage.Remove(ShowMessage.Length - 1, 1);
                            string duplicate1 = string.Join(",", outputText.Split(',').Distinct().ToArray());
                            string Menuselected = duplicate1.ToString();
                            DAL.ExecuteDML("INSERT INTO RECON_GROUP_INFORMATION_TEMP(GROUP_ID,GROUP_NAME,GROUP_MAILID,GROUP_DESC,GROUP_DELETEFLAG,DATEOFUPDATE,FIN_ID,MAKER_MODE,CKECKER_MODE,DIRECT_MODE,IS_SUPER_ADMIN,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS,SUPERADMIN_MAKER) VALUES ('" + GroupID + "','" + ProfileName + "','" + MailID + "', '" + ProfileDesc + "','1','" + System.DateTime.Now.ToString("dd-MMM-yy") + "','" + FinId + "','" + M + "','" + C + "','" + D + "','" + IsSuperAdmin + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "','" + TypeOfUser + "')", CommandType.Text);
                            DAL.ExecuteDML("DELETE FROM RECON_GROUP_PRIVILEGE_INFO_TMP where group_id='" + GroupID + "'", CommandType.Text);
                            DAL.ExecuteDML("INSERT INTO RECON_GROUP_PRIVILEGE_INFO_TMP(GROUP_ID,MENU_ID,USER_MODE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + GroupID + "','" + Menuselected + "','" + C + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "')", CommandType.Text);
                            Msg = "Group Configuration Yet to Authorize...";
                        }

                    }
                    else if (Type == "Delete")
                    {

                        if (AppRejStatus == "A")
                        {
                            DAL.ExecuteDML("UPDATE RECON_GROUP_INFORMATION_TEMP SET GROUP_DELETEFLAG ='0' ,DELETE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "',DELETE_MAKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "',SUPERADMIN_MAKER='" + TypeOfUser + "' WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                            DAL.ExecuteDML("UPDATE RECON_GROUP_INFORMATION_TEMP SET GROUP_DELETEFLAG ='0' ,DELETE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "',DELETE_MAKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "',SUPERADMIN_MAKER='" + TypeOfUser + "' WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                            DAL.ExecuteDML("UPDATE RECON_GROUP_PRIVILEGE_INFO_TMP SET DELETE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "' WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                            DAL.ExecuteDML("UPDATE RECON_GROUP_PRIVILEGE_INFO SET DELETE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "' WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                        }
                        else
                        {
                            DAL.ExecuteDML("UPDATE RECON_GROUP_INFORMATION_TEMP SET GROUP_DELETEFLAG ='0' ,DELETE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "',DELETE_MAKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "',SUPERADMIN_MAKER='" + TypeOfUser + "' WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                            DAL.ExecuteDML("UPDATE RECON_GROUP_PRIVILEGE_INFO_TMP SET DELETE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "' WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);


                            Msg = "THE GROUP INFORMATION YOU HAVE DELETED IS YET TO AUTHORIZE...!";
                        }
                    }
                    //Added by Baburaj for Direct user  Accesss on 02-06-2015
                    else if ((Type == "Update") && (AppRejStatus == "A") && (D == "D"))
                    {
                        DAL.ExecuteDML("UPDATE RECON_GROUP_INFORMATION_TEMP SET MAKER_MODE = '" + M.ToString().Trim() + "',CKECKER_MODE = '" + C.ToString().Trim() + "',DIRECT_MODE = '" + D.ToString().Trim() + "', CHECKER_ID ='" + HttpContext.Current.Session["UserName"].ToString() + "',AUTHORIZE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "', MAKER_ID = '" + HttpContext.Current.Session["UserName"].ToString() + "', GROUP_MAILID='" + MailID + "',Group_desc='" + ProfileDesc + "',STATUS='" + AppRejStatus + "',CREATED_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "',REASON_CODE='" + Reason + "',REMARKS='" + Remarks + "',SUPERADMIN_MAKER='" + TypeOfUser + "' WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                        DAL.ExecuteDML("UPDATE RECON_GROUP_INFORMATION SET MAKER_MODE = '" + M.ToString().Trim() + "',CKECKER_MODE = '" + C.ToString().Trim() + "',DIRECT_MODE = '" + D.ToString().Trim() + "', CHECKER_ID ='" + HttpContext.Current.Session["UserName"].ToString() + "',AUTHORIZE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "', MAKER_ID = '" + HttpContext.Current.Session["UserName"].ToString() + "', GROUP_MAILID='" + MailID + "',Group_desc='" + ProfileDesc + "',STATUS='" + AppRejStatus + "',CREATED_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "',REASON_CODE='" + Reason + "',REMARKS='" + Remarks + "',SUPERADMIN_MAKER='" + TypeOfUser + "' WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                        DAL.BeginTransaction();
                        DAL.ExecuteDML("DELETE FROM RECON_GROUP_PRIVILEGE_INFO_TMP WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                        DAL.ExecuteDML("DELETE FROM RECON_GROUP_PRIVILEGE_INFO WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                        DAL.CommitTransaction();
                        foreach (TreeNode tNode in tv1.CheckedNodes)
                        {
                            ShowMessage += tNode.Value + ",";
                        }
                        foreach (TreeNode tNode in tv2.CheckedNodes)
                        {
                            ShowMessage += tNode.Value + ",";
                        }
                        foreach (TreeNode tNode in tv3.CheckedNodes)
                        {

                            ShowMessage += tNode.Value + ",";
                        }
                        string outputText = ShowMessage.Remove(ShowMessage.Length - 1, 1);
                        string duplicate1 = string.Join(",", outputText.Split(',').Distinct().ToArray());
                        string Menuselected = duplicate1.ToString();
                        DAL.ExecuteDML("INSERT INTO RECON_GROUP_PRIVILEGE_INFO_TMP(GROUP_ID,MENU_ID,USER_MODE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + GroupID + "','" + Menuselected + "','" + D + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "')", CommandType.Text);
                        DAL.ExecuteDML("INSERT INTO RECON_GROUP_PRIVILEGE_INFO(GROUP_ID,MENU_ID,USER_MODE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + GroupID + "','" + Menuselected + "','" + D + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "')", CommandType.Text);
                        Msg = "THE GROUP INFORMATION HAS BEEN UPDATED...";
                        return Msg;
                    }

                     //ended by Baburaj for Direct user  Accesss on 02-06-2015

                    else
                    {
                        DAL.ExecuteDML("UPDATE RECON_GROUP_INFORMATION_TEMP SET MAKER_MODE = '" + M.ToString().Trim() + "',CKECKER_MODE = '" + C.ToString().Trim() + "',DIRECT_MODE = '" + D.ToString().Trim() + "', CHECKER_ID ='" + HttpContext.Current.Session["UserName"].ToString() + "',AUTHORIZE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "', MAKER_ID = '" + HttpContext.Current.Session["UserName"].ToString() + "', GROUP_MAILID='" + MailID + "',Group_desc='" + ProfileDesc + "',STATUS='" + AppRejStatus + "',CREATED_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "',REASON_CODE='" + Reason + "',REMARKS='" + Remarks + "',SUPERADMIN_MAKER='" + TypeOfUser + "' WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                        DAL.BeginTransaction();
                        DAL.ExecuteDML("DELETE FROM RECON_GROUP_PRIVILEGE_INFO_TMP WHERE GROUP_ID='" + GroupID + "'", CommandType.Text);
                        DAL.CommitTransaction();
                        foreach (TreeNode tNode in tv1.CheckedNodes)
                        {
                            ShowMessage += tNode.Value + ",";
                        }
                        foreach (TreeNode tNode in tv2.CheckedNodes)
                        {
                            ShowMessage += tNode.Value + ",";
                        }
                        foreach (TreeNode tNode in tv3.CheckedNodes)
                        {

                            ShowMessage += tNode.Value + ",";
                        }
                        string outputText = ShowMessage.Remove(ShowMessage.Length - 1, 1);
                        string duplicate1 = string.Join(",", outputText.Split(',').Distinct().ToArray());
                        string Menuselected = duplicate1.ToString();
                        DAL.ExecuteDML("INSERT INTO RECON_GROUP_PRIVILEGE_INFO_TMP(GROUP_ID,MENU_ID,USER_MODE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + GroupID + "','" + Menuselected + "','" + D + "','" + AppRejStatus + "','" + HttpContext.Current.Session["UserName"].ToString() + "','','" + System.DateTime.Now.ToString("dd-MMM-yy") + "','','" + Reason + "','" + Remarks + "')", CommandType.Text);
                        Msg = "THE GROUP INFORMATION YOU HAVE UPDATED IS YET TO AUTHORIZE.....";
                    }

                }
                return Msg;
            }

            catch (Exception ex)
            {
                return ex.Message.ToString();
            }
        }

        public DataTable BindProfile(string FIN_ID, DropDownList DDL)
        {
            DataTable dt = new DataTable();
            Qry = "SELECT GROUP_ID,GROUP_NAME FROM RECON_GROUP_INFORMATION WHERE FIN_ID IN(SELECT FIN_ID FROM RECON_USER_INFORMATION WHERE FIN_ID='" + FIN_ID + "')";
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Qry, CommandType.Text, dt);
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Qry, CommandType.Text, dt);
            }
            DDL.DataSource = dt;
            DDL.DataTextField = "GROUP_NAME";
            DDL.DataValueField = "GROUP_ID";
            DDL.DataBind();
            DDL.Items.Insert(0, new ListItem("--Select--", "0"));
            return dt;

        }
        //ADDED BY SUMI FOR PBT
        public void BindProfilePendingForAuth(DropDownList ddl, string FIN_ID, string TYPE)
        {
            DataTable dt = new DataTable();
            if (TYPE == "1")
                Qry = "SELECT GROUP_ID,GROUP_NAME FROM RECON_GROUP_INFORMATION_TEMP WHERE FIN_ID IN(SELECT FIN_ID FROM RECON_USER_INFORMATION WHERE FIN_ID='" + FIN_ID + "') AND MAKER_ID NOT IN('" + HttpContext.Current.Session["UserName"].ToString() + "') AND STATUS IN ('P')";
            if (TYPE == "2")
                Qry = "SELECT GROUP_ID,GROUP_NAME FROM RECON_GROUP_INFORMATION_TEMP WHERE FIN_ID IN(SELECT FIN_ID FROM RECON_USER_INFORMATION WHERE FIN_ID='" + FIN_ID + "') AND MAKER_ID NOT IN('" + HttpContext.Current.Session["UserName"].ToString() + "') AND STATUS IN ('P') AND SUPERADMIN_MAKER='NO'";
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Qry, CommandType.Text, dt);
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Qry, CommandType.Text, dt);
            }
            if (dt.Rows.Count > 0)
            {
                ddl.DataSource = dt;
                ddl.DataTextField = "GROUP_NAME";
                ddl.DataValueField = "GROUP_ID";
                ddl.DataBind();
            }
            ddl.Items.Insert(0, new ListItem("--Select--", "0"));
        }
        public void BindProfilePendingForAuth(GridView gv, string screenName)
        {
            DataTable dt = new DataTable();
            string Query = "SELECT GROUP_ID,GROUP_NAME,GROUP_MAILID,GROUP_DESC,IS_SUPER_ADMIN,(CASE STATUS WHEN 'P' THEN 'PENDING' WHEN 'A' THEN 'ATHORIZED' WHEN 'R' THEN 'REJECTED' WHEN 'D' THEN 'DIRECT' END) AS STATUS, MAKER_ID,CHECKER_ID ,CREATED_DATE ,AUTHORIZE_DATE,REASON_CODE ,REMARKS FROM RECON_GROUP_INFORMATION WHERE USER_ID NOT IN('" + HttpContext.Current.Session["UserName"].ToString() + ") AND STATUS IN ('P') AND FIN_ID IN( SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "' OR PFIN_ID ='" + HttpContext.Current.Session["FinId"].ToString() + "')";
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            gv.DataSource = dt;
            gv.DataBind();

        }
        public string ManuplateAutDecProfileConfig(string GROUP_ID, string GROUP_NAME, string IS_SUPER_ADMIN, string TYPE, string Resaon, string Remarks, string AuthMode)
        {
            string Msg = string.Empty;
            Int32 Result = 0;
            string TypeOfUser = "";
            string Qry = string.Empty;
            string Query = string.Empty;
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                if (HttpContext.Current.Session["ISSUPERADMIN"].ToString() == "YES")
                    TypeOfUser = "YES";
                if (HttpContext.Current.Session["ISSUPERADMIN"].ToString() == "NO")
                    TypeOfUser = "NO";
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                if (TYPE == "A")
                {
                    if (AuthMode == "5")
                    { Qry = "UPDATE RECON_GROUP_INFORMATION_TEMP SET GROUP_DELETEFLAG='2',STATUS='G',DELETE_AUTH_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "',DELETE_CHECKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "',SUPERADMIN_MAKER='" + TypeOfUser + "' WHERE GROUP_ID='" + GROUP_ID + "' AND IS_SUPER_ADMIN='" + IS_SUPER_ADMIN + "'"; }
                    else
                    { Qry = "UPDATE RECON_GROUP_INFORMATION_TEMP SET STATUS='A',AUTHORIZE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "',CHECKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "',SUPERADMIN_MAKER='" + TypeOfUser + "' WHERE GROUP_ID='" + GROUP_ID + "' AND IS_SUPER_ADMIN='" + IS_SUPER_ADMIN + "'"; }
                    DAL.ExecuteDML(Qry, CommandType.Text);
                    Qry = "SELECT COUNT(*) FROM RECON_GROUP_INFORMATION_TEMP  WHERE GROUP_ID='" + GROUP_ID + "' AND IS_SUPER_ADMIN='" + IS_SUPER_ADMIN + "'";
                    Result = Convert.ToInt32(DAL.ReturnScalar(Qry, CommandType.Text));
                    if (Result != 0)
                    {
                        Result = 0;
                        Qry = "SELECT COUNT(*) FROM RECON_GROUP_INFORMATION WHERE GROUP_ID='" + GROUP_ID + "' AND IS_SUPER_ADMIN='" + IS_SUPER_ADMIN + "'";
                        Result = Convert.ToInt32(DAL.ReturnScalar(Qry, CommandType.Text));
                    }
                    if ((Result == 0) && (AuthMode != "5"))
                    {
                        Qry = "INSERT INTO RECON_GROUP_INFORMATION( SELECT * FROM RECON_GROUP_INFORMATION_TEMP WHERE GROUP_ID='" + GROUP_ID + "' AND IS_SUPER_ADMIN='" + IS_SUPER_ADMIN + "')";
                        DAL.ExecuteDML(Qry, CommandType.Text);
                    }
                    else if (AuthMode == "5")
                    { }
                    else
                    {
                        Qry = "DELETE FROM RECON_GROUP_PRIVILEGE_INFO WHERE GROUP_ID='" + GROUP_ID + "'";
                        DAL.BeginTransaction();
                        DAL.ExecuteDML(Qry, CommandType.Text);
                        DAL.CommitTransaction();
                    }
                    if (AuthMode == "5")
                    { Qry = "UPDATE RECON_GROUP_PRIVILEGE_INFO_TMP SET STATUS='G',AUTHORIZE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "',CHECKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "' WHERE GROUP_ID='" + GROUP_ID + "'"; }
                    else
                    { Qry = "UPDATE RECON_GROUP_PRIVILEGE_INFO_TMP SET STATUS='A',AUTHORIZE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "',CHECKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "' WHERE GROUP_ID='" + GROUP_ID + "'"; }
                    DAL.ExecuteDML(Qry, CommandType.Text);
                    Result = 0;
                    Qry = "SELECT COUNT(*) FROM RECON_GROUP_PRIVILEGE_INFO_TMP  WHERE GROUP_ID='" + GROUP_ID + "'";
                    Result = Convert.ToInt32(DAL.ReturnScalar(Qry, CommandType.Text));
                    if ((Result != 0) && (AuthMode != "5"))
                    {
                        Qry = "INSERT INTO RECON_GROUP_PRIVILEGE_INFO (SELECT * FROM RECON_GROUP_PRIVILEGE_INFO_TMP WHERE GROUP_ID='" + GROUP_ID + "')";
                        DAL.ExecuteDML(Qry, CommandType.Text);
                        Qry = "SELECT COUNT(*) FROM RECON_GROUP_PRIVILEGE_INFO  WHERE GROUP_ID='" + GROUP_ID + "'";
                        Result = Convert.ToInt32(DAL.ReturnScalar(Qry, CommandType.Text));
                    }
                    if (Result != 0)
                        Msg = "Profile Authorized Successfully....";
                }
                if (TYPE == "R")
                {
                    if (AuthMode == "4")
                    { Qry = "UPDATE RECON_GROUP_INFORMATION_TEMP SET GROUP_DELETEFLAG = 1, STATUS='R',AUTHORIZE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "',CHECKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "',REASON_CODE='" + Resaon + "', REMARKS='" + Remarks + "',SUPERADMIN_MAKER='" + TypeOfUser + "' WHERE GROUP_ID='" + GROUP_ID + "' AND IS_SUPER_ADMIN='" + IS_SUPER_ADMIN + "'"; }
                    else
                    {
                        Qry = "UPDATE RECON_GROUP_INFORMATION_TEMP SET GROUP_DELETEFLAG = 1,DELETE_AUTH_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "',DELETE_CHECKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "',REASON_CODE='" + Resaon + "', REMARKS='" + Remarks + "',SUPERADMIN_MAKER='" + TypeOfUser + "' WHERE GROUP_ID='" + GROUP_ID + "' AND IS_SUPER_ADMIN='" + IS_SUPER_ADMIN + "'";
                    }
                    DAL.ExecuteDML(Qry, CommandType.Text);
                    Qry = "SELECT COUNT(*) FROM RECON_GROUP_INFORMATION_TEMP  WHERE GROUP_ID='" + GROUP_ID + "' AND IS_SUPER_ADMIN='" + IS_SUPER_ADMIN + "'";
                    Result = Convert.ToInt32(DAL.ReturnScalar(Qry, CommandType.Text));
                    if (Result > 0)
                        //Qry = "UPDATE RECON_GROUP_PRIVILEGE_INFO_TMP SET STATUS='R',AUTHORIZE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "',CHECKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "',REASON_CODE='" + Resaon + "', REMARKS='" + Remarks + "' WHERE GROUP_ID='" + GROUP_ID + "'";
                        Qry = "UPDATE RECON_GROUP_PRIVILEGE_INFO_TMP SET AUTHORIZE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "',CHECKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "',REASON_CODE='" + Resaon + "', REMARKS='" + Remarks + "' WHERE GROUP_ID='" + GROUP_ID + "'";
                    DAL.ExecuteDML(Qry, CommandType.Text);
                    Qry = "SELECT COUNT(*) FROM RECON_GROUP_PRIVILEGE_INFO_TMP  WHERE GROUP_ID='" + GROUP_ID + "'";
                    Result = Convert.ToInt32(DAL.ReturnScalar(Qry, CommandType.Text));
                    if (Result > 0)
                        Msg = "Profile Has been De-Authorized....";
                }
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {


                if (HttpContext.Current.Session["ISSUPERADMIN"].ToString() == "YES")
                    TypeOfUser = "YES";
                if (HttpContext.Current.Session["ISSUPERADMIN"].ToString() == "NO")
                    TypeOfUser = "NO";
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                if (TYPE == "A")
                {
                    if (AuthMode == "5")
                    { //string Query;
                        Qry = "UPDATE RECON_GROUP_INFORMATION_TEMP SET GROUP_DELETEFLAG='2',STATUS='G',DELETE_AUTH_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "',DELETE_CHECKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "',SUPERADMIN_MAKER='" + TypeOfUser + "' WHERE GROUP_ID='" + GROUP_ID + "' AND IS_SUPER_ADMIN='" + IS_SUPER_ADMIN + "'";
                        Query = "UPDATE RECON_GROUP_INFORMATION SET GROUP_DELETEFLAG='2',STATUS='G',DELETE_AUTH_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "',DELETE_CHECKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "',SUPERADMIN_MAKER='" + TypeOfUser + "' WHERE GROUP_ID='" + GROUP_ID + "' AND IS_SUPER_ADMIN='" + IS_SUPER_ADMIN + "'";
                        DAL.ExecuteDML(Qry, CommandType.Text);
                        DAL.ExecuteDML(Query, CommandType.Text);
                    }
                    else
                    {
                        Qry = "UPDATE RECON_GROUP_INFORMATION_TEMP SET STATUS='A',AUTHORIZE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "',CHECKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "',SUPERADMIN_MAKER='" + TypeOfUser + "' WHERE GROUP_ID='" + GROUP_ID + "' AND IS_SUPER_ADMIN='" + IS_SUPER_ADMIN + "'";
                        DAL.ExecuteDML(Qry, CommandType.Text);
                    }


                    Qry = "SELECT COUNT(*) FROM RECON_GROUP_INFORMATION_TEMP  WHERE GROUP_ID='" + GROUP_ID + "' AND IS_SUPER_ADMIN='" + IS_SUPER_ADMIN + "'";
                    Result = Convert.ToInt32(DAL.ReturnScalar(Qry, CommandType.Text));
                    if (Result != 0)
                    {
                        Result = 0;
                        Qry = "SELECT COUNT(*) FROM RECON_GROUP_INFORMATION WHERE GROUP_ID='" + GROUP_ID + "' AND IS_SUPER_ADMIN='" + IS_SUPER_ADMIN + "'";
                        Result = Convert.ToInt32(DAL.ReturnScalar(Qry, CommandType.Text));
                    }
                    if ((Result == 0) && (AuthMode != "5"))
                    {
                        Qry = "INSERT INTO RECON_GROUP_INFORMATION(GROUP_ID,GROUP_NAME,GROUP_MAILID,GROUP_DESC,GROUP_DELETEFLAG,DATEOFUPDATE,FIN_ID,MAKER_MODE,CKECKER_MODE,DIRECT_MODE,IS_SUPER_ADMIN,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS,SUPERADMIN_MAKER,DELETE_MAKER_ID,DELETE_DATE,DELETE_CHECKER_ID,DELETE_AUTH_DATE)SELECT GROUP_ID,GROUP_NAME,GROUP_MAILID,GROUP_DESC,GROUP_DELETEFLAG,DATEOFUPDATE,FIN_ID,MAKER_MODE,CKECKER_MODE,DIRECT_MODE,IS_SUPER_ADMIN,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS,SUPERADMIN_MAKER,DELETE_MAKER_ID,DELETE_DATE,DELETE_CHECKER_ID,DELETE_AUTH_DATE FROM RECON_GROUP_INFORMATION_TEMP WHERE GROUP_ID='" + GROUP_ID + "' AND IS_SUPER_ADMIN='" + IS_SUPER_ADMIN + "'";
                        DAL.ExecuteDML(Qry, CommandType.Text);
                    }
                    else if (AuthMode == "5")
                    { }
                    else
                    {
                        Qry = "DELETE FROM RECON_GROUP_PRIVILEGE_INFO WHERE GROUP_ID='" + GROUP_ID + "'";
                        DAL.BeginTransaction();
                        DAL.ExecuteDML(Qry, CommandType.Text);
                        DAL.CommitTransaction();
                    }
                    if (AuthMode == "5")
                    { Qry = "UPDATE RECON_GROUP_PRIVILEGE_INFO_TMP SET STATUS='G',AUTHORIZE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "',CHECKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "' WHERE GROUP_ID='" + GROUP_ID + "'"; }
                    else
                    { Qry = "UPDATE RECON_GROUP_PRIVILEGE_INFO_TMP SET STATUS='A',AUTHORIZE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "',CHECKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "' WHERE GROUP_ID='" + GROUP_ID + "'"; }
                    DAL.ExecuteDML(Qry, CommandType.Text);
                    Result = 0;
                    Qry = "SELECT COUNT(*) FROM RECON_GROUP_PRIVILEGE_INFO_TMP  WHERE GROUP_ID='" + GROUP_ID + "'";
                    Result = Convert.ToInt32(DAL.ReturnScalar(Qry, CommandType.Text));
                    if ((Result != 0) && (AuthMode != "5"))
                    {
                        Qry = "DELETE FROM RECON_GROUP_PRIVILEGE_INFO  WHERE GROUP_ID='" + GROUP_ID + "'";
                        DAL.ExecuteDML(Qry, CommandType.Text);
                        Qry = "INSERT INTO RECON_GROUP_PRIVILEGE_INFO(GROUP_ID,MENU_ID,USER_MODE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS,DELETE_DATE) SELECT GROUP_ID,MENU_ID,USER_MODE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS,DELETE_DATE FROM RECON_GROUP_PRIVILEGE_INFO_TMP WHERE GROUP_ID='" + GROUP_ID + "'";
                        DAL.ExecuteDML(Qry, CommandType.Text);
                        Qry = "SELECT COUNT(*) FROM RECON_GROUP_PRIVILEGE_INFO  WHERE GROUP_ID='" + GROUP_ID + "'";
                        Result = Convert.ToInt32(DAL.ReturnScalar(Qry, CommandType.Text));
                    }
                    if (Result != 0)
                        Msg = "Profile Authorized Successfully....";
                }
                if (TYPE == "R")
                {
                    if (AuthMode == "4")
                    { Qry = "UPDATE RECON_GROUP_INFORMATION_TEMP SET GROUP_DELETEFLAG = 1, STATUS='R',AUTHORIZE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "',CHECKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "',REASON_CODE='" + Resaon + "', REMARKS='" + Remarks + "',SUPERADMIN_MAKER='" + TypeOfUser + "' WHERE GROUP_ID='" + GROUP_ID + "' AND IS_SUPER_ADMIN='" + IS_SUPER_ADMIN + "'"; }
                    else
                    {
                        Qry = "UPDATE RECON_GROUP_INFORMATION_TEMP SET GROUP_DELETEFLAG = 1,DELETE_AUTH_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "',DELETE_CHECKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "',REASON_CODE='" + Resaon + "', REMARKS='" + Remarks + "',SUPERADMIN_MAKER='" + TypeOfUser + "' WHERE GROUP_ID='" + GROUP_ID + "' AND IS_SUPER_ADMIN='" + IS_SUPER_ADMIN + "'";
                    }
                    DAL.ExecuteDML(Qry, CommandType.Text);
                    Qry = "SELECT COUNT(*) FROM RECON_GROUP_INFORMATION_TEMP  WHERE GROUP_ID='" + GROUP_ID + "' AND IS_SUPER_ADMIN='" + IS_SUPER_ADMIN + "'";
                    Result = Convert.ToInt32(DAL.ReturnScalar(Qry, CommandType.Text));
                    if (Result > 0)
                        //Qry = "UPDATE RECON_GROUP_PRIVILEGE_INFO_TMP SET STATUS='R',AUTHORIZE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "',CHECKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "',REASON_CODE='" + Resaon + "', REMARKS='" + Remarks + "' WHERE GROUP_ID='" + GROUP_ID + "'";
                        Qry = "UPDATE RECON_GROUP_PRIVILEGE_INFO_TMP SET AUTHORIZE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yy") + "',CHECKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "',REASON_CODE='" + Resaon + "', REMARKS='" + Remarks + "' WHERE GROUP_ID='" + GROUP_ID + "'";
                    DAL.ExecuteDML(Qry, CommandType.Text);
                    Qry = "SELECT COUNT(*) FROM RECON_GROUP_PRIVILEGE_INFO_TMP  WHERE GROUP_ID='" + GROUP_ID + "'";
                    Result = Convert.ToInt32(DAL.ReturnScalar(Qry, CommandType.Text));
                    if (Result > 0)
                        Msg = "Profile Has been De-Authorized....";
                }

            }
            return Msg;

        }
        public string BindFinName(string fin_id)
        {
            DataTable dt = new DataTable();
            string Result = "";
            string Query = "SELECT FIN_NAME FROM RECON_FINANCIAL WHERE FIN_ID='" + fin_id + "'";
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Result = DAL.ReturnScalar(Query, CommandType.Text);
            }
            if (Result != "")
                return Result;
            else
                return "";
        }


    }

    public class BL_User_Details : ActivityLog
    {
        string Qry;
        EncryptDecrypt.EncryptDecrypt ed = new EncryptDecrypt.EncryptDecrypt();
        License LIC = new License();
        clsMsgBoxConfigcs msgConfig = new clsMsgBoxConfigcs();
        public BL_User_Details()
        {
            Qry = string.Empty;
        }
        //public bool IsUserNameExist(string USER_NAME)
        public bool IsUserNameExist(string USER_NAME, string finid)
        {
            int COUNT = 0;
            //Qry = "SELECT COUNT(1) FROM RECON_USER_INFORMATION_TEMP WHERE USER_NAME='" + USER_NAME + "'";
            Qry = "select count(1) from recon_user_fin where fin_id='" + finid + "' AND user_id in (select user_id from recon_user_information where user_name='" + USER_NAME + "')";
            //Qry = "SELECT COUNT(*)  FROM RECON_USER_INFORMATION a, RECON_USER_FIN b WHERE A.USER_ID=b.USER_ID AND b.FIN_ID='"+finid+"'";
            if (HttpContext.Current.Session["GENERAL_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                COUNT = Convert.ToInt32(DAL.ReturnScalar(Qry, CommandType.Text).ToString());
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                COUNT = Convert.ToInt32(DAL.ReturnScalar(Qry, CommandType.Text).ToString());
            }
            if (COUNT == 0)
            {
                return true;
            }
            return false;

        }
        private void BindTreeView(DataTable dt)
        {
            try
            {
                DataRow[] Rows = dt.Select("MENU_PID IS NULL");
                for (int i = 0; i < Rows.Length; i++)
                {
                    TreeNode root = new TreeNode(Rows[i]["MENU_NAME"].ToString(), Rows[i]["MENU_ID"].ToString());
                    root.SelectAction = TreeNodeSelectAction.Expand;
                    CreateNode(root, dt);
                    //tvMainMenu.Nodes.Add(root);
                }
            }
            catch (Exception Ex) { throw Ex; }
        }
        public void CreateNode(TreeNode node, DataTable Dt)
        {
            DataRow[] Rows = Dt.Select("MENU_PID =" + node.Value);
            if (Rows.Length == 0) { return; }
            for (int i = 0; i < Rows.Length; i++)
            {
                TreeNode Childnode = new TreeNode(Rows[i]["MENU_NAME"].ToString(), Rows[i]["MENU_ID"].ToString());
                Childnode.SelectAction = TreeNodeSelectAction.Expand;
                node.ChildNodes.Add(Childnode);
                CreateNode(Childnode, Dt);
            }
        }
        public DataTable GetUserDetailss(string UserName)
        {
            DataTable dt = new DataTable();

            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    Qry = "SELECT USER_ID,USER_NAME,LDAP_FLAG,USER_DESC,USER_MAILID,USER_GROUP,USER_SEC_QN,USER_SEC_ANS,MER_ID,BRANCH_CODE, CASE WHEN nvl(BRANCH_CODE,'0')<>'0' THEN 'Branch' WHEN NVL(MER_ID,'0')<>'0' THEN 'Merchant'  ELSE 'None' END usertype,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,STATUS,ACTIVE_STATUS FROM RECON_USER_INFORMATION_TEMP WHERE USER_NAME='" + UserName + "'";

                    //Qry = "SELECT USER_DESC,USER_MAILID,USER_GROUP,USER_SEC_QN,USER_SEC_ANS,BRANCH_CODE CASE BRANCH_CODE='B'WHEN BRANCH_CODE!=NULL FROM RECON_USER_INFORMATION WHERE USER_ID='" + UserId + "'";
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                }
            }

            catch (Exception Ex)
            {
                Write("GetUserDetails User Fields Information-Populate Menu Names:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
            return dt;
        }
        public DataSet GetMenusinUser(string UserID, string ProfileId, string UserName, string PageName)
        {
            DataSet ds = new DataSet();
            string QUERY = string.Empty;
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                QUERY = "PROC_MANIPULATE_USERMENU";
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                OracleParameter[] parm = new OracleParameter[7];
                parm[0] = new OracleParameter("S_USER_ID", UserID);
                parm[1] = new OracleParameter("S_GROUP_ID", ProfileId);
                parm[2] = new OracleParameter("S_USER_NAME", UserName);
                parm[3] = new OracleParameter("DATA_SET_FIN", OracleType.Cursor);
                parm[4] = new OracleParameter("DATA_SET_MENU", OracleType.Cursor);
                parm[5] = new OracleParameter("DATA_SET_USERMENU", OracleType.Cursor);
                parm[6] = new OracleParameter("DATA_SET_USERNONMENU", OracleType.Cursor);
                parm[3].Direction = ParameterDirection.Output;
                parm[4].Direction = ParameterDirection.Output;
                parm[5].Direction = ParameterDirection.Output;
                parm[6].Direction = ParameterDirection.Output;
                //Qry = "SELECT FIN_ID FROM RECON_USER_FIN WHERE USER_ID='" + UserID + "';SELECT MENU_ID,MENU_NAME,MENU_PID FROM RECON_MENU_INFORMATION WHERE MENU_STATUS = 'E' AND MENU_ID  IN (SELECT MENU_ID FROM RECON_GROUP_PRIVILEGE_INFO WHERE GROUP_ID='1') ORDER BY MENU_ID; SELECT MENU_ID FROM RECON_USER_PRIVILEGE_INFO WHERE USER_ID='" + UserID + "'";
                DAL.ReturnDataSet(QUERY, CommandType.StoredProcedure, ds, parm);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                QUERY = "PROC_MANIPULATE_USERMENU";
                SqlParameter[] parm = new SqlParameter[3];
                parm[0] = new SqlParameter("USER_ID", UserID);
                parm[1] = new SqlParameter("Group_ID", ProfileId);
                parm[2] = new SqlParameter("User_Name", UserName);
                //Qry = "SELECT FIN_ID FROM RECON_USER_FIN WHERE USER_ID='" + UserID + "' SELECT MENU_ID,MENU_NAME,MENU_PID FROM RECON_MENU_INFORMATION WHERE MENU_STATUS = 'E' AND MENU_ID  IN (SELECT MENU_ID FROM RECON_GROUP_PRIVILEGE_INFO WHERE GROUP_ID='" + ProfileId + "') ORDER BY MENU_ID SELECT MENU_ID FROM RECON_USER_PRIVILEGE_INFO WHERE USER_ID='" + UserID + "'";
                DAL.ReturnDataSet(QUERY, CommandType.StoredProcedure, ds, parm);
            }
            Write(PageName + "GetMenusinUser(); :-" + Qry);
            return ds;
        }
        //public DataTable BindMenusbyGroup(string ProfileId, string PageName, string Mode)
        //{
        //    DataTable dt = new DataTable();
        //    string Query = string.Empty;
        //    if (HttpContext.Current.Session["General_DB"].ToString() == "1")
        //    {
        //        OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
        //        if (Mode != "")
        //        { Query = "SELECT A.MENU_ID, A.MENU_NAME,A.MENU_PID,B.USER_MODE FROM RECON_MENU_INFORMATION A INNER JOIN RECON_GROUP_PRIVILEGE_INFO B ON A.MENU_ID=B.MENU_ID WHERE B.GROUP_ID='" + ProfileId + "' AND B.USER_MODE ='" + Mode + "'  ORDER BY A.MENU_ID"; }
        //        else
        //        { Query = "SELECT A.MENU_ID, A.MENU_NAME,A.MENU_PID,B.USER_MODE FROM RECON_MENU_INFORMATION A INNER JOIN RECON_GROUP_PRIVILEGE_INFO B ON A.MENU_ID=B.MENU_ID WHERE B.GROUP_ID='" + ProfileId + "' ORDER BY A.MENU_ID"; }

        //        DAL.ReturnDataTable(Query, CommandType.Text, dt);
        //    }
        //    else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
        //    {
        //        SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
        //        if (Mode != "")
        //        { Query = "SELECT A.MENU_ID, A.MENU_NAME,A.MENU_PID,B.USER_MODE FROM RECON_MENU_INFORMATION A INNER JOIN RECON_GROUP_PRIVILEGE_INFO B ON A.MENU_ID=B.MENU_ID WHERE B.GROUP_ID='" + ProfileId + "' AND B.USER_MODE ='" + Mode + "'  ORDER BY A.MENU_ID"; }
        //        else
        //        { Query = "SELECT A.MENU_ID, A.MENU_NAME,A.MENU_PID,B.USER_MODE FROM RECON_MENU_INFORMATION A INNER JOIN RECON_GROUP_PRIVILEGE_INFO B ON A.MENU_ID=B.MENU_ID WHERE B.GROUP_ID='" + ProfileId + "' ORDER BY A.MENU_ID"; }

        //        DAL.ReturnDataTable(Query, CommandType.Text, dt);
        //    }
        //    Write(PageName + "BindMenusbyGroup(); :-" + Qry);
        //    return dt;
        //}

        public DataTable BindMenusbyGroup(string ProfileId, string PageName, string Mode)
        {
            DataTable dt = new DataTable();
            string Query = string.Empty;
            string MenuID = string.Empty;
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                MenuID = DAL.ReturnScalar("Select MENU_ID FROM RECON_GROUP_PRIVILEGE_INFO WHERE GROUP_ID='" + ProfileId + "'", CommandType.Text);
                if (Mode != "")
                { Query = "SELECT A.MENU_ID, A.MENU_NAME,A.MENU_PID,B.USER_MODE FROM RECON_MENU_INFORMATION A INNER JOIN RECON_GROUP_PRIVILEGE_INFO B ON A.MENU_ID IN (" + MenuID + ") WHERE B.GROUP_ID='" + ProfileId + "' AND B.USER_MODE ='" + Mode + "'  ORDER BY A.MENU_ID"; }
                else
                { Query = "SELECT A.MENU_ID, A.MENU_NAME,A.MENU_PID,B.USER_MODE FROM RECON_MENU_INFORMATION A INNER JOIN RECON_GROUP_PRIVILEGE_INFO B ON A.MENU_ID IN (" + MenuID + ") WHERE B.GROUP_ID='" + ProfileId + "' ORDER BY A.MENU_ID"; }

                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                MenuID = DAL.ReturnScalar("Select MENU_ID FROM RECON_GROUP_PRIVILEGE_INFO WHERE GROUP_ID='" + ProfileId + "'", CommandType.Text);
                if (Mode != "")
                {
                    Query = "SELECT A.MENU_ID, A.MENU_NAME,A.MENU_PID,B.USER_MODE FROM RECON_MENU_INFORMATION A INNER JOIN RECON_GROUP_PRIVILEGE_INFO B ON A.MENU_ID IN (" + MenuID + ") WHERE B.GROUP_ID='" + ProfileId + "' AND B.USER_MODE ='" + Mode + "'  ORDER BY A.MENU_ID; ";
                }
                else
                {
                    Query = "SELECT A.MENU_ID, A.MENU_NAME,A.MENU_PID,B.USER_MODE FROM RECON_MENU_INFORMATION A INNER JOIN RECON_GROUP_PRIVILEGE_INFO B ON A.MENU_ID IN (" + MenuID + ") WHERE B.GROUP_ID='" + ProfileId + "' ORDER BY A.MENU_ID";
                }
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            Write(PageName + "BindMenusbyGroup(); :-" + Qry);
            return dt;
        }
        public DataTable BindUnselectMenu(string ProfileId, string PageName)
        {
            DataTable dt = new DataTable();
            string Query = string.Empty;
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                // Query = "SELECT A.MENU_ID, A.MENU_NAME,A.MENU_PID,B.USER_MODE FROM RECON_MENU_INFORMATION A INNER JOIN RECON_GROUP_PRIVILEGE_INFO B ON A.MENU_ID=B.MENU_ID WHERE B.GROUP_ID='" + ProfileId + "'  ORDER BY A.MENU_ID";
                //DAL.ReturnDataTable("SELECT MENU_ID, MENU_NAME,MENU_PID FROM RECON_MENU_INFORMATION WHERE MENU_STATUS = 'E' AND MENU_ID  IN (SELECT MENU_ID FROM RECON_GROUP_PRIVILEGE_INFO WHERE GROUP_ID='" + ProfileId + "') ORDER BY MENU_ID", CommandType.Text, dt);
                DAL.ReturnDataTable("SELECT MENU_ID, MENU_NAME,MENU_PID FROM RECON_MENU_INFORMATION WHERE MENU_STATUS = 'E' AND MENU_ID NOT IN (SELECT MENU_ID FROM RECON_GROUP_PRIVILEGE_INFO WHERE GROUP_ID='" + ProfileId + "') ORDER BY MENU_ID", CommandType.Text, dt);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                //DAL.ReturnDataTable("SELECT MENU_ID, MENU_NAME,MENU_PID FROM RECON_MENU_INFORMATION WHERE MENU_STATUS = 'E' AND MENU_ID  IN (SELECT MENU_ID FROM RECON_GROUP_PRIVILEGE_INFO WHERE GROUP_ID='" + ProfileId + "') ORDER BY MENU_ID", CommandType.Text, dt);
                DAL.ReturnDataTable("SELECT MENU_ID, MENU_NAME,MENU_PID FROM RECON_MENU_INFORMATION WHERE MENU_STATUS = 'E' AND MENU_ID NOT IN (SELECT MENU_ID FROM RECON_GROUP_PRIVILEGE_INFO WHERE GROUP_ID='" + ProfileId + "') ORDER BY MENU_ID", CommandType.Text, dt);
            }
            Write(PageName + "BindMenusbyGroup(); :-" + Qry);
            return dt;
        }


        //public bool IsUserNameExist(string USER_NAME, string finid)
        //{
        //    int COUNT = 0;
        //    //Qry = "SELECT COUNT(1) FROM RECON_USER_INFORMATION_TEMP WHERE USER_NAME='" + USER_NAME + "'";
        //    Qry = "select count(1) from recon_user_fin where fin_id='" + finid + "' AND user_id in (select user_id from recon_user_information where user_name='" + USER_NAME + "')";
        //    //Qry = "SELECT COUNT(*)  FROM RECON_USER_INFORMATION a, RECON_USER_FIN b WHERE A.USER_ID=b.USER_ID AND b.FIN_ID='"+finid+"'";
        //    if (HttpContext.Current.Session["GENERAL_DB"].ToString() == "1")
        //    {
        //        OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
        //        COUNT = Convert.ToInt32(DAL.ReturnScalar(Qry, CommandType.Text).ToString());
        //    }
        //    else
        //    {
        //        SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
        //        COUNT = Convert.ToInt32(DAL.ReturnScalar(Qry, CommandType.Text).ToString());
        //    }
        //    if (COUNT == 0)
        //    {
        //        return true;
        //    }
        //    return false;

        //}
        public string CheckLicenseMaxUser(string FinId, string PageName)
        {
            string Query = string.Empty;

            //----------------------------------Checking con current user login status----------------------------------------------------------
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                if (File.Exists(HttpContext.Current.Request.PhysicalApplicationPath + "\\License.lic") == false)
                {

                    Write(PageName + ":-License File Not Found...");
                    return msgConfig.GetXMLValues("LIC_MSG_1");
                }

                string keyDataValue = LIC.readLicenseFile(HttpContext.Current.Request.PhysicalApplicationPath + "\\License.lic");
                if (keyDataValue == "")
                {
                    Write(PageName + ":- License File Key Datas Not Found...");
                    return msgConfig.GetXMLValues("LIC_MSG_2");
                }
                string licenseKey = LIC.getKeyValue(keyDataValue, "[LICENSE_KEY]", "LicenseKey");
                if (LIC.getKeyValue(keyDataValue, "[INST_" + FinId + "]", "NOOFUSERS") == "")
                {
                    Write(PageName + ":- License file No of user access details is missing...");
                    return msgConfig.GetXMLValues("LIC_MSG_6");
                }

                else
                {
                    string No_User_access = LIC.getKeyValue(keyDataValue, "[INST_" + FinId + "]", "NOOFUSERS");
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    Query = "SELECT COUNT(1) FROM RECON_USER_INFORMATION WHERE USER_DELETEFLAG='1'";
                    if (int.Parse(No_User_access) <= int.Parse(DAL.ReturnScalar(Query, CommandType.Text)))
                    {
                        Write(PageName + ":-User creation exceeds the limit for this institution. ....!");
                        return msgConfig.GetXMLValues("LIC_MSG_8");
                    }
                }

            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                if (File.Exists(HttpContext.Current.Request.PhysicalApplicationPath + "\\License.lic") == false)
                {

                    Write(PageName + ":-License File Not Found...");
                    return msgConfig.GetXMLValues("LIC_MSG_1");
                }

                string keyDataValue = LIC.readLicenseFile(HttpContext.Current.Request.PhysicalApplicationPath + "\\License.lic");
                if (keyDataValue == "")
                {
                    Write(PageName + ":- License File Key Datas Not Found...");
                    return msgConfig.GetXMLValues("LIC_MSG_2");
                }
                string licenseKey = LIC.getKeyValue(keyDataValue, "[LICENSE_KEY]", "LicenseKey");
                if (LIC.getKeyValue(keyDataValue, "[INST_" + FinId + "]", "NOOFUSERS") == "")
                {
                    Write(PageName + ":- License file No of user access details is missing...");
                    return msgConfig.GetXMLValues("LIC_MSG_6");
                }

                else
                {
                    string No_User_access = LIC.getKeyValue(keyDataValue, "[INST_" + FinId + "]", "NOOFUSERS");
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    Query = "SELECT COUNT(1) FROM RECON_USER_INFORMATION WHERE USER_DELETEFLAG='1'";
                    if (int.Parse(No_User_access) <= int.Parse(DAL.ReturnScalar(Query, CommandType.Text)))
                    {
                        Write(PageName + ":-User creation exceeds the limit for this institution. ....!");
                        return msgConfig.GetXMLValues("LIC_MSG_8");
                    }
                }
            }
            ///--------------------------------------------------------------------------------------------
            return "";

        }
        public bool CheckUser(string UserName, string fid, string ScreenName)
        {
            Write(ScreenName + ":- CheckProfile() Start...");
            //string Qry = string.Empty;
            int COUNT1 = 0;

            Qry = "SELECT count(1) FROM RECON_USER_INFORMATION A, RECON_USER_FIN B WHERE A.USER_ID=B.USER_ID AND  A.USER_NAME='" + UserName.ToUpper() + "' and  B.FIN_ID='" + fid + "'";


            if (HttpContext.Current.Session["GENERAL_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                COUNT1 = Convert.ToInt32(DAL.ReturnScalar(Qry, CommandType.Text).ToString());

            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                COUNT1 = Convert.ToInt32(DAL.ReturnScalar(Qry, CommandType.Text).ToString());
            }
            if (COUNT1 == 0)
            {
                return true;
            }
            return false;
        }
        public DataTable BindProfile(string USERNAME, DropDownList ddl)
        {
            DataTable dt = new DataTable();
            Qry = "SELECT GROUP_NAME,GROUP_ID FROM RECON_GROUP_INFORMATION WHERE FIN_ID='" + USERNAME + "'";
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Qry, CommandType.Text, dt);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Qry, CommandType.Text, dt);
            }
            ddl.DataSource = dt;
            ddl.DataTextField = "GROUP_NAME";
            ddl.DataValueField = "GROUP_ID";
            ddl.DataBind();
            return dt;
        }
        public string MaxOfUserId(string ScreenName)
        {
            Write(ScreenName + ":- MaxOfUserId() Start...");
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                //Qry = "SELECT NVL(MAX(USER_ID)+1,1) FROM RECON_USER_INFORMATION";
                Qry = "SELECT RECON_USERID_SEQ.NEXTVAL FROM DUAL";
                return DAL.ReturnScalar(Qry, CommandType.Text);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Qry = "SELECT ISNULL(MAX(USER_ID)+1,1) FROM RECON_USER_INFORMATION_TEMP";
                return DAL.ReturnScalar(Qry, CommandType.Text);
            }
            Write(ScreenName + " MaxOfUserId(Query) -->" + Qry.ToString());
            Write(ScreenName + ":- MaxOfUserId() End...");
            return Qry;
        }
        public bool CheckedAuthrisedinfo(string UserId)
        {
            string Query = string.Empty;
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "SELECT COUNT(1) FROM RECON_USER_INFORMATION_TEMP WHERE USER_ID='" + UserId + "' AND STATUS='A' ";
                if (DAL.ReturnScalar(Query, CommandType.Text) == "0")
                {
                    return false;
                }
                else
                {


                    return true;

                }
            }

            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "SELECT COUNT(1) FROM RECON_USER_INFORMATION_TEMP WHERE USER_ID='" + UserId + "' AND STATUS='A' ";
                if (DAL.ReturnScalar(Query, CommandType.Text) == "0")
                {
                    return false;
                }
                else
                {


                    return true;

                }

            }
        }
        public string ManipulateUserConfig(string ScreenName, string ProfileName, string UserID, string UserName, string Password, string MailID, CheckBoxList cblZone, CheckBoxList cblDistricts, CheckBoxList cblBranch, string UserDesc, string SecquesID, string SecqusAns, string FinId, string Type, TreeView tv, TreeView tv1, TreeView tv3, DropDownList lstFinancial, string Branch_ID, string MER_ID, string status, string MAKER_ID, string CHECKER_ID, string CREATED_DATE, string AUTHORIZE_DATE, string UserMode, string REASON_CODE, string Remarks, string Mode, string LDAPFLAG, string Active_Status, string DEVICE_ID)
        {
            string Msg = string.Empty;
            EncryptDecrypt.EncryptDecrypt ende = new EncryptDecrypt.EncryptDecrypt();
            Random random = new Random();
            string val = random.Next(1000, 9999).ToString();

            try
            {

                string selected = "";
                int number = 0;
                string newList = "";
                string Zone = "";
                string Districts = "";
                string Branch = "";
                selected = cblZone.Items.Cast<ListItem>().Where(li => li.Selected).
                    Aggregate(selected, (current, item) => current + (item.Value + ','));
                selected = selected.TrimEnd(',');
                string list = selected.ToString();
                foreach (string item in list.Split(new char[] { ',' }))
                {
                    if (number > 0)
                    {
                        newList = newList + "," + "'" + item + "'";
                    }
                    else
                    {
                        newList = "'" + item + "'";
                    }
                    number++;
                }
                Zone = selected;





                selected = "";
                number = 0;
                newList = "";
                selected = cblDistricts.Items.Cast<ListItem>().Where(li => li.Selected).
                    Aggregate(selected, (current, item) => current + (item.Value + ','));
                selected = selected.TrimEnd(',');
                list = selected.ToString();
                foreach (string item in list.Split(new char[] { ',' }))
                {
                    if (number > 0)
                    {
                        newList = newList + "," + "'" + item + "'";
                    }
                    else
                    {
                        newList = "'" + item + "'";
                    }
                    number++;
                }
                Districts = selected;




                selected = "";
                number = 0;
                newList = "";
                selected = cblBranch.Items.Cast<ListItem>().Where(li => li.Selected).
                    Aggregate(selected, (current, item) => current + (item.Value + ','));
                selected = selected.TrimEnd(',');
                list = selected.ToString();
                foreach (string item in list.Split(new char[] { ',' }))
                {
                    if (number > 0)
                    {
                        newList = newList + "," + "'" + item + "'";
                    }
                    else
                    {
                        newList = "'" + item + "'";
                    }
                    number++;
                }
                Branch = selected;





                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    if ((Type == "Insert") && (UserMode == "M") && ((status == "P") || (status == "D")))
                    {
                        Write(ScreenName + "Calling ManipulateUserConfig() Start");
                        if (Branch_ID == "" && MER_ID != "")
                            Qry = "INSERT INTO RECON_USER_INFORMATION_TEMP (USER_ID,USER_NAME,USER_PWD,USER_DESC,USER_DATETIME,USER_DELETEFLAG,USER_MAILID,USER_LOGINSTATUS,USER_PWD_EXPIRY,USER_GROUP,BRANCH_CODE,SESSION_ID,FIRST_LOGIN_FLAG,USER_DATA,USER_LOGIN_RETRY,USER_SEC_QN,USER_SEC_ANS,MER_ID,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS,LDAP_FLAG,ACTIVE_STATUS,DEVICE_ID)VALUES ('" + UserID + "','" + UserName + "','" + ende.SHA512(Password + val) + "','" + UserDesc + "','" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "','1','" + MailID + "',0, sysdate+(select nvl(pwd_renewal,0) from RECON_GENERAL_CONFIG),'" + ProfileName + "','','','Y','" + ende.EncryptText(UserID + "sTaRrEcOn" + Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy")) + "','0','" + ende.EncryptText(SecquesID) + "','" + ende.EncryptText(SecqusAns) + "','" + MER_ID + "','" + status + "','" + MAKER_ID + "','" + string.Empty + "',SYSDATE,'" + string.Empty + "','" + REASON_CODE + "','" + Remarks + "','" + LDAPFLAG + "','" + Active_Status + "','" + DEVICE_ID + "' )";
                        if (Branch_ID != "" && MER_ID == "")
                            Qry = "INSERT INTO RECON_USER_INFORMATION_TEMP (USER_ID,USER_NAME,USER_PWD,USER_DESC,USER_DATETIME,USER_DELETEFLAG,USER_MAILID,USER_LOGINSTATUS,USER_PWD_EXPIRY,USER_GROUP,BRANCH_CODE,SESSION_ID,FIRST_LOGIN_FLAG,USER_DATA,USER_LOGIN_RETRY,USER_SEC_QN,USER_SEC_ANS,MER_ID,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS,LDAP_FLAG,ACTIVE_STATUS,DEVICE_ID)VALUES ('" + UserID + "','" + UserName + "','" + ende.SHA512(Password + val) + "','" + UserDesc + "','" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "','1','" + MailID + "',0, sysdate+(select nvl(pwd_renewal,0) from RECON_GENERAL_CONFIG),'" + ProfileName + "','" + Branch_ID + "','','Y','" + ende.EncryptText(UserID + "sTaRrEcOn" + Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy")) + "','0','" + ende.EncryptText(SecquesID) + "','" + ende.EncryptText(SecqusAns) + "','" + MER_ID + "','" + status + "','" + MAKER_ID + "','" + string.Empty + "',SYSDATE,'" + string.Empty + "','" + REASON_CODE + "','" + Remarks + "','" + LDAPFLAG + "','" + Active_Status + "','" + DEVICE_ID + "' )";
                        else
                            Qry = "INSERT INTO RECON_USER_INFORMATION_TEMP (USER_ID,USER_NAME,USER_PWD,USER_DESC,USER_DATETIME,USER_DELETEFLAG,USER_MAILID,USER_LOGINSTATUS,USER_PWD_EXPIRY,USER_GROUP,BRANCH_CODE,SESSION_ID,FIRST_LOGIN_FLAG,USER_DATA,USER_LOGIN_RETRY,USER_SEC_QN,USER_SEC_ANS,MER_ID,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS,LDAP_FLAG,ACTIVE_STATUS,DEVICE_ID)VALUES ('" + UserID + "','" + UserName + "','" + ende.SHA512(Password + val) + "','" + UserDesc + "','" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "','1','" + MailID + "',0, sysdate+(select nvl(pwd_renewal,0) from RECON_GENERAL_CONFIG),'" + ProfileName + "','" + Branch_ID + "','','Y','" + ende.EncryptText(UserID + "sTaRrEcOn" + Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy")) + "','0','" + ende.EncryptText(SecquesID) + "','" + ende.EncryptText(SecqusAns) + "','" + MER_ID + "','" + status + "','" + MAKER_ID + "','" + string.Empty + "',SYSDATE,'" + string.Empty + "','" + REASON_CODE + "','" + Remarks + "','" + LDAPFLAG + "','" + Active_Status + "','" + DEVICE_ID + "' )";
                        Write(ScreenName + "Calling ManipulateUserConfig()" + Qry);
                        DAL.ExecuteDML(Qry, CommandType.Text);

                        Qry = "INSERT INTO RECON_USER_PWD VALUES ('" + UserID + "','" + ende.SHA512(Password + val) + "',SYSDATE)";
                        Write(ScreenName + "Calling ManipulateUserConfig()" + Qry);
                        DAL.ExecuteDML(Qry, CommandType.Text);
                        foreach (ListItem lst in lstFinancial.Items)
                        {
                            if (lst.Selected == true)
                            {
                                Qry = "DELETE FROM  RECON_USER_FIN WHERE FIN_ID='" + lst.Value.ToString() + "' AND USER_ID ='" + UserID.ToString() + "'";
                                DAL.ExecuteDML(Qry, CommandType.Text);
                                Qry = "INSERT INTO RECON_USER_FIN(FIN_ID,USER_ID) VALUES('" + lst.Value.ToString() + "','" + UserID.ToString() + "')";
                                Write(ScreenName + "Calling ManipulateUserConfig()" + Qry);
                                DAL.ExecuteDML(Qry, CommandType.Text);
                            }
                        }
                        Write(ScreenName + "Calling ManipulateUserConfig() End");
                        Msg = "User has been Created and waiting for Authorization...!";
                    }
                    else if ((Type == "Insert") && ((UserMode == "C")) && ((status == "A") || (status == "P") || (status == "D") || (status == "G")))
                    {
                        if (status == "G") { Qry = "UPDATE RECON_USER_INFORMATION_TEMP SET STATUS='" + status + "',DELETE_CHECKER_ID='" + CHECKER_ID + "',DELETE_AUTH_DATE=SYSDATE,REASON_CODE='" + REASON_CODE + "' ,REMARKS='" + Remarks + "',DEVICE_ID='" + DEVICE_ID + "' WHERE USER_ID='" + UserID + "'"; }
                        else { Qry = "UPDATE RECON_USER_INFORMATION_TEMP SET STATUS='" + status + "',CHECKER_ID='" + CHECKER_ID + "',AUTHORIZE_DATE=SYSDATE,REASON_CODE='" + REASON_CODE + "' ,REMARKS='" + Remarks + "',DEVICE_ID='" + DEVICE_ID + "' WHERE USER_ID='" + UserID + "'"; }
                        DAL.ExecuteDML(Qry, CommandType.Text);

                        if ((UserMode == "C" || UserMode == "D") && (status == "G" || status == "A" || status == "D"))
                        {
                            foreach (ListItem lst in lstFinancial.Items)
                            {
                                if (lst.Selected == true)
                                {
                                    Qry = "DELETE FROM  RECON_USER_FIN WHERE FIN_ID='" + lst.Value.ToString() + "' AND USER_ID ='" + UserID.ToString() + "'";
                                    DAL.ExecuteDML(Qry, CommandType.Text);
                                    Qry = "INSERT INTO RECON_USER_FIN(FIN_ID,USER_ID) VALUES('" + lst.Value.ToString() + "','" + UserID.ToString() + "')";
                                    Write(ScreenName + "Calling ManipulateUserConfig()" + Qry);
                                    DAL.ExecuteDML(Qry, CommandType.Text);
                                }
                            }
                            Qry = "DELETE FROM RECON_USER_INFORMATION WHERE USER_ID='" + UserID + "'";
                            DAL.ExecuteDML(Qry, CommandType.Text);
                            Qry = "INSERT INTO RECON_USER_INFORMATION SELECT * FROM RECON_USER_INFORMATION_TEMP WHERE USER_ID='" + UserID + "'";
                            DAL.ExecuteDML(Qry, CommandType.Text);
                        }
                        Write(ScreenName + "Calling ManipulateUserConfig() Start");
                        if ((status == "A") || (status == "G"))
                            Msg = "User has been Authorized...!";
                        else
                            Msg = "User has been De-Authorized...!";
                    }
                    else if ((Type == "Insert") && ((UserMode == "D")) && ((status == "A") || (status == "P") || (status == "D") || (status == "G")))
                    {
                        Qry = "INSERT INTO RECON_PWD_HASHED (FIN_ID,USER_ID,USER_NAME,USER_PWD,USER_DELETEFLAG,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS,LDAP_FLAG,ACTIVE_STATUS) values ('" + FinId + "','" + UserID + "','" + UserName + "','" + ende.SHA512(Password + val) + "','1','" + status + "','" + MAKER_ID + "','" + string.Empty + "',SYSDATE,'" + string.Empty + "','" + REASON_CODE + "','" + Remarks + "','" + LDAPFLAG + "','" + Active_Status + "')";
                        DAL.ExecuteDML(Qry, CommandType.Text);

                        Qry = "INSERT INTO RECON_USER_INFORMATION_TEMP (USER_ID,USER_NAME,USER_PWD,USER_DESC,USER_DATETIME,USER_DELETEFLAG,USER_MAILID,USER_LOGINSTATUS,USER_PWD_EXPIRY,USER_GROUP,BRANCH_CODE,SESSION_ID,FIRST_LOGIN_FLAG,USER_DATA,USER_LOGIN_RETRY,USER_SEC_QN,USER_SEC_ANS,MER_ID,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS,LDAP_FLAG,ACTIVE_STATUS,DEVICE_ID)VALUES ('" + UserID + "','" + UserName + "','" + ende.SHA512(Password + val) + "','" + UserDesc + "','" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "','1','" + MailID + "','0',  sysdate+(select nvl(pwd_renewal,0) from RECON_GENERAL_CONFIG) ,'" + ProfileName + "',NULL,NULL,'Y','" + ende.EncryptText(UserID + "sTaRrEcOn" + Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy")) + "','0','" + ende.EncryptText(SecquesID) + "','" + ende.EncryptText(SecqusAns) + "','" + MER_ID + "','" + status + "','" + MAKER_ID + "','" + MAKER_ID + "',SYSDATE,SYSDATE,'" + REASON_CODE + "','" + Remarks + "','" + LDAPFLAG + "','" + Active_Status + "','" + DEVICE_ID + "')";
                        DAL.ExecuteDML(Qry, CommandType.Text);
                        Qry = "INSERT INTO RECON_USER_INFORMATION (USER_ID,USER_NAME,USER_PWD,USER_DESC,USER_DATETIME,USER_DELETEFLAG,USER_MAILID,USER_LOGINSTATUS,USER_PWD_EXPIRY,USER_GROUP,BRANCH_CODE,SESSION_ID,FIRST_LOGIN_FLAG,USER_DATA,USER_LOGIN_RETRY,USER_SEC_QN,USER_SEC_ANS,MER_ID,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS,LDAP_FLAG,ACTIVE_STATUS,DEVICE_ID)VALUES ('" + UserID + "','" + UserName + "','" + ende.SHA512(Password + val) + "','" + UserDesc + "','" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "','1','" + MailID + "','0',  sysdate+(select nvl(pwd_renewal,0) from RECON_GENERAL_CONFIG) ,'" + ProfileName + "',NULL,NULL,'Y','" + ende.EncryptText(UserID + "sTaRrEcOn" + Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy")) + "','0','" + ende.EncryptText(SecquesID) + "','" + ende.EncryptText(SecqusAns) + "','" + MER_ID + "','" + status + "','" + MAKER_ID + "','" + MAKER_ID + "',SYSDATE,SYSDATE,'" + REASON_CODE + "','" + Remarks + "','" + LDAPFLAG + "','" + Active_Status + "','" + DEVICE_ID + "')";
                        DAL.ExecuteDML(Qry, CommandType.Text);

                        Qry = "INSERT INTO RECON_USER_PWD VALUES ('" + UserID + "','" + ende.SHA512(Password + val) + "','" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "')";
                        Write(ScreenName + "Calling ManipulateUserConfig()" + Qry);
                        DAL.ExecuteDML(Qry, CommandType.Text);

                        Qry = "INSERT INTO RECON_PWD_SALT (USER_ID,USER_NAME,SALT_VALUE) VALUES ('" + UserID + "','" + UserName + "','" + val + "')";
                        DAL.ExecuteDML(Qry, CommandType.Text);

                        foreach (ListItem lst in lstFinancial.Items)
                        {
                            if (lst.Selected == true)
                            {
                                Qry = "DELETE FROM  RECON_USER_FIN WHERE FIN_ID='" + lst.Value.ToString() + "' AND USER_ID ='" + UserID.ToString() + "'";
                                DAL.ExecuteDML(Qry, CommandType.Text);
                                Qry = "INSERT INTO RECON_USER_FIN(FIN_ID,USER_ID) VALUES('" + lst.Value.ToString() + "','" + UserID.ToString() + "')";
                                Write(ScreenName + "Calling ManipulateUserConfig()" + Qry);
                                DAL.ExecuteDML(Qry, CommandType.Text);
                            }
                        }


                        Qry = "INSERT INTO RECON_USER_BRANCH_DETAILS VALUES ('" + FinId + "','" + UserName + "','" + UserID + "','" + ProfileName + "','" + Zone + "','" + Districts + "','" + Branch + "')";
                        Write(ScreenName + "Calling ManipulateUserConfig()" + Qry);
                        DAL.ExecuteDML(Qry, CommandType.Text);
                        Write(ScreenName + "Calling ManipulateUserConfig() End");

                        Msg = "User has been Created Sucessfully...!";
                    }


                    else if (Type == "Delete")
                    {
                        if (UserMode == "M" || UserMode == "D")
                        {
                            Write(ScreenName + "Calling ManipulateUserConfig() Start");
                            if (UserMode == "M")
                            {
                                Qry = "UPDATE RECON_USER_INFORMATION_TEMP SET USER_DELETEFLAG = 0, STATUS='" + status + "', DELETE_MAKER_ID='" + MAKER_ID + "',DELETE_CHECKER_ID='" + string.Empty + "',DELETE_DATE=SYSDATE,DELETE_AUTH_DATE='" + string.Empty + "',REASON_CODE='" + REASON_CODE + "',REMARKS='" + Remarks + "' WHERE User_Id='" + UserID + "'";

                                Write(ScreenName + "Calling ManipulateUserConfig()" + Qry);
                                DAL.ExecuteDML(Qry, CommandType.Text);
                                Write(ScreenName + "Calling ManipulateUserConfig() End");
                                Msg = "User has been deleted and waiting for Authorization...!";
                            }
                            if (UserMode == "D")
                            {
                                Qry = "DELETE FROM RECON_USER_INFORMATION WHERE User_Id='" + UserID + "'";
                                DAL.ExecuteDML(Qry, CommandType.Text);
                                Qry = "DELETE FROM recon_user_branch_details WHERE USER_ID='" + UserID + "'";
                                DAL.ExecuteDML(Qry, CommandType.Text);
                                Qry = "UPDATE RECON_USER_INFORMATION_TEMP SET USER_DELETEFLAG = 0, STATUS='" + status + "', DELETE_MAKER_ID='" + MAKER_ID + "',DELETE_CHECKER_ID='" + CHECKER_ID + "',DELETE_DATE=SYSDATE,DELETE_AUTH_DATE=SYSDATE,REASON_CODE='" + REASON_CODE + "',REMARKS='" + Remarks + "' WHERE User_Id='" + UserID + "'";
                                Write(ScreenName + "Calling ManipulateUserConfig()" + Qry);
                                DAL.ExecuteDML(Qry, CommandType.Text);
                                Write(ScreenName + "Calling ManipulateUserConfig() End");
                                Msg = "User has been deleted and  AuthoriZed..!";
                            }


                        }
                        else
                        {
                            Write(ScreenName + "Calling ManipulateUserConfig() Start");
                            //Qry = "UPDATE RECON_USER_INFORMATION_TEMP SET USER_DELETEFLAG ='0',STATUS='" + status + "',MAKER_ID='" + string.Empty + "',CHECKER_ID='" + CHECKER_ID + "',CREATED_DATE='" + string.Empty + "',AUTHORIZE_DATE=SYSDATE,REASON_CODE='" + REASON_CODE + "',REMARKS='" + Remarks + "' WHERE User_Id='" + UserID + "'";
                            Qry = "UPDATE RECON_USER_INFORMATION_TEMP SET USER_DELETEFLAG ='0',DELETE_MAKER_ID='" + string.Empty + "',DELETE_CHECKER_ID='" + CHECKER_ID + "',DELETE_DATE='" + string.Empty + "',DELETE_AUTH_DATE=SYSDATE,REASON_CODE='" + REASON_CODE + "',REMARKS='" + Remarks + "' WHERE User_Id='" + UserID + "'";
                            Write(ScreenName + "Calling ManipulateUserConfig()" + Qry);
                            DAL.ExecuteDML(Qry, CommandType.Text);
                            Qry = "UPDATE RECON_USER_INFORMATION  WHERE User_Id='" + UserID + "'";
                            Write(ScreenName + "Calling ManipulateUserConfig()" + Qry);
                            DAL.ExecuteDML(Qry, CommandType.Text);
                            Write(ScreenName + "Calling ManipulateUserConfig() End");
                            if (status == "A")
                                Msg = "Selected User Information Deleted has been Authorized Successfully...!";
                            else
                                Msg = "Selected User Information has been De-Authorized...!";
                        }
                    }
                    else
                    {
                        Write(ScreenName + "Calling ManipulateUserConfig() Start");
                        if (UserMode == "M")
                        {
                            if (status == "P" || status == "D")
                            {

                                if (Branch_ID != "")
                                    Qry = "UPDATE RECON_USER_INFORMATION_TEMP SET USER_GROUP = '" + ProfileName + "', USER_MAILID='" + MailID + "',USER_DESC='" + UserDesc + "',USER_SEC_QN='" + ende.EncryptText(SecquesID) + "',USER_SEC_ANS='" + ende.EncryptText(SecqusAns) + "',BRANCH_CODE='" + Branch_ID + "',MER_ID='',STATUS='" + status + "',MAKER_ID='" + MAKER_ID + "',CHECKER_ID='" + string.Empty + "',CREATED_DATE=SYSDATE,AUTHORIZE_DATE='" + string.Empty + "',REASON_CODE='" + REASON_CODE + "',REMARKS='" + Remarks + "' WHERE User_Id='" + UserID + "'";
                                else if (MER_ID != "")
                                    Qry = "UPDATE RECON_USER_INFORMATION_TEMP SET USER_GROUP = '" + ProfileName + "', USER_MAILID='" + MailID + "',USER_DESC='" + UserDesc + "',USER_SEC_QN='" + ende.EncryptText(SecquesID) + "',USER_SEC_ANS='" + ende.EncryptText(SecqusAns) + "',BRANCH_CODE='',MER_ID='" + MER_ID + "',STATUS='" + status + "',MAKER_ID='" + MAKER_ID + "',CHECKER_ID='" + string.Empty + "',CREATED_DATE=SYSDATE,AUTHORIZE_DATE='" + string.Empty + "',REASON_CODE='" + REASON_CODE + "',REMARKS='" + Remarks + "' WHERE User_Id='" + UserID + "'";
                                else
                                    Qry = "UPDATE RECON_USER_INFORMATION_TEMP SET USER_GROUP = '" + ProfileName + "', USER_MAILID='" + MailID + "',USER_DESC='" + UserDesc + "',USER_SEC_QN='" + ende.EncryptText(SecquesID) + "',USER_SEC_ANS='" + ende.EncryptText(SecqusAns) + "',STATUS='" + status + "',MAKER_ID='" + MAKER_ID + "',CHECKER_ID='" + string.Empty + "',CREATED_DATE=SYSDATE,AUTHORIZE_DATE='" + string.Empty + "',REASON_CODE='" + REASON_CODE + "',REMARKS='" + Remarks + "' WHERE User_Id='" + UserID + "'";

                                Write(ScreenName + "Calling ManipulateUserConfig()" + Qry);
                                DAL.ExecuteDML(Qry, CommandType.Text);

                                Qry = "DELETE FROM RECON_USER_FIN WHERE User_Id='" + UserID + "'";
                                Write(ScreenName + "Calling ManipulateUserConfig()" + Qry);
                                DAL.ExecuteDML(Qry, CommandType.Text);
                                foreach (ListItem lst in lstFinancial.Items)
                                {
                                    if (lst.Selected == true)
                                    {
                                        Qry = "DELETE FROM  RECON_USER_FIN WHERE FIN_ID='" + lst.Value.ToString() + "' AND USER_ID ='" + UserID.ToString() + "'";
                                        DAL.ExecuteDML(Qry, CommandType.Text);
                                        Qry = "INSERT INTO RECON_USER_FIN(FIN_ID,USER_ID) VALUES('" + lst.Value.ToString() + "','" + UserID + "')";
                                        Write(ScreenName + "Calling ManipulateUserConfig()" + Qry);
                                        DAL.ExecuteDML(Qry, CommandType.Text);
                                    }
                                }
                                Qry = "DELETE FROM RECON_USER_PRIVILEGE_INFO WHERE USER_ID='" + UserID + "'";
                                Write(ScreenName + "Calling ManipulateUserConfig()" + Qry);
                                DAL.ExecuteDML(Qry, CommandType.Text);
                                Write(ScreenName + "Calling ManipulateUserConfig() End");
                                if (UserMode == "M") { Msg = "User information has been Modified and waiting for Authorization...!"; }
                                else
                                { Msg = "User Configuration Updated Successfully"; }
                            }
                            else if (status == "R")
                            {
                                //Qry = "UPDATE RECON_USER_INFORMATION_TEMP SET USER_DELETEFLAG ='1', USER_MAILID='" + MailID + "',USER_DESC='" + UserDesc + "',USER_SEC_QN='" + ende.EncryptText(SecquesID) + "',USER_SEC_ANS='" + ende.EncryptText(SecqusAns) + "',STATUS='" + status + "',MAKER_ID='" + MAKER_ID + "',CHECKER_ID='" + CHECKER_ID + "',AUTHORIZE_DATE=SYSDATE,REASON_CODE='" + REASON_CODE + "',REMARKS='" + Remarks + "' WHERE User_Id='" + UserID + "'";
                                Qry = "UPDATE RECON_USER_INFORMATION_TEMP SET USER_DELETEFLAG ='1', CHECKER_ID='" + CHECKER_ID + "',AUTHORIZE_DATE=SYSDATE,REASON_CODE='" + REASON_CODE + "',REMARKS='" + Remarks + "' WHERE User_Id='" + UserID + "'";
                                if (Mode == "4")
                                { Qry = "UPDATE RECON_USER_INFORMATION_TEMP SET USER_DELETEFLAG ='1', STATUS='R', CHECKER_ID='" + CHECKER_ID + "',AUTHORIZE_DATE=SYSDATE,REASON_CODE='" + REASON_CODE + "',REMARKS='" + Remarks + "' WHERE User_Id='" + UserID + "'"; }
                                else if (Mode == "5")
                                { Qry = "UPDATE RECON_USER_INFORMATION_TEMP SET USER_DELETEFLAG ='1',  DELETE_CHECKER_ID='" + CHECKER_ID + "',DELETE_AUTH_DATE=SYSDATE,REASON_CODE='" + REASON_CODE + "',REMARKS='" + Remarks + "' WHERE User_Id='" + UserID + "'"; }
                                Write(ScreenName + "Calling ManipulateUserConfig()" + Qry);
                                DAL.ExecuteDML(Qry, CommandType.Text);
                                Msg = "User De-Authorized Successfully...!";
                            }
                        }
                        else if (UserMode == "D" && Type == "Update")
                        {
                            Qry = "UPDATE RECON_USER_INFORMATION_TEMP SET USER_GROUP = '" + ProfileName + "', USER_MAILID='" + MailID + "',USER_DESC='" + UserDesc + "', STATUS='" + status + "',CHECKER_ID='" + CHECKER_ID + "',AUTHORIZE_DATE=SYSDATE,REASON_CODE='" + REASON_CODE + "' ,REMARKS='" + Remarks + "',ACTIVE_STATUS='" + Active_Status + "',DEVICE_ID='" + DEVICE_ID + "' WHERE USER_ID='" + UserID + "'";
                            DAL.ExecuteDML(Qry, CommandType.Text);
                            Qry = "UPDATE RECON_USER_INFORMATION SET USER_GROUP = '" + ProfileName + "', USER_MAILID='" + MailID + "',USER_DESC='" + UserDesc + "', STATUS='" + status + "',CHECKER_ID='" + CHECKER_ID + "',AUTHORIZE_DATE=SYSDATE,REASON_CODE='" + REASON_CODE + "' ,REMARKS='" + Remarks + "',ACTIVE_STATUS='" + Active_Status + "',DEVICE_ID='" + DEVICE_ID + "' WHERE USER_ID='" + UserID + "'";
                            DAL.ExecuteDML(Qry, CommandType.Text);


                            Qry = "DELETE FROM RECON_USER_INFORMATION WHERE USER_ID='" + UserID + "'";
                            DAL.ExecuteDML(Qry, CommandType.Text);
                            Qry = "INSERT INTO RECON_USER_INFORMATION SELECT * FROM RECON_USER_INFORMATION_TEMP WHERE USER_ID='" + UserID + "'";
                            DAL.ExecuteDML(Qry, CommandType.Text);


                            ////////////
                            Qry = "DELETE FROM RECON_USER_BRANCH_DETAILS WHERE USER_ID='" + UserID + "'";
                            DAL.ExecuteDML(Qry, CommandType.Text);

                            Qry = "INSERT INTO RECON_USER_BRANCH_DETAILS VALUES ('" + FinId + "','" + UserName + "','" + UserID + "','" + ProfileName + "','" + Zone + "','" + Districts + "','" + Branch + "')";
                            DAL.ExecuteDML(Qry, CommandType.Text);

                            Write(ScreenName + "Calling ManipulateUserConfig() Start");
                            if (status == "A")
                                Msg = "User Information Updation has approved Successfully...!";

                        }
                        else
                        {
                            Qry = "UPDATE RECON_USER_INFORMATION_TEMP SET USER_GROUP = '" + ProfileName + "', STATUS='" + status + "',CHECKER_ID='" + CHECKER_ID + "',AUTHORIZE_DATE=SYSDATE,REASON_CODE='" + REASON_CODE + "' ,REMARKS='" + Remarks + "' WHERE USER_ID='" + UserID + "'";
                            DAL.ExecuteDML(Qry, CommandType.Text);
                            Qry = "UPDATE RECON_USER_INFORMATION SET USER_GROUP = '" + ProfileName + "', STATUS='" + status + "',CHECKER_ID='" + CHECKER_ID + "',AUTHORIZE_DATE=SYSDATE,REASON_CODE='" + REASON_CODE + "' ,REMARKS='" + Remarks + "' WHERE USER_ID='" + UserID + "'";
                            DAL.ExecuteDML(Qry, CommandType.Text);

                            if ((UserMode == "C" || UserMode == "D") && (status == "A" || status == "D"))
                            {
                                Qry = "DELETE FROM RECON_USER_INFORMATION WHERE USER_ID='" + UserID + "'";
                                DAL.ExecuteDML(Qry, CommandType.Text);
                                Qry = "INSERT INTO RECON_USER_INFORMATION SELECT * FROM RECON_USER_INFORMATION_TEMP WHERE USER_ID='" + UserID + "'";
                                DAL.ExecuteDML(Qry, CommandType.Text);
                            }
                            Write(ScreenName + "Calling ManipulateUserConfig() Start");
                            if (status == "A")
                                Msg = "User Information Updation has approved Successfully...!";
                            else
                                Msg = "User Information Deauthorised Successfully...!";
                        }
                    }
                    return Msg;
                }
                else
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    if ((Type == "Insert") && (UserMode == "M") && ((status == "P") || (status == "D")))
                    {
                        Write(ScreenName + "Calling ManipulateUserConfig() Start");
                        if (Branch_ID == "" && MER_ID != "")
                            Qry = "INSERT INTO RECON_USER_INFORMATION_TEMP (USER_ID,USER_NAME,USER_PWD,USER_DESC,USER_DATETIME,USER_DELETEFLAG,USER_MAILID,USER_LOGINSTATUS,USER_PWD_EXPIRY,USER_GROUP,BRANCH_CODE,SESSION_ID,FIRST_LOGIN_FLAG,USER_DATA,USER_LOGIN_RETRY,USER_SEC_QN,USER_SEC_ANS,MER_ID,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS,LDAP_FLAG,ACTIVE_STATUS)VALUES ('" + UserID + "','" + UserName + "','" + ende.SHA512(Password + val) + "','" + UserDesc + "','" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "','1','" + MailID + "','0', getdate+(select isnull(pwd_renewal,0) from RECON_GENERAL_CONFIG),'" + ProfileName + "','','','Y','" + ende.EncryptText(UserID + "sTaRrEcOn" + Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy")) + "','0','" + ende.EncryptText(SecquesID) + "','" + ende.EncryptText(SecqusAns) + "','" + MER_ID + "','" + status + "','" + MAKER_ID + "','" + string.Empty + "','" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "','" + string.Empty + "','" + REASON_CODE + "','" + Remarks + "','" + LDAPFLAG + "','" + Active_Status + "')";
                        if (Branch_ID != "" && MER_ID == "")
                            Qry = "INSERT INTO RECON_USER_INFORMATION_TEMP (USER_ID,USER_NAME,USER_PWD,USER_DESC,USER_DATETIME,USER_DELETEFLAG,USER_MAILID,USER_LOGINSTATUS,USER_PWD_EXPIRY,USER_GROUP,BRANCH_CODE,SESSION_ID,FIRST_LOGIN_FLAG,USER_DATA,USER_LOGIN_RETRY,USER_SEC_QN,USER_SEC_ANS,MER_ID,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS,LDAP_FLAG,ACTIVE_SATUS)VALUES ('" + UserID + "','" + UserName + "','" + ende.SHA512(Password + val) + "','" + UserDesc + "','" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "','1','" + MailID + "','0', '" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "'+(select isnull(pwd_renewal,0) from RECON_GENERAL_CONFIG),'" + ProfileName + "','" + Branch_ID + "','','Y','" + ende.EncryptText(UserID + "sTaRrEcOn" + Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy")) + "','0','" + ende.EncryptText(SecquesID) + "','" + ende.EncryptText(SecqusAns) + "','" + MER_ID + "','" + status + "','" + MAKER_ID + "','" + string.Empty + "','" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "','" + string.Empty + "','" + REASON_CODE + "','" + Remarks + "','" + LDAPFLAG + "','" + Active_Status + "')";
                        else
                            Qry = "INSERT INTO RECON_USER_INFORMATION_TEMP (USER_ID,USER_NAME,USER_PWD,USER_DESC,USER_DATETIME,USER_DELETEFLAG,USER_MAILID,USER_LOGINSTATUS,USER_PWD_EXPIRY,USER_GROUP,BRANCH_CODE,SESSION_ID,FIRST_LOGIN_FLAG,USER_DATA,USER_LOGIN_RETRY,USER_SEC_QN,USER_SEC_ANS,MER_ID,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS,LDAP_FLAG,ACTIVE_STATUS)VALUES ('" + UserID + "','" + UserName + "','" + ende.SHA512(Password + val) + "','" + UserDesc + "','" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "','1','" + MailID + "','0', (Getdate()+(SELECT isnull(pwd_renewal,0) FROM RECON_GENERAL_CONFIG)) ,'" + ProfileName + "',NULL,NULL,'Y','" + ende.EncryptText(UserID + "sTaRrEcOn" + Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy")) + "','0','" + ende.EncryptText(SecquesID) + "','" + ende.EncryptText(SecqusAns) + "','" + MER_ID + "','" + status + "','" + MAKER_ID + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "',NULL,'" + REASON_CODE + "','" + Remarks + "','" + LDAPFLAG + "','" + Active_Status + "')";
                        Write(ScreenName + "Calling ManipulateUserConfig()" + Qry);
                        DAL.ExecuteDML(Qry, CommandType.Text);

                        Qry = "INSERT INTO RECON_USER_PWD VALUES ('" + UserID + "','" + ende.SHA512(Password + val) + "','" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "')";
                        Write(ScreenName + "Calling ManipulateUserConfig()" + Qry);
                        DAL.ExecuteDML(Qry, CommandType.Text);

                        foreach (ListItem lst in lstFinancial.Items)
                        {
                            if (lst.Selected == true)
                            {
                                Qry = "DELETE FROM  RECON_USER_FIN WHERE FIN_ID='" + lst.Value.ToString() + "' AND USER_ID ='" + UserID.ToString() + "'";
                                DAL.ExecuteDML(Qry, CommandType.Text);
                                Qry = "INSERT INTO RECON_USER_FIN(FIN_ID,USER_ID) VALUES('" + lst.Value.ToString() + "','" + UserID.ToString() + "')";
                                Write(ScreenName + "Calling ManipulateUserConfig()" + Qry);
                                DAL.ExecuteDML(Qry, CommandType.Text);
                            }
                        }
                        Write(ScreenName + "Calling ManipulateUserConfig() End");
                        Msg = "User has been Created and waiting for Authorization...!";
                    }
                    else if ((Type == "Insert") && ((UserMode == "C")) && ((status == "A") || (status == "P") || (status == "D") || (status == "G")))
                    {
                        if (status == "G") { Qry = "UPDATE RECON_USER_INFORMATION_TEMP SET STATUS='" + status + "',DELETE_CHECKER_ID='" + CHECKER_ID + "',DELETE_AUTH_DATE='" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "',REASON_CODE='" + REASON_CODE + "' ,REMARKS='" + Remarks + "' WHERE USER_ID='" + UserID + "'"; }
                        else { Qry = "UPDATE RECON_USER_INFORMATION_TEMP SET STATUS='" + status + "',CHECKER_ID='" + CHECKER_ID + "',AUTHORIZE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "',REASON_CODE='" + REASON_CODE + "' ,REMARKS='" + Remarks + "' WHERE USER_ID='" + UserID + "'"; }
                        DAL.ExecuteDML(Qry, CommandType.Text);

                        if ((UserMode == "C" || UserMode == "D") && (status == "G" || status == "A" || status == "D"))
                        {
                            foreach (ListItem lst in lstFinancial.Items)
                            {
                                if (lst.Selected == true)
                                {
                                    Qry = "DELETE FROM  RECON_USER_FIN WHERE FIN_ID='" + lst.Value.ToString() + "' AND USER_ID ='" + UserID.ToString() + "'";
                                    DAL.ExecuteDML(Qry, CommandType.Text);
                                    Qry = "INSERT INTO RECON_USER_FIN(FIN_ID,USER_ID) VALUES('" + lst.Value.ToString() + "','" + UserID.ToString() + "')";
                                    Write(ScreenName + "Calling ManipulateUserConfig()" + Qry);
                                    DAL.ExecuteDML(Qry, CommandType.Text);
                                }
                            }
                            Qry = "DELETE FROM RECON_USER_INFORMATION WHERE USER_ID='" + UserID + "'";
                            DAL.ExecuteDML(Qry, CommandType.Text);
                            Qry = "INSERT INTO RECON_USER_INFORMATION SELECT * FROM RECON_USER_INFORMATION_TEMP WHERE USER_ID='" + UserID + "'";
                            DAL.ExecuteDML(Qry, CommandType.Text);
                        }
                        Write(ScreenName + "Calling ManipulateUserConfig() Start");
                        if ((status == "A") || (status == "G"))
                            Msg = "User has been Authorized...!";
                        else
                            Msg = "User has been De-Authorized...!";
                    }
                    else if ((Type == "Insert") && ((UserMode == "D")) && ((status == "A") || (status == "P") || (status == "D") || (status == "G")))
                    {
                        Qry = "INSERT INTO RECON_USER_INFORMATION_TEMP (USER_ID,USER_NAME,USER_PWD,USER_DESC,USER_DATETIME,USER_DELETEFLAG,USER_MAILID,USER_LOGINSTATUS,USER_PWD_EXPIRY,USER_GROUP,BRANCH_CODE,SESSION_ID,FIRST_LOGIN_FLAG,USER_DATA,USER_LOGIN_RETRY,USER_SEC_QN,USER_SEC_ANS,MER_ID,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS,LDAP_FLAG,ACTIVE_STATUS)VALUES ('" + UserID + "','" + UserName + "','" + ende.SHA512(Password + val) + "','" + UserDesc + "','" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "','1','" + MailID + "','0', (Getdate()+(SELECT isnull(pwd_renewal,0) FROM RECON_GENERAL_CONFIG)) ,'" + ProfileName + "',NULL,NULL,'Y','" + ende.EncryptText(UserID + "sTaRrEcOn" + Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy")) + "','0','" + ende.EncryptText(SecquesID) + "','" + ende.EncryptText(SecqusAns) + "','" + MER_ID + "','" + status + "','" + MAKER_ID + "','" + MAKER_ID + "','" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "','" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "','" + REASON_CODE + "','" + Remarks + "','" + LDAPFLAG + "','" + Active_Status + "')";
                        DAL.ExecuteDML(Qry, CommandType.Text);
                        Qry = "INSERT INTO RECON_USER_INFORMATION (USER_ID,USER_NAME,USER_PWD,USER_DESC,USER_DATETIME,USER_DELETEFLAG,USER_MAILID,USER_LOGINSTATUS,USER_PWD_EXPIRY,USER_GROUP,BRANCH_CODE,SESSION_ID,FIRST_LOGIN_FLAG,USER_DATA,USER_LOGIN_RETRY,USER_SEC_QN,USER_SEC_ANS,MER_ID,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS,LDAP_FLAG,ACTIVE_STATUS)VALUES ('" + UserID + "','" + UserName + "','" + ende.SHA512(Password + val) + "','" + UserDesc + "','" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "','1','" + MailID + "','0', (Getdate()+(SELECT isnull(pwd_renewal,0) FROM RECON_GENERAL_CONFIG)) ,'" + ProfileName + "',NULL,NULL,'Y','" + ende.EncryptText(UserID + "sTaRrEcOn" + Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy")) + "','0','" + ende.EncryptText(SecquesID) + "','" + ende.EncryptText(SecqusAns) + "','" + MER_ID + "','" + status + "','" + MAKER_ID + "','" + MAKER_ID + "','" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "','" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "','" + REASON_CODE + "','" + Remarks + "','" + LDAPFLAG + "','" + Active_Status + "')";
                        DAL.ExecuteDML(Qry, CommandType.Text);

                        Qry = "INSERT INTO RECON_USER_PWD VALUES ('" + UserID + "','" + ende.SHA512(Password + val) + "','" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "')";
                        Write(ScreenName + "Calling ManipulateUserConfig()" + Qry);
                        DAL.ExecuteDML(Qry, CommandType.Text);

                        foreach (ListItem lst in lstFinancial.Items)
                        {
                            if (lst.Selected == true)
                            {
                                Qry = "DELETE FROM  RECON_USER_FIN WHERE FIN_ID='" + lst.Value.ToString() + "' AND USER_ID ='" + UserID.ToString() + "'";
                                DAL.ExecuteDML(Qry, CommandType.Text);
                                Qry = "INSERT INTO RECON_USER_FIN(FIN_ID,USER_ID) VALUES('" + lst.Value.ToString() + "','" + UserID.ToString() + "')";
                                Write(ScreenName + "Calling ManipulateUserConfig()" + Qry);
                                DAL.ExecuteDML(Qry, CommandType.Text);
                            }
                        }
                        Write(ScreenName + "Calling ManipulateUserConfig() End");
                        Msg = "User has been Created Sucessfully...!";
                    }
                    else if (Type == "Delete")
                    {
                        if (UserMode == "M" || UserMode == "D")
                        {
                            Write(ScreenName + "Calling ManipulateUserConfig() Start");
                            if (UserMode == "M")
                            {
                                Qry = "UPDATE RECON_USER_INFORMATION_TEMP SET USER_DELETEFLAG = 0, STATUS='" + status + "', DELETE_MAKER_ID='" + MAKER_ID + "',DELETE_CHECKER_ID=NULL,DELETE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "',DELETE_AUTH_DATE=NULL,REASON_CODE='" + REASON_CODE + "',REMARKS='" + Remarks + "' WHERE User_Id='" + UserID + "'";

                                Write(ScreenName + "Calling ManipulateUserConfig()" + Qry);
                                DAL.ExecuteDML(Qry, CommandType.Text);
                                Write(ScreenName + "Calling ManipulateUserConfig() End");
                                Msg = "User has been deleted and waiting for Authorization...!";
                            }
                            if (UserMode == "D")
                            {
                                Qry = "UPDATE RECON_USER_INFORMATION_TEMP SET USER_DELETEFLAG = 0, STATUS='" + status + "', DELETE_MAKER_ID='" + MAKER_ID + "',DELETE_CHECKER_ID='" + CHECKER_ID + "',DELETE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "',DELETE_AUTH_DATE='" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "',REASON_CODE='" + REASON_CODE + "',REMARKS='" + Remarks + "' WHERE User_Id='" + UserID + "'";
                                DAL.ExecuteDML(Qry, CommandType.Text);
                                Qry = "DELETE FROM RECON_USER_INFORMATION  WHERE User_Id='" + UserID + "'";
                                Write(ScreenName + "Calling ManipulateUserConfig()" + Qry);
                                DAL.ExecuteDML(Qry, CommandType.Text);
                                Write(ScreenName + "Calling ManipulateUserConfig() End");
                                Msg = "User has been deleted Successfullyssss ";
                            }
                        }
                        else
                        {
                            Write(ScreenName + "Calling ManipulateUserConfig() Start");
                            Qry = "UPDATE RECON_USER_INFORMATION_TEMP SET USER_DELETEFLAG ='0',DELETE_MAKER_ID=NULl,DELETE_CHECKER_ID='" + CHECKER_ID + "',DELETE_DATE=NULL,DELETE_AUTH_DATE='" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "',REASON_CODE='" + REASON_CODE + "',REMARKS='" + Remarks + "' WHERE User_Id='" + UserID + "'";
                            Write(ScreenName + "Calling ManipulateUserConfig()" + Qry);
                            DAL.ExecuteDML(Qry, CommandType.Text);
                            Qry = "DELETE FROM RECON_USER_INFORMATION WHERE User_Id='" + UserID + "'";
                            Write(ScreenName + "Calling ManipulateUserConfig()" + Qry);
                            DAL.ExecuteDML(Qry, CommandType.Text);
                            Write(ScreenName + "Calling ManipulateUserConfig() End");
                            if (status == "A")
                                Msg = "Selected User Information Deleted has been Authorized Successfully...!";
                            else
                                Msg = "Selected User Information has been De-Authorized...!";
                        }
                    }
                    else
                    {
                        Write(ScreenName + "Calling ManipulateUserConfig() Start");
                        if (UserMode == "M")
                        {
                            if (status == "P" || status == "D")
                            {

                                if (Branch_ID != "")
                                    Qry = "UPDATE RECON_USER_INFORMATION_TEMP SET USER_GROUP = '" + ProfileName + "', USER_MAILID='" + MailID + "',USER_DESC='" + UserDesc + "',USER_SEC_QN='" + ende.EncryptText(SecquesID) + "',USER_SEC_ANS='" + ende.EncryptText(SecqusAns) + "',BRANCH_CODE='" + Branch_ID + "',MER_ID='',STATUS='" + status + "',MAKER_ID='" + MAKER_ID + "',CHECKER_ID='" + string.Empty + "',CREATED_DATE='" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "',AUTHORIZE_DATE='" + string.Empty + "',REASON_CODE='" + REASON_CODE + "',REMARKS='" + Remarks + "' WHERE User_Id='" + UserID + "'";
                                else if (MER_ID != "")
                                    Qry = "UPDATE RECON_USER_INFORMATION_TEMP SET USER_GROUP = '" + ProfileName + "', USER_MAILID='" + MailID + "',USER_DESC='" + UserDesc + "',USER_SEC_QN='" + ende.EncryptText(SecquesID) + "',USER_SEC_ANS='" + ende.EncryptText(SecqusAns) + "',BRANCH_CODE='',MER_ID='" + MER_ID + "',STATUS='" + status + "',MAKER_ID='" + MAKER_ID + "',CHECKER_ID='" + string.Empty + "',CREATED_DATE='" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "',AUTHORIZE_DATE='" + string.Empty + "',REASON_CODE='" + REASON_CODE + "',REMARKS='" + Remarks + "' WHERE User_Id='" + UserID + "'";
                                else
                                    Qry = "UPDATE RECON_USER_INFORMATION_TEMP SET USER_GROUP = '" + ProfileName + "', USER_MAILID='" + MailID + "',USER_DESC='" + UserDesc + "',USER_SEC_QN='" + ende.EncryptText(SecquesID) + "',USER_SEC_ANS='" + ende.EncryptText(SecqusAns) + "',STATUS='" + status + "',MAKER_ID='" + MAKER_ID + "',CHECKER_ID='" + string.Empty + "',CREATED_DATE='" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "',AUTHORIZE_DATE='" + string.Empty + "',REASON_CODE='" + REASON_CODE + "',REMARKS='" + Remarks + "' WHERE User_Id='" + UserID + "'";

                                Write(ScreenName + "Calling ManipulateUserConfig()" + Qry);
                                DAL.ExecuteDML(Qry, CommandType.Text);

                                Qry = "DELETE FROM RECON_USER_FIN WHERE User_Id='" + UserID + "'";
                                Write(ScreenName + "Calling ManipulateUserConfig()" + Qry);
                                DAL.ExecuteDML(Qry, CommandType.Text);
                                foreach (ListItem lst in lstFinancial.Items)
                                {
                                    if (lst.Selected == true)
                                    {
                                        Qry = "DELETE FROM  RECON_USER_FIN WHERE FIN_ID='" + lst.Value.ToString() + "' AND USER_ID ='" + UserID.ToString() + "'";
                                        DAL.ExecuteDML(Qry, CommandType.Text);
                                        Qry = "INSERT INTO RECON_USER_FIN(FIN_ID,USER_ID) VALUES('" + lst.Value.ToString() + "','" + UserID + "')";
                                        Write(ScreenName + "Calling ManipulateUserConfig()" + Qry);
                                        DAL.ExecuteDML(Qry, CommandType.Text);
                                    }
                                }
                                Qry = "DELETE FROM RECON_USER_PRIVILEGE_INFO WHERE USER_ID='" + UserID + "'";
                                Write(ScreenName + "Calling ManipulateUserConfig()" + Qry);
                                DAL.ExecuteDML(Qry, CommandType.Text);

                                Write(ScreenName + "Calling ManipulateUserConfig() End");
                                if (UserMode == "M") { Msg = "User information has been Modified and waiting for Authorization...!"; }
                                else
                                { Msg = "User Configuration Updated Successfully"; }
                            }
                            else if (status == "R")
                            {
                                //Qry = "UPDATE RECON_USER_INFORMATION_TEMP SET USER_DELETEFLAG ='1', USER_MAILID='" + MailID + "',USER_DESC='" + UserDesc + "',USER_SEC_QN='" + ende.EncryptText(SecquesID) + "',USER_SEC_ANS='" + ende.EncryptText(SecqusAns) + "',STATUS='" + status + "',MAKER_ID='" + MAKER_ID + "',CHECKER_ID='" + CHECKER_ID + "',AUTHORIZE_DATE=SYSDATE,REASON_CODE='" + REASON_CODE + "',REMARKS='" + Remarks + "' WHERE User_Id='" + UserID + "'";
                                Qry = "UPDATE RECON_USER_INFORMATION_TEMP SET USER_DELETEFLAG ='1', CHECKER_ID='" + CHECKER_ID + "',AUTHORIZE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "',REASON_CODE='" + REASON_CODE + "',REMARKS='" + Remarks + "' WHERE User_Id='" + UserID + "'";
                                if (Mode == "4")
                                { Qry = "UPDATE RECON_USER_INFORMATION_TEMP SET USER_DELETEFLAG ='1', STATUS='R', CHECKER_ID='" + CHECKER_ID + "',AUTHORIZE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "',REASON_CODE='" + REASON_CODE + "',REMARKS='" + Remarks + "' WHERE User_Id='" + UserID + "'"; }
                                else if (Mode == "5")
                                { Qry = "UPDATE RECON_USER_INFORMATION_TEMP SET USER_DELETEFLAG ='1',  DELETE_CHECKER_ID='" + CHECKER_ID + "',DELETE_AUTH_DATE='" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "',REASON_CODE='" + REASON_CODE + "',REMARKS='" + Remarks + "' WHERE User_Id='" + UserID + "'"; }


                                Write(ScreenName + "Calling ManipulateUserConfig()" + Qry);
                                DAL.ExecuteDML(Qry, CommandType.Text);
                                Msg = "User De-Authorized Successfully...!";
                            }
                        }
                        else if (UserMode == "D" && Type == "Update")
                        {
                            Qry = "UPDATE RECON_USER_INFORMATION_TEMP SET USER_GROUP = '" + ProfileName + "', USER_MAILID='" + MailID + "',USER_DESC='" + UserDesc + "', STATUS='" + status + "',CHECKER_ID='" + CHECKER_ID + "',AUTHORIZE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "',REASON_CODE='" + REASON_CODE + "' ,REMARKS='" + Remarks + "' WHERE USER_ID='" + UserID + "'";
                            DAL.ExecuteDML(Qry, CommandType.Text);
                            Qry = "UPDATE RECON_USER_INFORMATION SET USER_GROUP = '" + ProfileName + "', USER_MAILID='" + MailID + "',USER_DESC='" + UserDesc + "', STATUS='" + status + "',CHECKER_ID='" + CHECKER_ID + "',AUTHORIZE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "',REASON_CODE='" + REASON_CODE + "' ,REMARKS='" + Remarks + "' WHERE USER_ID='" + UserID + "'";
                            DAL.ExecuteDML(Qry, CommandType.Text);


                            Qry = "DELETE FROM RECON_USER_INFORMATION WHERE USER_ID='" + UserID + "'";
                            DAL.ExecuteDML(Qry, CommandType.Text);
                            Qry = "INSERT INTO RECON_USER_INFORMATION SELECT * FROM RECON_USER_INFORMATION_TEMP WHERE USER_ID='" + UserID + "'";
                            DAL.ExecuteDML(Qry, CommandType.Text);

                            Write(ScreenName + "Calling ManipulateUserConfig() Start");
                            if (status == "A")
                                Msg = "User Information Updation has approved Successfully...!";

                        }
                        else
                        {
                            Qry = "UPDATE RECON_USER_INFORMATION_TEMP SET USER_GROUP = '" + ProfileName + "', STATUS='" + status + "',CHECKER_ID='" + CHECKER_ID + "',AUTHORIZE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "',REASON_CODE='" + REASON_CODE + "' ,REMARKS='" + Remarks + "' WHERE USER_ID='" + UserID + "'";
                            DAL.ExecuteDML(Qry, CommandType.Text);
                            Qry = "UPDATE RECON_USER_INFORMATION SET USER_GROUP = '" + ProfileName + "', STATUS='" + status + "',CHECKER_ID='" + CHECKER_ID + "',AUTHORIZE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "',REASON_CODE='" + REASON_CODE + "' ,REMARKS='" + Remarks + "' WHERE USER_ID='" + UserID + "'";
                            DAL.ExecuteDML(Qry, CommandType.Text);

                            if ((UserMode == "C" || UserMode == "D") && (status == "A" || status == "D"))
                            {
                                Qry = "DELETE FROM RECON_USER_INFORMATION WHERE USER_ID='" + UserID + "'";
                                DAL.ExecuteDML(Qry, CommandType.Text);
                                Qry = "INSERT INTO RECON_USER_INFORMATION SELECT * FROM RECON_USER_INFORMATION_TEMP WHERE USER_ID='" + UserID + "'";
                                DAL.ExecuteDML(Qry, CommandType.Text);
                            }
                            Write(ScreenName + "Calling ManipulateUserConfig() Start");
                            if (status == "A")
                                Msg = "User Information Updation has approved Successfully...!";
                            else
                                Msg = "User Information Deauthorised Successfully...!";
                        }
                    }
                    return Msg;
                }
            }
            catch (Exception ex)
            {
                return ex.Message.ToString();
            }

        }

       // public string GetScreenID(string urlString)
        public string GetDevicename(string deviceId,string finID)
        {
            string devicename = "";
            
            if (deviceId != "")
            {
                string Query = "SELECT LISTAGG(device_name, ',') WITHIN GROUP (ORDER BY device_name) AS devicename FROM recon_lookup_device_type where device_id in (" + deviceId + ") and fin_id='" + finID + "' GROUP BY fin_id";
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL OraDAL = new OracleDAL(HttpContext.Current.Session);
                    devicename = OraDAL.ReturnScalar(Query, CommandType.Text).ToString();
                }
                else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                {
                    SqlDAL sqldal = new SqlDAL(HttpContext.Current.Session);
                    devicename = sqldal.ReturnScalar(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                string Query = "SELECT LISTAGG(device_name, ',') WITHIN GROUP (ORDER BY device_name) AS devicename FROM recon_lookup_device_type where device_id in ('" + deviceId + "') and fin_id='" + finID + "' GROUP BY fin_id";
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL OraDAL = new OracleDAL(HttpContext.Current.Session);
                    devicename = OraDAL.ReturnScalar(Query, CommandType.Text).ToString();
                }
                else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                {
                    SqlDAL sqldal = new SqlDAL(HttpContext.Current.Session);
                    devicename = sqldal.ReturnScalar(Query, CommandType.Text).ToString();
                }
            }
            
          
            return devicename;
        }
        public DataTable GetUserDetails(string UserId, string PageName, string Mode)
        {
            Write(PageName + ":- GetUserDetails() Start...");
            DataTable dt = new DataTable();
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    if (Mode == "4")
                    { Qry = "SELECT USER_DESC,USER_MAILID,USER_GROUP,USER_SEC_QN,USER_SEC_ANS,MER_ID,BRANCH_CODE, CASE WHEN nvl(BRANCH_CODE,'0')<>'0' THEN 'Branch' WHEN NVL(MER_ID,'0')<>'0' THEN 'Merchant'  ELSE 'None' END usertype,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,STATUS,ACTIVE_STATUS,DEVICE_ID FROM RECON_USER_INFORMATION_TEMP WHERE STATUS = 'P' AND USER_ID ='" + UserId + "'"; }
                    else
                    { Qry = "SELECT USER_DESC,USER_MAILID,USER_GROUP,USER_SEC_QN,USER_SEC_ANS,MER_ID,BRANCH_CODE, CASE WHEN nvl(BRANCH_CODE,'0')<>'0' THEN 'Branch' WHEN NVL(MER_ID,'0')<>'0' THEN 'Merchant'  ELSE 'None' END usertype,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,STATUS,ACTIVE_STATUS,DEVICE_ID FROM RECON_USER_INFORMATION_TEMP WHERE USER_ID='" + UserId + "'"; }
                    //Qry = "SELECT USER_DESC,USER_MAILID,USER_GROUP,USER_SEC_QN,USER_SEC_ANS,BRANCH_CODE CASE BRANCH_CODE='B'WHEN BRANCH_CODE!=NULL FROM RECON_USER_INFORMATION WHERE USER_ID='" + UserId + "'";
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                }
                else
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    if (Mode == "4")
                    { Qry = "SELECT USER_DESC,USER_MAILID,USER_GROUP,USER_SEC_QN,USER_SEC_ANS,MER_ID,BRANCH_CODE, CASE WHEN isnull(BRANCH_CODE,'')<>'' THEN 'Branch' WHEN isnull(MER_ID,'')<>'' THEN 'Merchant'  ELSE 'None' END usertype,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,STATUS,ACTIVE_STATUS,DEVICE_ID FROM RECON_USER_INFORMATION_TEMP WHERE STATUS = 'P' AND USER_ID ='" + UserId + "'"; }
                    else
                    {
                        Qry = "SELECT USER_DESC,USER_MAILID,USER_GROUP,USER_SEC_QN,USER_SEC_ANS,MER_ID,BRANCH_CODE, CASE WHEN isnull(BRANCH_CODE,'')<>'' THEN 'Branch' WHEN isnull(MER_ID,'')<>'' THEN 'Merchant'  ELSE 'None' END usertype,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,STATUS,ACTIVE_STATUS,DEVICE_ID FROM RECON_USER_INFORMATION_TEMP WHERE USER_ID='" + UserId + "'";
                    }

                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                }
            }
            catch (Exception Ex)
            {
                Write("GetUserDetails User Fields Information-Populate Menu Names:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }

            Write(PageName + "Calling GetGroupDetails():Query[" + Qry + "]");
            Write(PageName + ":- GetUserDetails() in Dropdownlist Completed...");
            Write(PageName + ":- GetUserDetails() End...");
            return dt;
        }
        public DataSet GetBranchInfo(DropDownList ddl)
        {
            DataSet dt = new DataSet();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Qry = "SELECT BIC,BRANCH_NAME FROM RECON_CONFIG_BRANCH";
                DAL.ReturnDataSet(Qry, CommandType.Text, dt);
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Qry = "SELECT BIC,BRANCH_NAME FROM RECON_CONFIG_BRANCH";
                DAL.ReturnDataSet(Qry, CommandType.Text, dt);
            }
            ddl.DataSource = dt;
            ddl.DataTextField = "BRANCH_NAME";
            ddl.DataValueField = "BIC";
            ddl.DataBind();
            return dt;
        }
        public DataSet GetMerchantInfo(DropDownList ddl)
        {
            DataSet dt = new DataSet();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Qry = "SELECT MER_ID,MER_NAME FROM RECON_MERCHANT_INFO";
                DAL.ReturnDataSet(Qry, CommandType.Text, dt);
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Qry = "SELECT MER_ID,MER_NAME FROM RECON_MERCHANT_INFO";
                DAL.ReturnDataSet(Qry, CommandType.Text, dt);
            }
            ddl.DataSource = dt;
            ddl.DataTextField = "MER_NAME";
            ddl.DataValueField = "MER_ID";
            ddl.DataBind();
            return dt;
        }
        //public void LabelMessage(Label Label, string Msg, string Status)
        //{
        //    Label.Text = Msg;
        //    if (Status == "S")
        //        Label.ForeColor = System.Drawing.Color.Green;
        //    else
        //        Label.ForeColor = System.Drawing.Color.Red;
        //}
        public void BindProfileUser(DropDownList ddl, string Finid)
        {
            DataTable dt = new DataTable();
            string Query = string.Empty;
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {

                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                //Query = "SELECT GROUP_ID,GROUP_NAME FROM RECON_GROUP_INFORMATION_TEMP WHERE FIN_ID <> 'F1' AND FIN_ID='" + Finid + "' AND GROUP_DELETEFLAG ='1' AND STATUS IN ('A')";
                Query = "SELECT GROUP_ID,GROUP_NAME FROM RECON_GROUP_INFORMATION_TEMP WHERE FIN_ID <> 'F1' AND FIN_ID='" + Finid + "' AND GROUP_DELETEFLAG ='1' AND STATUS IN ('A') AND IS_SUPER_ADMIN='NO'";
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "SELECT GROUP_ID,GROUP_NAME FROM RECON_GROUP_INFORMATION_TEMP WHERE  FIN_ID <> 'F1' AND FIN_ID='" + Finid + "' AND GROUP_DELETEFLAG ='1' AND IS_SUPER_ADMIN='NO'";
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            ddl.DataTextField = "GROUP_NAME";
            ddl.DataValueField = "GROUP_ID";
            ddl.DataSource = dt;
            ddl.DataBind();
            ddl.Items.Insert(0, new ListItem("--Select--", "--Select--"));
        }
        public void BindFinancialUser(DropDownList ddl, string Finid, string Mode)
        {
            DataTable dt = new DataTable();
            string Query = string.Empty;
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {

                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "SELECT USER_ID,USER_NAME FROM RECON_USER_INFORMATION WHERE USER_ID IN (SELECT USER_ID FROM RECON_USER_FIN WHERE FIN_ID <> 'F1' AND FIN_ID='" + Finid + "') AND USER_DELETEFLAG ='1' AND STATUS IN ('A')";
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "SELECT GROUP_ID,GROUP_NAME FROM RECON_GROUP_INFORMATION WHERE  FIN_ID <> 'F1' AND FIN_ID='" + Finid + "' AND GROUP_DELETEFLAG ='1'";
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            ddl.DataTextField = "GROUP_NAME";
            ddl.DataValueField = "GROUP_ID";
            ddl.DataSource = dt;
            ddl.DataBind();
            ddl.Items.Insert(0, new ListItem("--Select--", "--Select--"));
        }
        // public bool SendEmail(string ToMailId, string Subject, string BodyMsg, string FromMailId, string FromMailNickName, string FrommailPwd, string ServerHost,string PortNo)
        public bool SendEmail()
        {
            MailMessage mailMessage = new MailMessage();

            string[] to = { "sasikumar@cashlinkglobal.com" };

            foreach (var m in to)
            {
                mailMessage.To.Add(m);
            }

            mailMessage.Subject = "Requested for New Password";
            mailMessage.Body = "Your Password is : StarRECON";
            mailMessage.From = new MailAddress("sasikumar.job@gmail.com", "Sasi");
            SmtpClient smtpMail = new SmtpClient();
            smtpMail.Host = "smtp.gmail.com";
            smtpMail.Port = 587;
            smtpMail.Credentials = new NetworkCredential("sasikumar.job@gmail.com", "sasi1913");
            smtpMail.EnableSsl = true;

            try
            {
                smtpMail.Send(mailMessage);
                return true;
            }
            catch (Exception ex)
            {
                Write("Exception While sending Email" + ex.ToString());
                return false;
            }

        }
        public bool SendEmailwithoutCrdincial()
        {
            MailMessage mailMessage = new MailMessage();

            string[] to = { "sasikumar@cashlinkglobal.com" };

            foreach (var m in to)
            {
                mailMessage.To.Add(m);
            }
            System.Net.NetworkCredential smtpCredential = new System.Net.NetworkCredential("Sasikumar@gmail.com", "");
            mailMessage.Subject = "Requested for New Password";
            mailMessage.Body = "Your Password is : StarRECON";
            mailMessage.From = new MailAddress("Sasikumar@gmail.com", "Sasi");
            SmtpClient smtpMail = new SmtpClient();
            smtpMail.Host = "10.148.80.29";
            smtpMail.Port = 25;
            smtpMail.UseDefaultCredentials = false;
            smtpMail.Credentials = smtpCredential;
            smtpMail.EnableSsl = true;
            try
            {
                smtpMail.Send(mailMessage);
                return true;
            }
            catch (Exception ex)
            {
                Write("Exception While sending Email SendEmailwithoutCrdincial" + ex.ToString());
                return false;
            }

        }
        // public bool SendTextMessage(string GatwayURL,string UserId,string Password, string subject, string message, long telephoneNumer)
        public bool SendTextMessage(string subject, string message, long telephoneNumer)
        {
            try
            {
                HttpWebRequest myReq = (HttpWebRequest)WebRequest.Create("http://195.43.47.150/SMSsend?number=" + telephoneNumer + "&user=1181808&pass=g2s37835&message=" + HttpContext.Current.Server.UrlEncode(message) + "&ownnum=DTB%20BANK");
                HttpWebResponse myResp = (HttpWebResponse)myReq.GetResponse();
                System.IO.StreamReader respStreamReader = new System.IO.StreamReader(myResp.GetResponseStream());
                string responseString = respStreamReader.ReadToEnd();
                respStreamReader.Close();
                myResp.Close();
                return true;
            }
            catch (Exception ex)
            {
                Write("Exception While sending SendTextMessage" + ex.ToString());
                return false;
            }

        }

        public void BindZone(CheckBoxList chk, string FinId, string PageName)
        {
            string query = string.Empty;
            // Write(PageName + ":- BindTerminalId() in Dropdownlist Start...");
            chk.Items.Clear();
            chk.Items.Add("--Select--");
            DataTable dt = new DataTable();
            if (HttpContext.Current.Session["PFinId"].ToString() == "" || HttpContext.Current.Session["PFinId"].ToString() == string.Empty)
                query = "SELECT ZONE,ZONE_ID FROM RECON_CONFIG_AGENT GROUP BY ZONE,ZONE_ID ORDER BY ZONE_ID";
            else
                query = "SELECT ZONE,ZONE_ID FROM RECON_CONFIG_AGENT GROUP BY ZONE,ZONE_ID ORDER BY ZONE_ID";
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(query, CommandType.Text, dt);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(query, CommandType.Text, dt);
            }
            chk.DataSource = dt;
            chk.DataTextField = "ZONE";
            chk.DataValueField = "ZONE_ID";
            chk.DataBind();
            //  Write(PageName + ":- BindTerminalId() in Dropdownlist Query=" + query);
            //  Write(PageName + ":- BindTerminalId() in Dropdownlist Query Ended.......");
        }
        public string BindZoneUser(CheckBoxList chk, string FinId, string User, string PageName)
        {
            string query = string.Empty;
            string qry = string.Empty;
            string Zone_id = string.Empty;
            DataTable dt = new DataTable();

            qry = "SELECT ZONE FROM RECON_USER_BRANCH_DETAILS WHERE USER_ID='" + User + "'";
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Zone_id = DAL.ReturnScalar(qry, CommandType.Text);
            if (Zone_id != "")
            {
                query = "select zone from RECON_CONFIG_AGENT where ZONE_ID IN (" + Zone_id + ") group by zone";
                DAL.ReturnDataTable(query, CommandType.Text, dt);

                string[] ZoneFields = dt.Rows.OfType<DataRow>().Select(k => k[0].ToString()).ToArray();

                for (int tbl_fields_Array_Cnt = 0; tbl_fields_Array_Cnt < ZoneFields.Length; tbl_fields_Array_Cnt++)
                {
                    for (int cblTableFieldsCount = 0; cblTableFieldsCount < chk.Items.Count; cblTableFieldsCount++)
                    {
                        if (chk.Items[cblTableFieldsCount].Text.Trim().ToUpper() == ZoneFields[tbl_fields_Array_Cnt].ToString().Trim().ToUpper())
                        {
                            chk.Items[cblTableFieldsCount].Selected = true;
                        }
                    }
                }
            }

            return Zone_id;
        }

        public string BindDistrictUser(CheckBoxList chkDIst, string FinId, string User, string PageName)
        {
            string query = string.Empty;
            string qry = string.Empty;
            string District_id = string.Empty;
            DataTable dt = new DataTable();

            qry = "SELECT DISTRICT FROM RECON_USER_BRANCH_DETAILS WHERE USER_ID='" + User + "'";
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            District_id = DAL.ReturnScalar(qry, CommandType.Text);
            if (District_id != "")
            {
                query = "select AGENT_DESC from RECON_CONFIG_AGENT where AGENT_ID IN (" + District_id + ") group by AGENT_DESC";
                DAL.ReturnDataTable(query, CommandType.Text, dt);

                string[] DistrictFields = dt.Rows.OfType<DataRow>().Select(k => k[0].ToString()).ToArray();

                for (int tbl_fields_Array_Cnt = 0; tbl_fields_Array_Cnt < DistrictFields.Length; tbl_fields_Array_Cnt++)
                {
                    for (int cblTableFieldsCount = 0; cblTableFieldsCount < chkDIst.Items.Count; cblTableFieldsCount++)
                    {
                        if (chkDIst.Items[cblTableFieldsCount].Text.Trim().ToUpper() == DistrictFields[tbl_fields_Array_Cnt].ToString().Trim().ToUpper())
                        {
                            chkDIst.Items[cblTableFieldsCount].Selected = true;
                        }
                    }
                }
            }
            return District_id;

        }


        public void BindBranchUser(CheckBoxList chkDIst, string FinId, string User, string PageName)
        {
            string query = string.Empty;
            string qry = string.Empty;
            string BranchID = string.Empty;
            DataTable dt = new DataTable();
            string[] BranchIDlist;

            qry = "SELECT BIC FROM RECON_USER_BRANCH_DETAILS WHERE USER_ID='" + User + "'";
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            BranchID = DAL.ReturnScalar(qry, CommandType.Text);
            //BranchIDlist = BranchID.Split(',');
            if (BranchID != "")
            {
                query = "select BRANCH_NAME from RECON_CONFIG_BRANCH where BIC IN ('" + BranchID.Trim().Replace(",", "','") + "') group by BRANCH_NAME";
                DAL.ReturnDataTable(query, CommandType.Text, dt);

                string[] BranchFields = dt.Rows.OfType<DataRow>().Select(k => k[0].ToString()).ToArray();

                for (int tbl_fields_Array_Cnt = 0; tbl_fields_Array_Cnt < BranchFields.Length; tbl_fields_Array_Cnt++)
                {
                    for (int cblTableFieldsCount = 0; cblTableFieldsCount < chkDIst.Items.Count; cblTableFieldsCount++)
                    {
                        if (chkDIst.Items[cblTableFieldsCount].Text.Trim().ToUpper() == BranchFields[tbl_fields_Array_Cnt].ToString().Trim().ToUpper())
                        {
                            chkDIst.Items[cblTableFieldsCount].Selected = true;
                        }
                    }
                }
            }


        }
    }
    public class LDAPUSERDetdails : ActivityLog
    {
        private String _PAth;
        private String Qry;
        private String _filterAttribute;
        DataTable dt = new DataTable();
        public DataTable BindADPath(string Finid)
        {
            string Qry = string.Empty;
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                Write("Check DOMAIN_NAME" + "Initial");
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Qry = "SELECT AD_PATH,DOMAIN_NAME FROM RECON_LOOKUP_LDAP WHERE FIN_ID ='" + Finid + "'";
                DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                Write("Check DOMAIN_NAME" + "Finish");
            }
            if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                Write("Check DOMAIN_NAME" + "Initial");
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Qry = "SELECT AD_PATH,DOMAIN_NAME FROM RECON_LOOKUP_LDAP WHERE FIN_ID ='" + Finid + "'";
                DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                Write("Check DOMAIN_NAME" + "Finish");
            }
            return dt;
        }
        public DataTable Userdetails(string Finid, string username)
        {
            string Qry = string.Empty;
            if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                Write("Check Userdetails" + "Initial");
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Qry = "SELECT USER_ID,FIN_ID,USER_NAME,USER_DESCRIPTION,PROFILE_ID FROM RECON_LDAP_USER WHERE FIN_ID ='" + Finid + "' AND USER_NAME='" + username + "'";
                DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                Write("Check Userdetails" + "Finish");
            }
            return dt;
        }
        public string ManipulateLDAPUser(string Finid, string Username, string userdescription, string profile, string Mode, string UserID)
        {
            string msg = string.Empty;
            string USERID = string.Empty;
            if (Mode == "INSERT")
            {
                try
                {
                    if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                    {
                        SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                        Qry = "INSERT INTO RECON_LDAP_USER (FIN_ID,USER_NAME,USER_DESCRIPTION,PROFILE_ID,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE)VALUES ('" + Finid + "','" + Username + "','" + userdescription + "','" + profile + "','A','" + HttpContext.Current.Session["UserName"].ToString() + "','" + HttpContext.Current.Session["UserName"].ToString() + "','" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "','" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "')";
                        DAL.ExecuteDML(Qry, CommandType.Text);
                        USERID = DAL.ReturnScalar("Select isnull(MAX(USER_ID),1)  from RECON_LDAP_USER", CommandType.Text);
                        Qry = "INSERT INTO RECON_USER_FIN (FIN_ID,USER_ID)VALUES ('" + Finid + "','" + USERID + "')";
                        DAL.ExecuteDML(Qry, CommandType.Text);
                        msg = "User Details Inserted Sucessfully";
                    }
                }
                catch (Exception ex)
                {
                    Write("Exception LDAP User INSERT" + ex.ToString());
                    msg = ex.ToString();
                }
            }
            if (Mode == "UPDATE")
            {
                try
                {
                    if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                    {
                        SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                        Qry = "UPDATE RECON_LDAP_USER SET USER_DESCRIPTION='" + userdescription + "',PROFILE_ID='" + profile + "',STATUS='A',MAKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "',CHECKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "',CREATED_DATE='" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "',AUTHORIZE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "' FROM RECON_LDAP_USER WHERE USER_ID='" + UserID + "' AND USER_NAME='" + Username + "'";
                        DAL.ExecuteDML(Qry, CommandType.Text);
                        msg = "User Details Updated Sucessfully";
                    }
                }
                catch (Exception ex)
                {
                    Write("Exception LDAP User Update" + ex.ToString());
                    msg = ex.ToString();
                }
            }
            if (Mode == "DELETE")
            {
                try
                {
                    if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                    {
                        SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                        Qry = "DELETE  FROM RECON_LDAP_USER WHERE USER_ID='" + UserID + "' AND USER_NAME='" + Username + "'";
                        DAL.ExecuteDML(Qry, CommandType.Text);
                        msg = "User Details Deleted Sucessfully";
                    }
                }
                catch (Exception ex)
                {
                    Write("Exception LDAP User Delete" + ex.ToString());
                    msg = ex.ToString();
                }
            }
            return msg;
        }
    }
    public class LDAPCheckUSER : ActivityLog
    {
        private String _PAth;
        private String Qry;
        private String _filterAttribute;
        DataTable dt = new DataTable();
        public LDAPCheckUSER(String path)
        {
            _PAth = path;
        }
        public bool CheckUserTEST(string UserName, string fid, string ScreenName)
        {
            Write(ScreenName + ":- CheckProfile() Start...");
            //string Qry = string.Empty;
            int COUNT1 = 0;
            Qry = "SELECT count(1) FROM RECON_USER_INFORMATION  WHERE USER_NAME='" + UserName.ToUpper() + "'";
            if (HttpContext.Current.Session["GENERAL_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                COUNT1 = Convert.ToInt32(DAL.ReturnScalar(Qry, CommandType.Text).ToString());

            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                COUNT1 = Convert.ToInt32(DAL.ReturnScalar(Qry, CommandType.Text).ToString());
            }
            if (COUNT1 == 0)
            {
                return true;
            }
            return false;
        }
        public bool CheckUser(string UserName, string domain, string domainusername, string password, string FIN_id, string ScreenName)
        {
            
            try
            {//Bind to the native AdsObject to force authentication.               
                DirectoryEntry searchRoot = new DirectoryEntry(domain, domainusername, password, AuthenticationTypes.Secure);
                DirectorySearcher search = new DirectorySearcher(searchRoot);
                search.Filter = "(SAMAccountName=" + UserName + ")";
                search.PropertiesToLoad.Add("cn");
                SearchResult result = search.FindOne();
                if (result != null)
                {
                    Write(ScreenName + " -- Finish Check Registred");
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                //throw new Exception("Error authenticating user. " + ex.Message);
                Write("Error authenticating user. " + ex.Message);
                return false;
            }          
            return false;
        }
    }
}


