<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="ManageMenu.aspx.cs" Inherits="StarRecon.ManageMenu" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
 <script type="text/javascript" language="javascript">
     function pageLoad() {

     }

     function btnSave() {
         var Msg = '';
         var Count = 1;

         if ($("#<%= txtMenuName.ClientID %>").val() == "0") {
             Msg = Msg + Count + '. Please select the MenuName' + '\n';
             Count++;
         }
         if ($('#<%=txtMenuDescription.ClientID %>').val() == "") {
             Msg = Msg + Count + '. Please Enter the MenuDescription.' + '\n';
             Count++;
         }
         if ($('#<%=txtMenuURL.ClientID %>').val() == "") {
             Msg = Msg + Count + '. Please Enter the MenuURL.' + '\n';
             Count++;
         }

         if ($("#<%= txtMenuOrder.ClientID %>").val() == "") {
             Msg = Msg + Count + '. Please Enter the MenuOrder' + '\n';
             Count++;
         }

         if ($("#<%= ddlMenuPID.ClientID %>").val() == "0") {
             Msg = Msg + Count + '. Please select the MenuPID' + '\n';
             Count++;
         }
         if ($("#<%= rbtMenuStatus.ClientID %>").val() == "0") {
             Msg = Msg + Count + '. Please select the MenuStatus' + '\n';
             Count++;
         }


         if (Msg != '') {
             alert(Msg);
             /*$('#<%=lblMsg.ClientID%>').text(Msg).css('color', 'red');*/
             return false;
         }
         else
             return true;
     }
    </script>

<asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <contenttemplate>
            <table class="ContainerWrapper" style="height: 100%; width: 100%;" border="0px solid #000001;"
                cellpadding="2" cellspacing="0">

     <tr class="ContainerHeader">
                    <td align="center">
                      Manage Menu
                    </td>
                </tr>
   <tr>
                    <td class="ContainerMargin">
                        <table class="Container" cellpadding="0" cellspacing="4" width="100%" border="0">
                            <tr>
                                <td align="center">
                                    <table style="height: 100%; width: 95%;">
                                        <tr>
                                            <td style="width: 80%;" align="center">
                                                <div style="width: 100%; height: 50%;">
                                                    
                                                                    <table width="100%" border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
                                                                        <tr>
                                                                            <td style="width: 100%;" align="center">
                                                                                <table width="60%" border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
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
                                                                                                        <td>
                                                                                                            <asp:Label ID="lblMenuName" runat="server" Text="Menu Name"  CssClass="lbl"
                                                                                                                ForeColor="Black"></asp:Label>
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <asp:TextBox ID="txtMenuName" runat="server" ToolTip="Menu Name" CssClass="txt" AutoCompleteType="Disabled"
                                                                                                                onfocus="disableautocompletion(this.id);" MaxLength="100"></asp:TextBox><font style="color: Red;
                                                                                                                    font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                                    * </font>
                                                                                                        </td>
                                                                                                    </tr>   
                                                                                               <tr>
                                                                                                        <td>
                                                                                                            <asp:Label ID="lblMenuDescription" runat="server" Text="Menu Description"  CssClass="lbl"
                                                                                                                ForeColor="Black"></asp:Label>
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <asp:TextBox ID="txtMenuDescription" runat="server" ToolTip="Menu Description" CssClass="txt" AutoCompleteType="Disabled"
                                                                                                                onfocus="disableautocompletion(this.id);" MaxLength="100"></asp:TextBox><font style="color: Red;
                                                                                                                    font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                                    * </font>
                                                                                                        </td>
                                                                                                    </tr>   
                                                                                                    <tr>
                                                                                                        <td>
                                                                                                            <asp:Label ID="lblMenuURL" runat="server" Text="Menu Page" CssClass="lbl"></asp:Label>
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <asp:TextBox ID="txtMenuURL" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                                                runat="server"  CssClass="txtUpper" MaxLength="50" onkeypress="return IsAlphaNumericc(event);"
                                                                                                                ToolTip="Menu Page"></asp:TextBox>
                                                                                                            <font style="color: Red; font-weight: bold;
                                                                                                                    font-size: 11px; font-family: Verdana;"> * </font>
                                                                                                        </td>
                                                                                                    </tr>

                                                                                                    <tr>
                                                                                                        <td>
                                                                                                            <asp:Label ID="lblMenuOrder" runat="server" Text="Menu Order" CssClass="lbl"></asp:Label>
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <asp:TextBox ID="txtMenuOrder" AutoCompleteType="Disabled" onfocus="disableautocompletion(this.id);"
                                                                                                                runat="server"  CssClass="txtUpper" MaxLength="50"
                                                                                                                ToolTip="Menu Order"></asp:TextBox>
                                                                                                            <font style="color: Red; font-weight: bold;
                                                                                                                    font-size: 11px; font-family: Verdana;"> * </font>
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                     <tr>
                                                                                                        <td>
                                                                                                            <asp:Label ID="lblMenuPID" runat="server" Text="Menu Parent ID " CssClass="lbl" />
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <asp:DropDownList ID="ddlMenuPID" runat="server" Width="155px" CssClass="ddl" ToolTip="Menu Parent ID"
                                                                                                                AutoPostBack="True" 
                                                                                                                OnSelectedIndexChanged="ddlMenuPID_SelectedIndexChanged"> 
                                                                                                             
                                                                                                            </asp:DropDownList>
                                                                                                            <font style="color: Red; font-weight: bold; font-size: 11px; font-family: Verdana;">
                                                                                                                * </font>
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                             <tr>
                                                                                                    <td>
                                                                                                            <asp:Label ID="lblMenuStatus" runat="server" Text="Menu Status" CssClass="lbl" />
                                                                                                        </td>

                                                                                                        <td>
                                                                                                        <%--align="center" width="25%">--%>
                                                                                                                <div ID="MenuStatus" runat="server" 
                                                                                                                    style="border: solid 1px #147594; width: 155px;">
                                                                                                        <asp:RadioButtonList ID="rbtMenuStatus" runat="server" AutoPostBack="True" 
                                                                                                                        CssClass="rbl" Height="10px" RepeatDirection="Horizontal" Width="145px">
                                                                                                                        <asp:ListItem  Text="Enable" Value="E"></asp:ListItem>
                                                                                                                        <asp:ListItem  Text="Disable" Value="D"></asp:ListItem>
                                                                                                                    </asp:RadioButtonList>
                                                                                                                    </div>
                                                                                                                <span class="Mandatory"></span>
                                                                                                        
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
                                                                                            <asp:Button ID="btnNew" OnClick="btnNew_Click" runat="server" Text="New" CssClass="bluebtn"
                                                                                                BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                                                            <asp:Button ID="btnEdit" OnClick="btnEdit_Click" runat="server" Text="Edit" CssClass="bluebtn"
                                                                                                BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                                                            <asp:Button ID="btnSave" OnClick="btnSave_Click" runat="server" Text="Save" CssClass="bluebtn" OnClientClick="return btnSave();"
                                                                                                BackColor="Transparent" BorderStyle="None"
                                                                                                BorderColor="Transparent"></asp:Button>
                                                                                            <asp:Button ID="btnDelete" OnClick="btnDelete_Click" runat="server" Text="Delete"
                                                                                                CssClass="redbtnbig" BackColor="Transparent"  BorderStyle="None" BorderColor="Transparent" />
                                                                                            <asp:Button ID="btnCancel" OnClick="btnCancel_Click" runat="server" Text="Cancel"
                                                                                                CssClass="redbtnbig" BackColor="Transparent" BorderStyle="None" BorderColor="Transparent">
                                                                                            </asp:Button>
                                                                                        </td>
                                                                                    </tr>
                                                                                </table>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="center">
                                                                                <div id="divMenuGrid" runat="server" style="overflow: auto; width: 910px; position: relative;">
                                                                                    <asp:GridView ID="grvMenuConfig" EmptyDataText="No Records Found" runat="server"
                                                                                        CssClass="mGrid" AutoGenerateColumns="False" Width="800px" Height="80px" GridLines="Vertical"
                                                                                   OnSelectedIndexChanged="grvMenuConfig_SelectedIndexChanged"
                                                                                        onrowdatabound="grvMenuConfig_RowDataBound">
                                                                                        <Columns>
                                                                                         <asp:BoundField DataField="MENU_ID" SortExpression="MENU_ID" HeaderText="MENU ID">
                                                                                            </asp:BoundField>
                                                                                           <asp:BoundField DataField="MENU_NAME" SortExpression="MENU_NAME" HeaderText="MENU NAME">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="MENU_DESC" SortExpression="MENU_DESC" HeaderText="MENU DESC">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="MENU_URL" SortExpression="MENU_URL" HeaderText="MENU URL">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="MENU_ORDER" SortExpression="MENU_ORDER" HeaderText="MENU ORDER">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="MENU_PID" SortExpression="MENU_PID" HeaderText="MENU PID">
                                                                                            </asp:BoundField>
                                                                                            <asp:BoundField DataField="MENU_STATUS" SortExpression="MENU_STATUS" HeaderText="MENU STATUS">
                                                                                            </asp:BoundField>
                                                                                           
                                                                                            <asp:CommandField ShowSelectButton="True" HeaderText="Select Edit/Delete">
                                                                                                <ItemStyle ForeColor="Black" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                                            </asp:CommandField>
                                                                                         
                                                                                        </Columns>
                                                                                        <AlternatingRowStyle CssClass="alt" Wrap="True" />
                                                                                        <RowStyle CssClass="td" Wrap="True" />
                                                                                        <SelectedRowStyle CssClass="gridSelectedRowStyle" Wrap="True" />
                                                                                        <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="False" />
                                                                                    </asp:GridView>
                                                                                </div>
                                                                            </td>
                                                                        </tr>
                            </table>
                                                   
                                                </div>
                                            </td>
                                        </tr>
                                    </table>
                                    </td></tr>
                        </table>
                    </td>
                </tr>
            </table>
               <div id="Div1" runat="server" style="position: absolute; top: 112px; left: 300px;
                width: 1000px; height: 40px;" align="center">
                <center>
                <table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">
                <tr align="center">
                    <td align="center">
                        <asp:Label ID="lblMsg" runat="server" Text=""  CssClass="lblAlert" ForeColor="Green"></asp:Label>
                    </td>
                </tr>
            </table>
            </center>
            </div>
        </contenttemplate>
    </asp:UpdatePanel>
</asp:Content>

