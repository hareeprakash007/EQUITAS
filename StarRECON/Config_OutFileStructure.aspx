<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="Config_OutFileStructure.aspx.cs" Inherits="StarRecon.OutFileStructConfig" %>

<%@ Register Src="~/UserControls/ReconSearch/ReconSearch.ascx" TagName="Recon_Search"
    TagPrefix="rs1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript" language="javascript">
        function pageLoad() {
            $("#<%= txtRecordLen.ClientID %>").keypress(function (event) {
                return isNumeric("#<%= txtRecordLen.ClientID %>", event);
            });
        }
        function Validate() {
            var Msg = '';
            var Count = 1;
            if ($("#<%= ddlOutFileType.ClientID %>").val() == "0") {
                Msg = Msg + Count + '. Please select the OutFile Type' + '\n';
                Count++;
            }
            if ($("#<%= ddlRecordLenType.ClientID %>").val() == "--Select--") {
                Msg = Msg + Count + '. Please select the Record LenType' + '\n';
                Count++;
            }
            if ($("#<%= ddlRecordDesc.ClientID %>").val() == "S") {
                Msg = Msg + Count + '. Please select the Record Desc' + '\n';
                Count++;
            }
            if ($("#<%= txtRecordLen.ClientID %>").val() == "") {
            Msg = Msg + Count + '. Enter txt Record Length.' + '\n';
            Count++;
            }
//            if ($("#<%= txtFieldCharExtract.ClientID %>").val() == "") {
//            Msg = Msg + Count + '. Enter txt Field Separator.' + '\n';
//            Count++;
//            }
            if (Msg != '') {
                alert(Msg);
                return false;
            }
            else
                return true;
        }

        function disableautocompletion(id) {
            var catchControl = document.getElementById(id);
            catchControl.setAttribute("autocomplete", "off");
        }
        
    </script>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table class="ContainerWrapper" style="height: 100%;" border="0px solid #000001;"
                cellpadding="2" cellspacing="0">
                <tr class="ContainerHeader">
                    <td align="center">
                        Output File Structure Configuration
                    </td>
                </tr>
                <tr>
                    <td class="ContainerMargin">
                        <table class="Container" cellpadding="0" cellspacing="6" width="100%" border="0">
                            <tr>
                                <td align="center">
                                    <table width="75%" border="0" height="130px" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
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
                                                <table cellpadding="2" cellspacing="3" border="0">
                                                    <tbody>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblOutFileType" runat="server" Text="OutFile Type" CssClass="lbl" />
                                                            </td>
                                                            <td>
                                                                <asp:DropDownList ID="ddlOutFileType" runat="server" CssClass="ddl" TabIndex="3"
                                                                    ToolTip="File Type" AutoPostBack="True" OnSelectedIndexChanged="ddlOutFileType_SelectedIndexChanged">
                                                                </asp:DropDownList>
                                                            </td>
                                                            <td>
                                                                <asp:Label ID="lblRecordDesc" runat="server" Width="90px" Text="Record Desc" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:DropDownList ID="ddlRecordDesc" runat="server" CssClass="ddl" TabIndex="5" ToolTip="Record Description">
                                                                    <asp:ListItem Text="--Select--" Value="S"></asp:ListItem>
                                                                    <asp:ListItem Text="Header" Value="H"></asp:ListItem>
                                                                    <asp:ListItem Text="Detail" Value="D"></asp:ListItem>
                                                                    <asp:ListItem Text="Footer" Value="F"></asp:ListItem>
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblRecordLenType" runat="server" Text="Record Length Type" CssClass="lbl" />
                                                            </td>
                                                            <td>
                                                                <asp:DropDownList ID="ddlRecordLenType" AutoPostBack="true" runat="server" CssClass="ddl"
                                                                    TabIndex="7" ToolTip="Record Length Type" OnSelectedIndexChanged="ddlRecordLenType_SelectedIndexChanged">
                                                                    <asp:ListItem>--Select--</asp:ListItem>
                                                                    <asp:ListItem Text="Fixed" Value="F"></asp:ListItem>
                                                                    <asp:ListItem Text="Variance" Value="V"></asp:ListItem>
                                                                </asp:DropDownList>
                                                            </td>
                                                            <td>
                                                                <asp:Label ID="lblFieldCharExtract" runat="server" Text="Field Seperator" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtFieldCharExtract" runat="server" CssClass="txt" MaxLength="2"
                                                                    AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);" TabIndex="8"
                                                                    ToolTip="Extract Field Seprator Character"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblRecordLen" runat="server" Width="90px" Text="Record Length" CssClass="lbl" />
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtRecordLen" runat="server" CssClass="txt" MaxLength="3" TabIndex="6"
                                                                    AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);" ToolTip="Record Length"></asp:TextBox>
                                                            </td>
                                                            <td>
                                                                <asp:Label ID="lblUploadTblName" runat="server" Text="Map Table Name" CssClass="lbl" />
                                                            </td>
                                                            <td align="center" style="border: 0px solid red;">
                                                                <table cellpadding="0" cellspacing="0" border="0" width="100%">
                                                                    <tr>
                                                                        <td>
                                                                            <div style="position: relative; z-index: 10; left: -10px; top:-10px; height: 0px; width: 120px;
                                                                                border: 0px solid red;">
                                                                                <rs1:Recon_Search ID="RS_txtTableName" runat="server" MaxCharacter="50" height="1" Width="140"
                                                                                     />
                                                                            </div>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblReason" runat="server" Width="90px" Text="Reason" CssClass="lbl" />
                                                            </td>
                                                            <td>
                                                                <asp:DropDownList ID="ddlReason" runat="server" CssClass="ddl"
                                                                    Width="156px">
                                                                </asp:DropDownList>
                                                            </td>
                                                            <td>
                                                                <asp:Label ID="lblRemarks" runat="server" Text="Remarks" CssClass="lbl" />
                                                            </td>
                                                            <td>
                                                                  <asp:TextBox ID="txtRemarks" runat="server" Style="text-transform: uppercase;" autocomplete="off"
                                                                    CssClass="txt" ToolTip="Remarks" onkeypress="return isAlphabetic(this,event);"
                                                                    MaxLength="300" TextMode="MultiLine" Height="20px"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                        <td>
                                                                <asp:Label ID="lblFinID" runat="server" Text="Financial ID" Width="70px" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtFinID" runat="server" Width="150px" CssClass="txt" ReadOnly="true"
                                                                    ToolTip="Financial ID"></asp:TextBox>
                                                                    <asp:HiddenField ID="HReason" runat="server"/>
                                                                    <asp:HiddenField ID="HRemarks" runat="server"/>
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
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td align="center">
                                    <table width="40%" border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
                                        <tr>
                                            <td colspan="3" align="center">
                                                <asp:Button ID="btnNew" runat="Server" Text="New" CssClass="bluebtn" BackColor="Transparent"
                                                    BorderStyle="None" BorderColor="Transparent" OnClick="btnNew_Click"></asp:Button>
                                                <asp:Button ID="btnEdit" runat="Server" Text="Edit" CssClass="bluebtn" BackColor="Transparent"
                                                    BorderStyle="None" BorderColor="Transparent" OnClick="btnEdit_Click"></asp:Button>
                                                <asp:Button ID="btnInsert" OnClick="btnInsert_Click" runat="Server" Text="Insert"
                                                    CssClass="bluebtn" BackColor="Transparent" ToolTip="Insert" BorderColor="Transparent"
                                                    OnClientClick="return Validate()" BorderStyle="None"></asp:Button>
                                                <asp:Button ID="btnSave" OnClick="btnSave_Click" runat="Server" Text="Save" CssClass="bluebtn"
                                                    BackColor="Transparent" ToolTip="Save" BorderColor="Transparent" BorderStyle="None"
                                                    Visible="False"></asp:Button>
                                                <asp:Button ID="btnDelete" OnClick="btnDelete_Click" runat="Server" Text="Delete"
                                                    CssClass="redbtnbig" BackColor="Transparent" ToolTip="Delete" BorderColor="Transparent"
                                                    BorderStyle="None" Visible="False"></asp:Button>
                                                <asp:Button ID="btnCancel" OnClick="btnCancel_Click" runat="server" Text="Cancel"
                                                    CssClass="redbtnbig" BackColor="Transparent" ToolTip="Cancel" BorderColor="Transparent"
                                                    BorderStyle="None"></asp:Button>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                </td>
                            </tr>
                            <tr>
                                <td align="center">
                                    <div id="BinFileStructure" style="overflow: auto; position: relative; width: 840px;
                                        height: 120px; text-align: left;">
                                        <asp:GridView ID="grvFileStruct" runat="server" CssClass="mGrid" GridLines="Vertical"
                                            CellPadding="5" AutoGenerateColumns="False" OnRowDataBound="grvFileStruct_RowDataBound" 
                                            OnSelectedIndexChanged="grvFileStruct_SelectedIndexChanged">
                                            <Columns>
                                                <asp:BoundField DataField="FIN_ID" SortExpression="FIN_ID" HeaderText="Financial ID">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="FILEGEN_ID" HeaderText="File Id">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="RECORD_DESC" HeaderText="Record Desc">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="RECORD_LEN_TYPE" HeaderText="Record Length Type">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="RECORD_LEN" HeaderText="Record Length">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="TBL_MAP" HeaderText="Mapping Table">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="FIELD_SEPCHAR_EXTRACT" HeaderText="Field Separator">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="RECORD_ID" HeaderText="Record Id">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="SNO" SortExpression="SNO" HeaderText="SNO">
                                                <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="STATUS" SortExpression="STATUS" HeaderText="Status">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="MAKER_ID" SortExpression="MAKER_ID" HeaderText="Maker User">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="CHECKER_ID" SortExpression="CHECKER_ID"
                                                    HeaderText="Checker User">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="CREATED_DATE" SortExpression="CREATED_DATE" HeaderText="Created Date">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="AUTHORIZE_DATE" SortExpression="AUTHORIZE_DATE" HeaderText="Authorized Date">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                               <%-- <asp:CommandField ShowSelectButton="true" HeaderText="Select For Edit/Delete ">
                                                    <ItemStyle Wrap="true" ForeColor="black" HorizontalAlign="Center" VerticalAlign="Middle">
                                                    </ItemStyle>
                                                </asp:CommandField>--%>
                                                <asp:CommandField ShowSelectButton="true" ItemStyle-ForeColor="black" ItemStyle-HorizontalAlign="Center"
                                                    ItemStyle-VerticalAlign="Middle" HeaderText="Select For Edit/Delete"></asp:CommandField>
                                                <asp:BoundField ReadOnly="true" DataField="DELETE_STATUS" SortExpression="DELETE_STATUS"
                                            HeaderText="Delete Status"></asp:BoundField>
                                            </Columns>
                                            <HeaderStyle CssClass="gridHeaderRowStyle" Wrap="true" />
                                            <RowStyle CssClass="gridRowStyle" Wrap="true" />
                                            <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="true" />
                                            <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                            <RowStyle CssClass="td" Wrap="true" />
                                            <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" />
                                            <FooterStyle CssClass="gridFooterRowStyle" Wrap="true" />
                                            <PagerStyle BackColor="#ece1e1" ForeColor="White" HorizontalAlign="Center"></PagerStyle>
                                        </asp:GridView>
                                    </div>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                </td>
                                <td>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
            <div id="Div2" runat="server" style="position: absolute; top: 130px; left: 140px;
                width: 600px; height: 40px;" align="center">
                <table>
                    <tr>
                        <td align="center">
                            <asp:Label ID="lblOutfileStructVal" runat="server" Text="" CssClass="lbl" Height="30px"
                                Width="761px" Font-Bold="True" Font-Size="13pt"></asp:Label>
                        </td>
                    </tr>
                </table>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
