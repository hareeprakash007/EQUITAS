<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Config_Purge.aspx.cs" Inherits="StarRecon.Config_Purge" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" language="javascript">
        function pageLoad() {
            $("#<%= txtPurgeMonth.ClientID %>").attr('maxlength', '1');
            $("#<%= btnSave.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= ddlFinName.ClientID %>").val() == 0) {
                    Msg = Msg + Count + '. Please select the Finantial' + '\n';
                    Count++;
                }
                if ($("#<%= ddlEntityName.ClientID %>").val() == 0) {
                    Msg = Msg + Count + '. Please select the Entity Name.' + '\n';
                    Count++;
                }
                if ($("#<%= txtPurgeMonth.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please Enter the Purge Month.' + '\n';
                    Count++;
                }
                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                    return true;
            });

            $("#<%= txtPurgeMonth.ClientID %>").keypress(function (event) {
                return isNumeric("#<%= txtPurgeMonth.ClientID %>", event);
            });
        }
        
    </script>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table class="ContainerWrapper" style="height: 100%;" cellpadding="2" cellspacing="0">
                <tr class="ContainerHeader">
                    <td align="center">
                        Purge Configuration
                    </td>
                </tr>
                <tr>
                    <td class="ContainerMargin" align="center">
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
                                            <td align="center" valign="middle">
                                                <table>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblFinName" runat="server" Text="Financial Name" Width="105px" CssClass="lbl"
                                                                ForeColor="Black" Font-Bold="False"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <asp:DropDownList ID="ddlFinName" runat="server" Width="154px" AutoPostBack="true"
                                                            OnSelectedIndexChanged="ddlFinName_SelectedIndexChanged" CssClass="ddl" ToolTip="Financial Name">
                                                            </asp:DropDownList>
                                                            <span class="Mandatory">* </span>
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
                                                            <span class="Mandatory">* </span>
                                                        </td>
                                                    </tr>
                                                    <%--<tr>
                                                        <td>
                                                            <asp:Label ID="lblPurgeType" runat="server" CssClass="lbl" Text="Purge Type" Font-Bold="False"
                                                                ForeColor="Black"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <asp:RadioButtonList ID="rblPurgeType" runat="server" CssClass="rbl" Font-Bold="False"
                                                                RepeatDirection="Horizontal" ToolTip="Purge Type">
                                                                <asp:ListItem>AUTO</asp:ListItem>
                                                                <asp:ListItem>MANUAL</asp:ListItem>
                                                            </asp:RadioButtonList>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblPurgeOption" runat="server" CssClass="lbl" Text="Purge Option"
                                                                Font-Bold="False" ForeColor="Black"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <asp:RadioButtonList ID="rblPurgeOption" runat="server" CssClass="rbl" Font-Bold="False"
                                                                RepeatDirection="Horizontal" ToolTip="Purge Option">
                                                                <asp:ListItem>TABLES</asp:ListItem>
                                                                <asp:ListItem>TEXTFILES</asp:ListItem>
                                                                <asp:ListItem>DUMP</asp:ListItem>
                                                            </asp:RadioButtonList>
                                                        </td>
                                                    </tr>--%>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblPurgeMonth" runat="server" CssClass="lbl" Text="Minimum Months To Purge"
                                                                Font-Bold="False" ForeColor="Black"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <asp:TextBox ID="txtPurgeMonth" AutoCompleteType="Disabled" MaxLength="1" runat="server" CssClass="txt" ToolTip="Enter Months To Purge E.g 1 for One Month"
                                                                Width="150px"></asp:TextBox>
                                                            <span class="Mandatory">* </span>
                                                        </td>
                                                    </tr>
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
                                            <td colspan="2" align="center">
                                                <asp:Button ID="btnEdit" OnClick="btnEdit_Click" runat="Server" Text="Edit" CssClass="bluebtn"
                                                    BackColor="transparent" BorderStyle="None" BorderColor="transparent">
                                                </asp:Button>
                                                <asp:Button ID="btnSave" OnClick="btnSave_Click" runat="Server" Text="Save" CssClass="bluebtn"
                                                    BackColor="transparent" BorderStyle="None" BorderColor="transparent">
                                                </asp:Button>
                                                <asp:Button ID="btnCancel" OnClick="btnCancel_Click" runat="server" Text="Cancel"
                                                    CssClass="redbtn" BackColor="transparent" BorderStyle="None" BorderColor="transparent">
                                                </asp:Button>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                </td>
                            </tr>
                            <tr>
                                <td align="center">
                                    <div id="BinGrid" style="overflow: auto; left:135px; position: relative; width: 820px; height: 190px;
                                        text-align: left;">
                                        <asp:GridView ID="grvPurgeConfig" runat="server" Width="403px" CssClass="mGrid" OnSelectedIndexChanged="grvPurgeConfig_SelectedIndexChanged"
                                            AutoGenerateColumns="False" CellPadding="5" GridLines="Vertical">
                                            <Columns>
                                                <asp:BoundField DataField="FIN_NAME" SortExpression="FIN_NAME" HeaderText="FINANCIAL NAME">
                                                <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="ENTITY_DESC" SortExpression="ENTITY_DESC" HeaderText="ENTITY NAME">
                                                <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="PURGE_TYPE" SortExpression="PURGE_TYPE" HeaderText="PURGE_TYPE">
                                                <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="PURGE_OPTION" SortExpression="PURGE_OPTION" HeaderText="PURGE_OPTION">
                                                <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="PURGE_LIMIT" SortExpression="PURGE_LIMIT" HeaderText="PURGE_LIMIT">
                                                <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:CommandField ShowSelectButton="true" ItemStyle-ForeColor="black" ItemStyle-HorizontalAlign="Center"
                                                    ItemStyle-VerticalAlign="Middle" HeaderText="Select For Edit/Delete"></asp:CommandField>
                                            </Columns>
                                            <HeaderStyle CssClass="gridHeaderRowStyle" Wrap="true" />
                                            <RowStyle CssClass="gridRowStyle" Wrap="true" />
                                            <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="true" />
                                            <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                            <RowStyle CssClass="td" Wrap="true" />
                                            <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" />
                                            <FooterStyle CssClass="gridFooterRowStyle" Wrap="true" />
                                            <PagerStyle BackColor="#6B696B" ForeColor="White" HorizontalAlign="Center"></PagerStyle>
                                        </asp:GridView>
                                    </div>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
            <div id="Div2" runat="server" style="position: absolute; top: 112px; left: 300px;
                width: 1000px; height: 40px;" align="center">
                <table>
                    <tr>
                        <td align="center">
                            <asp:Label ID="lblPurgeVal" runat="server" Text="" CssClass="lbl" Height="30px"
                                Width="461px" Font-Bold="True" Font-Size="13pt" ForeColor="Green"></asp:Label>
                        </td>
                    </tr>
                </table>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
