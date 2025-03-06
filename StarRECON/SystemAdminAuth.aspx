<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="SystemAdminAuth.aspx.cs" Inherits="StarRecon.SystemAdminAuth" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" language="javascript">
        function pageLoad() {
            $("#<%= txtOtpCode.ClientID %>").attr('maxlength', '6');

            $("#<%= txtOtpCode.ClientID %>").keypress(function (event) {
                return isNumeric("#<%= txtOtpCode.ClientID %>", event);
            });

            $("#<%= btnVerify.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= txtOtpCode.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please Enter the OTP.' + '\n';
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
    <asp:UpdatePanel ID="UpdatePanelMBC" runat="server">
        <ContentTemplate>
            <center>
                <table style="height: 50%; width: 100%;" border="0">
                    <tr>
                        <td style="width: 100%;" align="left">
                            <ajaxToolkit:TabContainer ID="ajaxTabContainer" AutoPostBack="True" TabIndex="0"
                                CssClass="fancy fancy-blue" runat="server">
                                <ajaxToolkit:TabPanel ID="AjaxTabPanelPwdConfig" TabIndex="1" runat="server">
                                    <HeaderTemplate>
                                        System Admin Authentication
                                    </HeaderTemplate>
                                    <ContentTemplate>
                                        <asp:Panel ID="PnlPwdConfig" Height="400px" runat="server">
                                            <center>
                                                <table cellspacing="0" cellpadding="0" bgcolor="#ffffff" border="0" style="height: 60%;
                                                    width: 40%;" align="center">
                                                    <tbody>
                                                        <tr>
                                                            <td>
                                                                <br /><br /><br />
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <img height="25" alt="" src="Images/cureve_01.jpg" width="10" />
                                                            </td>
                                                            <td align="left" width="100%" style="background-image: url(Images/cureve_03.jpg);
                                                                background-repeat: repeat-x">
                                                            </td>
                                                            <td style="width: 15px">
                                                                <img height="25px" alt="" src="Images/cureve_05.jpg" width="10" />
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="height: 35px" valign="top" background="Images/cureve_06.jpg">
                                                                <img height="1" alt="" src="Images/cureve_06.jpg" width="10" />
                                                            </td>
                                                            <td style="height: 35px" align="center">
                                                                <table width="100%" height="60%">
                                                                    <tbody>
                                                                    <tr>
                                                                        <td>
                                                                            <br /><br /><br />
                                                                        </td>
                                                                    </tr>
                                                                        <tr align="left">
                                                                            <% if(isSuperAdminAuthenticated) { %>
                                                                                <td style="text-align:center">
                                                                                    You're authenticated
                                                                                </td>

                                                                            <% } else { %>
                                                                            <td width="25%" style="text-align: center;">
                                                                                <asp:Label ID="lblMinLen" runat="server" Text="Enter OTP Code" CssClass="lbl"></asp:Label>
                                                                            </td>
                                                                            <td width="25%" align="center">
                                                                                <asp:TextBox ID="txtOtpCode" TabIndex="2" runat="server" CssClass="txt" MaxLength="6"  autocomplete="off"></asp:TextBox>
                                                                            </td>
                                                                            <% } %>
                                                                        </tr>
                                                                         <tr>
                                                                        <td>
                                                                            <br /><br /><br />
                                                                        </td>
                                                                    </tr>
                                                                    </tbody>
                                                                </table>
                                                            </td>
                                                            <td style="width: 15px; height: 35px" background="Images/cureve_08.jpg">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="height: 15px">
                                                                <img height="15" alt="" src="Images/cureve_11.jpg" width="10" />
                                                            </td>
                                                            <td style="height: 15px" background="Images/cureve_12.jpg">
                                                                <img height="15" src="Images/cureve_12.jpg" width="1" />
                                                            </td>
                                                            <td style="width: 15px; height: 15px">
                                                                <img height="15" alt="" src="Images/cureve_14.jpg" width="14" />
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="2" align="center">
                                                                <% if(!isSuperAdminAuthenticated) { %>
                                                                <asp:Button ID="btnVerify" runat="server" BackColor="Transparent" BorderColor="Transparent"
                                                                    BorderStyle="None" CssClass="bluebtn" Text="Verify" OnClick="btnVerify_Click" />
                                                                <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="redbtn" BackColor="Transparent"
                                                                    BorderStyle="None" BorderColor="Transparent" OnClick="btnCancel_Click" />
                                                                <% } else { %>

                                                                <asp:Button ID="btnExit" runat="server" Text="Exit" CssClass="redbtn" BackColor="Transparent"
                                                                    BorderStyle="None" BorderColor="Transparent" OnClick="btnExit_Click" />
                                                                <% } %>
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </center>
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
