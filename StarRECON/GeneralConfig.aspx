<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="GeneralConfig.aspx.cs" Inherits="StarRecon.GeneralConfig" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" language="javascript">
        function pageLoad() {
            $("#<%= txtUNMinLen.ClientID %>").attr('maxlength', '2');
            $("#<%= txtUNMaxLen.ClientID %>").attr('maxlength', '2');
            $("#<%= txtNoRet.ClientID %>").attr('maxlength', '2');

            $("#<%= txtUNMinLen.ClientID %>").keypress(function (event) {
                return isNumeric("#<%= txtUNMinLen.ClientID %>", event);
            });
            $("#<%= txtUNMaxLen.ClientID %>").keypress(function (event) {
                return isNumeric("#<%= txtUNMaxLen.ClientID %>", event);
            });
            $("#<%= txtNoRet.ClientID %>").keypress(function (event) {
                return isNumeric("#<%= txtNoRet.ClientID %>", event);
            });

            $("#<%= btnUserSave.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= txtUNMinLen.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please Enter the Minimum Length of User Name.' + '\n';
                    Count++;
                }
                if ($("#<%= txtUNMaxLen.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please Enter the Maximum Length of User Name.' + '\n';
                    Count++;
                }
                if ($("#<%= txtNoRet.ClientID %>").val() == "") {
                    Msg = Msg + Count + '.Please Enter no of user retrys.' + '\n';
                    Count++;
                }
                if ($('#<%=rbtUNChar.ClientID %> input:checked').val() == "") {
                    Msg = Msg + Count + '. Please select the Chracter need or not In User Name .' + '\n';
                    Count++;
                }
                if ($('#<%=rbtUNNumber.ClientID %> input:checked').val() == "") {
                    Msg = Msg + Count + '. Please select the Number need or not In User Name .' + '\n';
                    Count++;
                }
                if ($('#<%=rbtUNSplChar.ClientID %> input:checked').val() == "") {
                    Msg = Msg + Count + '. Please select the Special Chracter need or not In User Name .' + '\n';
                    Count++;
                }
                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                    return true;

            });



            //Member BIN Configuration
            $("#<%= txtMinLen.ClientID %>").attr('maxlength', '2');
            $("#<%= txtMaxLen.ClientID %>").attr('maxlength', '2');
            $("#<%= txtPasswordrenewal.ClientID %>").attr('maxlength', '2');
            $("#<%= txtPasswordReminder.ClientID %>").attr('maxlength', '2');
            $("#<%= btnSave.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= txtMinLen.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please Enter the Minimum Length of Password.' + '\n';
                    Count++;
                }
                if ($("#<%= txtMaxLen.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please Enter the Maximum Length of Password.' + '\n';
                    Count++;
                }
                if ($("#<%= txtMaxLen.ClientID %>").val() > $("#<%= txtMinLen.ClientID %>").val()) {
                    Msg = Msg + Count + '. Maximum Length of Password Should be greater than Minimum Length of Password .' + '\n';
                    Count++;
                }

                if ($("#<%= txtPasswordrenewal.ClientID %>").val() == "") {
                    Msg = Msg + Count + '.Please Enter the length of Renewal Password.' + '\n';
                    Count++;
                }
                if ($("#<%= txtPasswordReminder.ClientID %>").val() == "") {
                    Msg = Msg + Count + '.Please Enter the length of Remainder Password.' + '\n';
                    Count++;
                }
                if ($('#<%=rblcharacter.ClientID %> input:checked').val() == "") {
                    Msg = Msg + Count + '. Please select the Chracter need or not In password.' + '\n';
                    Count++;
                }
                if ($('#<%=rblNumbers.ClientID %> input:checked').val() == "") {
                    Msg = Msg + Count + '.Please select the Numbers need or not In password.' + '\n';
                    Count++;
                }
                if ($('#<%=rblSpecialCharacter.ClientID %> input:checked').val() == "") {
                    Msg = Msg + Count + '. Please select the Special Chracter need or not In password.' + '\n';
                    Count++;
                }
                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                    return true;
            });
            $("#<%= txtMinLen.ClientID %>").keypress(function (event) {
                return isNumeric("#<%= txtMinLen.ClientID %>", event);
            });
            $("#<%= txtMaxLen.ClientID %>").keypress(function (event) {
                return isNumeric("#<%= txtMaxLen.ClientID %>", event);
            });
            $("#<%= txtPasswordrenewal.ClientID %>").keypress(function (event) {
                return isNumeric("#<%= txtPasswordrenewal.ClientID %>", event);
            });
            $("#<%= txtPasswordReminder.ClientID %>").keypress(function (event) {
                return isNumeric("#<%= txtPasswordReminder.ClientID %>", event);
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
                                <ajaxToolkit:TabPanel ID="AjaxTabUserManageconfig" runat="server" TabIndex="0">
                                    <HeaderTemplate>
                                        UserName Configuration
                                    </HeaderTemplate>
                                    <ContentTemplate>
                                        <asp:Panel ID="PnlUserManageConfig" Height="400px" runat="server">
                                            <center>
                                                <table cellspacing="0" cellpadding="0" bgcolor="#ffffff" border="0" align="center"
                                                    style="height: 60%; width: 30%;">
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
                                                                                <asp:Label ID="lblUNMinLen" runat="server" Text="Minimum Length of User Name" CssClass="lbl"></asp:Label>
                                                                            </td>
                                                                            <td width="25%" align="center">
                                                                                <asp:TextBox ID="txtUNMinLen" TabIndex="2" runat="server" CssClass="txt" MaxLength="2"></asp:TextBox>
                                                                                <span class="Mandatory"></span>
                                                                            </td>
                                                                        </tr>
                                                                        <tr align="left">
                                                                            <td width="25%">
                                                                                <asp:Label ID="lblUNMaxLen" runat="server" Text="Maximum Length of User Name" CssClass="lbl"></asp:Label>
                                                                            </td>
                                                                            <td width="25%" align="center">
                                                                                <asp:TextBox ID="txtUNMaxLen" TabIndex="2" runat="server" CssClass="txt" MaxLength="2"></asp:TextBox>
                                                                                <span class="Mandatory"></span>
                                                                            </td>
                                                                        </tr>
                                                                        <tr align="left">
                                                                            <td width="25%">
                                                                                <asp:Label ID="lblNoRet" runat="server" Text="Number of Retry's" CssClass="lbl"></asp:Label>
                                                                            </td>
                                                                            <td width="25%" align="center">
                                                                                <asp:TextBox ID="txtNoRet" TabIndex="2" runat="server" CssClass="txt" MaxLength="2"></asp:TextBox>
                                                                                <span class="Mandatory"></span>
                                                                            </td>
                                                                        </tr>
                                                                        <tr align="left">
                                                                            <td width="25%">
                                                                                <asp:Label ID="lblUNChar" runat="server" Text="Should Contain Character" CssClass="lbl"></asp:Label>
                                                                            </td>
                                                                            <td width="25%" align="center">
                                                                                <div id="divUNChar" runat="server" style="border: solid 1px #147594; width: 155px;">
                                                                                    <asp:RadioButtonList ID="rbtUNChar" runat="server" CssClass="rbl" AutoPostBack="True"
                                                                                        RepeatDirection="Horizontal" Height="10px" Width="145px">
                                                                                        <asp:ListItem Text="Yes" Value="1" Selected="True"></asp:ListItem>
                                                                                        <asp:ListItem Text="No" Value="0"></asp:ListItem>
                                                                                    </asp:RadioButtonList>
                                                                                </div>
                                                                                <span class="Mandatory"></span>
                                                                            </td>
                                                                        </tr>
                                                                        <tr align="left">
                                                                            <td width="25%">
                                                                                <asp:Label ID="lblUNNumber" runat="server" Text="Should Contain Number" CssClass="lbl"></asp:Label>
                                                                            </td>
                                                                            <td width="25%" align="center">
                                                                                <div id="divUNNumber" runat="server" style="border: solid 1px #147594; width: 155px;">
                                                                                    <asp:RadioButtonList ID="rbtUNNumber" runat="server" CssClass="rbl" AutoPostBack="True"
                                                                                        RepeatDirection="Horizontal" Height="10px" Width="145px">
                                                                                        <asp:ListItem Text="Yes" Value="1" Selected="True"></asp:ListItem>
                                                                                        <asp:ListItem Text="No" Value="0"></asp:ListItem>
                                                                                    </asp:RadioButtonList>
                                                                                </div>
                                                                                <span class="Mandatory"></span>
                                                                            </td>
                                                                        </tr>
                                                                        <tr align="left">
                                                                            <td width="25%">
                                                                                <asp:Label ID="lblUNSplChar" runat="server" Text="Should Contain Special Character"
                                                                                    CssClass="lbl"></asp:Label>
                                                                            </td>
                                                                            <td width="25%" align="center">
                                                                                <div id="divUNSplChar" runat="server" style="border: solid 1px #147594; width: 155px;">
                                                                                    <asp:RadioButtonList ID="rbtUNSplChar" runat="server" CssClass="rbl" AutoPostBack="True"
                                                                                        RepeatDirection="Horizontal" Height="10px" Width="145px">
                                                                                        <asp:ListItem Text="Yes" Value="1" Selected="True"></asp:ListItem>
                                                                                        <asp:ListItem Text="No" Value="0"></asp:ListItem>
                                                                                    </asp:RadioButtonList>
                                                                                </div>
                                                                                <span class="Mandatory"></span>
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
                                                            <td align="center" colspan="2">
                                                                <asp:Button ID="btnUserSave" runat="server" BackColor="Transparent" BorderColor="Transparent"
                                                                    BorderStyle="None" CssClass="bluebtn" Text="Save" OnClick="btnSave_Click" />
                                                                <asp:Button ID="btnUserEdit" runat="server" BackColor="Transparent" BorderColor="Transparent"
                                                                    BorderStyle="None" CssClass="bluebtn" Text="Edit" OnClick="btnEdit_Click" />
                                                                <asp:Button ID="btnUserCancel" runat="server" Text="Cancel" CssClass="redbtn" BackColor="Transparent"
                                                                    BorderStyle="None" BorderColor="Transparent" OnClick="btnCancel_Click" />
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </center>
                                        </asp:Panel>
                                    </ContentTemplate>
                                </ajaxToolkit:TabPanel>
                                <ajaxToolkit:TabPanel ID="AjaxTabPanelPwdConfig" TabIndex="1" runat="server">
                                    <HeaderTemplate>
                                        Password Configuration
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
                                                                                <asp:Label ID="lblMinLen" runat="server" Text="Minimum Length" CssClass="lbl"></asp:Label>
                                                                            </td>
                                                                            <td width="25%" align="center">
                                                                                <asp:TextBox ID="txtMinLen" TabIndex="2" runat="server" CssClass="txt" MaxLength="2"></asp:TextBox>
                                                                            </td>
                                                                        </tr>
                                                                        <tr align="left">
                                                                            <td width="25%">
                                                                                <asp:Label ID="lblMaxLen" runat="server" Text="Maximum Length" CssClass="lbl"></asp:Label>
                                                                            </td>
                                                                            <td width="25%" align="center">
                                                                                <asp:TextBox ID="txtMaxLen" TabIndex="2" runat="server" CssClass="txt" MaxLength="2"></asp:TextBox>
                                                                            </td>
                                                                        </tr>
                                                                        <tr align="left">
                                                                            <td width="25%">
                                                                                <asp:Label ID="lblPasswordrenewal" runat="server" Text="Password Renewal Days " CssClass="lbl"></asp:Label>
                                                                            </td>
                                                                            <td width="25%" align="center">
                                                                                <asp:TextBox ID="txtPasswordrenewal" TabIndex="2" runat="server" CssClass="txt" MaxLength="3"></asp:TextBox>
                                                                            </td>
                                                                        </tr>
                                                                        <tr align="left">
                                                                            <td width="25%">
                                                                                <asp:Label ID="lblPasswordreminder" runat="server" Text="Password Reminder Days"
                                                                                    CssClass="lbl"></asp:Label>
                                                                            </td>
                                                                            <td width="25%" align="center">
                                                                                <asp:TextBox ID="txtPasswordReminder" TabIndex="3" runat="server" CssClass="txt"
                                                                                    MaxLength="2"></asp:TextBox>
                                                                            </td>
                                                                        </tr>
                                                                        <tr align="left">
                                                                            <td width="25%">
                                                                                <asp:Label ID="lblcharacter" runat="server" Text="Should Contain Character" CssClass="lbl"></asp:Label>
                                                                            </td>
                                                                            <td width="25%" align="center">
                                                                                <div id="divrblcharacter" runat="server" style="border: solid 1px #147594; width: 155px;">
                                                                                    <asp:RadioButtonList ID="rblcharacter" runat="server" CssClass="rbl" AutoPostBack="true"
                                                                                        RepeatDirection="Horizontal" Height="10px" Width="145px">
                                                                                        <asp:ListItem Text="Yes" Value="1" Selected="True"></asp:ListItem>
                                                                                        <asp:ListItem Text="No" Value="0"></asp:ListItem>
                                                                                    </asp:RadioButtonList>
                                                                                </div>
                                                                            </td>
                                                                        </tr>
                                                                        <tr align="left">
                                                                            <td width="25%">
                                                                                <asp:Label ID="lblNumber" runat="server" Text="Should Contain Number" CssClass="lbl"></asp:Label>
                                                                            </td>
                                                                            <td width="25%" align="center">
                                                                                <div id="divrblNumbers" runat="server" style="border: solid 1px #147594; width: 155px;">
                                                                                    <asp:RadioButtonList ID="rblNumbers" runat="server" CssClass="rbl" AutoPostBack="true"
                                                                                        RepeatDirection="Horizontal" Height="10px" Width="145px">
                                                                                        <asp:ListItem Text="Yes" Value="1" Selected="True"></asp:ListItem>
                                                                                        <asp:ListItem Text="No" Value="0"></asp:ListItem>
                                                                                    </asp:RadioButtonList>
                                                                                </div>
                                                                            </td>
                                                                        </tr>
                                                                        <tr align="left">
                                                                            <td width="25%">
                                                                                <asp:Label ID="lblSpecialCharacter" runat="server" Text="Should Contain Special Character"
                                                                                    CssClass="lbl"></asp:Label>
                                                                            </td>
                                                                            <td width="25%" align="center">
                                                                                <div id="divrblSpecialCharacter" runat="server" style="border: solid 1px #147594;
                                                                                    width: 155px;">
                                                                                    <asp:RadioButtonList ID="rblSpecialCharacter" runat="server" CssClass="rbl" AutoPostBack="true"
                                                                                        RepeatDirection="Horizontal" Height="10px" Width="145px">
                                                                                        <asp:ListItem Text="Yes" Value="1" Selected="True"></asp:ListItem>
                                                                                        <asp:ListItem Text="No" Value="0"></asp:ListItem>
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
