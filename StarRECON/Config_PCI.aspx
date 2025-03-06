<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="Config_PCI.aspx.cs" Inherits="StarRecon.Config_PCI" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<script type="text/javascript">
    function btnSave() {
        var Msg = '';
        var count = '1';
        if ($('#<%=txtPCIRptChar.ClientID%>').val() == "") {
            Msg = Msg + count + '.Please Enter Masking Character for report' +'\n';
            count++;
        }
        if ($('#<%=ddlPCIEncryptAlg.ClientID %>').val() == "0") {
            Msg = Msg + count + '.Please Select EncAlgorithm' + '\n';
            count++;
        }
        if ($('#<%=txtEncKey.ClientID %>').val() == "") {
            Msg = Msg + count + '.Please Enter EncryptKey' +'\n';
            count++;
        }
        if (Msg != '') {
            alert(Msg);
            return false;
        }
        else
            return true;
    }
    </script>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <contenttemplate>
            <table class="ContainerWrapper" style="height: 100%;" border="0px solid #000001;"
                cellpadding="2" cellspacing="0">
                <tr class="ContainerHeader">
                    <td align="center">
                        PCI Compliance Details
                    </td>
                </tr>
                <tr>
                    <td class="ContainerMargin">
                        <table class="Container" cellpadding="0" cellspacing="4" width="100%" border="0">
                            <tr>
                                <td align="center">
                                    <table style="height:100%; width:40%" border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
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
                                                            <table cellpadding="3" cellspacing="3" border="0" width="90%">
                                                                <tbody>
                                                                    <tr align="left">
                                                                        <td width="25%">
                                                                            <asp:Label ID="lblEncrypt" runat="server" Text="PCI Encryption" CssClass="lbl"></asp:Label>
                                                                        </td>
                                                                        <td width="25%" align="center">
                                                                            <div id="divrbtEncrypt" runat="server" style="border: solid 1px #147594; width: 155px;">
                                                                                <asp:RadioButtonList ID="rbtEncrypt" runat="server" CssClass="rbl" AutoPostBack="true"
                                                                                    RepeatDirection="Horizontal" Height="10px" Width="145px">
                                                                                    <asp:ListItem Text="Yes" Value="Y" Selected="True"></asp:ListItem>
                                                                                    <asp:ListItem Text="No" Value="N" ></asp:ListItem>
                                                                                </asp:RadioButtonList>
                                                                            </div>
                                                                        </td>
                                                                    </tr>
                                                                    <tr align="left">
                                                                        <td width="25%">
                                                                            <asp:Label ID="lblRptChar" runat="server" Text="Enter Masking Character in Reports"
                                                                                CssClass="lbl"></asp:Label>
                                                                        </td>
                                                                        <td width="25%" align="center">
                                                                            <asp:TextBox ID="txtPCIRptChar" AutoCompleteType="Disabled" TabIndex="2" runat="server" CssClass="txt" MaxLength="1"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr align="left">
                                                                        <td width="25%">
                                                                            <asp:Label ID="lblEncryptAlg" runat="server" Text=" PCI Encrypt Algorithm" CssClass="lbl"></asp:Label>
                                                                        </td>
                                                                        <td width="25%" align="center">
                                                                            <asp:DropDownList ID="ddlPCIEncryptAlg" TabIndex="3" runat="server" Width="157px"
                                                                                CssClass="ddl" AutoPostBack="true">
                                                                                <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                                                                                <asp:ListItem Text="3DES-3Length" Value="1"></asp:ListItem>
                                                                                
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                    </tr>
                                                                    <tr align="left">
                                                                    <td style="width:25%;">
                                                                        <asp:Label ID="lblEncKey" Text="PCI Encrypt Key" CssClass="lbl" runat="server"></asp:Label>
                                                                        </td>
                                                                        <td style="width:25%;"  align="center">
                                                                            <asp:TextBox ID="txtEncKey" runat="server" TabIndex="4" CssClass="txt"></asp:TextBox>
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
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                                        <td align="center">
                                                            <asp:Button ID="btnPCIEdit" OnClick="btnEdit_Click" runat="Server" Text="Edit" CssClass="bluebtn"
                                                                BackColor="transparent" BorderStyle="None"  BorderColor="transparent" Enabled="true">
                                                            </asp:Button>
                                                            <asp:Button ID="btnPCISave" OnClick="btnSave_Click" runat="Server" Text="Save" CssClass="bluebtn"
                                                                BackColor="transparent" BorderStyle="None" OnClientClick="return btnSave()"  BorderColor="transparent" Enabled="true">
                                                            </asp:Button>
                                                            <asp:Button ID="btnPCICancel" OnClick="btnCancel_Click" runat="server" Text="Cancel"
                                                                CssClass="redbtn" BackColor="transparent" BorderStyle="None" BorderColor="transparent">
                                                            </asp:Button>
                                                            <asp:Button ID="btnPCIDelete" OnClick="btnDelete_Click" runat="server" Text="Delete"
                                                                CssClass="redbtn" BackColor="transparent" BorderStyle="None" BorderColor="transparent">
                                                            </asp:Button>
                                                        </td>
                                                    </tr>
                            <tr>
                                <td align="center">
                                    <div style="position: relative; overflow:scroll; width: 600px; height:100px;">
                                        <asp:GridView ID="grvPCI" runat="server" CssClass="mGrid" GridLines="Vertical"
                                            CellPadding="4" AutoGenerateColumns="False" EmptyDataText="No Records Found" OnSelectedIndexChanged="grvPCI_SelectedIndexChanged">
                                            <Columns>
                                                <asp:BoundField DataField="FIN_ID" SortExpression="FIN_ID" HeaderText="Financial ID">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="PCI_FLAG" HeaderText="PCI_FLAG">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="PCI_MASK_CHAR" HeaderText="PCI_MASK_CHAR">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="PCI_ALGORITHM" SortExpression="PCI_ALGORITHM" HeaderText="PCI_ALGORITHM">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="PCI_ENCRYPT_KEY" SortExpression="PCI_ENCRYPT_KEY" HeaderText="PCI_ENCRYPT_KEY">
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
        </contenttemplate>
    </asp:UpdatePanel>
</asp:Content>
