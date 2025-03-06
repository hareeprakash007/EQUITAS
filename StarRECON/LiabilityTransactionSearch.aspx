<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="LiabilityTransactionSearch.aspx.cs" Inherits="StarRECON.LiabilityTransactionSearch" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript" language="javascript">
        function pageLoad() {
            $("#<%= txtStartSettlementDate.ClientID %>").unbind();
            $("#<%= txtStartSettlementDate.ClientID %>").datepicker();
        }
        function BtnSearchfn() {
            // Ensure ddlReconType is selected (not the default "----Select----" option)
            var ddlReconType = $("#<%= ddlReconType.ClientID %>").val();
            if (ddlReconType == "0") {
                alert("Please select a valid Reconciliation Type.");
                return false;
            }

            // Check if at least one other field is filled or selected
            var txtStartSettlementDate = $("#<%= txtStartSettlementDate.ClientID %>").val();
            var txtRefNum = $("#<%= txtRefNum.ClientID %>").val();
            var txtAmt = $("#<%= txtAmt.ClientID %>").val();
            var ddlIsacq = $("#<%= ddlIsacq.ClientID %>").val();
            var txtSeqNo = $("#<%= txtTxnseqNo.ClientID %>").val();
            if (!txtStartSettlementDate && !txtRefNum && !txtAmt && !ddlIsacq && !txtSeqNo) {
                alert("Please fill or select at least one additional field.");
                return false;
            }

            // If all conditions are met, proceed with the search
            alert("Search criteria are valid. Proceeding with search...");
            return true;
        }
    </script>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">
                <tr align="center">
                    <td align="center">
                        <asp:Label ID="lblMsg" runat="server" Text="" CssClass="lblAlert" ForeColor="Green"></asp:Label>
                    </td>
                </tr>
            </table>
            <table class="ContainerWrapper" style="height: 100%;" cellpadding="2" cellspacing="0">
                <tr class="ContainerHeader">
                    <td align="center">
                        Search Liability Transaction
                    </td>
                </tr>
                <tr>
                    <td class="ContainerMargin">
                        <table class="Container" cellpadding="0" cellspacing="4" style="width: 100%; height: 100%;"
                            border="0">
                            <tr>
                                <td align="center">
                                    <table style="width: 100%; height: 90%;" border="0" cellpadding="0" cellspacing="0"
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
                                                <table border="0" cellpadding="3" cellspacing="10" align="center" width="100%">
                                                    <tbody>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblReconType" runat="server" Text="Recon Type" CssClass="lbl" />
                                                            </td>
                                                            <td>
                                                                <asp:DropDownList Style="padding: 3px;" ID="ddlReconType" runat="server" Width="160px"
                                                                    CssClass="ddl" ToolTip="Recon Type" AutoPostBack="True">
                                                                    <asp:ListItem Value="0" Text="----Select----"></asp:ListItem>
                                                                    <asp:ListItem Value="1" Text="N_RTGS"></asp:ListItem>
                                                                    <asp:ListItem Value="2" Text="N_NEFT"></asp:ListItem>
                                                                </asp:DropDownList>
                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                    * </font>
                                                            </td>
                                                            <td>
                                                                <asp:Label ID="lblStartSettlementDate" runat="server" ToolTip="Transaction Date"
                                                                    Text="Transaction Date" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox Style="padding: 3px;" ID="txtStartSettlementDate" AutoCompleteType="Disabled"
                                                                    onfocus="disableautocompletion(this.id);" runat="server" CssClass="txt" placeholder="Transaction Date"></asp:TextBox>
                                                                <%--<font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                    * </font>--%>
                                                            </td>
                                                            <td>
                                                                <asp:Label ID="lblRefnum" runat="server" ToolTip="REFNUM" Text="Transaction Reference Number"
                                                                    CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox Style="padding: 3px;" ID="txtRefNum" Width="170px" runat="server" CssClass="txt"
                                                                    AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);" ToolTip="REFNUM"
                                                                    MaxLength="30"></asp:TextBox><%--<font style="color: Red; font-weight: bold; font-size: 10px;
                                                                        font-family: Verdana;"> * </font>--%>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblAmt" runat="server" ToolTip="Amount" Text="Amount" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox Style="padding: 3px;" ID="txtAmt" runat="server" AutoCompleteType="Disabled"
                                                                    onfocus="disableautocompletion(this.id);" CssClass="txt" ToolTip="Amount" MaxLength="300"></asp:TextBox><%--<font
                                                                        style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;"> *
                                                                    </font>--%>
                                                            </td>
                                                            <%--    <td>
                                                                <asp:Label ID="lblCreditGL" runat="server" ToolTip="Credit GL" Text="Credit GL" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtCreditGL" runat="server" CssClass="txt" ToolTip="Credit GL" AutoCompleteType="Disabled"
                                                                    onfocus="disableautocompletion(this.id);"></asp:TextBox>
                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                    * </font>
                                                            </td>--%>
                                                            <td>
                                                                <asp:Label ID="lblIsacq" runat="server" ToolTip="Issuer/Acquirer" Text="Acquirer/Issuer"
                                                                    CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:DropDownList Style="padding: 3px;" ID="ddlIsacq" runat="server" Width="160px"
                                                                    CssClass="ddl" ToolTip="Acquirer/Issuer" AutoPostBack="True">
                                                                    <asp:ListItem Value="" Text="----Select----"></asp:ListItem>
                                                                    <asp:ListItem Value="A" Text="Acquirer"></asp:ListItem>
                                                                    <asp:ListItem Value="I" Text="Issuer"></asp:ListItem>
                                                                </asp:DropDownList>
                                                            </td>
                                                            <td>
                                                                <asp:Label ID="lblTxnSeqNo" runat="server" ToolTip="TXN Seq Number" Text="Transaction Sequence Number"
                                                                    CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox Style="padding: 3px;" ID="txtTxnseqNo" Width="170px" runat="server"
                                                                    AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);" CssClass="txt"
                                                                    ToolTip="Transaction Sequence Number" MaxLength="50"></asp:TextBox>
                                                            </td>
                                                        </tr>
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
                        </table>
                    </td>
                </tr>
                <tr style="height: 25px;">
                    <td colspan="8" valign="top">
                        <div style="left: 50px; position: relative; top: 1px; width: 90%;" align="center">
                            <asp:Button ID="btnSearch" runat="Server" Text="Search" CssClass="bluebtn" BackColor="Transparent"
                                BorderColor="Transparent" BorderStyle="None" OnClick="btnSearch_Click" OnClientClick="return BtnSearchfn();">
                            </asp:Button>
                            <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="redbtnbig" BackColor="transparent"
                                BorderStyle="None" BorderColor="transparent" Height="26px" Width="80px" OnClick="btnCancel_Click">
                            </asp:Button>
                        </div>
                    </td>
                </tr>
                <tr>
                </tr>
                <tr style="height: 25px;">
                    <td>
                        <asp:DropDownList ID="ddlDownloadRpt" runat="server" Width="120px" Height="25px"
                            CssClass="ddlDropDownSmall" ToolTip="Export Report ">
                        </asp:DropDownList>
                        <asp:Button ID="btnDownload" runat="Server" Text="Download " CssClass="bluebtn" BackColor="Transparent"
                            BorderColor="Transparent" BorderStyle="None" OnClick="btnDownload_Click"></asp:Button>
                    </td>
                </tr>
                <tr>
                </tr>
                <tr>
                    <td align="center">
                        <div id="div2" style="overflow-x: scroll; position: relative; left: 5px; width: 100%;
                            height: 300px; text-align: left;">
                            <asp:GridView ID="GridBRSearch" Style="margin: auto;" runat="server" AutoGenerateColumns="false"
                                CssClass="mGrid" CellPadding="4" ShowHeaderWhenEmpty="true" GridLines="Vertical"
                                EmptyDataText="No records Found">
                                <HeaderStyle Wrap="false" />
                                <Columns>
                                    <asp:BoundField DataField="TXN_UNIQUE_ID" SortExpression="TXN_UNIQUE_ID" HeaderText="TXN_UNIQUE_ID"
                                        NullDisplayText="-"></asp:BoundField>
                                    <asp:BoundField DataField="TXN_SEQ_NO" SortExpression="TXN_SEQ_NO" HeaderText="TXN_SEQ_NO"
                                        NullDisplayText="-"></asp:BoundField>
                                    <asp:BoundField DataField="REFNUM" SortExpression="REFNUM" HeaderText="REFNUM" NullDisplayText="-">
                                    </asp:BoundField>
                                    <asp:BoundField DataField="TRANSACTION_ID" SortExpression="TRANSACTION_ID" HeaderText="TRANSACTION_ID"
                                        NullDisplayText="-"></asp:BoundField>
                                    <asp:BoundField DataField="AMOUNT_SOURCE" SortExpression="AMOUNT_SOURCE" HeaderText="AMOUNT_SOURCE"
                                        NullDisplayText="-"></asp:BoundField>
                                    <asp:BoundField DataField="TXN_DATE" SortExpression="TXN_DATE" HeaderText="TXN_DATE"
                                        DataFormatString="{0:dd/MM/yyyy}" NullDisplayText="-"></asp:BoundField>
                                    <asp:BoundField DataField="ACQ_ISS_FLAG" SortExpression="ACQ_ISS_FLAG" HeaderText="ACQ_ISS_FLAG"
                                        NullDisplayText="-"></asp:BoundField>
                                    <asp:BoundField DataField="DEBITORACCOUNT" SortExpression="DEBITORACCOUNT" HeaderText="DEBITORACCOUNT"
                                        NullDisplayText="-"></asp:BoundField>
                                    <asp:BoundField DataField="CREDITORACCOUNT" SortExpression="CREDITORACCOUNT" HeaderText="CREDITORACCOUNT"
                                        NullDisplayText="-"></asp:BoundField>
                                    <asp:BoundField DataField="TYPE" SortExpression="TYPE" HeaderText="TYPE" NullDisplayText="-">
                                    </asp:BoundField>
                                    <asp:BoundField DataField="STATUS" SortExpression="STATUS" HeaderText="STATUS" NullDisplayText="-">
                                    </asp:BoundField>
                                    <asp:BoundField DataField="BATCH_NUMBER" SortExpression="BATCH_NUMBER" HeaderText="BATCH_NUMBER"
                                        NullDisplayText="-"></asp:BoundField>
                                </Columns>
                                <FooterStyle Font-Bold="True" ForeColor="Teal" BackColor="DarkGray"></FooterStyle>
                                <RowStyle CssClass="td" Wrap="true" />
                                <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" HorizontalAlign="left" VerticalAlign="Top" />
                            </asp:GridView>
                        </div>
                        <td colspan="3" align="center">
                        </td>
                    </td>
                </tr>
            </table>
            </td> </tr> </table>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnDownload"></asp:PostBackTrigger>
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
