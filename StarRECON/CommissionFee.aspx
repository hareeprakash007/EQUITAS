<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="CommissionFee.aspx.cs" Inherits="StarRECON.CommissionFee" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <%--<script type="text/javascript">
        var specialKeys = new Array();
        specialKeys.push(8); //Backspace
        function IsNumeric(e) {
            var keyCode = e.which ? e.which : e.keyCode
            var ret = ((keyCode >= 48 && keyCode <= 57) || specialKeys.indexOf(keyCode) != -1);
            return ret;
        }
    </script>
    <script type="text/javascript" language="javascript">
//        function pageLoad() {
//            $("#<%= txtCreatedOn.ClientID %>").unbind();
//            $("#<%= txtCreatedOn.ClientID %>").datepicker();
//            $("#<%= txtCreatedOn.ClientID %>").keypress(function (event) { event.preventDefault(); });
//            $("#<%= btnSave.ClientID %>").click(function () {
//                var Msg = '';
//                var Count = 1;
//                if ($("#<%= ddlFinName.ClientID %>").val() == "0") {
//                    Msg = Msg + Count + '. Select Financial Name.' + '\n';
//                    Count++;
//                }
//                if ($("#<%= txtMerID.ClientID %>").val() == "") {
//                    Msg = Msg + Count + '. Enter txt Merchant ID.' + '\n';
//                    Count++;
//                }
//                if ($("#<%= txtMerName.ClientID %>").val() == "") {
//                    Msg = Msg + Count + '. Enter txt Merchant Name.' + '\n';
//                    Count++;
//                }
//                if ($("#<%= txtAcctNo.ClientID %>").val() == "") {
//                    Msg = Msg + Count + '. Enter txt Merchant Account No.' + '\n';
//                    Count++;
//                }
//                if ($("#<%= ddlCurAlias.ClientID %>").val() == "0") {
//                    Msg = Msg + Count + '. Select Currency.' + '\n';
//                    Count++;
//                }
//                if ($("#<%= ddlMerCategoryDesc.ClientID %>").val() == "0") {
//                    Msg = Msg + Count + '. Select Merchant Category.' + '\n';
//                    Count++;
//                }
//                if ($("#<%= ddlBranchName.ClientID %>").val() == "0") {
//                    Msg = Msg + Count + '. Select Branch Name.' + '\n';
//                    Count++;
//                }
//                if ($("#<%= txtProvience.ClientID %>").val() == "") {
//                    Msg = Msg + Count + '. Enter txt Provience' + '\n';
//                    Count++;
//                }
//                if ($("#<%= txtMainCode.ClientID %>").val() == "") {
//                    Msg = Msg + Count + '. Enter txt Main Code' + '\n';
//                    Count++;
//                }
//                if ($("#<%= txtMainPhno.ClientID %>").val() == "") {
//                    Msg = Msg + Count + '. Enter txt Main Phone No' + '\n';
//                    Count++;
//                }
//                if ($("#<%= txtMobileCode.ClientID %>").val() == "") {
//                    Msg = Msg + Count + '. Enter txt Mobile Code' + '\n';
//                    Count++;
//                }
//                if ($("#<%= txtMobileNo.ClientID %>").val() == "") {
//                    Msg = Msg + Count + '. Enter txt Mobile No' + '\n';
//                    Count++;
//                }

//                if ($("#<%= txtEmailId.ClientID %>").val() == "") {
//                    Msg = Msg + Count + '. Enter txt Email Id' + '\n';
//                    Count++;
//                }
//                if ($("#<%= txtMerDesc.ClientID %>").val() == "") {
//                    Msg = Msg + Count + '. Enter txt Merchant Description' + '\n';
//                    Count++;
//                }
//                if (Msg != '') {
//                    alert(Msg);
//                    return false;
//                }
//                else
//                    return true;
//            });
//            $("#<%= txtCity.ClientID %>").keypress(function (event) {
//                return isAlphaNumeric("#<%= txtCity.ClientID %>", event);
//            });
//            $("#<%= txtProvience.ClientID %>").keypress(function (event) {
//                return isAlphaNumeric("#<%= txtProvience.ClientID %>", event);
//            });
//            $("#<%= txtCountry.ClientID %>").keypress(function (event) {
//                return isAlphaNumeric("#<%= txtCountry.ClientID %>", event);
//            });
//            $("#<%= txtPinCode.ClientID %>").keypress(function (event) {
//                return isNumeric("#<%= txtPinCode.ClientID %>", event);
//            });
//            $("#<%= txtMainCode.ClientID %>").keypress(function (event) {
//                return isNumeric("#<%= txtMainCode.ClientID %>", event);
//            });
//            $("#<%= txtMainPhno.ClientID %>").keypress(function (event) {
//                return isNumeric("#<%= txtMainPhno.ClientID %>", event);
//            });
//            $("#<%= txtSecCode.ClientID %>").keypress(function (event) {
//                return isNumeric("#<%= txtSecCode.ClientID %>", event);
//            });
//            $("#<%= txtSecPhno.ClientID %>").keypress(function (event) {
//                return isNumeric("#<%= txtSecPhno.ClientID %>", event);
//            });
//            $("#<%= txtMobileCode.ClientID %>").keypress(function (event) {
//                return isNumeric("#<%= txtMobileCode.ClientID %>", event);
//            });
//            $("#<%= txtMobileNo.ClientID %>").keypress(function (event) {
//                return isNumeric("#<%= txtMobileNo.ClientID %>", event);
//            });
//            $("#<%= txtFaxCode.ClientID %>").keypress(function (event) {
//                return isNumeric("#<%= txtFaxCode.ClientID %>", event);
//            });
//            $("#<%= txtFaxNo.ClientID %>").keypress(function (event) {
//                return isNumeric("#<%= txtFaxNo.ClientID %>", event);
//            });

//            $("#<%= txtPosMachinId.ClientID %>").keypress(function (event) {
//                return isAlphaNumeric("#<%= txtPosMachinId.ClientID %>", event);
//            });
//            $("#<%= txtPosMachineType.ClientID %>").keypress(function (event) {
//                return isAlphaNumeric("#<%= txtPosMachineType.ClientID %>", event);
//            });
//            $("#<%= btnSavePos.ClientID %>").click(function () {
//                var Msg = '';
//                var Count = 1;
//                if ($("#<%= ddlFinNamePos.ClientID %>").val() == "0") {
//                    Msg = Msg + Count + '. Select Financial Name.' + '\n';
//                    Count++;
//                }
//                if ($("#<%= ddlMerchantID.ClientID %>").val() == "0") {
//                    Msg = Msg + Count + '. Select Merchant ID.' + '\n';
//                    Count++;
//                }
//                if ($("#<%= txtPosMachinId.ClientID %>").val() == "") {
//                    Msg = Msg + Count + '. Enter txt Pos Machine ID.' + '\n';
//                    Count++;
//                }
//                if ($("#<%= txtPosMachineType.ClientID %>").val() == "") {
//                    Msg = Msg + Count + '. Enter txt POS Machine Type.' + '\n';
//                    Count++;
//                }
//                if ($("#<%= ddlcurrtype.ClientID %>").val() == "0") {
//                    Msg = Msg + Count + '. Select Currency Type.' + '\n';
//                    Count++;
//                }
//                if ($("#<%= TxtFee.ClientID %>").val() == "") {
//                    Msg = Msg + Count + '. Enter txt FEE.' + '\n';
//                    Count++;
//                }
//                if ($("#<%= Txttax.ClientID %>").val() == "") {
//                    Msg = Msg + Count + '. Enter txt POS TAX.' + '\n';
//                    Count++;
//                }
//                if (Msg != '') {
//                    alert(Msg);
//                    return false;
//                }
//                else
//                    return true;
//            });
//            $("#<%= txtMer_Catg_ID.ClientID %>").attr('maxlength', '8');
//            $("#<%= btnSaveC.ClientID %>").click(function () {
//                var Msg = '';
//                var Count = 1;
//                if ($("#<%= txtMer_Catg_ID.ClientID %>").val() == "") {
//                    Msg = Msg + Count + '. Enter txt Merchant Category Code.' + '\n';
//                    Count++;
//                }
//                if ($("#<%= txtDesc.ClientID %>").val() == "") {
//                    Msg = Msg + Count + '. Enter txt Merchant Category Description.' + '\n';
//                    Count++;
//                }
//                if (Msg != '') {
//                    alert(Msg);
//                    return false;
//                }
//                else
//                    return true;
//            });

//            $("#<%= txtMer_Catg_ID.ClientID %>").keypress(function (event) {
//                return isNumeric("#<%= txtMer_Catg_ID.ClientID %>", event);
//            });
//            $("#<%= txtDesc.ClientID %>").keypress(function (event) {
//                return isAlphaNumeric("#<%= txtDesc.ClientID %>", event);
//            });

//        }
//        function disableautocompletion(id) {
//            var catchControl = document.getElementById(id);
//            catchControl.setAttribute("autocomplete", "off");
        }
    </script>--%>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div style="left: 5px; overflow: auto; position: relative;" id="div2">
                <table style="height: 100%; width: 100%;">
                    <tr>
                        <td style="width: 100%;" align="center">
                            <div style="width: 100%; height: 100%;">
                                <ajaxToolkit:TabContainer ID="TabContainer1" runat="server" CssClass="fancy fancy-blue">
                                    <ajaxToolkit:TabPanel ID="TabPanel2" runat="server">
                                        <HeaderTemplate>
                                            Commission Configuration
                                        </HeaderTemplate>
                                        <ContentTemplate>
                                            <asp:Panel ID="Panel2" Height="450px" Width="1003px" runat="server">
                                                <table class="ContainerWrapper" style="height: 100%;" cellpadding="2" cellspacing="0">
                                                    <tr class="ContainerHeader">
                                                        <td align="center">
                                                            Commission Fee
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
                                                                                                    <asp:DropDownList ID="ddlFinName" runat="server" Width="155px" CssClass="ddl" ToolTip="Financial Name"
                                                                                                        AutoPostBack="True">
                                                                                                    </asp:DropDownList>
                                                                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                        *</font>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td>
                                                                                                    <table style="width: 400px; padding-left: 25px;">
                                                                                                        <tbody>
                                                                                                            <tr>
                                                                                                                <td>
                                                                                                                    <asp:Label ID="lblNetwork" runat="server" ToolTip="Network" Text="Network" CssClass="lbl"></asp:Label>
                                                                                                                </td>
                                                                                                                <td>
                                                                                                                    <asp:DropDownList ID="ddlNetwork" runat="server" Width="155px" CssClass="ddl" ToolTip="Network"
                                                                                                                        AutoPostBack="True">
                                                                                                                        <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                                                                                                                        <asp:ListItem Text="Visa,Master" Value="Visa,Master"></asp:ListItem>
                                                                                                                        <%--  <asp:ListItem Text="Visa" Value="Visa"></asp:ListItem>--%>
                                                                                                                        <asp:ListItem Text="AMEX" Value="AMEX"></asp:ListItem>
                                                                                                                        <asp:ListItem Text="CUP" Value="CUP"></asp:ListItem>
                                                                                                                    </asp:DropDownList>
                                                                                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                                        * </font>
                                                                                                                </td>
                                                                                                            </tr>
                                                                                                            <tr>
                                                                                                                <td>
                                                                                                                    <asp:Label ID="lblDomestic_Intrnl" runat="server" ToolTip="Domestic/International"
                                                                                                                        Text="Domestic / International" CssClass="lbl"></asp:Label>
                                                                                                                </td>
                                                                                                                <td>
                                                                                                                    <asp:DropDownList ID="ddlDomestic_Intrnl" runat="server" Width="155px" CssClass="ddl"
                                                                                                                        ToolTip="Domestic/International" AutoPostBack="True">
                                                                                                                        <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                                                                                                                        <asp:ListItem Text="Domestic" Value="D"></asp:ListItem>
                                                                                                                        <asp:ListItem Text="International" Value="I"></asp:ListItem>
                                                                                                                    </asp:DropDownList>
                                                                                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                                        * </font>
                                                                                                                </td>
                                                                                                            </tr>
                                                                                                            <tr>
                                                                                                                <td>
                                                                                                                    <asp:Label ID="lblMerchantCatCode" runat="server" ToolTip="MerchantCatCode" Text="Merchant Category Code"
                                                                                                                        CssClass="lbl"></asp:Label>
                                                                                                                </td>
                                                                                                                <td>
                                                                                                                    <asp:TextBox ID="txtMerchantCatCode" runat="server" CssClass="txt" ToolTip="Description"
                                                                                                                        MaxLength="30" TextMode="MultiLine" Height="46px"></asp:TextBox>
                                                                                                                </td>
                                                                                                            </tr>
                                                                                                            <tr>
                                                                                                                <td>
                                                                                                                    <asp:Label ID="lblFromAmnt" runat="server" Text=" From Amount" Width="110px" CssClass="lbl"></asp:Label>
                                                                                                                </td>
                                                                                                                <td>
                                                                                                                    <asp:TextBox ID="txtFromAmount" runat="server" CssClass="txt" ToolTip="Description"
                                                                                                                        MaxLength="30" Height="17px"></asp:TextBox>
                                                                                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                                        * </font>
                                                                                                                </td>
                                                                                                            </tr>
                                                                                                        </tbody>
                                                                                                    </table>
                                                                                                </td>
                                                                                                <td>
                                                                                                    <table style="width: 400px; padding-left: 25px;">
                                                                                                        <tbody>
                                                                                                            <tr>
                                                                                                                <td>
                                                                                                                    <asp:Label ID="lblToAmnt" runat="server" ToolTip="To Amount" Text="To Amount" CssClass="lbl"></asp:Label>
                                                                                                                </td>
                                                                                                                <td>
                                                                                                                    <asp:TextBox ID="txtToAmont" runat="server" CssClass="txt" ToolTip="Remarks" MaxLength="300"
                                                                                                                        Height="17px"></asp:TextBox>
                                                                                                                </td>
                                                                                                            </tr>
                                                                                                            <tr>
                                                                                                                <td>
                                                                                                                    <asp:Label ID="lblFromRank" runat="server" ToolTip="From Rank" Text="From Rank" CssClass="lbl"></asp:Label>
                                                                                                                </td>
                                                                                                                <td>
                                                                                                                    <asp:TextBox ID="txtFromrank" runat="server" CssClass="txt" ToolTip="From Rank" AutoPostBack="True"></asp:TextBox>
                                                                                                                </td>
                                                                                                            </tr>
                                                                                                            <tr>
                                                                                                                <td>
                                                                                                                    <asp:Label ID="lblTorank" runat="server" ToolTip="To rank" Text="To rank" CssClass="lbl"></asp:Label>
                                                                                                                </td>
                                                                                                                <td>
                                                                                                                    <asp:TextBox ID="txttorank" runat="server" CssClass="txt" ToolTip="To rank" AutoPostBack="True"></asp:TextBox>
                                                                                                                </td>
                                                                                                            </tr>
                                                                                                            <tr>
                                                                                                                <td>
                                                                                                                    <asp:Label ID="lblDomesticComm" runat="server" Text="Domestic Commission" Width="139px"
                                                                                                                        CssClass="lbl"></asp:Label>
                                                                                                                </td>
                                                                                                                <td>
                                                                                                                    <asp:TextBox ID="txtDomesticComm" runat="server" CssClass="txt" ToolTip="Domestic
                                                                                Commission" autocomplete="off" MaxLength="30"></asp:TextBox>
                                                                                                                </td>
                                                                                                            </tr>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td>
                                                                                                    <asp:Label ID="lblInternationalComm" runat="server" Text="International Commission"
                                                                                                        Width="162px" CssClass="lbl"></asp:Label>
                                                                                                </td>
                                                                                                <td>
                                                                                                    <asp:TextBox ID="txtInternationalComm" runat="server" CssClass="txt" ToolTip="International Commission"
                                                                                                        autocomplete="off" MaxLength="30"></asp:TextBox>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td>
                                                                                                    <asp:Label ID="lblStatus_Comm" runat="server" Text="Status" Width="110px" CssClass="lbl"></asp:Label>
                                                                                                    <asp:Label ID="lblSnoProc" runat="server" Text="Process" Width="110px" CssClass="lbl"
                                                                                                        Visible="false"></asp:Label>
                                                                                                </td>
                                                                                                <td align="left">
                                                                                                    <asp:RadioButtonList ID="rbtnStatus" TabIndex="4" RepeatDirection="Horizontal" runat="server"
                                                                                                        CssClass="ddl" Width="154px">
                                                                                                        <asp:ListItem Text="Active" Value="A" Selected="True"></asp:ListItem>
                                                                                                        <asp:ListItem Text="InActive" Value="IA"></asp:ListItem>
                                                                                                    </asp:RadioButtonList>
                                                                                                </td>
                                                                                            </tr>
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
                                                                BorderStyle="None" BorderColor="Transparent" OnClick="btnSaveC_Click"></asp:Button>
                                                            <asp:Button ID="btnEdit" runat="server" Text="Edit" CssClass="bluebtn" BackColor="Transparent"
                                                                BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                            <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="redbtnbig" BackColor="Transparent"
                                                                BorderStyle="None" BorderColor="Transparent" OnClick="btnDelete_Click"></asp:Button>
                                                            <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="redbtnbig" BackColor="Transparent"
                                                                BorderStyle="None" BorderColor="Transparent" OnClick="btnCancel_Click"></asp:Button>
                                                        </td>
                                                    </tr>
                                                </table>
                                                </td> </tr>
                                                <tr>
                                                    <td align="center">
                                                        <div id="Div3" style="overflow: auto; position: relative; width: 900px; height: 190px;
                                                            text-align: left;">
                                                            <asp:GridView ID="gvCommissionFee" runat="server" Width="900px" AutoGenerateColumns="False"
                                                                GridLines="Vertical" CellPadding="4" CssClass="mGrid" OnSelectedIndexChanged="gvCommissionFee_SelectedIndexChanged">
                                                                <Columns>
                                                                    <asp:BoundField DataField="SNO" SortExpression="SNO" HeaderText="SNO"></asp:BoundField>
                                                                    <asp:BoundField DataField="MER_CATEGORY_CODE" SortExpression="MER_CATEGORY_CODE"
                                                                        HeaderText="Category Code"></asp:BoundField>
                                                                    <asp:BoundField DataField="FROM_AMT" SortExpression="FROM_AMT" HeaderText="From ATM">
                                                                        <ItemStyle Wrap="True"></ItemStyle>
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="TO_AMT" SortExpression="TO_AMT" HeaderText="To ATM">
                                                                        <ItemStyle Wrap="True"></ItemStyle>
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="DOMESTIC_COMMISSION" SortExpression="DOMESTIC_COMMISSION"
                                                                        HeaderText="DOMESTIC_COMMISSION">
                                                                        <ItemStyle Wrap="True"></ItemStyle>
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="INTERNATIONAL_COMMISSION" SortExpression="INTERNATIONAL_COMMISSION"
                                                                        HeaderText="INTERNATIONAL_COMMISSION">
                                                                        <ItemStyle Wrap="True"></ItemStyle>
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="NETWORK_NAME" SortExpression="NETWORK_NAME" HeaderText="NETWORK_NAME">
                                                                        <ItemStyle Wrap="True"></ItemStyle>
                                                                    </asp:BoundField>
                                                                    <%--  <asp:BoundField DataField="POS_ID" SortExpression="POS_ID" HeaderText="POS Id">
                                                                        <ItemStyle Wrap="True"></ItemStyle>
                                                                    </asp:BoundField>--%>
                                                                    <asp:BoundField DataField="FROM_RANK" SortExpression="FROM_RANK" HeaderText="FROM_RANK">
                                                                        <ItemStyle Wrap="True"></ItemStyle>
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="TO_RANK" SortExpression="TO_RANK" HeaderText="TO_RANK">
                                                                        <ItemStyle Wrap="True"></ItemStyle>
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="ACTIVE_INACTIVE" SortExpression="ACTIVE_INACTIVE" HeaderText="ACTIVE_INACTIVE">
                                                                        <ItemStyle Wrap="True"></ItemStyle>
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="STATUS" SortExpression="STATUS" HeaderText="STATUS">
                                                                        <ItemStyle Wrap="True"></ItemStyle>
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="MAKER_ID" SortExpression="MAKER_ID" HeaderText="MAKER_ID">
                                                                        <ItemStyle Wrap="True"></ItemStyle>
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="CHECKER_ID" SortExpression="CHECKER_ID" HeaderText="CHECKER_ID">
                                                                        <ItemStyle Wrap="True"></ItemStyle>
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="CREATED_DATE" SortExpression="CREATED_DATE" HeaderText="CREATED_DATE">
                                                                        <ItemStyle Wrap="True"></ItemStyle>
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="AUTHORIZE_DATE" SortExpression="AUTHORIZE_DATE" HeaderText="AUTHORIZE_DATE">
                                                                        <ItemStyle Wrap="True"></ItemStyle>
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="REASON_CODE" SortExpression="REASON_CODE" HeaderText="REASON_CODE">
                                                                        <ItemStyle Wrap="True"></ItemStyle>
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="REMARKS" SortExpression="REMARKS" HeaderText="REMARKS">
                                                                        <ItemStyle Wrap="True"></ItemStyle>
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="DELETE_STATUS" SortExpression="DELETE_STATUS" HeaderText="DELETE_STATUS">
                                                                        <ItemStyle Wrap="True"></ItemStyle>
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="DELETE_MAKER_ID" SortExpression="DELETE_MAKER_ID" HeaderText="DELETE_MAKER_ID">
                                                                        <ItemStyle Wrap="True"></ItemStyle>
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="DELETE_DATE" SortExpression="DELETE_DATE" HeaderText="DELETE_DATE">
                                                                        <ItemStyle Wrap="True"></ItemStyle>
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="DELETE_CHECKER_ID" SortExpression="DELETE_CHECKER_ID"
                                                                        HeaderText="DELETE_CHECKER_ID">
                                                                        <ItemStyle Wrap="True"></ItemStyle>
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="DELETE_AUTH_DATE" SortExpression="DELETE_AUTH_DATE" HeaderText="DELETE_AUTH_DATE">
                                                                        <ItemStyle Wrap="True"></ItemStyle>
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="DOMT_INTE_FLAG" SortExpression="DOMT_INTE_FLAG" HeaderText="DOMT_INTE_FLAG">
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
                                                </table> </td> </tr> </table>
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
                                <asp:Label ID="lblCommissionVal" runat="server" Text="" CssClass="lblAlert" ForeColor="Green"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </center>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
