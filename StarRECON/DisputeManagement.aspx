<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="DisputeManagement.aspx.cs" Inherits="StarRecon.DisputeManagement" %>

<%@ Register Src="~/UserControls/ReconSearch/ReconSearch.ascx" TagName="Recon_Search"
    TagPrefix="rs1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script language="javascript" type="text/javascript">

        function pageLoad() {
            $("#<%= txtCardHolderNumber.ClientID %>").attr('maxlength', '19');
            $("#<%= RS_txtCardHolderNumber.ClientID %>").attr('maxlength', '19');
            $("#<%= RS_txtRefNumber.ClientID %>").attr('maxlength', '15');
            $("#<%= txtRefNumber.ClientID %>").attr('maxlength', '15');
            $("#<%= txtBank.ClientID %>").attr('maxlength', '25');
            $("#<%= txtBranchName.ClientID %>").attr('maxlength', '25');
            $("#<%= txtNameofCustomer.ClientID %>").attr('maxlength', '30');
             
            $("#<%= txtDateOfClaim.ClientID %>").unbind();
            $("#<%= txtDateOfClaim.ClientID %>").datepicker();
            $("#<%= txtTransactionDate.ClientID %>").unbind();
            $("#<%= txtTransactionDate.ClientID %>").datepicker();
            $("#<%= txtDueDate.ClientID %>").unbind();
           // $("#<%= txtDueDate.ClientID %>").datepicker();
            $("#<%= btnClear.ClientID %>").click(function () {
                return ClearFields();
            });
            $("#<%= btnRegister.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= RS_txtCardHolderNumber.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter Card Holder No.' + '\n';
                    Count++;
                }
                if ($("#<%= RS_txtRefNumber.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter Reference Number.' + '\n';
                    Count++;
                }
              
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
                if ($("#<%= txtNameofCustomer.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter Customer Name.' + '\n';
                    Count++;
                }
                if ($("#<%= txtAccountNumber.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter Account Number.' + '\n';
                    Count++;
                }
                /*
                if ($("#<%= RS_txtTerminalID.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Enter Terminal id.' + '\n';
                Count++;
                }
                if ($("#<%= RS_txtBranchName.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Enter Branch Name.' + '\n';
                Count++;
                }*/
                if ($("#<%= txtBank.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Select Bank Name.' + '\n';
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
//                if ($("#<%= txtDescription.ClientID %>").val() == "") {
//                    Msg = Msg + Count + '. Enter Description.' + '\n';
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
        function ClearFields() {
            $("#<%= txtBank.ClientID %>").val('');
            $("#<%= RS_txtCardHolderNumber.ClientID %>").val('');
            $("#<%= txtAccountNumber.ClientID %>").val('');
            $("#<%= RS_txtBranchName.ClientID %>").val('');
            $("#<%= txtNameofCustomer.ClientID %>").val('');
            $("#<%= txtDateOfClaim.ClientID %>").val('');
            $("#<%= txtTransactionDate.ClientID %>").val('');
            $("#<%= txtDueDate.ClientID %>").val('');
            $("#<%= txtBranchCode.ClientID %>").val('');
            $("#<%= RS_txtRefNumber.ClientID %>").val('');         
            $("#<%= txtSwitchRspCode.ClientID %>").val('');
            $("#<%= txtAmountofTxn.ClientID %>").val('');
            $("#<%= txtMemberRspCode.ClientID %>").val('');
            $("#<%= txtAmountDispensed.ClientID %>").val('');
            $("#<%= RS_txtTerminalID.ClientID %>").val('');
            $('#<%=txtAmountClaimed.ClientID %>').val('');
            $('#<%=txtDescription.ClientID %>').val('');
            $('#<%=txtCardHolderNumber.ClientID %>').val('');
            $('#<%=txtRefNumber.ClientID %>').val('');
            $('#<%=txtBranchName.ClientID %>').val('');
            $('#<%=txtTerminalID.ClientID %>').val('');           
            return false;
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
            <td align="left" colspan="2">
                <asp:Label ID="lblMsg" runat="server" Text=""  CssClass="lblAlert" width= "1000px" ></asp:Label>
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
                            <table style="height: 100%; width: 100%;">
                                <tr style="height: 7%; width: 100%;">
                                    <td id="trUser" runat="server" style="width: 15%;" class="lbl" align="left">
                                        ChargeBack ID<font style="color: Red;">*</font>
                                    </td>
                                    <td style="width: 1%;" class="lbl">
                                        :
                                    </td>
                                    <td style="width: 20%;" align="left">
                                        <asp:TextBox ID="txtChargebackType" Enabled="false" TabIndex="6" AutoCompleteType="Disabled"
                                            onfocus="disableautocompletion(this.id);" runat="server" CssClass="txtLargeTextBox"></asp:TextBox>
                                        <asp:DropDownList ID="ddlChargebackID" AutoPostBack="true" Visible="false" OnSelectedIndexChanged="ddlChargebackID_SelecttedChanged"
                                            TabIndex="1" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                            runat="server" CssClass="ddlDropDown" Width="86%">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr style="height: 7%; width: 100%;">
                                    <td style="width: 15%;" class="lbl" align="left">
                                        Card Holder Number<font style="color: Red;">*</font>
                                    </td>
                                    <td style="width: 1%;" class="lbl">
                                        :
                                    </td>
                                    <td style="width: 20%;" align="left">
                                        <div style="position: relative; z-index: 999; left: -12px; height: 25px;">
                                            <rs1:Recon_Search ID="RS_txtCardHolderNumber" TabIndex="1" runat="server" MaxLength="19" />
                                        </div>
                                        <asp:TextBox ID="txtCardHolderNumber" Visible="false" CssClass="txtLargeTextBox"
                                            TabIndex="2" runat="server" ToolTip="Card Holder Number" MaxLength="19">
                                        </asp:TextBox>
                                    </td>
                                </tr>
                                <tr style="height: 7%; width: 100%;">
                                    <td class="lbl" align="left">
                                        Account Number<font style="color: Red;">*</font>
                                    </td>
                                    <td class="lbl">
                                        :
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtAccountNumber" AutoCompleteType="Disabled" 
                                            CssClass="txtLargeTextBox" TabIndex="3"
                                            MaxLength="20" runat="server"></asp:TextBox>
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
                                        <div style="position: relative; z-index: 0; left: -12px; height: 25px;">
                                            <rs1:Recon_Search ID="RS_txtRefNumber" MaxCharacter="15" TabIndex="4" runat="server" />
                                        </div>
                                        <asp:TextBox ID="txtRefNumber" Visible="false" CssClass="txtLargeTextBox" TabIndex="4"
                                            runat="server" ToolTip="Ref No">
                                        </asp:TextBox>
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
                                        <div style="position: relative; z-index: 600; left: -12px; height: 25px;">
                                            <rs1:Recon_Search ID="RS_txtBranchName" TabIndex="5" MaxCharacter="100" runat="server" />
                                        </div>
                                        <asp:TextBox ID="txtBranchName" Visible="false" CssClass="txtLargeTextBox" TabIndex="5"
                                            runat="server" ToolTip="Branch Name">
                                        </asp:TextBox>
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
                                        <asp:DropDownList ID="ddlnetworkname" CssClass="ddlDropDown" TabIndex="6" runat="server" Width="86%"
                                            ToolTip="Network Name">
                                        </asp:DropDownList>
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
                                        <asp:TextBox ID="txtBank" MaxLength="100" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                            CssClass="txtLargeTextBox" onkeypress="return isAlphabetic(this,event);" TabIndex="7"
                                            runat="server"></asp:TextBox>
                                    </td>
                                    <td style="width: 16%;">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr style="height: 7%; width: 100%;">
                                    <td class="lbl" align="left">
                                        Transaction Date <font style="color: Red;">*</font>
                                    </td>
                                    <td class="lbl">
                                        :
                                    </td>
                                    <td align="left">
                                        <asp:TextBox ID="txtTransactionDate" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                            TabIndex="8" runat="server" CssClass="txtLargeTextBox"></asp:TextBox>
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
                                        <asp:TextBox ID="txtAmountofTxn" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                            onkeypress="return isNumeric(this,event);" MaxLength="10" TabIndex="9" runat="server"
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
                                        <asp:TextBox ID="txtAmountDispensed" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                            onblur="return CalculateClaimAmt();" onkeypress="return isNumeric(this,event);"
                                            MaxLength="10" TabIndex="10" runat="server" CssClass="txtLargeTextBox "></asp:TextBox>
                                    </td>
                                    <td style="width: 16%;">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr style="height: 7%; width: 100%;" id="trddlReason" runat="server" visible="false">
                                    <td class="lbl" align="left">
                                        Reason <font style="color: Red;">*</font>
                                    </td>
                                    <td class="lbl">
                                        :
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="ddlReason" runat="server" AutoPostBack="false" AutoCompleteType="Disabled"
                                            onfocus="disableautocompletion(this.id);" CssClass="ddlDropDown" Width="86%"
                                            ToolTip="Reason">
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
                            <table style="height: 100%; width: 100%;">
                                <tr style="height: 7%; width: 100%;">
                                    <td class="lbl" align="left">
                                        Terminal Id<font style="color: Red;">*</font>
                                    </td>
                                    <td class="lbl">
                                        :
                                    </td>
                                    <td>
                                        <div style="position: relative; z-index: 555; left: -12px; height: 25px;">
                                            <rs1:Recon_Search ID="RS_txtTerminalID" TabIndex="11" runat="server" />
                                        </div>
                                        <asp:TextBox ID="txtTerminalID" Visible="false" CssClass="txtLargeTextBox" TabIndex="11"
                                            runat="server" ToolTip="Terminal Name">
                                        </asp:TextBox>
                                    </td>
                                </tr>
                                <tr style="height: 7%; width: 100%;">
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
                                        <asp:TextBox ID="txtNameofCustomer" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                            CssClass="txtLargeTextBox" Style="text-transform: uppercase;" onkeypress="return isAlphabetic(this,event);"
                                            TabIndex="13" MaxLength="100" runat="server"></asp:TextBox>
                                    </td>
                                    <td style="width: 16%;">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr style="height: 7%; width: 100%;">
                                    <td class="lbl" align="left">
                                        Response Code
                                    </td>
                                    <td class="lbl">
                                        :
                                    </td>
                                    <td align="left">
                                        <asp:TextBox ID="txtSwitchRspCode" onkeypress="return isNumeric(this,event);" MaxLength="8"
                                            AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);" TabIndex="14"
                                            runat="server" CssClass="txtLargeTextBox"></asp:TextBox>
                                    </td>
                                    <td style="width: 16%;">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr style="height: 7%; width: 100%;">
                                    <td class="lbl" align="left">
                                        Authorization Code
                                    </td>
                                    <td class="lbl">
                                        :
                                    </td>
                                    <td align="left">
                                        <asp:TextBox ID="txtMemberRspCode" onkeypress="return isNumeric(this,event);" MaxLength="8"
                                            TabIndex="15" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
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
                                            onkeypress="return isNumeric(this,event);" MaxLength="10" TabIndex="16" runat="server"
                                            CssClass="txtLargeTextBox "></asp:TextBox>
                                    </td>
                                    <td style="width: 16%;">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr id="Bcoe" runat="server" style="height: 7%; width: 100%;">
                                    <td class="lbl" align="left">
                                        Branch Code
                                    </td>
                                    <td class="lbl">
                                        :
                                    </td>
                                    <td align="left">
                                        <asp:TextBox ID="txtBranchCode" onkeypress="return isNumeric(this,event);" MaxLength="5"
                                            TabIndex="17" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                            CssClass="txtLargeTextBox"></asp:TextBox>
                                    </td>
                                    <td style="width: 16%;">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr style="height: 7%; width: 100%;">
                                    <td class="lbl" align="left">
                                        DueDate<font style="color: Red;">*</font>
                                    </td>
                                    <td class="lbl">
                                        :
                                    </td>
                                    <td align="left">
                                        <asp:TextBox ID="txtDueDate" TabIndex="18" runat="server" AutoCompleteType="Disabled"
                                            onfocus="disableautocompletion(this.id);" CssClass="txtLargeTextBox" placeholder="DD-MON-YY"></asp:TextBox>
                                    </td>
                                    <td>
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr style="height: 7%; width: 100%;">
                                    <td class="lbl" align="left">
                                        Comment<font style="color: Red;"></font>
                                    </td>
                                    <td class="lbl">
                                        :
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtDescription" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                            runat="server" MaxLength="500" TabIndex="19" TextMode="MultiLine" CssClass="txtDescriptionTextBox"></asp:TextBox>
                                    </td>
                                    <td style="width: 16%;">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr style="height: 7%; width: 100%;" id="trtxtRemaks" runat="server" visible="false">
                                    <td class="lbl" align="left" >
                                        Remarks
                                    </td>
                                    <td class="lbl">
                                        :
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtRemarks" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                            runat="server" MaxLength="50" CssClass="txtLargeTextBox"></asp:TextBox>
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
             <asp:Button ID="btnSearch" TabIndex="20" runat="server"  Visible="false" Text="Search" CssClass="bluebtn"
                    BackColor="Transparent" BorderColor="Transparent" OnClick="btnSearch_Click"
                    BorderStyle="None"></asp:Button>
                <asp:Button ID="btnRegister" TabIndex="20" runat="server" Text="Register" CssClass="bluebtn"
                    BackColor="Transparent" BorderColor="Transparent" OnClick="btnRegister_Click"
                    BorderStyle="None"></asp:Button>
                <asp:Button ID="btnClear" TabIndex="21" runat="server" Text="Clear" CssClass="redbtn"
                    BackColor="Transparent" BorderColor="Transparent" BorderStyle="None"></asp:Button>
                <asp:Button ID="btnReject" TabIndex="22" Visible="false" runat="server" OnClick="btnReject_Click"
                    Text="Reject" CssClass="redbtn" BackColor="Transparent" BorderColor="Transparent"
                    BorderStyle="None"></asp:Button>
            </td>
        </tr>
    </table>
    <asp:HiddenField ID="hidden_RootPath" runat="server" />
    <asp:HiddenField ID="hfNetworkName" runat="server" />
    <asp:HiddenField ID="hfBranchCode" runat="server" />
    <asp:HiddenField ID="hfSeq_No" runat="server" />
    <asp:HiddenField ID="hfBank" runat="server" Value="value" />
</asp:Content>
