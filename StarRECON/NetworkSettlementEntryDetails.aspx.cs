using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Data.OracleClient;
using Microsoft.Reporting.WebForms;
using Recon_TaskOperations;
using System.Data;
using System.Text;
using System.IO;
using Recon_Common;
using ReconDAL;
using iTextSharp;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Threading.Tasks;
using iTextSharp.text;
using iTextSharp.text.html.simpleparser;
using StarRecon;
using System.Web.UI.WebControls;
using Recon_Configuration;
using System.Configuration;
using System.Xml;

namespace StarRECON
{
    public partial class NetworkSettlementEntryDetails : System.Web.UI.Page
    {
        Config_Networksettlentry settleentry = new Config_Networksettlentry();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
               // settleentry.GridPopulationall(SettlementGrid);
            }
        }


        protected void btnfilter_Click(object sender, EventArgs e)
        {
            string Msg = string.Empty;
            settleentry.GridPopulation(SettlementGrid, Session["FinId"].ToString(), txtFromDate.Text, txtToDate.Text, ddlnetworkname.SelectedItem.Text);
            SettlementGrid.Visible = true; ;
        }

        protected void SettlementGrid_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Delete")
            {
               int ID = Convert.ToInt32(e.CommandArgument);
               Delete(ID);                
                //SettlementGrid.Visible = false;
                txtFromDate.Text = "";
                txtToDate.Text = "";
                ddlnetworkname.SelectedValue = "0";
                //settleentry.GridPopulationall(SettlementGrid);
                settleentry.GridPopulation(SettlementGrid, Session["FinId"].ToString(), txtFromDate.Text, txtToDate.Text, ddlnetworkname.SelectedItem.Text);
            }
        }
        public void Delete(int RowID)
        {
            settleentry.deleteSettlementdetails(HttpContext.Current.Session["FinID"].ToString(), RowID, ddlnetworkname.SelectedItem.Text);
           
            settleentry.GridPopulationall(SettlementGrid);
            lblTerminalVal.Text = "";
            lblTerminalVal.Text = "Settlement Details Deleted sucessfully";
        }

        protected void Btnexport_Click(object sender, EventArgs e)
        {
            char quates = '\'';
            Response.ClearContent();
            Response.Buffer = true;
            DataTable dt = new DataTable();
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "\"" + "Network Settlement Details" + ".xls" + "\""));
            Response.ContentType = "application/ms-excel";
            dt = settleentry.exportGridPopulationall();
            string str = string.Empty;
            foreach (DataColumn dtcol in dt.Columns)
            {
                Response.Write(str + dtcol.ColumnName);
                str = "\t";
            }
            Response.Write("\n");
            foreach (DataRow dr in dt.Rows)
            {
                str = "";
                for (int j = 0; j < dt.Columns.Count; j++)
                {
                    Response.Write(str + quates.ToString().Trim() + Convert.ToString(dr[j]));
                    str = "\t";
                }
                Response.Write("\n");
            }
            Response.End();
        }

        protected void btnxml_Click(object sender, EventArgs e)
        {
            SingleCreditXMLSettleEntry();
        }
        private void SingleCreditXMLSettleEntry()
        {
            string postingno = DateTime.Now.ToString("ddMMyyHHmmss");
            try
            {
                DataTable dt = new DataTable();
                DataTable dt2 = new DataTable();
                dt = settleentry.Gridposting(SettlementGrid, Session["FinId"].ToString(), txtFromDate.Text, txtToDate.Text, ddlnetworkname.SelectedItem.Text);

                dt2 = Convertdatatable(dt);
                        postingno = DateTime.Now.ToString("ddMMyyHHmmss");
                        Write("SingleCreditXML");
                        XmlTextWriter xmlwriter = new XmlTextWriter(Server.MapPath(@"Files\Adjustment\Request\" + postingno + ".XML"), Encoding.UTF8);
                        xmlwriter.Formatting = Formatting.Indented;
                        xmlwriter.WriteStartDocument();
                        string header = @"""http://schemas.xmlsoap.org/soap/envelope/""";
                        header = header.Replace("\\", "").Replace("\"", "");
                        xmlwriter.WriteStartElement("soapenv:Envelope");
                        xmlwriter.WriteAttributeString("xmlns:soapenv", header);
                        string rec = @"""http://temenos.com/RECON""";
                        rec = rec.Replace("\\", "").Replace("\"", "");
                        xmlwriter.WriteAttributeString("xmlns:rec", rec);
                        string fun = "http://temenos.com/FUNDSTRANSFERBOAACTFRFTHPEBA";
                        fun = fun.Replace("\\", "").Replace("\"", "");
                        xmlwriter.WriteAttributeString("xmlns:fun", fun);
                        xmlwriter.WriteElementString("soapenv:Header", "");
                        xmlwriter.WriteStartElement("soapenv:Body");                                 
                        xmlwriter.WriteStartElement("rec:RECONB");
                        xmlwriter.WriteStartElement("WebRequestCommon");
                        //xmlwriter.WriteStartElement(text4);
                        xmlwriter.WriteElementString("company", ConfigurationManager.AppSettings["company"]);
                        xmlwriter.WriteElementString("password", ConfigurationManager.AppSettings["password"]);
                        xmlwriter.WriteElementString("userName", ConfigurationManager.AppSettings["userName"]);
                        xmlwriter.WriteEndElement();
                        xmlwriter.WriteStartElement("OfsFunction");
                        xmlwriter.WriteEndElement();                   
                        xmlwriter.WriteStartElement("FUNDSTRANSFERBOAACTFRFTHPEBAType");
                        xmlwriter.WriteAttributeString("id", "");
                        for (int i = 0; i < dt2.Rows.Count; i++)
                        {
                            DataTable dtt = Getaccno(dt2.Rows[i]["Column1"].ToString(), dt2.Rows[i]["Column2"].ToString(), ddlnetworkname.SelectedItem.Text);
                            if (dtt.Rows.Count > 0)
                            {

                                xmlwriter.WriteElementString("fun:DEBITACCTNO", dtt.Rows[0]["DR_ACC"].ToString());
                                xmlwriter.WriteElementString("fun:DEBITCURRENCY", dtt.Rows[0]["DR_CIURRENCY_CODE"].ToString());
                                xmlwriter.WriteElementString("fun:DEBITAMOUNT", dt2.Rows[i]["Column2"].ToString().Replace(",", ""));
                                xmlwriter.WriteElementString("fun:DEBITVALUEDATE", "");
                                xmlwriter.WriteElementString("fun:DEBITTHEIRREF", dt2.Rows[i]["Column1"].ToString());
                                xmlwriter.WriteElementString("fun:CREDITTHEIRREF", dt2.Rows[i]["Column1"].ToString());
                                xmlwriter.WriteElementString("fun:CREDITACCTNO", dtt.Rows[0]["CR_ACC"].ToString());
                                xmlwriter.WriteElementString("fun:CREDITCURRENCY", dtt.Rows[0]["CR_CIURRENCY_CODE"].ToString());
                                xmlwriter.WriteElementString("fun:CREDITAMOUNT", dt2.Rows[i]["Column2"].ToString().Replace(",", ""));
                                xmlwriter.WriteElementString("fun:CREDITVALUEDATE", "");
                            }
                            
                        }
                        xmlwriter.WriteStartElement("fun:gORDERINGCUST");
                        xmlwriter.WriteAttributeString("g", "1");
                        xmlwriter.WriteElementString("fun:ORDERINGCUST", Session["UserName"].ToString());
                        xmlwriter.WriteEndElement();
                        xmlwriter.WriteEndElement();
                        xmlwriter.WriteEndElement();
                        xmlwriter.WriteEndElement();
                        xmlwriter.WriteEndElement();
                        xmlwriter.WriteEndDocument();
                        xmlwriter.Flush();
                        xmlwriter.Close();
                        Write(" End SingleCreditXML");
                        OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                        string Qry = "INSERT INTO RECON_DIRECT_POSTING (POSTING_ID,POSTING_FILENAME,TXN_DATE,NETWORK_NAME,STATUS,CREATED_USER,CREATED_DATE,ADJUST_TYPE) VALUES('" + postingno + "','" + postingno + ".XML','" + txtFromDate.Text + "','" + ddlnetworkname.SelectedItem.Text + "','PENDING','" + Session["UserName"].ToString() + "',SYSDATE,'SINGLE-NETWORKENTRY')";
                        DAL.ExecuteDML(Qry, CommandType.Text);
                        //SaveTxn(DEBIT_ACC);
                  
                
                lblTerminalVal.Visible = true;
               lblTerminalVal.Text = "Posting file generated successfully";

            }
            catch (Exception ex)
            {
                if (File.Exists(Server.MapPath(@"Files\Adjustment\Request\" + postingno + ".XML")))
                {
                    // If file found, delete it    
                    File.Delete(Server.MapPath(@"Files\Adjustment\Request\" + postingno + ".XML"));

                }
                Write(ex.ToString());
            }

        }


        public DataTable Convertdatatable(DataTable dt)
        {
            //DataTable dt = (DataTable)ViewState["dt"];
            
               
                DataTable dt2 = new DataTable();
                for (int i = 0; i <= dt.Rows.Count; i++)
                {
                    dt2.Columns.Add();
                }
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    dt2.Rows.Add();
                    dt2.Rows[i][0] = dt.Columns[i].ColumnName;
                }
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    for (int j = 0; j < dt.Rows.Count; j++)
                    {
                        dt2.Rows[i][j + 1] = dt.Rows[j][i];
                    }
                }
                return dt2;
            
        }


        public void Write(string messgeText)
        {
            if (HttpContext.Current.Session["LogFileName"] != null)
                using (StreamWriter w = File.AppendText(HttpContext.Current.Session["LogFileName"].ToString().Trim()))
                {
                    w.WriteLine("{0} {1} : {2} ", DateTime.Now.ToLongTimeString(), DateTime.Now.ToLongDateString(), messgeText);
                    w.Flush();
                    w.Close();
                }
            else
                HttpContext.Current.Response.Redirect("Default.aspx");
        }


        public DataTable Getaccno(string descrption, string amount, string network)
        {
            DataTable dt = new DataTable();
            string sign, Query;
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                if (HttpContext.Current.Session["MODE"].ToString() == "D")
                {
                    if (amount.Contains("-"))
                    {
                        sign = "NEGATIVE";
                       
                    }
                    else
                    {
                        sign = "POSTIVE";
                    }
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    Query = "SELECT * FROM RECON_NETWORK_SETTLEMENTACCNO  WHERE DESCRIPTION='" + descrption + "' and NETWORK_NAME='" + network + "' and SIGN='" + sign + "'";
                    DAL.ReturnDataTable(Query, CommandType.Text, dt);
                }                
            }
            return dt;
        }
    }
}