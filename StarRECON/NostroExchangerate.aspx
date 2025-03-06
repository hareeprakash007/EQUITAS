<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="NostroExchangerate.aspx.cs" Inherits="StarRECON.NostroExchangerate" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript" language="javascript">
    function pageLoad() {
        $("#<%= btnSave.ClientID %>").click(function () {
            var Msg = '';
            var Count = 1;          
            if ($("#<%= txtcurrname.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Please Enter the Currency Name.' + '\n';
                Count++;
            }
            if ($("#<%= txtexchangerate.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Please Enter the Exchange rate.' + '\n';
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
    <script type="text/javascript">
        function Search_Gridview(strKey) {
            var strGV = '<%= SettlementGrid.ClientID %>'
            var strData = strKey.value.toLowerCase().split(" ");
            var tblData = document.getElementById(strGV);

            var rowData;
            for (var i = 1; i < tblData.rows.length; i++) {
                rowData = tblData.rows[i].innerHTML;
                var styleDisplay = 'none';
                for (var j = 0; j < strData.length; j++) {
                    if (rowData.toLowerCase().indexOf(strData[j]) >= 0)
                        styleDisplay = '';
                    else {
                        styleDisplay = 'none';
                        break;
                    }
                }
                tblData.rows[i].style.display = styleDisplay;
            }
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
                        Nostro Exchange Rate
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
                                                                <asp:Label ID="lblFinName" runat="server" Text="Financial Name" Width="105px" CssClass="lbl"
                                                                    ForeColor="Black"></asp:Label>
                                                            </td>
                                                            <td>
                                                                 <asp:DropDownList ID="ddlFinName" runat="server" Width="150px" CssClass="ddl" ToolTip="Financial Name">
                                                                <asp:ListItem Value="0" Text="CBE"></asp:ListItem>
                                                                                    </asp:DropDownList>
                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                    * </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="Label8" runat="server"  CssClass="lbl" Text="Currency Name"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID ="txtcurrname" runat="server"  CssClass="txt" Width="150px" ></asp:TextBox>
                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                    * </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="Label21" runat="server"  CssClass="lbl" Text="Exchange Rate"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID ="txtexchangerate" runat="server"  CssClass="txt" Width="150px" ></asp:TextBox><font
                                                                        style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;"> *
                                                                    </font>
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
                                                  <asp:Button ID="btnSave" 
                                                            runat="Server" Text="Save" CssClass="bluebtn" OnClick="btnSave_Click" BackColor="Transparent" BorderStyle="None" 
                                                            BorderColor="Transparent"></asp:Button>
                                                            <asp:Button ID="btnCancel"  
                                                            runat="server" Text="Cancel" CssClass="redbtn" OnClick="btnCancel_Click" BackColor="Transparent" BorderStyle="None" 
                                                            BorderColor="Transparent"></asp:Button>
                                                            <asp:Button ID="btndelete"  
                                                            runat="server" Text="DeleteOldData" Visible="false" CssClass="redbtn" OnClick="btndelete_Click" BackColor="Transparent" BorderStyle="None" 
                                                            BorderColor="Transparent"></asp:Button>
                                                    <asp:Label ID="lblSno" runat="server" Text="sno" Visible="false"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr align="center" style="padding-left:50%">
                                      <td align="center">
                                            <asp:Label ID="Label26"  ForeColor="Brown" Font-Size="Medium" Font-Bold="true" Text="Search" runat="server" ></asp:Label>
                                           <asp:TextBox ID="Txtsearchfee" runat="server" Width="200px" Height="20px"   onkeyup="Search_Gridview(this)"></asp:TextBox>
                             </td>
                                   </tr>
                            <tr>
                                <td align="center">
                                    <div id="BinGrid" style="overflow: auto; position: relative; width: 800px; height: 220px;
                                        text-align: left;">
                                        <asp:GridView ID="SettlementGrid" runat="server" Width="700px"
                                            AutoGenerateColumns="true" EmptyDataText="No Record Found" GridLines="Vertical" CellPadding="4" CssClass="mGrid" OnRowCommand="SettlementGrid_RowCommand"  DataKeyNames="SNO">
                                            <Columns>                                                                                                                                                                       
                                                   <asp:TemplateField>
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkdelete" runat="server" CommandName="Delete" CommandArgument='<%#Eval("SNO")%>'>Delete</asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>                                 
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
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
