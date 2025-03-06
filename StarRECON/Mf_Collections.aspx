<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="Mf_Collections.aspx.cs" Inherits="StarRECON.Mf_Collections" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        function updateDifference() {
            console.log("updateDifference function called"); // Debugging

            // Get the value from the txtdiffrence TextBox
            var differenceTextBox = document.getElementById('<%= txtdiffrence.ClientID %>');
            var differenceValue = parseFloat(differenceTextBox.value) || 0;

            // Get the GridView by its ID
            var gridView = document.getElementById('<%= grvDetails.ClientID %>');
            var totalDifference = 0;

            // Iterate over each row in the GridView
            for (var i = 1; i < gridView.rows.length; i++) { // start from 1 to skip header
                var row = gridView.rows[i];

                // Assuming txtAdditionalAmount is in the last column
                var txtAdditionalAmount = row.querySelector('input[id*="txtAdditionalAmount"]');
                if (txtAdditionalAmount) {
                    var additionalAmountValue = parseFloat(txtAdditionalAmount.value) || 0;

                    // Calculate the difference for the current row
                    var rowDifference = additionalAmountValue + differenceValue;
                    totalDifference += rowDifference;
                    console.log("btnSave visibility toggle", totalDifference, totalDifference === 0);
                }
            }

            // Update the b_diff_amt label with the calculated difference
            var differenceLabel = document.getElementById('<%= b_diff_amt.ClientID %>');
            differenceLabel.innerText = "Difference Amount: " + totalDifference.toFixed(2);

            // Update the last dynamically added textbox with a specific ID
            var lastTextbox = document.getElementById('ContentPlaceHolder1_txtPAYMENT_AMT');
            if (lastTextbox) {
                lastTextbox.value = additionalAmountValue;
                console.log(additionalAmountValue);
            }

            // Debugging: Check the final total difference
            console.log("Total Difference:", totalDifference);

            // Call updateGridViewStatus if totalDifference is 0
            if (totalDifference === 0) {
                updateGridViewStatus();
            }
        }


        function checkButtonVisibility() {

            debugger;
            var label = document.getElementById('<%= b_diff_amt.ClientID %>');
            var text = label.innerText.trim();
            var value = text.split(':')[1].trim();
            var btnSave = document.getElementById('<%= btnSave.ClientID %>');

            if (value === "0.00") {
                $('#<%= btnSave.ClientID %>').show();
            } else {
                $('#<%= btnSave.ClientID %>').hide();
            }
        }
        function showControls() {
            document.getElementById('<%= lbldiffrence.ClientID %>').style.display = 'block';
            document.getElementById('<%= txtdiffrence.ClientID %>').style.display = 'block';
        }

        function updateDifferenceDeb() {
            console.log("updateDifferenceDeb function called"); // Debugging

            // Get the value from the txtdiffrence TextBox
            var differenceTextBox = document.getElementById('<%= txtdiffrence.ClientID %>');
            var differenceValue = parseFloat(differenceTextBox.value) || 0;
            console.log("Initial difference value:", differenceValue);

            // Get the GridView by its ID
            var gridView = document.getElementById('<%= grvDetails.ClientID %>');
            var totalDifference = differenceValue; // Initialize with the difference value

            // Iterate over each row in the GridView for debit amounts
            for (var i = 1; i < gridView.rows.length; i++) {
                var row = gridView.rows[i];
                var txtDebAmount = row.querySelector('input[id*="txtDebAmount"]');
                if (txtDebAmount) {
                    var debAmountValue = parseFloat(txtDebAmount.value) || 0;
                    console.log("Debit amount value:", debAmountValue);
                    totalDifference -= debAmountValue;
                }
            }

            // Update the b_diff_amt label with the calculated difference
            var differenceLabel = document.getElementById('<%= b_diff_amt.ClientID %>');
            differenceLabel.innerText = "Difference Amount: " + totalDifference.toFixed(2);
            console.log("Total difference after subtraction:", totalDifference);

            // Call updateGridViewStatus if totalDifference is 0
            if (totalDifference === 0) {
                updateGridViewStatus();
            }
        }
        function updateGridViewStatus() {
            console.log("updateGridViewStatus function called"); // Debugging

            // Get the totalDifference value from the label
            var differenceLabel = document.getElementById('<%= b_diff_amt.ClientID %>');
            var totalDifference = parseFloat(differenceLabel.innerText.replace('Difference Amount:', '').trim());

            // Log totalDifference for debugging
            console.log("Total Difference:", totalDifference);

            // Get the GridView by its ID
            var gridView = document.getElementById('<%= grvDetails.ClientID %>');

            // Iterate over each row in the GridView
            for (var i = 1; i < gridView.rows.length; i++) { // start from 1 to skip header
                var row = gridView.rows[i];

                // Find the cell for the status column
                var statusCell = row.cells[row.cells.length - 1]; // Assuming status is the last column

                if (statusCell) {
                    // Update the status text based on totalDifference value
                    statusCell.innerText = (totalDifference === 0) ? 'Moved' : 'UnMoved';
                }
            }
        }
       
    </script>
    <style>
        .bold-label
        {
            font-weight: bold;
            font-size: 12px; /* Adjust the size as needed */
        }
        .dynamic-textbox
        {
            width: 50%;
        }
    </style>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table border="0" cellpadding="0" cellspacing="0" align="center" width="10%">
                <tr>
                    <td align="center">
                        <asp:Label ID="lblMsg" runat="server" Text="" CssClass="lblAlert"></asp:Label>
                    </td>
                </tr>
            </table>
            <table class="ContainerWrapper" style="height: 100%;" cellpadding="2" cellspacing="0">
                <tr class="ContainerHeader">
                    <td align="center">
                        MF Collection Entry
                    </td>
                    <asp:Label ID="lblError" runat="server" ForeColor="Red" />
                </tr>
                <tr>
                    <td class="ContainerMargin">
                        <table class="Container" cellpadding="0" cellspacing="4" style="width: 100%; height: 100%;"
                            border="0">
                            <tr>
                                <td align="center">
                                    <table style="width: 40%; height: 35%;" border="0" cellpadding="0" cellspacing="0"
                                        bgcolor="#FFFFFF">
                                        <tr>
                                            <td>
                                                <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                            </td>
                                            <td width="100%" background="Images/cureve_03.jpg" align="left">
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
                                                <table cellpadding="0" cellspacing="4" style="width: 100%; height: 100%;" border="0">
                                                    <tbody>
                                                        <tr style="padding-left: 100px">
                                                            <td>
                                                                <asp:Label ID="lblopengltype" runat="server" Text="Vendor Type" Width="105px" CssClass="lbl"
                                                                    ForeColor="Black"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:DropDownList ID="ddlopengltype" runat="server" Width="185px" CssClass="ddl"
                                                                    ToolTip="Open Close Type" AutoPostBack="True" OnSelectedIndexChanged="ddlopengltype_SelectedIndexChanged">
                                                                    <asp:ListItem Value="" Selected="True">---Select---</asp:ListItem>
                                                                    <asp:ListItem Value="Statement_File">Airtel</asp:ListItem>
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblFilename" runat="server" Text="Filename" Width="105px" CssClass="lbl"
                                                                    ForeColor="Black"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:DropDownList ID="ddlFilename" runat="server" Width="185px" CssClass="ddl" ToolTip="Txn Date"
                                                                    AutoPostBack="True" OnSelectedIndexChanged="ddlFilename_SelectedIndexChanged">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblaccno" runat="server" Text="Acc No" Width="105px" CssClass="lbl"
                                                                    ForeColor="Black"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:DropDownList ID="ddlaccno" runat="server" Width="185px" CssClass="ddl" ToolTip="Acc No."
                                                                    AutoPostBack="True" OnSelectedIndexChanged="ddlstmtdate_SelectedIndexChanged">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblbkstdate" runat="server" Text="Statement Date" Width="105px" CssClass="lbl"
                                                                    ForeColor="Black"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:DropDownList ID="ddlstmtdate" runat="server" Width="185px" CssClass="ddl" ToolTip="Statement Date."
                                                                    AutoPostBack="True" OnSelectedIndexChanged="ddlcrtype_SelectedIndexChanged">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblcrtype" runat="server" Text="Credit Type" Width="105px" CssClass="lbl"
                                                                    ForeColor="Black"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:DropDownList ID="ddlcrtype" runat="server" Width="185px" CssClass="ddl" ToolTip="Credit Type."
                                                                    AutoPostBack="True" OnSelectedIndexChanged="ddlCrd_SelectedIndexChanged">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lbldiffrence" runat="server" Text="Amt" Width="105px" CssClass="lbl"
                                                                    ForeColor="Black" Style="display: none;"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtdiffrence" runat="server" Width="185px" CssClass="txt" ToolTip="Credit Amt."
                                                                    AutoPostBack="True" Style="display: none;">
                                                                </asp:TextBox>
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
                                    </table>
                                    <tr>
                                        <td>
                                            <asp:Label ID="b_diff_amt" runat="server" Text="Difference Amount:" CssClass="bold-label"
                                                ForeColor="Black"></asp:Label>
                                        </td>
                                    </tr>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <asp:Panel ID="pnlVirtualForm" runat="server" Visible="false">
                        <asp:Table ID="tblDynamicForm" runat="server">
                        </asp:Table>
                    </asp:Panel>
                </tr>
                <div style="height: auto;">
                    <table style="width: 100%; text-align: center; margin: 25px auto;">
                        <tr>
                            <td>
                                <div style="overflow-x: scroll;">
                                    <asp:UpdatePanel ID="UpdatePanelRoot" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:GridView ID="grvRoot" runat="server" Width="600px" AutoGenerateColumns="False"
                                                GridLines="Vertical" CellPadding="5" CssClass="mGrid" EmptyDataText="No Records Found"
                                                Style="margin: 0 auto; text-align: center; overflow: auto; height: 50px; position: relative;
                                                overflow-y: scroll;" DataKeyNames="ACCOUNT_NUMBER">
                                                <Columns>
                                                    <asp:BoundField DataField="ACCOUNT_NUMBER" HeaderText="Account Number" />
                                                    <asp:BoundField DataField="CREDIT_AMOUNT" HeaderText="STMT AMOUNT" HtmlEncode="false"
                                                        ItemStyle-CssClass="creditAmount" />
                                                    <asp:BoundField DataField="CMS_AMOUNT" HeaderText="CMS Amount" HtmlEncode="false"
                                                        ItemStyle-CssClass="creditAmount" />
                                                    <asp:BoundField DataField="BRANCH_NAME" HeaderText="Branch Name" />
                                                </Columns>
                                                <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                <RowStyle CssClass="td" Wrap="true" />
                                                <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" />
                                                <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                            </asp:GridView>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                    <asp:UpdatePanel ID="UpdatePanelDetails" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <asp:Panel ID="pnlDetails" runat="server" Visible="true">
                                                        <div style="height: 400px; overflow-x: scroll; margin-top: 20px;">
                                                            <asp:GridView ID="grvDetails" runat="server" Width="650px" AutoGenerateColumns="False"
                                                                GridLines="Vertical" CellPadding="5" CssClass="mGrid" EmptyDataText="No Records Found"
                                                                Style="margin: 0 auto; text-align: center; overflow: auto; height: 50px; position: relative;
                                                                overflow-y: scroll;" DataKeyNames="ACCOUNT_NUMBER">
                                                                <Columns>
                                                                    <asp:BoundField DataField="ACCOUNT_NUMBER" HeaderText="Account Number" />
                                                                    <asp:BoundField DataField="CREDIT_AMOUNT" HeaderText="Stmt amount" />
                                                                    <asp:BoundField DataField="CMS_AMOUNT" HeaderText="Cms Amount" HtmlEncode="false"
                                                                        ItemStyle-CssClass="creditAmount" />
                                                                    <asp:BoundField DataField="BRANCH_NAME" HeaderText="Branch Name" />
                                                                    <asp:TemplateField HeaderText="Debit amount">
                                                                        <ItemTemplate>
                                                                            <asp:TextBox ID="txtDebAmount" runat="server" AutoPostBack="false" oninput="updateDifferenceDeb(); updateGridViewStatus(); updateButtonStatus();" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Credit Amount">
                                                                        <ItemTemplate>
                                                                            <asp:TextBox ID="txtAdditionalAmount" runat="server" AutoPostBack="false" oninput="updateDifference(); updateGridViewStatus(); checkButtonVisibility();" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:BoundField DataField="STATUS" HeaderText="Match Status" />
                                                                </Columns>
                                                                <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                <RowStyle CssClass="td" Wrap="true" />
                                                                <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" />
                                                                <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                                            </asp:GridView>
                                                            <asp:Button ID="btnSave" Text="Save" CssClass="bluebtn" runat="server" OnClick="btnAddNew_Click"
                                                                Style="display: none;" />
                                                            <%--<asp:Button ID="btnAdNew" runat="server" Text="Save" CssClass="bluebtn" BackColor="transparent" BorderStyle="None" BorderColor="transparent" Visible="false" />--%>
                                                        </div>
                                                    </asp:Panel>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                            </td>
                        </tr>
                    </table>
                </div>
            </table>
            </td> </tr> </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
