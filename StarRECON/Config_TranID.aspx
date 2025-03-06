<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="Config_TranID.aspx.cs" Inherits="StarRecon.Config_TranID" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" language="javascript">
        function pageLoad() {
            $("#<%= btnSave.ClientID %>").click(function () {
                var Msg = '';
                var Count = 1;
                if ($("#<%= ddlFinNames.ClientID %>").val() == 0) {
                    Msg = Msg + Count + '. Please select the Finantial Name' + '\n';
                    Count++;
                }
//                if ($("#<%= ddlEntityName.ClientID %>").val() == "0") {
//                    Msg = Msg + Count + '. Please select the Entity' + '\n';
//                    Count++;
                //                }
                if ($('#<%=cblTableFields.ClientID %>').prop('checked') == false {
                    Msg = Msg + Count + '. Select Atleast one table.' + '\n';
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
            <center>
<%--               <table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">
                <tr align="center">
                    <td align="center">
                        <asp:Label ID="lblTranIdVal" runat="server" Text=""  CssClass="lblAlert" ForeColor="Green"></asp:Label>
                    </td>
                </tr>
            </table>--%>
                <table width="40%" height="100%" border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
                    <tr>
                        <td>
                            <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                        </td>
                        <td width="100%" background="Images/cureve_03.jpg" align="left">
                            <div class="subTitle">
                                Transaction ID Details</div>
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
                            <table cellpadding="3" cellspacing="3" border="0" width="100%">
                                <tr>
                                    <td>
                                        <asp:Label ID="lblFinName" Text="Fin Name" runat="server" CssClass="lbl" Height="20px"
                                            Width="55px"></asp:Label>
                                    </td>
                                    <td align="left">
                                        <asp:DropDownList ID="ddlFinNames" runat="server" Width="169px" AutoPostBack="true"
                                            OnSelectedIndexChanged="ddlFinNames_SelectedIndexChanged" CssClass="ddl" ToolTip="Financial Name"
                                            TabIndex="1">
                                        </asp:DropDownList>
                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                            * </font>
                                    </td>
                                    <td>
                                        <asp:Label ID="lblEntityName" Text="Entity Name" runat="server" CssClass="lbl" Width="71px"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="ddlEntityName" CssClass="ddl" runat="server" ToolTip="Entity Name"
                                            TabIndex="2" Width="153px" AutoPostBack="True" OnSelectedIndexChanged="ddlEntityName_SelectedIndexChanged">
                                        </asp:DropDownList>
                                        <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                            * </font>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="4">
                                        <fieldset style="width: 900px">
                                            <legend><span style="font-size: 11px; color: #2F90AF; font-family: Verdana" id="spanTablename"
                                                runat="server"><b>Table Name:</b></span></legend>
                                            <table cellpadding="0" cellspacing="0" border="0">
                                                <tr>
                                                    <td align="center">
                                                        <div style="overflow: auto; width: 900px; min-height: 70px; height: 200px">
                                                            <asp:CheckBoxList ID="cblTableFields" runat="server" CssClass="cbl" RepeatColumns="6"
                                                                TabIndex="3" RepeatDirection="Vertical" ToolTip="Table Fields">
                                                            </asp:CheckBoxList>
                                                        </div>
                                                    </td>
                                                </tr>
                                            </table>
                                        </fieldset>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="lblReason" Text="Reason" runat="server" CssClass="lbl" Height="20px"
                                            Width="55px"></asp:Label>
                                    </td>
                                    <td align="left">
                                        <asp:DropDownList ID="ddlReason" runat="server" Width="169px" CssClass="ddl" ToolTip="Reason"
                                            TabIndex="4">
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:Label ID="lblRemarks" Text="Remarks" runat="server" CssClass="lbl" Width="71px"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtRemarks" CssClass="txt" runat="server" TabIndex="5" Width="153px">
                                        </asp:TextBox>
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
                    <tr>
                        <td colspan="3" align="center">
                            <asp:Button ID="btnNew" OnClick="btnNew_Click" runat="Server" Text="New" CssClass="bluebtn"
                                BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                            <asp:Button ID="btnEdit" OnClick="btnEdit_Click" runat="Server" Text="Edit" CssClass="bluebtn"
                                BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                            <asp:Button ID="btnSave" OnClick="btnSave_Click" runat="Server" Text="Save" TabIndex="6"
                                CssClass="bluebtn" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                            </asp:Button>
                            <asp:Button ID="btnDelete" OnClick="btnDelete_Click" runat="Server" Text="Delete"
                                CssClass="redbtnbig" BackColor="Transparent" BorderStyle="None"
                                BorderColor="Transparent" >
                            </asp:Button>
                            <asp:Button ID="btnCancel" OnClick="btnCancel_Click" runat="server" Text="Cancel"
                                CssClass="redbtnbig" BackColor="Transparent" BorderStyle="None" 
                                BorderColor="Transparent">
                            </asp:Button>
                        </td>
                    </tr>
                    <tr>
                        <td align="center" style="width: 90%;" colspan="4">
                            <div id="divTranIDGrid" runat="server" style="overflow: auto; height: 160px; width: 950px;
                                position: relative;">
                                <asp:GridView ID="grvTranID" runat="server" Width="300px" AutoGenerateColumns="False"
                                    OnRowDataBound="grvTranID_RowDataBound" GridLines="Vertical" CellPadding="4"
                                    CssClass="mGrid" EmptyDataText="No Records Found" OnSelectedIndexChanged="grvTranID_SelectedIndexChanged">
                                    <Columns>
                                           <asp:BoundField DataField="SNo" SortExpression="SNo" Visible="true" HeaderText="ID">
                                        </asp:BoundField>
                                        <asp:BoundField DataField="FIN_ID" SortExpression="FIN_ID" Visible="false" HeaderText="ID">
                                        </asp:BoundField>
                                        <asp:BoundField DataField="FIN_NAME" SortExpression="FIN_NAME" HeaderText="FINANCIAL">
                                        </asp:BoundField>
                                        <asp:BoundField DataField="ENTITY_ID" Visible="false" SortExpression="ENTITY_ID"
                                            HeaderText="ID"></asp:BoundField>
                                        <asp:BoundField DataField="ENTITY_DESC" SortExpression="ENTITY_DESC" HeaderText="ENTITY NAME">
                                        </asp:BoundField>
                                        <asp:BoundField DataField="TRAN_ID" SortExpression="TRAN_ID" HeaderText="TRAN ID">
                                        </asp:BoundField>
                                        <asp:BoundField DataField="STATUS" SortExpression="STATUS" HeaderText="STATUS">
                                            <ItemStyle Wrap="true"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:BoundField DataField="MAKER_ID" SortExpression="MAKER_ID" HeaderText="MAKER USER">
                                            <ItemStyle Wrap="true"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:BoundField DataField="CHECKER_ID" SortExpression="CHECKER_ID" HeaderText="CHECKER USER">
                                            <ItemStyle Wrap="true"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:BoundField DataField="CREATED_DATE" SortExpression="CREATED_DATE" HeaderText="CREATED DATE">
                                            <ItemStyle Wrap="true"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:BoundField DataField="AUTHORIZE_DATE" SortExpression="AUTHORIZE_DATE" HeaderText="AUTORIZE DATE">
                                            <ItemStyle Wrap="true"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:BoundField DataField="REASON_CODE" SortExpression="REASON_CODE" HeaderText="REJECT REASON">
                                            <ItemStyle Wrap="true"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:BoundField DataField="REMARKS" SortExpression="REMARKS" HeaderText="REMARKS">
                                            <ItemStyle Wrap="true"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:BoundField DataField="DELETE_STATUS" SortExpression="DELETE_STATUS" HeaderText="DELETE STATUS">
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
                </table>                
            </center>
               <div id="Div1" runat="server" style="position: absolute; top: 112px; left: 300px;
                width: 1000px; height: 40px;" align="center">
                <center>
                <table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">
                <tr align="center">
                    <td align="center">
                        <asp:Label ID="lblTranIdVal" runat="server" Text=""  CssClass="lblAlert" ForeColor="Green"></asp:Label>
                    </td>
                </tr>
            </table>
            </center>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
