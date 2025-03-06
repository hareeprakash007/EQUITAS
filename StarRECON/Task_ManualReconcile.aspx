<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage.Master"
    CodeBehind="Task_ManualReconcile.aspx.cs" Inherits="StarRecon.Task_ManualReconcile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript" language="javascript">
        function pageLoad() {
            $(".txtDisputeRegDatePick").datepicker();
            $("#<%=divTxnRootGrid.ClientID %>").css("width", $(window).width() * 66 / 100 + "px");
            $("#<%=gvTxn.ClientID %>").css("width", $(window).width() * 66 / 100 + "px");
            $("#<%=divTxnGridFooter.ClientID %>").css("width", $(window).width() * 66 / 100 + "px");
            $("#<%=gvChildTxn.ClientID %>").css("width", $(window).width() * 66 / 100 + "px");
            $("#<%=divTxnChildGrid.ClientID %>").css("width", $(window).width() * 66 / 100 + "px");
            $("#<%=divTxnStatusGrid.ClientID %>").css("width", $(window).width() * 66 / 100 + "px");
            $("#<%=gvTxnDisputeStatus.ClientID %>").css("width", $(window).width() * 66 / 100 + "px");
            $("#<%=fsTxnStatus.ClientID %>").css("width", $(window).width() * 50 / 100 + "px");
            $("#<%= txtStartRegisterDate.ClientID %>").unbind();
            $("#<%= txtStartRegisterDate.ClientID %>").datepicker(
            {
                defaultDate: "+1w",
                changeMonth: true,
                numberOfMonths: 1,
                onClose: function (selectedDate) {
                    $("#<%= txtEndRegisterDate.ClientID %>").datepicker("option", "minDate", selectedDate);
                }
            });
            $("#<%= txtStartRegisterDate.ClientID %>").keypress(function (event) { event.preventDefault(); });

            $("#<%= txtEndRegisterDate.ClientID %>").unbind();
            $("#<%= txtEndRegisterDate.ClientID %>").datepicker({
                defaultDate: "+1w",
                changeMonth: true,
                numberOfMonths: 1,
                onClose: function (selectedDate) {
                    $("#<%= txtStartRegisterDate.ClientID %>").datepicker("option", "maxDate", selectedDate);
                }
            });
            $("#<%= txtEndRegisterDate.ClientID %>").keypress(function (event) { event.preventDefault(); });


            //            $(document).ready(function () {
            //                //Dropdownlist Selectedchange event
            //                $('#ddlTransactionType').change(function () {
            //                alert()
            //                })
            //            });
            $("#<%= txtStartTxnDate.ClientID %>").unbind();
            $("#<%= txtStartTxnDate.ClientID %>").datepicker(
            {
                defaultDate: "+1w",
                changeMonth: true,
                numberOfMonths: 1,
                onClose: function (selectedDate) {
                    $("#<%= txtEndTxnDate.ClientID %>").datepicker("option", "minDate", selectedDate);
                }
            });
            $("#<%= txtStartTxnDate.ClientID %>").keypress(function (event) { event.preventDefault(); });
            $("#<%= txtEndTxnDate.ClientID %>").unbind();
            $("#<%= txtEndTxnDate.ClientID %>").datepicker(
            {
                defaultDate: "+1w",
                changeMonth: true,
                numberOfMonths: 1,
                onClose: function (selectedDate) {
                    $("#<%= txtStartTxnDate.ClientID %>").datepicker("option", "maxDate", selectedDate);
                }
            });
            $("#<%= txtEndTxnDate.ClientID %>").keypress(function (event) { event.preventDefault(); });

            $('#<%= chkSelectUnSelect.ClientID%>').click(
             function () {
                 $("#<%= chkTerminalId.ClientID%> INPUT[type='checkbox']").attr('checked', $('#<%= chkSelectUnSelect.ClientID%>').is(':checked'));
             });
            $("#<%= ddlRemarks.ClientID %>").change(function (event) {
                if ($("#<%= ddlRemarks.ClientID %>").val() != "OTHERS") {
                    $("#<%= txtRemarks.ClientID %>").attr('disabled', 'disabled');
                    $("#<%= txtRemarks.ClientID %>").val('');
                }
                else {
                    $("#<%= txtRemarks.ClientID %>").val('');
                    $("#<%= txtRemarks.ClientID %>").removeAttr('disabled');
                }
            });



            $("#<%= btnMatchTxn.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if (($("#<%= ddlRemarks.ClientID %>").val() == "0" && $("#<%= txtRemarks.ClientID %>").val() == "") && (($('#UserMode').val() == "D") || ($('#UserMode').val() == "M"))) {
                    Msg = Msg + Count + '. Please select the Remarks.' + '\n';
                    Count++;
                }
                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                    return true;
            });

            $("#<%= btnReset.ClientID %>").click(function () {
                alert("Clearing Values");
                $("#<%= txtStartTxnDate.ClientID %>").val('');
                $("#<%= txtEndTxnDate.ClientID %>").val('');
                $("#<%= txtCHN.ClientID %>").val('');
                $("#<%= ddlTxnSearchFrm.ClientID %>").val('0');
                $("#<%= txtStartRegisterDate.ClientID %>").val('');
                $("#<%= txtEndRegisterDate.ClientID %>").val('');
                $("#<%= ddlTransactionType.ClientID %>").val('');
                $("#<%= txtStartTxnDate.ClientID %>").val('');
                $("#<%= txtStartTxnDate.ClientID %>").val('');
              
                
            });

            $("#<%= btnFilter.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= ddlBankType.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Select Financial Name.' + '\n';
                    Count++;
                }
                if ($("#<%= txtStartTxnDate.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please select the Transaction Start Date.' + '\n';
                    Count++;
                }
                if ($("#<%= txtEndTxnDate.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please select the Transaction End Date.' + '\n';
                    Count++;
                }

                //                if ($("#<%= txtCHN.ClientID %>").val() == "") {
                //                    Msg = Msg + Count + '. Please enter the Card Number.' + '\n';
                //                    Count++;
                //                }


                if ($("#<%= ddlTxnSearchFrm.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Select Transaction Search From.' + '\n';
                    Count++;
                }
                ////                var fit_start_time = $("#txtStartTxnDate").val(); //2013-09-5
                ////                var fit_end_time = $("#txtEndTxnDate").val(); //2013-09-10
                ////                alert(fit_start_time);
                ////                alert(fit_end_time);
                ////                if (Date.parse(fit_start_time) <= Date.parse(fit_end_time)) {
                ////                    Msg = Msg + Count + '. Select Transaction From date should be less than or equal to Transaction To Date.' + '\n';
                ////                    Count++;
                ////                }
                if ($("#<%= txtStartRegisterDate.ClientID %>").val() != "" && $("#<%= txtEndRegisterDate.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please Select Register From date and To Date.' + '\n';
                    Count++;
                }
                //                if ($("#<%= txtStartRegisterDate.ClientID %>").val() <= $("#<%= txtEndRegisterDate.ClientID %>").val()) {
                //                    Msg = Msg + Count + '. Select Register From date should be less than or equal to Register To Date.' + '\n';
                //                    Count++;
                //                }
                //                if ($("#<%= ddlTransactionType.ClientID %>").val() == "0") {
                //                    Msg = Msg + Count + '. Select Transaction Type.' + '\n';
                //                    Count++;
                //                }
                //                if (($("#<%= ddlTransactionType.ClientID %>").val() == "1" || $("#<%= ddlTransactionType.ClientID %>").val() == "2") && $("#<%= ddlTxnSearchFrm.ClientID %>").val() == "0") {
                //                    Msg = Msg + Count + '. Select Transaction Search From.' + '\n';
                //                    Count++;
                //                }
                //                if ($("#<%= ddlTransactionType.ClientID %>").val() == "0") {
                //                    Msg = Msg + Count + '. Select Transaction Nature.' + '\n';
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

        function CalculateClaimAmt(obj) {
            var AmtTxn = obj.replace("txtAmtDispensed", "txtAmtTxn")
            var AmtClaimed = obj.replace("txtAmtDispensed", "txtAmtClaimed")

            if (document.getElementById(AmtTxn).value == "") {
                document.getElementById(obj).value = "";
                alert('Enter the Requested Amount');
                document.getElementById(AmtTxn).focus();
                return false;
            }
            else {
                if (parseInt(document.getElementById(obj).value) > parseInt(document.getElementById(AmtTxn).value)) {
                    document.getElementById(obj).value = "";
                    alert('Dispensed Amount should not greater than requested amount ');
                    document.getElementById(obj).focus();
                    return false;
                }
                else {
                    document.getElementById(AmtClaimed).value = parseInt(document.getElementById(AmtTxn).value) - parseInt(document.getElementById(obj).value);
                    return false;
                }
            }

        }
        function disableautocompletion(id) {
            var catchControl = document.getElementById(id);
            catchControl.setAttribute("autocomplete", "off");
        }
    </script>
    <style type="text/css">
        .txtManRec
        {
            font-size: 11px;
            font-family: Verdana;
            width: 150px;
            height: 17px;
            border: 1px solid #000001;
        }
        .txtDisputeRegDatePick
        {
            font-size: 11px;
            font-family: Verdana;
            width: 153px;
            border: 1px solid #000001;
        }
        .ddlManRec
        {
            font-size: 11px;
            font-family: Verdana;
            width: 150px;
            height: 19px;
            border: 1px solid #000001;
        }
    </style>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table style="height: 100%; width: 100%;">
                <tr>
                    <td style="height: 100%; width: 40%;">
                        <table class="ContainerWrapper" border="0px solid #000001;" cellpadding="2" cellspacing="0"
                            width ="300px" height="660px">
                            <tr class="ContainerHeader">
                                <td align="center">
                                    Filter Condition
                                </td>
                            </tr>
                            <tr>
                                <td class="ContainerMargin">
                                    <table class="Container" style="background-color: #E1F5FC;" cellpadding="0" cellspacing="4"
                                        width="100%" height="100%" border="0">
                                        <tr>
                                            <td>
                                                <div style="overflow: auto; height: 540px; width: 100%;">
                                                    <table style="height: 100%; width: 100%;" id="tblFilter" runat="server">
                                                        <tr style="height: 10%; width: 100%; width: 100%;">
                                                            <td align="center" valign="top">
                                                                <table>
                                                                    <tr>
                                                                        <td>
                                                                            Bank Name
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlBankType" runat="server" AutoPostBack="true" CssClass="ddlDropDown"
                                                                                ToolTip="BankType" OnSelectedIndexChanged="ddlBankType_SelectedIndexChanged">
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
                                                                        <td colspan="2">
                                                                            Transaction Date
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:TextBox ID="txtStartTxnDate" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                runat="server" Width="90px" CssClass="txtLargeTextBox" placeholder="From"></asp:TextBox>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="txtEndTxnDate" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                runat="server" Width="90px" CssClass="txtLargeTextBox" placeholder="To"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr style="height: 10%; width: 100%; width: 100%;display:none">
                                                            <td align="center" valign="top">
                                                                <table>
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            Register Date
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:TextBox ID="txtStartRegisterDate" runat="server" Width="90px" CssClass="txtLargeTextBox"
                                                                                AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);" placeholder="From"></asp:TextBox>
                                                                        </td>
                                                                        <td>
                                                                            <asp:TextBox ID="txtEndRegisterDate" runat="server" Width="90px" CssClass="txtLargeTextBox"
                                                                                AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);" placeholder="To"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr style="height: 10%; width: 100%;">
                                                            <td align="center" valign="top">
                                                                <table>
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            Transaction Time
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <ajaxToolkit:MaskedEditExtender ID="MEExtenderStartTime" TargetControlID="txtTxnStartTime"
                                                                                runat="server" Mask="99:99:99" MaskType="Time" InputDirection="LeftToRight" />
                                                                            <asp:TextBox ID="txtTxnStartTime" MaxLength="8" runat="server" Width="90px" CssClass="txtLargeTextBox"
                                                                                placeholder="StartTime"></asp:TextBox>
                                                                        </td>
                                                                        <td>
                                                                            <ajaxToolkit:MaskedEditExtender ID="MEExtenderEndTime" TargetControlID="txtTxnEndTime"
                                                                                runat="server" Mask="99:99:99" MaskType="Time" InputDirection="LeftToRight" />
                                                                            <asp:TextBox ID="txtTxnEndTime" MaxLength="8" runat="server" Width="90px" CssClass="txtLargeTextBox"
                                                                                placeholder="EndTime"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr style="height: 10%; width: 100%; width: 100%;">
                                                            <td align="center">
                                                                <table>
                                                                    <tr>
                                                                        <td id="tdPan" runat="server">
                                                                            Card Holder Number
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:TextBox ID="txtCHN" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                CssClass="txtLargeTextBox" Width="200px" MaxLength="19"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr style="height: 10%; width: 100%; width: 100%;">
                                                            <td align="center">
                                                                <table>
                                                                    <tr>
                                                                        <td>
                                                                            File Type
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlFileType" runat="server" CssClass="ddlDropDown" ToolTip="File Type">
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr style="height: 10%; width: 100%; width: 100%;">
                                                            <td align="center" valign="top">
                                                                <table>
                                                                    <tr>
                                                                        <td>
                                                                            Trasaction Search From
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlTxnSearchFrm" runat="server" CssClass="ddlDropDown" ToolTip="Trasaction Search From">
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
                                                                        <td>
                                                                            Network Name
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlNetworkName" runat="server" CssClass="ddlDropDown" ToolTip="Network Name">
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
                                                                        <td>
                                                                            Card Type
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlcardtype" runat="server" CssClass="ddlDropDown" ToolTip=" Card Type">
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr style="height: 10%; width: 100%; width: 100%;">
                                                            <td align="center" valign="top">
                                                                <table>
                                                                    <tr>
                                                                        <td>
                                                                            Trasaction Type
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlTransactionType" runat="server"  CssClass="ddlDropDown"
                                                                                ToolTip="TransactionType" OnSelectedIndexChanged="ddlTransactionType_SelectedIndexChanged">
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            Device Type
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlDeviceType" runat="server"  CssClass="ddlDropDown"
                                                                                ToolTip="DeviceType">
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
                                                                        <td>
                                                                            Transaction Nature
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlTransactionNature" runat="server" CssClass="ddlDropDown"
                                                                                ToolTip="Transaction Nature">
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
                                                                        <td>
                                                                            Data Type
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddldatatype" runat="server" CssClass="ddlDropDown"
                                                                                ToolTip="Data Type">
                                                                                <asp:ListItem Value=0>--Select--</asp:ListItem>
                                                                                <asp:ListItem Value=1>Current Data</asp:ListItem>
                                                                                <asp:ListItem Value=2>Old Data</asp:ListItem>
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
                                                                        <td>
                                                                            Terminal/Pos Id
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <div style="overflow: auto; width: 200px; border: solid 1px  #2F90AF; height: 150px">
                                                                                <asp:CheckBoxList ID="chkTerminalId" runat="server" RepeatColumns="2" RepeatDirection="Vertical"
                                                                                    CssClass="cbl">
                                                                                </asp:CheckBoxList>
                                                                            </div>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td align="center">
                                                                            <asp:CheckBox ID="chkSelectUnSelect" runat="server" Text="Check/Uncheck All" CssClass="cbl" />
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr style="height: 10%; width: 100%; width: 100%;">
                                                            <td align="center" valign="top">
                                                                <table>
                                                                    <tr>
                                                                        <td>
                                                                            Filter Number
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <div style="overflow: auto; width: 200px; border: solid 1px  #2F90AF; height: 145px;
                                                                                align: center;">
                                                                                <asp:GridView ID="gvFilterNos" runat="server" AutoGenerateColumns="False" CellPadding="4"
                                                                                    CssClass="mGrid" GridLines="Vertical" Width="165px">
                                                                                    <Columns>
                                                                                        <asp:BoundField DataField="FIELD_NAME" HeaderText="Field" />
                                                                                        <asp:TemplateField HeaderText="Value">
                                                                                            <ItemTemplate>
                                                                                                <asp:TextBox ID="txtFieldValue" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                                    runat="server" CssClass="txtLargeTextBox" MaxLength="20" Width="105px"></asp:TextBox>
                                                                                            </ItemTemplate>
                                                                                        </asp:TemplateField>
                                                                                    </Columns>
                                                                                    <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                                    <RowStyle CssClass="td" Wrap="true" />
                                                                                    <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" />
                                                                                </asp:GridView>
                                                                            </div>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr style="height: 10%; width: 100%; width: 100%;">
                                                            <td align="center">
                                                                <table>
                                                                    <tr>
                                                                        <td id="tdTransactionPresentIn" runat="server">
                                                                            Transaction Present/Absent
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <div style="overflow: auto; width: 200px; border: solid 1px  #2F90AF; height: 185px;
                                                                                align: center;">
                                                                                <asp:GridView ID="gvTxnPresentAbsent" runat="server" AutoGenerateColumns="False"
                                                                                    CellPadding="4" OnRowDataBound="gvTxnPresentAbsent_RowDataBound" CssClass="mGrid"
                                                                                    GridLines="Vertical" Width="165px">
                                                                                    <Columns>
                                                                                        <asp:BoundField DataField="ENTITY_ID" HeaderText="EntityId" />
                                                                                        <asp:BoundField DataField="ENTITY_NAME" HeaderText="Entity" />
                                                                                        <asp:TemplateField HeaderText="Status">
                                                                                            <ItemTemplate>
                                                                                                <asp:DropDownList ID="ddlTxnPresentAbsent" runat="server" Width="140px" CssClass="ddlDropDown">
                                                                                                    <asp:ListItem Text="Select" Value="0"></asp:ListItem>
                                                                                                    <asp:ListItem Text="Present" Value="P"></asp:ListItem>
                                                                                                    <asp:ListItem Text="Absent" Value="A"></asp:ListItem>
                                                                                                </asp:DropDownList>
                                                                                            </ItemTemplate>
                                                                                        </asp:TemplateField>
                                                                                    </Columns>
                                                                                    <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                                    <RowStyle CssClass="td" Wrap="true" />
                                                                                    <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" />
                                                                                </asp:GridView>
                                                                            </div>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr style="height: 10%; width: 100%; width: 100%;display:none">
                                                            <td align="center">
                                                                <table>
                                                                    <tr>
                                                                        <td id="td1" runat="server">
                                                                            Response Code
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <div style="overflow: auto; width: 200px; border: solid 1px  #2F90AF; height: 165px;display:none">
                                                                                <asp:GridView ID="gvResponseCode" runat="server" AutoGenerateColumns="False" CellPadding="4"
                                                                                    CssClass="mGrid" OnRowDataBound="gvResponseCode_RowDataBound" GridLines="Vertical"
                                                                                    Width="165px">
                                                                                    <Columns>
                                                                                        <asp:BoundField DataField="ENTITY_ID" HeaderText="EntityId" />
                                                                                        <asp:BoundField DataField="ENTITY_NAME" HeaderText="Entity" />
                                                                                        <asp:TemplateField HeaderText="Type">
                                                                                            <ItemTemplate>
                                                                                                <asp:DropDownList ID="ddlResponseType" AutoPostBack="true" runat="server" Width="70px"
                                                                                                    CssClass="ddlManRec">
                                                                                                    <asp:ListItem Text="None" Value="0"></asp:ListItem>
                                                                                                    <asp:ListItem Text="Good" Value="G"></asp:ListItem>
                                                                                                    <asp:ListItem Text="Bad" Value="B"></asp:ListItem>
                                                                                                    <asp:ListItem Text="Exception" Value="E"></asp:ListItem>
                                                                                                </asp:DropDownList>
                                                                                            </ItemTemplate>
                                                                                        </asp:TemplateField>
                                                                                        <asp:TemplateField HeaderText="Code">
                                                                                            <ItemTemplate>
                                                                                                <asp:TextBox ID="txtResposeCode" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                                    runat="server" CssClass="txtLargeTextBox " MaxLength="150" Width="40px"></asp:TextBox>
                                                                                            </ItemTemplate>
                                                                                        </asp:TemplateField>
                                                                                    </Columns>
                                                                                    <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                                    <RowStyle CssClass="td" Wrap="true" />
                                                                                    <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" />
                                                                                </asp:GridView>
                                                                            </div>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </div>
                                                <center>
                                                    <table>
                                                        <tr style="width: 100%;">
                                                            <td>
                                                                <asp:Button ID="btnFilter" runat="Server" Text="Filter" OnClick="btnFilter_Click"
                                                                    CssClass="bluebtn" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                                </asp:Button>
                                                                <asp:Button ID="btnReset" runat="Server" Text="Clear" CssClass="redbtn" BackColor="Transparent"
                                                                    BorderStyle="None" BorderColor="Transparent" OnClick="btnReset_Click"></asp:Button>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </center>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </td>
                    <td style="height: 100%; width: 100%;">
                        <table class="ContainerWrapper" border="0px solid #000001;" cellpadding="2" cellspacing="0"
                            width="100%" height="660px">
                            <tr class="ContainerHeader">
                                <td align="center">
                                    Transaction Details
                                </td>
                            </tr>
                            <tr>
                                <td class="ContainerMargin">
                                    <table class="Container" cellpadding="0" cellspacing="4" width="100%" height="100%"
                                        border="2">
                                        <tr>
                                            <td align="center" style="height: 220px;" valign="top">
                                                <div id="divTxnRootGrid" runat="server" style="overflow: auto; position: relative;
                                                    width: 650px; height: 200px; text-align: left; border: 1px solid #2F90AF;">
                                                    <asp:GridView ID="gvTxn" runat="server" AutoGenerateColumns="true" CssClass="mGrid"
                                                        CellPadding="4" ShowHeaderWhenEmpty="true" GridLines="Vertical" EmptyDataText="No records Found"
                                                        OnRowDataBound="gvTxn_RowDataBound" AllowPaging="false" OnPageIndexChanging="gvTxn_OnPageIndexChanging">
                                                        <HeaderStyle Wrap="false" />
                                                        <Columns>
                                                            <asp:TemplateField>
                                                                <ItemTemplate>
                                                                    <asp:CheckBox ID="chkSelect" ToolTip="Select View Transaction Status Details" runat="server" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField>
                                                                <ItemTemplate>
                                                                    <asp:RadioButton ID="rbView" ToolTip="View Transaction Details" runat="server" AutoPostBack="true"
                                                                        OnCheckedChanged="rbView_OnCheckChanged" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                        </Columns>
                                                        <RowStyle CssClass="td" Wrap="true" />
                                                        <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" HorizontalAlign="left" VerticalAlign="Top" />
                                                    </asp:GridView>
                                                </div>
                                                <div style="background-color: #2F90AF; width: 650px;" runat="server" id="divTxnGridFooter">
                                                    <table style="width: 100%;" border="4">
                                                        <tr>
                                                            <td align="left" style="width: 60%;">
                                                                <asp:Repeater ID="rptPager" runat="server">
                                                                    <ItemTemplate>
                                                                        <asp:LinkButton ID="lnkPage" Style="background-color: white; padding: 2px 5px 2px 5px;"
                                                                            runat="server" Text='<%#Eval("Text") %>' CommandArgument='<%# Eval("Value") %>'
                                                                            Enabled='<%# Eval("Enabled") %>' OnClick="Page_Changed"></asp:LinkButton>
                                                                    </ItemTemplate>
                                                                </asp:Repeater>
                                                            </td>
                                                            <td align="right" style="width: 20%;">
                                                                <span style="color: white;">Total Count :</span>
                                                                <asp:Label Text="" ID="lblcount" runat="server" ForeColor="White"></asp:Label>
                                                            </td>
                                                            <td align="right" style="width: 30%;">
                                                                <span style="color: white;">Page Size :</span>
                                                                <asp:DropDownList ID="ddlPageSize" runat="server" AutoPostBack="true" OnSelectedIndexChanged="PageSize_Changed">
                                                                    <asp:ListItem Text="50" Value="50" />
                                                                    <asp:ListItem Text="100" Value="100" />
                                                                    <asp:ListItem Text="150" Value="150" />
                                                                    <asp:ListItem Text="200" Value="200" />
                                                                    <asp:ListItem Text="250" Value="250" />
                                                                    <asp:ListItem Text="300" Value="300" />
                                                                    <asp:ListItem Text="350" Value="350" />
                                                                    <asp:ListItem Text="400" Value="400" />
                                                                    <asp:ListItem Text="450" Value="450" />
                                                                    <asp:ListItem Text="500" Value="500" />
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </div>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="center" valign="top">
                                                <div id="divTxnChildGrid" runat="server" style="overflow: auto; width: 650px; position: relative;
                                                    height: 110px; text-align: left; border: 1px solid #2F90AF;">
                                                    <asp:GridView ID="gvChildTxn" ShowHeaderWhenEmpty="true" EmptyDataText="No records Found"
                                                        runat="server" AutoGenerateColumns="true" OnRowDataBound="gvChildTxn_RowDataBound"
                                                        CellPadding="4" CssClass="mGrid" GridLines="Vertical" AllowPaging="true">
                                                        <HeaderStyle Wrap="false" />
                                                        <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                        <RowStyle CssClass="td" Wrap="true" />
                                                        <EmptyDataRowStyle CssClass="EmptyGrid" HorizontalAlign="Left" Wrap="false" />
                                                    </asp:GridView>
                                                </div>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="center">
                                                <div id="divTxnStatusGrid" runat="server" style="overflow: auto; position: relative;
                                                    height: 110px; text-align: left; border: 1px solid #2F90AF; width: 650px;">
                                                    <asp:GridView ID="gvTxnDisputeStatus" runat="server" ShowHeaderWhenEmpty="true" EmptyDataText="No records Found"
                                                        AutoGenerateColumns="true" CellPadding="4" CssClass="mGrid" GridLines="Vertical">
                                                        <HeaderStyle Wrap="false" />
                                                        <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                        <RowStyle CssClass="td" Wrap="true" />
                                                        <EmptyDataRowStyle CssClass="EmptyGrid" HorizontalAlign="Left" Wrap="false" />
                                                    </asp:GridView>
                                                </div>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="center">
                                                <div id="div1" runat="server" style="overflow: auto; position: relative; height: 110px;
                                                    text-align: left; border: 1px solid #2F90AF; width: 990px;">
                                                    <fieldset id="fsTxnStatus" runat="server" style="height: 60px;  border: 1px solid #2F90AF;">
                                                        <legend style="width: 980px;"><span style="font-size: 20px; color: #2F90AF; font-family: Verdana">
                                                            <b></b></span></legend><span id="spanTxnStatus" runat="server"></span>
                                                    </fieldset>
                                                    <table>
                                                        <tr>
                                                            <td>
                                                                <asp:DropDownList ID="ddlRemarks" runat="server" CssClass="ddlTxnStatus">
                                                                </asp:DropDownList>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtRemarks" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    Enabled="false" Width="770px" runat="server" ToolTip="Remarks" TextMode="SingleLine"
                                                                    Height="20px"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                    <br />
                                                </div>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="center">
                                                <asp:Button ID="btnMatchTxn" runat="Server" BackColor="Transparent" BorderColor="Transparent"
                                                    BorderStyle="None" CssClass="bluebtn135" Text="Manual Reconciliation" Visible="false"
                                                    OnClick="btnMatchTxn_Click" />

                                                    <asp:Button ID="btnrject" runat="Server" BackColor="Transparent" BorderColor="Transparent"
                                                    BorderStyle="None" CssClass="redbtn" Text="Rejected Transcation" Visible="false"
                                                    OnClick="btnrject_Click" />                                               

                                                <asp:Button ID="DeauthBtn" runat="Server" BackColor="Transparent" BorderColor="Transparent"
                                                    BorderStyle="None" CssClass="bluebtn135" Text="Deauthorize" Visible="false" OnClick="btnDeauthTxn_Click" />
                                                <asp:Button ID="btnRaiseCHBK" runat="Server" BackColor="Transparent" BorderColor="Transparent"
                                                    BorderStyle="None" CssClass="bluebtn135" Text="Raise Chargeback" Visible="false"
                                                    OnClick="btnRaiseCHBK_Click" />
                                                <asp:Button ID="btnAcceptCHBK" runat="Server" BackColor="Transparent" BorderColor="Transparent"
                                                    BorderStyle="None" CssClass="bluebtn135" Text="Accept Chargeback" Visible="false"
                                                    ToolTip="Accept Chargeback" OnClick="btnAcceptCHBK_Click" />
                                                <asp:Button ID="btnRejectCHBK" runat="Server" BackColor="Transparent" BorderColor="Transparent"
                                                    BorderStyle="None" CssClass="bluebtn135" Text="Represent Chargeback" Visible="false"
                                                    ToolTip="Reject Chargeback" OnClick="btnRejectCHBK_Click" />
                                                <%-- Pre Arbitration --%>
                                                <asp:Button ID="btnAcceptPreArb" runat="Server" BackColor="Transparent" BorderColor="Transparent"
                                                    BorderStyle="None" CssClass="bluebtn135" Text="Accept PreArb" Visible="false"
                                                    ToolTip="Accept PreArb" OnClick="btnAcceptPreArb_Click" />
                                                <asp:Button ID="btnRepresentPreArb" runat="Server" BackColor="Transparent" BorderColor="Transparent"
                                                    BorderStyle="None" CssClass="bluebtn135" Text="Represent PreArb" Visible="false"
                                                    ToolTip="Represent PreArb" OnClick="btnRepresentPreArb_Click" />
                                                <%-- Good Faith --%>
                                                <asp:Button ID="btnAcceptGoodFaith" runat="Server" BackColor="Transparent" BorderColor="Transparent"
                                                    BorderStyle="None" CssClass="bluebtn135" Text="Accept GoodFaith" Visible="false"
                                                    ToolTip="Accept GoodFaith" OnClick="btnAcceptGoodFaith_Click" />
                                                <asp:Button ID="btnRepresentGoodFaith" runat="Server" BackColor="Transparent" BorderColor="Transparent"
                                                    BorderStyle="None" CssClass="bluebtn135" Text="Represent GoodFaith" Visible="false"
                                                    ToolTip="Represent GoodFaith" OnClick="btnRepresentGoodFaith_Click" />
                                                <%-- ProActive OFFUS --%>
                                                <asp:Button ID="btnCreditAdj" runat="Server" BackColor="Transparent" Visible="false"
                                                    BorderColor="Transparent" BorderStyle="None" CssClass="bluebtn135" Text="Credit Adjustment"
                                                    ToolTip="Credit Adjustment" OnClick="btnCreditAdj_Click" />
                                                <asp:Button ID="btnDebitAdj" runat="Server" BackColor="Transparent" Visible="false"
                                                    BorderColor="Transparent" BorderStyle="None" CssClass="bluebtn135" Text="Debit Adjustment"
                                                    ToolTip="Debit Adjustment" OnClick="btnDebitAdj_Click" />
                                                <%-- ProActive ONUS --%>
                                                <asp:Button ID="btnCreditCustomer" runat="Server" BackColor="Transparent" Visible="false"
                                                    BorderColor="Transparent" BorderStyle="None" CssClass="bluebtn135" Text="Credit to Customer"
                                                    ToolTip="Credit to Customer" OnClick="btnCreditCustomer_Click" />
                                                <asp:Button ID="btnDebitCustomer" runat="Server" BackColor="Transparent" Visible="false"
                                                    BorderColor="Transparent" BorderStyle="None" CssClass="bluebtn135" Text="Debit to Customer"
                                                    ToolTip="Debit to Customer" OnClick="btnDebitCustomer_Click" />
                                                <%-- CRM Complaints --%>
                                                <asp:Button ID="btnAcceptComplaints" runat="Server" BackColor="Transparent" Visible="false"
                                                    BorderColor="Transparent" BorderStyle="None" CssClass="bluebtn135" Text="Accept Complaints"
                                                    ToolTip="Accept Complaint" OnClick="btnAcceptComplaints_Click" />
                                                <asp:Button ID="btnRejectComplaints" runat="Server" BackColor="Transparent" Visible="false"
                                                    BorderColor="Transparent" BorderStyle="None" CssClass="bluebtn135" Text="Reject Complaints"
                                                    ToolTip="Reject Complaint" OnClick="btnRejectComplaints_Click" />
                                                <%-- Common Ej Viewer --%>
                                                <asp:Button ID="btnEJViewer" runat="Server" BackColor="Transparent" Visible="false"
                                                    BorderColor="Transparent" BorderStyle="None" CssClass="bluebtn" Text="EJ Viewer"
                                                    ToolTip="EJ Viewer" OnClick="btnEJViewer_Click" />
                                                     <%-- Common Ej Source --%>
                                                <asp:Button ID="BtnEJSource" runat="Server" BackColor="Transparent" Visible="false"
                                                    BorderColor="Transparent" BorderStyle="None" CssClass="bluebtn" Text="EJ Source"
                                                    ToolTip="EJSource" OnClick="BtnEJSource_Click" />                                              
                                            </td>
                                        </tr>
                                        <tr>
                                            <td runat="server" align="center">
                                                <table>
                                                    <tr>
                                                        <td visible="false" id="tdUpEjLog" runat="server">
                                                            <table>
                                                                <tr>
                                                                    <td>
                                                                        Ej Log
                                                                    </td>
                                                                    <td>
                                                                        <asp:FileUpload ID="FUEjLog" Width="65px" runat="server" />
                                                                    </td>
                                                                    <td>
                                                                        <asp:ImageButton ID="btnUploadEjLog" ToolTip="Upload File" runat="Server" ImageUrl="~/Images/up.jpg"
                                                                            OnClick="btnUploadEjLog_Click" />
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </td>
                                                        <td visible="false" id="tdUpCashTally" runat="server">
                                                            <table>
                                                                <tr>
                                                                    <td>
                                                                        Cash Tally Report
                                                                    </td>
                                                                    <td>
                                                                        <asp:FileUpload ID="FUCashTally" Width="65px" runat="server" />
                                                                    </td>
                                                                    <td>
                                                                        <asp:ImageButton ID="btnUploadCashTally" ToolTip="Upload File" runat="Server" ImageUrl="~/Images/up.jpg"
                                                                            OnClick="btnUploadCashTally_Click" />
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </td>
                                                        <td visible="false" id="tdUpFCR" runat="server">
                                                            <table>
                                                                <tr>
                                                                    <td>
                                                                        FCR Document
                                                                    </td>
                                                                    <td>
                                                                        <asp:FileUpload ID="FUFcr" Width="65px" runat="server" />
                                                                    </td>
                                                                    <td>
                                                                        <asp:ImageButton ID="btnUploadFCR" ToolTip="Upload File" runat="Server" ImageUrl="~/Images/up.jpg"
                                                                            OnClick="btnUploadFCR_Click" />
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
            <ajaxToolkit:ModalPopupExtender ID="ModalPopUpExtender" runat="server" TargetControlID="btnDummy"
                PopupControlID="pnlpopup" CancelControlID="btnCBCancel" BackgroundCssClass="modalBackground">
            </ajaxToolkit:ModalPopupExtender>
            <asp:Panel ID="pnlpopup" runat="server" BackColor="White" Height="400px" Width="750px"
                Style="display: none">
                <table width="100%" style="border: Solid 3px #2E8FAF; width: 100%; height: 100%"
                    cellpadding="0" cellspacing="0">
                    <tr style="background-color: #2E8FAF">
                        <td style="height: 10%; color: White; font-weight: bold; font-size: larger" runat="server"
                            id="tdDisputeHeader" align="center">
                            Raise ChargeBack
                        </td>
                    </tr>
                    <tr>
                        <td align="center" style="width: 100%">
                            <div style="height: 350px; position: relative; width: 740px; border: solid 1px #2F90AF;
                                overflow: auto;" align="center">
                                <asp:GridView ID="gvChargeBack" Width="740px" runat="server" EmptyDataRowStyle-ForeColor="White"
                                    EmptyDataRowStyle-Font-Bold="true" EmptyDataRowStyle-BackColor="#1e7c98" EmptyDataRowStyle-Font-Names="Times New Roman"
                                    EmptyDataRowStyle-Font-Size="14px" EmptyDataText="No Records Found" CssClass="mGrid"
                                    GridLines="Vertical" CellPadding="4" AutoGenerateColumns="false" OnRowDataBound="gvChargeBack_RowDataBound">
                                    <HeaderStyle Wrap="false" />
                                    <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                    <RowStyle CssClass="td" Wrap="true" />
                                    <EmptyDataRowStyle CssClass="EmptyGrid" HorizontalAlign="Left" Wrap="false" />
                                    <Columns>
                                        <asp:TemplateField HeaderText="Chargeback Id">
                                            <ItemTemplate>
                                                <asp:Label ID="lblChargebackId" runat="server" Width="100px" Text="Not Generated"
                                                    Style="color: red;"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Chargeback Type">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtChargebackType" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                    Enabled="false" Text='<%# Eval("ChbkType") %>' TabIndex="1" runat="server" Width="70px"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Card Holder No*">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtCHN" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                    TabIndex="2" CssClass="txt" Text='<%# Eval("CHN") %>' runat="server" Width="150px"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Ref No*">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtRefNo" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                    CssClass="txt" TabIndex="3" Text='<%# Eval("RefNo") %>' runat="server" Width="150px"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Account No">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtAccNo" TabIndex="4" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                    CssClass="txt" Text='<%# Eval("AccNo") %>' runat="server" Width="160px"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Customer Name">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtCustomerName" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                    TabIndex="5" CssClass="txt" Text='<%# Eval("CustomerName") %>' runat="server"
                                                    Width="180px"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Network Name*">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="ddlNetworkName" TabIndex="6" runat="server" Width="120px" CssClass="ddl"
                                                    ToolTip="Network Name">
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Transaction Date*">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtTxnDate" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                    CssClass="txtDisputeRegDatePick" TabIndex="7" Text='<%# Eval("TxnDate") %>' runat="server"
                                                    Width="90px"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Claim Date*">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtDisputeRegDate" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                    TabIndex="8" CssClass="txtDisputeRegDatePick" Text='<%# Eval("DisputeRegDate") %>'
                                                    runat="server" Width="90px"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Due Date*">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtDueDate" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                    CssClass="txtDisputeRegDatePick" TabIndex="9" Text='<%# Eval("DueDate") %>' runat="server"
                                                    Width="90px"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Terminal Id*">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtTerminalId" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                    CssClass="txt" TabIndex="10" Text='<%# Eval("TerminalId") %>' runat="server"
                                                    Width="100px"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Branch Name*">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtBranchName" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                    CssClass="txt" TabIndex="11" Text='<%# Eval("BranchName") %>' runat="server"
                                                    Width="100px"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Bank Name*">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtBankName" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                    TabIndex="12" CssClass="txt" Text='<%# Eval("BankName") %>' runat="server" Width="100px"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="SwResCode">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtSwResCode" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                    CssClass="txt" TabIndex="13" Text='<%# Eval("SwResCode") %>' runat="server" Width="50px"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="MemResCode">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtMemResCode" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                    CssClass="txt" TabIndex="14" Text='<%# Eval("MemResCode") %>' runat="server"
                                                    Width="50px"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Amount of Txn*">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtAmtTxn" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                    CssClass="txt" TabIndex="15" Text='<%# Eval("AmtTxn") %>' runat="server" Width="100px"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Amount Dispensed*">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtAmtDispensed" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                    CssClass="txt" TabIndex="16" Text='<%# Eval("AmtDispensed") %>' runat="server"
                                                    Width="100px" onkeyup="CalculateClaimAmt(this.id);"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Amount Claimed*">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtAmtClaimed" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                    CssClass="txt" TabIndex="17" Text='<%# Eval("AmtClaimed") %>' runat="server"
                                                    Width="100px"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Description*">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtDesc" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                    CssClass="txt" TabIndex="18" Text='<%# Eval("Desc") %>' runat="server" Width="150px"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Button ID="btnCBSave" runat="Server" Text="Raise" CssClass="bluebtn" BackColor="Transparent"
                                BorderColor="Transparent" BorderStyle="None" OnClick="btnCBSave_Click"></asp:Button>
                            <asp:Button ID="btnDummy" runat="Server" Text="" Style="display: none;" CssClass="bluebtn"
                                BackColor="Transparent" BorderColor="Transparent" BorderStyle="None"></asp:Button>
                            <asp:Button ID="btnCBCancel" runat="Server" Text="Cancel" CssClass="redbtn" BackColor="Transparent"
                                BorderColor="Transparent" BorderStyle="None"></asp:Button>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <ajaxToolkit:ModalPopupExtender ID="ModalPopupEJViewer" runat="server" TargetControlID="btnEJDummy"
                PopupControlID="pnlEJViewer" CancelControlID="btnEJCancel" BackgroundCssClass="modalBackground">
            </ajaxToolkit:ModalPopupExtender>
            <asp:Panel ID="pnlEJViewer" runat="server" BackColor="White" Height="400px" Width="750px"
                Style="display: none">
                <table width="100%" style="border: Solid 3px #2E8FAF; width: 100%; height: 100%"
                    cellpadding="0" cellspacing="0">
                    <tr style="background-color: #2E8FAF">
                        <td style="height: 10%; color: White; font-weight: bold; font-size: larger" runat="server"
                            id="td2" align="center">
                            EJ Viewer & EJ Source
                        </td>
                    </tr>
                    <tr>
                        <td align="center" style="width: 100%">
                            <div style="height: 350px; position: relative; width: 740px; border: solid 1px #2F90AF;
                                overflow: auto;" align="center">
                                <asp:TextBox ID="TextATMEJ" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                    Wrap="false" runat="server" Width="700px" ToolTip="ATMEJ Transaction" Height="340px"
                                    TextMode="MultiLine"></asp:TextBox>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Button ID="btnEJDummy" runat="Server" Text="" Style="display: none;" CssClass="bluebtn"
                                BackColor="Transparent" BorderColor="Transparent" BorderStyle="None"></asp:Button>
                            <asp:Button ID="btnEJCancel" runat="Server" Text="Cancel" CssClass="redbtn" BackColor="Transparent"
                                BorderColor="Transparent" BorderStyle="None"></asp:Button>
                            <asp:Button ID="btnSave" OnClick="btnSave_Click" runat="Server" Text="Export PDF" CssClass="bluebtn" Visible="false"
                                 BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                            
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            
        </ContentTemplate>
    </asp:UpdatePanel>
      <asp:HiddenField ID="UserMode" runat="server" />
</asp:Content>
