<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="Config_Encrypt.aspx.cs" Inherits="StarRECON.Config_Encrypt" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript" language="javascript">
    function pageLoad() {
        $("#<%= txtEncryptid.ClientID %>").attr('maxlength', '5');
        $("#<%= txtEncryptename.ClientID %>").attr('maxlength', '100');
        $("#<%= txtEncryptedesc.ClientID %>").attr('maxlength', '100');
        $("#<%= txtEncryptekey.ClientID %>").attr('maxlength', '100');


        $("#<%= btnSave.ClientID %>").click(function () {
            var Msg = '';
            var Count = 1;
            if ($("#<%= ddlFinName.ClientID %>").val() == "0") {
                Msg = Msg + Count + '. Please select the Financial Name' + '\n';
                Count++;
            }
            if ($("#<%= txtEncryptid.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Please Enter the EncryptId.' + '\n';
                Count++;
            }
            if ($("#<%= txtEncryptename.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Please Enter the EncrypteName.' + '\n';
                Count++;
            }
            if ($("#<%= txtEncryptedesc.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Please Enter the EncrypteDesc.' + '\n';
                Count++;
            }
            if ($("#<%= txtEncryptekey.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Please Enter the EncrypteKey.' + '\n';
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
            if ($("#<%= txtEncryptid.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Please Enter the EncryptId.' + '\n';
                Count++;
            }
            if ($("#<%= txtEncryptename.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Please Enter the EncrypteName.' + '\n';
                Count++;
            }
            if ($("#<%= txtEncryptedesc.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Please Enter the EncrypteDesc.' + '\n';
                Count++;
            }
            if ($("#<%= txtEncryptekey.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Please Enter the EncrypteKey.' + '\n';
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


        $("#<%= txtEncryptid.ClientID %>").keypress(function (event) {
            return isNumeric("#<%= txtEncryptid.ClientID %>", event);
        });
        $("#<%= txtEncryptename.ClientID %>").keypress(function (event) {
            return isAlphaNumeric("#<%= txtEncryptename.ClientID %>", event);
        });
        $("#<%= txtEncryptedesc.ClientID %>").keypress(function (event) {
            return isAlphaNumeric("#<%= txtEncryptedesc.ClientID %>", event);
        });
        $("#<%= txtEncryptekey.ClientID %>").keypress(function (event) {
            return isAlphaNumeric("#<%= txtEncryptekey.ClientID %>", event);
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
                       File Encrypt Details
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
                                                                <asp:Label ID="lblEncryptid" runat="server" ToolTip="Encryptid" Text="Encrypt Id"
                                                                    CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtEncryptid" runat="server"    CssClass="txt" ToolTip="Terminal Typeid" onkeypress="return isNumber(event)"></asp:TextBox>
                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                    * </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblEncryptname" runat="server" ToolTip="Encryptname" Text="Encrypt Name"
                                                                    CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtEncryptename" runat="server"  CssClass="txt" 
                                                                     ToolTip="Encryptname" MaxLength="30" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"></asp:TextBox><font
                                                                        style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;"> *
                                                                    </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblEncryptdesc" runat="server" ToolTip="Encryptdesc" Text="Encrypt Description"
                                                                    CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtEncryptedesc" runat="server"  CssClass="txt" 
                                                                     ToolTip="Encryptdesc" MaxLength="30" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"></asp:TextBox><font
                                                                        style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;"> *
                                                                    </font>
                                                            </td>
                                                        </tr>

                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblEncryptkey" runat="server" ToolTip="Encryptkey" Text="Encrypt Key"
                                                                    CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtEncryptekey" runat="server"  CssClass="txt" 
                                                                     ToolTip="Encryptkey" MaxLength="30" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"></asp:TextBox><font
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
                                                                <asp:Label ID="lblStatus" runat="server" Text="Encrypt Status" CssClass="lbl"></asp:Label>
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
                                        <asp:GridView ID="grvEncryptDetails" runat="server" Width="700px" AutoGenerateColumns="False"
                                            GridLines="Vertical" CellPadding="4" CssClass="mGrid" OnSelectedIndexChanged="grvEncryptDetails_SelectedIndexChanged"
                                            OnRowDataBound="grvEncryptDetails_RowDataBound" EmptyDataText="No Records Found">
                                            <Columns>
                                                <asp:BoundField DataField="FIN_NAME" SortExpression="FIN_NAME" HeaderText="FINANCIAL NAME">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="ENCRYPT_ID" SortExpression="ENCRYPT_ID" HeaderText="ENCRYPT ID"></asp:BoundField>
                                                <asp:BoundField DataField="ENCRYPT_NAME" SortExpression="ENCRYPT_NAME" HeaderText="ENCRYPT NAME">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="ENCRYPT_DESC" SortExpression="ENCRYPT_DESC" HeaderText="ENCRYPT DESCRIPTION">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="ENCRYPT_KEY" SortExpression="ENCRYPT_KEY" HeaderText="ENCRYPT KEY">
                                                </asp:BoundField>
                                               <asp:BoundField DataField="SNO" SortExpression="SNO" HeaderText="SNO">
                                               <ItemStyle CssClass="hidden" />
                                               <HeaderStyle CssClass="hidden" />
                                                </asp:BoundField>
                                                <asp:BoundField  DataField="STATUS" SortExpression="STATUS" HeaderText="STATUS">
                                                </asp:BoundField>
                                                 <asp:BoundField  DataField="DELETE_STATUS" SortExpression="DELETE_STATUS" HeaderText="DELETE STATUS">
                                                </asp:BoundField>
                                                   <asp:BoundField DataField="ENCRYPT_STATUS" SortExpression="ENCRYPT_STATUS" HeaderText="ENCRYPT STATUS">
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
