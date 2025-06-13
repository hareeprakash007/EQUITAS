<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="CBSPostingMaker.aspx.cs" Inherits="StarRECON.CBSPostingMaker" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <style>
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
    <%-- <script type="text/javascript" language="javascript">

        setTimeout(function () {
            window.location.href = "YourRedirectPage.aspx"; // Replace with the desired redirect URL
        }, 2000); 
    </script>--%>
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
        }
    </script>
    <script type="text/javascript" language="javascript">
        function rebindGrid() {
            // Redirect to the file download handler
            window.location.href = 'LiabilityCBSposting.aspx';

            // Reload the page after download (adjust timing if needed)
            setTimeout(function () {
                window.location.reload();
            }, 2000);

            // Prevent postback since this is handled by JavaScript
            return false;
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
    
    <%--<script type="text/javascript" language="javascript">
        function SelectAll1(headerCheckbox) {
            var gridView = document.getElementById('<%= GridSearch.ClientID %>');
            var checkboxes = gridView.getElementsByTagName('input');
            for (var i = 0; i < checkboxes.length; i++) {
                if (checkboxes[i].type === 'checkbox' && checkboxes[i].id.indexOf('chkRow1') !== -1) {
                    checkboxes[i].checked = headerCheckbox.checked;
                }
            }
        }
    </script>
    <script type="text/javascript" language="javascript">
        function filterGrid() {
            var searchText = $("#<%= txtSearch.ClientID %>").val().toLowerCase();
            $("#<%= GridSearch.ClientID %> tr").each(function () {
                var row = $(this);
                var match = false;
                row.find("td").each(function () {
                    var cellText = $(this).text().toLowerCase();
                    if (cellText.indexOf(searchText) !== -1) {
                        match = true;
                        return false;
                    }
                });
                if (match || row.find("th").length > 0) {
                    row.show();
                } else {
                    row.hide();
                }
            });
        }
    </script>--%>
    <script type="text/javascript">
        function validateFileUpload() {
            var fileInput = document.getElementById('<%= fuExcelUpload.ClientID %>');
            if (fileInput.value == "") {
                alert("Please select a file to upload.");
                return false;
            }
            return true;
        }
    </script>
    <script type="text/javascript">
        function isNumberKey(evt) {
            var charCode = evt.which ? evt.which : evt.keyCode;
            // Allow only numbers (ASCII 48 to 57) or backspace (ASCII 8)
            if (charCode < 48 || charCode > 57) {
                return false;
            }
            return true;
        }
    </script>
    <div class="main-container">
        <!-- Left Sidebar -->
        <div class="left-container">
            <!-- Your left side content goes here -->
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
                                    <div style="min-height: 595px; width: 100%;">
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
                                                                <%--//OnSelectedIndexChanged="ddlProductName_SelectedIndexChanged" --%>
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
                                                <td align="center" valign="top" style="text">
                                                    <table>
                                                        <tr>
                                                            <td style="font-size: 12px;">
                                                                Transaction Status
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <%--//OnSelectedIndexChanged="ddlProductName_SelectedIndexChanged" --%>
                                                                <asp:DropDownList ID="ddlTransactionStatus" runat="server" AutoPostBack="true" CssClass="ddlDropDown"
                                                                    ToolTip="ENTRY TYPE" OnSelectedIndexChanged="ddlTransactionStatus_SelectedIndexChanged">
                                                                    <asp:ListItem Value="" Text="--Select--"> </asp:ListItem>
                                                                    <asp:ListItem Value="TO Be Authorize" Text="TO Be Authorize"></asp:ListItem>
                                                                    <asp:ListItem Value="Authorized" Text="Authorized"></asp:ListItem>
                                                                    <asp:ListItem Value="POSTED" Text="POSTED"></asp:ListItem>
                                                                    <asp:ListItem Value="NOT POSTED" Text="NOT POSTED"></asp:ListItem>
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
                                                <td align="center" valign="top" style="text">
                                                    <table>
                                                        <tr>
                                                            <td style="font-size: 12px;">
                                                                Transaction Type
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <%--//OnSelectedIndexChanged="ddlProductName_SelectedIndexChanged" --%>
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
                                                    <table runat="server" id="tblAccIss" visible="false">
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
                                                    <table runat="server" id="tblDeviceType" visible="false">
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
                                                    <table runat="server" id="lblRefNum" visible="false">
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
                                            <tr style="height: 10%; width: 100%; width: 100%;">
                                                <td align="center">
                                                    <table runat="server" id="IfscCode" visible="false">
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
                                                                <%--//OnClick="btnSearch_Click" --%>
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
        <!-- Right Content Area -->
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
                                    placeholder="Search Transactions"></asp:TextBox>
                                <%--<asp:Label ID="lblBtchSrch" CssClass="search" Font-Bold="true" Font-Size="Medium"
                                    ForeColor="Brown" Text="Search Batch" runat="server"></asp:Label>
                                <asp:TextBox ID="txtSearchBatchNo" runat="server" AutoPostBack="false" onkeyup="filterGridBatch()"
                                    placeholder="Search Batch Number"></asp:TextBox>--%><br />
                                <br />
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td class="ContainerMargin">
                            <table class="Container" cellpadding="0" cellspacing="4" width="100%" height="100%">
                                <tr>
                                    <td align="center" valign="top">
                                        <asp:HiddenField ID="HiddenField1" runat="server" />
                                        <asp:HiddenField ID="HiddenField2" runat="server" />
                                        <asp:HiddenField ID="HiddenField3" runat="server" />
                                        <asp:HiddenField ID="HiddenField4" runat="server" />
                                        <div id="divTxnRootGrid" style="overflow: auto; width: 1100px; height: 350px; text-align: left;">
                                            <asp:GridView ID="GridSearch" runat="server" AutoGenerateColumns="false" CssClass="mGrid"
                                                CellPadding="4" ShowHeaderWhenEmpty="true" GridLines="Vertical" AllowPaging="false"
                                                Width="100%" Visible="true" OnRowDataBound="GridSearch_RowDataBound" EmptyDataText="No records Found">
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
                                                    <asp:TemplateField HeaderText="CBS_POSTING_TXN_UNIQUE_ID">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCbsPostingUniqueID" runat="server" Text='<%# Eval("CBS_POSTING_TXN_UNIQUE_ID") %>' />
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
                                                    <asp:TemplateField HeaderText="TXN_STATUS">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTxnStatus" runat="server" Text='<%# Eval("TRANSACTION_STATUS") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="ACC_ISS">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblAccIss" runat="server" Text='<%# Eval("ACQ_ISS_FLAG") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="DEBIT_GL">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDebitGL" runat="server" Visible="false" Text='<%# Eval("DEBIT_GL") %>' />
                                                            <asp:DropDownList ID="ddlDebitGL" runat="server" Visible="false">
                                                            </asp:DropDownList>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="CREDIT_GL">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCreditGL" runat="server" Visible="false" Text='<%# Eval("CREDIT_GL") %>' />
                                                            <asp:DropDownList ID="ddlCreditGL" runat="server" Visible="false">
                                                            </asp:DropDownList>
                                                            <asp:TextBox ID="txt_CREDIT_GL" runat="server" MaxLength="12" onkeypress="return isNumberKey(event);"
                                                                Visible="false"></asp:TextBox>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="DEB_CRE">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDebCre" runat="server" Text='<%# Eval("Debit_Credit") %>' />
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
                                                    <asp:TemplateField HeaderText="SFMS_BATCH_NO">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblSfmsBatchNO" runat="server" Text='<%# Eval("SFMS_BATCH_NO") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="CHECKER_REMARKS">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCHECKER_REMARKS" runat="server" Text='<%# Eval("CHECKER_REMARKS") %>'></asp:Label>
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
                                                    <asp:TemplateField HeaderText="STATUS">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblStatus_CODE" runat="server" Text='<%# Eval("STATUS_CODE") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="REMARKS">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblRemarks" runat="server" Visible="false" />
                                                            <asp:TextBox ID="txtRemarks" runat="server" Text='<%# Eval("REMARKS") %>' MaxLength="40"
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
                    <tr>
                        <td>
                            <br />
                        </td>
                    </tr>
                    <tr class="add-gap">
                        <td class="button-container">
                            <asp:Button ID="btnCbsPosting" runat="Server" Text="CBS Initiate" CssClass="bluebtn135"
                                OnClick="btnCbsPosting_Click" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent" />
                            <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Always">
                                <ContentTemplate>
                                    <asp:Button ID="btnDwonload" runat="Server" Text="Download" CssClass="bluebtn135"
                                        BackColor="Transparent" OnClick="btnDownload_Click" BorderStyle="None" BorderColor="Transparent">
                                    </asp:Button>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:PostBackTrigger ControlID="btnDwonload" />
                                </Triggers>
                            </asp:UpdatePanel>
                            <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Always">
                                <ContentTemplate>
                                    <asp:Button ID="btnUpload" runat="server" Text="Upload & Update Status" CssClass="bluebtn135"
                                        BackColor="Transparent" OnClick="btnUpload_Click" OnClientClick="return validateFileUpload();"
                                        BorderStyle="None" BorderColor="Transparent" />
                                    <asp:FileUpload ID="fuExcelUpload" runat="server" Style="width: 180px; height: 25px;
                                        font-size: 12px; padding: 2px;" />
                                    <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:PostBackTrigger ControlID="btnUpload" />
                                </Triggers>
                            </asp:UpdatePanel>
                            <%--OnClientClick="rebindGrid();" --%>
                            <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Always">
                                <ContentTemplate>
                                    <asp:Button ID="btnFileGen" runat="Server" Text="File Generation" CssClass="bluebtn135"
                                        OnClick="BtnFileGenration_Click" Visible="false" BackColor="Transparent" BorderStyle="None"
                                        BorderColor="Transparent" />
                                </ContentTemplate>
                                <Triggers>
                                    <asp:PostBackTrigger ControlID="btnFileGen" />
                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>
    </div>
</asp:Content>
