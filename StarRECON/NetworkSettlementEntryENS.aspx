<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="NetworkSettlementEntryENS.aspx.cs" Inherits="StarRECON.NetworkSettlementEntryENS" %>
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
                  if (txt.value.indexOf('.') === -1) {
                      return true;
                  }
                  else if (txt.value.indexOf('-') === -1) {
                      return true;
                  }
                  else {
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
                                              ENS Network Settlement Entry  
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
                                                                             ENS Network Settlement Entry  </div>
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
                                                                                            <asp:ListItem Value="1">ENS</asp:ListItem>                                                                                            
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
                                                            <div id="TerminalGrid" style="overflow: auto; position: relative;  width: 1000px;
                                                                height: 185px; text-align: left;">
                                                                  <asp:Label Text="" ID="lblcount" runat="server" ForeColor="Green"></asp:Label>                                                                
                                                                <asp:GridView ID="grvMatchedtxn" runat="server" CssClass="mGrid"  AutoGenerateColumns="false" OnRowDataBound="grvMatchedtxn_RowDataBound"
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
                                                             <asp:TemplateField HeaderText="ISSUER_COUNT" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                     <asp:Label ID="ISSUER_COUNT" runat="server" Text='<%# Eval("ISSUER_COUNT") %>' />
                                                                  </ItemTemplate>
                                                             </asp:TemplateField> 
                                                             <asp:TemplateField HeaderText="ISSUER" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                     <asp:TextBox ID="ISSUER" runat="server" onkeypress="return isNumberKey(this, event);" Text='<%# Eval("ISSUER") %>' />
                                                                  </ItemTemplate>
                                                             </asp:TemplateField>
                                                             <asp:TemplateField HeaderText="ISS_DEBIT_ACCOUNT" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                     <asp:Label ID="ISS_DEBIT_ACCOUNT" runat="server" Text='<%# Eval("ISS_DEBIT_ACCOUNT") %>' />
                                                                  </ItemTemplate>
                                                             </asp:TemplateField> 
                                                             <asp:TemplateField HeaderText="ISS_CREDIT_ACCOUNT" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                     <asp:Label ID="ISS_CREDIT_ACCOUNT" runat="server" Text='<%# Eval("ISS_CREDIT_ACCOUNT") %>' />
                                                                  </ItemTemplate>
                                                             </asp:TemplateField> 
                                                             <asp:TemplateField HeaderText="ISS_FT_REFNUM" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                    <asp:TextBox ID="ISS_FT_REFNUM" runat="server"  Text='<%# Eval("ISS_FT_REFNUM") %>' />                                                                     
                                                                  </ItemTemplate>
                                                             </asp:TemplateField>  
                                                             <asp:TemplateField HeaderText="ACQUIER_COUNT" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                     <asp:Label ID="ACQUIER_COUNT" runat="server" Text='<%# Eval("ACQUIER_COUNT") %>' />
                                                                  </ItemTemplate>
                                                             </asp:TemplateField> 
                                                             <asp:TemplateField HeaderText="ACQUIER" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                     <asp:TextBox ID="ACQUIER" runat="server" onkeypress="return isNumberKey(this, event);" Text='<%# Eval("ACQUIER") %>' />
                                                                  </ItemTemplate>
                                                             </asp:TemplateField> 
                                                             
                                                             <asp:TemplateField HeaderText="ACQ_DEBIT_ACCOUNT" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                     <asp:Label ID="ACQ_DEBIT_ACCOUNT" runat="server" Text='<%# Eval("ACQ_DEBIT_ACCOUNT") %>' />
                                                                  </ItemTemplate>
                                                             </asp:TemplateField> 
                                                             <asp:TemplateField HeaderText="ACQ_CREDIT_ACCOUNT" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                     <asp:Label ID="ACQ_CREDIT_ACCOUNT" runat="server" Text='<%# Eval("ACQ_CREDIT_ACCOUNT") %>' />
                                                                  </ItemTemplate>
                                                             </asp:TemplateField> 
                                                             <asp:TemplateField HeaderText="ACQ_FT_REFNUM" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                     <asp:TextBox ID="ACQ_FT_REFNUM" runat="server" Text='<%# Eval("ACQ_FT_REFNUM") %>' />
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
                                                                             Save Details  </div>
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
                                                                                        <asp:Label ID="Label8" runat="server" ToolTip="Settlements" Text="Issuing Settlements" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtisssettlement" runat="server" Text="0" onkeypress="return isNumberKey(this, event);" CssClass="txt" ToolTip="Settlements"
                                                                                            AutoComplete="off"  Width="200px"></asp:TextBox>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="Label14" runat="server" ToolTip="Settlements" Text="Acquring Settlements" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                      <asp:TextBox ID="txtacqsettlement" runat="server" CssClass="txt" onkeypress="return isNumberKey(this, event);" Text="0" ToolTip="Gain/Loss"
                                                                                            AutoComplete="off"  Width="200px"></asp:TextBox>                                                                                            
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="Label17" runat="server" ToolTip="Settlements" Text="Settlements" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtSettlements" runat="server" Text="0" onkeypress="return isNumberKey(this, event);"  CssClass="txt" ToolTip="Income/Expenses"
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
                                                                                     <asp:Button ID="btncalc" OnClick="btncalc_Click" runat="Server" Text="Calculate" CssClass="bluebtn"   
                                                                                             BackColor="Transparent" BorderStyle="None"  BorderColor="Transparent"></asp:Button>                                                                                            
                                                                                    </td>
                                                                                    <td>                                                                                        
                                                                                    </td>
                                                                                    <td>                                                                                        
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
                                        <Triggers>
           <asp:PostBackTrigger ControlID="Btnexport" />
           </Triggers>  
    </asp:UpdatePanel>
</asp:Content>
