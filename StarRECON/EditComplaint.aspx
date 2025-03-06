<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="EditComplaint.aspx.cs" Inherits="StarRecon.EditComplaint" %>

<%@ Register Src="~/UserControls/ReconSearch/ReconSearch.ascx" TagName="Recon_Search"
    TagPrefix="rs1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script language="javascript" type="text/javascript">

        function pageLoad() {

            $("#<%= txtTransactionDate.ClientID %>").unbind();
            $("#<%= txtTransactionDate.ClientID %>").datepicker();
            $("#<%= btnClear.ClientID %>").click(function () {
                return ClearFields();
            });
            $("#<%= btnReject.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;

                if ($("#<%= ddlComplaintID.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please Select ComplaintID.' + '\n';
                    Count++;
                }
                if ($("#<%= ddlreason.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please Select Reason.' + '\n';
                    Count++;
                }
                if ($("#<%= txtRemark.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter Remark.' + '\n';
                    Count++;
                }
                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                    return true;
            });

            $("#<%= btnRegister.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;


                if ($("#<%= txtCardNo.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter Card No.' + '\n';
                    Count++;
                }
                if ($("#<%= txtCustomerName.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter Customer Name.' + '\n';
                    Count++;
                }
                if ($("#<%= txtComplaintDate.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter Complaint Date.' + '\n';
                    Count++;
                }
                if ($("#<%= txtTransactionDate.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter Transaction Date.' + '\n';
                    Count++;
                }
                if ($("#<%= txtComments.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter comments.' + '\n';
                    Count++;
                }
                if ($("#<%= txtNetworkName.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Select Network Name.' + '\n';
                    Count++;
                }
                if ($("#<%= txtBankName.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter Bank Name.' + '\n';
                    Count++;
                }
                if ($("#<%= txtBranchName.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter Branch Name.' + '\n';
                    Count++;
                }

                if ($("#<%= txtDeviceType.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Select Transaction Type.' + '\n';
                    Count++;
                }
                if ($("#<%= txtTerminalId.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter TerminalId.' + '\n';
                    Count++;
                }
                if ($("#<%= txtRefNo.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter Reference Number.' + '\n';
                    Count++;
                }
                if ($("#<%= txtAmountRequest.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter Requested amount.' + '\n';
                    Count++;
                }
                if ($("#<%= txtAmountDispense.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter Dispensed amount.' + '\n';
                    Count++;
                }
                if ($("#<%= txtAmountClaimed.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter the Amount to be Claimed.' + '\n';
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
        function CalculateClaimAmt() {

            if ($("#<%= txtAmountRequest.ClientID %>").val() == "") {
                $("#<%= txtAmountDispense.ClientID %>").val('');
                alert('Enter the Requested Amount');
                $("#<%= txtAmountRequest.ClientID %>").focus();
                return false;
            }
            else {
                if (parseInt($("#<%= txtAmountDispense.ClientID %>").val()) > parseInt($("#<%= txtAmountRequest.ClientID %>").val())) {
                    $("#<%= txtAmountDispense.ClientID %>").val('');
                    alert('Dispensed Amount should not greater than requested amount ');
                    $("#<%= txtAmountDispense.ClientID %>").focus();
                    return false;
                }
                else {
                    $("#<%= txtAmountClaimed.ClientID %>").val(parseInt($("#<%= txtAmountRequest.ClientID %>").val()) - parseInt($("#<%= txtAmountDispense.ClientID %>").val()));
                    return false;
                }
            }
        }
        function ClearFields() {

            $("#<%= txtAccNo.ClientID %>").val('');
            $("#<%= txtCustomerName.ClientID %>").val('');
            $("#<%= txtCardNo.ClientID %>").val('');
            $("#<%= txtBankName.ClientID %>").val('');
            $("#<%= txtBranchName.ClientID %>").val('');
            $("#<%= txtEmail.ClientID %>").val('');
            $("#<%= txtPhoneNo.ClientID %>").val('');
            $("#<%= txtTerminalId.ClientID %>").val('');
            $("#<%= txtComplaintDate.ClientID %>").val('');
            $("#<%= txtRefNo.ClientID %>").val('');
            $("#<%= txtTransactionDate.ClientID %>").val('');
            $("#<%= txtComments.ClientID %>").val('');
            $("#<%= txtAmountClaimed.ClientID %>").val('');
            $("#<%= txtAmountDispense.ClientID %>").val('');
            $("#<%= txtAmountRequest.ClientID %>").val('');
            $("#<%= hfDeviceType.ClientID %>").val('');
            $("#<%= hfNetworkName.ClientID %>").val('');
            $('#<%=txtDeviceType.ClientID %>').val('');
            $('#<%=txtNetworkName.ClientID %>').val('');
            return false;
        }
        function SearchTextLostFocus() {

        }

        function disableautocompletion(id) {
            var catchControl = document.getElementById(id);
            catchControl.setAttribute("autocomplete", "off");
        }
    </script>
    <table border="0" cellpadding="0" style="height: 100%; width: 100%;" cellspacing="0"
        bgcolor="#FFFFFF">
        <tr>
            <td align="center" colspan="2">
                <asp:Label ID="lblMsg" Visible="false" runat="server" Text="" CssClass="lblAlert"></asp:Label>
            </td>
        </tr>
        <tr>
            <td style="height: 100%; width: 50%;">
                <table border="0" cellpadding="0" style="height: 100%; width: 100%;" cellspacing="0"
                    bgcolor="#FFFFFF">
                    <tr>
                        <td>
                            <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                        </td>
                        <td background="Images/cureve_03.jpg" align="left" width="100%">
                            <div class="subTitle">
                                Transaction Details</div>
                        </td>
                        <td>
                            <img src="Images/cureve_05.jpg" width="14" height="25" alt="">
                        </td>
                    </tr>
                    <tr>
                        <td height="100%" background="Images/cureve_06.jpg" valign="top">
                            <img src="Images/cureve_06.jpg" width="10" height="1" alt="">
                        </td>
                        <td align="left">
                            <table style="height: 100%; width: 100%;">
                                <tr style="height: 7%; width: 100%;">
                                    <td class="lbl" align="left">
                                        Complaint ID<font style="color: Red;">*</font>
                                    </td>
                                    <td class="lbl">
                                        :
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="ddlComplaintID" MaxLength="100" AutoCompleteType="Disabled"
                                            AutoPostBack="true" OnSelectedIndexChanged="ddlComplaintID_SelecttedChanged"
                                            Width="86%" onfocus="disableautocompletion(this.id);" CssClass="ddlDropDown"
                                            TabIndex="10" runat="server">
                                        </asp:DropDownList>
                                    </td>
                                    <td style="width: 16%;">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr style="height: 7%; width: 100%;">
                                    <td style="width: 15%;" class="lbl" align="left">
                                        Bin & Card Number<font style="color: Red;">*</font>
                                    </td>
                                    <td style="width: 1%;" class="lbl">
                                        :
                                    </td>
                                    <td style="width: 20%;" align="left">
                                        <asp:TextBox ID="txtCardNo" TabIndex="1" runat="server" CssClass="txtLargeTextBox"
                                            MaxCharacter="19" />
                                    </td>
                                    <td style="width: 16%;">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr style="height: 7%; width: 100%;">
                                    <td class="lbl" align="left">
                                        Terminal Id<font style="color: Red;">*</font>
                                    </td>
                                    <td class="lbl">
                                        :
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtTerminalId" CssClass="txtLargeTextBox" TabIndex="13" runat="server"></asp:TextBox>
                                    </td>
                                    <td style="width: 16%;">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr style="height: 7%; width: 100%;">
                                    <td class="lbl" align="left">
                                        Reference Number <font style="color: Red;">*</font>
                                    </td>
                                    <td class="lbl">
                                        :
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtRefNo" MaxCharacter="15" CssClass="txtLargeTextBox" TabIndex="14"
                                            runat="server"></asp:TextBox>
                                    </td>
                                    <td style="width: 16%;">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr style="height: 7%; width: 100%;">
                                    <td class="lbl" align="left">
                                        Branch Name<font style="color: Red;">*</font>
                                    </td>
                                    <td class="lbl">
                                        :
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtBranchName" CssClass="txtLargeTextBox" TabIndex="11" MaxCharacter="100"
                                            runat="server"></asp:TextBox>
                                    </td>
                                    <td style="width: 16%;">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr style="height: 7%; width: 100%;">
                                    <td style="width: 18%;" class="lbl" align="left">
                                        Network Name <font style="color: Red;">*</font>
                                    </td>
                                    <td style="width: 1%;" class="lbl">
                                        :
                                    </td>
                                    <td style="width: 10%;" align="left">
                                        <asp:TextBox ID="txtNetworkName" CssClass="txtLargeTextBox" TabIndex="9" runat="server"
                                            ToolTip="Network Name">
                                        </asp:TextBox>
                                    </td>
                                    <td style="width: 16%;">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr style="height: 7%; width: 100%;">
                                    <td class="lbl" align="left">
                                        Account Number
                                    </td>
                                    <td class="lbl">
                                        :
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtAccNo" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                            CssClass="txtLargeTextBox" onkeypress="return isNumeric(this,event);" TabIndex="3"
                                            MaxLength="20" runat="server"></asp:TextBox>
                                    </td>
                                    <td style="width: 16%;">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr style="height: 7%; width: 100%;">
                                    <td class="lbl" align="left">
                                        Type of Transaction<font style="color: Red;">*</font>
                                    </td>
                                    <td class="lbl">
                                        :
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtDeviceType" TabIndex="12" runat="server" CssClass="txtLargeTextBox"
                                            ToolTip="Device Type">
                                        </asp:TextBox>
                                    </td>
                                    <td style="width: 16%;">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr style="height: 7%; width: 100%;">
                                    <td class="lbl" align="left">
                                        Amount Requested <font style="color: Red;">*</font>
                                    </td>
                                    <td class="lbl">
                                        :
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtAmountRequest" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                            onkeypress="return isNumeric(this,event);" MaxLength="10" TabIndex="15" runat="server"
                                            CssClass="txtLargeTextBox"></asp:TextBox>
                                    </td>
                                    <td style="width: 16%;">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr style="height: 7%; width: 100%;">
                                    <td class="lbl" align="left">
                                        Amount Dispensed <font style="color: Red;">*</font>
                                    </td>
                                    <td class="lbl">
                                        :
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtAmountDispense" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                            onblur="return CalculateClaimAmt();" onkeypress="return isNumeric(this,event);"
                                            MaxLength="10" TabIndex="16" runat="server" CssClass="txtLargeTextBox "></asp:TextBox>
                                    </td>
                                    <td style="width: 16%;">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr id="trReason" style="height: 7%; width: 100%;" runat="server">
                                    <td class="lbl" align="left">
                                        Reason <font style="color: Red;">*</font>
                                    </td>
                                    <td class="lbl">
                                        :
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="ddlreason" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                            TabIndex="17" runat="server" CssClass="ddlDropDown" Width="270px">
                                        </asp:DropDownList>
                                    </td>
                                    <td style="width: 16%;">
                                        &nbsp;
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
                </table>
            </td>
            <td style="height: 75%; width: 50%;">
                <table border="0" cellpadding="0" style="height: 100%; width: 100%;" cellspacing="0"
                    bgcolor="#FFFFFF">
                    <tr>
                        <td>
                            <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                        </td>
                        <td background="Images/cureve_03.jpg" align="left" width="100%">
                            <div class="subTitle">
                                Customer Details</div>
                        </td>
                        <td>
                            <img src="Images/cureve_05.jpg" width="14" height="25" alt="">
                        </td>
                    </tr>
                    <tr>
                        <td height="100%" background="Images/cureve_06.jpg" valign="top">
                            <img src="Images/cureve_06.jpg" width="10" height="1" alt="">
                        </td>
                        <td align="left">
                            <table style="height: 100%; width: 100%;">
                                <tr style="height: 7%; width: 100%;">
                                    <td class="lbl" align="left">
                                        Transaction Date <font style="color: Red;">*</font>
                                    </td>
                                    <td class="lbl">
                                        :
                                    </td>
                                    <td align="left">
                                        <asp:TextBox ID="txtTransactionDate" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                            TabIndex="7" runat="server" CssClass="txtLargeTextBox"></asp:TextBox>
                                    </td>
                                    <td style="width: 16%;">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr style="height: 7%; width: 100%;">
                                    <td class="lbl" align="left">
                                        Complaint Date <font style="color: Red;">*</font>
                                    </td>
                                    <td class="lbl">
                                        :
                                    </td>
                                    <td align="left">
                                        <asp:TextBox ID="txtComplaintDate" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                            TabIndex="6" runat="server" CssClass="txtLargeTextBox"></asp:TextBox>
                                    </td>
                                    <td style="width: 16%;">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr style="height: 7%; width: 100%;">
                                    <td class="lbl" align="left">
                                        Customer Name<font style="color: Red;">*</font>
                                    </td>
                                    <td class="lbl">
                                        :
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtCustomerName" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                            CssClass="txtLargeTextBox" Style="text-transform: uppercase;" onkeypress="return isAlphabetic(this,event);"
                                            TabIndex="1" MaxLength="100" runat="server"></asp:TextBox>
                                    </td>
                                    <td style="width: 16%;">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr style="height: 7%; width: 100%;">
                                    <td class="lbl" align="left">
                                        Email Address
                                    </td>
                                    <td class="lbl">
                                        :
                                    </td>
                                    <td align="left">
                                        <asp:TextBox ID="txtEmail" MaxLength="100" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                            TabIndex="4" runat="server" CssClass="txtLargeTextBox"></asp:TextBox>
                                    </td>
                                    <td style="width: 16%;">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr style="height: 7%; width: 100%;">
                                    <td class="lbl" align="left">
                                        Phone Number
                                    </td>
                                    <td class="lbl">
                                        :
                                    </td>
                                    <td align="left">
                                        <asp:TextBox ID="txtPhoneNo" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                            onkeypress="return isNumeric(this,event);" MaxLength="12" TabIndex="5" runat="server"
                                            CssClass="txtLargeTextBox"></asp:TextBox>
                                    </td>
                                    <td style="width: 16%;">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr style="height: 7%; width: 100%;">
                                    <td class="lbl" align="left">
                                        Amount to be Claimed <font style="color: Red;">*</font>
                                    </td>
                                    <td class="lbl">
                                        :
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtAmountClaimed" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                            onkeypress="return isNumeric(this,event);" MaxLength="10" TabIndex="17" runat="server"
                                            CssClass="txtLargeTextBox "></asp:TextBox>
                                    </td>
                                    <td style="width: 16%;">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr style="height: 7%; width: 100%;">
                                    <td class="lbl" align="left">
                                        Bank Name<font style="color: Red;">*</font>
                                    </td>
                                    <td class="lbl">
                                        :
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtBankName" MaxLength="100" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                            CssClass="txtLargeTextBox" onkeypress="return isAlphabetic(this,event);" TabIndex="10"
                                            runat="server"></asp:TextBox>
                                    </td>
                                    <td style="width: 16%;">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr style="height: 7%; width: 100%;">
                                    <td class="lbl" align="left">
                                        Comment<font style="color: Red;">*</font>
                                    </td>
                                    <td class="lbl">
                                        :
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtComments" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                            runat="server" MaxLength="500" TabIndex="9" TextMode="MultiLine" CssClass="txtDescriptionTextBox"></asp:TextBox>
                                    </td>
                                    <td style="width: 16%;">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr id="trSeq" runat="server" style="height: 7%; width: 100%;">
                                    <td class="lbl" align="left">
                                        Seq<font style="color: Red;">*</font>
                                    </td>
                                    <td class="lbl">
                                        :
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtSeq" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                            runat="server" MaxLength="500" CssClass="txt"></asp:TextBox>
                                    </td>
                                    <td style="width: 16%;">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr id="trRemark" style="height: 7%; width: 100%;" runat="server">
                                    <td class="lbl" align="left">
                                        Remark<font style="color: Red;">*</font>
                                    </td>
                                    <td class="lbl">
                                        :
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtRemark" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                            runat="server" CssClass="txtLargeTextBox"></asp:TextBox>
                                    </td>
                                    <td style="width: 16%;">
                                        &nbsp;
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
                </table>
            </td>
        </tr>
        <tr>
            <td colspan="3" align="center">
                <asp:Button ID="btnRegister" TabIndex="18" runat="server" Text="Register" CssClass="bluebtn"
                    BackColor="Transparent" BorderColor="Transparent" OnClick="btnRegister_Click"
                    BorderStyle="None"></asp:Button>
                <asp:Button ID="btnClear" TabIndex="19" runat="server" Text="Clear" CssClass="redbtn"
                    BackColor="Transparent" BorderColor="Transparent" BorderStyle="None"></asp:Button>
                <asp:Button ID="btnReject" TabIndex="20" runat="server" Visible="false" Text="Reject"
                    CssClass="redbtn" BackColor="Transparent" BorderColor="Transparent" OnClick="btnReject_Click"
                    BorderStyle="None"></asp:Button>
            </td>
        </tr>
    </table>
    <asp:HiddenField ID="hfSeqNo" runat="server" />
    <asp:HiddenField ID="hidden_RootPath" runat="server" />
    <asp:HiddenField ID="hfDeviceType" runat="server" />
    <asp:HiddenField ID="hfNetworkName" runat="server" />
    <asp:HiddenField ID="hfBranchCode" runat="server" />
</asp:Content>
