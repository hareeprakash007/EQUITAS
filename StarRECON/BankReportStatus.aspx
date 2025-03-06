<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="BankReportStatus.aspx.cs" Inherits="StarRECON.BankConfigurationStatus" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <style>
        .searchTextBox
        {
            margin-right: 30px; /* Adjust the value as needed */
        }
        .searchButton
        {
            /* You can add additional styles here if needed */
        }
    </style>
    <script type="text/javascript" language="javascript">
        function pageLoad() {

            $("#<%= btnUpdate.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= ddlReportName1.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please select the Report Name' + '\n';
                    Count++;
                }
                if ($('#<%=ddltxn_type1.ClientID %>').val() == "0") {
                    Msg = Msg + Count + '.Please Select the Transaction Type..!' + '\n';
                    Count++;
                }

                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else

                    return true;

            });


            function disableautocompletion(id) {
                var catchControl = document.getElementById(id);
                catchControl.setAttribute("autocomplete", "off");
            }

        }

        function pageLoad() {
            $("#<%= btnSave.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= ddlFinancialId2.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please select the Financial' + '\n';
                    Count++;
                }
                if ($('#<%=ddltxn_type2.ClientID %>').val() == "0") {
                    Msg = Msg + Count + '.Please Select the Transaction Type..!' + '\n';
                    Count++;
                }
                if ($("#<%= ddlStatus2.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please select the Status.' + '\n';
                    Count++;
                }
                if ($("#<%= ddlReportName2.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please select the Report  Name' + '\n';
                    Count++;
                }
                if ($("#<%= txtSubject2.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter the Subject.' + '\n';
                    Count++;
                }
                if ($("#<%= txtbody2.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter the Mail Body.' + '\n';
                    Count++;
                }
                if ($("#<%= txtToMailAddress2.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter the ToMailAddress.' + '\n';
                    Count++;
                }
                function ValidateEmail(inputText) {
                    var mailformat = /^\w+([\.-]?\w+)*@\w+([\.-]?\w+)*(\.\w{2,3})+$/;
                    if (inputText.value.match(mailformat)) {
                        document.form1.text1.focus();
                        return true;
                    }
                    else {
                        alert("You have entered an invalid email address!");
                        document.form1.text1.focus();
                        return false;
                    }
                }

                if ($("#<%= txtCCMailAddress2.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter the CCMailAddress.' + '\n';
                    Count++;
                }
                function ValidateEmail(inputText) {
                    var mailformat = /^\w+([\.-]?\w+)*@\w+([\.-]?\w+)*(\.\w{2,3})+$/;
                    if (inputText.value.match(mailformat)) {
                        document.form1.text1.focus();
                        return true;
                    }
                    else {
                        alert("You have entered an invalid email address!");
                        document.form1.text1.focus();
                        return false;
                    }
                }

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

        function validate(form_id, email) {

            var reg = /^([A-Za-z0-9_\-\.])+\@([A-Za-z0-9_\-\.])+\.([A-Za-z]{2,4})$/;
            var address = document.forms[form_id].elements[email].value;
            if (!reg.test(address)) {
                alert('Invalid Email Address');
                return false;
            }
        }
        function Search_Gridview(strKey) {
            var strGV = '<%= gvBankMailConfig.ClientID %>'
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
        function pageLoad() {
            $("#<%=gvBankMailConfig.ClientID%> input[id*='cb_All']:checkbox").click(function () {
                var cbAll_checked = $(this).prop("checked");
                $("#<%=gvBankMailConfig.ClientID%> input[id*='cb_ind']:checkbox").prop('checked', cbAll_checked);
            });


            $("#<%= txtfiledate.ClientID %>").unbind();
            $("#<%= txtfiledate.ClientID %>").datepicker();
            $("#<%= txtfiledate.ClientID %>").keypress(function (event) { event.preventDefault(); });
            $("#<%= btnFetch.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                //                if ($("#<%= txtfiledate.ClientID %>").val() == "")  {
                //                    Msg = Msg + Count + '. Please Select the Date.' + '\n';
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
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table border="0" cellpadding="0" cellspacing="0" align="center" width="100%">
                <tr>
                    <%--     <td align="center">
                        <asp:Label ID="lblMsg" Visible="false" Text="Note: ToMail & CCMail Use More Than One Mail ID,Please Give Comma(,) Seperator"
                            runat="server" CssClass="lbl" Height="30px" Width="861px" Font-Bold="True" Font-Size="13pt"
                            ForeColor="RED"></asp:Label>
                    </td>--%>
                </tr>
            </table>
            <table style="height: 100%; width: 95%;">
                <tr>
                    <td>
                        <%-- <div id="Div1" runat="server" style="position: absolute; top: 100px; left: 300px;
                width: 1000px; height: 40px;" align="center">--%>
                        <%--  <div id="divMsg" runat="server" style="position: absolute; top: 130px; left: 340px;
                                width: 600px; height: 40px;" align="center">
                                <table align="center">
                                    <tr>
                                        <td align="center">
                                            <asp:Label ID="lblMsg" Visible="false" runat="server" Text="test" CssClass="lbl" 
                                                Height="30px" Width="861px" Font-Bold="True" Font-Size="13pt" ForeColor="Green"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </div>--%>
                    </td>
                </tr>
                <tr>
                    <td style="width: 100%;" align="center">
                        <div style="width: 100%; height: 100%;">
                            <ajaxToolkit:TabContainer ID="ajaxTabContainer" CssClass="fancy fancy-blue" runat="server">
                                <ajaxToolkit:TabPanel ID="AjaxTabPanelFileId" runat="server">
                                    <HeaderTemplate>
                                        Bank Status Configuration
                                    </HeaderTemplate>
                                    <ContentTemplate>
                                        <asp:Panel ID="PnlFileId" Height="540px" runat="server">
                                            <center>
                                                <br />
                                                <br />
                                                <br />
                                                <br />
                                                <table border="0" cellpadding="0" style="height: 60%; width: 30%;" cellspacing="0"
                                                    bgcolor="#FFFFFF">
                                                    <tr>
                                                        <td>
                                                            <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                        </td>
                                                        <td background="Images/cureve_03.jpg" align="left" width="100%">
                                                            <div class="subTitle">
                                                                Bank Status Details</div>
                                                        </td>
                                                        <asp:TextBox ID="txtSearch" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                            CssClass="txt" ToolTip="Remarks" Placeholder="Search Report Name" MaxLength="300"></asp:TextBox>
                                                        <font style="font-weight: bold; font-size: 11px; font-family: Verdana;"></font>
                                                        <asp:Button ID="btnSearch" runat="server" CssClass="bluebtn" BackColor="transparent"
                                                            BorderStyle="None" BorderColor="transparent" cellpadding="2" cellspacing="0"
                                                            Text="Search" OnClick="btnSearch_Click" />
                                                        <td>
                                                            <img src="Images/cureve_05.jpg" width="14" height="25" alt="">
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td height="100%" background="Images/cureve_06.jpg" valign="top">
                                                            <img src="Images/cureve_06.jpg" width="10" height="1" alt="">
                                                        </td>
                                                        <td align="center">
                                                            <table>
                                                               
                                                               
                                                                 <tr>
                                                                    <td style="width: 50%; padding-left: 25px;">
                                                                        <asp:Label ID="Label3" runat="server" Text="Report Name" CssClass="lbl"></asp:Label>
                                                                    </td>
                                                                    <td style="width: 60%;">
                                                                        <asp:DropDownList ID="ddlReportName1" OnSelectedIndexChanged="ddlReportName_SelectedIndexChanged1"
                                                                            runat="server" CssClass="ddl" ToolTip="Status" AutoPostBack="True">
                                                                        </asp:DropDownList>
                                                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                            * </font>
                                                                    </td>
                                                                </tr>
                                                                 <tr>
                                                                    <td style="width: 50%; padding-left: 25px;">
                                                                        <asp:Label ID="Label6" runat="server" Text="Transaction Type" CssClass="lbl"></asp:Label>
                                                                    </td>
                                                                    <td style="width: 40%;">
                                                                        <asp:DropDownList ID="ddltxn_type1" OnSelectedIndexChanged="ddltxn_type_SelectedIndexChanged1"
                                                                            runat="server" CssClass="ddl" ToolTip="Status" AutoPostBack="True">
                                                                        </asp:DropDownList>
                                                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                            * </font>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td style="padding-left: 25px;">
                                                                        <asp:Label ID="lblRemark1" runat="server" Text="Mail Path" Visible="true" CssClass="lbl"></asp:Label>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtMailPath1" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                            CssClass="txt" ToolTip="Remarks" TextMode="MultiLine" MaxLength="300"></asp:TextBox><font
                                                                                style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;"> *
                                                                            </font>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td style="padding-left: 25px;">
                                                                        <asp:Label ID="Label2" runat="server" CssClass="lbl" Text="Report Mail Send"></asp:Label>
                                                                    </td>
                                                                    <td>
                                                                        <asp:RadioButtonList ID="rblBankStatus1" runat="server" CssClass="rbl" ToolTip="BANK"
                                                                            RepeatDirection="Horizontal">
                                                                            <asp:ListItem Text="YES" Value="Y" Selected="True"></asp:ListItem>
                                                                            <asp:ListItem Text="NO" Value="N"></asp:ListItem>
                                                                        </asp:RadioButtonList>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td style="padding-left: 25px;">
                                                                        <asp:Label ID="Label20" runat="server" CssClass="lbl" Text=" Issuer Acquirer"></asp:Label>
                                                                    </td>
                                                                    <td>
                                                                        <asp:RadioButtonList ID="lblISSACQ" runat="server" CssClass="rbl" ToolTip="BANK"
                                                                            RepeatDirection="Horizontal" ClientIDMode="Static">
                                                                            <asp:ListItem Text="YES" Value="Y" Selected="True"></asp:ListItem>
                                                                            <asp:ListItem Text="NO" Value="N"></asp:ListItem>
                                                                        </asp:RadioButtonList>
                                                                    </td>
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
                                                    <tr>
                                                        <td colspan="3" align="center">
                                                            <asp:Button ID="btnNew" runat="Server" Text="New" CssClass="bluebtn" BackColor="transparent"
                                                                OnClick="btnNew_Click" BorderStyle="None" BorderColor="transparent"></asp:Button>
                                                            <%--                    <asp:Button ID="btnSave" runat="Server" Text="Save" CssClass="bluebtn" BackColor="transparent"
                        OnClick="btnSave_Click" BorderStyle="None" BorderColor="transparent"></asp:Button>--%>
                                                            <asp:Button ID="btnUpdate" runat="Server" Text="Update" CssClass="bluebtn" BackColor="transparent"
                                                                OnClick="btnUpdate_Click" BorderStyle="None" BorderColor="transparent"></asp:Button>
                                                            <asp:Button ID="btnCancel" runat="Server" Text="Cancel" CssClass="redbtnbig" BackColor="transparent"
                                                                OnClick="btnCancel_Click" BorderStyle="None" BorderColor="transparent"></asp:Button>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td colspan="3" align="center">
                                                            <div id="BankGrid" style="overflow: auto; position: relative; width: 1100px; height: 200px;
                                                                text-align: left;">
                                                                <asp:GridView ID="gvBankStatus" runat="server" Width="1100px" AutoGenerateColumns="False"
                                                                    GridLines="Vertical" CellPadding="5" CssClass="mGrid" OnSelectedIndexChanged="gvBankStatus_SelectedIndexChanged"
                                                                    EmptyDataText="No Records Found" OnRowDataBound="gvBankStatus_RowDataBound">
                                                                    <Columns>
                                                                        <asp:BoundField DataField="REPORT_NAME" SortExpression="REPORT_NAME" Visible="true"
                                                                            HeaderText="REPORT NAME"></asp:BoundField>
                                                                        <asp:BoundField DataField="TXN_TYPE" SortExpression="TXN_TYPE" HeaderText="TXN TYPE">
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="MAIL_PATH" SortExpression="MAIL_PATH" HeaderText="MAIL_PATH">
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="SEND_MAIL" SortExpression="SEND_MAIL" HeaderText="SEND MAIL">
                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:BoundField DataField="ISSUER_ACQUIRER" SortExpression="ISSUER_ACQUIRER" HeaderText="Issuer Acquirer">
                                                                            <ItemStyle Wrap="true"></ItemStyle>
                                                                        </asp:BoundField>
                                                                        <asp:CommandField ShowSelectButton="true" ItemStyle-ForeColor="black" ItemStyle-HorizontalAlign="Center"
                                                                            ItemStyle-VerticalAlign="Middle" HeaderText="Select For Edit"></asp:CommandField>
                                                                        <%--   <asp:CommandField ShowSelectButton="true" HeaderText="Select For Edit">
                                            <ItemStyle Wrap="true" ForeColor="black" HorizontalAlign="Center" VerticalAlign="Middle">
                                            </ItemStyle>
                                        </asp:CommandField>--%>
                                                                    </Columns>
                                                                    <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                    <RowStyle CssClass="td" Wrap="true" />
                                                                    <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" />
                                                                    <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                                                </asp:GridView>
                                                            </div>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </center>
                                        </asp:Panel>
                                    </ContentTemplate>
                                </ajaxToolkit:TabPanel>
                                <ajaxToolkit:TabPanel ID="AjaxTabPanelFileStructure" runat="server">
                                    <HeaderTemplate>
                                        Bank Details Configuration
                                    </HeaderTemplate>
                                    <ContentTemplate>
                                        <asp:Panel ID="PnlFileStructure" Height="540px" runat="server">
                                            <table align="center" style="width: 100%; height: 100%;">
                                                <tr>
                                                    <td style="width: 2%; height: 40%;">
                                                    </td>
                                                    <td style="width: 96%; height: 40%;" valign="top">
                                                        <table border="0" cellpadding="0" style="height: 100%; width: 100%;" cellspacing="0"
                                                            bgcolor="#FFFFFF">
                                                            <tr>
                                                                <td>
                                                                    <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                                </td>
                                                                <td background="Images/cureve_03.jpg" align="left" width="100%">
                                                                    <div class="subTitle">
                                                                        Bank Details</div>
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
                                                                    <table>
                                                                        <tbody>
                                                                            <tr id="trddlFin" runat="server">
                                                                                <td style="width: 50%; padding-left: 25px;">
                                                                                    <asp:Label ID="Label11" runat="server" Text="Financial Name" CssClass="lbl"></asp:Label>
                                                                                </td>
                                                                                <td>
                                                                                    <asp:DropDownList ID="ddlFinancialId2" TabIndex="2" CssClass="ddl" OnSelectedIndexChanged="ddlFinName_SelectedIndexChanged2"
                                                                                        runat="server" Width="156px" AutoPostBack="true">
                                                                                    </asp:DropDownList>
                                                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                        * </font>
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                            </tr>
                                                                            <tr>
                                                                            </tr>
                                                                            <tr>
                                                                                <td style="width: 50%; padding-left: 25px;">
                                                                                    <asp:Label ID="Label1" runat="server" Text="Transaction Type" CssClass="lbl"></asp:Label>
                                                                                </td>
                                                                                <td style="width: 60%;">
                                                                                    <%-- <asp:DropDownList ID="ddltxn_type" OnSelectedIndexChanged="ddltxn_type_SelectedIndexChanged"ddltxn_type
                                              runat="server" CssClass="ddl" ToolTip="Status" AutoPostBack="True">
                                                <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                                                <asp:ListItem Text="DISPUTE" Value="D"></asp:ListItem>
                                                <asp:ListItem Text="ATM-POS" Value="AP"></asp:ListItem>--%>
                                                                                    <asp:DropDownList ID="ddltxn_type2" OnSelectedIndexChanged="ddltxn_type_SelectedIndexChanged2"
                                                                                        runat="server" CssClass="ddl" ToolTip="Status" AutoPostBack="True">
                                                                                    </asp:DropDownList>
                                                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                        * </font>
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                            </tr>
                                                                            <tr>
                                                                            </tr>
                                                                            <%-- <tr>
                                      <td style="width: 50%; padding-left: 25px;">
                                           <asp:Label ID="Label2" runat="server" Text="Bank Name" CssClass="lbl"></asp:Label>
                                         </td>
                                     <td style="width: 60%;">
                                          <asp:DropDownList ID="ddlBankName" OnSelectedIndexChanged="ddlBankName_SelectedIndexChanged"
                                              runat="server" CssClass="ddl" ToolTip="Status" AutoPostBack="True">
                                             
                                          </asp:DropDownList>
                                          <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                              * </font>
                                      </td>
                                   </tr>--%>
                                                                            <tr>
                                                                            </tr>
                                                                            <tr>
                                                                            </tr>
                                                                            <tr>
                                                                                <td style="width: 50%; padding-left: 25px;">
                                                                                    <asp:Label ID="Label9" runat="server" Text="Subject" CssClass="lbl"></asp:Label>
                                                                                </td>
                                                                                <td>
                                                                                    <asp:TextBox ID="txtSubject2" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                        CssClass="txt" ToolTip="Name" TextMode="MultiLine" MaxLength="300"></asp:TextBox><font
                                                                                            style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;"> *
                                                                                        </font>
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                            </tr>
                                                                            <tr>
                                                                            </tr>
                                                                            <tr>
                                                                                <td style="width: 50%; padding-left: 25px;">
                                                                                    <asp:Label ID="Label10" runat="server" Text="Mail Body" CssClass="lbl"></asp:Label>
                                                                                </td>
                                                                                <td>
                                                                                    <asp:TextBox ID="txtbody2" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                        CssClass="txt" ToolTip="Name" TextMode="MultiLine" MaxLength="300"></asp:TextBox><font
                                                                                            style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;"> *
                                                                                        </font>
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                            </tr>
                                                                            <tr>
                                                                            </tr>
                                                                            <tr>
                                                                                <tr>
                                                                                    <td style="width: 50%; padding-left: 25px;">
                                                                                        <asp:Label ID="Label4" runat="server" Text="To Mail Address" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtToMailAddress2" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                            CssClass="txt" ToolTip="Name" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
                                                                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                            * </font>
                                                                                        <asp:HiddenField ID="HiddenField1" runat="server" />
                                                                                        <asp:RegularExpressionValidator ID="valRegExEmail" runat="server" ControlToValidate="txtToMailAddress2"
                                                                                            Display="None" ErrorMessage="Please give a valid email address" ValidationGroup="StaffAddValidation"
                                                                                            ValidationExpression="^[a-zA-Z][\w\.-]*[a-zA-Z0-9]@[a-zA-Z0-9][\w\.-]*[a-zA-Z0-9]\.[a-zA-Z\.][a-zA-Z]{1,3}$"></asp:RegularExpressionValidator>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td style="width: 50%; padding-left: 25px;">
                                                                                        <asp:Label ID="Label5" runat="server" Text="CC Mail Address" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtCCMailAddress2" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                            CssClass="txt" ToolTip="Name" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
                                                                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                            * </font>
                                                                                        <asp:HiddenField ID="HiddenField3" runat="server" />
                                                                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator5" runat="server" ControlToValidate="txtCCMailAddress2"
                                                                                            Display="None" ErrorMessage="Please give a valid email address" ValidationGroup="StaffAddValidation"
                                                                                            ValidationExpression="^[a-zA-Z][\w\.-]*[a-zA-Z0-9]@[a-zA-Z0-9][\w\.-]*[a-zA-Z0-9]\.[a-zA-Z\.][a-zA-Z]{1,3}$"></asp:RegularExpressionValidator>
                                                                                    </td>
                                                                                </tr>
                                                                                <%--                <tr>
                                                                                    <td style="width: 50%; padding-left: 25px;">
                                                                                        <asp:Label ID="Label5" runat="server" Text="CC Mail Address" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtCCMailAddress2" runat="server" Style="text-transform: uppercase;"
                                                                                            AutoCompleteType="Disabled" ToolTip="Remarks" onclick="ValidateEmail(this)" onfocus="disableautocompletion(this.id);"
                                                                                            MaxLength="300" Width="200px" TextMode="MultiLine"></asp:TextBox>
                                                                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                            * </font>
                                                                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtCCMailAddress2"
                                                                                            Display="None" ErrorMessage="Please give a valid email address" ValidationGroup="StaffAddValidation"
                                                                                            ValidationExpression="^[a-zA-Z][\w\.-]*[a-zA-Z0-9]@[a-zA-Z0-9][\w\.-]*[a-zA-Z0-9]\.[a-zA-Z\.][a-zA-Z]{1,3}$"></asp:RegularExpressionValidator>
                                                                                    </td>
                                                                                </tr>--%>
                                                                                <tr>
                                                                                </tr>
                                                                                <tr>
                                                                                </tr>
                                                                                <td style="width: 50%; padding-left: 25px;">
                                                                                    <asp:Label ID="Label8" runat="server" Text="Report Name" CssClass="lbl"></asp:Label>
                                                                                </td>
                                                                                <td style="width: 60%;">
                                                                                    <asp:DropDownList ID="ddlReportName2" OnSelectedIndexChanged="ddlReportName_SelectedIndexChanged1"
                                                                                        runat="server" CssClass="ddl" ToolTip="Status" AutoPostBack="True">
                                                                                    </asp:DropDownList>
                                                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                        * </font>
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                            </tr>
                                                                            <tr>
                                                                            </tr>
                                                                            <tr>
                                                                                <td style="width: 50%; padding-left: 25px;">
                                                                                    <asp:Label ID="Label7" runat="server" Text="Status" CssClass="lbl"></asp:Label>
                                                                                </td>
                                                                                <td style="width: 40%;">
                                                                                    <asp:DropDownList ID="ddlStatus2" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged"
                                                                                        runat="server" CssClass="ddl" ToolTip="Status" AutoPostBack="True">
                                                                                        <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                                                                                        <asp:ListItem Text="ACTIVE" Value="A"></asp:ListItem>
                                                                                        <asp:ListItem Text="INACTIVE" Value="I"></asp:ListItem>
                                                                                    </asp:DropDownList>
                                                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                        * </font>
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
                                                                <td colspan="3" align="center">
                                                                    <asp:Button ID="Button1" runat="Server" Text="New" CssClass="bluebtn" BackColor="transparent"
                                                                        OnClick="btnNew_Click1" BorderStyle="None" BorderColor="transparent"></asp:Button>
                                                                    <asp:Button ID="btnSave" runat="Server" Text="Save" CssClass="bluebtn" BackColor="transparent"
                                                                        OnClick="btnSave_Click1" BorderStyle="None" BorderColor="transparent"></asp:Button>
                                                                    <asp:Button ID="Button2" runat="Server" Text="Update" CssClass="bluebtn" BackColor="transparent"
                                                                        OnClick="btnUpdate_Click1" BorderStyle="None" BorderColor="transparent"></asp:Button>
                                                                    <asp:Button ID="Button3" runat="Server" Text="Cancel" CssClass="redbtnbig" BackColor="transparent"
                                                                        OnClick="btnCancel_Click1" BorderStyle="None" BorderColor="transparent"></asp:Button>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                    <td style="width: 2%; height: 40%;">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="3" align="center">
                                                        <div id="gvReportConfig" style="overflow: auto; position: relative; width: 1100px;
                                                            height: 200px; text-align: left;">
                                                            <asp:GridView ID="gvBankReportConfig" runat="server" Width="1100px" AutoGenerateColumns="False"
                                                                GridLines="Vertical" CellPadding="5" CssClass="mGrid" OnSelectedIndexChanged="gvBankReportConfig_SelectedIndexChanged"
                                                                EmptyDataText="No Records Found" OnRowDataBound="gvBankReportConfig_RowDataBound">
                                                                <Columns>
                                                                    <asp:BoundField DataField="FIN_ID" SortExpression="FIN_ID" Visible="true" HeaderText="FIN ID">
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="TXN_TYPE" SortExpression="TXN_TYPE" HeaderText="TXN TYPE">
                                                                    </asp:BoundField>
                                                                    <%-- <asp:BoundField DataField="BANK_NAME" SortExpression="BANK_NAME" HeaderText="BANK NAME">
                                        </asp:BoundField> --%>
                                                                    <asp:BoundField DataField="TO_MAIL_ADDRESS" SortExpression="TO_MAIL_ADDRESS" HeaderText="TOMAIL_ADDRESS">
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="CC_MAIL_ADDRESS" SortExpression="CC_MAIL_ADDRESS" HeaderText="CCMAIL_ADDRESS">
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="SUBJECT" SortExpression="Subject" HeaderText="SUBJECT">
                                                                        <ItemStyle Wrap="true"></ItemStyle>
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="MAILBODY" SortExpression="MAILBODY" HeaderText="MAILBODY">
                                                                        <ItemStyle Wrap="true"></ItemStyle>
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="REPORT_NAME" SortExpression="REPORT_NAME" HeaderText="REPORT NAME">
                                                                        <ItemStyle Wrap="true"></ItemStyle>
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="STATUS" SortExpression="STATUS" HeaderText="STATUS">
                                                                        <ItemStyle Wrap="true"></ItemStyle>
                                                                    </asp:BoundField>
                                                                    <%--   <asp:CommandField ShowSelectButton="true" ItemStyle-ForeColor="black" ItemStyle-HorizontalAlign="Center"
                                                    ItemStyle-VerticalAlign="Middle" HeaderText="Select For Edit"></asp:CommandField>--%>
                                                                    <asp:CommandField ShowSelectButton="true" HeaderText="Select For Edit">
                                                                        <ItemStyle Wrap="true" ForeColor="black" HorizontalAlign="Center" VerticalAlign="Middle">
                                                                        </ItemStyle>
                                                                    </asp:CommandField>
                                                                </Columns>
                                                                <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                <RowStyle CssClass="td" Wrap="true" />
                                                                <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" />
                                                                <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                                            </asp:GridView>
                                                        </div>
                                                    </td>
                                                </tr>
                                            </table>
                                        </asp:Panel>
                                    </ContentTemplate>
                                </ajaxToolkit:TabPanel>
                                <ajaxToolkit:TabPanel ID="TabPanel1" runat="server">
                                    <HeaderTemplate>
                                        Send Mail to Banks
                                    </HeaderTemplate>
                                    <ContentTemplate>
                                        <asp:Panel ID="Panel1" Height="540px" runat="server">
                                            <table align="center" style="width: 100%; height: 100%;">
                                                <tr>
                                                    <td style="width: 2%; height: 40%;">
                                                    </td>
                                                    <td style="width: 96%; height: 40%;" valign="top">
                                                        <table border="0" cellpadding="0" style="height: 100%; width: 100%;" cellspacing="0"
                                                            bgcolor="#FFFFFF">
                                                            <tr>
                                                                <td>
                                                                    <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                                </td>
                                                                <td background="Images/cureve_03.jpg" align="left" width="100%">
                                                                    <div class="subTitle">
                                                                        Send Mail Bank Details</div>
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
                                                                    <table>
                                                                        <tbody>
                                                                            <tr id="tr1" runat="server">
                                                                                <td style="width: 50%; padding-left: 25px;">
                                                                                    <asp:Label ID="Label12" runat="server" Text="Financial Name" CssClass="lbl"></asp:Label>
                                                                                </td>
                                                                                <td>
                                                                                    <asp:DropDownList ID="ddlFinancialId3" TabIndex="2" CssClass="ddl" OnSelectedIndexChanged="ddlFinName_SelectedIndexChanged3"
                                                                                        runat="server" Width="156px" AutoPostBack="true">
                                                                                    </asp:DropDownList>
                                                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                        * </font>
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td style="width: 50%; padding-left: 25px;">
                                                                                    <asp:Label ID="Label13" runat="server" Text="Transaction Type" CssClass="lbl"></asp:Label>
                                                                                </td>
                                                                                <td style="width: 60%;">
                                                                                    <%-- <asp:DropDownList ID="ddltxn_type" OnSelectedIndexChanged="ddltxn_type_SelectedIndexChanged"
                                                              runat="server" CssClass="ddl" ToolTip="Status" AutoPostBack="True">
                                                                <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                                                                <asp:ListItem Text="DISPUTE" Value="D"></asp:ListItem>
                                                                <asp:ListItem Text="ATM-POS" Value="AP"></asp:ListItem>--%>
                                                                                    <asp:DropDownList ID="ddltxn_type3" OnSelectedIndexChanged="ddltxn_type_SelectedIndexChanged3"
                                                                                        runat="server" CssClass="ddl" ToolTip="Status" AutoPostBack="True">
                                                                                    </asp:DropDownList>
                                                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                        * </font>
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td style="width: 50%; padding-left: 25px;">
                                                                                    <asp:Label ID="Label14" runat="server" Text="Report Name" CssClass="lbl"></asp:Label>
                                                                                </td>
                                                                                <td style="width: 60%;">
                                                                                    <asp:DropDownList ID="ddlReportName3" OnSelectedIndexChanged="ddlReportName_SelectedIndexChanged3"
                                                                                        runat="server" CssClass="ddl" ToolTip="Status" AutoPostBack="True">
                                                                                        <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                                                                                    </asp:DropDownList>
                                                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                        * </font>
                                                                                </td>
                                                                            </tr>
                                                                            <%--<tr>
                                                      <td style="width: 50%; padding-left: 25px;">
                                                                                <asp:Label ID="Label11" runat="server" Text="Bank Name" CssClass="lbl"></asp:Label>
                                                         </td>
                                                     <td style="width: 60%;">
                                                          <asp:DropDownList ID="ddlbankname" OnSelectedIndexChanged="ddlbankname_SelectedIndexChanged"
                                                              runat="server" CssClass="ddl" ToolTip="Status" AutoPostBack="True">
                                                                <asp:ListItem Text="---All---" Value="0"></asp:ListItem>
                                                          </asp:DropDownList>
                                                          <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                              * </font>
                                                      </td>
                                                    </tr>--%>
                                                                            <tr>
                                                                                <td style="width: 50%; padding-left: 25px;">
                                                                                    <asp:Label ID="Label15" runat="server" Text="Subject" CssClass="lbl"></asp:Label>
                                                                                </td>
                                                                                <td>
                                                                                    <asp:TextBox ID="txtSubject3" runat="server" Style="font-size: 11px; font-family: Verdana;"
                                                                                        AutoCompleteType="Disabled" ToolTip="Remarks" onfocus="disableautocompletion(this.id);"
                                                                                        MaxLength="300" TextMode="MultiLine"></asp:TextBox><font style="color: Red; font-weight: bold;
                                                                                            font-size: 11px; font-family: Verdana;"> * </font>
                                                                                    <%--                                            <asp:TextBox ID="txtSubject" runat="server" AutoCompleteType="Disabled" CssClass="txt" onfocus="disableautocompletion(this.id);"
                                                Style="text-transform: uppercase" TabIndex="3" Width="150px"></asp:TextBox>
                                            <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                * </font>--%>
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td style="width: 50%; padding-left: 25px;">
                                                                                    <asp:Label ID="Label16" runat="server" Text="Mail Body" CssClass="lbl"></asp:Label>
                                                                                </td>
                                                                                <td>
                                                                                    <asp:TextBox ID="txtbody3" runat="server" Style="font-size: 11px; font-family: Verdana;"
                                                                                        AutoCompleteType="Disabled" ToolTip="Remarks" onfocus="disableautocompletion(this.id);"
                                                                                        MaxLength="300" TextMode="MultiLine"></asp:TextBox><font style="color: Red; font-weight: bold;
                                                                                            font-size: 11px; font-family: Verdana;"> * </font>
                                                                                    <%--  <asp:TextBox ID="txtbody" runat="server" AutoCompleteType="Disabled" CssClass="txt" onfocus="disableautocompletion(this.id);"
                                                Style="text-transform: uppercase" TabIndex="3" Width="150px"></asp:TextBox>
                                            <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                * </font>--%>
                                                                                </td>
                                                                            </tr>
                                                                            <%--        <asp:ImageButton ID="imagebutton1" runat="server" AlternateText="ImageButton 1" ImageAlign="left"
                                                                                Height="20px" ToolTip="Update" Width="20px" ImageUrl="~/Images/Update.png" OnClick="ImageButton_Click" />--%>
                                                                            <tr>
                                                                                <td style="width: 50%; padding-left: 25px;">
                                                                                    <asp:Label ID="Label17" runat="server" Text="To Mail Address" CssClass="lbl"></asp:Label>
                                                                                </td>
                                                                                <td>
                                                                                    <asp:TextBox ID="txtToMailAddress3" runat="server" Style="font-size: 11px; font-family: Verdana;
                                                                                        text-transform: uppercase;" AutoCompleteType="Disabled" ToolTip="Remarks" onclick="ValidateEmail(this)"
                                                                                        onfocus="disableautocompletion(this.id);" MaxLength="300" TextMode="MultiLine"></asp:TextBox><font
                                                                                            style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;"> *
                                                                                        </font>
                                                                                    <asp:HiddenField ID="HiddenField2" runat="server" />
                                                                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="txtToMailAddress3"
                                                                                        Display="None" ErrorMessage="Please give a valid email address" ValidationGroup="StaffAddValidation"
                                                                                        ValidationExpression="^[a-zA-Z][\w\.-]*[a-zA-Z0-9]@[a-zA-Z0-9][\w\.-]*[a-zA-Z0-9]\.[a-zA-Z\.][a-zA-Z]{1,3}$"></asp:RegularExpressionValidator>
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td style="width: 50%; padding-left: 25px;">
                                                                                    <asp:Label ID="Label18" runat="server" Text="CC Mail Address" CssClass="lbl"></asp:Label>
                                                                                </td>
                                                                                <td>
                                                                                    <asp:TextBox ID="txtCCMailAddress3" runat="server" Style="text-transform: uppercase;
                                                                                        font-size: 11px; font-family: Verdana;" AutoCompleteType="Disabled" ToolTip="Remarks"
                                                                                        onclick="ValidateEmail(this)" onfocus="disableautocompletion(this.id);" MaxLength="300"
                                                                                        TextMode="MultiLine"></asp:TextBox>
                                                                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ControlToValidate="txtCCMailAddress3"
                                                                                        Display="None" ErrorMessage="Please give a valid email address" ValidationGroup="StaffAddValidation"
                                                                                        ValidationExpression="^[a-zA-Z][\w\.-]*[a-zA-Z0-9]@[a-zA-Z0-9][\w\.-]*[a-zA-Z0-9]\.[a-zA-Z\.][a-zA-Z]{1,3}$"></asp:RegularExpressionValidator>
                                                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                        * </font>
                                                                                    <%--  <asp:HiddenField ID="HiddenField2" runat="server" />--%>
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td style="width: 50%; padding-left: 25px;">
                                                                                    <asp:Label ID="Label19" runat="server" Text="Mail Path" CssClass="lbl"></asp:Label>
                                                                                </td>
                                                                                <td>
                                                                                    <asp:TextBox ID="txtMailpath3" runat="server" Style="text-transform: uppercase; font-size: 11px;
                                                                                        font-family: Verdana;" AutoCompleteType="Disabled" ToolTip="Remarks" onclick="ValidateEmail(this)"
                                                                                        onfocus="disableautocompletion(this.id);" MaxLength="300" TextMode="MultiLine"></asp:TextBox>
                                                                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator4" runat="server" ControlToValidate="txtMailpath3"
                                                                                        Display="None" ValidationGroup="StaffAddValidation"></asp:RegularExpressionValidator>
                                                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                        * </font>
                                                                                    <%--  <asp:HiddenField ID="HiddenField2" runat="server" />--%>
                                                                                </td>
                                                                            </tr>
                                                                            <%-- <tr>
                                                                                <td style="width: 50%; padding-left: 25px;">
                                                                                    <asp:Label ID="Label20" runat="server" Text="Settlement Value" CssClass="lbl" />
                                                                                </td>
                                                                                <td>
                                                                                    <asp:TextBox ID="txtFsettlementvalue" runat="server" AutoCompleteType="Disabled"
                                                                                        onfocus="disableautocompletion(this.id);" CssClass="txt" ToolTip="Settlement"></asp:TextBox><font
                                                                                            style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;"> *
                                                                                        </font>
                                                                                </td>
                                                                            </tr>--%>
                                                                            <tr>
                                                                                <td style="width: 50%; padding-left: 25px;">
                                                                                    <asp:Label ID="Label21" runat="server" Text="Date" CssClass="lbl" />
                                                                                </td>
                                                                                <td>
                                                                                    <asp:TextBox ID="txtfiledate" runat="server" CssClass="txt" AutoCompleteType="Disabled"
                                                                                        onfocus="disableautocompletion(this.id);" ToolTip="Date"></asp:TextBox><font style="color: Red;
                                                                                            font-weight: bold; font-size: 11px; font-family: Verdana;"> * </font>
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
                                                                <td colspan="3" align="center">
                                                                    <asp:Button ID="btnFetch" runat="Server" Text="Fetch" CssClass="bluebtn" BackColor="transparent"
                                                                        OnClick="btnFetch_Click" BorderStyle="None" BorderColor="transparent"></asp:Button>
                                                                    <asp:Button ID="btnSendMail" runat="Server" Text="Send Mail" CssClass="bluebtn" BackColor="transparent"
                                                                        OnClick="btnSendMail_Click" BorderStyle="None" BorderColor="transparent"></asp:Button>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                    <td style="width: 2%; height: 40%;">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="3" align="center">
                                                        <div id="Div1" style="overflow: auto; position: relative; width: 800px; height: 200px;
                                                            text-align: left;">
                                                          <asp:GridView ID="gvBankMailConfig" runat="server" Width="800px" AutoGenerateColumns="False"
                                            GridLines="Vertical" CellPadding="1" CssClass="mGrid" OnSelectedIndexChanged="gvBankMailConfig_SelectedIndexChanged"
                                            EmptyDataText="No Records Found" OnRowDataBound="gvBankMailConfig_RowDataBound" OnRowCommand="gvBankMailConfig_RowCommand">
                                            <Columns>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                             <asp:CheckBox ID="cb_ind" runat="server"/>
                                                      </ItemTemplate>
                                                      <HeaderTemplate>
                                                           <asp:CheckBox ID="cb_All" runat="server"/>
                                                     </HeaderTemplate>
                                                 </asp:TemplateField>
                                          <asp:BoundField DataField="FILE_NAME" SortExpression="FILE_NAME" HeaderText="FILE_NAME">
                                       </asp:BoundField>
                                   <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:Button ID="btnDownload" Text="Download" runat="server" CommandName="Download"
                                        CommandArgument="<%# Container.DataItemIndex %>" />
                                </ItemTemplate>
                            </asp:TemplateField>
                                                                    
                                                                </Columns>
                                                                <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                <RowStyle CssClass="td" Wrap="true" />
                                                                <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" />
                                                                <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                                            </asp:GridView>
                                                        </div>
                                                    </td>
                                                </tr>
                                            </table>
                                            
                                        </asp:Panel>
                                        <Triggers>
            <asp:PostBackTrigger ControlID="gvBankMailConfig"></asp:PostBackTrigger>
            </Triggers>
                                        
                                    </ContentTemplate>
                                     
                                </ajaxToolkit:TabPanel>
                                <ajaxToolkit:TabPanel ID="TabPanel2" runat="server">
                                    <HeaderTemplate>
                                        Extraxt Path Files
                                    </HeaderTemplate>
                                    <ContentTemplate>
                                        <asp:Panel ID="Panel2" Height="400px" runat="server">
                                            <table align="center" style="width: 100%; height: 100%;">
                                                <tr>
                                                    <td colspan="3" align="center">
                                                        <div id="Div2" style="overflow: auto; position: relative; width: 800px; height: 200px;
                                                            text-align: left;">
                                                            <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                                                <ContentTemplate>
                                                                    <asp:DropDownList ID="ddlPaymentMethod"  runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlPaymentMethod_SelectedIndexChanged">
                                                                        <asp:ListItem Text="SELECT PRODUCT" Value=""></asp:ListItem>
                                                                        <asp:ListItem Text="UPI" Value="UPI"></asp:ListItem>
                                                                        <asp:ListItem Text="IMPS" Value="IMPS"></asp:ListItem>
                                                                        <asp:ListItem Text="NEFT" Value="NEFT"></asp:ListItem>
                                                                        <asp:ListItem Text="RTGS" Value="RTGS"></asp:ListItem>
                                                                    </asp:DropDownList>
                                                                    <asp:FileUpload ID="FileUpload1" runat="server" />
                                                                    <asp:Button ID="btnMoveFile" runat="server" Text="Upload" CssClass="bluebtn" BackColor="transparent"
                                                                    BorderStyle="None" BorderColor="transparent" OnClick="btnMoveFile_Click" />
                                                                    <asp:Label ID="lblMessage" runat="server" Text=""></asp:Label>
                                                                </ContentTemplate>
                                                                <Triggers>
                                                                    <asp:PostBackTrigger ControlID="btnMoveFile" />
                                                                </Triggers>
                                                            </asp:UpdatePanel>
                                                            <br />
                                                            <br />
                                                            <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                                                <ContentTemplate>
                                                                    <asp:GridView ID="gvFiles" runat="server" Width="1100px" AutoGenerateColumns="False"  GridLines="Vertical" CellPadding="5" CssClass="mGrid" OnRowCommand="gvFiles_RowCommand">
                                                                        <Columns>
                                                                            <asp:BoundField DataField="FileName" HeaderText="File Name" />
                                                                            <asp:BoundField DataField="FileSize" HeaderText="File Size (KB)" />
                                                                            <asp:TemplateField HeaderText="Action">
                                                                                <ItemTemplate>
                                                                                    <asp:LinkButton ID="lnkDownload" runat="server" CommandName="Download" CommandArgument='<%# Eval("FilePath") %>'
                                                                                        Text="Download"></asp:LinkButton>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                        </Columns>
                                                                    </asp:GridView>
                                                                </ContentTemplate>
                                                                <Triggers>
                                                                    <asp:PostBackTrigger ControlID="gvFiles"></asp:PostBackTrigger>
                                                                     
                                                                </Triggers>
                                                            </asp:UpdatePanel>
                                                            <asp:Label ID="Label22" runat="server" Text="" CssClass="message"></asp:Label>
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
            </center>
        </ContentTemplate>

    </asp:UpdatePanel>
</asp:Content>
