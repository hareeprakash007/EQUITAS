using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;
using System.Drawing;
using System.Data;

namespace StarRECON
{
    public partial class Config_AsbaInsurance : System.Web.UI.Page
    {

        Asbainsurance asbainsurace = new Asbainsurance();
        Asba asba = new Asba();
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
                    lblMsg.Text = string.Empty;

                    ViewState["Save_Flag"]= "";
                    
                    productbind();
                    lockbox();
                 
                    asba.gridPopulate(grdAsba);
                    //insurance
                    asbainsurace.gridpopulated(grdinsurance);
                    AsbaProductbind();
                    lockboxinsurance();
                    IClear();
                    


                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + ex.Message.ToString().Replace("'", "") + "');", true);
            }
         
        }
        protected void ddl_productcat(object sender, EventArgs e)
        {
            //asba.Getproductdata(ddlproductname);
        }
       
        
      
        public void productbind()
        {
            DataTable data = asba.Getproductdata();
          
            ddlproductname.DataSource = data;
            ddlproductname.DataTextField = "Reserve_17";
            ddlproductname.DataValueField = "Reserve_17";
            ddlproductname.DataBind();
            // Insert the "--Select--" item at the first position
            ddlproductname.Items.Insert(0, new ListItem("--Select--", "0"));
            ddlproductname.SelectedIndex = 0; // Make "--Select--" the default selected item
          
        }

        public void lockbox()
        {
            //ddlproductname.Items.Insert(0, new ListItem("--Select--", "0"));
            //ddlproductname.SelectedIndex = 0;
            btnEdit.Visible = false;
            btnSave.Visible = false;
            btnDelete.Visible = false;
            txtPercent.Enabled = false;
            ddlproductname.Enabled = false;
            
        }

        protected void btnNew_Click(object sender, EventArgs e)
        {
            productbind();
            ViewState["Save_Flag"] = "Insert";
            ddlproductname.Enabled = true;
            txtPercent.Enabled = true;
            btnNew.Visible = false;
            btnSave.Visible = true;
        }
        protected void grdAsba_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DataTable dt =new DataTable();
                dt=asba.productbinding();
                lblMsg.Text = string.Empty;
                ViewState["Save_Flag"] = "Update";
                ddlproductname.Enabled = true;
                txtPercent.Enabled = true;
                btnSave.Visible = true;
                btnNew.Visible = false;
                btnEdit.Visible = false;
                btnDelete.Visible = true;
                btnCancel.Visible = true;
                ddlproductname.ClearSelection();
                ddlproductname.DataSource = dt;
                ddlproductname.DataTextField = "PRODUCT_CATEGOERY";
                ddlproductname.DataValueField = "PRODUCT_CATEGOERY";
                ddlproductname.DataBind();
                
                ddlproductname.Items.FindByText(grdAsba.Rows[grdAsba.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "")).Selected = true;
                txtPercent.Text = grdAsba.Rows[grdAsba.SelectedIndex].Cells[1].Text.Replace("&nbsp;", ""); 
                grdAsba.SelectedIndex = -1;
                ddlproductname.Items.Insert(0, new ListItem("--Select--", "0"));
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    asba.Write("GenConfig:-Exception: " + ex.Message, Session["LogFileName"].ToString());
                }

            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            lblMsg.Text = string.Empty;
            Clear();
            lockbox();
            Clear();
            btnNew.Visible = true;
            //Response.Redirect("Recon.aspx");
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            lblMsg.Text = string.Empty;
            try
            {
                if (ViewState["Save_Flag"].ToString() == "Insert")
                {
                    asba.ManipulateData(ddlproductname.SelectedValue, txtPercent.Text, "Insert");
                    asba.gridPopulate(grdAsba);
                    lblMsg.ForeColor = System.Drawing.Color.Green;
                    lblMsg.Text = "Successfully Saved";
                    Clear();
                }
                else
                {
                    asba.ManipulateData(ddlproductname.SelectedValue, txtPercent.Text, "Update");
                    asba.gridPopulate(grdAsba);
                    lblMsg.ForeColor = System.Drawing.Color.Green;
                    lblMsg.Text = "Successfully Updated";
                    Clear();
                    btnNew.Visible = true;
                    lockbox();
                    ddlproductname.SelectedIndex = 0; 

                }

            }
            catch (Exception ex)
            {
                lblMsg.ForeColor = System.Drawing.Color.Red;
                lblMsg.Text = "Error: " + ex.Message;
                //lblMsg.ForeColor = System.Drawing.Color.Red;

            }
           

        }
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            lblMsg.Text = string.Empty;
            try
            {
                if (ViewState["Save_Flag"].ToString() == "Update")
                {
                    asba.ManipulateData(ddlproductname.SelectedValue, txtPercent.Text, "Update");
                    asba.gridPopulate(grdAsba);
                    lblMsg.ForeColor = System.Drawing.Color.Green;
                    lblMsg.Text = "Successfully Updated";
                    Clear();
                    ddlproductname.SelectedIndex = 0; 

                }



            }
            catch (Exception ex)
            {
                lblMsg.ForeColor = System.Drawing.Color.Red;
                lblMsg.Text = "Error: " + ex.Message;

            }
           

        }
        public void Clear()
        {
            txtPercent.Text = "";
            ddlproductname.SelectedIndex = 0;

        }
      
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            
            try
            {
                lblMsg.Text = string.Empty;
                ViewState["Save_Flag"] = "Delete";

                if (ViewState["Save_Flag"].ToString() == "Delete")
                {
                    asba.ManipulateData(ddlproductname.SelectedValue, txtPercent.Text, "Delete");
                    asba.gridPopulate(grdAsba);
                    lblMsg.ForeColor = System.Drawing.Color.Green;
                    lblMsg.Text = "Successfully Deleted";
                    Clear();
                }


            }
            catch(Exception ex)
            {

                lblMsg.ForeColor = System.Drawing.Color.Red;
                lblMsg.Text = "Error: " + ex.Message;


            }

        }                                                          
                                                        //LIABILITY_INSURANCE//

        //------------------------------------------------------------------------------------------------------------------------------------------------




        //PRODUCT NAME
        protected void ddl_inproductname(object sender, EventArgs e)
        {
            if (ddlchannelpartner.SelectedValue == "HDFC" || ddlchannelpartner.SelectedValue == "Hdfc" || ddlchannelpartner.SelectedValue == "hdfc")
            {
                //PRODUCT CODE...
                ddlinproductcode.Enabled = true;
                DataTable productcodedt = asbainsurace.GetProductcode(ddlchannelpartner.SelectedValue,ddlinproductname.SelectedValue);
            
                ddlinproductcode.DataSource = productcodedt;
                ddlinproductcode.DataTextField = "REFNUM";
                ddlinproductcode.DataValueField = "REFNUM";
                ddlinproductcode.DataBind();

                ddlinproductcode.Items.Insert(0, new ListItem("--Select--", "0"));
                ddlinproductcode.SelectedIndex = 0;
               

            }
            if (ddlchannelpartner.SelectedValue == "ICICI" || ddlchannelpartner.SelectedValue== "icici" || ddlchannelpartner.SelectedValue == "Icici")
            {
                //PRODUCT CODE...
                ddlinproductcode.Enabled = true;
                DataTable productcodedt = asbainsurace.GetProductcode(ddlchannelpartner.SelectedValue, ddlinproductname.SelectedValue);

                ddlinproductcode.DataSource = productcodedt;
                ddlinproductcode.DataTextField = "REFNUM";
                ddlinproductcode.DataValueField = "REFNUM";
                ddlinproductcode.DataBind();

                ddlinproductcode.Items.Insert(0, new ListItem("--Select--", "0"));
                ddlinproductcode.SelectedIndex = 0;


            }
            if (ddlchannelpartner.SelectedValue == "BALIC" || ddlchannelpartner.SelectedValue == "balic" || ddlchannelpartner.SelectedValue == "Balic")
            {
                //PRODUCT CODE...
                ddlinproductcode.Enabled = true;
                DataTable productcodedt = asbainsurace.GetProductcode(ddlchannelpartner.SelectedValue, ddlinproductname.SelectedValue);

                ddlinproductcode.DataSource = productcodedt;
                ddlinproductcode.DataTextField = "REFNUM";
                ddlinproductcode.DataValueField = "REFNUM";
                ddlinproductcode.DataBind();

                ddlinproductcode.Items.Insert(0, new ListItem("--Select--", "0"));
                ddlinproductcode.SelectedIndex = 0;


            }
           
          
           

         


        }
        //PRODUCT CODE
        protected void ddl_inproductcode(object sender, EventArgs e)
        {
            if (ddlchannelpartner.SelectedValue == "HDFC" || ddlchannelpartner.SelectedValue == "Hdfc" || ddlchannelpartner.SelectedValue == "hdfc")
            {
                ddlinppt.Enabled = true;
                //product ptt bind
                DataTable productppt = asbainsurace.Getppt(ddlchannelpartner.SelectedValue, ddlinproductcode.SelectedValue);
             
                ddlinppt.DataSource = productppt;
                ddlinppt.DataTextField = "TRACE_NO";
                ddlinppt.DataValueField = "TRACE_NO";
                ddlinppt.DataBind();

                ddlinppt.Items.Insert(0, new ListItem("--Select--", "0"));
                ddlinppt.SelectedIndex = 0;
            }
            if (ddlchannelpartner.SelectedValue == "ICICI" || ddlchannelpartner.SelectedValue == "icici" || ddlchannelpartner.SelectedValue == "Icici")
            {
                //PRODUCT CODE...
                ddlinppt.Enabled = true;
                //product ptt bind
                DataTable productppt = asbainsurace.Getppt(ddlchannelpartner.SelectedValue, ddlinproductcode.SelectedValue);

                ddlinppt.DataSource = productppt;
                ddlinppt.DataTextField = "TRACE_NO";
                ddlinppt.DataValueField = "TRACE_NO";
                ddlinppt.DataBind();

                ddlinppt.Items.Insert(0, new ListItem("--Select--", "0"));
                ddlinppt.SelectedIndex = 0;


            }
            if (ddlchannelpartner.SelectedValue == "BALIC" || ddlchannelpartner.SelectedValue == "balic" || ddlchannelpartner.SelectedValue == "Balic")
            {
                //PRODUCT CODE...
                ddlinppt.Enabled = true;
                //product ptt bind
                DataTable productppt = asbainsurace.Getppt(ddlchannelpartner.SelectedValue, ddlinproductcode.SelectedValue);

                ddlinppt.DataSource = productppt;
                ddlinppt.DataTextField = "TRACE_NO";
                ddlinppt.DataValueField = "TRACE_NO";
                ddlinppt.DataBind();

                ddlinppt.Items.Insert(0, new ListItem("--Select--", "0"));
                ddlinppt.SelectedIndex = 0;


            }
           
           


        }
        protected void ddl_inppt(object sender, EventArgs e)
        {



        }
        //PRODUCT CAT
        protected void ddl_inproductcat(object sender, EventArgs e)
        {


            if (ddlchannelpartner.SelectedValue == "HDFC Ergo" || ddlchannelpartner.SelectedValue == "HDFC ERGO" || ddlchannelpartner.SelectedValue == "hdfc ergo")
            {
               // ddlinprodsubcat.Enabled = true;
                DataTable productsubcat = asbainsurace.product_subcat(ddlchannelpartner.SelectedValue,ddlinproductcat.SelectedValue);
                //ddlinprodsubcat.DataSource = productsubcat;
                //ddlinprodsubcat.DataTextField = "PAN";
                //ddlinprodsubcat.DataValueField = "PAN";
                //ddlinprodsubcat.DataBind();

                //ddlinprodsubcat.Items.Insert(0, new ListItem("--Select--", "0"));
                //ddlinprodsubcat.SelectedIndex = 0;
               

            }
           

        }
        protected void ddl_inprodsubcat(object sender, EventArgs e)
        {



        }
        #region gridbind
        protected void grdinsurance_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            dt = asbainsurace.productbinding();
         
            ddlchannelpartner.DataSource = dt;
           
            ddlchannelpartner.DataTextField = "CHANNEL_PARTNER";
            ddlchannelpartner.DataValueField = "CHANNEL_PARTNER";
            ddlchannelpartner.DataBind();

            ddlinproductname.DataSource = dt;
            ddlinproductname.DataTextField = "PRODUCT_NAME";
            ddlinproductname.DataValueField = "PRODUCT_NAME";
            ddlinproductname.DataBind();

            ddlinppt.DataSource = dt;
            ddlinppt.DataTextField = "PPT";
            ddlinppt.DataValueField = "PPT";
            ddlinppt.DataBind();



            ddlinproductcode.DataSource = dt;
            ddlinproductcode.DataTextField = "PRODUCT_CODE";
            ddlinproductcode.DataValueField = "PRODUCT_CODE";
            ddlinproductcode.DataBind();


            ddlinproductcat.DataSource = dt;
            ddlinproductcat.DataTextField = "PRODUCT_CATEGOERY";
            ddlinproductcat.DataValueField = "PRODUCT_CATEGOERY";
            ddlinproductcat.DataBind();

            //ddlinprodsubcat.DataSource = dt;
            //ddlinprodsubcat.DataTextField = "PRODUCT_SUBCATEGOERY";
            //ddlinprodsubcat.DataValueField = "PRODUCT_SUBCATEGOERY";
            //ddlinprodsubcat.DataBind();
            
            string cellText = grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "");

            // Find the item in the dropdown list by text
            var item = ddlchannelpartner.Items.FindByText(cellText);

            // Check if the item is found and its text is "HDFC"
            if (item.Text.Trim() != null && item.Text.Trim() == "HDFC" || item.Text.Trim() == "hdfc" || item.Text.Trim() == "Hdfc")
            {
                lblMsg.Text = string.Empty;
                ViewState["Save_Flag"] = "Update";
                Btn_iNew.Visible = false;
                Btn_iSave.Visible = true;
                Btn_iDelete.Visible = true;
                Btn_iCancle.Visible = true;



                ddlinproductname.Enabled = false;
                ddlinproductcode.Enabled = false;
                ddlinppt.Enabled = false;
             //   ddlinprodsubcat.Enabled = false;
                txtpercentage.Enabled = true;
                ddlinproductcat.Enabled = false;

                group_1.Visible = true;
                group_2.Visible = true;
                group_3.Visible = false;
                group_4.Visible = true;
                group_5.Visible = true;
               // group_6.Visible = false;



                ddlchannelpartner.Items.FindByText(grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "")).Selected = true;
                ddlinproductname.Items.FindByText(grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[1].Text.Replace("&nbsp;", "")).Selected = true;
                ddlinproductcode.Items.FindByText(grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[2].Text.Replace("&nbsp;", "")).Selected = true;
                ddlinppt.Items.FindByText(grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[4].Text.Replace("&nbsp;", "")).Selected = true;
                txtpercentage.Text = grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[5].Text.Replace("&nbsp;", "");
       
               
                grdinsurance.SelectedIndex = -1;
                
                
            }
            else if ((item.Text.Trim() != null && item.Text.Trim() == "BALIC") || item.Text.Trim() == "balic" || item.Text.Trim() == "Balic")
            {
                lblMsg.Text = string.Empty;
                ViewState["Save_Flag"] = "Update";
                Btn_iNew.Visible = false;
                Btn_iSave.Visible = true;
                Btn_iDelete.Visible = true;
                Btn_iCancle.Visible = true;
               
                ddlinproductname.Enabled = false;
                ddlinproductcode.Enabled = false;
                ddlinppt.Enabled = false;
               // ddlinprodsubcat.Enabled = false;
                txtpercentage.Enabled = true;
                ddlinproductcat.Enabled = false;

                group_1.Visible = true;
                group_2.Visible = true;
                group_3.Visible = false;
                group_4.Visible = true;
                group_5.Visible = true;
            //    group_6.Visible = false;
                


                ddlchannelpartner.Items.FindByText(grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "")).Selected = true;
                ddlinproductname.Items.FindByText(grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[1].Text.Replace("&nbsp;", "")).Selected = true;
                ddlinproductcode.Items.FindByText(grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[2].Text.Replace("&nbsp;", "")).Selected = true;
                ddlinppt.Items.FindByText(grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[4].Text.Replace("&nbsp;", "")).Selected = true;
                txtpercentage.Text = grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[5].Text.Replace("&nbsp;", "");

               
                grdinsurance.SelectedIndex = -1;
            }

            else if ((item.Text.Trim()!= null && item.Text.Trim() == "ICICIL") || item.Text.Trim() == "icicil" || item.Text.Trim() == "Icicil")
            {
                lblMsg.Text = string.Empty;
                ViewState["Save_Flag"] = "Update";
                Btn_iNew.Visible = false;
                Btn_iSave.Visible = true;
                Btn_iDelete.Visible = true;
                Btn_iCancle.Visible = true;

                lblMessage.Text = string.Empty;
                ddlinproductname.Enabled = false;
                ddlinproductcode.Enabled = false;
                ddlinppt.Enabled = false;
               // ddlinprodsubcat.Enabled = false;
                txtpercentage.Enabled = true;
                ddlinproductcat.Enabled = false;

                group_1.Visible = true;
                group_2.Visible = false;
                group_3.Visible = false;
                group_4.Visible = false;
                group_5.Visible = true;
            //    group_6.Visible = false;


                ddlchannelpartner.Items.FindByText(grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "")).Selected = true;
                ddlinproductname.Items.FindByText(grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[1].Text.Replace("&nbsp;", "")).Selected = true;
                
                txtpercentage.Text = grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[5].Text.Replace("&nbsp;", "");

             
                grdinsurance.SelectedIndex = -1;


            }

            else if ((item.Text.Trim() != null && item.Text.Trim() == "CHOLA") || item.Text.Trim() == "chola" || item.Text.Trim() == "Chola")
            {
                lblMsg.Text = string.Empty;
                ViewState["Save_Flag"] = "Update";
                Btn_iNew.Visible = false;
                Btn_iSave.Visible = true;
                Btn_iDelete.Visible = true;
                Btn_iCancle.Visible = true;

                lblMessage.Text = string.Empty;
                ddlinproductname.Enabled = false;
                ddlinproductcode.Enabled = false;
                ddlinppt.Enabled = false;
              //  ddlinprodsubcat.Enabled = false;
                ddlinproductcat.Enabled = false;
                txtpercentage.Enabled = true;

                group_1.Visible = false;
                group_2.Visible = false;
                group_3.Visible = true;
                group_4.Visible = false;
                group_5.Visible = true;
               // group_6.Visible = false;

                ddlchannelpartner.Items.FindByText(grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "")).Selected = true;

                ddlinproductcat.Items.FindByText(grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[3].Text.Replace("&nbsp;", "")).Selected = true;
               
                txtpercentage.Text = grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[5].Text.Replace("&nbsp;", "");

              
                grdinsurance.SelectedIndex = -1;

            }

            else if ((item.Text.Trim() != null && item.Text.Trim() == "RS") || item.Text.Trim() == "rs" || item.Text.Trim() == "Rs")
            {
                lblMsg.Text = string.Empty;
                ViewState["Save_Flag"] = "Update";
                Btn_iNew.Visible = false;
                Btn_iSave.Visible = true;
                Btn_iDelete.Visible = true;
                Btn_iCancle.Visible = true;

                lblMessage.Text = string.Empty;
                ddlinproductname.Enabled = false;
                ddlinproductcode.Enabled = false;
                ddlinppt.Enabled = false;
              //  ddlinprodsubcat.Enabled = false;
                ddlinproductcat.Enabled = false;
                txtpercentage.Enabled = true;

                group_1.Visible = true;
                group_2.Visible = false;
                group_3.Visible = false;
                group_4.Visible = false;
                group_5.Visible = true;
           //     group_6.Visible = false;

                ddlchannelpartner.Items.FindByText(grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "")).Selected = true;
                ddlinproductname.Items.FindByText(grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[1].Text.Replace("&nbsp;", "")).Selected = true;
                // ddlinproductcode.Text = grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[2].Text.Replace("&nbsp;", "");
                //ddlinppt.Text = grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[4].Text.Replace("&nbsp;", "");
                //ddlinproductcat.Text = grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[3].Text.Replace("&nbsp;", "");
               
                txtpercentage.Text = grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[5].Text.Replace("&nbsp;", "");

                
                grdinsurance.SelectedIndex = -1;

            }

            else if ((item.Text.Trim() != null && item.Text.Trim() == "RELIANCE GENERAL") || item.Text.Trim() == "reliance general" || item.Text.Trim() == "Reliance General")
            {
                try
                {
                    lblMsg.Text = string.Empty;
                    ViewState["Save_Flag"] = "Update";
                    Btn_iNew.Visible = false;
                    Btn_iSave.Visible = true;
                    Btn_iDelete.Visible = true;
                    Btn_iCancle.Visible = true;

                    lblMessage.Text = string.Empty;
                    ddlinproductname.Enabled = false;
                    ddlinproductcode.Enabled = false;
                    ddlinppt.Enabled = false;
                //    ddlinprodsubcat.Enabled = false;
                    ddlinproductcat.Enabled = false;
                    txtpercentage.Enabled = true;

                    group_1.Visible = false;
                    group_2.Visible = false;
                    group_3.Visible = true;
                    group_4.Visible = false;
                    group_5.Visible = true;
               //     group_6.Visible = false;
                    string cellText1 = grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[3].Text;
                    string decodedText = HttpUtility.HtmlDecode(cellText1).Replace("&nbsp;", "").Trim();
                    ddlchannelpartner.Items.FindByText(grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "")).Selected = true;
                    //ddlinproductname.Text = grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[1].Text.Replace("&nbsp;", "");
                    //ddlinproductcode.Text = grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[2].Text.Replace("&nbsp;", "");
                    //ddlinppt.Text = grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[4].Text.Replace("&nbsp;", "");
                    //ddlinproductcat.Items.FindByText(grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[3].Text.Replace("&nbsp;", "")).Selected = true;
                    //ddlinproductcat.Items.FindByText(grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[3].Text.Replace("&nbsp;", "")).Selected = true;
                    ddlinproductcat.SelectedItem.Text = decodedText;

                    txtpercentage.Text = grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[5].Text.Replace("&nbsp;", "");
                  

                    grdinsurance.SelectedIndex = -1;



                }
                catch (Exception EX)
                {
                    throw;

                }


            }

            else if ((item.Text.Trim() != null && item.Text == "HDFC ERGO") || item.Text.Trim() == "hdfc ergo" || item.Text.Trim() == "Hdfc Ergo" || item.Text.Trim() == "HDFC Ergo")
            {
                lblMsg.Text = string.Empty;
                ViewState["Save_Flag"] = "Update";
                Btn_iNew.Visible = false;
                Btn_iSave.Visible = true;
                Btn_iDelete.Visible = true;
                Btn_iCancle.Visible = true;

                lblMessage.Text = string.Empty;
                ddlinproductname.Enabled = false;
                ddlinproductcode.Enabled = false;
              //  ddlinprodsubcat.Enabled = false;
                txtpercentage.Enabled = true;
                ddlinproductcat.Enabled = false;

                group_1.Visible = false;
                group_2.Visible = false;
                group_3.Visible = true;
                group_4.Visible = false;
                group_5.Visible = true;
              //  group_6.Visible = true;

                ddlchannelpartner.Items.FindByText(grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "")).Selected = true;
                string cellText1 = grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[3].Text;
                string decodedText = HttpUtility.HtmlDecode(cellText1).Replace("&nbsp;", "").Trim();
                //ddlinproductcat.Items.FindByText(grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[3].Text.Replace("&nbsp;", "")).Selected = true;
              //  ddlinprodsubcat.Items.FindByText(grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[5].Text.Replace("&nbsp;", "")).Selected = true;
                txtpercentage.Text = grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[5].Text.Replace("&nbsp;", "");
                ddlinproductcat.Text = decodedText;
             
                grdinsurance.SelectedIndex = -1;
            }
            else if ((item.Text.Trim() != null && item.Text == "Niva Bupa") || item.Text.Trim() == "NIVA BUPA" || item.Text.Trim() == "niva bupa" || item.Text.Trim() == "NIVA bupa")
            {
                lblMsg.Text = string.Empty;
                ViewState["Save_Flag"] = "Update";
                Btn_iNew.Visible = false;
                Btn_iSave.Visible = true;
                Btn_iDelete.Visible = true;
                Btn_iCancle.Visible = true;

                lblMessage.Text = string.Empty;
                ddlinproductname.Enabled = false;
                ddlinproductcode.Enabled = false;
                //  ddlinprodsubcat.Enabled = false;
                txtpercentage.Enabled = true;
                ddlinproductcat.Enabled = false;

                group_1.Visible = false;
                group_2.Visible = false;
                group_3.Visible = true;
                group_4.Visible = false;
                group_5.Visible = true;
                //  group_6.Visible = true;

                ddlchannelpartner.Items.FindByText(grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "")).Selected = true;
                string cellText1 = grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[3].Text;
                string decodedText = HttpUtility.HtmlDecode(cellText1).Replace("&nbsp;", "").Trim();
                //ddlinproductcat.Items.FindByText(grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[3].Text.Replace("&nbsp;", "")).Selected = true;
                //  ddlinprodsubcat.Items.FindByText(grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[5].Text.Replace("&nbsp;", "")).Selected = true;
                txtpercentage.Text = grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[5].Text.Replace("&nbsp;", "");
                ddlinproductcat.Text = decodedText;

                grdinsurance.SelectedIndex = -1;
            }


            else if ((item.Text.Trim() != null && item.Text.Trim() == "ICICI") || item.Text.Trim() == "icici" || item.Text.Trim() == "Icici")
            {
                lblMsg.Text = string.Empty;
                ViewState["Save_Flag"] = "Update";
                Btn_iNew.Visible = false;
                Btn_iSave.Visible = true;
                Btn_iDelete.Visible = true;
                Btn_iCancle.Visible = true;

                lblMessage.Text = string.Empty;
                txtpercentage.Enabled = true;
                ddlinproductcode.Enabled = false;
                ddlinppt.Enabled = false;
                ddlinproductname.Enabled = false;
                ddlinproductcat.Enabled = false;
                group_1.Visible = true;
                group_2.Visible = true;
                group_4.Visible = true;
                group_5.Visible = true;
                group_3.Visible = false;
                //group_6.Visible = false;


                ddlchannelpartner.Items.FindByText(grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "")).Selected = true;
                ddlinproductname.Items.FindByText(grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[1].Text.Replace("&nbsp;", "")).Selected = true;
                ddlinproductcode.Items.FindByText(grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[2].Text.Replace("&nbsp;", "")).Selected = true;
                ddlinppt.Items.FindByText(grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[4].Text.Replace("&nbsp;", "")).Selected = true;
                //ddlinproductcat.Text = grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[3].Text.Replace("&nbsp;", "");
                //ddlinprodsubcat.Text = grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[5].Text.Replace("&nbsp;", "");
                txtpercentage.Text = grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[5].Text.Replace("&nbsp;", "");

               
                grdinsurance.SelectedIndex = -1;
            }

            else if ((item.Text.Trim() != null && item.Text.Trim() == "CARE") || item.Text.Trim() == "care" || item.Text.Trim() == "Care")
            {
                lblMsg.Text = string.Empty;
                ViewState["Save_Flag"] = "Update";
                Btn_iNew.Visible = false;
                Btn_iSave.Visible = true;
                Btn_iDelete.Visible = true;
                Btn_iCancle.Visible = true;


                lblMessage.Text = string.Empty;
                txtpercentage.Enabled = true;
               
                group_1.Visible = true;
                group_2.Visible = false;
                group_3.Visible = false;
                group_4.Visible = false;
                group_5.Visible = true;
                //group_6.Visible = false;



                ddlchannelpartner.Items.FindByText(grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "")).Selected = true;
               ddlinproductname.Items.FindByText(grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[1].Text.Replace("&nbsp;", "")).Selected = true;
                //ddlinproductname.Text = grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[1].Text.Replace("&nbsp;", "");
              
                txtpercentage.Text = grdinsurance.Rows[grdinsurance.SelectedIndex].Cells[5].Text.Replace("&nbsp;", "");

               
                grdinsurance.SelectedIndex = -1;
            }
            
           
          


        }
        #endregion

        #region channelbind
        //ddlchannel partner bind
        protected void ddl_channel(object sender, EventArgs e)
        {

            string Selectedvalue = ddlchannelpartner.SelectedValue;


            if (Selectedvalue == "CARE" || Selectedvalue == "Care" || Selectedvalue == "care")
            {
                lblMessage.Text = string.Empty;
                DataTable data = asbainsurace.Getproductname(Selectedvalue);
                
                ddlinproductname.DataSource = data;
                ddlinproductname.DataTextField = "REFNUM_3";
                ddlinproductname.DataValueField = "REFNUM_3";
                ddlinproductname.DataBind();

                
                txtpercentage.Enabled = true;
                ddlinproductname.Enabled = true;
                group_1.Visible = true;
                group_2.Visible = false;
                group_3.Visible = false;
                group_4.Visible = false;
                group_5.Visible = true;
                //group_6.Visible = false;
                asbainsurace.gridpopulated(grdinsurance);
                IClear();
            }
            else if (Selectedvalue == "ICICI" || Selectedvalue == "icici" || Selectedvalue == "Icici")
            {
                lblMessage.Text = string.Empty;

                DataTable data = asbainsurace.Getproductname(Selectedvalue);

                ddlinproductname.DataSource = data;
                ddlinproductname.DataTextField = "REFNUM_3";
                ddlinproductname.DataValueField = "REFNUM_3";
                ddlinproductname.DataBind();

                
                txtpercentage.Enabled = true;
                ddlinproductcode.Enabled = false;
                ddlinppt.Enabled = false;
                ddlinproductname.Enabled = true;
                ddlinproductcat.Enabled = false;
                group_1.Visible = true;
                group_2.Visible = true;
                group_4.Visible = true;
                group_5.Visible = true;
                group_3.Visible = false;
                //group_6.Visible = false;
                asbainsurace.gridpopulated(grdinsurance);
                IClear();
            }
            else if (Selectedvalue == "HDFC Ergo" || Selectedvalue == "HDFC ERGO" || Selectedvalue == "hdfc ergo")
            {
                lblMessage.Text = string.Empty;
                DataTable productcat = asbainsurace.Product_cat(Selectedvalue);
                ddlinproductcat.DataSource = productcat;
                ddlinproductcat.DataTextField = "TERMINAL_ID";
                ddlinproductcat.DataValueField = "TERMINAL_ID";
                ddlinproductcat.DataBind();





               
                ddlinproductname.Enabled = false;
                ddlinproductcode.Enabled = false;
                 //ddlinprodsubcat.Enabled = false;
                txtpercentage.Enabled = true;
                ddlinproductcat.Enabled = true;

                group_1.Visible = false;
                group_2.Visible = false;
                group_3.Visible = true;
                group_4.Visible = false;
                group_5.Visible = true;
             //   group_6.Visible = true;
                asbainsurace.gridpopulated(grdinsurance);
                IClear();


            }
                //niva bupa
            else if (Selectedvalue == "Niva Bupa" || Selectedvalue == "NIVA BUPA" || Selectedvalue == "niva bupa")
            {
                lblMessage.Text = string.Empty;
                DataTable productcat = asbainsurace.Product_cat(Selectedvalue);
                ddlinproductcat.DataSource = productcat;
                ddlinproductcat.DataTextField = "TERMINAL_ID";
                ddlinproductcat.DataValueField = "TERMINAL_ID";
                ddlinproductcat.DataBind();






                ddlinproductname.Enabled = false;
                ddlinproductcode.Enabled = false;
                //ddlinprodsubcat.Enabled = false;
                txtpercentage.Enabled = true;
                ddlinproductcat.Enabled = true;

                group_1.Visible = false;
                group_2.Visible = false;
                group_3.Visible = true;
                group_4.Visible = false;
                group_5.Visible = true;
                //   group_6.Visible = true;
                asbainsurace.gridpopulated(grdinsurance);
                IClear();


            }
            else if (Selectedvalue == "HDFC" || Selectedvalue == "Hdfc" || Selectedvalue == "hdfc")
            {
                lblMessage.Text = string.Empty;
                DataTable data = asbainsurace.Getproductname(Selectedvalue);

                ddlinproductname.DataSource = data;
                ddlinproductname.DataTextField = "REFNUM_3";
                ddlinproductname.DataValueField = "REFNUM_3";
                ddlinproductname.DataBind();
               
               
                ddlinproductname.Enabled = true;
                ddlinproductcode.Enabled = false;
                ddlinppt.Enabled = false;
               // ddlinprodsubcat.Enabled = false;
                txtpercentage.Enabled = true;
                ddlinproductcat.Enabled = false;

                group_1.Visible = true;
                group_2.Visible = true;
                group_3.Visible = false;
                group_4.Visible = true;
                group_5.Visible = true;
              //  group_6.Visible = false;
                asbainsurace.gridpopulated(grdinsurance);
                IClear();


            }
            else if (Selectedvalue == "ICICIL" || Selectedvalue == "Icicil" || Selectedvalue == "icicil")
            {
                lblMessage.Text = string.Empty;
                //product name
                DataTable data = asbainsurace.Getproductname(Selectedvalue);

                ddlinproductname.DataSource = data;
                ddlinproductname.DataTextField = "REFNUM_3";
                ddlinproductname.DataValueField = "REFNUM_3";
                ddlinproductname.DataBind();


               
                ddlinproductname.Enabled = true;
                ddlinproductcode.Enabled = false;
                ddlinppt.Enabled = false;
                //ddlinprodsubcat.Enabled = false;
                txtpercentage.Enabled = true;
                ddlinproductcat.Enabled = false;

                group_1.Visible = true;
                group_2.Visible = false;
                group_3.Visible = false;
                group_4.Visible = false;
                group_5.Visible = true;
               // group_6.Visible = false;
                asbainsurace.gridpopulated(grdinsurance);
                IClear();


            }
            else if (Selectedvalue == "BALIC" || Selectedvalue == "balic" || Selectedvalue == "Balic")
            {
                lblMessage.Text = string.Empty;

                DataTable data = asbainsurace.Getproductname(Selectedvalue);

                ddlinproductname.DataSource = data;
                ddlinproductname.DataTextField = "REFNUM_3";
                ddlinproductname.DataValueField = "REFNUM_3";
                ddlinproductname.DataBind();

                ddlinproductname.Enabled = true;
                ddlinproductcode.Enabled = false;
                ddlinppt.Enabled = false;
               // ddlinprodsubcat.Enabled = false;
                txtpercentage.Enabled = true;
                ddlinproductcat.Enabled = false;

                group_1.Visible = true;
                group_2.Visible = true;
                group_3.Visible = false;
                group_4.Visible = true;
                group_5.Visible = true;
              //  group_6.Visible = false;
                asbainsurace.gridpopulated(grdinsurance);
                IClear();


            }
            else if (Selectedvalue == "CHOLA" || Selectedvalue == "chola" || Selectedvalue == "Chola")
            {
                lblMessage.Text = string.Empty;
                DataTable DTPRODUCTCAT = asbainsurace.productcatforchola(Selectedvalue);

                ddlinproductcat.DataSource = DTPRODUCTCAT;
                ddlinproductcat.DataTextField = "PAN";
                ddlinproductcat.DataValueField = "PAN";
                ddlinproductcat.DataBind();


                
                ddlinproductname.Enabled = false;
                ddlinproductcode.Enabled = false;
                ddlinppt.Enabled = false;
              //  ddlinprodsubcat.Enabled = false;
                ddlinproductcat.Enabled = true;
                txtpercentage.Enabled = true;

                group_1.Visible = false;
                group_2.Visible = false;
                group_3.Visible = true;
                group_4.Visible = false;
                group_5.Visible = true;
               // group_6.Visible = false;
                asbainsurace.gridpopulated(grdinsurance);
                IClear();


            }
            else if (Selectedvalue == "Reliance General" || Selectedvalue == "RELIANCE GENERAL" || Selectedvalue == "reliance general")
            {

                lblMessage.Text = string.Empty;
                DataTable databind = asbainsurace.productcatforReliance(Selectedvalue);
                ddlinproductcat.DataSource = databind;
                ddlinproductcat.DataTextField = "TERMINAL_ID";
                ddlinproductcat.DataValueField = "TERMINAL_ID";
                ddlinproductcat.DataBind();


                ddlinproductname.Enabled = false;
                ddlinproductcode.Enabled = false;
                ddlinppt.Enabled = false;
                //ddlinprodsubcat.Enabled = false;
                ddlinproductcat.Enabled = true;
                txtpercentage.Enabled = true;

                group_1.Visible = false;
                group_2.Visible = false;
                group_3.Visible = true;
                group_4.Visible = false;
                group_5.Visible = true;
              //  group_6.Visible = false;
                asbainsurace.gridpopulated(grdinsurance);
                IClear();


            }
            else if (Selectedvalue == "RS" || Selectedvalue == "rs" || Selectedvalue == "Rs")
            {
                lblMessage.Text = string.Empty;

               
                DataTable data = asbainsurace.Getproductname(Selectedvalue);

                ddlinproductname.DataSource = data;
                ddlinproductname.DataTextField = "REFNUM_3";
                ddlinproductname.DataValueField = "REFNUM_3";
                ddlinproductname.DataBind();


                ddlinproductname.Enabled = true;
                ddlinproductcode.Enabled = false;
                ddlinppt.Enabled = false;
              //  ddlinprodsubcat.Enabled = false;
                ddlinproductcat.Enabled = false;
                txtpercentage.Enabled = true;

                group_1.Visible = true;
                group_2.Visible = false;
                group_3.Visible = false;
                group_4.Visible = false;
                group_5.Visible = true;
              //  group_6.Visible = false;
                asbainsurace.gridpopulated(grdinsurance);
                IClear();


            }
            
            
          
            
        }
        #endregion
        //isurance productbind
        protected void AsbaProductbind()
        {
            DataTable data = asbainsurace.Getproductdetail();
            ddlchannelpartner.DataSource = data;
            ddlchannelpartner.DataTextField = "AC_NUM1";
            ddlchannelpartner.DataValueField = "AC_NUM1";
            ddlchannelpartner.DataBind();
            ddlchannelpartner.Items.Insert(0, new ListItem("--Select--", "0"));
            ddlchannelpartner.SelectedIndex = 0; // Make "--Select--" the default selected item
          


        }
        //lockboxinsurance
        public void IClear()
        {
            ddlinproductname.Items.Insert(0, new ListItem("--Select--", "0"));
            ddlinproductname.SelectedIndex = 0;

            ddlinppt.Items.Insert(0, new ListItem("--Select--", "0"));
            ddlinppt.SelectedIndex = 0;

            ddlinproductcode.Items.Insert(0, new ListItem("--Select--", "0"));
            ddlinproductcode.SelectedIndex = 0;

            //ddlinprodsubcat.Items.Insert(0, new ListItem("--Select--", "0"));
            //ddlinprodsubcat.SelectedIndex = 0;

            ddlinproductcat.Items.Insert(0, new ListItem("--Select--", "0"));
            ddlinproductcat.SelectedIndex = 0;

           
            txtpercentage.Text = "";

        }
        public void lockboxinsurance()
        {
            ddlchannelpartner.Items.Insert(0, new ListItem("--Select--", "0"));
            ddlchannelpartner.Enabled = true;
            ddlchannelpartner.SelectedIndex = 0;
            ddlchannelpartner.Enabled = false;
            Btn_iNew.Visible = true;
            Btn_iCancle.Visible = false;
            Btn_iDelete.Visible = false;
            Btn_iSave.Visible = false;
            Btn_iEdit.Visible = false;
            ddlchannelpartner.SelectedIndex = 0;
            txtpercentage.Enabled = false;
            ddlinproductname.Enabled = false;
            ddlinproductcat.Enabled = false;
            ddlinproductcode.Enabled = false;
            ddlinppt.Enabled = false;
           // ddlinprodsubcat.Enabled = false;
           


        }
        
        //public void unlock()
        //{
        //    txtpercentage.Enabled = true;
        //    ddlinproductname.Enabled = true;
        //    ddlinproductcat.Enabled = true;
        //    ddlinproductcode.Enabled = true;
        //    ddlinppt.Enabled = true;

        //}
        protected void Btn_iNew_Click(object sender, EventArgs e)
        {
            ViewState["Save_Flag"] = "Insert";

            lblMsg.Text = string.Empty;
            ddlchannelpartner.Enabled = true;
            Btn_iSave.Visible = true;
            Btn_iCancle.Visible = true;
            Btn_iNew.Visible = false;
            IClear();
            AsbaProductbind();
            

        }
        protected void Btn_iEdit_Click(object sender, EventArgs e)
        {
       

        }

        protected void Btn_iSave_Click(object sender, EventArgs e)
        {
            try
            {
                lblMessage.Text = string.Empty;
                //SAVE
                if (ViewState["Save_Flag"].ToString() == "Insert")
                {
                    //SAVE
                    if (ddlchannelpartner.SelectedValue == "CARE" || ddlchannelpartner.SelectedValue == "Care" || ddlchannelpartner.SelectedValue == "care")
                    {
                        asbainsurace.Carecomm(ddlchannelpartner.SelectedValue, ddlinproductname.Text, txtpercentage.Text, "Insert");
                        lblMessage.ForeColor = System.Drawing.Color.Green;
                        lblMessage.Text = "Saved Successfully";
                        IClear();
                        asbainsurace.gridpopulated(grdinsurance);
                        lockboxinsurance();


                    }
                    //SAVE
                    else if (ddlchannelpartner.SelectedValue == "ICICI" || ddlchannelpartner.SelectedValue == "icici" || ddlchannelpartner.SelectedValue == "Icici")
                    {
                        asbainsurace.Icicicommission(ddlchannelpartner.SelectedValue, ddlinproductname.Text, ddlinproductcode.Text, ddlinppt.Text,txtpercentage.Text,"Insert");
                        lblMessage.ForeColor = System.Drawing.Color.Green;
                        lblMessage.Text = "Saved Successfully";
                        IClear();
                        asbainsurace.gridpopulated(grdinsurance);
                        lockboxinsurance();

                    }
                    //SAVE
                    else if (ddlchannelpartner.SelectedValue == "ICICIL" || ddlchannelpartner.SelectedValue == "icicil" || ddlchannelpartner.SelectedValue == "Icicil")
                    {
                        asbainsurace.Icicil(ddlchannelpartner.SelectedValue, ddlinproductname.Text,txtpercentage.Text, "Insert");
                        lblMessage.ForeColor = System.Drawing.Color.Green;
                        lblMessage.Text = "Saved Successfully";
                        IClear();
                        asbainsurace.gridpopulated(grdinsurance);
                        lockboxinsurance();

                    }
                    //SAVE
                    else if (ddlchannelpartner.SelectedValue == "HDFC ERGO" || ddlchannelpartner.SelectedValue == "hdfc ergo" || ddlchannelpartner.SelectedValue == "HDFC Ergo")
                    {
                       // asbainsurace.HdfcErgo(ddlchannelpartner.SelectedValue, ddlinproductcat.SelectedValue, ddlinprodsubcat.SelectedValue, txtpercentage.Text, "Insert");
                        asbainsurace.HdfcErgo(ddlchannelpartner.SelectedValue, ddlinproductcat.SelectedValue, txtpercentage.Text, "Insert");

                        lblMessage.ForeColor = System.Drawing.Color.Green;
                        lblMessage.Text = "Saved Successfully";
                        IClear();
                        asbainsurace.gridpopulated(grdinsurance);
                        lockboxinsurance();


                    }
                    else if (ddlchannelpartner.SelectedValue == "Niva Bupa" || ddlchannelpartner.SelectedValue == "niva bupa" || ddlchannelpartner.SelectedValue == "NIVA bupa")
                    {
                        // asbainsurace.HdfcErgo(ddlchannelpartner.SelectedValue, ddlinproductcat.SelectedValue, ddlinprodsubcat.SelectedValue, txtpercentage.Text, "Insert");
                        asbainsurace.nivabupa(ddlchannelpartner.SelectedValue, ddlinproductcat.SelectedValue, txtpercentage.Text, "Insert");

                        lblMessage.ForeColor = System.Drawing.Color.Green;
                        lblMessage.Text = "Saved Successfully";
                        IClear();
                        asbainsurace.gridpopulated(grdinsurance);
                        lockboxinsurance();


                    }
                    //SAVE
                    else if (ddlchannelpartner.SelectedValue == "HDFC" || ddlchannelpartner.SelectedValue == "hdfc" || ddlchannelpartner.SelectedValue == "Hdfc")
                    {
                        asbainsurace.Hdfc(ddlchannelpartner.SelectedValue, ddlinproductname.Text, ddlinproductcode.Text,ddlinppt.Text,txtpercentage.Text, "Insert");
                        lblMessage.ForeColor = System.Drawing.Color.Green;
                        lblMessage.Text = "Saved Successfully";
                        IClear();
                        asbainsurace.gridpopulated(grdinsurance);
                        lockboxinsurance();


                    }
                    //SAVE
                    else if (ddlchannelpartner.SelectedValue == "BALIC" || ddlchannelpartner.SelectedValue == "Balic" || ddlchannelpartner.SelectedValue == "balic")
                    {
                        asbainsurace.Balic(ddlchannelpartner.SelectedValue,ddlinproductname.Text,ddlinproductcode.Text,ddlinppt.Text,txtpercentage.Text, "Insert");
                        lblMessage.ForeColor = System.Drawing.Color.Green;
                        lblMessage.Text = "Saved Successfully";
                        IClear();
                        asbainsurace.gridpopulated(grdinsurance);
                        lockboxinsurance();
                       


                    }
                    //SAVE
                    else if (ddlchannelpartner.SelectedValue == "CHOLA" || ddlchannelpartner.SelectedValue == "chola" || ddlchannelpartner.SelectedValue == "Chola")
                    {
                        asbainsurace.Chola(ddlchannelpartner.SelectedValue,ddlinproductcat.Text,txtpercentage.Text,"Insert");
                        lblMessage.ForeColor = System.Drawing.Color.Green;
                        lblMessage.Text = "Saved Successfully";
                        IClear();
                        asbainsurace.gridpopulated(grdinsurance);
                        lockboxinsurance();



                    }
                    //SAVE
                    else if (ddlchannelpartner.SelectedValue == "RELIANCE GENERAL" || ddlchannelpartner.SelectedValue == "reliance general" || ddlchannelpartner.SelectedValue == "Reliance General")
                    {
                        asbainsurace.Reliance(ddlchannelpartner.SelectedValue,ddlinproductcat.Text, txtpercentage.Text, "Insert");
                        lblMessage.ForeColor = System.Drawing.Color.Green;
                        lblMessage.Text = "Saved Successfully";
                        IClear();
                        asbainsurace.gridpopulated(grdinsurance);
                        lockboxinsurance();



                    }
                    //SAVE
                    else if (ddlchannelpartner.SelectedValue == "rs" || ddlchannelpartner.SelectedValue == "RS" || ddlchannelpartner.SelectedValue == "Rs")
                    {
                        asbainsurace.Rs(ddlchannelpartner.SelectedValue,ddlinproductname.Text,txtpercentage.Text, "Insert");
                        lblMessage.ForeColor = System.Drawing.Color.Green;
                        lblMessage.Text = "Saved Successfully";
                        IClear();
                        asbainsurace.gridpopulated(grdinsurance);
                        lockboxinsurance();



                    }

                }
                    //UPDATE
                else if (ViewState["Save_Flag"].ToString() == "Update")
                {
                    lblMessage.Text = string.Empty;
                    //UPDATE
                    if (ddlchannelpartner.SelectedValue == "CARE" || ddlchannelpartner.SelectedValue == "Care" || ddlchannelpartner.SelectedValue == "care")
                    {
                        asbainsurace.Carecomm(ddlchannelpartner.SelectedValue, ddlinproductname.Text, txtpercentage.Text, "Update");
                        lblMessage.ForeColor = System.Drawing.Color.Green;
                        lblMessage.Text = "Updated Successfully";
                        IClear();
                        asbainsurace.gridpopulated(grdinsurance);
                        lockboxinsurance();
                        Btn_iNew.Visible = true;
                        Btn_iSave.Visible = false;
                        Btn_iDelete.Visible = false;
                        Btn_iCancle.Visible = false;
                        group_1.Visible = true;
                        group_2.Visible = true;
                        group_3.Visible = true;
                        group_4.Visible = true;
                       // group_6.Visible = true;
                        group_5.Visible = true;
                        IClear();
                        


                    }
                    //UPDATE
                    else if (ddlchannelpartner.SelectedValue == "HDFC Ergo" || ddlchannelpartner.SelectedValue == "hdfc ergo" || ddlchannelpartner.SelectedValue == "Hdfc Ergo")
                    {
                        //asbainsurace.HdfcErgo(ddlchannelpartner.SelectedValue, ddlinproductcat.SelectedValue, ddlinprodsubcat.SelectedValue, txtpercentage.Text, "Update");
                        asbainsurace.HdfcErgo(ddlchannelpartner.SelectedValue, ddlinproductcat.SelectedValue, txtpercentage.Text, "Update");

                        lblMessage.ForeColor = System.Drawing.Color.Green;
                        lblMessage.Text = "Updated Successfully";
                        IClear();
                        asbainsurace.gridpopulated(grdinsurance);
                        lockboxinsurance();
                        Btn_iNew.Visible = true;
                        Btn_iSave.Visible = false;
                        Btn_iDelete.Visible = false;
                        Btn_iCancle.Visible = false;
                        group_1.Visible = true;
                        group_2.Visible = true;
                        group_3.Visible = true;
                        group_4.Visible = true;
                     //   group_6.Visible = true;
                        group_5.Visible = true;
                        IClear();
                       


                    }
                        //upadate niva bupa
                    else if (ddlchannelpartner.SelectedValue == "Niva Bupa" || ddlchannelpartner.SelectedValue == "niva bupa" || ddlchannelpartner.SelectedValue == "NIVA bupa")
                    {
                        //asbainsurace.HdfcErgo(ddlchannelpartner.SelectedValue, ddlinproductcat.SelectedValue, ddlinprodsubcat.SelectedValue, txtpercentage.Text, "Update");
                        asbainsurace.nivabupa(ddlchannelpartner.SelectedValue, ddlinproductcat.SelectedValue, txtpercentage.Text, "Update");

                        lblMessage.ForeColor = System.Drawing.Color.Green;
                        lblMessage.Text = "Updated Successfully";
                        IClear();
                        asbainsurace.gridpopulated(grdinsurance);
                        lockboxinsurance();
                        Btn_iNew.Visible = true;
                        Btn_iSave.Visible = false;
                        Btn_iDelete.Visible = false;
                        Btn_iCancle.Visible = false;
                        group_1.Visible = true;
                        group_2.Visible = true;
                        group_3.Visible = true;
                        group_4.Visible = true;
                        //   group_6.Visible = true;
                        group_5.Visible = true;
                        IClear();



                    }
                    //UPDATE
                    else if (ddlchannelpartner.SelectedValue == "HDFC" || ddlchannelpartner.SelectedValue == "hdfc" || ddlchannelpartner.SelectedValue == "Hdfc")
                    {
                        asbainsurace.Hdfc(ddlchannelpartner.SelectedValue, ddlinproductname.Text, ddlinproductcode.Text, ddlinppt.Text, txtpercentage.Text, "Update");
                        lblMessage.ForeColor = System.Drawing.Color.Green;
                        lblMessage.Text = "Updated Successfully";
                        IClear();
                        asbainsurace.gridpopulated(grdinsurance);
                        lockboxinsurance();
                        Btn_iNew.Visible = true;
                        Btn_iSave.Visible = false;
                        Btn_iDelete.Visible = false;
                        Btn_iCancle.Visible = false;
                        group_1.Visible = true;
                        group_2.Visible = true;
                        group_3.Visible = true;
                        group_4.Visible = true;
                       // group_6.Visible = true;
                        group_5.Visible = true;
                        IClear();
                        
                       

                    }
                    //UPDATE
                    else if (ddlchannelpartner.SelectedValue == "ICICI" || ddlchannelpartner.SelectedValue == "icici" || ddlchannelpartner.SelectedValue == "Icici")
                    {

                        asbainsurace.Icicicommission(ddlchannelpartner.SelectedValue, ddlinproductname.Text, ddlinproductcode.Text, ddlinppt.Text, txtpercentage.Text, "Update");
                        lblMessage.ForeColor = System.Drawing.Color.Green;
                        lblMessage.Text = "Updated Successfully";
                        IClear();
                        asbainsurace.gridpopulated(grdinsurance);
                        lockboxinsurance();
                        Btn_iNew.Visible = true;
                        Btn_iSave.Visible = false;
                        Btn_iDelete.Visible = false;
                        Btn_iCancle.Visible = false;
                        group_1.Visible = true;
                        group_2.Visible = true;
                        group_3.Visible = true;
                        group_4.Visible = true;
                        //group_6.Visible = true;
                        group_5.Visible = true;
                        IClear();
                        

                    }
                    //UPDATE
                    else if (ddlchannelpartner.SelectedValue == "ICICIL" || ddlchannelpartner.SelectedValue == "icicil" || ddlchannelpartner.SelectedValue == "Icicil")
                    {
                        asbainsurace.Icicil(ddlchannelpartner.SelectedValue, ddlinproductname.Text, txtpercentage.Text, "Update");
                        lblMessage.ForeColor = System.Drawing.Color.Green;
                        lblMessage.Text = "Updated Successfully";
                        IClear();
                        asbainsurace.gridpopulated(grdinsurance);
                        lockboxinsurance();
                        Btn_iNew.Visible = true;
                        Btn_iSave.Visible = false;
                        Btn_iDelete.Visible = false;
                        Btn_iCancle.Visible = false;
                        group_1.Visible = true;
                        group_2.Visible = true;
                        group_3.Visible = true;
                        group_4.Visible = true;
                       // group_6.Visible = true;
                        group_5.Visible = true;
                        IClear();
                        

                    }
                    //UPDATE
                    else if (ddlchannelpartner.SelectedValue == "BALIC" || ddlchannelpartner.SelectedValue == "balic" || ddlchannelpartner.SelectedValue == "Balic")
                    {
                        asbainsurace.Balic(ddlchannelpartner.SelectedValue, ddlinproductname.Text, ddlinproductcode.Text, ddlinppt.Text, txtpercentage.Text, "Update");
                        lblMessage.ForeColor = System.Drawing.Color.Green;
                        lblMessage.Text = "Updated Successfully";
                        IClear();
                        asbainsurace.gridpopulated(grdinsurance);
                        lockboxinsurance();
                        Btn_iNew.Visible = true;
                        Btn_iSave.Visible = false;
                        Btn_iDelete.Visible = false;
                        Btn_iCancle.Visible = false;
                        group_1.Visible = true;
                        group_2.Visible = true;
                        group_3.Visible = true;
                        group_4.Visible = true;
                       // group_6.Visible = true;
                        group_5.Visible = true;
                        IClear();
                        
                    }
                    //UPDATE
                    else if (ddlchannelpartner.SelectedValue == "rs" || ddlchannelpartner.SelectedValue == "RS" || ddlchannelpartner.SelectedValue == "Rs")
                    {
                        asbainsurace.Rs(ddlchannelpartner.SelectedValue,ddlinproductname.Text, txtpercentage.Text, "Update");
                        lblMessage.ForeColor = System.Drawing.Color.Green;
                        lblMessage.Text = "Updated Successfully";
                        IClear();
                        asbainsurace.gridpopulated(grdinsurance);
                        lockboxinsurance();
                        Btn_iNew.Visible = true;
                        Btn_iSave.Visible = false;
                        Btn_iDelete.Visible = false;
                        Btn_iCancle.Visible = false;
                        group_1.Visible = true;
                        group_2.Visible = true;
                        group_3.Visible = true;
                        group_4.Visible = true;
                       // group_6.Visible = true;
                        group_5.Visible = true;
                        IClear();
                        

                    }
                    //UPDATE
                    else if (ddlchannelpartner.SelectedValue == "RELIANCE GENERAL" || ddlchannelpartner.SelectedValue == "Reliance General" || ddlchannelpartner.SelectedValue == "reliance general")
                    {
                        asbainsurace.Reliance(ddlchannelpartner.SelectedValue,ddlinproductcat.Text, txtpercentage.Text, "Update");
                        lblMessage.ForeColor = System.Drawing.Color.Green;
                        lblMessage.Text = "Updated Successfully";
                        IClear();
                        asbainsurace.gridpopulated(grdinsurance);
                        lockboxinsurance();
                        Btn_iNew.Visible = true;
                        Btn_iSave.Visible = false;
                        Btn_iDelete.Visible = false;
                        Btn_iCancle.Visible = false;
                        group_1.Visible = true;
                        group_2.Visible = true;
                        group_3.Visible = true;
                        group_4.Visible = true;
                       // group_6.Visible = true;
                        group_5.Visible = true;
                        IClear();
                       
                    }
                    //UPDATE
                    else if (ddlchannelpartner.SelectedValue == "CHOLA" || ddlchannelpartner.SelectedValue == "chola" || ddlchannelpartner.SelectedValue == "Chola")
                    {
                        asbainsurace.Chola(ddlchannelpartner.SelectedValue, ddlinproductcat.Text, txtpercentage.Text, "Update");
                        lblMessage.ForeColor = System.Drawing.Color.Green;
                        lblMessage.Text = "Updated Successfully";
                        IClear();
                        asbainsurace.gridpopulated(grdinsurance);
                        lockboxinsurance();
                        Btn_iNew.Visible = true;
                        Btn_iSave.Visible = false;
                        Btn_iDelete.Visible = false;
                        Btn_iCancle.Visible = false;
                        group_1.Visible = true;
                        group_2.Visible = true;
                        group_3.Visible = true;
                        group_4.Visible = true;
                      //  group_6.Visible = true;
                        group_5.Visible = true;
                        IClear();
                       
                        
                    }




                }

            }
            catch (Exception ex)
            {
                
                lblMessage.Text = string.Empty;
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = ex.Message;
            }
            

        }
        protected void Btn_iDelete_Click(object sender, EventArgs e)
        {
            try
            {
                lblMsg.Text = string.Empty;
                ViewState["Save_Flag"] = "Delete";

                if (ViewState["Save_Flag"].ToString() == "Delete")
                {
                    //asbainsurace.Data_delete(ddlchannelpartner.SelectedValue,ddlinproductname.Text,ddlinproductcode.Text,ddlinproductcat.Text,ddlinppt.Text,ddlinprodsubcat.Text,txtpercentage.Text,"Delete");
                    asbainsurace.Data_delete(ddlchannelpartner.SelectedValue, ddlinproductname.Text, ddlinproductcode.Text, ddlinproductcat.Text, ddlinppt.Text, txtpercentage.Text, "Delete");

                    asbainsurace.gridpopulated(grdinsurance);
                    lblMessage.ForeColor = System.Drawing.Color.Green;
                    lblMessage.Text = "Successfully Deleted";
                    lockboxinsurance();
                    Btn_iNew.Visible = true;
                    Btn_iSave.Visible = false;
                    Btn_iDelete.Visible = false;
                    Btn_iCancle.Visible = false;
                    group_1.Visible = true;
                    group_2.Visible = true;
                    group_3.Visible = true;
                    group_4.Visible = true;
                   // group_6.Visible = true;
                    group_5.Visible = true;
                    IClear();
                  
                  
                }


            }
            catch (Exception ex)
            {

                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Error: " + ex.Message;


            }


        }
        protected void Btn_iCancle_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            lockboxinsurance();
            group_1.Visible = true;
            group_2.Visible = true;
            group_3.Visible = true;
            group_4.Visible = true;
           // group_6.Visible = true;
            group_5.Visible = true;
            IClear();
            ddlchannelpartner.SelectedIndex = 0;

           
                
        }
        
    }
        
       
}