<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="Config_Merchant_Det_Info.aspx.cs" Inherits="StarRecon.Config_Merchant_Det_Info" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <%--  <script type="text/javascript">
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
    </script>--%>
    <script type="text/javascript">
        function Search_Gridview(strKey) {
            var strGV = '<%= grvMerID.ClientID %>'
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
        function PageRedirect() {
            window.location.href = "/Config_Merchant_Det_Info.aspx";
        }
    </script>
     <script type="text/javascript">
         function Search_Gridview1(strKey) {
             var strGV = '<%= grvMerIDPos.ClientID %>'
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
         function PageRedirect() {
             window.location.href = "/Config_Merchant_Det_Info.aspx";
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
                                            Merchant Configuration
                                        </HeaderTemplate>
                                        <ContentTemplate>
                                            <asp:Panel ID="Panel1" Height="450px" Width="1003px" runat="server">
                                                <table class="ContainerWrapper" style="height: 100%;" cellpadding="2" cellspacing="0">
                                                    <tr class="ContainerHeader">
                                                        <td align="center">
                                                            Merchant Configuration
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
                                                                                    <table style="width: 800px;">
                                                                                        <tbody>
                                                                                            <tr align="center" style="padding-bottom: 20px; padding-left: 204px; display: initial;">
                                                                                                <td colspan="2">
                                                                                                    <span id="lblFinName" class="lbl" style="display: inline-block; color: Black; width: 105px;">
                                                                                                        Financial Name</span>
                                                                                                    <asp:DropDownList ID="ddlFinName" runat="server" Width="185px" CssClass="ddl" ToolTip="Financial Name"
                                                                                                        AutoPostBack="True" OnSelectedIndexChanged="ddlFinName_SelectedIndexChanged">
                                                                                                    </asp:DropDownList>
                                                                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                        *</font>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td>
                                                                                                    <table style="width: 400px; padding-left: 10%;">
                                                                                                        <tbody>
                                                                                                            <tr>
                                                                                                                <td>
                                                                                                                    <asp:Label ID="lblMer_Catg_ID" runat="server" ToolTip="Merchant ID" Text="Merchant ID"
                                                                                                                        CssClass="lbl"></asp:Label>
                                                                                                                </td>
                                                                                                                <td>
                                                                                                                    <asp:TextBox ID="txtMer_Catg_ID" runat="server" CssClass="txt" ToolTip="txtMer_Catg_ID"
                                                                                                                        AutoPostBack="True"></asp:TextBox>
                                                                                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                                        * </font>
                                                                                                                </td>
                                                                                                            </tr>
                                                                                                            <tr>
                                                                                                                <td>
                                                                                                                    <asp:Label ID="lblDesc" runat="server" ToolTip="Registered Name" Text="Registered Name"
                                                                                                                        CssClass="lbl"></asp:Label>
                                                                                                                </td>
                                                                                                                <td>
                                                                                                                    <asp:TextBox ID="txtMerchant_Name" runat="server" CssClass="txt" ToolTip="Merchant Description"
                                                                                                                        AutoPostBack="True"></asp:TextBox>
                                                                                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                                        * </font>
                                                                                                                </td>
                                                                                                            </tr>
                                                                                                            <tr>
                                                                                                                <td>
                                                                                                                    <asp:Label ID="lblMerchantAcctNo" runat="server" ToolTip="Merchant Account Number"
                                                                                                                        Text="Merchant Account Number" CssClass="lbl"></asp:Label>
                                                                                                                </td>
                                                                                                                <td>
                                                                                                                    <asp:TextBox ID="txtMerchantAcctNo" runat="server" CssClass="txt" ToolTip="Description"
                                                                                                                        MaxLength="30"></asp:TextBox>
                                                                                                                </td>
                                                                                                            </tr>
                                                                                                            <tr>
                                                                                                                <td>
                                                                                                                    <asp:Label ID="lblCurrency" runat="server" Text="Currency Code" Width="110px" CssClass="lbl"></asp:Label>
                                                                                                                </td>
                                                                                                                <td>
                                                                                                                    <asp:DropDownList ID="ddlCurrencyCode" runat="server" CssClass="ddl" Width="156px">
                                                                                                                    </asp:DropDownList>
                                                                                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                                        * </font>
                                                                                                                </td>
                                                                                                            </tr>
                                                                                                            <tr>
                                                                                                                <td>
                                                                                                                    <asp:Label ID="lblMerchantRentaintion1" runat="server" ToolTip="Merchant Rentaintion 1"
                                                                                                                        Text="Merchant Rentaintion 1" CssClass="lbl"></asp:Label>
                                                                                                                </td>
                                                                                                                <td>
                                                                                                                    <asp:TextBox ID="txtMerchantRent1" runat="server" CssClass="txt" ToolTip="Remarks"
                                                                                                                        MaxLength="300" Height="20px"></asp:TextBox>
                                                                                                                </td>
                                                                                                            </tr>
                                                                                                             <tr>
                                                                                                                <td>
                                                                                                                    <asp:Label ID="lblBusinessLocation" runat="server" ToolTip="Business Location"
                                                                                                                        Text="Business Location" CssClass="lbl"></asp:Label>
                                                                                                                </td>
                                                                                                                <td>
                                                                                                                    <asp:TextBox ID="txtbusinesloc" runat="server" CssClass="txt" ToolTip="Remarks"
                                                                                                                        MaxLength="300" Height="20px"></asp:TextBox>
                                                                                                                </td>
                                                                                                            </tr>
                                                                                                             <tr>
                                                                                                                <td>
                                                                                                                    <asp:Label ID="lblBranchName" runat="server" ToolTip="Branch Name"
                                                                                                                        Text="Branch Name" CssClass="lbl"></asp:Label>
                                                                                                                </td>
                                                                                                                 <td>
                                                                                                                    <asp:DropDownList ID="ddlBranchName" runat="server" Width="156px" CssClass="ddl" ToolTip="Financial Name"
                                                                                                            AutoPostBack="True">
                                                                                                        </asp:DropDownList>
                                                                                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                                        * </font>
                                                                                                                </td>
                                                                                                            </tr>
                                                                                                             <tr>
                                                                                                                <td>
                                                                                                                    <asp:Label ID="lblContactPersonName" runat="server" ToolTip="Contact Person Name"
                                                                                                                        Text="Contact Person Name" CssClass="lbl"></asp:Label>
                                                                                                                </td>
                                                                                                                <td>
                                                                                                                    <asp:TextBox ID="txtContactPersonName" runat="server" CssClass="txt" ToolTip="Remarks"
                                                                                                                        MaxLength="300" Height="20px"></asp:TextBox>
                                                                                                                </td>
                                                                                                            </tr>
                                                                                                        </tbody>
                                                                                                    </table>
                                                                                                </td>
                                                                                                <td>
                                                                                                    <table style="width: 400px;">
                                                                                                        <tbody>
                                                                                                         <tr>
                                                                                                                <td>
                                                                                                                    <asp:Label ID="lblcommission" runat="server" ToolTip="Commission"
                                                                                                                        Text="Commission" CssClass="lbl"></asp:Label>
                                                                                                                </td>
                                                                                                                <td>
                                                                                                                    <asp:TextBox ID="txtcommission" runat="server" CssClass="txt" ToolTip="Commission"
                                                                                                                        AutoPostBack="True"></asp:TextBox>
                                                                                                                </td>
                                                                                                            </tr>
                                                                                                            <tr>
                                                                                                                <td>
                                                                                                                    <asp:Label ID="lblMerchantRentaintion2" runat="server" ToolTip="Merchant Rentaintion 2"
                                                                                                                        Text="Merchant Rentaintion 2" CssClass="lbl"></asp:Label>
                                                                                                                </td>
                                                                                                                <td>
                                                                                                                    <asp:TextBox ID="txtMerchantRent2" runat="server" CssClass="txt" ToolTip="txtMer_Catg_ID"
                                                                                                                        AutoPostBack="True"></asp:TextBox>
                                                                                                                </td>
                                                                                                            </tr>
                                                                                                            <tr>
                                                                                                                <td>
                                                                                                                    <asp:Label ID="lblMerchantCateroryCode" runat="server" ToolTip="Merchant Category Code"
                                                                                                                        Text="Merchant Category Code" CssClass="lbl"></asp:Label>
                                                                                                                </td>
                                                                                                                <td>
                                                                                                                    <asp:TextBox ID="txtCategoryCode" runat="server" CssClass="txt" ToolTip="Merchant Category Code"
                                                                                                                        AutoPostBack="True"></asp:TextBox>
                                                                                                                </td>
                                                                                                            </tr>
                                                                                                            <tr>
                                                                                                                <td>
                                                                                                                    <asp:Label ID="lblPosId" runat="server" Text="Status" Width="110px" CssClass="lbl"></asp:Label>
                                                                                                                </td>
                                                                                                                <%--<td>
                                                                                                                  <asp:TextBox ID="txtPosId" runat="server" CssClass="txt" ToolTip="POS ID" autocomplete="off"
                                                                                                                        MaxLength="30"></asp:TextBox>
                                                                                                                </td>--%>
                                                                                                                <td align="left">
                                                                                                                    <asp:RadioButtonList ID="rbtnStatus" TabIndex="4" RepeatDirection="Horizontal"
                                                                                                                        runat="server" CssClass="ddl" Width="154px">
                                                                                                                        <asp:ListItem Text="Active" Value="A" Selected="True"></asp:ListItem>
                                                                                                                        <asp:ListItem Text="InActive" Value="IA"></asp:ListItem>
                                                                                                                    </asp:RadioButtonList>
                                                                                                                </td>
                                                                                                            </tr>
                                                                                                         <%--   <tr>
                                                                                                                <td>
                                                                                                                    <asp:Label ID="lblRank" runat="server" ToolTip="Rank" Text="Rank" CssClass="lbl"></asp:Label>
                                                                                                                </td>
                                                                                                                <td>
                                                                                                                    <asp:TextBox ID="txtRank" runat="server" CssClass="txt" ToolTip="Remarks" MaxLength="300"
                                                                                                                        Height="20px"></asp:TextBox>
                                                                                                                    <asp:CheckBox ID="chkRank" runat="server" OnCheckedChanged="chkRank_CheckedChanged"
                                                                                                                        AutoPostBack="True" />
                                                                                                                </td>
                                                                                                            </tr>--%>
                                                                                                             <tr>
                                                                                                                <td>
                                                                                                                    <asp:Label ID="lblTrade" runat="server" ToolTip="Trade Name"
                                                                                                                        Text="Trade Name" CssClass="lbl"></asp:Label>
                                                                                                                </td>
                                                                                                                <td>
                                                                                                                    <asp:TextBox ID="txttradename" runat="server" CssClass="txt" ToolTip="Trade Name"
                                                                                                                        AutoPostBack="True"></asp:TextBox>
                                                                                                                </td>
                                                                                                            </tr>
                                                                                                             <tr>
                                                                                                                <td>
                                                                                                                    <asp:Label ID="lblContactNumber" runat="server" ToolTip="Contact Number"
                                                                                                                        Text="Contact Number" CssClass="lbl"></asp:Label>
                                                                                                                </td>
                                                                                                                <td>
                                                                                                                    <asp:TextBox ID="txtContactNumber" runat="server" CssClass="txt" ToolTip="Contact Number"
                                                                                                                        AutoPostBack="True"></asp:TextBox>
                                                                                                                </td>
                                                                                                            </tr>
                                                                                                             <tr>
                                                                                                                <td>
                                                                                                                    <asp:Label ID="lblNoOfPos" runat="server" ToolTip="Number of POS"
                                                                                                                        Text="Number of POS" CssClass="lbl"></asp:Label>
                                                                                                                </td>
                                                                                                                <td>
                                                                                                                    <asp:TextBox ID="txtNoOfPos" runat="server" CssClass="txt" ToolTip="Trade Name"
                                                                                                                        AutoPostBack="True"></asp:TextBox>
                                                                                                                </td>
                                                                                                            </tr>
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
                                                                                <td colspan="3" align="center">
                                                                                    <asp:Button ID="btnNewC" runat="server" Text="New" CssClass="bluebtn" BackColor="Transparent"
                                                                                        BorderStyle="None" BorderColor="Transparent" OnClick="btnNewMerInfoDet_Click">
                                                                                    </asp:Button>
                                                                                    <asp:Button ID="btnEditC" runat="server" Text="Edit" CssClass="bluebtn" BackColor="Transparent"
                                                                                        BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                                                    <asp:Button ID="btnSaveC" runat="server" Text="Save" CssClass="bluebtn" BackColor="Transparent"
                                                                                        BorderStyle="None" BorderColor="Transparent" OnClick="btnSaveMerInfoDet_Click">
                                                                                    </asp:Button>
                                                                                    <asp:Button ID="btnDeleteC" runat="server" Text="Delete" CssClass="redbtnbig" BackColor="Transparent"
                                                                                        BorderStyle="None" BorderColor="Transparent" OnClick="btnDeleteMerInfoDet_Click">
                                                                                    </asp:Button>
                                                                                    <asp:Button ID="btnCancelC" runat="server" Text="Cancel" CssClass="redbtnbig" BackColor="Transparent"
                                                                                        BorderStyle="None" BorderColor="Transparent" OnClientClick="PageRedirect();"></asp:Button>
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
                                                                            </tr>
                                                                        </table>
                                                                    </td>
                                                                </tr>
                                                                <tr align="center">
                                                                    <td>
                                                                        <asp:Label ID="Label2" ForeColor="Brown" Font-Size="Medium" Font-Bold="true" Text="Search"
                                                                            runat="server"></asp:Label>
                                                                        <asp:TextBox ID="Txtsearchfee" runat="server" Width="200px" Height="20px" onkeyup="Search_Gridview(this)"></asp:TextBox>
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
                                                                                    <asp:BoundField DataField="MER_ID" SortExpression="MER_ID" HeaderText="MEM_ID"></asp:BoundField>
                                                                                    <asp:BoundField DataField="MER_NAME" SortExpression="MER_NAME" HeaderText="Registered Name">
                                                                                    </asp:BoundField>
                                                                                    <asp:BoundField ReadOnly="True" DataField="SNo" SortExpression="SNo" HeaderText="SNo">
                                                                                    </asp:BoundField>
                                                                                    <asp:BoundField DataField="CUR_NAME" SortExpression="CUR_NAME" HeaderText="Currency Code">
                                                                                        <ItemStyle Wrap="True"></ItemStyle>
                                                                                    </asp:BoundField>
                                                                                    <asp:BoundField DataField="MER_ACCNO" SortExpression="MER_ACCNO" HeaderText="Merchant Account No">
                                                                                        <ItemStyle Wrap="True"></ItemStyle>
                                                                                    </asp:BoundField>
                                                                                    <asp:BoundField DataField="MER_RETAINTION_1" SortExpression="MER_RETAINTION_1" HeaderText="Merchant Retaintion 1">
                                                                                        <ItemStyle Wrap="True"></ItemStyle>
                                                                                    </asp:BoundField>
                                                                                    <asp:BoundField DataField="MER_RETAINTION_2" SortExpression="MER_RETAINTION_2" HeaderText="Merchant Retaintion 2">
                                                                                        <ItemStyle Wrap="True"></ItemStyle>
                                                                                    </asp:BoundField>
                                                                                    <asp:BoundField DataField="MER_CATEGORY_CODE" SortExpression="MER_CATEGORY_CODE"
                                                                                        HeaderText="Merchant Category Code">
                                                                                        <ItemStyle Wrap="True"></ItemStyle>
                                                                                    </asp:BoundField>
                                                                                    <asp:BoundField DataField="POS_ID" SortExpression="POS_ID" HeaderText="POS Id" Visible="false">
                                                                                        <ItemStyle Wrap="True"></ItemStyle>
                                                                                    </asp:BoundField>
                                                                                    <asp:BoundField DataField="TRADE_NAME" SortExpression="TRADE_NAME" HeaderText="TRADE_NAME">
                                                                                        <ItemStyle Wrap="True"></ItemStyle>
                                                                                    </asp:BoundField>
                                                                                     <asp:BoundField DataField="Commission" SortExpression="Commission" HeaderText="Commission ">
                                                                                        <ItemStyle Wrap="True"></ItemStyle>
                                                                                    </asp:BoundField>
                                                                                     <asp:BoundField DataField="BUSINESS_LOCATION" SortExpression="BUSINESS_LOCATION" HeaderText="BUSINESS_LOCATION ">
                                                                                        <ItemStyle Wrap="True"></ItemStyle>
                                                                                    </asp:BoundField>
                                                                                     <asp:BoundField DataField="BRANCH_NAME" SortExpression="BRANCH_NAME" HeaderText="BRANCH_NAME ">
                                                                                        <ItemStyle Wrap="True"></ItemStyle>
                                                                                    </asp:BoundField>
                                                                                     <asp:BoundField DataField="CONTACT_PERSON_NAME" SortExpression="CONTACT_PERSON_NAME" HeaderText="CONTACT_PERSON_NAME ">
                                                                                        <ItemStyle Wrap="True"></ItemStyle>
                                                                                    </asp:BoundField>
                                                                                     <asp:BoundField DataField="CONTACT_NUMBER" SortExpression="CONTACT_NUMBER" HeaderText="CONTACT_NUMBER ">
                                                                                        <ItemStyle Wrap="True"></ItemStyle>
                                                                                    </asp:BoundField>
                                                                                     <asp:BoundField DataField="NO_OF_POS" SortExpression="NO_OF_POS" HeaderText="NO_OF_POS ">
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
                                                                                    
                                                                                    <asp:BoundField ReadOnly="True" DataField="DELETE_STATUS" SortExpression="DELETE_STATUS"
                                                                                        HeaderText="Delete Status"></asp:BoundField>
                                                                                         <asp:BoundField ReadOnly="True" DataField="STATUS_A_IA" SortExpression="STATUS_A_IA"
                                                                                        HeaderText="STATUS_A_IA"></asp:BoundField>
                                                                                    <asp:CommandField ShowSelectButton="True" HeaderText="EDIT/DELETE ">
                                                                                        <ItemStyle Wrap="True" ForeColor="Black" HorizontalAlign="Center" VerticalAlign="Middle">
                                                                                        </ItemStyle>
                                                                                    </asp:CommandField>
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
                                            Merchant POS_ID Configuration 
                                        </HeaderTemplate>
                                        <ContentTemplate>
                                            <asp:Panel ID="pnlMerchantConfig" Height="450px" Width="900px" runat="server">
                                                <table class="ContainerWrapper"  width="100%" border="0" cellpadding="3" cellspacing="0" bgcolor="#FFFFFF" align="center">
                                                <tr class="ContainerHeader">
                                                        <td align="center">
                                                            Merchant Pos_ID Configuration
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                                    <td align="center">
                                                                       <table class="Container" width="100%" cellspacing="4" cellpadding="0" border="0" height="100%">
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
                                                                                    <table style="width: 800px;">
                                                                                        <tbody>
                                                                                            <tr align="center" style="padding-bottom: 20px; padding-left: 204px; display:"initial;">
                                                                                                <td colspan="2">
                                                                                                    <span id="Span1" class="lbl" style="display: inline-block; color: Black; width: 105px;">
                                                                                                        Financial Name</span>
                                                                                                     <asp:DropDownList ID="ddlFinancialName" runat="server" Width="185px" CssClass="ddl" ToolTip="Financial Name"
                                                                                                            AutoPostBack="True" OnSelectedIndexChanged="ddlFinName_SelectedIndexChanged">
                                                                                                        </asp:DropDownList>
                                                                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">*</font>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td>
                                                                                                    <table style="width: 400px; padding-left: 43px;">
                                                                                                        <tbody>
                                                                                                            <tr>
                                                                                                                <td>
                                                                                                                    <asp:Label ID="lblMerchantCat" runat="server" ToolTip="Merchant Category ID" Text="Merchant Category ID"
                                                                                                                        CssClass="lbl"></asp:Label>
                                                                                                                </td>
                                                                                                                <td>
                                                                                                                    <asp:DropDownList ID="ddlMercat_ID" runat="server" Width="185px" CssClass="ddl" ToolTip="Financial Name"
                                                                                                            AutoPostBack="True" OnSelectedIndexChanged="ddlFinName_SelectedIndexChanged">
                                                                                                        </asp:DropDownList>
                                                                                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                                        * </font>
                                                                                                                </td>
                                                                                                            </tr>
                                                                                                            <tr>
                                                                                                                <td>
                                                                                                                    <asp:Label ID="lblMerchantNamePOS" runat="server" ToolTip="Registered Name" Text="Registered Name" CssClass="lbl" Visible="false"></asp:Label>
                                                                                                                </td>
                                                                                                                 <td>
                                                                                                                    <asp:TextBox ID="txtMerchantNamePOS" runat="server" CssClass="txt" ToolTip="Merchant Description" AutoPostBack="True" Visible="false"></asp:TextBox>
                                                                                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                                         </font>
                                                                                                                </td>
                                                                                                            </tr>  
                                                                                                            <tr>
                                                                                                                <td>
                                                                                                                    <asp:Label ID="lblMerchantAcctnoPOS" runat="server" ToolTip="Merchant Account Number" Text="Merchant Account Number" CssClass="lbl" Visible="false"></asp:Label>
                                                                                                                </td>
                                                                                                                <td>
                                                                                                                    <asp:TextBox ID="txtMerchantAcctPOS" runat="server" CssClass="txt" ToolTip="Description" MaxLength="30" Visible="false"></asp:TextBox>
                                                                                                                </td>
                                                                                                            </tr>                                                                                                                   
                                                                                                            <tr>
                                                                                                                <td>
                                                                                                                    <asp:Label ID="lblCurrencyCodePOS" runat="server" Text="Currency Code" Width="110px" CssClass="lbl" Visible="false"></asp:Label>
                                                                                                                </td>
                                                                                                                <td>
                                                                                                                    <asp:DropDownList ID="ddlCurrencyCodePOS" runat="server" CssClass="ddl" Width="156px" Visible="false">
                                                                                                                    </asp:DropDownList>
                                                                                                                     <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                                         </font>
                                                                                                                </td>
                                                                                                            </tr>
                                                                                                            <tr>
                                                                                                                <td>
                                                                                                                    <asp:Label ID="lblbMerchantRentaintionPOS" runat="server" ToolTip="Merchant Rentaintion 1" Text="Merchant Rentaintion 1" CssClass="lbl" Visible="false"></asp:Label>
                                                                                                                </td>
                                                                                                                <td>
                                                                                                                    <asp:TextBox ID="txtMerchantRentaintionPOS" runat="server" CssClass="txt"
                                                                                                                        ToolTip="Remarks" MaxLength="300" Height="20px" Visible="false"></asp:TextBox>
                                                                                                                </td>
                                                                                                            </tr>
                                                                                                             <tr>
                                                                                                             <td>
                                                                                                                    <asp:label id="lblPosModel" runat="server" text="POS Model" width="42px" cssclass="lbl" style="padding-left: 20px;" ></asp:label>
                                                                                                                </td>
                                                                                                                <td>
                                                                                                                  <asp:textbox id="txtPosModel" runat="server" cssclass="txt" tooltip="pos id" autocomplete="off"
                                                                                                                        maxlength="30" ></asp:textbox>
                                                                                                                         <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                                         </font>
                                                                                                                </td>
                                                                                                                </tr>
                                                                                                        </tbody>
                                                                                                    </table>
                                                                                                </td>
                                                                                                <td>
                                                                                                    <table style="width: 292px;">
                                                                                                        <tbody>
                                                                                                            <tr>
                                                                                                                <td>
                                                                                                                    <asp:Label ID="lblMerchantRentation2POS" runat="server" ToolTip="Merchant Rentaintion 2" Text="Merchant Rentaintion 2"
                                                                                                                        CssClass="lbl" Visible="false"></asp:Label>
                                                                                                                </td>
                                                                                                                <td>
                                                                                                                    <asp:TextBox ID="txtMerchantRentation2POS" runat="server" CssClass="txt" ToolTip="txtMer_Catg_ID" AutoPostBack="True" Visible="false"></asp:TextBox>
                                                                                                                </td>
                                                                                                            </tr>
                                                                                                            <tr>
                                                                                                                <td>
                                                                                                                    <asp:Label ID="lblMerchantCatPOS" runat="server" ToolTip="Merchant Category Code" Text="Merchant Category Code" CssClass="lbl" Visible="false"></asp:Label>
                                                                                                                </td>
                                                                                                                  <td>
                                                                                                                    <asp:TextBox ID="txtMerchantCatPOS" runat="server" CssClass="txt" ToolTip="Merchant Category Code"
                                                                                                                        AutoPostBack="True" Visible="false"></asp:TextBox>
                                                                                                                </td>
                                                                                                            </tr>                                                                                                                                                                                                                      <tr>
                                                                                                                <td>
                                                                                                                    <asp:label id="lblposidpos" runat="server" text="POS ID" width="42px" cssclass="lbl" style="padding-left: 20px;" ></asp:label>
                                                                                                                </td>
                                                                                                                <td>
                                                                                                                  <asp:textbox id="txtposidpos" runat="server" cssclass="txt" tooltip="pos id" autocomplete="off"
                                                                                                                        maxlength="30" ></asp:textbox>
                                                                                                                         <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                                        * </font>
                                                                                                                </td>
                                                                                                            </tr>
                                                                                                            <tr>
                                                                                                                <td>
                                                                                                                    <asp:Label ID="lblRankPOS" runat="server" ToolTip="Rank" Text="Rank" CssClass="lbl" Visible="false"></asp:Label>
                                                                                                                </td>
                                                                                                                <td>
                                                                                                                    <asp:TextBox ID="txtRankPOS" runat="server" CssClass="txt"
                                                                                                                        ToolTip="Remarks" MaxLength="300" Height="20px" Visible="false"></asp:TextBox>
                                                                                                                </td>
                                                                                                            </tr>
                                                                                                             <tr>
                                                                                                                <td>
                                                                                                                    <asp:Label ID="lblPOSBrand" runat="server" ToolTip="POSBrand" Text="POSBrand" CssClass="lbl"></asp:Label>
                                                                                                                </td>
                                                                                                                <td>
                                                                                                                    <asp:TextBox ID="txtPOSBrand" runat="server" CssClass="txt"
                                                                                                                        ToolTip="POSBrand" MaxLength="300" Height="20px"></asp:TextBox>
                                                                                                                </td>
                                                                                                            </tr>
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
                                                                                <td colspan="3" align="center">
                                                                                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="bluebtn" BackColor="Transparent"
                                                                                        BorderStyle="None" BorderColor="Transparent" OnClick="btnSaveMerInfoPOSIDDet_Click"></asp:Button>
                                                                                        <asp:Button ID="btnEditPos" runat="server" Text="Edit" CssClass="bluebtn" BackColor="Transparent"
                                                                                        BorderStyle="None" BorderColor="Transparent" ></asp:Button>
                                                                                        <asp:Button ID="btnDeletePos" runat="server" Text="Delete" CssClass="redbtnbig"  BackColor="Transparent"
                                                                                        BorderStyle="None" BorderColor="Transparent" OnClick="btnDeleteMerInfoPOSIDDet_Click" ></asp:Button>
                                                                                        <asp:Button ID="btnCancelpos" runat="server" Text="Cancel" CssClass="redbtnbig"  BackColor="Transparent"
                                                                                        BorderStyle="None" BorderColor="Transparent" ></asp:Button>
                                                                                        <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Always">
                                                                        <ContentTemplate>
                                                                        <asp:Button ID="BtnexportforPOS" runat="Server" OnClick="BtnexportForPOS_Click" Text="Export" CssClass="bluebtn"
                                                                            BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button> 
                                                                        </ContentTemplate>
                                                                        <Triggers>
                                                                        <asp:PostBackTrigger ControlID="BtnexportforPOS" />
                                                                        </Triggers>
                                                                        </asp:UpdatePanel>     
                                                                                </td>
                                                                            </tr>
                                                                        </table>
                                                                    </td>
                                                                </tr>
                                                                <tr align="center">
                                                                        <td>
                                                                            <asp:Label ID="Label11"  ForeColor="Brown" Font-Size="Medium" Font-Bold="true" Text="Search" runat="server" ></asp:Label>
                                                                            <asp:TextBox ID="TextBox9" runat="server" Width="200px" Height="20px"   onkeyup="Search_Gridview1(this)"></asp:TextBox>
                                                                         <asp:Label ID="lblSno"  ForeColor="Brown" Font-Size="Medium" Font-Bold="true" Text="Search" runat="server" Visible="false" ></asp:Label>
                                                                        </td>
                                                                        </tr>
                                                                <tr>
                                                                    <td align="center">
                                                                        <div id="Div2" style="overflow: auto; position: relative; width: 900px; height: 190px;
                                                                            text-align: left;">
                                                                            <asp:GridView ID="grvMerIDPos" runat="server" Width="900px" AutoGenerateColumns="False"
                                                                                GridLines="Vertical" CellPadding="4" CssClass="mGrid" OnSelectedIndexChanged="grvMerIDPos_SelectedIndexChanged"
                                                                                OnRowDataBound="grvMerID_RowDataBound">
                                                                                <Columns>
                                                                                 <asp:BoundField DataField="SNO" SortExpression="SNO"
                                                                                        HeaderText="SNO"></asp:BoundField>
                                                                                    <asp:BoundField DataField="MER_ID" SortExpression="MER_ID"
                                                                                        HeaderText="MERCHANT ID"></asp:BoundField>
                                                                                    <asp:BoundField DataField="POS_MACHINE_ID" SortExpression="POS_MACHINE_ID"
                                                                                        HeaderText="POS ID"></asp:BoundField>
                                                                                         <asp:BoundField DataField="POS_MODEL" SortExpression="POS_MODEL"
                                                                                        HeaderText="POS_MODEL"></asp:BoundField>
                                                                                            <asp:BoundField DataField="POS_BRAND" SortExpression="POS_BRAND"
                                                                                        HeaderText="POS_BRAND"></asp:BoundField>
                                                                                            <asp:BoundField DataField="CREATED_DATE" SortExpression="CREATED_DATE"
                                                                                        HeaderText="CREATED_DATE"></asp:BoundField>
                                                                                   <%-- <asp:BoundField ReadOnly="True" DataField="SNo" SortExpression="SNo" HeaderText="SNo">
                                                                                    </asp:BoundField>
                                                                                     <asp:BoundField DataField="CUR_NAME" SortExpression="CUR_NAME" HeaderText="Currency Code">
                                                                                        <ItemStyle Wrap="True"></ItemStyle>
                                                                                    </asp:BoundField>
                                                                                    <asp:BoundField DataField="MER_ACCNO" SortExpression="MER_ACCNO" HeaderText="Merchant Account No">
                                                                                        <ItemStyle Wrap="True"></ItemStyle>
                                                                                    </asp:BoundField>
                                                                                      <asp:BoundField DataField="MER_RETAINTION_1" SortExpression="MER_RETAINTION_1" HeaderText="Merchant Retaintion 1">
                                                                                        <ItemStyle Wrap="True"></ItemStyle>
                                                                                    </asp:BoundField>
                                                                                      <asp:BoundField DataField="MER_RETAINTION_2" SortExpression="MER_RETAINTION_2" HeaderText="Merchant Retaintion 2">
                                                                                        <ItemStyle Wrap="True"></ItemStyle>
                                                                                    </asp:BoundField>
                                                                                      <asp:BoundField DataField="MER_CATEGORY_CODE" SortExpression="MER_CATEGORY_CODE" HeaderText="Merchant Category Code">
                                                                                        <ItemStyle Wrap="True"></ItemStyle>
                                                                                    </asp:BoundField>                                                                                   
                                                                                      <asp:BoundField DataField="STATUS_A_IA" SortExpression="STATUS_A_IA" HeaderText="STATUS">
                                                                                        <ItemStyle Wrap="True"></ItemStyle>
                                                                                    </asp:BoundField>                                                                                   
                                                                                      <asp:BoundField DataField="RANK" SortExpression="RANK" HeaderText="RANK">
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
                                                                                    </asp:BoundField>--%>
                                                                                    <asp:CommandField ShowSelectButton="True" HeaderText="EDIT/DELETE ">
                                                                                        <ItemStyle Wrap="True" ForeColor="Black" HorizontalAlign="Center" VerticalAlign="Middle">
                                                                                        </ItemStyle>
                                                                                    </asp:CommandField>
                                                                                   <%-- <asp:BoundField ReadOnly="True" DataField="DELETE_STATUS" SortExpression="DELETE_STATUS"
                                                                                        HeaderText="Delete Status"></asp:BoundField>--%>
                                                                                </Columns>
                                                                                <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                                <RowStyle CssClass="td" Wrap="True" />
                                                                                <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="True" />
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
