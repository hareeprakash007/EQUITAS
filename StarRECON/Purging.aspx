<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="Purging.aspx.cs" Inherits="StarRecon.Purging" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript">
        function pageLoad() {
            $("#<%= txtPurgeDate.ClientID %>").unbind();
            $("#<%= txtPurgeDate.ClientID %>").datepicker();
            $("#<%= txtPurgeDate.ClientID %>").keypress(function (event) { event.preventDefault(); });

            $("#<%= btnPurge.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= ddlFinName.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please select the Finantial' + '\n';
                    Count++;
                }

                if ($("#<%= ddlEntityName.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please select the Entity Name' + '\n';
                    Count++;
                }
                if ($("#<%= ddlDeviceType.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please select the Device Type' + '\n';
                    Count++;
                }
                if ($("#<%= txtPurgeDate.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please select the Month' + '\n';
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
            <table class="ContainerWrapper" style="height: 100%;" cellpadding="2" cellspacing="0">
                <tr class="ContainerHeader">
                    <td align="center">
                        Purging Details
                    </td>
                </tr>
                <tr>
                    <td class="ContainerMargin">
                        <table class="Container" cellpadding="0" cellspacing="4" width="100%" border="0">
                            <tr>
                                <td align="center">
                                    <table width="80%" border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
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
                                                <table align="center" style="text-align: left;">
                                                    <tbody>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblFinName" runat="server" Text="Financial Name" Width="105px" CssClass="lbl"
                                                                    ForeColor="Black" Font-Bold="False"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:DropDownList ID="ddlFinName" runat="server" Width="154px" CssClass="ddl" ToolTip="Financial Name"
                                                                    AutoPostBack="true" OnSelectedIndexChanged="ddlFinName_SelectedIndexChanged">
                                                                </asp:DropDownList>
                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                    * </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblEntityName" runat="server" Text="Entity Name" CssClass="lbl" ForeColor="Black"
                                                                    Font-Bold="False" />
                                                            </td>
                                                            <td>
                                                                <asp:DropDownList ID="ddlEntityName" runat="server" Width="155px" CssClass="ddl"
                                                                    ToolTip="Entity Name" OnSelectedIndexChanged="ddlEntityName_SelectedIndexChanged"
                                                                    AutoPostBack="true">
                                                                </asp:DropDownList>
                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                    * </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblPurgingDate" runat="server" Text="Purging From Date" CssClass="lbl" />
                                                            </td>
                                                            <td>
                                                                <asp:TextBox AutoCompleteType="Disabled" ID="txtPurgeDate" runat="server" CssClass="txt"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblPurgeMonth" runat="server" Text="Purging Month" CssClass="lbl" />
                                                            </td>
                                                            <td>
                                                                <asp:TextBox AutoCompleteType="Disabled" ID="txtMonth" runat="server" CssClass="txt"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                           <tr>
                                                            <td>
                                                                <asp:Label ID="lblDeviceType" runat="server" Text="Device Type" CssClass="lbl" />
                                                            </td>
                                                            <td>
                                                                  <asp:DropDownList ID="ddlDeviceType" runat="server" Width="155px" CssClass="ddl"
                                                                    ToolTip="Entity Name" AutoPostBack="true">
                                                                 <asp:ListItem Text="--Select--" Value=""></asp:ListItem>
                                                                <asp:ListItem Text="ATM" Value="ATM"></asp:ListItem>
                                                                <asp:ListItem Text="POS" Value="POS"></asp:ListItem>
                                                                </asp:DropDownList>
                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                    * </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="2">
                                                                <fieldset style="width: 139px">
                                                                    <legend><span style="font-size: 11px; color: #800000; font-family: Verdana"><b>Purging
                                                                        Check List</b></span></legend>
                                                                    <div>
                                                                        <asp:CheckBoxList ID="chkTables" runat="server" Width="280px" CssClass="cbl" RepeatDirection="Vertical"
                                                                            OnSelectedIndexChanged="chkTables_SelectedIndexChanged">
                                                                            <%--<asp:ListItem Value="0">User Activity Table</asp:ListItem>
                                                                            <asp:ListItem Value="2">Pending List</asp:ListItem>--%>
                                                                            <asp:ListItem Value="3">Reconcilied List</asp:ListItem>
                                                                        </asp:CheckBoxList>
                                                                    </div>
                                                                </fieldset>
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
                                            <td align="center" colspan="3">
                                                <asp:Button ID="btnPurge" OnClick="btnPurge_Click" runat="server" Text="Purge" CssClass="bluebtn"
                                                    BackColor="transparent" BorderStyle="None" BorderColor="transparent" Enabled="False">
                                                </asp:Button>
                                                <asp:Button ID="btnCancel" OnClick="btnCancel_Click" runat="server" Text="Cancel"
                                                    CssClass="redbtn" BackColor="transparent" BorderStyle="None" BorderColor="transparent">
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
