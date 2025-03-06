<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="Config_Module.aspx.cs" Inherits="StarRECON.Config_Module" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript" language="javascript">
        function pageLoad() {
            $("#<%= txtModuleid.ClientID %>").attr('maxlength', '5');
            $("#<%= txtModulename.ClientID %>").attr('maxlength', '100');
            $("#<%= txtModuledesc.ClientID %>").attr('maxlength', '100');

            $("#<%= btnSave.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= ddlFinName.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please select the Financial Name' + '\n';
                    Count++;
                }
                if ($("#<%= ddlEntityName.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please select the Entity Name' + '\n';
                    Count++;
                }
                if ($("#<%= txtModuleid.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please Enter the ModuleId.' + '\n';
                    Count++;
                }
                if ($("#<%= txtModulename.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please Enter the Module Name.' + '\n';
                    Count++;
                }
                if ($("#<%= txtModuledesc.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please Enter the Module Description.' + '\n';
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

                if ($("#<%= ddlEntityName.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please select the Entity Name' + '\n';
                    Count++;
                }
                if ($("#<%= txtModuleid.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please Enter the ModuleId.' + '\n';
                    Count++;
                }
                if ($("#<%= txtModulename.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please Enter the ModuleName.' + '\n';
                    Count++;
                }
                if ($("#<%= txtModuledesc.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please Enter the Module Description.' + '\n';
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


            $("#<%= txtModuleid.ClientID %>").keypress(function (event) {
                return isNumeric("#<%= txtModuleid.ClientID %>", event);
            });
            $("#<%= txtModulename.ClientID %>").keypress(function (event) {
                return isAlphaNumeric("#<%= txtModulename.ClientID %>", event);
            });
            $("#<%= txtModuledesc.ClientID %>").keypress(function (event) {
                return isAlphaNumeric("#<%= txtModuledesc.ClientID %>", event);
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
                        Custom Module Details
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
                                                                <asp:Label ID="lblEntityName" runat="server" Text="Entity Name" Width="105px" CssClass="lbl"
                                                                    ForeColor="Black"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:DropDownList ID="ddlEntityName" runat="server" Width="156px" CssClass="ddl"
                                                                    ToolTip="Entity Name" AutoPostBack="true" OnSelectedIndexChanged="ddlEntityName_SelectedIndexChanged">
                                                                </asp:DropDownList>
                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                    * </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblModuleid" runat="server" ToolTip="Module Id" Text="Module Id" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtModuleid" runat="server" CssClass="txt" ToolTip="Module Id" onkeypress="return isNumber(event)"></asp:TextBox>
                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                    * </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblModulename" runat="server" ToolTip="Module Name" Text="Module Name"
                                                                    CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtModulename" runat="server" CssClass="txt" ToolTip="Module Name"
                                                                    MaxLength="30" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"></asp:TextBox><font
                                                                        style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;"> *
                                                                    </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblModuledesc" runat="server" ToolTip="Module Desc" Text="Module Desc"
                                                                    CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtModuledesc" runat="server" CssClass="txt" ToolTip="Module Desc"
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
                                                                <asp:Label ID="lblStatus" runat="server" Text="Module Status" CssClass="lbl"></asp:Label>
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
                                        <asp:GridView ID="grvModuleDetails" runat="server" Width="700px" AutoGenerateColumns="False"
                                            GridLines="Vertical" CellPadding="4" CssClass="mGrid" OnSelectedIndexChanged="grvModuleDetails_SelectedIndexChanged"
                                            OnRowDataBound="grvModuleDetails_RowDataBound" EmptyDataText="No Records Found">
                                            <Columns>
                                                <asp:BoundField DataField="FIN_NAME" SortExpression="FIN_NAME" HeaderText="FINANCIAL NAME">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="ENTITY_ID" SortExpression="ENTITY_ID" HeaderText="ENTITY ID">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="MODULE_ID" SortExpression="MODULE_ID" HeaderText="MODULE ID">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="MODULE_NAME" SortExpression="MODULE_NAME" HeaderText="MODULE NAME">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="MODULE_DESC" SortExpression="MODULE_DESC" HeaderText="MODULE DESCRIPTION">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="SNO" SortExpression="SNO" HeaderText="SNO">
                                                    <ItemStyle CssClass="hidden" />
                                                    <HeaderStyle CssClass="hidden" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="STATUS" SortExpression="STATUS" HeaderText="STATUS"></asp:BoundField>
                                                <asp:BoundField DataField="DELETE_STATUS" SortExpression="DELETE_STATUS" HeaderText="DELETE STATUS">
                                                </asp:BoundField>
                                                   <asp:BoundField DataField="MODULE_STATUS" SortExpression="MODULE_STATUS" HeaderText="MODULE STATUS">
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
