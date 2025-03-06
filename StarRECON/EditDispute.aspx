<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="EditDispute.aspx.cs" Inherits="StarRecon.EditDispute" %>

<%@ Register Src="~/UserControls/ReconSearch/ReconSearch.ascx" TagName="Recon_Search"
    TagPrefix="rs1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script language="javascript" type="text/javascript">

        function pageLoad() {
            $("#<%= txtCardHolderNumber.ClientID %>").attr('maxlength', '19');
            $("#<%= txtRefNumber.ClientID %>").attr('maxlength', '15');
            $("#<%= txtNetworkName.ClientID %>").attr('maxlength', '25');
            $("#<%= txtBank.ClientID %>").attr('maxlength', '25');
            $("#<%= txtBranchName.ClientID %>").attr('maxlength', '25');
            $("#<%= txtNameofCustomer.ClientID %>").attr('maxlength', '30');

            $("#<%= txtDateOfClaim.ClientID %>").unbind();
            $("#<%= txtDateOfClaim.ClientID %>").datepicker();
            $("#<%= txtTransactionDate.ClientID %>").unbind();
            $("#<%= txtTransactionDate.ClientID %>").datepicker();
            $("#<%= txtDueDate.ClientID %>").unbind();
            $("#<%= txtDueDate.ClientID %>").datepicker();
            $("#<%= btnClear.ClientID %>").click(function () {
                $("#<%= txtBank.ClientID %>").val('');
                $("#<%= txtAccountNumber.ClientID %>").val('');
                $("#<%= txtNameofCustomer.ClientID %>").val('');
                $("#<%= txtDateOfClaim.ClientID %>").val('');
                $("#<%= txtTransactionDate.ClientID %>").val('');
                $("#<%= txtDueDate.ClientID %>").val('');
                $('#<%=txtNetworkName.ClientID %>').val('');
                $("#<%= txtSwitchRspCode.ClientID %>").val('');
                $("#<%= txtAmountofTxn.ClientID %>").val('');
                $("#<%= txtMemberRspCode.ClientID %>").val('');
                $("#<%= txtAmountDispensed.ClientID %>").val('');
                $('#<%=txtAmountClaimed.ClientID %>').val('');
                $('#<%=txtDescription.ClientID %>').val('');
                return false;
            });
            $("#<%= btnRegister.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;

                if ($("#<%= txtTransactionDate.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter Transaction Date.' + '\n';
                    Count++;
                }
                if ($("#<%= txtDateOfClaim.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter claim Date.' + '\n';
                    Count++;
                }
                if ($("#<%= txtDueDate.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter Due Date.' + '\n';
                    Count++;
                }

                if ($("#<%= txtBank.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter Bank Name.' + '\n';
                    Count++;
                }

                if ($("#<%= txtAmountofTxn.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter Transaction amount.' + '\n';
                    Count++;
                }
                if ($("#<%= txtAmountDispensed.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter Dispensed amount.' + '\n';
                    Count++;
                }
                if ($("#<%= txtAmountClaimed.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter amount to be claimed.' + '\n';
                    Count++;
                }
                if ($("#<%= txtDescription.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter Description.' + '\n';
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

            if ($("#<%= txtAmountofTxn.ClientID %>").val() == "") {
                $("#<%= txtAmountDispensed.ClientID %>").val('');
                alert('Enter the Requested Amount');
                $("#<%= txtAmountofTxn.ClientID %>").focus();
                return false;
            }
            else {
                if (parseInt($("#<%= txtAmountDispensed.ClientID %>").val()) > parseInt($("#<%= txtAmountofTxn.ClientID %>").val())) {
                    $("#<%= txtAmountDispensed.ClientID %>").val('');
                    alert('Dispensed Amount should not greater than requested amount ');
                    $("#<%= txtAmountDispensed.ClientID %>").focus();
                    return false;
                }
                else {
                    $("#<%= txtAmountClaimed.ClientID %>").val(parseInt($("#<%= txtAmountofTxn.ClientID %>").val()) - parseInt($("#<%= txtAmountDispensed.ClientID %>").val()));
                    return false;
                }
            }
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
                <asp:Label ID="lblMsg" runat="server" Text="" CssClass="lblAlert"></asp:Label>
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
                            <div class="subTitle" id="divTitle" runat="server">
                                Transaction Details
                            </div>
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
                            <table style="height: 100%; width: 100%;" border="0">
                                <tr>
                                    <td id="trUser" runat="server" style="width: 50%" class="lbl" align="left">
                                        ChargeBack ID<font style="color: Red;">*</font>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td style="width: 20%;" align="left">
                                        <asp:DropDownList ID="ddlChargebackID" AutoPostBack="true" OnSelectedIndexChanged="ddlChargebackID_SelecttedChanged"
                                            TabIndex="0" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                            Width="100%" runat="server" CssClass="ddlDropDown">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lbl" align="left">
                                        Bin & Card Number<font style="color: Red;">*</font>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td style="width: 20%;" align="left">
                                        <asp:TextBox ID="txtCardHolderNumber" TabIndex="1" runat="server" CssClass="txtLargeTextBox"
                                            MaxCharacter="19" />
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lbl" align="left">
                                        Account Number
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtAccountNumber" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                            CssClass="txtLargeTextBox" onkeypress="return isNumeric(this,event);" TabIndex="2"
                                            MaxLength="20" runat="server"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lbl" align="left">
                                        Reference Number <font style="color: Red;">*</font>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtRefNumber" MaxCharacter="15" CssClass="txtLargeTextBox" TabIndex="3"
                                            runat="server" />
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lbl" align="left">
                                        Branch Name<font style="color: Red;">*</font>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtBranchName" TabIndex="4" MaxCharacter="100" CssClass="txtLargeTextBox"
                                            runat="server" />
                                    </td>
                                </tr>
                                <tr>
                                    <td style="width: 18%;" class="lbl" align="left">
                                        Network Name <font style="color: Red;">*</font>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td style="width: 10%;" align="left">
                                        <asp:TextBox ID="txtNetworkName" CssClass="txtLargeTextBox" TabIndex="5" runat="server"
                                            ToolTip="Network Name">
                                        </asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lbl" align="left">
                                        Bank Name<font style="color: Red;">*</font>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtBank" MaxLength="100" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                            CssClass="txtLargeTextBox" onkeypress="return isAlphabetic(this,event);" TabIndex="6"
                                            runat="server"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lbl" align="left">
                                        Transaction Date <font style="color: Red;">*</font>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td align="left">
                                        <asp:TextBox ID="txtTransactionDate" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                            TabIndex="7" runat="server" CssClass="txtLargeTextBox"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lbl" align="left">
                                        Amount Requested <font style="color: Red;">*</font>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtAmountofTxn" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                            onkeypress="return isNumeric(this,event);" MaxLength="10" TabIndex="8" runat="server"
                                            CssClass="txtLargeTextBox"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lbl" align="left">
                                        Amount Dispensed <font style="color: Red;">*</font>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtAmountDispensed" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                            onblur="return CalculateClaimAmt();" onkeypress="return isNumeric(this,event);"
                                            MaxLength="10" TabIndex="9" runat="server" CssClass="txtLargeTextBox "></asp:TextBox>
                                    </td>
                                </tr>
                                <tr id="trReason" runat="server">
                                    <td class="lbl" align="left">
                                        Reason <font style="color: Red;">*</font>
                                    </td>
                                    <td class="lbl">
                                        :
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="ddlreason" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                            TabIndex="10" runat="server" CssClass="ddlDropDown" Width="270px">
                                        </asp:DropDownList>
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
                            </div>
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
                            <table style="height: 100%; width: 100%;" border="0">
                                <tr>
                                    <td class="lbl" align="left" style="width: 50%">
                                        Terminal Id<font style="color: Red;">*</font>
                                    </td>
                                    <td class="lbl">
                                        :
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtTerminalID" CssClass="txtLargeTextBox" TabIndex="11" runat="server" />
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lbl" align="left">
                                        Claim Date <font style="color: Red;">*</font>
                                    </td>
                                    <td class="lbl">
                                        :
                                    </td>
                                    <td align="left">
                                        <asp:TextBox ID="txtDateOfClaim" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                            TabIndex="12" runat="server" CssClass="txtLargeTextBox"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lbl" align="left">
                                        Customer Name<font style="color: Red;">*</font>
                                    </td>
                                    <td class="lbl">
                                        :
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtNameofCustomer" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                            CssClass="txtLargeTextBox" Style="text-transform: uppercase;" onkeypress="return isAlphabetic(this,event);"
                                            TabIndex="13" MaxLength="100" runat="server"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lbl" align="left">
                                        Response Code
                                    </td>
                                    <td class="lbl">
                                        :
                                    </td>
                                    <td align="left">
                                        <asp:TextBox ID="txtSwitchRspCode" onkeypress="return isNumeric(this,event);" MaxLength="3"
                                            AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);" TabIndex="14"
                                            runat="server" CssClass="txtLargeTextBox"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lbl" align="left">
                                         Authorization Code
                                    </td>
                                    <td class="lbl">
                                        :
                                    </td>
                                    <td align="left">
                                        <asp:TextBox ID="txtMemberRspCode" onkeypress="return isNumeric(this,event);" MaxLength="3"
                                            TabIndex="15" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                            CssClass="txtLargeTextBox"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lbl" align="left">
                                        Amount to be Claimed <font style="color: Red;">*</font>
                                    </td>
                                    <td class="lbl">
                                        :
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtAmountClaimed" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                            onkeypress="return isNumeric(this,event);" MaxLength="10" TabIndex="16" runat="server"
                                            CssClass="txtLargeTextBox "></asp:TextBox>
                                    </td>
                                </tr>
                                <tr id="Bcoe" runat="server">
                                    <td class="lbl" align="left">
                                        Branch Code
                                    </td>
                                    <td class="lbl">
                                        :
                                    </td>
                                    <td align="left">
                                        <asp:TextBox ID="txtBranchCode" onkeypress="return isNumeric(this,event);" MaxLength="3"
                                            TabIndex="17" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                            CssClass="txtLargeTextBox"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lbl" align="left">
                                        DueDate<font style="color: Red;">*</font>
                                    </td>
                                    <td class="lbl">
                                        :
                                    </td>
                                    <td align="left">
                                        <asp:TextBox ID="txtDueDate" TabIndex="18" runat="server" AutoCompleteType="Disabled"
                                            onfocus="disableautocompletion(this.id);" CssClass="txtLargeTextBox"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lbl" align="left">
                                        Comment<font style="color: Red;">*</font>
                                    </td>
                                    <td class="lbl">
                                        :
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtDescription" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                            runat="server" MaxLength="500" TabIndex="19" TextMode="MultiLine" CssClass="txtDescriptionTextBox"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr id="trRemark" runat="server">
                                    <td runat="server" class="lbl" align="left">
                                        Remark<font style="color: Red;">*</font>
                                    </td>
                                    <td runat="server" class="lbl">
                                        :
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtRemark" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                            TabIndex="20" runat="server" CssClass="txtLargeTextBox"></asp:TextBox>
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
                <asp:Button ID="btnReject" TabIndex="19" Visible="false" runat="server" OnClick="btnReject_Click"
                    Text="Reject" CssClass="redbtnbig" BackColor="Transparent" BorderColor="Transparent"
                    BorderStyle="None"></asp:Button>
                <asp:Button ID="btnClear" TabIndex="20" runat="server" Text="Cancel" OnClick="btnClear_Click"
                    CssClass="redbtn" BackColor="Transparent" BorderColor="Transparent" BorderStyle="None">
                </asp:Button>
            </td>
        </tr>
    </table>
    <asp:HiddenField ID="hidden_RootPath" runat="server" />
    <asp:HiddenField ID="hfBranchCode" runat="server" />
    <asp:HiddenField ID="hfNetworkName" runat="server" />
</asp:Content>
