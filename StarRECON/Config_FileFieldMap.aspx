<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="Config_FileFieldMap.aspx.cs" Inherits="StarRecon.Config_FileFieldMap" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" language="javascript">
        function pageLoad() {
            $("#<%=PnlFieldMap.ClientID %>").css("width", $(window).width() * 87 / 100 + "px");
            $("#<%=PnlSqlFunction.ClientID %>").css("width", $(window).width() * 87 / 100 + "px");
            $("#<%=PnlFileField.ClientID %>").css("width", $(window).width() * 87 / 100 + "px");
            $("#<%= btnFilter.ClientID %>").click(function () {
                return ValidateFilter();

            });
            $("#<%= ddlFooterFuncName.ClientID %>").change(function () {
                DisableFrmControls();
            });
            $("#<%= ddlFunctionName.ClientID %>").change(function () {
                DisableValidateControls();
            });
            $("#<%= imgFrmFwd.ClientID %>").click(function () {

                if ($('#<%=chkbxFileFields.ClientID %> input:checked').length <= 0) {
                    alert('Select File Fields');
                    return false;
                }
                if ($('#<%=rbtnTableFields.ClientID %> input:checked').length <= 0) {
                    alert('Select Table Fields');
                    return false;
                }
                var srcVal = $('#<%=chkbxFileFields.ClientID %> input:checked').val();
                var DestiVal = $('#<%=rbtnTableFields.ClientID %> input:checked').val();
                var splitSrcVal = srcVal.split("|");
                var splitDestiVal = DestiVal.split("|");
                if (splitSrcVal[0] == "A" && splitDestiVal[0].toLowerCase().indexOf('char') < 0) {
                    alert('Alpha numeric cannot map for this field. DataType mismatch occured');
                    return false;
                }
                if (splitSrcVal[0] == "N" && splitDestiVal[0].toLowerCase().indexOf('date') >= 0) {
                    alert('numeric cannot map for this field. DataType mismatch occured');
                    return false;
                }
//                if (splitSrcVal[0] == "D" && splitDestiVal[0].toLowerCase().indexOf('date') < 0) {
//                    alert('Date cannot map for this field. DataType mismatch occured');
//                    return false;
//                }
            });
            $("#<%= imgFrmBwd.ClientID %>").click(function () {
                if ($('#<%=rbtnMappedFieldsFT.ClientID %> input:checked').length <= 0) {
                    alert('Select Mapped Fields');
                    return false;
                }
            });
            $("#<%= btnSave.ClientID %>").click(function () {
                var result = ValidateFilter();
                if (result == true) {
                    if ($('#<%=rbtnMappedFieldsFT.ClientID %>').length <= 0) {
                        alert('Please select the fields to map');
                        return false;
                    }
                }
                else
                    return false;
            });
            $("#<%= btnDelete.ClientID %>").click(function () {
                return ValidateFilter();
            });
            $("#<%= txtValidateValue.ClientID %>").keypress(function (event) {
                if ($("#<%= ddlValidateBy.ClientID %>").val() == "Length") {
                    return isNumeric("#<%= txtValidateValue.ClientID %>", event);
                }
            });

            $("#<%= imgAddMore.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= ddlFooterFuncName.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Select Function Name.' + '\n';
                    Count++;
                }
                else {
                    var param = $("#<%= ddlFooterFuncName.ClientID %>").val().substring(0, 1);
                    if (param == '1' && $("#<%= txtFooterParam1.ClientID %>").val() == "") {
                        Msg = Msg + Count + '. Enter Parameter1.' + '\n';
                        Count++;
                    }
                    else if (param == '2' && $("#<%= txtFooterParam1.ClientID %>").val() == "" && $("#<%= txtFooterParam2.ClientID %>").val() == "") {
                        Msg = Msg + Count + '. Enter Parameter1&2.' + '\n';
                        Count++;
                    }
                    else if (param == '3' && $("#<%= txtFooterParam1.ClientID %>").val() == "" && $("#<%= txtFooterParam2.ClientID %>").val() == "" && $("#<%= txtFooterParam3.ClientID %>").val() == "") {
                        Msg = Msg + Count + '. Enter Parameter1&2&3.' + '\n';
                        Count++;
                    }

                }
                if ($("#<%= txtFooterOrder.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter Function Order No.' + '\n';
                    Count++;
                }
                if (Msg != '') {
                    $('#<%=lblMsg.ClientID%>').text(Msg).css('color', 'red');
                    return false;
                }
                else
                    return true;
            });
            $("#<%= imgAddMoreTT.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= ddlFunctionName.ClientID %>").val() != "None") {
                    var param = $("#<%= ddlFunctionName.ClientID %>").val().substring(0, 1);
                    if (param == '1' && $("#<%= txtP1.ClientID %>").val() == "") {
                        Msg = Msg + Count + '. Enter Parameter1.' + '\n';
                        Count++;
                    }
                    else if (param == '2' && $("#<%= txtP1.ClientID %>").val() == "" && $("#<%= txtP2.ClientID %>").val() == "") {
                        Msg = Msg + Count + '. Enter Parameter1&2.' + '\n';
                        Count++;
                    }
                    else if (param == '3' && $("#<%= txtP1.ClientID %>").val() == "" && $("#<%= txtP2.ClientID %>").val() == "" && $("#<%= txtP3.ClientID %>").val() == "") {
                        Msg = Msg + Count + '. Enter Parameter1&2&3.' + '\n';
                        Count++;
                    }

                }
                if ($("#<%= txtValidateValue.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter Validate value or Validate length.' + '\n';
                    Count++;
                }
                if ($("#<%= txtValidateMsg.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter Validate Message.' + '\n';
                    Count++;
                }
                if (Msg != '') {
                    $('#<%=lblMsg.ClientID%>').text(Msg).css('color', 'red');
                    return false;
                }
                else
                    return true;
            });
        }
        function ValidateFilter() {
            var Msg = '';
            var Count = 1;
            if ($("#<%= ddlEntityName.ClientID %>").val() == "0") {
                Msg = Msg + Count + '. Select Entity Name.' + '\n';
                Count++;
            }
            if ($("#<%= ddlFileId.ClientID %>").val() == "0") {
                Msg = Msg + Count + '. Select File Id.' + '\n';
                Count++;
            }
            if ($("#<%= ddlRecordType.ClientID %>").val() == "0") {
                Msg = Msg + Count + '. Select Record Type.' + '\n';
                Count++;
            }
            if (Msg != '') {
                $('#<%=lblMsg.ClientID%>').text(Msg).css('color', 'red');
                return false;
            }
            else
                return true;
        }

        function DisableFrmControls() {
            var i = $('#<%= ddlFooterFuncName.ClientID %>').val();
            if (i.substring(0, 1) == "1") {
                $("#<%= txtFooterParam1.ClientID %>").removeAttr("disabled", "disabled");
                $("#<%= txtFooterParam2.ClientID %>").attr("disabled", "disabled");
                $("#<%= txtFooterParam3.ClientID %>").attr("disabled", "disabled");
            }
            else if (i.substring(0, 1) == "2") {
                $("#<%= txtFooterParam1.ClientID %>").removeAttr("disabled", "disabled");
                $("#<%= txtFooterParam2.ClientID %>").removeAttr("disabled", "disabled");
                $("#<%= txtFooterParam3.ClientID %>").attr("disabled", "disabled");

            }
            else if (i.substring(0, 1) == "3") {
                $("#<%= txtFooterParam1.ClientID %>").removeAttr("disabled", "disabled");
                $("#<%= txtFooterParam2.ClientID %>").removeAttr("disabled", "disabled");
                $("#<%= txtFooterParam3.ClientID %>").removeAttr("disabled", "disabled");

            }
            else if (i.substring(0, 1) == "0" || i != "") {
                $("#<%= txtFooterParam1.ClientID %>").attr("disabled", "disabled");
                $("#<%= txtFooterParam2.ClientID %>").attr("disabled", "disabled");
                $("#<%= txtFooterParam3.ClientID %>").attr("disabled", "disabled");
            }

        }
        function DisableValidateControls() {
            var i = $('#<%= ddlFunctionName.ClientID %>').val();
            if (i.substring(0, 1) == "1") {
                $("#<%= txtP1.ClientID %>").removeAttr("disabled", "disabled");
                $("#<%= txtP2.ClientID %>").attr("disabled", "disabled");
                $("#<%= txtP3.ClientID %>").attr("disabled", "disabled");
            }
            else if (i.substring(0, 1) == "2") {
                $("#<%= txtP1.ClientID %>").removeAttr("disabled", "disabled");
                $("#<%= txtP2.ClientID %>").removeAttr("disabled", "disabled");
                $("#<%= txtP3.ClientID %>").attr("disabled", "disabled");

            }
            else if (i.substring(0, 1) == "3") {
                $("#<%= txtP1.ClientID %>").removeAttr("disabled", "disabled");
                $("#<%= txtP2.ClientID %>").removeAttr("disabled", "disabled");
                $("#<%= txtP3.ClientID %>").removeAttr("disabled", "disabled");

            }
            else if (i.substring(0, 1) == "0" || i != "") {
                $("#<%= txtP1.ClientID %>").attr("disabled", "disabled");
                $("#<%= txtP2.ClientID %>").attr("disabled", "disabled");
                $("#<%= txtP3.ClientID %>").attr("disabled", "disabled");
            }

        }
    </script>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <%--  <div id="divMsg" runat="server" style="position: absolute; top: 130px; left: 140px;
                width: 600px; height: 40px;" align="center">--%>
<%--            <table border="0" cellpadding="0" cellspacing="0" align="center" width="100%">
                <tr>
                    <td align="center">
                        <asp:Label ID="lblMsg" runat="server" CssClass="lbl" Font-Bold="True" Font-Size="13pt"
                            ForeColor="Green"></asp:Label>
                    </td>
                </tr>
            </table>--%>
            <%--  </div>--%>
            <div style="left: 10px; overflow: auto; position: relative;" id="divMain">
                <table style="height: 100%; width: 99%;">
                    <tr>
                        <td colspan="5" style="height: 5%; width: 100%;" align="center">
                            <table border="0" cellpadding="0" style="height: 100%; width: 80%;" cellspacing="0"
                                bgcolor="#FFFFFF">
                                <tr>
                                    <td>
                                        <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                    </td>
                                    <td background="Images/cureve_03.jpg" align="left" width="100%">
                                        <div class="subTitle">
                                            Filter Details</div>
                                    </td>
                                    <td>
                                        <img src="Images/cureve_05.jpg" width="14" height="25" alt="">
                                    </td>
                                </tr>
                                <tr>
                                    <td height="100%" background="Images/cureve_06.jpg" valign="top">
                                        <img src="Images/cureve_06.jpg" width="10" height="1" alt="">
                                    </td>
                                    <td align="center" valign="top">
                                        <table border="0" cellpadding="0" cellspacing="0" width="80%">
                                            <tr>
                                                <td class="lbl">
                                                    Fin Name
                                                </td>
                                                <td>
                                                    :
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlFinId" AutoPostBack="true" OnSelectedIndexChanged="ddlFinId_SelectedIndexChanged"
                                                        runat="server" CssClass="ddl" Width="120px">
                                                        <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                                                    </asp:DropDownList>
                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                        * </font>
                                                </td>
                                                <td class="lbl">
                                                    Entity Name
                                                </td>
                                                <td>
                                                    :
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlEntityName" AutoPostBack="true" OnSelectedIndexChanged="ddlEntityName_SelectedIndexChanged"
                                                        runat="server" CssClass="ddl" Width="130px">
                                                        <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                                                    </asp:DropDownList>
                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                        * </font>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="lbl">
                                                    File Id
                                                </td>
                                                <td>
                                                    :
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlFileId" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlFileId_SelectedIndexChanged"
                                                        CssClass="ddl" Width="120px">
                                                        <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                                                    </asp:DropDownList>
                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                        * </font>
                                                </td>
                                                <td class="lbl">
                                                    Record Type
                                                </td>
                                                <td>
                                                    :
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlRecordType" runat="server" CssClass="ddl" Width="130px">
                                                        <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                                                    </asp:DropDownList>
                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                        * </font>
                                                </td>
                                                <td>
                                                    <asp:Button ID="btnFilter" OnClick="btnFilter_Click" runat="Server" Text="Filter"
                                                        CssClass="bluebtn" BackColor="Transparent" BorderColor="Transparent" BorderStyle="None">
                                                    </asp:Button>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblreason" runat="server" Text="Reason For Reject" Width="100px" CssClass="lbl"></asp:Label>
                                                </td>
                                                <td>
                                                    :
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlReason" runat="server" CssClass="ddl" Width="120px">
                                                    
                                                    </asp:DropDownList>
                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;" ID="d">
                                                        * </font>
                                                    
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblRemarks" runat="server" Text="Remarks" Width="70px" CssClass="lbl"></asp:Label>
                                                </td>
                                                <td>
                                                    :
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtRemarks" runat="server" Style="text-transform: uppercase;" autocomplete="off"
                                                        Width="130px" CssClass="txt" ToolTip="Remarks" onkeypress="return isAlphabetic(this,event);"
                                                        MaxLength="300" TextMode="MultiLine" Height="20px"></asp:TextBox>
                                                </td>
                                                <asp:HiddenField ID="HStatus" runat="server" />
                                            </tr>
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
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="5" style="height: 95%; width: 100%;">
                            <ajaxToolkit:TabContainer ID="ajaxTabContainer" CssClass="fancy fancy-blue" runat="server">
                                <ajaxToolkit:TabPanel ID="AjaxTabPanelFieldMap" runat="server">
                                    <HeaderTemplate>
                                        Field Mapping
                                    </HeaderTemplate>
                                    <ContentTemplate>
                                        <asp:Panel ID="PnlFieldMap" align="center" Height="450px" runat="server">
                                            <table style="width: 100%; height: 100%;">
                                                <tr>
                                                    <td style="height: 95%; width: 30%;">
                                                        <table border="0" cellpadding="0" style="height: 100%; width: 100%;" cellspacing="0"
                                                            bgcolor="#FFFFFF">
                                                            <tr>
                                                                <td>
                                                                    <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                                </td>
                                                                <td background="Images/cureve_03.jpg" align="left" width="100%">
                                                                    <div class="subTitle">
                                                                        Fields of File
                                                                    </div>
                                                                </td>
                                                                <td>
                                                                    <img src="Images/cureve_05.jpg" width="14" height="25" alt="">
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td height="100%" background="Images/cureve_06.jpg" valign="top">
                                                                    <img src="Images/cureve_06.jpg" width="10" height="1" alt="">
                                                                </td>
                                                                <td align="left" valign="top">
                                                                    <div style="position: relative; overflow: auto; width: 320px; height: 390px; border: solid red 0px;"
                                                                        id="divchkbxFileFields">
                                                                        <asp:RadioButtonList ID="chkbxFileFields" runat="server" CssClass="rbl" RepeatDirection="Vertical">
                                                                        </asp:RadioButtonList>
                                                                    </div>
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
                                                        </table>
                                                    </td>
                                                    <td style="height: 95%; width: 30%;">
                                                        <table border="0" cellpadding="0" style="height: 100%; width: 100%;" cellspacing="0"
                                                            bgcolor="#FFFFFF">
                                                            <tr>
                                                                <td>
                                                                    <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                                </td>
                                                                <td background="Images/cureve_03.jpg" align="left" width="100%">
                                                                    <div class="subTitle">
                                                                        <asp:Label ID="lblTableName" runat="server" Style="font-size: smaller; font-weight: bold;
                                                                            color: Green;"></asp:Label>
                                                                    </div>
                                                                </td>
                                                                <td>
                                                                    <img src="Images/cureve_05.jpg" width="14" height="25" alt="">
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td height="100%" background="Images/cureve_06.jpg" valign="top">
                                                                    <img src="Images/cureve_06.jpg" width="10" height="1" alt="">
                                                                </td>
                                                                <td align="left" valign="top">
                                                                    <div style="position: relative; overflow: auto; width: 330px; height: 390px; border: solid red 0px;">
                                                                        <asp:RadioButtonList ID="rbtnTableFields" runat="server" CssClass="rbl" RepeatDirection="Vertical">
                                                                        </asp:RadioButtonList>
                                                                    </div>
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
                                                        </table>
                                                    </td>
                                                    <td style="vertical-align: middle; height: 95%; width: 1%;">
                                                        <asp:ImageButton ID="imgFrmFwd" runat="server" AlternateText="Forward" ImageUrl="~/Images/forward.png"
                                                            OnClick="imgFrmFwd_Click" />
                                                        <br />
                                                        <asp:ImageButton ID="imgFrmBwd" runat="server" AlternateText="BackWard" ImageUrl="~/Images/back.png"
                                                            OnClick="imgFrmBwd_Click" />
                                                    </td>
                                                    <td style="height: 95%; width: 39%;">
                                                        <table border="0" cellpadding="0" style="height: 100%; width: 100%;" cellspacing="0"
                                                            bgcolor="#FFFFFF">
                                                            <tr>
                                                                <td>
                                                                    <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                                </td>
                                                                <td background="Images/cureve_03.jpg" align="left" width="100%">
                                                                    <div class="subTitle">
                                                                        Mapped Fields
                                                                    </div>
                                                                </td>
                                                                <td>
                                                                    <img src="Images/cureve_05.jpg" width="14" height="25" alt="">
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td height="100%" background="Images/cureve_06.jpg" valign="top">
                                                                    <img src="Images/cureve_06.jpg" width="10" height="1" alt="">
                                                                </td>
                                                                <td align="left" valign="top">
                                                                    <div style="position: relative; width: 420px; overflow: auto; height: 390px; border: solid red 0px;">
                                                                        <asp:RadioButtonList ID="rbtnMappedFieldsFT" runat="server" CssClass="rbl" RepeatDirection="Vertical">
                                                                        </asp:RadioButtonList>
                                                                    </div>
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
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                        </asp:Panel>
                                    </ContentTemplate>
                                </ajaxToolkit:TabPanel>
                                <ajaxToolkit:TabPanel ID="AjaxTabPanelFieldSqlFunction" runat="server">
                                    <HeaderTemplate>
                                        Function Mapping
                                    </HeaderTemplate>
                                    <ContentTemplate>
                                        <asp:Panel ID="PnlSqlFunction" Height="450px" runat="server">
                                            <table align="center" style="width: 100%; height: 100%;">
                                                <tr>
                                                    <td style="height: 95%; width: 40%;">
                                                        <table border="0" cellpadding="0" style="height: 100%; width: 100%;" cellspacing="0"
                                                            bgcolor="#FFFFFF">
                                                            <tr>
                                                                <td>
                                                                    <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                                </td>
                                                                <td background="Images/cureve_03.jpg" align="left" width="100%">
                                                                    <div class="subTitle">
                                                                        Mapped Fields
                                                                    </div>
                                                                </td>
                                                                <td>
                                                                    <img src="Images/cureve_05.jpg" width="14" height="25" alt="">
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td height="100%" background="Images/cureve_06.jpg" valign="top">
                                                                    <img src="Images/cureve_06.jpg" width="10" height="1" alt="">
                                                                </td>
                                                                <td align="left" valign="top">
                                                                    <div style="position: relative; width: 440px; overflow: auto; height: 390px; border:solid 0px red;">
                                                                        <asp:RadioButtonList ID="rbtnMappedFieldsST" AutoPostBack="true" OnSelectedIndexChanged="rbtnMappedFieldsST_SelectedIndexChanged"
                                                                            runat="server" CssClass="rbl" RepeatDirection="Vertical">
                                                                        </asp:RadioButtonList>
                                                                    </div>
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
                                                        </table>
                                                    </td>
                                                    <td style="height: 95%; width: 60%;">
                                                        <table style="height: 100%; width: 100%;">
                                                            <tr>
                                                                <td style="height: 60%; width: 100%;">
                                                                    <fieldset style="width: 500px">
                                                                        <legend><span style="font-size: 11px; color: #2F90AF; font-family: Verdana"><b>Advanced
                                                                            String Function</b></span><span id="spanFieldName" runat="server" style="font-size: 11px;
                                                                                color: #2F90AF; font-family: Verdana"></span></legend>
                                                                        <table cellpadding="0px" cellspacing="0px">
                                                                            <tr>
                                                                                <td align="left" style="overflow: auto; width: 500px;">
                                                                                    <table>
                                                                                        <tr>
                                                                                            <td>
                                                                                                <asp:DropDownList ID="ddlFooterFuncName" Enabled="false" ToolTip="Function Type"
                                                                                                    runat="server" CssClass="ddl" Width="120px">
                                                                                                </asp:DropDownList>
                                                                                            </td>
                                                                                            <td>
                                                                                                <asp:TextBox ID="txtFooterParam1" Enabled="false" ToolTip="Parameter1" CssClass="txt"
                                                                                                    runat="server" Width="60px"></asp:TextBox>
                                                                                            </td>
                                                                                            <td>
                                                                                                <asp:TextBox ID="txtFooterParam2" Enabled="false" ToolTip="Parameter2" CssClass="txt"
                                                                                                    runat="server" Width="60px"></asp:TextBox>
                                                                                            </td>
                                                                                            <td>
                                                                                                <asp:TextBox ID="txtFooterParam3" Enabled="false" ToolTip="Parameter3" CssClass="txt"
                                                                                                    runat="server" Width="60px"></asp:TextBox>
                                                                                            </td>
                                                                                            <td>
                                                                                                <asp:TextBox ID="txtFooterOrder" Enabled="false" ToolTip="Funtion Order No" CssClass="txt"
                                                                                                    runat="server" Width="50px"></asp:TextBox>
                                                                                            </td>

                                                                                            <td>
                                                                                                <asp:DropDownList ID="ddlFooterStatus" Enabled="false" ToolTip="Funtion Status" runat="server"
                                                                                                    CssClass="ddl" Width="50px">
                                                                                                    <asp:ListItem Text="E" Value="E"></asp:ListItem>
                                                                                                    <asp:ListItem Text="D" Value="D"></asp:ListItem>
                                                                                                </asp:DropDownList>
                                                                                            </td>

                                                                                            <td>
                                                                                                <asp:DropDownList ID="ddlFooterAfrBfr" Enabled="false" ToolTip="Funtion Status" runat="server"
                                                                                                    CssClass="ddl" Width="50px">
                                                                                                    <asp:ListItem Text="AfterVal" Value="AV"></asp:ListItem>
                                                                                                    <asp:ListItem Text="BeforeVal" Value="BV"></asp:ListItem>
                                                                                                </asp:DropDownList>
                                                                                            </td>

                                                                                            <td>
                                                                                                <asp:ImageButton ID="imgAddMore" runat="server" ImageUrl="~/Images/AddMore.png" ToolTip="Add More"
                                                                                                    AlternateText="Add More" OnClick="imgAddMore_Click" />
                                                                                            </td>
                                                                                        </tr>
                                                                                    </table>
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td align="left">
                                                                                    <div style="overflow: auto; width: 500px; height: 350px">
                                                                                        <asp:GridView ID="gvFunctionFields" EmptyDataRowStyle-BackColor="AliceBlue" EmptyDataRowStyle-BorderColor="Black"
                                                                                            EmptyDataRowStyle-BorderWidth="1px" EmptyDataText="No Records Found" runat="server"
                                                                                            DataKeyNames="ID" Width="100%" CssClass="gridStyle" GridLines="Vertical" CellPadding="4"
                                                                                            AutoGenerateColumns="False" OnRowDataBound="gvFunctionFields_RowDataBound" OnRowDeleting="gvFunctionFields_RowDeleting"
                                                                                            OnRowEditing="gvFunctionFields_RowEditing" OnRowUpdating="gvFunctionFields_RowUpdating"
                                                                                            OnRowCancelingEdit="gvFunctionFields_RowCancelingEdit">
                                                                                            <HeaderStyle CssClass="gridHeaderRowStyle" Wrap="True" />
                                                                                            <RowStyle CssClass="gridRowStyle" Wrap="True" />
                                                                                            <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                                                                            <AlternatingRowStyle CssClass="girdAlternatingRowStyle" Wrap="True" />
                                                                                            <FooterStyle BackColor="#CAEFFF" CssClass="gridFooterRowStyle" Wrap="True" />
                                                                                            <Columns>
                                                                                                <asp:TemplateField HeaderText="Function Type">
                                                                                                    <ItemTemplate>
                                                                                                        <asp:Label ID="lblFunType" CssClass="lbl" runat="server" Text='<%# Eval("FunctionType") %>'></asp:Label>
                                                                                                    </ItemTemplate>
                                                                                                    <EditItemTemplate>
                                                                                                        <asp:DropDownList ID="ddlFuncName" runat="server" CssClass="ddl" Width="120px">
                                                                                                        </asp:DropDownList>
                                                                                                    </EditItemTemplate>
                                                                                                </asp:TemplateField>
                                                                                                <asp:TemplateField HeaderText="Param1">
                                                                                                    <ItemTemplate>
                                                                                                        <asp:Label ID="lblParam1" CssClass="lbl" runat="server" Text='<%# Eval("Param1") %>'></asp:Label>
                                                                                                    </ItemTemplate>
                                                                                                    <EditItemTemplate>
                                                                                                        <asp:TextBox ID="txtParam1" CssClass="txt" Text='<%# Eval("Param1") %>' runat="server"
                                                                                                            Width="60px"></asp:TextBox>
                                                                                                    </EditItemTemplate>
                                                                                                </asp:TemplateField>
                                                                                                <asp:TemplateField HeaderText="Param2">
                                                                                                    <ItemTemplate>
                                                                                                        <asp:Label ID="lblParam2" CssClass="lbl" runat="server" Text='<%# Eval("Param2") %>'></asp:Label>
                                                                                                    </ItemTemplate>
                                                                                                    <EditItemTemplate>
                                                                                                        <asp:TextBox ID="txtParam2" CssClass="txt" Text='<%# Eval("Param2") %>' runat="server"
                                                                                                            Width="60px"></asp:TextBox>
                                                                                                    </EditItemTemplate>
                                                                                                </asp:TemplateField>
                                                                                                <asp:TemplateField HeaderText="Param3">
                                                                                                    <ItemTemplate>
                                                                                                        <asp:Label ID="lblParam3" CssClass="lbl" runat="server" Text='<%# Eval("Param3") %>'></asp:Label>
                                                                                                    </ItemTemplate>
                                                                                                    <EditItemTemplate>
                                                                                                        <asp:TextBox ID="txtParam3" CssClass="txt" Text='<%# Eval("Param3") %>' runat="server"
                                                                                                            Width="60px"></asp:TextBox>
                                                                                                    </EditItemTemplate>
                                                                                                </asp:TemplateField>
                                                                                                <asp:TemplateField HeaderText="Order">
                                                                                                    <ItemTemplate>
                                                                                                        <asp:Label ID="lblorder" CssClass="lbl" runat="server" Text='<%# Eval("Order") %>'></asp:Label>
                                                                                                    </ItemTemplate>
                                                                                                    <EditItemTemplate>
                                                                                                        <asp:TextBox ID="txtOrder" CssClass="txt" Text='<%# Eval("Order") %>' runat="server"
                                                                                                            Width="50px"></asp:TextBox>
                                                                                                    </EditItemTemplate>
                                                                                                </asp:TemplateField>
                                                                                                <asp:TemplateField HeaderText="Status">
                                                                                                    <ItemTemplate>
                                                                                                        <asp:Label ID="lblStatus" CssClass="lbl" runat="server" Text='<%# Eval("Status") %>'></asp:Label>
                                                                                                    </ItemTemplate>
                                                                                                    <EditItemTemplate>
                                                                                                        <asp:DropDownList ID="ddlStatus" runat="server" CssClass="ddl" Width="50px">
                                                                                                            <asp:ListItem Text="E" Value="E"></asp:ListItem>
                                                                                                            <asp:ListItem Text="D" Value="D"></asp:ListItem>
                                                                                                        </asp:DropDownList>
                                                                                                    </EditItemTemplate>
                                                                                                </asp:TemplateField>
                                                                                                 <asp:TemplateField HeaderText="FuncFlag">
                                                                                                    <ItemTemplate>
                                                                                                        <asp:Label ID="lblFuncFlag" CssClass="lbl" runat="server" Text='<%# Eval("FuncFlag") %>'></asp:Label>
                                                                                                    </ItemTemplate>
                                                                                                    <EditItemTemplate>
                                                                                                        <asp:DropDownList ID="ddlFuncFlag" runat="server" CssClass="ddl" Width="50px">
                                                                                                            <asp:ListItem Text="AfterVal" Value="AV"></asp:ListItem>
                                                                                                            <asp:ListItem Text="BeforeVal" Value="BV"></asp:ListItem>
                                                                                                        </asp:DropDownList>
                                                                                                    </EditItemTemplate>
                                                                                                </asp:TemplateField>
                                                                                                <asp:TemplateField>
                                                                                                    <EditItemTemplate>
                                                                                                        <asp:ImageButton ID="imgbtnUpdate" CommandName="Update" runat="server" ImageUrl="~/Images/Update.png"
                                                                                                            ToolTip="Update" Height="20px" Width="20px" />
                                                                                                        <asp:ImageButton ID="imgbtnCancel" runat="server" CommandName="Cancel" ImageUrl="~/Images/close.png"
                                                                                                            ToolTip="Cancel" Height="20px" Width="20px" />
                                                                                                    </EditItemTemplate>
                                                                                                    <ItemTemplate>
                                                                                                        <asp:ImageButton ID="imgbtnEdit" CommandName="Edit" runat="server" ImageUrl="~/Images/Edit.gif"
                                                                                                            ToolTip="Edit" Height="20px" Width="20px" />
                                                                                                        <asp:ImageButton ID="imgDelete" CommandName="Delete" runat="server" ImageUrl="~/Images/Delete.gif"
                                                                                                            ToolTip="Delete" AlternateText="Delete" />
                                                                                                    </ItemTemplate>
                                                                                                </asp:TemplateField>
                                                                                            </Columns>
                                                                                        </asp:GridView>
                                                                                    </div>
                                                                                </td>
                                                                            </tr>
                                                                        </table>
                                                                    </fieldset>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                        </asp:Panel>
                                    </ContentTemplate>
                                </ajaxToolkit:TabPanel>
                                <ajaxToolkit:TabPanel ID="AjaxTabPanelFieldValidation" runat="server">
                                    <HeaderTemplate>
                                        Validation Mapping
                                    </HeaderTemplate>
                                    <ContentTemplate>
                                        <asp:Panel ID="PnlFileField" Height="450px" runat="server">
                                            <table align="center" style="width: 100%; height: 100%;">
                                                <tr>
                                                    <td style="height: 90%; width: 40%;">
                                                        <table border="0" cellpadding="0" style="height: 100%; width: 100%;" cellspacing="0"
                                                            bgcolor="#FFFFFF">
                                                            <tr>
                                                                <td>
                                                                    <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                                </td>
                                                                <td background="Images/cureve_03.jpg" align="left" width="100%">
                                                                    <div class="subTitle">
                                                                        Mapped Fields
                                                                    </div>
                                                                </td>
                                                                <td>
                                                                    <img src="Images/cureve_05.jpg" width="14" height="25" alt="">
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td height="100%" background="Images/cureve_06.jpg" valign="top">
                                                                    <img src="Images/cureve_06.jpg" width="10" height="1" alt="">
                                                                </td>
                                                                <td align="left" valign="top">
                                                                    <div style="position: relative; width: 440px; overflow: auto; height: 370px; border:solid 0px red;">
                                                                        <asp:RadioButtonList ID="rbtnMappedFieldsTT" AutoPostBack="true" OnSelectedIndexChanged="rbtnMappedFieldsTT_SelectedIndexChanged"
                                                                            runat="server" CssClass="rbl" RepeatDirection="Vertical">
                                                                        </asp:RadioButtonList>
                                                                    </div>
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
                                                        </table>
                                                    </td>
                                                    <td style="height: 90%; width: 60%;">
                                                        <table style="height: 100%; width: 100%;">
                                                            <tr>
                                                                <td style="height: 60%; width: 100%;">
                                                                    <fieldset style="width: 500px">
                                                                        <legend><span style="font-size: 11px; color: #2F90AF; font-family: Verdana"><b>Validation
                                                                            Message</b></span><span id="spanFieldValidate" runat="server" style="font-size: 11px;
                                                                                color: #2F90AF; font-family: Verdana"></span></legend>
                                                                        <table cellpadding="0px" cellspacing="0px">
                                                                            <tr>
                                                                                <td align="left" style="overflow: auto; width: 500px;">
                                                                                    <table>
                                                                                        <tr>
                                                                                            <td>
                                                                                                <asp:DropDownList ID="ddlFunctionName" Enabled="false" ToolTip="Function Name" runat="server"
                                                                                                    CssClass="ddl" Width="80px">
                                                                                                </asp:DropDownList>
                                                                                            </td>
                                                                                            <td>
                                                                                                <asp:TextBox ID="txtP1" Enabled="false" ToolTip="Parameter1" CssClass="txt" runat="server"
                                                                                                    Width="35px"></asp:TextBox>
                                                                                            </td>
                                                                                            <td>
                                                                                                <asp:TextBox ID="txtP2" Enabled="false" ToolTip="Parameter2" CssClass="txt" runat="server"
                                                                                                    Width="35px"></asp:TextBox>
                                                                                            </td>
                                                                                            <td>
                                                                                                <asp:TextBox ID="txtP3" Enabled="false" ToolTip="Parameter3" CssClass="txt" runat="server"
                                                                                                    Width="35px"></asp:TextBox>
                                                                                            </td>
                                                                                            <td>
                                                                                                <asp:DropDownList ID="ddlValidateBy" Enabled="false" ToolTip="Validate By" runat="server"
                                                                                                    CssClass="ddl" Width="60px">
                                                                                                    <asp:ListItem Text="Value" Value="Value"></asp:ListItem>
                                                                                                    <asp:ListItem Text="Length" Value="Length"></asp:ListItem>
                                                                                                </asp:DropDownList>
                                                                                            </td>
                                                                                            <td>
                                                                                                <asp:TextBox ID="txtValidateValue" Enabled="false" ToolTip="Validation Value" CssClass="txt"
                                                                                                    runat="server" Width="90px"></asp:TextBox>
                                                                                            </td>
                                                                                            <td>
                                                                                                <asp:DropDownList ID="ddlValidateFunction" Enabled="false" ToolTip="Function Name"
                                                                                                    runat="server" CssClass="ddl" Width="40px">
                                                                                                    <asp:ListItem Text="=" Value="="></asp:ListItem>
                                                                                                    <asp:ListItem Text="%%" Value="%%"></asp:ListItem>
                                                                                                    <asp:ListItem Text="&lt;=" Value="&lt;="></asp:ListItem>
                                                                                                    <asp:ListItem Text="&gt;=" Value="&gt;="></asp:ListItem>
                                                                                                </asp:DropDownList>
                                                                                            </td>
                                                                                            <td>
                                                                                                <asp:TextBox ID="txtValidateMsg" Enabled="false" ToolTip="validation message" CssClass="txt"
                                                                                                    runat="server" Width="100px"></asp:TextBox>
                                                                                            </td>
                                                                                            <td>
                                                                                                <asp:ImageButton ID="imgAddMoreTT" Enabled="false" runat="server" ImageUrl="~/Images/AddMore.png"
                                                                                                    ToolTip="Add More" AlternateText="Add More" OnClick="imgAddMoreTT_Click" />
                                                                                            </td>
                                                                                        </tr>
                                                                                    </table>
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td align="left">
                                                                                    <div style="overflow: auto; width: 500px; height: 350px">
                                                                                        <asp:GridView ID="gvValidationMsg" EmptyDataRowStyle-BackColor="AliceBlue" EmptyDataRowStyle-BorderColor="Black"
                                                                                            EmptyDataRowStyle-BorderWidth="1px" EmptyDataText="No Records Found" runat="server"
                                                                                            DataKeyNames="ID" Width="100%" CssClass="gridStyle" GridLines="Vertical" CellPadding="4"
                                                                                            AutoGenerateColumns="true" OnRowDataBound="gvValidationMsg_RowDataBound" OnRowDeleting="gvValidationMsg_RowDeleting">
                                                                                            <HeaderStyle CssClass="gridHeaderRowStyle" Wrap="True" />
                                                                                            <RowStyle CssClass="gridRowStyle" Wrap="True" />
                                                                                            <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                                                                            <AlternatingRowStyle CssClass="girdAlternatingRowStyle" Wrap="True" />
                                                                                            <FooterStyle BackColor="#CAEFFF" CssClass="gridFooterRowStyle" Wrap="True" />
                                                                                            <Columns>
                                                                                                <asp:TemplateField>
                                                                                                    <ItemTemplate>
                                                                                                        <asp:ImageButton ID="imgDelete" CommandName="Delete" runat="server" ImageUrl="~/Images/Delete.gif"
                                                                                                            ToolTip="Delete" AlternateText="Delete" />
                                                                                                    </ItemTemplate>
                                                                                                </asp:TemplateField>
                                                                                            </Columns>
                                                                                        </asp:GridView>
                                                                                    </div>
                                                                                </td>
                                                                            </tr>
                                                                        </table>
                                                                    </fieldset>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2" align="center">
                                                        <asp:Button ID="btnSave" OnClick="btnSave_Click" runat="Server" Text="Save" CssClass="bluebtn"
                                                            BackColor="Transparent" BorderColor="Transparent" BorderStyle="None"></asp:Button>
                                                        <asp:Button ID="btnDelete" OnClick="btnDelete_Click" runat="Server" Text="Delete"
                                                            CssClass="redbtnbig" BackColor="Transparent" BorderColor="Transparent" BorderStyle="None">
                                                        </asp:Button>
                                                        <asp:Button ID="btnClear" OnClick="btnClear_Click" runat="Server" Text="Clear" CssClass="bluebtn"
                                                            BackColor="Transparent" BorderColor="Transparent" BorderStyle="None"></asp:Button>
                                                    </td>
                                                </tr>
                                            </table>
                                        </asp:Panel>
                                    </ContentTemplate>
                                </ajaxToolkit:TabPanel>
                            </ajaxToolkit:TabContainer>
                        </td>
                    </tr>
                </table>
            </div>
             <div id="Div1" runat="server" style="position: absolute; top: 112px; left: 300px;
                width: 1000px; height: 40px;" align="center">
                <center>
                <table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">
                <tr align="center">
                    <td align="center">
                        <asp:Label ID="lblMsg" runat="server" Text=""  CssClass="lblAlert" ForeColor="Green"></asp:Label>
                    </td>
                </tr>
            </table>
            </center>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
