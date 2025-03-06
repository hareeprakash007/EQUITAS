<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="CashTallyingProcess.aspx.cs" Inherits="StarRecon.CashTallyingProcess" %>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" language="javascript">
        function pageLoad() {
            $("#<%= txtTransactioDate.ClientID %>").unbind();
            $("#<%= txtTransactioDate.ClientID %>").datepicker();
            $("#<%= txtStartDate.ClientID %>").unbind();
            $("#<%= txtStartDate.ClientID %>").datepicker();
            $("#<%= txtEndDate.ClientID %>").unbind();
            $("#<%= txtEndDate.ClientID %>").datepicker();

            $("#<%= txtTransactioDate.ClientID %>").keypress(function (event) { event.preventDefault(); });
            $("#<%= txtStartDate.ClientID %>").keypress(function (event) { event.preventDefault(); });
            $("#<%= txtEndDate.ClientID %>").keypress(function (event) { event.preventDefault(); });

            $("#<%= txtProcessFromDate.ClientID %>").unbind();
            $("#<%= txtProcessFromDate.ClientID %>").datepicker();
            $("#<%= txtProcessFromDate.ClientID %>").keypress(function (event) { event.preventDefault(); });
            $("#<%= txtProcessToDate.ClientID %>").unbind();
            $("#<%= txtProcessToDate.ClientID %>").datepicker();
            $("#<%= txtProcessToDate.ClientID %>").keypress(function (event) { event.preventDefault(); });

            $("#<%= btnProcess.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;

                if ($("#<%= txtProcessFromDate.ClientID %>").val() == "" || $("#<%= txtProcessToDate.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please select the process date.' + '\n';
                    Count++;
                }
                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                    return true;
            });

          


            $("#<%= btnFilter.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= txtTransactioDate.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please select the Start date.' + '\n';
                    Count++;
                }
                if ($("#<%= ddlTxtStatusTerminalID.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '.Please select the txnstatus terminalid.' + '\n';
                    Count++;
                }
                if ($("#<%= txtPan.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please the pan no.' + '\n';
                    Count++;
                }
                if ($("#<%= txtRefNum.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please enter the reference no.' + '\n';
                    Count++;
                }
                if ($("#<%= txnAmount.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please enter the amount.' + '\n';
                    Count++;
                }
                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                    return true;
            });

            $("#<%=chkAllTerminal.ClientID%>").click(function () {
                if ($(this).is(":checked")) {
                    $("#<%=cblTerminalID.ClientID%> input[type=checkbox]").attr("checked", "checked");
                }
                else {
                    $("#<%=cblTerminalID.ClientID%> input[type=checkbox]").removeAttr("checked");
                }
            });

            $("#<%=CblCheckallTerminal.ClientID%>").click(function () {
                if ($(this).is(":checked")) {
                    $("#<%=cblTerminalID2.ClientID%> input[type=checkbox]").attr("checked", "checked");
                }
                else {
                    $("#<%=cblTerminalID2.ClientID%> input[type=checkbox]").removeAttr("checked");
                }
            });
        }
        
    </script>
    <asp:UpdatePanel ID="UpdatePanelCTP" runat="server">
        <ContentTemplate>
            <table border="0" cellpadding="0" cellspacing="0" align="center" width="100%">
                <tr>
                    <td align="center">
                        <asp:Label ID="lblMsg" runat="server" CssClass="lbl" Font-Bold="True" Font-Size="13pt"
                            ForeColor="Green"></asp:Label>
                    </td>
                </tr>
            </table>
            <center>
                <table style="height: 45%; width: 95%;" border="0">
                    <tr>
                        <td style="width: 95%;" align="center">
                            <ajaxToolkit:TabContainer ID="ajaxTabContainer" AutoPostBack="True" CssClass="fancy fancy-blue"
                                runat="server" OnActiveTabChanged="ajaxTabContainer_ActiveTabChanged">
                                <ajaxToolkit:TabPanel ID="AjaxTabCashTallyProcess" runat="server" TabIndex="0">
                                    <HeaderTemplate>
                                        Cashtallying Process
                                    </HeaderTemplate>
                                    <ContentTemplate>
                                        <asp:Panel ID="Panel1" Height="400px" runat="server">
                                            <table cellpadding="0" cellspacing="0" border="0">
                                                <tr>
                                                    <td align="center">
                                                        <table width="60%" border="0" cellpadding="0" cellspacing="0" align="center" bgcolor="#FFFFFF">
                                                            <tr>
                                                                <td>
                                                                    <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                                </td>
                                                                <td width="100%" background="Images/cureve_03.jpg" align="left">
                                                                    <div class="subTitle">
                                                                        Cashtallying Process</div>
                                                                </td>
                                                                <td>
                                                                    <img src="Images/cureve_05.jpg" width="14" height="25" alt="">
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td height="100%" background="Images/cureve_06.jpg" valign="top">
                                                                    <img src="Images/cureve_06.jpg" width="10" alt="">
                                                                </td>
                                                                <td align="center" valign="middle">
                                                                    <div style="position: relative;" id="Div1" runat="server" align="center">
                                                                        <table border="0" cellpadding="0" cellspacing="3" width="100%">
                                                                            <tbody>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="Label7" runat="server" ToolTip="From Date" Width="90px" Text="From Date"
                                                                                            CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtProcessFromDate" AutoCompleteType="Disabled" runat="server" CssClass="txt"
                                                                                            ToolTip="Start Date"></asp:TextBox>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="Label6" runat="server" ToolTip="To Date" Width="90px" Text="To Date"
                                                                                            CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtProcessToDate" AutoCompleteType="Disabled" runat="server" CssClass="txt"
                                                                                            ToolTip="Start Date"></asp:TextBox>
                                                                                    </td>
                                                                                </tr>
                                                                            </tbody>
                                                                        </table>
                                                                    </div>
                                                                </td>
                                                                <td background="Images/cureve_08.jpg">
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
                                                <tr>
                                                    <td align="center">
                                                        <table width="40%" border="0" cellpadding="0" cellspacing="0" align="center" bgcolor="#FFFFFF">
                                                            <tr>
                                                                <td>
                                                                    <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                                </td>
                                                                <td width="100%" background="Images/cureve_03.jpg" align="left">
                                                                    <div class="subTitle">
                                                                        ATM ID List
                                                                        <asp:CheckBox ID="chkAllTerminal" Enabled="true" Text=" Select All/UnSelect All"
                                                                            runat="server" Style="font-size: 11px; color: #2F90AF; font-family: Verdana;
                                                                            font-weight: bold" />
                                                                    </div>
                                                                </td>
                                                                <td>
                                                                    <img src="Images/cureve_05.jpg" width="14" height="25" alt="">
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td height="100%" background="Images/cureve_06.jpg" valign="top">
                                                                    <img src="Images/cureve_06.jpg" width="10" alt="">
                                                                </td>
                                                                <td align="center" valign="middle">
                                                                    <div style="position: relative;" id="Div3" runat="server" align="center">
                                                                        <table border="0" cellpadding="0" cellspacing="3">
                                                                            <tbody>
                                                                                <tr>
                                                                                    <td align="center" valign="middle">
                                                                                        <div id="Div11" runat="server" style="position: relative; height: 150px; left: 0px;
                                                                                            overflow: auto; border: 1; width: 800px;">
                                                                                            <asp:CheckBoxList ID="cblTerminalID" runat="server" CssClass="cbl" RepeatColumns="10"
                                                                                                CellPadding="5" CellSpacing="1">
                                                                                            </asp:CheckBoxList>
                                                                                        </div>
                                                                                    </td>
                                                                                </tr>
                                                                            </tbody>
                                                                        </table>
                                                                    </div>
                                                                </td>
                                                                <td background="Images/cureve_08.jpg">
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
                                                <tr>
                                                    <td align="center">
                                                        <table width="10%" border="0" cellpadding="0" cellspacing="0" align="center" bgcolor="#FFFFFF">
                                                            <tr>
                                                                <td align="center" valign="middle">
                                                                    <div style="position: relative;" id="Div7" runat="server" align="left">
                                                                        <td>
                                                                            <asp:Button ID="btnProcess" OnClick="btnProcess_Click" runat="server" Text="Process"
                                                                                CssClass="bluebtn" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                                            </asp:Button>
                                                                        </td>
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
                                <ajaxToolkit:TabPanel ID="AjaxTabCashTallyStatus" runat="server" TabIndex="1">
                                    <HeaderTemplate>
                                        Cashtallying Status
                                    </HeaderTemplate>
                                    <ContentTemplate>
                                        <asp:Panel ID="Panel2" Height="440px" runat="server">
                                            <table cellpadding="0" cellspacing="0" border="0">
                                                <tbody>
                                                    <tr>
                                                        <td align="center">
                                                            <table width="30%" border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
                                                                <tr>
                                                                    <td>
                                                                        <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                                    </td>
                                                                    <td width="100%" background="Images/cureve_03.jpg" align="left">
                                                                        <div class="subTitle">
                                                                            Date Filter</div>
                                                                    </td>
                                                                    <td>
                                                                        <img src="Images/cureve_05.jpg" width="14" height="25" alt="">
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td height="100%" background="Images/cureve_06.jpg" valign="top">
                                                                        <img src="Images/cureve_06.jpg" width="10" alt="">
                                                                    </td>
                                                                    <td align="center" valign="middle">
                                                                        <div style="position: relative;" id="Div2" runat="server" align="center">
                                                                            <table border="0" cellpadding="0" cellspacing="3">
                                                                                <tbody>
                                                                                    <tr>
                                                                                        <td>
                                                                                            <asp:Label ID="lblStartDate" runat="server" ToolTip="Start Date" Text="From Date"
                                                                                                CssClass="lbl" Width="65px"></asp:Label>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="txtStartDate" AutoCompleteType="Disabled" runat="server" CssClass="txt"
                                                                                                ToolTip="Start Date" Width="120px"></asp:TextBox>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td>
                                                                                            <asp:Label ID="Label8" runat="server" ToolTip="To Date" Text="To Date" CssClass="lbl"
                                                                                                Width="65px"></asp:Label>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="txtEndDate" AutoCompleteType="Disabled" runat="server" CssClass="txt"
                                                                                                ToolTip="To Date" Width="120px"></asp:TextBox>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td>
                                                                                            <asp:Label ID="Label9" runat="server" ToolTip="Status" Text="Status" CssClass="lbl"
                                                                                                Width="65px"></asp:Label>
                                                                                        </td>
                                                                                        <td align="left">
                                                                                            <asp:CheckBoxList ID="cblShortExcess" runat="server" CssClass="cbl" RepeatColumns="3"
                                                                                                RepeatDirection="Horizontal" CellPadding="5" CellSpacing="1" Width="150px">
                                                                                                <asp:ListItem>Tallied</asp:ListItem>
                                                                                                <asp:ListItem>Excess</asp:ListItem>
                                                                                                <asp:ListItem>Short</asp:ListItem>
                                                                                            </asp:CheckBoxList>
                                                                                        </td>
                                                                                    </tr>
                                                                                </tbody>
                                                                            </table>
                                                                        </div>
                                                                    </td>
                                                                    <td background="Images/cureve_08.jpg">
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td>
                                                                        <img src="Images/cureve_11.jpg" width="10" height="15" alt="">
                                                                    </td>
                                                                    <td background="Images/cureve_12.jpg">
                                                                        <img src="Images/cureve_12.jpg" width="1" height="15" alt="">
                                                                    </td>
                                                                    <td>
                                                                        <img src="Images/cureve_14.jpg" width="14" height="15" alt="">
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td align="center">
                                                            <table width="50%" border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
                                                                <tr>
                                                                    <td>
                                                                        <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                                    </td>
                                                                    <td width="100%" background="Images/cureve_03.jpg" align="left">
                                                                        <div class="subTitle">
                                                                            ATM ID List
                                                                            <asp:CheckBox ID="CblCheckallTerminal" Enabled="true" Text=" Select All/UnSelect All"
                                                                                runat="server" Style="font-size: 11px; color: #2F90AF; font-family: Verdana;
                                                                                font-weight: bold" />
                                                                        </div>
                                                                    </td>
                                                                    <td>
                                                                        <img src="Images/cureve_05.jpg" width="14" height="25" alt="">
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td height="100%" background="Images/cureve_06.jpg" valign="top">
                                                                        <img src="Images/cureve_06.jpg" width="10" alt="">
                                                                    </td>
                                                                    <td align="center" valign="middle">
                                                                        <div style="position: relative;" id="Div6" runat="server" align="center">
                                                                            <table border="0" cellpadding="0" cellspacing="3">
                                                                                <tbody>
                                                                                    <tr>
                                                                                        <td align="center" valign="middle">
                                                                                            <div id="Div8" runat="server" style="position: relative; height: 100px; left: 0px;
                                                                                                overflow: auto; border: 1; width: 800px;">
                                                                                                <asp:CheckBoxList ID="cblTerminalID2" runat="server" CssClass="cbl" RepeatColumns="10"
                                                                                                    RepeatDirection="Vertical" CellPadding="5" CellSpacing="1">
                                                                                                </asp:CheckBoxList>
                                                                                            </div>
                                                                                        </td>
                                                                                    </tr>
                                                                                </tbody>
                                                                            </table>
                                                                        </div>
                                                                    </td>
                                                                    <td background="Images/cureve_08.jpg">
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td>
                                                                        <img src="Images/cureve_11.jpg" width="10" height="15" alt="">
                                                                    </td>
                                                                    <td background="Images/cureve_12.jpg">
                                                                        <img src="Images/cureve_12.jpg" width="1" height="15" alt="">
                                                                    </td>
                                                                    <td>
                                                                        <img src="Images/cureve_14.jpg" width="14" height="15" alt="">
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td colspan="2" align="center">
                                                            <asp:Button ID="btnShow" OnClick="btnShow_Click" runat="server" Text="Show" CssClass="bluebtn"
                                                                BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td align="center" style="border: 0px solid red;">
                                                            <div id="divFinGrid" style="overflow: auto; position: relative; width: 940px; height: 150px;
                                                                text-align: left;">
                                                                <asp:GridView ID="grvShortExcess" runat="server" AutoGenerateColumns="false" CellPadding="4"  EmptyDataText="No Records Found"
                                                                    CssClass="mGrid" GridLines="Vertical" Visible="true" Width="930px" OnSelectedIndexChanging="grvShortExcess_SelectedIndexChanged">
                                                                    <Columns>
                                                                        <asp:BoundField DataField="TERMINAL_ID" HeaderText="ATM ID" SortExpression="TERMINAL_ID">
                                                                            <ItemStyle Wrap="true" />
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="PROCESS_DATE" HeaderText="PROCESS DATE" SortExpression="PROCESS_DATE">
                                                                            <ItemStyle Wrap="true" />
                                                                        </asp:BoundField>
                                                                          <asp:BoundField DataField="FROM_DATE" HeaderText="LAST LOAD DATE" SortExpression="FROM_DATE">
                                                                            <ItemStyle Wrap="true" />
                                                                        </asp:BoundField>
                                                                          <asp:BoundField DataField="TO_DATE" HeaderText="FRESH LOAD DATE" SortExpression="TO_DATE">
                                                                            <ItemStyle Wrap="true" />
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="O_BALANCE" HeaderText="OPENING BALANCE" SortExpression="O_BALANCE">
                                                                            <ItemStyle Wrap="true" />
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="CASH_LOAD" HeaderText="CASH LOAD" SortExpression="CASH_LOAD">
                                                                            <ItemStyle Wrap="true" />
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="SUCCESS_TXN_AMT" HeaderText="SUCCESS TXN BALANCE" SortExpression="SUCCESS_TXN_AMT">
                                                                            <ItemStyle Wrap="true" />
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="SUCCESS_TXN_CNT" HeaderText="SUCCESS CNT" DataFormatString="{0:F0}"
                                                                            SortExpression="SUCCESS_CNT">
                                                                            <ItemStyle Wrap="true" />
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="SUSPECT_TXN_AMT" HeaderText="SUSPECT BALANCE" SortExpression="SUSPECT_TXN_AMT">
                                                                            <ItemStyle Wrap="true" />
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="SUSPECT_TXN_CNT" HeaderText="SUSPECT CNT" DataFormatString="{0:F0}"
                                                                            SortExpression="SUSPECT_CNT">
                                                                            <ItemStyle Wrap="true" />
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="C_BALANCE" HeaderText="CLOSING BALANCE" SortExpression="C_BALANCE">
                                                                            <ItemStyle Wrap="true" />
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="GL_BALANCE" HeaderText="GL BALANCE" SortExpression="GL_BALANCE">
                                                                            <ItemStyle Wrap="true" />
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="SHORT_EXCESS" HeaderText="SHORT EXCESS" SortExpression="SHORT_EXCESS">
                                                                            <ItemStyle Wrap="true" />
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="STATUS" HeaderText="STATUS" SortExpression="STATUS">
                                                                            <ItemStyle Wrap="true" />
                                                                        </asp:BoundField>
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
                                        </asp:Panel>
                                    </ContentTemplate>
                                </ajaxToolkit:TabPanel>
                                <ajaxToolkit:TabPanel ID="AjaxTabCashTallySuspected" runat="server" TabIndex="2" Visible=false>
                                    <HeaderTemplate>
                                        Suspected Transaction
                                    </HeaderTemplate>
                                    <ContentTemplate>
                                        <asp:Panel ID="PnlFileField" Height="440px" runat="server">
                                            <table cellpadding="0" cellspacing="0" border="0">
                                                <tr>
                                                    <td align="center">
                                                        <table width="50%" border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
                                                            <tr>
                                                                <td>
                                                                    <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                                </td>
                                                                <td width="100%" background="Images/cureve_03.jpg" align="left">
                                                                    <div class="subTitle">
                                                                        Suspected Transaction</div>
                                                                </td>
                                                                <td>
                                                                    <img src="Images/cureve_05.jpg" width="14" height="25" alt="">
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td height="100%" background="Images/cureve_06.jpg" valign="top">
                                                                    <img src="Images/cureve_06.jpg" width="10" alt="">
                                                                </td>
                                                                <td align="center" valign="middle">
                                                                    <div style="position: relative;" id="Div4" runat="server" align="center">
                                                                        <table>
                                                                            <tbody>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="Label1" runat="server" ToolTip="Transaction Date" Text="Txn Date"
                                                                                            CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtTransactioDate" AutoCompleteType="Disabled" runat="server" CssClass="txt"
                                                                                            ToolTip="Txn Date" Width="120px"></asp:TextBox>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="Label2" runat="server" ToolTip="ATM ID" Text="ATM ID" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlTxtStatusTerminalID" Width="120px" runat="server" ToolTip="ATM ID"
                                                                                            CssClass="ddl">
                                                                                        </asp:DropDownList>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="Label3" runat="server" ToolTip="PAN" Text="PAN" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtPan" runat="server" AutoCompleteType="Disabled" CssClass="txt"
                                                                                            ToolTip="PAN" Width="120px"></asp:TextBox>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="Label4" runat="server" ToolTip="Ref No." Text="Ref No." CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtRefNum" runat="server" AutoCompleteType="Disabled" CssClass="txt"
                                                                                            ToolTip="Ref No." Width="120px"></asp:TextBox>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="Label5" runat="server" ToolTip="Amount" Text="Amount" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txnAmount" runat="server" AutoCompleteType="Disabled" CssClass="txt"
                                                                                            ToolTip="Amount" Width="120px"></asp:TextBox>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Button ID="btnFilter" runat="Server" Text="Filter" CssClass="bluebtn" BackColor="transparent"
                                                                                            OnClick="btnFilter_Click" BorderStyle="None" BorderColor="transparent"></asp:Button>
                                                                                    </td>
                                                                                </tr>
                                                                            </tbody>
                                                                        </table>
                                                                    </div>
                                                                </td>
                                                                <td background="Images/cureve_08.jpg">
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
                                                <tr>
                                                    <td align="center">
                                                        <div id="diventityGrid" runat="server" style="overflow: auto; position: relative;
                                                            left: 2px; top: 10px; width: 780px; height: 230px; text-align: left;">
                                                            <asp:GridView ID="grvTxn" runat="server" Width="700px" AutoGenerateColumns="false"
                                                                GridLines="Vertical" CellPadding="4" CssClass="gridStyle">
                                                                <Columns>
                                                                    <asp:CommandField ShowSelectButton="true" ItemStyle-ForeColor="black" ItemStyle-HorizontalAlign="Center"
                                                                        ItemStyle-VerticalAlign="Middle" HeaderText="Select For Update"></asp:CommandField>
                                                                    <asp:BoundField ReadOnly="true" DataField="FIN_ID" Visible="true" SortExpression="FIN_ID"
                                                                        HeaderText="FIN_ID"></asp:BoundField>
                                                                    <asp:BoundField ReadOnly="true" DataField="ENTITY_ID" Visible="true" SortExpression="ENTITY_ID"
                                                                        HeaderText="Entity ID"></asp:BoundField>
                                                                    <asp:BoundField ReadOnly="true" DataField="MESSAGE_TYPE_INDICATOR" Visible="true"
                                                                        SortExpression="MESSAGE_TYPE_INDICATOR" HeaderText="MESSAGE TYPE INDICATOR">
                                                                    </asp:BoundField>
                                                                    <asp:BoundField ReadOnly="true" DataField="NETWORK_NAME" Visible="true" SortExpression="NETWORK_NAME"
                                                                        HeaderText="NETWORK NAME"></asp:BoundField>
                                                                    <asp:BoundField ReadOnly="true" DataField="TRANSACTION_DATE" Visible="true" SortExpression="TRANSACTION_DATE"
                                                                        HeaderText="TRANSACTION DATE" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                                                                    <asp:BoundField ReadOnly="true" DataField="TRANSACTION_TIME" Visible="true" SortExpression="TRANSACTION_TIME"
                                                                        HeaderText="TRANSACTION TIME"></asp:BoundField>
                                                                    <asp:BoundField ReadOnly="true" DataField="PAN" Visible="true" SortExpression="PAN"
                                                                        HeaderText="PAN"></asp:BoundField>
                                                                    <asp:BoundField ReadOnly="true" DataField="TRACE_NUMBER" Visible="true" SortExpression="TRACE_NUMBER"
                                                                        HeaderText="TRACE NUMBER"></asp:BoundField>
                                                                    <asp:BoundField ReadOnly="true" DataField="REFNUM" Visible="true" SortExpression="REFNUM"
                                                                        HeaderText="REFNUM"></asp:BoundField>
                                                                    <asp:BoundField ReadOnly="true" DataField="TERMINAL_ID" Visible="true" SortExpression="TERMINAL_ID"
                                                                        HeaderText="TERMINAL ID"></asp:BoundField>
                                                                    <asp:BoundField ReadOnly="true" DataField="AMOUNT_SOURCE" Visible="true" SortExpression="AMOUNT_SOURCE"
                                                                        HeaderText="AMOUNT SOURCE"></asp:BoundField>
                                                                    <asp:BoundField ReadOnly="true" DataField="SW_RESPONSE_CODE" Visible="true" SortExpression="SW_RESPONSE_CODE"
                                                                        HeaderText="SW_RESPONSE CODE"></asp:BoundField>
                                                                    <asp:BoundField ReadOnly="true" DataField="TXN_SETTLED_DATE" Visible="true" SortExpression="TXN_SETTLED_DATE"
                                                                        HeaderText="TXN_SETTLED DATE" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                                                                    <asp:BoundField ReadOnly="true" DataField="TBL_NAME" Visible="true" SortExpression="TBL_NAME"
                                                                        HeaderText="TBL_NAME"></asp:BoundField>
                                                                    <asp:BoundField ReadOnly="true" DataField="TRANSACTION_ID" Visible="true" SortExpression="TRANSACTION_ID"
                                                                        HeaderText="TRANSACTION_ID"></asp:BoundField>
                                                                </Columns>
                                                                <HeaderStyle CssClass="gridHeaderRowStyle" Wrap="true" />
                                                                <RowStyle CssClass="gridRowStyle" Wrap="true" />
                                                                <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="true" />
                                                                <AlternatingRowStyle CssClass="girdAlternatingRowStyle" Wrap="true" />
                                                            </asp:GridView>
                                                        </div>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="center">
                                                        <div id="divButtonEnt" runat="server" style="position: relative; left: 20px; top: 10px;
                                                            width: 200px; height: 50px; text-align: left;">
                                                            <table>
                                                                <tbody>
                                                                    <tr>
                                                                        <td align="left">
                                                                            <asp:DropDownList ID="ddlStatus" runat="server" Width="115px" CssClass="ddl" Enabled="true">
                                                                                <asp:ListItem>SUCCESS</asp:ListItem>
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                        <td>
                                                                            <%--  <asp:Button ID="btnUpdate" runat="Server" Text="Update" CssClass="bluebtn" BackColor="transparent"
                                                                                OnClick="btnUpdate_Click" BorderStyle="None" BorderColor="transparent"></asp:Button>--%>
                                                                            <asp:Button ID="btnUpdate" runat="Server" Text="Update" CssClass="bluebtn" BackColor="transparent"
                                                                                BorderStyle="None" BorderColor="transparent"></asp:Button>
                                                                        </td>
                                                                    </tr>
                                                                </tbody>
                                                            </table>
                                                        </div>
                                                    </td>
                                                </tr>
                                            </table>
                                        </asp:Panel>
                                    </ContentTemplate>
                                </ajaxToolkit:TabPanel>
                            </ajaxToolkit:TabContainer>
                        </td>
                    </tr>
                </table>
            </center>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
