<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="CurrencyRateEntry.aspx.cs" Inherits="StarRecon.CurrencyRateEntry" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript">
        function pageLoad() {
            $("#<%= txtStartDate.ClientID %>").unbind();
            $("#<%= txtStartDate.ClientID %>").datepicker();
            $("#<%= txtStartDate.ClientID %>").keypress(function (event) { event.preventDefault(); });
        }
        function Validate() {
            var Msg = '';
            var Count = '';
            if ($('#<%=txtStartDate.ClientID %>').val() == "") {
                Msg = '.Enter Date....!' + '\n';
                Count++;
            }
            if ($('#<%=ddlCurrency.ClientID %>').val() == "--Select--") {
                Msg = Msg + Count + '.Select Currency...!' + '\n';
                Count++;
            }
            if ($('#<%=txtCurRate.ClientID %>').val() == "") {
                Msg = Msg + Count + '.Enter Currency Rate...!' + '\n';
                Count++;
            }
            if (Msg != '') {
                alert(Msg);
                return false;
            }
            else
                return true;
        }
    </script>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <center>
                <table class="ContainerWrapper" style="height: 100%;" border="0px solid #000001;"
                    cellpadding="2" cellspacing="0">
                    <tr class="ContainerHeader">
                        <td align="center">
                            Currency Exchange Rate
                        </td>
                    </tr>
                    <tr>
                        <td class="ContainerMargin">
                            <table class="Container" cellpadding="0" cellspacing="4" width="100%;" height="100%;" border="0">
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
                                                        <tbody>
                                                            <tr>
                                                                <td>
                                                                    <asp:Label ID="lblFinName" runat="server" Text="Financial Name" Width="91px" CssClass="lbl"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:DropDownList ID="ddlFinName" runat="server" Width="154px" Enabled="false" CssClass="ddl"
                                                                        ToolTip="Financial Name">
                                                                    </asp:DropDownList>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <asp:Label ID="lblStartDate" runat="server" CssClass="lbl" Text="Select Date" ToolTip="Select Date"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox ID="txtStartDate" runat="server" CssClass="txt" ToolTip="Start Date"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <asp:Label ID="lblCurrency" runat="server" Text="Currency" CssClass="lbl" />
                                                                </td>
                                                                <td>
                                                                    <asp:DropDownList ID="ddlCurrency" runat="server" Width="155px" CssClass="ddl" ToolTip="Currency"
                                                                        AutoPostBack="true" OnSelectedIndexChanged="ddlCurrency_SelectedIndexChanged1">
                                                                    </asp:DropDownList>
                                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                        * </font>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <asp:Label ID="lblCurRate" runat="server" CssClass="lbl" Text="Currency Rate"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox ID="txtCurRate" runat="server" AutoCompleteType="None" onkeypress="return isNumeric(this,event);" CssClass="txt" MaxLength="100" ToolTip="Enter the Currency Exchange Rate"></asp:TextBox>
                                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                        * </font>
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
                                        <tr>
                                            <td align="center">
                                                <asp:Button ID="btnEdit" OnClick="btnEdit_Click" runat="Server" Text="Edit" CssClass="bluebtn"
                                                    BackColor="transparent" BorderStyle="None" BorderColor="transparent"></asp:Button>
                                                <asp:Button ID="btnSave" OnClick="btnSave_Click" runat="Server" Text="Save" CssClass="bluebtn"
                                                    BackColor="transparent" BorderStyle="None" OnClientClick="return Validate()" BorderColor="transparent"></asp:Button>
                                                     <asp:Button ID="btnUpdate" OnClick="btnUpdate_Click" runat="Server" Text="update" CssClass="bluebtn"
                                                    BackColor="transparent" BorderStyle="None" OnClientClick="return Validate()" BorderColor="transparent"></asp:Button>
                                                <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="redbtn" BackColor="transparent"
                                                    BorderStyle="None" BorderColor="transparent" OnClick="btnDelete_Click"></asp:Button>
                                                     <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="redbtn" BackColor="transparent"
                                                    BorderStyle="None" BorderColor="transparent" OnClick="btnCancel_Click"></asp:Button>
                                            </td>
                                        </tr>
                                        <tr><td></td></tr>
                                        <tr>
                                        <td align="center" style="width:100%;">
                                       <div id="divCurrencyGrid" runat="server" style="overflow: auto; position: relative; width:450px;">
                                            <asp:GridView ID="grvCURRATEConfig" runat="server" AutoGenerateColumns="False" 
                                                Width="350px" CellPadding="2"
                                                CssClass="mGrid" GridLines="Vertical" EmptyDataText="No Records Found" OnRowDataBound="grvCURRATEConfig_RowDataBound" 
                                                OnSelectedIndexChanged="grvCURRATEConfig_SelectedIndexChanged"> 
                                                
                                                <%--DataSourceID="SqlCURRATEConfig"--%>
                                                <Columns>
                                                    <asp:BoundField DataField="CUR_DATE" HeaderText="CUR_DATE" SortExpression="CUR_DATE">
                                                        <ItemStyle Width="140px" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="CUR_NAME" HeaderText="CUR_NAME" SortExpression="CUR_NAME">
                                                        <ItemStyle Width="80px" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="CUR_CODE" HeaderText="CUR_CODE" SortExpression="CUR_CODE">
                                                    <ItemStyle Width="80px" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="CUR_RATE" HeaderText="CUR_RATE" SortExpression="CUR_RATE">
                                                        <ItemStyle Width="80px" />
                                                    </asp:BoundField>
                                                    
                                                   <asp:CommandField ShowSelectButton="True" HeaderText="Select Edit/Delete">
                                                  <ItemStyle ForeColor="Black" HorizontalAlign="Center" 
                                                    VerticalAlign="Middle" />
                                                        <ControlStyle ForeColor="Black" />
                                                    </asp:CommandField>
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
                                    </td>
                    </tr>
                </table>
                </td> </tr> </table>
            </center>
            <%--<asp:SqlDataSource ID="SqlCURRATEConfig" runat="server" ConnectionString="<%$ ConnectionStrings:ReconConnection %>"
                ProviderName="<%$ ConnectionStrings:ReconConnection.ProviderName %>" SelectCommand="SELECT * FROM &quot;RECON_CURRENCY_RATE&quot; ORDER BY &quot;CUR_DATE&quot;, &quot;CUR_CODE&quot;" />--%>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
