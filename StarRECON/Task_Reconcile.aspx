<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="Task_Reconcile.aspx.cs" Inherits="StarRecon.Task_Reconcile" EnableEventValidation="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">

        var Reconform;
        //Register the form
        /* function register(Reconform) {
        this.Reconform = Reconform;
        }*/

        function pageLoad() {
            $("#<%= btnReconcile.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if (document.getElementById('<%= ddlTxnType.ClientID %>').value == "0") {
                    Msg = Msg + Count + '. Select Txn Type\n';
                    Count++;
                }
                if (document.getElementById('<%= ddlTxnType.ClientID %>').value != "0") {
                    if ($('#<%= btnReconcile.ClientID %>').val() == "Reconciliation") {
                        if (confirm("Are you Sure Automatic Reconciliation ?")) {
                            return true;
                        }
                        else {
                            return false;
                        }
                    }
                }
                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                    return true;
            });
        }
        function OnReconcileClick() {

            var PreMsg = "Start";
            Reconform.submit();
            var intervalID = window.setInterval(function () {
                PageMethods.GetReconcileStatus(function (result) {
                    if (result != "") {
                        if (PreMsg != result) {
                            $('#<%=divReconcile.ClientID %>').html($('#<%=divReconcile.ClientID %>').html() + "<br/>" + result);
                            PreMsg = result;
                        }
                    }
                    if ((result == "Success") || (result == "Failure")) {
                        window.clearInterval(intervalID);
                    }
                });
            }, 500);
        }

    </script>
    <script type="text/javascript">
        function fnConfirm() {
            if (confirm("The item will be deleted. Are you sure want to continue?") == true)
                return true;
            else
                return false;
        }
    </script>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table border="0" cellpadding="2" cellspacing="2" align="center" width="100%">
                <tr>
                    <td align="center">
                        <asp:Label ID="lblModeStatus" runat="server" Text="" CssClass="lblAlert"></asp:Label>
                    </td>
                </tr>
            </table>
            <div id="DivMain" style="overflow: auto; position: relative; width: 70%; left: 15%;
                margin-top: 55px;" align="center">
                <table class="ContainerWrapper" style="height: 100%;" cellpadding="2" cellspacing="0">
                    <tr class="ContainerHeader">
                        <td align="center">
                            Reconciliation
                        </td>
                    </tr>
                    <tr>
                        <td class="ContainerMargin">
                            <table class="Container" cellpadding="0" cellspacing="4" width="100%" border="0">
                                <tr>
                                    <td align="center">
                                        <table width="40%" border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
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
                                                <td align="center" style="padding-left: 10px;">
                                                    <table>
                                                        <tbody>
                                                            <tr>
                                                                <td>
                                                                    <asp:Label ID="lblTxnType" runat="server" Text="Transaction Type" CssClass="lbl"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:DropDownList ID="ddlTxnType" runat="server" Width="155px" CssClass="ddl" AutoPostBack="True" OnSelectedIndexChanged="ddlTxnType_SelectedIndexChanged"> 
                                                                    </asp:DropDownList>
                                                                    <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                        * </font>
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
                                                    <img src="Images/cureve_12.jpg" width="1" height="15" alt="">
                                                </td>
                                                <td>
                                                    <img src="Images/cureve_14.jpg" width="14" height="15" alt="">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="center" colspan="2" rowspan="1">
                                                    <iframe id="ReconcileFrame" frameborder="0" height="0" width="0" scrolling="no" runat="server"
                                                        src="ReconcileBtn.aspx"></iframe>
                                                    <asp:Button ID="btnReconcile" runat="Server" Text="Reconciliation" CssClass="bluebtn135"
                                                        BackColor="Transparent" ToolTip="Click for Reconciliation" BorderColor="Transparent"
                                                        BorderStyle="None" OnClick="btnReconcile_Click"></asp:Button>
                                                    <%--    <asp:Button ID="BtnBRReconciliation" runat="server" Text="BR Reconciliations" CssClass="bluebtn135"
                                                        BackColor="Transparent" BorderStyle="None" BorderColor="Transparent" OnClick="BtnBRReconciliation_Click">
                                                    </asp:Button>--%>
                                                    <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="redbtn" BackColor="Transparent"
                                                        BorderStyle="None" BorderColor="Transparent" OnClick="btnCancel_Click"></asp:Button>
                                                </td>
                                            </tr>
                                            <%-- <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Always">
                                                <ContentTemplate>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>--%>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td class="ContainerMargin">
                            <table class="Container" cellpadding="0" cellspacing="4" width="100%" border="0">
                                <tr>
                                    <td align="center">
                                        <div id="divReconcile" runat="server" class="divReconcilearea">
                                        </div>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
