<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="C3RScreen.aspx.cs" Inherits="StarRecon.C3RScreen" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
<script type="text/javascript">
    function pageLoad() {
        $("#<%= txtFromDate.ClientID %>").unbind();
        $("#<%= txtFromDate.ClientID %>").datepicker();
        $("#<%= txtToDate.ClientID %>").unbind();
        $("#<%= txtToDate.ClientID %>").datepicker();
        $("#<%= txtFromDate.ClientID %>").keypress(function (event) { event.preventDefault(); });
        $("#<%= txtToDate.ClientID %>").keypress(function (event) { event.preventDefault(); });
    }
    </script>
   
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div>
                <center>
                    <div id="div3" style="position: absolute; top: 30px; height: 500px; overflow: auto;left:0px;
                        width: 980px;">
                        <center>
                            <div id="divMain" style="position: relative; top: 0px; left: 0px; height: 480px;
                                overflow: auto; width: 970px;">
                                <div id="divFilter" runat="server" style="width: 950px; position: relative; height: 75px;
                                    top: 8px;" align="center">
                                    <table bgcolor="#ffffff" border="0" cellpadding="0" cellspacing="0" width="850" align="center">
                                        <tbody>
                                            <tr>
                                                <td>
                                                    <img alt="" height="25" src="Images/cureve_01.jpg" width="10" />
                                                </td>
                                                <td align="left" background="Images/cureve_03.jpg" width="100%">
                                                    <div class="subTitle">
                                                        C3R Process
                                                    </div>
                                                </td>
                                                <td>
                                                    <img alt="" height="25" src="Images/cureve_05.jpg" width="14" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td background="Images/cureve_06.jpg" height="100%" valign="top">
                                                    <img alt="" height="1" src="Images/cureve_06.jpg" width="10" />
                                                </td>
                                                <td align="left" width="100%">
                                                    <table width="100%" border="0px">
                                                        <tr>
                                                            <td align="left" >
                                                                <asp:Label ID="lblFromDate" runat="server" Text="From Date" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td align="left" >
                                                                <asp:TextBox ID="txtFromDate" AutoCompleteType="Disabled" runat="server" CssClass="txt" Width="90px"></asp:TextBox>
                                                            </td>
                                                            <td align="left">
                                                                <asp:Label ID="lblToDate" runat="server" Text="To Date" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td align="left" >
                                                                <asp:TextBox ID="txtToDate" AutoCompleteType="Disabled" runat="server" CssClass="txt" Width="90px"></asp:TextBox>
                                                            </td>
                                                            <td align="left">
                                                                <asp:Label ID="lblTerminal" runat="server" Text="TerminalID" CssClass="lbl" />
                                                            </td>
                                                            <td align="left" >
                                                                <asp:DropDownList ID="ddlTerminalID" AutoPostBack="true" runat="server" Width="120px"
                                                                    CssClass="ddl" ToolTip="Terminal ID" OnSelectedIndexChanged="ddlTerminalID_SelectedIndexChanged">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <%--<tr>
                                            <td align="center" colspan="6">
                                                <asp:Button ID="btnFilter" runat="Server" BackColor="Transparent" BorderColor="Transparent"
                                                    BorderStyle="None" CssClass="bluebtn" OnClick="btnFilter_Click" Text="Filter"
                                                    ToolTip="Filter" />
                                            </td>
                                        </tr>--%>
                                                    </table>
                                                </td>
                                                <td background="Images/cureve_08.jpg">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <img alt="" height="15" src="Images/cureve_11.jpg" width="10" />
                                                </td>
                                                <td background="Images/cureve_12.jpg">
                                                    <img height="15" src="Images/cureve_12.jpg" width="1" />
                                                </td>
                                                <td>
                                                    <img alt="" height="15" src="Images/cureve_14.jpg" width="14" />
                                                </td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </div>
                                <div id="div2" runat="server" style="width: 950px; position: relative; height: 50px;
                                    top: 8px; border-left-width: 1px;border-bottom-color: #000000; " align="center" >
                                    <div style="position: absolute; height: 40px; top: 0px; left: 220px; width: 230px"
                                        id="Div1" runat="server" align="left">
                                        <asp:Panel runat="server" ID="PnlFilter" GroupingText="Filter Date" BackColor="White">
                                            <table bgcolor="#ffffff" border="0" cellpadding="0" cellspacing="0" width="100%">
                                                <tr>
                                                    <td align="left">
                                                        <asp:Label ID="lblFetchDate" runat="server" Text="FetchDate" CssClass="lbl" />
                                                    </td>
                                                    <td align="left">
                                                        <asp:DropDownList ID="ddlFetchDate" runat="server" Width="120px" CssClass="ddl" ToolTip="Fetch Date"
                                                            OnSelectedIndexChanged="ddlFetchDate_SelectedIndexChanged">
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                            </table>
                                        </asp:Panel>
                                    </div>
                                    <div id="divStatusList" style="position: absolute; left: 470px; top: 8px; overflow: auto;
                                        width: 230px; height: 40px;" runat="server">
                                        <table bgcolor="#ffffff" border="0" cellpadding="0" cellspacing="0" align="center">
                                            <tr>
                                                <td>
                                                    <asp:Button ID="btnFetch" runat="Server" BackColor="Transparent" BorderColor="Transparent"
                                                        BorderStyle="None" CssClass="bluebtn" Text="Fetch" ToolTip="Filter" OnClick="btnFetch_Click" />
                                                </td>
                                                <td>
                                                    <asp:Button ID="btnC3RFilter" runat="Server" BackColor="Transparent" BorderColor="Transparent"
                                                        BorderStyle="None" CssClass="bluebtn" Text="Filter" ToolTip="Filter" OnClick="btnC3RFilter_Click" />
                                                </td>
                                                <td>
                                                    <asp:Button ID="btnCancel" runat="Server" BackColor="Transparent" BorderColor="Transparent"
                                                        BorderStyle="None" CssClass="redbtn" Text="Cancel" ToolTip="Cancel" OnClick="btnCancel_Click" />
                                                </td>
                                            </tr>
                                        </table>
                                    </div>
                                </div>
                                <div style="border-top-width: 1px; border-left-width: 1px; border-left-color: #000000;
                                    border-bottom-width: 1px; border-bottom-color: #000000; color: #000000;
                                    border-top-color: #000000; position: relative;left:0px; top: 15px; height: 200px; width: 850px;
                                    background-color: transparent; border-right-width: 1px" id="divShowDisputeDetail"
                                    runat="server">
                                    <div id="divC3R" runat="server" style="overflow: auto; position: absolute; top: 0px;left:0px;
                                        width: 100%; height: 210px; border: solid 1px #147594;">
                                        <asp:GridView ID="grvC3RDetails" runat="server" Height="200px" AutoGenerateColumns="true"
                                            CellPadding="2" CssClass="gridStyle" GridLines="Vertical" OnSelectedIndexChanged="grvC3RDetails_SelectedIndexChanged">
                                            <RowStyle CssClass="gridRowStyle" />
                                            <SelectedRowStyle CssClass="gridSelectedRowStyle" />
                                            <HeaderStyle CssClass="gridHeaderRowStyle" Font-Size="Smaller" Height="20px" />
                                            <AlternatingRowStyle CssClass="girdAlternatingRowStyle" />
                                        </asp:GridView>
                                    </div>
                                </div>
                            </div>
                        </center>
                    </div>
                </center>
            </div>
            
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
