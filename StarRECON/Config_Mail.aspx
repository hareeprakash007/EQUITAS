<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="Config_Mail.aspx.cs" Inherits="StarRecon.Config_Mail" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript" language="javascript">
        function pageLoad() {
            $("#<%= txtsmtpserver.ClientID %>").attr('maxlength', '50');
            $("#<%= txtSmtpPort.ClientID %>").attr('maxlength', '4');
            $("#<%= txtFromAddress.ClientID %>").attr('maxlength', '25');
            $("#<%= txtFromAddDisplay.ClientID %>").attr('maxlength', '25');
            $("#<%= txtSMSserverPwd.ClientID %>").attr('maxlength', '40');
            $("#<%= txtSMSUserName.ClientID %>").attr('maxlength', '40');
            $("#<%= txtMsgHeader.ClientID %>").attr('maxlength', '15');



            $("#<%= btnSave.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= ddlFinMailName.ClientID %>").val() == "--Select--") {
                    Msg = Msg + Count + '. Select the Financial Name.' + '\n';
                    Count++;
                }
                if ($("#<%= txtsmtpserver.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter the SMTP server Host Name.' + '\n';
                    Count++;
                }
                if ($("#<%= txtSmtpPort.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter the SMTP server Host Name.' + '\n';
                    Count++;
                }
                if ($("#<%= txtFromAddress.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter the From address.' + '\n';
                    Count++;
                }
                if ($("#<%= txtFromAddDisplay.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter the From address display Name.' + '\n';
                    Count++;
                }
                if ($("#<%= txtFromAddPwd.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter the From address Password.' + '\n';
                    Count++;
                }

                if (Msg != '') {
                    $('#<%=lblMsg.ClientID%>').text(Msg).css('color', 'red');
                    return false;
                }
                else
                    return true;
            });

            $("#<%= btnSaveSMS.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= ddlFinName.ClientID %>").val() == "--Select--") {
                    Msg = Msg + Count + '. Select the Financial Name.' + '\n';
                    Count++;
                }
                if ($("#<%= txtSMSGateway.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter the SMS server Host Name.' + '\n';
                    Count++;
                }
                if ($("#<%= txtSMSUserName.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter the SMS server User Name.' + '\n';
                    Count++;
                }
                if ($("#<%= txtSMSserverPwd.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter the SMS Server Password.' + '\n';
                    Count++;
                }
                if ($("#<%= ddlcountry.ClientID %>").val() == "--Select--") {
                    Msg = Msg + Count + '. Select the Country Code.' + '\n';
                    Count++;
                }
                if ($("#<%= txtMsgHeader.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter the SMS Header Name.' + '\n';
                    Count++;
                }

                if (Msg != '') {
                    $('#<%=lblMsg.ClientID%>').text(Msg).css('color', 'red');
                    return false;
                }
                else
                    return true;
            });

            function EnableMailall() {

                $('#<%= ddlFinMailName.ClientID %>').removeAttr('disabled', 'disabled');
                $("#<%= txtsmtpserver.ClientID %>").removeAttr('disabled');
                $("#<%= txtSmtpPort.ClientID %>").removeAttr('disabled');
                $("#<%= txtFromAddress.ClientID %>").removeAttr('disabled');
                $("#<%= txtFromAddDisplay.ClientID %>").removeAttr('disabled');
                $("#<%= txtFromAddPwd.ClientID %>").removeAttr('disabled');
                $('#<%= ddlReasonMail.ClientID %>').removeAttr('disabled', 'disabled');
                $("#<%= txtRemarksMail.ClientID %>").removeAttr('disabled');
            }

            function EnableSMSall() {
                $('#<%= ddlFinName.ClientID %>').removeAttr('disabled', 'disabled');
                $("#<%= txtSMSGateway.ClientID %>").removeAttr('disabled');
                $("#<%= txtSMSUserName.ClientID %>").removeAttr('disabled');
                $("#<%= txtSMSserverPwd.ClientID %>").removeAttr('disabled');
                $("#<%= txtMsgHeader.ClientID %>").removeAttr('disabled');
                $("#<%= ddlcountry.ClientID %>").removeAttr('disabled', 'disabled');
                $("#<%= ddlReasonDetail.ClientID %>").removeAttr('disabled', 'disabled');
                $("#<%= txtRemarksDetail.ClientID %>").removeAttr('disabled');
            }

            function DisableMailall() {

                $('#<%= ddlFinMailName.ClientID %>').attr('disabled', 'disabled');
                $("#<%= txtsmtpserver.ClientID %>").attr('disabled');
                $("#<%= txtSmtpPort.ClientID %>").attr('disabled');
                $("#<%= txtFromAddress.ClientID %>").attr('disabled');
                $("#<%= txtFromAddDisplay.ClientID %>").attr('disabled');
                $("#<%= txtFromAddPwd.ClientID %>").attr('disabled');
                $('#<%= ddlReasonMail.ClientID %>').attr('disabled', 'disabled');
                $("#<%= txtRemarksMail.ClientID %>").attr('disabled');
            }

            function DisableSMSall() {
                $('#<%= ddlFinName.ClientID %>').attr('disabled', 'disabled');
                $("#<%= txtSMSGateway.ClientID %>").attr('disabled');
                $("#<%= txtSMSUserName.ClientID %>").attr('disabled');
                $("#<%= txtSMSserverPwd.ClientID %>").attr('disabled');
                $("#<%= txtMsgHeader.ClientID %>").attr('disabled');
                $("#<%= ddlcountry.ClientID %>").attr('disabled', 'disabled');
                $("#<%= ddlReasonDetail.ClientID %>").attr('disabled', 'disabled');
                $("#<%= txtRemarksDetail.ClientID %>").attr('disabled');
            }

            $("#<%= btnNew.ClientID %>").click(function () {
                EnableMailall();
            });

            $("#<%= btnNewSMS.ClientID %>").click(function () {
                EnableSMSall();
            });

            $("#<%= btnCancel.ClientID %>").click(function () {

                $("#<%=ddlFinMailName.ClientID %> option:selected").text('--Select--');
                $("#<%= txtsmtpserver.ClientID %>").val('');
                $("#<%= txtSmtpPort.ClientID %>").val('');
                $("#<%= txtFromAddress.ClientID %>").val('');
                $("#<%= txtFromAddDisplay.ClientID %>").val('');
                $("#<%= txtFromAddPwd.ClientID %>").val('');
                $("#<%= ddlReasonMail.ClientID %> option:selected").text('--Select--');
                $("#<%= txtRemarksMail.ClientID %>").val('');

                $("#<%= btnNew.ClientID %>").show();
                $("#<%= btnCancel.ClientID %>").show();
                $("#<%= btnSave.ClientID %>").hide();
                $("#<%= btnDelete.ClientID %>").hide();
                DisableMailall();
            });


            $("#<%= btnCancelSMS.ClientID %>").click(function () {

                $("#<%= ddlFinName.ClientID %> option:selected").text('--Select--');
                $("#<%= txtSMSGateway.ClientID %>").val('');
                $("#<%= txtSMSUserName.ClientID %>").val('');
                $("#<%= txtSMSserverPwd.ClientID %>").val('');
                $("#<%= ddlcountry.ClientID %> option:selected").text('--Select--');
                $("#<%= txtMsgHeader.ClientID %>").val('');
                $("#<%= ddlReasonDetail.ClientID %> option:selected").text('--Select--');
                $("#<%= txtRemarksDetail.ClientID %>").val('');

                $("#<%= btnNewSMS.ClientID %>").show();
                $("#<%= btnCancelSMS.ClientID %>").show();
                $("#<%= btnSaveSMS.ClientID %>").hide();
                $("#<%= btnDeleteSMS.ClientID %>").hide();
                DisableSMSall();
            });

        }
    </script>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table border="0" cellpadding="2" cellspacing="2" align="center" width="100%">
                <tr>
                    <td align="center">
                        <asp:Label ID="lblMsg" runat="server" Text="" CssClass="lblAlert"></asp:Label>
                    </td>
                </tr>
            </table>
            <div style="left: 5px; overflow: auto; position: relative;" id="divMain">
                <table style="height: 100%; width: 100%;">
                    <tr>
                        <td style="width: 100%;" align="center">
                            <div style="width: 100%; height: 100%;">
                                <ajaxToolkit:TabContainer ID="ajaxTabContainer" runat="server" CssClass="fancy fancy-blue">
                                    <ajaxToolkit:TabPanel ID="AjaxTabPanelMail" runat="server">
                                        <HeaderTemplate>
                                            Mail Server Configuration
                                        </HeaderTemplate>
                                        <ContentTemplate>
                                            <asp:Panel ID="pnlTerminalMailConfig" Height="450px" Width="900px" runat="server">
                                                <table width="80%" border="0" cellpadding="3" cellspacing="0" bgcolor="#FFFFFF" align="center">
                                                    <tr>
                                                        <td align="center">
                                                            <table width="60%" border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
                                                                <tr>
                                                                    <td>
                                                                        <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                                    </td>
                                                                    <td width="100%" background="Images/cureve_03.jpg" align="left">
                                                                        <div class="subTitle">
                                                                            Mail Server Configuration</div>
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
                                                                        <table cellpadding="3" cellspacing="3" border="0" align="center">
                                                                            <tbody>
                                                                                <tr>
                                                                                    <td valign="top">
                                                                                        <table cellpadding="4" cellspacing="4" border="0" align="center">
                                                                                            <tbody>
                                                                                                <tr>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblFinMailName" runat="server" Text="Financial Name" CssClass="lbl"
                                                                                                            ForeColor="Black"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:DropDownList ID="ddlFinMailName" runat="server" CssClass="ddl" ToolTip="Financial Name"
                                                                                                            AutoPostBack="true">
                                                                                                        </asp:DropDownList>
                                                                                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                            * </font>
                                                                                                    </td>
                                                                                                </tr>
                                                                                                <tr>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblsmtpserver" runat="server" Text="SMTP Server Name" Width="105px"
                                                                                                            CssClass="lbl" ForeColor="Black"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:TextBox ID="txtsmtpserver" runat="server" CssClass="txt" ToolTip="SMTP Server"
                                                                                                            AutoComplete="off"></asp:TextBox>
                                                                                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                            * </font>
                                                                                                    </td>
                                                                                                </tr>
                                                                                                <tr>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblSmtpPort" runat="server" Text="SMTP Port" CssClass="lbl"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:TextBox ID="txtSmtpPort" runat="server" CssClass="txt" ToolTip="SMTP Port" AutoComplete="off"
                                                                                                            onkeypress="return isNumeric(this,event);"></asp:TextBox>
                                                                                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                            * </font>
                                                                                                    </td>
                                                                                                </tr>
                                                                                                <tr>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblFromAddress" runat="server" Text="From Address" CssClass="lbl"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:TextBox ID="txtFromAddress" runat="server" CssClass="txt" ToolTip="From Address"
                                                                                                            AutoComplete="off"></asp:TextBox>
                                                                                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                            * </font>
                                                                                                    </td>
                                                                                                </tr>
                                                                                                <tr>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblFromAddPwd" runat="server" Text="From address Password" Width="70px"
                                                                                                            CssClass="lbl"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:TextBox ID="txtFromAddPwd" runat="server" CssClass="txt" ToolTip="From address Password"></asp:TextBox><font
                                                                                                            style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;"> *
                                                                                                        </font>
                                                                                                    </td>
                                                                                                </tr>
                                                                                                <tr>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblFromAddDisply" runat="server" Text="From Address Display Name"
                                                                                                            CssClass="lbl"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:TextBox ID="txtFromAddDisplay" runat="server" CssClass="txt" ToolTip="From Address Display Name"
                                                                                                            AutoComplete="off"></asp:TextBox>
                                                                                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                            * </font>
                                                                                                    </td>
                                                                                                </tr>
                                                                                                <tr>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblReasonMail" runat="server" Text="Reason" Width="70px" CssClass="lbl"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:DropDownList ID="ddlReasonMail" runat="server" CssClass="ddl">
                                                                                                        </asp:DropDownList>
                                                                                                    </td>
                                                                                                </tr>
                                                                                                <tr>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblRemarksMail" runat="server" Text="Remarks" Width="70px" CssClass="lbl"></asp:Label>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:TextBox ID="txtRemarksMail" runat="server" Style="text-transform: uppercase;"
                                                                                                            autocomplete="off" CssClass="txt" ToolTip="Remarks" onkeypress="return isAlphabetic(this,event);"
                                                                                                            MaxLength="300" TextMode="MultiLine" Height="20px"></asp:TextBox>
                                                                                                    </td>
                                                                                                </tr>
                                                                                            </tbody>
                                                                                        </table>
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
                                                                    <td colspan="2" align="center">
                                                                        <asp:Button ID="btnNew" runat="server" Text="New" CssClass="bluebtn" BackColor="Transparent"
                                                                            BorderStyle="None" BorderColor="Transparent" OnClick="btnNew_Click"></asp:Button>
                                                                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="bluebtn" BackColor="Transparent"
                                                                            BorderStyle="None" BorderColor="Transparent" OnClick="btnSave_Click"></asp:Button>
                                                                        <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="bluebtn" BackColor="Transparent"
                                                                            BorderStyle="None" BorderColor="Transparent" OnClick="btnDelete_Click"></asp:Button>
                                                                        <asp:Button ID="btnAuthorize" runat="server" Text="Authorize" CssClass="redbtn" BackColor="Transparent"
                                                                            BorderStyle="None" BorderColor="Transparent" OnClick="btnAuthorize_Click" Visible="false">
                                                                        </asp:Button>
                                                                        <asp:Button ID="btnReject" runat="server" Text="Reject" CssClass="redbtn" BackColor="Transparent"
                                                                            BorderStyle="None" BorderColor="Transparent" OnClick="btnReject_Click" Visible="false">
                                                                        </asp:Button>
                                                                        <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="redbtn" BackColor="Transparent"
                                                                            BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <div id="div4" style="overflow: auto; position: relative; width: 750px; height: 100px;
                                                                text-align: left;">
                                                                <asp:GridView ID="grvMail" runat="server" Width="720px" AutoGenerateColumns="False"
                                                                    EmptyDataText="No Record Found" GridLines="Vertical" CellPadding="5" CssClass="mGrid"
                                                                    AutoGenerateSelectButton="true">
                                                                    <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                    <Columns>
                                                                        <asp:BoundField DataField="FIN_NAME" SortExpression="FIN_NAME" HeaderText="FINANCIAL NAME">
                                                                            <ItemStyle Wrap="True"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="SMTP_SERVER" SortExpression="SMTP_SERVER" HeaderText="SMTP NAME">
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="SMTP_PORT" SortExpression="SMTP_PORT" HeaderText="SMTP PORT">
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="SMTP_FROM_ADDRESS" SortExpression="SMTP_FROM_ADDRESS"
                                                                            HeaderText="FROM ADDRESS"></asp:BoundField>
                                                                        <asp:BoundField DataField="SMTP_FROM_ADD_PWD" SortExpression="SMTP_FROM_ADD_PWD"
                                                                            HeaderText="PASSWORD"></asp:BoundField>
                                                                        <asp:BoundField DataField="FROM_ADD_DISP_NAME" SortExpression="FROM_ADD_DISP_NAME"
                                                                            HeaderText="ADD DISPLAY NAME"></asp:BoundField>
                                                                        <asp:BoundField DataField="STATUS" SortExpression="STATUS" HeaderText="Status">
                                                                            <ItemStyle Wrap="True"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="MAKER_ID" SortExpression="MAKER_ID" HeaderText="Maker User">
                                                                            <ItemStyle Wrap="True"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="CHECKER_ID" SortExpression="CHECKER_ID" HeaderText="Checker User">
                                                                            <ItemStyle Wrap="True"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="CREATED_DATE" SortExpression="CREATED_DATE" HeaderText="Created Date">
                                                                            <ItemStyle Wrap="True"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="AUTHORIZE_DATE" SortExpression="AUTHORIZE_DATE" HeaderText="Authorized/Rejected Date">
                                                                            <ItemStyle Wrap="True"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="REASON_CODE" SortExpression="REASON_CODE" HeaderText="Reject Reason">
                                                                            <ItemStyle Wrap="True"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="REMARKS" SortExpression="REMARKS" HeaderText="Remarks">
                                                                            <ItemStyle Wrap="True"></ItemStyle>
                                                                        </asp:BoundField>
                                                                    </Columns>
                                                                    <RowStyle CssClass="td" Wrap="True" />
                                                                    <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="True" />
                                                                    <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                                                </asp:GridView>
                                                            </div>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </asp:Panel>
                                        </ContentTemplate>
                                    </ajaxToolkit:TabPanel>
                                    <ajaxToolkit:TabPanel ID="AjaxTerminalConfig" runat="server">
                                        <HeaderTemplate>
                                            SMS Server Configuration
                                        </HeaderTemplate>
                                        <ContentTemplate>
                                            <asp:Panel ID="PnlSMSConfig" Height="470px" Width="900px" runat="server">
                                                <table width="100%" border="0" cellpadding="3" cellspacing="0" bgcolor="#FFFFFF"
                                                    align="center">
                                                    <tr>
                                                        <td align="center">
                                                            <table width="40%" border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
                                                                <tr>
                                                                    <td>
                                                                        <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                                    </td>
                                                                    <td width="100%" background="Images/cureve_03.jpg" align="left">
                                                                        <div class="subTitle">
                                                                            SMS Server Configuration</div>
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
                                                                        <table width="100%" border="0" cellpadding="3" cellspacing="3" bgcolor="#FFFFFF"
                                                                            align="center">
                                                                            <tbody>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lblFinName" runat="server" Text="Financial Name" Width="105px" CssClass="lbl"
                                                                                            ForeColor="Black"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlFinName" runat="server" CssClass="ddl" ToolTip="Financial Name"
                                                                                            AutoPostBack="false">
                                                                                        </asp:DropDownList>
                                                                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                            * </font>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lblSMSGateway" runat="server" Text="SMS Gateway URL" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtSMSGateway" runat="server" CssClass="txt" ToolTip="SMS Gateway URL"
                                                                                            AutoComplete="off"></asp:TextBox>
                                                                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                            * </font>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lblSMSUserName" runat="server" Text="SMS server User Name" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtSMSUserName" runat="server" CssClass="txt" ToolTip="SMS server user name"
                                                                                            AutoComplete="off"></asp:TextBox>
                                                                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                            * </font>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lblSMSserverPwd" runat="server" ToolTip="Terminal ID" Text="SMS server Password"
                                                                                            CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtSMSserverPwd" runat="server" CssClass="txt" ToolTip="SMS server Password"
                                                                                            AutoComplete="off"></asp:TextBox>
                                                                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                            * </font>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lblCountryCode" runat="server" ToolTip="Country Code" Text="Country Code"
                                                                                            CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlcountry" runat="server" CssClass="ddl" Width="156px">
                                                                                        </asp:DropDownList>
                                                                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                            * </font>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lblMsgHeader" runat="server" Text="Message Header" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtMsgHeader" runat="server" CssClass="txt" ToolTip="Message Header"
                                                                                            AutoComplete="off"></asp:TextBox>
                                                                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                            * </font>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lblReasonDetail" runat="server" Text="Reason" Width="70px" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlReasonDetail" runat="server" CssClass="ddl">
                                                                                        </asp:DropDownList>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lblRemarksDetail" runat="server" Text="Remarks" Width="70px" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtRemarksDetail" runat="server" Style="text-transform: uppercase;"
                                                                                            autocomplete="off" CssClass="txt" ToolTip="Remarks" onkeypress="return isAlphabetic(this,event);"
                                                                                            MaxLength="300" TextMode="MultiLine" Height="20px"></asp:TextBox>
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
                                                                    <td colspan="4" align="center">
                                                                        <asp:Button ID="btnNewSMS" runat="Server" Text="New" CssClass="bluebtn" BackColor="Transparent"
                                                                            BorderStyle="None" BorderColor="Transparent" OnClick="btnNew_Click"></asp:Button>
                                                                        <asp:Button ID="btnSaveSMS" runat="Server" Text="Save" CssClass="bluebtn" BackColor="Transparent"
                                                                            BorderStyle="None" BorderColor="Transparent" OnClick="btnSave_Click"></asp:Button>
                                                                        <asp:Button ID="btnDeleteSMS" runat="Server" Text="Delete" CssClass="bluebtn" BackColor="Transparent"
                                                                            BorderStyle="None" BorderColor="Transparent" OnClick="btnDelete_Click"></asp:Button>
                                                                        <asp:Button ID="btnAuthorizeSMS" runat="server" Text="Authorize" CssClass="redbtn"
                                                                            BackColor="Transparent" BorderStyle="None" BorderColor="Transparent" OnClick="btnAuthorize_Click"
                                                                            Visible="false"></asp:Button>
                                                                        <asp:Button ID="btnRejectSMS" runat="server" Text="Reject" CssClass="redbtn" BackColor="Transparent"
                                                                            BorderStyle="None" BorderColor="Transparent" OnClick="btnReject_Click" Visible="false">
                                                                        </asp:Button>
                                                                        <asp:Button ID="btnCancelSMS" runat="server" Text="Cancel" CssClass="redbtn" BackColor="Transparent"
                                                                            BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td align="center">
                                                            <div id="grvSMSGrid" style="overflow: auto; position: relative; left: 2PX; width: 820px;
                                                                height: 190px; text-align: left;">
                                                                <asp:GridView ID="grvSMS" runat="server" Width="720px" AutoGenerateColumns="False"
                                                                    EmptyDataText="No Record Found" GridLines="Vertical" CellPadding="5" CssClass="mGrid"
                                                                    AutoGenerateSelectButton="true">
                                                                    <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                    <Columns>
                                                                        <asp:BoundField DataField="FIN_NAME" SortExpression="FIN_NAME" HeaderText="FINANCIAL NAME">
                                                                            <ItemStyle Wrap="True"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="SMS_URL" SortExpression="SMS_URL" HeaderText="SMS URL">
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="SMS_USER_NAME" SortExpression="SMS_USER_NAME" HeaderText="USER NAME">
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="SMS_USER_PWD" SortExpression="SMS_USER_PWD" HeaderText="USER PWD">
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="SMS_COUNTRY" SortExpression="SMS_COUNTRY" HeaderText="COUNTRY">
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="MSG_HEADER" SortExpression="MSG_HEADER" HeaderText="MSG HEADER">
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="STATUS" SortExpression="STATUS" HeaderText="Status">
                                                                            <ItemStyle Wrap="True"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="MAKER_ID" SortExpression="MAKER_ID" HeaderText="Maker User">
                                                                            <ItemStyle Wrap="True"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="CHECKER_ID" SortExpression="CHECKER_ID" HeaderText="Checker User">
                                                                            <ItemStyle Wrap="True"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="CREATED_DATE" SortExpression="CREATED_DATE" HeaderText="Created Date">
                                                                            <ItemStyle Wrap="True"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="AUTHORIZE_DATE" SortExpression="AUTHORIZE_DATE" HeaderText="Authorized/Rejected Date">
                                                                            <ItemStyle Wrap="True"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="REASON_CODE" SortExpression="REASON_CODE" HeaderText="Reject Reason">
                                                                            <ItemStyle Wrap="True"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="REMARKS" SortExpression="REMARKS" HeaderText="Remarks">
                                                                            <ItemStyle Wrap="True"></ItemStyle>
                                                                        </asp:BoundField>
                                                                    </Columns>
                                                                    <RowStyle CssClass="td" Wrap="True" />
                                                                    <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="True" />
                                                                    <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                                                </asp:GridView>
                                                            </div>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </asp:Panel>
                                        </ContentTemplate>
                                    </ajaxToolkit:TabPanel>
                                </ajaxToolkit:TabContainer>
                            </div>
                        </td>
                    </tr>
                </table>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
