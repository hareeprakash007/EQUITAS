<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Config_Recon.aspx.cs" Inherits="StarRecon.Config_Recon" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" language="javascript">
        function pageLoad() {
            $("#<%= btnSave.ClientID %>").click(function () {
                //alert("Check");
                var Msg = '';
                var Count = 1;
                if ($("#<%= ddlFinName.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please select the Finantial' + '\n';
                    Count++;
                }
                if ($("#<%= ddlEntityName.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please select the Entity Name.' + '\n';
                    Count++;
                }
                if ($("#<%= txtPending.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter the Pending Days .' + '\n';
                    Count++;
                }
                if ($("#<%= txtPurgeMonth.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter the Purge Days.' + '\n';
                    Count++;
                }
                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                    return true;

            });

            $("#<%= txtPending.ClientID %>").keypress(function (event) {
                return isNumeric("#<%= txtPending.ClientID %>", event);
            });
            $("#<%= txtPurgeMonth.ClientID %>").keypress(function (event) {
                return isNumeric("#<%= txtPurgeMonth.ClientID %>", event);
            });


            $("#<%= btnSaveRule.ClientID %>").click(function () {
                //alert("TAB2");
                var Msg = '';
                var Count = 1;
                if ($("#<%= ddlFinNameRule.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please select the Finantial' + '\n';
                    Count++;
                }
                if ($("#<%= ddlentityrulbased.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please select the Entity Name.' + '\n';
                    Count++;
                }
                if ($("#<%= ddlFieldName.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please Select the Field Name.' + '\n';
                    Count++;
                }
                if ($("#<%= txtlessthandate.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please Enter the Less than Days .' + '\n';
                    Count++;
                }
                if ($("#<%= ddlEntitydate2.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please select the Entity For Less than Days' + '\n';
                    Count++;
                }
                if ($("#<%= txtmorethan.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please Enter the More than Days .' + '\n';
                    Count++;
                }
                if ($("#<%= ddlEntitydate4.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please select the Entity For More than Days.' + '\n';
                    Count++;
                }
                if ($("#<%= txtamountless.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please Enter the Less Percentage Amount.' + '\n';
                    Count++;
                }

                if ($("#<%= ddlpersont2.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please Enter the Less Percentage Entity.' + '\n';
                    Count++;
                }
                if ($("#<%= txtamtmore.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please Enter the More Percentage Amount.' + '\n';
                    Count++;
                }
                if ($("#<%= ddlpersont4.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please Enter the More Percentage Entity.' + '\n';
                    Count++;
                }
                if ($("#<%= txtfrmamt.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please Enter the Range From Amount' + '\n';
                    Count++;
                }
                if ($("#<%= txttoamt.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please Enter the Range To Amount.' + '\n';
                    Count++;
                }
                if ($("#<%= ddlentityrange2.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Pleae Select the Entity for Range.' + '\n';
                    Count++;
                }
                if ($("#<%= txtamt1.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter the More than Flat amount.' + '\n';
                    Count++;
                }

                if ($("#<%= ddlentityAMt2.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '.  Please select the More than Flat amount for Entity .' + '\n';
                    Count++;
                }
                if ($("#<%= txtamt2.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter the Less than Flat amount.' + '\n';
                    Count++;
                }
                if ($("#<%= ddlentityAMt4.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please select the less than Flat amount for Entity .' + '\n';
                    Count++;
                }

                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                    return true;

            });

            $("#<%= txtlessthandate.ClientID %>").keypress(function (event) {
                return isNumeric("#<%= txtlessthandate.ClientID %>", event);
            });
            $("#<%= txtmorethan.ClientID %>").keypress(function (event) {
                return isNumeric("#<%= txtmorethan.ClientID %>", event);
            });
            $("#<%= txtamountless.ClientID %>").keypress(function (event) {
                return isNumeric("#<%= txtamountless.ClientID %>", event);
            });
            $("#<%= txtamtmore.ClientID %>").keypress(function (event) {
                return isNumeric("#<%= txtamtmore.ClientID %>", event);
            });
            $("#<%= txtfrmamt.ClientID %>").keypress(function (event) {
                return isNumeric("#<%= txtfrmamt.ClientID %>", event);
            });
            $("#<%= txttoamt.ClientID %>").keypress(function (event) {
                return isNumeric("#<%= txttoamt.ClientID %>", event);
            });
            $("#<%= txtamt1.ClientID %>").keypress(function (event) {
                return isNumeric("#<%= txtamt1.ClientID %>", event);
            });
            $("#<%= txtamt2.ClientID %>").keypress(function (event) {
                return isNumeric("#<%= txtamt2.ClientID %>", event);
            });


            $("#<%= btnSaveDisp.ClientID %>").click(function () {

                var Msg = '';
                var Count = 1;
                if ($("#<%= ddlFinNameDispute.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please select the Finantial' + '\n';
                    Count++;
                }
                if ($("#<%= ddlEntityDispute.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please select the Entity Name.' + '\n';
                    Count++;
                }
                if ($("#<%= txtOutCust.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter the Our Customer Charge Back days.' + '\n';
                    Count++;
                }
                if ($("#<%= txtOurRep.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter the Our Customer Representment wait days.' + '\n';
                    Count++;
                }
                if ($("#<%= txtOtherCust.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter the Other Customer Charge Back days.' + '\n';
                    Count++;
                }
                if ($("#<%= txtOtherRep.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter the Other Customer Representment wait days.' + '\n';
                    Count++;
                }
                if ($("#<%= txtCredit.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter the Credit Adjustment Wait Days.' + '\n';
                    Count++;
                }
                if ($("#<%= txtDebit.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter the Debit Adjustment Wait Days.' + '\n';
                    Count++;
                }
                if (($("#<%= ddlReason.ClientID %>").val() == "0") && ($("#<%= txtRemarks.ClientID %>").val() == "")) {
                    Msg = Msg + Count + '. Please select the Reason or Enter Remarks.' + '\n';
                    Count++;
                }
                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                    return true;

            });

            $("#<%= txtOutCust.ClientID %>").keypress(function (event) {
                return isNumeric("#<%= txtOutCust.ClientID %>", event);
            });
            $("#<%= txtOurRep.ClientID %>").keypress(function (event) {
                return isNumeric("#<%= txtOurRep.ClientID %>", event);
            });
            $("#<%= txtOtherCust.ClientID %>").keypress(function (event) {
                return isNumeric("#<%= txtOtherCust.ClientID %>", event);
            });
            $("#<%= txtOtherRep.ClientID %>").keypress(function (event) {
                return isNumeric("#<%= txtOtherRep.ClientID %>", event);
            });
            $("#<%= txtCredit.ClientID %>").keypress(function (event) {
                return isNumeric("#<%= txtCredit.ClientID %>", event);
            });
            $("#<%= txtDebit.ClientID %>").keypress(function (event) {
                return isNumeric("#<%= txtDebit.ClientID %>", event);
            });
        }
        
    </script>
    <asp:UpdatePanel ID="UpdatePanelMBC" runat="server">
        <ContentTemplate>
            <table border="0" cellpadding="0" cellspacing="0" align="center" width="100%">
                <tr>
                    <td align="center">
                        <div id="divMsg" runat="server" style="position: absolute; top: 130px; left: 140px;
                            width: 600px; height: 40px;" align="center">
                        </div>
                        <asp:Label ID="lblMsg" Visible="false" runat="server" Text="alert" CssClass="lbl"
                            Height="30px" Width="861px" Font-Bold="True" Font-Size="13pt" ForeColor="Green"></asp:Label>
                    </td>
                </tr>
            </table>
            <center>
                <table style="height: 50%; width: 100%;" border="0">
                    <tr>
                        <td style="width: 100%;" align="center">
                            <ajaxToolkit:TabContainer ID="ajaxTabContainer" AutoPostBack="True" CssClass="fancy fancy-blue"
                                runat="server">
                                <ajaxToolkit:TabPanel ID="AjaxTabPendingDays" runat="server" TabIndex="0">
                                    <HeaderTemplate>
                                        Pending Configuration</HeaderTemplate>
                                    <ContentTemplate>
                                        <asp:Panel ID="PnlPendingDays" Height="445px" Width="80%" runat="server">
                                            <table border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF" width="100%"
                                                align="center">
                                                <tr>
                                                    <td valign="bottom" align="center">
                                                        <table border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF" width="60%">
                                                            <tr>
                                                                <td>
                                                                    <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                                </td>
                                                                <td background="Images/cureve_03.jpg" align="left">
                                                                    <div class="subTitle">
                                                                        Pending Configuration</div>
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
                                                                        <tr>
                                                                            <td align="center">
                                                                                <table cellpadding="0" cellspacing="0" border="0" width="100%">
                                                                                    <tr>
                                                                                        <td>
                                                                                            <asp:Label ID="lblFinName" runat="server" Text="Financial Name" Width="105px" CssClass="lbl"
                                                                                                ForeColor="#993333" Font-Bold="True"></asp:Label>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:DropDownList ID="ddlFinName" runat="server" Width="154px" CssClass="ddl" ToolTip="Financial Name"
                                                                                                AutoPostBack="True" OnSelectedIndexChanged="ddlFinName_SelectedIndexChanged">
                                                                                            </asp:DropDownList>
                                                                                            <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                * </font>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:Label ID="lblEntityName" runat="server" Text="Entity Name" CssClass="lbl" ForeColor="#993333"
                                                                                                Font-Bold="True" />
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:DropDownList ID="ddlEntityName" runat="server" Width="155px" CssClass="ddl"
                                                                                                ToolTip="Entity Name" AutoPostBack="True" OnSelectedIndexChanged="ddlEntityName_SelectedIndexChanged">
                                                                                            </asp:DropDownList>
                                                                                            <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                * </font>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td>
                                                                                            <asp:Label ID="lblReason" runat="server" Text="Reason" Visible="False" CssClass="lbl"></asp:Label>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:DropDownList ID="ddlReason" runat="server" AutoPostBack="True" AutoCompleteType="Disabled"
                                                                                                Visible="False" onfocus="disableautocompletion(this.id);" CssClass="ddl" ToolTip="Reason">
                                                                                            </asp:DropDownList>
                                                                                        </td>
                                                                                        <%--  </tr>
                                                                                    <tr>--%>
                                                                                        <td>
                                                                                            <asp:Label ID="lblRemark" runat="server" Text="Remarks" Visible="False" CssClass="lbl"></asp:Label>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="txtRemarks" runat="server" AutoCompleteType="Disabled" Visible="False"
                                                                                                onfocus="disableautocompletion(this.id);" CssClass="txt" ToolTip="Remarks" MaxLength="50"></asp:TextBox>
                                                                                        </td>
                                                                                    </tr>
                                                                                </table>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td>
                                                                                <fieldset style="width: 600px">
                                                                                    <legend><span style="font-size: 11px; color: #2F90AF; font-family: Verdana"><b>Pending
                                                                                        Days</b></span></legend>
                                                                                    <table cellpadding="1px" cellspacing="1px" style="width: 100%;">
                                                                                        <tr>
                                                                                            <td align="left" width="30%" height="35px">
                                                                                                <asp:Label ID="lblPending" runat="server" CssClass="lbl" Text="Pending transactions hold days"></asp:Label>
                                                                                            </td>
                                                                                            <td width="17%" align="left" height="35px">
                                                                                                <asp:TextBox ID="txtPending" AutoCompleteType="Disabled" MaxLength="2" runat="server"
                                                                                                    CssClass="txt" ToolTip="Enter no. of Days for Pending E.g 1 day" Width="64px"></asp:TextBox>
                                                                                            </td>
                                                                                            <td align="center" width="28%" height="35px">
                                                                                                <asp:Label ID="lblPurgeMonth" runat="server" CssClass="lbl" Text="Minimum Months To Purge"></asp:Label>
                                                                                            </td>
                                                                                            <td width="20%" align="left" height="35px">
                                                                                                <asp:TextBox ID="txtPurgeMonth" AutoCompleteType="Disabled" MaxLength="2" runat="server"
                                                                                                    CssClass="txt" ToolTip="Enter Months To Purge E.g 1 for One Month" Width="64px"></asp:TextBox>
                                                                                            </td>
                                                                                        </tr>
                                                                                    </table>
                                                                                </fieldset>
                                                                            </td>
                                                                        </tr>
                                                                        <tr align="center">
                                                                            <td align="center">
                                                                                <table>
                                                                                    <tr>
                                                                                        <td>
                                                                                            <asp:Button ID="btnEdit" OnClick="btnEdit_Click" runat="server" Text="Edit" CssClass="bluebtn"
                                                                                                BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                                                            <asp:Button ID="btnSave" OnClick="btnSave_Click" runat="server" Text="Save" CssClass="bluebtn"
                                                                                                BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                                                            <asp:Button ID="btnDelete" OnClick="btnDelete_Click" runat="server" Text="Delete"
                                                                                                CssClass="redbtnbig" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                                                            </asp:Button>
                                                                                            <asp:Button ID="btnCancel" OnClick="btnCancel_Click" runat="server" Text="Cancel"
                                                                                                CssClass="redbtn" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                                                            </asp:Button>
                                                                                        </td>
                                                                                    </tr>
                                                                                </table>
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
                                            </table>
                                        </asp:Panel>
                                    </ContentTemplate>
                                </ajaxToolkit:TabPanel>
                                <ajaxToolkit:TabPanel ID="AjaxTabRuleBased" runat="server" TabIndex="1">
                                    <HeaderTemplate>
                                        Rule Based Configuration
                                    </HeaderTemplate>
                                    <ContentTemplate>
                                        <asp:Panel ID="PnlRuleBased" Height="445px" Width="90%" runat="server">
                                            <table border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF" width="100%"
                                                align="center">
                                                <tr>
                                                    <td valign="bottom" align="center">
                                                        <table border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF" width="60%">
                                                            <tr>
                                                                <td>
                                                                    <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                                </td>
                                                                <td background="Images/cureve_03.jpg" align="left">
                                                                    <div class="subTitle">
                                                                        Rule Based Configuration</div>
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
                                                                        <tr>
                                                                            <td>
                                                                                <table style="width: 100%">
                                                                                    <tr>
                                                                                        <td>
                                                                                            <asp:Label ID="lblFinNameRule" runat="server" Text="Financial Name" Width="105px"
                                                                                                CssClass="lbl" ForeColor="#993333" Font-Bold="true"></asp:Label>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:DropDownList ID="ddlFinNameRule" runat="server" Width="154px" CssClass="ddl"
                                                                                                ToolTip="Financial Name" AutoPostBack="true" OnSelectedIndexChanged="ddlFinNameRule_SelectedIndexChanged">
                                                                                            </asp:DropDownList>
                                                                                            <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                * </font>
                                                                                        </td>
                                                                                        <td align="center">
                                                                                            <asp:Label ID="lblEntity" runat="server" CssClass="lbl" Text="Entity Name"> </asp:Label>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:DropDownList ID="ddlentityrulbased" runat="server" Width="80px" CssClass="ddl"
                                                                                                ToolTip="Entity Name" AutoPostBack="true">
                                                                                            </asp:DropDownList>
                                                                                        </td>
                                                                                        <td align="center">
                                                                                            <asp:Label ID="Label13" runat="server" CssClass="lbl" Text="Field Name"> </asp:Label>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:DropDownList ID="ddlFieldName" runat="server" Width="80px" CssClass="ddl" ToolTip="Entity Name"
                                                                                                AutoPostBack="true" OnSelectedIndexChanged="ddlFieldName_SelectedIndexChanged">
                                                                                            </asp:DropDownList>
                                                                                        </td>
                                                                                    </tr>
                                                                                </table>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="left">
                                                                                <fieldset style="width: 590px">
                                                                                    <legend><span style="font-size: 11px; color: #2F90AF; font-family: Verdana"><b>Date
                                                                                        Difference</b></span></legend>
                                                                                    <table style="height: 2px; width: 590px;">
                                                                                        <tr>
                                                                                            <td align="center">
                                                                                                <asp:Label ID="lblSLM1" runat="server" CssClass="lbl" Text=""> </asp:Label>
                                                                                            </td>
                                                                                            <td>
                                                                                                <asp:Label ID="lblfromlessthan" runat="server" CssClass="lbl" Text=""> </asp:Label>
                                                                                            </td>
                                                                                            <td align="center">
                                                                                                <asp:Label ID="lblSLM11" runat="server" CssClass="lbl" Text="Upto"> </asp:Label>
                                                                                            </td>
                                                                                            <td>
                                                                                                <asp:TextBox MaxLength="3" ID="txtlessthandate" AutoCompleteType="Disabled" runat="server"
                                                                                                    CssClass="txt" ToolTip="Other Customer Wait Days" Width="30px"></asp:TextBox>
                                                                                            </td>
                                                                                            <td align="left">
                                                                                                <asp:Label ID="lblSLM2" runat="server" CssClass="lbl" Text=" days less than the"></asp:Label>
                                                                                            </td>
                                                                                            <td>
                                                                                                <td>
                                                                                                    <asp:DropDownList ID="ddlEntitydate2" runat="server" Width="80px" CssClass="ddl"
                                                                                                        ToolTip="Entity Name" AutoPostBack="true">
                                                                                                    </asp:DropDownList>
                                                                                                </td>
                                                                                            </td>
                                                                                            <td>
                                                                                                <asp:Label ID="lblSLM22" runat="server" CssClass="lbl" Text="date can Reconcile"> </asp:Label>
                                                                                            </td>
                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td align="center">
                                                                                                <asp:Label ID="lblmorethan" runat="server" CssClass="lbl" Text=" "> </asp:Label>
                                                                                            </td>
                                                                                            <td>
                                                                                                <asp:Label ID="lblfrommorethan" runat="server" CssClass="lbl" Text=" "> </asp:Label>
                                                                                            </td>
                                                                                            <td align="center">
                                                                                                <asp:Label ID="Label2" runat="server" CssClass="lbl" Text="Upto"> </asp:Label>
                                                                                            </td>
                                                                                            <td>
                                                                                                <asp:TextBox MaxLength="3" ID="txtmorethan" AutoCompleteType="Disabled" runat="server"
                                                                                                    CssClass="txt" ToolTip="Other Customer Wait Days" Width="30px"></asp:TextBox>
                                                                                            </td>
                                                                                            <td align="left">
                                                                                                <asp:Label ID="Label3" runat="server" CssClass="lbl" Text=" days More than the"></asp:Label>
                                                                                            </td>
                                                                                            <td>
                                                                                                <td>
                                                                                                    <asp:DropDownList ID="ddlEntitydate4" runat="server" Width="80px" CssClass="ddl"
                                                                                                        ToolTip="Entity Name" AutoPostBack="true">
                                                                                                    </asp:DropDownList>
                                                                                                </td>
                                                                                            </td>
                                                                                            <td>
                                                                                                <asp:Label ID="Label4" runat="server" CssClass="lbl" Text="date can Reconcile"> </asp:Label>
                                                                                            </td>
                                                                                        </tr>
                                                                                    </table>
                                                                                </fieldset>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td>
                                                                                <fieldset style="width: 590px">
                                                                                    <legend><span style="font-size: 11px; color: #2F90AF; font-family: Verdana"><b>Percentage
                                                                                        Difference</b></span></legend>
                                                                                    <table width="100%">
                                                                                        <tr>
                                                                                            <td align="center">
                                                                                                <asp:Label ID="lblpersentless" runat="server" CssClass="lbl" Text=""> </asp:Label>
                                                                                            </td>
                                                                                            <td>
                                                                                                <asp:Label ID="lblpersentlessfrom" runat="server" CssClass="lbl" Text=""> </asp:Label>
                                                                                            </td>
                                                                                            <td align="center">
                                                                                                <asp:Label ID="Label6" runat="server" CssClass="lbl" Text="Upto"> </asp:Label>
                                                                                            </td>
                                                                                            <td>
                                                                                                <asp:TextBox MaxLength="3" ID="txtamountless" AutoCompleteType="Disabled" runat="server"
                                                                                                    CssClass="txt" ToolTip="Other Customer Wait Days" Width="30px"></asp:TextBox>
                                                                                            </td>
                                                                                            <td align="left">
                                                                                                <asp:Label ID="Label7" runat="server" CssClass="lbl" Text=" % more than the "></asp:Label>
                                                                                            </td>
                                                                                            <td>
                                                                                                <td>
                                                                                                    <asp:DropDownList ID="ddlpersont2" runat="server" Width="80px" CssClass="ddl" ToolTip="Entity Name"
                                                                                                        AutoPostBack="true">
                                                                                                    </asp:DropDownList>
                                                                                                </td>
                                                                                            </td>
                                                                                            <td>
                                                                                                <asp:Label ID="Label8" runat="server" CssClass="lbl" Text="date can Reconcile"> </asp:Label>
                                                                                            </td>
                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td align="center">
                                                                                                <asp:Label ID="lblpersenmorethan" runat="server" CssClass="lbl" Text=""> </asp:Label>
                                                                                            </td>
                                                                                            <td>
                                                                                                <asp:Label ID="lblpersentmore" runat="server" CssClass="lbl" Text=""> </asp:Label>
                                                                                            </td>
                                                                                            <td align="center">
                                                                                                <asp:Label ID="Label10" runat="server" CssClass="lbl" Text="Upto"> </asp:Label>
                                                                                            </td>
                                                                                            <td>
                                                                                                <asp:TextBox MaxLength="3" ID="txtamtmore" AutoCompleteType="Disabled" runat="server"
                                                                                                    CssClass="txt" ToolTip="Other Customer Wait Days" Width="30px"></asp:TextBox>
                                                                                            </td>
                                                                                            <td align="left">
                                                                                                <asp:Label ID="Label11" runat="server" CssClass="lbl" Text=" % Less than the "></asp:Label>
                                                                                            </td>
                                                                                            <td>
                                                                                                <td>
                                                                                                    <asp:DropDownList ID="ddlpersont4" runat="server" Width="80px" CssClass="ddl" ToolTip="Entity Name"
                                                                                                        AutoPostBack="true">
                                                                                                    </asp:DropDownList>
                                                                                                </td>
                                                                                            </td>
                                                                                            <td>
                                                                                                <asp:Label ID="Label12" runat="server" CssClass="lbl" Text="date can Reconcile"> </asp:Label>
                                                                                            </td>
                                                                                        </tr>
                                                                                    </table>
                                                                                </fieldset>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td>
                                                                                <fieldset style="width: 590px">
                                                                                    <legend><span style="font-size: 11px; color: #2F90AF; font-family: Verdana"><b>Range
                                                                                        Difference</b></span></legend>
                                                                                    <table width="100%">
                                                                                        <tr>
                                                                                            <td align="center">
                                                                                                <asp:Label ID="lblrange" runat="server" CssClass="lbl" Text=""> </asp:Label>
                                                                                            </td>
                                                                                            <td>
                                                                                                <asp:Label ID="lblrangeless" runat="server" CssClass="lbl" Text=""> </asp:Label>
                                                                                            </td>
                                                                                            <td align="center">
                                                                                                <asp:Label ID="Label15" runat="server" CssClass="lbl" Text=" Between From "> </asp:Label>
                                                                                            </td>
                                                                                            <td>
                                                                                                <asp:TextBox MaxLength="3" ID="txtfrmamt" runat="server" CssClass="txt" ToolTip=""
                                                                                                    Width="30px"></asp:TextBox>
                                                                                            </td>
                                                                                            <td align="left">
                                                                                                <asp:Label ID="Label16" runat="server" CssClass="lbl" Text=" to "></asp:Label>
                                                                                            </td>
                                                                                            <td>
                                                                                                <asp:TextBox MaxLength="3" ID="txttoamt" AutoCompleteType="Disabled" runat="server"
                                                                                                    CssClass="txt" ToolTip="" Width="30px"></asp:TextBox>
                                                                                            </td>
                                                                                            <td>
                                                                                                <td>
                                                                                                    <asp:DropDownList ID="ddlentityrange2" runat="server" Width="80px" CssClass="ddl"
                                                                                                        ToolTip="Entity Name" AutoPostBack="true">
                                                                                                    </asp:DropDownList>
                                                                                                </td>
                                                                                            </td>
                                                                                            <td>
                                                                                                <asp:Label ID="Label17" runat="server" CssClass="lbl" Text=" can Reconcile"> </asp:Label>
                                                                                            </td>
                                                                                        </tr>
                                                                                    </table>
                                                                                </fieldset>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td>
                                                                                <fieldset style="width: 590px">
                                                                                    <legend><span style="font-size: 11px; color: #2F90AF; font-family: Verdana"><b>Flat
                                                                                        Amount Difference</b></span></legend>
                                                                                    <table width="100%">
                                                                                        <tr>
                                                                                            <td align="center">
                                                                                                <asp:Label ID="lblamontlessthan" runat="server" CssClass="lbl" Text=""> </asp:Label>
                                                                                            </td>
                                                                                            <td>
                                                                                                <asp:Label ID="lblamtless" runat="server" CssClass="lbl" Text=""> </asp:Label>
                                                                                            </td>
                                                                                            <td align="center">
                                                                                                <asp:Label ID="Label23" runat="server" CssClass="lbl" Text=" Equals to "> </asp:Label>
                                                                                            </td>
                                                                                            <td>
                                                                                                <asp:TextBox MaxLength="3" ID="txtamt1" AutoCompleteType="Disabled" runat="server"
                                                                                                    CssClass="txt" ToolTip="" Width="30px"></asp:TextBox>
                                                                                            </td>
                                                                                            <td align="left">
                                                                                                <asp:Label ID="Label24" runat="server" CssClass="lbl" Text=" More than the  "></asp:Label>
                                                                                            </td>
                                                                                            <td>
                                                                                                <td>
                                                                                                    <asp:DropDownList ID="ddlentityAMt2" runat="server" Width="80px" CssClass="ddl" ToolTip="Entity Name"
                                                                                                        AutoPostBack="true">
                                                                                                    </asp:DropDownList>
                                                                                                </td>
                                                                                            </td>
                                                                                            <td>
                                                                                                <asp:Label ID="Label25" runat="server" CssClass="lbl" Text=" can Reconcile"> </asp:Label>
                                                                                            </td>
                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td align="center">
                                                                                                <asp:Label ID="lblamtmorethan" runat="server" CssClass="lbl" Text=""> </asp:Label>
                                                                                            </td>
                                                                                            <td>
                                                                                                <asp:Label ID="lblamtmore" runat="server" CssClass="lbl" Text=""> </asp:Label>
                                                                                            </td>
                                                                                            <td align="center">
                                                                                                <asp:Label ID="Label27" runat="server" CssClass="lbl" Text=" Equals to "> </asp:Label>
                                                                                            </td>
                                                                                            <td>
                                                                                                <asp:TextBox MaxLength="3" ID="txtamt2" AutoCompleteType="Disabled" runat="server"
                                                                                                    CssClass="txt" ToolTip="" Width="30px"></asp:TextBox>
                                                                                            </td>
                                                                                            <td align="left">
                                                                                                <asp:Label ID="Label28" runat="server" CssClass="lbl" Text=" Less than the "></asp:Label>
                                                                                            </td>
                                                                                            <td>
                                                                                                <td>
                                                                                                    <asp:DropDownList ID="ddlentityAMt4" runat="server" Width="80px" CssClass="ddl" ToolTip="Entity Name"
                                                                                                        AutoPostBack="true">
                                                                                                    </asp:DropDownList>
                                                                                                </td>
                                                                                            </td>
                                                                                            <td>
                                                                                                <asp:Label ID="Label29" runat="server" CssClass="lbl" Text=" can Reconcile"> </asp:Label>
                                                                                            </td>
                                                                                        </tr>
                                                                                    </table>
                                                                                </fieldset>
                                                                            </td>
                                                                        </tr>
                                                                        <tr align="center">
                                                                            <td>
                                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                    * Enter Parameters as 0 if you want to disable Rule Based Reconciliation </font>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td>
                                                                                <asp:Label ID="lblReason1" runat="server" Text="Reason" Visible="false" CssClass="lbl"></asp:Label>
                                                                            </td>
                                                                            <td>
                                                                                <asp:DropDownList ID="ddlReason1" runat="server" AutoPostBack="true" AutoCompleteType="Disabled"
                                                                                    Visible="false" onfocus="disableautocompletion(this.id);" CssClass="ddl" ToolTip="Reason">
                                                                                </asp:DropDownList>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td>
                                                                                <asp:Label ID="lblRemark1" runat="server" Text="Remarks" Visible="false" CssClass="lbl"></asp:Label>
                                                                            </td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtRemarks1" runat="server" AutoCompleteType="Disabled" Visible="false"
                                                                                    onfocus="disableautocompletion(this.id);" CssClass="txt" ToolTip="Remarks" MaxLength="50"></asp:TextBox>
                                                                            </td>
                                                                        </tr>
                                                                        <tr align="center">
                                                                            <td>
                                                                                <table>
                                                                                    <tr>
                                                                                        <td>
                                                                                            <asp:Button ID="btnEditRule" OnClick="btnEdit_Click" runat="Server" Text="Edit" CssClass="bluebtn"
                                                                                                BackColor="transparent" BorderStyle="None" BorderColor="transparent"></asp:Button>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:Button ID="btnSaveRule" OnClick="btnSave_Click" runat="Server" Text="Save" CssClass="bluebtn"
                                                                                                BackColor="transparent" BorderStyle="None" BorderColor="transparent"></asp:Button>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:Button ID="btnDeleteRule" OnClick="btnDelete_Click" runat="server" Text="Delete"
                                                                                                CssClass="redbtnbig" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                                                            </asp:Button>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:Button ID="btnCancelRule" OnClick="btnCancel_Click" runat="server" Text="Cancel"
                                                                                                CssClass="redbtn" BackColor="transparent" BorderStyle="None" BorderColor="transparent">
                                                                                            </asp:Button>
                                                                                        </td>
                                                                                    </tr>
                                                                                </table>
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
                                            </table>
                                        </asp:Panel>
                                    </ContentTemplate>
                                </ajaxToolkit:TabPanel>
                                <ajaxToolkit:TabPanel ID="AjaxTabDisputeConfig" runat="server" TabIndex="2">
                                    <HeaderTemplate>
                                        Dispute Configuration
                                    </HeaderTemplate>
                                    <ContentTemplate>
                                        <asp:Panel ID="PnlSQL" Height="440px" Width="100%" runat="server">
                                            <table border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF" width="90%"
                                                align="center">
                                                <tr>
                                                    <td valign="bottom" align="center">
                                                        <table border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF" width="60%">
                                                            <tr>
                                                                <td>
                                                                    <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                                </td>
                                                                <td background="Images/cureve_03.jpg" align="left" style="width: 522px">
                                                                    <div class="subTitle">
                                                                        Dispute Configuration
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
                                                                <td align="center" valign="middle" style="width: 522px">
                                                                    <div style="position: relative;" id="Div3" runat="server" align="left">
                                                                        <table cellspacing="0" cellpadding="0" bgcolor="#ffffff" border="0">
                                                                            <tbody>
                                                                                <tr>
                                                                                    <td>
                                                                                        <img height="25" alt="" src="Images/cureve_01.jpg" width="10" />
                                                                                    </td>
                                                                                    <td align="left" width="100%" style="background-image: url(Images/cureve_03.jpg);
                                                                                        background-repeat: repeat-x">
                                                                                        <div style="width: auto" class="subTitle">
                                                                                            Dispute Management Configutration</div>
                                                                                    </td>
                                                                                    <td style="width: 15px">
                                                                                        <img height="25px" alt="" src="Images/cureve_05.jpg" width="10" />
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td style="height: 35px" valign="top" background="Images/cureve_06.jpg">
                                                                                        <img height="1" alt="" src="Images/cureve_06.jpg" width="10" />
                                                                                    </td>
                                                                                    <td style="height: 35px" align="center">
                                                                                        <table>
                                                                                            <tr>
                                                                                                <td>
                                                                                                    <table style="width: 100%">
                                                                                                        <tr>
                                                                                                            <td>
                                                                                                                <asp:Label ID="lblFinNameDispute" runat="server" Text="Financial Name" Width="105px"
                                                                                                                    CssClass="lbl" ForeColor="#993333" Font-Bold="true"></asp:Label>
                                                                                                            </td>
                                                                                                            <td>
                                                                                                                <asp:DropDownList ID="ddlFinNameDispute" runat="server" Width="154px" CssClass="ddl"
                                                                                                                    ToolTip="Financial Name" AutoPostBack="true" OnSelectedIndexChanged="ddlFinNameDispute_SelectedIndexChanged">
                                                                                                                </asp:DropDownList>
                                                                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                                    * </font>
                                                                                                            </td>
                                                                                                            <td>
                                                                                                                <asp:Label ID="lblEntityDispute" runat="server" Text="Entity Name" CssClass="lbl"
                                                                                                                    ForeColor="#993333" Font-Bold="true" />
                                                                                                            </td>
                                                                                                            <td>
                                                                                                                <asp:DropDownList ID="ddlEntityDispute" runat="server" Width="155px" CssClass="ddl"
                                                                                                                    OnSelectedIndexChanged="ddlEntityDispute_SelectedIndexChanged" ToolTip="Entity Name"
                                                                                                                    AutoPostBack="true">
                                                                                                                </asp:DropDownList>
                                                                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                                    * </font>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                    </table>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td>
                                                                                                    <fieldset style="width: 750px">
                                                                                                        <legend><span style="font-size: 11px; color: #2F90AF; font-family: Verdana"><b>Dispute
                                                                                                            Management</b></span></legend>
                                                                                                        <div style="position: relative; left: 20px;">
                                                                                                            <table cellpadding="1px" cellspacing="1px" style="width: 100%;">
                                                                                                                <tr>
                                                                                                                    <td align="left" width="30%" height="35px">
                                                                                                                        <asp:Label ID="lblOurCust" runat="server" CssClass="lbl" Text="Outgoing ChargeBack Wait Days"></asp:Label>
                                                                                                                    </td>
                                                                                                                    <td width="15%" align="center" height="35px">
                                                                                                                        <asp:TextBox ID="txtOutCust" AutoCompleteType="Disabled" MaxLength="3" runat="server"
                                                                                                                            CssClass="txt" ToolTip="Our Customer Wait Days" Width="64px"></asp:TextBox>
                                                                                                                    </td>
                                                                                                                    <td align="left" width="35%" height="35px">
                                                                                                                        <asp:Label ID="lblOurRep" runat="server" CssClass="lbl" Text="Representment Wait Days [Our Customer]"></asp:Label>
                                                                                                                    </td>
                                                                                                                    <td width="15%" align="left" height="35px">
                                                                                                                        <asp:TextBox ID="txtOurRep" AutoCompleteType="Disabled" MaxLength="3" runat="server"
                                                                                                                            CssClass="txt" ToolTip="Representment Wait Days [Our Customer]" Width="64px"></asp:TextBox>
                                                                                                                    </td>
                                                                                                                </tr>
                                                                                                                <tr>
                                                                                                                    <td align="left" width="35%" height="35px">
                                                                                                                        <asp:Label ID="lblOtherCust" runat="server" CssClass="lbl" Text="Incoming ChargeBack Wait Days"></asp:Label>
                                                                                                                    </td>
                                                                                                                    <td width="15%" align="center" height="35px">
                                                                                                                        <asp:TextBox ID="txtOtherCust" AutoCompleteType="Disabled" MaxLength="3" runat="server"
                                                                                                                            CssClass="txt" ToolTip="Other Customer Wait Days" Width="63px"></asp:TextBox>
                                                                                                                    </td>
                                                                                                                    <td align="left" width="35%" height="35px">
                                                                                                                        <asp:Label ID="lblOtherRep" runat="server" CssClass="lbl" Text="Representment Wait Days [Other Customer]"></asp:Label>
                                                                                                                    </td>
                                                                                                                    <td width="15%" align="left" height="35px">
                                                                                                                        <asp:TextBox ID="txtOtherRep" AutoCompleteType="Disabled" MaxLength="3" runat="server"
                                                                                                                            CssClass="txt" ToolTip="Representment Wait Days [Other Customer]" Width="63px"></asp:TextBox>
                                                                                                                    </td>
                                                                                                                </tr>
                                                                                                                <tr>
                                                                                                                    <td align="left" width="30%" height="35px">
                                                                                                                        <asp:Label ID="lblCredit" runat="server" CssClass="lbl" Text="Credit Adjustment Wait Days"></asp:Label>
                                                                                                                    </td>
                                                                                                                    <td width="15%" align="center" height="35px">
                                                                                                                        <asp:TextBox ID="txtCredit" AutoCompleteType="Disabled" MaxLength="3" runat="server"
                                                                                                                            CssClass="txt" ToolTip="Credit Adjustment Wait Days" Width="63px"></asp:TextBox>
                                                                                                                    </td>
                                                                                                                    <td align="left" width="35%" height="35px">
                                                                                                                        <asp:Label ID="lblDebit" runat="server" CssClass="lbl" Text="Debit Adjustment Wait Days"></asp:Label>
                                                                                                                    </td>
                                                                                                                    <td width="15%" align="left" height="35px">
                                                                                                                        <asp:TextBox ID="txtDebit" AutoCompleteType="Disabled" MaxLength="3" runat="server"
                                                                                                                            CssClass="txt" ToolTip="Debit Adjustment Wait Days" Width="63px"></asp:TextBox>
                                                                                                                    </td>
                                                                                                                </tr>
                                                                                                                <tr>
                                                                                                                    <td>
                                                                                                                        <asp:Label ID="lblReason2" runat="server" Text="Reason" Visible="false" CssClass="lbl"></asp:Label>
                                                                                                                    </td>
                                                                                                                    <td>
                                                                                                                        <asp:DropDownList ID="ddlReason2" runat="server" AutoPostBack="true" AutoCompleteType="Disabled"
                                                                                                                            Visible="false" onfocus="disableautocompletion(this.id);" CssClass="ddl" ToolTip="Reason">
                                                                                                                        </asp:DropDownList>
                                                                                                                    </td>
                                                                                                                </tr>
                                                                                                                <tr>
                                                                                                                    <td>
                                                                                                                        <asp:Label ID="lblRemark2" runat="server" Text="Remarks" Visible="false" CssClass="lbl"></asp:Label>
                                                                                                                    </td>
                                                                                                                    <td>
                                                                                                                        <asp:TextBox ID="txtRemarks2" runat="server" AutoCompleteType="Disabled" Visible="false"
                                                                                                                            onfocus="disableautocompletion(this.id);" CssClass="txt" ToolTip="Remarks" MaxLength="50"></asp:TextBox>
                                                                                                                    </td>
                                                                                                                </tr>
                                                                                                            </table>
                                                                                                        </div>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td align="center">
                                                                                                    <table>
                                                                                                        <tr>
                                                                                                            <td>
                                                                                                                <asp:Button ID="btnEditDisp" OnClick="btnEdit_Click" runat="Server" Text="Edit" CssClass="bluebtn"
                                                                                                                    BackColor="transparent" BorderStyle="None" BorderColor="transparent"></asp:Button>
                                                                                                            </td>
                                                                                                            <td>
                                                                                                                <asp:Button ID="btnSaveDisp" OnClick="btnSave_Click" runat="Server" Text="Save" CssClass="bluebtn"
                                                                                                                    BackColor="transparent" BorderStyle="None" BorderColor="transparent"></asp:Button>
                                                                                                            </td>
                                                                                                            <td>
                                                                                                                <asp:Button ID="btnDeleteDisp" OnClick="btnDelete_Click" runat="server" Text="Delete"
                                                                                                                    CssClass="redbtnbig" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                                                                                </asp:Button>
                                                                                                            </td>
                                                                                                            <td>
                                                                                                                <asp:Button ID="btnCancelDisp" OnClick="btnCancel_Click" runat="server" Text="Cancel"
                                                                                                                    CssClass="redbtn" BackColor="transparent" BorderStyle="None" BorderColor="transparent">
                                                                                                                </asp:Button>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                    </table>
                                                                                                </td>
                                                                                            </tr>
                                                                                        </table>
                                                                                    </td>
                                                                                    <td style="width: 15px; height: 35px" background="Images/cureve_08.jpg">
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td style="height: 15px">
                                                                                        <img height="15" alt="" src="Images/cureve_11.jpg" width="10" />
                                                                                    </td>
                                                                                    <td style="height: 15px" background="Images/cureve_12.jpg">
                                                                                        <img height="15" src="Images/cureve_12.jpg" width="1" />
                                                                                    </td>
                                                                                    <td style="width: 15px; height: 15px">
                                                                                        <img height="15" alt="" src="Images/cureve_14.jpg" width="14" />
                                                                                    </td>
                                                                                </tr>
                                                                            </tbody>
                                                                        </table>
                                                                    </div>
                                                                </td>
                                                                <td background="Images/cureve_08.jpg">
                                                                    &nbsp;
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <img src="Images/cureve_11.jpg" width="10" height="15" alt="">
                                                                </td>
                                                                <td background="Images/cureve_12.jpg" style="width: 522px">
                                                                    <img src="Images/cureve_12.jpg" width="1" height="15">
                                                                </td>
                                                                <td>
                                                                    <img src="Images/cureve_14.jpg" width="14" height="15" alt="">
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                        </asp:Panel>
                                    </ContentTemplate>
                                </ajaxToolkit:TabPanel>
                            </ajaxToolkit:TabContainer>
                        </td>
                    </tr>
                </table>
            </center>
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:HiddenField ID="hfUpdateId" runat="server" />
</asp:Content>
