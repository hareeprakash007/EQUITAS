<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" 
        AutoEventWireup="true" CodeBehind="Config_Account.aspx.cs" Inherits="StarRecon.Config_Account" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">


<script type="text/javascript" language="javascript">
    function pageLoad() {
        
        $("#<%= btnSave.ClientID %>").click(function () {
            var Msg = '';
            var Count = 1;
            if ($("#<%= ddlNetworkName.ClientID %>").val() == "0") {
                Msg = Msg + Count + '. Please select the Network Name.' + '\n';
                Count++;
            }
            if ($("#<%= txtAcctNo.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Enter txt Account Number.' + '\n';
                Count++;
            }
            if (Msg != '') {
                alert(Msg);
                return false;
            }
            else
                return true;
        });
    }
    
    </script>
    
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table class="ContainerWrapper" style="height: 100%;" border="0px solid #000001;"
                cellpadding="2" cellspacing="0">
                <tr class="ContainerHeader">
                    <td align="center">
                        Network Account Details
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
                                                                <asp:Label ID="lblFinName" runat="server" Text="Fin Name" CssClass="lbl" />
                                                            </td>
                                                            <td style="padding-left: 10px;">
                                                            <asp:DropDownList ID="ddlFinName" Enabled="false" runat="server" Width="155px" CssClass="ddl" 
                                                                    ToolTip="Fin Name"> </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 15px;">
                                                                <asp:Label ID="lblNetworkName" runat="server" Text="Network Name" CssClass="lbl" />
                                                            </td>
                                                            <td style="padding-left: 10px;">
                                                                <asp:DropDownList ID="ddlNetworkName" runat="server" Width="155px" CssClass="ddl"
                                                                    ToolTip="Network Name">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 15px;">
                                                                <asp:Label ID="lblAcctNo" runat="server" Text="Account No" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td style="padding-left: 10px;">
                                                                <asp:TextBox ID="txtAcctNo" AutoCompleteType="Disabled"  runat="server" CssClass="txt" ToolTip="Account No"
                                                                    Width="155px"></asp:TextBox><font style="color: Red; font-weight: bold; font-size: 11px;
                                                                        font-family: Verdana;"> * </font>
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
                                    <div id="BinGrid" style="overflow: auto; position: relative; width: 560px; height: 190px;
                                        text-align: left;">
                                        <asp:GridView ID="grvNetAcct" runat="server" Width="540px" CssClass="mGrid" OnSelectedIndexChanged="grvNetAcct_SelectedIndexChanged"
                                            AutoGenerateColumns="False" CellPadding="4" GridLines="Vertical" OnRowDataBound="grvNetAcct_RowDataBound">
                                            <Columns>
                                                <asp:BoundField DataField="FIN_NAME" SortExpression="FIN_NAME" HeaderText="FINANCIAL NAME">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="ENTITY_NAME" SortExpression="ENTITY_NAME" HeaderText="ENTITY NAME">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="ENTITY_ACC_NO" SortExpression="ENTITY_ACC_NO" HeaderText="ACCNO">
                                                </asp:BoundField>
                                                <asp:BoundField ReadOnly="true" DataField="SNo" SortExpression="SNo" HeaderText="SNo">
                                                </asp:BoundField>
                                                <asp:CommandField ShowSelectButton="true" ItemStyle-ForeColor="black" ItemStyle-HorizontalAlign="Center"
                                                    ItemStyle-VerticalAlign="Middle" HeaderText="Select For Edit/Delete"></asp:CommandField>
                                            </Columns>
                                            <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                            <RowStyle CssClass="td" Wrap="true" />
                                            <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" />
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
        </ContentTemplate>
    </asp:UpdatePanel>


</asp:Content>
