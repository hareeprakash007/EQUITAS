<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="FinacleIDUpdate.aspx.cs" Inherits="StarRecon.FinacleIDUpdate" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript">
        function pageLoad() {
            $("#<%= txtTTUMGenDate.ClientID %>").unbind();
            $("#<%= txtTTUMGenDate.ClientID %>").datepicker();
            $("#<%= txtTTUMGenDate.ClientID %>").keypress(function (event) { event.preventDefault(); });
        }
        function Validate() {
            var Msg='';
            var Count = '';
            if ($('#<%=txtTTUMGenDate.ClientID %>').val() == "") {
                Msg='.Please Select TTUM File Generated Date...!.' + '\n';
                Count++;
            }
            if ($('#<%=txtHostID.ClientID %>').val() == "") {
                Msg = '.Please Enter Finacle ID...!.' + '\n';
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
                        Finacle ID Update
                    </td>
                </tr>
                <tr>
                     <td class="ContainerMargin">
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
                                            <td align="center" style="padding-left: 10px;">
                                                <table>
                                                    <tbody>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblTTUMGenDate" runat="server" CssClass="lbl" Text="TTUM Generated Date"
                                                                    ToolTip="TTUM Generated Date" Width="150px"></asp:Label>
                                                            </td>
                                                            <td colspan="2">
                                                                <asp:TextBox ID="txtTTUMGenDate" AutoPostBack="true" runat="server" CssClass="txt" TabIndex="0" ToolTip="TTUM Generated Date"
                                                                    OnTextChanged="txtTTUMGenDate_TextChanged"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                       <tr>
                                                            <td>
                                                                <asp:Label ID="lblTTUMType" runat="server" CssClass="lbl" Text="TTUM Type" ToolTip="TTUM File Name"
                                                                    Width="150px"></asp:Label>
                                                            </td>
                                                            <td colspan="2">
                                                                <asp:DropDownList ID="ddlTTUMFName"  runat="server" CssClass="ddl" TabIndex="1"
                                                                    AutoPostBack="true" OnSelectedIndexChanged="ddlTTUMFName_SelectedIndexChanged">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblHostID" runat="server" CssClass="lbl" Text="Finacle ID" ToolTip="Enter Finacle ID"
                                                                    Width="150px"></asp:Label>
                                                            </td>
                                                            <td colspan="2">
                                                                <asp:TextBox ID="txtHostID" runat="server" CssClass="txt" MaxLength="15" TabIndex="2"
                                                                    ToolTip="Finacle ID"></asp:TextBox>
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
                                                <img src="Images/cureve_12.jpg" width="1" height="15" alt="">
                                            </td>
                                            <td>
                                                <img src="Images/cureve_14.jpg" width="14" height="15" alt="">
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="center" colspan="2">
                                                <asp:Button ID="btnUpdateID" runat="server" BackColor="Transparent" BorderColor="Transparent"
                                                    BorderStyle="None" CssClass="bluebtn90" OnClientClick="return Validate()" Text="Update" ToolTip="update" TabIndex="3"
                                                    OnClick="btnUpdateID_Click" />

                                                <asp:Button ID="btnCancel" runat="server" BackColor="Transparent" BorderColor="Transparent"
                                                    TabIndex="4" BorderStyle="None" CssClass="redbtn" Text="Cancel" ToolTip="Cancel"
                                                    OnClick="btnCancel_Click" />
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
                                    <div style="position: relative; overflow: auto; width: 400px; height: 100px;">
                                          <asp:GridView ID="grvUploadedID" runat="server" CssClass="mGrid" Width="300px" GridLines="Vertical"
                                            CellPadding="4" AutoGenerateColumns="False" EmptyDataText="No Records Found">
                                            <Columns>
                                                <asp:BoundField DataField="TEXT_FILE_NAME" HeaderText="FILE NAME" SortExpression="TEXT_FILE_NAME"
                                                    HeaderStyle-HorizontalAlign="Left">
                                                    <HeaderStyle HorizontalAlign="Left" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="TEXT_FILE_DATE" HeaderText="TEXT FILE DATE" SortExpression="TEXT_FILE_DATE"
                                                    HeaderStyle-HorizontalAlign="Left" DataFormatString="{0:dd/MM/yyyy}">
                                                    <HeaderStyle HorizontalAlign="Left" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="TEXT_FILE_USER" HeaderText="TEXT FILE GENERATED BY" SortExpression="TEXT_FILE_USER"
                                                    HeaderStyle-HorizontalAlign="Left" DataFormatString="{0:dd/MM/yyyy}">
                                                    <HeaderStyle HorizontalAlign="Left" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="HOST_UPLOADED_ID" HeaderText="FINACLE ID" SortExpression="HOST_UPLOADED_ID"
                                                    HeaderStyle-HorizontalAlign="Left">
                                                    <HeaderStyle HorizontalAlign="Left" />
                                                </asp:BoundField>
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
                            <tr>
                                
                                <td>
                                </td>
                            </tr>
                        </table>
                    </td>
            </tr>
            </table>
            </center>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
