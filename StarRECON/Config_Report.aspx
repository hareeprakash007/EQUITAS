<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Config_Report.aspx.cs"
    Inherits="StarRecon.Config_Report" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" language="javascript">
        function pageLoad() {

            $("#<%= btnSave.ClientID %>").click(function () {

                var Msg = '';
                var Count = 1;
                if ($("#<%= txtReportName.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please Enter the Report Name.' + '\n';
                    Count++;
                }
                if ($("#<%= ddlGroupName.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please Select the Report Group Name.' + '\n';
                    Count++;
                }

                if ($("#<%= txtReportDesc.ClientID %>").val() == "") {
                    Msg = Msg + Count + '.Please enter the report Description.' + '\n';
                    Count++;
                }
                if ($("#<%= rblReportStatus.ClientID %>").sel <= 0) {
                    Msg = Msg + Count + '. Please Select the report Status.' + '\n';
                    Count++;
                }
                if ($("#<%= rblTableName.ClientID %>").length <= 0) {
                    Msg = Msg + Count + '.  Please Select the Report Table Name.' + '\n';
                    Count++;
                }

                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                    return true;

            });
            function onChangeFun() {
                var x = document.getElementById('txtReportName').value; //get integer part of value
                document.getElementById('ddlFileName').value = x;
            }

            $("#<%= btnSavRDC.ClientID %>").click(function () {

                var Msg = '';
                var Count = 1;
                if ($("#<%= ddlReports.ClientID %>").val() == "--Select--") {
                    Msg = Msg + Count + '. Please Select the Report Name.' + '\n';
                    Count++;
                }
                if ($("#<%= ddlheaderflag.ClientID %>").val() == "--Select--") {
                    Msg = Msg + Count + '. Please Select the Header Flag.' + '\n';
                    Count++;
                }

                if ($("#<%= ddlheaderflag.ClientID %>").val() == "Yes" || $("#<%= txtheadertext.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please Enter the Header Details.' + '\n';
                    Count++;
                }

                if ($("#<%= ddlfooterflag.ClientID %>").val() == "") {
                    Msg = Msg + Count + '.Please select the Footer Flag.' + '\n';
                    Count++;
                }
                if ($("#<%= ddlfooterflag.ClientID %>").val() == "Yes" || $("#<%= txtfootertext.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please Enter the Footer Details.' + '\n';
                    Count++;
                }
                if ($("#<%= ddldateflag.ClientID %>").val() == "--Select--") {
                    Msg = Msg + Count + '. Please Select the Date Flag.' + '\n';
                    Count++;
                }
                //                if ($("#<%= ddldateflag.ClientID %>").val() == "HEADER" || $("#<%= ddldateformat.ClientID %>").val() == "--Select--") {
                //                    Msg = Msg + Count + '. Please Select the Date Header Format.' + '\n';
                //                    Count++;
                //                }
                //                if ($("#<%= ddldateflag.ClientID %>").val() == "FOOTER" || $("#<%= ddldateformat.ClientID %>").val() == "--Select--") {
                //                    Msg = Msg + Count + '. Please Select the Date Footer Format.' + '\n';
                //                    Count++;
                //                }
                if ($("#<%= ddlauthor.ClientID %>").val() == "--Select--") {
                    Msg = Msg + Count + '. Please Select the author.' + '\n';
                    Count++;
                }
                //                if ($("#<%= ddlauthor.ClientID %>").val() == "HEADER" || $("#<%= txtauthname.ClientID %>").val() == "") {
                //                    Msg = Msg + Count + '. Please Enter the header author Name.' + '\n';
                //                    Count++;
                //                }
                //                if ($("#<%= ddlauthor.ClientID %>").val() == "FOOTER" || $("#<%= txtauthname.ClientID %>").val() == "") {
                //                    Msg = Msg + Count + '. Please Enter the Footer author Name.' + '\n';
                //                    Count++;
                //                }

                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                    return true;

            });


            $("#<%= imgAddMore.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= ddlarithmatic.ClientID %>").val() == "--SELECT--") {
                    Msg = Msg + Count + '. Please Select the arithmetic operator.' + '\n';
                    Count++;
                }
                else if ($("#<%= ddlcondifields.ClientID %>").val() == "--SELECT--") {
                    Msg = Msg + Count + '. Please Select the condition Fields.' + '\n';
                    Count++;
                }
                else if ($("#<%= ddlcondioperator.ClientID %>").val() == "--SELECT--") {
                    Msg = Msg + Count + '.Please Select the Condition operator.' + '\n';
                    Count++;
                }
                else if ($("#<%= ddldefault.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please Enter the Conditional Value.' + '\n';
                    Count++;
                }
                else if ($("#<%= ddlstatus.ClientID %>").val() == "--SELECT--") {
                    Msg = Msg + Count + '. Please Select the status.' + '\n';
                    Count++;
                }

                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                    return true;

            });
            $("#<%= ImgGroup.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= ddlgroupfields.ClientID %>").val() == "--SELECT--") {
                    Msg = Msg + Count + '. Please Select the Group Field.' + '\n';
                    Count++;
                }
                else if ($("#<%= ddlpriority.ClientID %>").val() == "--SELECT--") {
                    Msg = Msg + Count + '. Please Select the Group Priority.' + '\n';
                    Count++;
                }
                else if ($("#<%= ddlgroupstatus.ClientID %>").val() == "--SELECT--") {
                    Msg = Msg + Count + '.Please Select the Group Status.' + '\n';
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
        function EditFields(ArithOP, Conditionfds, conditionopr, conditionval, constatus) {
            alert(ArithOP, Conditionfds, conditionopr, conditionval, constatus);

        }
    </script>
    <asp:UpdatePanel ID="UpdatePanelMBC" runat="server">
        <ContentTemplate>
            <center>
                <table style="height: 50%; width: 100%;" border="0">
                    <tr>
                        <td style="width: 100%;" align="left">
                            <ajaxToolkit:TabContainer ID="ajaxTabContainer" AutoPostBack="True" CssClass="fancy fancy-blue"
                                runat="server" OnActiveTabChanged="ajaxTabContainer_ActiveTabChanged">
                                <ajaxToolkit:TabPanel ID="AjaxTabReportNameConfig" runat="server" TabIndex="0">
                                    <HeaderTemplate>
                                        Report Name</HeaderTemplate>
                                    <ContentTemplate>
                                        <asp:Panel ID="PnlRptName" Height="440px" Width="600px" runat="server">
                                            <table border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF" width="100%"
                                                style="margin-left: 225px;">
                                                <tr>
                                                    <td align="center">
                                                        <table border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF" width="100%">
                                                            <tr>
                                                                <td>
                                                                    <table border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF" width="50%">
                                                                        <tr>
                                                                            <td>
                                                                                <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                                            </td>
                                                                            <td background="Images/cureve_03.jpg" align="left">
                                                                                <div class="subTitle">
                                                                                    Report Details</div>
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
                                                                                <div style="position: relative;" id="Div1" runat="server" align="left">
                                                                                    <table style="width: 309px;height: 129px;">
                                                                                        <tbody>
                                                                                            <tr>
                                                                                                <td align="left">
                                                                                                    <asp:Label ID="lblReportName" runat="server" Text="Report Name" CssClass="lbl"></asp:Label>
                                                                                                </td>
                                                                                                <td>
                                                                                                    <asp:TextBox ID="txtReportName" runat="server" AutoCompleteType="Disabled" Width="166px"
                                                                                                        CssClass="txt" ToolTip="Report Name" MaxLength="500" onkeypress="javascript:return onChangeFun();"
                                                                                                        AutoPostBack="true"></asp:TextBox><font style="color: Red; font-weight: bold; font-size: 11px;
                                                                                                            font-family: Verdana;"> * </font>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td align="left">
                                                                                                    <asp:Label ID="lblFileName" runat="server" Text="Page Name" CssClass="lbl"></asp:Label>
                                                                                                </td>
                                                                                                <td>
                                                                                                    <asp:TextBox ID="ddlFileName" runat="server" Width="166px" Text="testing.rpt" CssClass="txt"
                                                                                                        ToolTip="Page Name" MaxLength="500"></asp:TextBox>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td align="left">
                                                                                                    <asp:Label ID="lblGroupName" runat="server" Text="Group Name" CssClass="lbl"></asp:Label>
                                                                                                </td>
                                                                                                <td>
                                                                                                    <asp:DropDownList ID="ddlGroupName" runat="server" Width="172px" CssClass="ddl" ToolTip="Group Name">
                                                                                                    </asp:DropDownList>
                                                                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                        * </font>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td align="left">
                                                                                                    <asp:Label ID="lblReportDesc" runat="server" Text="Report Description" Width="111px"
                                                                                                        CssClass="lbl" ToolTip="Report Description"></asp:Label>
                                                                                                </td>
                                                                                                <td>
                                                                                                    <asp:TextBox ID="txtReportDesc" runat="server" Width="166px" AutoCompleteType="Disabled"
                                                                                                        CssClass="txt" ToolTip="Report Description" MaxLength="500" Height="14px" TextMode="MultiLine"></asp:TextBox>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td align="left">
                                                                                                    <asp:Label ID="lblReportstatus" runat="server" Text="Report Status" CssClass="lbl"></asp:Label>
                                                                                                </td>
                                                                                                <td align="left" valign="top">
                                                                                                    <asp:RadioButtonList ID="rblReportStatus" runat="server" Width="141px" CssClass="rbl"
                                                                                                        ToolTip="Report Status" RepeatDirection="Horizontal">
                                                                                                        <asp:ListItem Value="E" Selected="True">Enable</asp:ListItem>
                                                                                                        <asp:ListItem Value="D">Disable</asp:ListItem>
                                                                                                    </asp:RadioButtonList>
                                                                                                </td>
                                                                                            </tr>
                                                                                        </tbody>
                                                                                    </table>
                                                                                </div>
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
                                                                            <td align="center" colspan="2">
                                                                                <asp:Button ID="btnNew" OnClick="btnNew_Click" runat="Server" Text="New" CssClass="bluebtn"
                                                                                    BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                                                <asp:Button ID="btnEdit" OnClick="btnEdit_Click" runat="Server" Text="Edit" CssClass="bluebtn"
                                                                                    BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                                                <asp:Button ID="btnSave" OnClick="btnSave_Click" runat="Server" Text="Save" CssClass="bluebtn"
                                                                                    BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                                                <asp:Button ID="btnProToNxt" OnClick="btnProToNxt_Click" runat="Server" Text="Proceed To Next"
                                                                                    CssClass="bluebtn135" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                                                </asp:Button>
                                                                                <asp:Button ID="btnDelete" OnClick="btnDelete_Click" runat="Server" Text="Delete"
                                                                                    CssClass="bluebtn" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                                                </asp:Button>
                                                                                <asp:Button ID="btnCancel" OnClick="btnCancel_Click" runat="server" Text="Cancel"
                                                                                    CssClass="redbtn" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                                                </asp:Button>
                                                                            </td>
                                                                        </tr>
                                                                    </table>
                                                                </td>
                                                                <td valign="top">
                                                                    <div id="divTableFields" runat="server" style="left: 20px; top: 10px; height: 60px;
                                                                        width: 100%; text-align: left;">
                                                                        <table width="80%" border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
                                                                            <tr>
                                                                                <td>
                                                                                    <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                                                </td>
                                                                                <td width="100%" background="Images/cureve_03.jpg" align="left">
                                                                                    <div class="subTitle">
                                                                                        Select Table Name</div>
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
                                                                                    <div id="Div5" style="position: relative;" runat="server" align="left">
                                                                                        <div style="overflow: auto; width: 470px; height: 127px">
                                                                                            <asp:RadioButtonList ID="rblTableName" runat="server" CssClass="rbl" RepeatDirection="Vertical"
                                                                                                RepeatColumns="2">
                                                                                            </asp:RadioButtonList>
                                                                                        </div>
                                                                                    </div>
                                                                                </td>
                                                                                <td background="Images/cureve_08.jpg">
                                                                                    &nbsp;
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td style="height: 15px">
                                                                                    <img src="Images/cureve_11.jpg" width="10" height="15" alt="">
                                                                                </td>
                                                                                <td background="Images/cureve_12.jpg" style="height: 15px">
                                                                                    <img src="Images/cureve_12.jpg" width="1" height="15">
                                                                                </td>
                                                                                <td style="height: 15px">
                                                                                    <img src="Images/cureve_14.jpg" width="14" height="15" alt="">
                                                                                </td>
                                                                            </tr>
                                                                        </table>
                                                                    </div>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <div id="divReportGrid" runat="server" style="overflow: auto; position: relative;
                                                            left: 2px; top: 1px; width: 857px; height: 120px; text-align: left;">
                                                            <asp:GridView ID="grvReportConfig" runat="server" Width="840px" CssClass="mGrid"
                                                                AutoGenerateColumns="False" CellPadding="4" GridLines="Vertical" OnSelectedIndexChanged="grvReportConfig_SelectedIndexChanged">
                                                                <Columns>
                                                                    <asp:BoundField ReadOnly="True" DataField="REPORT_ID" SortExpression="REPORT_ID"
                                                                        HeaderText="Report ID">
                                                                        <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"></ItemStyle>
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="REPORT_NAME" SortExpression="REPORT_NAME" HeaderText="Report Name">
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="REPORT_DESC" SortExpression="REPORT_DESC" HeaderText="Description">
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="REPORT_FILENAME" SortExpression="REPORT_FILENAME" HeaderText="File Name">
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="REPORT_STATUS" SortExpression="REPORT_STATUS" HeaderText="Status">
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="REPORT_GROUP_ID" SortExpression="REPORT_GROUP_ID" HeaderText="Group Id">
                                                                        <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"></ItemStyle>
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="TABLE_NAME" SortExpression="TABLE_NAME" HeaderText="Table Name" />
                                                                    <asp:CommandField ShowSelectButton="True" HeaderText="Select Edit/Delete">
                                                                        <ItemStyle ForeColor="black" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                    </asp:CommandField>
                                                                </Columns>
                                                                <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                <RowStyle CssClass="td" Wrap="true" />
                                                                <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" />
                                                            </asp:GridView>
                                                        </div>
                                                    </td>
                                                </tr>
                                            </table>
                                        </asp:Panel>
                                    </ContentTemplate>
                                </ajaxToolkit:TabPanel>
                                <ajaxToolkit:TabPanel ID="AjaxTabReportFieldsConfig" runat="server" TabIndex="1">
                                    <HeaderTemplate>
                                        Report Field
                                    </HeaderTemplate>
                                    <ContentTemplate>
                                        <asp:Panel ID="PnlFileId" Height="445px" Width="100%" runat="server">
                                            <table border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF" width="100%"
                                                align="center">
                                                <tr>
                                                    <td valign="bottom" align="center">
                                                        <table border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF" width="74%">
                                                            <tr>
                                                                <td>
                                                                    <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                                </td>
                                                                <td background="Images/cureve_03.jpg" align="left">
                                                                    <div class="subTitle">
                                                                        Report Details Configuration</div>
                                                                </td>
                                                                <td>
                                                                    <img src="Images/cureve_05.jpg" width="14" height="25" alt="">
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td height="100%" background="Images/cureve_06.jpg" valign="top" style="width:0px;" >
                                                                    <img src="Images/cureve_06.jpg" width="10" height="1" alt="">
                                                                </td>
                                                                <td align="center" valign="middle">
                                                                    <table border="0" cellpadding="0" cellspacing="0">
                                                                        <tbody>
                                                                            <tr align="right">
                                                                                <td colspan="2">
                                                                                    <asp:Label ID="lblreport" runat="server" Text="Report Name" CssClass="lbl"></asp:Label>
                                                                                </td>
                                                                                <td>
                                                                                    <asp:DropDownList ID="ddlReports" runat="server" Width="166px" CssClass="txt" Enabled="false"
                                                                                        OnSelectedIndexChanged="ddlReports_Selected">
                                                                                    </asp:DropDownList>
                                                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                        * </font>
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td align="left">
                                                                                    <asp:Label ID="lblheaderflag" runat="server" Text="Header Flag" CssClass="lbl"></asp:Label>
                                                                                </td>
                                                                                <td>
                                                                                    <asp:DropDownList ID="ddlheaderflag" runat="server" Width="166px" CssClass="ddl"
                                                                                        OnSelectedIndexChanged="ddlheaderflag_Selected" AutoPostBack="true">
                                                                                        <asp:ListItem>--Select--</asp:ListItem>
                                                                                        <asp:ListItem>YES</asp:ListItem>
                                                                                        <asp:ListItem>NO</asp:ListItem>
                                                                                    </asp:DropDownList>
                                                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                        * </font>
                                                                                </td>
                                                                                <td align="left">
                                                                                    <asp:Label ID="lblheadertext" runat="server" Text="Header Text" CssClass="lbl"></asp:Label>
                                                                                </td>
                                                                                <td>
                                                                                    <asp:TextBox ID="txtheadertext" runat="server" AutoCompleteType="Disabled" Width="166px"
                                                                                        CssClass="txt" ToolTip="Header Text" AutoComplete="off" MaxLength="500"></asp:TextBox>
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td align="left">
                                                                                    <asp:Label ID="lblfooterflag" runat="server" Text="Footer Flag" CssClass="lbl"></asp:Label>
                                                                                </td>
                                                                                <td>
                                                                                    <asp:DropDownList ID="ddlfooterflag" runat="server" Width="166px" CssClass="ddl"
                                                                                        OnSelectedIndexChanged="ddlfooterflag_Selected" AutoPostBack="true">
                                                                                        <asp:ListItem>--Select--</asp:ListItem>
                                                                                        <asp:ListItem>YES</asp:ListItem>
                                                                                        <asp:ListItem>NO</asp:ListItem>
                                                                                    </asp:DropDownList>
                                                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                        * </font>
                                                                                </td>
                                                                                <td align="left">
                                                                                    <asp:Label ID="lblfootertext" runat="server" Text="Footer Text" CssClass="lbl"></asp:Label>
                                                                                </td>
                                                                                <td>
                                                                                    <asp:TextBox ID="txtfootertext" AutoCompleteType="Disabled" runat="server" Width="166px"
                                                                                        CssClass="txt" ToolTip="Footer Text" AutoComplete="off" MaxLength="500"></asp:TextBox>
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td align="left">
                                                                                    <asp:Label ID="lbldateflag" runat="server" Text="Date Flag" CssClass="lbl"></asp:Label>
                                                                                </td>
                                                                                <td>
                                                                                    <asp:DropDownList ID="ddldateflag" runat="server" Width="166px" CssClass="txt" OnSelectedIndexChanged="ddldateflag_Selected"
                                                                                        AutoPostBack="true">
                                                                                        <asp:ListItem>--Select--</asp:ListItem>
                                                                                        <asp:ListItem>HEADER</asp:ListItem>
                                                                                        <asp:ListItem>FOOTER</asp:ListItem>
                                                                                        <asp:ListItem>NO</asp:ListItem>
                                                                                    </asp:DropDownList>
                                                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                        * </font>
                                                                                </td>
                                                                                <td align="left">
                                                                                    <asp:Label ID="lbldatepos" runat="server" Text="Date Format" CssClass="lbl"></asp:Label>
                                                                                </td>
                                                                                <td>
                                                                                    <asp:DropDownList ID="ddldateformat" runat="server" Width="166px" CssClass="txt">
                                                                                        <asp:ListItem>--Select--</asp:ListItem>
                                                                                        <asp:ListItem>DDMMYYYY</asp:ListItem>
                                                                                        <asp:ListItem>MMDDYYYY</asp:ListItem>
                                                                                        <asp:ListItem>YYYYDDMM</asp:ListItem>
                                                                                    </asp:DropDownList>
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td align="left">
                                                                                    <asp:Label ID="lblAuthor" runat="server" Text="Author Name" CssClass="lbl"></asp:Label>
                                                                                </td>
                                                                                <td>
                                                                                    <asp:DropDownList ID="ddlauthor" runat="server" Width="166px" CssClass="txt" OnSelectedIndexChanged="ddlauthor_Selected"
                                                                                        AutoPostBack="true">
                                                                                        <asp:ListItem>--Select--</asp:ListItem>
                                                                                        <asp:ListItem>HEADER</asp:ListItem>
                                                                                        <asp:ListItem>FOOTER</asp:ListItem>
                                                                                        <asp:ListItem>None</asp:ListItem>
                                                                                    </asp:DropDownList>
                                                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                        * </font>
                                                                                </td>
                                                                                <td align="left">
                                                                                    <asp:Label ID="lblentername" runat="server" Text="Enter Author Name" CssClass="lbl"></asp:Label>
                                                                                </td>
                                                                                <td>
                                                                                    <asp:TextBox ID="txtauthname" runat="server" Width="166px" CssClass="txt" ToolTip="Header Text"
                                                                                        MaxLength="100" AutoComplete="off"></asp:TextBox>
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
                                                        </table>
                                                        <table border="0" width="80%" bgcolor="#FFFFFF" style="position: relative;">
                                                            <tr>
                                                                <td>
                                                                    <fieldset style="width: 190px; height: 270px;">
                                                                        <legend><span style="font-size: 11px; color: #2F90AF; font-family: Verdana"><b>Table
                                                                            Field(s)</b></span></legend>
                                                                        <table cellpadding="3px" cellspacing="0px">
                                                                            <tr>
                                                                                <td align="left">
                                                                                    <div style="overflow: auto; width: 190px; min-height: 70px; height: 250px">
                                                                                        <asp:CheckBoxList ID="cbtablefield" runat="server" CssClass="cbl" ToolTip="Select Table Fields"
                                                                                            RepeatColumns="1">
                                                                                        </asp:CheckBoxList>
                                                                                    </div>
                                                                                </td>
                                                                            </tr>
                                                                        </table>
                                                                    </fieldset>
                                                                </td>
                                                                <td>
                                                                    <asp:Button ID="btnAdd" runat="Server" Text=">" CssClass="bluebtn" BackColor="Transparent"
                                                                        BorderStyle="None" OnClick="btnAdd_Click" BorderColor="Transparent"></asp:Button>
                                                                    <asp:Button ID="btnRemove" runat="Server" Text="<" CssClass="bluebtn" BackColor="Transparent"
                                                                        BorderStyle="None" OnClick="btnRemove_Click" BorderColor="Transparent"></asp:Button>
                                                                    <asp:Button ID="btnswap" runat="Server" Text="Swap" CssClass="bluebtn" BackColor="Transparent"
                                                                        BorderStyle="None" OnClick="btnSwap_Click" BorderColor="Transparent"></asp:Button>
                                                                </td>
                                                                <td>
                                                                    <fieldset style="width: 190px; height: 265px;">
                                                                        <legend><span style="font-size: 11px; color: #2F90AF; font-family: Verdana"><b>Report
                                                                            Selected Field(s)</b></span></legend>
                                                                        <table cellpadding="3px" cellspacing="0px" border="0">
                                                                            <tr>
                                                                                <td>
                                                                                    <div id="selectfields" style="overflow: auto; width: 190px; min-height: 70px; height: 242px;"
                                                                                        runat="server">
                                                                                        <table>
                                                                                            <tr>
                                                                                                <td>
                                                                                                    <asp:CheckBoxList ID="cblselectfields" runat="server" CssClass="cbl" RepeatDirection="Vertical"
                                                                                                        ToolTip="Select Table Fields" RepeatColumns="1">
                                                                                                    </asp:CheckBoxList>
                                                                                                </td>
                                                                                            </tr>
                                                                                        </table>
                                                                                    </div>
                                                                                </td>
                                                                            </tr>
                                                                        </table>
                                                                    </fieldset>
                                                                </td>
                                                                <td>
                                                                    <fieldset style="width: 190px; height: 265px;">
                                                                        <legend><span style="font-size: 11px; color: #2F90AF; font-family: Verdana"><b>Alias
                                                                            Name Field(s)</b></span></legend>
                                                                        <table cellpadding="3px" cellspacing="0px" border="0">
                                                                            <tr>
                                                                                <td>
                                                                                    <div id="idFieldAlies" style="overflow: auto; width: 190px; min-height: 70px; height: 242px;"
                                                                                        runat="server">
                                                                                        <table>
                                                                                            <tr>
                                                                                                <td>
                                                                                                    <asp:RadioButtonList ID="rblalias" runat="server" CssClass="rbl" RepeatDirection="Vertical"
                                                                                                        ToolTip="Selected Table Fields" RepeatColumns="1" AutoPostBack="true" OnSelectedIndexChanged="rblalias_SelectedIndexChanged">
                                                                                                    </asp:RadioButtonList>
                                                                                                </td>
                                                                                            </tr>
                                                                                        </table>
                                                                                    </div>
                                                                                </td>
                                                                            </tr>
                                                                        </table>
                                                                    </fieldset>
                                                                </td>
                                                                <td valign="top" style="display:none;">
                                                                    <asp:ImageButton ID="btnUP" runat="Server" src="Images/up.jpg" BackColor="Transparent"
                                                                        BorderStyle="None" OnClick="btnUP_Click" BorderColor="Transparent" />
                                                                    <br />
                                                                    <br />
                                                                    <br />
                                                                    <br />
                                                                    <asp:ImageButton ID="btnDOWN" runat="Server" src="Images/down.jpg" BackColor="Transparent"
                                                                        CssClass="downbtn" BorderStyle="None" OnClick="btnDown_Click" BorderColor="Transparent" />
                                                                </td>
                                                            </tr>
                                                        </table>
                                                        <div style="border-top-width: 1px; border-left-width: 1px; z-index: 80; border-left-color: #000000;
                                                            left: 290px; border-bottom-width: 1px; border-bottom-color: #000000; width: 208px;
                                                            color: #000000; border-top-color: #000000; position: absolute; top: 180px; height: 326px;
                                                            background-color: transparent; border-right-width: 1px" id="divaliasname" runat="server"
                                                            visible="false">
                                                            <table style="height: 247px" cellspacing="0" cellpadding="0" width="100%" align="center"
                                                                border="0">
                                                                <tbody>
                                                                    <tr>
                                                                        <td style="width: 25px; height: 20px" class="form_left">
                                                                            <img height="22" src="Images/spacer.gif" width="22" />
                                                                        </td>
                                                                        <td style="width: 180px; height: 20px" class="form_top_bg">
                                                                            <span class="form_title"><span style="font-family: Verdana">Field Alias Name</span></span>
                                                                        </td>
                                                                        <td style="height: 20px" class="form_right" width="10">
                                                                            <img height="22" src="Images/spacer.gif" width="23" />
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 25px; height: 228px" class="form_left_bg">
                                                                        </td>
                                                                        <td style="height: 228px" valign="top" align="center" background="Images/form_bg.jpg">
                                                                            <table>
                                                                                <tbody>
                                                                                    <tr>
                                                                                        <td colspan="2">
                                                                                            <div style="overflow: auto; height: 200px">
                                                                                                <asp:Panel ID="pnlFieldName" runat="server">
                                                                                                    <asp:Label ID="lblAliasfield" runat="server"></asp:Label>
                                                                                                    <asp:TextBox ID="txtaliasname" runat="server"></asp:TextBox>
                                                                                                </asp:Panel>
                                                                                            </div>
                                                                                            <asp:Button ID="btnDivSave" OnClick="btnDivSave_Click" runat="server" Text="OK" Width="50px"
                                                                                                CssClass="btn" ToolTip="Save" Height="20px"></asp:Button>
                                                                                            <asp:Button ID="btnExit" OnClick="btnExit_Click" runat="server" Text="Exit" Width="50px"
                                                                                                CssClass="btn" ToolTip="Exit" Height="20px"></asp:Button>
                                                                                        </td>
                                                                                    </tr>
                                                                                </tbody>
                                                                            </table>
                                                                        </td>
                                                                        <td style="height: 228px" class="form_right_bg" width="10">
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 25px; height: 23px" class="form_bot_left">
                                                                            <img height="20" src="Images/spacer.gif" width="22" />
                                                                        </td>
                                                                        <td style="height: 23px" class="form_bottom_bg" colspan="1" rowspan="1">
                                                                            <span style="font-size: 11px; font-family: Verdana"><strong><span style="color: #336633">
                                                                            </span></strong></span>
                                                                        </td>
                                                                        <td style="height: 23px" class="form_bot_right" width="10">
                                                                            <img height="22" src="Images/spacer.gif" width="23" />
                                                                        </td>
                                                                    </tr>
                                                                </tbody>
                                                            </table>
                                                        </div>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="center" style="border: 0px solid red;">
                                                        <asp:Button ID="btnSavRDC" OnClick="btnSave_Click" runat="Server" Text="Save" CssClass="bluebtn"
                                                            BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                        <asp:Button ID="btnProToNtRDC" OnClick="btnProToNxt_Click" runat="Server" Text="Proceed To Next"
                                                            CssClass="bluebtn135" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                        </asp:Button>
                                                        <asp:Button ID="btndelRDC" OnClick="btnDelete_Click" runat="Server" Text="Delete"
                                                            CssClass="bluebtn" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                        </asp:Button>
                                                        <asp:Button ID="btncanRDC" OnClick="btnCancel_Click" runat="server" Text="Cancel"
                                                            CssClass="redbtn" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                        </asp:Button>
                                                        <asp:Button ID="btnBackRDC" OnClick="btnBack_Click" runat="server" Text="Back" CssClass="bluebtn"
                                                            BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                    </td>
                                                </tr>
                                            </table>
                                        </asp:Panel>
                                    </ContentTemplate>
                                </ajaxToolkit:TabPanel>
                                <ajaxToolkit:TabPanel ID="AjaxTabReportSQLCondition" runat="server" TabIndex="2">
                                    <HeaderTemplate>
                                        Report Condition
                                    </HeaderTemplate>
                                    <ContentTemplate>
                                        <asp:Panel ID="PnlSQLCon" Height="440px" Width="600px" runat="server">
                                            <table border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF" width="80%" style="margin-left: 199px;">
                                                <tr>
                                                    <td align="center">
                                                        <table border="0" cellpadding="2" cellspacing="2" bgcolor="#FFFFFF">
                                                            <tr>
                                                                <td>
                                                                    <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                                </td>
                                                                <td background="Images/cureve_03.jpg" align="left">
                                                                    <div class="subTitle">
                                                                        SQL Details</div>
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
                                                                    <table border="0" width="100%">
                                                                        <tr>
                                                                            <td align="right">
                                                                                <asp:Label ID="lblrpt" runat="server" CssClass="lbl" Text="Report Name" Width="100px"></asp:Label>
                                                                            </td>
                                                                            <td>
                                                                                <asp:DropDownList ID="DDLRptname" runat="server" CssClass="ddl" Height="25px" SelectedIndexChanged="DDLRptname_SelectedIndexChanged"
                                                                                    Width="150px" Enabled="false">
                                                                                </asp:DropDownList>
                                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                    * </font>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td colspan="2">
                                                                                <asp:CheckBoxList ID="cblstConfig" OnSelectedIndexChanged="cblstConfig_SelectedIndexChanged"
                                                                                    RepeatDirection="Horizontal" runat="server" AutoPostBack="true">
                                                                                    <asp:ListItem Text="SQL Configuration" Value="1"></asp:ListItem>
                                                                                    <asp:ListItem Text="Group Configuration" Value="2"></asp:ListItem>
                                                                                </asp:CheckBoxList>
                                                                            </td>
                                                                        </tr>
                                                                    </table>
                                                                    <td background="Images/cureve_08.jpg">
                                                                        &nbsp;
                                                                    </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <img alt="" height="15" src="Images/cureve_11.jpg" width="10"> </img>
                                                                </td>
                                                                <td background="Images/cureve_12.jpg">
                                                                    <img height="15" src="Images/cureve_12.jpg" width="1"> </img>
                                                                </td>
                                                                <td>
                                                                    <img alt="" height="15" src="Images/cureve_14.jpg" width="14"> </img>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <table bgcolor="#FFFFFF" border="0" cellpadding="0" cellspacing="0">
                                                            <tr align="left">
                                                                <td style="border: solid 0px red;">
                                                                    <div id="divSQLCondionCfg" style="border: solid 0px red;" runat="server" align="center">
                                                                        <fieldset>
                                                                            <legend><span style="font-size: 11px; color: #2F90AF; font-family: Verdana"><b>SQL Conditions</b></span></legend>
                                                                            <table border="0" cellpadding="0" cellspacing="2" width="20%">
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="Label1" runat="server" CssClass="lbl" Text="Arithematic Operator"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="Label2" runat="server" CssClass="lbl" Text="Conditional Fields"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="lblcondioperators" runat="server" CssClass="lbl" Text="Conditional Operator"
                                                                                            Width="10%"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="lbldefault" runat="server" CssClass="lbl" Text="Conditional Value"
                                                                                            Width="10%"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="lblstatus" runat="server" CssClass="lbl" Text="Status" Width="10%"></asp:Label>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlarithmatic" runat="server" CssClass="ddl" Enabled="true"
                                                                                            ToolTip="Arithematic Operator">
                                                                                            <asp:ListItem>--SELECT--</asp:ListItem>
                                                                                            <asp:ListItem>WHERE</asp:ListItem>
                                                                                            <asp:ListItem>AND</asp:ListItem>
                                                                                            <asp:ListItem>OR</asp:ListItem>
                                                                                        </asp:DropDownList>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlcondifields" runat="server" CssClass="ddl" Width="100%"
                                                                                            Enabled="true" ToolTip="Conditional Fields">
                                                                                            <asp:ListItem>--SELECT--</asp:ListItem>
                                                                                        </asp:DropDownList>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlcondioperator" runat="server" CssClass="ddl" Width="100%"
                                                                                            ToolTip="Conditional Operators" Enabled="true">
                                                                                            <asp:ListItem>--SELECT--</asp:ListItem>
                                                                                            <asp:ListItem>&gt;</asp:ListItem>
                                                                                            <asp:ListItem>LESSER</asp:ListItem>
                                                                                            <asp:ListItem>=</asp:ListItem>
                                                                                            <asp:ListItem>LIKE</asp:ListItem>
                                                                                            <asp:ListItem>RIGHTLIKE</asp:ListItem>
                                                                                            <asp:ListItem>LEFTLIKE</asp:ListItem>
                                                                                            <asp:ListItem>&gt;=</asp:ListItem>
                                                                                            <asp:ListItem>LESSER EQUAL TO</asp:ListItem>
                                                                                            <asp:ListItem>NOT EQUAL</asp:ListItem>
                                                                                            <asp:ListItem>IN</asp:ListItem>
                                                                                        </asp:DropDownList>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="ddldefault" runat="server" CssClass="txt" ToolTip="Dafault Values"
                                                                                            Width="90px"> </asp:TextBox>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlstatus" runat="server" CssClass="ddl" Width="100%" ToolTip="status"
                                                                                            Enabled="true">
                                                                                            <asp:ListItem>--SELECT--</asp:ListItem>
                                                                                            <asp:ListItem>Active</asp:ListItem>
                                                                                            <asp:ListItem>In-Active</asp:ListItem>
                                                                                        </asp:DropDownList>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:ImageButton ID="imgAddMore" runat="server" ImageUrl="~/Images/AddMore.png" ToolTip="Add More"
                                                                                            AlternateText="Add More" OnClick="imgAddMore_Click" />
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:ImageButton ID="imgSqlUpdate" CommandName="Update" runat="server" ImageUrl="~/Images/Update.png"
                                                                                            ToolTip="Update" Height="20px" Width="20px" OnClick="btnSQLConConfig_RowUpdating" />
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td colspan="5">
                                                                                        <div style="overflow: auto; width: 520px; min-height: 100px; height: 100px">
                                                                                            <asp:GridView ID="grvSQLcondition" EmptyDataRowStyle-BackColor="AliceBlue" EmptyDataRowStyle-BorderColor="Black"
                                                                                                EmptyDataRowStyle-BorderWidth="1px" OnRowEditing="grvSQLcondition_RowEditing"
                                                                                                OnRowDeleting="grvSQLcondition_RowDeleting" EmptyDataText="No Records Found"
                                                                                                runat="server" DataKeyNames="ID" Width="100%" CssClass="gridStyle" GridLines="Vertical"
                                                                                                CellPadding="4" AutoGenerateColumns="False">
                                                                                                <HeaderStyle CssClass="gridHeaderRowStyle" Wrap="True" />
                                                                                                <RowStyle CssClass="gridRowStyle" Wrap="True" />
                                                                                                <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                                                                                <AlternatingRowStyle CssClass="girdAlternatingRowStyle" Wrap="True" />
                                                                                                <FooterStyle BackColor="#CAEFFF" CssClass="gridFooterRowStyle" Wrap="True" />
                                                                                                <Columns>
                                                                                                    <asp:TemplateField HeaderText="Arithmetic Operator">
                                                                                                        <ItemTemplate>
                                                                                                            <asp:Label ID="lblParam0" CssClass="lbl" runat="server" Text='<%# Eval("ArithOp") %>'></asp:Label>
                                                                                                        </ItemTemplate>
                                                                                                    </asp:TemplateField>
                                                                                                    <asp:TemplateField HeaderText="Conditional Fields">
                                                                                                        <ItemTemplate>
                                                                                                            <asp:Label ID="lblParam1" CssClass="lbl" runat="server" Text='<%# Eval("ConditionalFd") %>'></asp:Label>
                                                                                                        </ItemTemplate>
                                                                                                    </asp:TemplateField>
                                                                                                    <asp:TemplateField HeaderText="Condition Operator">
                                                                                                        <ItemTemplate>
                                                                                                            <asp:Label ID="lblParam2" CssClass="lbl" runat="server" Text='<%# Eval("ConditionalOp") %>'></asp:Label>
                                                                                                        </ItemTemplate>
                                                                                                    </asp:TemplateField>
                                                                                                    <asp:TemplateField HeaderText="Conditional Value">
                                                                                                        <ItemTemplate>
                                                                                                            <asp:Label ID="lblParam3" CssClass="lbl" runat="server" Text='<%# Eval("ConditionalVe") %>'></asp:Label>
                                                                                                        </ItemTemplate>
                                                                                                    </asp:TemplateField>
                                                                                                    <asp:TemplateField HeaderText="Status">
                                                                                                        <ItemTemplate>
                                                                                                            <asp:Label ID="lblParam4" CssClass="lbl" runat="server" Text='<%# Eval("Status") %>'></asp:Label>
                                                                                                        </ItemTemplate>
                                                                                                    </asp:TemplateField>
                                                                                                    <asp:TemplateField>
                                                                                                        <ItemTemplate>
                                                                                                            <asp:ImageButton ID="imgbtnEdit" CommandName="Edit" runat="server" ImageUrl="~/Images/Edit.gif"
                                                                                                                ToolTip="Edit" Height="20px" Width="20px" />
                                                                                                        </ItemTemplate>
                                                                                                    </asp:TemplateField>
                                                                                                    <asp:TemplateField>
                                                                                                        <ItemTemplate>
                                                                                                            <asp:ImageButton ID="imgDelete" CommandName="Delete" runat="server" ImageUrl="~/Images/Delete.gif"
                                                                                                                ToolTip="Delete" AlternateText="Delete" />
                                                                                                        </ItemTemplate>
                                                                                                    </asp:TemplateField>
                                                                                                </Columns>
                                                                                            </asp:GridView>
                                                                                        </div>
                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </fieldset>
                                                                    </div>
                                                                </td>
                                                                <td style="border: solid 0px blue;">
                                                                    <div id="divGroupConditionCfg" style="border: solid 0px red;" runat="server" align="center">
                                                                        <fieldset>
                                                                            <legend><span style="font-size: 11px; color: #2F90AF; font-family: Verdana"><b>Group
                                                                                Conditions</b></span></legend>
                                                                            <table border="0" cellpadding="0" cellspacing="2" width="10%">
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="Label3" runat="server" CssClass="lbl" Text="Group Field" Width="105px"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="Label5" runat="server" CssClass="lbl" Text="Priority Group Fields"
                                                                                            Width="92px"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="Label8" runat="server" CssClass="lbl" Text="Status" Width="65px"></asp:Label>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlgroupfields" runat="server" CssClass="ddl" Enabled="true"
                                                                                            ToolTip="Select Group Fields" Width="105px">
                                                                                            <asp:ListItem>--SELECT--</asp:ListItem>
                                                                                        </asp:DropDownList>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlpriority" runat="server" CssClass="ddl" ToolTip="Select the priority of Group Fields"
                                                                                            Width="95px" Enabled="true">
                                                                                            <asp:ListItem>--SELECT--</asp:ListItem>
                                                                                            <asp:ListItem>1</asp:ListItem>
                                                                                            <asp:ListItem>2</asp:ListItem>
                                                                                            <asp:ListItem>3</asp:ListItem>
                                                                                            <asp:ListItem>4</asp:ListItem>
                                                                                            <asp:ListItem>5</asp:ListItem>
                                                                                            <asp:ListItem>6</asp:ListItem>
                                                                                            <asp:ListItem>7</asp:ListItem>
                                                                                            <asp:ListItem>8</asp:ListItem>
                                                                                            <asp:ListItem>9</asp:ListItem>
                                                                                            <asp:ListItem>10</asp:ListItem>
                                                                                        </asp:DropDownList>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlgroupstatus" runat="server" CssClass="ddl" ToolTip="Group status"
                                                                                            Width="80px" Enabled="true">
                                                                                            <asp:ListItem>--SELECT--</asp:ListItem>
                                                                                            <asp:ListItem>Active</asp:ListItem>
                                                                                            <asp:ListItem>In-Active</asp:ListItem>
                                                                                        </asp:DropDownList>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:ImageButton ID="ImgGroup" runat="server" ImageUrl="~/Images/AddMore.png" ToolTip="Add More Group"
                                                                                            AlternateText="Add More" OnClick="ImgGroup_Click" />
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:ImageButton ID="imggrpbtnUpdate" CommandName="Update" runat="server" ImageUrl="~/Images/Update.png"
                                                                                            ToolTip="Update" Height="20px" Width="20px" OnClick="btnGrpConConfig_RowUpdating" />
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td colspan="5">
                                                                                        <div style="overflow: auto; width: 315px; min-height: 100px; height: 100px">
                                                                                            <asp:GridView ID="grvgroupconfig" EmptyDataRowStyle-BackColor="AliceBlue" EmptyDataRowStyle-BorderColor="Black"
                                                                                                OnRowEditing="grvGroupcondition_RowEditing" OnRowDeleting="grvGroupcondition_RowDeleting"
                                                                                                EmptyDataRowStyle-BorderWidth="1px" EmptyDataText="No Records Found" runat="server"
                                                                                                DataKeyNames="ID" Width="100%" CssClass="gridStyle" GridLines="Vertical" CellPadding="4"
                                                                                                AutoGenerateColumns="False">
                                                                                                <HeaderStyle CssClass="gridHeaderRowStyle" Wrap="True" />
                                                                                                <RowStyle CssClass="gridRowStyle" Wrap="True" />
                                                                                                <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                                                                                <AlternatingRowStyle CssClass="girdAlternatingRowStyle" Wrap="True" />
                                                                                                <FooterStyle BackColor="#CAEFFF" CssClass="gridFooterRowStyle" Wrap="True" />
                                                                                                <Columns>
                                                                                                    <asp:TemplateField HeaderText="Group Field">
                                                                                                        <ItemTemplate>
                                                                                                            <asp:Label ID="lblgrpfield" CssClass="lbl" runat="server" Text='<%# Eval("GroupField") %>'></asp:Label>
                                                                                                        </ItemTemplate>
                                                                                                    </asp:TemplateField>
                                                                                                    <asp:TemplateField HeaderText="Priority Group Field">
                                                                                                        <ItemTemplate>
                                                                                                            <asp:Label ID="lblpriority" CssClass="lbl" runat="server" Text='<%# Eval("priority") %>'></asp:Label>
                                                                                                        </ItemTemplate>
                                                                                                    </asp:TemplateField>
                                                                                                    <asp:TemplateField HeaderText="Status">
                                                                                                        <ItemTemplate>
                                                                                                            <asp:Label ID="lblgroupstatus" CssClass="lbl" runat="server" Text='<%# Eval("Status") %>'></asp:Label>
                                                                                                        </ItemTemplate>
                                                                                                    </asp:TemplateField>
                                                                                                    <asp:TemplateField>
                                                                                                        <ItemTemplate>
                                                                                                            <asp:ImageButton ID="imggrpbtnEdit" CommandName="Edit" runat="server" ImageUrl="~/Images/Edit.gif"
                                                                                                                ToolTip="Edit" Height="20px" Width="20px" />
                                                                                                        </ItemTemplate>
                                                                                                    </asp:TemplateField>
                                                                                                    <asp:TemplateField>
                                                                                                        <ItemTemplate>
                                                                                                            <asp:ImageButton ID="imggrpDelete" CommandName="Delete" runat="server" ImageUrl="~/Images/Delete.gif"
                                                                                                                ToolTip="Delete" AlternateText="Delete" />
                                                                                                        </ItemTemplate>
                                                                                                    </asp:TemplateField>
                                                                                                </Columns>
                                                                                            </asp:GridView>
                                                                                        </div>
                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </fieldset>
                                                                    </div>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td colspan="2" align="center">
                                                                    <asp:Button ID="btnNewSQL" OnClick="btnNew_Click" runat="Server" Text="New" CssClass="bluebtn"
                                                                        BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                                    <asp:Button ID="btnEditSQL" OnClick="btnEdit_Click" runat="Server" Text="Edit" CssClass="bluebtn"
                                                                        BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                                    <asp:Button ID="btnSaveSQL" OnClick="btnSave_Click" runat="Server" Text="Save" CssClass="bluebtn"
                                                                        BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                                    <asp:Button ID="BtnProToNtSQL" OnClick="btnProToNxt_Click" runat="Server" Text="Proceed To Next"
                                                                        CssClass="bluebtn135" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                                    </asp:Button>
                                                                    <asp:Button ID="btnDeleteSQL" OnClick="btnDelete_Click" runat="Server" Text="Delete"
                                                                        CssClass="bluebtn" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                                    </asp:Button>
                                                                    <asp:Button ID="btnCancelSQL" OnClick="btnCancel_Click" runat="server" Text="Cancel"
                                                                        CssClass="redbtn" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                                    </asp:Button>
                                                                    <asp:Button ID="btnBackSQL" OnClick="btnBack_Click" runat="server" Text="Back" CssClass="bluebtn"
                                                                        BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                        </asp:Panel>
                                    </ContentTemplate>
                                </ajaxToolkit:TabPanel>
                                <%-- <ajaxToolkit:TabPanel ID="AjaxTabReportHeaderConfig" runat="server" TabIndex="3">
                                    <HeaderTemplate>
                                        Report Header
                                    </HeaderTemplate>
                                    <ContentTemplate>
                                        <asp:Panel ID="PnlHeaderConfig" Height="440px" Width="600px" runat="server">
                                            <table border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF" style="width: 95%">
                                                <tr>
                                                    <td>
                                                        <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                    </td>
                                                    <td background="Images/cureve_03.jpg" align="left" style="width: 522px">
                                                        <div class="subTitle">
                                                            Header Details Configuration
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <img src="Images/cureve_05.jpg" width="14" height="25" alt="">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="100%" background="Images/cureve_06.jpg" valign="top">
                                                        <img src="Images/cureve_06.jpg" width="10" height="1" alt="">
                                                    </td>
                                                    <td align="center" valign="middle" style="width: 750px">
                                                        <div style="position: relative; width: 700px; height: 400px; overflow: scroll;" id="Div9"
                                                            runat="server" align="center">
                                                            <table border="0" cellpadding="2" cellspacing="2" width="100px">
                                                                <tbody>
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <asp:Label ID="lblRPTXML" runat="server" CssClass="label">Report Name</asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlrptxml" runat="server" Width="172px" CssClass="ddl" ToolTip="Please select Report Name"
                                                                                OnSelectedIndexChanged="ddlReportsxml_Selected" AutoPostBack="true" Enabled="false">
                                                                            </asp:DropDownList>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:Label ID="lblfields" runat="server" CssClass="label">Fields</asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="Label11" runat="server" CssClass="label">Condition</asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="Label12" runat="server" CssClass="label">Table Fields</asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="Label4" runat="server" CssClass="label">Default</asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:Label ID="Pan" runat="server" CssClass="label">PAN</asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlpan" runat="server" Width="172px" CssClass="ddl" ToolTip="PAN Number">
                                                                                <asp:ListItem>NO</asp:ListItem>
                                                                                <asp:ListItem>YES</asp:ListItem>
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddltablefields" runat="server" Width="172px" CssClass="ddl"
                                                                                ToolTip="">
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="txtpan" runat="server" AutoCompleteType="Disabled" Width="166px" CssClass="txt" ToolTip="" MaxLength="500"
                                                                                Height="14px" TextMode="MultiLine"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:Label ID="ResCode" runat="server" CssClass="label">Response code</asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="yesnorescode" runat="server" Width="172px" CssClass="ddl" ToolTip="Table Name">
                                                                                <asp:ListItem>NO</asp:ListItem>
                                                                                <asp:ListItem>YES</asp:ListItem>
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlrespcode" runat="server" Width="172px" CssClass="ddl" ToolTip="Table Name">
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="TextBox4" runat="server" Width="166px" CssClass="txt" ToolTip=""
                                                                                MaxLength="500" Height="14px" TextMode="MultiLine"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:Label ID="Refnum" runat="server" CssClass="label">Reference No</asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="yesnorefno" runat="server" Width="172px" CssClass="ddl" ToolTip="Table Name">
                                                                                <asp:ListItem>NO</asp:ListItem>
                                                                                <asp:ListItem>YES</asp:ListItem>
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlrefno" runat="server" Width="172px" CssClass="ddl" ToolTip="Table Name">
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="TextBox5" AutoCompleteType="Disabled" runat="server" Width="166px" CssClass="txt" ToolTip=""
                                                                                MaxLength="500" Height="14px" TextMode="MultiLine"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:Label ID="AmtSrc" runat="server" CssClass="label">Amount</asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlyesnoamtsrc" runat="server" Width="172px" CssClass="ddl"
                                                                                ToolTip="Table Name">
                                                                                <asp:ListItem>NO</asp:ListItem>
                                                                                <asp:ListItem>YES</asp:ListItem>
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlamount" runat="server" Width="172px" CssClass="ddl" ToolTip="Table Name">
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="TextBox6" AutoCompleteType="Disabled" runat="server" Width="166px" CssClass="txt" ToolTip=""
                                                                                MaxLength="500" Height="14px" TextMode="MultiLine"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:Label ID="NetworkName" runat="server" CssClass="label">Network Name</asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlyesnonetwrkname" runat="server" Width="172px" CssClass="ddl"
                                                                                ToolTip="Table Name">
                                                                                <asp:ListItem>NO</asp:ListItem>
                                                                                <asp:ListItem>YES</asp:ListItem>
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlnetwrkname" runat="server" Width="172px" CssClass="ddl"
                                                                                ToolTip="Table Name">
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="TextBox7" AutoCompleteType="Disabled" runat="server" Width="166px" CssClass="txt" ToolTip=""
                                                                                MaxLength="500" Height="14px" TextMode="MultiLine"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:Label ID="TxnType" runat="server" CssClass="label">Transaction Type</asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlyesnotxntype" runat="server" Width="172px" CssClass="ddl"
                                                                                ToolTip="Table Name">
                                                                                <asp:ListItem>NO</asp:ListItem>
                                                                                <asp:ListItem>YES</asp:ListItem>
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddltxntype" runat="server" Width="172px" CssClass="ddl" ToolTip="Table Name">
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="TextBox8"  AutoCompleteType="Disabled" runat="server" Width="166px" CssClass="txt" ToolTip=""
                                                                                MaxLength="500" Height="14px" TextMode="MultiLine"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:Label ID="MemBankName" runat="server" CssClass="label">Mem Bank Name</asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlyesnomembank" runat="server" Width="172px" CssClass="ddl"
                                                                                ToolTip="Table Name">
                                                                                <asp:ListItem>NO</asp:ListItem>
                                                                                <asp:ListItem>YES</asp:ListItem>
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlmembankname" runat="server" Width="172px" CssClass="ddl"
                                                                                ToolTip="Table Name">
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="TextBox9" AutoCompleteType="Disabled" runat="server" Width="166px" CssClass="txt" ToolTip=""
                                                                                MaxLength="500" Height="14px" TextMode="MultiLine"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:Label ID="valMem" runat="server" CssClass="label">Mem Resp Code</asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlynmemrescode" runat="server" Width="172px" CssClass="ddl"
                                                                                ToolTip="Table Name">
                                                                                <asp:ListItem>NO</asp:ListItem>
                                                                                <asp:ListItem>YES</asp:ListItem>
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="memrescode" runat="server" Width="172px" CssClass="ddl" ToolTip="Table Name">
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="TextBox10"  AutoCompleteType="Disabled" runat="server" Width="166px" CssClass="txt" ToolTip=""
                                                                                MaxLength="500" Height="14px" TextMode="MultiLine"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:Label ID="TxnFilterType" runat="server" CssClass="label">Txn Type Filter</asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlyntxnfiltype" runat="server" Width="172px" CssClass="ddl"
                                                                                ToolTip="Table Name">
                                                                                <asp:ListItem>NO</asp:ListItem>
                                                                                <asp:ListItem>YES</asp:ListItem>
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddltxntypefil" runat="server" Width="172px" CssClass="ddl"
                                                                                ToolTip="Table Name">
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="TextBox11" AutoCompleteType="Disabled" runat="server" Width="166px" CssClass="txt" ToolTip=""
                                                                                MaxLength="500" Height="14px" TextMode="MultiLine"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:Label ID="TxnNat" runat="server" CssClass="label">Txn Nature</asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlynTxnNat" runat="server" Width="172px" CssClass="ddl" ToolTip="Table Name">
                                                                                <asp:ListItem>NO</asp:ListItem>
                                                                                <asp:ListItem>YES</asp:ListItem>
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddltxnnature" runat="server" Width="172px" CssClass="ddl" ToolTip="Table Name">
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="TextBox12" runat="server" Width="166px" CssClass="txt" ToolTip=""
                                                                                MaxLength="500" Height="14px" TextMode="MultiLine"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:Label ID="ReconType" runat="server" CssClass="label">Reconcil Type</asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlynrecontype" runat="server" Width="172px" CssClass="ddl"
                                                                                ToolTip="Table Name">
                                                                                <asp:ListItem>NO</asp:ListItem>
                                                                                <asp:ListItem>YES</asp:ListItem>
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlrecontype" runat="server" Width="172px" CssClass="ddl" ToolTip="Table Name">
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="TextBox13" runat="server" Width="166px" CssClass="txt" ToolTip=""
                                                                                MaxLength="500" Height="14px" TextMode="MultiLine"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:Label ID="Device" runat="server" CssClass="label">Device Name</asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlynDevice" runat="server" Width="172px" CssClass="ddl" ToolTip="Table Name">
                                                                                <asp:ListItem>NO</asp:ListItem>
                                                                                <asp:ListItem>YES</asp:ListItem>
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddldevitype" runat="server" Width="172px" CssClass="ddl" ToolTip="Table Name">
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="TextBox14" AutoCompleteType="Disabled" runat="server" Width="166px" CssClass="txt" ToolTip=""
                                                                                MaxLength="500" Height="14px" TextMode="MultiLine"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:Label ID="TerminalID" runat="server" CssClass="label">Terminal Id</asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlynTerminalID" runat="server" Width="172px" CssClass="ddl"
                                                                                ToolTip="Table Name">
                                                                                <asp:ListItem>NO</asp:ListItem>
                                                                                <asp:ListItem>YES</asp:ListItem>
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlterminalid" runat="server" Width="172px" CssClass="ddl"
                                                                                ToolTip="Table Name">
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="TextBox15" AutoCompleteType="Disabled" runat="server" Width="166px" CssClass="txt" ToolTip=""
                                                                                MaxLength="500" Height="14px" TextMode="MultiLine"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:Label ID="MerchantCateway" runat="server" CssClass="label"> Merchant Category  </asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlynMerchantCate" runat="server" Width="172px" CssClass="ddl"
                                                                                ToolTip="Table Name">
                                                                                <asp:ListItem>NO</asp:ListItem>
                                                                                <asp:ListItem>YES</asp:ListItem>
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlmercgate" runat="server" Width="172px" CssClass="ddl" ToolTip="Table Name">
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="TextBox16" AutoCompleteType="Disabled" runat="server" Width="166px" CssClass="txt" ToolTip=""
                                                                                MaxLength="500" Height="14px" TextMode="MultiLine"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:Label ID="CurrencyCode" runat="server" CssClass="label">Currency Code </asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlyncurrcode" runat="server" Width="172px" CssClass="ddl"
                                                                                ToolTip="Table Name">
                                                                                <asp:ListItem>NO</asp:ListItem>
                                                                                <asp:ListItem>YES</asp:ListItem>
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlcurrencode" runat="server" Width="172px" CssClass="ddl"
                                                                                ToolTip="Table Name">
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="TextBox17" AutoCompleteType="Disabled" runat="server" Width="166px" CssClass="txt" ToolTip=""
                                                                                MaxLength="500" Height="14px" TextMode="MultiLine"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:Label ID="MerchantName" runat="server" CssClass="label">Merchant Name </asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlynMerchantName" runat="server" Width="172px" CssClass="ddl"
                                                                                ToolTip="Table Name">
                                                                                <asp:ListItem>NO</asp:ListItem>
                                                                                <asp:ListItem>YES</asp:ListItem>
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlmercname" runat="server" Width="172px" CssClass="ddl" ToolTip="Table Name">
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="txtdefault" AutoCompleteType="Disabled" runat="server" Width="166px" CssClass="txt" ToolTip=""
                                                                                MaxLength="500" Height="14px" TextMode="MultiLine"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:Label ID="OnOff" runat="server" CssClass="label">Online/Offline Transaction </asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlynOnOff" runat="server" Width="172px" CssClass="ddl" ToolTip="Table Name">
                                                                                <asp:ListItem>NO</asp:ListItem>
                                                                                <asp:ListItem>YES</asp:ListItem>
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlonofftxn" runat="server" Width="172px" CssClass="ddl" ToolTip="Table Name">
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="TextBox1" AutoCompleteType="Disabled" runat="server" Width="166px" CssClass="txt" ToolTip=""
                                                                                MaxLength="500" Height="14px" TextMode="MultiLine"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:Label ID="POSID" runat="server" CssClass="label">POS ID </asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlynPOSID" runat="server" Width="172px" CssClass="ddl" ToolTip="Table Name">
                                                                                <asp:ListItem>NO</asp:ListItem>
                                                                                <asp:ListItem>YES</asp:ListItem>
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlposid" runat="server" Width="172px" CssClass="ddl" ToolTip="Table Name">
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="TextBox3" runat="server" Width="166px" CssClass="txt" ToolTip=""
                                                                                MaxLength="500" Height="14px" TextMode="MultiLine"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:Label ID="DemInter" runat="server" CssClass="label">Intl/Domestic Transaction </asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlynDemInter" runat="server" Width="172px" CssClass="ddl"
                                                                                ToolTip="Table Name">
                                                                                <asp:ListItem>NO</asp:ListItem>
                                                                                <asp:ListItem>YES</asp:ListItem>
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlindotxn" runat="server" Width="172px" CssClass="ddl" ToolTip="Table Name">
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="TextBox18" AutoCompleteType="Disabled" runat="server" Width="166px" CssClass="txt" ToolTip=""
                                                                                MaxLength="500" Height="14px" TextMode="MultiLine"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:Label ID="DisputeStatus" runat="server" CssClass="label">Dispute Status  </asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlynDisputeStatus" runat="server" Width="172px" CssClass="ddl"
                                                                                ToolTip="Table Name">
                                                                                <asp:ListItem>NO</asp:ListItem>
                                                                                <asp:ListItem>YES</asp:ListItem>
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddldisstatus" runat="server" Width="172px" CssClass="ddl" ToolTip="Table Name">
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="TextBox19" AutoCompleteType="Disabled" runat="server" Width="166px" CssClass="txt" ToolTip=""
                                                                                MaxLength="500" Height="14px" TextMode="MultiLine"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:Label ID="ReasonCode" runat="server" CssClass="label">Reason Code</asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlynReasonCode" runat="server" Width="172px" CssClass="ddl"
                                                                                ToolTip="Table Name">
                                                                                <asp:ListItem>NO</asp:ListItem>
                                                                                <asp:ListItem>YES</asp:ListItem>
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlresoncode" runat="server" Width="172px" CssClass="ddl" ToolTip="Table Name">
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="TextBox20" AutoCompleteType="Disabled" runat="server" Width="166px" CssClass="txt" ToolTip=""
                                                                                MaxLength="500" Height="14px" TextMode="MultiLine"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                </tbody>
                                                            </table>
                                                        </div>
                                                    </td>
                                                    <td background="Images/cureve_08.jpg">
                                                        &nbsp;
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <img src="Images/cureve_11.jpg" width="10" height="15" alt="">
                                                    </td>
                                                    <td background="Images/cureve_12.jpg" style="width: 522px">
                                                        <img src="Images/cureve_12.jpg" width="1" height="15">
                                                    </td>
                                                    <td>
                                                        <img src="Images/cureve_14.jpg" width="14" height="15" alt="">
                                                    </td>
                                                </tr>
                                            </table>
                                            <table border="0" cellpadding="2" cellspacing="2">
                                                <tbody align="center">
                                                    <tr>
                                                        <td>
                                                            <asp:Button ID="BtnheadSav" OnClick="btnSave_Click" runat="Server" Text="Save" CssClass="bluebtn"
                                                                BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                        </td>
                                                        <td>
                                                            <asp:Button ID="btnheadPTN" OnClick="btnProToNxt_Click" runat="Server" Text="Proceed To Next"
                                                                CssClass="bluebtn135" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                            </asp:Button>
                                                        </td>
                                                        <td>
                                                            <asp:Button ID="BtnheadDte" OnClick="btnDelete_Click" runat="Server" Text="Delete"
                                                                CssClass="bluebtn" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                            </asp:Button>
                                                        </td>
                                                        <td>
                                                            <asp:Button ID="Btnheadcan" OnClick="btnCancel_Click" runat="server" Text="Cancel"
                                                                CssClass="redbtn" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                            </asp:Button>
                                                        </td>
                                                        <td>
                                                            <asp:Button ID="Btnheadbak" OnClick="btnBack_Click" runat="server" Text="Back" CssClass="bluebtn"
                                                                BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                        </td>
                                                    </tr>
                                                </tbody>
                                            </table>
                                        </asp:Panel>
                                    </ContentTemplate>
                                </ajaxToolkit:TabPanel>--%>
                                <ajaxToolkit:TabPanel ID="AjaxTabReportSQLConfig" runat="server" TabIndex="4">
                                    <HeaderTemplate>
                                        Report SQL
                                    </HeaderTemplate>
                                    <ContentTemplate>
                                        <asp:Panel ID="PnlSQL" Height="440px" Width="900px" runat="server">
                                            <table border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF" width="100%"
                                                align="center" style="margin-left: 200px;">
                                                <tr>
                                                    <td align="center">
                                                        <table border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF" width="50%" align="center">
                                                            <tr>
                                                                <td>
                                                                    <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                                </td>
                                                                <td background="Images/cureve_03.jpg" align="left" style="width: 522px">
                                                                    <div class="subTitle">
                                                                        Report-SQL Details
                                                                    </div>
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
                                                                    <table cellpadding="0" cellspacing="0" border="0">
                                                                        <tbody>
                                                                            <tr>
                                                                                <td align="right">
                                                                                    <asp:Label ID="lblRptName" runat="server" Text="Report Name" Width="92px" CssClass="lbl"></asp:Label>
                                                                                </td>
                                                                                <td>
                                                                                    <asp:DropDownList ID="ddlReportName" runat="server" Width="156px" CssClass="ddl"
                                                                                        Enabled="false">
                                                                                    </asp:DropDownList>
                                                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                        * </font>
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
                                                                <td background="Images/cureve_12.jpg" style="width: 522px">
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
                                                    <td colspan="2" align="center">
                                                        <asp:Button ID="btnNewRS" OnClick="btnNew_Click" runat="Server" Text="New" CssClass="bluebtn"
                                                            BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                        <asp:Button ID="btnEditRS" OnClick="btnEdit_Click" runat="Server" Text="Edit" CssClass="bluebtn"
                                                            BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                        <asp:Button ID="btnSaveRS" OnClick="btnSave_Click" runat="Server" Text="Finish" CssClass="bluebtn"
                                                            BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                        <asp:Button ID="btnDeleteRS" OnClick="btnDelete_Click" runat="Server" Text="Delete"
                                                            CssClass="bluebtn" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                        </asp:Button>
                                                        <asp:Button ID="btnCancelRS" OnClick="btnCancel_Click" runat="server" Text="Cancel"
                                                            CssClass="redbtn" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                        </asp:Button>
                                                        <asp:Button ID="btnBackRS" OnClick="btnBack_Click" runat="server" Text="Back" CssClass="bluebtn"
                                                            BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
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
    <asp:HiddenField ID="hfUpdateId" runat="server" />
</asp:Content>
