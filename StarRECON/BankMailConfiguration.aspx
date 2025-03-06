<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="BankMailConfiguration.aspx.cs" Inherits="StarRECON.BankMailConfiguration" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script  type="text/javascript" language="javascript">

        function pageLoad() {
            $("#<%= btnFileGeneration.ClientID %>").click(function () {
                var Msg = '';

                var Count = 1;

                if ($("#<%= ddlFinancialId.ClientID %>").val() == "0" || $('#<%= ddlFinancialId.ClientID %>').val() == null) {
                    Msg = Msg + Count + '. Please select the Finantial' + '\n';
                    Count++;
                }
                else if ($("#<%= ddlBankName.ClientID %>").val() == "0" || $('#<%= ddlBankName.ClientID %>').val() == null) {
                    Msg = Msg + Count + '. Enter the Bank Name.' + '\n';
                    Count++;
                }
                else if ($("#<%= ddltnxtype.ClientID %>").val() == "0" || $('#<%= ddltnxtype.ClientID %>').val() == null) {
                    Msg = Msg + Count + '. Enter the Bank Name.' + '\n';
                    Count++;
                }
                //                else if ($("#<%= ddlToMailID.ClientID %>").val() == "0" || $('#<%= ddlToMailID.ClientID %>').val() == null) {
                //                    Msg = Msg + Count + '. Enter the TO Mail Address.' + '\n';
                //                    Count++;
                //                }
                //                else if ($("#<%= txtMailSubject.ClientID %>").val() == "") {
                //                    Msg = Msg + Count + '. Enter the Mail Subject.' + '\n';
                //                    Count++;
                //                }

                //                else if ($("#<%= ddlFileType.ClientID %>").val() == "0" || $('#<%= ddlFileType.ClientID %>').val() == null) {
                //                    Msg = Msg + Count + '. Select File Type.' + '\n';
                //                    Count++;
                //                }
                //                else if ($("#<%= ddlReportName.ClientID %>").val() == "0" || $('#<%= ddlReportName.ClientID %>').val() == null) {
                //                    Msg = Msg + Count + '. Select Report Name.' + '\n';
                //                    Count++;
                //                }
                //                else if ($("#<%= ddlReportType.ClientID %>").val() == "0" || $('#<%= ddlReportType.ClientID %>').val() == null) {
                //                    Msg = Msg + Count + '. Select Report Type.' + '\n';
                //                    Count++;
                //                }
                //                else if ($("#<%= txtFromDate.ClientID %>").val() == "") {
                //                    Msg = Msg + Count + '. Select From Date.' + '\n';
                //                    Count++;
                //                }
                //                else if ($("#<%= txtToDate.ClientID %>").val() == "") {
                //                    Msg = Msg + Count + '. Select To Date.' + '\n';
                //                    Count++;
                //                }

                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                    return true;

            });
        }
    </script>
    <table border="0" cellpadding="0" cellspacing="0" align="center" width="100%">
        <tr>
            <td align="center">
                <asp:Label ID="lblMsg" Visible="false" runat="server" Text="alert" CssClass="lbl"
                    Height="30px" Width="861px" Font-Bold="True" Font-Size="13pt" ForeColor="Green"></asp:Label>
            </td>
        </tr>
    </table>
    <table align="center" style="width: 100%; height: 100%;">
        <tr>
            <td style="width: 2%; height: 40%;">
            </td>
            <td style="width: 96%; height: 40%;" valign="top">
                <table border="0" cellpadding="0" style="height: 100%; width: 100%;" cellspacing="0"
                    bgcolor="#FFFFFF">
                    <tr>
                        <td>
                            <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                        </td>
                        <td background="Images/cureve_03.jpg" align="left" width="100%">
                            <div class="subTitle">
                                Bank Mail Details</div>
                        </td>
                        <td>
                            <img src="Images/cureve_05.jpg" width="14" height="25" alt="">
                        </td>
                    </tr>
                    <tr>
                        <td height="100%" background="Images/cureve_06.jpg" valign="top">
                            <img src="Images/cureve_06.jpg" width="10" height="1" alt="">
                        </td>
                        <td align="left" valign="top">
                            <table style="height: 100%; width: 100%;">
                                <tr>
                                    <td style="width: 2%;">
                                        &nbsp;
                                    </td>
                                    <td class="lbl">
                                        FIN NAME
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <%--OnSelectedIndexChanged="ddlFinName_SelectedIndexChanged"--%>
                                        <asp:DropDownList ID="ddlFinancialId" TabIndex="2" CssClass="ddl" runat="server"
                                            Width="200px" AutoPostBack="true">
                                        </asp:DropDownList>
                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                            * </font>
                                    </td>
                                    <td>
                                        &nbsp;
                                    </td>
                                    <td class="lbl">
                                        Txn Type
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="ddltnxtype" Enabled="true" TabIndex="2" runat="server" CssClass="ddl"                                            
                                            Width="200px">
                                            <Items>
                                                <asp:ListItem Text="---Select---" Value="0" />
                                                <asp:ListItem Text="ATM-POS" Value="1" />
                                                <asp:ListItem Text="DISPUTE" Value="2" />
                                            </Items>
                                        </asp:DropDownList>
                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                            * </font>
                                    </td>
                                    <td>
                                        &nbsp;
                                    </td>
                                    <td class="lbl">
                                        BANK NAME
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="ddlBankName" Enabled="true" TabIndex="2" runat="server" CssClass="ddl"
                                            OnSelectedIndexChanged="ddlBankName_SelectedIndexChanged" AutoPostBack="true"
                                            Width="200px">
                                            <Items>
                                                <asp:ListItem Text="ALL" Value="ALL" />
                                            </Items>
                                        </asp:DropDownList>
                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                            * </font>
                                    </td>
                                    <td>
                                        &nbsp;
                                    </td>
                                    <td class="lbl">
                                        To Mail ID
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="ddlToMailID" Enabled="false" TabIndex="2" runat="server" CssClass="ddl"
                                            Width="200px">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        &nbsp;
                                    </td>
                                    <td class="lbl">
                                        CC MAIL ID
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="ddlCCMailID" Enabled="false" TabIndex="2" runat="server" CssClass="ddl"
                                            Width="200px">
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        &nbsp;
                                    </td>
                                    <td class="lbl">
                                        SUBJECT
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtMailSubject" AutoCompleteType="Disabled" TabIndex="6" Enabled="true"
                                            runat="server" CssClass="txt" Width="200px"></asp:TextBox>
                                    </td>
                                    <td>
                                        &nbsp;
                                    </td>
                                    <td class="lbl">
                                        BODY CONTENT
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtBodyContent" AutoCompleteType="Disabled" TabIndex="6" Enabled="true"
                                            runat="server" CssClass="txt" Width="200px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        &nbsp;
                                    </td>
                                    <td class="lbl">
                                        FILE TYPE
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td align="left">
                                        <asp:DropDownList ID="ddlFileType" Width="200px" TabIndex="11" runat="server" CssClass="ddl"
                                            OnSelectedIndexChanged="ddlFileType_SelectedIndexChanged" AutoPostBack="true">
                                            <%--Selected="True"--%>
                                            <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                                            <asp:ListItem Text="FROM DATABASE" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="MANNUAL FILE ATTACHMENT" Value="2"></asp:ListItem>
                                        </asp:DropDownList>
                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                            * </font>
                                    </td>
                                    <td>
                                        &nbsp;
                                    </td>
                                    <td class="lbl">
                                        REPORT NAME
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="ddlReportName" Enabled="false" TabIndex="2" runat="server"
                                            CssClass="ddl" Width="200px">
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        &nbsp;
                                    </td>
                                    <td class="lbl">
                                        FROM DATE
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtFromDate" AutoCompleteType="Disabled" runat="server" TabIndex="9"
                                            MaxLength="1" CssClass="txt" Width="200px" TextMode="Date"></asp:TextBox>
                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                            * </font>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        &nbsp;
                                    </td>
                                    <td class="lbl">
                                        TO DATE
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td align="left">
                                        <asp:TextBox ID="txtToDate" AutoCompleteType="Disabled" Enabled="true" TabIndex="10"
                                            MaxLength="1" runat="server" CssClass="txt" Width="200px" TextMode="Date"></asp:TextBox>
                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                            * </font>
                                    </td>
                                    <td>
                                        &nbsp;
                                    </td>
                                    <td class="lbl">
                                        ReportType
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td align="left">
                                        <asp:DropDownList ID="ddlReportType" Width="200px" TabIndex="11" runat="server" CssClass="ddl">
                                            <%--Selected="True"--%>
                                            <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                                            <asp:ListItem Text="EXCEL" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="XLS" Value="2"></asp:ListItem>
                                        </asp:DropDownList>
                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                            * </font>
                                    </td>
                                    <td>
                                        &nbsp;
                                    </td>
                                    <td class="lbl">
                                        <asp:Label ID="lblFileUpload" runat="server" Text="File Upload"></asp:Label>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:FileUpload ID="fileUpload1" runat="server" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        &nbsp;
                                    </td>
                                    <td class="lbl">
                                    </td>
                                    <td>
                                    </td>
                                    <td align="left">
                                    </td>
                                    <td>
                                        &nbsp;
                                    </td>
                                    <td class="lbl">
                                    </td>
                                    <td>
                                    </td>
                                    <td align="left">
                                        <asp:Button ID="btnFileGeneration" TabIndex="20" runat="Server" Text="File Generation"
                                            OnClick="btnFileGeneration_Click" CssClass="bluebtn" BackColor="Transparent"
                                            BorderColor="Transparent" BorderStyle="None"></asp:Button>
                                    </td>
                                    <td>
                                        &nbsp;
                                    </td>
                                    <td class="lbl">
                                    </td>
                                    <td>
                                    </td>
                                    <td>
                                    </td>
                                </tr>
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
            <td style="width: 2%; height: 40%;">
            </td>
        </tr>
        <tr>
            <td style="width: 2%; height: 50%;">
            </td>
            <td style="width: 96%; height: 50%;" valign="top">
                <div style="overflow: auto;  height: 100%; width: 100%;
                    position: relative;" runat="server" id="divFileStructGrid">
                    
                    <asp:GridView ID="gvBankConfig" runat="server" Width="500px" AutoGenerateColumns="False"
                        GridLines="Vertical" CellPadding="4" CssClass="mGrid" EmptyDataText="No Records Found"
                        OnRowCommand="gvBankConfig_RowCommand">
                        <Columns>
                            <asp:BoundField DataField="BANK_CODE" SortExpression="BANK_CODE" Visible="true" HeaderText="BANK_CODE">
                            </asp:BoundField>
                            <asp:BoundField DataField="FILE_NAME" SortExpression="FILE_NAME" HeaderText="FILE_NAME">
                            </asp:BoundField>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:Button ID="btnDownload" Text="Download" runat="server" CommandName="Download"
                                        CommandArgument="<%# Container.DataItemIndex %>" />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <HeaderStyle CssClass="gridHeaderRowStyle" Wrap="True" />
                        <RowStyle CssClass="td" Wrap="True" />
                        <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                        <AlternatingRowStyle CssClass="alt" Wrap="True" />
                        <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="True" />
                        <FooterStyle CssClass="gridFooterRowStyle" Wrap="True" />
                        <PagerStyle BackColor="#6B696B" ForeColor="White" HorizontalAlign="Center"></PagerStyle>
                    </asp:GridView>
                    <%--kkkkkk--%>
                </div>
            </td>
            <td style="width: 2%; height: 50%;">
            </td>
        </tr>
        <tr>
                        <td colspan="3" align="center">
                            <asp:Button ID="btnSendMail" TabIndex="20" runat="Server" Text="SEND MAIL" CssClass="bluebtn"
                                BackColor="Transparent" OnClick="btnSendMail_Click" BorderColor="Transparent"
                                BorderStyle="None"></asp:Button>
                            <asp:Button ID="btnFileStructureReject" Visible="false" TabIndex="21" runat="Server"
                                Text="De-Authorize" CssClass="redbtnbig" BackColor="Transparent" BorderColor="Transparent"
                                BorderStyle="None"></asp:Button>
                        </td>
                    </tr>
    </table>
</asp:Content>
