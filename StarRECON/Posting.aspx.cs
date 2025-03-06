using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Common;
using System.IO;
using System.Data;
using ReconDAL;
using System.Data.OracleClient;
using System.Text;
using System.Xml;
using System.Configuration;

namespace StarRECON
{
    public partial class Posting : System.Web.UI.Page
    {
        ActivityLog objAct = new ActivityLog();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            if (!IsPostBack)
            {
                txtpostnum.Text = DateTime.Now.ToString("ddMMyyHHmmss");
                objAct.BindFinancial(ddlFinName, "directposting.aspx", false);
                // ddldebitAcc.Items.Clear();
                //ddldebitAcc.Items.Insert(0, new ListItem("Select", "0"));

                lblMsg.Text = "";
                // GridPopulation(grvdirectposting, "F2");

            }
        }

        protected void btngettxn_Click(object sender, EventArgs e)
        {
            try
            {
                //if (CheckTxn(txtfromdate.Text, Txttodate.Text, Dropdevicetype.SelectedItem.Text, Dropnetwork.SelectedItem.Text) == 0)
                //{
                DataTable Txndetail = new DataTable();

                if (Dropnetwork.SelectedItem.Text == "VISA" || Dropnetwork.SelectedItem.Text == "MASTER" || Dropnetwork.SelectedItem.Text == "CUP" || Dropnetwork.SelectedItem.Text == "BOA" || Dropnetwork.SelectedItem.Text == "ENS" || Dropnetwork.SelectedItem.Text == "BILLPY")
                {
                    if (Dropdevicetype.SelectedItem.Text == "----Select----")
                    {

                        lblMsg.Visible = true;
                        lblMsg.Text = "Please select device type";
                        return;
                    }
                }

                Txndetail = GetTxndetails(txtfromdate.Text, Txttodate.Text, Dropdevicetype.SelectedItem.Text, Dropnetwork.SelectedItem.Text);
                Gridtxn.Visible = true;
                Gridtxn.DataSource = Txndetail;
                Gridtxn.DataBind();

            }
            catch (Exception ex)
            {
                ex.ToString();
                Write(ex.ToString());
                lblMsg.Text = ex.ToString();
            }
        }
        protected void btnGetPosting_Click(object sender, EventArgs e)
        {
            Write("btnGetPosting_Click");
            try
            {
                GetPostingData();
            }
            catch (Exception ex)
            {
                Write(ex.Message);
            }
        }
        private int CheckTxn(string fromdate, string todate, string device, string network, string debitacc)
        {
            Write("CheckTxn");
            string where = string.Empty;
            if (network == "BOA" || network == "VISA" || network == "MASTER" || network == "CUP" || network == "ENS" ||  network == "BILLPY")
                where = " AND DEVICE_TYPE='" + device + "'";
            string Qry = "SELECT COUNT(1) FROM RECON_DIRECT_POSTING WHERE TXN_DATE BETWEEN UPPER('" + fromdate + "') AND UPPER('" + todate + "') AND NETWORK_NAME='" + network + "' AND DEBIT_ACC_NO='" + debitacc + "' " + where;
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            int count = Convert.ToInt32(DAL.ReturnScalar(Qry, CommandType.Text));
            return count;
        }

        protected void btnxml_Click(object sender, EventArgs e)
        {

            Write("btnxml_Click");
            try
            {
                //string debitAcc = string.Empty;
                int count = 0;
                foreach (GridViewRow grRow in Gridtxn.Rows)
                {
                    if (((CheckBox)grRow.FindControl("rbView")).Checked == true)
                    {
                        count++;
                    }
                }
                if (count>0)
                {
                  
                        if (ddlAdjtype.SelectedItem.Text == "Single")
                        {
                            SingleCreditXML();
                        }
                        if (ddlAdjtype.SelectedItem.Text == "Bulk Credit")
                        {
                            BulkCreditXML();
                        }
                        if (ddlAdjtype.SelectedItem.Text == "Bulk Debit")
                        {
                            BulkDebitXML();
                        }
                        DataTable Txndetail = new DataTable();
                        Txndetail = GetTxndetails(txtfromdate.Text, Txttodate.Text, Dropdevicetype.SelectedItem.Text, Dropnetwork.SelectedItem.Text);
                        Gridtxn.Visible = true;
                        Gridtxn.DataSource = Txndetail;
                        Gridtxn.DataBind();
            
                   
                }
                else
                {
                    lblMsg.Visible = true;
                    lblMsg.Text = "Select transaction to processed...";
                }
            }
            catch (Exception ex)
            {
               
                Write(ex.ToString());
            }
        }

        private void GetPostingData()
        {
            DataTable dt = new DataTable();
            Write("Getting Posting data");
            string Qry = "SELECT POSTING_ID,POSTING_FILENAME,DEBIT_ACC_NO,LISTAGG(CREDIT_AC_NO,',') WITHIN GROUP (ORDER BY CREDIT_AC_NO) AS CREDIT_ACC,SUM(TXN_AMOUNT) AS DEBIT_AMOUNT,STATUS,CBS_RESPONSE,TRANSACTION_ID AS CBS_TXN_ID FROM RECON_DIRECT_POSTING WHERE TXN_DATE BETWEEN UPPER('" + txtfromdate.Text + "') AND UPPER('" + Txttodate.Text + "') AND ADJUST_TYPE='BULK CREDIT' GROUP BY POSTING_ID,POSTING_FILENAME,DEBIT_ACC_NO,STATUS,CBS_RESPONSE,TRANSACTION_ID" +
                         " UNION SELECT POSTING_ID,POSTING_FILENAME,LISTAGG(DEBIT_ACC_NO,',') WITHIN GROUP (ORDER BY DEBIT_ACC_NO)  AS DEBIT_ACC_NO,CREDIT_AC_NO AS CREDIT_ACC,SUM(TXN_AMOUNT) AS DEBIT_AMOUNT,STATUS,CBS_RESPONSE,TRANSACTION_ID AS CBS_TXN_ID FROM RECON_DIRECT_POSTING WHERE TXN_DATE BETWEEN UPPER('" + txtfromdate.Text + "') AND UPPER('" + Txttodate.Text + "') AND ADJUST_TYPE='BULK DEBIT' GROUP BY POSTING_ID,POSTING_FILENAME,CREDIT_AC_NO,STATUS,CBS_RESPONSE,TRANSACTION_ID" +
                         " UNION SELECT POSTING_ID,POSTING_FILENAME,DEBIT_ACC_NO,CREDIT_AC_NO AS CREDIT_ACC,TXN_AMOUNT AS DEBIT_AMOUNT,STATUS,CBS_RESPONSE,TRANSACTION_ID AS CBS_TXN_ID FROM RECON_DIRECT_POSTING WHERE TXN_DATE BETWEEN UPPER('" + txtfromdate.Text + "') AND UPPER('" + Txttodate.Text + "') AND ADJUST_TYPE='SINGLE'";
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            DAL.ReturnDataTable(Qry, CommandType.Text, dt);
            grdPosting.DataSource = dt;
            grdPosting.DataBind();

        }

        private int CheckPosting(string txtpostnum)
        {
            Write("CheckPosting");
            string Qry = "SELECT COUNT(1) FROM RECON_DIRECT_POSTING WHERE POSTING_ID='" + txtpostnum + "'";
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            int count = Convert.ToInt32(DAL.ReturnScalar(Qry, CommandType.Text));
            return count;
        }

        private void SingleCreditXML()
        {
            try
            {
                foreach (GridViewRow grRow in Gridtxn.Rows)
                {
                    if (((CheckBox)grRow.FindControl("rbView")).Checked == true)
                    {
                        txtpostnum.Text = DateTime.Now.ToString("ddMMyyHHmmss");

                        Write("SingleCreditXML");
                        XmlTextWriter xmlwriter = new XmlTextWriter(Server.MapPath(@"Files\Adjustment\Request\" + txtpostnum.Text + ".XML"), Encoding.UTF8);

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

                        //xmlwriter.WriteStartElement("ns1:CREATEMJRNLBOOK_FSFS_REQ");
                        //xmlwriter.WriteAttributeString("xmlns:ns1", Text3);

                        //xmlwriter.WriteStartElement("CREATEMJRNLBOOK_FSFS_REQ");
                        //xmlwriter.WriteAttributeString("xmlns:xsi", Text1);
                        //xmlwriter.WriteAttributeString("xmlns:xsd", Text2);           
                        xmlwriter.WriteStartElement("rec:RECONB");
                        xmlwriter.WriteStartElement("WebRequestCommon");
                        //xmlwriter.WriteStartElement(text4);
                        xmlwriter.WriteElementString("company", ConfigurationManager.AppSettings["company"]);
                        xmlwriter.WriteElementString("password", ConfigurationManager.AppSettings["password"]);
                        xmlwriter.WriteElementString("userName", ConfigurationManager.AppSettings["userName"]);
                        xmlwriter.WriteEndElement();
                        xmlwriter.WriteStartElement("OfsFunction");
                        xmlwriter.WriteEndElement();
                        string DEBIT_ACC = string.Empty;
                        string DEVICE_TYPE = string.Empty;
                        DEBIT_ACC = grRow.Cells[4].Text.Replace("&nbsp;", "");
                        DEVICE_TYPE = grRow.Cells[14].Text.Replace("&nbsp;", "");
                        if (grRow.Cells[2].Text.Replace("&nbsp;", "") == "BOA" && DEVICE_TYPE=="ATM")
                        {
                            DEBIT_ACC = ConfigurationManager.AppSettings["OnusRetract"].ToString() + grRow.Cells[4].Text.Replace("&nbsp;", "").Substring(8);
                        }
                        if (grRow.Cells[2].Text.Replace("&nbsp;", "") == "ENS" && grRow.Cells[12].Text.Replace("&nbsp;", "") == "I" && DEVICE_TYPE == "ATM")
                        {
                            DEBIT_ACC = ConfigurationManager.AppSettings["EnsRetract"].ToString() + grRow.Cells[4].Text.Replace("&nbsp;", "").Substring(8);
                        }
                        if (grRow.Cells[2].Text.Replace("&nbsp;", "") == "ENS" && grRow.Cells[12].Text.Replace("&nbsp;", "") == "A" && DEVICE_TYPE == "ATM")
                        {
                            DEBIT_ACC = ConfigurationManager.AppSettings["EnsAcqRetract"].ToString() + grRow.Cells[4].Text.Replace("&nbsp;", "").Substring(8);
                        }



                        xmlwriter.WriteStartElement("FUNDSTRANSFERBOAACTFRFTHPEBAType");
                        xmlwriter.WriteAttributeString("id", "");
                        xmlwriter.WriteElementString("fun:DEBITACCTNO", DEBIT_ACC);
                        xmlwriter.WriteElementString("fun:DEBITCURRENCY", grRow.Cells[3].Text.Replace("&nbsp;", ""));
                        xmlwriter.WriteElementString("fun:DEBITAMOUNT", grRow.Cells[6].Text.Replace("&nbsp;", ""));
                        xmlwriter.WriteElementString("fun:DEBITVALUEDATE", "");
                        xmlwriter.WriteElementString("fun:DEBITTHEIRREF", grRow.Cells[13].Text.Replace("&nbsp;", ""));
                        xmlwriter.WriteElementString("fun:CREDITTHEIRREF", grRow.Cells[2].Text.Replace("&nbsp;", ""));
                        xmlwriter.WriteElementString("fun:CREDITACCTNO", grRow.Cells[5].Text.Replace("&nbsp;", ""));
                        xmlwriter.WriteElementString("fun:CREDITCURRENCY", grRow.Cells[7].Text.Replace("&nbsp;", ""));
                        xmlwriter.WriteElementString("fun:CREDITAMOUNT", "");
                        xmlwriter.WriteElementString("fun:CREDITVALUEDATE", "");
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
                        string Qry = "INSERT INTO RECON_DIRECT_POSTING VALUES('" + grRow.Cells[13].Text.Replace("&nbsp;", "") + "','" + txtpostnum.Text + "','" + txtpostnum.Text + ".XML','" + grRow.Cells[1].Text.Replace("&nbsp;", "") + "','" + grRow.Cells[2].Text.Replace("&nbsp;", "") + "','" + grRow.Cells[14].Text.Replace("&nbsp;", "") + "','" + DEBIT_ACC + "','" + grRow.Cells[5].Text.Replace("&nbsp;", "") + "','PENDING','','" + Session["UserName"].ToString() + "',SYSDATE,'','','','" + grRow.Cells[6].Text.Replace("&nbsp;", "") + "','" + grRow.Cells[9].Text.Replace("&nbsp;", "") + "','','','SINGLE')";
                        DAL.ExecuteDML(Qry, CommandType.Text);
                        string id = grRow.Cells[13].Text.Replace("&nbsp;", "");
                        string Query = "INSERT INTO RECON_ADJUSTMENT_ENTRY SELECT * FROM (SELECT * FROM RECON_HOST_MATCHED_F2 WHERE TXN_UNIQUE_ID IN (" + id + ") UNION SELECT * FROM RECON_HOST_PENDING_F2 WHERE TXN_UNIQUE_ID IN (" + id + ")) ";
                        DAL.ExecuteDML(Query, CommandType.Text);
                        Query = "DELETE FROM RECON_HOST_MATCHED_F2 WHERE TXN_UNIQUE_ID='" + id + "'";
                        DAL.ExecuteDML(Query, CommandType.Text);
                        Query = "DELETE FROM RECON_HOST_PENDING_F2 WHERE TXN_UNIQUE_ID='" + id + "'";
                        DAL.ExecuteDML(Query, CommandType.Text);
                        //SaveTxn(DEBIT_ACC);
                    }
                }
                lblMsg.Visible = true;
                lblMsg.Text = "Posting file generated successfully";
                
            }
            catch (Exception ex) {
                if (File.Exists(Server.MapPath(@"Files\Adjustment\Request\" + txtpostnum.Text + ".XML")))
                {
                    // If file found, delete it    
                    File.Delete(Server.MapPath(@"Files\Adjustment\Request\" + txtpostnum.Text + ".XML"));

                }
                Write(ex.ToString());
            }
            
        }



        private void SingleCreditXMLSettleEntry()
        {
            try
            {
                foreach (GridViewRow grRow in Gridtxn.Rows)
                {
                    if (((CheckBox)grRow.FindControl("rbView")).Checked == true)
                    {
                        txtpostnum.Text = DateTime.Now.ToString("ddMMyyHHmmss");

                        Write("SingleCreditXML");
                        XmlTextWriter xmlwriter = new XmlTextWriter(Server.MapPath(@"Files\Adjustment\Request\" + txtpostnum.Text + ".XML"), Encoding.UTF8);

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

                        //xmlwriter.WriteStartElement("ns1:CREATEMJRNLBOOK_FSFS_REQ");
                        //xmlwriter.WriteAttributeString("xmlns:ns1", Text3);

                        //xmlwriter.WriteStartElement("CREATEMJRNLBOOK_FSFS_REQ");
                        //xmlwriter.WriteAttributeString("xmlns:xsi", Text1);
                        //xmlwriter.WriteAttributeString("xmlns:xsd", Text2);           
                        xmlwriter.WriteStartElement("rec:RECONB");
                        xmlwriter.WriteStartElement("WebRequestCommon");
                        //xmlwriter.WriteStartElement(text4);
                        xmlwriter.WriteElementString("company", ConfigurationManager.AppSettings["company"]);
                        xmlwriter.WriteElementString("password", ConfigurationManager.AppSettings["password"]);
                        xmlwriter.WriteElementString("userName", ConfigurationManager.AppSettings["userName"]);
                        xmlwriter.WriteEndElement();
                        xmlwriter.WriteStartElement("OfsFunction");
                        xmlwriter.WriteEndElement();
                        string DEBIT_ACC = string.Empty;
                        DEBIT_ACC = grRow.Cells[4].Text.Replace("&nbsp;", "");

                        if (grRow.Cells[2].Text.Replace("&nbsp;", "") == "BOA")
                        {
                            DEBIT_ACC = ConfigurationManager.AppSettings["OnusRetract"].ToString() + grRow.Cells[4].Text.Replace("&nbsp;", "").Substring(8);
                        }
                        if (grRow.Cells[2].Text.Replace("&nbsp;", "") == "ENS" && grRow.Cells[12].Text.Replace("&nbsp;", "") == "I")
                        {
                            DEBIT_ACC = ConfigurationManager.AppSettings["EnsRetract"].ToString() + grRow.Cells[4].Text.Replace("&nbsp;", "").Substring(8);
                        }
                        if (grRow.Cells[2].Text.Replace("&nbsp;", "") == "ENS" && grRow.Cells[12].Text.Replace("&nbsp;", "") == "A")
                        {
                            DEBIT_ACC = ConfigurationManager.AppSettings["EnsAcqRetract"].ToString() + grRow.Cells[4].Text.Replace("&nbsp;", "").Substring(8);
                        }



                        xmlwriter.WriteStartElement("FUNDSTRANSFERBOAACTFRFTHPEBAType");
                        xmlwriter.WriteAttributeString("id", "");
                        xmlwriter.WriteElementString("fun:DEBITACCTNO", DEBIT_ACC);
                        xmlwriter.WriteElementString("fun:DEBITCURRENCY", grRow.Cells[3].Text.Replace("&nbsp;", ""));
                        xmlwriter.WriteElementString("fun:DEBITAMOUNT", grRow.Cells[6].Text.Replace("&nbsp;", ""));
                        xmlwriter.WriteElementString("fun:DEBITVALUEDATE", "");
                        xmlwriter.WriteElementString("fun:DEBITTHEIRREF", grRow.Cells[13].Text.Replace("&nbsp;", ""));
                        xmlwriter.WriteElementString("fun:CREDITTHEIRREF", grRow.Cells[2].Text.Replace("&nbsp;", ""));
                        xmlwriter.WriteElementString("fun:CREDITACCTNO", grRow.Cells[5].Text.Replace("&nbsp;", ""));
                        xmlwriter.WriteElementString("fun:CREDITCURRENCY", grRow.Cells[7].Text.Replace("&nbsp;", ""));
                        xmlwriter.WriteElementString("fun:CREDITAMOUNT", "");
                        xmlwriter.WriteElementString("fun:CREDITVALUEDATE", "");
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
                        string Qry = "INSERT INTO RECON_DIRECT_POSTING VALUES('" + grRow.Cells[13].Text.Replace("&nbsp;", "") + "','" + txtpostnum.Text + "','" + txtpostnum.Text + ".XML','" + grRow.Cells[1].Text.Replace("&nbsp;", "") + "','" + grRow.Cells[2].Text.Replace("&nbsp;", "") + "','" + grRow.Cells[14].Text.Replace("&nbsp;", "") + "','" + DEBIT_ACC + "','" + grRow.Cells[5].Text.Replace("&nbsp;", "") + "','PENDING','','" + Session["UserName"].ToString() + "',SYSDATE,'','','','" + grRow.Cells[6].Text.Replace("&nbsp;", "") + "','" + grRow.Cells[9].Text.Replace("&nbsp;", "") + "','','','SINGLE')";
                        DAL.ExecuteDML(Qry, CommandType.Text);
                        string id = grRow.Cells[13].Text.Replace("&nbsp;", "");
                        string Query = "INSERT INTO RECON_ADJUSTMENT_ENTRY SELECT * FROM (SELECT * FROM RECON_HOST_MATCHED_F2 WHERE TXN_UNIQUE_ID IN (" + id + ") UNION SELECT * FROM RECON_HOST_PENDING_F2 WHERE TXN_UNIQUE_ID IN (" + id + ")) ";
                        DAL.ExecuteDML(Query, CommandType.Text);
                        Query = "DELETE FROM RECON_HOST_MATCHED_F2 WHERE TXN_UNIQUE_ID='" + id + "'";
                        DAL.ExecuteDML(Query, CommandType.Text);
                        Query = "DELETE FROM RECON_HOST_PENDING_F2 WHERE TXN_UNIQUE_ID='" + id + "'";
                        DAL.ExecuteDML(Query, CommandType.Text);
                        //SaveTxn(DEBIT_ACC);
                    }
                }
                lblMsg.Visible = true;
                lblMsg.Text = "Posting file generated successfully";

            }
            catch (Exception ex)
            {
                if (File.Exists(Server.MapPath(@"Files\Adjustment\Request\" + txtpostnum.Text + ".XML")))
                {
                    // If file found, delete it    
                    File.Delete(Server.MapPath(@"Files\Adjustment\Request\" + txtpostnum.Text + ".XML"));

                }
                Write(ex.ToString());
            }

        }



        //private void SaveTxn(string debit_acc)
        //{
        //    Write(" Start SaveTxn");
        //    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
        //    foreach (DataRow dr in dt.Rows)
        //    {
        //        string Qry = "INSERT INTO RECON_DIRECT_POSTING VALUES('" + dr[0].ToString() + "','" + txtpostnum.Text + "','" + txtpostnum.Text + ".XML','" + dr[1].ToString() + "','" + dr[8].ToString() + "','" + dr[13].ToString() + "','" + debit_acc + "','" + dr[9].ToString() + "','PENDING','','" + Session["UserName"].ToString() + "',SYSDATE,'','','','" + dr[7].ToString() + "','" + dr[3].ToString() + "','','')";

        //        DAL.ExecuteDML(Qry, CommandType.Text);

        //    }

        //    List<Decimal> txn_unique_id = dt.AsEnumerable()
        //                  .Select(r => r.Field<decimal>("TXN_UNIQUE_ID"))
        //                  .ToList();
        //    string id = string.Join(",", txn_unique_id);
        //    string Query = "INSERT INTO RECON_ADJUSTMENT_ENTRY SELECT * FROM (SELECT * FROM RECON_HOST_MATCHED_F2 WHERE TXN_UNIQUE_ID IN (" + id + ") UNION SELECT * FROM RECON_HOST_PENDING_F2 WHERE TXN_UNIQUE_ID IN (" + id + ")) ";
        //    DAL.ExecuteDML(Query, CommandType.Text);
        //    txtpostnum.Text = DateTime.Now.ToString("ddMMyyHHmmss");
        //    Write(" End SaveTxn");
        //}

        private void BulkCreditXML()
        {
            try
            {
             OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            txtpostnum.Text = DateTime.Now.ToString("ddMMyyHHmmss");
            if(CheckPosting(txtpostnum.Text)==0)
            {
                Write(" Start BulkCreditXML");
                string debitAcc = string.Empty;
                string debitCurrency = string.Empty;
                decimal debitAmmount = 0;
                foreach (GridViewRow grRow in Gridtxn.Rows)
                {
                    if (((CheckBox)grRow.FindControl("rbView")).Checked == true)
                    {
                        if(string.IsNullOrEmpty(debitAcc) || (!string.IsNullOrEmpty(debitAcc) && debitAcc==grRow.Cells[4].Text.Replace("&nbsp;", "")))
                        {
                        debitAcc = grRow.Cells[4].Text.Replace("&nbsp;", "");
                        debitCurrency = grRow.Cells[3].Text.Replace("&nbsp;", "");
                        debitAmmount += Convert.ToDecimal(grRow.Cells[6].Text.Replace("&nbsp;", ""));
                        }
                        else
                        {
                            lblMsg.Text="Transaction Credit account should be same for bulk credit !!!";
                            lblMsg.Visible=true;
                            return;
                        }
                    }
                }
                foreach (GridViewRow grRow in Gridtxn.Rows)
                {
                    if (((CheckBox)grRow.FindControl("rbView")).Checked == true)
                    {
                        if (grRow.Cells[2].Text.Replace("&nbsp;", "") == "BOA" && grRow.Cells[14].Text.Replace("&nbsp;", "") == "ATM")
                        {
                            debitAcc = ConfigurationManager.AppSettings["OnusRetract"].ToString() + debitAcc.Substring(8);
                        }
                        if (grRow.Cells[2].Text.Replace("&nbsp;", "") == "ENS" && grRow.Cells[12].Text.Replace("&nbsp;", "") == "I" && grRow.Cells[14].Text.Replace("&nbsp;", "") == "ATM")
                        {
                            debitAcc = ConfigurationManager.AppSettings["EnsRetract"].ToString() + debitAcc.Substring(8);
                        }
                        if (grRow.Cells[2].Text.Replace("&nbsp;", "") == "ENS" && grRow.Cells[12].Text.Replace("&nbsp;", "") == "A" && grRow.Cells[14].Text.Replace("&nbsp;", "") == "ATM")
                        {
                            debitAcc = ConfigurationManager.AppSettings["EnsAcqRetract"].ToString() + debitAcc.Substring(8);
                        }
                        break;
                    }
                }
                Write("Test 1");
                        XmlTextWriter xmlwriter = new XmlTextWriter(Server.MapPath(@"Files\Adjustment\Request\" + txtpostnum.Text + ".XML"), Encoding.UTF8);
                        Write("Test 2");
                        xmlwriter.Formatting = Formatting.Indented;
                        Write("Test 3");
                        xmlwriter.WriteStartDocument();
                        Write("Test 4");
                        string header = @"""http://schemas.xmlsoap.org/soap/envelope/""";
                        header = header.Replace("\\", "").Replace("\"", "");
                        xmlwriter.WriteStartElement("soapenv:Envelope");
                        xmlwriter.WriteAttributeString("xmlns:soapenv", header);
                        string rec = @"""http://temenos.com/RECON""";
                        rec = rec.Replace("\\", "").Replace("\"", "");
                        xmlwriter.WriteAttributeString("xmlns:rec", rec);

                        string fun = "http://temenos.com/FTBULKCREDITACBOABULKCR2";
                        fun = fun.Replace("\\", "").Replace("\"", "");
                        xmlwriter.WriteAttributeString("xmlns:ftb", fun);
                        xmlwriter.WriteElementString("soapenv:Header", "");


                        xmlwriter.WriteStartElement("soapenv:Body");
                        xmlwriter.WriteStartElement("rec:RECON");
                        //xmlwriter.WriteStartElement("rec:RECON_Validate");
                        xmlwriter.WriteStartElement("WebRequestCommon");
                        xmlwriter.WriteElementString("company", ConfigurationManager.AppSettings["company"]);
                        xmlwriter.WriteElementString("password", ConfigurationManager.AppSettings["password"]);
                        xmlwriter.WriteElementString("userName", ConfigurationManager.AppSettings["userName"]);
                        xmlwriter.WriteEndElement();
                        xmlwriter.WriteStartElement("OfsFunction");
                        xmlwriter.WriteEndElement();
                        xmlwriter.WriteStartElement("FTBULKCREDITACBOABULKCR2Type");
                        xmlwriter.WriteAttributeString("id", "");
                        xmlwriter.WriteElementString("ftb:TRANSACTIONTYPE", "AC");
                        xmlwriter.WriteElementString("ftb:DRACCOUNT", debitAcc);
                        xmlwriter.WriteElementString("ftb:DRCURRENCY", debitCurrency);
                        xmlwriter.WriteElementString("ftb:DRAMOUNT", debitAmmount.ToString());
                        xmlwriter.WriteElementString("ftb:DRVALUEDATE", "");
                        xmlwriter.WriteStartElement("ftb:gCRACCOUNT");
                        xmlwriter.WriteAttributeString("g", "1");
                        int i = 0;
                        foreach (GridViewRow grRow in Gridtxn.Rows)
                        {
                            if (((CheckBox)grRow.FindControl("rbView")).Checked == true)
                            {
                            ++i;
                            xmlwriter.WriteStartElement("ftb:mCRACCOUNT");
                            xmlwriter.WriteAttributeString("m", "" + i + "");
                            xmlwriter.WriteElementString("ftb:CRACCOUNT", grRow.Cells[5].Text.Replace("&nbsp;", ""));
                            xmlwriter.WriteElementString("ftb:CRAMOUNT", grRow.Cells[6].Text.Replace("&nbsp;", ""));
                            xmlwriter.WriteElementString("ftb:OFSGENID", grRow.Cells[7].Text.Replace("&nbsp;", ""));
                            xmlwriter.WriteEndElement();

                                ////////
                               
                                string Qry = "INSERT INTO RECON_DIRECT_POSTING VALUES('" + grRow.Cells[13].Text.Replace("&nbsp;", "") + "','" + txtpostnum.Text + "','" + txtpostnum.Text + ".XML','" + grRow.Cells[1].Text.Replace("&nbsp;", "") + "','" + grRow.Cells[2].Text.Replace("&nbsp;", "") + "','" + grRow.Cells[14].Text.Replace("&nbsp;", "") + "','" + debitAcc + "','" + grRow.Cells[5].Text.Replace("&nbsp;", "") + "','PENDING','','" + Session["UserName"].ToString() + "',SYSDATE,'','','','" + grRow.Cells[6].Text.Replace("&nbsp;", "") + "','" + grRow.Cells[9].Text.Replace("&nbsp;", "") + "','','','BULK CREDIT')";
                                DAL.ExecuteDML(Qry, CommandType.Text);
                                string id = grRow.Cells[13].Text.Replace("&nbsp;", "");
                                 Qry = "INSERT INTO RECON_ADJUSTMENT_ENTRY SELECT * FROM (SELECT * FROM RECON_HOST_MATCHED_F2 WHERE TXN_UNIQUE_ID IN (" + id + ") UNION SELECT * FROM RECON_HOST_PENDING_F2 WHERE TXN_UNIQUE_ID IN (" + id + ")) ";
                                DAL.ExecuteDML(Qry, CommandType.Text);
                                //////////////
                            }
                        }
                        xmlwriter.WriteEndElement();
                        xmlwriter.WriteElementString("ftb:PROCESSINGDATE", "");
                        xmlwriter.WriteStartElement("ftb:gOVERRIDE");
                        xmlwriter.WriteAttributeString("g", "1");
                        xmlwriter.WriteElementString("ftb:OVERRIDE", "");
                        xmlwriter.WriteEndElement();
                        xmlwriter.WriteEndElement();
                        xmlwriter.WriteEndElement();
                        xmlwriter.WriteEndElement();
                        xmlwriter.WriteEndElement();
                        Write("Test 5");
                        xmlwriter.WriteEndDocument();
                        Write("Test 6");
                        xmlwriter.Flush();
                        Write("Test 7");
                        xmlwriter.Close();
                        Write("Test 8");
                         string Query = "DELETE FROM RECON_HOST_MATCHED_F2 WHERE TXN_UNIQUE_ID IN (SELECT TXN_UNIQUE_ID FROM RECON_DIRECT_POSTING WHERE POSTING_ID='"+txtpostnum.Text+"')";
                         DAL.ExecuteDML(Query, CommandType.Text);
                        Query = "DELETE FROM RECON_HOST_pending_F2 WHERE TXN_UNIQUE_ID IN (SELECT TXN_UNIQUE_ID FROM RECON_DIRECT_POSTING WHERE POSTING_ID='"+txtpostnum.Text+"')";
                        DAL.ExecuteDML(Query, CommandType.Text);
                        Write(" End BulkCreditXML");
                        //SaveTxn(dt, debitAcc);
                        lblMsg.Visible = true;
                        lblMsg.Text = "Posting file generated successfully";
                        Write("Test 9");
                 
            }
            }
            catch(Exception ex){
                if (File.Exists(Server.MapPath(@"Files\Adjustment\Request\" + txtpostnum.Text + ".XML")))
                {
                    // If file found, delete it    
                    File.Delete(Server.MapPath(@"Files\Adjustment\Request\" + txtpostnum.Text + ".XML"));

                }
                Write(ex.ToString());
                Write("Test 10");
            }
        }

        private void BulkDebitXML()
        {
            try
            {
             OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            txtpostnum.Text = DateTime.Now.ToString("ddMMyyHHmmss");
            if(CheckPosting(txtpostnum.Text)==0)
            {
                Write("Start BulkCreditXML");
                string creditAcc = string.Empty;
                string creditCurrency = string.Empty;
                decimal creditAmmount = 0;
                foreach (GridViewRow grRow in Gridtxn.Rows)
                {
                    if (((CheckBox)grRow.FindControl("rbView")).Checked == true)
                    {
                        if(string.IsNullOrEmpty(creditAcc) || (!string.IsNullOrEmpty(creditAcc) && creditAcc==grRow.Cells[5].Text.Replace("&nbsp;", "")))
                        {
                        creditAcc = grRow.Cells[5].Text.Replace("&nbsp;", "");
                        creditCurrency = grRow.Cells[7].Text.Replace("&nbsp;", "");
                        creditAmmount += Convert.ToDecimal(grRow.Cells[6].Text.Replace("&nbsp;", ""));
                        }
                        else
                        {
                            lblMsg.Text="Transaction Debit account should be same for bulk debit !!!";
                            lblMsg.Visible=true;
                            return;
                        }
                    }
                }
                //foreach (GridViewRow grRow in Gridtxn.Rows)
                //{
                //    if (((CheckBox)grRow.FindControl("rbView")).Checked == true)
                //    {
                //        if (grRow.Cells[2].Text.Replace("&nbsp;", "") == "BOA")
                //        {
                //            debitAcc = ConfigurationManager.AppSettings["OnusRetract"].ToString() + debitAcc.Substring(8);
                //        }
                //        if (grRow.Cells[2].Text.Replace("&nbsp;", "") == "ENS" && grRow.Cells[12].Text.Replace("&nbsp;", "") == "I")
                //        {
                //            debitAcc = ConfigurationManager.AppSettings["EnsRetract"].ToString() + debitAcc.Substring(8);
                //        }
                //        if (grRow.Cells[2].Text.Replace("&nbsp;", "") == "ENS" && grRow.Cells[12].Text.Replace("&nbsp;", "") == "A")
                //        {
                //            debitAcc = ConfigurationManager.AppSettings["EnsAcqRetract"].ToString() + debitAcc.Substring(8);
                //        }
                //        break;
                //    }
                //}
                Write("Test 1");
                        XmlTextWriter xmlwriter = new XmlTextWriter(Server.MapPath(@"Files\Adjustment\Request\" + txtpostnum.Text + ".XML"), Encoding.UTF8);
                        Write("Test 2");
                        xmlwriter.Formatting = Formatting.Indented;
                        Write("Test 3");
                        xmlwriter.WriteStartDocument();
                        Write("Test 4");
                        string header = @"""http://schemas.xmlsoap.org/soap/envelope/""";
                        header = header.Replace("\\", "").Replace("\"", "");
                        xmlwriter.WriteStartElement("soapenv:Envelope");
                        xmlwriter.WriteAttributeString("xmlns:soapenv", header);
                        string rec = @"""http://temenos.com/RECON""";
                        rec = rec.Replace("\\", "").Replace("\"", "");
                        xmlwriter.WriteAttributeString("xmlns:rec", rec);

                        string fun = "http://temenos.com/FTBULKDEBITACBOABULKDR2";
                        fun = fun.Replace("\\", "").Replace("\"", "");
                        xmlwriter.WriteAttributeString("xmlns:ftb", fun);
                        xmlwriter.WriteElementString("soapenv:Header", "");


                        xmlwriter.WriteStartElement("soapenv:Body");
                        xmlwriter.WriteStartElement("rec:RECOND");
                        //xmlwriter.WriteStartElement("rec:RECON_Validate");
                        xmlwriter.WriteStartElement("WebRequestCommon");
                        xmlwriter.WriteElementString("company", ConfigurationManager.AppSettings["company"]);
                        xmlwriter.WriteElementString("password", ConfigurationManager.AppSettings["password"]);
                        xmlwriter.WriteElementString("userName", ConfigurationManager.AppSettings["userName"]);
                        xmlwriter.WriteEndElement();
                        xmlwriter.WriteStartElement("OfsFunction");
                        xmlwriter.WriteEndElement();
                        xmlwriter.WriteStartElement("FTBULKDEBITACBOABULKDR2Type");
                        xmlwriter.WriteAttributeString("id", "");
                        xmlwriter.WriteElementString("ftb:TRANSACTIONTYPE", "AC");
                        xmlwriter.WriteStartElement("ftb:gDRACCOUNT");
                        xmlwriter.WriteAttributeString("g", "1");
                        int i = 0;
                        foreach (GridViewRow grRow in Gridtxn.Rows)
                        {
                            if (((CheckBox)grRow.FindControl("rbView")).Checked == true)
                            {
                                ++i;
                                xmlwriter.WriteStartElement("ftb:mDRACCOUNT");
                                xmlwriter.WriteAttributeString("m", "" + i + "");
                                xmlwriter.WriteElementString("ftb:DRACCOUNT", grRow.Cells[4].Text.Replace("&nbsp;", ""));
                                xmlwriter.WriteElementString("ftb:DRAMOUNT", grRow.Cells[6].Text.Replace("&nbsp;", ""));
                                xmlwriter.WriteElementString("ftb:OFSGENID", grRow.Cells[13].Text.Replace("&nbsp;", ""));
                                xmlwriter.WriteEndElement();

                                /////
                                ////////

                                string Qry = "INSERT INTO RECON_DIRECT_POSTING VALUES('" + grRow.Cells[13].Text.Replace("&nbsp;", "") + "','" + txtpostnum.Text + "','" + txtpostnum.Text + ".XML','" + grRow.Cells[1].Text.Replace("&nbsp;", "") + "','" + grRow.Cells[2].Text.Replace("&nbsp;", "") + "','" + grRow.Cells[14].Text.Replace("&nbsp;", "") + "','" + grRow.Cells[4].Text.Replace("&nbsp;", "") + "','" + grRow.Cells[5].Text.Replace("&nbsp;", "") + "','PENDING','','" + Session["UserName"].ToString() + "',SYSDATE,'','','','" + grRow.Cells[6].Text.Replace("&nbsp;", "") + "','" + grRow.Cells[9].Text.Replace("&nbsp;", "") + "','','','BULK DEBIT')";
                                DAL.ExecuteDML(Qry, CommandType.Text);
                                string id = grRow.Cells[13].Text.Replace("&nbsp;", "");
                                Qry = "INSERT INTO RECON_ADJUSTMENT_ENTRY SELECT * FROM (SELECT * FROM RECON_HOST_MATCHED_F2 WHERE TXN_UNIQUE_ID IN (" + id + ") UNION SELECT * FROM RECON_HOST_PENDING_F2 WHERE TXN_UNIQUE_ID IN (" + id + ")) ";
                                DAL.ExecuteDML(Qry, CommandType.Text);
                                //////////////
                            }
                        }
                            xmlwriter.WriteEndElement();
                            xmlwriter.WriteElementString("ftb:CRCURRENCY", creditCurrency);
                            xmlwriter.WriteElementString("ftb:CRACCOUNT",creditAcc);
                            xmlwriter.WriteElementString("ftb:CRAMOUNT", creditAmmount.ToString());
                            xmlwriter.WriteElementString("ftb:CRVALUEDATE", DateTime.Now.ToString("yyyyMMdd"));
                            //xmlwriter.WriteEndElement();

                       // xmlwriter.WriteEndElement();
                        xmlwriter.WriteElementString("ftb:PROCESSINGDATE", "");
                        xmlwriter.WriteStartElement("ftb:gOVERRIDE");
                        xmlwriter.WriteAttributeString("g", "1");
                        xmlwriter.WriteElementString("ftb:OVERRIDE", "");
                        xmlwriter.WriteEndElement();
                        xmlwriter.WriteEndElement();
                        xmlwriter.WriteEndElement();
                        xmlwriter.WriteEndElement();
                        xmlwriter.WriteEndElement();
                        Write("Test 5");
                        xmlwriter.WriteEndDocument();
                        Write("Test 6");
                        xmlwriter.Flush();
                        Write("Test 7");
                        xmlwriter.Close();
                        Write("Test 8");
                         string Query = "DELETE FROM RECON_HOST_MATCHED_F2 WHERE TXN_UNIQUE_ID IN (SELECT TXN_UNIQUE_ID FROM RECON_DIRECT_POSTING WHERE POSTING_ID='"+txtpostnum.Text+"')";
                         DAL.ExecuteDML(Query, CommandType.Text);
                        Query = "DELETE FROM RECON_HOST_pending_F2 WHERE TXN_UNIQUE_ID IN (SELECT TXN_UNIQUE_ID FROM RECON_DIRECT_POSTING WHERE POSTING_ID='"+txtpostnum.Text+"')";
                        DAL.ExecuteDML(Query, CommandType.Text);
                        Write(" End BulkCreditXML");
                        //SaveTxn(dt, debitAcc);
                        lblMsg.Visible = true;
                        lblMsg.Text = "Posting file generated successfully";
                        Write("Test 9");
            }
            }
            catch(Exception ex){
                if (File.Exists(Server.MapPath(@"Files\Adjustment\Request\" + txtpostnum.Text + ".XML")))
                {
                    // If file found, delete it    
                    File.Delete(Server.MapPath(@"Files\Adjustment\Request\" + txtpostnum.Text + ".XML"));

                }
                Write(ex.ToString());
                Write("Test 10");
            }
        }

        //private DataTable GetTxndetailsDBACC(string frmdate, string todate, string Device, string networkname, string debitAcc)
        //{
        //    Write("GetTxndetailsDBACC");
        //    DataTable dt = new DataTable();

        //    string Query = string.Empty;
        //    if (networkname == "BOA" || networkname == "ENS" || networkname == "CUP" || networkname == "VISA" || networkname == "MASTER")
        //    {
        //        if (Device == "ATM")
        //            Query = "SELECT A.TXN_UNIQUE_ID,TO_CHAR(TO_DATE(TXN_DATE,'DD-MON-YY'),'DD-MON-YY') AS TXN_DATE,PAN,REFNUM,AUTH_CODE,TRACE_NO,TXN_SETTLED_DATE,AMOUNT_SOURCE,NETWORK_NAME,AC_NUM1,AC_NUM2,NVL(RESERVE_4,'ETB') AS DEBIT_CURRENCY,NVL(RESERVE_6,'ETB') AS CREDIT_CURRENCY,DEVICE_TYPE,ACQ_ISS_FLAG FROM RECON_HOST_MATCHED_F2 A INNER JOIN RECON_HOST_DATA_F2 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID WHERE A.SWITCH_FLAG IS NULL AND A.DEVICE_TYPE IN('" + Device + "') AND A.TXN_DATE BETWEEN '" + frmdate + "' AND '" + todate + "' AND A.NETWORK_NAME = '" + networkname + "' AND AC_NUM2='" + debitAcc + "' UNION SELECT A.TXN_UNIQUE_ID,TO_CHAR(TO_DATE(TXN_DATE,'DD-MON-YY'),'DD-MON-YY') AS TXN_DATE,PAN,REFNUM,AUTH_CODE,TRACE_NO,TXN_SETTLED_DATE,AMOUNT_SOURCE,NETWORK_NAME,AC_NUM1,AC_NUM2,NVL(RESERVE_11,'ETB') AS DEBIT_CURRENCY,NVL(RESERVE_9,'ETB') AS CREDIT_CURRENCY,DEVICE_TYPE,ACQ_ISS_FLAG FROM RECON_HOST_PENDING_F2 A INNER JOIN RECON_HOST_DATA_F2 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID WHERE A.SWITCH_FLAG IS NULL AND  A.TXN_DATE BETWEEN '" + frmdate + "' AND '" + todate + "' AND A.NETWORK_NAME = '" + networkname + "' AND AC_NUM2='" + debitAcc + "'";
        //        if (Device == "FT")
        //            Query = "SELECT A.TXN_UNIQUE_ID,TO_CHAR(TO_DATE(TXN_DATE,'DD-MON-YY'),'DD-MON-YY') AS TXN_DATE,PAN,REFNUM,AUTH_CODE,TRACE_NO,TXN_SETTLED_DATE,AMOUNT_SOURCE,NETWORK_NAME,AC_NUM1,AC_NUM2,NVL(RESERVE_2,'ETB') AS DEBIT_CURRENCY,'ETB' AS CREDIT_CURRENCY,DEVICE_TYPE,ACQ_ISS_FLAG FROM RECON_HOST_PENDING_F2 A INNER JOIN RECON_HOST_DATA_F2 B ON A.TXN_UNIQUE_ID =B.TXN_UNIQUE_ID AND A.TXN_DATE BETWEEN '" + frmdate + "' AND '" + todate + "' AND RESERVE_1='ACET' AND A.DEVICE_TYPE='FT' AND A.NETWORK_NAME='" + Dropnetwork.SelectedItem.Text + "'";
        //    }
        //    if (networkname == "TOPUP")
        //        Query = "SELECT A.TXN_UNIQUE_ID,TO_CHAR(TO_DATE(TXN_DATE,'DD-MON-YY'),'DD-MON-YY') AS TXN_DATE,PAN,REFNUM,AUTH_CODE,TRACE_NO,TXN_SETTLED_DATE,AMOUNT_SOURCE,NETWORK_NAME,AC_NUM1,AC_NUM2,NVL(RESERVE_11,'ETB') AS DEBIT_CURRENCY,NVL(RESERVE_9,'ETB') AS CREDIT_CURRENCY,DEVICE_TYPE,ACQ_ISS_FLAG FROM RECON_HOST_PENDING_F2 A INNER JOIN RECON_HOST_DATA_F2 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID WHERE A.SWITCH_FLAG IS NULL AND  A.TXN_DATE BETWEEN '" + txtfromdate.Text + "' AND '" + Txttodate.Text + "' AND A.NETWORK_NAME = '" + Dropnetwork.SelectedItem.Text + "' AND (RESERVE_6='ACMT' OR RESERVE_6='ACMA') AND RESERVE_10='MAT' AND AC_NUM2='" + debitAcc + "'";

        //    if (networkname == "GIZEPAY")
        //    {
        //        Query = "SELECT A.TXN_UNIQUE_ID,TO_CHAR(TO_DATE(TXN_DATE,'DD-MON-YY'),'DD-MON-YY') AS TXN_DATE,PAN,REFNUM,AUTH_CODE,TRACE_NO,TXN_SETTLED_DATE,AMOUNT_SOURCE,NETWORK_NAME,AC_NUM1,AC_NUM2,NVL(RESERVE_4,'ETB') AS DEBIT_CURRENCY,NVL(RESERVE_5,'ETB') AS CREDIT_CURRENCY,DEVICE_TYPE,ACQ_ISS_FLAG FROM RECON_HOST_PENDING_F2 A INNER JOIN RECON_HOST_DATA_F2 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID WHERE A.SWITCH_FLAG IS NULL AND NETWORK_NAME='GIZEPAY' AND A.TXN_DATE BETWEEN '" + frmdate + "' AND '" + todate + "' AND (RESERVE_1='ACWM' OR RESERVE_1='ACWT') AND AC_NUM2='" + debitAcc + "'";
        //    }
        //    if (networkname == "BILLPY" && Device == "TBIRR") {
        //        Query = "SELECT A.TXN_UNIQUE_ID,TO_CHAR(TO_DATE(TXN_DATE,'DD-MON-YY'),'DD-MON-YY') AS TXN_DATE,PAN,REFNUM,AUTH_CODE,TRACE_NO,TXN_SETTLED_DATE,AMOUNT_SOURCE,NETWORK_NAME,AC_NUM1,AC_NUM2,NVL(RESERVE_3,'ETB') AS DEBIT_CURRENCY,NVL(RESERVE_4,'ETB') AS CREDIT_CURRENCY,DEVICE_TYPE,ACQ_ISS_FLAG FROM RECON_HOST_PENDING_F2 A INNER JOIN RECON_HOST_DATA_F2 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID WHERE  NETWORK_NAME='BILLPY' AND DEVICE_TYPE='TBIRR' AND A.TXN_DATE BETWEEN '" + frmdate + "' AND '" + todate + "' AND RESERVE_1='ACTA' AND AC_NUM2='" + debitAcc + "'";
        //    }
        //    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
        //    DAL.ReturnDataTable(Query, CommandType.Text, dt);
        //    Write("End GetTxndetailsDBACC");
        //    return dt;

        //}

        public DataTable GetTxndetails(string frmdate, string todate, string Device, string networkname)
        {
            Write("GetTxndetails");
            DataTable dt = new DataTable();

            string Query = string.Empty;
            if (networkname == "BOA" || networkname == "ENS" || networkname == "VISA" || networkname == "MASTER" || networkname == "CUP")
            {
                if (Device == "ATM")
                {

                    //Query = "SELECT TO_CHAR(TO_DATE(TXN_DATE,'DD-MON-YY'),'DD-MON-YY') AS TXN_DATE,NETWORK_NAME,AC_NUM2,NVL(RESERVE_4,'ETB') AS DEBIT_CURRENCY,AMOUNT_SOURCE AS DEBIT_AMOUNT,PAN,REFNUM,AUTH_CODE,TRACE_NO,TXN_SETTLED_DATE,AMOUNT_SOURCE AS CREDIT_AMOUNT,AC_NUM1,NVL(RESERVE_6,'ETB') AS CREDIT_CURRENCY,ACQ_ISS_FLAG,A.TXN_UNIQUE_ID,DEVICE_TYPE FROM RECON_HOST_MATCHED_F2 A INNER JOIN RECON_HOST_DATA_F2 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID WHERE A.SWITCH_FLAG IS NULL AND A.DEVICE_TYPE IN('" + Device + "') AND A.TXN_DATE BETWEEN '" + frmdate + "' AND '" + todate + "' AND A.NETWORK_NAME = '" + networkname + "' UNION " +
                    //         "SELECT TO_CHAR(TO_DATE(TXN_DATE,'DD-MON-YY'),'DD-MON-YY') AS TXN_DATE,NETWORK_NAME,AC_NUM2,NVL(RESERVE_4,'ETB') AS DEBIT_CURRENCY,AMOUNT_SOURCE AS DEBIT_AMOUNT,PAN,REFNUM,AUTH_CODE,TRACE_NO,TXN_SETTLED_DATE,AMOUNT_SOURCE AS CREDIT_AMOUNT,AC_NUM1,NVL(RESERVE_6,'ETB') AS CREDIT_CURRENCY,ACQ_ISS_FLAG,A.TXN_UNIQUE_ID,DEVICE_TYPE FROM RECON_HOST_PENDING_F2 A INNER JOIN RECON_HOST_DATA_F2 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID WHERE A.SWITCH_FLAG IS NULL AND A.DEVICE_TYPE IN('" + Device + "') AND A.TXN_DATE BETWEEN '" + frmdate + "' AND '" + todate + "' AND A.NETWORK_NAME = '" + networkname + "' ";
                    Query = "SELECT TO_CHAR(TO_DATE(TXN_DATE,'DD-MON-YY'),'DD-MON-YY') AS TXN_DATE,NETWORK_NAME,AC_NUM2,NVL(RESERVE_4,'ETB') AS DEBIT_CURRENCY,AMOUNT_SOURCE AS DEBIT_AMOUNT,PAN,REFNUM,AUTH_CODE,TRACE_NO,TXN_SETTLED_DATE,AMOUNT_SOURCE AS CREDIT_AMOUNT,AC_NUM1,NVL(RESERVE_6,'ETB') AS CREDIT_CURRENCY,ACQ_ISS_FLAG,A.TXN_UNIQUE_ID,DEVICE_TYPE FROM RECON_HOST_MATCHED_F2 A INNER JOIN RECON_HOST_DATA_F2 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID WHERE A.SWITCH_FLAG IS NULL AND A.DEVICE_TYPE IN('" + Device + "') AND A.TXN_DATE BETWEEN '" + frmdate + "' AND '" + todate + "' AND A.NETWORK_NAME = '" + networkname + "' UNION " +
                     "SELECT TO_CHAR(TO_DATE(TXN_DATE,'DD-MON-YY'),'DD-MON-YY') AS TXN_DATE,NETWORK_NAME,AC_NUM2,NVL(RESERVE_4,'ETB') AS DEBIT_CURRENCY,AMOUNT_SOURCE AS DEBIT_AMOUNT,PAN,REFNUM,AUTH_CODE,TRACE_NO,TXN_SETTLED_DATE,AMOUNT_SOURCE AS CREDIT_AMOUNT,AC_NUM1,NVL(RESERVE_6,'ETB') AS CREDIT_CURRENCY,ACQ_ISS_FLAG,A.TXN_UNIQUE_ID,DEVICE_TYPE FROM RECON_HOST_PENDING_F2 A INNER JOIN RECON_HOST_DATA_F2 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID WHERE A.SWITCH_FLAG IS NULL AND A.DEVICE_TYPE IN('" + Device + "') AND A.TXN_DATE BETWEEN '" + frmdate + "' AND '" + todate + "' AND A.NETWORK_NAME = '" + networkname + "' UNION " +
                     "SELECT TO_CHAR(TO_DATE(A.TXN_DATE,'DD-MON-YY'),'DD-MON-YY') AS TXN_DATE,A.NETWORK_NAME,B.AC_NUM2,NVL(B.RESERVE_4,'ETB') AS DEBIT_CURRENCY,A.AMOUNT_SOURCE AS DEBIT_AMOUNT,A.PAN,A.REFNUM,A.AUTH_CODE,A.TRACE_NO,A.TXN_SETTLED_DATE,A.AMOUNT_SOURCE AS CREDIT_AMOUNT,A.AC_NUM1,NVL(B.RESERVE_6,'ETB') AS CREDIT_CURRENCY,A.ACQ_ISS_FLAG,A.TXN_UNIQUE_ID,A.DEVICE_TYPE FROM RECON_HOST_MATCHED_F2 A INNER JOIN RECON_HOST_DATA_F2 B  ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID INNER JOIN RECON_ATM_RVSL_PENDING_F2 C ON A.PAN=C.PAN AND A.REFNUM=C.REFNUM AND A.AMOUNT_SOURCE=C.AMOUNT_SOURCE WHERE A.SWITCH_FLAG IS NULL AND A.DEVICE_TYPE IN('" + Device + "') AND A.TXN_DATE BETWEEN '" + frmdate + "' AND '" + todate + "' AND A.NETWORK_NAME = '" + networkname + "'";

                }
                if (Device == "FT") {
                    Query = "SELECT TO_CHAR(TO_DATE(TXN_DATE,'DD-MON-YY'),'DD-MON-YY') AS TXN_DATE,NETWORK_NAME,AC_NUM2,'ETB' AS DEBIT_CURRENCY,AMOUNT_SOURCE AS DEBIT_AMOUNT,PAN,REFNUM,AUTH_CODE,TRACE_NO,TXN_SETTLED_DATE,AMOUNT_SOURCE AS CREDIT_AMOUNT,AC_NUM1,NVL(RESERVE_2,'ETB') AS CREDIT_CURRENCY,ACQ_ISS_FLAG,A.TXN_UNIQUE_ID,DEVICE_TYPE FROM RECON_HOST_PENDING_F2 A INNER JOIN RECON_HOST_DATA_F2 B ON A.TXN_UNIQUE_ID =B.TXN_UNIQUE_ID AND A.TXN_DATE BETWEEN '" + frmdate + "' AND '" + todate + "' AND RESERVE_1='ACET' AND A.NETWORK_NAME='" + networkname + "' AND A.DEVICE_TYPE='FT'";
                }
                }

            if (networkname == "TOPUP")
            {
                Query = "SELECT TO_CHAR(TO_DATE(TXN_DATE,'DD-MON-YY'),'DD-MON-YY') AS TXN_DATE,NETWORK_NAME,AC_NUM2,NVL(RESERVE_9,'ETB') AS DEBIT_CURRENCY,AMOUNT_SOURCE AS DEBIT_AMOUNT,PAN,REFNUM,AUTH_CODE,TRACE_NO,TXN_SETTLED_DATE,AMOUNT_SOURCE AS CREDIT_AMOUNT,AC_NUM1,NVL(RESERVE_11,'ETB') AS CREDIT_CURRENCY,ACQ_ISS_FLAG,A.TXN_UNIQUE_ID,DEVICE_TYPE FROM RECON_HOST_PENDING_F2 A INNER JOIN RECON_HOST_DATA_F2 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID WHERE A.SWITCH_FLAG IS NULL AND A.TXN_DATE BETWEEN '" + frmdate + "' AND '" + todate + "' AND A.NETWORK_NAME = '" + networkname + "' AND (RESERVE_6='ACMT' OR RESERVE_6='ACMA') AND RESERVE_10='MAT' ";
            }

            if (networkname == "GIZEPAY")
            {
                Query = "SELECT TO_CHAR(TO_DATE(TXN_DATE,'DD-MON-YY'),'DD-MON-YY') AS TXN_DATE,NETWORK_NAME,AC_NUM2,NVL(RESERVE_5,'ETB') AS DEBIT_CURRENCY,AMOUNT_SOURCE AS DEBIT_AMOUNT,PAN,REFNUM,TXN_IDENTIFIER AS AUTH_CODE,RESERVE_8 AS TRACE_NO,TXN_SETTLED_DATE,AMOUNT_SOURCE AS CREDIT_AMOUNT,AC_NUM1,NVL(RESERVE_4,'ETB') AS CREDIT_CURRENCY,ACQ_ISS_FLAG,A.TXN_UNIQUE_ID,DEVICE_TYPE FROM RECON_HOST_PENDING_F2 A INNER JOIN RECON_HOST_DATA_F2 B ON A.TXN_UNIQUE_ID =B.TXN_UNIQUE_ID  AND  NETWORK_NAME='GIZEPAY' AND A.TXN_DATE BETWEEN '" + frmdate + "' AND '" + todate + "' AND (RESERVE_1='ACWM' OR RESERVE_1='ACWT')";
            }
            if (networkname == "BILLPY" && Device == "TBIRR") {
                Query = "SELECT TO_CHAR(TO_DATE(TXN_DATE,'DD-MON-YY'),'DD-MON-YY') AS TXN_DATE,NETWORK_NAME,AC_NUM2,NVL(RESERVE_4,'ETB') AS DEBIT_CURRENCY,AMOUNT_SOURCE AS DEBIT_AMOUNT,PAN,TXN_IDENTIFIER AS REFNUM,AUTH_CODE,REFNUM_3 AS TRACE_NO,TXN_SETTLED_DATE,AMOUNT_SOURCE AS CREDIT_AMOUNT,AC_NUM1,NVL(RESERVE_3,'ETB') AS CREDIT_CURRENCY,ACQ_ISS_FLAG,A.TXN_UNIQUE_ID,DEVICE_TYPE FROM RECON_HOST_PENDING_F2 A INNER JOIN RECON_HOST_DATA_F2 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID WHERE  A.TXN_DATE BETWEEN '" + frmdate + "' AND '" + todate + "' AND A.NETWORK_NAME = '" + networkname + "' AND A.DEVICE_TYPE='" + Device + "' AND RESERVE_1='ACTA'";
            }
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            OracleParameter[] param = new OracleParameter[4];

            DAL.ReturnDataTable(Query, CommandType.Text, dt);
            Write("End GetTxndetails");
            return dt;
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
        protected void Dropnetwork_SelectedIndexChanged(object sender, EventArgs e)
        {
            Gridtxn.DataSource = null;
            Gridtxn.DataBind();
            //ddldebitAcc.Items.Clear();
            //ddldebitAcc.Items.Insert(0, new ListItem("Select", "0"));
        }
        protected void Dropdevicetype_SelectedIndexChanged(object sender, EventArgs e)
        {
            Gridtxn.DataSource = null;
            Gridtxn.DataBind();
            //ddldebitAcc.Items.Clear();
            //ddldebitAcc.Items.Insert(0, new ListItem("Select", "0"));
        }


        //protected void OnRowDataBound(object sender, GridViewRowEventArgs e)
        //{
        //    if (e.Row.RowType == DataControlRowType.DataRow)
        //    {
        //        string debitAccount = Gridtxn.DataKeys[e.Row.RowIndex].Value.ToString();
        //        GridView Gridsubtxn = e.Row.FindControl("Gridsubtxn") as GridView;

        //        string Query = string.Empty;
        //        if (Dropnetwork.SelectedItem.Text == "BOA" || Dropnetwork.SelectedItem.Text == "ENS" || Dropnetwork.SelectedItem.Text == "VISA" || Dropnetwork.SelectedItem.Text == "MASTER" || Dropnetwork.SelectedItem.Text == "CUP")
        //        {
        //            if (Dropdevicetype.SelectedItem.Text == "ATM")
        //            {
        //                Query = "SELECT PAN,REFNUM,AUTH_CODE,TRACE_NO,TXN_SETTLED_DATE,AMOUNT_SOURCE AS CREDIT_AMOUNT,AC_NUM1,NVL(RESERVE_6,'ETB') AS CREDIT_CURRENCY FROM RECON_HOST_MATCHED_F2 A INNER JOIN RECON_HOST_DATA_F2 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID WHERE A.SWITCH_FLAG IS NULL AND A.DEVICE_TYPE IN('" + Dropdevicetype.SelectedItem.Text + "') AND A.TXN_DATE BETWEEN '" + txtfromdate.Text + "' AND '" + Txttodate.Text + "' AND A.NETWORK_NAME = '" + Dropnetwork.SelectedItem.Text + "' AND AC_NUM2='" + debitAccount + "' " +
        //                       " UNION SELECT PAN,REFNUM,AUTH_CODE,TRACE_NO,TXN_SETTLED_DATE,AMOUNT_SOURCE AS CREDIT_AMOUNT,AC_NUM1,NVL(RESERVE_6,'ETB') AS CREDIT_CURRENCY FROM RECON_HOST_PENDING_F2 A INNER JOIN RECON_HOST_DATA_F2 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID WHERE A.SWITCH_FLAG IS NULL AND A.DEVICE_TYPE IN('" + Dropdevicetype.SelectedItem.Text + "') AND A.TXN_DATE BETWEEN '" + txtfromdate.Text + "' AND '" + Txttodate.Text + "' AND A.NETWORK_NAME = '" + Dropnetwork.SelectedItem.Text + "' AND AC_NUM2='" + debitAccount + "'";
        //            }
        //            if (Dropdevicetype.SelectedItem.Text == "FT") {
        //                Query = "SELECT PAN,REFNUM,AUTH_CODE,TRACE_NO,TXN_SETTLED_DATE,AMOUNT_SOURCE AS CREDIT_AMOUNT,AC_NUM1,NVL(RESERVE_2,'ETB') AS CREDIT_CURRENCY FROM RECON_HOST_PENDING_F2 A INNER JOIN RECON_HOST_DATA_F2 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID WHERE  A.TXN_DATE BETWEEN '" + txtfromdate.Text + "' AND '" + Txttodate.Text + "' AND A.NETWORK_NAME = '" + Dropnetwork.SelectedItem.Text + "' AND RESERVE_1='ACET' AND A.DEVICE_TYPE='FT' AND AC_NUM2='" + debitAccount + "'";
        //            }
        //            }
        //        if (Dropnetwork.SelectedItem.Text == "TOPUP")
        //        {
        //            Query = "SELECT PAN,REFNUM,AUTH_CODE,TRACE_NO,TXN_SETTLED_DATE,AMOUNT_SOURCE AS CREDIT_AMOUNT,AC_NUM1,NVL(RESERVE_11,'ETB') AS CREDIT_CURRENCY FROM RECON_HOST_PENDING_F2 A INNER JOIN RECON_HOST_DATA_F2 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID WHERE A.SWITCH_FLAG IS NULL AND A.TXN_DATE BETWEEN '" + txtfromdate.Text + "' AND '" + Txttodate.Text + "' AND A.NETWORK_NAME = '" + Dropnetwork.SelectedItem.Text + "' AND (RESERVE_6='ACMT' OR RESERVE_6='ACMA') AND RESERVE_10='MAT' AND AC_NUM2='" + debitAccount + "'";
        //        }
        //        if (Dropnetwork.SelectedItem.Text == "GIZEPAY")
        //        {
        //            Query = "SELECT PAN,REFNUM,TXN_IDENTIFIER AS AUTH_CODE,RESERVE_8 AS TRACE_NO,TXN_SETTLED_DATE,AMOUNT_SOURCE AS CREDIT_AMOUNT,AC_NUM1,NVL(RESERVE_4,'ETB') AS CREDIT_CURRENCY FROM RECON_HOST_PENDING_F2 A INNER JOIN RECON_HOST_DATA_F2 B ON A.TXN_UNIQUE_ID =B.TXN_UNIQUE_ID  AND  NETWORK_NAME='GIZEPAY' AND A.TXN_DATE BETWEEN '" + txtfromdate.Text + "' AND '" + Txttodate.Text + "' AND (RESERVE_1='ACWM' OR RESERVE_1='ACWT') AND AC_NUM2='" + debitAccount + "'";
        //        }
        //        if (Dropnetwork.SelectedItem.Text == "BILLPY" && Dropdevicetype.SelectedItem.Text == "TBIRR") {
        //            Query = "SELECT PAN,TXN_IDENTIFIER AS REFNUM,AUTH_CODE,REFNUM_3 AS TRACE_NO,TXN_SETTLED_DATE,AMOUNT_SOURCE AS CREDIT_AMOUNT,AC_NUM1,NVL(RESERVE_3,'ETB') AS CREDIT_CURRENCY FROM RECON_HOST_PENDING_F2 A INNER JOIN RECON_HOST_DATA_F2 B ON A.TXN_UNIQUE_ID =B.TXN_UNIQUE_ID  AND  NETWORK_NAME='BILLPY' AND DEVICE_TYPE='TBIRR' AND A.TXN_DATE BETWEEN '" + txtfromdate.Text + "' AND '" + Txttodate.Text + "' AND RESERVE_1='ACTA' AND AC_NUM2='" + debitAccount + "'";
        //        } 
        //        DataTable dt = new DataTable();
        //        OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
        //        OracleParameter[] param = new OracleParameter[4];
        //        DAL.ReturnDataTable(Query, CommandType.Text, dt);
        //        Gridsubtxn.DataSource = dt;
        //        Gridsubtxn.DataBind();
        //    }
        //}


        protected void lnkdownload_Click(object sender, EventArgs e)
        {
            try
            {
                LinkButton button = (LinkButton)sender;
                string posting_filename = (string)button.Attributes["data-myData"];
                string postingId = (string)button.Attributes["data-ID"];
                string filePath = Server.MapPath(@"Files\Adjustment\Request\" + posting_filename);
                DownloadFile(filePath);

            }
            catch (Exception ex)
            {
                Write(ex.Message);
            }
        }

        protected void lnkresdownload_Click(object sender, EventArgs e)
        {
            try
            {
                LinkButton button = (LinkButton)sender;
                string posting_filename = (string)button.Attributes["data-myData"];
                string postingId = (string)button.Attributes["data-ID"];
                string filePath = Server.MapPath(@"Files\Adjustment\Response\" + posting_filename);
                DownloadFile(filePath);

            }
            catch (Exception ex)
            {
                Write(ex.Message);
            }
        }

        //protected void rbView_OnCheckChanged(object sender, EventArgs e)
        //{

        //    foreach (GridViewRow oldrow in Gridtxn.Rows)
        //        ((RadioButton)oldrow.FindControl("rbView")).Checked = false;
        //    //Set the new selected row
        //    RadioButton rb = (RadioButton)sender;
        //    GridViewRow row = (GridViewRow)rb.NamingContainer;
        //    ((RadioButton)row.FindControl("rbView")).Checked = true;
        //}

        protected void grdPosting_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                int rowIndex = Convert.ToInt32(e.CommandArgument);
                if (e.CommandName == "DeleteKey")
                {
                    string posting = grdPosting.Rows[rowIndex].Cells[2].Text.Replace("&nbsp;", "");
                    string status = grdPosting.Rows[rowIndex].Cells[7].Text.Replace("&nbsp;", "");
                    string cbsstatus = grdPosting.Rows[rowIndex].Cells[8].Text.Replace("&nbsp;", "");
                    if ((status.ToUpper() != "AUTHORIZED") || (cbsstatus != "" && cbsstatus != "SUCCESS"))
                    //if ((status.ToUpper() != "PENDING" && status.ToUpper() != "AUTHORIZED") || (cbsstatus != "" && cbsstatus != "SUCCESS"))
                    {
                        DeleteTransaction(posting);
                    }
                }
            }
            catch (Exception ex)
            {
                Write(ex.Message);
            }
        }

        private void DeleteTransaction(string posting)
        {
            if (!string.IsNullOrEmpty(posting))
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                try
                {
                    string Query = string.Empty;
                    DAL.BeginTransaction();
                    Query = "INSERT INTO RECON_DELETED_ENTRY SELECT * FROM RECON_ADJUSTMENT_ENTRY WHERE TXN_UNIQUE_ID IN( SELECT TXN_UNIQUE_ID FROM RECON_DIRECT_POSTING WHERE POSTING_ID='" + posting + "')";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    Query = "INSERT INTO RECON_HOST_PENDING_F2 SELECT * FROM RECON_ADJUSTMENT_ENTRY WHERE HOST_FLAG IS NULL AND TXN_UNIQUE_ID IN( SELECT TXN_UNIQUE_ID FROM RECON_DIRECT_POSTING WHERE POSTING_ID='" + posting + "')";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    Query = "INSERT INTO RECON_HOST_MATCHED_F2 SELECT * FROM RECON_ADJUSTMENT_ENTRY WHERE HOST_FLAG='M' AND TXN_UNIQUE_ID IN( SELECT TXN_UNIQUE_ID FROM RECON_DIRECT_POSTING WHERE POSTING_ID='" + posting + "')";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    Query = "DELETE FROM RECON_ADJUSTMENT_ENTRY WHERE TXN_UNIQUE_ID IN( SELECT TXN_UNIQUE_ID FROM RECON_DIRECT_POSTING WHERE POSTING_ID='" + posting + "')";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    Query = "INSERT INTO RECON_DELETED_POSTING SELECT * FROM RECON_DIRECT_POSTING WHERE POSTING_ID='" + posting + "'";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    Query = "DELETE FROM RECON_DIRECT_POSTING WHERE POSTING_ID='" + posting + "'";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    DAL.CommitTransaction();
                }
                catch (Exception ex) {
                    DAL.RollbackTransaction();
                }
                if (File.Exists(Server.MapPath(@"Files\Adjustment\Request\" + posting + ".XML")))
                {
                    // If file found, delete it    
                    File.Delete(Server.MapPath(@"Files\Adjustment\Request\" + posting + ".XML"));

                }
                if (File.Exists(Server.MapPath(@"Files\Adjustment\Response\" + posting + ".XML")))
                {
                    // If file found, delete it    
                    File.Delete(Server.MapPath(@"Files\Adjustment\Response\" + posting + ".XML"));

                }

                GetPostingData();
            }
        }

        private void DownloadFile(string path){


            string filePath = path;// Server.MapPath(@"Files\Adjustment\Request\" + posting_filename);
                if (File.Exists(filePath))
                {
                    Response.Clear();
                    Response.ContentType = "text/xml";
                    Response.AppendHeader("Content-Disposition", "attachment; filename=" + Path.GetFileName(filePath));
                    Response.WriteFile(filePath);
                    Response.End();
                }
                else
                {
                    lblMsg.Visible = true;
                    lblMsg.Text = "File Not Found";
                }
        }

    }
}