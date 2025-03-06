<%@ Page Title="StarRECON" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="Config_Financial.aspx.cs" Inherits="StarRecon.Config_Financial" %>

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
                        Financial Details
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
                                                                <asp:Label ID="lblFinName" runat="server" Text="Financial Name" Width="105px" CssClass="lbl"
                                                                    ForeColor="Black"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtFinName" runat="server" TabIndex="1" onkeypress="return isAlphabetic(this,event);"
                                                                    CssClass="txt" ToolTip="Financial Name" Style="text-transform: uppercase;" autocomplete="off"
                                                                    AutoCompleteType="Disabled" MaxLength="100"></asp:TextBox><font style="color: Red;
                                                                        font-weight: bold; font-size: 11px; text-transform: uppercase; font-family: Verdana;">
                                                                        * </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblFinDesc" runat="server" Text="Description" Width="70px" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtFinDesc" runat="server" TabIndex="2" Style="text-transform: uppercase;" autocomplete="off"
                                                                    CssClass="txt" ToolTip="Financial Description" onkeypress="return isAlphabetic(this,event);"
                                                                    MaxLength="300" TextMode="MultiLine" Height="20px"></asp:TextBox><font style="color: Red;
                                                                        font-weight: bold; font-size: 11px; text-transform: uppercase; font-family: Verdana;">
                                                                        * </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblPartentFinId" Visible="false" runat="server" Text="Parent Financial" Width="105px"
                                                                    CssClass="lbl" ForeColor="Black"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:DropDownList ID="ddlPartentFinId" Visible="false" TabIndex="3" runat="server" CssClass="ddl"
                                                                    Width="156px" AutoPostBack="True">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr >
                                                            <td>
                                                                <asp:Label ID="lblFinID" runat="server" Text="Financial ID" Width="70px" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtFinID" runat="server" Width="150px" TabIndex="4" CssClass="txt" ReadOnly="true"
                                                                    ToolTip="Financial ID"></asp:TextBox>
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
                                                                  <asp:TextBox ID="txtRemarks" runat="server" TabIndex="5" Style="text-transform: uppercase;" autocomplete="off"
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
                                        <tr>
                                            <td colspan="3" align="center">
                                                <asp:Button ID="btnNewFin" OnClick="btnNew_Click" runat="Server" Text="New" CssClass="bluebtn"
                                                    BackColor="transparent" BorderStyle="None" BorderColor="transparent"></asp:Button>
                                                <asp:Button ID="btnEditFin" OnClick="btnEdit_Click" runat="Server" Text="Edit" CssClass="bluebtn"
                                                    BackColor="transparent" BorderStyle="None" BorderColor="transparent"></asp:Button>
                                                <asp:Button ID="btnSaveFin"  OnClick="btnSave_Click" runat="Server" Text="Save" CssClass="bluebtn"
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
                                    </asp:Panel>
                                </td>
                                
                            </tr>
                           
                            <tr>
                                <td align="center">
                                    <div style="position: relative; overflow: auto; width: 1300px; height: 280px;">
                                        <asp:GridView ID="grvFinancialInstitutions" runat="server" CssClass="mGrid" GridLines="Vertical"
                                            OnRowDataBound="grvFinancialInstitutions_RowDataBound" CellPadding="5" AutoGenerateColumns="False"
                                            OnSelectedIndexChanged="grvFinancialInstitutions_SelectedIndexChanged">
                                            <Columns>
                                                <asp:BoundField DataField="FIN_ID" SortExpression="FIN_ID" HeaderText="Financial ID">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="FIN_NAME" HeaderText="Financial Name">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="FIN_DESC" HeaderText="Financial Description">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                 <asp:BoundField DataField="STATUS" SortExpression="STATUS" HeaderText="Status">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="PFIN_ID" SortExpression="PFIN_ID" HeaderText="Parent Financial">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="MAKER_ID"  SortExpression="MAKER_ID" HeaderText="Maker User">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="CREATED_DATE" SortExpression="CREATED_DATE" HeaderText="Maker Date">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="CHECKER_ID"  SortExpression="CHECKER_ID"
                                                    HeaderText="Checker User">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="AUTHORIZE_DATE" SortExpression="AUTHORIZE_DATE" HeaderText="Checker Date">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                               
                                                <asp:BoundField DataField="DELETE_MAKER_ID" SortExpression="DELETE_MAKER_ID" HeaderText="Delete Maker User">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="DELETE_DATE" SortExpression="DELETE_DATE" HeaderText="Delete Date">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="DELETE_CHECKER_ID" SortExpression="DELETE_CHECKER_ID" HeaderText="Delete Checker User">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="DELETE_AUTH_DATE" SortExpression="DELETE_AUTH_DATE" HeaderText="Delete Checker Date">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="DELETE_STATUS" SortExpression="DELETE_STATUS" HeaderText="Delete Status">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="REASON_CODE" SortExpression="REASON_CODE" HeaderText="Reject Reason">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="REMARKS" SortExpression="REMARKS" HeaderText="Remarks">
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
                        </table>
                    </td>
                </tr>
            </table>
            <div id="Div2" runat="server" style="position: absolute; top: 112px; left: 300px;
                width: 1000px; height: 40px;" align="center">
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
