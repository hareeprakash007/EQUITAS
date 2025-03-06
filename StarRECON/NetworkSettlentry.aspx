<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="NetworkSettlentry.aspx.cs" Inherits="StarRECON.NetworkSettlentry" %>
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
        var strGV = '<%= grvMatchedtxn.ClientID %>'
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
      <script type="text/javascript">
          function isNumberKey(txt, evt) {
              var charCode = (evt.which) ? evt.which : evt.keyCode;
              if (charCode == 46) {
                  //Check if the text already contains the . character
                  if (txt.value.indexOf('.') === -1)
                  {
                      return true;
                  }
                  else if (txt.value.indexOf('-') === -1) {
                      return true;
                  }
                  else 
                  {
                      return false;
                  }
              } else {
                  if (charCode > 31 &&
          (charCode < 48 || charCode > 57))
                      return false;
              }
              return true;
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
                                              Network Settlement Entry 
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
                                                                              Network Settlement Entry  </div>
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
                                                                                        <asp:Label ID="Label24" runat="server" Text="Exchange Rate" CssClass="lbl"></asp:Label>
                                                                                     </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="txtexchangerate" Text="0" runat="server"  CssClass="txt" ToolTip="Exchange Rate"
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
                                                            <div id="TerminalGrid" style="overflow: auto; position: relative; left: 200PX; width: 1000px;
                                                                height: 185px; text-align: left;">
                                                                  <asp:Label Text="" ID="lblcount" runat="server" ForeColor="Green"></asp:Label>                                                                
                                                                <asp:GridView ID="grvMatchedtxn" runat="server" CssClass="mGrid"  AutoGenerateColumns="false"
                                                        CellPadding="4" ShowHeaderWhenEmpty="true"  GridLines="Vertical" EmptyDataText="No records Found"
                                                         AllowPaging="false" >
                                                         <Columns>
                                                               <asp:TemplateField HeaderText="SNO" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                     <asp:Label ID="SNO" runat="server" Text='<%# Eval("SNO") %>' />
                                                                  </ItemTemplate>
                                                             </asp:TemplateField>
                                                             <asp:TemplateField HeaderText="DESCRIPTION" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                     <asp:Label ID="DESCRIPTION" runat="server" Text='<%# Eval("DESCRIPTION") %>' />
                                                                  </ItemTemplate>
                                                             </asp:TemplateField> 
                                                             <asp:TemplateField HeaderText="SWITCH" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                     <asp:TextBox ID="SWITCH" runat="server" onkeypress="return isNumberKey(this, event);" Text='<%# Eval("SWITCH") %>' />
                                                                  </ItemTemplate>
                                                             </asp:TemplateField> 
                                                             <asp:TemplateField HeaderText="NETWORK" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                     <asp:TextBox ID="NETWORK" runat="server" onkeypress="return isNumberKey(this, event);" Text='<%# Eval("NETWORK") %>' />
                                                                  </ItemTemplate>
                                                             </asp:TemplateField> 
                                                             <asp:TemplateField HeaderText="HOST" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                     <asp:TextBox ID="HOST" runat="server" onkeypress="return isNumberKey(this, event);" Text='<%# Eval("HOST") %>' />
                                                                  </ItemTemplate>
                                                             </asp:TemplateField>                                                                                                                                                              
                                                        </Columns>
                                                        <HeaderStyle Wrap="false" />                                                       
                                                        <RowStyle CssClass="td" Wrap="true" />
                                                        <SortedAscendingCellStyle BackColor="#FAFAE7" />
                                                        <SortedAscendingHeaderStyle BackColor="#DAC09E" />
                                                        <SortedDescendingCellStyle BackColor="#E1DB9C" />
                                                        <SortedDescendingHeaderStyle BackColor="#C2A47B" />
                                                        <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" HorizontalAlign="left" VerticalAlign="Top" />
                                                    </asp:GridView>  
                                                            </div>
                                                        </td>
                                                    </tr>                                                                                
                                                </table>    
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
                                                                             Gain/Loss  </div>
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
                                                                                        <asp:Label ID="Label1" runat="server" ToolTip="ATM Gain/Loss" Text="ATM Gain/Loss" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtatmgainloss" runat="server" CssClass="txt" Text="0" ToolTip="ATM Gain/Loss"
                                                                                            AutoComplete="off"  Width="200px"></asp:TextBox>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="Label9" runat="server" ToolTip="POS USD Gain/Loss" Text="POS USD Gain/Loss" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                      <asp:TextBox ID="txtpugainloss" runat="server" CssClass="txt"  Text="0" ToolTip="POS USD Gain/Loss"
                                                                                            AutoComplete="off"  Width="200px"></asp:TextBox>                                                                                            
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="Label10" runat="server" ToolTip="Chargeback Gain/Loss" Text="Chargeback Gain/Loss" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtchgainloss" runat="server"  CssClass="txt"  Text="0" ToolTip="Chargeback Gain/Loss"
                                                                                            AutoComplete="off"  Width="200px"></asp:TextBox>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr></tr>  
                                                                                <tr></tr> 
                                                                                <tr></tr> 
                                                                                <tr>                                                                           
                                                                                    <td>
                                                                                        <asp:Label ID="Label11" runat="server" ToolTip="ATM Maestro Gain/Loss" Text="ATM Maestro Gain/Loss" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtmgainloss" runat="server" CssClass="txt" Text="0" onkeypress="return isNumberKey(this, event);" ToolTip="ATM Maestro Gain/Loss" 
                                                                                            AutoComplete="off"  Width="200px"></asp:TextBox>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="Label12" runat="server" ToolTip="POS ETB Gain/Loss" Text="POS ETB Gain/Loss" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtpegainloss" runat="server" CssClass="txt" Text="0" onkeypress="return isNumberKey(this, event);" ToolTip="POS ETB Gain/Loss"
                                                                                            AutoComplete="off"  Width="200px"></asp:TextBox>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="Label13" runat="server" ToolTip="Second Presentment Gain/Loss"  Text="Second Presentment Gain/Loss" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtspgainloss" runat="server" CssClass="txt" Text="0" onkeypress="return isNumberKey(this, event);" ToolTip="Second Presentment Gain/Loss"
                                                                                            AutoComplete="off"  Width="200px"></asp:TextBox>
                                                                                    </td>
                                                                                </tr>  
                                                                                <tr></tr>  
                                                                                <tr></tr> 
                                                                                <tr></tr>                                                                              
                                                                                <tr>                                                                           
                                                                                    <td>
                                                                                        <asp:Label ID="Label23" runat="server" ToolTip="Cancelled" Text="Cancelled(gain/loss)" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td> 
                                                                                    <asp:TextBox ID="txtCancelledGl" runat="server" CssClass="txt" Text="0" onkeypress="return isNumberKey(this, event);" ToolTip="Cancelled" 
                                                                                            AutoComplete="off"  Width="200px"></asp:TextBox>                                                                                       
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="Label15" runat="server" ToolTip="POS Ret Gain/Loss" Text="POS Ret Gain/Loss" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtprgainloss" runat="server" CssClass="txt" Text="0" onkeypress="return isNumberKey(this, event);" ToolTip="POS Ret Gain/Loss"
                                                                                            AutoComplete="off"  Width="200px"></asp:TextBox>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="Label16" runat="server" ToolTip="Total" Text="Total" Font-Bold="true" Font-Size="Large" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtgainlostotal" runat="server" CssClass="txt" Text="0" onkeypress="return isNumberKey(this, event);"  ToolTip="Total"
                                                                                            AutoComplete="off"  Width="200px" Enabled="false" ></asp:TextBox>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>                                                                           
                                                                                    <td>                                                                                       
                                                                                    </td>
                                                                                    <td>                                                                                       
                                                                                    </td>
                                                                                    <td>                                                                                       
                                                                                    </td>
                                                                                    <td>
                                                                                          <asp:Button ID="btngainloss"   runat="Server" Text="Calculate" CssClass="bluebtn"   
                                                                                             BackColor="Transparent" BorderStyle="None"  BorderColor="Transparent"   OnClick="btngainloss_Click" ></asp:Button>
                                                                                    </td>
                                                                                    <td>
                                                                                       
                                                                                    </td>
                                                                                    <td>                                                                                        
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
                                                                        <img src="Images/cureve_12.jpg" width="1" height="15">
                                                                    </td>
                                                                    <td>
                                                                        <img src="Images/cureve_14.jpg" width="14" height="15" alt="">
                                                                    </td>
                                                                </tr>                                                                                            
                                                            </table>
                                                        </td>
                                                    </tr>                                                                                                                                   
                                                </table>         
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
                                                                             Fee/Charge  </div>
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
                                                                                        <asp:Label ID="Label2" runat="server" ToolTip="Commission" Text="Commission" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtcomm" runat="server" CssClass="txt" Text="0"  ToolTip="Commission"
                                                                                            AutoComplete="off"  Width="200px"></asp:TextBox>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="Label3" runat="server" ToolTip="Interchange Fee" Text="Interchange Fee" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                      <asp:TextBox ID="txtinchargefee" runat="server" CssClass="txt"  Text="0" ToolTip="Interchange Fee"
                                                                                            AutoComplete="off"  Width="200px"></asp:TextBox>                                                                                            
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="Label4" runat="server" ToolTip="Entry Fee" Text="Entry Fee" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtentryfee" runat="server"  CssClass="txt"  Text="0" ToolTip="Entry Fee"
                                                                                            AutoComplete="off"  Width="200px"></asp:TextBox>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr></tr>  
                                                                                <tr></tr> 
                                                                                <tr></tr> 
                                                                                <tr>                                                                           
                                                                                    <td>
                                                                                        <asp:Label ID="Label5" runat="server" ToolTip="ATM Service Charge" Text="ATM Service Charge" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtatmservcharge" runat="server" CssClass="txt" Text="0" ToolTip="ATM Service Charge" 
                                                                                            AutoComplete="off"  Width="200px"></asp:TextBox>
                                                                                    </td>
                                                                                    <td>                                                                                       
                                                                                    </td>
                                                                                    <td>                                                                                       
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="Label7" runat="server" ToolTip="Total" Font-Bold="true" Font-Size="Large"  Text="Total" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtfeechargetotal" Enabled="false" runat="server" Text="0"   CssClass="txt"  ToolTip="Total"
                                                                                            AutoComplete="off"  Width="200px"></asp:TextBox>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>                                                                           
                                                                                    <td>                                                                                       
                                                                                    </td>
                                                                                    <td>                                                                                       
                                                                                    </td>
                                                                                    <td>                                                                                       
                                                                                    </td>
                                                                                    <td>
                                                                                          <asp:Button ID="btnfeecharge"  runat="Server" Text="Calculate" CssClass="bluebtn"  OnClick="btnfeecharge_Click"  
                                                                                             BackColor="Transparent" BorderStyle="None"  BorderColor="Transparent"></asp:Button>
                                                                                    </td>
                                                                                    <td>
                                                                                       
                                                                                    </td>
                                                                                    <td>                                                                                        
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
                                                                        <img src="Images/cureve_12.jpg" width="1" height="15">
                                                                    </td>
                                                                    <td>
                                                                        <img src="Images/cureve_14.jpg" width="14" height="15" alt="">
                                                                    </td>
                                                                </tr>                                                                                            
                                                            </table>
                                                        </td>
                                                    </tr>                                                                                                                                   
                                                </table>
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
                                                                             Chargeback  </div>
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
                                                                                        <asp:Label ID="Label20" runat="server" ToolTip="Chargeback" Text="Chargeback" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtChargeback" runat="server" CssClass="txt"  Text="0" ToolTip="Chargeback"
                                                                                            AutoComplete="off"  Width="200px"></asp:TextBox>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="Label21" runat="server" ToolTip="Second Presentment" Text="Second Presentment" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                      <asp:TextBox ID="txtSPresentment" runat="server" CssClass="txt"  Text="0" ToolTip="Second Presentment"
                                                                                            AutoComplete="off"  Width="200px"></asp:TextBox>                                                                                            
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="Label22" runat="server" ToolTip="Total" Font-Bold="true" Font-Size="Large" Text="Total" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="TxtCtotal" runat="server" Enabled="false"  Text="0"  CssClass="txt" ToolTip="Total"
                                                                                            AutoComplete="off"  Width="200px"></asp:TextBox>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr></tr>  
                                                                                <tr></tr> 
                                                                                <tr></tr>                                                                                 
                                                                                <tr>                                                                           
                                                                                    <td>                                                                                       
                                                                                    </td>
                                                                                    <td>                                                                                       
                                                                                    </td>
                                                                                    <td>                                                                                       
                                                                                    </td>
                                                                                    <td>
                                                                                          <asp:Button ID="btnCtotal"  runat="Server" OnClick="btnCtotal_Click" Text="Calculate" CssClass="bluebtn"   
                                                                                             BackColor="Transparent" BorderStyle="None"  BorderColor="Transparent"></asp:Button>
                                                                                    </td>
                                                                                    <td>
                                                                                       
                                                                                    </td>
                                                                                    <td>                                                                                        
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
                                                                        <img src="Images/cureve_12.jpg" width="1" height="15">
                                                                    </td>
                                                                    <td>
                                                                        <img src="Images/cureve_14.jpg" width="14" height="15" alt="">
                                                                    </td>
                                                                </tr>                                                                                            
                                                            </table>
                                                        </td>
                                                    </tr>                                                                                                                                   
                                                </table>   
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
                                                                             Cancelled  </div>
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
                                                                                        <asp:Label ID="Label25" runat="server" ToolTip="Cancelled" Text="Cancelled" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtCancelled" runat="server" CssClass="txt"  Text="0" ToolTip="Cancelled"
                                                                                            AutoComplete="off"  Width="200px"></asp:TextBox>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="Label26" runat="server" ToolTip="Reversal Cancelled"  Text="Reversal Cancelled" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                      <asp:TextBox ID="txtrvslcan" runat="server" CssClass="txt" Text="0"  ToolTip="Second Presentment"
                                                                                            AutoComplete="off"  Width="200px"></asp:TextBox>                                                                                            
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="Label27" runat="server" ToolTip="Total" Font-Bold="true" Font-Size="Large" Text="Total" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txttotalcalcelled" runat="server"  Enabled="false" Text="0" CssClass="txt" ToolTip="Total"
                                                                                            AutoComplete="off"  Width="200px"></asp:TextBox>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr></tr>  
                                                                                <tr></tr> 
                                                                                <tr></tr>                                                                                 
                                                                                <tr>                                                                           
                                                                                    <td>                                                                                       
                                                                                    </td>
                                                                                    <td>                                                                                       
                                                                                    </td>
                                                                                    <td>                                                                                       
                                                                                    </td>
                                                                                    <td>
                                                                                          <asp:Button ID="btncanceltotal"  runat="Server" OnClick="btncanceltotal_Click" Text="Calculate" CssClass="bluebtn"   
                                                                                             BackColor="Transparent" BorderStyle="None"  BorderColor="Transparent"></asp:Button>
                                                                                    </td>
                                                                                    <td>
                                                                                       
                                                                                    </td>
                                                                                    <td>                                                                                        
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
                                                                        <img src="Images/cureve_12.jpg" width="1" height="15">
                                                                    </td>
                                                                    <td>
                                                                        <img src="Images/cureve_14.jpg" width="14" height="15" alt="">
                                                                    </td>
                                                                </tr>                                                                                            
                                                            </table>
                                                        </td>
                                                    </tr>                                                                                                                                   
                                                </table>     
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
                                                                             Expense  </div>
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
                                                                                        <asp:Label ID="Label28" runat="server" ToolTip="Expense" Text="Expense" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="TXTExpense" runat="server" Text="0"  CssClass="txt" ToolTip="Expense"
                                                                                            AutoComplete="off"  Width="200px"></asp:TextBox>
                                                                                    </td>
                                                                                    <td>
                                                                                       
                                                                                    </td>
                                                                                    <td>                                                                                                                                                                                  
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="Label30" runat="server" ToolTip="Total" Font-Bold="true" Font-Size="Large" Text="Total" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txttotalExpense" runat="server" Text="0"  Enabled="false"  CssClass="txt" ToolTip="Total"
                                                                                            AutoComplete="off"  Width="200px"></asp:TextBox>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr></tr>  
                                                                                <tr></tr> 
                                                                                <tr></tr>                                                                                 
                                                                                <tr>                                                                           
                                                                                    <td>                                                                                       
                                                                                    </td>
                                                                                    <td>                                                                                       
                                                                                    </td>
                                                                                    <td>                                                                                       
                                                                                    </td>
                                                                                    <td>
                                                                                          <asp:Button ID="btnExpense"  runat="Server" OnClick="btnExpense_Click" Text="Calculate" CssClass="bluebtn"   
                                                                                             BackColor="Transparent" BorderStyle="None"  BorderColor="Transparent"></asp:Button>
                                                                                    </td>
                                                                                    <td>
                                                                                       
                                                                                    </td>
                                                                                    <td>                                                                                        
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
                                                                        <img src="Images/cureve_12.jpg" width="1" height="15">
                                                                    </td>
                                                                    <td>
                                                                        <img src="Images/cureve_14.jpg" width="14" height="15" alt="">
                                                                    </td>
                                                                </tr>                                                                                            
                                                            </table>
                                                        </td>
                                                    </tr>                                                                                                                                   
                                                </table>  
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
                                                                             Net Settlement  </div>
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
                                                                                <%--onkeypress="return isNumberKey(this, event);"--%>
                                                                                <tr>                                                                           
                                                                                    <td>
                                                                                        <asp:Label ID="Label8" runat="server" ToolTip="Settlements" Text="Settlements" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtsettlement" runat="server" Text="0"  CssClass="txt" ToolTip="Settlements"
                                                                                            AutoComplete="off"  Width="200px"></asp:TextBox>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="Label14" runat="server" ToolTip="Gain/Loss" Text="Gain/Loss" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                      <asp:TextBox ID="txtGainLoss" runat="server" CssClass="txt"  Text="0" ToolTip="Gain/Loss"
                                                                                            AutoComplete="off"  Width="200px"></asp:TextBox>                                                                                            
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="Label17" runat="server" ToolTip="Income/Expenses" Text="Income/Expenses" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtIncomeExpenses" runat="server" Text="0"   CssClass="txt" ToolTip="Income/Expenses"
                                                                                            AutoComplete="off"  Width="200px"></asp:TextBox>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr></tr>  
                                                                                <tr></tr> 
                                                                                <tr></tr> 
                                                                                <tr>                                                                           
                                                                                    <td>
                                                                                        <asp:Label ID="Label18" runat="server" ToolTip="Chargebacks/Prstmts" Text="Chargebacks/Prstmts" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtChargePrstmts" runat="server" Text="0"  CssClass="txt" ToolTip="Chargebacks/Prstmts" 
                                                                                            AutoComplete="off"  Width="200px"></asp:TextBox>
                                                                                    </td>
                                                                                    <td>
                                                                                       <asp:Label ID="Label6" runat="server" ToolTip="Expense" Text="Total Cancelled" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                       <asp:TextBox ID="txtnetCancelled" runat="server" Text="0"  CssClass="txt" ToolTip="Cancelled" 
                                                                                            AutoComplete="off"  Width="200px"></asp:TextBox>
                                                                                    </td>
                                                                                    <td>
                                                                                       <asp:Label ID="Label29" runat="server" ToolTip="Total Expense" Text="Total Expense" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                       <asp:TextBox ID="txtnetExpense" runat="server" Text="0"  CssClass="txt" ToolTip="Total Expense" 
                                                                                            AutoComplete="off"  Width="200px"></asp:TextBox>
                                                                                    </td>                                                                                     
                                                                                </tr>
                                                                                 <tr></tr>  
                                                                                <tr></tr> 
                                                                                <tr></tr>                                                                              
                                                                                <tr>                                                                           
                                                                                    <td>
                                                                                        
                                                                                    </td>
                                                                                    <td> 
                                                                                                                                                                        
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="Label31" runat="server" Font-Bold="true" Font-Size="Large" ToolTip="Net" Text="Net" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                       <asp:TextBox ID="txttotalexpncharge" runat="server" CssClass="txt"  Enabled="false"  ToolTip="Net"
                                                                                            AutoComplete="off"  Width="200px"></asp:TextBox>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="Label19" runat="server" Font-Bold="true" Font-Size="Large" ToolTip="Net" Text="Net total" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtNet" runat="server" CssClass="txt"  Enabled="false"  ToolTip="Net"
                                                                                            AutoComplete="off"  Width="200px"></asp:TextBox>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>                                                                           
                                                                                    <td>                                                                                       
                                                                                    </td>
                                                                                    <td>                                                                                       
                                                                                    </td>
                                                                                    <td>                                                                                       
                                                                                    </td>
                                                                                    <td>
                                                                                          <asp:Button ID="btnnet"  runat="Server" OnClick="btnnet_Click" Text="Calculate" CssClass="bluebtn"   
                                                                                             BackColor="Transparent" BorderStyle="None"  BorderColor="Transparent"></asp:Button>
                                                                                    </td>
                                                                                    <td>
                                                                                       
                                                                                    </td>
                                                                                    <td>                                                                                        
                                                                                    </td>
                                                                                </tr> 

                                                                                <tr>                                                                           
                                                                                    <td>                                                                                       
                                                                                    </td>
                                                                                    <td>                                                                                       
                                                                                    </td>
                                                                                    <td>                                                                                       
                                                                                    </td>
                                                                                    <td>
                                                                                          <asp:Button ID="btnsave" OnClick="btnsave_Click" runat="Server" Text="Save" CssClass="bluebtn"   
                                                                                             BackColor="Transparent" BorderStyle="None"  BorderColor="Transparent"></asp:Button>
                                                                                    </td>
                                                                                    <td>
                                                                                       
                                                                                    </td>
                                                                                    <td>                                                                                        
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
                                                                        <img src="Images/cureve_12.jpg" width="1" height="15">
                                                                    </td>
                                                                    <td>
                                                                        <img src="Images/cureve_14.jpg" width="14" height="15" alt="">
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
            <div id="Div1" runat="server" style="position: absolute; top: 190px; left: 250px;
                width: 1000px; height: 40px;" align="center">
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
           
    </asp:UpdatePanel>



</asp:Content>
