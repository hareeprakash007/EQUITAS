<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="Config_FilenameBrowse.aspx.cs" Inherits="StarRecon.Config_FilenameBrowse" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" language="javascript">
        function pageLoad() {
            $("#<%= txtFilename.ClientID %>").attr('maxlength', '80');
            $("#<%= txtFileExt.ClientID %>").attr('maxlength', '10');

            $("#<%= btnSave.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= txtFilename.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please Enter File Name.' + '\n';
                    Count++;
                }
                if ($("#<%= txtFileExt.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please Enter File Extension.' + '\n';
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
    <asp:UpdatePanel ID="UpdatePanelMBC" runat="server">
        <ContentTemplate>
            <center>
                <table style="height: 50%; width: 100%;" border="0">
                    <tr>
                        <td style="width: 100%;" align="left">
                            <ajaxToolkit:TabContainer ID="ajaxTabContainer" AutoPostBack="True" TabIndex="0"
                                CssClass="fancy fancy-blue" runat="server">
                                <ajaxToolkit:TabPanel ID="AjaxTabPanelPwdConfig" TabIndex="1" runat="server">
                                    <HeaderTemplate>
                                        Filename Browse Configuration
                                    </HeaderTemplate>
                                    <ContentTemplate>
                                        <asp:Panel ID="PnlPwdConfig" Height="400px" runat="server">
                                            <center>
                                                <table cellspacing="0" cellpadding="0" bgcolor="#ffffff" border="0" style="height: 60%;
                                                    width: 40%;" align="center">
                                                    <tbody>
                                                        <tr>
                                                            <td>
                                                                <img height="25" alt="" src="Images/cureve_01.jpg" width="10" />
                                                            </td>
                                                            <td align="left" width="100%" style="background-image: url(Images/cureve_03.jpg);
                                                                background-repeat: repeat-x">
                                                            </td>
                                                            <td style="width: 15px">
                                                                <img height="25px" alt="" src="Images/cureve_05.jpg" width="10" />
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="height: 35px" valign="top" background="Images/cureve_06.jpg">
                                                                <img height="1" alt="" src="Images/cureve_06.jpg" width="10" />
                                                            </td>
                                                            <td style="height: 35px" align="center">
                                                                <table width="100%" height="60%">
                                                                    <tbody>
                                                                        <tr align="left">
                                                                            <td width="25%">
                                                                                <asp:Label ID="lblMinLen" runat="server" Text="Filename" CssClass="lbl"></asp:Label>
                                                                            </td>
                                                                            <td width="25%" align="center">
                                                                                <asp:TextBox ID="txtFilename" TabIndex="2" runat="server" CssClass="txt" MaxLength="80"></asp:TextBox>
                                                                            </td>
                                                                        </tr>
                                                                        <tr align="left">
                                                                            <td width="25%">
                                                                                <asp:Label ID="lblMaxLen" runat="server" Text="Extension" CssClass="lbl"></asp:Label>
                                                                            </td>
                                                                            <td width="25%" align="center">
                                                                                <asp:TextBox ID="txtFileExt" TabIndex="2" runat="server" CssClass="txt" MaxLength="10"></asp:TextBox>
                                                                            </td>
                                                                        </tr>
                                                                        <tr align="left">
                                                                            <td width="25%">
                                                                                <asp:Label ID="lblNumber" runat="server" Text="Status" CssClass="lbl"></asp:Label>
                                                                            </td>
                                                                            <td width="25%" align="center">
                                                                                <div id="divrblNumbers" runat="server" style="border: solid 1px #147594; width: 155px;">
                                                                                    <asp:RadioButtonList ID="fbStatus" runat="server" CssClass="rbl" AutoPostBack="true"
                                                                                        RepeatDirection="Horizontal" Height="10px" Width="145px">
                                                                                        <asp:ListItem Text="Active" Value="A"></asp:ListItem>
                                                                                        <asp:ListItem Text="Inactive" Value="D" Selected="True"></asp:ListItem>
                                                                                    </asp:RadioButtonList>
                                                                                </div>
                                                                            </td>
                                                                        </tr>
                                                                    </tbody>
                                                                </table>
                                                            </td>
                                                            <td style="width: 15px; height: 35px" background="Images/cureve_08.jpg">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="height: 15px">
                                                                <img height="15" alt="" src="Images/cureve_11.jpg" width="10" />
                                                            </td>
                                                            <td style="height: 15px" background="Images/cureve_12.jpg">
                                                                <img height="15" src="Images/cureve_12.jpg" width="1" />
                                                            </td>
                                                            <td style="width: 15px; height: 15px">
                                                                <img height="15" alt="" src="Images/cureve_14.jpg" width="14" />
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="2" align="center">
                                                                <asp:Button ID="btnNew" runat="server" BackColor="Transparent" BorderColor="Transparent"
                                                                    BorderStyle="None" CssClass="bluebtn" Text="New" OnClick="btnNew_Click" />
                                                                <asp:Button ID="btnSave" runat="server" BackColor="Transparent" BorderColor="Transparent"
                                                                    BorderStyle="None" CssClass="bluebtn" Text="Save" OnClick="btnSave_Click" />
                                                                <asp:Button ID="btnEdit" runat="server" BackColor="Transparent" BorderColor="Transparent"
                                                                    BorderStyle="None" CssClass="bluebtn" Text="Edit" OnClick="btnEdit_Click" />
                                                                <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="redbtn" BackColor="Transparent"
                                                                    BorderStyle="None" BorderColor="Transparent" OnClick="btnCancel_Click" />
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                                <table width="100%" border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
                                                    <tr>
                                                                            <td align="center">
                                                                                <div id="divMenuGrid" runat="server" style="overflow: auto; width: 910px; position: relative;">
                                                                                    <asp:GridView ID="grvFnameBrowseConfig" EmptyDataText="No Records Found" runat="server"
                                                                                        CssClass="mGrid" AutoGenerateColumns="False" Width="800px" Height="80px" GridLines="Vertical"
                                                                                   OnSelectedIndexChanged="grvMenuConfig_SelectedIndexChanged"
                                                                                        onrowdatabound="grvMenuConfig_RowDataBound">
                                                                                        <Columns>  <asp:BoundField DataField="FNB_ID" SortExpression="FNB_ID" HeaderText="ID">
                                                                                            </asp:BoundField>
                                                                                         <asp:BoundField DataField="FILE_NAME" SortExpression="FILE_NAME" HeaderText="File Name">
                                                                                            </asp:BoundField>
                                                                                           <asp:BoundField DataField="FILE_EXTENSION" SortExpression="FILE_EXTENSION" HeaderText="FILE EXTENSION">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="STATUS" SortExpression="STATUS" HeaderText="STATUS">
                                                                                            </asp:BoundField>
                                                                                            <asp:CommandField ShowSelectButton="True" HeaderText="Select Edit/Delete">
                                                                                                <ItemStyle ForeColor="Black" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                                            </asp:CommandField>
                                                                                         
                                                                                        </Columns>
                                                                                        <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                                        <RowStyle CssClass="td" Wrap="True" />
                                                                                        <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                                                                        <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="False" />
                                                                                    </asp:GridView>
                                                                                </div>
                                                                            </td>
                                                                        </tr>
                                                </table>
                                            </center>
                                        </asp:Panel>
                                    </ContentTemplate>
                                </ajaxToolkit:TabPanel>
                            </ajaxToolkit:TabContainer>
                        </td>
                    </tr>
                </table>
            </center>
             <asp:HiddenField ID="hfPageState" runat="server" /> 
             <asp:HiddenField ID="hfSelectedId" runat="server" />
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
