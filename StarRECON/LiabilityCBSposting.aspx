<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="LiabilityCBSposting.aspx.cs"
    Inherits="StarRECON.LiabilityCBSposting" MasterPageFile="~/MasterPage.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" language="javascript">       
     function pageLoad() {
            $(".txtDisputeRegDatePick").datepicker();
            $("#<%= txtStartTxnDate.ClientID %>").unbind();
            $("#<%= txtStartTxnDate.ClientID %>").datepicker({
                defaultDate: "+1w",
                changeMonth: true,
                numberOfMonths: 1,
                format: "dd/mm/yy",
               
            });
            $("#<%= txtStartTxnDate.ClientID %>").keypress(function (event) { event.preventDefault(); });

            $("#<%= txtValudate2.ClientID %>").unbind();
            $("#<%= txtValudate2.ClientID %>").datepicker({
                defaultDate: "+1w",
                changeMonth: true,
                numberOfMonths: 1,
                format: "dd/mm/yy",
               
            });
            $("#<%= txtValudate2.ClientID %>").keypress(function (event) { event.preventDefault(); });


            $("#<%= txtTxnDate.ClientID %>").unbind();
            $("#<%= txtTxnDate.ClientID %>").datepicker({
                defaultDate: "+1w",
                changeMonth: true,
                numberOfMonths: 1,
                format: "dd/mm/yy",
               
            });
            $("#<%= txtTxnDate.ClientID %>").keypress(function (event) { event.preventDefault(); });


            $("#<%= txtTxnDate2.ClientID %>").unbind();
            $("#<%= txtTxnDate2.ClientID %>").datepicker({
                defaultDate: "+1w",
                changeMonth: true,
                numberOfMonths: 1,
                format: "dd/mm/yy",
               
            });
            $("#<%= txtTxnDate2.ClientID %>").keypress(function (event) { event.preventDefault(); });
           
        }



    </script>
    <script type="text/javascript" language="javascript">
        function SelectAll1(headerCheckbox) {
            // Get the GridView control
            var gridView = document.getElementById('<%= GridSearch.ClientID %>');

            // Get all the checkboxes in the GridView
            var checkboxes = gridView.getElementsByTagName('input');

            // Loop through all the checkboxes
            for (var i = 0; i < checkboxes.length; i++) {
                // Check if the checkbox is a row checkbox (chkRow1)
                if (checkboxes[i].type === 'checkbox' && checkboxes[i].id.indexOf('chkRow1') !== -1) {
                    // Set the checked state of the row checkbox to match the header checkbox
                    checkboxes[i].checked = headerCheckbox.checked;
                }
            }
        }
        function SelectAll2(headerCheckbox) {
            // Get the second GridView control
            var gridViewFileGenn = document.getElementById('<%= GridViewFileGenn.ClientID %>');

            // Get all the checkboxes in the second GridView
            var checkboxes = gridViewFileGenn.getElementsByTagName('input');

            // Loop through all the checkboxes
            for (var i = 0; i < checkboxes.length; i++) {
                // Check if the checkbox is a row checkbox (chkRow2)
                if (checkboxes[i].type === 'checkbox' && checkboxes[i].id.indexOf('chkRow1') !== -1) {
                    // Set the checked state of the row checkbox to match the header checkbox
                    checkboxes[i].checked = headerCheckbox.checked;
                }
            }
        }
    </script>
    <script type="text/javascript" language="javascript">
        function filterGrid() {
            var searchText = $("#<%= txtSearch.ClientID %>").val().toLowerCase(); // Get search text
            $("#<%= GridSearch.ClientID %> tr").each(function () { // Loop through all rows
                var row = $(this);
                var match = false;
                row.find("td").each(function () { // Loop through all cells in the row
                    var cellText = $(this).text().toLowerCase();
                    if (cellText.indexOf(searchText) !== -1) { // Check if cell text matches search text
                        match = true;
                        return false; // Exit the inner loop if a match is found
                    }
                });
                if (match || row.find("th").length > 0) { // Show the row if it matches or if it's the header
                    row.show();
                } else {
                    row.hide(); // Hide the row if it doesn't match
                }
            });
        }

        function filterGrid2() {
            var searchText = $("#<%= txtSearchBox2.ClientID %>").val().toLowerCase(); // Get search text
            $("#<%= GridViewFileGenn.ClientID %> tr").each(function () { // Loop through all rows
                var row = $(this);
                var match = false;
                row.find("td").each(function () { // Loop through all cells in the row
                    var cellText = $(this).text().toLowerCase();
                    if (cellText.indexOf(searchText) !== -1) { // Check if cell text matches search text
                        match = true;
                        return false; // Exit the inner loop if a match is found
                    }
                });
                if (match || row.find("th").length > 0) { // Show the row if it matches or if it's the header
                    row.show();
                } else {
                    row.hide(); // Hide the row if it doesn't match
                }
            });
        }
    </script>
    <style type="text/css">
        .lblposting
        {
            width: 50px;
            font-size: 11px;
            font-family: Verdana;
        }
    </style>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" ChildrenAsTriggers="True">
        <ContentTemplate>
            <table border="0" cellpadding="0" cellspacing="0" align="center" width="100%">
                <tr>
                    <td align="center">
                        <asp:Label ID="lblMsg" Visible="false" runat="server" Text="alert" CssClass="lbl"
                            Height="30px" Width="861px" Font-Bold="True" Font-Size="13pt" ForeColor="Green"></asp:Label>
                    </td>
                </tr>
            </table>
            <div style="left: 5px; overflow: auto; position: relative;" id="divMain">
                <table style="height: 100%; width: 100%;">
                    <tr>
                        <td style="width: 100%;" align="center">
                            <div style="width: 100%; height: 100%;">
                                <ajaxToolkit:TabContainer ID="ajaxTabContainer" runat="server" CssClass="fancy fancy-blue">
                                    <ajaxToolkit:TabPanel ID="AjaxTabPanelTerMake" runat="server">
                                        <HeaderTemplate>
                                            CBS Posting
                                        </HeaderTemplate>
                                        <ContentTemplate>
                                            <asp:Panel ID="PnlPosting" Height="100%" runat="server">
                                                <%--///----------asik--------%>
                                                <table style="height: 100%; width: 100%;">
                                                    <tr>
                                                        <td style="height: 100%; width: 21%;">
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
                                                                                    <div style="height: 595px; width: 100%;">
                                                                                        <table style="height: 100%; width: 100%;" id="tblFilter" runat="server">
                                                                                            <tr style="height: 10%; width: 100%; width: 100%;">
                                                                                                <td align="center" valign="top" style="text">
                                                                                                    <table>
                                                                                                        <tr>
                                                                                                            <td style="font-size: 12px;">
                                                                                                                Product Name
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                        <tr>
                                                                                                            <td>
                                                                                                                <asp:DropDownList ID="ddlProductName" runat="server" AutoPostBack="true" CssClass="ddlDropDown"
                                                                                                                    OnSelectedIndexChanged="ddlProductName_SelectedIndexChanged" ToolTip="PRODUCT NAME">
                                                                                                                    <asp:ListItem Value="--Select--" Text="--Select--"> </asp:ListItem>
                                                                                                                    <asp:ListItem Value="N_NEFT" Text="N_NEFT"></asp:ListItem>
                                                                                                                    <asp:ListItem Value="RTGS" Text="RTGS"></asp:ListItem>
                                                                                                                </asp:DropDownList>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                    </table>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr style="height: 10%; width: 100%; width: 100%;">
                                                                                                <td align="center">
                                                                                                    <table>
                                                                                                        <tr id="Tr2" runat="server">
                                                                                                            <td style="font-size: 12px;">
                                                                                                                Debit GL
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                        <tr>
                                                                                                            <td>
                                                                                                                <asp:DropDownList ID="ddlDebitGL" runat="server" CssClass="ddlDropDown" ToolTip="Debit GL"
                                                                                                                    AutoPostBack="true">
                                                                                                                    <asp:ListItem Value="--Select--" Text="--Select--"> </asp:ListItem>
                                                                                                                </asp:DropDownList>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                    </table>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr style="height: 10%; width: 100%;">
                                                                                                <td align="center" valign="top">
                                                                                                    <table>
                                                                                                        <tr>
                                                                                                            <td colspan="2" style="font-size: 12px;">
                                                                                                                Value Date
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                        <tr>
                                                                                                            <td>
                                                                                                                <asp:TextBox ID="txtStartTxnDate" AutoCompleteType="Disabled" runat="server" Width="200px"
                                                                                                                    CssClass="txtLargeTextBox" placeholder="From"></asp:TextBox>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                    </table>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr style="height: 10%; width: 100%;">
                                                                                                <td align="center" valign="top">
                                                                                                    <table>
                                                                                                        <tr>
                                                                                                            <td colspan="2" style="font-size: 12px;">
                                                                                                                TXN Date
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                        <tr>
                                                                                                            <td>
                                                                                                                <asp:TextBox ID="txtTxnDate" AutoCompleteType="Disabled" runat="server" Width="200px"
                                                                                                                    CssClass="txtLargeTextBox" placeholder="From"></asp:TextBox>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                    </table>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr style="height: 10%; width: 100%; width: 100%;">
                                                                                                <td align="center">
                                                                                                    <table>
                                                                                                        <tr id="lblsearchd" runat="server">
                                                                                                            <td style="font-size: 12px;">
                                                                                                                ACQ/ISS
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                        <tr>
                                                                                                            <td>
                                                                                                                <asp:DropDownList ID="ddlIssAcq" runat="server" CssClass="ddlDropDown" ToolTip="Manual Recon Type"
                                                                                                                    AutoPostBack="true">
                                                                                                                    <asp:ListItem Value="--Select--" Text="--Select--"> </asp:ListItem>
                                                                                                                    <asp:ListItem Value="1" Text="A"></asp:ListItem>
                                                                                                                    <asp:ListItem Value="2" Text="I"></asp:ListItem>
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
                                                                                                            <td style="font-size: 12px;">
                                                                                                                Device Type
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                        <tr>
                                                                                                            <td>
                                                                                                                <asp:TextBox ID="txtDeviceType" AutoCompleteType="Disabled" runat="server" Width="200px"
                                                                                                                    CssClass="txtLargeTextBox" placeholder=""></asp:TextBox>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                    </table>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr style="height: 10%; width: 100%; width: 100%;">
                                                                                                <td align="center">
                                                                                                    <table>
                                                                                                        <tr>
                                                                                                            <td style="font-size: 12px;">
                                                                                                                Reference Number
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                        <tr>
                                                                                                            <td>
                                                                                                                <asp:TextBox ID="txtRefNUm" AutoCompleteType="Disabled" runat="server" Width="200px"
                                                                                                                    CssClass="txtLargeTextBox" placeholder=""></asp:TextBox>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                    </table>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr style="height: 10%; width: 100%; width: 100%;">
                                                                                                <td align="center">
                                                                                                    <table>
                                                                                                        <tr>
                                                                                                            <td style="font-size: 12px;">
                                                                                                                Account No
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                        <tr>
                                                                                                            <td>
                                                                                                                <asp:TextBox ID="txtAccNO" AutoCompleteType="Disabled" runat="server" Width="200px"
                                                                                                                    CssClass="txtLargeTextBox" placeholder=""></asp:TextBox>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                    </table>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr style="height: 10%; width: 100%; width: 100%;">
                                                                                                <td align="center">
                                                                                                    <table>
                                                                                                        <tr>
                                                                                                            <td style="font-size: 12px;">
                                                                                                                IFSC Code
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                        <tr>
                                                                                                            <td>
                                                                                                                <asp:TextBox ID="TxtIfscCode" AutoCompleteType="Disabled" runat="server" Width="200px"
                                                                                                                    CssClass="txtLargeTextBox" placeholder=""></asp:TextBox>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                    </table>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr align="center">
                                                                                                <td>
                                                                                                    <table>
                                                                                                        <tr style="width: 100%;">
                                                                                                            <td>
                                                                                                                <asp:Button ID="btnFilterSearch" runat="Server" Text="Filter" CssClass="bluebtn"
                                                                                                                    OnClick="btnSearch_Click" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                                                                                </asp:Button>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                    </table>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr style="height: 10%; width: 100%; width: 100%;">
                                                                                                <td align="center">
                                                                                                    <table>
                                                                                                    </table>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr style="height: 10%; width: 100%; width: 100%; visibility: hidden">
                                                                                                <td align="center" valign="top">
                                                                                                    <table>
                                                                                                        <tr>
                                                                                                            <td>
                                                                                                                Filter Number
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                        <tr style="visibility: hidden">
                                                                                                            <td>
                                                                                                                <div style="overflow: auto; width: 200px; border: solid 1px  #2F90AF; height: px;
                                                                                                                    align: center;">
                                                                                                                    <asp:GridView ID="gvFilterNos" runat="server" AutoGenerateColumns="False" CellPadding="4"
                                                                                                                        CssClass="mGrid" GridLines="Vertical" Width="165px">
                                                                                                                        <Columns>
                                                                                                                            <asp:BoundField DataField="FIELD_NAME" HeaderText="Field" />
                                                                                                                            <asp:TemplateField HeaderText="Value">
                                                                                                                                <ItemTemplate>
                                                                                                                                    <asp:TextBox ID="txtFieldValue" AutoCompleteType="Disabled" runat="server" CssClass="txtLargeTextBox"
                                                                                                                                        MaxLength="20" Width="105px"></asp:TextBox>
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
                                                                                            <tr style="height: 10%; width: 100%; width: 100%; visibility: hidden">
                                                                                                <td align="center">
                                                                                                    <table>
                                                                                                        <tr>
                                                                                                            <td>
                                                                                                                <div style="overflow: auto; width: 200px; border: solid 1px  #2F90AF; align: center;">
                                                                                                                    <asp:GridView ID="gvTxnPresentAbsent" runat="server" AutoGenerateColumns="False"
                                                                                                                        CellPadding="4" CssClass="tablesorter" GridLines="Vertical" Width="165px" Visible="false">
                                                                                                                        <%--OnRowDataBound="gvTxnPresentAbsent_RowDataBound"--%>
                                                                                                                        <Columns>
                                                                                                                            <asp:BoundField DataField="ENTITY_ID" HeaderText="EntityId" />
                                                                                                                            <asp:BoundField DataField="ENTITY_NAME" HeaderText="Entity" />
                                                                                                                            <asp:TemplateField HeaderText="Status">
                                                                                                                                <ItemTemplate>
                                                                                                                                    <asp:DropDownList ID="ddlTxnPresentAbsent" runat="server" Width="140px" CssClass="ddlDropDown">
                                                                                                                                        <asp:ListItem Text="Select" Value="0"></asp:ListItem>
                                                                                                                                        <asp:ListItem Text="Present" Value="P"></asp:ListItem>
                                                                                                                                        <asp:ListItem Text="Absent" Value="A"></asp:ListItem>
                                                                                                                                    </asp:DropDownList>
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
                                                                                    </div>
                                                                                </td>
                                                                            </tr>
                                                                        </table>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </td>
                                                        <td style="height: 100%; width: 100%;">
                                                            <table class="ContainerWrapper" border="0px solid #000001;" cellpadding="2" cellspacing="0"
                                                                width="100%" height="100%">
                                                                <tr class="ContainerHeader">
                                                                    <td align="center">
                                                                        Transaction Details
                                                                    </td>
                                                                </tr>
                                                                <tr class="ContainerHeader">
                                                                    <td align="center">
                                                                        <div style="position: absolute; padding-left: 15px;">
                                                                            <asp:Label ID="lblStatement" Font-Bold="true" Font-Size="Medium" ForeColor="Brown"
                                                                                Text="STATEMENT DETAILS :" runat="server"></asp:Label>
                                                                        </div>
                                                                        <asp:Label ID="Lblsearch" CssClass="search" Font-Bold="true" Font-Size="Medium" ForeColor="Brown"
                                                                            Text="Search" runat="server"></asp:Label>
                                                                        <asp:TextBox ID="txtSearch" runat="server" AutoPostBack="false" onkeyup="filterGrid()"></asp:TextBox><br />
                                                                        <%--onkeyup="Search_Gridview(this)"--%>
                                                                        <%--onkeydown="return (event.keyCode!=13);"--%>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td class="ContainerMargin">
                                                                        <table class="Container" cellpadding="0" cellspacing="4" width="100%" height="100%"
                                                                            border="2" valign="top">
                                                                            <tr height="100px">
                                                                                <td align="center" valign="top">
                                                                                    <div id="divTxnRootGrid" runat="server" style="overflow: auto; position: relative;
                                                                                        width: 1005px; height: 100%; text-align: left; border: 1px solid #2F90AF;" class="scrollpane1">
                                                                                        <div id="BinGrid" style="overflow: auto; position: relative; width: 1000px; height: 537px;
                                                                                            text-align: left;">
                                                                                            <asp:GridView ID="GridSearch" runat="server" AutoGenerateColumns="false" CssClass="mGrid"
                                                                                                CellPadding="4" ShowHeaderWhenEmpty="true" GridLines="Vertical" AllowPaging="false"
                                                                                                Width="100%" Visible="true" EmptyDataText="No records Found">
                                                                                                <HeaderStyle Wrap="false" />
                                                                                                <Columns>
                                                                                                    <asp:TemplateField ItemStyle-Width="10px" HeaderStyle-Width="10px">
                                                                                                        <HeaderTemplate>
                                                                                                            <asp:CheckBox ID="chkSelectAll1" CssClass="chkHeader" OnClick="SelectAll1(this)"
                                                                                                                runat="server" />
                                                                                                        </HeaderTemplate>
                                                                                                        <ItemTemplate>
                                                                                                            <asp:CheckBox ID="chkRow1" CssClass="chkItem" runat="server" />
                                                                                                        </ItemTemplate>
                                                                                                    </asp:TemplateField>
                                                                                                    <asp:TemplateField HeaderText="TXN_UNIQUE_ID">
                                                                                                        <ItemTemplate>
                                                                                                            <asp:Label ID="lblTxnUniqueID" runat="server" Text='<%# Eval("TXN_UNIQUE_ID") %>' />
                                                                                                        </ItemTemplate>
                                                                                                    </asp:TemplateField>
                                                                                                    <asp:TemplateField HeaderText="VALUE DATE">
                                                                                                        <ItemTemplate>
                                                                                                            <asp:Label ID="lblValueDate" runat="server" Text='<%# Eval("VALUEDATE", "{0:dd-MMM-yy}") %>' />
                                                                                                        </ItemTemplate>
                                                                                                    </asp:TemplateField>
                                                                                                    <asp:TemplateField HeaderText="DEBIT CREDIT">
                                                                                                        <ItemTemplate>
                                                                                                            <asp:Label ID="lblDebitCredit" runat="server" Text='<%# Eval("DEBITCREDIT") %>' />
                                                                                                        </ItemTemplate>
                                                                                                    </asp:TemplateField>
                                                                                                    <asp:TemplateField HeaderText="TXN DATE">
                                                                                                        <ItemTemplate>
                                                                                                            <asp:Label ID="lblTxnDate" runat="server" Text='<%# Eval("TXN_DATE", "{0:dd-MMM-yy}") %>' />
                                                                                                        </ItemTemplate>
                                                                                                    </asp:TemplateField>
                                                                                                    <asp:TemplateField HeaderText="PRODUCT">
                                                                                                        <ItemTemplate>
                                                                                                            <asp:Label ID="lblProduct" runat="server" Text='<%# Eval("PRODUCT") %>' />
                                                                                                        </ItemTemplate>
                                                                                                    </asp:TemplateField>
                                                                                                    <asp:TemplateField HeaderText="UTR NUMBER">
                                                                                                        <ItemTemplate>
                                                                                                            <asp:Label ID="lblRefNum" runat="server" Text='<%# Eval("REFNUM") %>' />
                                                                                                        </ItemTemplate>
                                                                                                    </asp:TemplateField>
                                                                                                    <asp:TemplateField HeaderText="AMOUNT">
                                                                                                        <ItemTemplate>
                                                                                                            <asp:Label ID="lblAmountSource" runat="server" Text='<%# Eval("AMOUNT_SOURCE") %>' />
                                                                                                        </ItemTemplate>
                                                                                                    </asp:TemplateField>
                                                                                                    <asp:TemplateField HeaderText="ACCOUNT NO 1">
                                                                                                        <ItemTemplate>
                                                                                                            <asp:Label ID="lblAcNum1" runat="server" Text='<%# Eval("AC_NUM1") %>' />
                                                                                                        </ItemTemplate>
                                                                                                    </asp:TemplateField>
                                                                                                    <asp:TemplateField HeaderText="ACCOUNT NO 2">
                                                                                                        <ItemTemplate>
                                                                                                            <asp:Label ID="lblAcNum2" runat="server" Text='<%# Eval("AC_NUM2") %>' />
                                                                                                        </ItemTemplate>
                                                                                                    </asp:TemplateField>
                                                                                                </Columns>
                                                                                                <FooterStyle Font-Bold="True" ForeColor="Teal" BackColor="DarkGray"></FooterStyle>
                                                                                                <RowStyle CssClass="td" Wrap="true" />
                                                                                                <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" HorizontalAlign="left" VerticalAlign="Top" />
                                                                                            </asp:GridView>
                                                                                        </div>
                                                                                    </div>
                                                                                    <%-- <div id="div2" runat="server" style="overflow: auto; position: relative; width: 1005px;
                                                                                        height: 200px; text-align: left; border: 1px solid #2F90AF;" class="scrollpane1">
                                                                                        <asp:Button ID="Button3" runat="Server" Text="Manual Reconciliation" CssClass="bluebtn135"
                                                                                            BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                                                    </div>--%>
                                                                                </td>
                                                                            </tr>
                                                                    </td>
                                                                </tr>
                                                            </tbody>
                                                        </td>
                                                </table>
                                                <tr>
                                                    <td colspan="4" align="center">
                                                        <asp:Button ID="btnCbsPosting" runat="Server" Text="CBS Posting" CssClass="bluebtn135"
                                                            OnClick="btnCbsPosting_Click" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                        </asp:Button>
                                                        <asp:Button ID="btnDe_Authorize" runat="Server" Text="De Authorize" Visible="false"
                                                            CssClass="redbtnbig" BackColor="Transparent" OnClick="btnDe_Authorize_Click"
                                                            BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                        <%-- OnClick="btnManualRecon_Click" OnClientClick="return ManualBRRecon()"--%>
                                                    </td>
                                                    <td colspan="4" align="center">
                                                    </td>
                                                </tr>
                                                </td> </tr> </table> </td> </tr> </table> </td> </tr> </table>
                                                <asp:HiddenField ID="hdnStmtUnique" runat="server" Value=""></asp:HiddenField>
                                                <asp:HiddenField ID="hdnLedgerUnique" runat="server" Value=""></asp:HiddenField>
                                                <asp:HiddenField ID="hdnStmt_entity" runat="server" Value=""></asp:HiddenField>
                                                <asp:HiddenField ID="hdnLedger_entity" runat="server" Value=""></asp:HiddenField>
                                                <asp:HiddenField ID="hdnStmtAmount" runat="server" Value=""></asp:HiddenField>
                                                <asp:HiddenField ID="hdnLedgerAmount" runat="server" Value=""></asp:HiddenField>
                                                <asp:HiddenField ID="hdnStmtCount" runat="server" Value=""></asp:HiddenField>
                                                <asp:HiddenField ID="hdnLegerCount" runat="server" Value=""></asp:HiddenField>
                                                <asp:HiddenField ID="hdnAmtDiffer" runat="server" Value=""></asp:HiddenField>
                                                <asp:HiddenField ID="hdngvtcrdb" runat="server" Value=""></asp:HiddenField>
                                                <asp:HiddenField ID="hdngv1crdr" runat="server" Value=""></asp:HiddenField>
                                                <asp:HiddenField ID="hdngvtidfr" runat="server" Value=""></asp:HiddenField>
                                                <asp:HiddenField ID="hdngv1idfr" runat="server" Value=""></asp:HiddenField>
                                                <asp:HiddenField ID="hdngvtremark" runat="server" Value=""></asp:HiddenField>
                                                <asp:HiddenField ID="hdngv1remark" runat="server" Value=""></asp:HiddenField>
                                                <asp:HiddenField ID="hdnbrtxnnature" runat="server" Value=""></asp:HiddenField>
                                                <asp:HiddenField ID="hdnbkstaccno" runat="server" Value=""></asp:HiddenField>
                                                <asp:HiddenField ID="hdnglenaccno" runat="server" Value=""></asp:HiddenField>
                                                <%--////raja--%>
                                            </asp:Panel>
                                        </ContentTemplate>
                                    </ajaxToolkit:TabPanel>
                                    <%--INSURANCE--%>
                                    <ajaxToolkit:TabPanel ID="AjaxTerminalConfig" runat="server">
                                        <HeaderTemplate>
                                            File Generation
                                        </HeaderTemplate>
                                        <ContentTemplate>
                                            <asp:Panel ID="lblposting" Height="100%" runat="server">
                                                <%--///----------asik--------%>
                                                <table style="height: 100%; width: 100%;">
                                                    <tr>
                                                        <td style="height: 100%; width: 21%;">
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
                                                                                    <div style="height: 595px; width: 100%;">
                                                                                        <table style="height: 100%; width: 100%;" id="Table1" runat="server">
                                                                                            <tr style="height: 10%; width: 100%; width: 100%;">
                                                                                                <td align="center" valign="top" style="text">
                                                                                                    <table>
                                                                                                        <tr>
                                                                                                            <td style="font-size: 12px;">
                                                                                                                Product Name
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                        <tr>
                                                                                                            <td>
                                                                                                                <asp:DropDownList ID="ddlProname2" runat="server" AutoPostBack="true" CssClass="ddlDropDown"
                                                                                                                    OnSelectedIndexChanged="ddlProductName_Checker_SelectedIndexChanged" ToolTip="PRODUCT NAME">
                                                                                                                    <asp:ListItem Value="--Select--" Text="--Select--"> </asp:ListItem>
                                                                                                                    <asp:ListItem Value="N_NEFT" Text="N_NEFT"></asp:ListItem>
                                                                                                                    <asp:ListItem Value="RTGS" Text="RTGS"></asp:ListItem>
                                                                                                                </asp:DropDownList>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                    </table>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr style="height: 10%; width: 100%; width: 100%;">
                                                                                                <td align="center">
                                                                                                    <table>
                                                                                                        <tr id="Tr1" runat="server">
                                                                                                            <td style="font-size: 12px;">
                                                                                                                Debit GL
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                        <tr>
                                                                                                            <td>
                                                                                                                <asp:DropDownList ID="ddlDebitGl2" runat="server" CssClass="ddlDropDown" ToolTip="Debit GL"
                                                                                                                    AutoPostBack="true">
                                                                                                                    <asp:ListItem Value="--Select--" Text="--Select--"> </asp:ListItem>
                                                                                                                </asp:DropDownList>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                    </table>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr style="height: 10%; width: 100%;">
                                                                                                <td align="center" valign="top">
                                                                                                    <table>
                                                                                                        <tr>
                                                                                                            <td colspan="2" style="font-size: 12px;">
                                                                                                                Value Date
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                        <tr>
                                                                                                            <td>
                                                                                                                <asp:TextBox ID="txtValudate2" AutoCompleteType="Disabled" runat="server" Width="200px"
                                                                                                                    CssClass="txtLargeTextBox" placeholder="From"></asp:TextBox>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                    </table>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr style="height: 10%; width: 100%;">
                                                                                                <td align="center" valign="top">
                                                                                                    <table>
                                                                                                        <tr>
                                                                                                            <td colspan="2" style="font-size: 12px;">
                                                                                                                TXN Date
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                        <tr>
                                                                                                            <td>
                                                                                                                <asp:TextBox ID="txtTxnDate2" AutoCompleteType="Disabled" runat="server" Width="200px"
                                                                                                                    CssClass="txtLargeTextBox" placeholder="From"></asp:TextBox>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                    </table>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr style="height: 10%; width: 100%; width: 100%;">
                                                                                                <td align="center">
                                                                                                    <table>
                                                                                                        <tr id="Tr3" runat="server">
                                                                                                            <td style="font-size: 12px;">
                                                                                                                ACQ/ISS
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                        <tr>
                                                                                                            <td>
                                                                                                                <asp:DropDownList ID="ddlAcIs2" runat="server" CssClass="ddlDropDown" ToolTip="Manual Recon Type"
                                                                                                                    AutoPostBack="true">
                                                                                                                    <asp:ListItem Value="--Select--" Text="--Select--"> </asp:ListItem>
                                                                                                                    <asp:ListItem Value="1" Text="A"></asp:ListItem>
                                                                                                                    <asp:ListItem Value="2" Text="I"></asp:ListItem>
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
                                                                                                            <td style="font-size: 12px;">
                                                                                                                Device Type
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                        <tr>
                                                                                                            <td>
                                                                                                                <asp:TextBox ID="txtDevice2" AutoCompleteType="Disabled" runat="server" Width="200px"
                                                                                                                    CssClass="txtLargeTextBox" placeholder=""></asp:TextBox>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                    </table>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr style="height: 10%; width: 100%; width: 100%;">
                                                                                                <td align="center">
                                                                                                    <table>
                                                                                                        <tr>
                                                                                                            <td style="font-size: 12px;">
                                                                                                                Reference Number
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                        <tr>
                                                                                                            <td>
                                                                                                                <asp:TextBox ID="txtRef2" AutoCompleteType="Disabled" runat="server" Width="200px"
                                                                                                                    CssClass="txtLargeTextBox" placeholder=""></asp:TextBox>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                    </table>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr style="height: 10%; width: 100%; width: 100%;">
                                                                                                <td align="center">
                                                                                                    <table>
                                                                                                        <tr>
                                                                                                            <td style="font-size: 12px;">
                                                                                                                Account No
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                        <tr>
                                                                                                            <td>
                                                                                                                <asp:TextBox ID="txtAcNo2" AutoCompleteType="Disabled" runat="server" Width="200px"
                                                                                                                    CssClass="txtLargeTextBox" placeholder=""></asp:TextBox>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                    </table>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr style="height: 10%; width: 100%; width: 100%;">
                                                                                                <td align="center">
                                                                                                    <table>
                                                                                                        <tr>
                                                                                                            <td style="font-size: 12px;">
                                                                                                                IFSC Code
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                        <tr>
                                                                                                            <td>
                                                                                                                <asp:TextBox ID="txtifsc2" AutoCompleteType="Disabled" runat="server" Width="200px"
                                                                                                                    CssClass="txtLargeTextBox" placeholder=""></asp:TextBox>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                    </table>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr align="center">
                                                                                                <td>
                                                                                                    <table>
                                                                                                        <tr style="width: 100%;">
                                                                                                            <td>
                                                                                                                <asp:Button ID="btnSearch_Checker" runat="Server" Text="Filter" CssClass="bluebtn"
                                                                                                                    BackColor="Transparent" BorderStyle="None" BorderColor="Transparent" OnClick="btnSearch_Checker_Click">
                                                                                                                </asp:Button>
                                                                                                                <%--OnClick="btnSearch_Click"--%>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                    </table>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr style="height: 10%; width: 100%; width: 100%;">
                                                                                                <td align="center">
                                                                                                    <table>
                                                                                                    </table>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr style="height: 10%; width: 100%; width: 100%; visibility: hidden">
                                                                                                <td align="center" valign="top">
                                                                                                    <table>
                                                                                                        <tr>
                                                                                                            <td>
                                                                                                                Filter Number
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                        <tr style="visibility: hidden">
                                                                                                            <td>
                                                                                                                <div style="overflow: auto; width: 200px; border: solid 1px  #2F90AF; height: px;
                                                                                                                    align: center;">
                                                                                                                    <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CellPadding="4"
                                                                                                                        CssClass="mGrid" GridLines="Vertical" Width="165px">
                                                                                                                        <Columns>
                                                                                                                            <asp:BoundField DataField="FIELD_NAME" HeaderText="Field" />
                                                                                                                            <asp:TemplateField HeaderText="Value">
                                                                                                                                <ItemTemplate>
                                                                                                                                    <asp:TextBox ID="txtFieldValue" AutoCompleteType="Disabled" runat="server" CssClass="txtLargeTextBox"
                                                                                                                                        MaxLength="20" Width="105px"></asp:TextBox>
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
                                                                                            <tr style="height: 10%; width: 100%; width: 100%; visibility: hidden">
                                                                                                <td align="center">
                                                                                                    <table>
                                                                                                        <tr>
                                                                                                            <td>
                                                                                                                <div style="overflow: auto; width: 200px; border: solid 1px  #2F90AF; align: center;">
                                                                                                                    <asp:GridView ID="GridView2" runat="server" AutoGenerateColumns="False" CellPadding="4"
                                                                                                                        CssClass="tablesorter" GridLines="Vertical" Width="165px" Visible="false">
                                                                                                                        <%--OnRowDataBound="gvTxnPresentAbsent_RowDataBound"--%>
                                                                                                                        <Columns>
                                                                                                                            <asp:BoundField DataField="ENTITY_ID" HeaderText="EntityId" />
                                                                                                                            <asp:BoundField DataField="ENTITY_NAME" HeaderText="Entity" />
                                                                                                                            <asp:TemplateField HeaderText="Status">
                                                                                                                                <ItemTemplate>
                                                                                                                                    <asp:DropDownList ID="ddlTxnPresentAbsent" runat="server" Width="140px" CssClass="ddlDropDown">
                                                                                                                                        <asp:ListItem Text="Select" Value="0"></asp:ListItem>
                                                                                                                                        <asp:ListItem Text="Present" Value="P"></asp:ListItem>
                                                                                                                                        <asp:ListItem Text="Absent" Value="A"></asp:ListItem>
                                                                                                                                    </asp:DropDownList>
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
                                                                                    </div>
                                                                                </td>
                                                                            </tr>
                                                                        </table>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </td>
                                                        <td style="height: 100%; width: 100%;">
                                                            <table class="ContainerWrapper" border="0px solid #000001;" cellpadding="2" cellspacing="0"
                                                                width="100%" height="100%">
                                                                <tr class="ContainerHeader">
                                                                    <td align="center">
                                                                        Transaction Details
                                                                    </td>
                                                                </tr>
                                                                <tr class="ContainerHeader">
                                                                    <%-- <td style="position:absolute;">
                                
                                </td>--%>
                                                                    <td align="center">
                                                                        <div style="position: absolute; padding-left: 15px;">
                                                                            <asp:Label ID="Label1" Font-Bold="true" Font-Size="Medium" ForeColor="Brown" Text="STATEMENT DETAILS :"
                                                                                runat="server"></asp:Label>
                                                                        </div>
                                                                        <asp:Label ID="Label2" CssClass="search" Font-Bold="true" Font-Size="Medium" ForeColor="Brown"
                                                                            Text="Search" runat="server"></asp:Label>
                                                                        <asp:TextBox ID="txtSearchBox2" runat="server" AutoPostBack="false" onkeyup="filterGrid2()"></asp:TextBox><br />
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td class="ContainerMargin">
                                                                        <table class="Container" cellpadding="0" cellspacing="4" width="100%" height="100%"
                                                                            border="2" valign="top">
                                                                            <tr height="100px">
                                                                                <td align="center" valign="top">
                                                                                    <div id="div1" runat="server" style="overflow: auto; position: relative; width: 1005px;
                                                                                        height: 60%; text-align: left; border: 1px solid #2F90AF;" class="scrollpane1">
                                                                                        <asp:GridView ID="GridViewFileGenn" runat="server" AutoGenerateColumns="false" CssClass="mGrid"
                                                                                            CellPadding="4" ShowHeaderWhenEmpty="true" GridLines="Vertical" AllowPaging="false"
                                                                                            Width="100%" Visible="true" EmptyDataText="No records Found">
                                                                                            <HeaderStyle Wrap="false" />
                                                                                            <Columns>
                                                                                                <asp:TemplateField ItemStyle-Width="10px" HeaderStyle-Width="10px">
                                                                                                    <HeaderTemplate>
                                                                                                        <asp:CheckBox ID="chkSelectAll2" CssClass="chkHeader" OnClick="SelectAll2(this)"
                                                                                                            runat="server" />
                                                                                                    </HeaderTemplate>
                                                                                                    <ItemTemplate>
                                                                                                        <asp:CheckBox ID="chkRow1" CssClass="chkItem" runat="server" />
                                                                                                    </ItemTemplate>
                                                                                                </asp:TemplateField>
                                                                                                <asp:TemplateField HeaderText="TXN_UNIQUE_ID">
                                                                                                    <ItemTemplate>
                                                                                                        <asp:Label ID="lblTxnUniqueID" runat="server" Text='<%# Eval("TXN_UNIQUE_ID") %>' />
                                                                                                    </ItemTemplate>
                                                                                                </asp:TemplateField>
                                                                                                <asp:TemplateField HeaderText="VALUE DATE">
                                                                                                    <ItemTemplate>
                                                                                                        <asp:Label ID="lblValueDate" runat="server" Text='<%# Eval("VALUEDATE", "{0:dd-MMM-yy}") %>' />
                                                                                                    </ItemTemplate>
                                                                                                </asp:TemplateField>
                                                                                                <asp:TemplateField HeaderText="DEBIT CREDIT">
                                                                                                    <ItemTemplate>
                                                                                                        <asp:Label ID="lblDebitCredit" runat="server" Text='<%# Eval("DEBITCREDIT") %>' />
                                                                                                    </ItemTemplate>
                                                                                                </asp:TemplateField>
                                                                                                <asp:TemplateField HeaderText="TXN DATE">
                                                                                                    <ItemTemplate>
                                                                                                        <asp:Label ID="lblTxnDate" runat="server" Text='<%# Eval("TXN_DATE", "{0:dd-MMM-yy}") %>' />
                                                                                                    </ItemTemplate>
                                                                                                </asp:TemplateField>
                                                                                                <asp:TemplateField HeaderText="PRODUCT">
                                                                                                    <ItemTemplate>
                                                                                                        <asp:Label ID="lblProduct" runat="server" Text='<%# Eval("PRODUCT") %>' />
                                                                                                    </ItemTemplate>
                                                                                                </asp:TemplateField>
                                                                                                <asp:TemplateField HeaderText="UTR NUMBER">
                                                                                                    <ItemTemplate>
                                                                                                        <asp:Label ID="lblRefNum" runat="server" Text='<%# Eval("REFNUM") %>' />
                                                                                                    </ItemTemplate>
                                                                                                </asp:TemplateField>
                                                                                                <asp:TemplateField HeaderText="AMOUNT">
                                                                                                    <ItemTemplate>
                                                                                                        <asp:Label ID="lblAmountSource" runat="server" Text='<%# Eval("AMOUNT_SOURCE") %>' />
                                                                                                    </ItemTemplate>
                                                                                                </asp:TemplateField>
                                                                                                <asp:TemplateField HeaderText="ACCOUNT NO 1">
                                                                                                    <ItemTemplate>
                                                                                                        <asp:Label ID="lblAcNum1" runat="server" Text='<%# Eval("AC_NUM1") %>' />
                                                                                                    </ItemTemplate>
                                                                                                </asp:TemplateField>
                                                                                                <asp:TemplateField HeaderText="ACCOUNT NO 2">
                                                                                                    <ItemTemplate>
                                                                                                        <asp:Label ID="lblAcNum2" runat="server" Text='<%# Eval("AC_NUM2") %>' />
                                                                                                    </ItemTemplate>
                                                                                                </asp:TemplateField>
                                                                                            </Columns>
                                                                                            <FooterStyle Font-Bold="True" ForeColor="Teal" BackColor="DarkGray"></FooterStyle>
                                                                                            <RowStyle CssClass="td" Wrap="true" />
                                                                                            <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" HorizontalAlign="left" VerticalAlign="Top" />
                                                                                        </asp:GridView>
                                                                                    </div>
                                                                                    <%--/////2nd div///--%>
                                                                                    <div id="Div2" runat="server" style="overflow: auto; position: relative; width: 1005px;
                                                                                        height: auto; text-align: center; border: 1px solid #2F90AF; display: flex; gap: 20px;
                                                                                        padding: 20px;">
                                                                                        <!-- Left Side: Dropdowns and Textboxes (Split into Two Rows) -->
                                                                                        <div style="flex: 1; display: flex; flex-direction: column; justify-content: center;
                                                                                            align-items: center; gap: 20px; border-right: 1px solid #2F90AF; padding-right: 20px;">
                                                                                            <!-- First Row: Dropdowns -->
                                                                                            <div style="display: flex; justify-content: center; align-items: center; gap: 20px;">
                                                                                                <asp:Label ID="lblDebit_GL" runat="server" Text="Debit_GL" CssClass="lbl" />
                                                                                                <asp:DropDownList ID="ddlDebitGL1" runat="server" CssClass="ddlDropDown" ToolTip="Debit GL"
                                                                                                    Width="150px" AutoPostBack="true">
                                                                                                    <asp:ListItem Value="--Select--" Text="--Select--"> </asp:ListItem>
                                                                                                </asp:DropDownList>
                                                                                                <asp:Label ID="lblCreditGL" runat="server" Text="CREDIT_GL" CssClass="lbl" />
                                                                                                <asp:TextBox ID="txtCreditGL" AutoCompleteType="Disabled" runat="server" Width="100px"
                                                                                                    CssClass="txtSmallTextBox" placeholder=""></asp:TextBox>
                                                                                            </div>
                                                                                            <!-- Second Row: Textboxes -->
                                                                                            <div style="display: flex; justify-content: center; align-items: center; gap: 20px;">
                                                                                                <asp:Label ID="lblRemarks" runat="server" Text="Remarks" CssClass="lbl" />
                                                                                                <asp:TextBox ID="txtRemarks" AutoCompleteType="Disabled" runat="server" Width="100px"
                                                                                                    CssClass="txtSmallTextBox" placeholder=""></asp:TextBox>
                                                                                            </div>
                                                                                        </div>
                                                                                        <!-- Right Side: File Upload and Buttons -->
                                                                                        <div style="flex: 1; display: flex; flex-direction: column; justify-content: center;
                                                                                            align-items: center; gap: 20px; padding-left: 20px;">
                                                                                            <!-- File Upload Section -->
                                                                                            <div style="display: flex; justify-content: center; align-items: center; gap: 20px;">
                                                                                                <asp:FileUpload ID="fileUpload" runat="server" />
                                                                                                <asp:Button ID="btnFileupload" runat="Server" Text="File Upload" CssClass="bluebtn135"
                                                                                                    OnClick="BtnFileupload_Click" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent" />
                                                                                            </div>
                                                                                            <!-- Buttons Section: Split into two rows -->
                                                                                            <div style="display: flex; flex-direction: column; gap: 20px; width: 100%;">
                                                                                                <!-- First row of buttons -->
                                                                                                <div style="display: flex; justify-content: center; gap: 20px;">
                                                                                                    <asp:Button ID="btnApiCall" runat="Server" Text="CBS Posting" CssClass="bluebtn135"
                                                                                                        BackColor="Transparent" OnClick="btnApiCall_Click" BorderStyle="None" BorderColor="Transparent" />
                                                                                                    <asp:Button ID="btnAPITKN" runat="Server" Text="Token Call" CssClass="bluebtn135"
                                                                                                        BackColor="Transparent" OnClick="btnApiTokenCall_Click" BorderStyle="None" BorderColor="Transparent" />
                                                                                                </div>
                                                                                                <!-- Second row of buttons -->
                                                                                                <div style="display: flex; justify-content: center; gap: 20px;">
                                                                                                    <asp:Button ID="btnAPIINT" runat="Server" Text="API POST" CssClass="bluebtn135" BackColor="Transparent"
                                                                                                        OnClick="btnApiIntCall_Click" BorderStyle="None" BorderColor="Transparent" />
                                                                                                    <asp:Button ID="btnFileGen" runat="Server" Text="File Generation" CssClass="bluebtn135"
                                                                                                        OnClick="BtnFileGenration_Click" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent" />
                                                                                                </div>
                                                                                            </div>
                                                                                        </div>
                                                                                    </div>
                                                                                </td>
                                                                            </tr>
                                                                        </table>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td colspan="4" align="center">
                                                                        <%-- OnClick="btnManualRecon_Click" OnClientClick="return ManualBRRecon(), OnClick="btnCbsPosting_Click" "--%>
                                                                    </td>
                                                                </tr>
                                                            </tbody>
                                                        </td>
                                                </table>
                                                </td> </tr> </table> </td> </tr> </table> </td> </tr> </table>
                                                <asp:HiddenField ID="HiddenField1" runat="server" Value=""></asp:HiddenField>
                                                <asp:HiddenField ID="HiddenField2" runat="server" Value=""></asp:HiddenField>
                                                <asp:HiddenField ID="HiddenField3" runat="server" Value=""></asp:HiddenField>
                                                <asp:HiddenField ID="HiddenField4" runat="server" Value=""></asp:HiddenField>
                                                <asp:HiddenField ID="HiddenField5" runat="server" Value=""></asp:HiddenField>
                                                <asp:HiddenField ID="HiddenField6" runat="server" Value=""></asp:HiddenField>
                                                <asp:HiddenField ID="HiddenField7" runat="server" Value=""></asp:HiddenField>
                                                <asp:HiddenField ID="HiddenField8" runat="server" Value=""></asp:HiddenField>
                                                <asp:HiddenField ID="HiddenField9" runat="server" Value=""></asp:HiddenField>
                                                <asp:HiddenField ID="HiddenField10" runat="server" Value=""></asp:HiddenField>
                                                <asp:HiddenField ID="HiddenField11" runat="server" Value=""></asp:HiddenField>
                                                <asp:HiddenField ID="HiddenField12" runat="server" Value=""></asp:HiddenField>
                                                <asp:HiddenField ID="HiddenField13" runat="server" Value=""></asp:HiddenField>
                                                <asp:HiddenField ID="HiddenField14" runat="server" Value=""></asp:HiddenField>
                                                <asp:HiddenField ID="HiddenField15" runat="server" Value=""></asp:HiddenField>
                                                <asp:HiddenField ID="HiddenField16" runat="server" Value=""></asp:HiddenField>
                                                <asp:HiddenField ID="HiddenField17" runat="server" Value=""></asp:HiddenField>
                                                <asp:HiddenField ID="HiddenField18" runat="server" Value=""></asp:HiddenField>
                                                <%--////raja--%>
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
        <%--<Triggers>
            <asp:PostBackTrigger ControlID="btnFileGen" />
        </Triggers>--%>
    </asp:UpdatePanel>
</asp:Content>
