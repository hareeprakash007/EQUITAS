<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="Config_Merchant.aspx.cs" Inherits="StarRecon.Config_Merchant" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
 <style type="text/css">
#txtSearch
{
 font-size:12px;
 font-family:Calibri;
 width:200px;
 height:20px;
 color:Green;
 }
 .search
 {
     left:500px;
 }
</style>
<script type="text/javascript">
    function Search_Gridview(strKey) {
        var strGV = '<%= grvPosID.ClientID %>'
        var strData = strKey.value.toLowerCase().split(" ");
        var tblData = document.getElementById(strGV);

        var rowData;
        for (var i = 1; i < tblData.rows.length; i++) {
            rowData = tblData.rows[i].innerHTML;
            var styleDisplay = 'none';
            for (var j = 0; j < strData.length; j++) {
                if (rowData.toLowerCase().indexOf(strData[j]) >= 0)
                    styleDisplay = '';
                else {
                    styleDisplay = 'none';
                    break;
                }
            }
            tblData.rows[i].style.display = styleDisplay;
        }
    }    
    </script>
    <script type="text/javascript">
        var specialKeys = new Array();
        specialKeys.push(8); //Backspace
        function IsNumeric(e) {
            var keyCode = e.which ? e.which : e.keyCode
            var ret = ((keyCode >= 48 && keyCode <= 57) || specialKeys.indexOf(keyCode) != -1);
            return ret;
        }
    </script>
    <script type="text/javascript" language="javascript">
        function pageLoad() {
            $("#<%= txtCreatedOn.ClientID %>").unbind();
            $("#<%= txtCreatedOn.ClientID %>").datepicker();
            $("#<%= txtCreatedOn.ClientID %>").keypress(function (event) { event.preventDefault(); });
            $("#<%= btnSave.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= ddlFinName.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Select Financial Name.' + '\n';
                    Count++;
                }
                if ($("#<%= txtMerID.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter txt Merchant ID.' + '\n';
                    Count++;
                }
                if ($("#<%= txtMerName.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter txt Merchant Name.' + '\n';
                    Count++;
                }
                if ($("#<%= txtAcctNo.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter txt Merchant Account No.' + '\n';
                    Count++;
                }
                if ($("#<%= ddlCurAlias.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Select Currency.' + '\n';
                    Count++;
                }
                if ($("#<%= ddlMerCategoryDesc.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Select Merchant Category.' + '\n';
                    Count++;
                }
                if ($("#<%= ddlBranchName.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Select Branch Name.' + '\n';
                    Count++;
                }
                if ($("#<%= txtProvience.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter txt Provience' + '\n';
                    Count++;
                }
                if ($("#<%= txtMainCode.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter txt Main Code' + '\n';
                    Count++;
                }
                if ($("#<%= txtMainPhno.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter txt Main Phone No' + '\n';
                    Count++;
                }
                if ($("#<%= txtMobileCode.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter txt Mobile Code' + '\n';
                    Count++;
                }
                if ($("#<%= txtMobileNo.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter txt Mobile No' + '\n';
                    Count++;
                }

                if ($("#<%= txtEmailId.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter txt Email Id' + '\n';
                    Count++;
                }
                if ($("#<%= txtMerDesc.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter txt Merchant Description' + '\n';
                    Count++;
                }
                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                    return true;
            });
            $("#<%= txtCity.ClientID %>").keypress(function (event) {
                return isAlphaNumeric("#<%= txtCity.ClientID %>", event);
            });
            $("#<%= txtProvience.ClientID %>").keypress(function (event) {
                return isAlphaNumeric("#<%= txtProvience.ClientID %>", event);
            });
            $("#<%= txtCountry.ClientID %>").keypress(function (event) {
                return isAlphaNumeric("#<%= txtCountry.ClientID %>", event);
            });
            $("#<%= txtPinCode.ClientID %>").keypress(function (event) {
                return isNumeric("#<%= txtPinCode.ClientID %>", event);
            });
            $("#<%= txtMainCode.ClientID %>").keypress(function (event) {
                return isNumeric("#<%= txtMainCode.ClientID %>", event);
            });
            $("#<%= txtMainPhno.ClientID %>").keypress(function (event) {
                return isNumeric("#<%= txtMainPhno.ClientID %>", event);
            });
            $("#<%= txtSecCode.ClientID %>").keypress(function (event) {
                return isNumeric("#<%= txtSecCode.ClientID %>", event);
            });
            $("#<%= txtSecPhno.ClientID %>").keypress(function (event) {
                return isNumeric("#<%= txtSecPhno.ClientID %>", event);
            });
            $("#<%= txtMobileCode.ClientID %>").keypress(function (event) {
                return isNumeric("#<%= txtMobileCode.ClientID %>", event);
            });
            $("#<%= txtMobileNo.ClientID %>").keypress(function (event) {
                return isNumeric("#<%= txtMobileNo.ClientID %>", event);
            });
            $("#<%= txtFaxCode.ClientID %>").keypress(function (event) {
                return isNumeric("#<%= txtFaxCode.ClientID %>", event);
            });
            $("#<%= txtFaxNo.ClientID %>").keypress(function (event) {
                return isNumeric("#<%= txtFaxNo.ClientID %>", event);
            });

            $("#<%= txtPosMachinId.ClientID %>").keypress(function (event) {
                return isAlphaNumeric("#<%= txtPosMachinId.ClientID %>", event);
            });
            $("#<%= txtPosMachineType.ClientID %>").keypress(function (event) {
                return isAlphaNumeric("#<%= txtPosMachineType.ClientID %>", event);
            });
            $("#<%= btnSavePos.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= ddlFinNamePos.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Select Financial Name.' + '\n';
                    Count++;
                }
                if ($("#<%= ddlMerchantID.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Select Merchant ID.' + '\n';
                    Count++;
                }
                if ($("#<%= txtPosMachinId.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter txt Pos Machine ID.' + '\n';
                    Count++;
                }
                if ($("#<%= txtPosMachineType.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter txt POS Machine Type.' + '\n';
                    Count++;
                }
                if ($("#<%= ddlcurrtype.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Select Currency Type.' + '\n';
                    Count++;
                }
                if ($("#<%= TxtFee.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter txt FEE.' + '\n';
                    Count++;
                }
                if ($("#<%= Txttax.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter txt POS TAX.' + '\n';
                    Count++;
                }
                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                    return true;
            });
            $("#<%= txtMer_Catg_ID.ClientID %>").attr('maxlength', '8');
            $("#<%= btnSaveC.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= txtMer_Catg_ID.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter txt Merchant Category Code.' + '\n';
                    Count++;
                }
                if ($("#<%= txtDesc.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter txt Merchant Category Description.' + '\n';
                    Count++;
                }
                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                    return true;
            });

            $("#<%= txtMer_Catg_ID.ClientID %>").keypress(function (event) {
                return isNumeric("#<%= txtMer_Catg_ID.ClientID %>", event);
            });
            $("#<%= txtDesc.ClientID %>").keypress(function (event) {
                return isAlphaNumeric("#<%= txtDesc.ClientID %>", event);
            });

        }
        function disableautocompletion(id) {
            var catchControl = document.getElementById(id);
            catchControl.setAttribute("autocomplete", "off");
        }
    </script>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div style="left: 5px; overflow: auto; position: relative;" id="divMain">
                <table style="height: 100%; width: 100%;">
                    <tr>
                        <td style="width: 100%;" align="center">
                            <div style="width: 100%; height: 100%;">
                                <ajaxToolkit:TabContainer ID="ajaxTabContainer" runat="server" CssClass="fancy fancy-blue">
                                    <ajaxToolkit:TabPanel ID="TabPanel1" runat="server">
                                        <HeaderTemplate>
                                            Merchant Category Configuration
                                        </HeaderTemplate>
                                        <ContentTemplate>
                                            <asp:Panel ID="Panel1" Height="450px" Width="900px" runat="server">
                                                <table class="ContainerWrapper" style="height: 100%;" cellpadding="2" cellspacing="0">
                                                    <tr class="ContainerHeader">
                                                        <td align="center">
                                                            Merchant Category Configuration
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td class="ContainerMargin">
                                                            <table class="Container" cellpadding="0" cellspacing="4" width="100%" height="100%"
                                                                border="0">
                                                                <tr>
                                                                    <td align="center">
                                                                        <table width="40%" border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
                                                                            <tr>
                                                                                <td>
                                                                                    <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                                                </td>
                                                                                <td width="100%" background="Images/cureve_03.jpg" align="left">
                                                                                </td>
                                                                                <td>
                                                                                    <img src="Images/cureve_05.jpg" width="14" height="25" alt="">
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td height="100%" background="Images/cureve_06.jpg" valign="top">
                                                                                    <img src="Images/cureve_06.jpg" width="10" height="1" alt="">
                                                                                </td>
                                                                                <td align="center" valign="middle">
                                                                                    <table>
                                                                                        <tbody>
                                                                                            <tr>
                                                                                                <td>
                                                                                                    <asp:Label ID="lblMer_Catg_ID" runat="server" ToolTip="Merchant Category ID" Text="Merchant Category ID"
                                                                                                        CssClass="lbl"></asp:Label>
                                                                                                </td>
                                                                                                <td>
                                                                                                    <asp:TextBox ID="txtMer_Catg_ID" runat="server" CssClass="txt" ToolTip="txtMer_Catg_ID"
                                                                                                        autocomplete="off" AutoPostBack="True" OnTextChanged="txtMer_Catg_ID_TextChanged"></asp:TextBox>
                                                                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                        * </font>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td>
                                                                                                    <asp:Label ID="lblDesc" runat="server" ToolTip="Description" Text="Description" CssClass="lbl"></asp:Label>
                                                                                                </td>
                                                                                                <td>
                                                                                                    <asp:TextBox ID="txtDesc" runat="server" CssClass="txt" ToolTip="Description" autocomplete="off"
                                                                                                        MaxLength="30" OnTextChanged="txtDesc_TextChanged"></asp:TextBox><font style="color: Red;
                                                                                                            font-weight: bold; font-size: 11px; font-family: Verdana;"> * </font>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr style="display: none">
                                                                                                <td>
                                                                                                    <asp:Label ID="lblFinID" runat="server" Text="Financial ID" Width="70px" CssClass="lbl"></asp:Label>
                                                                                                </td>
                                                                                                <td>
                                                                                                    <asp:TextBox ID="txtFinID" runat="server" Width="150px" CssClass="txt" ReadOnly="True"
                                                                                                        autocomplete="off" ToolTip="Financial ID"></asp:TextBox>
                                                                                                    <asp:HiddenField ID="HiddenField3" runat="server" />
                                                                                                    <asp:HiddenField ID="HiddenField4" runat="server" />
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td>
                                                                                                    <asp:Label ID="lblReason" runat="server" Text="Reason" Width="110px" CssClass="lbl"></asp:Label>
                                                                                                </td>
                                                                                                <td>
                                                                                                    <asp:DropDownList ID="ddlReason" runat="server" CssClass="ddl" Width="156px">
                                                                                                    </asp:DropDownList>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td>
                                                                                                    <asp:Label ID="lblRemarks" runat="server" ToolTip="Remarks" Text="Remarks" CssClass="lbl"></asp:Label>
                                                                                                </td>
                                                                                                <td>
                                                                                                    <asp:TextBox ID="txtRemarks" runat="server" Style="text-transform: uppercase;" CssClass="txt"
                                                                                                        ToolTip="Remarks" MaxLength="300" TextMode="MultiLine" Height="20px"></asp:TextBox>
                                                                                                </td>
                                                                                            </tr>
                                                                                        </tbody>
                                                                                    </table>
                                                                                </td>
                                                                                <td background="Images/cureve_08.jpg">
                                                                                    &nbsp;
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td>
                                                                                    <img src="Images/cureve_11.jpg" width="10" height="15" alt="">
                                                                                </td>
                                                                                <td background="Images/cureve_12.jpg">
                                                                                    <img src="Images/cureve_12.jpg" width="1" height="15">
                                                                                </td>
                                                                                <td>
                                                                                    <img src="Images/cureve_14.jpg" width="14" height="15" alt="">
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td colspan="3" align="center">
                                                                                    <asp:Button ID="btnNewC" OnClick="btnNewC_Click" runat="server" Text="New" CssClass="bluebtn"
                                                                                        BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                                                    <asp:Button ID="btnEditC" OnClick="btnEditC_Click" runat="server" Text="Edit" CssClass="bluebtn"
                                                                                        BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                                                    <asp:Button ID="btnSaveC" OnClick="btnSaveC_Click" runat="server" Text="Save" CssClass="bluebtn"
                                                                                        BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                                                    <asp:Button ID="btnDeleteC" OnClick="btnDeleteC_Click" runat="server" Text="Delete"
                                                                                        CssClass="redbtnbig" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                                                    </asp:Button>
                                                                                    <asp:Button ID="btnCancelC" OnClick="btnCancelC_Click" runat="server" Text="Cancel"
                                                                                        CssClass="redbtnbig" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                                                    </asp:Button>
                                                                                </td>
                                                                            </tr>
                                                                        </table>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td align="center">
                                                                        <div id="BinGrid" style="overflow: auto; position: relative; width: 900px; height: 190px;
                                                                            text-align: left;">
                                                                            <asp:GridView ID="grvMerID" runat="server" Width="900px" AutoGenerateColumns="False"
                                                                                GridLines="Vertical" CellPadding="4" CssClass="mGrid" OnSelectedIndexChanged="grvMerID_SelectedIndexChanged"
                                                                                OnRowDataBound="grvMerID_RowDataBound">
                                                                                <Columns>
                                                                                    <asp:BoundField DataField="MER_CATEGORY_CODE" SortExpression="MER_CATEGORY_CODE"
                                                                                        HeaderText="ID"></asp:BoundField>
                                                                                    <asp:BoundField DataField="MER_CATEGORY_DESC" SortExpression="MER_CATEGORY_DESC"
                                                                                        HeaderText="Merchant Desc"></asp:BoundField>
                                                                                    <asp:BoundField ReadOnly="True" DataField="SNo" SortExpression="SNo" HeaderText="SNo">
                                                                                    </asp:BoundField>
                                                                                    <asp:BoundField DataField="STATUS" SortExpression="STATUS" HeaderText="Status">
                                                                                        <ItemStyle Wrap="True"></ItemStyle>
                                                                                    </asp:BoundField>
                                                                                    <asp:BoundField DataField="MAKER_ID" SortExpression="MAKER_ID" HeaderText="Maker User">
                                                                                        <ItemStyle Wrap="True"></ItemStyle>
                                                                                    </asp:BoundField>
                                                                                    <asp:BoundField DataField="CHECKER_ID" SortExpression="CHECKER_ID" HeaderText="Checker User">
                                                                                        <ItemStyle Wrap="True"></ItemStyle>
                                                                                    </asp:BoundField>
                                                                                    <asp:BoundField DataField="CREATED_DATE" SortExpression="CREATED_DATE" HeaderText="Created Date">
                                                                                        <ItemStyle Wrap="True"></ItemStyle>
                                                                                    </asp:BoundField>
                                                                                    <asp:BoundField DataField="AUTHORIZE_DATE" SortExpression="AUTHORIZE_DATE" HeaderText="Authorized Date">
                                                                                        <ItemStyle Wrap="True"></ItemStyle>
                                                                                    </asp:BoundField>
                                                                                    <asp:BoundField DataField="REASON_CODE" SortExpression="REASON_CODE" HeaderText="Reject Reason">
                                                                                        <ItemStyle Wrap="True"></ItemStyle>
                                                                                    </asp:BoundField>
                                                                                    <asp:BoundField DataField="REMARKS" SortExpression="REMARKS" HeaderText="Remarks">
                                                                                        <ItemStyle Wrap="True"></ItemStyle>
                                                                                    </asp:BoundField>
                                                                                    <asp:CommandField ShowSelectButton="True" HeaderText="EDIT/DELETE ">
                                                                                        <ItemStyle Wrap="True" ForeColor="Black" HorizontalAlign="Center" VerticalAlign="Middle">
                                                                                        </ItemStyle>
                                                                                    </asp:CommandField>
                                                                                    <asp:BoundField ReadOnly="True" DataField="DELETE_STATUS" SortExpression="DELETE_STATUS"
                                                                                        HeaderText="Delete Status"></asp:BoundField>
                                                                                </Columns>
                                                                                <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                                <RowStyle CssClass="td" Wrap="True" />
                                                                                <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="True" />
                                                                            </asp:GridView>
                                                                        </div>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </asp:Panel>
                                        </ContentTemplate>
                                    </ajaxToolkit:TabPanel>
                                    <ajaxToolkit:TabPanel ID="AjaxTabPanelTerMake" runat="server">
                                        <HeaderTemplate>
                                            Merchant Configuration
                                        </HeaderTemplate>
                                        <ContentTemplate>
                                            <asp:Panel ID="pnlMerchantConfig" Height="450px" Width="900px" runat="server">
                                                <table width="80%" border="0" cellpadding="3" cellspacing="0" bgcolor="#FFFFFF" align="center">
                                                    <tr>
                                                        <td align="center">
                                                            <table width="100%" border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
                                                                <tr>
                                                                    <td>
                                                                        <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                                    </td>
                                                                    <td width="100%" background="Images/cureve_03.jpg" align="left">
                                                                        <div class="subTitle">
                                                                            Merchant Configuration</div>
                                                                    </td>
                                                                    <td>
                                                                        <img src="Images/cureve_05.jpg" width="14" height="25" alt="">
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td height="100%" background="Images/cureve_06.jpg" valign="top">
                                                                        <img src="Images/cureve_06.jpg" width="10" height="1" alt="">
                                                                    </td>
                                                                    <td align="center" valign="middle">
                                                                        <table cellpadding="3" cellspacing="3" border="0" align="center">
                                                                            <tbody>
                                                                                <tr>
                                                                                    <td valign="top">
                                                                                        <table cellpadding="0px" cellspacing="2px">
                                                                                            <tbody>
                                                                                                <tr>
                                                                                                    <td colspan="2" align="right">
                                                                                                        <asp:Label ID="lblFinName" runat="server" Text="Financial Name" Width="105px" CssClass="lbl"
                                                                                                            ForeColor="Black"></asp:Label>
                                                                                                    </td>
                                                                                                    <td colspan="2">
                                                                                                        <asp:DropDownList ID="ddlFinName" runat="server" Width="185px" CssClass="ddl" ToolTip="Financial Name"
                                                                                                            AutoPostBack="True" OnSelectedIndexChanged="ddlFinName_SelectedIndexChanged">
                                                                                                        </asp:DropDownList>
                                                                                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                            * </font>
                                                                                                    </td>
                                                                                                </tr>
                                                                                                <tr>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblMerID" runat="server" CssClass="lbl" Text="MerchantID" ToolTip="MerchantID"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:TextBox ID="txtMerID" runat="server" AutoCompleteType="Disabled" onkeypress="return IsNumeric(event);"
                                                                                                            CssClass="txt" autocomplete="off" MaxLength="15" ToolTip="Merchant ID" Width="180px"
                                                                                                            AutoPostBack="true" OnTextChanged="txtMerID_TextChanged"></asp:TextBox>
                                                                                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                            * </font>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblMerName" runat="server" CssClass="lbl" Text="Merchant Name" ToolTip="Merchant Name"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:TextBox ID="txtMerName" runat="server" AutoCompleteType="Disabled" CssClass="txt"
                                                                                                            autocomplete="off" MaxLength="50" ToolTip="Merchant Name" Width="180px"></asp:TextBox>
                                                                                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                            * </font>
                                                                                                    </td>
                                                                                                </tr>
                                                                                                <tr>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblAcctNo" runat="server" CssClass="lbl" Text="AccountNo" ToolTip="AccountNo"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:TextBox ID="txtAcctNo" runat="server" AutoCompleteType="Disabled" onkeypress="return IsNumeric(event);"
                                                                                                            CssClass="txt" autocomplete="off" MaxLength="19" ToolTip="Account No" Width="180px"></asp:TextBox>
                                                                                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                            * </font>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblCur" runat="server" CssClass="lbl" Text="Currency" ToolTip="Currency Name"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:DropDownList ID="ddlCurAlias" runat="server" CssClass="ddl" Width="180px">
                                                                                                        </asp:DropDownList>
                                                                                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                            * </font>
                                                                                                    </td>
                                                                                                </tr>
                                                                                                <tr>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblMerCategoryDesc" runat="server" CssClass="lbl" Text="MerCgry" ToolTip="Merchant Category"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:DropDownList ID="ddlMerCategoryDesc" runat="server" CssClass="ddl" Width="180px">
                                                                                                        </asp:DropDownList>
                                                                                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                            * </font>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblBranchName" runat="server" CssClass="lbl" Text="Branch Name" ToolTip="Branch Name"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:DropDownList ID="ddlBranchName" runat="server" CssClass="ddl" Width="180px">
                                                                                                        </asp:DropDownList>
                                                                                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                            * </font>
                                                                                                    </td>
                                                                                                </tr>
                                                                                                <tr>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblStreet1" runat="server" CssClass="lbl" Text="Street1" ToolTip="Street Name"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:TextBox ID="txtStreet1" runat="server" AutoCompleteType="Disabled" CssClass="txt"
                                                                                                            autocomplete="off" MaxLength="10" ToolTip="Door no...! Eg:100 or 37/60 " Width="180px"></asp:TextBox>
                                                                                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                        </font>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblStreet2" runat="server" CssClass="lbl" Text="Street2" ToolTip="Street Name"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:TextBox ID="txtStreet2" runat="server" AutoCompleteType="Disabled" CssClass="txt"
                                                                                                            autocomplete="off" MaxLength="100" ToolTip="Street Name" Width="180px"></asp:TextBox>
                                                                                                    </td>
                                                                                                </tr>
                                                                                                <tr>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblCity" runat="server" CssClass="lbl" Text="City" ToolTip="City"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:TextBox ID="txtCity" runat="server" AutoCompleteType="Disabled" CssClass="txt"
                                                                                                            autocomplete="off" MaxLength="50" ToolTip="City" Width="180px"></asp:TextBox>
                                                                                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                        </font>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblProvience" runat="server" CssClass="lbl" Text="State/Provience"
                                                                                                            ToolTip="State/Provience"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:TextBox ID="txtProvience" runat="server" AutoCompleteType="Disabled" CssClass="txt"
                                                                                                            autocomplete="off" MaxLength="50" ToolTip="State/Provience" Width="180px"></asp:TextBox>
                                                                                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                        </font>
                                                                                                    </td>
                                                                                                </tr>
                                                                                                <tr>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblCountry" runat="server" Text="Country" CssClass="lbl" ToolTip="Country"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtCountry" runat="server" Width="180px"
                                                                                                            autocomplete="off" CssClass="txt" ToolTip="Country" MaxLength="50"></asp:TextBox>
                                                                                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                        </font>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblPinCode" runat="server" Text="Pin Code" CssClass="lbl" ToolTip="Pin Code"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtPinCode" onkeypress="return IsNumeric(event);"
                                                                                                            runat="server" Width="180px" autocomplete="off" CssClass="txt" ToolTip="Pin Code"
                                                                                                            MaxLength="6"></asp:TextBox>
                                                                                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                        </font>
                                                                                                    </td>
                                                                                                </tr>
                                                                                                <tr>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblMainPhno" runat="server" Text="PrimaryPhoneNo" CssClass="lbl" ToolTip="Primary Phone No"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtMainCode" runat="server" onkeypress="return IsNumeric(event);"
                                                                                                            Width="35px" autocomplete="off" CssClass="txt" ToolTip="Country/State Code No"
                                                                                                            MaxLength="5"></asp:TextBox>
                                                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtMainPhno" onkeypress="return IsNumeric(event);"
                                                                                                            runat="server" CssClass="txt" ToolTip="Main Phone No" Width="140px" MaxLength="15"></asp:TextBox>
                                                                                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                            * </font>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblSecPhno" runat="server" Text="SecondaryPhoneNo" Width="124px" CssClass="lbl"
                                                                                                            ToolTip="Secondary Phone No"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtSecCode" onkeypress="return IsNumeric(event);"
                                                                                                            runat="server" Width="35px" autocomplete="off" CssClass="txt" ToolTip="Country/State Code No"
                                                                                                            MaxLength="5"></asp:TextBox>
                                                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtSecPhno" onkeypress="return IsNumeric(event);"
                                                                                                            runat="server" CssClass="txt" ToolTip="Secondary Phone No" Width="140px" MaxLength="15"></asp:TextBox>
                                                                                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                        </font>
                                                                                                    </td>
                                                                                                </tr>
                                                                                                <tr>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblMobileNo" runat="server" Text="MobileNo" CssClass="lbl" ToolTip="Mobile No"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtMobileCode" onkeypress="return IsNumeric(event);"
                                                                                                            runat="server" Width="35px" autocomplete="off" CssClass="txt" ToolTip="Country Code No"
                                                                                                            MaxLength="3"></asp:TextBox>
                                                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtMobileNo" onkeypress="return IsNumeric(event);"
                                                                                                            runat="server" CssClass="txt" ToolTip="Mobile No" Width="140px" MaxLength="15"></asp:TextBox>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblFaxNo" runat="server" Text="Fax No" CssClass="lbl" ToolTip="Fax No"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtFaxCode" onkeypress="return IsNumeric(event);"
                                                                                                            runat="server" Width="35px" autocomplete="off" CssClass="txt" ToolTip="Code No"
                                                                                                            MaxLength="5"></asp:TextBox>
                                                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtFaxNo" onkeypress="return IsNumeric(event);"
                                                                                                            runat="server" Width="140px" CssClass="txt" ToolTip="Fax No" MaxLength="15"></asp:TextBox>
                                                                                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                        </font>
                                                                                                    </td>
                                                                                                </tr>
                                                                                                <tr>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblEmailId" runat="server" Text="Email ID" CssClass="lbl" ToolTip="Email Id"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtEmailId" runat="server" Width="180px"
                                                                                                            autocomplete="off" CssClass="txt" ToolTip="Your Email ID" MaxLength="100"></asp:TextBox>
                                                                                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                            * </font>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblCreatedOn" runat="server" Text="Created On" CssClass="lbl" ToolTip="Created On"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtCreatedOn" runat="server" Width="180px"
                                                                                                            onfocus="disableautocompletion(this.id);" CssClass="txt" ToolTip="Created On"
                                                                                                            ReadOnly="True"></asp:TextBox>
                                                                                                    </td>
                                                                                                </tr>
                                                                                                <tr>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblMerDesc" runat="server" Text="MerchantDescription" CssClass="lbl"
                                                                                                            ToolTip="Merchant Description"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtMerDesc" runat="server" Width="180px"
                                                                                                            autocomplete="off" CssClass="txt" ToolTip="Merchant Description" MaxLength="500"
                                                                                                            TextMode="MultiLine" Height="25px"></asp:TextBox>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblActiveStaus" runat="server" Text="Status" CssClass="lbl" ToolTip="Merchant Description"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:RadioButtonList ID="rblMerchantStatus" runat="server" Width="87px" CssClass="rbl"
                                                                                                            ToolTip="Entity Type" RepeatDirection="Horizontal">
                                                                                                            <asp:ListItem Text="Active" Value="1" Selected="True"></asp:ListItem>
                                                                                                            <asp:ListItem Text="Inactive" Value="0"></asp:ListItem>
                                                                                                        </asp:RadioButtonList>
                                                                                                    </td>
                                                                                                </tr>
                                                                                                <tr>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblReasonMerchant" runat="server" Text="Reason" Width="70px" CssClass="lbl"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:DropDownList ID="ddlReasonMerchant" runat="server" CssClass="ddl" Width="206px">
                                                                                                        </asp:DropDownList>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblRemarksMerchant" runat="server" Text="Remarks" Width="70px" CssClass="lbl"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:TextBox ID="txtRemarksMerchant" runat="server" Style="text-transform: uppercase;"
                                                                                                            autocomplete="off" CssClass="txt" ToolTip="Remarks" onkeypress="return isAlphabetic(this,event);"
                                                                                                            MaxLength="300" TextMode="MultiLine" Width="206px" Height="20px"></asp:TextBox>
                                                                                                    </td>
                                                                                                </tr>
                                                                                                <tr style="display: none">
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblFinIDMerchant" runat="server" Text="Financial ID" Width="70px"
                                                                                                            CssClass="lbl"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:TextBox ID="txtFinIDMerchant" runat="server" Width="150px" CssClass="txt" ReadOnly="True"
                                                                                                            autocomplete="off" ToolTip="Financial ID"></asp:TextBox>
                                                                                                        <asp:HiddenField ID="HReason" runat="server" />
                                                                                                        <asp:HiddenField ID="HRemarks" runat="server" />
                                                                                                    </td>
                                                                                                </tr>
                                                                                                </caption>
                                                                                            </tbody>
                                                                                        </table>
                                                                                    </td>
                                                                                </tr>
                                                                            </tbody>
                                                                        </table>
                                                                    </td>
                                                                    <td background="Images/cureve_08.jpg">
                                                                        &nbsp;
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td>
                                                                        <img src="Images/cureve_11.jpg" width="10" height="15" alt="">
                                                                    </td>
                                                                    <td background="Images/cureve_12.jpg">
                                                                        <img src="Images/cureve_12.jpg" width="1" height="15">
                                                                    </td>
                                                                    <td>
                                                                        <img src="Images/cureve_14.jpg" width="14" height="15" alt="">
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td colspan="2" align="center">
                                                                        <asp:Button ID="btnNew" OnClick="btnNew_Click" runat="server" Text="New" CssClass="bluebtn"
                                                                            BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                                        <asp:Button ID="btnEdit" OnClick="btnEdit_Click" runat="server" Text="Edit" CssClass="bluebtn"
                                                                            BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                                        <asp:Button ID="btnSave" OnClick="btnSave_Click" runat="server" Text="Save" CssClass="bluebtn"
                                                                            BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                                        <asp:Button ID="btnDelete" OnClick="btnDelete_Click" runat="server" Text="Delete"
                                                                            CssClass="redbtnbig" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                                        </asp:Button>
                                                                        <asp:Button ID="btnCancel" OnClick="btnCancel_Click" runat="server" Text="Cancel"
                                                                            CssClass="redbtnbig" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                                        </asp:Button>
                                                                         <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Always">
                                                                        <ContentTemplate>
                                                                         <asp:Button ID="Button1" runat="Server" OnClick="MerchantBtnexport_Click" Text="Export" CssClass="bluebtn"
                                                                            BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button> 
                                                                        </ContentTemplate>
                                                                        <Triggers>
                                                                        <asp:PostBackTrigger ControlID="Button1" />
                                                                        </Triggers>
                                                                        </asp:UpdatePanel>   
                                                                        
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <div id="div4" style="overflow: auto; position: relative; width: 950px; height: 150px;
                                                                text-align: left;">
                                                                <asp:GridView ID="grvMerchantConfig" runat="server" Width="950px" CssClass="mGrid"
                                                                    OnSelectedIndexChanged="grvMerchantConfig_SelectedIndexChanged" AutoGenerateColumns="False"
                                                                    CellPadding="4" GridLines="Vertical" EmptyDataText="No Record Found" OnRowDataBound="grvMerchantConfig_RowDataBound">
                                                                    <Columns>
                                                                        <asp:BoundField DataField="FIN_NAME" HeaderText="Fin Name" SortExpression="FIN_NAME">
                                                                            <ItemStyle Wrap="True" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="MER_ID" HeaderText="Merchant Id" ReadOnly="True" SortExpression="MER_ID">
                                                                            <ItemStyle Wrap="True" />
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="MER_NAME" HeaderText="Merchant Name" SortExpression="MER_NAME">
                                                                            <ItemStyle Wrap="True" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="MER_DATE" HeaderText="Created On" SortExpression="MER_DATE"
                                                                            Visible="False" />
                                                                        <asp:BoundField DataField="MER_ACCNO" HeaderText="Account No" SortExpression="MER_ACCNO">
                                                                            <ItemStyle Wrap="True" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="MER_CATEGORY_CODE" HeaderText="Merchant Category" SortExpression="MER_CATEGORY_CODE">
                                                                            <ItemStyle Wrap="True" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="branch_name" HeaderText="Branch Name" SortExpression="branch_name">
                                                                            <ItemStyle Wrap="True" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="STREET1" HeaderText="STREET1" SortExpression="STREET1" />
                                                                        <asp:BoundField DataField="STREET2" HeaderText="STREET2" SortExpression="STREET2" />
                                                                        <asp:BoundField DataField="CITY" HeaderText="City" SortExpression="CITY" />
                                                                        <asp:BoundField DataField="PROVINCE" HeaderText="State/Province" SortExpression="PROVINCE" />
                                                                        <asp:BoundField DataField="COUNTRY" HeaderText="Country" SortExpression="COUNTRY" />
                                                                        <asp:BoundField DataField="PINCODE" HeaderText="Pincode" SortExpression="PINCODE" />
                                                                        <asp:BoundField DataField="EMAILID" HeaderText="Email ID" SortExpression="EMAILID" />
                                                                        <asp:BoundField DataField="P_MAIN1" HeaderText="Primary Phone No" SortExpression="P_MAIN1" />
                                                                        <asp:BoundField DataField="P_MAIN2" HeaderText="Primary  Phone No" SortExpression="P_MAIN2" />
                                                                        <asp:BoundField DataField="P_SEC1" HeaderText="Secondary Phone code" SortExpression="P_SEC1" />
                                                                        <asp:BoundField DataField="P_SEC2" HeaderText="Secondary Phone No" SortExpression="P_SEC2" />
                                                                        <asp:BoundField DataField="FAX1" HeaderText="Fax Code" SortExpression="FAX1" />
                                                                        <asp:BoundField DataField="FAX2" HeaderText="Fax No" SortExpression="FAX2" />
                                                                        <asp:BoundField DataField="MOBILECODE" HeaderText="Mobile Code" SortExpression="MOBILECODE" />
                                                                        <asp:BoundField DataField="MOBILENO" HeaderText="Mobile NO" SortExpression="MOBILENO" />
                                                                        <asp:BoundField DataField="MER_DESC" HeaderText="Merchant Description" SortExpression="MER_DESC">
                                                                            <ItemStyle Wrap="True" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="FIN_ID" HeaderText="Fin ID" SortExpression="FIN_ID" Visible="False">
                                                                            <ItemStyle Wrap="True" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="SETTLE_CUR_CODE" HeaderText="Settle Currency" SortExpression="SETTLE_CUR_CODE">
                                                                            <ItemStyle Wrap="True" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="BRANCH_CODE" HeaderText="Branch Code" SortExpression="BRANCH_CODE">
                                                                            <ItemStyle Wrap="True" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="ACTIVE_INACTIVE" HeaderText="Active Status" SortExpression="ACTIVE_INACTIVE">
                                                                            <ItemStyle Wrap="True" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="SNO" SortExpression="SNO" HeaderText="SNO"></asp:BoundField>
                                                                        <asp:BoundField DataField="STATUS" SortExpression="STATUS" HeaderText="Status">
                                                                            <ItemStyle Wrap="True"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="MAKER_ID" SortExpression="MAKER_ID" HeaderText="Maker User">
                                                                            <ItemStyle Wrap="True"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="CHECKER_ID" SortExpression="CHECKER_ID" HeaderText="Checker User">
                                                                            <ItemStyle Wrap="True"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="CREATED_DATE" SortExpression="CREATED_DATE" HeaderText="Created Date">
                                                                            <ItemStyle Wrap="True"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="AUTHORIZE_DATE" SortExpression="AUTHORIZE_DATE" HeaderText="Authorized/Rejected Date">
                                                                            <ItemStyle Wrap="True"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="REASON_CODE" SortExpression="REASON_CODE" HeaderText="Reject Reason">
                                                                            <ItemStyle Wrap="True"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="REMARKS" SortExpression="REMARKS" HeaderText="Remarks">
                                                                            <ItemStyle Wrap="True"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:CommandField ShowSelectButton="True" HeaderText="Select Edit/Delete">
                                                                            <ItemStyle ForeColor="Black" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                        </asp:CommandField>
                                                                        <asp:BoundField ReadOnly="True" DataField="DELETE_STATUS" SortExpression="DELETE_STATUS"
                                                                            HeaderText="Delete Status"></asp:BoundField>
                                                                    </Columns>
                                                                    <HeaderStyle CssClass="gridHeaderRowStyle" Wrap="True" />
                                                                    <RowStyle CssClass="td" Wrap="True" />
                                                                    <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                                                    <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                    <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="True" />
                                                                    <FooterStyle CssClass="gridFooterRowStyle" Wrap="True" />
                                                                    <PagerStyle BackColor="#ECE1E1" ForeColor="White" HorizontalAlign="Center"></PagerStyle>
                                                                </asp:GridView>
                                                            </div>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </asp:Panel>
                                        </ContentTemplate>
                                    </ajaxToolkit:TabPanel>
                                    <ajaxToolkit:TabPanel ID="AjaxTerminalConfig" runat="server">
                                        <HeaderTemplate>
                                            Merchant POS Configuration
                                        </HeaderTemplate>
                                        <ContentTemplate>
                                            <asp:Panel ID="PnlMerchantPOSConfig" Height="470px" Width="900px" runat="server">
                                                <table width="100%" border="0" cellpadding="3" cellspacing="0" bgcolor="#FFFFFF"
                                                    align="center">
                                                    <tr>
                                                        <td align="center">
                                                            <table width="40%" border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
                                                                <tr>
                                                                    <td>
                                                                        <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                                    </td>
                                                                    <td width="100%" background="Images/cureve_03.jpg" align="left">
                                                                        <div class="subTitle">
                                                                            Merchant POS Detail</div>
                                                                    </td>
                                                                    <td>
                                                                        <img src="Images/cureve_05.jpg" width="14" height="25" alt="">
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td height="100%" background="Images/cureve_06.jpg" valign="top">
                                                                        <img src="Images/cureve_06.jpg" width="10" height="1" alt="">
                                                                    </td>
                                                                    <td align="center" valign="middle">
                                                                        <table width="100%" border="0" cellpadding="3" cellspacing="3" bgcolor="#FFFFFF"
                                                                            align="center">
                                                                            <tbody>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lblFinNamePos" runat="server" Text="Financial Name" Width="105px"
                                                                                            CssClass="lbl" ForeColor="#993333" Font-Bold="true"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlFinNamePos" runat="server" Width="154px" CssClass="ddl"
                                                                                            ToolTip="Financial Name" AutoPostBack="true" OnSelectedIndexChanged="ddlFinNamePos_SelectedIndexChanged">
                                                                                        </asp:DropDownList>
                                                                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                            * </font>
                                                                                        <td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lblMerchantID" runat="server" ToolTip="Merchant ID" Text="Merchant ID"
                                                                                            CssClass="lbl" Width="71px"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlMerchantID" runat="server" Width="155px" CssClass="ddl"
                                                                                            ToolTip="Merchant ID">
                                                                                        </asp:DropDownList>
                                                                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                            * </font>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lblPosMachinId" runat="server" Text="Pos Machine ID" CssClass="lbl"
                                                                                            ToolTip="Pos Machine ID" Width="88px"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtPosMachinId" runat="server" Width="148px"
                                                                                            CssClass="txt" ToolTip="Pos Machine ID" MaxLength="16" AutoPostBack="true" OnTextChanged="txtPosMachinId_TextChanged"></asp:TextBox>
                                                                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                            * </font>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lblPosMachineType" runat="server" Text="Pos Machine Type" CssClass="lbl"
                                                                                            ToolTip="Pos Machine Type" Width="105px"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="txtPosMachineType" runat="server" Width="148px"
                                                                                            CssClass="txt" ToolTip="Pos Machine Type" MaxLength="50"></asp:TextBox>
                                                                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                            * </font>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="Lblcurrtype" runat="server" ToolTip="Currency" Text="Currency Type"
                                                                                            CssClass="lbl" Width="71px"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlcurrtype" runat="server" Width="155px" CssClass="ddl" ToolTip="Merchant ID">
                                                                                        </asp:DropDownList>
                                                                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                            * </font>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lblCommision" runat="server" Text="Fee" CssClass="lbl" ToolTip="Fee"
                                                                                            Width="105px"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="TxtFee" runat="server" Width="148px"
                                                                                            CssClass="txt" ToolTip="Fee" MaxLength="50"></asp:TextBox>
                                                                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                            * </font>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lblServiceTax" runat="server" Text="Tax" CssClass="lbl" ToolTip="Tax"
                                                                                            Width="105px"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox AutoCompleteType="Disabled" ID="Txttax" runat="server" Width="148px"
                                                                                            CssClass="txt" ToolTip="Tax" MaxLength="50"></asp:TextBox>
                                                                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                            * </font>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr style="display: none">
                                                                                    <td>
                                                                                        <asp:Label ID="lblFinIDMerCategory" runat="server" Text="Financial ID" Width="70px"
                                                                                            CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtFinIDMerCategory" runat="server" Width="150px" CssClass="txt"
                                                                                            ReadOnly="True" ToolTip="Financial ID"></asp:TextBox>
                                                                                        <asp:HiddenField ID="HiddenField1" runat="server" />
                                                                                        <asp:HiddenField ID="HiddenField2" runat="server" />
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lblReasonMerCategory" runat="server" Text="Reason" Width="70px" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlReasonMerCategory" runat="server" CssClass="ddl" Width="156px">
                                                                                        </asp:DropDownList>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lblRemarksMerCategory" runat="server" Text="Remarks" Width="70px"
                                                                                            CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtRemarksMerCategory" runat="server" Style="text-transform: uppercase;"
                                                                                            autocomplete="off" CssClass="txt" ToolTip="Remarks" onkeypress="return isAlphabetic(this,event);"
                                                                                            MaxLength="300" TextMode="MultiLine" Height="20px"></asp:TextBox>
                                                                                    </td>
                                                                                </tr>
                                                                            </tbody>
                                                                        </table>
                                                                    </td>
                                                                    <td background="Images/cureve_08.jpg">
                                                                        &nbsp;
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td>
                                                                        <img src="Images/cureve_11.jpg" width="10" height="15" alt="">
                                                                    </td>
                                                                    <td background="Images/cureve_12.jpg">
                                                                        <img src="Images/cureve_12.jpg" width="1" height="15">
                                                                    </td>
                                                                    <td>
                                                                        <img src="Images/cureve_14.jpg" width="14" height="15" alt="">
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td colspan="4" align="center">
                                                                        <asp:Button ID="btnNewPos" OnClick="btnNewPos_Click" runat="Server" Text="New" TabIndex="4"
                                                                            CssClass="bluebtn" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                                        </asp:Button>
                                                                        <asp:Button ID="btnEditPos" OnClick="btnEditPos_Click" runat="Server" Text="Edit"
                                                                            TabIndex="5" CssClass="bluebtn" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                                        </asp:Button>
                                                                        <asp:Button ID="btnSavePos" OnClick="btnSavePos_Click" runat="Server" Text="Save"
                                                                            TabIndex="6" CssClass="bluebtn" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                                        </asp:Button>
                                                                        <asp:Button ID="btnDeletePos" OnClick="btnDeletePos_Click" runat="Server" Text="Delete"
                                                                            TabIndex="7" CssClass="redbtnbig" BackColor="Transparent" BorderStyle="None"
                                                                            BorderColor="Transparent"></asp:Button>
                                                                        <asp:Button ID="btnCancelPos" OnClick="btnCancelPos_Click" runat="server" Text="Cancel"
                                                                            CssClass="redbtnbig" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                                        </asp:Button>
                                                                          <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Always">
                                                                        <ContentTemplate>
                                                                        <asp:Button ID="Btnexport" runat="Server" OnClick="Btnexport_Click" Text="Export" CssClass="bluebtn"
                                                                            BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button> 
                                                                        </ContentTemplate>
                                                                        <Triggers>
                                                                        <asp:PostBackTrigger ControlID="Btnexport" />
                                                                        </Triggers>
                                                                        </asp:UpdatePanel>    
                                                                    </td>
                                                                      <tr>
                                                                    <td colspan="4" align="center">
                                                                    <asp:Label ID="Lblsearch" CssClass="search" Font-Bold="true" Font-Size="Medium" ForeColor="Brown" Text="Search" runat="server" ></asp:Label>
                                                                    <asp:TextBox ID="txtSearch" runat="server"  CssClass="search" onkeyup="Search_Gridview(this)"></asp:TextBox><br />
                                                                    </td>
                                                                    </tr>
                                                                </tr>
                                                            </table>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td align="center">
                                                            <div id="TerminalGrid" style="overflow: auto; position: relative; left: 20PX; width: 750px;
                                                                height: 190px; text-align: left;">
                                                                <asp:GridView ID="grvPosID" runat="server" AutoGenerateColumns="false" CellPadding="4"
                                                                    CssClass="mGrid" GridLines="Vertical" Visible="true" Width="530px" OnSelectedIndexChanged="grvPosID_SelectedIndexChanged"
                                                                    OnRowDataBound="grvPosID_RowDataBound" EmptyDataText="No Record Found">
                                                                    <Columns>
                                                                        <asp:BoundField DataField="FIN_NAME" HeaderText="Fin Name" SortExpression="FIN_NAME" />
                                                                        <asp:BoundField DataField="Mer_id" HeaderText="Merchant ID" SortExpression="Mer_id" />
                                                                        <asp:BoundField DataField="POS_MACHINE_ID" HeaderText="Pos Machine ID" ReadOnly="True"
                                                                            SortExpression="POS_MACHINE_ID" />
                                                                        <asp:BoundField DataField="POS_MACHINE_TYPE" HeaderText="Pos Machine Type" SortExpression="POS_MACHINE_TYPE" />
                                                                        <asp:BoundField DataField="SNO" SortExpression="SNO" HeaderText="SNO">
                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <%--<asp:BoundField DataField="CUR_CODEACC" SortExpression="CUR_CODEACC" HeaderText="Currency">
                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="ACQ_AMT" SortExpression="ACQ_AMT" HeaderText="Fee">
                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="SERVICE_TAXACC" SortExpression="SERVICE_TAXACC" HeaderText="Tax">
                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                        </asp:BoundField>--%>
                                                                        <asp:BoundField DataField="STATUS" SortExpression="STATUS" HeaderText="Status">
                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="MAKER_ID" SortExpression="MAKER_ID" HeaderText="Maker User">
                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="CHECKER_ID" SortExpression="CHECKER_ID" HeaderText="Checker User">
                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="CREATED_DATE" SortExpression="CREATED_DATE" HeaderText="Created Date">
                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="AUTHORIZE_DATE" SortExpression="AUTHORIZE_DATE" HeaderText="Authorized/Rejected Date">
                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="REASON_CODE" SortExpression="REASON_CODE" HeaderText="Reject Reason">
                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="REMARKS" SortExpression="REMARKS" HeaderText="Remarks">
                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:CommandField ShowSelectButton="True" HeaderText="Select For Edit/Delete">
                                                                            <ItemStyle ForeColor="Black" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                        </asp:CommandField>
                                                                        <asp:BoundField ReadOnly="true" DataField="DELETE_STATUS" SortExpression="DELETE_STATUS"
                                                                            HeaderText="Delete Status"></asp:BoundField>
                                                                    </Columns>
                                                                    <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                    <RowStyle CssClass="td" Wrap="true" />
                                                                    <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" />
                                                                    <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                                                </asp:GridView>
                                                            </div>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </asp:Panel>
                                        </ContentTemplate>
                                    </ajaxToolkit:TabPanel>
                                </ajaxToolkit:TabContainer>
                            </div>
                        </td>
                    </tr>
                </table>
            </div>
            <%-- <div id="Div5" runat="server" style="position: absolute; top: 130px; left: 140px;
                width: 600px; height: 40px;" align="center">
                
                <table>
                    <tr>
                        <td align="center">
                            <asp:Label ID="lblMerchantPOSVal" runat="server" Text="" CssClass="lbl" Height="30px"
                                Width="761px" Font-Bold="True" Font-Size="13pt"></asp:Label>
                        </td>
                    </tr>
                </table>
            </div>--%>
            <div id="Div1" runat="server" style="position: absolute; top: 112px; left: 300px;
                width: 1000px; height: 40px;" align="center">
                <center>
                    <table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">
                        <tr align="center">
                            <td align="center">
                                <asp:Label ID="lblMerchantVal" runat="server" Text="" CssClass="lblAlert" ForeColor="Green"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </center>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:HiddenField ID="hfUpdateId" runat="server" />
    <asp:HiddenField ID="SrcIsSuccess" runat="server" />
    <asp:HiddenField ID="DesIsSuccess" runat="server" />
</asp:Content>
