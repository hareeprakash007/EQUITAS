<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="Config_Exception.aspx.cs" Inherits="StarRecon.Config_Exception" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript" language="javascript">
        function pageLoad() {
            $("#<%= btnSave.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= ddlFinName.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please select Finantial' + '\n';
                    Count++;
                }
                if ($("#<%= ddlEntity.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please select Entity' + '\n';
                    Count++;
                }
                if ($("#<%= ddlExcFieldName.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please select Exception Field Name' + '\n';
                    Count++;
                }
                if ($("#<%= txtExcFieldValue.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter Exception Field Value.' + '\n';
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
                    Msg = Msg + Count + '. Please select Finantial' + '\n';
                    Count++;
                }
                if ($("#<%= ddlEntity.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please select Entity' + '\n';
                    Count++;
                }
                if ($("#<%= ddlExcFieldName.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Please select Exception Field Name' + '\n';
                    Count++;
                }
                if ($("#<%= txtExcFieldValue.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter Exception Field Value.' + '\n';
                    Count++;
                }
                if ($("#<%= ddlReason.ClientID %>").val() == "0") {
                    Msg = Msg + Count + '. Select reason code.' + '\n';
                    Count++;
                }
                if ($("#<%= txtRemarks.ClientID %>").val() == "") {
                    Msg = Msg + Count + '. Enter remarks.' + '\n';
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
                <tr>
                            <td>
                            <div id="divMsg" runat="server" style="position: absolute; top: 130px; left: 140px;
                width: 600px; height: 40px;" align="center">
                <table>
                    <tr>
                        <td align="center">
                            <asp:Label ID="lblMsg" Visible="false" runat="server" Text="test" CssClass="lbl" Height="30px"
                                Width="461px" Font-Bold="True" Font-Size="13pt" ForeColor="Green"></asp:Label>
                        </td>
                    </tr>
                </table>
            </div>
                            
                            </td>
                            </tr>
                <tr class="ContainerHeader">
                    <td align="center">
                        Exception Configuration
                    </td>
                </tr>
                <tr>
                    <td class="ContainerMargin">
                        <table class="Container" cellpadding="0" cellspacing="4" width="100%" border="0">
                            <tr>
                                <td align="center">
                                    <table width="44%" border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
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
                                                                <asp:Label ID="lblFinName" runat="server" Text="Financial Name" CssClass="lbl" />
                                                            </td>
                                                            <td style="padding-left: 10px;">
                                                                <asp:DropDownList ID="ddlFinName" runat="server" CssClass="ddl" ToolTip="Financial Name"
                                                                    AutoPostBack="true" OnSelectedIndexChanged="ddlFinName_SelectedIndexChanged">
                                                                </asp:DropDownList>
                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                    * </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 15px;">
                                                                <asp:Label ID="lblEntity" runat="server" Text="Entity Name" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td style="padding-left: 10px;">
                                                                <asp:DropDownList ID="ddlEntity" runat="server" CssClass="ddl" ToolTip="Entity Name" OnSelectedIndexChanged="ddlEntity_SelectedIndexChanged"
                                                                    AutoPostBack="true">
                                                                </asp:DropDownList>
                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                    * </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 15px;">
                                                                <asp:Label ID="lblExcFieldName" runat="server" Text="Exception Field Name" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td style="padding-left: 10px;">
                                                                <asp:DropDownList ID="ddlExcFieldName" runat="server" CssClass="ddl" ToolTip="Exception Field Name"
                                                                    AutoPostBack="true">
                                                                    
                                                                </asp:DropDownList>
                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                    * </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding-left: 15px;">
                                                                <asp:Label ID="lblExcFieldValue" runat="server" Text="Exception Field Value" CssClass="lbl"></asp:Label>
                                                            </td>
                                                            <td style="padding-left: 10px;">
                                                                <asp:TextBox ID="txtExcFieldValue" runat="server" AutoCompleteType="Disabled" onkeypress="return isNumeric(this,event);"  CssClass="txt" ToolTip="Exception Field Value"
                                                                    MaxLength="100"></asp:TextBox><font style="color: Red; font-weight: bold; font-size: 11px;
                                                                        font-family: Verdana;"> * </font>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                                    <td style="padding-left:15px;">
                                                                        <asp:Label ID="lblReason" runat="server" Text="Reason" Visible="false" CssClass="lbl"></asp:Label>
                                                                    </td>
                                                                    <td style="padding-left:10px;">
                                                                        <asp:DropDownList ID="ddlReason" runat="server" AutoPostBack="true" 
                                                                            AutoCompleteType="Disabled" Visible="false" 
                                                                            onfocus="disableautocompletion(this.id);" CssClass="ddl" ToolTip="Reason" 
                                                                            onselectedindexchanged="ddlReason_SelectedIndexChanged" ></asp:DropDownList>
                                                                    </td>
                                                                </tr>
                                                                 <tr>
                                                                    <td style="padding-left:15px;">
                                                                        <asp:Label ID="lblRemark" runat="server" Text="Remarks" Visible="false" CssClass="lbl"></asp:Label>
                                                                    </td>
                                                                    <td style="padding-left:10px;">
                                                                        <asp:TextBox ID="txtRemarks" runat="server" AutoCompleteType="Disabled" Visible="false" onfocus="disableautocompletion(this.id);"  CssClass="txt" ToolTip="Remarks" MaxLength="50"></asp:TextBox>
                                                                            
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
                                                <asp:Button ID="btnNew" OnClick="btnNew_Click" runat="Server" Text="New" CssClass="bluebtn"
                                                    BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                <asp:Button ID="btnEdit" OnClick="btnEdit_Click" runat="Server" Text="Edit" CssClass="bluebtn"
                                                    BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                <asp:Button ID="btnSave" OnClick="btnSave_Click" runat="Server" Text="Save" CssClass="bluebtn"
                                                    BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                <asp:Button ID="btnDelete" OnClick="btnDelete_Click" runat="Server" Text="Delete"
                                                    CssClass="redbtnbig" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                </asp:Button>
                                                <asp:Button ID="btnCancel" OnClick="btnCancel_Click" runat="server" Text="Cancel"
                                                    CssClass="redbtn" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                </asp:Button>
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
                                    <div id="BinGrid" style="overflow: auto; position: relative; width: 720px;
                                        height: 190px; text-align: left;">
                                        <asp:GridView ID="grvExceptionConfig" runat="server" Width="703px" CssClass="mGrid"
                                            OnSelectedIndexChanged="grvExceptionConfig_SelectedIndexChanged" AutoGenerateColumns="False"
                                            CellPadding="4" GridLines="Vertical" EmptyDataText="No Records Found" OnRowDataBound="grvExceptionConfig_RowDataBound">
                                            <Columns>
                                            
                                                <asp:BoundField DataField="FIN_NAME" SortExpression="FIN_NAME" HeaderText="FINANCIAL_NAME">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="ENTITY_NAME" SortExpression="ENTITYNAME" HeaderText="ENTITY_NAME">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="EXCEPTION_FIELD_NAME" SortExpression="EXCEPTION_FIELD_NAME"
                                                    HeaderText="EXCEPTION_FIELD_NAME"></asp:BoundField>
                                                <asp:BoundField DataField="EXCEPTION_FIELD_VALUE" SortExpression="EXCEPTION_FIELD_VALUE"
                                                    HeaderText="EXCEPTION_FIELD_VALUE"></asp:BoundField>
                                               <asp:BoundField ReadOnly="true" DataField="STATUS" SortExpression="STATUS"
                                                        HeaderText="STATUS"></asp:BoundField>
                                               <asp:BoundField ReadOnly="true" DataField="MAKER_ID" SortExpression="MAKER_ID"
                                                        HeaderText="MAKERID"></asp:BoundField>
                                              <asp:BoundField ReadOnly="true" DataField="CHECKER_ID" SortExpression="CHECKER_ID"
                                                        HeaderText="CHECKERID"></asp:BoundField>
                                              <asp:BoundField ReadOnly="true" DataField="CREATED_DATE" SortExpression="CREATED_DATE"
                                                        HeaderText="CREATED DATE"></asp:BoundField>
                                              <asp:BoundField ReadOnly="true" DataField="AUTHORIZE_DATE" SortExpression="AUTHORIZE_DATE"
                                                        HeaderText="AUTHORIZE DATE"></asp:BoundField>
                                              <asp:BoundField ReadOnly="true" DataField="REASON_CODE" SortExpression="REASON_CODE"
                                                        HeaderText="REASON"></asp:BoundField>
                                              <asp:BoundField ReadOnly="true" DataField="REMARKS" SortExpression="REMARKS"
                                                        HeaderText="REMARK"></asp:BoundField>
                                              <asp:CommandField ShowSelectButton="true" ItemStyle-ForeColor="black" ItemStyle-HorizontalAlign="Center"
                                                        ItemStyle-VerticalAlign="Middle" HeaderText="Select For Edit/Delete"></asp:CommandField>
                                            </Columns>
                                            <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                            <RowStyle CssClass="td" Wrap="true" />
                                            <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                            <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" />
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
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
