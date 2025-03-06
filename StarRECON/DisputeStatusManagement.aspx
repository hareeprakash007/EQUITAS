<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="DisputeStatusManagement.aspx.cs" Inherits="StarRecon.DisputeStatusManagement" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript" language="javascript">
        function pageLoad() {
            $("#<%= txtFromDate.ClientID %>").unbind();
            $("#<%= txtFromDate.ClientID %>").datepicker(
            {
                defaultDate: "+1w",
                changeMonth: true,
                numberOfMonths: 1,
                onClose: function (selectedDate) {
                    $("#<%= txtToDate.ClientID %>").datepicker("option", "minDate", selectedDate);
                }
            });
            $("#<%= txtFromDate.ClientID %>").keypress(function (event) { event.preventDefault(); });
            $("#<%= txtToDate.ClientID %>").unbind();
            $("#<%= txtToDate.ClientID %>").datepicker(
            {
                defaultDate: "+1w",
                changeMonth: true,
                numberOfMonths: 1,
                onClose: function (selectedDate) {
                    $("#<%= txtFromDate.ClientID %>").datepicker("option", "maxDate", selectedDate);
                }
            });
            $("#<%= txtToDate.ClientID %>").keypress(function (event) { event.preventDefault(); });
            $("#<%= txtStartTxnDate.ClientID %>").unbind();
            $("#<%= txtStartTxnDate.ClientID %>").datepicker(
            {
                defaultDate: "+1w",
                changeMonth: true,
                numberOfMonths: 1,
                onClose: function (selectedDate) {
                    $("#<%= txtEndTxnDate.ClientID %>").datepicker("option", "minDate", selectedDate);
                }
            });
            $("#<%= txtStartTxnDate.ClientID %>").keypress(function (event) { event.preventDefault(); });

            $("#<%= txtEndTxnDate.ClientID %>").unbind();
            $("#<%= txtEndTxnDate.ClientID %>").datepicker(
            {
                defaultDate: "+1w",
                changeMonth: true,
                numberOfMonths: 1,
                onClose: function (selectedDate) {
                    $("#<%= txtStartTxnDate.ClientID %>").datepicker("option", "maxDate", selectedDate);
                }
            });
            $("#<%= txtEndTxnDate.ClientID %>").keypress(function (event) { event.preventDefault(); });
            $("#<%= btnFilter.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= ddlDisputeType.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Select Dispute Type.' + '\n';
                    Count++;
                }
                if ($("#<%= ddlBankName.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Select Bank name.' + '\n';
                    Count++;
                }
                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                    return true;
            });

            $("#<%= btnReject.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= ddlReason.ClientID %>").val() == "0" && $("#<%= txtRemarks.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please select or Enter Remarks.' + '\n';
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

        function disableautocompletion(id) {
            var catchControl = document.getElementById(id);
            catchControl.setAttribute("autocomplete", "off");
        }

        function disableautocompletion(id) {
            var catchControl = document.getElementById(id);
            catchControl.setAttribute("autocomplete", "off");
        }
    </script>
    <style type="text/css">
        .txtDispMgmtStatus
        {
            font-size: 11px;
            font-family: Verdana;
            width: 150px;
            height: 17px;
            border: 1px solid #000001;
        }
        .ddlDispMgmtStatus
        {
            font-size: 11px;
            font-family: Verdana;
            width: 150px;
            height: 19px;
            border: 1px solid #000001;
        }
    </style>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <table style="height: 100%; width: 100%;">
                <tr>
                    <td style="height: 100%; width: 25%;">
                        <table class="ContainerWrapper" border="0px solid #000001;" cellpadding="2" cellspacing="0"
                            width="100%" height="480px">
                            <tr class="ContainerHeader">
                                <td align="center">
                                    Filter Condition
                                </td>
                            </tr>
                            <tr>
                                <td class="ContainerMargin">
                                    <table class="Container" cellpadding="0" cellspacing="4" width="100%" height="100%"
                                        border="0">
                                        <tr>
                                            <td valign="top">
                                                <div style="overflow: auto; height: 400px; width: 100%;">
                                                    <table style="height: 100%; width: 100%;" id="tblFilter" runat="server">
                                                        <tr style="height: 10%; width: 100%;">
                                                            <td align="center" valign="top">
                                                                <table>
                                                                    <tr style="height: 10%; width: 100%; width: 100%;">
                                                                        <td align="left">
                                                                            <table>
                                                                                <tr>
                                                                                    <td id="tdPan" runat="server">
                                                                                        Dispute Type
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlDisputeType" runat="server" AutoPostBack="true" Width="150"
                                                                                            CssClass="ddlDropDown" ToolTip="DisputeType" OnSelectedIndexChanged="ddlDisputeType_SelectedIndexChanged">
                                                                                            <asp:ListItem Value="Select">--Select Type--</asp:ListItem>
                                                                                            <asp:ListItem Value="ICHBK">Incoming Chargeback</asp:ListItem>
                                                                                            <asp:ListItem Value="OCHBK">Outgoing Chargeback</asp:ListItem>
                                                                                            <asp:ListItem Value="CRADJ">Credit Adjustment</asp:ListItem>
                                                                                            <asp:ListItem Value="DRADJ">Debit Adjustment</asp:ListItem>
                                                                                            <asp:ListItem Value="PREARB">Pre Arbitration</asp:ListItem>
                                                                                            <asp:ListItem Value="GF">Good Faith</asp:ListItem>
                                                                                        </asp:DropDownList>
                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </td>
                                                                    </tr>
                                                                    <tr style="height: 10%; width: 100%;" visible="false">
                                                                        <td align="left" valign="top">
                                                                            <table>
                                                                                <tr>
                                                                                    <td id="td2" runat="server">
                                                                                        Dispute Status
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlStatus" runat="server" CssClass="ddlDropDown" Width="150"
                                                                                            ToolTip="Dispute Status">
                                                                                            <asp:ListItem Value="All">All</asp:ListItem>
                                                                                            <asp:ListItem Value="0">Pending</asp:ListItem>
                                                                                            <asp:ListItem Value="1">Approved</asp:ListItem>
                                                                                            <asp:ListItem Value="2">Rejected</asp:ListItem>
                                                                                        </asp:DropDownList>
                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </td>
                                                                    </tr>
                                                                    <tr style="height: 10%; width: 100%; width: 100%;">
                                                                        <td align="left" valign="top">
                                                                            <table>
                                                                                <tr>
                                                                                    <td id="td3" runat="server">
                                                                                        Bank Name
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlBankName" runat="server" CssClass="ddlDropDown" Width="150"
                                                                                            ToolTip="Bank Name">
                                                                                        </asp:DropDownList>
                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </td>
                                                                    </tr>
                                                                    <tr style="height: 10%; width: 100%; width: 100%;">
                                                                        <td align="left" valign="top">
                                                                            <table>
                                                                                <tr>
                                                                                    <td colspan="2">
                                                                                        Elapsed Date
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:RadioButtonList ID="rbtElapsedDate" runat="server" CssClass="rbl" RepeatColumns="2"
                                                                                            RepeatDirection="Horizontal" ToolTip="Elapsed Date" Width="180px">
                                                                                            <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                                                                                            <asp:ListItem Text="No" Value="N" Selected="True"></asp:ListItem>
                                                                                        </asp:RadioButtonList>
                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </td>
                                                                    </tr>
                                                                    <tr style="height: 10%; width: 100%; width: 100%;">
                                                                        <td align="left" valign="top">
                                                                            <table>
                                                                                <tr>
                                                                                    <td id="td4" runat="server">
                                                                                        Dispute Id
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtDptId" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                            CssClass="txtLargeTextBox" Width="150px" MaxLength="19"></asp:TextBox>
                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </td>
                                                                    </tr>
                                                                    <tr style="height: 10%; width: 100%; width: 100%;">
                                                                        <td align="left" valign="top">
                                                                            <table>
                                                                                <tr>
                                                                                    <td colspan="2">
                                                                                        Transaction Date
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtStartTxnDate" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                            runat="server" Width="65px" CssClass="txtLargeTextBox" placeholder="From"></asp:TextBox>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtEndTxnDate" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                            runat="server" Width="65px" CssClass="txtLargeTextBox" placeholder="To"></asp:TextBox>
                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </td>
                                                                    </tr>
                                                                    <tr style="height: 10%; width: 100%; width: 100%;">
                                                                        <td align="left" valign="top">
                                                                            <table>
                                                                                <tr>
                                                                                    <td id="td1" runat="server">
                                                                                        Card Holder Number
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtCHN" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                            CssClass="txtLargeTextBox" Width="150px" MaxLength="19"></asp:TextBox>
                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </td>
                                                                    </tr>
                                                                    <tr style="height: 10%; width: 100%; width: 100%;">
                                                                        <td align="left" valign="top">
                                                                            <table>
                                                                                <tr>
                                                                                    <td id="td5" runat="server">
                                                                                        User Name
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtTrcNo" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                            CssClass="txtLargeTextBox" Width="150px" MaxLength="19"></asp:TextBox>
                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </td>
                                                                    </tr>
                                                                    <tr style="height: 10%; width: 100%; width: 100%;">
                                                                        <td align="left" valign="top">
                                                                            <table>
                                                                                <tr>
                                                                                    <td>
                                                                                        Network Name
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlNetworkName" runat="server" CssClass="ddlDropDown" Width="150"
                                                                                            ToolTip="Network Name">
                                                                                        </asp:DropDownList>
                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </td>
                                                                    </tr>
                                                                    <tr style="height: 10%; width: 100%; width: 100%;">
                                                                        <td align="left" valign="top">
                                                                            <table>
                                                                                <tr>
                                                                                    <td colspan="2">
                                                                                        Register Date
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtFromDate" runat="server" Width="65px" CssClass="txtLargeTextBox"
                                                                                            AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);" placeholder="From"></asp:TextBox>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtToDate" runat="server" Width="65px" CssClass="txtLargeTextBox"
                                                                                            AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);" placeholder="To"></asp:TextBox>
                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </td>
                                                                    </tr>
                                                                    <tr style="height: 10%; width: 100%; width: 100%;">
                                                                        <td align="left" valign="top">
                                                                            <table>
                                                                                <tr>
                                                                                    <td id="td6" runat="server">
                                                                                        Reference Number
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtRefNo" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                            CssClass="txtLargeTextBox" Width="150px" MaxLength="19"></asp:TextBox>
                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </td>
                                                                    </tr>
                                                                    <tr style="height: 10%; width: 100%; width: 100%;">
                                                                        <td align="left" valign="top">
                                                                            <table>
                                                                                <tr>
                                                                                    <td id="td7" runat="server">
                                                                                        Amount Source
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtAmtSrc" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                            CssClass="txtLargeTextBox" Width="150px" MaxLength="19"></asp:TextBox>
                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </div>
                                                <center>
                                                    <table>
                                                        <tr style="width: 100%;">
                                                            <td>
                                                                <asp:Button ID="btnFilter" runat="Server" BackColor="Transparent" BorderColor="Transparent"
                                                                    BorderStyle="None" CssClass="bluebtn" OnClick="btnFilter_Click" Text="Filter"
                                                                    ToolTip="Filter" />
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </center>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </td>
                    <td style="height: 100%; width: 75%;">
                        <table class="ContainerWrapper" border="0px solid #000001;" cellpadding="2" cellspacing="0"
                            style="width: 100%; height: 100%;">
                            <tr class="ContainerHeader">
                                <td align="center">
                                    Status Details
                                </td>
                            </tr>
                            <tr>
                                <td class="ContainerMargin">
                                    <table class="Container" cellpadding="0" cellspacing="2" style="height: 100%; width: 100%;"
                                        border="0">
                                        <tr>
                                            <td align="center" valign="top" style="width: 30%; height: 30%;">
                                                <div id="divTxnGrid" runat="server" style="overflow: auto; position: relative; width: 933px;
                                                    height: 200px; text-align: left; border: 1px solid #2F90AF;">
                                                    <asp:GridView ID="gvDisp_status" runat="server" CellPadding="7" CssClass="mGrid"
                                                        AutoGenerateColumns="true" EnableViewState="true" GridLines="Vertical" EmptyDataText="No Records Found"
                                                        OnRowDataBound="gvTxn_RowDataBound">
                                                        <Columns>
                                                            <asp:TemplateField>
                                                                <ItemTemplate>
                                                                    <asp:CheckBox ID="chkSelect" ToolTip="Select View Dispute Status Details" runat="server" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField>
                                                                <ItemTemplate>
                                                                    <asp:RadioButton ID="rbView" ToolTip="View Transaction Details" OnCheckedChanged="rbView_OnCheckChanged"
                                                                        runat="server" AutoPostBack="true" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <%-- <asp:BoundField DataField="FIN_ID" SortExpression="FIN_ID" HeaderText="Financial ID"
                                                                Visible="false">
                                                                <ItemStyle Wrap="true"></ItemStyle>
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="ENTITY_ID" SortExpression="ENTITY_ID" HeaderText="Entity ID"
                                                                Visible="false">
                                                                <ItemStyle Wrap="true"></ItemStyle>
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="DISPUTE_ID" SortExpression="DISPUTE_ID" HeaderText="Dispute ID">
                                                                <ItemStyle Wrap="true"></ItemStyle>
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="DISPUTE_TYPE" SortExpression="DISPUTE_TYPE" HeaderText="Dispute Type">
                                                                <ItemStyle Wrap="true"></ItemStyle>
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="DISPUTE_STATUS" SortExpression="DISPUTE_STATUS" HeaderText="Dispute Status">
                                                                <ItemStyle Wrap="true"></ItemStyle>
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="DATE_OF_CLAIM" SortExpression="DATE_OF_CLAIM" HeaderText="Date Of Claim">
                                                                <ItemStyle Wrap="true"></ItemStyle>
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="BANK_NAME" SortExpression="BANK_NAME" HeaderText="Bank Name">
                                                                <ItemStyle Wrap="true"></ItemStyle>
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="NETWORK_NAME" SortExpression="NETWORK_NAME" HeaderText="Network Name">
                                                                <ItemStyle Wrap="true"></ItemStyle>
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="CHN" SortExpression="CHN" HeaderText="CHN">
                                                                <ItemStyle Wrap="true"></ItemStyle>
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="ACC_NO" SortExpression="ACC_NO" HeaderText="Acc NO">
                                                                <ItemStyle Wrap="true"></ItemStyle>
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="CUST_NAME" SortExpression="CUST_NAME" HeaderText="Customer Name">
                                                                <ItemStyle Wrap="true"></ItemStyle>
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="TXN_AMOUNT" SortExpression="TXN_AMOUNT" HeaderText="TXN Amount">
                                                                <ItemStyle Wrap="true"></ItemStyle>
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="DISP_AMT" SortExpression="DISP_AMT" HeaderText="Dispute Amount">
                                                                <ItemStyle Wrap="true"></ItemStyle>
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="CLAIM_AMT" SortExpression="CLAIM_AMT" HeaderText="Claim Amount">
                                                                <ItemStyle Wrap="true"></ItemStyle>
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="TXN_DATE" SortExpression="TXN_DATE" HeaderText="TXN Date">
                                                                <ItemStyle Wrap="true"></ItemStyle>
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="TERM_ID" SortExpression="TERM_ID" HeaderText="Term ID">
                                                                <ItemStyle Wrap="true"></ItemStyle>
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="SWITCH_RSP" SortExpression="SWITCH_RSP" HeaderText="Switch Rsp">
                                                                <ItemStyle Wrap="true"></ItemStyle>
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="MEMBER_RSP" SortExpression="MEMBER_RSP" HeaderText="Member Rsp">
                                                                <ItemStyle Wrap="true"></ItemStyle>
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="DESCRIPTION" SortExpression="DESCRIPTION" HeaderText="Description">
                                                                <ItemStyle Wrap="true"></ItemStyle>
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="BRANCH_CODE" SortExpression="BRANCH_CODE" HeaderText="Branch Code">
                                                                <ItemStyle Wrap="true"></ItemStyle>
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="BRANCH_NAME" SortExpression="BRANCH_NAME" HeaderText="Branch Name">
                                                                <ItemStyle Wrap="true"></ItemStyle>
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="DUE_DATE" SortExpression="DUE_DATE" HeaderText="Due Date">
                                                                <ItemStyle Wrap="true"></ItemStyle>
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="RAISED_BY" SortExpression="RAISED_BY" HeaderText="Raised By">
                                                                <ItemStyle Wrap="true"></ItemStyle>
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="STATUS" SortExpression="STATUS" HeaderText="Status">
                                                                <ItemStyle Wrap="true"></ItemStyle>
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="REFNUM" SortExpression="REFNUM" HeaderText="Ref No:">
                                                                <ItemStyle Wrap="true"></ItemStyle>
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="AUTHORIZE_USER" SortExpression="AUTHORIZE_USER" HeaderText="Authorize User">
                                                                <ItemStyle Wrap="true"></ItemStyle>
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="REGISTER_DATE" SortExpression="REGISTER_DATE" HeaderText="Registered Date">
                                                                <ItemStyle Wrap="true"></ItemStyle>
                                                            </asp:BoundField>--%>
                                                        </Columns>
                                                        <HeaderStyle CssClass="gridHeaderRowStyle" Wrap="true" />
                                                        <RowStyle CssClass="gridRowStyle" Wrap="true" />
                                                        <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="true" />
                                                        <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                        <RowStyle CssClass="td" Wrap="True" />
                                                        <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="true" />
                                                        <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="False" />
                                                        <FooterStyle CssClass="gridFooterRowStyle" Wrap="true" />
                                                        <PagerStyle BackColor="#6B696B" ForeColor="White" HorizontalAlign="Center"></PagerStyle>
                                                    </asp:GridView>
                                                </div>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblDisputeIdN" runat="server" Text="Dispute ID" CssClass="lbl"></asp:Label>
                                                <asp:Label ID="lblDisputeId" runat="server" Width="100px" Style="color: red;"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblDisputeDateN" runat="server" Text="Dispute Date" CssClass="lbl"></asp:Label>
                                                <asp:Label ID="lblDisputeDate" runat="server" Width="100px" Style="color: red;"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblDisputeRaiseN" runat="server" Text="Dispute Raised By" CssClass="lbl"></asp:Label>
                                                <asp:Label ID="lblDisputeRaise" runat="server" Width="100px" Style="color: red;"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblDisputeAmtN" runat="server" Text="Dispute Amount" CssClass="lbl"></asp:Label>
                                                <asp:Label ID="lblDisputeAmt" runat="server" Width="100px" Style="color: red;"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblStatusN" runat="server" Text="Status" CssClass="lbl"></asp:Label>
                                                <asp:Label ID="lblStatus" runat="server" Width="100px" Style="color: red;"></asp:Label>
                                            </td>
                                        </tr>
                                          <tr>
                                            <td>
                                                <asp:Label ID="lblRuling" runat="server" Text="Ruling" CssClass="lbl" Visible="false"></asp:Label>
                                                <asp:DropDownList ID="ddlRuling" runat="server" CssClass="ddlDropDown" ToolTip="Financial Name" AutoPostBack="True" Visible="false">
                                                  <asp:ListItem Text="--Select--" Value=""></asp:ListItem>
                                                  <asp:ListItem Text="On-US txn found only on the Switch" Value="On-US txn found only on the Switch"></asp:ListItem>
                                                  <asp:ListItem Text="On-US  pending-EJ Absent" Value="On-US  pending-EJ Absent"></asp:ListItem>
                                                  <asp:ListItem Text="On-US- CT- Decline Customer Request" Value="On-US- CT- Decline Customer Request"></asp:ListItem>
                                                  <asp:ListItem Text="ON-US - respond to customer based on Cash count" Value="ON-US - respond to customer based on Cash count"></asp:ListItem>
                                                  <asp:ListItem Text="On-US  -CNT- Credit Customer Account" Value="On-US  -CNT- Credit Customer Account"></asp:ListItem>
                                                  <asp:ListItem Text="Off-US txn found only on the Switch" Value="Off-US txn found only on the Switch"></asp:ListItem>
                                                  <asp:ListItem Text="Off-US - Unsettled txn-Decline C. R." Value="Off-US - Unsettled txn-Decline C. R."></asp:ListItem>
                                                  <asp:ListItem Text="Off-Us pending-EJ Absent" Value="Off-Us pending-EJ Absent"></asp:ListItem>
                                                  <asp:ListItem Text="Off-Us- CT- Decline Chargeback Request" Value="Off-Us- CT- Decline Chargeback Request"></asp:ListItem>
                                                  <asp:ListItem Text="OFF-US - respond based on Cash count" Value="OFF-US - respond based on Cash count"></asp:ListItem>
                                                  <asp:ListItem Text="Off-Us -CNT- Refund the Bank" Value="Off-Us -CNT- Refund the Bank"></asp:ListItem>
                                                  <asp:ListItem Text="Pending -needs Investigation" Value="Pending -needs Investigation"></asp:ListItem>
                                                  <asp:ListItem Text="Remote On-us-Decline customer Request" Value="Remote On-us-Decline customer Request"></asp:ListItem>
                                                  <asp:ListItem Text="Not found on Settlement Credit customer account" Value="Not found on Settlement Credit customer account"></asp:ListItem>
                                                  <asp:ListItem Text="Send Chargeback request to the Bank" Value="Send Chargeback request to the Bank"></asp:ListItem>
                                                  <asp:ListItem Text="Not found on Switch & Settlement Cr." Value="Not found on Switch & Settlement Cr."></asp:ListItem>                                                 
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                        <td>
                                         <asp:Button ID="btnUpdate" OnClick="btnUpdate_Click" CssClass="bluebtn" runat="server"
                                        BackColor="transparent" BorderColor="transparent" BorderStyle="none" Text="Update" Visible="false">
                                    </asp:Button>
                                        </td>
                                        </tr>
                                        <tr>
                                            <td colspan="4">
                                                <asp:Label ID="lblReason" runat="server" visible="false" Text="Reason Code" CssClass="lbl"></asp:Label>
                                                <asp:DropDownList ID="ddlReason" runat="server" visible="false" CssClass="ddlDropDown" AutoPostBack="false">
                                                </asp:DropDownList>
                                                <asp:Label ID="EnterRemarks" runat="server" visible="false" CssClass="lbl" Text="Enter Remarks"></asp:Label>
                                                <asp:TextBox ID="txtRemarks" runat="server" visible="false" ToolTip="Remarks" CssClass="txtLargeTextBox"
                                                    AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"></asp:TextBox>
                                            </td>
                                        </tr>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td>
                        <table cellpadding="0" cellspacing="0" align="center" border="5">
                        </table>
                    </td>
                </tr>
            </table>
            </td> </tr>
            <tr>
                <td align="center" valign="top" style="width: 30%; height: 10%;" colspan="4">
                    <asp:Button ID="btnAuthorize" runat="Server" BackColor="Transparent" BorderColor="Transparent"
                        BorderStyle="None" CssClass="bluebtn" Text="Authorize" ToolTip="Update Dispute Status"
                        OnClick="btnAuthorize_Click" />
                    <asp:Button ID="btnReject" runat="Server" BackColor="Transparent" BorderColor="Transparent"
                        BorderStyle="None" CssClass="redbtn" Text="Reject" ToolTip="Edit Remarks" OnClick="btnReject_Click" />
                        <asp:Button ID="Btnexport" runat="Server" OnClick="Btnexport_Click" Text="Export" CssClass="bluebtn" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button> 
                       
                                                                        
                </td>
            </tr>
            </table>
        </ContentTemplate>
           <Triggers>
                        <asp:PostBackTrigger ControlID="Btnexport" /> 
                        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
