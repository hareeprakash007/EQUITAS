<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="SettlementDetails.aspx.cs" Inherits="StarRECON.SettlementDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript" language="javascript">
        function pageLoad() {
            $("#<%= txtnetworksetledate.ClientID %>").unbind();
            $("#<%= txtnetworksetledate.ClientID %>").datepicker();
            $("#<%= txtnetworksetledate.ClientID %>").keypress(function (event) { event.preventDefault(); });
            $("#<%= txttxnFromSettleDate.ClientID %>").unbind();
            $("#<%= txttxnFromSettleDate.ClientID %>").datepicker();
            $("#<%= txttxnFromSettleDate.ClientID %>").keypress(function (event) { event.preventDefault(); });
            $("#<%= txttxnToSettleDate.ClientID %>").unbind();
            $("#<%= txttxnToSettleDate.ClientID %>").datepicker();
            $("#<%= txttxnToSettleDate.ClientID %>").keypress(function (event) { event.preventDefault(); });
            $("#<%= txtATMtxnFromSettleDate.ClientID %>").unbind();
            $("#<%= txtATMtxnFromSettleDate.ClientID %>").datepicker();
            $("#<%= txtATMtxnFromSettleDate.ClientID %>").keypress(function (event) { event.preventDefault(); });
            $("#<%= txtATMtxnToSettleDate.ClientID %>").unbind();
            $("#<%= txtATMtxnToSettleDate.ClientID %>").datepicker();
            $("#<%= txtATMtxnToSettleDate.ClientID %>").keypress(function (event) { event.preventDefault(); });
            $("#<%= btnSave.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= ddlSelectNetworkType.ClientID %>").val() == "---Select---") {
                    Msg = Msg + Count + '. Please select the Network Name' + '\n';
                    Count++;
                }
                if ($("#<%= txtnetworksetledate.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please Network Date.' + '\n';
                    Count++;
                }
                if ($("#<%= txttxnFromSettleDate.ClientID %>").val() == "From Date") {
                    Msg = Msg + Count + '. Enter Pos txn From date.' + '\n';
                    Count++;
                }
                if ($("#<%= txttxnToSettleDate.ClientID %>").val() == "To Date") {
                    Msg = Msg + Count + '. Enter Pos txn To date.' + '\n';
                    Count++;
                }
                if ($("#<%= txtATMtxnFromSettleDate.ClientID %>").val() == "From Date") {
                    Msg = Msg + Count + '. Enter ATM txn To date.' + '\n';
                    Count++;
                }
                if ($("#<%= txtATMtxnToSettleDate.ClientID %>").val() == "To Date") {
                    Msg = Msg + Count + '. Enter ATM txn To date.' + '\n';
                    Count++;
                }
                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                    return true;

            });
        }
    </script>
    <script type="text/javascript">
        function Search_Gridview(strKey) {
            var strGV = '<%= SettlementGrid.ClientID %>'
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
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div style="left: 5px; overflow: auto; position: relative;" id="divMain">
                <table class="ContainerWrapper" style="height: 100%; overflow: auto;" border="0px solid #000001;"
                    cellpadding="2" cellspacing="0">
                    <tr class="ContainerHeader">
                        <td align="center">
                            NETWORK SETTLEMENT DETAILS
                        </td>
                    </tr>
                    <tr>
                        <td class="ContainerMargin">
                            <table class="Container" cellpadding="0" cellspacing="4" width="100%" border="0">
                                <tr>
                                    <td align="center">
                                        <table width="100%" border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF"
                                            style="overflow: auto;">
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
                                                <td align="center" style="padding-left: 10px;">
                                                    <table>
                                                        <tbody>
                                                            <tr style="padding-left: 300px;" align="center">
                                                                <td align="center">
                                                                    <asp:Label ID="lblSettlementVal" runat="server" CssClass="lblAlert" ForeColor="Green"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="padding-left: 15px;">
                                                                    <asp:Label ID="lblFName" runat="server" Text="Financial Name" CssClass="lbl" />
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    <asp:DropDownList ID="ddlFinName" runat="server" Width="150px" CssClass="ddl" ToolTip="Financial Name">
                                                                        <asp:ListItem Value="0" Text="CBE"></asp:ListItem>
                                                                    </asp:DropDownList>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="padding-left: 15px;">
                                                                    <asp:Label ID="lblSettlementStatementNetworkName" runat="server" Text="Network Name"
                                                                        CssClass="lbl"></asp:Label>
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    <asp:DropDownList ID="ddlSelectNetworkType" runat="server" Width="150px" CssClass="ddl"
                                                                        ToolTip="Network Type">
                                                                        <asp:ListItem Value="0" Text="---Select---"></asp:ListItem>
                                                                        <asp:ListItem Value="1" Text="VISA"></asp:ListItem>
                                                                        <asp:ListItem Value="2" Text="MASTER"></asp:ListItem>
                                                                        <asp:ListItem Value="3" Text="CUP"></asp:ListItem>                                                                        
                                                                    </asp:DropDownList>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="padding-left: 15px;">
                                                                    <asp:Label ID="Label20" runat="server" CssClass="lbl" Text="Network Settlement Date"></asp:Label>
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    <asp:TextBox ID="txtnetworksetledate" runat="server" CssClass="txt" Width="150px"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="padding-left: 15px;">
                                                                    <asp:Label ID="Label1" runat="server" CssClass="lbl" Text="NUll"></asp:Label>
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    <asp:TextBox ID="txtbox1" runat="server" CssClass="txt" Width="150px"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="padding-left: 15px;">
                                                                    <asp:Label ID="Label21" runat="server" CssClass="lbl" Text=" POS Txn Settlement Date"></asp:Label>
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    <asp:TextBox ID="txttxnFromSettleDate" runat="server" Text="From Date" CssClass="txt"
                                                                        Width="150px"></asp:TextBox>
                                                                    <asp:TextBox ID="txttxnToSettleDate" runat="server" Text="To Date" CssClass="txt"
                                                                        Width="150px"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="padding-left: 15px;">
                                                                    <asp:Label ID="Label25" runat="server" CssClass="lbl" Text=" ATM Txn Settlement Date" Visible="false" ></asp:Label>
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    <asp:TextBox ID="txtATMtxnFromSettleDate" runat="server" Text="From Date" CssClass="txt"
                                                                        Width="150px" Visible="false"></asp:TextBox>
                                                                    <asp:TextBox ID="txtATMtxnToSettleDate" runat="server" Text="To Date" CssClass="txt"
                                                                        Width="150px" Visible="false"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="padding-left: 15px;">
                                                                    <asp:Label ID="Label2" runat="server" CssClass="lbl" Text="Gross Settlement A/C USD"></asp:Label>
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    <asp:TextBox ID="txtsettleacusd" runat="server" Text="0" CssClass="txt" Width="150px"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="padding-left: 15px;">
                                                                    <asp:Label ID="Label22" runat="server" CssClass="lbl" Text="NET Settlement A/C USD"></asp:Label>
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    <asp:TextBox ID="txtnetsettlemusd" runat="server" Text="0" CssClass="txt" Width="150px"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="padding-left: 15px;">
                                                                    <asp:Label ID="Label3" runat="server" CssClass="lbl" Text="Settlement A/C ETB"></asp:Label>
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    <asp:TextBox ID="txtsettleacetb" runat="server" Text="0" CssClass="txt" Width="150px"></asp:TextBox>
                                                                </td>
                                                                <td style="padding-left: 5px;">
                                                                    <asp:Button ID="Btnexchange" runat="Server" Text="Exchange" CssClass="bluebtn" BackColor="Transparent"
                                                                        BorderStyle="None" BorderColor="Transparent" OnClick="Btnexchange_Click"></asp:Button>Exchange:
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    <asp:TextBox ID="txtexchangerate" runat="server" Text="0" CssClass="txt" Width="150px"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="padding-left: 15px;">
                                                                    <asp:Label ID="Label23" runat="server" CssClass="lbl" Text="NET Settlement A/C ETB"></asp:Label>
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    <asp:TextBox ID="txtnetsettlementetb" Enabled="False" runat="server" CssClass="txt"
                                                                        Width="150px"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="padding-left: 15px;">
                                                                    <asp:Label ID="Label4" runat="server" CssClass="lbl" Text="POS Fee"></asp:Label>
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    <asp:TextBox ID="Txtcommposremusd" runat="server" Text="0" CssClass="txt" Width="150px"></asp:TextBox>
                                                                    ETB:
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    <asp:TextBox ID="Txtcommposremetb" runat="server" Text="0" CssClass="txt" Width="150px"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="padding-left: 15px;">
                                                                    <asp:Label ID="Label5" runat="server" CssClass="lbl" Text="POS Reimbursement Charge"></asp:Label>
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    <asp:TextBox ID="txtposremchargeusd" runat="server" Text="0" CssClass="txt" Width="150px"></asp:TextBox>
                                                                    ETB:
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    <asp:TextBox ID="txtposremchargeetb" runat="server" Text="0" CssClass="txt" Width="150px"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="padding-left: 15px;">
                                                                    <asp:Label ID="Label6" runat="server" CssClass="lbl" Text="Charges"></asp:Label>
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    <asp:TextBox ID="txtchargesusd" runat="server" Text="0" CssClass="txt" Width="150px"></asp:TextBox>
                                                                    ETB:
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    <asp:TextBox ID="txtchargesetb" runat="server" Text="0" CssClass="txt" Width="150px"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="padding-left: 15px;">
                                                                    <asp:Label ID="Label7" runat="server" CssClass="lbl" Text="Charge Back POS"></asp:Label>
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    DR
                                                                    <asp:TextBox ID="txtchargebackposdebitusd" Text="0" runat="server" CssClass="txt"
                                                                        Width="70"></asp:TextBox>ETB:
                                                                    <asp:TextBox ID="txtchargebackposdebitetb" Text="0" runat="server" CssClass="txt"
                                                                        Width="70"></asp:TextBox>
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    CR
                                                                    <asp:TextBox ID="txtchargebackposcreditusd" Text="0" runat="server" CssClass="txt"
                                                                        Width="70"></asp:TextBox>ETB:
                                                                    <asp:TextBox ID="txtchargebackposcreditetb" Text="0" runat="server" CssClass="txt"
                                                                        Width="70"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="padding-left: 15px;">
                                                                    <asp:Label ID="Label8" runat="server" CssClass="lbl" Text="Charge Back ATM"></asp:Label>
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    DR
                                                                    <asp:TextBox ID="txtchargebackatmdebitusd" Text="0" runat="server" CssClass="txt"
                                                                        Width="70"></asp:TextBox>ETB:
                                                                    <asp:TextBox ID="txtchargebackatmdebitetb" Text="0" runat="server" CssClass="txt"
                                                                        Width="70"></asp:TextBox>
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    CR
                                                                    <asp:TextBox ID="txtchargebackatmcreditusd" Text="0" runat="server" CssClass="txt"
                                                                        Width="70"></asp:TextBox>ETB:
                                                                    <asp:TextBox ID="txtchargebackatmcreditetb" Text="0" runat="server" CssClass="txt"
                                                                        Width="70"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="padding-left: 15px;">
                                                                    <asp:Label ID="Label10" runat="server" CssClass="lbl" Text="Income Forgine"></asp:Label>
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    DR
                                                                    <asp:TextBox ID="txtincomeforginerdebitusd" Text="0" runat="server" CssClass="txt"
                                                                        Width="70"></asp:TextBox>ETB:
                                                                    <asp:TextBox ID="txtincomeforginerdebitetb" Text="0" runat="server" CssClass="txt"
                                                                        Width="70"></asp:TextBox>
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    CR
                                                                    <asp:TextBox ID="txtincomeforginercreditusd" Text="0" runat="server" CssClass="txt"
                                                                        Width="70"></asp:TextBox>ETB:
                                                                    <asp:TextBox ID="txtincomeforginercreditetb" Text="0" runat="server" CssClass="txt"
                                                                        Width="70"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="padding-left: 15px;">
                                                                    <asp:Label ID="Label17" runat="server" CssClass="lbl" Text="Balance Enquriy txn"></asp:Label>
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    DR
                                                                    <asp:TextBox ID="txtbaldebittxnusd" Text="0" runat="server" CssClass="txt" Width="70"></asp:TextBox>ETB:
                                                                    <asp:TextBox ID="txtbaldebittxnetb" Text="0" runat="server" CssClass="txt" Width="70"></asp:TextBox>
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    CR
                                                                    <asp:TextBox ID="txtbalcredittxnusd" Text="0" runat="server" CssClass="txt" Width="70"></asp:TextBox>ETB:
                                                                    <asp:TextBox ID="txtbalcreditxnetb" Text="0" runat="server" CssClass="txt" Width="70"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="padding-left: 15px;">
                                                                    <asp:Label ID="Label18" runat="server" CssClass="lbl" Text="Representment "></asp:Label>
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    DR
                                                                    <asp:TextBox ID="Txtrepresenmetdebitusd" Text="0" runat="server" CssClass="txt" Width="70"></asp:TextBox>ETB:
                                                                    <asp:TextBox ID="Txtrepresenmetdebitetb" Text="0" runat="server" CssClass="txt" Width="70"></asp:TextBox>
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    CR
                                                                    <asp:TextBox ID="Txtrepresenmetcreditusd" Text="0" runat="server" CssClass="txt"
                                                                        Width="70"></asp:TextBox>ETB:
                                                                    <asp:TextBox ID="Txtrepresenmetcreditetb" Text="0" runat="server" CssClass="txt"
                                                                        Width="70"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="padding-left: 15px;">
                                                                    <asp:Label ID="Label19" runat="server" CssClass="lbl" Text="Balance Enquriy Fee "></asp:Label>
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    DR
                                                                    <asp:TextBox ID="txtbalfeedebittxnusd" Text="0" runat="server" CssClass="txt" Width="70"></asp:TextBox>ETB:
                                                                    <asp:TextBox ID="txtbalfeedebittxnetb" Text="0" runat="server" CssClass="txt" Width="70"></asp:TextBox>
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    CR
                                                                    <asp:TextBox ID="txtbalfeecredittxnusd" Text="0" runat="server" CssClass="txt" Width="70"></asp:TextBox>ETB:
                                                                    <asp:TextBox ID="txtbalfeecredittxnetd" Text="0" runat="server" CssClass="txt" Width="70"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="padding-left: 15px;">
                                                                    <asp:Label ID="Label11" runat="server" CssClass="lbl" Text="Loss on fx dealings "></asp:Label>
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    DR ETB:
                                                                    <asp:TextBox ID="txtlossdebitetd" Text="0" runat="server" CssClass="txt" Width="140px"></asp:TextBox>
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    CR ETB:
                                                                    <asp:TextBox ID="txtlosscreditetb" Text="0" runat="server" CssClass="txt" Width="140px"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="padding-left: 15px;">
                                                                    <asp:Label ID="Label24" runat="server" CssClass="lbl" Text="MC-Reject-Txn"></asp:Label>
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    DR ETB:
                                                                    <asp:TextBox ID="TxtDebitmcrejecttxnetd" Text="0" runat="server" CssClass="txt" Width="140px"></asp:TextBox>
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    CR ETB:
                                                                    <asp:TextBox ID="TxtmCreditMCrejecttxnetd" runat="server" Text="0" CssClass="txt"
                                                                        Width="140px"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="padding-left: 15px;">
                                                                    <asp:Label ID="Label16" runat="server" CssClass="lbl" Text="MDS"></asp:Label>
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    DR ETB:
                                                                    <asp:TextBox ID="txtmdsdebitetb" Text="0" runat="server" CssClass="txt" Width="140px"></asp:TextBox>
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    CR ETB:
                                                                    <asp:TextBox ID="txtmdscreditetb" Text="0" runat="server" CssClass="txt" Width="140px"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="padding-left: 15px;">
                                                                    <asp:Label ID="Label9" runat="server" CssClass="lbl" Text="Gain on fx dealings"></asp:Label>
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    DR ETB:
                                                                    <asp:TextBox ID="txtgaindebitetb" Text="0" runat="server" CssClass="txt" Width="140px"></asp:TextBox>
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    CR ETB:
                                                                    <asp:TextBox ID="txtgaincreditetb" Text="0" runat="server" CssClass="txt" Width="140px"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="padding-left: 15px;">
                                                                    <asp:Label ID="Label12" runat="server" CssClass="lbl" Text="Receivable"></asp:Label>
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    DR ETB:
                                                                    <asp:TextBox ID="txtDebitreceivableetb" runat="server" Text="0" CssClass="txt" Width="140px"></asp:TextBox>
                                                                    ETB:
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    CR ETB:
                                                                    <asp:TextBox ID="txtCreditreceivableted" runat="server" Text="0" CssClass="txt" Width="140px"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="padding-left: 15px;">
                                                                    <asp:Label ID="Label13" runat="server" CssClass="lbl" Text="ATM Txn"></asp:Label>
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    <asp:TextBox ID="txtatmtxn" runat="server" Text="0" CssClass="txt" Width="150px"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="padding-left: 15px;">
                                                                    <asp:Label ID="Label14" runat="server" CssClass="lbl" Text="ATM Charge"></asp:Label>
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    <asp:TextBox ID="txtatmchrgeusd" runat="server" Text="0" CssClass="txt" Width="150px"></asp:TextBox>
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    <asp:TextBox ID="txtatmchrgeetb" runat="server" Text="0" CssClass="txt" Width="150px"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="padding-left: 15px;">
                                                                    <asp:Label ID="Label15" runat="server" CssClass="lbl" Text="ATM Fee"></asp:Label>
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    <asp:TextBox ID="txtatmfeeusd" runat="server" Text="0" CssClass="txt" Width="150px"></asp:TextBox>
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    <asp:TextBox ID="txtatmfeeetb" runat="server" Text="0" CssClass="txt" Width="150px"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                             <td style="padding-left: 15px;">
                                                                    <asp:Label ID="Label27" runat="server" CssClass="lbl" Text="ATM Count"></asp:Label>
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    <asp:TextBox ID="txtatmcount" runat="server" Text="0" CssClass="txt" Width="150px"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                             <tr>
                                                             <td style="padding-left: 15px;">
                                                                    <asp:Label ID="Label28" runat="server" CssClass="lbl" Text="POS Count"></asp:Label>
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    <asp:TextBox ID="txtposcount" runat="server" Text="0" CssClass="txt" Width="150px"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                             <tr>
                                                             <td style="padding-left: 15px;">
                                                                    <asp:Label ID="Label29" runat="server" CssClass="lbl" Text="CA Count"></asp:Label>
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    <asp:TextBox ID="txtcacount" runat="server" Text="0" CssClass="txt" Width="150px"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                             <tr>
                                                             <td style="padding-left: 15px;">
                                                                    <asp:Label ID="Label30" runat="server" CssClass="lbl" Text="Retention Exchange"></asp:Label>
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    <asp:TextBox ID="txtretentionExchange" runat="server" Text="0" CssClass="txt" Width="150px"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                             <tr>
                                                             <td style="padding-left: 15px;">
                                                                    <asp:Label ID="Label31" runat="server" CssClass="lbl" Text="Purchase Amount"></asp:Label>
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    <asp:TextBox ID="txtPurchaseAmt" runat="server" Text="0" CssClass="txt" Width="150px"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                             <tr>
                                                             <td style="padding-left: 15px;">
                                                                    <asp:Label ID="Label32" runat="server" CssClass="lbl" Text="Cash Advance Amount"></asp:Label>
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    <asp:TextBox ID="txtCashAdvAmt" runat="server" Text="0" CssClass="txt" Width="150px"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                             <tr>
                                                             <td style="padding-left: 15px;">
                                                                    <asp:Label ID="Label33" runat="server" CssClass="lbl" Text="Refund Amt"></asp:Label>
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    <asp:TextBox ID="txtRefundAmt" runat="server" Text="0" CssClass="txt" Width="150px"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="padding-left: 15px;">
                                                                </td>
                                                                <td style="padding-left: 10px;">
                                                                    <asp:Button ID="btnconvertetb" runat="Server" Text="ETB" CssClass="bluebtn" OnClick="btnconvertetb_Click"
                                                                        BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                                    <asp:Label ID="lblsno" runat="server" CssClass="lbl" Visible="false"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td colspan="3" align="center">
                                                                    <asp:Button ID="btnSave" runat="Server" Text="Save" CssClass="bluebtn" OnClick="btnSave_Click"
                                                                        BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                                    <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="redbtn" OnClick="btnCancel_Click"
                                                                        BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                </td>
                                                            </tr>
                                                            <tr align="center">
                                                                <td colspan="3" rowspan="1">
                                                                    <asp:Label ID="Label26" ForeColor="Brown" Font-Size="Medium" Font-Bold="true" Text="Search"
                                                                        runat="server"></asp:Label>
                                                                    <asp:TextBox ID="Txtsearchfee" runat="server" Width="200px" Height="20px" onkeyup="Search_Gridview(this)"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td colspan="3" align="center">
                                                                    <div id="divid" style="overflow: auto; position: relative; width: 710px; height: 100px;
                                                                        text-align: left;">
                                                                        <asp:GridView ID="SettlementGrid" runat="server" Width="700px" AutoGenerateColumns="false"
                                                                            GridLines="Vertical" CellPadding="4" CssClass="mGrid" OnSelectedIndexChanged="SettlementGrid_SelectedIndexChanged"
                                                                            OnRowCommand="SettlementGrid_RowCommand" DataKeyNames="SNO">
                                                                            <Columns>
                                                                                <asp:CommandField ShowSelectButton="True" HeaderText="EDIT">
                                                                                    <ItemStyle Wrap="True" ForeColor="Black" HorizontalAlign="Center" VerticalAlign="Middle">
                                                                                    </ItemStyle>
                                                                                </asp:CommandField>
                                                                                <asp:BoundField DataField="NETWORK_NAME" SortExpression="NETWORK_NAME" HeaderText="NETWORK_NAME">
                                                                                    <ItemStyle Wrap="True"></ItemStyle>
                                                                                </asp:BoundField>
                                                                                <asp:BoundField DataField="VISA_SETTLEMENT_DATE" SortExpression="VISA_SETTLEMENT_DATE"
                                                                                    HeaderText="VISA_SETTLEMENT_DATE">
                                                                                    <ItemStyle Wrap="True"></ItemStyle>
                                                                                </asp:BoundField>
                                                                                <asp:BoundField DataField="FROM_TXN_SETTLEMENT_DATE" SortExpression="FROM_TXN_SETTLEMENT_DATE"
                                                                                    HeaderText="POS_FROM_TXN_SETTLEMENT_DATE">
                                                                                    <ItemStyle Wrap="True"></ItemStyle>
                                                                                </asp:BoundField>
                                                                                <asp:BoundField DataField="TO_TXN_SETTLEMENT_DATE" SortExpression="TO_TXN_SETTLEMENT_DATE"
                                                                                    HeaderText="POS_TO_TXN_SETTLEMENT_DATE">
                                                                                    <ItemStyle Wrap="True"></ItemStyle>
                                                                                </asp:BoundField>
                                                                                <asp:BoundField DataField="ATM_FROM_TXN_SETTLE_DATE" SortExpression="ATM_FROM_TXN_SETTLE_DATE"
                                                                                    HeaderText="ATM_FROM_TXN_SETTLEMENT_DATE">
                                                                                    <ItemStyle Wrap="True"></ItemStyle>
                                                                                </asp:BoundField>
                                                                                <asp:BoundField DataField="ATM_TO_TXN_SETTLE_DATE" SortExpression="ATM_TO_TXN_SETTLE_DATE"
                                                                                    HeaderText="ATM_TO_TXN_SETTLEMENT_DATE">
                                                                                    <ItemStyle Wrap="True"></ItemStyle>
                                                                                </asp:BoundField>
                                                                                <asp:BoundField DataField="VISA_SETTLEMENTUSD" SortExpression="VISA_SETTLEMENTUSD"
                                                                                    HeaderText="VISA_SETTLEMENTUSD">
                                                                                    <ItemStyle Wrap="True"></ItemStyle>
                                                                                </asp:BoundField>
                                                                                <asp:BoundField DataField="VISA_SETTLEMENTETB" SortExpression="VISA_SETTLEMENTETB"
                                                                                    HeaderText="VISA_SETTLEMENTETB">
                                                                                    <ItemStyle Wrap="True"></ItemStyle>
                                                                                </asp:BoundField>
                                                                                <asp:BoundField DataField="EXCHANGERATE" SortExpression="EXCHANGERATE" HeaderText="EXCHANGERATE">
                                                                                    <ItemStyle Wrap="True"></ItemStyle>
                                                                                </asp:BoundField>
                                                                                <asp:BoundField DataField="COMM_POS_REIMBURSEMENTFEE" SortExpression="COMM_POS_REIMBURSEMENTFEE"
                                                                                    HeaderText="COMM_POS_REIMBURSEMENTFEE">
                                                                                    <ItemStyle Wrap="True"></ItemStyle>
                                                                                </asp:BoundField>
                                                                                <asp:BoundField DataField="POS_REIMBURSEMENT_CHARGE" SortExpression="POS_REIMBURSEMENT_CHARGE"
                                                                                    HeaderText="POS_REIMBURSEMENT_CHARGE">
                                                                                    <ItemStyle Wrap="True"></ItemStyle>
                                                                                </asp:BoundField>
                                                                                <asp:BoundField DataField="VISA_CHARGE" SortExpression="VISA_CHARGE" HeaderText="VISA_CHARGE">
                                                                                    <ItemStyle Wrap="True"></ItemStyle>
                                                                                </asp:BoundField>
                                                                                <asp:BoundField DataField="DEBIT_CHARGE_BACK_POS" SortExpression="DEBIT_CHARGE_BACK_POS"
                                                                                    HeaderText="DEBIT_CHARGE_BACK_POS">
                                                                                    <ItemStyle Wrap="True"></ItemStyle>
                                                                                </asp:BoundField>
                                                                                <asp:BoundField DataField="CREDIT_CHARGE_BACK_POS" SortExpression="CREDIT_CHARGE_BACK_POS"
                                                                                    HeaderText="CREDIT_CHARGE_BACK_POS">
                                                                                    <ItemStyle Wrap="True"></ItemStyle>
                                                                                </asp:BoundField>
                                                                                <asp:BoundField DataField="DEBIT_CHARGE_BACK_ATM" SortExpression="DEBIT_CHARGE_BACK_ATM"
                                                                                    HeaderText="DEBIT_CHARGE_BACK_ATM">
                                                                                    <ItemStyle Wrap="True"></ItemStyle>
                                                                                </asp:BoundField>
                                                                                <asp:BoundField DataField="CREDIT_CHARGE_BACK_ATM" SortExpression="CREDIT_CHARGE_BACK_ATM"
                                                                                    HeaderText="CREDIT_CHARGE_BACK_ATM">
                                                                                    <ItemStyle Wrap="True"></ItemStyle>
                                                                                </asp:BoundField>
                                                                                <asp:BoundField DataField="DEBIT_INCOME_FORGN" SortExpression="DEBIT_INCOME_FORGN"
                                                                                    HeaderText="DEBIT_INCOME_FORGN">
                                                                                    <ItemStyle Wrap="True"></ItemStyle>
                                                                                </asp:BoundField>
                                                                                <asp:BoundField DataField="CREDIT_INCOME_FORGN" SortExpression="CREDIT_INCOME_FORGN"
                                                                                    HeaderText="CREDIT_INCOME_FORGN">
                                                                                    <ItemStyle Wrap="True"></ItemStyle>
                                                                                </asp:BoundField>
                                                                                <asp:BoundField DataField="DEBIT_BALTXN" SortExpression="DEBIT_BALTXN" HeaderText="DEBIT_BALTXN">
                                                                                    <ItemStyle Wrap="True"></ItemStyle>
                                                                                </asp:BoundField>
                                                                                <asp:BoundField DataField="CREDIT_BALTXN" SortExpression="CREDIT_BALTXN" HeaderText="CREDIT_BALTXN">
                                                                                    <ItemStyle Wrap="True"></ItemStyle>
                                                                                </asp:BoundField>
                                                                                <asp:BoundField DataField="DEBIT_REPRESENTMENT" SortExpression="DEBIT_REPRESENTMENT"
                                                                                    HeaderText="DEBIT_REPRESENTMENT">
                                                                                    <ItemStyle Wrap="True"></ItemStyle>
                                                                                </asp:BoundField>
                                                                                <asp:BoundField DataField="CREDIT_REPRESENTMENT" SortExpression="CREDIT_REPRESENTMENT"
                                                                                    HeaderText="CREDIT_REPRESENTMENT">
                                                                                    <ItemStyle Wrap="True"></ItemStyle>
                                                                                </asp:BoundField>
                                                                                <asp:BoundField DataField="DEBIT_BALFEE" SortExpression="DEBIT_BALFEE" HeaderText="DEBIT_BALFEE">
                                                                                    <ItemStyle Wrap="True"></ItemStyle>
                                                                                </asp:BoundField>
                                                                                <asp:BoundField DataField="CREDIT_BALFEE" SortExpression="CREDIT_BALFEE" HeaderText="CREDIT_BALFEE">
                                                                                    <ItemStyle Wrap="True"></ItemStyle>
                                                                                </asp:BoundField>
                                                                                <asp:BoundField DataField="CREDIT_LOSS" SortExpression="CREDIT_LOSS" HeaderText="CREDIT_LOSS">
                                                                                    <ItemStyle Wrap="True"></ItemStyle>
                                                                                </asp:BoundField>
                                                                                <asp:BoundField DataField="DEBIT_LOSS" SortExpression="DEBIT_LOSS" HeaderText="DEBIT_LOSS">
                                                                                    <ItemStyle Wrap="True"></ItemStyle>
                                                                                </asp:BoundField>
                                                                                <asp:BoundField DataField="DEBIT_MC_REC_REJECT" SortExpression="DEBIT_MC_REC_REJECT"
                                                                                    HeaderText="DEBIT_MC_REC_REJECT">
                                                                                    <ItemStyle Wrap="True"></ItemStyle>
                                                                                </asp:BoundField>
                                                                                <asp:BoundField DataField="CREDIT_MC_REC_REJECT" SortExpression="CREDIT_MC_REC_REJECT"
                                                                                    HeaderText="CREDIT_MC_REC_REJECT">
                                                                                    <ItemStyle Wrap="True"></ItemStyle>
                                                                                </asp:BoundField>
                                                                                <asp:BoundField DataField="DEBIT_MDS" SortExpression="DEBIT_MDS" HeaderText="DEBIT_MDS">
                                                                                    <ItemStyle Wrap="True"></ItemStyle>
                                                                                </asp:BoundField>
                                                                                <asp:BoundField DataField="CREDIT_MDS" SortExpression="CREDIT_MDS" HeaderText="CREDIT_MDS">
                                                                                    <ItemStyle Wrap="True"></ItemStyle>
                                                                                </asp:BoundField>
                                                                                <asp:BoundField DataField="DEBIT_GAIN" SortExpression="DEBIT_GAIN" HeaderText="DEBIT_GAIN">
                                                                                    <ItemStyle Wrap="True"></ItemStyle>
                                                                                </asp:BoundField>
                                                                                <asp:BoundField DataField="CREDIT_GAIN" SortExpression="CREDIT_GAIN" HeaderText="CREDIT_GAIN">
                                                                                    <ItemStyle Wrap="True"></ItemStyle>
                                                                                </asp:BoundField>
                                                                                <asp:BoundField DataField="DEBIT_VISA_RECEIVABLE" SortExpression="DEBIT_VISA_RECEIVABLE"
                                                                                    HeaderText="DEBIT_VISA_RECEIVABLE">
                                                                                    <ItemStyle Wrap="True"></ItemStyle>
                                                                                </asp:BoundField>
                                                                                <asp:BoundField DataField="CREDIT_VISA_RECEIVABLE" SortExpression="CREDIT_VISA_RECEIVABLE"
                                                                                    HeaderText="CREDIT_VISA_RECEIVABLE">
                                                                                    <ItemStyle Wrap="True"></ItemStyle>
                                                                                </asp:BoundField>
                                                                                <asp:BoundField DataField="VISA_ATM_TXN" SortExpression="VISA_ATM_TXN" HeaderText="VISA_ATM_TXN">
                                                                                    <ItemStyle Wrap="True"></ItemStyle>
                                                                                </asp:BoundField>
                                                                                <asp:BoundField DataField="VISA_ATM_CHARGE" SortExpression="VISA_ATM_CHARGE" HeaderText="VISA_ATM_CHARGE">
                                                                                    <ItemStyle Wrap="True"></ItemStyle>
                                                                                </asp:BoundField>
                                                                                <asp:BoundField DataField="VISA_ATM_FEE" SortExpression="VISA_ATM_FEE" HeaderText="VISA_ATM_FEE">
                                                                                    <ItemStyle Wrap="True"></ItemStyle>
                                                                                </asp:BoundField>
                                                                                 <asp:BoundField DataField="ATM_COUNT" SortExpression="ATM_COUNT" HeaderText="ATM_COUNT">
                                                                                    <ItemStyle Wrap="True"></ItemStyle>
                                                                                </asp:BoundField>
                                                                                 <asp:BoundField DataField="POS_COUNT" SortExpression="POS_COUNT" HeaderText="POS_COUNT">
                                                                                    <ItemStyle Wrap="True"></ItemStyle>
                                                                                </asp:BoundField>
                                                                                 <asp:BoundField DataField="CA_COUNT" SortExpression="CA_COUNT" HeaderText="CA_COUNT">
                                                                                    <ItemStyle Wrap="True"></ItemStyle>
                                                                                </asp:BoundField>
                                                                                 <asp:BoundField DataField="RETENTION_COUNT" SortExpression="RETENTION_COUNT" HeaderText="RETENTION_COUNT">
                                                                                    <ItemStyle Wrap="True"></ItemStyle>
                                                                                </asp:BoundField>
                                                                                  <asp:BoundField DataField="Purchase_Amt" SortExpression="Purchase_Amt" HeaderText="Purchase_Amt">
                                                                                    <ItemStyle Wrap="True"></ItemStyle>
                                                                                </asp:BoundField>
                                                                                  <asp:BoundField DataField="CashAdvance_Amt" SortExpression="CashAdvance_Amt" HeaderText="CashAdvance_Amt">
                                                                                    <ItemStyle Wrap="True"></ItemStyle>
                                                                                </asp:BoundField>
                                                                                  <asp:BoundField DataField="Refund_Amt" SortExpression="Refund_Amt" HeaderText="Refund_Amt">
                                                                                    <ItemStyle Wrap="True"></ItemStyle>
                                                                                </asp:BoundField>
                                                                                <asp:BoundField DataField="SNO" SortExpression="SNO" HeaderText="SNO">
                                                                                    <ItemStyle Wrap="True"></ItemStyle>
                                                                                </asp:BoundField>
                                                                                <asp:TemplateField HeaderText="DELETE">
                                                                                    <ItemTemplate>
                                                                                        <asp:LinkButton ID="lnkdelete" runat="server" CommandName="Delete" CommandArgument='<%#Eval("SNO")%>'>Delete</asp:LinkButton>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
                                                                            </Columns>
                                                                            <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                            <RowStyle CssClass="td" Wrap="true" />
                                                                            <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" />
                                                                        </asp:GridView>
                                                                    </div>
                                                                </td>
                                                            </tr>
                                                        </tbody>
                                                    </table>
                                                </td>
                                                <td background="Images/cureve_08.jpg">
                                                    &nbsp;
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
                <%--           <div id="Div1" runat="server" style="position: absolute; top: 112px; left: 300px;
                width: 1000px; height: 40px;" align="center">
                <center>
                    <table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">
                        <tr align="center">
                            <td align="center">
                                <asp:Label ID="lblSettlementVal" runat="server" Text="" CssClass="lblAlert" ForeColor="Green"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </center>
            </div>--%>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
