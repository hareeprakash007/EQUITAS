<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" 
    CodeBehind="SettlementStatementProcess.aspx.cs" Inherits="StarRecon.SettlementStatementProcess" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript">
    function pageLoad() {
        $("#<%= txtSettleDate.ClientID %>").unbind();
        $("#<%= txtSettleDate.ClientID %>").datepicker();
        $("#<%= txtSettleDate.ClientID %>").keypress(function (event) { event.preventDefault(); });

        var Msg = '';
        var Count = 1;
        if ($("#<%= ddlFinName.ClientID %>").val() == "0") {
            Msg = Msg + Count + '. Select Financial Name.' + '\n';
            Count++;
        }
        $("#<%= btnSettlementStatementFind.ClientID %>").click(function () {
            var Msg = '';
            var Count = 1;
            if ($("#<%= ddlSelectNetworkType.ClientID %>").val() == "0") {
                Msg = Msg + Count + '. Select Network Type.' + '\n';
                Count++;
            }
            if ($("#<%= ddlSettlementType.ClientID %>").val() == "0") {
                Msg = Msg + Count + '. Select Settlement Type.' + '\n';
                Count++;
            }
            if ($("#<%= txtSettleDate.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Enter txt Settlement Date.' + '\n';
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
                        Settlement Statement Process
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
                                            <td align="center" style="padding-left:10px;">
                                                <table>
                                                    <tbody>
                                                        <tr>
                                                            <td style="padding-left:15px;">
                                                                <asp:Label ID="lblFName" runat="server" Text="Financial Name" CssClass="lbl" />
                                                            </td>
                                                            <td style="padding-left:10px;">
                                                                <asp:DropDownList ID="ddlFinName" runat="server" Width="155px" CssClass="ddl" ToolTip="Financial Name"
                                                                                        AutoPostBack="True" OnSelectedIndexChanged="ddlFinName_SelectedIndexChanged">
                                                                                    </asp:DropDownList>
                                                                                   
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                           <td style="padding-left:15px;">
                                                                <asp:Label ID="lblSettlementStatementNetworkName" runat="server" Text="Network Name" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td style="padding-left:10px;">
                                                                <asp:DropDownList ID="ddlSelectNetworkType" runat="server" Width="155px" CssClass="ddl" ToolTip="Network Type"
                                                                                        >
                                                                                    </asp:DropDownList>
                                                                                   
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                           <td style="padding-left:15px;">
                                                                <asp:Label ID="lblSettlementType" runat="server" Text="Settlement Type" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td style="padding-left:10px;">
                                                                <asp:DropDownList ID="ddlSettlementType" runat="server" Width="155px" CssClass="ddl" ToolTip="Network Type"
                                                                                        >
                                                                                        <asp:ListItem Text="--Select--"></asp:ListItem>
                                                                        <asp:ListItem Text="ATM"></asp:ListItem>
                                                                        <asp:ListItem Text="POS"></asp:ListItem>
                                                                                    </asp:DropDownList>
                                                                                    
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                           <td style="padding-left:15px;">
                                                                <asp:Label ID="lblSettleDate" runat="server" Text="Settlement Date (dd/MM/yy)" CssClass="lbl" ToolTip="Settlement Date"></asp:Label>
                                                            </td>
                                                            <td style="padding-left:10px;">
                                                               <asp:TextBox ID ="txtSettleDate" runat="server" CssClass="txt" Width="155px" ToolTip="Settlement Date"></asp:TextBox>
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
                                                <asp:Button ID="btnSettlementStatementFind" OnClick="btnSettlementStatementFind_Click"
                                                            runat="Server" Text="Find" CssClass="bluebtn" BackColor="Transparent" BorderStyle="None"
                                                            BorderColor="Transparent"></asp:Button>
                                                        <asp:Button ID="btnSettlementStatementCancel" OnClick="btnSettlementStatementCancel_Click"
                                                            runat="server" Text="Cancel" CssClass="redbtn" BackColor="Transparent" BorderStyle="None"
                                                            BorderColor="Transparent"></asp:Button>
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
