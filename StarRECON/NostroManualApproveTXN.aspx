<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="NostroManualApproveTXN.aspx.cs" Inherits="StarRECON.NostroManualApproveTXN" %>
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
                                             Nostro Manual Approve 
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
                                                                           Nostro Manual Approve </div>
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
                                                                                           >
                                                                                        </asp:DropDownList>
                                                                                    </td>                                                                                   
                                                                                </tr>
                                                                                <tr style="padding-left:100px">
                                                                                    <td>
                                                                                        <asp:Label ID="Label2" runat="server" Text="User Name" Width="105px" CssClass="lbl"
                                                                                            ForeColor="Black"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="ddlusername" runat="server" Width="185px" CssClass="ddl" ToolTip="User Name"
                                                                                            AutoPostBack="true"  OnSelectedIndexChanged="ddlusername_SelectedIndexChanged">
                                                                                        </asp:DropDownList>
                                                                                    </td>                                                                                   
                                                                                </tr>
                                                                                <tr style="padding-left:100px">
                                                                                    <td>
                                                                  
                                                                                    </td>
                                                                                </tr>
                                                                                                                                                                                                                                                                                                                                                                                                                                                                  <%--=============================2===============================================--%>
                                                                            </tbody>
                                                                        </table>
                                                                        <table>
                                                                        <tr>
                                                                        <td>
                                                        <asp:GridView ID="grvManualentry" runat="server" AutoGenerateColumns="true" CssClass="mGrid"
                                                        CellPadding="4" ShowHeaderWhenEmpty="true" GridLines="Vertical" EmptyDataText="No records Found"
                                                         AllowPaging="false" >
                                                         <Columns>
                                                         <asp:TemplateField>
                                                                <ItemTemplate>
                                                                    <asp:RadioButton ID="rbView" ToolTip="View Transaction Details" runat="server" GroupName="venc" AutoPostBack="true"
                                                                      OnCheckedChanged="rbView_OnCheckChanged"   />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                         </Columns>
                                                        <HeaderStyle Wrap="false" />                                                        
                                                        <RowStyle CssClass="td" Wrap="true" />
                                                        <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" HorizontalAlign="left" VerticalAlign="Top" />
                                                    </asp:GridView>
                                                                        </td>
                                                                        </tr>
                                                                        </table>                                                                        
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
                                                                 <table>
                                                                <tr>
                                                        <td align="center">
                                                            <div id="divHeadertxn" style="overflow: auto; position: relative; left: 2PX; width: 820px;
                                                                height: 80px; text-align: left;">
                                                                  <asp:Label Text="" ID="lblcount" runat="server" ForeColor="Green"></asp:Label>                                                                
                                                                <asp:GridView ID="GridHeadertxn" runat="server" AutoGenerateColumns="false" CssClass="mGrid"
                                                        CellPadding="4" ShowHeaderWhenEmpty="true" GridLines="Vertical" EmptyDataText="No records Found"
                                                         AllowPaging="false" >
                                                        <HeaderStyle Wrap="false" />
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="TXN_REF" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                     <asp:Label ID="txtTXN_REF" runat="server" Text='<%# Eval("TXN_REF") %>' />
                                                                  </ItemTemplate>
                                                             </asp:TemplateField>
                                                             <asp:TemplateField HeaderText="ACC_NUM" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                     <asp:Label ID="txtACC_NUM" runat="server" Text='<%# Eval("ACC_NUM") %>' />
                                                                  </ItemTemplate>
                                                             </asp:TemplateField> 
                                                             <asp:TemplateField HeaderText="CURRENCY" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                     <asp:Label ID="txtCURRENCY" runat="server" Text='<%# Eval("CURRENCY") %>' />
                                                                  </ItemTemplate>
                                                             </asp:TemplateField> 
                                                             <asp:TemplateField HeaderText="OPEN_BAL_FLAG" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                     <asp:Label ID="txtOPEN_BAL_FLAG" runat="server" Text='<%# Eval("OPEN_BAL_FLAG") %>' />
                                                                  </ItemTemplate>
                                                             </asp:TemplateField> 
                                                             <asp:TemplateField HeaderText="OPEN_BAL_DATE" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                     <asp:Label ID="txtOPEN_BAL_DATE" runat="server" Text='<%# Eval("OPEN_BAL_DATE") %>' />
                                                                  </ItemTemplate>
                                                             </asp:TemplateField> 
                                                             <asp:TemplateField HeaderText="OPEN_BAL_AMT" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                     <asp:Label ID="txtOPEN_BAL_AMT" runat="server" Text='<%# Eval("OPEN_BAL_AMT") %>' />
                                                                  </ItemTemplate>
                                                             </asp:TemplateField> 
                                                             <asp:TemplateField HeaderText="CLOSE_BAL_FLAG" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                     <asp:Label ID="txtCLOSE_BAL_FLAG" runat="server" Text='<%# Eval("CLOSE_BAL_FLAG") %>' />
                                                                  </ItemTemplate>
                                                             </asp:TemplateField> 
                                                             <asp:TemplateField HeaderText="CLOSE_BAL_DATE" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                     <asp:Label ID="txtCLOSE_BAL_DATE" runat="server" Text='<%# Eval("CLOSE_BAL_DATE") %>' />
                                                                  </ItemTemplate>
                                                             </asp:TemplateField> 
                                                             <asp:TemplateField HeaderText="CLOSE_BAL_AMT" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                     <asp:Label ID="txtCLOSE_BAL_AMT" runat="server" Text='<%# Eval("CLOSE_BAL_AMT") %>' />
                                                                  </ItemTemplate>
                                                             </asp:TemplateField> 
                                                             <asp:TemplateField HeaderText="SEQ_NO" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                     <asp:Label ID="txtSEQ_NO" runat="server" Text='<%# Eval("SEQ_NO") %>' />
                                                                  </ItemTemplate>
                                                             </asp:TemplateField>                                                          
                                                        </Columns>
                                                        <RowStyle CssClass="td" Wrap="true" />
                                                        <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" HorizontalAlign="left" VerticalAlign="Top" />
                                                    </asp:GridView>  
                                                            </div>
                                                        </td>
                                                    </tr>
                                                                        </table> 

                                                                        <table>
                                                                <tr>
                                                        <td align="center">
                                                            <div id="div2" style="overflow: auto; position: relative; left: 2PX; width: 820px;
                                                                height: 200px; text-align: left;">
                                                                  <asp:Label Text="" ID="Label1" runat="server" ForeColor="Green"></asp:Label>                                                                
                                                                <asp:GridView ID="Gridtxn" runat="server" AutoGenerateColumns="false" CssClass="mGrid"
                                                        CellPadding="4" ShowHeaderWhenEmpty="true" GridLines="Vertical" EmptyDataText="No records Found"   DataKeyNames="TXN_UNIQUE_ID"
                                                         AllowPaging="false" >
                                                        <HeaderStyle Wrap="false" />
                                                        <Columns>
                                                      <%--  <asp:TemplateField HeaderText="Delete">
                                                          <ItemTemplate>
                                                              <asp:LinkButton ID="lnkdelete" runat="server" CommandName="Delete" >Delete</asp:LinkButton>
                                                          </ItemTemplate>
                                                         </asp:TemplateField>--%>

                                                            <asp:TemplateField HeaderText="Select">
                                                               <HeaderTemplate> 
                                                                  <asp:CheckBox ID="CheckBox_Header" runat="server" Enabled="false" OnCheckedChanged="CheckBox_Header_OnCheckChanged" AutoPostBack="true"/>
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <asp:CheckBox ID="chkSelect" ToolTip="Select View Transaction Details" Enabled="false" runat="server" OnCheckedChanged="chkSelect_OnCheckChanged" AutoPostBack="true" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="VALUE_DATE" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                     <asp:Label ID="txtVALUE_DATE" runat="server" Text='<%# Eval("VALUE_DATE") %>' />
                                                                  </ItemTemplate>
                                                             </asp:TemplateField>
                                                             <asp:TemplateField HeaderText="ENTRY_DATE" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                     <asp:Label ID="txtENTRY_DATE" runat="server" Text='<%# Eval("ENTRY_DATE") %>' />
                                                                  </ItemTemplate>
                                                             </asp:TemplateField> 
                                                             <asp:TemplateField HeaderText="DR_CR_FLAG" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                     <asp:Label ID="txtDR_CR_FLAG" runat="server" Text='<%# Eval("DR_CR_FLAG") %>' />
                                                                  </ItemTemplate>
                                                             </asp:TemplateField> 
                                                             <asp:TemplateField HeaderText="TXN_AMOUNT" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                     <asp:Label ID="txtTXN_AMOUNT" runat="server" Text='<%# Eval("TXN_AMOUNT") %>'/>
                                                                  </ItemTemplate>
                                                             </asp:TemplateField> 
                                                             <asp:TemplateField HeaderText="TXN_TYPE" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                     <asp:Label ID="txtTXN_TYPE" runat="server" Text='<%# Eval("TXN_TYPE") %>' />
                                                                  </ItemTemplate>
                                                             </asp:TemplateField> 
                                                             <asp:TemplateField HeaderText="OWN_REF" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                     <asp:Label ID="txtOWN_REF" runat="server" Text='<%# Eval("OWN_REF") %>' />
                                                                  </ItemTemplate>
                                                             </asp:TemplateField> 
                                                             <asp:TemplateField HeaderText="TXN_REF" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                     <asp:Label ID="txtTXN_REF" runat="server" Text='<%# Eval("TXN_REF") %>' />
                                                                  </ItemTemplate>
                                                             </asp:TemplateField> 
                                                             <asp:TemplateField HeaderText="SUPPLYMENTRY_DET" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                     <asp:Label ID="txtSUPPLYMENTRY_DET" runat="server" Text='<%# Eval("SUPPLYMENTRY_DET") %>' />
                                                                  </ItemTemplate>
                                                             </asp:TemplateField>
                                                             <asp:TemplateField HeaderText="TXN_UNIQUE_ID" ItemStyle-Width="30">
                                                                 <ItemTemplate>
                                                                     <asp:Label ID="txtTXN_UNIQUE_ID" runat="server" Text='<%# Eval("TXN_UNIQUE_ID") %>' />
                                                                  </ItemTemplate>
                                                             </asp:TemplateField>                                                                                                                       
                                                        </Columns>
                                                        <RowStyle CssClass="td" Wrap="true" />
                                                        <EmptyDataRowStyle CssClass="EmptyGrid" Wrap="true" HorizontalAlign="left" VerticalAlign="Top" />
                                                    </asp:GridView>  
                                                            </div>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                             <td colspan="4" align="center">                                                                      
                                                             <asp:Button ID="btnSaveTC"  runat="Server" Text="Approve" CssClass="bluebtn" OnClick="btnSaveTC_Click"
                                                                            BackColor="Transparent" BorderStyle="None" BorderColor="Transparent"></asp:Button>                                                                                                                                                                                                                   
                                                        </td>
                                                       </tr>
                                                       
                                                       <tr>
                                                             <td colspan="4" align="center">                                                                      
                                                             <asp:Button ID="btnCancel" runat="server" Text="Decline" CssClass="redbtn" BackColor="Transparent"
                                            BorderStyle="None" BorderColor="Transparent" OnClick="btnCancel_Click"></asp:Button>                                                                                                                                                                                                                
                                                        </td>
                                                       </tr> 
                                                       <tr>
                                                             <td colspan="4" align="center">                                                                      
                                                             <asp:Button ID="btndelete" runat="server" Text="Delete" CssClass="redbtn" BackColor="Transparent"
                                            BorderStyle="None" BorderColor="Transparent" OnClick="btndelete_Click"></asp:Button>                                                                                                                                                                                                                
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
                        <asp:Label ID="lblVal" runat="server" Text=""  CssClass="lblAlert" ForeColor="Green"></asp:Label>
                    </td>
                </tr>
            </table>
            </center>
            </div>             
        </ContentTemplate>         
        
    </asp:UpdatePanel> 
</asp:Content>
