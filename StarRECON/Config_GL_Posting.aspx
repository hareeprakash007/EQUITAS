<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" 
            CodeBehind="Config_GL_Posting.aspx.cs" Inherits="StarRecon.Config_GL_Posting.aspx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript" language="javascript">
    function pageLoad() {

        $("#<%= txtCashLiveDate.ClientID %>").unbind();
        $("#<%= txtCashLiveDate.ClientID %>").datepicker();
        $("#<%= txtCashLiveDate.ClientID %>").keypress(function (event) { event.preventDefault(); });


        $("#<%= btnSave.ClientID %>").click(function () {
            var Msg = '';
            var Count = 1;
            if ($("#<%= txtTerminalName.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Enter txt Terminal Name.' + '\n';
                Count++;
            }
            if ($("#<%= txtTerminalDesc.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Enter txt Terminal Description.' + '\n';
                Count++;
            }
            if (Msg != '') {
                alert(Msg);
                return false;
            }
            else
                return true;
        });
        $("#<%= btnSaveTC.ClientID %>").click(function () {
            var Msg = '';
            var Count = 1;
            if ($("#<%= ddlFinName.ClientID %>").val() == "0") {
                Msg = Msg + Count + '. Select Financial Name.' + '\n';
                Count++;
            }
            if ($("#<%= txtTermSno.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Enter txt Terminal SerialNo.' + '\n';
                Count++;
            }
            if ($("#<%= txtTermName.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Enter txt Terminal Name.' + '\n';
                Count++;
            }
            if ($("#<%= txtTermID.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Enter txt Terminal ID.' + '\n';
                Count++;
            }
            if ($("#<%= txtTermAcct.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Enter txt Terminal Account.' + '\n';
                Count++;
            }
            if ($("#<%= txtTermLoc.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Enter txt Terminal Location.' + '\n';
                Count++;
            }
            if ($("#<%= ddlTermBranchName.ClientID %>").val() == "0") {
                Msg = Msg + Count + '. Select Terminal Branch Name.' + '\n';
                Count++;
            }
            if ($("#<%= ddlTermType.ClientID %>").val() == "0") {
                Msg = Msg + Count + '. Select Terminal Type.' + '\n';
                Count++;
            }
            if ($("#<%= txtCashLiveDate.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Enter txt Cashlive Date.' + '\n';
                Count++;
            }
            if ($("#<%= ddlGroupName.ClientID %>").val() == "0") {
                Msg = Msg + Count + '. Select Group Name.' + '\n';
                Count++;
            }
            if ($("#<%= ddlRegion.ClientID %>").val() == "0") {
                Msg = Msg + Count + '. Select Region Name.' + '\n';
                Count++;
            }
            if ($("#<%= ddlAgent.ClientID %>").val() == "0") {
                Msg = Msg + Count + '. Select Agent Name.' + '\n';
                Count++;
            }
            if ($("#<%= ddlNoOfCassette.ClientID %>").val() == "0") {
                Msg = Msg + Count + '. Select No Of Cassette.' + '\n';
                Count++;
            }
            if ($("#<%= ddlCassette1.ClientID %>").val() == "0") {
                Msg = Msg + Count + '. Select Cassette1.' + '\n';
                Count++;
            }
            if ($("#<%= ddlCassette2.ClientID %>").val() == "0") {
                Msg = Msg + Count + '. Select Cassette2.' + '\n';
                Count++;
            }
            if ($("#<%= ddlCassette3.ClientID %>").val() == "0") {
                Msg = Msg + Count + '. Select Cassette3.' + '\n';
                Count++;
            }
            if ($("#<%= ddlCassette4.ClientID %>").val() == "0") {
                Msg = Msg + Count + '. Select Cassette4.' + '\n';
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
            <div style="left: 5px; overflow: auto; position: relative;" id="divMain">
                <table style="height: 100%; width: 100%;">
                    <tr>
                        <td style="width: 100%;" align="left">
                            <div style="width: 100%; height: 100%;">
                                <ajaxToolkit:TabContainer ID="ajaxTabContainer" runat="server" CssClass="fancy fancy-blue">
                                    <ajaxToolkit:TabPanel ID="AjaxTabPanelGLPostingNameConfig" runat="server">
                                        <HeaderTemplate>
                                            GL Posting Name Config
                                        </HeaderTemplate>
                                        <ContentTemplate>
                                            <asp:Panel ID="pnlGLPostingNameConfig" Height="470px" Width="900px" runat="server">
                                                <table align="center" style="width: 100%; height: 100%;" border="0">
                                                    <tr style="width: 100%; height: 50%;">
                                                        <td style="width: 50%; height: 50%;" valign="middle">
                                                            <table cellpadding="0" cellspacing="0" bgcolor="#FFFFFF" border="0">
                                                                <tr>
                                                                    <td height="100%" background="Images/cureve_06.jpg" valign="top">
                                                                        <img src="Images/cureve_06.jpg" width="10" height="1" alt="">
                                                                    </td>
                                                                    <td align="center" valign="middle">
                                                                        <div style="position: absolute; left: 320px; top: 45px; height: 100px; width: 360px;
                                                                            text-align: left;">
                                                                            <table width="100%" border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
                                                                                <tr>
                                                                                    <td>
                                                                                        <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                                                    </td>
                                                                                    <td width="100%" background="Images/cureve_03.jpg" align="left">
                                                                                        <div class="subTitle">
                                                                                            GL Posting Name Configuration</div>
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
                                                                                            <tr>
                                                                                                <td>
                                                                                                    <div style="position: relative;" id="Div1" runat="server" align="left">
                                                                                                        <table>
                                                                                                            <tbody>
                                                                                                                <tr>
                                                                                                                    <td>
                                                                                                                        <asp:Label ID="Label10" runat="server" Text="Financial Name" Width="105px" CssClass="lbl"
                                                                                                                            ForeColor="Black"></asp:Label>
                                                                                                                    </td>
                                                                                                                    <td>
                                                                                                                        <asp:DropDownList ID="DropDownList1" runat="server" Width="156px" CssClass="ddl"
                                                                                                                            ToolTip="Financial Name" AutoPostBack="true" OnSelectedIndexChanged="ddlFinName_SelectedIndexChanged">
                                                                                                                        </asp:DropDownList>
                                                                                                                    </td>
                                                                                                                </tr>
                                                                                                                <tr>
                                                                                                                    <td>
                                                                                                                        <asp:Label ID="lblPostingID" runat="server" ToolTip="Posting ID" Text="Posting ID"
                                                                                                                            CssClass="lbl"></asp:Label>
                                                                                                                    </td>
                                                                                                                    <td>
                                                                                                                        <asp:TextBox ID="txtPostingID" AutoCompleteType="Disabled" runat="server" CssClass="txt" ToolTip="Posting ID"></asp:TextBox>
                                                                                                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                                            * </font>
                                                                                                                    </td>
                                                                                                                </tr>
                                                                                                                <tr>
                                                                                                                    <td>
                                                                                                                        <asp:Label ID="lblPostingName" runat="server" ToolTip="Posting Name" Text="Posting Name"
                                                                                                                            CssClass="lbl"></asp:Label>
                                                                                                                    </td>
                                                                                                                    <td>
                                                                                                                        <asp:TextBox ID="txtPostingName" runat="server" AutoCompleteType="Disabled" CssClass="txt" ToolTip="Posting Name"
                                                                                                                            MaxLength="30"></asp:TextBox><font style="color: Red; font-weight: bold; font-size: 11px;
                                                                                                                                font-family: Verdana;"> * </font>
                                                                                                                    </td>
                                                                                                                </tr>
                                                                                                                <tr>
                                                                                                                    <td>
                                                                                                                        <asp:Label ID="lblPostingDesc" runat="server" ToolTip="PostingDesc" Text="Posting Desc"
                                                                                                                            CssClass="lbl"></asp:Label>
                                                                                                                    </td>
                                                                                                                    <td>
                                                                                                                        <asp:TextBox ID="txtPostingDesc" runat="server" AutoCompleteType="Disabled" CssClass="txt" ToolTip="PostingDesc"
                                                                                                                            TextMode="MultiLine" MaxLength="300"></asp:TextBox><font style="color: Red; font-weight: bold;
                                                                                                                                font-size: 11px; font-family: Verdana;"> * </font>
                                                                                                                    </td>
                                                                                                                </tr>
                                                                                                            </tbody>
                                                                                                        </table>
                                                                                                    </div>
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
                                                                        </div>
                                                                        <div id="div5" runat="server" style="position: absolute; left: 395px; top: 160px;
                                                                            width: 250px; height: 40px; text-align: left;">
                                                                            <table>
                                                                                <tbody>
                                                                                    <tr>
                                                                                        <td>
                                                                                            <asp:Button ID="btnNewGLPostingDetail" OnClick="btnNewGLPostingDetail_Click" runat="Server"
                                                                                                Text="New" CssClass="bluebtn" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                                                            </asp:Button>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:Button ID="btnEditGLPostingDetail" OnClick="btnEditGLPostingDetail_Click" runat="Server"
                                                                                                Text="Edit" CssClass="bluebtn" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                                                            </asp:Button>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:Button ID="btnSaveGLPostingDetail" OnClick="btnSaveGLPostingDetail_Click" runat="Server"
                                                                                                Text="Save" CssClass="bluebtn" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                                                            </asp:Button>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:Button ID="btnDeleteGLPostingDetail" OnClick="btnDeleteGLPostingDetail_Click"
                                                                                                runat="Server" Text="Delete" CssClass="bluebtn" BackColor="Transparent" BorderStyle="None"
                                                                                                BorderColor="Transparent"></asp:Button>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:Button ID="btnCancelGLPostingDetail" OnClick="btnCancelGLPostingDetail_Click"
                                                                                                runat="server" Text="Cancel" CssClass="redbtn" BackColor="Transparent" BorderStyle="None"
                                                                                                BorderColor="Transparent"></asp:Button>
                                                                                        </td>
                                                                                    </tr>
                                                                                </tbody>
                                                                            </table>
                                                                        </div>
                                                                        <div id="div4" runat="server" style="position: absolute; left: 190px; top: 220px;
                                                                            width: 250px; height: 40px; text-align: left;">
                                                                            <asp:GridView ID="grvGLPostingNameConfig" runat="server" Width="630px" AutoGenerateColumns="False"
                                                                                GridLines="Vertical" CellPadding="4" CssClass="mGrid" OnSelectedIndexChanged="grvGLPostingNameConfig_SelectedIndexChanged">
                                                                                <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                                <Columns>
                                                                                    <asp:BoundField DataField="FIN_ID" SortExpression="FIN_ID" HeaderText="FIN"></asp:BoundField>
                                                                                    <asp:BoundField DataField="POSTING_ID" SortExpression="POSTING_ID" HeaderText="POSTING ID">
                                                                                    </asp:BoundField>
                                                                                    <asp:BoundField DataField="POSTING_NAME" SortExpression="POSTING_NAME" HeaderText="POSTING NAME">
                                                                                    </asp:BoundField>
                                                                                    <asp:BoundField DataField="POSTING_DESC" SortExpression="POSTING_DESC" HeaderText="POSTING DESC">
                                                                                    </asp:BoundField>
                                                                                    <asp:CommandField ShowSelectButton="true" HeaderText="EDIT/DELETE ">
                                                                                        <ItemStyle Wrap="true" ForeColor="black" HorizontalAlign="Center" VerticalAlign="Middle">
                                                                                        </ItemStyle>
                                                                                    </asp:CommandField>
                                                                                </Columns>
                                                                                <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="True" />
                                                                                <FooterStyle CssClass="gridFooterRowStyle" Wrap="True" />
                                                                                <HeaderStyle CssClass="gridHeaderRowStyle" Wrap="True" />
                                                                                <PagerStyle BackColor="#6B696B" ForeColor="White" HorizontalAlign="Center"></PagerStyle>
                                                                                <RowStyle CssClass="td" Wrap="True" />
                                                                                <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                                                            </asp:GridView>
                                                                        </div>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </asp:Panel>
                                        </ContentTemplate>
                                    </ajaxToolkit:TabPanel>
                                    
                                    <ajaxToolkit:TabPanel ID="AjaxTabPanelGLFinalPostingConfig" runat="server">
                                        <HeaderTemplate>
                                            GL Final Posting Config
                                        </HeaderTemplate>
                                        <ContentTemplate>
                                            <asp:Panel ID="pnlGLFinalPostingConfig" Height="470px" Width="900px" runat="server">
                                                <table align="center" style="width: 100%; height: 100%;" border="0">
                                                    <tr style="width: 100%; height: 50%;">
                                                        <td style="width: 50%; height: 50%;" valign="middle">
                                                            <table cellpadding="0" cellspacing="0" bgcolor="#FFFFFF" border="0">
                                                                <tr>
                                                                    <td height="100%" background="Images/cureve_06.jpg" valign="top">
                                                                        <img src="Images/cureve_06.jpg" width="10" height="1" alt="">
                                                                    </td>
                                                                    <td align="center" valign="middle">
                                                                        <div style="position: absolute; left: 320px; top: 45px; height: 100px; width: 360px;
                                                                            text-align: left;">
                                                                            <table width="100%" border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
                                                                                <tr>
                                                                                    <td>
                                                                                        <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                                                    </td>
                                                                                    <td width="100%" background="Images/cureve_03.jpg" align="left">
                                                                                        <div class="subTitle">
                                                                                            GL Final Posting Configuration</div>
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
                                                                                            <tr>
                                                                                                <td>
                                                                                                    <div style="position: relative;" id="Div2" runat="server" align="left">
                                                                                                        <table>
                                                                                                            <tbody>
                                                                                                                <tr>
                                                                                                                    <td>
                                                                                                                        <asp:Label ID="lblFinalPostingFinName" runat="server" Text="Financial Name" Width="105px"
                                                                                                                            CssClass="lbl" ForeColor="Black"></asp:Label>
                                                                                                                    </td>
                                                                                                                    <td>
                                                                                                                        <asp:DropDownList ID="ddlFinalPostingFinName" runat="server" Width="156px" CssClass="ddl"
                                                                                                                            ToolTip="Financial Name" AutoPostBack="true" OnSelectedIndexChanged="ddlFinalPostingFinName_SelectedIndexChanged">
                                                                                                                        </asp:DropDownList>
                                                                                                                    </td>
                                                                                                                </tr>
                                                                                                                <tr>
                                                                                                                    <td>
                                                                                                                        <asp:Label ID="lblFinalPostingID" runat="server" ToolTip="Posting ID" Text="Posting ID"
                                                                                                                            CssClass="lbl"></asp:Label>
                                                                                                                    </td>
                                                                                                                    <td>
                                                                                                                        <asp:DropDownList ID="ddlFinalPostingID" runat="server" Width="154px" CssClass="ddl"
                                                                                                                            ToolTip="FinalPostingID" AutoPostBack="True">
                                                                                                                        </asp:DropDownList>
                                                                                                                    </td>
                                                                                                                    <td>
                                                                                                                        <asp:Label ID="lblPostingTo" runat="server" Text="Posting To" Width="91px" CssClass="lbl"></asp:Label>
                                                                                                                    </td>
                                                                                                                    <td>
                                                                                                                        <asp:DropDownList ID="ddlPostingTo" runat="server" Width="154px" CssClass="ddl" ToolTip="Posting To"
                                                                                                                            AutoPostBack="True">
                                                                                                                            <asp:ListItem>--Select--</asp:ListItem>
                                                                                                                            <asp:ListItem>Payable</asp:ListItem>
                                                                                                                            <asp:ListItem>Receivable</asp:ListItem>
                                                                                                                        </asp:DropDownList>
                                                                                                                    </td>
                                                                                                                </tr>
                                                                                                                <tr>
                                                                                                                    <td>
                                                                                                                        <asp:Label ID="lblDebitQuery" runat="server" Text="Debit Query" CssClass="lbl" />
                                                                                                                    </td>
                                                                                                                    <td>
                                                                                                                        <asp:TextBox ID="txtDebitQuery" AutoCompleteType="Disabled" runat="server" TextMode="MultiLine" Width="250px"
                                                                                                                            CssClass="txt" ToolTip="DebitQuery"></asp:TextBox>
                                                                                                                        <%--OnTextChanged="txtDebitQuery_TextChanged"--%>
                                                                                                                    </td>
                                                                                                                    <td>
                                                                                                                        <asp:Label ID="lblCreditQuery" runat="server" Text="Credit Query" CssClass="lbl" />
                                                                                                                    </td>
                                                                                                                    <td>
                                                                                                                        <asp:TextBox ID="txtCreditQuery" AutoCompleteType="Disabled" runat="server" TextMode="MultiLine" Width="250px"
                                                                                                                            CssClass="txt" ToolTip="CreditQuery"></asp:TextBox>
                                                                                                                    </td>
                                                                                                                </tr>
                                                                                                            </tbody>
                                                                                                        </table>
                                                                                                    </div>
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
                                                                        </div>
                                                                        <div id="divButtonGLFinalPostingConfig" runat="server" style="position: absolute;
                                                                            left: 250px; top: 190px; width: 200px; height: 50px;">
                                                                            <table>
                                                                                <tbody>
                                                                                    <tr>
                                                                                        <td>
                                                                                            <asp:Button ID="btnNewFPC" runat="Server" Text="New" CssClass="bluebtn" BackColor="transparent"
                                                                                                OnClick="btnNewFPC_Click" BorderStyle="None" BorderColor="transparent"></asp:Button>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:Button ID="btnEditFPC" runat="Server" Text="Edit" CssClass="bluebtn" BackColor="transparent"
                                                                                                OnClick="btnEditFPC_Click" BorderStyle="None" BorderColor="transparent"></asp:Button>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:Button ID="btnSaveFPC" runat="Server" Text="Save" CssClass="bluebtn" BackColor="transparent"
                                                                                                OnClick="btnSaveFPC_Click" BorderStyle="None" BorderColor="transparent"></asp:Button>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:Button ID="btnDeleteFPC" runat="Server" Text="Delete" CssClass="bluebtn" OnClick="btnDeleteFPC_Click"
                                                                                                BackColor="transparent" BorderStyle="None" BorderColor="transparent"></asp:Button>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:Button ID="btnCancelFPC" runat="server" Text="Cancel" CssClass="redbtn" OnClick="btnCancelFPC_Click"
                                                                                                BackColor="transparent" BorderStyle="None" BorderColor="transparent"></asp:Button>
                                                                                        </td>
                                                                                    </tr>
                                                                                </tbody>
                                                                            </table>
                                                                        </div>
                                                                        <div id="div6" runat="server" style="position: absolute; left: 190px; top: 220px;
                                                                            width: 250px; height: 40px; text-align: left;">
                                                                            <asp:GridView ID="grvGLPostingNameConfig" runat="server" Width="630px" AutoGenerateColumns="False"
                                                                                GridLines="Vertical" CellPadding="4" CssClass="mGrid" OnSelectedIndexChanged="grvGLPostingNameConfig_SelectedIndexChanged">
                                                                                <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                                <Columns>
                                                                                    <asp:BoundField DataField="GLFINAL_FIN_ID" SortExpression="GLFINAL_FIN_ID" HeaderText="FIN_ID">
                                                                                    </asp:BoundField>
                                                                                    <asp:BoundField ReadOnly="true" DataField="GLFINAL_POSTINGID" SortExpression="GLFINAL_POSTINGID"
                                                                                        HeaderText="POSTINGNAME"></asp:BoundField>
                                                                                    <asp:BoundField ReadOnly="true" DataField="GLFINAL_POSTINGTO" SortExpression="GLFINAL_POSTINGTO"
                                                                                        HeaderText="POSTINGTO"></asp:BoundField>
                                                                                    <asp:BoundField ReadOnly="true" DataField="GLFINAL_DEBITQUERY" SortExpression="GLFINAL_DEBITQUERY"
                                                                                        HeaderText="DEBITQUERY"></asp:BoundField>
                                                                                    <asp:BoundField ReadOnly="true" DataField="GLFINAL_CREDITQUERY" SortExpression="GLFINAL_CREDITQUERY"
                                                                                        HeaderText="CREDITQUERY"></asp:BoundField>
                                                                                    <asp:CommandField ShowSelectButton="true" ItemStyle-ForeColor="black" ItemStyle-HorizontalAlign="Center"
                                                                                        ItemStyle-VerticalAlign="Middle" HeaderText="Select For Edit/Delete"></asp:CommandField>
                                                                                </Columns>
                                                                                <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="True" />
                                                                                <FooterStyle CssClass="gridFooterRowStyle" Wrap="True" />
                                                                                <HeaderStyle CssClass="gridHeaderRowStyle" Wrap="True" />
                                                                                <PagerStyle BackColor="#6B696B" ForeColor="White" HorizontalAlign="Center"></PagerStyle>
                                                                                <RowStyle CssClass="td" Wrap="True" />
                                                                                <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                                                            </asp:GridView>
                                                                        </div>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </asp:Panel>
                                        </ContentTemplate>
                                    </ajaxToolkit:TabPanel>
                                    
                                    <ajaxToolkit:TabPanel ID="AjaxTabPanelGLFinalSettConfig" runat="server">
                                        <HeaderTemplate>
                                            GL Final Settlement Config
                                        </HeaderTemplate>
                                        <ContentTemplate>
                                            <asp:Panel ID="pnlGLFinalSettConfig" Height="470px" Width="900px" runat="server">
                                                <table align="center" style="width: 100%; height: 100%;" border="0">
                                                    <tr style="width: 100%; height: 50%;">
                                                        <td style="width: 50%; height: 50%;" valign="middle">
                                                            <table cellpadding="0" cellspacing="0" bgcolor="#FFFFFF" border="0">
                                                                <tr>
                                                                    <td height="100%" background="Images/cureve_06.jpg" valign="top">
                                                                        <img src="Images/cureve_06.jpg" width="10" height="1" alt="">
                                                                    </td>
                                                                    <td align="center" valign="middle">
                                                                        <div style="position: absolute; left: 320px; top: 45px; height: 100px; width: 360px;
                                                                            text-align: left;">
                                                                            <table width="100%" border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
                                                                                <tr>
                                                                                    <td>
                                                                                        <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                                                    </td>
                                                                                    <td width="100%" background="Images/cureve_03.jpg" align="left">
                                                                                        <div class="subTitle">
                                                                                            GL Final Settlement Configuration</div>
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
                                                                                            <tr>
                                                                                                <td>
                                                                                                    <div style="position: relative;" id="Div3" runat="server" align="left">
                                                                                                        <table>
                                                                                                            <tbody>
                                                                                                                <tr>
                                                                                                                    <td>
                                                                                                                        <asp:Label ID="lblGLDebitFinalSettle" runat="server" Text="GL Debit Account" Width="105px"
                                                                                                                            CssClass="lbl" ForeColor="Black"></asp:Label>
                                                                                                                    </td>
                                                                                                                    <td>
                                                                                                                        <asp:DropDownList ID="ddlGLDebitFinalSettle" runat="server" Width="180px" CssClass="ddl"
                                                                                                                            ToolTip="Financial Name" AutoPostBack="true" OnSelectedIndexChanged="ddlGLDebitFinalSettle_SelectedIndexChanged">
                                                                                                                        </asp:DropDownList>
                                                                                                                    </td>
                                                                                                                    <td>
                                                                                                                        <asp:Label ID="lblGLCreditFinalSettle" runat="server" ToolTip="Posting ID" Width="105px"
                                                                                                                            Text="GL Credit Account" CssClass="lbl"></asp:Label>
                                                                                                                    </td>
                                                                                                                    <td>
                                                                                                                        <asp:DropDownList ID="ddlGLCreditFinalSettle" runat="server" Width="180px" CssClass="ddl"
                                                                                                                            ToolTip="Financial Name" AutoPostBack="true" OnSelectedIndexChanged="ddlGLCreditFinalSettle_SelectedIndexChanged">
                                                                                                                        </asp:DropDownList>
                                                                                                                    </td>
                                                                                                                    <td>
                                                                                                                        <asp:Label ID="lblFinalSettleRemarks"  runat="server" Text="Remarks" CssClass="lbl" />
                                                                                                                    </td>
                                                                                                                    <td>
                                                                                                                        <asp:TextBox ID="txtFinalSettleRemarks" AutoCompleteType="Disabled" runat="server" TextMode="MultiLine" Width="220px"
                                                                                                                            CssClass="txt" ToolTip="CreditDebitQuery"></asp:TextBox>
                                                                                                                    </td>
                                                                                                                </tr>
                                                                                                            </tbody>
                                                                                                        </table>
                                                                                                    </div>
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
                                                                        </div>
                                                                        <div id="div7" runat="server" style="position: absolute;
                                                                            left: 250px; top: 190px; width: 200px; height: 50px;">
                                                                            <table>
                                                                                <tbody>
                                                                                    <tr>
                                                                                        <td>
                                                                                            <asp:Button ID="btnNewFSPC" runat="Server" Text="New" CssClass="bluebtn" OnClick="btnNewFSPC_Click"
                                                                                                BackColor="transparent" BorderStyle="None" BorderColor="transparent"></asp:Button>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:Button ID="btnEditFSPC" runat="Server" Text="Edit" CssClass="bluebtn" OnClick="btnEditFSPC_Click"
                                                                                                BackColor="transparent" BorderStyle="None" BorderColor="transparent"></asp:Button>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:Button ID="btnSaveFSPC" runat="Server" Text="Save" CssClass="bluebtn" OnClick="btnSaveFSPC_Click"
                                                                                                BackColor="transparent" BorderStyle="None" BorderColor="transparent"></asp:Button>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:Button ID="btnDeleteFSPC" runat="Server" Text="Delete" OnClick="btnDeleteFSPC_Click"
                                                                                                CssClass="bluebtn" BackColor="transparent" BorderStyle="None" BorderColor="transparent">
                                                                                            </asp:Button>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:Button ID="btnCancelFSPC" runat="server" Text="Cancel" OnClick="btnCancelFSPC_Click"
                                                                                                CssClass="redbtn" BackColor="transparent" BorderStyle="None" BorderColor="transparent">
                                                                                            </asp:Button>
                                                                                        </td>
                                                                                    </tr>
                                                                                </tbody>
                                                                            </table>
                                                                        </div>
                                                                        <div id="divGLGridFinalSettConfig" runat="server" style="position: absolute; left: 190px; top: 220px;
                                                                            width: 250px; height: 40px; text-align: left;">
                                                                            <asp:GridView ID="grvFinalSettlementPostingConfig" runat="server" Width="630px" AutoGenerateColumns="False"
                                                                                GridLines="Vertical" CellPadding="4" CssClass="mGrid" OnSelectedIndexChanged="grvFinalSettlementPostingConfig_SelectedIndexChanged">
                                                                                <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                                <Columns>
                                                                                    <asp:BoundField DataField="GLFINALSETT_DEBITACCOUNT" SortExpression="GLFINALSETT_DEBITACCOUNT"
                                                                                        HeaderText="GLDEBITACC"></asp:BoundField>
                                                                                    <asp:BoundField DataField="GLFINALSETT_CREDITACCOUNT" SortExpression="GLFINALSETT_CREDITACCOUNT"
                                                                                        HeaderText="GLCREDITACC"></asp:BoundField>
                                                                                    <asp:BoundField DataField="GLFINALSETT_REMARKS" SortExpression="GLFINALSETT_REMARKS"
                                                                                        HeaderText="REMARKS"></asp:BoundField>
                                                                                    <asp:CommandField ShowSelectButton="true" ItemStyle-ForeColor="black" ItemStyle-HorizontalAlign="Center"
                                                                                        ItemStyle-VerticalAlign="Middle" HeaderText="Select For Edit/Delete"></asp:CommandField>
                                                                                </Columns>
                                                                                <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="True" />
                                                                                <FooterStyle CssClass="gridFooterRowStyle" Wrap="True" />
                                                                                <HeaderStyle CssClass="gridHeaderRowStyle" Wrap="True" />
                                                                                <PagerStyle BackColor="#6B696B" ForeColor="White" HorizontalAlign="Center"></PagerStyle>
                                                                                <RowStyle CssClass="td" Wrap="True" />
                                                                                <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                                                            </asp:GridView>
                                                                        </div>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </asp:Panel>
                                        </ContentTemplate>
                                    </ajaxToolkit:TabPanel>
                                </ajaxToolkit:TabContainer>
                            </div>
                        </td>
                    </tr>
                </table>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:HiddenField ID="hfUpdateId" runat="server" />
    <asp:HiddenField ID="SrcIsSuccess" runat="server" />
    <asp:HiddenField ID="DesIsSuccess" runat="server" />

</asp:Content>
