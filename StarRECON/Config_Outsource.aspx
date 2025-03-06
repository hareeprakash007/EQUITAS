<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="Config_Outsource.aspx.cs" Inherits="StarRECON.Config_Outsource" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript" language="javascript">
        function pageLoad() {
            $("#<%= txtOutsourceid.ClientID %>").attr('maxlength', '8');
            $("#<%= txtOutsourcename.ClientID %>").attr('maxlength', '100');
            $("#<%= txtAccountnumber.ClientID %>").attr('maxlength', '100');
            $("#<%= txtRepaccountnumber.ClientID %>").attr('maxlength', '100');
            $("#<%= txtFilenameprefix.ClientID %>").attr('maxlength', '100');

            $("#<%= btnSave.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= ddlFinName.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please select the Financial Name' + '\n';
                    Count++;
                }
                if ($("#<%= txtOutsourceid.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please Enter the OutsourceId.' + '\n';
                    Count++;
                }
                if ($("#<%= txtOutsourcename.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please Enter the Outsource Name.' + '\n';
                    Count++;
                }
                if ($("#<%= txtAccountnumber.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please Enter the Account Number.' + '\n';
                    Count++;
                }

                if ($("#<%= txtRepaccountnumber.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please Enter the Repaccount Number.' + '\n';
                    Count++;
                }
                if ($("#<%= txtFilenameprefix.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please Enter the Filename Prefix.' + '\n';
                    Count++;
                }
                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                    return true;

            });
            $("#<%= btnDelete.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;

                if ($("#<%= ddlFinName.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please select the Financial Name' + '\n';
                    Count++;
                }
                if ($("#<%= txtOutsourceid.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please Enter the OutsourceId.' + '\n';
                    Count++;
                }
                if ($("#<%= txtOutsourcename.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please Enter the OutsourceName.' + '\n';
                    Count++;
                }
                if ($("#<%= txtAccountnumber.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please Enter the Account Number.' + '\n';
                    Count++;
                }
                if ($("#<%= txtRepaccountnumber.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please Enter the Replaceaccount Number.' + '\n';
                    Count++;
                }
                if ($("#<%= txtFilenameprefix.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please Enter the Filename Prefix.' + '\n';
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
                    var result = confirm('Are you sure You want to Continue...!');
                return result;

            });


            $("#<%= txtOutsourceid.ClientID %>").keypress(function (event) {
                return isNumeric("#<%= txtOutsourceid.ClientID %>", event);
            });
            $("#<%= txtOutsourcename.ClientID %>").keypress(function (event) {
                return isAlphaNumeric("#<%= txtOutsourcename.ClientID %>", event);
            });
            $("#<%= txtAccountnumber.ClientID %>").keypress(function (event) {
                return isNumeric("#<%= txtAccountnumber.ClientID %>", event);
            });
            $("#<%= txtRepaccountnumber.ClientID %>").keypress(function (event) {
                return isNumeric("#<%= txtRepaccountnumber.ClientID %>", event);
            });
            $("#<%= txtFilenameprefix.ClientID %>").keypress(function (event) {
                return isAlphaNumeric("#<%= txtFilenameprefix.ClientID %>", event);
            });

          

        }

        function disableautocompletion(id) {
            var catchControl = document.getElementById(id);
            catchControl.setAttribute("autocomplete", "off");

        }

        function isNumber(evt) {
            evt = (evt) ? evt : window.event;
            var charCode = (evt.which) ? evt.which : evt.keyCode;
            if (charCode > 31 && (charCode < 48 || charCode > 57)) {
                return false;
            }
            return true;
        }

       
    </script>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">
                <tr align="center">
                    <td align="center">
                        <asp:Label ID="lblMsg" runat="server" Text="" CssClass="lblAlert" ForeColor="Green"></asp:Label>
                    </td>
                </tr>
            </table>
            <table class="ContainerWrapper" style="height: 100%;" cellpadding="2" cellspacing="0">
                <tr class="ContainerHeader">
                    <td align="center">
                        Outsource Details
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
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblFinName" runat="server" Text="Financial Name" Width="105px" CssClass="lbl"
                                                                    ForeColor="Black"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:DropDownList ID="ddlFinName" runat="server" Width="156px" CssClass="ddl" ToolTip="Financial Name"
                                                                    AutoPostBack="true" OnSelectedIndexChanged="ddlFinName_SelectedIndexChanged">
                                                                </asp:DropDownList>
                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                    * </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblOutsourceid" runat="server" ToolTip="Outsource Id" Text="Outsource Id"
                                                                    CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtOutsourceid" runat="server" CssClass="txt" ToolTip="Outsource Id"
                                                                    onkeypress="return isNumber(event)"></asp:TextBox>
                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                    * </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblOutsourcename" runat="server" ToolTip="Outsource Name" Text="Outsource Name"
                                                                    CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtOutsourcename" runat="server" CssClass="txt" OnTextChanged="txtOutsourcename_TextChanged"
                                                                    ToolTip="Outsource Name" MaxLength="30"  AutoPostBack="true"></asp:TextBox><font style="color: Red; font-weight: bold;
                                                                        font-size: 11px; font-family: Verdana;"> * </font>
                                                            </td>
                                                        </tr>
                                                        <tr>    
                                                            <td>
                                                                <asp:Label ID="lblAccountnumber" runat="server" ToolTip="Account Number" Text="Account Number"
                                                                    CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtAccountnumber" runat="server" CssClass="txt" ToolTip="Account Number"
                                                                    MaxLength="30" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"></asp:TextBox><font
                                                                        style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;"> *
                                                                    </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblRepaccountnumber" runat="server" ToolTip="Repaccount Number" Text="Repaccount Number"
                                                                    CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtRepaccountnumber" runat="server" CssClass="txt" ToolTip="Repaccount Number"
                                                                    MaxLength="30" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"></asp:TextBox><font
                                                                        style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;"> *
                                                                    </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblFilenameprefix" runat="server" ToolTip="Filename Prefix" Text="Filename Prefix"
                                                                    CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtFilenameprefix" runat="server" CssClass="txt" ToolTip="Filename Prefix"
                                                                    MaxLength="30" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"></asp:TextBox><font
                                                                        style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;"> *
                                                                    </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblReason" runat="server" Text="Reason" Visible="false" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:DropDownList ID="ddlReason" runat="server" AutoPostBack="true" AutoCompleteType="Disabled"
                                                                    Visible="false" onfocus="disableautocompletion(this.id);" CssClass="ddl" ToolTip="Reason">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblRemark" runat="server" Text="Remarks" Visible="false" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtRemarks" runat="server" AutoCompleteType="Disabled" Visible="false"
                                                                    onfocus="disableautocompletion(this.id);" CssClass="txt" ToolTip="Remarks" MaxLength="50"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblStatus" runat="server" Text="Outsource Status" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:RadioButtonList ID="rbtnStatus" TabIndex="4" RepeatDirection="Horizontal"                               runat="server" CssClass="ddl" Width="154px">
                                                                                                                        <asp:ListItem Text="Active" Value="E" Selected="True"></asp:ListItem>
                                                                                                                        <asp:ListItem Text="InActive" Value="D"></asp:ListItem>
                                                                                                                    </asp:RadioButtonList>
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
                                                <asp:Button ID="btnNew" OnClick="btnNew_Click" runat="Server" Text="New" CssClass="bluebtn"
                                                    BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                <asp:Button ID="btnEdit" OnClick="btnEdit_Click" runat="Server" Text="Edit" CssClass="bluebtn"
                                                    BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                <asp:Button ID="btnSave" OnClick="btnSave_Click" runat="Server" Text="Save" CssClass="bluebtn"
                                                    BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                <asp:Button ID="btnDelete" OnClick="btnDelete_Click" runat="Server" Text="Delete"
                                                    CssClass="redbtnbig" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"
                                                    Height="27px" Width="106px"></asp:Button>
                                                <asp:Button ID="btnCancel" OnClick="btnCancel_Click" runat="server" Text="Cancel"
                                                    CssClass="redbtn" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"
                                                    Height="27px" Width="67px"></asp:Button>
                                                <asp:Label ID="lblSno" runat="server" Text="sno" Visible="false"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td align="center">
                                    <div id="BinGrid" style="overflow: auto; position: relative; width: 800px; height: 220px;
                                        text-align: left;">
                                        <asp:GridView ID="grvOutsourceDetails" runat="server" Width="700px" AutoGenerateColumns="False"
                                            GridLines="Vertical" CellPadding="4" CssClass="mGrid" OnSelectedIndexChanged="grvOutsourceDetails_SelectedIndexChanged"
                                            OnRowDataBound="grvOutsourceDetails_RowDataBound" EmptyDataText="No Records Found">
                                            <Columns>
                                                <asp:BoundField DataField="FIN_NAME" SortExpression="FIN_NAME" HeaderText="FINANCIAL NAME">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="OUTSOURCE_ID" SortExpression="OUTSOURCE_ID" HeaderText="OUTSOURCE ID">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="OUTSOURCE_NAME" SortExpression="OUTSOURCE_NAME" HeaderText="OUTSOURCE NAME">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="AC_NUM1" SortExpression="AC_NUM1" HeaderText="ACNUM1">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="REP_AC_NUM1" SortExpression="REP_AC_NUM1" HeaderText="REPACNUM1">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="FILENAME_PREFIX" SortExpression="FILENAME_PREFIX" HeaderText="FILENAME PREFIX">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="SNO" SortExpression="SNO" HeaderText="SNO">
                                                    <ItemStyle CssClass="hidden" />
                                                    <HeaderStyle CssClass="hidden" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="STATUS" SortExpression="STATUS" HeaderText="STATUS"></asp:BoundField>
                                                <asp:BoundField DataField="DELETE_STATUS" SortExpression="DELETE_STATUS" HeaderText="DELETE STATUS">
                                                </asp:BoundField>
                                                 <asp:BoundField DataField="OUTSOURCE_STATUS" SortExpression="OUTSOURCE_STATUS" HeaderText="OUTSOURCE STATUS">
                                                </asp:BoundField>
                                                <asp:CommandField ShowSelectButton="true" ItemStyle-ForeColor="black" ItemStyle-HorizontalAlign="Center"
                                                    ItemStyle-VerticalAlign="Middle" HeaderText="SELECT FOR EDIT/DELETE"></asp:CommandField>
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
