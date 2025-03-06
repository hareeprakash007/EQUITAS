<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage.Master"
    EnableEventValidation="false" CodeBehind="IMPS.aspx.cs" Inherits="StarRecon.IMPS" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript">



        function FireServerClick() {
            document.getElementById('tdProgress').style.display = 'inline';
            document.getElementById('<%=btnBrowseClick.ClientID %>').click();
        }
        function pageLoad() {

        }
    </script>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table cellpadding="0" cellspacing="0" border="0" align="center" width="100%">
                <tr>
                    <td align="center">
                        <asp:Label ID="lblExtractUploadVal" runat="server" Text="" CssClass="lbl" Font-Bold="True"
                            Font-Size="13pt"></asp:Label>
                    </td>
                </tr>
            </table>
            <table bgcolor="#ffffff" border="0" cellpadding="5" cellspacing="5" style="width: 100%;
                height: 95%;">
                <tbody>
                    <tr>
                        <td>
                            <table class="ContainerWrapper" border="0px solid #000001;" cellpadding="2" cellspacing="0"
                                width="100%">
                                <tr class="ContainerHeader">
                                    <td align="center">
                                        Daily Settlement Statement Upload
                                    </td>
                                </tr>
                                <tr>
                                    <td class="ContainerMargin">
                                        <table class="Container" cellpadding="0" cellspacing="4" width="100%" border="0">
                                            <tr>
                                                <td style="height: 100%; width: 100%;">
                                                    <table cellpadding="0" cellspacing="0" border="0" align="center" width="100%">
                                                        <tbody>
                                                            <tr>
                                                                <td align="left" style="vertical-align: middle;" width="100%">
                                                                    <table bgcolor="#ffffff" border="0" cellpadding="0" cellspacing="0" style="height: 100%;
                                                                        width: 100%;">
                                                                        <tbody>
                                                                            <tr>
                                                                                <td>
                                                                                    <img alt="" height="25" src="Images/cureve_01.jpg" width="10" style="vertical-align: top" />
                                                                                </td>
                                                                                <td align="left" background="Images/cureve_03.jpg" width="100%" style="vertical-align: top;">
                                                                                    <div class="subTitle">
                                                                                        Select File(s)</div>
                                                                                </td>
                                                                                <td>
                                                                                    <img alt="" height="25" src="Images/cureve_05.jpg" width="14" style="vertical-align: top;" />
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td background="Images/cureve_06.jpg" height="100%" valign="top">
                                                                                    <img alt="" height="1" src="Images/cureve_06.jpg" width="10" style="vertical-align: top;" />
                                                                                </td>
                                                                                <td align="left" style="vertical-align: middle;" width="100%">
                                                                                    <asp:FileUpload ID="BrowseFile" runat="server" multiple="true" Font-Names="Verdana"
                                                                                        Font-Size="11px" Width="150px" size="65" onchange="FireServerClick();" />
                                                                                    <asp:Button ID="btnBrowseClick" runat="server" Style="display: none;" OnClick="btnBrowseClick_Click" />
                                                                                </td>
                                                                                <td background="Images/cureve_08.jpg" style="vertical-align: top;">
                                                                                    &nbsp;
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td>
                                                                                    <img alt="" height="15" src="Images/cureve_11.jpg" width="10" style="vertical-align: top;" />
                                                                                </td>
                                                                                <td background="Images/cureve_12.jpg">
                                                                                    <img height="15" src="Images/cureve_12.jpg" width="1" style="vertical-align: top;" />
                                                                                </td>
                                                                                <td>
                                                                                    <img alt="" height="15" src="Images/cureve_14.jpg" width="14" style="vertical-align: top;" />
                                                                                </td>
                                                                            </tr>
                                                                        </tbody>
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                        </tbody>
                                                    </table>
                                                </td>
                                                <td style="height: 100%; width: 0%;">
                                                  <%--  <asp:Button ID="btnUpload" runat="server" BackColor="Transparent" BorderColor="Transparent"
                                                        BorderStyle="None" Visible="true" CssClass="bluebtn" Text="Upload" ToolTip="Upload" />--%>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </tbody>
            </table>

            <table cellpadding="0" cellspacing="0" border="0" align="center" width="100%">
                <tr style="display: none;" id="tdProgress">
                     <td colspan="3">
                          <img src="Images/HorizandalProgress.gif" alt="Progress" />
                      </td>
                </tr>
                <tr>
                    <td align="center">
                        <asp:Label ID="Label2" runat="server" Text="" CssClass="lbl" Font-Bold="False"
                            Font-Size="10pt"></asp:Label>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnBrowseClick" />
        </Triggers>
    </asp:UpdatePanel>
    <asp:HiddenField ID="hfFilePath" runat="server" />
</asp:Content>
