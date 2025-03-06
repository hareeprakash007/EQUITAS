<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Encollect_Movement.aspx.cs"
    Inherits="StarRECON.Encollect_Movement" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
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
            <table class="ContainerWrapper" style="height: inherit; width: 100%" cellpadding="2"
                cellspacing="0">
                <tr class="ContainerHeader">
                    <td align="center">
                        Encollect Movement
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
                                                            <td style="width: 35%; padding-left: 25px;">
                                                                <asp:Label ID="lblEntity" runat="server" Text=" Entity Name" CssClass="lbl" ></asp:Label>
                                                            </td>
                                                            <td style="width: 40%;">
                                                                <asp:DropDownList ID="ddlEntity" runat="server" CssClass="ddl" ToolTip="Entiy Name" OnSelectedIndexChanged="ddlEntity_SelectedIndexChanged"
                                                                    AutoPostBack="True">
                                                                    <asp:ListItem Value="--Select--" Text="--Select--"> </asp:ListItem>
                                                                    <asp:ListItem Value="1" Text="Encollect"></asp:ListItem>
                                                                       <%--<asp:ListItem Value="2" Text="Bkstatement"></asp:ListItem>
                                                                          <asp:ListItem Value="3" Text="Host"></asp:ListItem>--%>
                                                                </asp:DropDownList>
                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                    * </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 35%; padding-left: 25px;">
                                                                <asp:Label ID="lblAcno" runat="server" Text=" Account Number " CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td style="width: 40%;">
                                                                <asp:DropDownList ID="ddlAcno" runat="server" CssClass="ddl" ToolTip="Account Number" OnSelectedIndexChanged="ddlAcno_SelectedIndexChanged"
                                                                    AutoPostBack="True">
                                                                </asp:DropDownList>
                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                    * </font>
                                                            </td>
                                                        </tr>

                                                          <tr>
                                                            <td style="width: 35%; padding-left: 25px;">
                                                                <asp:Label ID="lblTxnUniqueId" runat="server" Text=" Txn Unique Id " CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td style="width: 40%;">
                                                                <asp:DropDownList ID="ddlTxnUniqueId" runat="server" CssClass="ddl" ToolTip="Txn Unique Id" OnSelectedIndexChanged="ddlTxnUniqueId_SelectedIndexChanged"
                                                                    AutoPostBack="True">
                                                                </asp:DropDownList>
                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                    * </font>
                                                            </td>
                                                        </tr>
  
                                                        <tr>
                                                            <td style="width: 35%; padding-left: 25px;">
                                                                <asp:Label ID="lblEntityMove" runat="server" Text=" Entity Movement" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td style="width: 40%;">
                                                                <asp:DropDownList ID="ddlEntityMovetype" runat="server" CssClass="ddl" ToolTip="Movement Type"
                                                                    AutoPostBack="True">
                                                                    <asp:ListItem Value="--Select--" Text="--Select--"> </asp:ListItem>
                                                                    <asp:ListItem Value="1" Text="Pending To Exception"></asp:ListItem>
                                                                    <asp:ListItem Value="2" Text="Exception To Pending"></asp:ListItem>
                                                                </asp:DropDownList>
                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                    * </font>
                                                            </td>
                                                        </tr>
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
                                    <asp:Button ID="btnMove" runat="Server" Text="Move" CssClass="bluebtn" BackColor="transparent" OnClick="btnMove_Click"
                                        BorderStyle="None" BorderColor="transparent" OnClientClick="return btnMovefn();">
                                    </asp:Button>
                                    <asp:Button ID="btnCancelInt" runat="server" Text="Cancel" CssClass="redbtnbig" BackColor="transparent" OnClick="btnCancelInt_Click"
                                        BorderStyle="None" BorderColor="transparent" Height="26px" Width="80px"></asp:Button>
                                    <%-- OnClick="btnCancel_Click" --%>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <%-- <tr>
                                <td style="width: 20%" align="center">
                                    <div style="position: relative; padding-top: 5px; ">
                                       
                                    </div>
                                
                                        <asp:GridView ID="GridTxnSplit" runat="server" AutoGenerateColumns="false" CssClass="mGrid" 
                                            Width="60%" CellPadding="4" ShowHeaderWhenEmpty="true" GridLines="Vertical"
                                            EmptyDataText="No records Found" DataKeyNames="TXN_UNIQUE_ID"  OnRowCancelingEdit="GridTxnSplit_RowCancelingEdit"  OnRowEditing="GridTxnSplit_RowEditing"
                                            OnRowUpdating="GridTxnSplit_RowUpdating">
                                            <HeaderStyle Wrap="false" />
                                            <%-- OnRowCancelingEdit="GridTxnSplit_RowCancelingEdit"
                                            OnRowDeleting="GridTxnSplit_RowDeleting" OnRowEditing="GridTxnSplit_RowEditing"
                                            OnRowUpdating="GridTxnSplit_RowUpdating"
                                            <Columns>
                                                <asp:BoundField DataField="TXN_UNIQUE_ID" SortExpression="TXN_UNIQUE_ID" HeaderText="TXN UNIQUE ID"
                                                    ReadOnly="true"></asp:BoundField>
                                                <asp:BoundField DataField="T_DATE" SortExpression="T_DATE" 
                                                    HeaderText="TXN_DATE" ReadOnly="true"></asp:BoundField>
                                                  <asp:BoundField DataField="AMOUNT_SOURCE" SortExpression="AMOUNT_SOURCE" HeaderText="AMOUNT_SOURCE" ReadOnly="true">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="AC_NUM1" SortExpression="AC_NUM1" HeaderText="ACCOUNT_NUMBER" >
                                                </asp:BoundField>
                                                 <asp:BoundField DataField="TERMINAL_ID" SortExpression="TERMINAL_ID" HeaderText="TERMINAL_NAME">
                                                </asp:BoundField>
                                                 <asp:BoundField DataField="TXN_IDENTIFIER" SortExpression="TXN_IDENTIFIER" HeaderText="PRODUCT_TYPE">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="PAY_SLIPNO" SortExpression="PAY_SLIPNO" HeaderText="PAY_SLIP_NO">
                                                </asp:BoundField>
                                                
                                                <asp:CommandField ShowEditButton="true" />
                                                <%-- 
                                                <asp:CommandField ShowDeleteButton="true" />
                                            </Columns>
                                            <FooterStyle Font-Bold="True" ForeColor="Teal" BackColor="DarkGray"></FooterStyle>
                                            <RowStyle CssClass="td" Wrap="true" />
                                            <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" HorizontalAlign="left" VerticalAlign="Top" />
                                        </asp:GridView>
                                    </div>
                                </td>
                            </tr>--%>
            </table>
            </td> </tr> </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
