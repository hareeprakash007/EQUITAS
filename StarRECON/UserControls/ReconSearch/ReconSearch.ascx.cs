using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections;
 
namespace StarRecon.UserControls.ReconSearch
{
    public partial class ReconSearch : System.Web.UI.UserControl
    {
        private string _SearchField, _Condition, _BindColumns, _BindObjects;
        private int _BindColPosition;
        private string[] _GetColumns = new string[20];
        private string _SearchString = "";
        private string _SearchAllString = "";
        private ArrayList Gcolumns = new ArrayList(20);
        private ArrayList _SearchDisply = new ArrayList();
        private Boolean _BindObjectClear = true;
        private Boolean _BindObjectHiddenClear = true;
        private int _MaxCharacter;
        public string BindColums
        {
            set
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    _BindColumns = value.ToUpper();
                    Session["Bcol" + txtSearch.ClientID.ToString()] = value.ToUpper();
                }
                else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                {
                    _BindColumns = value;
                    Session["Bcol" + txtSearch.ClientID.ToString()] = value;
                }
            }
            get
            {
                return _BindColumns;
            }
        }
        public string SearchString
        {
            set
            {
                _SearchString = value;
                Session[txtSearch.ClientID.ToString()] = value;
            }
            get
            {
                return _SearchString;
            }
        }
        public string SearchAllString
        {
            set
            {
                _SearchAllString = value;
            }
            get
            {
                return _SearchAllString;
            }
        }

        public Boolean BindObjectClear
        {
            get
            {
                return _BindObjectClear;
            }
            set
            {
                _BindObjectClear = value;
                Session["BObjCl" + txtSearch.ClientID.ToString()] = value;
            }
        }

        public string BindObjects
        {
            set
            {
                _BindObjects = value;
                Session["Bobj" + txtSearch.ClientID.ToString()] = value;
            }
            get
            {
                return _BindObjects;
            }
        }
        public string Accesskey
        {
            set
            {
                txtSearch.AccessKey = value;
            }
        }

        public int MaxCharacter
        {
            set
            {
                _MaxCharacter = 0;
                Session["QMc" + txtSearch.ClientID.ToString()] = value;
            }
            get
            {
                return _MaxCharacter;
            }
        }

        public Boolean BindObjectHiddenClear
        {
            get
            {
                return _BindObjectHiddenClear;
            }
            set
            {
                _BindObjectHiddenClear = value;
                Session["BObjHCl" + txtSearch.ClientID.ToString()] = value;
            }
        }

        public string SearchColumn
        {
            set
            {
                _SearchField = value;
            }
        }
        public int Width
        {
            set
            {
                txtSearch.Width = value;
                Session["PGWidth" + txtSearch.ClientID.ToString()] = value;
            }
        }
        public string Text
        {
            set
            {
                txtSearch.Text = value;
                Session["SText" + txtSearch.ClientID.ToString()] = value;
            }
            get
            {
                return txtSearch.Text;
            }
        }

        public int GridWidth
        {
            set
            {
                Session["PGWidth" + txtSearch.ClientID.ToString()] = value;
            }
        }
        public int GridHeight
        {
            set
            {
                Session["PGHeight" + txtSearch.ClientID.ToString()] = value;
            }
            get
            {
                return 1;
            }
        }

        public int GridLeft
        {
            set
            {
                Session["PGLeft" + txtSearch.ClientID.ToString()] = value;
            }
        }

        public int GridTop
        {
            set
            {
                Session["PGTop" + txtSearch.ClientID.ToString()] = value;
            }
        }

        public string Client_ID
        {
            get
            {
                return txtSearch.ClientID;
            }
        }

        public int BindColPosition
        {
            set
            {
                _BindColPosition = value;
            }
        }
        public string Condition
        {
            set
            {
                _Condition = value;
            }
        }

        public short TabIndex
        {
            set
            {
                txtSearch.TabIndex = value;
                Session["STIndex" + txtSearch.ClientID.ToString()] = value;
            }
            get
            { return txtSearch.TabIndex; }
        }

        public Int16 IsAlphaNumeric     // Query Condition without Where
        {
            set
            {
                Session["QIsAlpha" + txtSearch.ClientID.ToString()] = value;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["QMc" + txtSearch.ClientID.ToString()] != null)
                    txtSearch.MaxLength = int.Parse(Session["QMc" + txtSearch.ClientID.ToString()].ToString());
                PalGrid.Attributes.Add("top", "200px");
                if (Session["UserId"] == null)
                {
                    //Response.Redirect("~/error.aspx");
                }
                if (!IsPostBack)
                {
                }

                PalGrid.Visible = true;
                if (Session["BObjCl" + txtSearch.ClientID.ToString()] == null)
                    Session["BObjCl" + txtSearch.ClientID.ToString()] = "TRUE";
                if (Session["BObjHCl" + txtSearch.ClientID.ToString()] == null)
                    Session["BObjHCl" + txtSearch.ClientID.ToString()] = "TRUE";

                txtSearch.Attributes.Add("onKeyUp", "return QuickAjaxFunction('" + txtSearch.ClientID + "','" + Session[txtSearch.ClientID.ToString()] + "','" + PalGrid.ClientID + "','" + Session["Bobj" + txtSearch.ClientID.ToString()] + "','" + Session["Bcol" + txtSearch.ClientID.ToString()] + "','" + PalGrid.ClientID + "','" + QSHidden.ClientID + "',event);");
                txtSearch.Attributes.Add("onKeyDown", "return QAFun_keyDown('" + txtSearch.ClientID + "','" + Session[txtSearch.ClientID.ToString()] + "','" + PalGrid.ClientID + "','" + Session["Bobj" + txtSearch.ClientID.ToString()] + "','" + Session["Bcol" + txtSearch.ClientID.ToString()] + "','" + PalGrid.ClientID + "','" + Session["BObjCl" + txtSearch.ClientID.ToString()] + "','" + Session["BObjHCl" + txtSearch.ClientID.ToString()] + "','" + Session["QIsAlpha" + txtSearch.ClientID.ToString()] + "',event);");
                txtSearch.Attributes.Add("onKeyPress", "return ConvertCase(" + txtSearch.ClientID + ",event);");


                txtSearch.Attributes.Add("onfocus", "HideGrid('" + PalGrid.ClientID + "');");
                if (Session["PGLeft" + txtSearch.ClientID.ToString()] != null)
                    PalGrid.Style.Add("Left", Session["PGLeft" + txtSearch.ClientID.ToString()].ToString() + "px");
                if (Session["PGTop" + txtSearch.ClientID.ToString()] != null)
                    PalGrid.Style.Add("Top", Session["PGTop" + txtSearch.ClientID.ToString()].ToString() + "px");

                if (Session["PGHeight" + txtSearch.ClientID.ToString()] != null)
                    PalGrid.Style.Add("Height", Session["PGHeight" + txtSearch.ClientID.ToString()].ToString() + "px");
                if (Session["PGWidth" + txtSearch.ClientID.ToString()] != null)
                    PalGrid.Style.Add("Width", Session["PGWidth" + txtSearch.ClientID.ToString()].ToString() + "px");
                if (Session["STIndex" + txtSearch.ClientID.ToString()] != null)
                    PalGrid.Attributes.Add("tabIndex", Session["STIndex" + txtSearch.ClientID.ToString()].ToString());

            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }
        private void ShowMsg(string Msg)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
        }
    }
}