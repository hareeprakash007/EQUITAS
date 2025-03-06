<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="TTUMFileGeneration.aspx.cs" Inherits="StarRecon.TTUMFileGeneration" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script type="text/javascript">
        function pageLoad() {
            $("#<%= txtTTUMGenDate.ClientID %>").unbind();
            $("#<%= txtTTUMGenDate.ClientID %>").datepicker();
            $("#<%= txtTTUMGenDate.ClientID %>").keypress(function (event) { event.preventDefault(); });
        }
    </script>

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            

           
            <div>
                <center>
                    <div id="div3" style="position: absolute; top: 30px; height: 550px; overflow: auto;
                        left: 0px; width: 980px;" align="center">
                        <center>
                            <div style="overflow: auto; width: 970px; position: relative; top: 0px; height: 550px;"
                                align="center" id="div1">
                                <div style="left: 20px; overflow: auto; width: 950px; position: absolute; top: 75px;
                                    height: 409px" id="divContent" align="center">
                                    <div style="position: relative; top: 10px; width: 350px;">
                                        <table bgcolor="#ffffff" border="0" cellpadding="0" cellspacing="0" width="300">
                                            <tbody>
                                                <tr>
                                                    <td>
                                                        <img alt="" height="25" src="Images/cureve_01.jpg" width="10" />
                                                    </td>
                                                    <td align="left" background="Images/cureve_03.jpg" width="100%">
                                                        <div class="subTitle">
                                                            TTUM Generation
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <img src="Images/cureve_05.jpg" width="14" height="25" alt="">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td background="Images/cureve_06.jpg" height="100%" valign="top">
                                                        <img alt="" height="1" src="Images/cureve_06.jpg" width="10" />
                                                    </td>
                                                    <td align="left" width="100%">
                                                        <table>
                                                            <tr>
                                                                <td>
                                                                    <asp:Label ID="lblTTUMGenDate" runat="server" CssClass="lbl" Text="TTUM Generation Date"
                                                                        ToolTip="TTUM Generation Date" Width="150px"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox ID="txtTTUMGenDate" runat="server" CssClass="txt" ToolTip="TTUM Generation Date" ></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                    <td background="Images/cureve_08.jpg">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <img alt="" height="15" src="Images/cureve_11.jpg" width="10" />
                                                    </td>
                                                    <td background="Images/cureve_12.jpg">
                                                        <img height="15" src="Images/cureve_12.jpg" width="1" />
                                                    </td>
                                                    <td>
                                                        <img alt="" height="15" src="Images/cureve_14.jpg" width="14" />
                                                    </td>
                                                </tr>
                                            </tbody>
                                        </table>
                                        <table bgcolor="#ffffff" border="0" cellpadding="0" cellspacing="0" width="300">
                                            <tbody>
                                                <tr>
                                                    <td>
                                                        <img alt="" height="25" src="Images/cureve_01.jpg" width="10" />
                                                    </td>
                                                    <td align="left" background="Images/cureve_03.jpg" width="100%">
                                                        <div class="subTitle">
                                                            TTUM Option
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <img src="Images/cureve_05.jpg" width="14" height="25" alt="">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td background="Images/cureve_06.jpg" height="100%" valign="top">
                                                        <img alt="" height="1" src="Images/cureve_06.jpg" width="10" />
                                                    </td>
                                                    <td align="left" width="100%">
                                                        <table>
                                                            <tr>
                                                                <td align="left" width="100%">
                                                                    <asp:RadioButtonList ID="rblExtractUpload" runat="server" CssClass="rbl" RepeatDirection="Horizontal"
                                                                        OnSelectedIndexChanged="rblExtractUpload_SelectedIndexChanged" AutoPostBack="True"
                                                                        Width="200px">
                                                                        <asp:ListItem Selected="True">3Way TTUM</asp:ListItem>
                                                                        <asp:ListItem>4Way TTUM</asp:ListItem>
                                                                    </asp:RadioButtonList>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                    <td background="Images/cureve_08.jpg">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <img alt="" height="15" src="Images/cureve_11.jpg" width="10" />
                                                    </td>
                                                    <td background="Images/cureve_12.jpg">
                                                        <img height="15" src="Images/cureve_12.jpg" width="1" />
                                                    </td>
                                                    <td>
                                                        <img alt="" height="15" src="Images/cureve_14.jpg" width="14" />
                                                    </td>
                                                </tr>
                                            </tbody>
                                        </table>
                                        <table>
                                            <tr>
                                                <td>
                                                    <asp:Button ID="btnGenerateTTUM" runat="server" BackColor="Transparent" BorderColor="Transparent"
                                                        BorderStyle="None" CssClass="bluebtn90" Text="Generate" ToolTip="Generate TTUM"
                                                        OnClick="btnGenerateTTUM_Click" />
                                                </td>
                                                <td>
                                                    <asp:Button ID="btnCancel" runat="server" BackColor="Transparent" BorderColor="Transparent"
                                                        BorderStyle="None" CssClass="redbtn" Text="Cancel" ToolTip="Cancel" OnClick="btnCancel_Click" />
                                                </td>
                                            </tr>
                                        </table>
                                    </div>
                                    <br />
                                    <div id="divTTUM" runat="server" visible="true" style="overflow: auto; position: relative;
                                        top: 30px; width: 700px; z-index: 91;">
                                        <asp:GridView ID="grdTTUMGen" runat="server" Width="700px" AutoGenerateColumns="false"
                                            GridLines="Vertical" CellPadding="4" CssClass="gridStyle" Visible="false">
                                            <Columns>
                                                <asp:BoundField DataField="FILE_NAME" HeaderText="FILE NAME" SortExpression="FILE_NAME"
                                                    HeaderStyle-HorizontalAlign="Left"></asp:BoundField>
                                                <asp:BoundField DataField="FILE_SETTLE_DATE" HeaderText="FILE SETTLEMENT DATE" SortExpression="FILE_SETTLE_DATE"
                                                    HeaderStyle-HorizontalAlign="Left" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                                                <asp:BoundField DataField="FILE_GENERATE_DATE" HeaderText="FILE GENERATE DATE" SortExpression="FILE_GENERATE_DATE"
                                                    HeaderStyle-HorizontalAlign="Left" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                                                <asp:BoundField DataField="TOTAL_COUNT" HeaderText="TOTAL COUNT" SortExpression="TOTAL_COUNT"
                                                    HeaderStyle-HorizontalAlign="Left"></asp:BoundField>
                                                <asp:BoundField DataField="STATUS" HeaderText="STATUS" SortExpression="STATUS" HeaderStyle-HorizontalAlign="Left">
                                                </asp:BoundField>
                                            </Columns>
                                            <HeaderStyle CssClass="gridHeaderRowStyle" Wrap="true" />
                                            <RowStyle CssClass="gridRowStyle" Wrap="true" />
                                            <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="true" />
                                            <AlternatingRowStyle CssClass="girdAlternatingRowStyle" Wrap="true" />
                                            <FooterStyle CssClass="gridFooterRowStyle" Wrap="true" />
                                            <PagerStyle BackColor="#6B696B" ForeColor="White" HorizontalAlign="Center"></PagerStyle>
                                        </asp:GridView>
                                    </div>
                                </div>
                            </div>
                        </center>
                    </div>
                </center>
            </div>
            
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
