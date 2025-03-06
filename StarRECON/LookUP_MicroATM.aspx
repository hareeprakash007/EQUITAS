<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="LookUP_MicroATM.aspx.cs" Inherits="StarRECON.LookUP_MicroATM" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript" language="javascript">
        function disableautocompletion(id) {
            var catchControl = document.getElementById(id);
            catchControl.setAttribute("autocomplete", "off");
        }
        function pageLoad() {
            $("#<%= txtBankShare.ClientID %>").keypress(function (event) {
                return isNumeric("#<%= txtBankShare.ClientID %>", event);
            });
            $("#<%= txtInterchange.ClientID %>").keypress(function (event) {
                return isNumeric("#<%= txtInterchange.ClientID %>", event);
            });


            $("#<%= txtTDS.ClientID %>").on("input", function (evt) {
                var self = $(this);
                self.val(self.val().replace(/[^0-9\.]/g, ''));
                if ((evt.which != 46 || self.val().indexOf('.') != -1) && (evt.which < 48 || evt.which > 57)) {
                    evt.preventDefault();
                }
            });
        }


    </script>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table border="0" cellpadding="0" cellspacing="0" align="center" width="100%">
                <tr>
                    <td align="center">
                        <asp:Label ID="lblMsg" Visible="false" runat="server" Text="alert" CssClass="lbl"
                            Height="30px" Width="861px" Font-Bold="True" Font-Size="13pt" ForeColor="Green"></asp:Label>
                    </td>
                </tr>
            </table>
            <table class="ContainerWrapper" style="height: 100%;" cellpadding="2" cellspacing="0">
                <tr class="ContainerHeader">
                    <td align="center">
                        Lookup Micro ATM Details
                    </td>
                </tr>
                <tr>
                    <td class="ContainerMargin">
                        <table class="Container" cellpadding="0" cellspacing="4" style="width: 100%; height: 100%;"
                            border="0">
                            <%----------------------------------------FIELDS STARTS---------------------------------------%>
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
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblPartner" runat="server" Text="PARTNER    :" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtPartner" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="PARTNER" MaxLength="30"></asp:TextBox><font style="color: Red;
                                                                        font-weight: bold; font-size: 11px; font-family: Verdana;"> * </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <%--INTERCHANGE--%>
                                                                <asp:Label ID="lblInterchange" runat="server" Text="INTERCHANGE    :" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtInterchange" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="INTERCHANGE" MaxLength="6"></asp:TextBox><font style="color: Red;
                                                                        font-weight: bold; font-size: 11px; font-family: Verdana;"> * </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <%--BANKSHARE--%>
                                                                <asp:Label ID="lblBankShare" runat="server" Text="BANKSHARE    :" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtBankShare" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="BANKSHARE" MaxLength="6"></asp:TextBox><font style="color: Red;
                                                                        font-weight: bold; font-size: 11px; font-family: Verdana;"> * </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <%--CARD_ACCEPTOR_ID--%>
                                                                <asp:Label ID="lblCardAcceptorID" runat="server" Text="CARD ACCEPTOR ID    :" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtCardAcceptorID" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="CARD ACCEPTOR ID" MaxLength="20"></asp:TextBox><font style="color: Red;
                                                                        font-weight: bold; font-size: 11px; font-family: Verdana;"> * </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <%--TDS--%>
                                                                <asp:Label ID="lblTDS" runat="server" Text="TDS    :" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtTDS" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="TDS" MaxLength="5"></asp:TextBox><font style="color: Red;
                                                                        font-weight: bold; font-size: 11px; font-family: Verdana;"> * </font>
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
                                                <asp:Button ID="btnNewInt" OnClick="btnNew_Click" runat="Server" Text="New" CssClass="bluebtn"
                                                    BackColor="transparent" BorderStyle="None" BorderColor="transparent"></asp:Button>
                                                <asp:Button ID="btnEditInt" OnClick="btnEdit_Click" runat="Server" Text="Edit" CssClass="bluebtn"
                                                    BackColor="transparent" BorderStyle="None" BorderColor="transparent"></asp:Button>
                                                <asp:Button ID="btnSaveInt" OnClick="btnSave_Click" runat="Server" Text="Save" CssClass="bluebtn"
                                                    BackColor="transparent" BorderStyle="None" BorderColor="transparent"></asp:Button>
                                                <asp:Button ID="btnDeleteInt" OnClick="btnDelete_Click" runat="Server" Text="Delete"
                                                    CssClass="redbtnbig" BackColor="transparent" BorderStyle="None" BorderColor="transparent"
                                                    Height="26px" Width="80px"></asp:Button>
                                                <asp:Button ID="btnCancelInt" OnClick="btnCancel_Click" runat="server" Text="Cancel"
                                                    CssClass="redbtnbig" BackColor="transparent" BorderStyle="None" BorderColor="transparent"
                                                    Height="26px" Width="80px"></asp:Button>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <%----------------------------------------FIELDS END---------------------------------------%>
                            <%----------------------------------------GRID STARTS---------------------------------------%>
                            <tr>
                                <td align="center">
                                    <div id="BinGrid" style="overflow: auto; position: relative; width: 640px; height: 150px;
                                        text-align: left;">
                                        <asp:GridView ID="grvBin" runat="server" Width="600px" AutoGenerateColumns="False"
                                            OnSelectedIndexChanged="grvBin_SelectedIndexChanged" GridLines="Vertical" CellPadding="5"
                                            CssClass="mGrid" OnRowDataBound="grvBin_RowDataBound" EmptyDataText="No Records Found">
                                            <%--OnSelectedIndexChanged="grvBin_SelectedIndexChanged"--%>
                                            <%--OnRowDataBound="grvBin_RowDataBound"--%>
                                            <Columns>
                                                <asp:BoundField DataField="SNO" SortExpression="SNO" HeaderText="SNO">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="PARTNER" SortExpression="PARTNER" HeaderText="Partner Name">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="INTERCHANGE" SortExpression="INTERCHANGE" HeaderText="Interchange">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="BANKSHARE" SortExpression="BANKSHARE" HeaderText="BankShare">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="CARD_ACCEPTOR_ID" SortExpression="CARD_ACCEPTOR_ID" HeaderText="Card Acceptor ID">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="TDS" SortExpression="TDS" HeaderText="TDS"></asp:BoundField>
                                                <asp:CommandField ShowSelectButton="true" ItemStyle-ForeColor="black" ItemStyle-HorizontalAlign="Center"
                                                    ItemStyle-VerticalAlign="Middle" HeaderText="Select For Edit/Delete"></asp:CommandField>
                                                <%--<asp:BoundField ReadOnly="true" DataField="DELETE_STATUS" SortExpression="DELETE_STATUS"
                                                    HeaderText="Delete Status"></asp:BoundField>--%>
                                            </Columns>
                                            <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                            <RowStyle CssClass="td" Wrap="true" />
                                            <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" />
                                            <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                        </asp:GridView>
                                    </div>
                                </td>
                            </tr>
                            <%----------------------------------------GRID END---------------------------------------%>
                        </table>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
