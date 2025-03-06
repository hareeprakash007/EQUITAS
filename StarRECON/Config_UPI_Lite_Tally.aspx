<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="Config_UPI_Lite_Tally.aspx.cs" Inherits="StarRECON.Config_UPI_Lite_Tally" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript" language="javascript">


        function pageLoad() {
            $("#<%= txtDate.ClientID %>").unbind();
            $("#<%= txtDate.ClientID %>").datepicker();
            $("#<%= btnFilter.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                var dateValue = $("#<%= txtDate.ClientID %>").val();
                var lrnValue = $("#<%= txtLRN.ClientID %>").val();

                if (dateValue.trim() === "" && lrnValue.trim() === "") {
                    alert('Please enter either the Date or the LRN...');
                    return false;
                }
                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                return true;
            });
            $("#<%= btnupdate.ClientID %>").click(function () {
                var remarks = $("#<%= txtRemarks.ClientID %>").val();

                if (remarks.trim() === "") {
                    alert('Please enter the remarks.');
                    return false;
                }

                return true;
            });

        }
    </script>
    
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">
                <tr align="center">
                    <td align="center">
                        <asp:Label ID="lblMsg" runat="server" Text="" CssClass="lblAlert" ForeColor="Green"></asp:Label>
                    </td>
                </tr>
            </table>
            <table class="ContainerWrapper" style="height: 100%;" cellpadding="2" cellspacing="0">
                <tr class="ContainerHeader">
                    <td align="center">
                        UPI Lite Balance Tally
                    </td>
                </tr>
                <tr>
                    <td class="ContainerMargin">
                        <table class="Container" cellpadding="0" cellspacing="4" style="width: 100%; height: 100%;"
                            border="0">
                            <tr>
                                <td align="center">
                                    <table style="width: 40%; height: 100%;" border="0" cellpadding="0" cellspacing="0"
                                        bgcolor="#FFFFFF">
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
                                                                <asp:Label ID="lblDate" runat="server" Text="Date" Font-Bold="True" Width="105px"
                                                                    CssClass="lbl" ForeColor="Black"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtDate" runat="server" Width="280px" Height="20px" CssClass="txt"
                                                                    BorderStyle="Solid" BorderWidth="2px" Font-Bold="True"></asp:TextBox>
                                                                <%--<font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                    * </font>--%>
                                                            </td>
                                                            <%--<td colspan="3">
                                                                <asp:Button ID="btnFilter" runat="Server" Text="Filter" OnClick="btnFilter_Click"
                                                                    CssClass="bluebtn" Height="20px" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                                </asp:Button>
                                                            </td>--%>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblLRN" runat="server" Text="LRN" Font-Bold="True" CssClass="lbl"
                                                                    ForeColor="Black"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtLRN" runat="server" Width="280px" Height="20px" CssClass="txt"
                                                                    BorderStyle="Solid" BorderWidth="2px" Font-Bold="True"></asp:TextBox>
                                                            </td>
                                                            <%--    <td>
                                                                <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/Images/Search.png" AlternateText="exmaple" />
                                                            </td>--%>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblNPCIAMOUNT" runat="server" Font-Bold="True" Text="NPCI Amount"
                                                                    CssClass="lbl" ForeColor="Black"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtNPCI" runat="server" Width="280px" Height="20px" CssClass="txt"
                                                                    BorderStyle="Solid" BorderWidth="2px" Font-Bold="True"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblLITEBALANCE" runat="server" Text="LITE Balance" Font-Bold="True"
                                                                    CssClass="lbl" ForeColor="Black"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtLITEBALANCE" runat="server" Width="280px" Height="20px" CssClass="txt"
                                                                    BorderStyle="Solid" BorderWidth="2px" Font-Bold="True"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblDifference" runat="server" Text="Difference" Font-Bold="True" CssClass="lbl"
                                                                    ForeColor="Black"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtDIFFERENCE" runat="server" Width="280px" Height="20px" CssClass="txt"
                                                                    BorderStyle="Solid" BorderWidth="2px" Font-Bold="True"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblRemarks" runat="server" Text="Remarks" Font-Bold="True" CssClass="lbl"
                                                                    ForeColor="Black"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtRemarks" runat="server" Width="280px" Height="20px" CssClass="txt"
                                                                    BorderStyle="Solid" BorderWidth="2px" Font-Bold="True"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="3">
                                                                <asp:Button ID="btnFilter" runat="Server" Style="margin-left: 76px;" Text="Filter"
                                                                    OnClick="btnFilter_Click" CssClass="bluebtn" Height="26px" BackColor="Transparent"
                                                                    BorderStyle="None" BorderColor="Transparent"></asp:Button>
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
                                                <asp:Button ID="btnupdate" runat="Server" Text="Update" OnClick="btnUpdate_Click"
                                                    CssClass="bluebtn" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                </asp:Button>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td align="center">
                                    <%--<input type="text" id="txtSearchLRN" placeholder="Search LRN">--%>
                                    <div id="upiliteGrid" style="overflow: auto; position: relative; width: 850px; height: 220px;
                                        text-align: left;">
                                        <asp:GridView ID="grvupilite" runat="server" Width="800px" AutoGenerateColumns="False"
                                            GridLines="Vertical" CellPadding="4" CssClass="mGrid" OnSelectedIndexChanged="grvupilite_SelectedIndexChanged"
                                            EmptyDataText="No Records Found">
                                            <Columns>
                                                <asp:BoundField DataField="FDATE" SortExpression="FDATE" HeaderText="FDATE"></asp:BoundField>
                                                <asp:BoundField DataField="LRN" SortExpression="LRN" HeaderText="LRN"></asp:BoundField>
                                                <asp:BoundField DataField="NPCI_ARRIVED_AMOUNT" SortExpression="NPCI_ARRIVED_AMOUNT"
                                                    HeaderText="NPCI_ARRIVED_AMOUNT"></asp:BoundField>
                                                <asp:BoundField DataField="CLOSING_BALANCE" SortExpression="CLOSING_BALANCE"
                                                    HeaderText="CLOSING_BALANCE"></asp:BoundField>
                                                <asp:BoundField DataField="DIFFERENCE" SortExpression="DIFFERENCE" HeaderText="DIFFERENCE">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="REMARKS" SortExpression="REMARKS" HeaderText="REMARKS">
                                                </asp:BoundField>
                                                <asp:CommandField ShowSelectButton="true" ItemStyle-ForeColor="black" ItemStyle-HorizontalAlign="Center"
                                                    ItemStyle-VerticalAlign="Middle" HeaderText="SELECT FOR EDIT/DELETE"></asp:CommandField>
                                            </Columns>
                                            <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                            <RowStyle CssClass="td" Wrap="true" />
                                            <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" />
                                            <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                        </asp:GridView>
                                    </div>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
