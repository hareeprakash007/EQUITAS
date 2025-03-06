<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" 
        CodeBehind="MerchantWiseSettlementProcess.aspx.cs" Inherits="StarRecon.MerchantWiseSettlementProcess" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript" language="javascript">
        function pageLoad() {
            $("#<%= txtFromSettleProcessDate.ClientID %>").unbind();
            $("#<%= txtFromSettleProcessDate.ClientID %>").datepicker();
            $("#<%= txtToSettleProcessDate.ClientID %>").unbind();
            $("#<%= txtToSettleProcessDate.ClientID %>").datepicker();
            $("#<%= txtFromSettleProcessDate.ClientID %>").keypress(function (event) { event.preventDefault(); });
            $("#<%= txtToSettleProcessDate.ClientID %>").keypress(function (event) { event.preventDefault(); });

            $("#<%= btnSettlementResetProcess.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= ddlSelectNetworkType.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please select the Network Type' + '\n';
                    Count++;
                }
                if ($("#<%= ddlSettlementProcess.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please select the Settlement Process' + '\n';
                    Count++;
                }
                if ($("#<%= txtFromSettleProcessDate.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter txt From Settle Process Date.' + '\n';
                    Count++;
                }
                if ($("#<%= txtToSettleProcessDate.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter txt To Settle Process Date.' + '\n';
                    Count++;
                }
                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                    return true;
            });

            $("#<%= btnSettlementProcess.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= ddlSelectNetworkType.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please select the Network Type' + '\n';
                    Count++;
                }
                if ($("#<%= ddlSettlementProcess.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please select the Settlement Process' + '\n';
                    Count++;
                }
                if ($("#<%= txtFromSettleProcessDate.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter txt From Settle Process Date.' + '\n';
                    Count++;
                }
                if ($("#<%= txtToSettleProcessDate.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter txt To Settle Process Date.' + '\n';
                    Count++;
                }
                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                    return true;
            });

            $("#<%= btnSettlementViewReport.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= ddlSelectNetworkType.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please select the Network Type' + '\n';
                    Count++;
                }
                if ($("#<%= ddlSettlementProcess.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please select the Settlement Process' + '\n';
                    Count++;
                }
                if ($("#<%= txtFromSettleProcessDate.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter txt From Settle Process Date.' + '\n';
                    Count++;
                }
                if ($("#<%= txtToSettleProcessDate.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter txt To Settle Process Date.' + '\n';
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
            <table class="ContainerWrapper" style="height: 100%;" border="0px solid #000001;"
                cellpadding="2" cellspacing="0">
                <tr class="ContainerHeader">
                    <td align="center">
                        Settlement Process
                    </td>
                </tr>
                <tr>
                    <td class="ContainerMargin">
                        <table class="Container" cellpadding="0" cellspacing="4" width="100%" border="0">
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
                                            <td align="center" style="padding-left: 10px;">
                                                <table>
                                                    <tbody>
                                                        <tr style="background-color: #2F90AF;">
                                                            <td style="padding-left: 15px;">
                                                                <asp:Label ID="lblFinName" ForeColor="ActiveCaptionText" runat="server" Text="Financial Name"
                                                                    CssClass="lbl" Font-Bold="True"></asp:Label>
                                                            </td>
                                                            <td style="padding-left: 15px;">
                                                                <asp:Label ID="lblSettlementProcess" ForeColor="ActiveCaptionText" runat="server"
                                                                    Text="Settlement Process" CssClass="lbl" Font-Bold="True"></asp:Label>
                                                            </td>
                                                            <td style="padding-left: 15px;">
                                                                <asp:Label ID="lblSelectNetworkType" ForeColor="ActiveCaptionText" runat="server"
                                                                    Text="Select Network Type" CssClass="lbl" Font-Bold="True"></asp:Label>
                                                            </td>
                                                            <td style="padding-left: 15px;">
                                                                <asp:Label ID="lblFromSettleProcessDate" ForeColor="ActiveCaptionText" runat="server"
                                                                    Text="From Date(dd/MM/yy)" CssClass="lbl" Font-Bold="True"></asp:Label>
                                                            </td>
                                                            <td style="padding-left: 15px;">
                                                                <asp:Label ID="lblToSettleProcessDate" runat="server" Text="To Date(dd/MM/yy)" CssClass="lbl"
                                                                    align="left" Font-Bold="True" ForeColor="ActiveCaptionText"></asp:Label>
                                                            </td>
                                                        </tr>
                                                        <tr style="height: 30px; background-color: #CAEFFF;">
                                                            <td style="padding-left: 15px;">
                                                                <asp:DropDownList ID="ddlFinName" runat="server" Width="120px" CssClass="ddl" ToolTip="Financial Name"
                                                                    AutoPostBack="True" Enabled="false">
                                                                </asp:DropDownList>
                                                            </td>
                                                            <td style="padding-left: 15px;">
                                                                <asp:DropDownList ID="ddlSettlementProcess" runat="server" Width="150px" CssClass="ddl"
                                                                    ToolTip="Device Type" AutoPostBack="true" OnSelectedIndexChanged="ddlSettlementProcess_SelectedIndexChanged">
                                                                    <asp:ListItem Text="--Select--"></asp:ListItem>
                                                                    <asp:ListItem Text="ATM"></asp:ListItem>
                                                                    <asp:ListItem Text="POS"></asp:ListItem>
                                                                </asp:DropDownList>
                                                            </td>
                                                            <td style="padding-left: 15px;">
                                                                <asp:DropDownList ID="ddlSelectNetworkType" Width="150px" runat="server" CssClass="ddl">
                                                                </asp:DropDownList>
                                                            </td>
                                                            <td style="padding-left: 15px;">
                                                                <asp:TextBox ID="txtFromSettleProcessDate" runat="server" CssClass="txt" Width="150px"
                                                                    ToolTip="From Settlement Date" MaxLength="10"></asp:TextBox>
                                                            </td>
                                                            <td style="padding-left: 15px;">
                                                                <asp:TextBox ID="txtToSettleProcessDate" runat="server" CssClass="txt" Width="150px"
                                                                    ToolTip="To Settlement Date" MaxLength="10"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 20%" colspan="5">
                                                                <div style="height: 90px; border: 0px solid #000001;">
                                                                    <br />
                                                                    <br />
                                                                    <center>
                                                                        <asp:Label ID="lblSettlementProcessStatus" runat="server" Text="" CssClass="lbl"
                                                                            Font-Bold="True" ForeColor="Maroon" Font-Size="15"></asp:Label>
                                                                    </center>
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
                                        <tr>
                                            <td colspan="3" align="center">
                                                <asp:Button ID="btnSettlementProcess" runat="Server" Text="Process" CssClass="bluebtn90"
                                                    BackColor="Transparent" BorderStyle="None" BorderColor="Transparent" OnClick="btnSettlementProcess_Click">
                                                </asp:Button>
                                                <asp:Button ID="btnSettlementResetProcess" runat="Server" Text="Reset Process" CssClass="bluebtn90"
                                                    BackColor="Transparent" BorderStyle="None" BorderColor="Transparent" OnClick="btnSettlementResetProcess_Click">
                                                </asp:Button>
                                                <asp:Button ID="btnSettlementViewReport" runat="Server" Text="View Report" CssClass="bluebtn90"
                                                    BackColor="Transparent" BorderStyle="None" BorderColor="Transparent" OnClick="btnSettlementViewReport_Click">
                                                </asp:Button>
                                                <asp:Button ID="btnSettlementCancel" runat="Server" Text="Cancel" CssClass="redbtn"
                                                    BackColor="Transparent" BorderStyle="None" BorderColor="Transparent" OnClick="btnSettlementCancel_Click">
                                                </asp:Button>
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
