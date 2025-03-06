<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage.Master"
    CodeBehind="Config_OutFileType.aspx.cs" Inherits="StarRecon.Config_OutFileType" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
<script type="text/javascript">

    function Validate() {
            var Count = 1;
            var Msg = '';
            if ($('#<%=ddlFinName.ClientID%>').val() == "0") {
                Msg = Msg + Count + '. Please select the Finantial Name' + '\n';
                Count++;
            }
            if ($('#<%=txtFileDesc.ClientID %>').val() == "") {
                Msg = Msg + Count + '. Please Enter File Description' + '\n';
                Count++;
            }
            if ($('#<%=txtStart.ClientID %>').val() == "") {
                Msg = Msg + Count + '. Please Enter Start File Name' + '\n';
                Count++;
            }
            if ($('#<%=ddlDate.ClientID %>').val() == "") {
                Msg = Msg + Count + '. Please select date Format' + '\n';
                Count++;
            }
            if ($('#<%=txtExt.ClientID %>').val() == "") {
                Msg = Msg + Count + '. Please Enter Extension' + '\n';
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
    <table class="ContainerWrapper" style="height: 100%;" border="0px solid #000001;"
        cellpadding="2" cellspacing="0">
        <tr class="ContainerHeader">
            <td align="center">
                FileType Details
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
                                                        <asp:Label ID="lblFinName" runat="server" Text="Financial Name" Width="105px" CssClass="lbl"
                                                            ForeColor="Black"></asp:Label>
                                                    </td>
                                                    <td>
                                                        <asp:DropDownList ID="ddlFinName" runat="server" ToolTip="Financial Name" CssClass="ddl"
                                                            AutoCompleteType="Disabled">
                                                        </asp:DropDownList>
                                                        <font style="color: Red; font-weight: bold; font-size: 11px; text-transform: uppercase;
                                                            font-family: Verdana;">* </font>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblFileName" runat="server" Text="File Name" Width="70px" CssClass="lbl"></asp:Label>
                                                    </td>
                                                    <td>
                                                        <asp:TextBox ID="txtFileName" runat="server" Style="text-transform: uppercase;" CssClass="txt"
                                                            ToolTip="FileName" ReadOnly="true" onkeypress="return isAlphabetic(this,event);" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                            MaxLength="300" Height="20px"></asp:TextBox><font style="color: Red; font-weight: bold;
                                                                font-size: 11px; text-transform: uppercase; font-family: Verdana;"> * </font>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblFileDesc" runat="server" Text="File Description" Width="70px" CssClass="lbl"></asp:Label>
                                                    </td>
                                                    <td>
                                                        <asp:TextBox ID="txtFileDesc" runat="server" Width="150px" Style="text-transform: uppercase;"
                                                            onkeypress="return isAlphabetic(this,event);" CssClass="txt" ReadOnly="true" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                            Height="20px" ToolTip="File Description"></asp:TextBox><font style="color: Red; font-weight: bold;
                                                                font-size: 11px; text-transform: uppercase; font-family: Verdana;"> * </font>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblStart" Text="FileName Prefix" runat="server" CssClass="lbl"></asp:Label>
                                                    </td>
                                                    <td>
                                                        <asp:TextBox ID="txtStart" CssClass="txt" ReadOnly="true" Style="text-transform: uppercase;" onkeypress="return isAlphabetic(this,event);"
                                                            runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"></asp:TextBox><font style="color: Red; font-weight: bold;
                                                                font-size: 11px; text-transform: uppercase; font-family: Verdana;"> * </font>

                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblDate" Text="DateFormat" CssClass="lbl" runat="server"></asp:Label>
                                                    </td>
                                                    <td>
                                                        <asp:DropDownList ID="ddlDate" Enabled="false" CssClass="ddl" runat="server"  AutoPostBack="true" 
                                                                    onselectedindexchanged="ddlFinName_SelectedIndexChanged">
                                                        </asp:DropDownList><font style="color: Red; font-weight: bold;
                                                                font-size: 11px; text-transform: uppercase; font-family: Verdana;"> * </font>

                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblExt" CssClass="lbl" Text="Extension" runat="server"></asp:Label>
                                                    </td>
                                                    <td>
                                                   
                                                    
                                                        <asp:TextBox ID="txtExt" CssClass="txt" ReadOnly="true" Style="text-transform: uppercase;" 
                                                        onkeypress="return isAlphabetic(this,event);" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                            runat="server"></asp:TextBox><font style="color: Red; font-weight: bold;
                                                                font-size: 11px; text-transform: uppercase; font-family: Verdana;"> * </font>

                                                    </td>
                                                </tr>
                                                <tr style="display: none">
                                                    <td>
                                                        <asp:Label ID="lblFinID" runat="server" Text="Financial ID" Width="70px" CssClass="lbl"></asp:Label>
                                                    </td>
                                                    <td>
                                                        <asp:TextBox ID="txtFinID" runat="server" Width="150px" CssClass="txt" ReadOnly="true"
                                                            ToolTip="Financial ID"></asp:TextBox>
                                                        <asp:HiddenField ID="HReason" runat="server" />
                                                        <asp:HiddenField ID="HRemarks" runat="server" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblReason" runat="server" Text="Reason" Width="70px" CssClass="lbl"></asp:Label>
                                                    </td>
                                                    <td>
                                                        <asp:DropDownList ID="ddlReason" runat="server" CssClass="ddl" Width="156px">
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblRemarks" runat="server" Text="Remarks" Width="70px" CssClass="lbl"></asp:Label>
                                                    </td>
                                                    <td>
                                                        <asp:TextBox ID="txtRemarks" runat="server" Style="text-transform: uppercase;" autocomplete="off"
                                                            CssClass="txt" ToolTip="Remarks" onkeypress="return isAlphabetic(this,event);"
                                                            MaxLength="300" TextMode="MultiLine" Height="20px"></asp:TextBox>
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
                                    <td colspan="3" align="center">
                                        <asp:Button ID="btnNewFin" OnClick="btnNew_Click" runat="Server" Text="New" CssClass="bluebtn"
                                            BackColor="transparent" BorderStyle="None" BorderColor="transparent"></asp:Button>
                                        <asp:Button ID="btnEditFin" OnClick="btnEdit_Click" Visible="false" runat="Server"
                                            Text="Edit" CssClass="bluebtn" BackColor="transparent" BorderStyle="None" BorderColor="transparent">
                                        </asp:Button>
                                        <asp:Button ID="btnSaveFin" OnClick="btnSave_Click" runat="Server" Text="Save" CssClass="bluebtn"
                                            BackColor="transparent" BorderStyle="None"  OnClientClick="return Validate()" BorderColor="transparent"></asp:Button>
                                        <asp:Button ID="btnDeleteFin" OnClick="btnDelete_Click" runat="Server" Text="Delete"
                                            CssClass="redbtnbig" BackColor="transparent" Visible="false" BorderStyle="None"
                                            BorderColor="transparent"></asp:Button>
                                        <asp:Button ID="btnCancelFin" runat="server" Text="Cancel" CssClass="redbtnbig" BackColor="transparent"
                                            BorderStyle="None" OnClick="btnCancel_Click" Visible="false" BorderColor="transparent">
                                        </asp:Button>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td align="center">
                            <div style="position: relative; overflow: auto; width:820px; height: 200px;">
                                <asp:GridView ID="grvFileType" runat="server" CssClass="mGrid" GridLines="Vertical"
                                    CellPadding="4" AutoGenerateColumns="False" OnRowDataBound="grvFileType_RowDataBound" OnSelectedIndexChanged="grvFileType_SelectedIndexChanged">
                                    <Columns>
                                        <asp:BoundField DataField="FIN_ID" SortExpression="FIN_ID" HeaderText="Financial ID">
                                            <ItemStyle Wrap="true"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:BoundField DataField="FILEGEN_ID" HeaderText="File ID">
                                            <ItemStyle Wrap="true"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:BoundField DataField="FILEGEN_NAME" HeaderText="File Name">
                                            <ItemStyle Wrap="true"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:BoundField DataField="FILEGEN_DESC" HeaderText="File Desc">
                                            <ItemStyle Wrap="true"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:BoundField DataField="FILEGEN_START" HeaderText="FileName Start Position">
                                            <ItemStyle Wrap="true"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:BoundField DataField="FILEGEN_FORMAT" HeaderText="Date Format">
                                            <ItemStyle Wrap="true"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:BoundField DataField="FILEGEN_EXT" HeaderText="File Extension">
                                            <ItemStyle Wrap="true"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:BoundField DataField="SNO" SortExpression="SNO" HeaderText="SNO">
                                            <ItemStyle Wrap="true"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:BoundField DataField="STATUS" SortExpression="STATUS" HeaderText="Status">
                                            <ItemStyle Wrap="true"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:BoundField DataField="MAKER_ID" SortExpression="STATUS" HeaderText="MakerID">
                                        </asp:BoundField>
                                        <asp:BoundField DataField="CHECKER_ID" SortExpression="STATUS" HeaderText="CheckerID">
                                         </asp:BoundField>
                                        <asp:BoundField DataField="CREATED_DATE" SortExpression="STATUS" HeaderText="CREATED DATE">
                                         </asp:BoundField>
                                        <asp:BoundField DataField="AUTHORIZE_DATE" SortExpression="STATUS" HeaderText="AUTHORIZE DATE">
                                         </asp:BoundField>
                                         <asp:BoundField DataField="REASON_CODE" SortExpression="REASON_CODE"
                                             HeaderText="REASON CODE"></asp:BoundField>
                                         <asp:BoundField DataField="REMARKS" SortExpression="REMARKS" HeaderText="REMARK">
                                                </asp:BoundField>
                                        <asp:CommandField ShowSelectButton="true" HeaderText="Select For Edit/Delete ">
                                            <ItemStyle Wrap="true" ForeColor="black" HorizontalAlign="Center" VerticalAlign="Middle">
                                            </ItemStyle>
                                        </asp:CommandField>
                                        <asp:BoundField ReadOnly="true" DataField="DELETE_STATUS" SortExpression="DELETE_STATUS"
                                            HeaderText="Delete Status"></asp:BoundField>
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
    <div id="Div2" runat="server" style="position: absolute; top: 130px; left: 140px;
                width: 600px; height: 40px;" align="center">
                <table>
                    <tr>
                        <td align="center">
                            <center><asp:Label ID="lblOutfileTypeVal" runat="server" Text="" CssClass="lbl" Height="30px"
                                Width="861px" Font-Bold="True" Font-Size="13pt"></asp:Label></center>
                        </td>
                    </tr>
                </table>
            </div>
</asp:Content>
