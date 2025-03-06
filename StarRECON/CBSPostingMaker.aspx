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
            width: 21%;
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
        }
    </script>
    <script type="text/javascript" language="javascript">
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
    </script>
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
    <div class="main-container">
        <!-- Left Sidebar -->

        <div class="left-container">
            <!-- Your left side content goes here -->
            <table class="ContainerWrapper" cellpadding="2" cellspacing="0" width="100%">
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
                                                <td align="center" valign="top" style="text">
                                                    <table>
                                                        <tr>
                                                            <td style="font-size: 12px;">
                                                                Entry Type
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <%--//OnSelectedIndexChanged="ddlProductName_SelectedIndexChanged" --%>
                                                                <asp:DropDownList ID="ddlEntryType" runat="server" AutoPostBack="true" CssClass="ddlDropDown"
                                                                    ToolTip="ENTRY TYPE">
                                                                    <asp:ListItem Value="--Select--" Text="--Select--"> </asp:ListItem>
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
                            Transaction Details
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
                                        <div id="divTxnRootGrid" style="overflow: auto; width: 100%; height: 400px; text-align: left;">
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
                                                    <asp:TemplateField HeaderText="VALUE DATE">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblValueDate" runat="server" Text='<%# Eval("VALUEDATE", "{0:dd-MMM-yy}") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="CR/DR">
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
                                                    <asp:TemplateField HeaderText="AC NO 1">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblAcNum1" runat="server" Text='<%# Eval("AC_NUM1") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="AC NO 2">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblAcNum2" runat="server" Text='<%# Eval("AC_NUM2") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="STATUS">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblStatus" runat="server" Text='<%# Eval("STATUS") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="REMARKS">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtRemarks" runat="server" Text='<%# Eval("REMARKS") %>' CssClass="form-control"></asp:TextBox>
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
                        <td class="button-container">
                            <!-- First Button Row (in a single row layout) -->
                            <asp:Button ID="btnCbsPosting" runat="Server" Text="CBS Posting" CssClass="bluebtn135"
                                OnClick="btnCbsPosting_Click" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent" />
                            <!-- Update Panel for File Upload -->
                            <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Always">
                                <ContentTemplate>
                                    <asp:FileUpload ID="fuExcelUpload" runat="server" Style="width: 180px; height: 25px;
                                        font-size: 12px; padding: 2px;" />
                                    <asp:Button ID="btnUpload" runat="server" Text="Upload & Update Status" CssClass="bluebtn135"
                                        BackColor="Transparent" OnClick="btnUpload_Click" OnClientClick="return validateFileUpload();"
                                        BorderStyle="None" BorderColor="Transparent" />
                                    <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:PostBackTrigger ControlID="btnUpload" />
                                </Triggers>
                            </asp:UpdatePanel>
                            <!-- Second Button Row -->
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
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>
    </div>
</asp:Content>
