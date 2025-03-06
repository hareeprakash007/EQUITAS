<%@ Page Title="StarRECON" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="ATMEJRenaming.aspx.cs" Inherits="StarRECON.ATMEJRenaming" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript" language="javascript">
        function pageLoad() {
            $("#<%= txtdate.ClientID %>").unbind();
            $("#<%= txtdate.ClientID %>").datepicker();
            $("#<%= txtdate.ClientID %>").keypress(function (event) { event.preventDefault(); });
            $("#<%= btnProcess.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if (document.getElementById('<%= ddltxntype.ClientID %>').value == "0") {
                    Msg = Msg + Count + '. Select Txn Type\n';
                    Count++;
                }
                if ($("#<%= txtdate.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please Select the Date.' + '\n';
                    Count++;
                }
                if (Msg != '') {
                    document.getElementById('tdProgress').style.display = 'none';
                    alert(Msg);
                    return false;
                }
                else
                    return true;
            });
        }

        function FireServerClick() {
            document.getElementById('tdProgress').style.display = 'inline';

        }
        
    </script>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table border="0" cellpadding="0" cellspacing="0" align="center" width="100%">
                <tr>
                    <td align="center">
                        <asp:Label ID="lblMsg" runat="server" Text="" CssClass="lblAlert"></asp:Label>
                    </td>
                </tr>
            </table>
            <table class="ContainerWrapper" style="height: 100%;" cellpadding="2" cellspacing="0">
                <tr class="ContainerHeader">
                    <td align="center">
                        File Renaming Details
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
                                                <table cellpadding="0" cellspacing="4" style="width: 100%; height: 100%;" border="0">
                                                    <tbody>
                                                        <tr>
                                                            <td style="padding-left: 100px;">
                                                                <asp:Label ID="Label1" runat="server" Text="Transcation Type" CssClass="lbl" />
                                                            </td>
                                                            <td>
                                                                <asp:DropDownList ID="ddltxntype" runat="server" Width="185px" CssClass="ddl" ToolTip="Transcation Type"
                                                                    OnSelectedIndexChanged="ddltxntype_SelectedIndexChanged" AutoPostBack="true">
                                                                    <asp:ListItem Value="0">---Select---</asp:ListItem>
                                                                    <%-- <asp:ListItem Value="1">ATM/POS</asp:ListItem>
                                                                <asp:ListItem Value="2">NOSTRO</asp:ListItem>--%>
                                                                    <asp:ListItem Value="1">ENS</asp:ListItem>
                                                                    <asp:ListItem Value="2">RTGS</asp:ListItem>
                                                                    <asp:ListItem Value="3">CHEQUE</asp:ListItem>
                                                                    <%--<asp:ListItem Value="4">GIZEPAY</asp:ListItem>
                                                                    <asp:ListItem Value="5">TOPUP</asp:ListItem>
                                                                    <asp:ListItem Value="6">ENS STATEMENT</asp:ListItem>
                                                                    <asp:ListItem Value="7">P2P</asp:ListItem>
                                                                    <asp:ListItem Value="8">ADVICE & PAYMENT</asp:ListItem>
                                                                    <asp:ListItem Value="9">PAYMENT GATEWAY</asp:ListItem>
                                                                    <asp:ListItem Value="10">NOSTRO</asp:ListItem>
                                                                    <asp:ListItem Value="11">BILLPAY</asp:ListItem>
                                                                    <asp:ListItem Value="12">ENSDISPUT</asp:ListItem>
                                                                    <asp:ListItem Value="13">CBSNOSTRO</asp:ListItem>
                                                                    <asp:ListItem Value="14">CASHGO</asp:ListItem>
                                                                    <asp:ListItem Value="15">Prepaid</asp:ListItem>
                                                                    <asp:ListItem Value="16">Prepaid_LOAD</asp:ListItem>
                                                                    <asp:ListItem Value="17">SWIFT_FILE</asp:ListItem>--%>
                                                                </asp:DropDownList>
                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                    * </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 100px;">
                                                                <asp:Label ID="lblSourcePath" runat="server" Text="Date" CssClass="lbl" />
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtdate" runat="server" CssClass="txt" ToolTip="Date"></asp:TextBox><font
                                                                    style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;"> *
                                                                </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 100px;">
                                                                <asp:Label ID="Label4" runat="server" Text="File Upload" CssClass="lbl" />
                                                            </td>
                                                            <td>
                                                                <asp:FileUpload ID="fileUpload1" runat="server" Enabled="false" />
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="2" align="center">
                                                                <asp:Button ID="btnProcess" runat="Server" Text="Process" CssClass="bluebtn" BackColor="transparent"
                                                                    BorderStyle="None" BorderColor="transparent" OnClick="btnProcess_Click" OnClientClick="FireServerClick();">
                                                                </asp:Button>
                                                            </td>
                                                        </tr>
                                                        <tr style="display: none" id="tdProgress">
                                                            <td colspan="2" align="center">
                                                                <img src="Images/HorizandalProgress.gif" alt="Progress" />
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
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnProcess" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
