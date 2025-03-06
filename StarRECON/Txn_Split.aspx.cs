using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;
using System.Data;
using System.Drawing;
using Recon_TaskOperations;

namespace StarRecon
{
    public partial class Txn_Split : System.Web.UI.Page
    {
        private string ScreenName = "Transaction Split Screen";
        BL_Txn_Split objTxnSplit = new BL_Txn_Split();
        string Msg = string.Empty;
        public string textBox1_ClientID = "";
        public string textBox2_ClientID = "";
        public string pageMode = "search";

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
                    btnAddRow.Visible = false;
                    ddlEntity.Items.Add(new ListItem("Statement", "BKSTMT"));
                    objTxnSplit.GridPopulation(GridTxnSplit, Session["FinId"].ToString());
                    //ddlEntity.Items.Add(new ListItem("Encolect", "ENCOLECT"));
                }
                ClearMsg();
                btnAddRow.Visible = false;
                btnFilter.Visible = true;
                btnSave.Visible = false;
                btnException.Visible = false;
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objTxnSplit.Write("Transaction Split Screen:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
             try
            {
             btnFilter.Visible = false;
            objTxnSplit.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Transaction Split screen: Filter button clicked");
            pageMode = "filter";
            objTxnSplit.Write("Transaction Split Screen :- Filter Button Clicked ---- Txn Unique Id : " + txtUnique_Id.Text, Session["LogFileName"].ToString());
            DataTable dt = objTxnSplit.BindGridForTXN_NO(grvFilter, Session["FinId"].ToString(), txtUnique_Id.Text, ddlEntity.SelectedItem.Value);
            Session["filterTable1"] = dt;
            if (dt.Rows.Count == 1)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    txtfilterAmount.Text = dt.Rows[i]["T_AMT"].ToString();
                }
            }
            else
            {
                txtfilterAmount.Text = "";
            }
            btnAddRow.Visible = true;          
            btnSave.Visible = true;
            btnException.Visible = true;
         
            }
             catch (Exception ex)
             {
                 if (!ex.Message.Contains("Thread was being aborted"))
                 {
                     objTxnSplit.Write("Transaction Split Screen:- Filter Button Exception: " + ex.Message, Session["LogFileName"].ToString());
                     ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                 }
             }
        }

        protected void btnException_Click(object sender, EventArgs e)
        {            
             try
            {
             btnSave.Visible = false;
             btnException.Visible = false;
            objTxnSplit.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Transaction Split screen: Exception button clicked");
            objTxnSplit.Write("Transaction Split Screen :- Exception Button Clicked ---- Txn Unique Id : " + txtUnique_Id.Text, Session["LogFileName"].ToString());
            objTxnSplit.MoveToException(Session["FinId"].ToString(), txtUnique_Id.Text, ddlEntity.SelectedItem.Value);
            ShowMsg2("The transaction has been moved to exception.", false);
            ClearFields();
            btnFilter.Visible = true;
            objTxnSplit.GridPopulation(GridTxnSplit, Session["FinId"].ToString());
            //btnSplit.Visible = false;           
            }
             catch (Exception ex)
             {
                 if (!ex.Message.Contains("Thread was being aborted"))
                 {
                     objTxnSplit.Write("Transaction Split screen :- Exception button Error :" + ex.Message, Session["LogFileName"].ToString());
                     ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                 }
             }
        }
     
        protected void btnAddrw_Click(object sender, EventArgs e)
        {
            try
            {
                btnSave.Visible = true;
            objTxnSplit.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Transaction Split screen: Add New button clicked");
            objTxnSplit.Write("Transaction Split Screen :- Add New Row Button Clicked : ", Session["LogFileName"].ToString());
            
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objTxnSplit.Write("Transaction Split screen :- Add New Row Button Exception :" + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {

              try
            {
             btnSave.Visible = false;
             btnAddRow.Visible = false;
            objTxnSplit.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Transaction Split screen: save button click ----started");
            objTxnSplit.Write("Transaction Split Screen :- Save Button click ----started : ", Session["LogFileName"].ToString());            
            DataTable table = new DataTable();
            DataColumn colamt = table.Columns.Add("Amount", typeof(string));
            string source = txtgridval.Text;
            string[] lines = source.Split('|');
            if (lines != null || lines.Length != 0)
            {

                foreach (var line in lines)
                {
                    if (line != "")
                    {
                        DataRow row = table.NewRow();
                        row.SetField(colamt, line);
                        table.Rows.Add(row);

                    }
                }
            }

            string amount1 = "";
            string amount2 = "";
            //foreach (GridViewRow row in grvFilter.Rows)
            //{
            //    if (row.RowType == DataControlRowType.DataRow)
            //    {
            //        TextBox tb1 = (row.Cells[0].FindControl("TextBox1") as TextBox);
            //        amount1 = tb1.Text;
            //    }
            //}

            amount1 = hfTxnSplitOriginNewVal.Value;

            if (table.Rows.Count > 0)
            {
                for (int i = 0; i < table.Rows.Count; i++)
                {                    
                    string uniqueId = objTxnSplit.GetUniqueID();
                    string mnt = table.Rows[i]["Amount"].ToString();
                    objTxnSplit.Write("Transaction Split Screen :- Loop started: Parent_unique_id : '" + txtUnique_Id.Text + "', Entity_Name : '" + ddlEntity.SelectedItem.Value + "',Parent_Actual_amount : '" + txtfilterAmount.Text + "', Parent_Reduced_amount : '" + amount1 + "', Child_Splitted_amount : '" + table.Rows[i]["Amount"].ToString() + "', Child_Unique_id : '" + uniqueId + "'", Session["LogFileName"].ToString());
                    objTxnSplit.SplitTransaction(Session["FinId"].ToString(), txtUnique_Id.Text, ddlEntity.SelectedItem.Value, amount1, table.Rows[i]["Amount"].ToString(), uniqueId, txtfilterAmount.Text);

                }
                Session["source"] = "";
            }

            ShowMsg2("Transaction splitted successfully!", false);
            ClearFields();
            objTxnSplit.GridPopulation(GridTxnSplit, Session["FinId"].ToString());
            btnFilter.Visible = true;           
            objTxnSplit.Write("Transaction Split Screen :- Save Button function Ended: ", Session["LogFileName"].ToString());            
            objTxnSplit.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Transaction Split screen: save button click ----Ended");
            }
              catch (Exception ex)
              {
                  if (!ex.Message.Contains("Thread was being aborted"))
                  {
                      objTxnSplit.Write("Transaction Split screen :-Exception save button clicked " + ex.Message, Session["LogFileName"].ToString());
                      ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                  }
              }
        }

        //protected void btnSplit_Click(object sender, EventArgs e)
        //{

        //    btnAddRow.Visible = true;
        //    // gvSplit.Visible = true;
        //    bool filterCheck = false;
        //    //if (Session["NxtUniqID"] == null || Session["NxtUniqID"] == "")
        //    //{
        //  Session["NxtUniqID"] = objTxnSplit.GetUniqueID();
        //    //}

        //    foreach (GridViewRow row in grvFilter.Rows)
        //    {
        //        if (row.RowType == DataControlRowType.DataRow)
        //        {
        //            CheckBox chkRow = (row.Cells[0].FindControl("chkTxnT1") as CheckBox);
        //            filterCheck = chkRow.Checked;
        //        }
        //    }

        //    if (filterCheck)
        //    {
        //        pageMode = "split";
        //        grvFilter.DataSource = Session["filterTable1"];
        //        grvFilter.DataBind();
        //        //   gvSplit.DataSource = Session["filterTable1"];
        //        //  gvSplit.DataBind();

        //        foreach (GridViewRow row in grvFilter.Rows)
        //        {
        //            if (row.RowType == DataControlRowType.DataRow)
        //            {
        //                TextBox txtBox = (row.Cells[0].FindControl("TextBox1") as TextBox);
        //                textBox1_ClientID = txtBox.ClientID;
        //            }
        //        }

        //        //foreach (GridViewRow row in gvSplit.Rows)
        //        //{
        //        //    if (row.RowType == DataControlRowType.DataRow)
        //        //    {
        //        //        TextBox txtBox = (row.Cells[0].FindControl("TextBox2") as TextBox);
        //        //        textBox2_ClientID = txtBox.ClientID;
        //        //    }
        //        //}

        //        btnFilter.Visible = false;
        //        btnSplit.Visible = false;
        //        btnSave.Visible = true;
        //    }
        //    else
        //    {
        //        pageMode = "filter";
        //        grvFilter.DataSource = Session["filterTable1"];
        //        grvFilter.DataBind();
        //        ShowMsg2("Please check transaction to perform further", true);

        //        btnFilter.Visible = false;
        //        btnSplit.Visible = true;
        //        btnSave.Visible = false;
        //    }

        //}

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            objTxnSplit.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Transaction Split screen: cancel button clicked");

            clearAll();
            lockTextBoxes();
            Response.Redirect("Recon.aspx", false);
        }

        private void ShowMsg(string Msg)
        {
            lblMsg.Visible = true;
            if (Msg.Contains("^")) { lblMsg.ForeColor = System.Drawing.Color.Red; }
            else { lblMsg.ForeColor = System.Drawing.Color.Green; }
            if (Session["Mode"].ToString() == "M")
            {
                lblMsg.Text = Msg.ToString().Replace("^", "");
            }
            else if (Session["Mode"].ToString() == "C")
            {

            }
            else
            { lblMsg.Text = Msg.ToString().Replace("^", ""); }
        }

        private void ShowMsg2(string Msg, bool error = false)
        {
            lblMsg.Visible = true;
            if (error)
            {
                lblMsg.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                lblMsg.ForeColor = System.Drawing.Color.Green;
            }

            lblMsg.Text = Msg.ToString();
        }

        private void ClearMsg()
        {
            lblMsg.Visible = false;
            lblMsg.Text = "";
        }
        private void ClearFields()
        {
            Session.Remove("NxtUniqID");  // Clear unique id when used
            txtUnique_Id.Text = "";
            grvFilter.DataSource = null;
            grvFilter.DataBind();


        }

        protected void grvFilter_DataBound(object sender, EventArgs e)
        {
            if (this.grvFilter.Rows.Count == 0)
                this.grvFilter.Visible = false;
            else
                this.grvFilter.Visible = true;
        }



        protected void grvBin_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                lblMsg.Text = string.Empty;
                ViewState["Save_Flag"] = "Update";

                lockTextBoxes();
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objTxnSplit.Write("GenConfig:-Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }
        void lockTextBoxes()
        {
            if (Session["Mode"].ToString() == "M")
            {

            }
            else if (Session["Mode"].ToString() == "C")
            {



            }
            else
            {

            }

        }
        void unlockTextBoxes()
        {



        }
        private void clearAll()
        {
            lockTextBoxes();
            objTxnSplit.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());


        }
        protected void grvBin_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                if (Session["Mode"].ToString() == "C")
                {
                    e.Row.Cells[12].Text = "Select";
                }
                else
                {
                    e.Row.Cells[12].Text = "Select For Edit/Delete";
                }
            }


        }
        protected void ddlFinName_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        //protected void GridTxnSplit_RowEditing(object sender, GridViewEditEventArgs e)
        //{
        //    GridTxnSplit.EditIndex = e.NewEditIndex;
        //    objTxnSplit.GridPopulation(GridTxnSplit, Session["FinId"].ToString());
        //}
        //protected void GridTxnSplit_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        //{
        //    GridTxnSplit.EditIndex = -1;
        //    objTxnSplit.GridPopulation(GridTxnSplit, Session["FinId"].ToString());
        //}
        //protected void GridTxnSplit_RowEditing(object sender, System.Web.UI.WebControls.GridViewEditEventArgs e)
        //{
        //    //NewEditIndex property used to determine the index of the row being edited.  
        //    GridTxnSplit.EditIndex = e.NewEditIndex;
        //    objTxnSplit.GridPopulation(GridTxnSplit, Session["FinId"].ToString());

        //}
        //protected void GridTxnSplit_RowDeleting(object sender, GridViewDeleteEventArgs e)
        //{
        //    GridViewRow row = (GridViewRow)GridTxnSplit.Rows[e.RowIndex];
        //    Label lbldeleteid = (Label)row.FindControl("lblID");
        //    objTxnSplit.SplitDeleteTransaction(Session["FinId"].ToString(), GridTxnSplit.DataKeys[e.RowIndex].Value.ToString());
        //    objTxnSplit.GridPopulation(GridTxnSplit, Session["FinId"].ToString());


        //}  
        //protected void GridTxnSplit_RowUpdating(object sender, System.Web.UI.WebControls.GridViewUpdateEventArgs e)
        //{

        //    string txnId = GridTxnSplit.DataKeys[e.RowIndex].Value.ToString();
        //    GridViewRow row = (GridViewRow)GridTxnSplit.Rows[e.RowIndex];
        //    Label lblID = (Label)row.FindControl("lblID");
        //    //TextBox txtname=(TextBox)gr.cell[].control[];  
        //    TextBox textAmount = (TextBox)row.Cells[3].Controls[0];
        //    GridTxnSplit.EditIndex = -1;
        //  objTxnSplit.SplitUpdateTransaction(Session["FinId"].ToString(),txnId,textAmount.Text);
        //  objTxnSplit.GridPopulation(GridTxnSplit, Session["FinId"].ToString());
        //}


    }
}