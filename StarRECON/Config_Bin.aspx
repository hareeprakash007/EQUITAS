<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="Config_Bin.aspx.cs" Inherits="StarRecon.Config_Bin" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript" language="javascript">
        function pageLoad() {
            $("#<%= txtBinID.ClientID %>").attr('maxlength', '6');
            $("#<%= btnSaveInt.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= ddlFinName.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please select the Finantial' + '\n';
                    Count++;
                }

                if ($("#<%= ddlEntityName.ClientID %>").val() == "0" || $('#<%= ddlEntityName.ClientID %>').val() == null) {
                    Msg = Msg + Count + '. Please select the Entity Name.' + '\n';
                    Count++;
                }
                if ($("#<%= txtBinID.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter the Bin number.' + '\n';
                    Count++;
                }
                if ($("#<%= ddlCardType.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please select the Card Type.' + '\n';
                    Count++;
                }

                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                    return true;

            });

            $("#<%= btnDeleteInt.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if (($("#<%= ddlReason.ClientID %>").val() == "0") && ($("#<%= txtRemarks.ClientID %>").val() == "")) {
                    Msg = Msg + Count + '. Please select the Reason or Enter Remarks.' + '\n';
                    Count++;
                }
                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                //return true;                
                    var result = confirm('Are you sure You want to Continue...!');
                return result;


            });


            $("#<%= txtBinID.ClientID %>").keypress(function (event) {
                return isNumeric("#<%= txtBinID.ClientID %>", event);
            });
        }

        function disableautocompletion(id) {
            var catchControl = document.getElementById(id);
            catchControl.setAttribute("autocomplete", "off");
        }
        
    </script>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table border="0" cellpadding="0" cellspacing="0" align="center" width="100%">
                <tr>
                    <td align="center">
                        <asp:Label ID="lblMsg" Visible="false" runat="server" Text="alert" CssClass="lbl"
                            Height="30px" Width="861px" Font-Bold="True" Font-Size="13pt" ForeColor="Green"></asp:Label>
                    </td>
                </tr>
            </table>
            <table class="ContainerWrapper" style="height: 100%;" cellpadding="2" cellspacing="0">
                <tr class="ContainerHeader">
                    <td align="center">
                        BIN Details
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
                                                            <td style="width: 35%; padding-left: 25px;">
                                                                <asp:Label ID="lblFinName" runat="server" Text="Financial Name" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td style="width: 40%;">
                                                                <asp:DropDownList ID="ddlFinName" OnSelectedIndexChanged="ddlFinName_SelectedIndexChanged"
                                                                    runat="server" CssClass="ddl" ToolTip="Financial Name" AutoPostBack="True">
                                                                </asp:DropDownList>
                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                    * </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblEntityName" runat="server" Text="Entity Name" CssClass="lbl" />
                                                            </td>
                                                            <td>
                                                                <asp:DropDownList ID="ddlEntityName" runat="server" Width="155px" CssClass="ddl"
                                                                    ToolTip="Entity Name">
                                                                </asp:DropDownList>
                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                    * </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblBinID" runat="server" Text="Bin No" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtBinID" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="Bin No" MaxLength="6"></asp:TextBox><font style="color: Red;
                                                                        font-weight: bold; font-size: 11px; font-family: Verdana;"> * </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblCardtype" runat="server" Text="Card Type" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:DropDownList ID="ddlCardType" runat="server" Width="155px" CssClass="ddl" ToolTip="Card Type">
                                                                </asp:DropDownList>
                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                    * </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
                                                                <asp:Label ID="lblReason" runat="server" Text="Reason" Visible="false" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:DropDownList ID="ddlReason" runat="server" AutoPostBack="true" AutoCompleteType="Disabled"
                                                                    Visible="false" onfocus="disableautocompletion(this.id);" CssClass="ddl" ToolTip="Reason">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 25px;">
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
                                                <asp:Button ID="btnNewInt" OnClick="btnNew_Click" runat="Server" Text="New" CssClass="bluebtn"
                                                    BackColor="transparent" BorderStyle="None" BorderColor="transparent"></asp:Button>
                                                <asp:Button ID="btnEditInt" OnClick="btnEdit_Click" runat="Server" Text="Edit" CssClass="bluebtn"
                                                    BackColor="transparent" BorderStyle="None" BorderColor="transparent"></asp:Button>
                                                <asp:Button ID="btnSaveInt" OnClick="btnSave_Click" runat="Server" Text="Save" CssClass="bluebtn"
                                                    BackColor="transparent" BorderStyle="None" BorderColor="transparent"></asp:Button>
                                                <asp:Button ID="btnDeleteInt" OnClick="btnDelete_Click" runat="Server" Text="Delete"
                                                    CssClass="redbtnbig" BackColor="transparent" BorderStyle="None" BorderColor="transparent"
                                                    Height="26px" Width="80px"></asp:Button>
                                                <asp:Button ID="btnCancelInt" OnClick="btnCancel_Click" runat="server" Text="Cancel"
                                                    CssClass="redbtnbig" BackColor="transparent" BorderStyle="None" BorderColor="transparent"
                                                    Height="26px" Width="80px"></asp:Button>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td align="center">
                                    <div id="BinGrid" style="overflow: auto; position: relative; width: 840px; height: 150px;
                                        text-align: left;">
                                        <asp:GridView ID="grvBin" runat="server" Width="600px" AutoGenerateColumns="False"
                                            GridLines="Vertical" CellPadding="5" CssClass="mGrid" OnSelectedIndexChanged="grvBin_SelectedIndexChanged"
                                            EmptyDataText="No Records Found" OnRowDataBound="grvBin_RowDataBound">
                                            <Columns>
                                                <asp:BoundField DataField="FIN_NAME" SortExpression="FIN_NAME" HeaderText="Financial Name">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="ENTITY_NAME" SortExpression="ENTITY_NAME" HeaderText="Entity Name">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="BIN" SortExpression="BIN" HeaderText="Bin"></asp:BoundField>
                                                <asp:BoundField DataField="CARD_NAME" SortExpression="CARD_NAME" HeaderText="Card Name">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="STATUS" SortExpression="STATUS" HeaderText="Status"></asp:BoundField>
                                                <asp:BoundField DataField="MAKER_ID" SortExpression="STATUS" HeaderText="MakerID">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="CHECKER_ID" SortExpression="STATUS" HeaderText="CheckerID">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="CREATED_DATE" SortExpression="STATUS" HeaderText="CREATED DATE">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="AUTHORIZE_DATE" SortExpression="STATUS" HeaderText="AUTHORIZE DATE">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="REASON_CODE" SortExpression="REASON_CODE" HeaderText="REASON CODE">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="REMARKS" SortExpression="REMARKS" HeaderText="REMARK">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="SNO" SortExpression="SNO" HeaderText="SNO"></asp:BoundField>
                                                <asp:CommandField ShowSelectButton="true" ItemStyle-ForeColor="black" ItemStyle-HorizontalAlign="Center"
                                                    ItemStyle-VerticalAlign="Middle" HeaderText="Select For Edit/Delete"></asp:CommandField>
                                                <asp:BoundField ReadOnly="true" DataField="DELETE_STATUS" SortExpression="DELETE_STATUS"
                                                    HeaderText="Delete Status"></asp:BoundField>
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
            <%-- <div id="Div2" runat="server" style="position: absolute; top: 100px; left: 300px;
                width: 600px; height: 40px;" align="center">
                <table>
                    <tr>
                        <td align="center">
                            <asp:Label ID="lblMsg" runat="server" Text="" CssClass="lbl" Height="30px" Width="861px"
                                Font-Bold="True" Font-Size="13pt" ForeColor="Green"></asp:Label>
                        </td>
                    </tr>
                </table>
            </div>--%>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
