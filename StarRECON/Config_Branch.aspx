<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="Config_Branch.aspx.cs" Inherits="StarRecon.Config_Branch" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" language="javascript">
        function pageLoad() {
            $("#<%= txtBranchcode.ClientID %>").attr('maxlength', '50');
            $("#<%= txtBranchName.ClientID %>").attr('maxlength', '100');
            $("#<%= txtAddress.ClientID %>").attr('maxlength', '300');
            $("#<%= txtContNo.ClientID %>").attr('maxlength', '13');
            $("#<%= btnSave.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= ddlFinName.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please select the Financial Name' + '\n';
                    Count++;
                }
                if ($("#<%= txtBranchcode.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please Enter the Branch Code.' + '\n';
                    Count++;
                }
                if ($("#<%= txtBranchName.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please Enter the Branch Name.' + '\n';
                    Count++;
                }
//                if ($("#<%= txtAddress.ClientID %>").val() == "") {
//                    Msg = Msg + Count + '. Enter the Branch Address Details.' + '\n';
//                    Count++;
//                }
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
                if ($("#<%= txtBranchcode.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please Enter the Branch Code.' + '\n';
                    Count++;
                }
                if ($("#<%= txtBranchName.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please Enter the Branch Name.' + '\n';
                    Count++;
                }
//                if ($("#<%= txtAddress.ClientID %>").val() == "") {
//                    Msg = Msg + Count + '. Enter the Branch Address Details.' + '\n';
//                    Count++;
//                }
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
            $("#<%= txtBranchcode.ClientID %>").keypress(function (event) {
                return isAlphaNumeric("#<%= txtBranchcode.ClientID %>", event);
            });
            $("#<%= txtBranchName.ClientID %>").keypress(function (event) {
                return isAlphaNumeric("#<%= txtBranchName.ClientID %>", event);
            });
            $("#<%= txtContNo.ClientID %>").keypress(function (event) {
                return isNumeric("#<%= txtContNo.ClientID %>", event);
            });
        }

        function disableautocompletion(id) {
            var catchControl = document.getElementById(id);
            catchControl.setAttribute("autocomplete", "off");
        }
    </script>
    <script type="text/javascript">
        function Search_Gridview(strKey) {
            var strGV = '<%= grvBranchDetails.ClientID %>'
            var strData = strKey.value.toLowerCase().split(" ");
            var tblData = document.getElementById(strGV);

            var rowData;
            for (var i = 1; i < tblData.rows.length; i++) {
                rowData = tblData.rows[i].innerHTML;
                var styleDisplay = 'none';
                for (var j = 0; j < strData.length; j++) {
                    if (rowData.toLowerCase().indexOf(strData[j]) >= 0)
                        styleDisplay = '';
                    else {
                        styleDisplay = 'none';
                        break;
                    }
                }
                tblData.rows[i].style.display = styleDisplay;
            }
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
                        Branch Details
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
                                                                <asp:Label ID="lblBranchcode" runat="server" ToolTip="Branch Code" Text="Branch Code"
                                                                    CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtBranchcode" runat="server" CssClass="txt" ToolTip="Branch Code"></asp:TextBox>
                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                    * </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblBranchName" runat="server" ToolTip="Branch Name" Text="Branch Name"
                                                                    CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtBranchName" runat="server" CssClass="txt" AutoCompleteType="Disabled"
                                                                    onfocus="disableautocompletion(this.id);" ToolTip="Branch Name" MaxLength="30"></asp:TextBox><font
                                                                        style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;"> *
                                                                    </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblAddress" runat="server" ToolTip="Address" Text="Address" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtAddress" runat="server" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    CssClass="txt" ToolTip="Address" TextMode="MultiLine" MaxLength="300"></asp:TextBox><font
                                                                        style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;"> *
                                                                    </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblContNo" runat="server" ToolTip="Contact No" Text="Contact No" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtContNo" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                    runat="server" CssClass="txt" ToolTip="Contact NO" MaxLength="12"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                         <tr>
                                                            <td>
                                                                <asp:Label ID="lblDistrict" runat="server" Text="District Name" Width="105px" CssClass="lbl"
                                                                    ForeColor="Black"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:DropDownList ID="ddlDistrictName" runat="server" Width="156px" CssClass="ddl" ToolTip="District Name"
                                                                    AutoPostBack="true">
                                                                </asp:DropDownList>
                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                    * </font>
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
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr align="center">
                                                                        <td>
                                                                            <asp:Label ID="Label2"  ForeColor="Brown" Font-Size="Medium" Font-Bold="true" Text="Search" runat="server" ></asp:Label>
                                                                            <asp:TextBox ID="Txtsearchfee" runat="server" Width="200px" Height="20px"   onkeyup="Search_Gridview(this)"></asp:TextBox>
                                                                        </td>
                                                                        </tr>
                            <tr>
                                <td align="center">
                                    <div id="BinGrid" style="overflow: auto; position: relative; width: 950px; height: 220px;
                                        text-align: left;">
                                        <asp:GridView ID="grvBranchDetails" runat="server" Width="700px" AutoGenerateColumns="False"
                                            GridLines="Vertical" CellPadding="4" CssClass="mGrid" OnSelectedIndexChanged="grvBranchDetails_SelectedIndexChanged"
                                            OnRowDataBound="grvBranchDetails_RowDataBound" EmptyDataText="No Records Found">
                                            <Columns>
                                                <asp:BoundField DataField="FIN_NAME" SortExpression="FIN_NAME" HeaderText="FINANCIAL NAME">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="BIC" SortExpression="BIC" HeaderText="BIC"></asp:BoundField>
                                                <asp:BoundField DataField="BRANCH_NAME" SortExpression="BRANCH_NAME" HeaderText="NAME">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="ADDRESS" SortExpression="ADDRESS" HeaderText="ADDRESS">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="CONTACT_NO" SortExpression="CONTACT_NO" HeaderText="CONTACT NUMBER">
                                                </asp:BoundField>
                                                 <asp:BoundField DataField="AGENT_DESC" SortExpression="AGENT_DESC" HeaderText="DISTRICT NAME">
                                                </asp:BoundField>
                                                <asp:BoundField ReadOnly="true" DataField="SNo" SortExpression="SNo" HeaderText="SNo">
                                                </asp:BoundField>
                                                <asp:BoundField ReadOnly="true" DataField="STATUS" SortExpression="STATUS" HeaderText="STATUS">
                                                </asp:BoundField>
                                                <asp:BoundField ReadOnly="true" DataField="MAKER_ID" SortExpression="STATUS" HeaderText="MakerID">
                                                </asp:BoundField>
                                                <asp:BoundField ReadOnly="true" DataField="CHECKER_ID" SortExpression="STATUS" HeaderText="CheckerID">
                                                </asp:BoundField>
                                                <asp:BoundField ReadOnly="true" DataField="CREATED_DATE" SortExpression="STATUS"
                                                    HeaderText="CREATED DATE"></asp:BoundField>
                                                <asp:BoundField ReadOnly="true" DataField="AUTHORIZE_DATE" SortExpression="STATUS"
                                                    HeaderText="AUTHORIZE DATE"></asp:BoundField>
                                                <asp:BoundField ReadOnly="true" DataField="REASON" SortExpression="REASON" HeaderText="REASON">
                                                </asp:BoundField>
                                                <asp:BoundField ReadOnly="true" DataField="REMARKS" SortExpression="REMARKS" HeaderText="REMARK">
                                                </asp:BoundField>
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
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
