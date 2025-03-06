<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="Config_Device_Source_Map.aspx.cs" Inherits="StarRecon.Config_Device_Source_Map" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" language="javascript">
        function pageLoad() {
            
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
                                        Hardware Configuration
                                    </HeaderTemplate>
                                    <ContentTemplate>
                                        <asp:Panel ID="PnlPwdConfig" Height="400px" runat="server">
                                            <center>
                                                <table cellspacing="0" cellpadding="0" bgcolor="#ffffff" border="0" style="height: 60%;
                                                    width: 65%;" align="center">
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
                                                                                <asp:Label ID="lblDevType" runat="server" Text="Device Type" CssClass="lbl"></asp:Label>
                                                                            </td>
                                                                            <td width="25%">
                                                                                <asp:DropDownList ID="ddlDeviceType" runat="server" CssClass="txt"  AutoPostBack="true"></asp:DropDownList>
                                                                            </td>
                                                                        </tr>
                                                                        <tr align="left">
                                                                            <td width="25%">
                                                                                <asp:Label ID="lblRollbackFully" runat="server" Text="Full Rollback Feature" CssClass="lbl"></asp:Label>
                                                                            </td>
                                                                            <td width="25%">
                                                                                <div id="div2" runat="server" style="border: solid 1px #147594; width: 155px;">
                                                                                    <asp:RadioButtonList ID="rblRollbackFully" runat="server" CssClass="rbl" AutoPostBack="true"
                                                                                        RepeatDirection="Horizontal" Height="10px" Width="145px">
                                                                                        <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                                                                                        <asp:ListItem Text="No" Value="N" Selected="True"></asp:ListItem>
                                                                                    </asp:RadioButtonList>
                                                                                </div>
                                                                            </td>
                                                                        </tr>
                                                                         <tr align="left">
                                                                            <td width="25%">
                                                                                <asp:Label ID="lblRollbackPartial" runat="server" Text="Partial Rollback Feature" CssClass="lbl"></asp:Label>
                                                                            </td>
                                                                            <td width="25%">
                                                                                <div id="div3" runat="server" style="border: solid 1px #147594; width: 155px;">
                                                                                    <asp:RadioButtonList ID="rblRollbackPartial" runat="server" CssClass="rbl" AutoPostBack="true"
                                                                                        RepeatDirection="Horizontal" Height="10px" Width="145px">
                                                                                        <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                                                                                        <asp:ListItem Text="No" Value="N" Selected="True"></asp:ListItem>
                                                                                    </asp:RadioButtonList>
                                                                                </div>
                                                                            </td>
                                                                        </tr
                                                                         <tr align="left">
                                                                            <td width="25%">
                                                                                <asp:Label ID="lblFileName" runat="server" Text="File Name(s)" CssClass="lbl"></asp:Label>
                                                                            </td>
                                                                            <td width="25%">
                                                                                <div id="div4" runat="server" style="border: solid 1px #147594; width: 450px;max-height:180px;overflow:auto">
                                                                                    <asp:TreeView ID="tvFileName" runat="server"  AutoPostBack="true" ShowLines="true" Visible="true" ShowCheckBoxes="All"
                                                                                         ImageSet="BulletedList">
                                                                                         <ParentNodeStyle Font-Bold="False" />
                                                                                         <HoverNodeStyle Font-Underline="True" ForeColor="Purple" />
                                                                                         <SelectedNodeStyle Font-Underline="True" HorizontalPadding="0px" VerticalPadding="0px" />
                                                                                         <NodeStyle Font-Names="Verdana" Font-Size="12px" ForeColor="DarkBlue" HorizontalPadding="5px"
                                                                                             NodeSpacing="0px" VerticalPadding="0px" />
                                                                                     </asp:TreeView>
                                                                                </div>
                                                                            </td>
                                                                        </tr>
                                                                        <tr align="left">
                                                                            <td width="25%">
                                                                                <asp:Label ID="lblMinLen" runat="server" Text="Extract Thread Count" CssClass="lbl"></asp:Label>
                                                                            </td>
                                                                            <td width="25%" align="center">
                                                                                <asp:TextBox ID="txtXtractThreadCount" TabIndex="2" runat="server" CssClass="txt" MaxLength="5"></asp:TextBox>
                                                                            </td>
                                                                        </tr>
                                                                        <tr align="left">
                                                                            <td width="25%">
                                                                                <asp:Label ID="lblMaxLen" runat="server" Text="Extract File Write" CssClass="lbl"></asp:Label>
                                                                            </td>
                                                                            <td width="25%" align="center">
                                                                                <asp:TextBox ID="txtXtractFWrite" TabIndex="2" runat="server" CssClass="txt" MaxLength="10"></asp:TextBox>
                                                                            </td>
                                                                        </tr>
                                                                         <tr align="left">
                                                                            <td width="25%">
                                                                                <asp:Label ID="Label1" runat="server" Text="Upload Thread Count" CssClass="lbl"></asp:Label>
                                                                            </td>
                                                                            <td width="25%" align="center">
                                                                                <asp:TextBox ID="txtUpldThreadCount" TabIndex="2" runat="server" CssClass="txt" MaxLength="5"></asp:TextBox>
                                                                            </td>
                                                                        </tr>
                                                                        <tr align="left">
                                                                            <td width="25%">
                                                                                <asp:Label ID="Label2" runat="server" Text="Upload Bulk Insert" CssClass="lbl"></asp:Label>
                                                                            </td>
                                                                            <td width="25%" align="center">
                                                                                <asp:TextBox ID="txtUpldBulkInsert" TabIndex="2" runat="server" CssClass="txt" MaxLength="10"></asp:TextBox>
                                                                            </td>
                                                                        </tr>
                                                                        <tr align="left">
                                                                            <td width="25%">
                                                                                <asp:Label ID="lblNumber" runat="server" Text="Extract Method" CssClass="lbl"></asp:Label>
                                                                            </td>
                                                                            <td width="25%" align="center">
                                                                                <div id="divrblNumbers" runat="server" style="border: solid 1px #147594; width: 155px;">
                                                                                    <asp:RadioButtonList ID="xtractMethod" runat="server" CssClass="rbl" AutoPostBack="true"
                                                                                        RepeatDirection="Horizontal" Height="10px" Width="145px">
                                                                                        <asp:ListItem Text="Old" Value="O"></asp:ListItem>
                                                                                        <asp:ListItem Text="New" Value="N" Selected="True"></asp:ListItem>
                                                                                    </asp:RadioButtonList>
                                                                                </div>
                                                                            </td>
                                                                        </tr>
                                                                        <tr align="left">
                                                                            <td width="25%">
                                                                                <asp:Label ID="Label3" runat="server" Text="Upload Method" CssClass="lbl"></asp:Label>
                                                                            </td>
                                                                            <td width="25%" align="center">
                                                                                <div id="div1" runat="server" style="border: solid 1px #147594; width: 155px;">
                                                                                    <asp:RadioButtonList ID="upldMethod" runat="server" CssClass="rbl" AutoPostBack="true"
                                                                                        RepeatDirection="Horizontal" Height="10px" Width="145px">
                                                                                        <asp:ListItem Text="Old" Value="O"></asp:ListItem>
                                                                                        <asp:ListItem Text="New" Value="N" Selected="True"></asp:ListItem>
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
                                            </center>
                                        </asp:Panel>
                                    </ContentTemplate>
                                </ajaxToolkit:TabPanel>
                            </ajaxToolkit:TabContainer>
                        </td>
                    </tr>
                </table>
            </center>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
