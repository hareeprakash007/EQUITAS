<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="Config_Region.aspx.cs" Inherits="StarRecon.Config_RegionConfiguration" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript" language="javascript">
        function pageLoad() {
            $("#<%= btnSave.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= txtregionname.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter the Region Name.' + '\n';
                    Count++;
                }
                if ($("#<%= txtregionacc.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter the Region Account.' + '\n';
                    Count++;
                }
                if ($("#<%= txtfeedbranch.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter the Feeder Branch.' + '\n';
                    Count++;
                }
                if ($("#<%= txtregiondesc.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter txt Region Description.' + '\n';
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
            <table class="ContainerWrapper" style="height: 100%;" border="0px solid #000001;"
                cellpadding="2" cellspacing="0">
                <tr class="ContainerHeader">
                    <td align="center">
                        Region Configuration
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
                                                            <td style="padding-left: 15px;">
                                                                <asp:Label ID="lblRegionName" runat="server" Text="Region Name" CssClass="lbl" />
                                                            </td>
                                                            <td style="padding-left: 10px;">
                                                                <asp:TextBox ID="txtregionname" AutoComplete="off" runat="server" CssClass="txt"
                                                                    ToolTip="Region Name"></asp:TextBox><font style="color: Red; font-weight: bold; font-size: 11px;
                                                                        font-family: Verdana;"> * </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 15px;">
                                                                <asp:Label ID="lblRegionAcc" runat="server" Text="Region Account" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td style="padding-left: 10px;">
                                                                <asp:TextBox ID="txtregionacc" AutoComplete="off" runat="server" CssClass="txt"
                                                                    ToolTip="Region Account" MaxLength="100"></asp:TextBox><font style="color: Red; font-weight: bold;
                                                                        font-size: 11px; font-family: Verdana;"> * </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 15px;">
                                                                <asp:Label ID="lblfeedbranch" runat="server" Text="Feed Branch" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td style="padding-left: 10px;">
                                                                <asp:TextBox ID="txtfeedbranch" AutoComplete="off" runat="server" CssClass="txt"
                                                                    ToolTip="Feed Branch" MaxLength="100"></asp:TextBox><font style="color: Red; font-weight: bold;
                                                                        font-size: 11px; font-family: Verdana;"> * </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 15px;">
                                                                <asp:Label ID="lblregiondesc" runat="server" Text="Region Desc" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td style="padding-left: 10px;">
                                                                <asp:TextBox ID="txtregiondesc" AutoComplete="off" runat="server" CssClass="txt"
                                                                    ToolTip="Region Desc" MaxLength="100"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr style="display: none">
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
                                                         <tr >
                                                            <td style="padding-left: 15px;">
                                                                <asp:Label ID="lblReason" runat="server" Text="Reason" Width="70px" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td style="padding-left: 10px;">
                                                                 <asp:DropDownList ID="ddlReason" runat="server" CssClass="ddl"
                                                                    Width="156px">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr >
                                                            <td style="padding-left: 15px;">
                                                                <asp:Label ID="lblRemarks" runat="server" Text="Remarks" Width="70px" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td style="padding-left: 10px;">
                                                                  <asp:TextBox ID="txtRemarks" runat="server" Style="text-transform: uppercase;" autocomplete="off"
                                                                    CssClass="txt" ToolTip="Remarks" onkeypress="return isAlphabetic(this,event);"
                                                                    MaxLength="300" TextMode="MultiLine" Height="20px"></asp:TextBox>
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
                                            <td colspan="3" align="center">
                                                <asp:Button ID="btnNew" runat="Server" Text="New" CssClass="bluebtn" BackColor="Transparent"
                                                    BorderStyle="None" BorderColor="Transparent" OnClick="btnNew_Click"></asp:Button>
                                                <asp:Button ID="btnEdit" runat="Server" Text="Edit" CssClass="bluebtn" BackColor="Transparent"
                                                    BorderStyle="None" BorderColor="Transparent" OnClick="btnEdit_Click"></asp:Button>
                                                <asp:Button ID="btnSave" runat="Server" Text="Save" CssClass="bluebtn" BackColor="Transparent"
                                                    BorderStyle="None" BorderColor="Transparent" OnClick="btnSave_Click"></asp:Button>
                                                <asp:Button ID="btnDelete" runat="Server" Text="Delete" CssClass="bluebtn" BackColor="Transparent"
                                                    BorderStyle="None" BorderColor="Transparent" OnClick="btnDelete_Click"></asp:Button>
                                                <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="redbtn" BackColor="Transparent"
                                                    BorderStyle="None" BorderColor="Transparent" OnClick="btnCancel_Click"></asp:Button>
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
                                    <div id="BinGrid" style="overflow: auto; left:55px;  position: relative; width: 720px; height: 190px;
                                        text-align: left;">
                                        <asp:GridView ID="grvRegionConfig" runat="server" Width="480px" CssClass="mGrid"
                                            OnSelectedIndexChanged="grvRegionConfig_SelectedIndexChanged" AutoGenerateColumns="False"
                                            CellPadding="4" GridLines="Vertical" OnRowDataBound="grvRegionConfig_RowDataBound">
                                            <Columns>
                                                <asp:BoundField DataField="FIN_NAME" SortExpression="FIN_NAME" HeaderText="FINANCIAL NAME">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="REGION_ID" SortExpression="REGION_ID" HeaderText="REGION ID">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="REGION_NAME" SortExpression="REGION_NAME" HeaderText="REGION NAME">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="REGION_ACCOUNT" SortExpression="REGION_ACCOUNT" HeaderText="REGION ACCOUNT">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="FEEDER_BRANCH" SortExpression="FEEDER_BRANCH" HeaderText="FEEDER BRANCH">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="REGION_DESC" SortExpression="REGION_DESC" HeaderText="REGION DESC">
                                                </asp:BoundField>
                                                <asp:BoundField ReadOnly="true" DataField="SNo" SortExpression="SNo" HeaderText="SNo">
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
                                                <asp:BoundField DataField="AUTHORIZE_DATE" SortExpression="AUTHORIZE_DATE" HeaderText="Authorized/Rejected Date">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="REASON_CODE" SortExpression="REASON_CODE" HeaderText="Reject Reason">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="REMARKS" SortExpression="REMARKS" HeaderText="Remarks">
                                                    <ItemStyle Wrap="true"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:CommandField ShowSelectButton="true" ItemStyle-ForeColor="black" ItemStyle-HorizontalAlign="Center"
                                                    ItemStyle-VerticalAlign="Middle" HeaderText="Select For Edit/Delete"></asp:CommandField>
                                            </Columns>
                                            <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                            <RowStyle CssClass="td" Wrap="true" />
                                            <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" />
                                            <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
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
            <div id="Div2" runat="server" style="position: absolute; top: 112px; left: 300px;
                width: 1000px; height: 40px;" align="center">
                <table>
                    <tr>
                        <td align="center">
                            <asp:Label ID="lblRegionVal" runat="server" Text="" CssClass="lbl" Height="30px"
                                Width="461px" Font-Bold="True" Font-Size="13pt"></asp:Label>
                        </td>
                    </tr>
                </table>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
