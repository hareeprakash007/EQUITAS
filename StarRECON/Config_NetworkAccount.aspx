<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="Config_NetworkAccount.aspx.cs" Inherits="StarRecon.Config_NetworkAccount" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
<script type="text/javascript" language="javascript">
    function pageLoad() {
       
        $("#<%= btnSave.ClientID %>").click(function () {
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
            if ($("#<%= txtGLName.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Enter the GL Name.' + '\n';
                Count++;
            }
            if ($("#<%= txtGLDescription.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Enter the GL Description.' + '\n';
                Count++;
            }
            if ($("#<%= txtGLAcctNo.ClientID %>").val() == "") {
                Msg = Msg + Count + '. Enter the GL Account No:.' + '\n';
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
            
            <div>
                
                        <center>
                            <div style="overflow: auto; width: 970px; position: relative; top: 0px; height: 550px;"
                                align="center" id="divContent">
                                
                                    <div id="tblUpload" style="position: relative; top: 10px; width: 390px;
                                        text-align: left;" align="center">
                                        <table width="95%" border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
                                            <tr>
                                                <td>
                                                    <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                </td>
                                                <td width="100%" background="Images/cureve_03.jpg" align="left">
                                                    <div class="subTitle">
                                                        GL Master</div>
                                                </td>
                                                <td>
                                                    <img src="Images/cureve_05.jpg" width="14" height="25" alt="">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="100%" background="Images/cureve_06.jpg"" " valign="top">
                                                    <img src="Images/cureve_06.jpg" width="10" height="1" alt="">
                                                </td>
                                                <td align="center" valign="middle">
                                                    <div style="position: relative; margin-right: 0px;" id="Div2" runat="server" align="left">
                                                        <table width="100%">
                                                            <tbody>
                                                                <tr>
                                                                    <td style="width: 40%">
                                                                        <asp:Label ID="lblFinName" runat="server" ToolTip="Fin Name" Text="FIN NAME" CssClass="lbl"></asp:Label>
                                                                    </td>
                                                                   <%-- <td style="width: 60%">
                                                                        <asp:DropDownList ID="ddlFinName" runat="server" Width="156" Enabled="false" ToolTip="Fin Name"
                                                                            CssClass="ddl" AutoPostBack="true" OnSelectedIndexChanged="ddlFinName_SelectedIndexChanged">
                                                                        </asp:DropDownList>
                                                                    </td>--%>
                                                                    <td style="width: 40%;">
                                                                <asp:DropDownList ID="ddlFinName" OnSelectedIndexChanged="ddlFinName_SelectedIndexChanged"
                                                                    runat="server" CssClass="ddl" ToolTip="Financial Name" AutoPostBack="True">
                                                                </asp:DropDownList>
                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                    * </font>
                                                            </td>
                                                                </tr>
                                                                <%--<tr>
                                                    <td>
                                                        <asp:Label ID="lblEntityName" runat="server" ToolTip="Entity Name" Text="Entity Name" CssClass="lbl"></asp:Label>
                                                    </td>
                                                    <td>
                                                        <asp:DropDownList ID="ddlEntityName" runat="server" Width="156" Enabled="false" ToolTip="Entity Name"
                                                            CssClass="ddl" AutoPostBack="true">
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>--%>
                                                                <tr>
                                                                    <td style="width: 40%">
                                                                        <asp:Label ID="lblGLName" runat="server" ToolTip="GL Name" Text="GL NAME" CssClass="lbl"></asp:Label>
                                                                    </td>
                                                                    <td style="width: 60%">
                                                                        <asp:TextBox ID="txtGLName" runat="server" MaxLength="25" CssClass="txt" ToolTip="GL Name"></asp:TextBox><font
                                                                            style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;"> *
                                                                        </font>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td style="width: 40%">
                                                                        <asp:Label ID="lblGLDescription" runat="server" ToolTip="GL Description" Text="GL DESCRIPTION"
                                                                            CssClass="lbl"></asp:Label>
                                                                    </td>
                                                                    <td style="width: 60%">
                                                                        <asp:TextBox ID="txtGLDescription" runat="server" MaxLength="50" CssClass="txt" ToolTip="GL Description"></asp:TextBox><font
                                                                            style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;"> *
                                                                        </font>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td style="width: 40%">
                                                                        <asp:Label ID="lblGLAccountNo" runat="server" ToolTip="GL ACCOUNT NO" Text="GL ACCOUNT NO"
                                                                            CssClass="lbl"></asp:Label>
                                                                    </td>
                                                                    <td style="width: 60%">
                                                                        <asp:TextBox ID="txtGLAcctNo" runat="server" MaxLength="50" CssClass="txt" ToolTip="GL ACCOUNT NO"></asp:TextBox><font
                                                                            style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;"> *
                                                                        </font>
                                                                    </td>
                                                                </tr>
                                                         <tr>
                                                          <td style="width: 40%">
                                                                        <asp:Label ID="lblEntityName" runat="server" ToolTip="ENTITY NAME" Text="ENTITY NAME"
                                                                            CssClass="lbl"></asp:Label>
                                                                    </td>
                                                            
                                                            
                                                            <td style="width: 40%;">
                                                                <asp:DropDownList ID="ddlEntityName" 
                                                                    runat="server" CssClass="ddl" ToolTip="Entity Name" AutoPostBack="True">
                                                                </asp:DropDownList>
                                                                <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                    * </font>
                                                               
                                                            </td>
                                                        </tr>
                                                                <%--<tr>--%>
                                                                    <%--<td style="width: 40%">
                                                                        <asp:Label ID="lblGLTblName" runat="server" ToolTip="GL MAP TABLE" Text="GL MAP TABLE"
                                                                            CssClass="lbl"></asp:Label>
                                                                    </td>--%>
                                                                    <%--<td style="width: 60%">
                                                                        <asp:DropDownList ID="ddlGLTblMap" runat="server" Width="163px" CssClass="ddl" ToolTip="GL Table Map"
                                                                            AutoPostBack="true"
                                                                            Height="16px">
                                                                        </asp:DropDownList>
                                                                    </td>--%>
                                                             <%--   </tr>--%>
                                                                <%--<tr>
                                                        <td>
                                                            <asp:Label ID="lblDesc" runat="server" ToolTip="Description" Text="Description" CssClass="lbl"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <asp:TextBox ID="txtDesc" runat="server" CssClass="txt" ToolTip="Description" TextMode="MultiLine" MaxLength="300"></asp:TextBox><font
                                                                style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;"> *
                                                            </font>
                                                        </td>
                                                    </tr>--%>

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
                                        </table>
                                    </div>
                                    <div id="divButtonOutputFileMaster" style="position: relative; 
                                        top: 20px; width: 220px; ">
                                        <center>
                                            <table>
                                                <tbody>
                                                    <tr>
                                                        <td>
                                                            <asp:Button ID="btnNew" runat="Server" Text="New" CssClass="bluebtn" BackColor="Transparent"
                                                                BorderStyle="None" BorderColor="Transparent" OnClick="btnNew_Click"></asp:Button>
                                                        </td>
                                                        <td>
                                                            <asp:Button ID="btnEdit" runat="Server" Text="Edit" CssClass="bluebtn" BackColor="Transparent"
                                                                BorderStyle="None" BorderColor="Transparent" OnClick="btnEdit_Click"></asp:Button>
                                                        </td>
                                                        <td>
                                                            <asp:Button ID="btnSave" runat="Server" Text="Save" CssClass="bluebtn" BackColor="Transparent"
                                                                BorderStyle="None" BorderColor="Transparent" OnClick="btnSave_Click"></asp:Button>
                                                        </td>
                                                        <td>
                                                            <asp:Button ID="btnDelete" runat="Server" Text="Delete" CssClass="bluebtn" BackColor="Transparent"
                                                                BorderStyle="None" BorderColor="Transparent" OnClick="btnDelete_Click"></asp:Button>
                                                        </td>
                                                        <td>
                                                            <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="redbtn" BackColor="Transparent"
                                                                BorderStyle="None" BorderColor="Transparent" OnClick="btnCancel_Click"></asp:Button>
                                                        </td>
                                                    </tr>
                                                </tbody>
                                            </table>
                                        </center>
                                    </div>
                                    <%--<div id="divUploadGrid" style="overflow: auto; position: relative;
                                        top: 40px; width: 780px; height: 180px; text-align: left;">
                                      
                                            <asp:GridView ID="grvGLMaster" runat="server" Width="600px" AutoGenerateColumns="False"
                                            GridLines="Vertical" CellPadding="5" CssClass="mGrid" 
                                            EmptyDataText="No Records Found">
                                            <Columns>--%>
                                             <div id="divUploadGrid" style="overflow: auto; position: relative; width: 840px; height: 150px; top: 40px;
                                        text-align: left;">
                                        <asp:GridView ID="grvGLMaster" runat="server" Width="600px" AutoGenerateColumns="False"
                                            GridLines="Vertical" CellPadding="5" CssClass="mGrid" OnSelectedIndexChanged="grvGLMaster_SelectedIndexChanged"
                                            EmptyDataText="No Records Found" OnRowDataBound="grvGLMaster_RowDataBound">
                                            <Columns>
                                                <asp:BoundField DataField="FIN_NAME" SortExpression="FIN_NAME" HeaderText="FIN_NAME">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="ENTITY_NAME" SortExpression="ENTITY_NAME" HeaderText="ENTITY NAME">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="GL_CODE" SortExpression="GL_CODE" HeaderText="GL CODE">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="GL_NAME" SortExpression="GL_NAME" HeaderText="GL NAME">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="GL_DESC" SortExpression="GL_DESC" HeaderText="GL DESC">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="GL_ACCOUNT_NO" SortExpression="GL_ACCOUNT_NO" HeaderText="GL ACCOUNT">
                                                </asp:BoundField>                                               
                                                <asp:BoundField DataField="STATUS" SortExpression="STATUS" HeaderText="Status">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="MAKER_ID" SortExpression="MAKER_ID" HeaderText="MakerID">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="CHECKER_ID" SortExpression="CHECKER_ID" HeaderText="CheckerID">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="CREATED_DATE" SortExpression="CREATED_DATE" HeaderText="CREATED DATE">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="AUTHORIZE_DATE" SortExpression="AUTHORIZE_DATE" HeaderText="AUTHORIZE DATE">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="REASON_CODE" SortExpression="REASON_CODE" HeaderText="REASON CODE">
                                                </asp:BoundField>
                                                <asp:BoundField DataField="REMARKS" SortExpression="REMARKS" HeaderText="REMARK">
                                                </asp:BoundField>                                                
                                                 <asp:CommandField ShowSelectButton="true" ItemStyle-ForeColor="black" ItemStyle-HorizontalAlign="Center"
                                                    ItemStyle-VerticalAlign="Middle" HeaderText="Select For Edit/Delete"></asp:CommandField>
                                                <asp:BoundField DataField="DELETE_STATUS" SortExpression="DELETE_STATUS"  HeaderText="Delete Status"></asp:BoundField>
                                            </Columns>
                                            <%--<HeaderStyle CssClass="gridHeaderRowStyle" Wrap="true" />
                                            <RowStyle CssClass="gridRowStyle" Wrap="true" />
                                            <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="true" />
                                            <AlternatingRowStyle CssClass="girdAlternatingRowStyle" Wrap="true" />
                                            <FooterStyle CssClass="gridFooterRowStyle" Wrap="true" />
                                            <PagerStyle BackColor="#6B696B" ForeColor="White" HorizontalAlign="Center"></PagerStyle>
                                        </asp:GridView>--%>
                                        <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                            <RowStyle CssClass="td" Wrap="true" />
                                            <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" />
                                            <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                        </asp:GridView>
                                    </div>
                                
                            </div>
                        </center>
                   <%-- </div>
                </center>--%>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
