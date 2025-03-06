<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="Config_ReasonCode.aspx.cs" Inherits="StarRecon.Config_ReasonCode" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" language="javascript">
        //        function Validate() {
        function pageLoad() {
            $("#<%= btnSave.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($('#<%=txtReason.ClientID %>').val().trim() == "") {
                    Msg = Msg + Count + '.Please Enter Reason Description...!' + '\n';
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

                var result = confirm('Are you sure You want to Continue...!');
                return result;

            });
        }
        function disableautocompletion(id) {
            var catchControl = document.getElementById(id);
            catchControl.setAttribute("autocomplete", "off");
        }
       
            
    
    </script>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <center>
<%--            <table border="0" cellpadding="0" cellspacing="0" align="center" width="100%">
                <tr>
                    <td align="center">
                        <asp:Label ID="lblMsg" Visible="false" runat="server" Text="alert" CssClass="lblAlert"
                             ForeColor="Green"></asp:Label>
                    </td>
                </tr>
            </table>--%>
                <table class="ContainerWrapper" style="height: 100%;" border="0px solid #000001;"
                    cellpadding="2" cellspacing="0">
                    <tr class="ContainerHeader">
                        <td align="center">
                            ReasonCode Configuration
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
                                                <td align="center" valign="middle">
                                                    <table style="width: 100%;">
                                                        <tbody>
                                                            <tr>
                                                                <td style="width: 40%; padding-left: 10px">
                                                                    <asp:Label ID="lblReason" runat="server" ToolTip="Reason Desc" Text="Reason Description"
                                                                        CssClass="lbl"></asp:Label>
                                                                </td>
                                                                <td style="padding-left: 10px">
                                                                    <asp:TextBox ID="txtReason" AutoCompleteType="Disabled" Enabled="false" runat="server"
                                                                        CssClass="txt" onkeypress="return isAlphaNumeric(this,event);" ToolTip="Remarks"
                                                                        MaxLength="30" TextMode="MultiLine"></asp:TextBox><font style="color: Red; font-weight: bold;
                                                                            font-size: 11px; font-family: Verdana;"> * </font>
                                                                    <asp:HiddenField ID="HFinID" runat="server" />
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="padding-left: 10px">
                                                                    <asp:Label ID="lbl1reason" runat="server" Text="Reason For Reject" Width="70px" CssClass="lbl"></asp:Label>
                                                                </td>
                                                                <td style="padding-left: 10px">
                                                                    <asp:DropDownList ID="ddlReason" runat="server" CssClass="ddl" Width="156px">
                                                                    </asp:DropDownList>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="padding-left: 10px">
                                                                    <asp:Label ID="lblRemarks" runat="server" Text="Remarks" Width="70px" CssClass="lbl"></asp:Label>
                                                                </td>
                                                                <td style="padding-left: 10px">
                                                                    <asp:TextBox ID="txtRemarks" runat="server" Style="text-transform: uppercase;" autocomplete="off"
                                                                        CssClass="txt" ToolTip="Remarks" onkeypress="return isAlphabetic(this,event);"
                                                                        MaxLength="300" TextMode="MultiLine" Height="20px"></asp:TextBox><font style="color: Red; font-weight: bold;
                                                                            font-size: 11px; font-family: Verdana;"> * </font>
                                                                            <asp:HiddenField ID="HiddenField1" runat="server" />
                                                                </td>
                                                                <asp:HiddenField ID="HStatus" runat="server" />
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
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="center">
                                        <asp:Button ID="btnNew" runat="Server" Text="New" CssClass="bluebtn" BackColor="Transparent"
                                            BorderStyle="None" BorderColor="Transparent" OnClick="btnNew_Click"></asp:Button>
                                        <asp:Button ID="btnEdit" runat="Server" Text="Edit" CssClass="bluebtn" BackColor="Transparent"
                                            BorderStyle="None" BorderColor="Transparent" OnClick="btnEdit_Click"></asp:Button>
                                        <asp:Button ID="btnSave" runat="Server" Text="Save" CssClass="bluebtn" BackColor="Transparent"
                                            BorderStyle="None" BorderColor="Transparent" OnClientClick="return ReasonValidate()"
                                            OnClick="btnSave_Click"></asp:Button>
                                        <asp:Button ID="btnDelete" runat="Server" Text="Delete" CssClass="redbtnbig" BackColor="Transparent"
                                            BorderStyle="None" BorderColor="Transparent" OnClick="btnDelete_Click"></asp:Button>
                                        <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="redbtnbig" BackColor="Transparent"
                                            BorderStyle="None" BorderColor="Transparent" OnClick="btnCancel_Click"></asp:Button>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="center" style="width: 80%;">
                                        <div id="divCurrencyGrid" runat="server" style="overflow: auto; width: 800px; height: 170px;
                                            position: relative;">
                                             <asp:GridView ID="grvRemarks" runat="server" Width="700px" AutoGenerateColumns="False"
                                                OnRowDataBound="grvRemarks_RowDataBound" GridLines="Vertical" CellPadding="4"
                                                CssClass="mGrid" EmptyDataText="No Records Found" OnSelectedIndexChanged="grvRemarks_SelectedIndexChanged">
                                             
                                                <Columns>
                                                    <asp:BoundField DataField="FIN_ID" SortExpression="FIN_ID" Visible="true" HeaderText="ID">
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="REASON_CODE" SortExpression="REASON_CODE" HeaderText="Reason_Code">
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="REASON" SortExpression="REASON" HeaderText="Reason_Desc">
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="STATUS" SortExpression="STATUS" HeaderText="Status">
                                                        <ItemStyle Wrap="true"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="MAKER_ID" SortExpression="MAKER_ID" HeaderText="Maker User">
                                                        <ItemStyle Wrap="true"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="CHECKER_ID" SortExpression="CHECKER_ID" HeaderText="Checker User">
                                                        <ItemStyle Wrap="true"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="CREATED_DATE" SortExpression="CREATED_DATE" HeaderText="Created Date">
                                                        <ItemStyle Wrap="true"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="AUTHORIZE_DATE" SortExpression="AUTHORIZE_DATE" HeaderText="Authorized/Rejected Date">
                                                        <ItemStyle Wrap="true"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="REASON_CD" SortExpression="REASON_CD" HeaderText="Reason">
                                                        <ItemStyle Wrap="true"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="REMARKS" SortExpression="REMARKS" HeaderText="Remarks">
                                                        <ItemStyle Wrap="true"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="DELETE_STATUS" SortExpression="DELETE_STATUS" HeaderText="Delete_Status">
                                                        <ItemStyle Wrap="true"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:CommandField ShowSelectButton="true" HeaderText="Select For Edit/Delete ">
                                                        <ItemStyle Wrap="true" ForeColor="black" HorizontalAlign="Center" VerticalAlign="Middle">
                                                        </ItemStyle>
                                                    </asp:CommandField>
                                                </Columns>
                                                <HeaderStyle CssClass="gridHeaderRowStyle" Wrap="True" />
                                                <RowStyle CssClass="td" Wrap="True" />
                                                <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                                <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="True" />
                                                <FooterStyle CssClass="gridFooterRowStyle" Wrap="True" />
                                                <PagerStyle BackColor="#6B696B" ForeColor="White" HorizontalAlign="Center"></PagerStyle>
                                            </asp:GridView>
                                        </div>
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
                            </table>
                        </td>
                    </tr>
                </table>
                <div id="Div2" runat="server" style="position: absolute; top: 112px; left:300px;
                    width: 1000px; height: 40px;" align="center">
                    <table>
                        <tr>
                            <td align="center">
                                <asp:Label ID="lblMsg" runat="server" Text="" CssClass="lbl" Height="30px"
                                    Width="861px" Font-Bold="True" Font-Size="13pt" ForeColor="Green"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </div>
            </center>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
