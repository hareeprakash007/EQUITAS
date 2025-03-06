<%@ Page Title="StarRECON" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="ForgetPwd.aspx.cs" Inherits="StarRecon.ForgetPwd" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        function btnSave() {
            if ($('#<%=txtFinName.ClientID%>').val() == "") {
                alert('Please Enter Financial Name');
                return false;
            }
            if ($('#<%=txtFinDesc.ClientID %>').val() == "") {
                alert('Please Enter Financial Description');
                return false;
            }
        }
    </script>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table class="ContainerWrapper" style="height: 100%;" border="0px solid #000001;"
                cellpadding="2" cellspacing="0">
                <tr class="ContainerHeader">
                    <td align="center">
                        Reset Forget Password
                    </td>
                </tr>
                
                <tr>
                    <td class="ContainerMargin">
                        <table class="Container" cellpadding="0" cellspacing="4" width="100%" border="0">
                            <tr>
                                <td align="center">
                                <asp:Panel ID="pnlFinDetail" runat="server">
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
                                                                <asp:Label ID="lblFinName" runat="server" Text="User Name" Width="105px" CssClass="lbl"
                                                                    ForeColor="Black"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtFinName" runat="server" onkeypress="return isAlphabetic(this,event);"
                                                                    CssClass="txt" ToolTip="User Name" Style="text-transform: uppercase;" autocomplete="off"
                                                                    AutoCompleteType="Disabled" MaxLength="100"></asp:TextBox><font style="color: Red;
                                                                        font-weight: bold; font-size: 11px; text-transform: uppercase; font-family: Verdana;">
                                                                        * </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblFinDesc" runat="server" Text="Reset Key" Width="70px" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtFinDesc" runat="server" Style="text-transform: uppercase;" autocomplete="off"
                                                                    CssClass="txt" ToolTip="Reset Key" onkeypress="return isAlphabetic(this,event);"
                                                                    MaxLength="300" Height="20px"></asp:TextBox><font style="color: Red;
                                                                        font-weight: bold; font-size: 11px; text-transform: uppercase; font-family: Verdana;">
                                                                        * </font>
                                                            </td>
                                                        </tr>
                                                        <tr >
                                                            <td>
                                                                <asp:Label ID="lblFinID" runat="server" Text="User ID" Width="70px" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtFinID" runat="server" Width="150px" CssClass="txt" ReadOnly="true"
                                                                    ToolTip="User ID"></asp:TextBox>
                                                                <asp:HiddenField ID="HReason" runat="server" />
                                                                <asp:HiddenField ID="HRemarks" runat="server" />
                                                            </td>
                                                        </tr>
                                                        <tr >
                                                            <td>
                                                                <asp:Label ID="lblReason" runat="server" Text="Reason" Width="70px" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                 <asp:DropDownList ID="ddlReason" runat="server" CssClass="ddl"
                                                                    Width="156px">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr >
                                                            <td>
                                                                <asp:Label ID="lblRemarks" runat="server" Text="Remarks" Width="70px" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                  <asp:TextBox ID="txtRemarks" runat="server" Style="text-transform: uppercase;" autocomplete="off"
                                                                    CssClass="txt" ToolTip="Remarks" onkeypress="return isAlphabetic(this,event);"
                                                                    MaxLength="300" TextMode="MultiLine" Height="20px"></asp:TextBox>
                                                            </td>
                                                            <asp:HiddenField ID="HStatus" runat="server" />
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
                                        
                                    </table>
                                    </asp:Panel>
                                </td>
                                
                            </tr>
                           
                            <tr>
                                <td align="center">
                                    <div style="position: relative; overflow: auto; width: 1000px; height: 280px;">
                                        <asp:GridView ID="grvFinancialInstitutions" runat="server" CssClass="mGrid" GridLines="Vertical"
                                            OnRowDataBound="grvFinancialInstitutions_RowDataBound" CellPadding="5" AutoGenerateColumns="False"
                                            OnSelectedIndexChanged="grvFinancialInstitutions_SelectedIndexChanged" EmptyDataText="No Record Found">
                                            <Columns>
                                                <asp:BoundField DataField="USER_ID" SortExpression="USER_ID" HeaderText="User ID">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="USER_NAME" HeaderText="User Name">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="REQ_DATE" HeaderText="Request Date">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="PWD_KEY"  HeaderText="Reset Key">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="PWD_RESET_FLAG" Visible="false"  HeaderText="Reset Flag">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="MAKER_ID" Visible="false"  SortExpression="MAKER_ID" HeaderText="Maker User">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="CREATED_DATE" Visible="false" SortExpression="CREATED_DATE" HeaderText="Maker Date">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="CHECKER_ID"  Visible="false" SortExpression="CHECKER_ID"
                                                    HeaderText="Checker User">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                
                                                <asp:BoundField DataField="AUTHORIZE_DATE"  Visible="false" SortExpression="AUTHORIZE_DATE" HeaderText="Checker Date">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="STATUS" SortExpression="STATUS" Visible="false" HeaderText="Status">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="REASON_CODE" Visible="false" SortExpression="REASON_CODE" HeaderText="Reject Reason">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="REMARKS" Visible="false" SortExpression="REMARKS" HeaderText="Remarks">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:CommandField ShowSelectButton="true" HeaderText="Select For Edit/Delete ">
                                                    <ItemStyle Wrap="true" ForeColor="black" HorizontalAlign="Center" VerticalAlign="Middle">
                                                    </ItemStyle>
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

                            <tr>
                                            <td colspan="3" align="center">
                                                <asp:Button ID="btnNewFin" OnClick="btnNew_Click" runat="Server" Text="New" CssClass="bluebtn"
                                                    BackColor="transparent" BorderStyle="None" BorderColor="transparent"></asp:Button>
                                                <asp:Button ID="btnEditFin" OnClick="btnEdit_Click" runat="Server" Text="Edit" CssClass="bluebtn135"
                                                    BackColor="transparent" BorderStyle="None" BorderColor="transparent"></asp:Button>
                                                <asp:Button ID="btnSaveFin" OnClick="btnSave_Click" runat="Server" Text="Save" CssClass="bluebtn"
                                                    BackColor="transparent" BorderStyle="None" OnClientClick=" return btnSave()"
                                                    BorderColor="transparent"></asp:Button>
                                                <asp:Button ID="btnDeleteFin" OnClick="btnDelete_Click" runat="Server" Text="Delete"
                                                    CssClass="bluebtn" BackColor="transparent" BorderStyle="None" BorderColor="transparent">
                                                </asp:Button>
                                                <asp:Button ID="btnCancelFin" runat="server" Text="Cancel" CssClass="redbtnbig" BackColor="transparent"
                                                    BorderStyle="None" OnClick="btnCancelFin_Click" BorderColor="transparent"></asp:Button>
                                                <asp:Button ID="btnCancel1Fin" runat="server" Text="Cancel" CssClass="redbtn" BackColor="transparent"
                                                    BorderStyle="None" OnClick="btnCancel1Fin_Click" BorderColor="transparent"></asp:Button>
                                            </td>
                                        </tr>
                        </table>
                    </td>
                </tr>
            </table>
            <div id="Div2" runat="server" style="position: absolute; top: 130px; left: 140px;
                width: 800px; height: 40px;" align="center">
                <table>
                    <tr>
                        <td align="center">
                            <asp:Label ID="lblFinancialVal" runat="server" Text="" CssClass="lbl" Height="30px"
                                Width="800px" Font-Bold="True" Font-Size="13pt" ForeColor="Green"></asp:Label>
                        </td>
                    </tr>
                </table>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
