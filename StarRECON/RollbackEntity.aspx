<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="RollbackEntity.aspx.cs" Inherits="StarRECON.RollbackEntity" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        function pageLoad() {
            $("#<%= txtStartDate.ClientID %>").unbind();
            $("#<%= txtStartDate.ClientID %>").datepicker();
            $("#<%= txtStartDate.ClientID %>").keypress(function (event) { event.preventDefault(); });

            $("#<%= btnRollback.ClientID %>").click(function () {
                var Msg = '';

                var Count = 1;

                if ($("#<%= ddlEntityName.ClientID %>").val() == "0" || $('#<%= ddlEntityName.ClientID %>').val() == null) {
                    Msg = ' Please select the Entity' + '\n';
                   
                }
                else if ($("#<%= txtStartDate.ClientID %>").val() == "") {
                    Msg = ' Please select Date.' + '\n';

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
                        <asp:Label ID="lblMsg" runat="server" CssClass="lbl" Font-Bold="True" Font-Size="13pt"
                            ForeColor="Green"></asp:Label>
                    </td>
                </tr>
            </table>
            <table class="ContainerWrapper" style="height: 100%;" cellpadding="2" cellspacing="0">
                <tr class="ContainerHeader">
                    <td align="center">
                        RollBack Process
                    </td>
                </tr>
                <tr>
                    <td class="ContainerMargin">
                        <table class="Container" cellpadding="0" cellspacing="4" width="100%" border="0">
                            <tr>
                                <td align="center">
                                    <table cellspacing="0" cellpadding="0" bgcolor="#ffffff" border="0" width="35%">
                                        <tr>
                                            <td>
                                                <img height="25" alt="" src="Images/cureve_01.jpg" width="10" />
                                            </td>
                                            <td align="left" width="100%" style="background-image: url(Images/cureve_03.jpg);
                                                background-repeat: repeat-x">
                                                <div style="width: auto" class="subTitle">
                                                </div>
                                            </td>
                                            <td style="width: 15px">
                                                <img height="25px" alt="" src="Images/cureve_05.jpg" width="14" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="height: 35px" valign="top" background="Images/cureve_06.jpg">
                                                <img height="1" alt="" src="Images/cureve_06.jpg" width="10" />
                                            </td>
                                            <td style="height: 35px" align="center">
                                                <table width="100%" border="0">
                                                    <tbody>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblEntityId" runat="server" CssClass="lbl" Text="Entity" ToolTip="Select Entity Option"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:DropDownList ID="ddlEntityName" AutoPostBack="true" runat="server" CssClass="ddl"
                                                                    Width="160px">
                                                                    <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                                                                </asp:DropDownList>
                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                    * </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                            </td>
                                                            <td>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblStartDate" runat="server" CssClass="lbl" Text="Select Date" ToolTip="Select Date"></asp:Label>
                                                            </td>
                                                            <%--OnTextChanged="txtStartDate_TextChanged"--%>
                                                            <td>
                                                                <asp:TextBox ID="txtStartDate" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="Start Date" AutoPostBack="True"></asp:TextBox>
                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                    * </font>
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
                                            <%-- // OnClick="btnRollback_Click" 
                                        //  OnClick="BtnUnupload_Click"
                                        //OnClick="BtnUserlock_Click" 
                                        // OnClick="btnCancel_Click" --%>
                                            <td width="110px" align="center" colspan="4">
                                                <asp:Button ID="btnRollback" runat="server" BackColor="Transparent" OnClick="btnRollback_Click"
                                                    BorderColor="Transparent" BorderStyle="None" CssClass="bluebtn90" Text="Rollback" />
                                                <asp:Button ID="BtnUnupload" runat="server" Text="Reconciled-Rollback" CssClass="bluebtn135"
                                                    BackColor="Transparent" BorderStyle="None" BorderColor="Transparent" Visible="false" />
                                                <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="redbtn" BackColor="Transparent"
                                                    BorderStyle="None" BorderColor="Transparent" />
                                                <asp:Button ID="BtnUserlock" Visible="false" runat="server" Text="Userlock" CssClass="redbtn"
                                                    BackColor="Transparent" BorderStyle="None" BorderColor="Transparent" />
                                            </td>
                                        </tr>
                                        <tr>
                                        </tr>
                                        <tr>
                                        </tr>
                                        <tr>
                                        </tr>
                                        <tr>
                                        </tr>
                                        <tr>
                                        </tr>
                                        <tr>
                                        </tr>
                                        <tr>
                                            <td width="110px" align="Left" colspan="4">
                                                <%--OnClick="BtnUnupload_Click" --%>
                                                <asp:Button ID="Button1" runat="server" Text="Unupload-Rollback" CssClass="redbtn"
                                                    BackColor="Transparent" BorderStyle="None" BorderColor="Transparent" Visible="false" />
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
