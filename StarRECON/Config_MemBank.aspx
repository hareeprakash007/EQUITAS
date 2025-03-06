<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Config_MemBank.aspx.cs"
    Inherits="StarRecon.Config_MemBank" %>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" language="javascript">
        function pageLoad() {
            $("#<%= txtBIC.ClientID %>").attr('maxlength', '6');
            $("#<%= btnSaveMBC.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= txtBIC.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please Enter the Member Bank Code.' + '\n';
                    Count++;
                }
                if ($("#<%= txtBankName.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please Enter the Member Bank Name.' + '\n';
                    Count++;
                }
                if ($("#<%= txtAliasName.ClientID %>").val() == "") {
                    Msg = Msg + Count + '.Please Enter the Member Bank Alias Name.' + '\n';
                    Count++;
                }
                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                    return true;

            });

            $("#<%= txtBIC.ClientID %>").keypress(function (event) {
                return isNumeric("#<%= txtBIC.ClientID %>", event);
            });
            $("#<%= txtBankName.ClientID %>").keypress(function (event) {
                return isAlphabetic("#<%= txtBankName.ClientID %>", event);
            });
            $("#<%= txtAliasName.ClientID %>").keypress(function (event) {
                return isAlphabetic("#<%= txtAliasName.ClientID %>", event);
            });

            //Member BIN Configuration
            $("#<%= txtBinNum.ClientID %>").attr('maxlength', '6');
            $("#<%= btnSaveBIN.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= ddlBName.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please Select the Member Bank Name.' + '\n';
                    Count++;
                }
                if ($("#<%= txtBaIC.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please Enter the Member Bank Code.' + '\n';
                    Count++;
                }
                if ($("#<%= txtAlName.ClientID %>").val() == "") {
                    Msg = Msg + Count + '.Please Enter the Member Bank Alias Name.' + '\n';
                    Count++;
                }
                if ($("#<%= txtBinNum.ClientID %>").val() == "") {
                    Msg = Msg + Count + '.Please Enter the BIN number.' + '\n';
                    Count++;
                }
                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                    return true;
            });
            $("#<%= txtBinNum.ClientID %>").keypress(function (event) {
                return isNumeric("#<%= txtBinNum.ClientID %>", event);
            });

            //Member Map BIN Configuration
            $("#<%= txtMapNWBin.ClientID %>").attr('maxlength', '6');
            $("#<%= btnSaveMAP.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= ddlMapBName.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please Select the Member Bank Name.' + '\n';
                    Count++;
                }
                if ($("#<%= txtMapBICode.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Please Enter the Member Bank Code.' + '\n';
                    Count++;
                }
                if ($("#<%= ddlMapNWName.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '.Please select the Member Bank Network Name.' + '\n';
                    Count++;
                }
                if ($("#<%= txtMapNWBin.ClientID %>").val() == "") {
                    Msg = Msg + Count + '.Please Enter the BIN number.' + '\n';
                    Count++;
                }
                if (Msg != '') {
                    alert(Msg);
                    return false;
                }
                else
                    return true;
            });
            $("#<%= txtMapNWBin.ClientID %>").keypress(function (event) {
                return isNumeric("#<%= txtMapNWBin.ClientID %>", event);
            });
        }
        
    </script>
    <asp:UpdatePanel ID="UpdatePanelMBC" runat="server">
        <ContentTemplate>
            <center>
                <table style="height: 50%; width: 100%;" border="0">
                    <tr>
                        <td style="width: 100%;" align="center">
                            <ajaxToolkit:TabContainer ID="ajaxTabContainer" AutoPostBack="True" CssClass="fancy fancy-blue"
                                runat="server" OnActiveTabChanged="ajaxTabContainer_ActiveTabChanged">
                                <ajaxToolkit:TabPanel ID="AjaxTabMemberbankconfig" runat="server" TabIndex="0">
                                    <HeaderTemplate>
                                        Member Bank Configuration
                                    </HeaderTemplate>
                                    <ContentTemplate>
                                        <asp:Panel ID="PnlFileId" Height="440px" Width="600px" runat="server">
                                            <table cellpadding="0" cellspacing="0" border="0">
                                                <tr>
                                                    <td align="center">
                                                        <table width="50%" border="0" cellpadding="0" cellspacing="0" align="center" bgcolor="#FFFFFF">
                                                            <tr>
                                                                <td>
                                                                    <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                                </td>
                                                                <td width="100%" background="Images/cureve_03.jpg" align="left">
                                                                    <div class="subTitle">
                                                                        Member Bank Configuration</div>
                                                                </td>
                                                                <td>
                                                                    <img src="Images/cureve_05.jpg" width="14" height="25" alt="">
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td height="100%" background="Images/cureve_06.jpg" valign="top">
                                                                    <img src="Images/cureve_06.jpg" width="10" alt="">
                                                                </td>
                                                                <td align="center" valign="middle">
                                                                    <div style="position: relative;" id="Div1" runat="server" align="center">
                                                                        <table border="0" cellpadding="0" cellspacing="3">
                                                                            <tbody>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lblBIC" runat="server" ToolTip="Bank Code" Text="Bank Code" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtBIC" AutoCompleteType="Disabled" runat="server" CssClass="txt" ToolTip="Bank Code" MaxLength="6"></asp:TextBox>
                                                                                        <span class="Mandatory">*</span>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lblBankName" runat="server" ToolTip="Bank Name" Text="Name" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtBankName" AutoCompleteType="Disabled" runat="server" CssClass="txt" ToolTip="Bank Name" MaxLength="100"></asp:TextBox>
                                                                                        <span class="Mandatory">*</span>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lblAliasName" runat="server" ToolTip="Alias Name" Text="Alias Name"
                                                                                            CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtAliasName" AutoCompleteType="Disabled" runat="server" CssClass="txt" ToolTip="Alias Name" MaxLength="100"></asp:TextBox>
                                                                                        <span class="Mandatory">*</span>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lblDesc" runat="server" ToolTip="Description" Text="Description" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtDesc" AutoCompleteType="Disabled" runat="server" CssClass="txt" ToolTip="Description" TextMode="MultiLine"
                                                                                            MaxLength="300"></asp:TextBox> 
                                                                                    </td>
                                                                                </tr>
                                                                            </tbody>
                                                                        </table>
                                                                    </div>
                                                                </td>
                                                                <td background="Images/cureve_08.jpg">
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
                                                                    <asp:Button ID="btnNewMBC" OnClick="btnNew_Click" runat="server" Text="New" CssClass="bluebtn"
                                                                        BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                                    <asp:Button ID="btnEditMBC" OnClick="btnEdit_Click" runat="server" Text="Edit" CssClass="bluebtn"
                                                                        BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                                    <asp:Button ID="btnSaveMBC" OnClick="btnSave_Click" runat="server" Text="Save" CssClass="bluebtn"
                                                                        BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                                    <asp:Button ID="btnDeleteMBC" OnClick="btnDelete_Click" runat="server" Text="Delete"
                                                                        CssClass="bluebtn" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                                    </asp:Button>
                                                                    <asp:Button ID="btnCancelMBC" OnClick="btnCancel_Click" runat="server" Text="Cancel"
                                                                        CssClass="redbtn" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                                    </asp:Button>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="center">
                                                        <div id="divMBGrid" runat="server" style="overflow: auto; border: solid red 0px;
                                                            position: relative; width: 618px; height: 250px; text-align: left;" align="center">
                                                            <asp:GridView ID="grvMemBankConfig" runat="server" Width="600px" DataKeyNames="MEM_BANK_ID"
                                                                AutoGenerateColumns="False" GridLines="Vertical" CellPadding="2" CssClass="mGrid"
                                                                OnSelectedIndexChanged="grvMemBankConfig_SelectedIndexChanged">
                                                                <Columns>
                                                                    <asp:BoundField DataField="MEM_BANK_ID" SortExpression="MEM_BANK_ID" HeaderText="Bank ID">
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="MEM_BANK_NAME" SortExpression="MEM_BANK_NAME" HeaderText="Bank Name">
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="MEM_BANK_ALIAS" SortExpression="MEM_BANK_ALIAS" HeaderText="Alias Name">
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="MEM_BANK_DESC" SortExpression="MEM_BANK_DESC" HeaderText="Description">
                                                                    </asp:BoundField>
                                                                    <asp:CommandField ShowSelectButton="True" HeaderText="Select For Edit/Delete ">
                                                                        <ItemStyle Wrap="True" ForeColor="Black" HorizontalAlign="Center" VerticalAlign="Middle">
                                                                        </ItemStyle>
                                                                    </asp:CommandField>
                                                                </Columns>
                                                                <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                <RowStyle CssClass="td" Wrap="True" />
                                                                <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="True" />
                                                            </asp:GridView>
                                                        </div>
                                                    </td>
                                                </tr>
                                            </table>
                                        </asp:Panel>
                                    </ContentTemplate>
                                </ajaxToolkit:TabPanel>
                                <ajaxToolkit:TabPanel ID="AjaxTabPanelMemBIN" runat="server" TabIndex="1">
                                    <HeaderTemplate>
                                        Member BIN Configuration
                                    </HeaderTemplate>
                                    <ContentTemplate>
                                        <asp:Panel ID="PnlFileStructure" Height="440px" Style="position: relative;" Width="850px"
                                            runat="server">
                                            <table cellpadding="0" cellspacing="0" border="0">
                                                <tr>
                                                    <td align="center">
                                                        <table width="50%" border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
                                                            <tr>
                                                                <td>
                                                                    <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                                </td>
                                                                <td width="100%" background="Images/cureve_03.jpg" align="left">
                                                                    <div class="subTitle">
                                                                        Member BIN Configuration</div>
                                                                </td>
                                                                <td>
                                                                    <img src="Images/cureve_05.jpg" width="14" height="25" alt="">
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td height="100%" background="Images/cureve_06.jpg" valign="top">
                                                                    <img src="Images/cureve_06.jpg" width="10" alt="">
                                                                </td>
                                                                <td align="center" valign="middle">
                                                                    <div style="position: relative;" id="Div2" runat="server" align="center">
                                                                        <table border="0" cellpadding="0" cellspacing="3">
                                                                            <tbody>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lblBName" runat="server" ToolTip="Bank Name" Text="Bank Name" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlBName" runat="server" Width="156" ToolTip="Bank Name" AutoPostBack="true"
                                                                                            OnSelectedIndexChanged="ddlBName_SelectedIndexChanged" CssClass="ddl">
                                                                                        </asp:DropDownList>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lblBaIC" runat="server" ToolTip="Bank Code" Text="Bank Code" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtBaIC"  AutoCompleteType="Disabled" runat="server" CssClass="txt" ToolTip="Bank Code"></asp:TextBox>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lblAName" runat="server" ToolTip="Alias Name" Text="Alias Name" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtAlName" AutoCompleteType="Disabled" runat="server" CssClass="txt" ToolTip="Alias Name"></asp:TextBox>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lblBinNum" runat="server" ToolTip="Bin Number" Text="Bin Number" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtBinNum" AutoCompleteType="Disabled" runat="server" CssClass="txt" ToolTip="Bin Number"></asp:TextBox>
                                                                                        <span class="Mandatory"></span>
                                                                                        </font>
                                                                                    </td>
                                                                                </tr>
                                                                            </tbody>
                                                                        </table>
                                                                    </div>
                                                                </td>
                                                                <td background="Images/cureve_08.jpg">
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
                                                                    <asp:Button ID="btnNewBIN" OnClick="btnNew_Click" runat="Server" Text="New" CssClass="bluebtn"
                                                                        BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                                    <asp:Button ID="btnEditBIN" OnClick="btnEdit_Click" runat="Server" Text="Edit" CssClass="bluebtn"
                                                                        BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                                    <asp:Button ID="btnSaveBIN" OnClick="btnSave_Click" runat="Server" Text="Save" CssClass="bluebtn"
                                                                        BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                                    <asp:Button ID="btnDeleteBIN" OnClick="btnDelete_Click" runat="Server" Text="Delete"
                                                                        CssClass="bluebtn" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                                    </asp:Button>
                                                                    <asp:Button ID="btnCancelBIN" OnClick="btnCancel_Click" runat="server" Text="Cancel"
                                                                        CssClass="redbtn" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                                    </asp:Button>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <div id="divGridBinConfig" runat="server" style="overflow: auto; position: relative;
                                                            width: 620px; height: 180px; text-align: left;">
                                                            <asp:GridView ID="grvMemBinConfig" runat="server" Width="600px" DataKeyNames="MEM_BANK_ID"
                                                                AutoGenerateColumns="False" GridLines="Vertical" CellPadding="4" CssClass="mGrid"
                                                                OnSelectedIndexChanged="grvMemBinConfig_SelectedIndexChanged">
                                                                <Columns>
                                                                    <asp:BoundField DataField="MEM_BANK_ID" SortExpression="MEM_BANK_ID" HeaderText="BankID">
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="BANK_NAME" SortExpression="BANK_NAME" HeaderText="Bank Name">
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="MEM_BANK_ALIAS" SortExpression="MEM_BANK_ALIAS" HeaderText="Bank Alias Name">
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="BIN" SortExpression="BIN" HeaderText="BIN"></asp:BoundField>
                                                                    <asp:CommandField ShowSelectButton="true" HeaderText="Select For Edit/Delete ">
                                                                        <ItemStyle Wrap="true" ForeColor="black" HorizontalAlign="Center" VerticalAlign="Middle">
                                                                        </ItemStyle>
                                                                    </asp:CommandField>
                                                                </Columns>
                                                                <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                <RowStyle CssClass="td" Wrap="true" />
                                                                <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" />
                                                            </asp:GridView>
                                                        </div>
                                                    </td>
                                                </tr>
                                            </table>
                                        </asp:Panel>
                                    </ContentTemplate>
                                </ajaxToolkit:TabPanel>
                                <ajaxToolkit:TabPanel ID="AjaxTabPanelEntityBINBank" runat="server" TabIndex="2">
                                    <HeaderTemplate>
                                        Entity BIN-BANK Configuration
                                    </HeaderTemplate>
                                    <ContentTemplate>
                                        <asp:Panel ID="PnlFileField" Height="440px" runat="server">
                                            <table cellpadding="0" cellspacing="0" border="0">
                                                <tr>
                                                    <td align="center">
                                                        <table width="50%" border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
                                                            <tr>
                                                                <td>
                                                                    <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                                </td>
                                                                <td width="100%" background="Images/cureve_03.jpg" align="left">
                                                                    <div class="subTitle">
                                                                        Entity BIN-BANK Configuration</div>
                                                                </td>
                                                                <td>
                                                                    <img src="Images/cureve_05.jpg" width="14" height="25" alt="">
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td height="100%" background="Images/cureve_06.jpg" valign="top">
                                                                    <img src="Images/cureve_06.jpg" width="10" alt="">
                                                                </td>
                                                                <td align="center" valign="middle">
                                                                    <div style="position: relative;" id="Div4" runat="server" align="center">
                                                                        <table>
                                                                            <tbody>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lblMapBName" runat="server" ToolTip="Bank Name" Text="Bank Name" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlMapBName" Width="156" runat="server" ToolTip="Bank Name"
                                                                                            OnSelectedIndexChanged="ddlMapBName_SelectedIndexChanged" AutoPostBack="True"
                                                                                            CssClass="ddl">
                                                                                        </asp:DropDownList>
                                                                                        <span class="Mandatory"></span>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lblMapBICode" runat="server" ToolTip="Bank Code" Text="Bank Code"
                                                                                            CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtMapBICode" runat="server" CssClass="txt" ToolTip="Bank Code"
                                                                                            ReadOnly="true"></asp:TextBox>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lblMapNWName" runat="server" ToolTip="Network Name" Text="Network Name"
                                                                                            CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlMapNWName" Width="156" runat="server" ToolTip="Network Name"
                                                                                            OnSelectedIndexChanged="ddlMapNWName_SelectedIndexChanged" AutoPostBack="True"
                                                                                            CssClass="ddl">
                                                                                        </asp:DropDownList>
                                                                                        <span class="Mandatory"></span>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lblMapNWBin" runat="server" ToolTip="Bin Number" Text="Bin Number"
                                                                                            CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtMapNWBin" AutoCompleteType="Disabled" runat="server" CssClass="txt" ToolTip="Bin Number"
                                                                                            ReadOnly="true"></asp:TextBox>
                                                                                            <span class="Mandatory"></span>
                                                                                    </td>
                                                                                </tr>
                                                                            </tbody>
                                                                        </table>
                                                                    </div>
                                                                </td>
                                                                <td background="Images/cureve_08.jpg">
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
                                                                    <asp:Button ID="btnNewMAP" OnClick="btnNew_Click" runat="Server" Text="New" CssClass="bluebtn"
                                                                        BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                                    <asp:Button ID="btnEditMAP" OnClick="btnEdit_Click" runat="Server" Text="Edit" CssClass="bluebtn"
                                                                        BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                                    <asp:Button ID="btnSaveMAP" OnClick="btnSave_Click" runat="Server" Text="Save" CssClass="bluebtn"
                                                                        BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                                    <asp:Button ID="btnDeleteMAP" OnClick="btnDelete_Click" runat="Server" Text="Delete"
                                                                        CssClass="bluebtn" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                                    </asp:Button>
                                                                    <asp:Button ID="btnCancelMAP" OnClick="btnCancel_Click" runat="server" Text="Cancel"
                                                                        CssClass="redbtn" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                                    </asp:Button>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="center">
                                                        <div id="divGridMapping" runat="server" style="overflow: auto; position: relative;
                                                            left: 70px; width: 700px; height: 180px; text-align: left;">
                                                            <asp:GridView ID="grvMapBinConfig" runat="server" Width="600px" DataKeyNames="MEM_BANK_ID"
                                                                AutoGenerateColumns="False" GridLines="Vertical" CellPadding="4" CssClass="mGrid"
                                                                OnSelectedIndexChanged="grvMapBinConfig_SelectedIndexChanged">
                                                                <Columns>
                                                                    <asp:BoundField DataField="FIN_NAME" Visible="true" SortExpression="FIN_NAME" HeaderText="FINANCIAL">
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="ENTITY_NAME" SortExpression="ENTITY_NAME" HeaderText="ENTITY NAME">
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="NETWORK_BIN_ID" SortExpression="MEM_BANK_NAME" HeaderText="NETWORK BIN">
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="MEM_BANK_ID" SortExpression="MEM_BANK_ID" HeaderText="MEMBER BANK ID">
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="MEM_BANK_NAME" SortExpression="ENTITY_NAME" HeaderText="MEMBER BANK NAME">
                                                                    </asp:BoundField>
                                                                    <asp:CommandField ShowSelectButton="true" HeaderText="Select For Edit/Delete ">
                                                                        <ItemStyle Wrap="true" ForeColor="black" HorizontalAlign="Center" VerticalAlign="Middle">
                                                                        </ItemStyle>
                                                                    </asp:CommandField>
                                                                </Columns>
                                                                <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                <RowStyle CssClass="td" Wrap="true" />
                                                                <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" />
                                                            </asp:GridView>
                                                        </div>
                                                    </td>
                                                </tr>
                                            </table>
                                        </asp:Panel>
                                    </ContentTemplate>
                                </ajaxToolkit:TabPanel>
                            </ajaxToolkit:TabContainer>
                        </td>
                    </tr>
                </table>
            </center>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
