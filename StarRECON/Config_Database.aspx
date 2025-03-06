<%@ Page Title=""  Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="Config_Database.aspx.cs" Inherits="StarRecon.Config_Database" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />

    <script type="text/javascript" language="javascript">
        function pageLoad() {
            $("#<%= btnNxt.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= txtdbdesc.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter the DB Description.' + '\n';
                    Count++;
                }
                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                //return true;
                    $find('<%=ajaxTabContainer.ClientID%>').set_activeTabIndex(1);
                return false;
            });
            $("#<%= btndbconNxt.ClientID %>").click(function () {
                if (ValidateSrcTestDB()) {
                    if (ValidateDestTestDB()) {
                        $find('<%=ajaxTabContainer.ClientID%>').set_activeTabIndex(2);
                        return false;
                    }
                }
                else
                    return false;
            });
            $("#<%= btnSave.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= txtdbdesc.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter the DB Description.' + '\n';
                    Count++;
                }
                if ($("#<%= rblsrcdbtype.ClientID %>").val() == "SQL") {
                    Msg = Msg + Count + '. Select Source Database Type.' + '\n';
                    Count++;
                }
                if ($("#<%= txtsrcdbsername.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Pleae enter the Source Database Name.' + '\n';
                    Count++;
                }
                if ($("#<%=dbsrcusername.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please enter the Source DB Username.' + '\n';
                    Count++;
                }
                if ($("#<%=txtsrcdbpwd.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please enter the Source DB Password.' + '\n';
                    Count++;
                }
                if ($("#<%=txtsrcdbname.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Pleae enter the Source Database service Name.' + '\n';
                    Count++;
                }
                if ($("#<%= rbldestdbtype.ClientID %>").val() == "SQL") {
                    Msg = Msg + Count + '. Please Select Destination Database Type.' + '\n';
                    Count++;
                }
                if ($("#<%= txtdestdbsername.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Pleae enter the Destination Database Name.' + '\n';
                    Count++;
                }
                if ($("#<%=txtdestdbusername.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please enter the Destination DB Username.' + '\n';
                    Count++;
                }
                if ($("#<%=txtdestdbpwd.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please enter the Destination DB Password.' + '\n';
                    Count++;
                }
                if ($("#<%=txtdestdbname.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please enter the Destination Database service Name.' + '\n';
                    Count++;
                }
                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                    return true;
            });

            $("#<%= btndbconback.ClientID %>").click(function () {
                $find('<%=ajaxTabContainer.ClientID%>').set_activeTabIndex(0);
                return false;
            });
            $("#<%= btnmaptabback.ClientID %>").click(function () {
                $find('<%=ajaxTabContainer.ClientID%>').set_activeTabIndex(1);
                return false;
            });
            $("#<%= btnmapNext.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                //alert($("#<%= ddlsrctable.ClientID %>").val());
                if ($("#<%= ddlsrctable.ClientID %>").val() == null) {
                    Msg = Msg + Count + '. Please select the Source Table.' + '\n';
                    Count++;
                }
                if ($("#<%= ddldesttab.ClientID %>").val() == null) {
                    Msg = Msg + Count + '. Please select the Destination Tables.' + '\n';
                    Count++;
                }
                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                    $find('<%=Maptabcontainer.ClientID%>').set_activeTabIndex(1);
                return false;
            });
            $("#<%= btnMapForward.ClientID %>").click(function () {
                var srcVal = $('#<%=cblsrctabfields.ClientID %> input:checked').val();
                var DestiVal = $('#<%=rbldesttabfields.ClientID %> input:checked').val();
                var splitSrcVal = srcVal.split("|");
                var splitDestiVal = DestiVal.split("|");
                // if ((splitSrcVal[0] == "char") && (splitDestiVal[0] != "char" && splitDestiVal[0] != "nvarchar" && splitDestiVal[0] != "nchar" && splitDestiVal[0] != "varchar")) {
                if ((splitSrcVal[0] == "char" && splitDestiVal[0] == "CHAR") || (splitSrcVal[0] == "int" && splitDestiVal[0] == "NUMERIC") || (splitSrcVal[0] == "date" && splitDestiVal[0] == "DATE")) {
                    alert('Alpha numeric cannot map for this field. DataType mismatch occured');
                    return false;
                }
                if ((splitSrcVal[0] == "VARCHAR2" && splitSrcVal[0] == "VARCHAR" && splitSrcVal[0] == "NUMBER" && splitSrcVal[0] == "DATE" && splitSrcVal[0] == "CHAR" && splitSrcVal[0] == "INT" && splitSrcVal[0] == "FLOAT" && splitSrcVal[0] == "INTEGER" && splitSrcVal[0] == "NUMERIC" && splitSrcVal[0] != "varchar") && (splitDestiVal[0] != "char" && splitDestiVal[0] != "nvarchar" && splitDestiVal[0] != "nchar" && splitDestiVal[0] != "varchar")) {
                    alert('Alpha numeric cannot map for this field. DataType mismatch occured');
                    return false;
                }
                if (splitSrcVal[0] == "D" && (splitDestiVal[0] != "datetime" && splitDestiVal[0] != "timestamp" && splitDestiVal[0] != "smalldatetime" && splitDestiVal[0] != "datetime2" && splitDestiVal[0] != "date")) {
                    alert('Date cannot map for this field. DataType mismatch occured');
                    return false;
                }
            });
            $("#<%= Btnsqlfnback.ClientID %>").click(function () {
                $find('<%=Maptabcontainer.ClientID%>').set_activeTabIndex(0);
                return false;
            });

            $("#<%= btnsrctest.ClientID %>").click(function () {
                return ValidateSrcTestDB();
            });
            $("#<%= btndesttest.ClientID %>").click(function () {
                return ValidateDestTestDB();
            });
            $("#<%= ddlFooterFuncName.ClientID %>").change(function () {
                DisableFrmControls();
            });
            $("#<%= imgAddMore.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= rbldesttabfields.ClientID %>").length <= 0) {
                    Msg = Msg + Count + '. Select From Table Fields.' + '\n';
                    Count++;
                }
                if ($("#<%= ddlFooterFuncName.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Select Function Name.' + '\n';
                    Count++;
                }
                if ($("#<%= txtFooterOrder.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter Function Order No.' + '\n';
                    Count++;
                }
                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                    return true;
            });

            $("#<%= btnsrctblsrch.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= txtsrcsearchtbl.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please Enter the Source Table Name to Search!!' + '\n';
                    Count++;
                }
                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                    return true;
            });
            $("#<%= btndestabsearch.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= txtdesttabname.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please Enter the Destination Table Name to Search!!' + '\n';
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
        function ValidateSrcTestDB() {
            var Msg = '';
            var Count = 1;
            if ($("#<%= rblsrcdbtype.ClientID %>").val() == "SQL") {
                Msg = Msg + Count + '. Select Source Database Type.' + '\n';
                Count++;
            }
            if ($("#<%= txtsrcdbsername.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Pleae enter the Source Database Name.' + '\n';
                Count++;
            }
            if ($("#<%=dbsrcusername.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Please enter the Source DB Username.' + '\n';
                Count++;
            }
            if ($("#<%=txtsrcdbpwd.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Please enter the Source DB Password.' + '\n';
                Count++;
            }
            if ($("#<%=txtsrcdbname.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Pleae enter the Source Database service Name.' + '\n';
                Count++;
            }
            if (Msg != '') {
                alert(Msg);
                return false;
            }
            else
                return true;
        }
        function ValidateDestTestDB() {
            var Msg = '';
            var Count = 1;
            if ($("#<%= rbldestdbtype.ClientID %>").val() == "SQL") {
                Msg = Msg + Count + '. Please Select Destination Database Type.' + '\n';
                Count++;
            }
            if ($("#<%= txtdestdbsername.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Pleae enter the Destination Database Name.' + '\n';
                Count++;
            }
            if ($("#<%=txtdestdbusername.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Please enter the Destination DB Username.' + '\n';
                Count++;
            }
            if ($("#<%=txtdestdbpwd.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Please enter the Destination DB Password.' + '\n';
                Count++;
            }
            if ($("#<%=txtdestdbname.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Please enter the Destination Database service Name.' + '\n';
                Count++;
            }
            if (Msg != '') {
                alert(Msg);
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
            else if (i.substring(0, 1) == "0" || i != "") {
                $("#<%= txtFooterParam1.ClientID %>").attr("disabled", "disabled");
                $("#<%= txtFooterParam2.ClientID %>").attr("disabled", "disabled");
                $("#<%= txtFooterParam3.ClientID %>").attr("disabled", "disabled");
            }
        }
        
    </script>

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
           
            <div style="left: 5px; overflow: auto; position: relative;" id="divMain">
                <table style="height: 100%; width: 100%;">
                    <tr>
                        <td style="width: 100%;" align="left">
                            <div style="width: 100%; height: 100%;">
                                <ajaxToolkit:TabContainer ID="ajaxTabContainer" runat="server" CssClass="fancy fancy-blue">
                                    <ajaxToolkit:TabPanel ID="AjaxTabPanelDBid" runat="server">
                                        <HeaderTemplate>
                                            DataBase ID Configuration
                                        </HeaderTemplate>
                                        <ContentTemplate>
                                            <asp:Panel ID="PnlFileId" Height="500px" Width="900px" runat="server">
                                                <table align="center" style="width: 100%; height: 100%;" border="0">
                                                    <tr style="width: 100%; height: 20%;">
                                                        <td>
                                                        </td>
                                                        <td>
                                                        </td>
                                                    </tr>
                                                    <tr style="width: 100%; height: 80%;">
                                                        <td style="width: 30%; height: 100%;">
                                                        </td>
                                                        <td style="width: 70%; height: 100%;" valign="top">
                                                            <table cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
                                                                <tr>
                                                                    <td>
                                                                        <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                                    </td>
                                                                    <td background="Images/cureve_03.jpg" align="left">
                                                                        <div class="subTitle">
                                                                            DataBase Name Configuration Details</div>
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
                                                                        <div style="position: relative;" id="Div1" runat="server" align="center">
                                                                            <table border="0" cellpadding="2" cellspacing="2" bgcolor="#D6E4E1">
                                                                                <tbody>
                                                                                    <tr>
                                                                                        <td align="left" class="lbl">
                                                                                            Source Type
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:DropDownList ID="ddlsrctype" runat="server" Width="166px" CssClass="ddl" ToolTip="Source ID"
                                                                                                MaxLength="500" Enabled="False">
                                                                                            </asp:DropDownList>
                                                                                            <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                * </font>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td align="left" class="lbl">
                                                                                            Database ID
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:DropDownList ID="ddldbid" runat="server" Width="166px" CssClass="ddl" ToolTip="Database ID"
                                                                                                MaxLength="500" OnSelectedIndexChanged="ddldblid_SelectedIndexChanged" 
                                                                                                AutoPostBack="True">
                                                                                                <asp:ListItem>New</asp:ListItem>
                                                                                            </asp:DropDownList>
                                                                                            <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                * </font>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td align="left" class="lbl">
                                                                                            Database Description
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="txtdbdesc" AutoCompleteType="Disabled"  runat="server" Width="166px" CssClass="txt" ToolTip="Database Description"
                                                                                                MaxLength="500" Height="14px" TextMode="MultiLine"></asp:TextBox>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td align="left" class="lbl">
                                                                                            Source Status
                                                                                        </td>
                                                                                        <td align="left" valign="top">
                                                                                            <asp:RadioButtonList ID="rblsrcstatus" runat="server" Width="141px" CssClass="rbl"
                                                                                                ToolTip="Source Type" RepeatDirection="Horizontal">
                                                                                                <asp:ListItem Value="E" Text="Enable" Selected="True"></asp:ListItem>
                                                                                                <asp:ListItem Value="D" Text="Disable"></asp:ListItem>
                                                                                            </asp:RadioButtonList>
                                                                                        </td>
                                                                                    </tr>
                                                                                </tbody>
                                                                            </table>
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
                                                                <tr align="center">
                                                                    <td colspan="3" style="border: solid 0px red;">
                                                                        <asp:Button ID="btnNxt" runat="server" Text="Next" CssClass="bluebtn" BackColor="Transparent"
                                                                            BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                                        <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="redbtn" BackColor="Transparent"
                                                                            BorderStyle="None" BorderColor="Transparent" OnClick="btnCancel_Click"></asp:Button>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </asp:Panel>
                                        </ContentTemplate>
                                    </ajaxToolkit:TabPanel>
                                    <ajaxToolkit:TabPanel ID="AjaxDBConnection" runat="server">
                                        <HeaderTemplate>
                                            DataBase Connection Configuration
                                        </HeaderTemplate>
                                        <ContentTemplate>
                                            <asp:Panel ID="PnlDBConnection" Height="500px" Width="900px" runat="server">
                                                <table align="center" style="width: 100%; height: 100%;" border="0">
                                                    <tr style="width: 100%; height: 50%;">
                                                        <td style="width: 50%; height: 50%;" valign="middle">
                                                            <table cellpadding="0" cellspacing="0" bgcolor="#FFFFFF" border="0">
                                                                <tr>
                                                                    <td>
                                                                        <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                                    </td>
                                                                    <td background="Images/cureve_03.jpg" align="left">
                                                                        <div class="subTitle">
                                                                            Source DataBase Connection Details</div>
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
                                                                        <div style="position: relative;" id="Div2" runat="server" align="center">
                                                                            <table border="0" cellpadding="2" cellspacing="2" bgcolor="#D6E4E1">
                                                                                <tbody>
                                                                                    <tr>
                                                                                        <td align="left" class="lbl">
                                                                                            Source DB Type
                                                                                        </td>
                                                                                        <td align="left" valign="top">
                                                                                            <asp:RadioButtonList ID="rblsrcdbtype" runat="server" Width="141px" CssClass="rbl"
                                                                                                ToolTip="Source Type" RepeatDirection="Horizontal">
                                                                                                <asp:ListItem Selected="True">SQL</asp:ListItem>
                                                                                                <asp:ListItem>ORACLE</asp:ListItem>
                                                                                            </asp:RadioButtonList>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td align="left" class="lbl">
                                                                                            Source DB Service Name
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="txtsrcdbsername" AutoCompleteType="Disabled"  runat="server" Width="166px" CssClass="txt" ToolTip="Database Description"
                                                                                                MaxLength="20" Height="14px"></asp:TextBox>
                                                                                            <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                * </font>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td align="left" class="lbl">
                                                                                            Source DB Name
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="txtsrcdbname" runat="server" Width="166px" CssClass="txt" ToolTip="Database Description"
                                                                                                MaxLength="20" Height="14px"></asp:TextBox>
                                                                                            <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                * </font>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td align="left" class="lbl">
                                                                                            Source DB User Name
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="dbsrcusername" AutoCompleteType="Disabled"  runat="server" Width="166px" CssClass="txt" ToolTip="Database Description"
                                                                                                MaxLength="20" Height="14px"></asp:TextBox>
                                                                                            <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                * </font>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td align="left" class="lbl">
                                                                                            Source DB Password
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="txtsrcdbpwd" AutoCompleteType="Disabled"  runat="server" Width="166px" CssClass="txt" ToolTip="Database Description"
                                                                                                MaxLength="20" Height="14px"></asp:TextBox>
                                                                                            <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                * </font>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr align="center">
                                                                                        <td colspan="3" style="border: solid 0px red;">
                                                                                            <asp:Button ID="btnsrctest" runat="server" Text="Test" CssClass="bluebtn" BackColor="Transparent"
                                                                                                BorderStyle="None" BorderColor="Transparent" OnClick="btnsrctest_Click"></asp:Button>
                                                                                        </td>
                                                                                    </tr>
                                                                                </tbody>
                                                                            </table>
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
                                                        <td style="width: 50%; height: 50%;" valign="middle">
                                                            <table cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
                                                                <tr>
                                                                    <td>
                                                                        <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                                    </td>
                                                                    <td background="Images/cureve_03.jpg" align="left">
                                                                        <div class="subTitle">
                                                                            Destination DataBase Connection Details</div>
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
                                                                        <div style="position: relative;" id="Div4" runat="server" align="center">
                                                                            <table border="0" cellpadding="2" cellspacing="2" bgcolor="#D6E4E1">
                                                                                <tbody>
                                                                                    <tr>
                                                                                        <td align="left" class="lbl">
                                                                                            Destination DB Type
                                                                                        </td>
                                                                                        <td align="left" valign="top">
                                                                                            <asp:RadioButtonList ID="rbldestdbtype" runat="server" Width="141px" CssClass="rbl"
                                                                                                ToolTip="Destination DB Type" RepeatDirection="Horizontal">
                                                                                                <asp:ListItem Selected="True">SQL</asp:ListItem>
                                                                                                <asp:ListItem>ORACLE</asp:ListItem>
                                                                                            </asp:RadioButtonList>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td align="left" class="lbl">
                                                                                            Destination DB Service Name
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="txtdestdbsername" AutoCompleteType="Disabled"  runat="server" Width="166px" CssClass="txt" ToolTip="Destination DB Service Name"
                                                                                                MaxLength="20" Height="14px"></asp:TextBox>
                                                                                            <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                * </font>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td align="left" class="lbl">
                                                                                            Destination DB Name
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="txtdestdbname" AutoCompleteType="Disabled"  runat="server" Width="166px" CssClass="txt" ToolTip="Destination DB Name"
                                                                                                MaxLength="20" Height="14px"></asp:TextBox>
                                                                                            <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                * </font>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td align="left" class="lbl">
                                                                                            Destination DB User Name
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="txtdestdbusername" AutoCompleteType="Disabled"  runat="server" Width="166px" CssClass="txt" ToolTip="Destination DB Name"
                                                                                                MaxLength="20" Height="14px"></asp:TextBox>
                                                                                            <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                * </font>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td align="left" class="lbl">
                                                                                            Destination DB Password
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="txtdestdbpwd" AutoCompleteType="Disabled"  runat="server" Width="166px" CssClass="txt" ToolTip="Destination DB Password"
                                                                                                MaxLength="20" Height="14px"></asp:TextBox>
                                                                                            <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                * </font>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr align="center">
                                                                                        <td colspan="3" style="border: solid 0px red;">
                                                                                            <asp:Button ID="btndesttest" runat="server" Text="Test" CssClass="bluebtn" BackColor="Transparent"
                                                                                                BorderStyle="None" BorderColor="Transparent" OnClick="btndesttest_Click"></asp:Button>
                                                                                        </td>
                                                                                    </tr>
                                                                                </tbody>
                                                                            </table>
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
                                                    <tr style="width: 100%; height: 50%; border: solid 0px red;">
                                                        <td style="border: solid 0px red;" colspan="2" valign="top" align="center">
                                                            <asp:Button ID="btndbconNxt" runat="server" Text="Next" CssClass="bluebtn" BackColor="Transparent"
                                                                BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                            <asp:Button ID="btndbconback" runat="server" Text="Back" CssClass="bluebtn" BackColor="Transparent"
                                                                BorderStyle="None" BorderColor="Transparent" OnClick="btndbconback_Click"></asp:Button>
                                                            <asp:Button ID="btndbcancel" runat="server" Text="Cancel" CssClass="redbtn" BackColor="Transparent"
                                                                BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </asp:Panel>
                                        </ContentTemplate>
                                    </ajaxToolkit:TabPanel>
                                    <ajaxToolkit:TabPanel ID="AjaxFieldMap" runat="server">
                                        <HeaderTemplate>
                                            Table Field Configuration
                                        </HeaderTemplate>
                                        <ContentTemplate>
                                            <asp:Panel ID="PnlTblFields" Height="600px" Width="940px" runat="server">
                                                <table align="center" style="width: 100%; height: 100%;" border="0">
                                                    <tr style="width: 100%; height: 25%;">
                                                        <td style="width: 50%; height: 20%; border: solid 0px red;" valign="top" colspan="2">
                                                            <table cellpadding="0" cellspacing="0" bgcolor="#FFFFFF" border="0">
                                                                <tr>
                                                                    <td>
                                                                        <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                                    </td>
                                                                    <td background="Images/cureve_03.jpg" align="left">
                                                                        <div class="subTitle">
                                                                            Source Table Details</div>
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
                                                                        <div style="position: relative;" id="Div3" runat="server" align="center">
                                                                            <table border="0" cellpadding="2" cellspacing="2" bgcolor="#D6E4E1">
                                                                                <tbody>
                                                                                    <tr>
                                                                                        <td align="left" class="lbl">
                                                                                            Source Table Name
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="txtsrcsearchtbl"  AutoCompleteType="Disabled" runat="server" Width="90%" CssClass="txt" ToolTip="Source Table Name"
                                                                                                MaxLength="500" Height="14px"></asp:TextBox>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:ImageButton ImageUrl="~/Images/search.gif" ID="btnsrctblsrch" runat="server"
                                                                                                BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"
                                                                                                OnClick="btnsrctblsrch_Click" />
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td align="left" class="lbl">
                                                                                            Source Table Name
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:DropDownList runat="server" ID="ddlsrctable" CssClass="ddl" Width="92%" OnSelectedIndexChanged="ddlsrctable_SelectedIndexChanged"
                                                                                                AutoPostBack="true">
                                                                                            </asp:DropDownList>
                                                                                            <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                * </font>
                                                                                        </td>
                                                                                    </tr>
                                                                                </tbody>
                                                                            </table>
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
                                                        <td style="width: 50%; height: 20%; border: solid 0px red;" valign="top" colspan="3">
                                                            <table cellpadding="0" cellspacing="0" bgcolor="#FFFFFF" border="0">
                                                                <tr>
                                                                    <td>
                                                                        <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                                    </td>
                                                                    <td background="Images/cureve_03.jpg" align="left">
                                                                        <div class="subTitle">
                                                                            Destination Table Details</div>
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
                                                                        <div style="position: relative;" id="Div5" runat="server" align="center">
                                                                            <table border="0" cellpadding="2" cellspacing="2" bgcolor="#D6E4E1">
                                                                                <tbody>
                                                                                    <tr>
                                                                                        <td align="left" class="lbl">
                                                                                            Destination Table Name
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="txtdesttabname" AutoCompleteType="Disabled"  runat="server" Width="92%" CssClass="txt" ToolTip="Destination Table Search"
                                                                                                MaxLength="500" Height="14px"></asp:TextBox>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:ImageButton ImageUrl="~/Images/search.gif" ID="btndestabsearch" runat="server"
                                                                                                BackColor="Transparent"  BorderStyle="None" BorderColor="Transparent"
                                                                                                OnClick="btndestabsearch_Click" />
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td align="left" class="lbl">
                                                                                            Destination Table Name
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:DropDownList runat="server" ID="ddldesttab" CssClass="ddl" Width="92%" OnSelectedIndexChanged="ddldesttab_SelectedIndexChanged"
                                                                                                AutoPostBack="true">
                                                                                            </asp:DropDownList>
                                                                                            <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                * </font>
                                                                                        </td>
                                                                                    </tr>
                                                                                </tbody>
                                                                            </table>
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
                                                    <tr style="width: 100%; height: 25%;">
                                                        <td colspan="5" style="width: 100%; height: 100%;">
                                                            <table>
                                                                <tr>
                                                                    <td>
                                                                        <ajaxToolkit:TabContainer ID="Maptabcontainer" runat="server" CssClass="fancy fancy-blue">
                                                                            <ajaxToolkit:TabPanel ID="TabPanel1" runat="server">
                                                                                <HeaderTemplate>
                                                                                    Table Mapping Configuration
                                                                                </HeaderTemplate>
                                                                                <ContentTemplate>
                                                                                    <asp:Panel ID="Panel1" Height="400px" Width="900px" runat="server">
                                                                                        <table align="center" style="width: 100%; height: 100%;" border="0">
                                                                                            <tr style="width: 100%; height: 75%; border: solid 0px red;">
                                                                                                <td style="width: 25%; height: 50%; border: solid 0px red;" valign="top">
                                                                                                    <table cellpadding="0" cellspacing="0" bgcolor="#FFFFFF" border="0">
                                                                                                        <tr>
                                                                                                            <td>
                                                                                                                <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                                                                            </td>
                                                                                                            <td background="Images/cureve_03.jpg" align="left">
                                                                                                                <div class="subTitle">
                                                                                                                    Source Fields</div>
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
                                                                                                                <div style="position: relative; overflow: auto; border: solid 0px red; height: 300px;"
                                                                                                                    id="Div6" runat="server" align="center">
                                                                                                                    <table>
                                                                                                                        <tbody>
                                                                                                                            <tr>
                                                                                                                                <td>
                                                                                                                                    <asp:CheckBoxList runat="server" ID="cblsrctabfields" CssClass="cbl" />
                                                                                                                                </td>
                                                                                                                            </tr>
                                                                                                                        </tbody>
                                                                                                                    </table>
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
                                                                                                <td style="width: 25%; height: 50%; border: solid 0px red;" valign="top">
                                                                                                    <table cellpadding="0" cellspacing="0" bgcolor="#FFFFFF" border="0">
                                                                                                        <tr>
                                                                                                            <td>
                                                                                                                <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                                                                            </td>
                                                                                                            <td background="Images/cureve_03.jpg" align="left">
                                                                                                                <div class="subTitle">
                                                                                                                    Destination Fields</div>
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
                                                                                                                <div style="position: relative; overflow: auto; border: solid 0px red; height: 300px;"
                                                                                                                    id="Div8" runat="server" align="center">
                                                                                                                    <table>
                                                                                                                        <tbody>
                                                                                                                            <tr>
                                                                                                                                <td>
                                                                                                                                    <asp:RadioButtonList runat="server" ID="rbldesttabfields" CssClass="rbl">
                                                                                                                                    </asp:RadioButtonList>
                                                                                                                                </td>
                                                                                                                            </tr>
                                                                                                                        </tbody>
                                                                                                                    </table>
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
                                                                                                <td style="width: 1%; height: 50%; border: solid 0px red;" valign="middle">
                                                                                                    <div style="position: relative;" id="Div10" runat="server" align="center">
                                                                                                        <table border="0" cellpadding="2" cellspacing="2" bgcolor="#FFFFFF">
                                                                                                            <tbody>
                                                                                                                <tr>
                                                                                                                    <td>
                                                                                                                        <asp:ImageButton runat="server" ID="btnMapForward" ImageUrl="Images/forward.png"
                                                                                                                            OnClick="btnMapForward_Click" />
                                                                                                                    </td>
                                                                                                                </tr>
                                                                                                                <tr>
                                                                                                                    <td>
                                                                                                                        <asp:ImageButton runat="server" ID="BtnMapBack" ImageUrl="Images/back.png" OnClick="BtnMapBack_Click" />
                                                                                                                    </td>
                                                                                                                </tr>
                                                                                                            </tbody>
                                                                                                        </table>
                                                                                                    </div>
                                                                                                </td>
                                                                                                <td style="width: 49%; height: 50%; border: solid 0px red;" valign="top">
                                                                                                    <table cellpadding="0" cellspacing="0" bgcolor="#FFFFFF" border="0">
                                                                                                        <tr>
                                                                                                            <td>
                                                                                                                <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                                                                            </td>
                                                                                                            <td background="Images/cureve_03.jpg" align="left">
                                                                                                                <div class="subTitle">
                                                                                                                    Mapping Fields</div>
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
                                                                                                                <div style="position: relative; overflow: auto; border: solid 0px red; height: 300px;
                                                                                                                    width: 400px;" id="Div7" runat="server" align="center">
                                                                                                                    <table>
                                                                                                                        <tbody>
                                                                                                                            <tr>
                                                                                                                                <td>
                                                                                                                                    <asp:RadioButtonList runat="server" ID="rblMapFields" CssClass="rbl">
                                                                                                                                    </asp:RadioButtonList>
                                                                                                                                </td>
                                                                                                                            </tr>
                                                                                                                        </tbody>
                                                                                                                    </table>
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
                                                                                            <tr style="width: 100%; height: 50%; border: solid 0px red;">
                                                                                                <td style="border: solid 0px red;" colspan="5" valign="top" align="center">
                                                                                                    <asp:Button ID="btnmapNext" runat="server" Text="Next" CssClass="bluebtn" BackColor="Transparent"
                                                                                                        BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                                                                    <asp:Button ID="btnmaptabback" runat="server" Text="Back" CssClass="bluebtn" BackColor="Transparent"
                                                                                                        BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                                                                    <asp:Button ID="btnmaptabcancel" runat="server" Text="Cancel" CssClass="redbtn" BackColor="Transparent"
                                                                                                        BorderStyle="None" BorderColor="Transparent" OnClick="btnmaptabcancel_Click">
                                                                                                    </asp:Button>
                                                                                                </td>
                                                                                            </tr>
                                                                                        </table>
                                                                                    </asp:Panel>
                                                                                </ContentTemplate>
                                                                            </ajaxToolkit:TabPanel>
                                                                            <ajaxToolkit:TabPanel ID="TabPanel2" runat="server">
                                                                                <HeaderTemplate>
                                                                                    Mapping Function Configuration
                                                                                </HeaderTemplate>
                                                                                <ContentTemplate>
                                                                                    <asp:Panel ID="Panel2" Height="400px" Width="900px" runat="server">
                                                                                        <table align="center" style="width: 100%; height: 100%;" border="0">
                                                                                            <tr style="width: 100%; height: 50%;">
                                                                                                <td style="width: 20%; height: 50%; border: solid 0px red;" valign="top">
                                                                                                    <table cellpadding="0" cellspacing="0" bgcolor="#FFFFFF" border="0">
                                                                                                        <tr>
                                                                                                            <td>
                                                                                                                <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                                                                            </td>
                                                                                                            <td background="Images/cureve_03.jpg" align="left">
                                                                                                                <div class="subTitle">
                                                                                                                    Mapping Fields</div>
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
                                                                                                                <div style="position: relative; overflow: auto; border: solid 0px red; height: 300px;
                                                                                                                    width: 300px;" id="Div12" runat="server" align="center">
                                                                                                                    <table>
                                                                                                                        <tbody>
                                                                                                                            <tr>
                                                                                                                                <td>
                                                                                                                                    <asp:RadioButtonList runat="server" ID="rblmapsqlfun" CssClass="rbl" OnSelectedIndexChanged="rblmapsqlfun_SelectedIndexChanged"
                                                                                                                                        AutoPostBack="true">
                                                                                                                                    </asp:RadioButtonList>
                                                                                                                                </td>
                                                                                                                            </tr>
                                                                                                                        </tbody>
                                                                                                                    </table>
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
                                                                                                <td style="width: 35%; height: 50%; border: solid 0px red;" valign="top">
                                                                                                    <table cellpadding="0" cellspacing="0" bgcolor="#FFFFFF" border="0">
                                                                                                        <tr>
                                                                                                            <td>
                                                                                                                <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                                                                            </td>
                                                                                                            <td background="Images/cureve_03.jpg" align="left">
                                                                                                                <div class="subTitle">
                                                                                                                    SQL Function Details</div>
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
                                                                                                                <div style="position: relative; overflow: hidden; border: solid 0px red; height: 300px;"
                                                                                                                    id="Div9" runat="server" align="center">
                                                                                                                    <fieldset style="width: 460px; height: 280px;">
                                                                                                                        <legend><span style="font-size: 11px; color: #2F90AF; font-family: Verdana"><b>Destination
                                                                                                                            Fields Edit</b></span><span id="spanFieldName" runat="server" style="font-size: 11px;
                                                                                                                                color: #2F90AF; font-family: Verdana"></span></legend>
                                                                                                                        <table cellpadding="0px" cellspacing="0px">
                                                                                                                            <tr>
                                                                                                                                <td align="left" style="overflow: auto; width: 450px; border: solid 0px red;">
                                                                                                                                    <table>
                                                                                                                                        <tr>
                                                                                                                                            <td>
                                                                                                                                                <asp:DropDownList ID="ddlFooterFuncName" Enabled="false" ToolTip="Function Name"
                                                                                                                                                    runat="server" CssClass="ddl" Width="80px">
                                                                                                                                                </asp:DropDownList>
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <asp:TextBox ID="txtFooterParam1" AutoCompleteType="Disabled"  Enabled="false" ToolTip="Parameter1" CssClass="txt"
                                                                                                                                                    runat="server" Width="50px"></asp:TextBox>
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <asp:TextBox ID="txtFooterParam2" AutoCompleteType="Disabled"  Enabled="false" ToolTip="Parameter2" CssClass="txt"
                                                                                                                                                    runat="server" Width="50px"></asp:TextBox>
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <asp:TextBox ID="txtFooterParam3" AutoCompleteType="Disabled"  Enabled="false" ToolTip="Parameter3" CssClass="txt"
                                                                                                                                                    runat="server" Width="50px"></asp:TextBox>
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <asp:TextBox ID="txtFooterOrder" AutoCompleteType="Disabled"  Enabled="false" ToolTip="Funtion Order No" CssClass="txt"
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
                                                                                                                                                <asp:ImageButton ID="imgAddMore" runat="server" ImageUrl="~/Images/AddMore.png" ToolTip="Add More"
                                                                                                                                                    AlternateText="Add More" OnClick="imgAddMore_Click" />
                                                                                                                                            </td>
                                                                                                                                        </tr>
                                                                                                                                    </table>
                                                                                                                                </td>
                                                                                                                            </tr>
                                                                                                                            <tr>
                                                                                                                                <td align="left">
                                                                                                                                    <div style="overflow: auto; width: 450px; min-height: 70px; height: 250px">
                                                                                                                                        <asp:GridView ID="gvFromTblFields" EmptyDataRowStyle-BackColor="AliceBlue" EmptyDataRowStyle-BorderColor="Black"
                                                                                                                                            EmptyDataRowStyle-BorderWidth="1px" EmptyDataText="No Records Found" runat="server"
                                                                                                                                            DataKeyNames="ID" Width="100%" CssClass="gridStyle" GridLines="Vertical" CellPadding="4"
                                                                                                                                            AutoGenerateColumns="False" OnRowDataBound="gvFromTblFields_RowDataBound" OnRowDeleting="gvFromTblFields_RowDeleting"
                                                                                                                                            OnRowEditing="gvFromTblFields_RowEditing" OnRowUpdating="gvFromTblFields_RowUpdating"
                                                                                                                                            OnRowCancelingEdit="gvFromTblFields_RowCancelingEdit">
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
                                                                                                                                                        <asp:DropDownList ID="ddlFuncName" runat="server" CssClass="ddl" Width="70px">
                                                                                                                                                        </asp:DropDownList>
                                                                                                                                                    </EditItemTemplate>
                                                                                                                                                </asp:TemplateField>
                                                                                                                                                <asp:TemplateField HeaderText="Param1">
                                                                                                                                                    <ItemTemplate>
                                                                                                                                                        <asp:Label ID="lblParam1" CssClass="lbl" runat="server" Text='<%# Eval("Param1") %>'></asp:Label>
                                                                                                                                                    </ItemTemplate>
                                                                                                                                                    <EditItemTemplate>
                                                                                                                                                        <asp:TextBox ID="txtParam1" AutoCompleteType="Disabled" CssClass="txt" Text='<%# Eval("Param1") %>' runat="server"
                                                                                                                                                            Width="40px"></asp:TextBox>
                                                                                                                                                    </EditItemTemplate>
                                                                                                                                                </asp:TemplateField>
                                                                                                                                                <asp:TemplateField HeaderText="Param2">
                                                                                                                                                    <ItemTemplate>
                                                                                                                                                        <asp:Label ID="lblParam2" CssClass="lbl" runat="server" Text='<%# Eval("Param2") %>'></asp:Label>
                                                                                                                                                    </ItemTemplate>
                                                                                                                                                    <EditItemTemplate>
                                                                                                                                                        <asp:TextBox ID="txtParam2" AutoCompleteType="Disabled"  CssClass="txt" Text='<%# Eval("Param2") %>' runat="server"
                                                                                                                                                            Width="40px"></asp:TextBox>
                                                                                                                                                    </EditItemTemplate>
                                                                                                                                                </asp:TemplateField>
                                                                                                                                                <asp:TemplateField HeaderText="Param3">
                                                                                                                                                    <ItemTemplate>
                                                                                                                                                        <asp:Label ID="lblParam3" CssClass="lbl" runat="server" Text='<%# Eval("Param3") %>'></asp:Label>
                                                                                                                                                    </ItemTemplate>
                                                                                                                                                    <EditItemTemplate>
                                                                                                                                                        <asp:TextBox ID="txtParam3" AutoCompleteType="Disabled"  CssClass="txt" Text='<%# Eval("Param3") %>' runat="server"
                                                                                                                                                            Width="40px"></asp:TextBox>
                                                                                                                                                    </EditItemTemplate>
                                                                                                                                                </asp:TemplateField>
                                                                                                                                                <asp:TemplateField HeaderText="Order">
                                                                                                                                                    <ItemTemplate>
                                                                                                                                                        <asp:Label ID="lblorder" CssClass="lbl" runat="server" Text='<%# Eval("Order") %>'></asp:Label>
                                                                                                                                                    </ItemTemplate>
                                                                                                                                                    <EditItemTemplate>
                                                                                                                                                        <asp:TextBox ID="txtOrder" AutoCompleteType="Disabled"  CssClass="txt" Text='<%# Eval("Order") %>' runat="server"
                                                                                                                                                            Width="40px"></asp:TextBox>
                                                                                                                                                    </EditItemTemplate>
                                                                                                                                                </asp:TemplateField>
                                                                                                                                                <asp:TemplateField HeaderText="Status">
                                                                                                                                                    <ItemTemplate>
                                                                                                                                                        <asp:Label ID="lblStatus" CssClass="lbl" runat="server" Text='<%# Eval("Status") %>'></asp:Label>
                                                                                                                                                    </ItemTemplate>
                                                                                                                                                    <EditItemTemplate>
                                                                                                                                                        <asp:DropDownList ID="ddlStatus" runat="server" CssClass="ddl" Width="40px">
                                                                                                                                                            <asp:ListItem Text="E" Value="E"></asp:ListItem>
                                                                                                                                                            <asp:ListItem Text="D" Value="D"></asp:ListItem>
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
                                                                                            <tr style="width: 100%; height: 50%; border: solid 0px red;">
                                                                                                <td style="border: solid 0px red;" colspan="2" valign="top" align="center">
                                                                                                    <asp:Button ID="Btnsqlfnback" runat="server" Text="Back" CssClass="bluebtn" BackColor="Transparent"
                                                                                                        BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                                                                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="bluebtn" BackColor="Transparent"
                                                                                                        BorderStyle="None" BorderColor="Transparent" OnClick="btnSave_Click"></asp:Button>
                                                                                                    <asp:Button ID="BtnDelete" runat="server" Text="Delete" CssClass="redbtn" BackColor="Transparent"
                                                                                                        BorderStyle="None" BorderColor="Transparent" OnClick="BtnDelete_Click"></asp:Button>
                                                                                                    <asp:Button ID="BtnsqlfnCancel" runat="server" Text="Cancel" CssClass="redbtn" BackColor="Transparent"
                                                                                                        BorderStyle="None" BorderColor="Transparent" OnClick="BtnsqlfnCancel_Click">
                                                                                                    </asp:Button>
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
    <asp:HiddenField ID="hfUpdateId" runat="server" />
    <asp:HiddenField ID="SrcIsSuccess" runat="server" />
    <asp:HiddenField ID="DesIsSuccess" runat="server" />
</asp:Content>
