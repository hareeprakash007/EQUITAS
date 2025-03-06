<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="NetworkSettlementEntryDetails.aspx.cs" Inherits="StarRECON.NetworkSettlementEntryDetails" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<script type="text/javascript" language="javascript">
    function pageLoad() {
        $("#<%= txtFromDate.ClientID %>").unbind();
        $("#<%= txtFromDate.ClientID %>").datepicker();
        $("#<%= txtFromDate.ClientID %>").keypress(function (event) { event.preventDefault(); });
        $("#<%= txtToDate.ClientID %>").unbind();
        $("#<%= txtToDate.ClientID %>").datepicker();
        $("#<%= txtToDate.ClientID %>").keypress(function (event) { event.preventDefault(); });
    }
    function Validate() {
        var Msg = '';
        var Count = 1;
        if (document.getElementById('<%= ddlnetworkname.ClientID %>').value == "0") {
            Msg = Msg + Count + '. Select File Type\n';
            Count++;
        }
        if (Msg != '') {
            alert(Msg);
            return false;
        }
        else
            return true;
    }
    </script>
       <script type="text/javascript">
           function btnfilter() {
               if ($('#<%=ddlnetworkname.ClientID%>').val() == "0") {
                   alert('Please select Networkname');
                   return false;
               }
               if ($('#<%=txtFromDate.ClientID%>').val() == "") {
                   alert('Please Select from date');
                   return false;
               }
               if ($('#<%=txtToDate.ClientID%>').val() == "") {
                   alert('Please Select to date');
                   return false;
               }
           }
    </script>

<script type="text/javascript">
    function Search_Gridview(strKey) {
        var strGV = '<%= SettlementGrid.ClientID %>'
        var strData = strKey.value.toLowerCase().split(" ");
        var tblData = document.getElementById(strGV);

        var rowData;
        for (var i = 1; i < tblData.rows.length; i++) {
            rowData = tblData.rows[i].innerHTML;
            var styleDisplay = 'none';
            for (var j = 0; j < strData.length; j++) {
                if (rowData.toLowerCase().indexOf(strData[j]) >= 0)
                    styleDisplay = '';
                else {
                    styleDisplay = 'none';
                    break;
                }
            }
            tblData.rows[i].style.display = styleDisplay;
        }
    }    
    </script>
           <script type="text/javascript">
               function btnfilter() {

                   if ($('#<%=txtFromDate.ClientID%>').val() == "") {
                       alert('Please Select from date');
                       return false;
                   }
                   if ($('#<%=txtToDate.ClientID%>').val() == "") {
                       alert('Please Select to date');
                       return false;
                   }
               }
    </script>
<asp:UpdatePanel ID="UpdatePanel1" runat="server" ChildrenAsTriggers="True">
        <ContentTemplate>
            <div style="left: 5px; overflow: auto; position: relative;" id="divMain">
                <table style="height: 100%; width: 100%;">
                    <tr>
                        <td style="width: 100%; height: 100%;" align="center">
                            <div style="width: 100%; height: 100%;">
                                <ajaxToolkit:TabContainer ID="ajaxTabContainer" runat="server" CssClass="fancy fancy-blue">                                  
                                    <ajaxToolkit:TabPanel ID="AjaxTerminalConfig" runat="server">
                                        <HeaderTemplate>
                                              Network Settlement Entry  Details
                                        </HeaderTemplate>
                                        <ContentTemplate>
                                            <asp:Panel ID="PnlTerminalConfig" Height="470px" Width="900px" runat="server">
                                                <table width="100%" border="0" cellpadding="3" cellspacing="0" bgcolor="#FFFFFF"
                                                    align="center">
                                                    <tr>
                                                        <td align="center">
                                                            <table width="820px" border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF">
                                                                <tr>
                                                                    <td>
                                                                        <img src="Images/cureve_01.jpg" width="10" height="25" alt="">
                                                                    </td>
                                                                    <td width="100%" background="Images/cureve_03.jpg" align="left">
                                                                        <div class="subTitle">
                                                                              Network Settlement Entry Details  </div>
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
                                                                        <table width="100%" border="0" cellpadding="3" cellspacing="3" bgcolor="#FFFFFF"
                                                                            align="center">
                                                                            <tbody>                                                                          
                                                                                <%--=============================1===============================================--%>
                                                                                
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="lblentityname" runat="server" Text="Network Name" Width="105px" CssClass="lbl"
                                                                                            ForeColor="Black"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlnetworkname" runat="server" Width="185px" CssClass="ddl" ToolTip="Entity Name"
                                                                                           >
                                                                                             <asp:ListItem Value="0">--Select--</asp:ListItem>
                                                                                            <asp:ListItem Value="1">VISA</asp:ListItem>
                                                                                            <asp:ListItem Value="2">MASTER</asp:ListItem>
                                                                                            <asp:ListItem Value="3">CUP</asp:ListItem>
                                                                                            <asp:ListItem Value="4">ENS</asp:ListItem>
                                                                                        </asp:DropDownList>
                                                                                    </td>                                                                                   
                                                                                </tr>                                                                                
                                                                                <tr>
                                                                                     <td >
                                                                                        <asp:Label ID="lblFromDate" runat="server" Text="Txn Settle Date" CssClass="lbl"></asp:Label>
                                                                                     </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="txtFromDate" runat="server" CssClass="txt" ToolTip="From Date"
                                                                                                    MaxLength="100"></asp:TextBox>                                                                                                    
                                                                                            <asp:TextBox ID="txtToDate" runat="server" CssClass="txt" ToolTip="To Date"
                                                                                            MaxLength="100"></asp:TextBox>        
                                                                                                    <font style="color: Red; font-weight: bold; font-size: 11px;
                                                                                            font-family: Verdana;"> * </font>
                                                                                        </td>
                                                                                </tr>
                                                                                
                                                                                <tr>
                                                                                     <td >
                                                                                        
                                                                                     </td>
                                                                                        <td style="padding-left: 100px;">
                                                                                            <asp:Button ID="btnfilter"  runat="Server" Text="Filter" CssClass="bluebtn"   OnClick="btnfilter_Click"
                                                                                             BackColor="Transparent" BorderStyle="None" OnClientClick=" return btnfilter()" BorderColor="Transparent"></asp:Button>
                                                                                        </td>
                                                                                </tr>

                                                                                <tr>
                                                                                     <td >
                                                                                        
                                                                                     </td>
                                                                                        <td style="padding-left: 100px;">
                                                                                            <asp:Button ID="btnxml"  runat="Server" Text="GENRATE XML" CssClass="bluebtn"   OnClick="btnxml_Click"
                                                                                             BackColor="Transparent" BorderStyle="None"  BorderColor="Transparent"></asp:Button>
                                                                                        </td>
                                                                                </tr>
                                                                                
                                                                                <tr>
                                                                                     <td >
                                                                                        
                                                                                     </td>
                                                                                        <td style="padding-left: 100px;">
                                                                                           
                                                                                        </td>
                                                                                </tr>   
                                                      
                                                                                                                                                                                                               <%--=============================2===============================================--%>
                                                     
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
                                                                    <tr>
                                                                    <td colspan="4" align="center">
                                                                    <asp:Label ID="Lblsearch" CssClass="search" Font-Bold="true" Font-Size="Medium" ForeColor="Brown" Text="Search" runat="server" ></asp:Label>
                                                                    <asp:TextBox ID="txtSearch" runat="server"  CssClass="search" onkeyup="Search_Gridview(this)"></asp:TextBox><br />
                                                                    </td>
                                                                    </tr>
                                                                    
                                                                                                 
                                                            </table>
                                                        </td>
                                                    </tr>
                                                    <tr >
                                                        <td colspan="4" align="center">
                                                            <div id="TerminalGrid" style="overflow: auto; position: relative; left: 50PX; width: 1000px;
                                                                height: 185px; text-align: left;">
                                                                  <asp:Label Text="" ID="lblcount" runat="server" ForeColor="Green"></asp:Label>                                                                
                                                                <asp:GridView ID="SettlementGrid" runat="server" Width="700px" AutoGenerateColumns="true"
                                                                            EmptyDataText="No Record Found" GridLines="Vertical" CellPadding="4" CssClass="mGrid"
                                                                            OnRowCommand="SettlementGrid_RowCommand" DataKeyNames="SNO">
                                                                            <Columns>
                                                                                <asp:TemplateField>
                                                                                    <ItemTemplate>
                                                                                        <asp:LinkButton ID="lnkdelete" runat="server" CommandName="Delete" CommandArgument='<%#Eval("SNO")%>'>Delete</asp:LinkButton>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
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
                                    <table align="Center">
                                                                  <tr>                                              
                                                     <td align=center>
                                                    <asp:Button ID="Btnexport" runat="Server" OnClick="Btnexport_Click" Text="Export" CssClass="bluebtn"
                                                                            BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>
                                                    </td>
                                                    </tr> 
                                        </table>                     
                            </div>
                        </td>
                    </tr>
                </table>              
            </div>
            <div id="Div1" runat="server" style="position: absolute; top: 190px; left: 250px;
                width: 1000px; height: 10px;" align="center">
                <center>
                <table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">
                <tr align="center">
                    <td align="center">
                        <asp:Label ID="lblTerminalVal" runat="server" Text=""  CssClass="lblAlert" ForeColor="Green"></asp:Label>
                    </td>
                </tr>
            </table>
            </center>
            </div>      
                  
       </ContentTemplate> 
           <Triggers>
           <asp:PostBackTrigger ControlID="Btnexport" />
            </Triggers>  
    </asp:UpdatePanel>
</asp:Content>
