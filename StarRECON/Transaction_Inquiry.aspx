<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage.Master" CodeBehind="Transaction_Inquiry.aspx.cs"
    Inherits="StarRECON.Transaction_Inquiry" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <script type="text/javascript">
        function Search_Gridview(strKey) {
            var strGV = '<%= grvTran.ClientID %>'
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



    <script type="text/javascript" language="javascript">
        function pageLoad() {

            $("#<%= btnSaveInt.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= ddlFinName.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please select the Finantial' + '\n';
                    Count++;
                }
                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                    return true;

            });
            $("#<%= txtStartTransactionDate.ClientID %>").unbind();
            $("#<%= txtStartTransactionDate.ClientID %>").datepicker(
            {
                defaultDate: "+1w",
                changeMonth: true,
                numberOfMonths: 1,
                onClose: function (selectedDate) {
                    $("#<%= txtEndTransactionDate.ClientID %>").datepicker("option", "minDate", selectedDate);
                }
            });
            //            $("#<%= txtStartTransactionDate.ClientID %>").keypress(function (event) { event.preventDefault(); });
            $("#<%= txtEndTransactionDate.ClientID %>").unbind();
            $("#<%= txtEndTransactionDate.ClientID %>").datepicker(
            {
                defaultDate: "+1w",
                changeMonth: true,
                numberOfMonths: 1,
                onClose: function (selectedDate) {
                    $("#<%= txtStartTransactionDate.ClientID %>").datepicker("option", "maxDate", selectedDate);
                }
            });
        }

        function disableautocompletion(id) {
            var catchControl = document.getElementById(id);
            catchControl.setAttribute("autocomplete", "off");
        }
        
    </script>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table border="0" cellpadding="0" cellspacing="0" align="center" width="100%">
                <tr>
                    <td align="center">
                        <asp:Label ID="lblMsg" Visible="false" runat="server" Text="alert" CssClass="lbl"
                            Height="30px" Width="861px" Font-Bold="True" Font-Size="13pt" ForeColor="Green"></asp:Label>
                    </td>
                </tr>
            </table>
            <table class="ContainerWrapper" style="height: 100%;" cellpadding="2" cellspacing="0">
                <tr class="ContainerHeader">
                    <td align="center">
                        Transaction Inquiry
                    </td>
                </tr>
                <tr>
                    <td class="ContainerMargin">
                        <table class="Container" cellpadding="0" cellspacing="4" style="width: 100%; height: 100%;"
                            border="0">
                            <tr>
                                <td align="center">
                                    <table style="width: 40%; height: 100%;" border="0" cellpadding="0" cellspacing="0"
                                        bgcolor="#FFFFFF">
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
                                                            <td style="width: 35%; padding-left: 25px;">
                                                                <asp:Label ID="lblFinName" runat="server" Text="Financial Name" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td style="width: 40%;">
                                                                <asp:DropDownList ID="ddlFinName" OnSelectedIndexChanged="ddlFinName_SelectedIndexChanged"
                                                                    runat="server" CssClass="ddl" ToolTip="Financial Name" AutoPostBack="True">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 35%; padding-left: 25px;">
                                                                <asp:Label ID="Label1" runat="server" Text="Transaction Type" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td style="width: 40%;">
                                                                <asp:DropDownList ID="ddlTxntype" OnSelectedIndexChanged="ddlTxntype_SelectedIndexChanged"
                                                                    runat="server" CssClass="ddl" ToolTip="Financial Name" AutoPostBack="True">
                                                                    <asp:ListItem Value="0" Text="ATM"></asp:ListItem>
                                                                    <asp:ListItem Value="1" Text="GIZEPAY"></asp:ListItem>
                                                                    <asp:ListItem Value="2" Text="P2P"></asp:ListItem>
                                                                    <asp:ListItem Value="3" Text="INWARD RTGS"></asp:ListItem>
                                                                    <asp:ListItem Value="4" Text="OUTWARD RTGS"></asp:ListItem>
                                                                    <asp:ListItem Value="5" Text="OUTWARD CHEQUE"></asp:ListItem>
                                                                    <asp:ListItem Value="6" Text="INWARD CHEQUE"></asp:ListItem>
                                                                    <asp:ListItem Value="7" Text="TOPUP"></asp:ListItem>
                                                                    <asp:ListItem Value="8" Text="POS"></asp:ListItem>
                                                                    <asp:ListItem Value="9" Text="PAYMENT GATEWAY"></asp:ListItem>
                                                                    <asp:ListItem Value="10" Text="TELE BIRR"></asp:ListItem>
																	<asp:ListItem Value="11" Text="CASHGO"></asp:ListItem>
                                                                    <asp:ListItem Value="12" Text="DSTV"></asp:ListItem>
                                                                    <asp:ListItem Value="13" Text="WXPRX"></asp:ListItem>
                                                                    <asp:ListItem Value="14" Text="PREPAID_58597220"></asp:ListItem>
                                                                    <asp:ListItem Value="15" Text="PREPAID_42457600"></asp:ListItem>
                                                                    <asp:ListItem Value="16" Text="PREPAID_42457601"></asp:ListItem>
                                                                    <asp:ListItem Value="17" Text="PREPAIDLOAD_58597220"></asp:ListItem>
                                                                    <asp:ListItem Value="18" Text="PREPAIDLOAD_42457600"></asp:ListItem>
                                                                    <asp:ListItem Value="19" Text="PREPAIDLOAD_42457601"></asp:ListItem>
																</asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr style="height: 10%; width: 100%; width: 100%;">
                                                            <td id="tdTransactionDate" runat="server" style="padding-left: 25px;">
                                                                Transaction Date
                                                            </td>
                                                            <td align="left" valign="top">
                                                                <table>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:TextBox ID="txtStartTransactionDate" Enabled="true" AutoCompleteType="Disabled"
                                                                                onfocus="disableautocompletion(this.id);" runat="server" Width="70px" CssClass="txtReports"
                                                                                placeholder="From"></asp:TextBox>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="txtEndTransactionDate" Enabled="true" AutoCompleteType="Disabled"
                                                                                onfocus="disableautocompletion(this.id);" runat="server" Width="70px" CssClass="txtReports"
                                                                                placeholder="To"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblPAN" runat="server" Text="PAN" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtPAN" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="PAN"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblRRN" runat="server" Text="RRN" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtRRN" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="RRN"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblAuth" runat="server" Text="Auth Code" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtAuth" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="Auth"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblamount" runat="server" Text="Amount" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtamount" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="Auth"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblTerminal" runat="server" Text="Terminal Id" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtTerminal" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="Terminal"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblTrace" runat="server" Text="Trace No" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtTrace" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="Trace No"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblfe" runat="server" Text="FE_UTRNNO" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtfe" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="FE_UTRNNO"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblbo" runat="server" Text="BO_UTRNNO" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtbo" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="BO_UTRNNO"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblInputter" runat="server" Text="Inputter" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtInputter" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="Terminal"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblCreditAccount" runat="server" Text="Credit Account" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtCreditAccount" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="Terminal"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblTxnCode" runat="server" Text="TxnType Code" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtTxnCode" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="Terminal"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblInternnum" runat="server" Text="Internal refnum" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtInternrefnum" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="Terminal"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblExternnum" runat="server" Text="External refnum" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtExternrefnum" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="Terminal"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lbldebitacc" runat="server" Text="Debit Account" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtdebitacc" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="Debit Account"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblcreditref" runat="server" Text="Credit Reference" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtcreditref" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="Credit Reference"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lbldebitref" runat="server" Text="Debit Reference" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtdebitref" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="Debit Reference"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <%-- P2P--%>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblp2pref" runat="server" Text="Reference No" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtp2pref" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="Reference No"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblp2pacc" runat="server" Text="Account No" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtp2pacc" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="Account No"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblirtref" runat="server" Text="Reference" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtirtref" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="Reference"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblirtprocess" runat="server" Text="Processing Status" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtirtprocess" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="Processing Status"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblirtrcrdsts" runat="server" Text="Record Status" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtirtrcrdsts" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="Record Status"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                         <%-- PAYMENT GATEWAY--%>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblAuthorize" runat="server" Text="Authorize/Reference" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtAuthorize" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="Authorize"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblTerLoc" runat="server" Text="Terminal Location/Account" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtTerLoc" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="Terminal Location"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblMerName" runat="server" Text="Merchant Name" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtMerName" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="Merchant Name"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <%-- TELE BIRR--%>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblTeleRefe" runat="server" Text="Tele Reference" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtTeleRefe" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="Tele Reference"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblFTRefe" runat="server" Text="FT Reference" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtFTRefe" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="FT Reference"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblPhone" runat="server" Text="Phone Number" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtPhone" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="Phone Number"></asp:TextBox>
                                                            </td>
                                                        </tr>
														 <%--DSTV--%>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblbankds" runat="server" Text="Bank Reference No" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtbnkrefds" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="Bank Reference No"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblsmartds" runat="server" Text="Smart Card No" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtsmartds" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="Smart Card No"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                          <%-- WXPRX--%>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblrefwx" runat="server" Text="Reference No" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtrefwx" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="Reference No"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblaccwx" runat="server" Text="Account No" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtaccwx" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="Account No"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <%-- out rtgs--%>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblortgsref" runat="server" Text="Reference" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtortgsref" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="Reference"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblortgsdbtacc" runat="server" Text="Debit Account" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtortgsdbtacc" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="Debit Account"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblortgsdih_id" runat="server" Text="DIH_ID" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtortgsdih_id" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="DIH_ID"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblochqref" runat="server" Text="Reference" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtochqref" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="Reference"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblochqpayacc" runat="server" Text="Payer Account" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtochqpayacc" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="Payer Account"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblochqno" runat="server" Text="Cheque Number" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtochqno" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="Cheque Number"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblochqrecacc" runat="server" Text="Receiver Account" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtochqrecacc" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="Receiver Account"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblichqref" runat="server" Text="Reference" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtichqref" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="Reference"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblichqrecacc" runat="server" Text="Receiver Account" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtichqrecacc" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="Receiver Account"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblichqpayacc" runat="server" Text="Payer Account" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtichqpayacc" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="Payer Account"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblichqno" runat="server" Text="Cheque Number" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtichqno" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="Cheque Number"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lbltopref" runat="server" Text="Reference" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txttopref" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="Reference"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lbltopsendmob" runat="server" Text="Sender Mobile" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txttopsendmob" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="Sender Mobile"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lbltoprecmob" runat="server" Text="Receiver Mobile" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txttoprecmob" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="Receiver Mobile"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblReason" runat="server" Text="Reason" Visible="false" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:DropDownList ID="ddlReason" runat="server" AutoPostBack="true" AutoCompleteType="Disabled"
                                                                    Visible="false" onfocus="disableautocompletion(this.id);" CssClass="ddl" ToolTip="Reason">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblRemark" runat="server" Text="Remarks" Visible="false" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtRemarks" runat="server" AutoCompleteType="Disabled" Visible="false"
                                                                    onfocus="disableautocompletion(this.id);" CssClass="txt" ToolTip="Remarks" MaxLength="50"></asp:TextBox>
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
                                                <asp:Button ID="btnSaveInt" OnClick="btnSave_Click" runat="Server" Text="Search"
                                                    CssClass="bluebtn" BackColor="transparent" BorderStyle="None" BorderColor="transparent">
                                                </asp:Button>
                                                <asp:Button ID="btnCancelInt" OnClick="btnCancel_Click" runat="server" Text="Cancel"
                                                    CssClass="redbtnbig" BackColor="transparent" BorderStyle="None" BorderColor="transparent"
                                                    Height="26px" Width="80px"></asp:Button>
                                                <asp:Button ID="Btnexport" runat="Server" OnClick="Btnexport_Click" Text="Export" CssClass="bluebtn"
                                                                            BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr class="ContainerHeader">
                                <td align="center">
                                    <asp:Label ID="Lblsearch" CssClass="search" Font-Bold="true" Font-Size="Medium" ForeColor="Brown"
                                        Text="Search" runat="server"></asp:Label>
                                    <asp:TextBox ID="txtSearch" runat="server" CssClass="search" onkeyup="Search_Gridview(this)"></asp:TextBox><br />
                                </td>
                            </tr>                            
                            <tr>
                                <td align="center">                                     
                                    <div id="TerminalGrid" style="overflow: auto; position: relative; left: 2PX; width: 1000px;
                                                                height: 185px; text-align: left;">                                                                                                                              
                                                                <asp:GridView ID="grvTran" runat="server" CssClass="mGrid" 
                                                        CellPadding="4" ShowHeaderWhenEmpty="true" GridLines="Vertical" EmptyDataText="No records Found"
                                                          >
                                                         <Columns>
                                                                                                                                                                  
                                                        </Columns>
                                                        <HeaderStyle Wrap="false" />                                                       
                                                        <RowStyle CssClass="td" Wrap="true" />
                                                        <SortedAscendingCellStyle BackColor="#FAFAE7" />
                                                        <SortedAscendingHeaderStyle BackColor="#DAC09E" />
                                                        <SortedDescendingCellStyle BackColor="#E1DB9C" />
                                                        <SortedDescendingHeaderStyle BackColor="#C2A47B" />
                                                        <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" HorizontalAlign="left" VerticalAlign="Top" />
                                                    </asp:GridView>  
                                                            </div>                                  
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
            <%-- <div id="Div2" runat="server" style="position: absolute; top: 100px; left: 300px;
                width: 600px; height: 40px;" align="center">
                <table>
                    <tr>
                        <td align="center">
                            <asp:Label ID="lblMsg" runat="server" Text="" CssClass="lbl" Height="30px" Width="861px"
                                Font-Bold="True" Font-Size="13pt" ForeColor="Green"></asp:Label>
                        </td>
                    </tr>
                </table>
            </div>--%>
        </ContentTemplate>
           <Triggers>
           <asp:PostBackTrigger ControlID="Btnexport" />
            </Triggers>
    </asp:UpdatePanel>
</asp:Content>
