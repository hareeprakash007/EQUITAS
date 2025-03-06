<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="DisputeTxnInquery.aspx.cs" Inherits="StarRECON.DisputeTxnInquery" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        function Search_Gridview(strKey) {
            var strGV = '<%= gvTxn.ClientID %>'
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
    <script type="text/javascript" language="javascript">
        function pageLoad() {
            $(".txtDisputeRegDatePick").datepicker();
            $("#<%=divTxnRootGrid.ClientID %>").css("width", $(window).width() * 66 / 100 + "px");
            $("#<%=gvTxn.ClientID %>").css("width", $(window).width() * 66 / 100 + "px");
            $("#<%=divTxnGridFooter.ClientID %>").css("width", $(window).width() * 66 / 100 + "px");
            $("#<%=gvChildTxn.ClientID %>").css("width", $(window).width() * 66 / 100 + "px");
            $("#<%=divTxnChildGrid.ClientID %>").css("width", $(window).width() * 66 / 100 + "px");
            $("#<%=divTxnStatusGrid.ClientID %>").css("width", $(window).width() * 66 / 100 + "px");
            $("#<%=gvTxnDisputeStatus.ClientID %>").css("width", $(window).width() * 66 / 100 + "px");
            $("#<%=fsTxnStatus.ClientID %>").css("width", $(window).width() * 50 / 100 + "px");
            $("#<%= txtStartRegisterDate.ClientID %>").unbind();
            $("#<%= txtStartRegisterDate.ClientID %>").datepicker(
            {
                defaultDate: "+1w",
                changeMonth: true,
                numberOfMonths: 1,
                onClose: function (selectedDate) {
                    $("#<%= txtEndRegisterDate.ClientID %>").datepicker("option", "minDate", selectedDate);
                }
            });
            $("#<%= txtStartRegisterDate.ClientID %>").keypress(function (event) { event.preventDefault(); });

            $("#<%= txtEndRegisterDate.ClientID %>").unbind();
            $("#<%= txtEndRegisterDate.ClientID %>").datepicker({
                defaultDate: "+1w",
                changeMonth: true,
                numberOfMonths: 1,
                onClose: function (selectedDate) {
                    $("#<%= txtStartRegisterDate.ClientID %>").datepicker("option", "maxDate", selectedDate);
                }
            });
            $("#<%= txtEndRegisterDate.ClientID %>").keypress(function (event) { event.preventDefault(); });
            $("#<%= txtStartTxnDate.ClientID %>").unbind();
            $("#<%= txtStartTxnDate.ClientID %>").datepicker(
            {
                defaultDate: "+1w",
                changeMonth: true,
                numberOfMonths: 1,
                onClose: function (selectedDate) {
                    $("#<%= txtEndTxnDate.ClientID %>").datepicker("option", "minDate", selectedDate);
                }
            });
            $("#<%= txtStartTxnDate.ClientID %>").keypress(function (event) { event.preventDefault(); });
            $("#<%= txtEndTxnDate.ClientID %>").unbind();
            $("#<%= txtEndTxnDate.ClientID %>").datepicker(
            {
                defaultDate: "+1w",
                changeMonth: true,
                numberOfMonths: 1,
                onClose: function (selectedDate) {
                    $("#<%= txtStartTxnDate.ClientID %>").datepicker("option", "maxDate", selectedDate);
                }
            });
            $("#<%= txtEndTxnDate.ClientID %>").keypress(function (event) { event.preventDefault(); });

            $("#<%= btnReject.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= ddlReason.ClientID %>").val() == "0" && $("#<%= txtRemarks.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please select or Enter Details.' + '\n';
                    Count++;
                }
                //                if (($("#<%= ddlReason.ClientID %>").val() == "1") && ($("#<%= txtRemarks.ClientID %>").val() == "")){
                //                    Msg = Msg + Count + '. Enter The Remarks.' + '\n';
                //                    Count++;
                //                }

                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                    return true;
            });
        }
        function disableautocompletion(id) {
            var catchControl = document.getElementById(id);
            catchControl.setAttribute("autocomplete", "off");
        }
    </script>
    <style type="text/css">
        .txtManRec
        {
            font-size: 11px;
            font-family: Verdana;
            width: 150px;
            height: 17px;
            border: 1px solid #000001;
        }
        .txtDisputeRegDatePick
        {
            font-size: 11px;
            font-family: Verdana;
            width: 153px;
            border: 1px solid #000001;
        }
        .ddlManRec
        {
            font-size: 11px;
            font-family: Verdana;
            width: 150px;
            height: 19px;
            border: 1px solid #000001;
        }
    </style>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table style="height: 100%; width: 100%;">
                <tr>
                    <td style="height: 100%; width: 20%; padding-bottom: 0%;">
                        <table class="ContainerWrapper" border="0px solid #000001;" cellpadding="2" cellspacing="0"
                            width="300px">
                            <tr class="ContainerHeader">
                                <td align="center">
                                    Filter Condition
                                </td>
                            </tr>
                            <tr>
                                <td class="ContainerMargin">
                                    <table class="Container" style="background-color: #E1F5FC;" cellpadding="0" cellspacing="4"
                                        width="100%" height="100%" border="0">
                                        <tr>
                                            <td>
                                                <div style="overflow: auto; height: 625px; width: 100%;">
                                                    <table id="tblFilter" runat="server">
                                                        <tr style="width: 50%; width: 50%;">
                                                            <td align="center" valign="top">
                                                                <table>
                                                                    <tr>
                                                                        <td>
                                                                            Bank Name
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlBankType" runat="server" AutoPostBack="true" CssClass="ddlDropDown"
                                                                                ToolTip="BankType" OnSelectedIndexChanged="ddlBankType_SelectedIndexChanged">
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr style="width: 50%; width: 50%;">
                                                            <td align="center" valign="top">
                                                                <table>
                                                                    <tr>
                                                                        <td>
                                                                            Branch Name
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlBranchname" runat="server" AutoPostBack="true" CssClass="ddlDropDown"
                                                                                ToolTip="BankType">
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr style="width: 50%;">
                                                            <td align="center" valign="top">
                                                                <table>
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            Transaction Date
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:TextBox ID="txtStartTxnDate" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                runat="server" Width="90px" CssClass="txtLargeTextBox" placeholder="From"></asp:TextBox>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="txtEndTxnDate" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                runat="server" Width="90px" CssClass="txtLargeTextBox" placeholder="To"></asp:TextBox>
                                                                            <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                * </font>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr style="width: 100%; width: 100%;">
                                                            <td align="center" valign="top">
                                                                <table>
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            Register Date
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:TextBox ID="txtStartRegisterDate" runat="server" Width="90px" CssClass="txtLargeTextBox"
                                                                                AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);" placeholder="From"></asp:TextBox>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="txtEndRegisterDate" runat="server" Width="90px" CssClass="txtLargeTextBox"
                                                                                AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);" placeholder="To"></asp:TextBox>
                                                                            <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                * </font>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr style="width: 100%; width: 100%;">
                                                            <td align="center">
                                                                <table>
                                                                    <tr>
                                                                        <td id="tdPan" runat="server">
                                                                            Card Holder Number
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:TextBox ID="txtCHN" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                CssClass="txtLargeTextBox" Width="200px" MaxLength="19"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr style="height: 10%; width: 100%; width: 100%;">
                                                            <td align="left" valign="top">
                                                                <table>
                                                                    <tr>
                                                                        <td id="td7" runat="server">
                                                                            Amount Source
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:TextBox ID="txtAmtSrc" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                CssClass="txtLargeTextBox" Width="200px" MaxLength="19"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr style="height: 10%; width: 100%; width: 100%;">
                                                            <td align="left" valign="top">
                                                                <table>
                                                                    <tr>
                                                                        <td id="td1" runat="server">
                                                                            Terminal ID
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:TextBox ID="txtTerminalID" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                CssClass="txtLargeTextBox" Width="200px" MaxLength="19"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>                                                        
                                                        <tr style="height: 10%; width: 100%; width: 100%;">
                                                            <td align="center">
                                                                <table>
                                                                    <tr>
                                                                        <td>
                                                                            Txn Type
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddltxntype" runat="server" CssClass="ddlDropDown" ToolTip="Dispute Status"
                                                                                AutoPostBack="true" OnSelectedIndexChanged="ddltxntype_SelectedIndexChanged">
                                                                                <asp:ListItem Value="0">All</asp:ListItem>
                                                                                <asp:ListItem Value="1">ONUS</asp:ListItem>
                                                                                <asp:ListItem Value="2">OFFUS</asp:ListItem>
                                                                                <asp:ListItem Value="3">R.ONUS</asp:ListItem>
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                    </tr>
                                                                   
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr style="height: 10%; width: 100%; width: 100%;">
                                                            <td align="center">
                                                                <table>
                                                                    <tr>
                                                                        <td>
                                                                            Dispute Status
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlDisputeStatus" runat="server" CssClass="ddlDropDown" ToolTip="Dispute Status"
                                                                                AutoPostBack="true" OnSelectedIndexChanged="ddlDisputeStatus_SelectedIndexChanged">
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr style="height: 10%; width: 100%; width: 100%;">
                                                            <td align="center">
                                                                <table>
                                                                    <tr>
                                                                        <td>
                                                                            Dispute Txn Type
                                                                        </td>
                                                                    </tr>                                                                    
                                                                    <tr>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddldisputeregtype" runat="server" CssClass="ddlDropDown" ToolTip="Dispute Reg Type"
                                                                                AutoPostBack="true" >
                                                                                <asp:ListItem Value="0">All</asp:ListItem>
                                                                                <asp:ListItem Value="1">ENS File</asp:ListItem>
                                                                                <asp:ListItem Value="2">Branch</asp:ListItem>                                                                               
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr style="height: 10%; width: 100%; width: 100%;">
                                                            <td align="center">
                                                                <table>
                                                                    <tr>
                                                                        <td>
                                                                           BRANCH Type
                                                                        </td>
                                                                    </tr>                                                                    
                                                                    <tr>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlbranchtype" runat="server" CssClass="ddlDropDown" ToolTip="Dispute Reg Type"
                                                                                AutoPostBack="true" >
                                                                                <asp:ListItem Value="0">All</asp:ListItem>
                                                                                <asp:ListItem Value="1">OUR_BRANCH_REG_TXN</asp:ListItem>
                                                                                <asp:ListItem Value="2">OTHER_BRANCH_REG_TXN</asp:ListItem>                                                                               
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr style="height: 10%; width: 100%; width: 100%;">
                                                            <td align="center">
                                                                <table>
                                                                    <tr>
                                                                        <td>
                                                                            Bank Name
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlbankname" runat="server" CssClass="ddlDropDown" ToolTip="Bank Name"
                                                                               >
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <table>
                                                                    <tr style="width: 100%;">
                                                                        <td>
                                                                            <asp:Button ID="btnFilter" runat="Server" Text="Filter" OnClick="btnFilter_Click"
                                                                                CssClass="bluebtn" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                                            </asp:Button>
                                                                            <asp:Button ID="btnReset" runat="Server" Text="Clear" CssClass="redbtn" BackColor="Transparent"
                                                                                BorderStyle="None" BorderColor="Transparent" OnClick="btnReset_Click"></asp:Button>
                                                                                <asp:Button ID="Btnexport"  Visible="true"  runat="Server" OnClick="Btnexport_Click" Text="Export" CssClass="bluebtn"
                                                                            BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </div>
                                                <center>
                                                </center>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </td>
                    <td style="height: 100%; width: 100%; padding-bottom: 0%;">
                        <table class="ContainerWrapper" border="0px solid #000001;" cellpadding="2" cellspacing="0"
                            width="100%" style="height: 666px;">
                            <tr class="ContainerHeader">
                                <td align="center">
                                    Transaction Details
                                </td>
                            </tr>
                            <tr class="ContainerHeader">
                                <td align="center">
                                    <asp:Label ID="Lblsearch" CssClass="search" Font-Bold="true" Font-Size="Medium" ForeColor="Brown"
                                        Text="Search" runat="server"></asp:Label>
                                    <asp:TextBox ID="txtSearch" runat="server" CssClass="search" onkeyup="Search_Gridview(this)"></asp:TextBox><br />
                                </td>
                            </tr>
                            <tr>
                                <td class="ContainerMargin">
                                    <table class="Container" cellpadding="0" cellspacing="4" width="100%" height="100%"
                                        border="2">
                                        <tr>
                                            <td align="center" style="height: 220px;" valign="top">
                                                <div id="divTxnRootGrid" runat="server" style="overflow: auto; position: relative;
                                                    width: 650px; height: 200px; text-align: left; border: 1px solid #2F90AF;">
                                                    <asp:GridView ID="gvTxn" runat="server" AutoGenerateColumns="true" CssClass="mGrid"
                                                        CellPadding="4" ShowHeaderWhenEmpty="true" GridLines="Vertical" EmptyDataText="No records Found"
                                                        OnRowDataBound="gvTxn_RowDataBound" AllowPaging="false" OnPageIndexChanging="gvTxn_OnPageIndexChanging">
                                                        <HeaderStyle Wrap="false" />
                                                        <Columns>
                                                            <asp:TemplateField>
                                                                <ItemTemplate>
                                                                    <asp:RadioButton ID="rbView" ToolTip="View Transaction Details" runat="server" AutoPostBack="true"
                                                                        OnCheckedChanged="rbView_OnCheckChanged" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                        </Columns>
                                                        <RowStyle CssClass="td" Wrap="true" />
                                                        <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" HorizontalAlign="left" VerticalAlign="Top" />
                                                    </asp:GridView>
                                                </div>
                                                <div style="background-color: #2F90AF; width: 650px;" runat="server" id="divTxnGridFooter">
                                                    <table style="width: 100%;" border="4">
                                                        <tr>
                                                            <td align="left" style="width: 60%;">
                                                                <asp:Repeater ID="rptPager" runat="server">
                                                                    <ItemTemplate>
                                                                        <asp:LinkButton ID="lnkPage" Style="background-color: white; padding: 2px 5px 2px 5px;"
                                                                            runat="server" Text='<%#Eval("Text") %>' CommandArgument='<%# Eval("Value") %>'
                                                                            Enabled='<%# Eval("Enabled") %>' OnClick="Page_Changed"></asp:LinkButton>
                                                                    </ItemTemplate>
                                                                </asp:Repeater>
                                                            </td>
                                                            <td align="right" style="width: 20%;">
                                                                <span style="color: white;">Total Count :</span>
                                                                <asp:Label Text="" ID="lblcount" runat="server" ForeColor="White"></asp:Label>
                                                            </td>
                                                            <td align="right" style="width: 30%;">
                                                                <span style="color: white;">Page Size :</span>
                                                                <asp:DropDownList ID="ddlPageSize" runat="server" AutoPostBack="true" OnSelectedIndexChanged="PageSize_Changed">
                                                                    <asp:ListItem Text="50" Value="50" />
                                                                    <asp:ListItem Text="100" Value="100" />
                                                                    <asp:ListItem Text="150" Value="150" />
                                                                    <asp:ListItem Text="200" Value="200" />
                                                                    <asp:ListItem Text="250" Value="250" />
                                                                    <asp:ListItem Text="300" Value="300" />
                                                                    <asp:ListItem Text="350" Value="350" />
                                                                    <asp:ListItem Text="400" Value="400" />
                                                                    <asp:ListItem Text="450" Value="450" />
                                                                    <asp:ListItem Text="500" Value="500" />
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </div>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="center" valign="top">
                                                <div id="divTxnChildGrid" runat="server" style="overflow: auto; width: 650px; position: relative;
                                                    height: 110px; text-align: left; border: 1px solid #2F90AF;">
                                                    <asp:GridView ID="gvChildTxn" ShowHeaderWhenEmpty="true" EmptyDataText="No records Found"
                                                        runat="server" AutoGenerateColumns="true" OnRowDataBound="gvChildTxn_RowDataBound"
                                                        CellPadding="4" CssClass="mGrid" GridLines="Vertical" AllowPaging="true">
                                                        <HeaderStyle Wrap="false" />
                                                        <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                        <RowStyle CssClass="td" Wrap="true" />
                                                        <EmptyDataRowStyle CssClass="EmptyGrid" HorizontalAlign="Left" Wrap="false" />
                                                    </asp:GridView>
                                                </div>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="4">
                                                <asp:Label ID="lblReason"  Visible="false" runat="server" Text="Reason Code" CssClass="lbl"></asp:Label>
                                                <asp:DropDownList ID="ddlReason"  Visible="false" runat="server" CssClass="ddlDropDown"
                                                    AutoPostBack="True" OnSelectedIndexChanged="ddlReason_SelectedIndexChanged">
                                                </asp:DropDownList>
                                                <asp:Label ID="EnterRemarks"   runat="server" Visible="false" CssClass="lbl" Text="Enter Details"></asp:Label>
                                                <asp:TextBox ID="txtRemark"   runat="server" Visible="false" ToolTip="Remarks" CssClass="txtLargeTextBox"
                                                    AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"></asp:TextBox>
                                                 
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="4">
                                                
                                                <asp:Label ID="Lblftrefnum"  Visible="false" runat="server"  CssClass="lbl" Text="Enter FT REFERENCE"></asp:Label>
                                                <asp:TextBox ID="txtftrefnum"  Visible="false" runat="server"  ToolTip="Remarks" CssClass="txtLargeTextBox"
                                                    AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"></asp:TextBox>
                                                <asp:Button ID="btnupdate"  Visible="false" TabIndex="20"  runat="server" Text="Update" CssClass="bluebtn135"
                                                        BackColor="Transparent" OnClick="btnupdate_Click" BorderColor="Transparent"
                                                        BorderStyle="None"></asp:Button>
                                            </td>
                                        </tr>
                                        <tr >
                                            <td align="center" valign="top">
                                                <div id="div2" runat="server" style="overflow: auto; width: 650px; position: relative;
                                                    height: 80px; text-align: left; border: 1px solid #2F90AF;">
                                                    <asp:GridView ID="gvTxnDisputeDownload" ShowHeaderWhenEmpty="true" EmptyDataText="No records Found"
                                                        runat="server" AutoGenerateColumns="true" OnRowDataBound="gvChildTxn_RowDataBound"
                                                        CellPadding="4" CssClass="mGrid" GridLines="Vertical" AllowPaging="true" Width="650px">
                                                        <HeaderStyle Wrap="false" />
                                                        <Columns>
                                                            <%--   <asp:BoundField DataField="TXN_UNIQUE_ID" HeaderText="TXN_UNIQUE_ID" />
                                                            <asp:BoundField DataField="FileName" HeaderText="FileName" />--%>
                                                            <asp:TemplateField HeaderText="FilePath">
                                                                <ItemTemplate>
                                                                    <asp:LinkButton ID="lnkDownload" runat="server" Text="Download" OnClick="lnkDownload_Click">
                                                                    </asp:LinkButton>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                        </Columns>
                                                        <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                        <RowStyle CssClass="td" Wrap="true" />
                                                        <EmptyDataRowStyle CssClass="EmptyGrid" HorizontalAlign="Left" Wrap="false" />
                                                    </asp:GridView>
                                                </div>
                                            </td>
                                        </tr>
                                        <tr style="text-align: center;">
                                            <td>
                                                <div>
                                                    <asp:Button ID="btnAuthorize" TabIndex="20" Visible="false" runat="server" Text="Authorize" CssClass="bluebtn135"
                                                        BackColor="Transparent" OnClick="btnAuthorize_Click" BorderColor="Transparent"
                                                        BorderStyle="None"></asp:Button>
                                                    <asp:Button ID="btnReject"  Visible="false" TabIndex="22" runat="server" Text="Return"
                                                        CssClass="redbtn" OnClick="btnReject_Click" BackColor="Transparent" BorderColor="Transparent"
                                                        BorderStyle="None"></asp:Button>
                                                </div>
                                            </td>
                                        </tr>
                                        <tr style="text-align: center;">
                                            <td>
                                                <div>
                                                    <asp:Button ID="Button1" Visible="false" TabIndex="20" runat="server" Text="Authorize XML"
                                                        CssClass="bluebtn135" BackColor="Transparent"
                                                        BorderColor="Transparent" BorderStyle="None"></asp:Button>                                                  
                                                </div>
                                            </td>
                                        </tr>
                                        <tr style="visibility: hidden">
                                            <td align="center">
                                                <div id="divTxnStatusGrid" runat="server" style="overflow: auto; position: relative;
                                                    height: 110px; text-align: left; border: 1px solid #2F90AF; width: 650px;">
                                                    <asp:GridView ID="gvTxnDisputeStatus" runat="server" ShowHeaderWhenEmpty="true" EmptyDataText="No records Found"
                                                        AutoGenerateColumns="true" CellPadding="4" CssClass="mGrid" GridLines="Vertical">
                                                        <HeaderStyle Wrap="false" />
                                                        <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                        <RowStyle CssClass="td" Wrap="true" />
                                                        <EmptyDataRowStyle CssClass="EmptyGrid" HorizontalAlign="Left" Wrap="false" />
                                                    </asp:GridView>
                                                </div>
                                            </td>
                                        </tr>
                                        <tr style="visibility: hidden; display: none;">
                                            <td align="center">
                                                <div id="div1" runat="server" style="overflow: auto; position: relative; height: 110px;
                                                    text-align: left; border: 1px solid #2F90AF; width: 990px;">
                                                    <fieldset id="fsTxnStatus" runat="server" style="height: 60px; border: 1px solid #2F90AF;">
                                                        <legend style="width: 980px;"><span style="font-size: 20px; color: #2F90AF; font-family: Verdana">
                                                            <b></b></span></legend><span id="spanTxnStatus" runat="server"></span>
                                                    </fieldset>
                                                    <table>
                                                        <tr>
                                                            <td>
                                                                <asp:DropDownList ID="ddlRemarks" runat="server" CssClass="ddlTxnStatus">
                                                                </asp:DropDownList>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtRemarks" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    Enabled="false" Width="770px" runat="server" ToolTip="Remarks" TextMode="SingleLine"
                                                                    Height="20px"></asp:TextBox>
                                                            </td>
                                                            
                                                        </tr>
                                                    </table>
                                                    <br />
                                                </div>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="center">
                                                <asp:Button ID="btnMatchTxn" runat="Server" BackColor="Transparent" BorderColor="Transparent"
                                                    BorderStyle="None" CssClass="bluebtn135" Text="Manual Reconciliation" Visible="false"
                                                    OnClick="btnMatchTxn_Click" />
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
        <Triggers>
        <asp:PostBackTrigger ControlID="Btnexport" />
            <asp:PostBackTrigger ControlID="gvTxnDisputeDownload" />
        </Triggers>
    </asp:UpdatePanel>
    <asp:HiddenField ID="UserMode" runat="server" />
</asp:Content>
