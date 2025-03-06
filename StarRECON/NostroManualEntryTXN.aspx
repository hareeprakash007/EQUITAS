<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="NostroManualEntryTXN.aspx.cs" Inherits="StarRECON.NostroManualEntryTXN" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
 <script type="text/javascript" language="javascript">
     function pageLoad() 
     {
         $("#<%= txthopendate.ClientID %>").unbind();
         $("#<%= txthopendate.ClientID %>").datepicker();
         $("#<%= txthopendate.ClientID %>").keypress(function (event) { event.preventDefault(); });
         $("#<%= txthclosedate.ClientID %>").unbind();
         $("#<%= txthclosedate.ClientID %>").datepicker();
         $("#<%= txthclosedate.ClientID %>").keypress(function (event) { event.preventDefault(); });
     }    
    </script>
    <script type="text/javascript">
        function btnSave() {
            if ($('#<%=txtHtxnref.ClientID%>').val() == "") {
                alert('Please Enter Transcation reference number');
                return false;
            }            
        }
    </script>
<asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div style="left: 5px; overflow: auto; position: relative;" id="divMain">
                <table style="height: 100%; width: 100%;">
                    <tr>
                        <td style="width: 100%;" align="center">
                            <div style="width: 100%; height: 100%;">
                                <ajaxToolkit:TabContainer ID="ajaxTabContainer" runat="server" CssClass="fancy fancy-blue">                                  
                                    <ajaxToolkit:TabPanel ID="AjaxTerminalConfig" runat="server">
                                        <HeaderTemplate>
                                             Nostro Manual Entry 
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
                                                                           Nostro Manual Entry</div>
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
                                                                            <tr style="padding-left:100px">
                                                                                    <td>
                                                                                        <asp:Label ID="lblentityname" runat="server" Text="Entity Name" Width="105px" CssClass="lbl"
                                                                                            ForeColor="Black"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlentityname" runat="server" Width="185px" CssClass="ddl" ToolTip="Entity Name"
                                                                                            AutoPostBack="true"  OnSelectedIndexChanged="ddlentityname_SelectedIndexChanged">
                                                                                        </asp:DropDownList>
                                                                                    </td>                                                                                   
                                                                                </tr> 
                                                                                                                                                     
                                                                                <%--=============================1===============================================--%>
                                                                                    <tr>                                                                           
                                                                                    <td>
                                                                                        <asp:Label ID="lbltxnref" runat="server" ToolTip="Txn Ref Number" Text="Txn Ref Number" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtHtxnref" runat="server" CssClass="txt" ToolTip="Txn Ref Number"
                                                                                            AutoComplete="off"  Width="200px"></asp:TextBox>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="lbAccnum" runat="server" ToolTip="Account Number" Text="Account Number" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlaccnum" runat="server" Width="185px" CssClass="ddl" ToolTip="Entity Name"
                                                                                            AutoPostBack="true"  OnSelectedIndexChanged="ddlaccnum_SelectedIndexChanged">
                                                                                        </asp:DropDownList>
                                                                                            <%--<asp:RegularExpressionValidator ID="ACCC" runat="server"  ControlToValidate="ddlaccnum" ErrorMessage="Account Number is Invalid" ValidationExpression=".{13}.*" />--%>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="Lblcurrency" runat="server" ToolTip="Currency" Text="Currency Code" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txthcurrency" runat="server"  CssClass="txt" ToolTip="Currency Code"
                                                                                            AutoComplete="off"  Width="200px"></asp:TextBox>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr></tr>  
                                                                                <tr></tr> 
                                                                                <tr></tr> 
                                                                                <tr>                                                                           
                                                                                    <td>
                                                                                        <asp:Label ID="Label2" runat="server" ToolTip="Open Bal Flag" Text="Opening Bal Flag" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txthopenflag" runat="server" CssClass="txt" ToolTip="Open Bal Flag" 
                                                                                            AutoComplete="off"  Width="200px"></asp:TextBox>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="Label3" runat="server" ToolTip="Amount" Text="Opening Bal Date" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txthopendate" runat="server" CssClass="txt"   ToolTip="Opening Bal Date"
                                                                                            AutoComplete="off"  Width="200px"></asp:TextBox>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="Label4" runat="server" ToolTip="DR_CR"  Text="Opening Bal Amount" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txthopenamount" runat="server" CssClass="txt"  ToolTip="Opening Bal Amount"
                                                                                            AutoComplete="off"  Width="200px"></asp:TextBox>
                                                                                    </td>
                                                                                </tr>  
                                                                                <tr></tr>  
                                                                                <tr></tr> 
                                                                                <tr></tr>                                                                              
                                                                                <tr>                                                                           
                                                                                    <td>
                                                                                        <asp:Label ID="Label1" runat="server" ToolTip="Close Bal Flag" Text="Closing Bal Flag" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txthcloseflag" runat="server" CssClass="txt" ToolTip="Closing Bal Flag" 
                                                                                            AutoComplete="off"  Width="200px"></asp:TextBox>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="Label5" runat="server" ToolTip="Close Bal Date" Text="Closing Bal Date" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txthclosedate" runat="server" CssClass="txt" ToolTip="Closing Bal Date"
                                                                                            AutoComplete="off"  Width="200px"></asp:TextBox>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="Label6" runat="server" ToolTip="Close Bal Amount" Text="Closing Bal Amount" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txthcloseamount" runat="server" CssClass="txt" ToolTip="Closing Bal Amount"
                                                                                            AutoComplete="off"  Width="200px" AutoPostBack=true OnTextChanged="txthcloseamount_OnTextChanged"></asp:TextBox>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>                                                                           
                                                                                    <td>
                                                                                        <asp:Label ID="Label7" runat="server" ToolTip="Statement Number" Text="Statement Number" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="Txtstateno" runat="server" CssClass="txt" ToolTip="Statement Number"
                                                                                            AutoComplete="off"  Width="200px"></asp:TextBox>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="Label8" runat="server" ToolTip="Sequence Number" Text="Sequence Number" CssClass="lbl"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="Txtseqnum" runat="server" CssClass="txt" ToolTip="Sequence Number"
                                                                                            AutoComplete="off"  Width="200px"></asp:TextBox>
                                                                                    </td>
                                                                                </tr>                                                                                                                                                                                                                                      <%--=============================2===============================================--%>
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
                                                                    <asp:Label ID="Lblamt" CssClass="search" Font-Bold="true" Font-Size="Medium" ForeColor="Brown" Text="Difference Amount :" runat="server" ></asp:Label>
                                                                    <asp:Label ID="LblDiffamt" CssClass="search" Font-Bold="true" Font-Size="Medium" ForeColor="Brown" Text="0" runat="server" ></asp:Label><br />
                                                                    </td>
                                                                    </tr>                                                                                                  
                                                            </table>
                                                        </td>
                                                    </tr>                                                    
                                                    <tr>
                                                        <td align="center">
                                                            <div id="divmanual" style="overflow: auto; position: relative; left: 2PX; width: 820px;
                                                                height: 185px; text-align: left;">      
                                                                 
        <asp:GridView ID="GridProduct"  runat="server" ShowFooter="true" RowStyle-HorizontalAlign="Center" AutoGenerateColumns="false" Width="600px" ForeColor="#333333" Font-Size="Small" Font-Names="Arial"  CellPadding="4"   BorderStyle="Double" BorderColor="teal"  OnRowDeleting="GridProduct_RowDeleting">
             <RowStyle BackColor="#EFF3FB" HorizontalAlign="Center"></RowStyle>
             <Columns>
        <asp:BoundField  DataField="RowNumber" HeaderText="Row Number" />
        <asp:TemplateField HeaderText="Value Date">
            <ItemTemplate>
                <asp:TextBox ID="txtvaluedate" runat="server"></asp:TextBox>
                <asp:RangeValidator ID ="rvDate" runat ="server" ControlToValidate="txtvaluedate" ErrorMessage="Invalid Date Formart DD-MM-YYYY" ForeColor="Red" Type="Date" MinimumValue="01-01-1900" MaximumValue="01-01-2100" Display="Dynamic"></asp:RangeValidator>
            </ItemTemplate>
            <ItemStyle Width="100px"></ItemStyle>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Entry Date">
            <ItemTemplate>
                <asp:TextBox ID="txtentrydate" runat="server"></asp:TextBox>
                <asp:RangeValidator ID ="rvDate1" runat ="server" ControlToValidate="txtentrydate" ErrorMessage="Invalid Date Formart DD-MM-YYYY" ForeColor="Red" Type="Date" MinimumValue="01-01-1900" MaximumValue="01-01-2100" Display="Dynamic"></asp:RangeValidator>
            </ItemTemplate>
            <ItemStyle Width="100px"></ItemStyle>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Dr_Cr Flag">
            <ItemTemplate>
                <asp:TextBox ID="txtdrcrflag" runat="server" ></asp:TextBox>
            </ItemTemplate>
            <ItemStyle Width="100px"></ItemStyle>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Amount">
            <ItemTemplate>
                <asp:TextBox ID="txtamount" runat="server" AutoPostBack=true OnTextChanged="txtamount_OnTextChanged" ></asp:TextBox>
            </ItemTemplate>
            <ItemStyle Width="100px"></ItemStyle>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Trans Type">
            <ItemTemplate>
                <asp:TextBox ID="txttranstype" runat="server" ></asp:TextBox>
            </ItemTemplate>
            <ItemStyle Width="100px"></ItemStyle>
        </asp:TemplateField>
          <asp:TemplateField HeaderText="Own Ref">
            <ItemTemplate>
                <asp:TextBox ID="txtownref" runat="server" ></asp:TextBox>
            </ItemTemplate>
            <ItemStyle Width="100px"></ItemStyle>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Txn Ref">
            <ItemTemplate>
                <asp:TextBox ID="txttxnref" runat="server" ></asp:TextBox>
            </ItemTemplate>
            <ItemStyle Width="100px"></ItemStyle>
        </asp:TemplateField>
           <asp:TemplateField HeaderText="Supplimentry Info">
            <ItemTemplate>
                <asp:TextBox ID="txtsupplyinfo" runat="server" ></asp:TextBox>
            </ItemTemplate>
            <FooterStyle HorizontalAlign="Right" />
            <FooterTemplate>
             <asp:Button ID="ButtonAdd" runat="server" TabIndex="28" Text="Add New Row" OnClick="ButtonAdd_Click" />
            </FooterTemplate>
               <ItemStyle Width="100px"></ItemStyle>
           </asp:TemplateField>
           <asp:CommandField ShowDeleteButton="True" ButtonType="Button" HeaderText="Delete" />
        </Columns>
        <FooterStyle Font-Bold="True" ForeColor="Teal" BackColor="DarkGray"></FooterStyle>
       <PagerStyle HorizontalAlign="Center" BackColor="#2461BF" ForeColor="White"></PagerStyle>
       <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="Teal"></SelectedRowStyle>
       <HeaderStyle BackColor="Teal" Font-Bold="True" ForeColor="White"></HeaderStyle>
       <AlternatingRowStyle BackColor="White"></AlternatingRowStyle>
            </asp:GridView>                                                     
                                                            </div>
                                                        </td>
                                                    </tr> 
                                              <tr>
                                                             <td colspan="4" align="center">                                                                      
                                                             <asp:Button ID="btnSaveTC"  runat="Server" Text="Save" CssClass="bluebtn" OnClick="btnSaveTC_Click"
                                                                            BackColor="Transparent" OnClientClick=" return btnSave()" BorderStyle="None" BorderColor="Transparent"></asp:Button>                                                                                                                                                                                                                   
                                                        </td>
                                                       </tr>                                                
                                                </table>
                                            </asp:Panel>
                                        </ContentTemplate>                                                         
                                    </ajaxToolkit:TabPanel>
                                </ajaxToolkit:TabContainer>
                                <table align="right">
                                        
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
