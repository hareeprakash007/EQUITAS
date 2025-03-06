<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="Config_ManualRecon_Txntype.aspx.cs" Inherits="StarRECON.Config_ManualRecon_Txntype" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<script type="text/javascript" language="javascript">
    function pageLoad() {
        $("#<%= txtTypeId.ClientID %>").attr('maxlength', '5');
        $("#<%= txtTypeName.ClientID %>").attr('maxlength', '100');        
        $("#<%= btnSave.ClientID %>").click(function () {
            var Msg = '';
            var Count = 1;
            if ($("#<%= txtTypeId.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Please select the Id' + '\n';
                Count++;
            }
            if ($("#<%= txtTypeName.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Please Enter the Name.' + '\n';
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

            if ($("#<%= txtTypeId.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Please select the Id' + '\n';
                Count++;
            }
            if ($("#<%= txtTypeName.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Please Enter the Name.' + '\n';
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
        $("#<%=txtTypeId .ClientID %>").keypress(function (event) {
            return isNumeric("#<%= txtTypeId.ClientID %>", event);
        });
        $("#<%= txtTypeName.ClientID %>").keypress(function (event) {
            return isAlphaNumeric("#<%= txtTypeName.ClientID %>", event);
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
                       CustomTransactionType Details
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
                                                                <asp:Label ID="lblTypeId" runat="server" ToolTip="Type Id" Text="Type Id" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtTypeId" runat="server" CssClass="txt" ToolTip="Type Id" onkeypress="return isNumber(event)"></asp:TextBox>
                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                    * </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblTypeName" runat="server" ToolTip="Type Name" Text="Type Name" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtTypeName" runat="server" CssClass="txt" ToolTip="Type Name" MaxLength="30" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"></asp:TextBox><font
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
                                        <asp:GridView ID="grvTxntypeDetails" runat="server" Width="700px" AutoGenerateColumns="False"
                                            GridLines="Vertical" CellPadding="4" CssClass="mGrid" OnSelectedIndexChanged="grvTxntypeDetails_SelectedIndexChanged"
                                            OnRowDataBound="grvTxntypeDetails_RowDataBound" EmptyDataText="No Records Found">
                                            <Columns>
                                                <asp:BoundField DataField="TYPE_ID" SortExpression="TYPE_ID" HeaderText="TYPE ID"></asp:BoundField>
                                                <asp:BoundField DataField="TYPE_NAME" SortExpression="TYPE_NAME" HeaderText="TYPE NAME"></asp:BoundField>
                                                <asp:BoundField DataField="SNO" SortExpression="SNO" HeaderText="SNO">
                                                 <ItemStyle CssClass="hidden" />
                                                    <HeaderStyle CssClass="hidden" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="STATUS" SortExpression="STATUS" HeaderText="STATUS"></asp:BoundField>
                                                <asp:BoundField DataField="DELETE_STATUS" SortExpression="DELETE_STATUS" HeaderText="DELETE STATUS">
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
