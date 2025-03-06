<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="Config_BankMailReport.aspx.cs" Inherits="StarRECON.BankReportAdd" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript" language="javascript">
        function pageLoad() {
            $("#<%= btnSave.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= ddlFinancialId.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please select the Financial' + '\n';
                    Count++;
                }
                if ($('#<%=ddltxn_type.ClientID %>').val() == "0") {
                    Msg = Msg + Count + '.Please Select the Transaction Type..!' + '\n';
                    Count++;
                }
                if ($("#<%= ddlStatus.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please select the Status.' + '\n';
                    Count++;
                }
                if ($("#<%= ddlReportName.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please select the Report  Name' + '\n';
                    Count++;
                }
                if ($("#<%= txtSubject.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter the Subject.' + '\n';
                    Count++;
                }
                if ($("#<%= txtbody.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter the Mail Body.' + '\n';
                    Count++;
                }
                if ($("#<%= txtToMailAddress.ClientID %>").val() == "") {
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

                if ($("#<%= txtCCMailAddress.ClientID %>").val() == "") {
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
        
    </script>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table border="0" cellpadding="0" cellspacing="0" align="center" width="100%">
                <tr>
                    <td align="center">
                        <asp:Label ID="lblMsg" Visible="True" Text="Note: ToMail & CCMail Use More Than One Mail ID,Please Give Comma(,) Seperator" runat="server" CssClass="lbl"
                            Height="30px" Width="861px" Font-Bold="True" Font-Size="13pt" ForeColor="RED"></asp:Label>
                    </td>
                </tr>
            </table>
            <table class="ContainerWrapper" style="height: 100%;" cellpadding="2" cellspacing="0">
                <tr class="ContainerHeader">
                    <td align="center">
                        BANK Details
                    </td>
                </tr>
                <tr>
                    <td class="ContainerMargin">
                        <table class="Container" cellpadding="0" cellspacing="4" style="width: 100%; height: 100%;"
                            border="0">
                            <tr>
                                <td align="center">
                                    <table style="width: 40%; height: 100%;" border="0" cellpadding="0" cellspacing="0"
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
                                  <table>
                                     <tbody>

                                   <tr id="trddlFin" runat="server">

                                         <td style="width: 50%; padding-left: 25px;">
                                                                <asp:Label ID="Label1" runat="server" Text="Financial Name" CssClass="lbl"></asp:Label>
                                         </td>
                                        <td>
                                            <asp:DropDownList ID="ddlFinancialId" TabIndex="2" CssClass="ddl" OnSelectedIndexChanged="ddlFinName_SelectedIndexChanged"
                                                runat="server" Width="156px" AutoPostBack="true">
                                            </asp:DropDownList>
                                             <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                              * </font>
                                        </td>
                                    </tr>
                                     <tr></tr>
                                    <tr></tr>
                                    <tr>
                                      <td style="width: 50%; padding-left: 25px;">
                                                                <asp:Label ID="Label6" runat="server" Text="Transaction Type" CssClass="lbl"></asp:Label>
                                         </td>
                                     <td style="width: 60%;">
                                         <%-- <asp:DropDownList ID="ddltxn_type" OnSelectedIndexChanged="ddltxn_type_SelectedIndexChanged"
                                              runat="server" CssClass="ddl" ToolTip="Status" AutoPostBack="True">
                                                <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                                                <asp:ListItem Text="DISPUTE" Value="D"></asp:ListItem>
                                                <asp:ListItem Text="ATM-POS" Value="AP"></asp:ListItem>--%>
                                                 <asp:DropDownList ID="ddltxn_type" OnSelectedIndexChanged="ddltxn_type_SelectedIndexChanged"
                                              runat="server" CssClass="ddl" ToolTip="Status" AutoPostBack="True">
                                          
                                          </asp:DropDownList>
                                          <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                              * </font>
                                      </td>
                                   </tr>
                                   <tr></tr>
                                    <tr></tr>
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
                                      <tr></tr>
                                    <tr></tr>
                                  
                                    <tr>

                                        <td style="width: 50%; padding-left: 25px;">
                                                                <asp:Label ID="Label9" runat="server" Text="Subject" CssClass="lbl"></asp:Label>
                                         </td>
                                        <td>
                                            <asp:TextBox ID="txtSubject" runat="server" Style= AutoCompleteType="Disabled"
                                            ToolTip="Remarks"  onfocus="disableautocompletion(this.id);"
                                            MaxLength="300" width="200px" TextMode="MultiLine" ></asp:TextBox><font style="color: Red; font-weight: bold;
                                                font-size: 11px; font-family: Verdana;"> * </font>
                                        </td>
                                    </tr>
                                    <tr></tr>
                                    <tr></tr>
                                    <tr>

                                        <td style="width: 50%; padding-left: 25px;">
                                                                <asp:Label ID="Label10" runat="server" Text="Mail Body" CssClass="lbl"></asp:Label>
                                         </td>
                                        <td>
                                           <asp:TextBox ID="txtbody" runat="server" Style= AutoCompleteType="Disabled"
                                            ToolTip="Remarks"  onfocus="disableautocompletion(this.id);"
                                            MaxLength="300" width="200px" TextMode="MultiLine" ></asp:TextBox><font style="color: Red; font-weight: bold;
                                                font-size: 11px; font-family: Verdana;"> * </font>
                                        </td>
                                    </tr>
                                    <tr></tr>
                                    <tr></tr>
                                    <tr>

                                    <tr>

                                        <td style="width: 50%; padding-left: 25px;">
                                                                <asp:Label ID="Label3" runat="server" Text="To Mail Address" CssClass="lbl"></asp:Label>
                                         </td>
                                        <td>
                                      <asp:TextBox ID="txtToMailAddress" runat="server" Style="text-transform: uppercase;" AutoCompleteType="Disabled"
                                            ToolTip="Remarks" onclick="ValidateEmail(this)" onfocus="disableautocompletion(this.id);"
                                            MaxLength="300" width="200px" TextMode="MultiLine" ></asp:TextBox><font style="color: Red; font-weight: bold;
                                                font-size: 11px; font-family: Verdana;"> * </font>
                                                <asp:HiddenField ID="HiddenField1" runat="server" />
                                                 <asp:RegularExpressionValidator ID="valRegExEmail" runat="server" ControlToValidate="txtToMailAddress"
                                                Display="None" ErrorMessage="Please give a valid email address" ValidationGroup="StaffAddValidation" ValidationExpression="^[a-zA-Z][\w\.-]*[a-zA-Z0-9]@[a-zA-Z0-9][\w\.-]*[a-zA-Z0-9]\.[a-zA-Z\.][a-zA-Z]{1,3}$"></asp:RegularExpressionValidator> 
                                        </td>
                                    </tr>
                                    <tr></tr>
                                    <tr></tr>
                                    <tr>

                                        <td style="width: 50%; padding-left: 25px;">
                                                                <asp:Label ID="Label4" runat="server" Text="CC Mail Address" CssClass="lbl"></asp:Label>
                                         </td>
                                        <td>
                                              <asp:TextBox ID="txtCCMailAddress" runat="server" Style="text-transform: uppercase;" AutoCompleteType="Disabled"
                                            ToolTip="Remarks" onclick="ValidateEmail(this)" onfocus="disableautocompletion(this.id);" 
                                            MaxLength="300" width="200px" TextMode="MultiLine" ></asp:TextBox>
                                             <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtCCMailAddress"
                                                 Display="None" ErrorMessage="Please give a valid email address" ValidationGroup="StaffAddValidation" ValidationExpression="^[a-zA-Z][\w\.-]*[a-zA-Z0-9]@[a-zA-Z0-9][\w\.-]*[a-zA-Z0-9]\.[a-zA-Z\.][a-zA-Z]{1,3}$"></asp:RegularExpressionValidator> 
                                            <font style="color: Red; font-weight: bold;
                                                font-size: 11px; font-family: Verdana;"> * </font>
                                                
                                        </td>
                                    </tr>
                                  <tr></tr>
                                    <tr></tr>
                                        <td style="width: 50%; padding-left: 25px;">
                                                                <asp:Label ID="Label8" runat="server" Text="Report Name" CssClass="lbl"></asp:Label>
                                       </td>
                                     <td style="width: 60%;">
                                          <asp:DropDownList ID="ddlReportName" OnSelectedIndexChanged="ddlReportName_SelectedIndexChanged"
                                              runat="server" CssClass="ddl" ToolTip="Status" AutoPostBack="True">
                                             
                                          </asp:DropDownList>
                                          <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                              * </font>
                                      </td>
                                      </tr>
                                    <tr></tr>
                                    <tr></tr>
                                    <tr>
                                      <td style="width: 50%; padding-left: 25px;">
                                                                <asp:Label ID="Label5" runat="server" Text="Status" CssClass="lbl"></asp:Label>
                                         </td>
                                     <td style="width: 40%;">
                                              <asp:DropDownList ID="ddlStatus" 
                                                  runat="server" CssClass="ddl" ToolTip="Status" AutoPostBack="True">
                                                    <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                                                    <asp:ListItem Text="ACTIVE" Value="A"></asp:ListItem>
                                                    <asp:ListItem Text="INACTIVE" Value="I"></asp:ListItem>
                                              </asp:DropDownList>
                                              <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                  * </font>
                                                 <%-- OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged"--%>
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
                <asp:Button ID="btnNew" runat="Server" Text="New" CssClass="bluebtn" BackColor="transparent"
                        OnClick="btnNew_Click" BorderStyle="None" BorderColor="transparent"></asp:Button>
                    <asp:Button ID="btnSave" runat="Server" Text="Save" CssClass="bluebtn" BackColor="transparent"
                        OnClick="btnSave_Click" BorderStyle="None" BorderColor="transparent"></asp:Button>

                     <asp:Button ID="btnUpdate" runat="Server" Text="Update" CssClass="bluebtn" BackColor="transparent"
                        OnClick="btnUpdate_Click" BorderStyle="None" BorderColor="transparent"></asp:Button>

                        <asp:Button ID="btnCancel" runat="Server" Text="Cancel" CssClass="redbtnbig" BackColor="transparent"
                        OnClick="btnCancel_Click" BorderStyle="None" BorderColor="transparent"></asp:Button>
                    
                    
                </td>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td align="center">
                                    <div id="gvReportConfig" style="overflow: auto; position: relative; width: 1100px; height: 200px;
                                        text-align: left;">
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
                    </td>
                </tr>
            </table>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
