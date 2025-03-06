<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="Config_ATMErrorCode.aspx.cs" Inherits="StarRecon.Config_ATMErrorCode" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript" language="javascript">
        function pageLoad() {
            $("#<%= txtErrCode.ClientID %>").attr('maxlength', '3');
            $("#<%= btnSave.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= ddlFinName.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Select Financial Name.' + '\n';
                    Count++;
                }
                if ($("#<%= ddlEJType.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Select ATMEJ Type.' + '\n';
                    Count++;
                }
                if ($("#<%= txtErrCode.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter txt Error Code.' + '\n';
                    Count++;
                }
                if ($("#<%= txtErrCategory.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter txt Error Category.' + '\n';
                    Count++;
                }
                if ($("#<%= txtErrDesc.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter txt Error Description.' + '\n';
                    Count++;
                }
                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                    return true;
            });

            $("#<%= txtErrCode.ClientID %>").keypress(function (event) {
                return isNumeric("#<%= txtErrCode.ClientID %>", event);
            });

        }

        function disableautocompletion(id) {
            var catchControl = document.getElementById(id);
            catchControl.setAttribute("autocomplete", "off");
        }
    </script>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table class="ContainerWrapper" style="height: 100%;" border="0px solid #000001;"
                cellpadding="2" cellspacing="0">
                <tr class="ContainerHeader">
                    <td align="center">
                        ATM Error Code Details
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
                                                            <td style="padding-left: 15px;">
                                                                <asp:Label ID="lblFinName" runat="server" Text="Financial Name" CssClass="lbl" />
                                                            </td>
                                                            <td style="padding-left: 10px;">
                                                                <asp:DropDownList ID="ddlFinName" runat="server" CssClass="ddl" ToolTip="Financial Name"
                                                                    AutoPostBack="true" onselectedindexchanged="ddlFinName_SelectedIndexChanged">
                                                                </asp:DropDownList>
                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                    * </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 15px;">
                                                                <asp:Label ID="lblEJType" runat="server" Text="ATMEJ Type" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td style="padding-left: 10px;">
                                                                <asp:DropDownList ID="ddlEJType" runat="server" CssClass="ddl" ToolTip="ATMEJ Name"
                                                                    AutoPostBack="true">
                                                                </asp:DropDownList>
                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                    * </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 15px;">
                                                                <asp:Label ID="lblErrCode" runat="server" Text="Error Code" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td style="padding-left: 10px;">
                                                                <asp:TextBox ID="txtErrCode" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"  runat="server" CssClass="txt" ToolTip="Error Code" MaxLength="50"></asp:TextBox><font
                                                                    style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;"> *
                                                                </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 15px;">
                                                                <asp:Label ID="lblErrCategory" runat="server" Text="Error Category" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td style="padding-left: 10px;">
                                                                <asp:TextBox ID="txtErrCategory" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"  runat="server" CssClass="txt" ToolTip="Error Category"
                                                                    MaxLength="50"></asp:TextBox><font style="color: Red; font-weight: bold; font-size: 11px;
                                                                        font-family: Verdana;"> * </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 15px;">
                                                                <asp:Label ID="lblErrDesc" runat="server" Text="Error Description" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td style="padding-left: 10px;">
                                                                <asp:TextBox ID="txtErrDesc" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"  runat="server" CssClass="txt" ToolTip="Error Description"
                                                                    MaxLength="100"></asp:TextBox><font style="color: Red; font-weight: bold; font-size: 11px;
                                                                        font-family: Verdana;"> * </font>
                                                            </td>
                                                        </tr>
                                                        <tr style="display: none">
                                                            <td>
                                                                <asp:Label ID="lblFinID" runat="server" Text="Financial ID" Width="70px" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtFinID" runat="server" Width="150px" CssClass="txt" ReadOnly="true"
                                                                    ToolTip="Financial ID"></asp:TextBox>
                                                                    <asp:HiddenField ID="HReason" runat="server"/>
                                                                    <asp:HiddenField ID="HRemarks" runat="server"/>
                                                            </td>
                                                        </tr>
                                                         <tr >
                                                            <td style="padding-left: 15px;">
                                                                <asp:Label ID="lblReason" runat="server" Text="Reason" Width="70px" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td style="padding-left: 10px;">
                                                                 <asp:DropDownList ID="ddlReason" runat="server" CssClass="ddl"
                                                                    Width="156px">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr >
                                                            <td style="padding-left: 15px;">
                                                                <asp:Label ID="lblRemarks" runat="server" Text="Remarks" Width="70px" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td style="padding-left: 10px;">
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
                                                <asp:Button ID="btnNew" runat="Server" Text="New" CssClass="bluebtn" BackColor="Transparent"
                                                    BorderStyle="None" BorderColor="Transparent" OnClick="btnNew_Click"></asp:Button>
                                                <asp:Button ID="btnEdit" runat="Server" Text="Edit" CssClass="bluebtn" BackColor="Transparent"
                                                    BorderStyle="None" BorderColor="Transparent" OnClick="btnEdit_Click"></asp:Button>
                                                <asp:Button ID="btnSave" runat="Server" Text="Save" CssClass="bluebtn" BackColor="Transparent"
                                                    BorderStyle="None" BorderColor="Transparent" OnClick="btnSave_Click"></asp:Button>
                                                <asp:Button ID="btnDelete" runat="Server" Text="Delete" CssClass="bluebtn" BackColor="Transparent"
                                                    BorderStyle="None" BorderColor="Transparent" OnClick="btnDelete_Click"></asp:Button>
                                                <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="redbtn" BackColor="Transparent"
                                                    BorderStyle="None" BorderColor="Transparent" OnClick="btnCancel_Click"></asp:Button>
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
                                    <div id="BinGrid" style="overflow: auto; left:2%; position: relative; width: 820px; height: 190px;
                                        text-align: left;">
                                        <asp:GridView ID="grvATMErrorCodeConfig" runat="server" Width="810px" CssClass="mGrid"
                                            OnSelectedIndexChanged="grvATMErrorCodeConfig_SelectedIndexChanged" AutoGenerateColumns="False"
                                            CellPadding="5" GridLines="Vertical" OnRowDataBound="grvATMErrorCodeConfig_RowDataBound">
                                            <Columns>
                                                <asp:BoundField DataField="FIN_NAME" SortExpression="FIN_NAME" HeaderText="FINANCIAL NAME">
                                                <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="TERMINAL_TYPE" SortExpression="TERMINAL_TYPE" HeaderText="TERMINAL TYPE">
                                                <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="ERROR_CODE" SortExpression="GROUERROR_CODEP_NAME" HeaderText="ERROR CODE">
                                                <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="ERROR_CODE_CATEGORY" SortExpression="ERROR_CODE_CATEGORY"
                                                    HeaderText="ERROR_CODE CATEGORY">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="ERROR_CODE_DESC" SortExpression="ERROR_CODE_DESC" HeaderText="ERROR_CODE DESC">
                                                <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="SNo" SortExpression="SNo" HeaderText="SNO">
                                                <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="STATUS" SortExpression="STATUS" HeaderText="Status">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="MAKER_ID" SortExpression="MAKER_ID" HeaderText="Maker User">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="CHECKER_ID" SortExpression="CHECKER_ID"
                                                    HeaderText="Checker User">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="CREATED_DATE" SortExpression="CREATED_DATE" HeaderText="Created Date">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="AUTHORIZE_DATE" SortExpression="AUTHORIZE_DATE" HeaderText="Authorized/Rejected Date">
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
                                            <PagerStyle BackColor="#ece1e1" ForeColor="White" HorizontalAlign="Center"></PagerStyle>
                                        </asp:GridView>
                                    </div>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                </td>
                                <td>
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
                            <asp:Label ID="lblATMErrorCodeVal" runat="server" Text="" CssClass="lbl" Height="30px"
                                Width="461px" Font-Bold="True" Font-Size="13pt"></asp:Label>
                        </td>
                    </tr>
                </table>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
