<%@ Page Title="" Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage.Master"
    CodeBehind="SettlementProcess.aspx.cs" Inherits="StarRecon.SettlementProcess" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div id="DivMain" style="overflow: auto; position: relative; width: 70%; left: 15%;
                margin-top: 10px;" align="center">
                <table class="ContainerWrapper" style="height: 100%;" cellpadding="2" cellspacing="0">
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
                                        <iframe id="ReconcileFrame" frameborder="0" height="0" width="0" scrolling="no" runat="server"
                                            src="ReconcileBtn.aspx"></iframe>
                                        <asp:DropDownList ID="ddlFinName" runat="server" Width="156px" CssClass="ddl" ToolTip="Financial Name"
                                            AutoPostBack="true" OnSelectedIndexChanged="ddlFinName_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                            </table>
                            <table class="Container" cellpadding="0" cellspacing="4" width="100%" border="0">
                                <tr style="display: none">
                                    <td>
                                        <asp:Label ID="lblFinID" runat="server" Text="Financial ID" Width="70px" CssClass="lbl"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtFinID" runat="server" Width="150px" CssClass="txt" ReadOnly="true"
                                            ToolTip="Financial ID"></asp:TextBox>
                                        <asp:HiddenField ID="HReason" runat="server" />
                                        <asp:HiddenField ID="HRemarks" runat="server" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="lblReason" runat="server" Text="Reason" Width="70px" CssClass="lbl"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="ddlReason" runat="server" CssClass="ddl" Width="156px">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="lblRemarks" runat="server" Text="Remarks" Width="70px" CssClass="lbl"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtRemarks" runat="server" Style="text-transform: uppercase;" autocomplete="off"
                                            CssClass="txt" ToolTip="Remarks" onkeypress="return isAlphabetic(this,event);"
                                            MaxLength="300" TextMode="MultiLine" Height="20px"></asp:TextBox>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
                <table class="ContainerWrapper" style="height: 100%;" cellpadding="2" cellspacing="0">
                    <tr class="ContainerHeader">
                        <td align="center">
                            Select Date(s) for Settlement Process
                        </td>
                    </tr>
                    <tr>
                        <td class="ContainerMargin">
                            <table class="Container" cellpadding="0" cellspacing="4" width="100%" border="0">
                                <tr>
                                    <td align="center">
                                        <div id="divSettlementDate" runat="server" class="divReconcilearea">
                                            <asp:CheckBoxList ID="chkSettlementFileDateProcess" runat="server" CssClass="cbl" AutoPostBack="true"
                                                RepeatColumns="4" RepeatDirection="Vertical" OnSelectedIndexChanged="chkSettlementFileDateProcess_SelectedIndexChanged">
                                            </asp:CheckBoxList>
                                        </div>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
                <table class="ContainerWrapper" style="height: 100%;" cellpadding="2" cellspacing="0">
                    <tr>
                        <td align="center">
                            <table>
                                <tr >
                                    <td width="50%" align="center">
                                        <asp:Button ID="btnProcess" runat="Server" Text="Process" CssClass="bluebtn" BackColor="Transparent"
                                            BorderStyle="None"  BorderColor="Transparent" OnClick="btnProcess_Click"></asp:Button>
                                    </td>
                                    <td width="50%" align="center">
                                        <asp:Button ID="btnCancel" runat="Server" Text="Cancel" CssClass="redbtn" BackColor="Transparent"
                                            BorderStyle="None"  BorderColor="Transparent" OnClick="btnCancel_Click"></asp:Button>
                                    </td>
                                    <td width="32%">
                                        <asp:Button ID="btnFileGen" runat="Server" Text="File Gen" CssClass="bluebtn" BackColor="Transparent"
                                            BorderStyle="None" BorderColor="Transparent" Visible="false"></asp:Button>
                                    </td>
                                    <td width="32%">
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </div>
            <div id="Div2" runat="server" style="position: absolute; top: 130px; left: 140px;
                width: 600px; height: 40px;" align="center">
                <table>
                    <tr>
                        <td align="center">
                            <asp:Label ID="lblSettlementVal" runat="server" Text="" CssClass="lbl" Height="30px"
                                Width="461px" Font-Bold="True" Font-Size="13pt"></asp:Label>
                        </td>
                    </tr>
                </table>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
