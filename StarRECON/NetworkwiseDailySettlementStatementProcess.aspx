<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" 
    CodeBehind="NetworkwiseDailySettlementStatementProcess.aspx.cs" Inherits="StarRecon.NetworkwiseDailySettlementStatementProcess" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<script type="text/javascript" language="javascript">
    function pageLoad() {

        $("#<%= btnCalculate.ClientID %>").click(function (event) {
            var Msg = '';
            var Count = 1;
            if ($("#<%= txtTotalGrossUSDAmount.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Enter txt Total Gross USD Amount.' + '\n';
                Count++;
                return isNumeric("#<%= txtTotalGrossUSDAmount.ClientID %>", event);
            }
            if ($("#<%= txtTotalGrossBIRRAmount.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Enter txt Total Gross BIRR Amount.' + '\n';
                Count++;
                return isNumeric("#<%= txtTotalGrossBIRRAmount.ClientID %>", event);
            }
            if (Msg != '') {
                alert(Msg);
                return false;
            }
            else
                return true;
        });
        $("#<%= btnMap.ClientID %>").click(function (event) {
            var Msg = '';
            var Count = 1;
            if ($("#<%= txtTotalGrossUSDAmount.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Please Enter Gross USD Amount....!' + '\n';
                txtTotalGrossUSDAmount.Text = "0.00";
                Count++;
            }
            if ($("#<%= txtTotalGrossUSDAmount.ClientID %>").val() != true) {
                Msg = Msg + Count + '. Please Enter Valid Gross USD Amount....!' + '\n';
                return isNumeric("#<%= txtTotalGrossUSDAmount.ClientID %>", event);
                txtTotalGrossUSDAmount.Text = "0.00";
                Count++;
            }
            if ($("#<%= txtTotalGrossBIRRAmount.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Please Enter Gross BIRR Amount....!' + '\n';
                txtTotalGrossBIRRAmount.Text = "0.00";
                Count++;
            }
            if ($("#<%= txtTotalGrossBIRRAmount.ClientID %>").val() != true) {
                Msg = Msg + Count + '. Please Enter Valid Gross BIRR Amount....!' + '\n';
                return isNumeric("#<%= txtTotalGrossBIRRAmount.ClientID %>", event);
                txtTotalGrossBIRRAmount.Text = "0.00";
                Count++;
            }
            if (Msg != '') {
                alert(Msg);
                return false;
            }
            else
                return true;
        });
        $("#<%= txtTotalGrossUSDAmount.ClientID %>").click(function () {
            var Msg = '';
            var Count = 1;
            if ($("#<%= txtTotalGrossUSDAmount.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Please Enter Gross USD Amount....!' + '\n';
                Count++;
            }
            if ($("#<%= txtTotalGrossUSDAmount.ClientID %>").val() != true) {
                Msg = Msg + Count + '. Please Enter Valid Gross USD Amount....!' + '\n';
                return isNumeric("#<%= txtTotalGrossUSDAmount.ClientID %>", event);
                Count++;
            }
            if ($("#<%= txtTotalGrossUSDAmount.ClientID %>").val() < 0) {
                Msg = Msg + Count + '. Please Enter Valid Gross USD Amount....!' + '\n';
                Count++;
            }
            if (Msg != '') {
                alert(Msg);
                return false;
            }
            else
                return true;
        });
        $("#<%= txtTotalGrossBIRRAmount.ClientID %>").click(function () {
            var Msg = '';
            var Count = 1;
            if ($("#<%= txtTotalGrossBIRRAmount.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Please Enter Gross BIRR Amount....!' + '\n';
                Count++;
            }
            if ($("#<%= txtTotalGrossBIRRAmount.ClientID %>").val() != true) {
                Msg = Msg + Count + '. Please Enter valid Gross BIRR Amount....!' + '\n';
                return isNumeric("#<%= txtTotalGrossBIRRAmount.ClientID %>", event);
                Count++;
            }
            if ($("#<%= txtTotalGrossBIRRAmount.ClientID %>").val() < 0) {
                Msg = Msg + Count + '. Please Enter valid Gross BIRR Amount....!' + '\n';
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
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table style="height: 100%; width: 100%;">
                <tr>
                    <td style="height: 90%; width: 100%;">
                        <table class="ContainerWrapper" border="0px solid #000001;" cellpadding="2" cellspacing="0"
                            width="100%" height="500px">
                            <tr class="ContainerHeader">
                                <td align="center">
                                    Settlement Account Configuration
                                </td>
                            </tr>
                            <tr>
                                <td class="ContainerMargin">
                                    <table class="Container" style="background-color: #E1F5FC;" cellpadding="0" cellspacing="4" 
                                        width="100%" border="0">
                                        <tr>
                                            <td align="center">
                                                <div id="Div1" runat="server" style="position: relative; height: 400px; left: 0px;
                                                    overflow: auto; border: 1;">
                                                    <table style="width: 880px; height: 164px">
                                                        <tr>
                                                            <td>
                                                                <div style="position: relative; top: 5px; left: 5px; width: 70%" id="Div3" runat="server"
                                                                    align="left">
                                                                    <asp:Panel runat="server" ID="PnlCalculationforUSDConversionRate" GroupingText="Calculation for USD Conversion Rate"
                                                                        BackColor=" #EDEDED" Style="margin-right: 12px" Width="805px">
                                                                        <table align="center" style="width: 80%">
                                                                            <tr>
                                                                                <td>
                                                                                    <table align="center" width="50%">
                                                                                        <tr>
                                                                                            <td align="left">
                                                                                                <table id="tblLblTxt" border="0" align="center" style="width: 70%">
                                                                                                    <tr style="background-color: #2F90AF;">
                                                                                                        <td style="width: 6%">
                                                                                                            <div style="width: 195px; height: 20px;">
                                                                                                                <center>
                                                                                                                    <asp:Label ID="lblTotalGrossUSDAmount" ForeColor="ActiveCaptionText" runat="server"
                                                                                                                        Text="Total Gross USD Amount" CssClass="lbl" Font-Bold="True"></asp:Label>
                                                                                                                </center>
                                                                                                            </div>
                                                                                                        </td>
                                                                                                        <td style="background-color: #2F90AF;">
                                                                                                            <center>
                                                                                                                <asp:Label ID="lblTotalGrossBIRRAmount" ForeColor="ActiveCaptionText" runat="server"
                                                                                                                    Text="Total Gross BIRR Amount" CssClass="lbl" Font-Bold="True"></asp:Label>
                                                                                                            </center>
                                                                                                        </td>
                                                                                                        <td style="background-color: #2F90AF;">
                                                                                                            <center>
                                                                                                                <asp:Label ID="lblUSDConversionRate" ForeColor="ActiveCaptionText" runat="server"
                                                                                                                    Text="USD Conversion Rate" CssClass="lbl" Font-Bold="True"></asp:Label>
                                                                                                            </center>
                                                                                                        </td>
                                                                                                        <td style="background-color: #2F90AF;">
                                                                                                            <center>
                                                                                                                <asp:Label ID="lblNettBIRRAmount" ForeColor="ActiveCaptionText" runat="server" Text="Nett. BIRR Amount"
                                                                                                                    CssClass="lbl" Font-Bold="True"></asp:Label>
                                                                                                            </center>
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                    <tr style="height: 80%">
                                                                                                        <td style="width: 2%">
                                                                                                            <asp:TextBox ID="txtTotalGrossUSDAmount" runat="server" ToolTip="Total Gross USD Amount"
                                                                                                                Width="188px" OnTextChanged="txtTotalGrossUSDAmount_TextChanged" AutoPostBack="true"></asp:TextBox>
                                                                                                        </td>
                                                                                                        <td style="width: 20%">
                                                                                                            <asp:TextBox ID="txtTotalGrossBIRRAmount" runat="server" ToolTip="Total Gross BIRR Amount"
                                                                                                                Width="180px" OnTextChanged="txtTotalGrossBIRRAmount_TextChanged" AutoPostBack="true"></asp:TextBox>
                                                                                                        </td>
                                                                                                        <td style="width: 20%">
                                                                                                            <asp:TextBox ID="txtUSDConversionRate" runat="server" ToolTip="USD Conversion Rate"
                                                                                                                Width="100px" OnTextChanged="txtUSDConversionRate_TextChanged"></asp:TextBox>
                                                                                                        </td>
                                                                                                        <td style="width: 20%">
                                                                                                            <asp:TextBox ID="txtNettBIRRAmount" runat="server" ToolTip="Nett BIRR Amount" Width="180px"></asp:TextBox>
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                </table>
                                                                                            </td>
                                                                                        </tr>
                                                                                    </table>
                                                                                </td>
                                                                                <td>
                                                                                    <table>
                                                                                        <tr>
                                                                                            <td>
                                                                                                <asp:Button ID="btnCalculate" runat="server" CssClass="bluebtn135" Text="Calculate"
                                                                                                    BackColor="Transparent" BorderStyle="None" BorderColor="Transparent" OnClick="btnCalculate_Click"
                                                                                                    Font-Size="12px" Font-Bold="true" />
                                                                                            </td>
                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td>
                                                                                                <asp:Button ID="btnNetworkOption" runat="server" CssClass="bluebtn135" Text="Network Option"
                                                                                                    BackColor="Transparent" BorderStyle="None" BorderColor="Transparent" OnClick="btnNetworkOption_Click"
                                                                                                    Font-Size="12px" Font-Bold="true" />
                                                                                            </td>
                                                                                        </tr>
                                                                                    </table>
                                                                                </td>
                                                                            </tr>
                                                                        </table>
                                                                    </asp:Panel>
                                                                </div>

                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <div style="position: relative; left: 5px; width: 72%;" id="Div4" runat="server"
                                                                    align="left">
                                                                    <asp:Panel runat="server" ID="PTxnDescription" GroupingText="Description" BackColor=" #EDEDED"
                                                                        Width="0px">
                                                                        <table align="center" style="width: 70%">
                                                                            <tr>
                                                                                <td>
                                                                                    <table align="center" width="70%">
                                                                                        <tr>
                                                                                            <td align="left">
                                                                                                <table width="70%" align="center">
                                                                                                    <tr>
                                                                                                        <td style="width: 15%; background-color: #2F90AF;" height="18px">
                                                                                                            <center>
                                                                                                                <asp:Label ID="lblDescription" ForeColor="ActiveCaptionText" runat="server" Text="Description"
                                                                                                                    CssClass="lbl" Font-Bold="True"></asp:Label>
                                                                                                            </center>
                                                                                                        </td>
                                                                                                        <td style="background-color: #2F90AF;">
                                                                                                            <center>
                                                                                                                <asp:Label ID="lblAccountNo" ForeColor="ActiveCaptionText" runat="server" Text="Account No"
                                                                                                                    CssClass="lbl" Font-Bold="True"></asp:Label>
                                                                                                            </center>
                                                                                                        </td>
                                                                                                        <td style="width: 5%; background-color: #2F90AF;">
                                                                                                            <center>
                                                                                                                <asp:Label ID="lblCode" ForeColor="ActiveCaptionText" runat="server" Text="Code"
                                                                                                                    CssClass="lbl" Font-Bold="True"></asp:Label>
                                                                                                            </center>
                                                                                                        </td>
                                                                                                        <td style="width: 5%; background-color: #2F90AF;">
                                                                                                            <center>
                                                                                                                <asp:Label ID="lblCount" ForeColor="ActiveCaptionText" runat="server" Text="Count"
                                                                                                                    CssClass="lbl" Font-Bold="True"></asp:Label>
                                                                                                            </center>
                                                                                                        </td>
                                                                                                        <td style="background-color: #2F90AF;">
                                                                                                            <center>
                                                                                                                <asp:Label ID="lblDebit" ForeColor="ActiveCaptionText" runat="server" Text="Debit"
                                                                                                                    CssClass="lbl" Font-Bold="True"></asp:Label>
                                                                                                            </center>
                                                                                                        </td>
                                                                                                        <td style="background-color: #2F90AF;">
                                                                                                            <center>
                                                                                                                <asp:Label ID="lblDebitCurrency" ForeColor="ActiveCaptionText" runat="server" Text="Currency"
                                                                                                                    CssClass="lbl" Font-Bold="True"></asp:Label>
                                                                                                            </center>
                                                                                                        </td>
                                                                                                        <td style="background-color: #2F90AF;">
                                                                                                            <center>
                                                                                                                <asp:Label ID="lblCredit" ForeColor="ActiveCaptionText" runat="server" Text="Credit"
                                                                                                                    CssClass="lbl" Font-Bold="True"></asp:Label>
                                                                                                            </center>
                                                                                                        </td>
                                                                                                        <td style="background-color: #2F90AF;">
                                                                                                            <center>
                                                                                                                <asp:Label ID="lblCreditCurrency" ForeColor="ActiveCaptionText" runat="server" Text="Currency"
                                                                                                                    CssClass="lbl" Font-Bold="True"></asp:Label>
                                                                                                            </center>
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                    <tr align="left">
                                                                                                        <td style="width: 35%">
                                                                                                            <asp:Label ID="lblDescriptText" runat="server" Width="120px" Text="XXXXXXXXXXXXXXXXX"
                                                                                                                Font-Bold="true"></asp:Label>
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <asp:TextBox ID="txtAccountNo" runat="server" ToolTip="Account No" Width="120px"></asp:TextBox>
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <asp:TextBox ID="txtCode" runat="server" ToolTip="Code" Width="40px"></asp:TextBox>
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <asp:TextBox ID="txtCount" runat="server" ToolTip="Count" Width="40px"></asp:TextBox>
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <asp:TextBox ID="txtDebit" runat="server" ToolTip="Debit" Width="100px"></asp:TextBox>
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <div style="z-index: 0;">
                                                                                                                <center>
                                                                                                                    <asp:DropDownList ID="ddlDebitCurrency" runat="server" ToolTip="Debit Currency" CssClass="ddl"
                                                                                                                        Width="70px">
                                                                                                                        <asp:ListItem Text="BIRR"></asp:ListItem>
                                                                                                                        <asp:ListItem Text="USD"></asp:ListItem>
                                                                                                                    </asp:DropDownList>
                                                                                                                </center>
                                                                                                            </div>
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <asp:TextBox ID="txtCredit" runat="server" ToolTip="Credit" Width="100px"></asp:TextBox>
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <div style="z-index: 0;">
                                                                                                                <center>
                                                                                                                    <asp:DropDownList ID="ddlCreditCurrency" runat="server" ToolTip="Credit Currency"
                                                                                                                        Width="70px" CssClass="ddl">
                                                                                                                        <asp:ListItem Text="BIRR"></asp:ListItem>
                                                                                                                        <asp:ListItem Text="USD"></asp:ListItem>
                                                                                                                    </asp:DropDownList>
                                                                                                                </center>
                                                                                                            </div>
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                </table>
                                                                                            </td>
                                                                                        </tr>
                                                                                    </table>
                                                                                </td>
                                                                                <td>
                                                                                    <table>
                                                                                        <tr>
                                                                                            <td>
                                                                                                <asp:Button ID="btnMap" runat="server" CssClass="bluebtn90" Text="Map" BackColor="Transparent"
                                                                                                    BorderStyle="None" BorderColor="Transparent" OnClick="btnMap_Click" Font-Size="12px"
                                                                                                    Font-Bold="true" />
                                                                                            </td>
                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td>
                                                                                                <asp:Button ID="btnSettlementCancel" runat="server" CssClass="bluebtn90" Text="Cancel"
                                                                                                    BackColor="Transparent" BorderStyle="None" BorderColor="Transparent" OnClick="btnSettlementCancel_Click"
                                                                                                    Font-Size="12px" Font-Bold="true" />
                                                                                            </td>
                                                                                        </tr>
                                                                                    </table>
                                                                                </td>
                                                                            </tr>
                                                                        </table>
                                                                    </asp:Panel>
                                                                </div>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <div id="div2" style="overflow: auto; width: 850px; position: relative; height: 180px;
                                                                    text-align: left; border: 1px solid #2F90AF;" runat="server">
                                                                    <asp:GridView ID="grvNetworkWiseSettlement" runat="server" AutoGenerateColumns="false"
                                                                        CellPadding="4" CssClass="mGrid" GridLines="Vertical" Width="810px"
                                                                        OnSelectedIndexChanged="grvNetworkWiseSettlement_SelectedIndexChanged">
                                                                        <Columns>
                                                                            <asp:TemplateField HeaderText="Select">
                                                                                <ItemTemplate>
                                                                                    <asp:RadioButton ID="chkSelect" runat="server" AutoPostBack="true" OnCheckedChanged="chkSelect_Checked" />
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:BoundField DataField="SETTLEMENT_DATE" DataFormatString="{0:dd/MM/yy}" HeaderText="SETTLEMENT DATE"
                                                                                SortExpression="SETTLEMENT_DATE">
                                                                                <ControlStyle Font-Bold="False" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="SETTLEMENT_ENTRY_DATE" DataFormatString="{0:dd/MM/yy}"
                                                                                HeaderText="SETTLEMENT ENTRY DATE" SortExpression="SETTLEMENT_ENTRY_DATE" Visible="false">
                                                                                <ItemStyle Width="80px" />
                                                                                <ControlStyle Font-Bold="False" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="NETWORK_NAME" HeaderText="NETWORK NAME" SortExpression="NETWORK_NAME">
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="DESCRIPTION" HeaderText="SETTLMENT ACC DESCRIPTION" SortExpression="ACCOUNT NAME">
                                                                                <ItemStyle Width="250px" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="BRANCH_CODE" HeaderText="BRANCH CODE" SortExpression="BRANCH_CODE">
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="SETTLE_ACCNO" HeaderText="ACCOUNT NO" SortExpression="SETTLE_ACCNO">
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="COUNT" HeaderText="COUNT" SortExpression="COUNT"></asp:BoundField>
                                                                            <asp:BoundField DataField="DEBIT" HeaderText="DEBIT" SortExpression="DEBIT"></asp:BoundField>
                                                                            <asp:BoundField DataField="DEBIT_CURRENCY" HeaderText="DR-CURRENCY" SortExpression="DEBIT_CURRENCY">
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="CREDIT" HeaderText="CREDIT" SortExpression="CREDIT"></asp:BoundField>
                                                                            <asp:BoundField DataField="CREDIT_CURRENCY" HeaderText="CR-CURRENCY" SortExpression="CREDIT_CURRENCY">
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="GROSS_USD_AMOUNT" HeaderText="GROSS USD AMOUNT" SortExpression="GROSS_USD_AMOUNT">
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="GROSS_BIRR_AMOUNT" HeaderText="GROSS BIRR AMOUNT" SortExpression="GROSS_BIRR_AMOUNT">
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="USD_COVERSION_RATE" HeaderText="USD CONVERTER RATE" SortExpression="USD_COVERSION_RATE">
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="ENTRY_USERNAME" HeaderText="USER" SortExpression="ENTRY_USERNAME">
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="ENTRY_USERIP" HeaderText="USER IP" SortExpression="ENTRY_USERIP">
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="DEVICE_TYPE" HeaderText="DEVICE" SortExpression="DEVICE_TYPE">
                                                                            </asp:BoundField>
                                                                        </Columns>
                                                                        <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                        <RowStyle CssClass="td" Wrap="true" />
                                                                        <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" />
                                                                    </asp:GridView>
                                                                </div>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </div>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
