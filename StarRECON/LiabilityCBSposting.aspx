<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="LiabilityCBSposting.aspx.cs"
    Inherits="StarRECON.LiabilityCBSposting" MasterPageFile="~/MasterPage.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <style>
        .fancy-blue
        {
            width: 100%;
            margin: 0 auto; /* Centers the content */
            padding: 10px;
        }
        
        .posting-panel, .generation-panel
        {
            height: auto;
            max-width: 100%;
            min-height: 410px; /* Adjust as per your needs */
            border: 1px solid #ddd;
            padding: 15px;
        }
        
        /* Make sure html and body elements take up the full height */html, body
        {
            height: 100%;
            margin: 0;
            padding: 0;
        }
        .main-container
        {
            display: flex;
            flex-direction: row;
            height: 100%;
        }
        .left-container
        {
            width: 20%;
            background-color: #E1F5FC;
            overflow-y: auto;
        }
        .right-container
        {
            width: 79%;
            overflow-y: auto;
        }
        .ContainerWrapper
        {
            height: 100%;
            overflow-y: auto;
        }
        /* Default styles for larger screens (center everything in a row) */
        .button-container
        {
            display: flex;
            justify-content: center; /* Center horizontally */
            align-items: center; /* Center vertically */
            gap: 20px; /* Space between elements */
            width: 100%;
            flex-wrap: wrap; /* Allow wrapping on smaller screens */
        }
        
        .button-container .button-row
        {
            display: flex;
            gap: 20px; /* Space between buttons */
            justify-content: center;
        }
        
        @media (max-width: 768px)
        {
            /* On smaller screens, items will wrap and stack vertically */
            .button-container
            {
                flex-direction: column;
                align-items: center;
            }
        
            .button-container .button-row
            {
                flex-direction: column;
                gap: 10px; /* Adjust space between buttons when stacked vertically */
            }
        
            .button-container .button-row asp:Button
            {
                width: 100%; /* Buttons will take full width on smaller screens */
            }
        }
        .add-gap
        {
            margin-top: 20px; /* Adjust as needed */
        }
    </style>
    <script type="text/javascript" language="javascript">
        function pageLoad() {
         $("#<%= txtStartTxnDate.ClientID %>").unbind();
            $("#<%= txtStartTxnDate.ClientID %>").datepicker({
                defaultDate: "+1w",
                changeMonth: true,
                numberOfMonths: 1,
                format: "dd/mm/yy",
               
            });
            $("#<%= txtStartTxnDate.ClientID %>").keypress(function (event) { event.preventDefault(); });

         $("#<%= txtTxnDate.ClientID %>").unbind();
            $("#<%= txtTxnDate.ClientID %>").datepicker({
                defaultDate: "+1w",
                changeMonth: true,
                numberOfMonths: 1,
                format: "dd/mm/yy",
               
            });
            $("#<%= txtTxnDate.ClientID %>").keypress(function (event) { event.preventDefault(); });

            $("#<%= txtValudate2.ClientID %>").unbind();
            $("#<%= txtValudate2.ClientID %>").datepicker({
                defaultDate: "+1w",
                changeMonth: true,
                numberOfMonths: 1,
                format: "dd/mm/yy",
               
            });
            $("#<%= txtValudate2.ClientID %>").keypress(function (event) { event.preventDefault(); });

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
        function rebindGrid(message) {
            debugger;
            // Show alert message (only if a message is provided)
            if (message && message !== "") {
                alert(message);
            }

            setTimeout(function () {
                __doPostBack('btnBindGrid', '');
            }, 3000); // Adjust timing if necessary

            return false; // Prevent full page reload
        }
    </script>
    <script type="text/javascript" language="javascript">

        function SelectAll1(headerCheckbox) {
            var gridView = document.getElementById('<%= GridSearch.ClientID %>');
            var rows = gridView.getElementsByTagName('tr');

            for (var i = 1; i < rows.length; i++) { // Start from 1 to skip the header row
                var row = rows[i];
                var checkboxes = row.getElementsByTagName('input');

                // Check if the row is visible and contains the specific checkboxes
                if (row.style.display !== "none") {
                    for (var j = 0; j < checkboxes.length; j++) {
                        if (checkboxes[j].type === 'checkbox' && checkboxes[j].id.indexOf('chkRow1') !== -1) {
                            checkboxes[j].checked = headerCheckbox.checked;
                        }
                    }
                }
            }
        }
    </script>
    <script type="text/javascript" language="javascript">
        function filterGrid() {
            var searchText = document.getElementById('<%= txtSearch.ClientID %>').value.toLowerCase();
            var gridView = document.getElementById('<%= GridSearch.ClientID %>');
            var rows = gridView.getElementsByTagName('tr');

            for (var i = 1; i < rows.length; i++) { // Start from 1 to skip the header row
                var row = rows[i];
                var match = false;

                // Check all cells in the row
                var cells = row.getElementsByTagName('td');
                for (var j = 0; j < cells.length; j++) {
                    var cellText = cells[j].innerText || cells[j].textContent;
                    if (cellText.toLowerCase().indexOf(searchText) !== -1) {
                        match = true;
                        break;
                    }
                }

                // Show or hide the row based on whether it matches
                row.style.display = match ? "" : "none";
            }
        }
    </script>
    <script type="text/javascript" language="javascript">
        function SelectAll2(headerCheckbox) {
            var gridView = document.getElementById('<%= GridViewFileGenn.ClientID %>');
            var rows = gridView.getElementsByTagName('tr');

            for (var i = 1; i < rows.length; i++) { // Start from 1 to skip the header row
                var row = rows[i];
                var checkboxes = row.getElementsByTagName('input');

                // Check if the row is visible and contains the specific checkboxes
                if (row.style.display !== "none") {
                    for (var j = 0; j < checkboxes.length; j++) {
                        if (checkboxes[j].type === 'checkbox' && checkboxes[j].id.indexOf('chkRow1') !== -1) {
                            checkboxes[j].checked = headerCheckbox.checked;
                        }
                    }
                }
            }
        }
    </script>
    <script type="text/javascript" language="javascript">
        function filterGridRow() {
            var searchText = document.getElementById('<%= txtSearchBox2.ClientID %>').value.toLowerCase();
            var gridView = document.getElementById('<%= GridViewFileGenn.ClientID %>');
            var rows = gridView.getElementsByTagName('tr');

            for (var i = 1; i < rows.length; i++) { // Start from 1 to skip the header row
                var row = rows[i];
                var match = false;

                // Check all cells in the row
                var cells = row.getElementsByTagName('td');
                for (var j = 0; j < cells.length; j++) {
                    var cellText = cells[j].innerText || cells[j].textContent;
                    if (cellText.toLowerCase().indexOf(searchText) !== -1) {
                        match = true;
                        break;
                    }
                }

                // Show or hide the row based on whether it matches
                row.style.display = match ? "" : "none";
            }
        }
    </script>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" ChildrenAsTriggers="True">
        <ContentTemplate>
            <ajaxToolkit:TabContainer ID="ajaxTabContainer" runat="server" CssClass="fancy fancy-blue"
                Width="90%">
                <ajaxToolkit:TabPanel ID="AjaxTabPanelTerMake" runat="server">
                    <HeaderTemplate>
                        CBS Posting
                    </HeaderTemplate>
                    <ContentTemplate>
                        <asp:Panel ID="PnlPosting" runat="server" CssClass="posting-panel">
                            <div class="main-container">
                                <div class="left-container">
                                    <table class="ContainerWrapper" cellpadding="1" cellspacing="0" width="50%">
                                        <tr class="ContainerHeader">
                                            <td align="center">
                                                Filter Condition
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="ContainerMargin">
                                                <table class="Container" style="background-color: #E1F5FC;" cellpadding="0" cellspacing="4"
                                                    width="100%" border="0">
                                                    <tr>
                                                        <td>
                                                            <div style="min-height: 390px; width: 100%;">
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
                                                                                        <asp:DropDownList ID="ddlProductName" runat="server" OnSelectedIndexChanged="ddlProductName_SelectedIndexChanged"
                                                                                            AutoPostBack="true" CssClass="ddlDropDown" ToolTip="PRODUCT NAME">
                                                                                            <asp:ListItem Value="--Select--" Text="--Select--"> </asp:ListItem>
                                                                                            <asp:ListItem Value="N_NEFT" Text="N_NEFT"></asp:ListItem>
                                                                                            <asp:ListItem Value="RTGS" Text="RTGS"></asp:ListItem>
                                                                                        </asp:DropDownList>
                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </td>
                                                                    </tr>
                                                                    <tr style="height: 10%; width: 100%;">
                                                                        <td align="center" valign="top">
                                                                            <table runat="server" id="tblValDatee" visible="false">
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
                                                                    <tr style="height: 10%; width: 100%;">
                                                                        <td align="center" valign="top">
                                                                            <table>
                                                                                <tr>
                                                                                    <td colspan="2" style="font-size: 12px;">
                                                                                        Transaction Type
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlEntryType" runat="server" AutoPostBack="true" CssClass="ddlDropDown"
                                                                                            ToolTip="ENTRY TYPE">
                                                                                            <asp:ListItem Value="" Text="--Select--"> </asp:ListItem>
                                                                                            <asp:ListItem Value="NORMAL" Text="NORMAL"></asp:ListItem>
                                                                                            <asp:ListItem Value="MNSB" Text="MNSB"></asp:ListItem>
                                                                                        </asp:DropDownList>
                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </td>
                                                                    </tr>
                                                                    <tr style="height: 10%; width: 100%; width: 100%;">
                                                                        <td align="center">
                                                                            <table runat="server" id="tblAcqIssu" visible="false">
                                                                                <tr id="lblsearchd" runat="server">
                                                                                    <td style="font-size: 12px;">
                                                                                        ACQ/ISS
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlIssAcq" runat="server" CssClass="ddlDropDown" ToolTip="Manual Recon Type"
                                                                                            AutoPostBack="true">
                                                                                            <asp:ListItem Value="" Text="--Select--"> </asp:ListItem>
                                                                                            <asp:ListItem Value="A" Text="A"></asp:ListItem>
                                                                                            <asp:ListItem Value="I" Text="I"></asp:ListItem>
                                                                                        </asp:DropDownList>
                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </td>
                                                                    </tr>
                                                                    <tr style="height: 10%; width: 100%; width: 100%;">
                                                                        <td align="center">
                                                                            <table runat="server" id="tblAccNO" visible="false">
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
                                                                </table>
                                                            </div>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                                <div class="right-container">
                                    <table class="ContainerWrapper" cellpadding="2" cellspacing="0" width="100%">
                                        <tbody>
                                            <tr class="ContainerHeader">
                                                <td align="center">
                                                    <asp:Label ID="lblMsg" Visible="false" runat="server" Text="alert" CssClass="lbl"
                                                        Font-Bold="True" Font-Size="13pt" ForeColor="Green"></asp:Label>
                                                </td>
                                            </tr>
                                            <!-- Search Section -->
                                            <tr class="ContainerHeader">
                                                <td align="center">
                                                    <div class="search-bar">
                                                        <asp:Label ID="Lblsearch" CssClass="search" Font-Bold="true" Font-Size="Medium" ForeColor="Brown"
                                                            Text="Search" runat="server"></asp:Label>
                                                        <asp:TextBox ID="txtSearch" runat="server" AutoPostBack="false" onkeyup="filterGrid()"
                                                            placeholder="Search Transactions"></asp:TextBox><br />
                                                    </div>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="ContainerMargin">
                                                    <table class="Container" cellpadding="0" cellspacing="4" width="100%" height="100%">
                                                        <tr>
                                                            <td align="center" valign="top">
                                                                <div id="divTxnRootGrid" style="overflow: auto; width: 960px; height: 350px; text-align: left;">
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
                                                                            <asp:TemplateField HeaderText="TXN_UNI_ID">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblTxnUniqueID" runat="server" Text='<%# Eval("TXN_UNIQUE_ID") %>' />
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="TXN_DESC">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblTxnDesc" runat="server" Text='<%# Eval("TXN_DESC") %>' />
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="TXN_IDENTIFIER">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblTxnIdentifier" runat="server" Text='<%# Eval("TXN_IDENTIFIER") %>' />
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="ACC_NO">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblAccNO" runat="server" Text='<%# Eval("ACC_NO1") %>' />
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="ACC_ISS">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblAccIss" runat="server" Text='<%# Eval("ACC_ISS") %>' />
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="TXN_DATE">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblTxnDate" runat="server" Text='<%# Eval("TXN_DATE", "{0:dd-MMM-yy}") %>' />
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="SETTLED_DATE">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblSettledDate" runat="server" Text='<%# Eval("SETTLED_DATE", "{0:dd-MMM-yy}") %>' />
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="TXN_AMOUNT">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblTxnAmount" runat="server" Text='<%# Eval("TXN_AMOUNT") %>' />
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="DEBIT_GL">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblDebitGL" runat="server" Text='<%# Eval("DEBIT_GL") %>' />
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="CREDIT_GL">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblCreditGL" runat="server" Text='<%# Eval("CREDIT_GL") %>' />
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="STATUS">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblStatus" runat="server" Text='<%# Eval("STATUS") %>' />
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="REMARKS">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblRemarks" runat="server" Text='<%# Eval("REMARKS") %>' />
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="Product_Name">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblProductName" runat="server" Text='<%# Eval("PRODUCT_NAME") %>' />
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="DEBIT_CREDIT">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblDebitCredit" runat="server" Text='<%# Eval("DEBIT_CREDIT") %>' />
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="SFMS_BATCH_NO">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblBatchNo" runat="server" Text='<%# Eval("SFMS_BATCH_NO") %>' />
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="CHECKER_REMARKS">
                                                                                <ItemTemplate>
                                                                                    <asp:TextBox ID="txtChckRemarks" runat="server" Text='<%# Eval("CHECKER_REMARKS") %>'
                                                                                        CssClass="form-control"></asp:TextBox>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                        </Columns>
                                                                        <FooterStyle Font-Bold="True" ForeColor="Teal" BackColor="DarkGray"></FooterStyle>
                                                                        <RowStyle CssClass="td" Wrap="true" />
                                                                        <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" HorizontalAlign="left" VerticalAlign="Top" />
                                                                    </asp:GridView>
                                                                </div>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr class="add-gap">
                                                <td class="button-container">
                                                    <asp:Button ID="btnCbsPosting" runat="Server" Text="Authorize" CssClass="bluebtn135"
                                                        BackColor="Transparent" BorderStyle="None" OnClick="btnCbsPosting_Click" BorderColor="Transparent">
                                                    </asp:Button>
                                                    <asp:Button ID="btnDe_Authorize" runat="Server" Text="De Authorize" Visible="false"
                                                        CssClass="redbtnbig" BackColor="Transparent" OnClick="btnDe_Authorize_Click"
                                                        BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                </td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </div>
                            </div>
                        </asp:Panel>
                    </ContentTemplate>
                </ajaxToolkit:TabPanel>
                <ajaxToolkit:TabPanel ID="AjaxTerminalConfig" runat="server">
                    <HeaderTemplate>
                        File Generation
                    </HeaderTemplate>
                    <ContentTemplate>
                        <asp:Panel ID="lblposting" runat="server" CssClass="generation-panel">
                            <div class="main-container">
                                <div class="left-container">
                                    <table class="ContainerWrapper" cellpadding="1" cellspacing="0" width="50%">
                                        <tr class="ContainerHeader">
                                            <td align="center">
                                                Filter Condition
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="ContainerMargin">
                                                <table class="Container" style="background-color: #E1F5FC;" cellpadding="0" cellspacing="4"
                                                    width="100%" border="0">
                                                    <tr>
                                                        <td>
                                                            <div style="min-height: 390px; width: 100%;">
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
                                                                                            <asp:ListItem Value="" Text="--Select--"> </asp:ListItem>
                                                                                            <asp:ListItem Value="N_NEFT" Text="N_NEFT"></asp:ListItem>
                                                                                            <asp:ListItem Value="RTGS" Text="RTGS"></asp:ListItem>
                                                                                        </asp:DropDownList>
                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </td>
                                                                    </tr>
                                                                    <tr style="height: 10%; width: 100%;">
                                                                        <td align="center" valign="top">
                                                                            <table runat="server" id="tblValDate" visible="false">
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
                                                                    <tr style="height: 10%; width: 100%;">
                                                                        <td align="center" valign="top">
                                                                            <table>
                                                                                <tr>
                                                                                    <td colspan="2" style="font-size: 12px;">
                                                                                        Transaction Type
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlEntryType2" OnSelectedIndexChanged="ddlEntryType2_SelectedIndexChanged"
                                                                                            runat="server" AutoPostBack="true" CssClass="ddlDropDown" ToolTip="ENTRY TYPE">
                                                                                            <asp:ListItem Value="" Text="--Select--"> </asp:ListItem>
                                                                                            <asp:ListItem Value="NORMAL" Text="NORMAL"></asp:ListItem>
                                                                                            <asp:ListItem Value="MNSB" Text="MNSB"></asp:ListItem>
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
                                                                                        Generated GEFU
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlGefuCrtd" runat="server" CssClass="ddlDropDown" ToolTip="Manual Recon Type"
                                                                                            AutoPostBack="true">
                                                                                        </asp:DropDownList>
                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </td>
                                                                    </tr>
                                                                    <tr style="height: 10%; width: 100%; width: 100%;">
                                                                        <td align="center">
                                                                            <table runat="server" id="tblAcqIss" visible="false">
                                                                                <tr id="Tr3" runat="server">
                                                                                    <td style="font-size: 12px;">
                                                                                        ACQ/ISS
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlAcIs2" runat="server" CssClass="ddlDropDown" ToolTip="Manual Recon Type"
                                                                                            AutoPostBack="true">
                                                                                            <asp:ListItem Value="" Text="--Select--"> </asp:ListItem>
                                                                                            <asp:ListItem Value="A" Text="A"></asp:ListItem>
                                                                                            <asp:ListItem Value="I" Text="I"></asp:ListItem>
                                                                                        </asp:DropDownList>
                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </td>
                                                                    </tr>
                                                                    <tr style="height: 10%; width: 100%; width: 100%;">
                                                                        <td align="center">
                                                                            <table runat="server" id="tblAcNO" visible="false">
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
                                                                    <tr align="center">
                                                                        <td>
                                                                            <table>
                                                                                <tr style="width: 100%;">
                                                                                    <td>
                                                                                        <asp:Button ID="btnSearch_Checker" runat="Server" Text="Filter" OnClick="btnSearch_Checker_Click"
                                                                                            CssClass="bluebtn" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                                                        </asp:Button>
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
                                </div>
                                <div class="right-container">
                                    <table class="ContainerWrapper" cellpadding="2" cellspacing="0" width="100%">
                                        <tbody>
                                            <tr class="ContainerHeader">
                                                <td align="center">
                                                    <asp:Label ID="lblMsg1" Visible="false" runat="server" Text="alert" CssClass="lbl"
                                                        Font-Bold="True" Font-Size="13pt" ForeColor="Green"></asp:Label>
                                                </td>
                                            </tr>
                                            <!-- Search Section -->
                                            <tr class="ContainerHeader">
                                                <td align="center">
                                                    <div class="search-bar">
                                                        <asp:Label ID="Lblsearch1" CssClass="search" Font-Bold="true" Font-Size="Medium"
                                                            ForeColor="Brown" Text="Search" runat="server"></asp:Label>
                                                        <asp:TextBox ID="txtSearchBox2" runat="server" AutoPostBack="false" onkeyup="filterGridRow()"
                                                            placeholder="Search Transactions"></asp:TextBox><br />
                                                    </div>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="ContainerMargin">
                                                    <table class="Container" cellpadding="0" cellspacing="4" width="100%" height="100%">
                                                        <tr>
                                                            <td align="center" valign="top">
                                                                <div id="divTxnRootGrid1" style="overflow: auto; width: 960px; height: 350px; text-align: left;">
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
                                                                            <asp:TemplateField HeaderText="TXN_UNI_ID">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblTxnUniqueID" runat="server" Text='<%# Eval("TXN_UNIQUE_ID") %>' />
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="TXN_DESC">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblTxnDesc" runat="server" Text='<%# Eval("TXN_DESCRIPTION") %>' />
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="TXN_IDENTIFIER">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblTxnIdentifier" runat="server" Text='<%# Eval("TXN_IDENTIFIER") %>' />
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="ACC_NO">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblAccNO" runat="server" Text='<%# Eval("ACCOUNT_NO") %>' />
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="TRANSACTION_STATUS">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblTRANSACTION_STATUS" runat="server" Text='<%# Eval("TRANSACTION_STATUS") %>' />
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="CONV_ID">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblCONV_ID" runat="server" Text='<%# Eval("CONV_ID") %>' />
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="CBS_STATUS">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblCBS_STATUS" runat="server" Text='<%# Eval("CBS_STATUS") %>' />
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="ACC_ISS">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblAccIss" runat="server" Text='<%# Eval("ACQ_ISS_FLAG") %>' />
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="TXN_DATE">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblTxnDate" runat="server" Text='<%# Eval("VALUE_DATE", "{0:dd-MMM-yy}") %>' />
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="SETTLED_DATE">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblSettledDate" runat="server" Text='<%# Eval("TXN_SETTLED_DATE", "{0:dd-MMM-yy}") %>' />
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="TXN_AMOUNT">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblTxnAmount" runat="server" Text='<%# Eval("TXN_AMOUNT") %>' />
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="DEBIT_GL">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblDebitGL" runat="server" Text='<%# Eval("DEBIT_GL") %>' />
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="CREDIT_GL">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblCreditGL" runat="server" Text='<%# Eval("CREDIT_GL") %>' />
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="STATUS">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblStatus" runat="server" Text='<%# Eval("STATUS_CODE") %>' />
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="REMARKS">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblRemarks" runat="server" Text='<%# Eval("REMARKS") %>' />
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <%--<asp:TemplateField HeaderText="Product_Name">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblProductName" runat="server" Text='<%# Eval("PRODUCT_NAME") %>' />
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>--%>
                                                                            <asp:TemplateField HeaderText="DEBIT_CREDIT">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblDebitCredit" runat="server" Text='<%# Eval("Debit_Credit") %>' />
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="SFMS_BATCH_NO">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblBatchNo" runat="server" Text='<%# Eval("SFMS_BATCH_NO") %>' />
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="CHECKER_REMARKS">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblCHECKER_REMARKS" runat="server" Text='<%# Eval("CHECKER_REMARKS") %>' />
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                        </Columns>
                                                                        <FooterStyle Font-Bold="True" ForeColor="Teal" BackColor="DarkGray"></FooterStyle>
                                                                        <RowStyle CssClass="td" Wrap="true" />
                                                                        <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" HorizontalAlign="left" VerticalAlign="Top" />
                                                                    </asp:GridView>
                                                                </div>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                             <%--OnClientClick="rebindGrid();"--%>
                                            <tr class="add-gap">
                                                <td class="button-container">
                                                    <asp:Button ID="btnApiCall" runat="Server" Text="API POSTING" CssClass="bluebtn135"
                                                        BackColor="Transparent" OnClick="btnApiCall_Click" BorderStyle="None" BorderColor="Transparent" />
                                                    <asp:Button ID="btnAPITKN" runat="Server" Text="Token Call" CssClass="bluebtn135"
                                                        BackColor="Transparent" OnClick="btnApiTokenCall_Click" BorderStyle="None" Visible="false" BorderColor="Transparent" />
                                                    <asp:Button ID="btnAPIINT" runat="Server" Text="API POST" CssClass="bluebtn135" Visible="false" BackColor="Transparent"
                                                        OnClick="btnApiIntCall_Click" BorderStyle="None" BorderColor="Transparent" />
                                                    <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Always">
                                                        <ContentTemplate>
                                                            <asp:Button ID="btnFileGen" runat="Server" Text="File Generation" CssClass="bluebtn135"
                                                                BackColor="Transparent" OnClick="BtnFileGenration_Click"
                                                                BorderStyle="None" BorderColor="Transparent" />
                                                        </ContentTemplate>
                                                        <Triggers>
                                                            <asp:PostBackTrigger ControlID="btnFileGen" />
                                                        </Triggers>
                                                    </asp:UpdatePanel>
                                                    <asp:Button ID="btnBindGrid" runat="server" style="display:none;" OnClick="BindGrid" />
                                                </td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </div>
                            </div>
                        </asp:Panel>
                    </ContentTemplate>
                </ajaxToolkit:TabPanel>
            </ajaxToolkit:TabContainer>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
