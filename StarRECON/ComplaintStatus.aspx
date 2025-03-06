<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="ComplaintStatus.aspx.cs" Inherits="StarRecon.ComplaintStatus" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript">
        function SetComplaintStatus(Status) {
            switch (Status) {
                case "Pending":
                    $('#<%=spanStatus.ClientID %>').text('COMPLAINT STATUS PENDING - WORK IN PROGRESS....');
                    break;
                case "Accepted":
                    $('#<%=spanStatus.ClientID %>').text('COMPLAINT STATUS - CREDIT TO CUSTOMER ACCOUNT..');
                    break;
                case "Rejected":
                    $('#<%=spanStatus.ClientID %>').text('COMPLAINT STATUS - REJECTED..');
                    break;
            }

        }
        function pageLoad() {
            $("#<%=divTxnGrid.ClientID %>").css("width", $(window).width() * 70 / 100 + "px");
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

            $("#<%= btnDeAuthorize.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= ddlRemarks.ClientID %>").val() == "0" && $("#<%= txtRemarks.ClientID %>").val() == "") {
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

            $("#<%= btnView.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= ddlSearchComplaintId.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please select the Compliant Id.' + '\n';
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

        function Cancel() {
            $('#<%=ddlSearchComplaintId.ClientID%>').val('');
            $('#<%=txtPan.ClientID %>').val('');
            $('#<%=txtStartTxnDate.ClientID%>').val('');
            $('#<%=txtEndTxnDate.ClientID%>').val('');
            $('#<%=txtStartRegisterDate.ClientID%>').val('');
            $('#<%=txtEndRegisterDate.ClientID%>').val('');
        }

        function disableautocompletion(id) {
            var catchControl = document.getElementById(id);
            catchControl.setAttribute("autocomplete", "off");
        }
    </script>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table style="height: 100%; width: 100%;">
                <tr>
                    <td style="height: 100%; width: 25%;">
                        <table class="ContainerWrapper" border="0px solid #000001;" cellpadding="2" cellspacing="0"
                            width="100%" height="480px">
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
                                            <td valign="top">
                                                <div style="overflow: auto; height: 300px; width: 100%;">
                                                    <table style="height: 100%; width: 100%;" id="tblFilter" runat="server">
                                                        <tr style="height: 5%; width: 100%; width: 100%;">
                                                            <td align="center" valign="top">
                                                                <table>
                                                                    <tr>
                                                                        <td id="tdPan" runat="server">
                                                                            Complaint ID
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlSearchComplaintId" AutoCompleteType="Disabled" CssClass="ddlDropDown"
                                                                                onfocus="disableautocompletion(this.id);" runat="server" Width="150px">
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr style="height: 5%; width: 100%; width: 100%;">
                                                            <td align="center" valign="top">
                                                                <table>
                                                                    <tr>
                                                                        <td id="td1" runat="server">
                                                                            Complaint Status
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:DropDownList ID="ddlcompliantstatus" AutoCompleteType="Disabled" AutoPostBack="true"
                                                                                CssClass="ddlDropDown" onfocus="disableautocompletion(this.id);" runat="server"
                                                                                Width="150px">
                                                                                <asp:ListItem Value="All">All</asp:ListItem>
                                                                                <asp:ListItem Value="0">Pending</asp:ListItem>
                                                                                <asp:ListItem Value="1">Accepted</asp:ListItem>
                                                                                <asp:ListItem Value="2">Rejected</asp:ListItem>
                                                                            </asp:DropDownList>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr style="height: 5%; width: 100%; width: 100%;">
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
                                                        <tr style="height: 5%; width: 100%; width: 100%;">
                                                            <td align="center" valign="top">
                                                                <table>
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            Complaint Date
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
                                                        <tr style="height: 5%; width: 100%; width: 100%;">
                                                            <td align="center" valign="top">
                                                                <table>
                                                                    <tr>
                                                                        <td id="td2" runat="server">
                                                                            Card Holder Number
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:TextBox ID="txtPan" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                runat="server" Width="150px" CssClass="txtLargeTextBox"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr style="height: 5%; width: 100%; width: 100%;">
                                                            <td align="center" valign="top">
                                                                <table>
                                                                    <tr>
                                                                        <td id="td3" runat="server">
                                                                            RefNum
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:TextBox ID="txtRefnum" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                runat="server" Width="150px" CssClass="txtLargeTextBox"></asp:TextBox>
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
                                                                <asp:Button ID="btnView" runat="Server" BackColor="Transparent" BorderColor="Transparent"
                                                                    BorderStyle="None" CssClass="bluebtn" OnClick="btnDisputeStatus_Click" Text="View"
                                                                    Visible="true" />
                                                                <asp:Button ID="btnClear" runat="Server" BackColor="Transparent" BorderColor="Transparent"
                                                                    BorderStyle="None" CssClass="redbtn" OnClientClick="return Cancel();" Text="Cancel" />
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
                    <td style="height: 100%; width: 75%;">
                        <table class="ContainerWrapper" border="0px solid #000001;" cellpadding="2" cellspacing="0"
                            width="100%" height="480px">
                            <tr class="ContainerHeader">
                                <td align="center">
                                    Status Details
                                </td>
                            </tr>
                            <tr>
                                <td class="ContainerMargin">
                                    <table class="Container" cellpadding="0" cellspacing="4" width="100%" height="100%"
                                        border="0">
                                        <tr>
                                            <td align="center" valign="top">
                                                <div id="divTxnGrid" runat="server" style="overflow: auto; position: relative; width: 650px;
                                                    height: 320px; text-align: left; border: 1px solid #2F90AF;">
                                                    <asp:GridView ID="gvComplaintStatus" runat="server" EmptyDataRowStyle-ForeColor="White"
                                                        EmptyDataRowStyle-Font-Bold="true" EmptyDataRowStyle-HorizontalAlign="Center"
                                                        EmptyDataRowStyle-BackColor="#2F90AF" EmptyDataText="No Records Found" CssClass="mGrid"
                                                        GridLines="Vertical" CellPadding="4" OnRowDataBound="gvComplaintStatus_RowDataBound"
                                                        AutoGenerateColumns="true">
                                                        <HeaderStyle Wrap="false" />
                                                        <AlternatingRowStyle CssClass="alt" Wrap="false" />
                                                        <RowStyle CssClass="td" Wrap="false" />
                                                        <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="false" />
                                                        <Columns>
                                                            <asp:TemplateField>
                                                                <ItemTemplate>
                                                                    <asp:CheckBox ID="chkSelect" ToolTip="Select View Compliant Status Details" runat="server" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField>
                                                                <ItemTemplate>
                                                                    <asp:RadioButton ID="rbView" ToolTip="View Complaint Status" name="Same" runat="server"
                                                                        AutoPostBack="true" OnCheckedChanged="rbView_OnCheckChanged" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                        </Columns>
                                                    </asp:GridView>
                                                </div>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="center">
                                                <div id="div1" runat="server" style="overflow: auto; position: relative; height: 50px;
                                                    text-align: left; border: 1px solid #2F90AF; width: 890px;">
                                                    <asp:DropDownList ID="ddlRemarks" runat="server" CssClass="ddlTxnStatus">
                                                    </asp:DropDownList>
                                                    <asp:TextBox ID="txtRemarks" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                        Enabled="false" Width="740px" runat="server" ToolTip="Remarks" TextMode="SingleLine"
                                                        Height="20px"></asp:TextBox>
                                                    <br />
                                                </div>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="center">
                                                <span id="spanStatus" runat="server" style="font-family: Arial; font-size: large;
                                                    font-weight: bold;"></span>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="center">
                                                <asp:Button ID="btnAuthorize" runat="Server" BackColor="Transparent" BorderColor="Transparent"
                                                    BorderStyle="None" CssClass="bluebtn" OnClick="btnAuthorize_Click" Text="Authorize"
                                                    Visible="false" />
                                                <asp:Button ID="btnDeAuthorize" runat="Server" BackColor="Transparent" BorderColor="Transparent"
                                                    BorderStyle="None" CssClass="redbtn" OnClick="btnDeAuthorize_Click" Text="Reject"
                                                    Visible="false" />
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
