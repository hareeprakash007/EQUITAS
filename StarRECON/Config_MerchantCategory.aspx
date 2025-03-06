<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" 
        CodeBehind="Config_MerchantCategory.aspx.cs" Inherits="StarRECON.Config_MerchantCategory" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript" language="javascript">
    function pageLoad() {
        $("#<%= txtMer_Catg_ID.ClientID %>").attr('maxlength', '8');
        $("#<%= btnSave.ClientID %>").click(function () {
            var Msg = '';
            var Count = 1;
            if ($("#<%= txtMer_Catg_ID.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Enter txt Merchant Category Code.' + '\n';
                Count++;
            }
            if ($("#<%= txtDesc.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Enter txt Merchant Category Description.' + '\n';
                Count++;
            }
//            if ($("#<%= txtRemarks.ClientID %>").val() == "") {
//                Msg = Msg + Count + '. Enter txt Merchant Remarks.' + '\n';
//                Count++;
//            }
            if (Msg != '') {
                alert(Msg);
                return false;
            }
            else
                return true;
        });

        $("#<%= txtMer_Catg_ID.ClientID %>").keypress(function (event) {
            return isNumeric("#<%= txtMer_Catg_ID.ClientID %>", event);
        });
        $("#<%= txtDesc.ClientID %>").keypress(function (event) {
            return isAlphaNumeric("#<%= txtDesc.ClientID %>", event);
        });
//        $("#<%= txtRemarks.ClientID %>").keypress(function (event) {
//            return isAlphaNumeric("#<%= txtRemarks.ClientID %>", event);
//        });
    }
    </script>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table class="ContainerWrapper" style="height: 100%;" cellpadding="2" cellspacing="0">
                <tr class="ContainerHeader">
                    <td align="center">
                        Merchant Category Configuration
                    </td>
                </tr>
                <tr>
                    <td class="ContainerMargin">
                        <table class="Container" cellpadding="0" cellspacing="4" width="100%" height="100%" border="0">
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
                                                                <asp:Label ID="lblMer_Catg_ID" runat="server" ToolTip="Merchant Category ID" Text="Merchant Category ID"
                                                                    CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtMer_Catg_ID" runat="server" CssClass="txt" ToolTip="txtMer_Catg_ID" autocomplete="off" ></asp:TextBox>
                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                    * </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblDesc" runat="server" ToolTip="Description" Text="Description"
                                                                    CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtDesc" runat="server" CssClass="txt" ToolTip="Description" autocomplete="off" 
                                                                    MaxLength="30"></asp:TextBox><font style="color: Red; font-weight: bold; font-size: 11px;
                                                                        font-family: Verdana;"> * </font>
                                                            </td>
                                                        </tr>
                                                        
                                                        <tr style="display: none">
                                                            <td>
                                                                <asp:Label ID="lblFinID" runat="server" Text="Financial ID" Width="70px" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtFinID" runat="server" Width="150px" CssClass="txt" ReadOnly="true" autocomplete="off" 
                                                                    ToolTip="Financial ID"></asp:TextBox>
                                                                    <asp:HiddenField ID="HReason" runat="server"/>
                                                                    <asp:HiddenField ID="HRemarks" runat="server"/>
                                                            </td>
                                                        </tr>
                                                        <tr >
                                                            <td>
                                                                <asp:Label ID="lblReason" runat="server" Text="Reason" Width="110px" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                 <asp:DropDownList ID="ddlReason" runat="server" CssClass="ddl" 
                                                                    Width="156px">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>

                                                      



                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblRemarks" runat="server" ToolTip="Remarks" Text="Remarks" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtRemarks" runat="server" CssClass="txt" ToolTip="Remarks" autocomplete="off" 
                                                                    MaxLength="300" TextMode="MultiLine" Height="20px" 
                                                                                                            ></asp:TextBox><font style="color: Red; font-weight: bold; font-size: 11px;
                                                                        font-family: Verdana;"></font>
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
                                            <td colspan="3" align="center">
                                                <asp:Button ID="btnNew" OnClick="btnNew_Click" runat="Server" Text="New" CssClass="bluebtn"
                                                    BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                <asp:Button ID="btnEdit" OnClick="btnEdit_Click" runat="Server" Text="Edit" CssClass="bluebtn"
                                                    BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                <asp:Button ID="btnSave" OnClick="btnSave_Click" runat="Server" Text="Save" CssClass="bluebtn"
                                                    BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                <asp:Button ID="btnDelete" OnClick="btnDelete_Click" runat="Server" Text="Delete"
                                                    CssClass="redbtnbig" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                </asp:Button>
                                                <asp:Button ID="btnCancel" OnClick="btnCancel_Click" runat="server" Text="Cancel"
                                                    CssClass="redbtnbig" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                </asp:Button>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td align="center">
                                 <div id="BinGrid" style="overflow: auto; position: relative; width: 700px; height: 190px;
                                            text-align: left;">
                                    <asp:GridView ID="grvMerID" runat="server" Width="700px" AutoGenerateColumns="False" 
                                        GridLines="Vertical" CellPadding="4" CssClass="mGrid" OnSelectedIndexChanged="grvMerID_SelectedIndexChanged"
                                        OnRowDataBound="grvMerID_RowDataBound">
                                        <Columns>
                                            <asp:BoundField DataField="MER_CATEGORY_CODE" SortExpression="MER_CATEGORY_CODE"
                                                HeaderText="ID"></asp:BoundField>
                                            <asp:BoundField DataField="MER_CATEGORY_DESC" SortExpression="MER_CATEGORY_DESC"
                                                HeaderText="Merchant Desc"></asp:BoundField>
                                           
                                            <asp:BoundField ReadOnly="true" DataField="SNo" SortExpression="SNo" HeaderText="SNo">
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
                                            <asp:CommandField ShowSelectButton="true" HeaderText="EDIT/DELETE ">
                                                <ItemStyle Wrap="true" ForeColor="black" HorizontalAlign="Center" VerticalAlign="Middle">
                                                </ItemStyle>
                                            </asp:CommandField>
                                            <asp:BoundField ReadOnly="true" DataField="DELETE_STATUS" SortExpression="DELETE_STATUS"
                                            HeaderText="Delete Status"></asp:BoundField>
                                        </Columns>
                                        <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                        <RowStyle CssClass="td" Wrap="true" />
                                        <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" />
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
                            <asp:Label ID="lblMerchantCategoryVal" runat="server" Text="" CssClass="lbl" Height="30px"
                                Width="850px" Font-Bold="True" Font-Size="13pt"></asp:Label>
                        </td>
                    </tr>
                </table>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
