<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="Config_SFTP.aspx.cs" Inherits="StarRECON.Config_SFTP" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript" language="javascript">
        function disableautocompletion(id) {
            var catchControl = document.getElementById(id);
            catchControl.setAttribute("autocomplete", "off");

        }
        function pageLoad() {
            $("#<%= btnSubmit.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= txtIPAddress.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter SFTP Server IP Address.' + '\n';
                    Count++;
                }
                if ($("#<%= txtSFTPUsername.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter SFTP Username.' + '\n';
                    Count++;
                }
                if ($("#<%= txtPassword.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter SFTP Password.' + '\n';
                    Count++;
                }
                if ($("#<%= txtSFTPFilePath.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter SFTP Server Source Path.' + '\n';
                    Count++;
                }
                if ($("#<%= txtStarRECONPath.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter StarRECON Destination Path.' + '\n';
                    Count++;
                }
                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                    return true;
            });

            $("#<%= Btnupdate.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= txtIPAddress.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter SFTP Server IP Address.' + '\n';
                    Count++;
                }
                if ($("#<%= txtSFTPUsername.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter SFTP Username.' + '\n';
                    Count++;
                }
                if ($("#<%= txtPassword.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter SFTP Password.' + '\n';
                    Count++;
                }
                if ($("#<%= txtSFTPFilePath.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter SFTP Server Source Path.' + '\n';
                    Count++;
                }
                if ($("#<%= txtStarRECONPath.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter StarRECON Destination Path.' + '\n';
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
            <table border="0" cellpadding="0" cellspacing="0" align="center" width="100%">
                <tr>
                    <td align="center">
                        <asp:Label ID="lblMsg" runat="server" Text="" CssClass="lbl" Height="30px" Width="861px"
                            Font-Bold="True" Font-Size="13pt" ForeColor="Green"></asp:Label>
                    </td>
                </tr>
            </table>
            <table class="ContainerWrapper" style="height: 100%;" cellpadding="2" cellspacing="0">
                <tr class="ContainerHeader">
                    <td align="center">
                        SFTP Server Configuration Details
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
                                                                <asp:Label ID="lblSFTPServerIP" runat="server" Text="IP Address" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td style="width: 40%;">
                                                                <asp:TextBox ID="txtIPAddress" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="Pan"></asp:TextBox><font style="color: Red; font-weight: bold;
                                                                        font-size: 11px; font-family: Verdana;"> * </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 35%; padding-left: 25px;">
                                                                <asp:Label ID="lblSFTPUserName" runat="server" Text="User Name" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td style="width: 40%;">
                                                                <asp:TextBox ID="txtSFTPUsername" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="Pan"></asp:TextBox><font style="color: Red; font-weight: bold;
                                                                        font-size: 11px; font-family: Verdana;"> * </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblPassword" runat="server" Text="Password" CssClass="lbl" />
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtPassword" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="Txn Date" TextMode="Password"></asp:TextBox><font style="color: Red;
                                                                        font-weight: bold; font-size: 11px; font-family: Verdana;"> * </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblFilePath" runat="server" Text="Source File Path" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtSFTPFilePath" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="SFTP File Path"></asp:TextBox><font style="color: Red; font-weight: bold;
                                                                        font-size: 11px; font-family: Verdana;"> * </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblDestPath" runat="server" Text="StarRECON File Path" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtStarRECONPath" Text="C:\inetpub\wwwroot\StarRECON\Files\Extraction\Files"
                                                                    runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="SFTP File Path"></asp:TextBox><font style="color: Red; font-weight: bold;
                                                                        font-size: 11px; font-family: Verdana;"> * </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="Label1" runat="server" CssClass="lbl" Text="Status"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:RadioButtonList ID="rblSFTPStatus" runat="server" CssClass="rbl" ToolTip="SFTP"
                                                                    RepeatDirection="Horizontal">
                                                                    <asp:ListItem Text="YES" Value="Y" Selected="True"></asp:ListItem>
                                                                    <asp:ListItem Text="NO" Value="N"></asp:ListItem>
                                                                </asp:RadioButtonList>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblremarks" runat="server" Text="Remarks" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtRemarks" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="SFTP Remarks"></asp:TextBox>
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
                                                <asp:Button ID="btnSubmit" OnClick="btnSubmit_Click" runat="Server" Text="Submit"
                                                    CssClass="bluebtn" BackColor="transparent" BorderStyle="None" BorderColor="transparent">
                                                </asp:Button>
                                                <asp:Button ID="Btnupdate" OnClick="Btnupdate_Click" runat="Server" Text="Update"
                                                    CssClass="bluebtn" BackColor="transparent" BorderStyle="None" BorderColor="transparent">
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
