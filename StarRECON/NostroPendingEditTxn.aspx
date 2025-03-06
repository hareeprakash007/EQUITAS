<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="NostroPendingEditTxn.aspx.cs" Inherits="StarRECON.NostroPendingEditTxn" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<script type="text/javascript">
    $("[id*=CheckBox_Header]").live("click", function () {
        var chkHeader = $(this);
        var grid = $(this).closest("table");
        $("input[type=checkbox]", grid).each(function () {
            if (chkHeader.is(":checked")) {
                $(this).attr("checked", "checked");
                $("td", $(this).closest("tr")).addClass("selected");
            } else {
                $(this).removeAttr("checked");
                $("td", $(this).closest("tr")).removeClass("selected");
            }
        });
    });
    $("[id*=chkSelect]").live("click", function () {
        var grid = $(this).closest("table");
        var chkHeader = $("[id*=chkHeader]", grid);
        if (!$(this).is(":checked")) {
            $("td", $(this).closest("tr")).removeClass("selected");
            chkHeader.removeAttr("checked");
        } else {
            $("td", $(this).closest("tr")).addClass("selected");
            if ($("[id*=chkRow]", grid).length == $("[id*=chkRow]:checked", grid).length) {
                chkHeader.attr("checked", "checked");
            }
        }
    });

    
    }

</script>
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
        if (document.getElementById('<%= ddlentityname.ClientID %>').value == "0") {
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
               if ($('#<%=ddlentityname.ClientID%>').val() == "0") {
                   alert('Please select entity');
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
                   if ($('#<%=ddlentityname.ClientID%>').val() == "0") {
                       alert('Please select entity');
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
<asp:UpdatePanel ID="UpdatePanel1" runat="server" ChildrenAsTriggers="True">
        <ContentTemplate>
            <div style="left: 5px; overflow: auto; position: relative;" id="divMain">
                <table style="height: 100%; width: 100%;">
                    <tr>
                        <td style="width: 100%;" align="center">
                            <div style="width: 100%; height: 100%;">
                                <ajaxToolkit:TabContainer ID="ajaxTabContainer" runat="server" CssClass="fancy fancy-blue">                                  
                                    <ajaxToolkit:TabPanel ID="AjaxTerminalConfig" runat="server">
                                        <HeaderTemplate>
                                              Nostro Modify Pending Txn 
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
                                                                             Nostro Move History Txn </div>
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
                                                                                        <asp:Label ID="lblentityname" runat="server" Text="Entity Name" Width="105px" CssClass="lbl"
                                                                                            ForeColor="Black"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlentityname" runat="server" Width="185px" CssClass="ddl" ToolTip="Entity Name"
                                                                                           >
                                                                                        </asp:DropDownList>
                                                                                    </td>                                                                                   
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Label ID="Label1" runat="server" Text="Account Number" Width="105px" CssClass="lbl"
                                                                                            ForeColor="Black"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlaccno" runat="server" Width="185px" CssClass="ddl" ToolTip="Account Number"
                                                                                           >
                                                                                        </asp:DropDownList>
                                                                                    </td>                                                                                   
                                                                                </tr>
                                                                                <tr>
                                                                                     <td >
                                                                                        <asp:Label ID="lblFromDate" runat="server" Text="Value Date" CssClass="lbl"></asp:Label>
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
                                                                                </tr>                                                                                                                                                             <%--=============================2===============================================--%>
                                                     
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
                                                    <tr>
                                                        <td align="center">
                                                            <div id="TerminalGrid" style="overflow: auto; position: relative; left: 2PX; width: 820px;
                                                                height: 185px; text-align: left;">
                                                                  <asp:Label Text="" ID="lblcount" runat="server" ForeColor="Green"></asp:Label>                                                                
                                                                <asp:GridView ID="grvMatchedtxn" runat="server" AutoGenerateColumns="false" CssClass="mGrid"
                                                        CellPadding="4" ShowHeaderWhenEmpty="true" GridLines="Vertical" EmptyDataText="No records Found"
                                                         AllowPaging="false" >
                                                        <HeaderStyle Wrap="false" />
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Select">
                                                               <HeaderTemplate> 
                                                                  <asp:CheckBox ID="CheckBox_Header" runat="server"  />
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <asp:CheckBox ID="chkSelect"  runat="server"   />
                                                                </ItemTemplate>
                                                            </asp:TemplateField> 
                                                            <asp:TemplateField HeaderText="TXN_UNIQUE_ID" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                     <asp:label ID="lblTXN_UNIQUE_ID" runat="server" Text='<%# Eval("TXN_UNIQUE_ID") %>' />
                                                                  </ItemTemplate>
                                                             </asp:TemplateField>
                                                             <asp:TemplateField HeaderText="VALUE_DATE" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                     <asp:label ID="lblVALUE_DATE" runat="server" Text='<%# Eval("VALUE_DATE") %>' />
                                                                  </ItemTemplate>
                                                             </asp:TemplateField> 
                                                             <asp:TemplateField HeaderText="AMOUNT" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                 <asp:label ID="lblAMOUNT" runat="server" Text='<%# Eval("AMOUNT") %>' />
                                                                   <%--  <asp:TextBox ID="txtAMOUNT" runat="server" Text='<%# Eval("AMOUNT") %>' />--%>
                                                                  </ItemTemplate>
                                                             </asp:TemplateField> 
                                                             <asp:TemplateField HeaderText="DR_CR" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                    <asp:label ID="lblDR_CR" runat="server" Text='<%# Eval("DR_CR") %>' />
                                                                    <%-- <asp:TextBox ID="txtDR_CR" runat="server" Text='<%# Eval("DR_CR") %>' />--%>
                                                                  </ItemTemplate>
                                                             </asp:TemplateField> 
                                                             <asp:TemplateField HeaderText="OWN_REF" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                     <asp:TextBox ID="txtOWN_REF" runat="server" Text='<%# Eval("OWN_REF") %>' />
                                                                  </ItemTemplate>
                                                             </asp:TemplateField> 
                                                             <asp:TemplateField HeaderText="TXN_REF" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                     <asp:TextBox ID="txtTXN_REF" runat="server" Text='<%# Eval("TXN_REF") %>' />
                                                                  </ItemTemplate>
                                                             </asp:TemplateField> 
                                                             <asp:TemplateField HeaderText="CURRENCY" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                      <asp:label ID="lblCURRENCY" runat="server" Text='<%# Eval("CURRENCY") %>' />
                                                                     <%--<asp:TextBox ID="txtCURRENCY" runat="server" Text='<%# Eval("CURRENCY") %>' />--%>
                                                                  </ItemTemplate>
                                                             </asp:TemplateField>                                                                                                        
                                                        </Columns>
                                                        <RowStyle CssClass="td" Wrap="true" />
                                                        <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" HorizontalAlign="left" VerticalAlign="Top" />
                                                    </asp:GridView>  
                                                            </div>
                                                        </td>
                                                    </tr>                                                 
                                                    <tr>                                                             <td colspan="4" align="center">                                                                      
                                                             <asp:Button ID="btnSaveTc"  runat="Server" Text="Modify Txn" CssClass="bluebtn"  OnClick="btnSaveTc_Click"
                                                                            BackColor="Transparent" BorderStyle="None" BorderColor="Transparent" OnClientClick="return confirm('Are you sure you want Modify');"></asp:Button>                                                                                                                                                                                                                   
                                                        </td>
                                                        <td colspan="2">                                                                      
                                                             <asp:Button ID="btndelete" runat="server" Visible="false" Text="Delete" ForeColor="Red" Font-Bold="true"  BackColor="Black"
                                            BorderStyle="Double" BorderColor="YellowGreen" Width="100px" OnClick="btndelete_Click" OnClientClick="return confirm('Are you sure you want delete');"></asp:Button>                                                                                                                                                                                                                
                                                        </td>
                                                       </tr>   
                                                                                                       
                                                </table>
                                            </asp:Panel>
                                        </ContentTemplate>                                                         
                                    </ajaxToolkit:TabPanel>
                                </ajaxToolkit:TabContainer>
                                <table align="right">
                                        <tr style="top:10px">
                                        <td>
                                        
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
        
    </asp:UpdatePanel> 
</asp:Content>
