<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" 
    CodeBehind="Config_SettlementAccount.aspx.cs" Inherits="StarRecon.Config_SettlementAccount" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript" language="javascript">
        function pageLoad() {

            $("#<%= btnSave.ClientID %>").click(function (event) {
                var Msg = '';
                var Count = 1;
                if ($("#<%= txtSettAccNum.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter txt Settlement Account Number.' + '\n';
                    Count++;
                    return isNumeric("#<%= txtSettAccNum.ClientID %>", event);
                }
                if ($("#<%= txtBranchCode.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter txt Branch Code.' + '\n';
                    Count++;
                    return isNumeric("#<%= txtBranchCode.ClientID %>", event);
                }
                if ($("#<%= txtDisplayOrder.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter txt Display Order.' + '\n';
                    Count++;
                    return isNumeric("#<%= txtDisplayOrder.ClientID %>", event);
                }
                if ($("#<%= ddlSettAccDesc.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Select Settlement Account Desc.' + '\n';
                    Count++;
                }
                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                    return true;
            });
            $("#<%= btnOK.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= txtSettAccName.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter txt Settlement Account Name.' + '\n';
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
    </script>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table style="height: 100%; width: 100%;">
                <tr>
                    <td style="height: 90%; width: 100%;">
                        <table class="ContainerWrapper" border="0px solid #000001;" cellpadding="2" cellspacing="0"
                            width="100%" height="500px">
                            <tr class="ContainerHeader">
                                <td align="center">
                                    Settlement Account Configuration
                                </td>
                            </tr>
                            <tr>
                                <td class="ContainerMargin">
                                    <table class="Container" style="background-color: #E1F5FC;" cellpadding="0" cellspacing="4" 
                                        width="100%" border="0">
                                        <tr>
                                            <td align="center">
                                                <div id="Div1" runat="server" style="position: relative; height: 400px; left: 0px;
                                                    overflow: auto; border: 1;">
                                                    <table>
                                                        <tr id="tr1" runat="server">
                                                            <td style="width: 15%">
                                                                <div style="width: 130px; height: 20px;">
                                                                    <center>
                                                                        <asp:Label ID="lblFName" runat="server" Text="Financial Name" 
                                                                            CssClass="lbl" Font-Bold="True"></asp:Label>
                                                                    </center>
                                                                </div>
                                                            </td>
                                                            <td style="width: 15%">
                                                                <div style="width: 130px; height: 20px;">
                                                                    <center>
                                                                        <asp:Label ID="lblDevice" runat="server" Text="Device Type"
                                                                            CssClass="lbl" Font-Bold="True"></asp:Label>
                                                                    </center>
                                                                </div>
                                                            </td>
                                                            <td style="width: 15%">
                                                                <div style="width: 130px; height: 20px;">
                                                                    <center>
                                                                        <asp:Label ID="lblNetwork" runat="server" Text="Network Name" CssClass="lbl" Font-Bold="True"
                                                                            ></asp:Label>
                                                                    </center>
                                                                </div>
                                                            </td>
                                                            <td style="width: 20%">
                                                                <div style="width: 200px; height: 20px;">
                                                                    <center>
                                                                        <asp:Label ID="lblSettAccNum" runat="server" Text="Settlement Account Number" CssClass="lbl"
                                                                            align="left" Font-Bold="True"></asp:Label>
                                                                    </center>
                                                                </div>
                                                            </td>
                                                            <td style="width: 15%">
                                                                <div style="width: 130px; height: 20px;">
                                                                    <center>
                                                                        <asp:Label ID="lblBranchCode" runat="server" Text="Branch Code" CssClass="lbl" Font-Bold="True"
                                                                            ></asp:Label>
                                                                    </center>
                                                                </div>
                                                            </td>
                                                            <td style="width: 15%">
                                                                <div style="width: 130px; height: 20px;">
                                                                    <center>
                                                                        <asp:Label ID="lblDisplayOrder" runat="server" Text="Display Order" CssClass="lbl"
                                                                            Font-Bold="True"></asp:Label>
                                                                    </center>
                                                                </div>
                                                            </td>
                                                        </tr>
                                                        <tr id="tr2" runat="server">
                                                            <td style="width: 15%">
                                                                <div style="width: 150px; height: 20px;">
                                                                    <center>
                                                                        <asp:DropDownList ID="ddlFinName" runat="server" Width="150px" CssClass="ddl" ToolTip="Financial Name"
                                                                            AutoPostBack="True" OnSelectedIndexChanged="ddlFinName_SelectedIndexChanged">
                                                                        </asp:DropDownList>
                                                                    </center>
                                                                </div>
                                                            </td>
                                                            <td style="width: 15%">
                                                                <div style="width: 150px; height: 20px;">
                                                                    <center>
                                                                        <asp:DropDownList ID="ddlDevice" runat="server" Width="150px" CssClass="ddl" ToolTip="Device Type"
                                                                            AutoPostBack="True" OnSelectedIndexChanged="ddlDevice_SelectedIndexChanged">
                                                                            <asp:ListItem Text="--Select--"></asp:ListItem>
                                                                            <asp:ListItem Text="ATM"></asp:ListItem>
                                                                            <asp:ListItem Text="POS"></asp:ListItem>
                                                                        </asp:DropDownList>
                                                                    </center>
                                                                </div>
                                                            </td>
                                                            <td style="width: 15%">
                                                                <div style="width: 130px; height: 20px;">
                                                                    <center>
                                                                        <asp:DropDownList ID="ddlNetworkpopulate" runat="server" Width="130px" CssClass="ddl"
                                                                            ToolTip="Network Name" AutoPostBack="True" OnSelectedIndexChanged="ddlNetworkpopulate_SelectedIndexChanged">
                                                                        </asp:DropDownList>
                                                                    </center>
                                                                </div>
                                                            </td>
                                                            <td style="width: 20%">
                                                                <div style="width: 200px; height: 20px;">
                                                                    <center>
                                                                        <asp:TextBox ID="txtSettAccNum" runat="server" CssClass="txt" ReadOnly="True" ToolTip="Acquirer Fee Amount"
                                                                            Width="200px" MaxLength="20"></asp:TextBox>
                                                                    </center>
                                                                </div>
                                                            </td>
                                                            <td style="width: 15%">
                                                                <div style="width: 130px; height: 20px;">
                                                                    <asp:TextBox ID="txtBranchCode" runat="server" CssClass="txt" ReadOnly="True" ToolTip="Acquirer Fee Amount"
                                                                        Width="130px" MaxLength="6"></asp:TextBox>
                                                                </div>
                                                            </td>
                                                            <td style="width: 15%">
                                                                <div style="width: 130px; height: 20px;">
                                                                    <center>
                                                                        <asp:TextBox ID="txtDisplayOrder" runat="server" CssClass="txt" ReadOnly="True" ToolTip="Acquirer Fee Amount"
                                                                            Width="130px" MaxLength="6"></asp:TextBox>
                                                                    </center>
                                                                </div>
                                                            </td>
                                                        </tr>
                                                        <tr style="background-color: #2F90AF;">
                                                            <td colspan="6">
                                                                <asp:Label ID="lblSettAccDesc" runat="server" Text="Settlement Account Description"
                                                                    CssClass="lbl" align="left" Font-Bold="True" ForeColor="ActiveCaptionText"></asp:Label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="6">
                                                                <asp:DropDownList ID="ddlSettAccDesc" Width="990px" runat="server" CssClass="ddl"
                                                                    ToolTip="Settlement Account Description" AutoPostBack="True" OnSelectedIndexChanged="ddlSettAccDesc_SelectedIndexChanged">
                                                                </asp:DropDownList>
                                                            </td>
                                                            <asp:TextBox ID="txtsettAccDesc" runat="server" CssClass="txt" ReadOnly="True" ToolTip="Settlement Account Description"
                                                                Visible="false"></asp:TextBox>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="4">
                                                                <table width="100%" align="left">
                                                                    <tr>
                                                                        <td>
                                                                            <div id="divgridSettAcc" runat="server" style="position: absolute; width: 990px;
                                                                                height: 265px; overflow: auto; top: 100px; left: 2px;">
                                                                                <div style="position: relative; border: 1px solid #000001; width: 970px">
                                                                                    <asp:GridView ID="grdSettAcc" runat="server" AutoGenerateColumns="false" CellPadding="4"
                                                                                        CssClass="mGrid" GridLines="Vertical" Visible="true" Width="970px" OnSelectedIndexChanged="grdSettAcc_SelectedIndexChanged">
                                                                                        <Columns>
                                                                                          <asp:BoundField DataField="FIN_NAME" HeaderText="fin Name" SortExpression="FIN_NAME">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="NETWORK_NAME" HeaderText="Network Name" SortExpression="NETWORK_NAME">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="DESCRIPTION" HeaderText="Description" SortExpression="DESCRIPTION">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="SETTLE_ACCNO" HeaderText="Account Number" SortExpression="SETTLE_ACCNO">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="BRANCH_CODE" HeaderText="Branch Code" SortExpression="BRANCH_CODE">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="ACCNO_ORDER" HeaderText="Order" SortExpression="ACCNO_ORDER">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="DEVICE_TYPE" HeaderText="Device" SortExpression="DEVICE_TYPE">
                                                                                            </asp:BoundField>
                                                                                            <asp:CommandField ShowSelectButton="true" HeaderText="Select For Edit/Delete ">
                                                                                                <ItemStyle Wrap="true" ForeColor="black" HorizontalAlign="Center" VerticalAlign="Middle">
                                                                                                </ItemStyle>
                                                                                            </asp:CommandField>
                                                                                        </Columns>
                                                                                        <RowStyle CssClass="td" Wrap="true" />
                                                                                        <SelectedRowStyle CssClass="gridSelectedRowStyle" />
                                                                                        <HeaderStyle CssClass="gridHeaderRowStyle" />
                                                                                        <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" />
                                                                                        <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                                    </asp:GridView>
                                                                                </div>
                                                                            </div>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </div>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="center">
                                                <div id="div2" style="overflow: auto; width: 250px; position: relative; height: 40px;
                                                    text-align: left; border: 1px solid #2F90AF;" runat="server">
                                                    <table>
                                                        <tbody>
                                                            <tr align="center">
                                                                <td align="center">
                                                                    <asp:Button ID="btnNew" runat="Server" Text="New" CssClass="bluebtn" BackColor="Transparent"
                                                                        BorderStyle="None" BorderColor="Transparent" OnClick="btnNew_Click"></asp:Button>
                                                                    <asp:Button ID="btnEdit" runat="Server" Text="Edit" CssClass="bluebtn" BackColor="Transparent"
                                                                        BorderStyle="None" BorderColor="Transparent" OnClick="btnEdit_Click"></asp:Button>
                                                                    <asp:Button ID="btnSave" runat="Server" Text="Save" CssClass="bluebtn" BackColor="Transparent"
                                                                        BorderStyle="None" BorderColor="Transparent" OnClick="btnSave_Click"></asp:Button>
                                                                    <asp:Button ID="btnDelete" runat="Server" Text="Delete" CssClass="bluebtn" BackColor="Transparent"
                                                                        BorderStyle="None" BorderColor="Transparent" OnClick="btnDelete_Click"></asp:Button>
                                                                    <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="redbtn" BackColor="Transparent"
                                                                        BorderStyle="None" BorderColor="Transparent" OnClick="btnCancel_Click"></asp:Button>
                                                                </td>
                                                            </tr>
                                                        </tbody>
                                                    </table>
                                                </div>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="center">
                                                <div style="border-top-width: 1px; border-left-width: 1px; z-index: 80; border-left-color: #000000;
                                                    left: 350px; border-bottom-width: 1px; border-bottom-color: #000000; width: 460px;
                                                    color: #000000; border-top-color: #000000; position: absolute; top: 150px; height: 50px;
                                                    background-color: Transparent; border-right-width: 1px" id="idFieldPlace" runat="server"
                                                    visible="true">
                                                    <table style="height: 50px" cellspacing="0" cellpadding="0" width="100%" align="center"
                                                        border="0">
                                                        <tbody>
                                                            <tr style="width: 100%">
                                                                <td style="width: 25px; height: 20px" class="form_left">
                                                                    <img height="22" src="Images/spacer.gif" width="22" />
                                                                </td>
                                                                <td style="width: 271px; height: 20px;" align="center" class="form_top_bg">
                                                                    <div style="left: 100px; top: 10px; width: 271px; position: absolute;">
                                                                        <br />
                                                                        <asp:Label ID="lblSettName" runat="server" Text="Settlement Account Name Configuration"
                                                                            CssClass="lbl" Font-Bold="True" Width="271px" Font-Italic="true"></asp:Label>
                                                                    </div>
                                                                </td>
                                                                <td style="height: 20px" class="form_right" width="10">
                                                                    <img height="22" src="Images/spacer.gif" width="23" />
                                                                </td>
                                                            </tr>
                                                            <tr style="width: 100%">
                                                                <td style="width: 25px; height: 50px" class="form_left_bg">
                                                                </td>
                                                                <td style="height: 50px" valign="top" align="center" background="Images/form_bg.jpg">
                                                                    <br />
                                                                    <table width="100%">
                                                                        <tbody>
                                                                            <tr style="width: 100%">
                                                                                <td colspan="3">
                                                                                    <div style="height: 50px; width: 100%; left: 2px;">
                                                                                        <asp:Panel ID="pnlFieldName" runat="server" Width="100%" Height="50px" Direction="LeftToRight"
                                                                                            meta:resourcekey="pnlFieldNameResource1">
                                                                                            <table width="100%">
                                                                                                <tr style="width: 100%">
                                                                                                    <td style="width: 35%;">
                                                                                                        <asp:Label ID="lblSettlAccName" runat="server" Text="Enter Account Name" CssClass="lbl"
                                                                                                            Font-Bold="True"></asp:Label>
                                                                                                    </td>
                                                                                                    <td style="width: 70%;">
                                                                                                        <asp:TextBox ID="txtSettAccName" runat="server" CssClass="txt" ToolTip="Enter Account Name"
                                                                                                            Width="250px" MaxLength="200"></asp:TextBox>
                                                                                                    </td>
                                                                                                </tr>
                                                                                                <tr>
                                                                                                    <td>
                                                                                                    </td>
                                                                                                </tr>
                                                                                                <tr>
                                                                                                    <td>
                                                                                                    </td>
                                                                                                </tr>
                                                                                                <tr>
                                                                                                    <td colspan="2" align="center">
                                                                                                        <asp:Button ID="btnOK" OnClick="btnOK_Click" runat="server" Text="Ok" Width="50px"
                                                                                                            CssClass="btn" ToolTip="Save" Height="20px" meta:resourcekey="btnDivSaveResource1">
                                                                                                        </asp:Button>
                                                                                                        <asp:Button ID="btnExit" OnClick="btnExit_Click" runat="server" Text="Exit" Width="50px"
                                                                                                            CssClass="btn" ToolTip="Exit" Height="20px" meta:resourcekey="btnExitResource1">
                                                                                                        </asp:Button>
                                                                                                    </td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </asp:Panel>
                                                                                    </div>
                                                                                </td>
                                                                            </tr>
                                                                        </tbody>
                                                                    </table>
                                                                </td>
                                                                <td style="height: 50px" class="    form_right_bg" width="10">
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="width: 25px; height: 23px" class="form_bot_left">
                                                                    <img height="20" src="Images/spacer.gif" width="22" />
                                                                </td>
                                                                <td style="height: 23px" class="form_bottom_bg" colspan="1" rowspan="1">
                                                                    <span style="font-size: 11px; font-family: Verdana"><strong><span style="color: #336633">
                                                                    </span></strong></span>
                                                                </td>
                                                                <td style="height: 23px" class="form_bot_right" width="10">
                                                                    <img height="22" src="Images/spacer.gif" width="23" />
                                                                </td>
                                                            </tr>
                                                        </tbody>
                                                    </table>
                                                </div>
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
